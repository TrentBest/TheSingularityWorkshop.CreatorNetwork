using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using CreatorNetwork.Contracts;
using System.Net.Http.Json;
using CreatorNetwork.Node;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace CreatorNetwork.Contracts.Tests;

public sealed class MediaDeliveryHttpTests
{
    [Fact]
    public async Task AssetDeliverySupportsVerifiedByteRangesAndConditionalRevalidation()
    {
        string directory = Path.Combine(
            Path.GetTempPath(), "creator-network-media-http-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);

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

            byte[] bytes = "0123456789abcdef"u8.ToArray();
            string digest = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
            using var upload = new HttpRequestMessage(HttpMethod.Put, "/v1/assets/asset:range")
            {
                Content = new ByteArrayContent(bytes)
            };
            upload.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            upload.Headers.TryAddWithoutValidation("X-Content-SHA256", digest);

            using HttpResponseMessage uploaded = await client.SendAsync(upload);
            Assert.Equal(HttpStatusCode.Created, uploaded.StatusCode);

            using var rangeRequest = new HttpRequestMessage(HttpMethod.Get, "/v1/assets/asset:range");
            rangeRequest.Headers.Range = new RangeHeaderValue(2, 5);
            using HttpResponseMessage ranged = await client.SendAsync(rangeRequest);

            Assert.Equal(HttpStatusCode.PartialContent, ranged.StatusCode);
            Assert.NotNull(ranged.Content.Headers.ContentRange);
            Assert.Equal("bytes", ranged.Content.Headers.ContentRange!.Unit);
            Assert.Equal(2, ranged.Content.Headers.ContentRange.From);
            Assert.Equal(5, ranged.Content.Headers.ContentRange.To);
            Assert.Equal((long)bytes.Length, ranged.Content.Headers.ContentRange.Length);
            Assert.Equal(bytes[2..6], await ranged.Content.ReadAsByteArrayAsync());

            Assert.NotNull(ranged.Headers.ETag);
            using var conditionalRequest = new HttpRequestMessage(HttpMethod.Get, "/v1/assets/asset:range");
            conditionalRequest.Headers.IfNoneMatch.Add(ranged.Headers.ETag!);
            using HttpResponseMessage notModified = await client.SendAsync(conditionalRequest);
            Assert.Equal(HttpStatusCode.NotModified, notModified.StatusCode);
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task PlacementDeliveryRejectsRequesterIdThatDoesNotMatchAuthenticatedHostIdentity()
    {
        string directory = Path.Combine(
            Path.GetTempPath(), "creator-network-placement-http-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);

        try
        {
            using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseSetting("CREATORNETWORK_DATA", directory);
                builder.ConfigureTestServices(services =>
                {
                    services.AddSingleton<IMediaPlacementAuthority, AllowPlacementAuthority>();
                    services.AddSingleton<ITrustedMediaPlacementIdentityResolver, AuthenticatedIdentityResolver>();
                    services.AddSingleton<RecordingEvidenceSink>();
                    services.AddSingleton<IMediaPlacementUsageEvidenceSink>(provider =>
                        provider.GetRequiredService<RecordingEvidenceSink>());
                });
            });
            using HttpClient client = factory.CreateClient();

            var request = new MediaPlacementRequest(
                "request-1", "attacker-controlled-id", "host-1", "experience-1",
                "placement-1", "scene", "publication-1", 1, "asset-1", "v1",
                new string('a', 64), RightsAction.Display, "public", null, DateTimeOffset.UtcNow);

            using HttpResponseMessage response = await client.PostAsJsonAsync(
                "/v1/placements/assets/asset-1", request);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            RecordingEvidenceSink evidenceSink = factory.Services.GetRequiredService<RecordingEvidenceSink>();
            Assert.Empty(evidenceSink.Events);
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    private sealed class RecordingEvidenceSink : IMediaPlacementUsageEvidenceSink
    {
        private readonly System.Collections.Concurrent.ConcurrentQueue<MediaPlacementUsageEvidence> _events = new();
        public IReadOnlyCollection<MediaPlacementUsageEvidence> Events => _events.ToArray();

        public ValueTask RecordAsync(MediaPlacementUsageEvidence evidence, CancellationToken cancellationToken)
        {
            _events.Enqueue(evidence);
            return ValueTask.CompletedTask;
        }
    }

    private sealed class AuthenticatedIdentityResolver : ITrustedMediaPlacementIdentityResolver
    {
        public ValueTask<string?> ResolveRequesterActorIdAsync(
            HttpContext context, CancellationToken cancellationToken) =>
            ValueTask.FromResult<string?>("authenticated-host-actor");
    }

    private sealed class AllowPlacementAuthority : IMediaPlacementAuthority
    {
        public bool IsAuthorizedPlacementRequester(string requesterActorId, string hostId, string experienceId) => true;
        public bool IsAuthorizedRightsHolder(string assertedRightsHolderId, string publicationCreatorId, string publicationId) => true;
    }

    private sealed class AllowAllAccessPolicy : ICreatorNetworkAccessPolicy
    {
        public ValueTask<bool> CanReadPublicationAsync(
            HttpContext context, string publicationId, CancellationToken cancellationToken) =>
            ValueTask.FromResult(true);

        public ValueTask<bool> CanWritePublicationAsync(
            HttpContext context, CreatorNetwork.Contracts.ChannelPublication publication, CancellationToken cancellationToken) =>
            ValueTask.FromResult(true);

        public ValueTask<bool> CanReadAssetAsync(
            HttpContext context, string assetId, CancellationToken cancellationToken) =>
            ValueTask.FromResult(true);

        public ValueTask<bool> CanWriteAssetAsync(
            HttpContext context, string assetId, CancellationToken cancellationToken) =>
            ValueTask.FromResult(true);
    }
}
