using System.Net;
using System.Net.Http.Json;
using CreatorNetwork.Contracts;
using CreatorNetwork.Node;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace CreatorNetwork.Contracts.Tests;

public sealed class PublicationHistoryTests
{
    [Fact]
    public async Task PublicationHistory_PreservesEvidenceAcrossPersistenceAndHistoricalReads()
    {
        string directory = Path.Combine(Path.GetTempPath(), "creator-network-history-tests", Guid.NewGuid().ToString("N"));
        const string route = "/v1/channels/publication%3Ahistory";

        try
        {
            using (var firstFactory = CreateFactory(directory))
            using (HttpClient firstClient = firstFactory.CreateClient())
            {
                using var create = new HttpRequestMessage(HttpMethod.Put, route)
                {
                    Content = JsonContent.Create(CreatePublication(1, "Revision one"))
                };
                create.Headers.TryAddWithoutValidation("If-None-Match", "*");
                using HttpResponseMessage created = await firstClient.SendAsync(create);
                Assert.Equal(HttpStatusCode.NoContent, created.StatusCode);
                string firstETag = created.Headers.ETag!.ToString();

                using var update = new HttpRequestMessage(HttpMethod.Put, route)
                {
                    Content = JsonContent.Create(CreatePublication(2, "Revision two"))
                };
                update.Headers.TryAddWithoutValidation("If-Match", firstETag);
                using HttpResponseMessage updated = await firstClient.SendAsync(update);
                Assert.Equal(HttpStatusCode.NoContent, updated.StatusCode);

                using HttpResponseMessage currentResponse = await firstClient.GetAsync(route);
                ChannelPublication? current = await currentResponse.Content.ReadFromJsonAsync<ChannelPublication>();
                Assert.NotNull(current);
                AssertEvidence(current!, 2);
            }

            // A fresh host/store instance must recover the current and historical evidence snapshots.
            using (var secondFactory = CreateFactory(directory))
            using (HttpClient secondClient = secondFactory.CreateClient())
            {
                using HttpResponseMessage firstResponse = await secondClient.GetAsync(route + "/revisions/1");
                Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
                ChannelPublication? first = await firstResponse.Content.ReadFromJsonAsync<ChannelPublication>();
                Assert.NotNull(first);
                AssertEvidence(first!, 1);

                using HttpResponseMessage secondResponse = await secondClient.GetAsync(route + "/revisions/2");
                Assert.Equal(HttpStatusCode.OK, secondResponse.StatusCode);
                ChannelPublication? second = await secondResponse.Content.ReadFromJsonAsync<ChannelPublication>();
                Assert.NotNull(second);
                AssertEvidence(second!, 2);

                using HttpResponseMessage missing = await secondClient.GetAsync(route + "/revisions/3");
                Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
            }
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    private static void AssertEvidence(ChannelPublication publication, long revision)
    {
        Assert.Equal(revision, publication.Revision);
        Assert.Equal("Revision " + (revision == 1 ? "one" : "two"), publication.Title);
        Assert.Single(publication.Content);
        Assert.Equal("artifact:history:" + revision, publication.Content[0].Id);
        Assert.Single(publication.RightsDeclarations);
        Assert.Equal("rights:history:" + revision, publication.RightsDeclarations[0].DeclarationId);
        Assert.Equal(publication.Content[0].Id, publication.RightsDeclarations[0].ResourceId);
        Assert.Equal(new[] { RightsAction.Host, RightsAction.Display },
            publication.RightsDeclarations[0].GrantedActions);
        Assert.Single(publication.ProvenanceRecords);
        Assert.Equal("provenance:history:" + revision, publication.ProvenanceRecords[0].RecordId);
        Assert.Equal(publication.Content[0].Id, publication.ProvenanceRecords[0].OutputContentId);
        Assert.Empty(publication.RepresentationOffers);
    }

    private static WebApplicationFactory<Program> CreateFactory(string directory) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("CREATORNETWORK_DATA", directory);
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<ICreatorNetworkAccessPolicy>();
                services.AddSingleton<ICreatorNetworkAccessPolicy, AllowAllAccessPolicy>();
            });
        });

    private static ChannelPublication CreatePublication(long revision, string title)
    {
        string resourceId = "artifact:history:" + revision;
        return new ChannelPublication(
            ChannelPublication.CurrentSchema,
            "publication:history",
            new CreatorIdentity("creator:history"),
            title,
            null,
            "private",
            revision,
            DateTimeOffset.UtcNow,
            new[] { new ContentReference(resourceId, "application/json", 42, new string('a', 64), "https://example.invalid/artifacts/history/" + revision, ContentReference.TypedResourceKind, "1") },
            rightsDeclarations: new[]
            {
                new RightsDeclaration(
                    "rights:history:" + revision,
                    resourceId,
                    "creator:history",
                    new[] { RightsAction.Host, RightsAction.Display })
            },
            provenanceRecords: new[]
            {
                new ProvenanceRecord(
                    "provenance:history:" + revision,
                    resourceId,
                    "creator:history",
                    "creator:history",
                    "author",
                    DateTimeOffset.UtcNow,
                    changes: new[] { "Created the revision-specific fixture artifact." },
                    originatorStatus: ProvenanceOriginatorStatus.Claimed)
            });
    }

    private sealed class AllowAllAccessPolicy : ICreatorNetworkAccessPolicy
    {
        public ValueTask<bool> CanReadPublicationAsync(HttpContext context, string publicationId, CancellationToken cancellationToken) =>
            ValueTask.FromResult(true);
        public ValueTask<bool> CanWritePublicationAsync(HttpContext context, ChannelPublication publication, CancellationToken cancellationToken) =>
            ValueTask.FromResult(true);
        public ValueTask<bool> CanReadAssetAsync(HttpContext context, string assetId, CancellationToken cancellationToken) =>
            ValueTask.FromResult(true);
        public ValueTask<bool> CanWriteAssetAsync(HttpContext context, string assetId, CancellationToken cancellationToken) =>
            ValueTask.FromResult(true);
    }
}
