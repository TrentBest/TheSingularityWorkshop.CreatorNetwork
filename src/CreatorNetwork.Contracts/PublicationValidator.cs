using System;
using System.Collections.Generic;
using System.Linq;

namespace CreatorNetwork.Contracts;

/// <summary>Allocation-conscious validation for untrusted channel manifests.</summary>
public static class PublicationValidator
{
    /// <summary>Validates a manifest and returns actionable errors. An empty list means valid.</summary>
    public static IReadOnlyList<PublicationValidationError> Validate(ChannelPublication? publication)
    {
        if (publication is null)
            return new[] { new PublicationValidationError("publication.required", "$", "A publication is required.") };

        List<PublicationValidationError>? errors = null;
        var contentIds = new HashSet<string>(StringComparer.Ordinal);
        if (!string.Equals(publication.Schema, ChannelPublication.CurrentSchema, StringComparison.Ordinal))
            Add(ref errors, "schema.unsupported", "schema", $"Unsupported schema '{publication.Schema}'. Expected '{ChannelPublication.CurrentSchema}'.");
        if (string.IsNullOrWhiteSpace(publication.PublicationId))
            Add(ref errors, "publication.id.required", "publicationId", "Provide a stable publication identifier.");
        if (string.IsNullOrWhiteSpace(publication.Creator.Id))
            Add(ref errors, "creator.id.required", "creator.id", "Provide a stable creator identifier independent of a hosting account.");
        if (string.IsNullOrWhiteSpace(publication.Title))
            Add(ref errors, "title.required", "title", "Provide a non-empty channel title.");
        if (publication.Revision <= 0)
            Add(ref errors, "revision.invalid", "revision", "Revision must be a positive integer.");
        if (publication.UpdatedAt.Offset != TimeSpan.Zero)
            Add(ref errors, "timestamp.not_utc", "updatedAt", "Serialize updatedAt in UTC (zero offset).");
        if (!IsVisibility(publication.Visibility))
            Add(ref errors, "visibility.invalid", "visibility", "Visibility must be public, unlisted, or private.");

        IReadOnlyList<ContentReference> content = publication.Content;
        for (int i = 0; i < content.Count; i++)
        {
            ContentReference? item = content[i];
            string field = "content[" + i.ToString(System.Globalization.CultureInfo.InvariantCulture) + "]";
            if (item is null)
            {
                Add(ref errors, "content.reference.required", field, "Remove the null content reference or provide a valid reference.");
                continue;
            }
            if (string.IsNullOrWhiteSpace(item.Id))
                Add(ref errors, "content.id.required", field + ".id", "Provide a stable content identifier.");
            else if (!contentIds.Add(item.Id))
                Add(ref errors, "content.id.duplicate", field + ".id",
                    "Content identifiers must be unique within a publication.");
            if (string.IsNullOrWhiteSpace(item.MediaType))
                Add(ref errors, "content.media_type.required", field + ".mediaType", "Provide a media type.");
            if (!IsResourceKind(item.ResourceKind))
                Add(ref errors, "content.resource_kind.invalid", field + ".resourceKind",
                    "Resource kind must be a lowercase token containing only letters, digits, dots, or hyphens.");
            bool isTypedArtifact =
                string.Equals(item.ResourceKind, ContentReference.ExperienceArtifactResourceKind, StringComparison.Ordinal) ||
                string.Equals(item.ResourceKind, ContentReference.MicroBundleArtifactResourceKind);
            if (item.Version is not null && !isTypedArtifact && !IsSafeVersion(item.Version))
                Add(ref errors, "content.version.invalid", field + ".version",
                    "Resource version must be a non-empty safe identity segment of at most 128 characters.");
            if (item.LengthBytes < 0)
                Add(ref errors, "content.length.invalid", field + ".lengthBytes", "Byte length cannot be negative.");
            if (item.Sha256 is not null && !IsSha256(item.Sha256))
                Add(ref errors, "content.sha256.invalid", field + ".sha256", "SHA-256 must contain exactly 64 hexadecimal characters.");

            if (!string.IsNullOrWhiteSpace(item.SourceUri) &&
                (!Uri.TryCreate(item.SourceUri, UriKind.Absolute, out Uri? sourceUri) ||
                 (sourceUri.Scheme != Uri.UriSchemeHttp && sourceUri.Scheme != Uri.UriSchemeHttps) ||
                 !string.IsNullOrEmpty(sourceUri.UserInfo)))
                Add(ref errors, "content.source_uri.invalid", field + ".sourceUri",
                    "Source URI must be an absolute HTTP(S) location without embedded user information.");

            if (string.Equals(item.ResourceKind, ContentReference.ExperienceArtifactResourceKind, StringComparison.Ordinal))
            {
                if (!ulong.TryParse(item.Id, System.Globalization.NumberStyles.None,
                        System.Globalization.CultureInfo.InvariantCulture, out ulong experienceId) || experienceId == 0)
                    Add(ref errors, "content.artifact_id.invalid", field + ".id",
                        "Experience artifact IDs must be non-zero unsigned integer identities.");
                ValidateImmutableArtifactLocation(item, field, ref errors, allowHashInVersion: true);
            }
            else if (string.Equals(item.ResourceKind, ContentReference.MicroBundleArtifactResourceKind, StringComparison.Ordinal))
            {
                if (!IsCanonicalMicroBundleOntology(item.Id))
                    Add(ref errors, "content.artifact_id.invalid", field + ".id",
                        "MicroBundle artifact IDs must use the canonical portable ontology string, not a repository handle or runtime slot.");
                ValidateImmutableArtifactLocation(item, field, ref errors, allowHashInVersion: false);
            }

            if (string.Equals(item.ResourceKind, ContentReference.CreatorShopCatalogResourceKind, StringComparison.Ordinal))
            {
                if (!Guid.TryParseExact(item.Id, "D", out Guid shopId) ||
                    shopId == Guid.Empty ||
                    !string.Equals(item.Id, shopId.ToString("D"), StringComparison.Ordinal))
                    Add(ref errors, "content.creator_shop_id.invalid", field + ".id",
                        "Creator shop catalog references must use the canonical non-empty Economy shop GUID.");
                if (!string.Equals(item.MediaType, ContentReference.CreatorShopCatalogMediaType, StringComparison.Ordinal))
                    Add(ref errors, "content.creator_shop_media_type.invalid", field + ".mediaType",
                        "Creator shop catalog references must use the Economy creator-shop-catalog v1 media type.");
                if (string.IsNullOrWhiteSpace(item.SourceUri))
                    Add(ref errors, "content.creator_shop_origin.required", field + ".sourceUri",
                        "A creator-selected canonical shop origin is required for discovery.");
            }
        }

        if (errors is null)
            errors = new List<PublicationValidationError>();
        errors.AddRange(PublicationEvidenceValidator.Validate(publication));
        return errors.Count == 0 ? Array.Empty<PublicationValidationError>() : errors;
    }

