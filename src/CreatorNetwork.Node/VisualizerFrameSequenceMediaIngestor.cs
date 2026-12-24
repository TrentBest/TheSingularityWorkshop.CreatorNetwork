using System.Security.Cryptography;
using System.Text.Json;
using CreatorNetwork.Contracts;

namespace CreatorNetwork.Node;

/// <summary>
/// Stores a validated Visualize frame-sequence manifest and its exact ordered SVG bytes
/// in the existing immutable FileMediaStore, then independently reads every asset back.
/// </summary>
/// <remarks>
/// This adapter does not create a project revision, grant rights, accept review, or publish.
/// The caller must commit returned references through the existing owner-scoped project repository.
/// </remarks>
public sealed class VisualizerFrameSequenceMediaIngestor
{
    public const string ManifestMediaType = "application/vnd.singularityworkshop.visualize.frame-sequence.v1+json";

    private readonly FileMediaStore _store;

    public VisualizerFrameSequenceMediaIngestor(FileMediaStore store) =>
        _store = store ?? throw new ArgumentNullException(nameof(store));

    /// <summary>
    /// Validates the package and finalized manifest, stores the manifest and each exact frame,
    /// and returns references only after independent read-back verification succeeds.
    /// Repeating the same namespace/sequence/content is idempotent.
    /// </summary>
    public async Task<IReadOnlyList<ContentReference>> IngestAsync(
        string assetNamespace,
        VisualizerFrameSequencePackage package,
        byte[] finalizedManifestBytes,
        IReadOnlyList<byte[]> frameBytes,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(assetNamespace);
        if (assetNamespace.Length > 80 || assetNamespace.Any(char.IsControl))
            throw new ArgumentException("Asset namespace must be at most 80 characters and contain no control characters.", nameof(assetNamespace));
        ArgumentNullException.ThrowIfNull(package);
        ArgumentNullException.ThrowIfNull(finalizedManifestBytes);
        ArgumentNullException.ThrowIfNull(frameBytes);

        IReadOnlyList<PublicationValidationError> errors =
            VisualizerFrameSequencePackageValidator.Validate(package, frameBytes);
        if (errors.Count != 0)
            throw new VisualizerFrameSequencePackageValidationException(errors);

        ValidateFinalManifest(package, finalizedManifestBytes);

        string prefix = assetNamespace + ":" + package.SequenceId + ":";
        if (prefix.Length + 16 > 256)
            throw new ArgumentException("The combined namespace and sequence identity is too long for CreatorNetwork asset IDs.", nameof(assetNamespace));

        var references = new List<ContentReference>(frameBytes.Count + 1);
        string manifestId = prefix + "manifest";
        MediaAssetDescriptor manifest = await StoreAndVerifyAsync(
            manifestId, ManifestMediaType, finalizedManifestBytes, cancellationToken).ConfigureAwait(false);
        references.Add(ToReference(manifest, package.SequenceSha256));

        for (int i = 0; i < frameBytes.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            string assetId = prefix + "frame-" + i.ToString("D6", System.Globalization.CultureInfo.InvariantCulture);
            MediaAssetDescriptor descriptor = await StoreAndVerifyAsync(
                assetId, VisualizerFrameSequencePackage.SvgMediaType, frameBytes[i], cancellationToken).ConfigureAwait(false);
            references.Add(ToReference(descriptor, package.SequenceSha256));
        }

        return Array.AsReadOnly(references.ToArray());
    }

