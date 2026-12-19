using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace CreatorNetwork.Contracts;

/// <summary>
/// In-memory portable transfer envelope for one exact world-contribution revision.
/// It contains no executable payload and grants no destination import or activation authority.
/// </summary>
public sealed class WorldContributionPackage
{
    public const string CurrentSchema = "creator-network.world-contribution-package/1";

    public WorldContributionPackage(
        string schema,
        WorldContributionManifest manifest,
        IReadOnlyList<WorldContributionAssetPayload>? assets = null)
    {
        Schema = schema ?? string.Empty;
        Manifest = manifest ?? throw new ArgumentNullException(nameof(manifest));
        WorldContributionAssetPayload[] copy = (assets ?? Array.Empty<WorldContributionAssetPayload>())
            .Select(asset => asset ?? throw new ArgumentException("Package assets cannot contain null entries.", nameof(assets)))
            .ToArray();
        Assets = Array.AsReadOnly(copy);
    }

    public string Schema { get; }
    public WorldContributionManifest Manifest { get; }
    public IReadOnlyList<WorldContributionAssetPayload> Assets { get; }
}

/// <summary>
/// Exact bytes for one ContentReference in a world-contribution manifest.
/// The constructor snapshots the supplied bytes so later caller mutation cannot change the package.
/// </summary>
public sealed class WorldContributionAssetPayload
{
    private readonly byte[] _bytes;

    public WorldContributionAssetPayload(string assetId, string mediaType, byte[] bytes)
    {
        AssetId = assetId ?? string.Empty;
        MediaType = mediaType ?? string.Empty;
        _bytes = bytes.ToArray();
    }

    public string AssetId { get; }
    public string MediaType { get; }
    public byte[] Bytes => _bytes.ToArray();
}

/// <summary>
/// Verifies that a transfer package contains exactly the bytes named by its immutable manifest.
/// This is package integrity validation, not rights adjudication or destination authorization.
/// </summary>
public static class WorldContributionPackageValidator
{
    public static IReadOnlyList<PublicationValidationError> Validate(WorldContributionPackage? package)
    {
        if (package is null)
            return new[] { new PublicationValidationError("world_contribution.package.required", "$", "A world-contribution package is required.") };

        var errors = new List<PublicationValidationError>();
        if (!string.Equals(package.Schema, WorldContributionPackage.CurrentSchema, StringComparison.Ordinal))
            Add(errors, "world_contribution.package.schema.unsupported", "schema", "Unsupported world-contribution package schema.");

        errors.AddRange(WorldContributionManifestValidator.Validate(package.Manifest));
        var payloads = new Dictionary<string, WorldContributionAssetPayload>(StringComparer.Ordinal);
        for (int i = 0; i < package.Assets.Count; i++)
        {
            WorldContributionAssetPayload payload = package.Assets[i];
            string field = "assets[" + i.ToString(System.Globalization.CultureInfo.InvariantCulture) + "]";
            if (string.IsNullOrWhiteSpace(payload.AssetId))
            {
                Add(errors, "world_contribution.package.asset.id.required", field + ".assetId", "Provide an exact asset identifier.");
                continue;
            }

            if (payloads.ContainsKey(payload.AssetId))
                Add(errors, "world_contribution.package.asset.duplicate", field + ".assetId", "Package asset identifiers must be unique.");
            else
                payloads.Add(payload.AssetId, payload);
        }

        foreach (ContentReference reference in package.Manifest.ProjectRevision.Assets)
        {
            if (reference is null || string.IsNullOrWhiteSpace(reference.Id))
                continue;

            if (!payloads.TryGetValue(reference.Id, out WorldContributionAssetPayload? payload))
            {
                Add(errors, "world_contribution.package.asset.missing", "assets", "Package is missing bytes for asset '" + reference.Id + "'.");
                continue;
            }

            byte[] bytes = payload.Bytes;
            if (!string.Equals(payload.MediaType, reference.MediaType, StringComparison.Ordinal))
                Add(errors, "world_contribution.package.asset.media_type_mismatch", "assets." + reference.Id + ".mediaType",
                    "Payload media type does not match the immutable asset reference.");
            if (!reference.LengthBytes.HasValue || reference.LengthBytes.Value != bytes.Length)
                Add(errors, "world_contribution.package.asset.length_mismatch", "assets." + reference.Id + ".bytes",
                    "Payload byte length does not match the immutable asset reference.");
            if (!IsSha256(reference.Sha256) ||
                !string.Equals(
                    ComputeSha256Hex(bytes),
                    reference.Sha256,
                    StringComparison.OrdinalIgnoreCase))
                Add(errors, "world_contribution.package.asset.digest_mismatch", "assets." + reference.Id + ".bytes",
                    "Payload bytes do not match the immutable asset SHA-256 digest.");

            payloads.Remove(reference.Id);
        }

        foreach (string extraAssetId in payloads.Keys)
            Add(errors, "world_contribution.package.asset.unreferenced", "assets." + extraAssetId,
                "Package contains bytes not referenced by the immutable manifest.");

        return errors.Count == 0 ? Array.Empty<PublicationValidationError>() : errors;
    }

    private static string ComputeSha256Hex(byte[] bytes)
    {
        using (SHA256 algorithm = SHA256.Create())
            return BitConverter.ToString(algorithm.ComputeHash(bytes)).Replace("-", string.Empty);
    }

    private static bool IsSha256(string? value) =>
        value is not null && value.Length == 64 && value.All(Uri.IsHexDigit);

    private static void Add(List<PublicationValidationError> errors, string code, string field, string message) =>
        errors.Add(new PublicationValidationError(code, field, message));
}
