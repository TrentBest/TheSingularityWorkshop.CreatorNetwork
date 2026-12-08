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
    public async Task PublicationHistory_IsImmutableReadableAndSurvivesStoreRecreation()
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
                Assert.Equal(2, current!.Revision);
                Assert.Equal("Revision two", current.Title);
            }

            // A fresh host/store instance must be able to retrieve both immutable snapshots.
            using (var secondFactory = CreateFactory(directory))
            using (HttpClient secondClient = secondFactory.CreateClient())
            {
                using HttpResponseMessage firstResponse = await secondClient.GetAsync(route + "/revisions/1");
                Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
                ChannelPublication? first = await firstResponse.Content.ReadFromJsonAsync<ChannelPublication>();
                Assert.NotNull(first);
                Assert.Equal(1, first!.Revision);
                Assert.Equal("Revision one", first.Title);

                using HttpResponseMessage secondResponse = await secondClient.GetAsync(route + "/revisions/2");
                Assert.Equal(HttpStatusCode.OK, secondResponse.StatusCode);
                ChannelPublication? second = await secondResponse.Content.ReadFromJsonAsync<ChannelPublication>();
                Assert.NotNull(second);
                Assert.Equal(2, second!.Revision);
                Assert.Equal("Revision two", second.Title);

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

    private static ChannelPublication CreatePublication(long revision, string title) =>
        new(
            ChannelPublication.CurrentSchema,
            "publication:history",
            new CreatorIdentity("creator:history"),
            title,
            null,
            "private",
            revision,
            DateTimeOffset.UtcNow);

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
