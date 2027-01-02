using CreatorNetwork.Contracts;

namespace CreatorNetwork.Node;

/// <summary>
/// Server-side evidence for a placement authorization and its HTTP response lifecycle.
/// ResponseCompleted means the server completed its response pipeline; it does not prove
/// that a remote client received, rendered, or consumed the media bytes.
/// </summary>
public sealed record MediaPlacementUsageEvidence(
    MediaPlacementUsageEvidenceKind Kind,
    string RequestId,
    string AuthenticatedRequesterActorId,
    string HostId,
    string ExperienceId,
    string PlacementId,
    string PlacementKind,
    string PublicationId,
    long PublicationRevision,
    string ResourceId,
    string ResourceVersion,
    string ContentSha256,
    RightsAction RequestedAction,
    string AudienceScope,
    string? Territory,
    DateTimeOffset OccurredAtUtc);

public enum MediaPlacementUsageEvidenceKind
{
    AuthorizationGranted = 0,
    ResponseStreamingStarted = 1,
    ResponseCompleted = 2,
    ResponseAborted = 3
}

/// <summary>
/// Host-owned durable evidence boundary. The node deliberately provides no in-memory or
/// no-op default: a host must choose and register its persistence and retention policy.
/// </summary>
public interface IMediaPlacementUsageEvidenceSink
{
    ValueTask RecordAsync(
        MediaPlacementUsageEvidence evidence,
        CancellationToken cancellationToken);
}

/// <summary>
/// Read boundary for creator-authorized usage history. Hosts must authorize the publication
/// before invoking this reader; callers must filter to that publication before paging.
/// </summary>
public sealed record MediaPlacementUsageEvidencePage(
    int TotalCount,
    IReadOnlyList<MediaPlacementUsageEvidence> Records);

public interface IMediaPlacementUsageEvidenceReader
{
    /// <summary>Returns a deterministic page scoped to one authorized publication.</summary>
    Task<MediaPlacementUsageEvidencePage> ReadPageAsync(
        string publicationId, int page, int pageSize, CancellationToken cancellationToken);
}

/// <summary>
/// Host-owned creator identity and ownership check for usage-history disclosure. Implementations
/// must resolve the caller from trusted authentication and verify ownership of the requested creator.
/// </summary>
public interface ICreatorMediaPlacementUsageHistoryAuthority
{
    ValueTask<bool> CanReadCreatorUsageHistoryAsync(
        HttpContext context,
        string creatorActorId,
        string publicationId,
        CancellationToken cancellationToken);
}
