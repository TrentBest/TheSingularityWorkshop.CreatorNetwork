using System;
using System.Linq;

namespace CreatorNetwork.Contracts;

/// <summary>
/// Results of comparing a requested use with one rights-holder declaration.
/// A successful result means only that the request falls within the declaration's stated scope.
/// It is not identity verification, legal review, or host authorization.
/// </summary>
public enum RightsDeclarationEvaluationResult
{
    WithinDeclaredScope = 0,
    DeclarationRequired,
    DeclarationInvalid,
    DeclarationNotActive,
    ResourceContextRequired,
    ResourceMismatch,
    ActionNotSupported,
    ActionNotGranted,
    AudienceScopeRequired,
    AudienceScopeNotDeclared,
    AudienceScopeMismatch,
    TerritoryContextRequired,
    TerritoryNotDeclared,
    TerritoryMismatch,
    NotYetEffective,
    Expired,
    EvaluationTimeNotUtc
}

/// <summary>
/// Performs a conservative, deterministic scope comparison for a rights declaration.
/// The host supplies the requested use context and remains responsible for identity,
/// rights-holder authority, legal assessment, and the final authorization decision.
/// </summary>
public static class RightsDeclarationEvaluator
{
    /// <summary>
    /// Checks whether one exact resource/action/audience/territory request falls within the
    /// declaration at the supplied UTC instant. Audience identifiers and territory expressions
    /// are opaque host/agreement-defined values and are compared ordinally; no wildcard or
    /// geographic inference is performed.
    /// </summary>
    public static RightsDeclarationEvaluationResult Evaluate(
        RightsDeclaration? declaration,
        string? resourceId,
        RightsAction requestedAction,
        string? audienceScope,
        string? territory,
        DateTimeOffset evaluatedAt)
    {
        if (declaration is null)
            return RightsDeclarationEvaluationResult.DeclarationRequired;

        if (RightsDeclarationValidator.Validate(declaration).Count != 0)
            return RightsDeclarationEvaluationResult.DeclarationInvalid;

        if (evaluatedAt.Offset != TimeSpan.Zero)
            return RightsDeclarationEvaluationResult.EvaluationTimeNotUtc;

        if (!Enum.IsDefined(typeof(RightsAction), requestedAction))
            return RightsDeclarationEvaluationResult.ActionNotSupported;

        if (declaration.Status != RightsDeclarationStatus.Asserted)
            return RightsDeclarationEvaluationResult.DeclarationNotActive;

        if (string.IsNullOrWhiteSpace(resourceId))
            return RightsDeclarationEvaluationResult.ResourceContextRequired;

        if (!string.Equals(declaration.ResourceId, resourceId, StringComparison.Ordinal))
            return RightsDeclarationEvaluationResult.ResourceMismatch;

        if (!declaration.GrantedActions.Contains(requestedAction))
            return RightsDeclarationEvaluationResult.ActionNotGranted;

        if (string.IsNullOrWhiteSpace(audienceScope))
            return RightsDeclarationEvaluationResult.AudienceScopeRequired;

        if (string.IsNullOrWhiteSpace(declaration.AudienceScope))
            return RightsDeclarationEvaluationResult.AudienceScopeNotDeclared;

        if (!string.Equals(declaration.AudienceScope, audienceScope, StringComparison.Ordinal))
            return RightsDeclarationEvaluationResult.AudienceScopeMismatch;

        bool declarationHasTerritory = !string.IsNullOrWhiteSpace(declaration.Territory);
        bool requestHasTerritory = !string.IsNullOrWhiteSpace(territory);
        if (declarationHasTerritory && !requestHasTerritory)
            return RightsDeclarationEvaluationResult.TerritoryContextRequired;
        if (!declarationHasTerritory && requestHasTerritory)
            return RightsDeclarationEvaluationResult.TerritoryNotDeclared;
        if (declarationHasTerritory &&
            !string.Equals(declaration.Territory, territory, StringComparison.Ordinal))
            return RightsDeclarationEvaluationResult.TerritoryMismatch;

        if (declaration.ValidFrom.HasValue && evaluatedAt < declaration.ValidFrom.Value)
            return RightsDeclarationEvaluationResult.NotYetEffective;

        if (declaration.ValidUntil.HasValue && evaluatedAt >= declaration.ValidUntil.Value)
            return RightsDeclarationEvaluationResult.Expired;

        return RightsDeclarationEvaluationResult.WithinDeclaredScope;
    }
}
