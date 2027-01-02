using System;
using System.Linq;

namespace CreatorNetwork.Contracts;

/// <summary>A request to use one exact published resource in one explicit host placement.</summary>
public sealed class MediaPlacementRequest
{
    public const string CurrentSchema = "creator-network.media-placement-request/1";

    public MediaPlacementRequest(
        string requestId,
        string requesterActorId,
        string hostId,
        string experienceId,
        string placementId,
        string placementKind,
        string publicationId,
        long publicationRevision,
        string resourceId,
        string resourceVersion,
        string contentSha256,
        RightsAction requestedAction,
        string audienceScope,
        string? territory,
        DateTimeOffset requestedAt)
    {
        RequestId = requestId ?? string.Empty;
        RequesterActorId = requesterActorId ?? string.Empty;
        HostId = hostId ?? string.Empty;
        ExperienceId = experienceId ?? string.Empty;
        PlacementId = placementId ?? string.Empty;
        PlacementKind = placementKind ?? string.Empty;
        PublicationId = publicationId ?? string.Empty;
        PublicationRevision = publicationRevision;
        ResourceId = resourceId ?? string.Empty;
        ResourceVersion = resourceVersion ?? string.Empty;
        ContentSha256 = contentSha256 ?? string.Empty;
        RequestedAction = requestedAction;
        AudienceScope = audienceScope ?? string.Empty;
        Territory = territory;
        RequestedAt = requestedAt;
    }

    public string Schema => CurrentSchema;
    public string RequestId { get; }
    public string RequesterActorId { get; }
    public string HostId { get; }
    public string ExperienceId { get; }
    public string PlacementId { get; }
    public string PlacementKind { get; }
    public string PublicationId { get; }
    public long PublicationRevision { get; }
    public string ResourceId { get; }
    public string ResourceVersion { get; }
    public string ContentSha256 { get; }
    public RightsAction RequestedAction { get; }
    public string AudienceScope { get; }
    public string? Territory { get; }

    /// <summary>Caller-supplied request metadata; never use this as the authorization clock.</summary>
    public DateTimeOffset RequestedAt { get; }
}

/// <summary>Trusted host identity/authority checks; never implement with untrusted LLM output.</summary>
public interface IMediaPlacementAuthority
{
    bool IsAuthorizedPlacementRequester(string requesterActorId, string hostId, string experienceId);
    bool IsAuthorizedRightsHolder(string assertedRightsHolderId, string publicationCreatorId, string publicationId);
}

/// <summary>Final host decision for one placement request.</summary>
public enum MediaPlacementDecisionStatus
{
    Authorized = 0,
    RequestInvalid,
    PublicationMismatch,
    AssetMismatch,
    RightsDeclarationRequired,
    RightsDeclarationMismatch,
    HostNotGranted,
    ExperienceNotGranted,
    PlacementKindNotGranted,
    RightsScopeDenied,
    RequesterNotAuthorized,
    RightsHolderNotAuthorized
}

/// <summary>
/// Deterministic placement authorization. A declaration scope match is necessary but never
/// sufficient: trusted host authority must independently validate requester and rights-holder.
/// </summary>
public sealed class MediaPlacementAuthorizationDecision
{
    internal MediaPlacementAuthorizationDecision(
        MediaPlacementDecisionStatus status,
        string requestId,
        string publicationId,
        long publicationRevision,
        string resourceId,
        string contentSha256,
        string? attribution,
        RightsDeclarationEvaluationResult? rightsEvaluation)
    {
        Status = status;
        RequestId = requestId;
        PublicationId = publicationId;
        PublicationRevision = publicationRevision;
        ResourceId = resourceId;
        ContentSha256 = contentSha256;
        Attribution = attribution;
        RightsEvaluation = rightsEvaluation;
    }

    public MediaPlacementDecisionStatus Status { get; }
    public bool IsAuthorized => Status == MediaPlacementDecisionStatus.Authorized;
    public string RequestId { get; }
    public string PublicationId { get; }
    public long PublicationRevision { get; }
    public string ResourceId { get; }
    public string ContentSha256 { get; }
    public string? Attribution { get; }
    public RightsDeclarationEvaluationResult? RightsEvaluation { get; }
}

