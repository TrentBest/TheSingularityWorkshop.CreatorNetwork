namespace CreatorNetwork.Contracts;

/// <summary>
/// Provider-neutral reference to one published resource. Identity/version/digest are
/// independent of the current delivery URI; the URI is only an untrusted location hint.
/// </summary>
public sealed class ContentReference
{
    public const string MediaResourceKind = "media";
    public const string ExperienceArtifactResourceKind = "experience-artifact";
    public const string MicroBundleArtifactResourceKind = "microbundle-artifact";
    public const string TypedResourceKind = "typed-resource";

    /// <summary>Creates a reference to one logical resource.</summary>
    public ContentReference(
        string id,
        string mediaType,
        long? lengthBytes = null,
        string? sha256 = null,
        string? sourceUri = null,
        string resourceKind = MediaResourceKind,
        string? version = null)
    {
        Id = id ?? string.Empty;
        MediaType = mediaType ?? string.Empty;
        LengthBytes = lengthBytes;
        Sha256 = sha256;
        SourceUri = sourceUri;
        ResourceKind = resourceKind ?? string.Empty;
        Version = version;
    }

    /// <summary>Stable opaque semantic resource identifier, independent of delivery location.</summary>
    public string Id { get; }

    /// <summary>Content type of the referenced representation.</summary>
    public string MediaType { get; }

    /// <summary>Optional known byte length.</summary>
    public long? LengthBytes { get; }

    /// <summary>Optional lowercase or uppercase hexadecimal SHA-256 digest of exact bytes.</summary>
    public string? Sha256 { get; }

    /// <summary>Optional untrusted delivery location hint; never identity, authorization, or permission.</summary>
    public string? SourceUri { get; }

    /// <summary>
    /// Open resource-kind token. Known values include media, experience-artifact,
    /// microbundle-artifact, and typed-resource; new domains can add values without
    /// forcing every consumer to understand or execute them.
    /// </summary>
    public string ResourceKind { get; }

    /// <summary>Exact immutable resource version when the resource domain defines one.</summary>
    public string? Version { get; }
}
