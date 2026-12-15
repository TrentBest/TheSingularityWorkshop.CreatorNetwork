using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CreatorNetwork.Contracts;

namespace CreatorNetwork.Authoring;

/// <summary>
/// Durable local project-history adapter. Each owner/project aggregate is stored as one
/// atomically replaced document; an exclusive lock file serializes writers across processes
/// that share the same local filesystem. This is a local persistence adapter, not a remote
/// multi-tenant service or an authorization system.
/// </summary>
public sealed class FileCreatorProjectRepository : ICreatorProjectRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly string _directory;
    private readonly ICreatorProjectAssetAvailability _assets;

    public FileCreatorProjectRepository(string directory, ICreatorProjectAssetAvailability assets)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        _directory = Path.GetFullPath(directory);
        _assets = assets ?? throw new ArgumentNullException(nameof(assets));
        Directory.CreateDirectory(_directory);
    }

    public async Task<CreatorProjectCommitResult> CommitAsync(
        CreatorProjectCommitRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        string owner = RequireKey(request.OwnerScopeId, nameof(request.OwnerScopeId));
        string project = RequireKey(request.Revision.ProjectId, nameof(request.Revision.ProjectId));
        string attempt = RequireKey(request.CommitAttemptId, nameof(request.CommitAttemptId));

        IReadOnlyList<PublicationValidationError> validation =
            CreatorProjectRevisionValidator.Validate(request.Revision);
        if (validation.Count != 0)
            return new CreatorProjectCommitResult(CreatorProjectCommitStatus.Invalid, Errors: validation);

        string path = GetAggregatePath(owner, project);
        await using FileStream lease = await AcquireLeaseAsync(path + ".lock", cancellationToken).ConfigureAwait(false);

        // A process can be terminated after writing the temporary aggregate but before
        // the atomic replacement. The exclusive lease proves no repository writer is
        // currently using this aggregate, so abandoned temp files can be safely removed.
        RemoveAbandonedTemporaryFiles(path);

        StoredProject? aggregate = await ReadAggregateAsync(path, owner, project, cancellationToken).ConfigureAwait(false);
        aggregate ??= new StoredProject { OwnerScopeId = owner, ProjectId = project };

        string fingerprint = Fingerprint(request.Revision);
        if (aggregate.Attempts.TryGetValue(attempt, out StoredAttempt? prior))
        {
            return string.Equals(prior.Fingerprint, fingerprint, StringComparison.Ordinal)
                ? new CreatorProjectCommitResult(CreatorProjectCommitStatus.Replayed, prior.Receipt)
                : new CreatorProjectCommitResult(CreatorProjectCommitStatus.Conflict);
        }

        long? currentHead = aggregate.Revisions.Count == 0 ? null : aggregate.Revisions[^1].Revision;
        bool create = currentHead is null && request.ExpectedHeadRevision is null &&
            request.Revision.Revision == 1 && request.Revision.ParentRevision is null;
        bool append = currentHead.HasValue && request.ExpectedHeadRevision == currentHead &&
            currentHead.Value < long.MaxValue &&
            request.Revision.Revision == currentHead.Value + 1 &&
            request.Revision.ParentRevision == currentHead;
        if (!create && !append)
            return new CreatorProjectCommitResult(CreatorProjectCommitStatus.Conflict);

        // An exact retry is a replay of an already committed operation. Resolve its
        // receipt before consulting current asset availability: assets may have been
        // retired after the original commit, but that must not erase commit identity.
        IReadOnlyList<string> missing = await _assets.FindMissingAssetsAsync(
            request.Revision.Assets, cancellationToken).ConfigureAwait(false);
        if (missing.Count != 0)
            return new CreatorProjectCommitResult(CreatorProjectCommitStatus.Invalid, Errors: missing
                .Select(id => new PublicationValidationError(
                    "project.asset.unavailable", "assets", $"Finalized asset '{id}' is not available."))
                .ToArray());

        aggregate.Revisions.Add(request.Revision);
        var receipt = new CreatorProjectCommitReceipt(
            attempt, project, request.Revision.Revision, request.Revision.Revision);
        aggregate.Attempts.Add(attempt, new StoredAttempt { Fingerprint = fingerprint, Receipt = receipt });
        await WriteAggregateAsync(path, aggregate, cancellationToken).ConfigureAwait(false);
        return new CreatorProjectCommitResult(CreatorProjectCommitStatus.Committed, receipt);
    }

    public async Task<CreatorProjectReadResult> ReadAsync(
        string ownerScopeId,
        string projectId,
        CancellationToken cancellationToken = default)
    {
        string owner = RequireKey(ownerScopeId, nameof(ownerScopeId));
        string project = RequireKey(projectId, nameof(projectId));
        string path = GetAggregatePath(owner, project);
        StoredProject? aggregate = await ReadAggregateAsync(path, owner, project, cancellationToken).ConfigureAwait(false);
        if (aggregate is null)
            return new CreatorProjectReadResult(CreatorProjectReadStatus.NotFound);

        ContentReference[] references = aggregate.Revisions
            .SelectMany(revision => revision.Assets)
            .GroupBy(asset => asset.Id, StringComparer.Ordinal)
            .Select(group => group.First())
            .ToArray();
        IReadOnlyList<string> missing = await _assets.FindMissingAssetsAsync(references, cancellationToken)
            .ConfigureAwait(false);
        return new CreatorProjectReadResult(
            missing.Count == 0 ? CreatorProjectReadStatus.Found : CreatorProjectReadStatus.Incomplete,
            aggregate.Revisions,
            missing);
    }

    public async Task<CreatorProjectCommitResult?> FindCommitAsync(
        string ownerScopeId,
        string projectId,
        string commitAttemptId,
        CancellationToken cancellationToken = default)
    {
        string owner = RequireKey(ownerScopeId, nameof(ownerScopeId));
        string project = RequireKey(projectId, nameof(projectId));
        string attempt = RequireKey(commitAttemptId, nameof(commitAttemptId));
        StoredProject? aggregate = await ReadAggregateAsync(
            GetAggregatePath(owner, project), owner, project, cancellationToken).ConfigureAwait(false);
        if (aggregate is null || !aggregate.Attempts.TryGetValue(attempt, out StoredAttempt? stored))
            return null;
        return new CreatorProjectCommitResult(CreatorProjectCommitStatus.Replayed, stored.Receipt);
    }

    private async Task<StoredProject?> ReadAggregateAsync(
        string path, string owner, string project, CancellationToken cancellationToken)
    {
        if (!File.Exists(path))
            return null;

        byte[] bytes = await File.ReadAllBytesAsync(path, cancellationToken).ConfigureAwait(false);
        StoredProject? aggregate;
        try
        {
            aggregate = JsonSerializer.Deserialize<StoredProject>(bytes, JsonOptions);
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException("Stored creator project aggregate is malformed; history was not modified.", exception);
        }

        if (aggregate is null ||
            !string.Equals(aggregate.OwnerScopeId, owner, StringComparison.Ordinal) ||
            !string.Equals(aggregate.ProjectId, project, StringComparison.Ordinal) ||
            aggregate.Revisions is null || aggregate.Attempts is null ||
            aggregate.Revisions.Count == 0)
            throw new InvalidDataException("Stored creator project aggregate identity or envelope is invalid.");

        long expectedRevision = 1;
        foreach (CreatorProjectRevision? revision in aggregate.Revisions)
        {
            if (revision is null ||
                !string.Equals(revision.ProjectId, project, StringComparison.Ordinal) ||
                revision.Revision != expectedRevision ||
                revision.ParentRevision != (expectedRevision == 1 ? null : expectedRevision - 1) ||
                CreatorProjectRevisionValidator.Validate(revision).Count != 0)
                throw new InvalidDataException("Stored creator project history is invalid or non-contiguous.");
            if (expectedRevision == long.MaxValue && !ReferenceEquals(revision, aggregate.Revisions[^1]))
                throw new InvalidDataException("Stored creator project history exceeds the supported revision range.");
            expectedRevision++;
        }

        var revisionByNumber = aggregate.Revisions.ToDictionary(item => item.Revision);
        var receiptedRevisions = new HashSet<long>();
        foreach ((string attemptId, StoredAttempt? stored) in aggregate.Attempts)
        {
            if (string.IsNullOrWhiteSpace(attemptId) || stored?.Receipt is null ||
                !string.Equals(stored.Receipt.CommitAttemptId, attemptId, StringComparison.Ordinal) ||
                !string.Equals(stored.Receipt.ProjectId, project, StringComparison.Ordinal) ||
                !revisionByNumber.TryGetValue(stored.Receipt.Revision, out CreatorProjectRevision? committedRevision) ||
                committedRevision is null ||
                !receiptedRevisions.Add(stored.Receipt.Revision) ||
                stored.Receipt.HeadRevision != stored.Receipt.Revision ||
                !string.Equals(stored.Fingerprint, Fingerprint(committedRevision), StringComparison.Ordinal))
                throw new InvalidDataException("Stored creator project commit receipt or candidate fingerprint is invalid.");
        }
        if (receiptedRevisions.Count != aggregate.Revisions.Count)
            throw new InvalidDataException("Stored creator project history is missing a commit receipt.");

        return aggregate;
    }

    private static async Task WriteAggregateAsync(
        string path, StoredProject aggregate, CancellationToken cancellationToken)
    {
        byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(aggregate, JsonOptions);
        string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            await using (var stream = new FileStream(
                temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                16 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan))
            {
                await stream.WriteAsync(bytes, cancellationToken).ConfigureAwait(false);
                await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
                stream.Flush(flushToDisk: true);
            }
            File.Move(temporary, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporary))
                File.Delete(temporary);
        }
    }

    private void RemoveAbandonedTemporaryFiles(string aggregatePath)
    {
        string pattern = Path.GetFileName(aggregatePath) + ".*.tmp";
        foreach (string temporary in Directory.EnumerateFiles(_directory, pattern))
            File.Delete(temporary);
    }

    private static async Task<FileStream> AcquireLeaseAsync(string path, CancellationToken cancellationToken)
    {
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                return new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None,
                    1, FileOptions.Asynchronous);
            }
            catch (IOException)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(25), cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private string GetAggregatePath(string owner, string project)
    {
        byte[] identity = Encoding.UTF8.GetBytes(owner + "\n" + project);
        string name = Convert.ToHexString(SHA256.HashData(identity)).ToLowerInvariant();
        return Path.Combine(_directory, name + ".project.json");
    }

    private static string Fingerprint(CreatorProjectRevision revision) =>
        Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(revision, JsonOptions)))
            .ToLowerInvariant();

    private static string RequireKey(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > 512 || value.Any(char.IsControl))
            throw new ArgumentException("A non-empty opaque identifier of at most 512 characters is required.", parameterName);
        return value;
    }

    private sealed class StoredProject
    {
        public string OwnerScopeId { get; set; } = string.Empty;
        public string ProjectId { get; set; } = string.Empty;
        public List<CreatorProjectRevision> Revisions { get; set; } = new();
        public Dictionary<string, StoredAttempt> Attempts { get; set; } = new(StringComparer.Ordinal);
    }

    private sealed class StoredAttempt
    {
        public string Fingerprint { get; set; } = string.Empty;
        public CreatorProjectCommitReceipt Receipt { get; set; } = null!;
    }
}
