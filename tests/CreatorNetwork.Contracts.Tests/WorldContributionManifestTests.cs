using CreatorNetwork.Contracts;
using Xunit;

namespace CreatorNetwork.Contracts.Tests;

public sealed class WorldContributionManifestTests
{
    [Fact]
    public void ValidDeclarativePropUsesExistingImmutableProjectRevision()
    {
        WorldContributionManifest manifest = CreateManifest(
            new ContentReference("asset:wooden-crate", "model/gltf-binary", 4096, new string('a', 64)));

        Assert.Empty(WorldContributionManifestValidator.Validate(manifest));
        Assert.Same(manifest.ProjectRevision, manifest.ProjectRevision);
    }

    [Theory]
    [InlineData("script")]
    [InlineData("plugin")]
    [InlineData("native-code")]
    [InlineData("microbundle-artifact")]
    public void RejectsRuntimeAndExecutableResourceKinds(string resourceKind)
    {
        var asset = new ContentReference(
            "asset:untrusted", "application/octet-stream", 32, new string('b', 64),
            resourceKind: resourceKind);
        IReadOnlyList<PublicationValidationError> errors =
            WorldContributionManifestValidator.Validate(CreateManifest(asset));

        Assert.Contains(errors, error => error.Code == "world_contribution.asset.kind_unsupported");
    }

    [Fact]
    public void RequiresIntegrityMetadataForEveryAsset()
    {
        var asset = new ContentReference("asset:missing-integrity", "image/png");
        IReadOnlyList<PublicationValidationError> errors =
            WorldContributionManifestValidator.Validate(CreateManifest(asset));

        Assert.Contains(errors, error => error.Code == "world_contribution.asset.length.required");
        Assert.Contains(errors, error => error.Code == "world_contribution.asset.digest.required");
    }

    [Fact]
    public void EnforcesAggregateDeclaredAssetBudget()
    {
        var first = new ContentReference(
            "asset:first", "application/octet-stream",
            WorldContributionManifestValidator.MaximumDeclaredAssetBytes, new string('c', 64));
        var second = new ContentReference(
            "asset:second", "application/octet-stream", 1, new string('d', 64));

        IReadOnlyList<PublicationValidationError> errors =
            WorldContributionManifestValidator.Validate(CreateManifest(first, second));

        Assert.Contains(errors, error => error.Code == "world_contribution.asset.budget.exceeded");
    }

    [Fact]
    public void RejectsUnknownContributionKindsAndMissingDestination()
    {
        WorldContributionManifest manifest = CreateManifest(
            new ContentReference("asset:one", "image/png", 1, new string('e', 64)),
            kind: "arbitrary-behavior",
            destinationWorldId: "");

        IReadOnlyList<PublicationValidationError> errors = WorldContributionManifestValidator.Validate(manifest);

        Assert.Contains(errors, error => error.Code == "world_contribution.kind.unsupported");
        Assert.Contains(errors, error => error.Code == "world_contribution.destination.required");
    }

    private static WorldContributionManifest CreateManifest(
        params ContentReference[] assets) =>
        CreateManifest(assets, WorldContributionManifest.PropKind, "world:test");

    private static WorldContributionManifest CreateManifest(
        ContentReference[] assets,
        string kind,
        string destinationWorldId)
    {
        var project = new CreatorProjectRevision(
            CreatorProjectRevision.CurrentSchema,
            "project:world-contribution",
            new CreatorIdentity("creator:test"),
            "Test contribution",
            1,
            null,
            DateTimeOffset.UtcNow,
            assets);

        return new WorldContributionManifest(
            WorldContributionManifest.CurrentSchema,
            "contribution:test",
            kind,
            "Test contribution",
            destinationWorldId,
            project);
    }
}