/// <summary>
/// Evaluates a placement request against one immutable publication and its existing rights declaration.
/// evaluatedAtUtc MUST come from the trusted host's clock, never from request or model-supplied data.
/// </summary>
public static class MediaPlacementAuthorizationEvaluator
{
    public static MediaPlacementAuthorizationDecision Evaluate(
        MediaPlacementRequest? request,
        ChannelPublication? publication,
        IMediaPlacementAuthority? authority,
        DateTimeOffset evaluatedAtUtc)
    {
        if (request is null || authority is null ||
            evaluatedAtUtc.Offset != TimeSpan.Zero ||
            string.IsNullOrWhiteSpace(request.RequestId) ||
            string.IsNullOrWhiteSpace(request.RequesterActorId) ||
            string.IsNullOrWhiteSpace(request.HostId) ||
            string.IsNullOrWhiteSpace(request.ExperienceId) ||
            string.IsNullOrWhiteSpace(request.PlacementId) ||
            string.IsNullOrWhiteSpace(request.PlacementKind) ||
            string.IsNullOrWhiteSpace(request.PublicationId) ||
            request.PublicationRevision <= 0 ||
            string.IsNullOrWhiteSpace(request.ResourceId) ||
            string.IsNullOrWhiteSpace(request.ResourceVersion) ||
            !IsSha256(request.ContentSha256) ||
            string.IsNullOrWhiteSpace(request.AudienceScope) ||
            request.RequestedAt.Offset != TimeSpan.Zero ||
            !Enum.IsDefined(typeof(RightsAction), request.RequestedAction) ||
            request.RequestedAction is not RightsAction.Display and not RightsAction.Embed)
            return Deny(MediaPlacementDecisionStatus.RequestInvalid, request);

        if (publication is null ||
            !string.Equals(publication.PublicationId, request.PublicationId, StringComparison.Ordinal) ||
            publication.Revision != request.PublicationRevision ||
            !string.Equals(publication.Visibility, "public", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(publication.Visibility, "unlisted", StringComparison.OrdinalIgnoreCase))
            return Deny(MediaPlacementDecisionStatus.PublicationMismatch, request);

        ContentReference[] matchingAssets = publication.Content.Where(item =>
            item is not null && string.Equals(item.Id, request.ResourceId, StringComparison.Ordinal))
            .ToArray();
        // Resource IDs are publication-local identities. Never let list order choose
        // between conflicting references that claim the same identity.
        if (matchingAssets.Length != 1 ||
            !string.Equals(matchingAssets[0].Version, request.ResourceVersion, StringComparison.Ordinal) ||
            !string.Equals(matchingAssets[0].Sha256, request.ContentSha256, StringComparison.OrdinalIgnoreCase))
            return Deny(MediaPlacementDecisionStatus.AssetMismatch, request);

        RightsDeclaration[] declarations = publication.RightsDeclarations
            .Where(item => item is not null &&
                string.Equals(item.ResourceId, request.ResourceId, StringComparison.Ordinal))
            .ToArray();
        if (declarations.Length == 0)
            return Deny(MediaPlacementDecisionStatus.RightsDeclarationRequired, request);
        if (declarations.Length != 1)
            return Deny(MediaPlacementDecisionStatus.RightsDeclarationMismatch, request);

        RightsDeclaration declaration = declarations[0];
        if (!authority.IsAuthorizedPlacementRequester(request.RequesterActorId, request.HostId, request.ExperienceId))
            return Deny(MediaPlacementDecisionStatus.RequesterNotAuthorized, request);

        if (!authority.IsAuthorizedRightsHolder(
            declaration.RightsHolderId, publication.Creator.Id, publication.PublicationId))
            return Deny(MediaPlacementDecisionStatus.RightsHolderNotAuthorized, request);

        // Creator-declared placement scopes are independent from the trusted host's
        // authority to authenticate the requester and approve the host/experience.
        if (declaration.AllowedHostIds.Count > 0 &&
            !declaration.AllowedHostIds.Contains(request.HostId, StringComparer.Ordinal))
            return Deny(MediaPlacementDecisionStatus.HostNotGranted, request);
        if (declaration.AllowedExperienceIds.Count > 0 &&
            !declaration.AllowedExperienceIds.Contains(request.ExperienceId, StringComparer.Ordinal))
            return Deny(MediaPlacementDecisionStatus.ExperienceNotGranted, request);
        if (declaration.AllowedPlacementKinds.Count > 0 &&
            !declaration.AllowedPlacementKinds.Contains(request.PlacementKind, StringComparer.Ordinal))
            return Deny(MediaPlacementDecisionStatus.PlacementKindNotGranted, request);

        RightsDeclarationEvaluationResult rights = RightsDeclarationEvaluator.Evaluate(
            declaration, request.ResourceId, request.RequestedAction,
            request.AudienceScope, request.Territory, evaluatedAtUtc);
        if (rights != RightsDeclarationEvaluationResult.WithinDeclaredScope)
            return new MediaPlacementAuthorizationDecision(
                MediaPlacementDecisionStatus.RightsScopeDenied, request.RequestId,
                request.PublicationId, request.PublicationRevision, request.ResourceId,
                request.ContentSha256, null, rights);

        return new MediaPlacementAuthorizationDecision(
            MediaPlacementDecisionStatus.Authorized, request.RequestId,
            request.PublicationId, request.PublicationRevision, request.ResourceId,
            request.ContentSha256, publication.Attribution ?? publication.Creator.Id, rights);
    }

    private static bool IsSha256(string value) =>
        value.Length == 64 && value.All(character =>
            character is >= '0' and <= '9' or >= 'a' and <= 'f' or >= 'A' and <= 'F');

    private static MediaPlacementAuthorizationDecision Deny(
        MediaPlacementDecisionStatus status, MediaPlacementRequest? request) =>
        new(status, request?.RequestId ?? string.Empty, request?.PublicationId ?? string.Empty,
            request?.PublicationRevision ?? 0, request?.ResourceId ?? string.Empty,
            request?.ContentSha256 ?? string.Empty, null, null);
}