    private async Task<MediaAssetDescriptor> StoreAndVerifyAsync(
        string assetId,
        string mediaType,
        byte[] expectedBytes,
        CancellationToken cancellationToken)
    {
        string expectedDigest = Hash(expectedBytes);
        MediaAssetDescriptor? descriptor = await _store.GetDescriptorAsync(assetId, cancellationToken).ConfigureAwait(false);
        if (descriptor is null)
        {
            try
            {
                descriptor = await _store.PutAsync(
                    assetId, mediaType, new MemoryStream(expectedBytes, writable: false),
                    expectedBytes.LongLength, expectedDigest, cancellationToken).ConfigureAwait(false);
            }
            catch (MediaAssetAlreadyExistsException)
            {
                descriptor = await _store.GetDescriptorAsync(assetId, cancellationToken).ConfigureAwait(false);
                if (descriptor is null)
                    throw;
            }
        }

        if (!string.Equals(descriptor.AssetId, assetId, StringComparison.Ordinal) ||
            !string.Equals(descriptor.MediaType, mediaType, StringComparison.Ordinal) ||
            descriptor.LengthBytes != expectedBytes.LongLength ||
            !FixedTimeEquals(descriptor.Sha256, expectedDigest))
            throw new InvalidDataException($"Existing CreatorNetwork asset '{assetId}' conflicts with the requested immutable frame-sequence content.");

        await using FileStream? stored = _store.OpenRead(assetId);
        if (stored is null)
            throw new InvalidDataException($"CreatorNetwork asset '{assetId}' has a descriptor but no readable content.");

        using var readBack = new MemoryStream();
        await stored.CopyToAsync(readBack, cancellationToken).ConfigureAwait(false);
        byte[] actualBytes = readBack.ToArray();
        if (actualBytes.LongLength != descriptor.LengthBytes ||
            !FixedTimeEquals(Hash(actualBytes), descriptor.Sha256) ||
            !actualBytes.AsSpan().SequenceEqual(expectedBytes))
            throw new InvalidDataException($"CreatorNetwork asset '{assetId}' failed independent read-back verification.");

        return descriptor;
    }

    private static ContentReference ToReference(MediaAssetDescriptor descriptor, string sequenceSha256) =>
        new(
            descriptor.AssetId,
            descriptor.MediaType,
            descriptor.LengthBytes,
            descriptor.Sha256,
            sourceUri: null,
            resourceKind: ContentReference.MediaResourceKind,
            version: sequenceSha256);

    private static void ValidateFinalManifest(VisualizerFrameSequencePackage package, byte[] manifestBytes)
    {
        using JsonDocument document = JsonDocument.Parse(manifestBytes);
        using JsonDocument unsignedDocument = JsonDocument.Parse(package.UnsignedManifestBytes);
        JsonElement root = document.RootElement;
        JsonElement unsignedRoot = unsignedDocument.RootElement;
        ValidateSignedManifestIsExactUnsignedManifest(package, root, unsignedRoot);
        RequireString(root, "schema", VisualizerFrameSequencePackage.VisualizeManifestSchema);
        RequireString(root, "sequenceId", package.SequenceId);
        RequireString(root, "representation", VisualizerFrameSequencePackage.AnimaticRepresentation);
        RequireString(root, "sequenceSha256", package.SequenceSha256);
        RequireNumber(root, "width", package.Width);
        RequireNumber(root, "height", package.Height);
        RequireString(root, "sourceSceneId", package.SourceSceneId);
        RequireString(root, "sourceSessionId", package.SourceSessionId);
        RequireString(root, "sourceRevision", package.SourceRevision);
        RequireString(root, "rendererRevision", package.RendererRevision);
        RequireString(root, "backendName", package.BackendName);
        RequireString(root, "backendApi", package.BackendApi);

        if (!root.TryGetProperty("frames", out JsonElement frames) ||
            frames.ValueKind != JsonValueKind.Array || frames.GetArrayLength() != package.Frames.Count)
            throw new InvalidDataException("Finalized manifest frame list does not match the validated package.");

        for (int i = 0; i < package.Frames.Count; i++)
        {
            JsonElement frame = frames[i];
            VisualizerFrameSequenceFrameDescriptor expected = package.Frames[i];
            RequireNumber(frame, "frameIndex", expected.FrameIndex);
            RequireNumber(frame, "presentationTimestampTicks", expected.PresentationTimestampTicks);
            RequireNumber(frame, "durationTicks", expected.DurationTicks);
            RequireString(frame, "mediaType", expected.MediaType);
            RequireNumber(frame, "byteLength", expected.ByteLength);
            RequireString(frame, "sha256", expected.Sha256);
        }
    }

