using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using CreatorNetwork.Contracts;
using CreatorNetwork.Node;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace CreatorNetwork.Contracts.Tests;

public sealed class PublicationAssetBindingTests
{
    [Fact]
    public async Task PublicationWrite_RequiresLocalReferencesToMatchFinalizedAssetDescriptors()
    {
        string directory = Path.Combine(Path.GetTempPath(), "creator-network-binding-tests", Guid.NewGuid().ToString("N"));
        byte[] payload = [7, 11, 13, 17, 19];
        string digest = Convert.ToHexString(SHA256.HashData(payload)).ToLowerInvariant();

        try
        {
            using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseSetting("CREATORNETWORK_DATA", directory);
                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<ICreatorNetworkAccessPolicy>();
                    services.AddSingleton<ICreatorNetworkAccessPolicy, AllowAllAccessPolicy>();
                });
            });
            using HttpClient client = factory.CreateClient();

            using (var upload = new ByteArrayContent(payload))
            {
                upload.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
                using HttpResponseMessage uploaded = await client.PutAsync("/v1/assets/asset-bound", upload);
                Assert.Equal(HttpStatusCode.Created, uploaded.StatusCode);
            }

            ChannelPublication valid = CreatePublication(
                "publication:bound",
                new ContentReference("asset-bound", "application/octet-stream", payload.Length, digest));
            using HttpResponseMessage accepted = await SendCreateAsync(client, valid);
            Assert.Equal(HttpStatusCode.NoContent, accepted.StatusCode);

            ChannelPublication wrongDigest = CreatePublication(
                "publication:wrong-digest",
                new ContentReference("asset-bound", "application/octet-stream", payload.Length, new string('0', 64)));
            using HttpResponseMessage rejectedDigest = await SendCreateAsync(client, wrongDigest);
            Assert.Equal(HttpStatusCode.BadRequest, rejectedDigest.StatusCode);

            ChannelPublication missingAsset = CreatePublication(
                "publication:missing-asset",
                new ContentReference("asset-not-uploaded", "application/octet-stream", payload.Length, digest));
            using HttpResponseMessage rejectedMissing = await SendCreateAsync(client, missingAsset);
            Assert.Equal(HttpStatusCode.BadRequest, rejectedMissing.StatusCode);

            using HttpResponseMessage absent = await client.GetAsync("/v1/channels/publication%3Amissing-asset");
            Assert.Equal(HttpStatusCode.NotFound, absent.StatusCode);
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    private static Task<HttpResponseMessage> SendCreateAsync(HttpClient client, ChannelPublication publication)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Put,
            "/v1/channels/" + Uri.EscapeDataString(publication.PublicationId))
        {
            Content = JsonContent.Create(publication)
        };
        request.Headers.TryAddWithoutValidation("If-None-Match", "*");
        return client.SendAsync(request);
    }

    private static ChannelPublication CreatePublication(string id, ContentReference reference) =>
        new(
            ChannelPublication.CurrentSchema,
            id,
            new CreatorIdentity("creator:binding"),
            "Asset binding test",
            null,
            "private",
            1,
            DateTimeOffset.UtcNow,
            new[] { reference });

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
