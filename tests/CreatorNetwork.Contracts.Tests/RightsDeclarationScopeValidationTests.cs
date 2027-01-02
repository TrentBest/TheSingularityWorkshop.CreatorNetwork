using CreatorNetwork.Contracts;
using Xunit;

namespace CreatorNetwork.Contracts.Tests;

public sealed class RightsDeclarationScopeValidationTests
{
    [Fact]
    public void CreatorPlacementScopeIdentifiersMustBeNonEmptyAndUnique()
    {
        RightsDeclaration valid = Create(
            allowedHostIds: new[] { "host:one", "host:two", "HOST:ONE" },
            allowedExperienceIds: new[] { "experience:one" },
            allowedPlacementKinds: new[] { "television", "npc-phone" });
        Assert.Empty(RightsDeclarationValidator.Validate(valid));

        AssertInvalid(Create(allowedHostIds: new[] { " " }));
        AssertInvalid(Create(allowedHostIds: new[] { "host:one", "host:one" }));
        AssertInvalid(Create(allowedExperienceIds: new[] { "" }));
        AssertInvalid(Create(allowedExperienceIds: new[] { "experience:one", "experience:one" }));
        AssertInvalid(Create(allowedPlacementKinds: new[] { "\t" }));
        AssertInvalid(Create(allowedPlacementKinds: new[] { "television", "television" }));
    }

    [Fact]
    public void PublicationValidationRejectsMalformedPlacementScopeIdentifiers()
    {
        var asset = new ContentReference("asset:scope-validation", "video/mp4", 12, new string('a', 64));
        var declaration = Create(
            allowedHostIds: new[] { "host:one", " " },
            allowedExperienceIds: new[] { "experience:one", "experience:one" },
            allowedPlacementKinds: new[] { "television" });
        var publication = new ChannelPublication(
            ChannelPublication.CurrentSchema,
            "publication:scope-validation",
            new CreatorIdentity("creator:scope-validation"),
            "Scope validation",
            null,
            "private",
            1,
            DateTimeOffset.UtcNow,
            new[] { asset },
            rightsDeclarations: new[] { declaration });

        IReadOnlyList<PublicationValidationError> errors = PublicationValidator.Validate(publication);

        Assert.Contains(errors, error =>
            error.Code == "rights.scope_identifier.required" &&
            error.Field == "rightsDeclarations[0].allowedHostIds[1]");
        Assert.Contains(errors, error =>
            error.Code == "rights.scope_identifier.duplicate" &&
            error.Field == "rightsDeclarations[0].allowedExperienceIds[1]");
    }

    private static RightsDeclaration Create(
        string[]? allowedHostIds = null,
        string[]? allowedExperienceIds = null,
        string[]? allowedPlacementKinds = null) =>
        new(
            "rights:scope-validation",
            "asset:scope-validation",
            "creator:scope-validation",
            new[] { RightsAction.Display },
            allowedHostIds: allowedHostIds,
            allowedExperienceIds: allowedExperienceIds,
            allowedPlacementKinds: allowedPlacementKinds);

    private static void AssertInvalid(RightsDeclaration declaration) =>
        Assert.NotEmpty(RightsDeclarationValidator.Validate(declaration));
}
