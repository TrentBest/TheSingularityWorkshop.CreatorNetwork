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
