using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using CreatorNetwork.Authoring;
using CreatorNetwork.Contracts;
using Xunit;

namespace CreatorNetwork.Contracts.Tests;

public sealed class CreatorNodeProjectAssetAvailabilityTests
{
    [Fact]
    public async Task FindMissingAssetsAsync_VerifiesExactNodeBytesAndIgnoresSourceUri()
    {
        byte[] bytes = "generated WAV bytes"u8.ToArray();
        string digest = Digest(bytes);
        var asset = new ContentReference(
            "sfx:render-001", "audio/wav", bytes.Length, digest,
            "https://untrusted.example/asset-must-not-be-fetched");

        var handler = new StubHandler((request, _) =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal("127.0.0.1", request.RequestUri!.Host);
            Assert.Equal("/v1/assets/sfx%3Arender-001", request.RequestUri.AbsolutePath);
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new ByteArrayContent(bytes)
            };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("audio/wav");
            response.Headers.ETag = new EntityTagHeaderValue("\"sha256-" + digest + "\"");
            return Task.FromResult(response);
        });
        using var http = new HttpClient(handler);
        var node = new CreatorNodeClient(http, new Uri("http://127.0.0.1:5080/"));
        var availability = new CreatorNodeProjectAssetAvailability(node);

        IReadOnlyList<string> missing = await availability.FindMissingAssetsAsync(new[] { asset, asset });

        Assert.Empty(missing);
        Assert.Equal(1, handler.RequestCount);
    }

    [Fact]
    public async Task FindMissingAssetsAsync_ReportsMissingCorruptAndUnverifiableAssets()
    {
        byte[] expectedBytes = "good"u8.ToArray();
        byte[] corruptBytes = "evil"u8.ToArray();
        string digest = Digest(expectedBytes);
        var missingAsset = new ContentReference("asset:missing", "audio/wav", expectedBytes.Length, digest);
        var corruptAsset = new ContentReference("asset:corrupt", "audio/wav", expectedBytes.Length, digest);
        var unverifiableAsset = new ContentReference("asset:no-digest", "audio/wav", expectedBytes.Length);

        var handler = new StubHandler((request, _) =>
        {
            if (request.RequestUri!.AbsolutePath.EndsWith("/asset%3Amissing", StringComparison.Ordinal))
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));

            Assert.EndsWith("/v1/assets/asset%3Acorrupt", request.RequestUri.AbsolutePath);
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new ByteArrayContent(corruptBytes)
            };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("audio/wav");
            return Task.FromResult(response);
        });
        using var http = new HttpClient(handler);
        var node = new CreatorNodeClient(http, new Uri("http://127.0.0.1:5080/"));
        var availability = new CreatorNodeProjectAssetAvailability(node);

        IReadOnlyList<string> missing = await availability.FindMissingAssetsAsync(
            new[] { missingAsset, corruptAsset, unverifiableAsset });

        Assert.Equal(new[] { "asset:missing", "asset:corrupt", "asset:no-digest" }, missing);
        Assert.Equal(2, handler.RequestCount);
    }

    [Fact]
    public async Task FindMissingAssetsAsync_DoesNotTreatProviderFailureAsMissingAsset()
    {
        byte[] bytes = "good"u8.ToArray();
        var asset = new ContentReference("asset:one", "audio/wav", bytes.Length, Digest(bytes));
        var handler = new StubHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)));
        using var http = new HttpClient(handler);
        var node = new CreatorNodeClient(http, new Uri("http://127.0.0.1:5080/"));
        var availability = new CreatorNodeProjectAssetAvailability(node);

        await Assert.ThrowsAsync<HttpRequestException>(() =>
            availability.FindMissingAssetsAsync(new[] { asset }));

        Assert.Equal(1, handler.RequestCount);
    }

    private static string Digest(byte[] bytes) =>
        Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();

    private sealed class StubHandler(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler) : HttpMessageHandler
    {
        public int RequestCount { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            RequestCount++;
            return handler(request, cancellationToken);
        }
    }
}
