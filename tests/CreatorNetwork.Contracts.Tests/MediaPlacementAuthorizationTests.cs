using System;
using CreatorNetwork.Contracts;
using Xunit;

namespace CreatorNetwork.Contracts.Tests;

public sealed class MediaPlacementAuthorizationTests
{
    private static readonly DateTimeOffset At = new(2030, 6, 1, 12, 0, 0, TimeSpan.Zero);
    private const string Digest = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";

    [Fact]
    public void SameCreatorAssetCanBeAuthorizedForTwoDistinctPlacements()
    {
        ChannelPublication publication = CreatePublication();
        var authority = new AllowAuthority();
        MediaPlacementAuthorizationDecision television = Evaluate(Request("placement:television"), publication, authority);
        MediaPlacementAuthorizationDecision phone = Evaluate(Request("placement:npc-phone"), publication, authority);

        Assert.True(television.IsAuthorized);
        Assert.True(phone.IsAuthorized);
        Assert.NotEqual(television.RequestId, phone.RequestId);
        Assert.Equal("Creator attribution", television.Attribution);
        Assert.Equal(television.ContentSha256, phone.ContentSha256);
    }

    [Fact]
    public void WrongActionAudienceOrWithdrawnGrantIsDenied()
    {
        ChannelPublication publication = CreatePublication();
        Assert.Equal(MediaPlacementDecisionStatus.RequestInvalid,
            Evaluate(Request(action: RightsAction.Download), publication, new AllowAuthority()).Status);
        Assert.Equal(MediaPlacementDecisionStatus.RightsScopeDenied,
            Evaluate(Request(audience: "audience:public"), publication, new AllowAuthority()).Status);

        ChannelPublication withdrawn = CreatePublication(RightsDeclarationStatus.Withdrawn);
        Assert.Equal(MediaPlacementDecisionStatus.RightsScopeDenied,
            Evaluate(Request(), withdrawn, new AllowAuthority()).Status);
    }

    [Fact]
    public void CreatorGrantRestrictsHostExperienceAndPlacementKind()
    {
        ChannelPublication publication = CreatePublication(
            allowedHostIds: new[] { "host:trusted" },
            allowedExperienceIds: new[] { "experience:gallery" },
            allowedPlacementKinds: new[] { "television" });

        Assert.Equal(MediaPlacementDecisionStatus.HostNotGranted,
            Evaluate(Request(hostId: "host:other", experienceId: "experience:gallery"), publication, new AllowAuthority()).Status);
        Assert.Equal(MediaPlacementDecisionStatus.ExperienceNotGranted,
            Evaluate(Request(hostId: "host:trusted", experienceId: "experience:railway"), publication, new AllowAuthority()).Status);
        Assert.Equal(MediaPlacementDecisionStatus.PlacementKindNotGranted,
            Evaluate(Request(hostId: "host:trusted", experienceId: "experience:gallery", placementKind: "npc-phone"), publication, new AllowAuthority()).Status);
        Assert.True(Evaluate(
            Request(hostId: "host:trusted", experienceId: "experience:gallery", placementKind: "television"),
            publication, new AllowAuthority()).IsAuthorized);
    }

    [Fact]
    public void AlteredDigestOrRevisionIsDenied()
    {
        ChannelPublication publication = CreatePublication();
        Assert.Equal(MediaPlacementDecisionStatus.AssetMismatch,
            Evaluate(Request(digest: new string('f', 64)), publication, new AllowAuthority()).Status);
        Assert.Equal(MediaPlacementDecisionStatus.PublicationMismatch,
            Evaluate(Request(revision: 2), publication, new AllowAuthority()).Status);
    }

    [Fact]
    public void HostRequesterAndRightsHolderAuthorityAreIndependentGates()
    {
        ChannelPublication publication = CreatePublication();
        Assert.Equal(MediaPlacementDecisionStatus.RequesterNotAuthorized,
            Evaluate(Request(), publication, new DenyRequesterAuthority()).Status);
        Assert.Equal(MediaPlacementDecisionStatus.RightsHolderNotAuthorized,
            Evaluate(Request(), publication, new DenyRightsHolderAuthority()).Status);
    }

    [Fact]
    public void PrivatePublicationAndMissingGrantFailClosed()
    {
        Assert.Equal(MediaPlacementDecisionStatus.PublicationMismatch,
            Evaluate(Request(), CreatePublication(visibility: "private"), new AllowAuthority()).Status);
        Assert.Equal(MediaPlacementDecisionStatus.RightsDeclarationRequired,
            Evaluate(Request(), CreatePublication(includeRights: false), new AllowAuthority()).Status);
    }

    [Fact]
    public void DuplicateResourceReferencesCannotBeSelectedByListOrder()
    {
        ChannelPublication single = CreatePublication();
        var duplicate = new ContentReference(
            "asset:creator-video", "video/mp4", 1200,
            new string('f', 64), version: "revision:8");
        ChannelPublication ambiguous = new(
            single.Schema, single.PublicationId, single.Creator,
            single.Title, single.Description, single.Visibility,
            single.Revision, single.UpdatedAt,
            new[] { single.Content[0], duplicate },
            single.Attribution, single.RightsDeclarations);

        MediaPlacementAuthorizationDecision decision =
            Evaluate(Request(), ambiguous, new AllowAuthority());

        Assert.Equal(MediaPlacementDecisionStatus.AssetMismatch, decision.Status);
        Assert.False(decision.IsAuthorized);
        Assert.Null(decision.Attribution);
    }

