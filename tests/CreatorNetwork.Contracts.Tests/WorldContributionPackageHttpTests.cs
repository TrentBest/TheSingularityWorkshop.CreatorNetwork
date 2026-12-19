using System.Net;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CreatorNetwork.Contracts;
using CreatorNetwork.Node;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace CreatorNetwork.Contracts.Tests;

public sealed class WorldContributionPackageHttpTests
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    [Fact]
    public async Task ExportBuildsPackageFromFinalizedBytesAndPreservesExactManifestRevision()
    {
        string directory = NewDirectory();
        try
        {
            using var factory = CreateFactory(directory);
            using HttpClient client = factory.CreateClient();
            byte[] bytes = Encoding.UTF8.GetBytes("harmless-prop-payload");
            string digest = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
            await UploadAsync(client, "asset:prop", "model/gltf-binary", bytes, digest);

            WorldContributionManifest manifest = CreateManifest(bytes, digest);
            using HttpResponseMessage response = await client.PostAsJsonAsync(
                "/v1/world-contributions/packages", manifest, JsonOptions);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            WorldContributionPackage? package = await response.Content.ReadFromJsonAsync<WorldContributionPackage>(JsonOptions);
            Assert.NotNull(package);
            Assert.Equal(WorldContributionPackage.CurrentSchema, package.Schema);
            Assert.Equal(manifest.ProjectRevision.Revision, package.Manifest.ProjectRevision.Revision);
            Assert.Equal(bytes, package.Assets.Single().Bytes);
            Assert.Empty(WorldContributionPackageValidator.Validate(package));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task ExportRejectsMissingFinalizedAsset()
    {
        string directory = NewDirectory();
        try
        {
            using var factory = CreateFactory(directory);
            using HttpClient client = factory.CreateClient();
            byte[] bytes = Encoding.UTF8.GetBytes("missing-prop");
            string digest = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();

            using HttpResponseMessage response = await client.PostAsJsonAsync(
                "/v1/world-contributions/packages", CreateManifest(bytes, digest), JsonOptions);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            string body = await response.Content.ReadAsStringAsync();
            Assert.Contains("world_contribution.export.asset_missing", body, StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task ExportRejectsManifestThatDoesNotMatchStoredFinalizedDescriptor()
    {
        string directory = NewDirectory();
        try
        {
            using var factory = CreateFactory(directory);
            using HttpClient client = factory.CreateClient();
            byte[] stored = Encoding.UTF8.GetBytes("stored-prop");
            string storedDigest = Convert.ToHexString(SHA256.HashData(stored)).ToLowerInvariant();
            await UploadAsync(client, "asset:prop", "model/gltf-binary", stored, storedDigest);

            byte[] claimed = Encoding.UTF8.GetBytes("different-prop");
            string claimedDigest = Convert.ToHexString(SHA256.HashData(claimed)).ToLowerInvariant();
            using HttpResponseMessage response = await client.PostAsJsonAsync(
                "/v1/world-contributions/packages", CreateManifest(claimed, claimedDigest), JsonOptions);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            string body = await response.Content.ReadAsStringAsync();
            Assert.Contains("world_contribution.export.descriptor_mismatch", body, StringComparison.Ordinal);
        }
        finally
        {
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

    private static async Task UploadAsync(
        HttpClient client, string assetId, string mediaType, byte[] bytes, string digest)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, "/v1/assets/" + Uri.EscapeDataString(assetId))
        {
            Content = new ByteArrayContent(bytes)
        };
        request.Content.Headers.ContentType = new MediaTypeHeaderValue(mediaType);
        request.Headers.TryAddWithoutValidation("X-Content-SHA256", digest);
        using HttpResponseMessage response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private static WorldContributionManifest CreateManifest(byte[] bytes, string digest)
    {
        var revision = new CreatorProjectRevision(
            CreatorProjectRevision.CurrentSchema,
            "project:prop",
            new CreatorIdentity("creator:test"),
            "Harmless prop",
            1,
            null,
            DateTimeOffset.UtcNow,
            new[] { new ContentReference("asset:prop", "model/gltf-binary", bytes.Length, digest) });
        return new WorldContributionManifest(
            WorldContributionManifest.CurrentSchema,
            "contribution:prop",
            WorldContributionManifest.PropKind,
            "Harmless prop",
            "world:test",
            revision);
    }

    private static string NewDirectory()
    {
        string directory = Path.Combine(Path.GetTempPath(), "creator-network-world-package-http", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        return directory;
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
