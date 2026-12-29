namespace CreatorNetwork.Node;

/// <summary>
/// Resolves the authenticated requester from host-controlled request context.
/// Implementations must derive identity from validated host authentication, never from
/// request-body fields, query parameters, headers supplied as identity claims, or LLM output.
/// </summary>
public interface ITrustedMediaPlacementIdentityResolver
{
    ValueTask<string?> ResolveRequesterActorIdAsync(
        HttpContext context,
        CancellationToken cancellationToken);
}
