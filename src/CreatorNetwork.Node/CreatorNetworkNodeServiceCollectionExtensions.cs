using System.Text.Json;
using CreatorNetwork.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace CreatorNetwork.Node;

/// <summary>
/// Reusable service composition for a Creator Network node. Storage is deliberately
/// independent from host identity so an embedding host can supply its own trusted policies.
/// </summary>
public static class CreatorNetworkNodeServiceCollectionExtensions
{
    /// <summary>Registers the file-backed prototype stores used by the standalone node.</summary>
    public static IServiceCollection AddCreatorNetworkNodeStorage(
        this IServiceCollection services,
        string dataDirectory,
        JsonSerializerOptions jsonOptions)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(dataDirectory);
        ArgumentNullException.ThrowIfNull(jsonOptions);

        services.AddSingleton(new FilePublicationStore(dataDirectory, jsonOptions));
        services.AddSingleton(new FileMediaStore(Path.Combine(dataDirectory, "media")));
        return services;
    }

    /// <summary>Registers the host-owned durable placement usage evidence sink.</summary>
    public static IServiceCollection AddCreatorNetworkUsageEvidence<TSink>(this IServiceCollection services)
        where TSink : class, IMediaPlacementUsageEvidenceSink
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddSingleton<IMediaPlacementUsageEvidenceSink, TSink>();
        return services;
    }

    /// <summary>Registers the host-owned creator identity and publication ownership check for usage history.</summary>
    public static IServiceCollection AddCreatorNetworkUsageHistoryAuthorization<TAuthority>(this IServiceCollection services)
        where TAuthority : class, ICreatorMediaPlacementUsageHistoryAuthority
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddSingleton<ICreatorMediaPlacementUsageHistoryAuthority, TAuthority>();
        return services;
    }

    /// <summary>Registers a host-owned placement usage history reader.</summary>
    public static IServiceCollection AddCreatorNetworkUsageEvidenceReader<TReader>(this IServiceCollection services)
        where TReader : class, IMediaPlacementUsageEvidenceReader
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddSingleton<IMediaPlacementUsageEvidenceReader, TReader>();
        return services;
    }

    /// <summary>
    /// Registers the local append-only placement evidence journal. The host must still authorize
    /// creator-facing reads and define retention, backup, and export policy.
    /// </summary>
    public static IServiceCollection AddCreatorNetworkFileUsageEvidence(
        this IServiceCollection services,
        string dataDirectory)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(dataDirectory);

        services.AddSingleton(new FileMediaPlacementUsageEvidenceSink(dataDirectory));
        services.AddSingleton<IMediaPlacementUsageEvidenceSink>(provider =>
            provider.GetRequiredService<FileMediaPlacementUsageEvidenceSink>());
        services.AddSingleton<IMediaPlacementUsageEvidenceReader>(provider =>
            provider.GetRequiredService<FileMediaPlacementUsageEvidenceSink>());
        return services;
    }

    /// <summary>
    /// Registers the three host-owned security boundaries required for placement delivery:
    /// ordinary resource access, placement requester/rights-holder authority, and authenticated
    /// requester identity resolution. None may be inferred from the loopback development policy.
    /// </summary>
    public static IServiceCollection AddCreatorNetworkHostAuthorization<
        TAccessPolicy,
        TPlacementAuthority,
        TPlacementIdentityResolver>(this IServiceCollection services)
        where TAccessPolicy : class, ICreatorNetworkAccessPolicy
        where TPlacementAuthority : class, IMediaPlacementAuthority
        where TPlacementIdentityResolver : class, ITrustedMediaPlacementIdentityResolver
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddSingleton<ICreatorNetworkAccessPolicy, TAccessPolicy>();
        services.AddSingleton<IMediaPlacementAuthority, TPlacementAuthority>();
        services.AddSingleton<ITrustedMediaPlacementIdentityResolver, TPlacementIdentityResolver>();
        return services;
    }
}
