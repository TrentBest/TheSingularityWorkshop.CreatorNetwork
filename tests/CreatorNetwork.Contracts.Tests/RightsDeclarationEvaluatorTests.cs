using System;
using CreatorNetwork.Contracts;
using Xunit;

namespace CreatorNetwork.Contracts.Tests;

public sealed class RightsDeclarationEvaluatorTests
{
    private static readonly DateTimeOffset ValidFrom = new(2030, 1, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset ValidUntil = new(2031, 1, 1, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void ExactResourceActionAudienceTerritoryAndTimeFallWithinDeclaredScope()
    {
        var declaration = Create();

        var result = RightsDeclarationEvaluator.Evaluate(
            declaration, "content:asset:one", RightsAction.Display,
            "audience:private", "territory:US", ValidFrom);

        Assert.Equal(RightsDeclarationEvaluationResult.WithinDeclaredScope, result);
    }

    [Fact]
    public void UnlistedActionIsNotInferredFromAnotherGrant()
    {
        var declaration = Create(actions: new[] { RightsAction.Display });

        Assert.Equal(RightsDeclarationEvaluationResult.ActionNotGranted,
            Evaluate(declaration, RightsAction.Download));
    }

    [Fact]
    public void DifferentResourceIdentityIsRejected()
    {
        var result = RightsDeclarationEvaluator.Evaluate(
            Create(), "content:another-asset", RightsAction.Display,
            "audience:private", "territory:US", ValidFrom);

        Assert.Equal(RightsDeclarationEvaluationResult.ResourceMismatch, result);
    }

    [Fact]
    public void AudienceScopeMustMatchExactly()
    {
        var result = RightsDeclarationEvaluator.Evaluate(
            Create(), "content:asset:one", RightsAction.Display,
            "audience:public", "territory:US", ValidFrom);

        Assert.Equal(RightsDeclarationEvaluationResult.AudienceScopeMismatch, result);
    }

    [Fact]
    public void AudienceScopeMustBeDeclaredAndSupplied()
    {
        Assert.Equal(RightsDeclarationEvaluationResult.AudienceScopeRequired,
            RightsDeclarationEvaluator.Evaluate(
                Create(), "content:asset:one", RightsAction.Display,
                null, "territory:US", ValidFrom));

        Assert.Equal(RightsDeclarationEvaluationResult.AudienceScopeNotDeclared,
            RightsDeclarationEvaluator.Evaluate(
                Create(audienceScope: null), "content:asset:one", RightsAction.Display,
                "audience:private", "territory:US", ValidFrom));
    }

    [Fact]
    public void TerritoryContextMustBeExplicitWhenEitherSideScopesIt()
    {
        Assert.Equal(RightsDeclarationEvaluationResult.TerritoryContextRequired,
            RightsDeclarationEvaluator.Evaluate(
                Create(), "content:asset:one", RightsAction.Display,
                "audience:private", null, ValidFrom));

        Assert.Equal(RightsDeclarationEvaluationResult.TerritoryNotDeclared,
            RightsDeclarationEvaluator.Evaluate(
                Create(territory: null), "content:asset:one", RightsAction.Display,
                "audience:private", "territory:US", ValidFrom));

        Assert.Equal(RightsDeclarationEvaluationResult.TerritoryMismatch,
            RightsDeclarationEvaluator.Evaluate(
                Create(), "content:asset:one", RightsAction.Display,
                "audience:private", "territory:CA", ValidFrom));
    }

    [Theory]
    [InlineData(RightsDeclarationStatus.Disputed)]
    [InlineData(RightsDeclarationStatus.Withdrawn)]
    public void DisputedOrWithdrawnDeclarationIsNotActive(RightsDeclarationStatus status)
    {
        Assert.Equal(RightsDeclarationEvaluationResult.DeclarationNotActive,
            Evaluate(Create(status: status), RightsAction.Display));
    }

    [Fact]
    public void ValidityWindowHasInclusiveStartAndExclusiveEnd()
    {
        Assert.Equal(RightsDeclarationEvaluationResult.WithinDeclaredScope,
            Evaluate(Create(), RightsAction.Display, ValidFrom));

        Assert.Equal(RightsDeclarationEvaluationResult.Expired,
            Evaluate(Create(), RightsAction.Display, ValidUntil));

        Assert.Equal(RightsDeclarationEvaluationResult.NotYetEffective,
            Evaluate(Create(), RightsAction.Display, ValidFrom.AddTicks(-1)));
    }

    [Fact]
    public void InvalidDeclarationAndNonUtcEvaluationTimeAreRejected()
    {
        Assert.Equal(RightsDeclarationEvaluationResult.DeclarationInvalid,
            Evaluate(Create(actions: Array.Empty<RightsAction>()), RightsAction.Display));

        Assert.Equal(RightsDeclarationEvaluationResult.EvaluationTimeNotUtc,
            RightsDeclarationEvaluator.Evaluate(
                Create(), "content:asset:one", RightsAction.Display,
                "audience:private", "territory:US",
                new DateTimeOffset(2030, 1, 1, 0, 0, 0, TimeSpan.FromHours(-8))));
    }

    [Fact]
    public void MissingDeclarationAndMissingResourceContextAreRejected()
    {
        Assert.Equal(RightsDeclarationEvaluationResult.DeclarationRequired,
            RightsDeclarationEvaluator.Evaluate(
                null, "content:asset:one", RightsAction.Display,
                "audience:private", "territory:US", ValidFrom));

        Assert.Equal(RightsDeclarationEvaluationResult.ResourceContextRequired,
            RightsDeclarationEvaluator.Evaluate(
                Create(), null, RightsAction.Display,
                "audience:private", "territory:US", ValidFrom));
    }

    private static RightsDeclarationEvaluationResult Evaluate(
        RightsDeclaration declaration,
        RightsAction action,
        DateTimeOffset? at = null) =>
        RightsDeclarationEvaluator.Evaluate(
            declaration, "content:asset:one", action,
            "audience:private", "territory:US", at ?? ValidFrom);

    private static RightsDeclaration Create(
        RightsAction[]? actions = null,
        RightsDeclarationStatus status = RightsDeclarationStatus.Asserted,
        string? audienceScope = "audience:private",
        string? territory = "territory:US") =>
        new(
            "rights:declaration:one",
            "content:asset:one",
            "rights-holder:creator",
            actions ?? new[] { RightsAction.Host, RightsAction.Display },
            status,
            audienceScope: audienceScope,
            territory: territory,
            validFrom: ValidFrom,
            validUntil: ValidUntil);
}
