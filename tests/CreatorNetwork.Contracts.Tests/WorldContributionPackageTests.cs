using System.Security.Cryptography;
using CreatorNetwork.Contracts;
using Xunit;

namespace CreatorNetwork.Contracts.Tests;

public sealed class WorldContributionPackageTests
{
    [Fact]
    public void AcceptsExactManifestAndAssetBytes()
    {
        byte[] bytes = { 1, 2, 3, 4 };
        WorldContributionManifest manifest = CreateManifest(bytes);
        var package = new WorldContributionPackage(
            WorldContributionPackage.CurrentSchema,
            manifest,
            new[] { new WorldContributionAssetPayload("asset:prop", "model/gltf-binary", bytes) });

        Assert.Empty(WorldContributionPackageValidator.Validate(package));
    }

    [Fact]
    public void SnapshotsPayloadBytesAtConstruction()
    {
        byte[] bytes = { 1, 2, 3, 4 };
        WorldContributionManifest manifest = CreateManifest(bytes);
        var payload = new WorldContributionAssetPayload("asset:prop", "model/gltf-binary", bytes);
        var package = new WorldContributionPackage(WorldContributionPackage.CurrentSchema, manifest, new[] { payload });
        bytes[0] = 99;

        Assert.Empty(WorldContributionPackageValidator.Validate(package));
        Assert.Equal(new byte[] { 1, 2, 3, 4 }, package.Assets[0].Bytes.ToArray());
    }

    [Fact]
    public void RejectsChangedBytesAndMismatchedLengthOrMediaType()
    {
        byte[] source = { 1, 2, 3, 4 };
        WorldContributionManifest manifest = CreateManifest(source);
        var payload = new WorldContributionAssetPayload("asset:prop", "image/png", new byte[] { 1, 2, 5 });
        var package = new WorldContributionPackage(WorldContributionPackage.CurrentSchema, manifest, new[] { payload });

        IReadOnlyList<PublicationValidationError> errors = WorldContributionPackageValidator.Validate(package);

        Assert.Contains(errors, error => error.Code == "world_contribution.package.asset.media_type_mismatch");
        Assert.Contains(errors, error => error.Code == "world_contribution.package.asset.length_mismatch");
        Assert.Contains(errors, error => error.Code == "world_contribution.package.asset.digest_mismatch");
    }

    [Fact]
    public void RejectsMissingAndUnreferencedPayloads()
    {
        WorldContributionManifest manifest = CreateManifest(new byte[] { 1, 2, 3, 4 });
        var package = new WorldContributionPackage(
            WorldContributionPackage.CurrentSchema,
            manifest,
            new[] { new WorldContributionAssetPayload("asset:other", "model/gltf-binary", new byte[] { 8 }) });

        IReadOnlyList<PublicationValidationError> errors = WorldContributionPackageValidator.Validate(package);

        Assert.Contains(errors, error => error.Code == "world_contribution.package.asset.missing");
        Assert.Contains(errors, error => error.Code == "world_contribution.package.asset.unreferenced");
    }

    [Fact]
    public void RejectsDuplicatePayloadIdentity()
    {
        WorldContributionManifest manifest = CreateManifest(new byte[] { 1 });
        var payload = new WorldContributionAssetPayload("asset:prop", "model/gltf-binary", new byte[] { 1 });
        var package = new WorldContributionPackage(
            WorldContributionPackage.CurrentSchema,
            manifest,
            new[] { payload, payload });

        Assert.Contains(
            WorldContributionPackageValidator.Validate(package),
            error => error.Code == "world_contribution.package.asset.duplicate");
    }

    [Fact]
    public void MalformedManifestDigestReturnsValidationErrorInsteadOfThrowing()
    {
        var project = new CreatorProjectRevision(
            CreatorProjectRevision.CurrentSchema,
            "project:world-contribution",
            new CreatorIdentity("creator:test"),
            "Test contribution",
            1,
            null,
            DateTimeOffset.UtcNow,
            new[] { new ContentReference("asset:prop", "model/gltf-binary", 1, "not-a-digest") });
        var manifest = new WorldContributionManifest(
            WorldContributionManifest.CurrentSchema,
            "contribution:test",
            WorldContributionManifest.PropKind,
            "Test contribution",
            "world:test",
            project);
        var package = new WorldContributionPackage(
            WorldContributionPackage.CurrentSchema,
            manifest,
            new[] { new WorldContributionAssetPayload("asset:prop", "model/gltf-binary", new byte[] { 1 }) });

        Assert.Contains(
            WorldContributionPackageValidator.Validate(package),
            error => error.Code == "world_contribution.package.asset.digest_mismatch");
    }

    private static WorldContributionManifest CreateManifest(byte[] bytes)
    {
        string digest = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        var project = new CreatorProjectRevision(
            CreatorProjectRevision.CurrentSchema,
            "project:world-contribution",
            new CreatorIdentity("creator:test"),
            "Test contribution",
            1,
            null,
            DateTimeOffset.UtcNow,
            new[] { new ContentReference("asset:prop", "model/gltf-binary", bytes.Length, digest) });
        return new WorldContributionManifest(
            WorldContributionManifest.CurrentSchema,
            "contribution:test",
            WorldContributionManifest.PropKind,
            "Test contribution",
            "world:test",
            project);
    }
}
