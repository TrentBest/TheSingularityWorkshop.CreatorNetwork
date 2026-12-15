using System;
using System.Globalization;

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
    public const string CreatorShopCatalogResourceKind = "creator-shop-catalog";
    public const string CreatorShopCatalogMediaType = "application/vnd.singularityworkshop.economy.creator-shop-catalog.v1+json";
    public const string ExperienceArtifactMediaType = "application/vnd.singularityworkshop.experience-artifact+json";
    public const string MicroBundleArtifactMediaType = "application/vnd.singularityworkshop.microbundle-artifact";

    /// <summary>Creates a reference to one immutable Experience artifact using its owning domain identity.</summary>
    public static ContentReference ForExperienceArtifact(
        ulong experienceId,
        string version,
        string sha256,
        string sourceUri,
        long? lengthBytes = null)
    {
        if (experienceId == 0)
            throw new ArgumentOutOfRangeException(nameof(experienceId));

        return new ContentReference(
            experienceId.ToString(CultureInfo.InvariantCulture),
            ExperienceArtifactMediaType,
            lengthBytes,
            sha256,
            sourceUri,
            ExperienceArtifactResourceKind,
            version);
    }

    /// <summary>Creates a reference to one immutable MicroBundle artifact using its owning domain identity.</summary>
    public static ContentReference ForMicroBundleArtifact(
        ulong bundleId,
        string version,
        string sha256,
        string sourceUri,
        long? lengthBytes = null)
    {
        if (bundleId == 0)
            throw new ArgumentOutOfRangeException(nameof(bundleId));

        return new ContentReference(
            bundleId.ToString(CultureInfo.InvariantCulture),
            MicroBundleArtifactMediaType,
            lengthBytes,
            sha256,
            sourceUri,
            MicroBundleArtifactResourceKind,
            version);
    }

    /// <summary>
    /// Creates an optional discovery pointer to an Economy-owned creator shop catalog.
    /// The shop ID remains the Economy identity; the origin URI is only an untrusted location hint.
    /// This reference does not copy the catalog or imply checkout, stock, payment, or fulfillment capability.
    /// </summary>
    public static ContentReference ForCreatorShopCatalog(Guid shopId, string canonicalOriginUri)
    {
        if (shopId == Guid.Empty)
            throw new ArgumentOutOfRangeException(nameof(shopId));
        if (string.IsNullOrWhiteSpace(canonicalOriginUri))
            throw new ArgumentException("A creator-selected shop origin URI is required.", nameof(canonicalOriginUri));

        return new ContentReference(
            shopId.ToString("D"),
            CreatorShopCatalogMediaType,
            sourceUri: canonicalOriginUri,
            resourceKind: CreatorShopCatalogResourceKind);
    }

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
