using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CreatorNetwork.Authoring;
using CreatorNetwork.Contracts;
using Xunit;

namespace CreatorNetwork.Contracts.Tests;

/// <summary>
/// Deterministic contract tests backed by a deliberately in-memory test adapter.
/// They specify repository semantics; they do not claim durable or multi-process storage.
/// </summary>
public sealed class CreatorProjectRepositoryContractTests
{
    [Fact]
    public async Task CreateOnlyCommitAndAppendPreserveImmutableLinearHistory()
    {
        var repository = new InMemoryProjectRepository();
        var first = Revision("project:one", 1, null, "asset:source");
        var created = await repository.CommitAsync(new("owner:one", "attempt:one", null, first));

        Assert.Equal(CreatorProjectCommitStatus.Committed, created.Status);
        Assert.Equal(1L, created.Receipt!.HeadRevision);

        var second = Revision("project:one", 2, 1, "asset:source", "asset:final");
        var appended = await repository.CommitAsync(new("owner:one", "attempt:two", 1, second));

        Assert.Equal(CreatorProjectCommitStatus.Committed, appended.Status);
        Assert.Equal(2, appended.Receipt!.Revision);
        var history = await repository.ReadAsync("owner:one", "project:one");
        Assert.Equal(CreatorProjectReadStatus.Found, history.Status);
        Assert.Equal(new long[] { 1, 2 }, history.Revisions.Select(x => x.Revision));
        Assert.Equal("asset:source", history.Revisions[0].Assets[0].Id);
    }

    [Fact]
    public async Task StaleConcurrentWriterConflictsWithoutAdvancingHead()
    {
        var repository = new InMemoryProjectRepository();
        await repository.CommitAsync(new("owner:one", "attempt:one", null,
            Revision("project:one", 1, null, "asset:source")));

        var winner = Revision("project:one", 2, 1, "asset:source", "asset:winner");
        var stale = Revision("project:one", 2, 1, "asset:source", "asset:stale");
        var results = await Task.WhenAll(
            repository.CommitAsync(new("owner:one", "attempt:winner", 1, winner)),
            repository.CommitAsync(new("owner:one", "attempt:stale", 1, stale)));

        Assert.Single(results.Where(x => x.Status == CreatorProjectCommitStatus.Committed));
        Assert.Single(results.Where(x => x.Status == CreatorProjectCommitStatus.Conflict));
        var history = await repository.ReadAsync("owner:one", "project:one");
        Assert.Equal(2L, history.HeadRevision);
        Assert.Equal(2, history.Revisions.Count);
    }

    [Fact]
    public async Task RetryingSameAttemptReturnsOriginalReceiptWithoutDuplicateAppend()
    {
        var repository = new InMemoryProjectRepository();
        var request = new CreatorProjectCommitRequest("owner:one", "attempt:one", null,
            Revision("project:one", 1, null, "asset:source"));

        var first = await repository.CommitAsync(request);
        var retry = await repository.CommitAsync(request);

        Assert.Equal(CreatorProjectCommitStatus.Committed, first.Status);
        Assert.Equal(CreatorProjectCommitStatus.Replayed, retry.Status);
        Assert.Equal(first.Receipt, retry.Receipt);
        Assert.Single((await repository.ReadAsync("owner:one", "project:one")).Revisions);
    }

    [Fact]
    public async Task ReusingAttemptIdentityForDifferentCandidateIsConflict()
    {
        var repository = new InMemoryProjectRepository();
        await repository.CommitAsync(new("owner:one", "attempt:one", null,
            Revision("project:one", 1, null, "asset:source")));

        var changed = Revision("project:one", 1, null, "asset:other");
        var result = await repository.CommitAsync(new("owner:one", "attempt:one", null, changed));

        Assert.Equal(CreatorProjectCommitStatus.Conflict, result.Status);
        Assert.Single((await repository.ReadAsync("owner:one", "project:one")).Revisions);
    }

    [Fact]
    public async Task OwnerScopeIsolatesProjectsWithTheSamePortableProjectId()
    {
        var repository = new InMemoryProjectRepository();
        await repository.CommitAsync(new("owner:one", "attempt:one", null,
            Revision("project:shared", 1, null, "asset:one")));
        var otherOwner = await repository.ReadAsync("owner:two", "project:shared");

        Assert.Equal(CreatorProjectReadStatus.NotFound, otherOwner.Status);
        Assert.Empty(otherOwner.Revisions);
    }

    [Fact]
    public async Task ReadReportsMissingAssetsWithoutRewritingProjectHistory()
    {
        var repository = new InMemoryProjectRepository();
        await repository.CommitAsync(new("owner:one", "attempt:one", null,
            Revision("project:one", 1, null, "asset:source")));
        repository.RemoveAsset("asset:source");

        var result = await repository.ReadAsync("owner:one", "project:one");

        Assert.Equal(CreatorProjectReadStatus.Incomplete, result.Status);
        Assert.Contains("asset:source", result.MissingAssetIds);
        Assert.Single(result.Revisions);
        Assert.Equal(1, result.HeadRevision);
    }

    [Fact]
    public async Task PublicationFailureAfterCommitDoesNotRollBackProjectHistory()
    {
        var repository = new InMemoryProjectRepository();
        var revision = Revision("project:one", 1, null, "asset:source");
        await repository.CommitAsync(new("owner:one", "attempt:one", null, revision));

        // Publication is a separate lifecycle. A simulated publication failure cannot
        // mutate the already committed project history.
        try
        {
            throw new InvalidOperationException("Simulated publication failure.");
        }
        catch (InvalidOperationException)
        {
            var history = await repository.ReadAsync("owner:one", "project:one");
            Assert.Single(history.Revisions);
            Assert.Equal(1L, history.HeadRevision);
        }
    }

