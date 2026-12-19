using CreatorNetwork.Contracts;

namespace CreatorNetwork.Node;

/// <summary>
/// Builds an in-memory portable package from a manifest and the Node's finalized media store.
/// Every payload is read from trusted local storage and checked against its finalized descriptor.
/// The caller-supplied manifest is still an assertion: this builder does not prove that a
/// creator-project revision was committed or authorize destination activation.
/// </summary>
public sealed class WorldContributionPackageBuilder
{
    private readonly FileMediaStore _mediaStore;

    public WorldContributionPackageBuilder(FileMediaStore mediaStore) =>
        _mediaStore = mediaStore ?? throw new ArgumentNullException(nameof(mediaStore));

    public async Task<WorldContributionPackage> BuildAsync(
        WorldContributionManifest manifest,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<PublicationValidationError> manifestErrors =
            WorldContributionManifestValidator.Validate(manifest);
        if (manifestErrors.Count != 0)
            throw new WorldContributionPackageBuildException(manifestErrors);

        var payloads = new List<WorldContributionAssetPayload>(manifest.ProjectRevision.Assets.Count);
        long totalBytes = 0;
        foreach (ContentReference reference in manifest.ProjectRevision.Assets)
        {
            cancellationToken.ThrowIfCancellationRequested();
            MediaAssetDescriptor? descriptor = await _mediaStore.GetDescriptorAsync(
                reference.Id, cancellationToken).ConfigureAwait(false);
            if (descriptor is null)
                throw Failure("world_contribution.export.asset_missing", reference.Id,
                    "A referenced finalized asset is not present in the local media store.");

            if (!string.Equals(descriptor.MediaType, reference.MediaType, StringComparison.OrdinalIgnoreCase) ||
                descriptor.LengthBytes != reference.LengthBytes ||
                !string.Equals(descriptor.Sha256, reference.Sha256, StringComparison.OrdinalIgnoreCase))
                throw Failure("world_contribution.export.descriptor_mismatch", reference.Id,
                    "The stored finalized descriptor does not match the immutable manifest reference.");

            if (descriptor.LengthBytes > WorldContributionManifestValidator.MaximumDeclaredAssetBytes - totalBytes)
                throw Failure("world_contribution.export.budget_exceeded", reference.Id,
                    "The aggregate package exceeds the world-contribution byte budget.");
            totalBytes += descriptor.LengthBytes;

            await using FileStream? source = _mediaStore.OpenRead(reference.Id);
            if (source is null)
                throw Failure("world_contribution.export.asset_missing", reference.Id,
                    "The finalized asset bytes are unavailable.");

            using var destination = new MemoryStream(checked((int)descriptor.LengthBytes));
            await source.CopyToAsync(destination, 64 * 1024, cancellationToken).ConfigureAwait(false);
            if (destination.Length != descriptor.LengthBytes)
                throw Failure("world_contribution.export.length_mismatch", reference.Id,
                    "The stored asset byte count changed after its descriptor was finalized.");

            payloads.Add(new WorldContributionAssetPayload(
                reference.Id, descriptor.MediaType, destination.ToArray()));
        }

        var package = new WorldContributionPackage(
            WorldContributionPackage.CurrentSchema, manifest, payloads);
        IReadOnlyList<PublicationValidationError> packageErrors =
            WorldContributionPackageValidator.Validate(package);
        if (packageErrors.Count != 0)
            throw new WorldContributionPackageBuildException(packageErrors);
        return package;
    }

    private static WorldContributionPackageBuildException Failure(string code, string assetId, string message) =>
        new(new[] { new PublicationValidationError(code, "assets." + assetId, message) });
}

public sealed class WorldContributionPackageBuildException : Exception
{
    public WorldContributionPackageBuildException(IReadOnlyList<PublicationValidationError> errors)
        : base("The world-contribution package could not be built: " +
            string.Join("; ", errors.Select(error => error.Message))) =>
        Errors = Array.AsReadOnly(errors.ToArray());

    public IReadOnlyList<PublicationValidationError> Errors { get; }
}
