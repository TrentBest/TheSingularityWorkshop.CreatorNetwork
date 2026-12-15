using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CreatorNetwork.Contracts;

namespace CreatorNetwork.Authoring;

/// <summary>
/// Host-neutral persistence boundary for immutable creator-project revisions.
/// Implementations must atomically compare-and-swap the project head and durably
/// append the revision plus commit receipt before returning success.
/// </summary>
/// <remarks>
/// The owner scope is an opaque, host-issued authorization partition. It must never
/// be derived from CreatorIdentity, ProjectId, visibility, or other caller metadata.
/// This interface is not an authentication or authorization system.
/// </remarks>
public interface ICreatorProjectRepository
{
    /// <summary>
    /// Creates revision 1 or appends exactly the next revision when the expected head
    /// matches. Repeating an attempt ID with the same candidate returns its original
    /// receipt; reusing that ID with different content is a conflict.
    /// </summary>
    Task<CreatorProjectCommitResult> CommitAsync(
        CreatorProjectCommitRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads the complete immutable history in the supplied owner scope. Implementations
    /// validate the stored aggregate and report missing referenced assets as Incomplete;
    /// they must not silently rewrite or truncate history.
    /// </summary>
    Task<CreatorProjectReadResult> ReadAsync(
        string ownerScopeId,
        string projectId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Resolves a previously committed attempt after a client loses the original response.
    /// </summary>
    Task<CreatorProjectCommitResult?> FindCommitAsync(
        string ownerScopeId,
        string projectId,
        string commitAttemptId,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Provider-owned lookup used by repository adapters to distinguish a structurally
/// valid project from one whose referenced finalized assets are currently unavailable.
/// </summary>
public interface ICreatorProjectAssetAvailability
{
    /// <summary>Returns exact asset IDs that are not available from the trusted asset provider.</summary>
    Task<IReadOnlyList<string>> FindMissingAssetsAsync(
        IReadOnlyList<ContentReference> assets,
        CancellationToken cancellationToken = default);
}

/// <summary>One host-authorized attempt to create or append an immutable project revision.</summary>
public sealed class CreatorProjectCommitRequest
{
    public CreatorProjectCommitRequest(
        string ownerScopeId,
        string commitAttemptId,
        long? expectedHeadRevision,
        CreatorProjectRevision revision)
    {
        OwnerScopeId = Require(ownerScopeId, nameof(ownerScopeId));
        CommitAttemptId = Require(commitAttemptId, nameof(commitAttemptId));
        if (expectedHeadRevision is < 0)
            throw new ArgumentOutOfRangeException(nameof(expectedHeadRevision));
        ExpectedHeadRevision = expectedHeadRevision;
        Revision = revision ?? throw new ArgumentNullException(nameof(revision));
    }

    /// <summary>Opaque owner partition issued by the trusted host, not portable creator metadata.</summary>
    public string OwnerScopeId { get; }
    /// <summary>Stable identity for retrying this logical commit after an interrupted response.</summary>
    public string CommitAttemptId { get; }
    /// <summary>Expected current head; null means create-only and requires revision 1.</summary>
    public long? ExpectedHeadRevision { get; }
    /// <summary>Complete candidate snapshot to validate and append.</summary>
    public CreatorProjectRevision Revision { get; }

    private static string Require(string value, string parameterName) =>
        string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("A non-empty value is required.", parameterName)
            : value;
}

/// <summary>Outcome of an atomic project revision commit attempt.</summary>
public enum CreatorProjectCommitStatus
{
    Committed,
    Replayed,
    Conflict,
    Invalid
}

/// <summary>Durable receipt identifying the exact revision committed by one attempt.</summary>
public sealed record CreatorProjectCommitReceipt(
    string CommitAttemptId,
    string ProjectId,
    long Revision,
    long HeadRevision);

/// <summary>Commit outcome. Conflict and Invalid never advance project history.</summary>
public sealed record CreatorProjectCommitResult(
    CreatorProjectCommitStatus Status,
    CreatorProjectCommitReceipt? Receipt = null,
    IReadOnlyList<PublicationValidationError>? Errors = null);

/// <summary>Read status for an owner-scoped immutable project history.</summary>
public enum CreatorProjectReadStatus
{
    Found,
    Incomplete,
    NotFound
}

/// <summary>Validated project history and any currently unavailable asset references.</summary>
public sealed class CreatorProjectReadResult
{
    public CreatorProjectReadResult(
        CreatorProjectReadStatus status,
        IReadOnlyList<CreatorProjectRevision>? revisions = null,
        IReadOnlyList<string>? missingAssetIds = null)
    {
        Status = status;
        Revisions = Array.AsReadOnly((revisions ?? Array.Empty<CreatorProjectRevision>()).ToArray());
        MissingAssetIds = Array.AsReadOnly((missingAssetIds ?? Array.Empty<string>()).ToArray());
        if (status == CreatorProjectReadStatus.NotFound && Revisions.Count != 0)
            throw new ArgumentException("A missing project cannot contain revision history.", nameof(revisions));
        if (status == CreatorProjectReadStatus.Incomplete && MissingAssetIds.Count == 0)
            throw new ArgumentException("An incomplete project must identify at least one missing asset.", nameof(missingAssetIds));
        if (status != CreatorProjectReadStatus.Incomplete && MissingAssetIds.Count != 0)
            throw new ArgumentException("Missing asset IDs are valid only for an incomplete project.", nameof(missingAssetIds));
    }

    public CreatorProjectReadStatus Status { get; }
    public IReadOnlyList<CreatorProjectRevision> Revisions { get; }
    public IReadOnlyList<string> MissingAssetIds { get; }
    public long? HeadRevision => Revisions.Count == 0 ? null : Revisions[^1].Revision;
}
