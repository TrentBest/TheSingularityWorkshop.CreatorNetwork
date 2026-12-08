using CreatorNetwork.Contracts;

namespace CreatorNetwork.Node;

/// <summary>
/// Verifies that local publication references resolve to finalized bytes before a manifest is committed.
/// External SourceUri values remain untrusted location hints and are not fetched by this validator.
/// </summary>
public static class PublicationAssetBindingValidator
{
    public static async Task<IReadOnlyList<PublicationValidationError>> ValidateAsync(
        ChannelPublication publication,
        FileMediaStore mediaStore,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(publication);
        ArgumentNullException.ThrowIfNull(mediaStore);

        List<PublicationValidationError>? errors = null;
        for (int index = 0; index < publication.Content.Count; index++)
        {
            ContentReference reference = publication.Content[index];

            // An explicit source URI denotes an externally hosted reference. It is not fetched here;
            // remote import needs its own origin, redirect, SSRF, and authorization policy.
            if (!string.IsNullOrWhiteSpace(reference.SourceUri))
                continue;

            string field = "content[" + index.ToString(System.Globalization.CultureInfo.InvariantCulture) + "]";
            MediaAssetDescriptor? descriptor = await mediaStore
                .GetDescriptorAsync(reference.Id, cancellationToken)
                .ConfigureAwait(false);

            if (descriptor is null)
            {
                Add(ref errors, "content.asset_not_found", field + ".id",
                    $"Local content asset '{reference.Id}' has not been finalized by this provider.");
                continue;
            }

            if (!reference.LengthBytes.HasValue || string.IsNullOrWhiteSpace(reference.Sha256))
            {
                Add(ref errors, "content.integrity_required", field,
                    "A local asset reference must include the finalized byte length and SHA-256 digest.");
                continue;
            }

            if (!string.Equals(reference.MediaType, descriptor.MediaType, StringComparison.OrdinalIgnoreCase) ||
                reference.LengthBytes.Value != descriptor.LengthBytes ||
                !string.Equals(reference.Sha256, descriptor.Sha256, StringComparison.OrdinalIgnoreCase))
            {
                Add(ref errors, "content.asset_mismatch", field,
                    "The content reference media type, byte length, and SHA-256 must match the finalized asset descriptor.");
            }
        }

        return errors is null ? Array.Empty<PublicationValidationError>() : errors;
    }

    private static void Add(
        ref List<PublicationValidationError>? errors,
        string code,
        string field,
        string message)
    {
        errors ??= new List<PublicationValidationError>(2);
        errors.Add(new PublicationValidationError(code, field, message));
    }
}