    [Fact]
    public void MultipleDeclarationsForOneResourceAreAmbiguousAndDenied()
    {
        ChannelPublication singleGrant = CreatePublication();
        var secondGrant = new RightsDeclaration(
            "rights:video:second", "asset:creator-video", "creator:one",
            new[] { RightsAction.Display },
            audienceScope: "audience:private", territory: "territory:US",
            validFrom: At.AddDays(-1), validUntil: At.AddDays(1));
        ChannelPublication ambiguous = new(
            singleGrant.Schema, singleGrant.PublicationId, singleGrant.Creator,
            singleGrant.Title, singleGrant.Description, singleGrant.Visibility,
            singleGrant.Revision, singleGrant.UpdatedAt, singleGrant.Content,
            singleGrant.Attribution,
            new[] { singleGrant.RightsDeclarations[0], secondGrant });

        // Publication structure permits distinct declarations for one resource because
        // each declaration has its own stable identity and may support a separate offer.
        // Media placement deliberately applies the stricter fail-closed selection rule.
        Assert.Empty(PublicationValidator.Validate(ambiguous));

        MediaPlacementAuthorizationDecision decision =
            Evaluate(Request(), ambiguous, new AllowAuthority());

        Assert.Equal(MediaPlacementDecisionStatus.RightsDeclarationMismatch, decision.Status);
        Assert.False(decision.IsAuthorized);
        Assert.Null(decision.Attribution);
    }

    [Fact]
    public void CallerCannotBackdateOrFutureDateTheRightsEvaluationClock()
    {
        ChannelPublication publication = CreatePublication();
        MediaPlacementRequest backdated = Request(requestedAt: At.AddDays(-365));
        Assert.Equal(MediaPlacementDecisionStatus.RightsScopeDenied,
            Evaluate(backdated, publication, new AllowAuthority(), At.AddDays(2)).Status);
    }

    private static MediaPlacementAuthorizationDecision Evaluate(
        MediaPlacementRequest request,
        ChannelPublication publication,
        IMediaPlacementAuthority authority,
        DateTimeOffset? evaluatedAtUtc = null) =>
        MediaPlacementAuthorizationEvaluator.Evaluate(request, publication, authority, evaluatedAtUtc ?? At);

    private static MediaPlacementRequest Request(
        string placementId = "placement:tv",
        RightsAction action = RightsAction.Display,
        string audience = "audience:private",
        string digest = Digest,
        long revision = 1,
        DateTimeOffset? requestedAt = null,
        string hostId = "host:local",
        string experienceId = "experience:railway",
        string? placementKind = null) =>
        new("request:" + placementId, "actor:experience", hostId, experienceId,
            placementId, placementKind ?? (placementId.EndsWith("phone", StringComparison.Ordinal) ? "npc-phone" : "television"),
            "publication:creator-video", revision, "asset:creator-video", "revision:7",
            digest, action, audience, "territory:US", requestedAt ?? At);

    private static ChannelPublication CreatePublication(
        RightsDeclarationStatus status = RightsDeclarationStatus.Asserted,
        string visibility = "public",
        bool includeRights = true,
        string[]? allowedHostIds = null,
        string[]? allowedExperienceIds = null,
        string[]? allowedPlacementKinds = null) =>
        new(ChannelPublication.CurrentSchema, "publication:creator-video",
            new CreatorIdentity("creator:one"), "Creator video", null, visibility, 1, At,
            new[] { new ContentReference("asset:creator-video", "video/mp4", 1200, Digest, version: "revision:7") },
            "Creator attribution",
            includeRights
                ? new[] { new RightsDeclaration("rights:video", "asset:creator-video", "creator:one",
                    new[] { RightsAction.Display, RightsAction.Embed }, status,
                    audienceScope: "audience:private", territory: "territory:US",
                    validFrom: At.AddDays(-1), validUntil: At.AddDays(1),
                    allowedHostIds: allowedHostIds ?? new[] { "host:local" },
                    allowedExperienceIds: allowedExperienceIds ?? new[] { "experience:railway" },
                    allowedPlacementKinds: allowedPlacementKinds ?? new[] { "television", "npc-phone" }) }
                : Array.Empty<RightsDeclaration>());

    private class AllowAuthority : IMediaPlacementAuthority
    {
        public virtual bool IsAuthorizedPlacementRequester(string requesterActorId, string hostId, string experienceId) => true;
        public virtual bool IsAuthorizedRightsHolder(string assertedRightsHolderId, string publicationCreatorId, string publicationId) =>
            string.Equals(assertedRightsHolderId, publicationCreatorId, StringComparison.Ordinal);
    }

    private sealed class DenyRequesterAuthority : AllowAuthority
    {
        public override bool IsAuthorizedPlacementRequester(string requesterActorId, string hostId, string experienceId) => false;
    }

    private sealed class DenyRightsHolderAuthority : AllowAuthority
    {
        public override bool IsAuthorizedRightsHolder(string assertedRightsHolderId, string publicationCreatorId, string publicationId) => false;
    }
}