    private static void ValidateImmutableArtifactLocation(
        ContentReference item,
        string field,
        ref List<PublicationValidationError>? errors,
        bool allowHashInVersion)
    {
        if (item.Version is null || string.IsNullOrWhiteSpace(item.Version))
            Add(ref errors, "content.version.required", field + ".version",
                "Immutable artifact references require an exact version.");
        else if (!IsValidTypedArtifactVersion(item.Version, allowHashInVersion))
            Add(ref errors, "content.version.invalid", field + ".version",
                "Artifact version contains whitespace, controls, or characters disallowed by its owning portable identity contract.");
        if (item.Sha256 is null || !IsSha256(item.Sha256))
            Add(ref errors, "content.sha256.required", field + ".sha256",
                "Immutable artifact references require a valid SHA-256 digest.");
        if (string.IsNullOrWhiteSpace(item.SourceUri))
            Add(ref errors, "content.source_uri.required", field + ".sourceUri",
                "Immutable artifact references require an origin location hint.");
    }

    private static bool IsValidTypedArtifactVersion(string value, bool allowHash)
    {
        if (value is "." or ".." ||
            !string.Equals(value, value.Trim(), StringComparison.Ordinal))
            return false;

        foreach (char character in value)
        {
            if (char.IsWhiteSpace(character) || char.IsControl(character) ||
                character is '<' or '>' or ':' or '"' or '/' or '|' or '?' or '*' or '%' ||
                character == (char)92 ||
                (!allowHash && character == '#'))
                return false;
        }

        return value.Length > 0;
    }

    private static bool IsCanonicalMicroBundleOntology(string? value)
    {
        if (value is null || string.IsNullOrWhiteSpace(value) ||
            !string.Equals(value, value.Trim(), StringComparison.Ordinal) ||
            !string.Equals(value, value.Normalize(System.Text.NormalizationForm.FormC), StringComparison.Ordinal))
            return false;

        if (value.Any(character => char.IsWhiteSpace(character) || char.IsControl(character) ||
                                   character is '?' or '#' or '%' or (char)92))
            return false;

        return value.Split('/').All(segment =>
            segment.Length > 0 && segment is not "." and not "..");
    }

    private static bool IsSafeVersion(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > 128 || value is "." or "..")
            return false;

        for (int i = 0; i < value.Length; i++)
        {
            char c = value[i];
            if (char.IsControl(c) || c == '/' || c == (char)92)
                return false;
        }

        return true;
    }

    private static bool IsResourceKind(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > 64)
            return false;

        for (int i = 0; i < value.Length; i++)
        {
            char c = value[i];
            if (!((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c is '.' or '-'))
                return false;
        }

        return value[0] is >= 'a' and <= 'z';
    }

    private static bool IsVisibility(string value) =>
        string.Equals(value, "public", StringComparison.Ordinal) ||
        string.Equals(value, "unlisted", StringComparison.Ordinal) ||
        string.Equals(value, "private", StringComparison.Ordinal);

    private static bool IsSha256(string value)
    {
        if (value.Length != 64) return false;
        for (int i = 0; i < value.Length; i++)
        {
            char c = value[i];
            if (!((c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F')))
                return false;
        }
        return true;
    }

    private static void Add(ref List<PublicationValidationError>? errors, string code, string field, string message)
    {
        errors ??= new List<PublicationValidationError>(4);
        errors.Add(new PublicationValidationError(code, field, message));
    }
}
