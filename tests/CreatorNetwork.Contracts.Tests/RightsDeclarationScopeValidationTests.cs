using CreatorNetwork.Contracts;
using Xunit;

namespace CreatorNetwork.Contracts.Tests;

public sealed class RightsDeclarationScopeValidationTests
{
    [Fact]
    public void CreatorPlacementScopeIdentifiersMustBeNonEmptyAndUnique()
    {
        RightsDeclaration valid = Create(
            allowedHostIds: new[] { "host:one", "host:two" },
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
