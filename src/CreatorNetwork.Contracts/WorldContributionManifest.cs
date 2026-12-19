using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CreatorNetwork.Contracts;

/// <summary>
/// Portable, non-executable declaration of a creator contribution intended for a destination world.
/// The creator project revision remains the source of immutable asset and edit-lineage identity;
/// this manifest adds only the world-facing category and target hint.
/// </summary>
public sealed class WorldContributionManifest
{
    public const string CurrentSchema = "creator-network.world-contribution/1";
    public const string PropKind = "prop";
    public const string SignKind = "sign";
    public const string FieldNoteKind = "field-note";
    public const string AmbientMediaKind = "ambient-media";
    public const string HabitatDecorationKind = "habitat-decoration";
    public const string PlacementCompositionKind = "placement-composition";

    public WorldContributionManifest(
        string schema,
        string contributionId,
        string kind,
        string title,
        string destinationWorldId,
        CreatorProjectRevision projectRevision)
    {
        Schema = schema ?? string.Empty;
        ContributionId = contributionId ?? string.Empty;
        Kind = kind ?? string.Empty;
        Title = title ?? string.Empty;
        DestinationWorldId = destinationWorldId ?? string.Empty;
        ProjectRevision = projectRevision ?? throw new ArgumentNullException(nameof(projectRevision));
    }

    public string Schema { get; }
    /// <summary>Stable logical identity for this contribution across immutable revisions.</summary>
    public string ContributionId { get; }
    /// <summary>One explicitly supported declarative contribution category; never an executable behavior token.</summary>
    public string Kind { get; }
    public string Title { get; }
    /// <summary>Destination hint only. It is not authorization to import or activate in that world.</summary>
    public string DestinationWorldId { get; }
    /// <summary>Exact immutable creator-owned project revision supplying assets, attribution, and lineage.</summary>
    public CreatorProjectRevision ProjectRevision { get; }
}

/// <summary>Deterministic structural validation for untrusted world-contribution manifests.</summary>
public static class WorldContributionManifestValidator
{
    public const int MaximumAssets = 64;
    public const long MaximumDeclaredAssetBytes = 64L * 1024 * 1024;

    private static readonly HashSet<string> SupportedKinds = new(StringComparer.Ordinal)
    {
        WorldContributionManifest.PropKind,
        WorldContributionManifest.SignKind,
        WorldContributionManifest.FieldNoteKind,
        WorldContributionManifest.AmbientMediaKind,
        WorldContributionManifest.HabitatDecorationKind,
        WorldContributionManifest.PlacementCompositionKind
    };

    public static IReadOnlyList<PublicationValidationError> Validate(WorldContributionManifest? manifest)
    {
        if (manifest is null)
            return new[] { new PublicationValidationError("world_contribution.required", "$", "A world contribution manifest is required.") };

        var errors = new List<PublicationValidationError>();
        if (!string.Equals(manifest.Schema, WorldContributionManifest.CurrentSchema, StringComparison.Ordinal))
            Add(errors, "world_contribution.schema.unsupported", "schema", "Unsupported world-contribution schema.");
        if (string.IsNullOrWhiteSpace(manifest.ContributionId))
            Add(errors, "world_contribution.id.required", "contributionId", "Provide a stable contribution identity.");
        if (!SupportedKinds.Contains(manifest.Kind))
            Add(errors, "world_contribution.kind.unsupported", "kind", "Contribution kind is not in the initial declarative content envelope.");
        if (string.IsNullOrWhiteSpace(manifest.Title))
            Add(errors, "world_contribution.title.required", "title", "Provide a non-empty contribution title.");
        if (string.IsNullOrWhiteSpace(manifest.DestinationWorldId))
            Add(errors, "world_contribution.destination.required", "destinationWorldId", "Provide a destination-world hint.");

        IReadOnlyList<PublicationValidationError> projectErrors =
            CreatorProjectRevisionValidator.Validate(manifest.ProjectRevision);
        errors.AddRange(projectErrors.Select(error =>
            new PublicationValidationError("world_contribution." + error.Code, "projectRevision." + error.Field, error.Message)));

        if (manifest.ProjectRevision.Assets.Count > MaximumAssets)
            Add(errors, "world_contribution.assets.too_many", "projectRevision.assets",
                "A contribution cannot reference more than " + MaximumAssets.ToString(CultureInfo.InvariantCulture) + " assets.");

        long totalBytes = 0;
        for (int index = 0; index < manifest.ProjectRevision.Assets.Count; index++)
        {
            ContentReference? asset = manifest.ProjectRevision.Assets[index];
            string field = "projectRevision.assets[" + index.ToString(CultureInfo.InvariantCulture) + "]";
            if (asset is null)
                continue;

            // World contributions are declarative: only content references are accepted.
            // Resource-kind tokens that imply code or runtime behavior are deliberately excluded.
            if (!string.Equals(asset.ResourceKind, ContentReference.MediaResourceKind, StringComparison.Ordinal) &&
                !string.Equals(asset.ResourceKind, ContentReference.TypedResourceKind, StringComparison.Ordinal))
                Add(errors, "world_contribution.asset.kind_unsupported", field + ".resourceKind",
                    "Only media and typed-resource references are accepted; executable/runtime resources are not part of this contract.");

            if (!asset.LengthBytes.HasValue || asset.LengthBytes.Value < 0)
                Add(errors, "world_contribution.asset.length.required", field + ".lengthBytes",
                    "Each contribution asset must declare a non-negative byte length.");
            else if (asset.LengthBytes.Value > MaximumDeclaredAssetBytes - totalBytes)
                Add(errors, "world_contribution.asset.budget.exceeded", field + ".lengthBytes",
                    "The contribution exceeds the aggregate declared asset budget.");
            else
                totalBytes += asset.LengthBytes.Value;

            if (asset.Sha256 is null || !IsSha256(asset.Sha256))
                Add(errors, "world_contribution.asset.digest.required", field + ".sha256",
                    "Each contribution asset must carry a valid SHA-256 digest.");
        }

        return errors.Count == 0 ? Array.Empty<PublicationValidationError>() : errors;
    }

    private static bool IsSha256(string value)
    {
        if (value.Length != 64)
            return false;
        foreach (char character in value)
            if (!((character >= '0' && character <= '9') || (character >= 'a' && character <= 'f') ||
                  (character >= 'A' && character <= 'F')))
                return false;
        return true;
    }

    private static void Add(List<PublicationValidationError> errors, string code, string field, string message) =>
        errors.Add(new PublicationValidationError(code, field, message));
}
