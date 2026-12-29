using System.Security.Claims;
using System.Text.Json;
using CreatorNetwork.Contracts;
using CreatorNetwork.Profiles;
using TheSingularityWorkshop.Profiles;
using Xunit;

namespace CreatorNetwork.Profiles.Tests;

public sealed class ProfilesCreatorIdentityPublicationAdapterTests
{
    [Fact]
    public void RequiresAuthenticatedPublisherBeforeCallingResolver()
    {
        var resolver = new StubResolver(null);
        var adapter = new ProfilesCreatorIdentityPublicationAdapter(resolver);
        var unauthenticated = new ClaimsPrincipal(new ClaimsIdentity());

        Assert.Throws<ArgumentException>(() =>
            adapter.ResolveForPublication(unauthenticated, ProfileId.New()));
        Assert.False(resolver.WasCalled);
    }

    [Fact]
    public void RequiresInitializedAudienceBeforeCallingResolver()
    {
        var resolver = new StubResolver(null);
        var adapter = new ProfilesCreatorIdentityPublicationAdapter(resolver);

        Assert.Throws<ArgumentException>(() =>
            adapter.ResolveForPublication(AuthenticatedPublisher(), default));
        Assert.False(resolver.WasCalled);
    }

    [Fact]
    public void FailsClosedWhenResolverCannotProvideOneTrustedRepresentation()
    {
        var resolver = new StubResolver(null);
        var adapter = new ProfilesCreatorIdentityPublicationAdapter(resolver);

        Assert.Throws<InvalidOperationException>(() =>
            adapter.ResolveForPublication(AuthenticatedPublisher(), ProfileId.New()));
    }

    [Fact]
    public void DelegatesAudienceAndSerializesOnlyApprovedIdentityFields()
    {
        var expectedAudience = ProfileId.New();
        var expectedRepresentation = new ProfileRepresentation(
            ProfileId.New(),
            "Publisher persona",
            "avatar-not-copied",
            new Dictionary<string, object?> { ["private-email"] = "private@example.test" });
        var resolver = new StubResolver(expectedRepresentation);
        var adapter = new ProfilesCreatorIdentityPublicationAdapter(resolver);

        CreatorIdentity result = adapter.ResolveForPublication(
            AuthenticatedPublisher(),
            expectedAudience,
            "https://example.test/publisher");

        Assert.Equal(expectedAudience, resolver.ReceivedAudience);
        Assert.Equal(expectedRepresentation.Id.ToString(), result.Id);
        Assert.Equal("Publisher persona", result.DisplayName);
        Assert.Equal("https://example.test/publisher", result.ProfileUri);

        var json = JsonSerializer.Serialize(result);
        Assert.Contains(expectedRepresentation.Id.ToString(), json, StringComparison.Ordinal);
        Assert.Contains("Publisher persona", json, StringComparison.Ordinal);
        Assert.DoesNotContain("private-email", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("private@example.test", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("avatar-not-copied", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void UsesRealProfilesObserverProjectionBeforeCreatingPublicationIdentity()
    {
        var observer = ProfileId.New();
        var publisherPersona = new Profile(ProfileEntityKind.Individual, "Publisher persona")
            .SetClaim(new ProfileClaim(
                new ProfileAttributeDefinition("public-bio", typeof(string)),
                "Public creator biography"))
            .SetClaim(new ProfileClaim(
                new ProfileAttributeDefinition("private-email", typeof(string)),
                "private@example.test"))
            .SetDisclosureRule(new DisclosureRule("display-name", DisclosureScope.Public))
            .SetDisclosureRule(new DisclosureRule("public-bio", DisclosureScope.Public));

        // The host resolver's responsibility is to select this intended persona and call
        // Profiles' observer projection with the real publication audience.
        ProfileRepresentation approved = publisherPersona.RepresentTo(observer);
        Assert.Contains("public-bio", approved.Claims.Keys);
        Assert.DoesNotContain("private-email", approved.Claims.Keys);

        var adapter = new ProfilesCreatorIdentityPublicationAdapter(new StubResolver(approved));
        CreatorIdentity identity = adapter.ResolveForPublication(
            AuthenticatedPublisher(),
            observer);

        Assert.Equal(publisherPersona.Id.ToString(), identity.Id);
        Assert.Equal("Publisher persona", identity.DisplayName);

        var serialized = JsonSerializer.Serialize(identity);
        Assert.Contains("Publisher persona", serialized, StringComparison.Ordinal);
        Assert.DoesNotContain("Public creator biography", serialized, StringComparison.Ordinal);
        Assert.DoesNotContain("private@example.test", serialized, StringComparison.OrdinalIgnoreCase);
    }

    private static ClaimsPrincipal AuthenticatedPublisher() =>
        new(new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.NameIdentifier, "host-subject-1") },
            authenticationType: "test-authentication"));

    private sealed class StubResolver(ProfileRepresentation? representation)
        : ITrustedProfilesPublisherResolver
    {
        public bool WasCalled { get; private set; }
        public ProfileId ReceivedAudience { get; private set; }

        public ProfileRepresentation? ResolveApprovedRepresentation(
            ClaimsPrincipal authenticatedPublisher,
            ProfileId publicationAudience)
        {
            WasCalled = true;
            ReceivedAudience = publicationAudience;
            return representation;
        }
    }
}