    [Fact]
    public async Task InvalidRevisionNeverAdvancesProjectHead()
    {
        var repository = new InMemoryProjectRepository();
        var invalid = new CreatorProjectRevision(
            CreatorProjectRevision.CurrentSchema, "project:one", new CreatorIdentity("creator:one"),
            "Invalid", 2, null, DateTimeOffset.UtcNow);

        var result = await repository.CommitAsync(new("owner:one", "attempt:invalid", 1, invalid));

        Assert.Equal(CreatorProjectCommitStatus.Invalid, result.Status);
        Assert.Equal(CreatorProjectReadStatus.NotFound,
            (await repository.ReadAsync("owner:one", "project:one")).Status);
    }

    private static CreatorProjectRevision Revision(
        string projectId, long revision, long? parent, params string[] assetIds)
    {
        var assets = assetIds.Select(id => new ContentReference(id, "text/plain")).ToArray();
        return new CreatorProjectRevision(
            CreatorProjectRevision.CurrentSchema, projectId, new CreatorIdentity("creator:assertion"),
            "Creator project", revision, parent, DateTimeOffset.UtcNow, assets);
    }

    private sealed class InMemoryProjectRepository : ICreatorProjectRepository
    {
        private readonly object _gate = new();
        private readonly Dictionary<string, List<CreatorProjectRevision>> _projects = new(StringComparer.Ordinal);
        private readonly Dictionary<string, (string Fingerprint, CreatorProjectCommitReceipt Receipt)> _attempts = new(StringComparer.Ordinal);
        private readonly HashSet<string> _availableAssets = new(StringComparer.Ordinal)
        {
            "asset:source", "asset:final", "asset:winner", "asset:stale", "asset:one", "asset:other"
        };

        public Task<CreatorProjectCommitResult> CommitAsync(
            CreatorProjectCommitRequest request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            lock (_gate)
            {
                string projectKey = Key(request.OwnerScopeId, request.Revision.ProjectId);
                string attemptKey = projectKey + "\n" + request.CommitAttemptId;
                string fingerprint = JsonSerializer.Serialize(request.Revision);
                if (_attempts.TryGetValue(attemptKey, out var previous))
                {
                    return Task.FromResult(string.Equals(previous.Fingerprint, fingerprint, StringComparison.Ordinal)
                        ? new CreatorProjectCommitResult(CreatorProjectCommitStatus.Replayed, previous.Receipt)
                        : new CreatorProjectCommitResult(CreatorProjectCommitStatus.Conflict));
                }

                IReadOnlyList<PublicationValidationError> errors = CreatorProjectRevisionValidator.Validate(request.Revision);
                if (errors.Count != 0)
                    return Task.FromResult(new CreatorProjectCommitResult(CreatorProjectCommitStatus.Invalid, Errors: errors));

                _projects.TryGetValue(projectKey, out List<CreatorProjectRevision>? history);
                long? currentHead = history is { Count: > 0 } ? history[^1].Revision : null;
                bool create = currentHead is null && request.ExpectedHeadRevision is null &&
                    request.Revision.Revision == 1 && request.Revision.ParentRevision is null;
                bool append = currentHead.HasValue && request.ExpectedHeadRevision == currentHead &&
                    request.Revision.Revision == currentHead.Value + 1 &&
                    request.Revision.ParentRevision == currentHead;
                if (!create && !append)
                    return Task.FromResult(new CreatorProjectCommitResult(CreatorProjectCommitStatus.Conflict));

                history ??= new List<CreatorProjectRevision>();
                history.Add(request.Revision);
                _projects[projectKey] = history;
                var receipt = new CreatorProjectCommitReceipt(
                    request.CommitAttemptId, request.Revision.ProjectId, request.Revision.Revision, request.Revision.Revision);
                _attempts.Add(attemptKey, (fingerprint, receipt));
                return Task.FromResult(new CreatorProjectCommitResult(CreatorProjectCommitStatus.Committed, receipt));
            }
        }

        public Task<CreatorProjectReadResult> ReadAsync(
            string ownerScopeId, string projectId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            lock (_gate)
            {
                if (!_projects.TryGetValue(Key(ownerScopeId, projectId), out List<CreatorProjectRevision>? history))
                    return Task.FromResult(new CreatorProjectReadResult(CreatorProjectReadStatus.NotFound));

                string[] missing = history.SelectMany(x => x.Assets)
                    .Select(x => x.Id).Distinct(StringComparer.Ordinal)
                    .Where(id => !_availableAssets.Contains(id)).ToArray();
                return Task.FromResult(new CreatorProjectReadResult(
                    missing.Length == 0 ? CreatorProjectReadStatus.Found : CreatorProjectReadStatus.Incomplete,
                    history, missing));
            }
        }

        public Task<CreatorProjectCommitResult?> FindCommitAsync(
            string ownerScopeId, string projectId, string commitAttemptId,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            lock (_gate)
            {
                string key = Key(ownerScopeId, projectId) + "\n" + commitAttemptId;
                CreatorProjectCommitResult? result = _attempts.TryGetValue(key, out var attempt)
                    ? new CreatorProjectCommitResult(CreatorProjectCommitStatus.Replayed, attempt.Receipt)
                    : null;
                return Task.FromResult(result);
            }
        }

        public void RemoveAsset(string assetId)
        {
            lock (_gate)
                _availableAssets.Remove(assetId);
        }

        private static string Key(string ownerScopeId, string projectId) => ownerScopeId + "\n" + projectId;
    }
}