    private static void ValidateSignedManifestIsExactUnsignedManifest(
        VisualizerFrameSequencePackage package,
        JsonElement signed,
        JsonElement unsigned)
    {
        if (signed.ValueKind != JsonValueKind.Object || unsigned.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException("Visualize manifests must be JSON objects.");

        JsonProperty[] signedProperties = signed.EnumerateObject().ToArray();
        JsonProperty[] unsignedProperties = unsigned.EnumerateObject().ToArray();
        if (signedProperties.Length != unsignedProperties.Length)
            throw new InvalidDataException("Finalized manifest has a different property set from the exact unsigned manifest.");

        bool foundDigest = false;
        for (int i = 0; i < signedProperties.Length; i++)
        {
            JsonProperty finalProperty = signedProperties[i];
            JsonProperty unsignedProperty = unsignedProperties[i];
            if (!string.Equals(finalProperty.Name, unsignedProperty.Name, StringComparison.Ordinal))
                throw new InvalidDataException("Finalized manifest property order or names differ from the exact unsigned manifest.");

            if (string.Equals(finalProperty.Name, "sequenceSha256", StringComparison.Ordinal))
            {
                foundDigest = true;
                if (unsignedProperty.Value.ValueKind != JsonValueKind.String ||
                    !string.Equals(unsignedProperty.Value.GetString(), string.Empty, StringComparison.Ordinal) ||
                    finalProperty.Value.ValueKind != JsonValueKind.String ||
                    !string.Equals(finalProperty.Value.GetString(), package.SequenceSha256, StringComparison.Ordinal))
                    throw new InvalidDataException("Finalized manifest sequence digest is not the exact digest derived from the unsigned manifest.");
                continue;
            }

            if (!string.Equals(finalProperty.Value.GetRawText(), unsignedProperty.Value.GetRawText(), StringComparison.Ordinal))
                throw new InvalidDataException($"Finalized manifest property '{finalProperty.Name}' differs from the exact unsigned manifest.");
        }

        if (!foundDigest)
            throw new InvalidDataException("Finalized manifest does not contain the sequence digest property.");
    }

    private static void RequireString(JsonElement element, string name, string expected)
    {
        if (!element.TryGetProperty(name, out JsonElement value) ||
            value.ValueKind != JsonValueKind.String ||
            !string.Equals(value.GetString(), expected, StringComparison.Ordinal))
            throw new InvalidDataException($"Finalized Visualize manifest property '{name}' does not match the validated package.");
    }

    private static void RequireNumber(JsonElement element, string name, long expected)
    {
        if (!element.TryGetProperty(name, out JsonElement value) ||
            !value.TryGetInt64(out long actual) || actual != expected)
            throw new InvalidDataException($"Finalized Visualize manifest property '{name}' does not match the validated package.");
    }

    private static string Hash(byte[] bytes) =>
        Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();

    private static bool FixedTimeEquals(string left, string right)
    {
        if (left.Length != right.Length) return false;
        return CryptographicOperations.FixedTimeEquals(
            System.Text.Encoding.ASCII.GetBytes(left),
            System.Text.Encoding.ASCII.GetBytes(right));
    }
}

/// <summary>Thrown when a frame-sequence package fails its structural or digest validation.</summary>
public sealed class VisualizerFrameSequencePackageValidationException : Exception
{
    public VisualizerFrameSequencePackageValidationException(IReadOnlyList<PublicationValidationError> errors)
        : base("The Visualize frame-sequence package failed CreatorNetwork validation.") =>
        Errors = Array.AsReadOnly(errors.ToArray());

    public IReadOnlyList<PublicationValidationError> Errors { get; }
}