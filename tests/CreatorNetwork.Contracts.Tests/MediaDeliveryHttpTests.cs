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

    [Fact]
    public async Task PlacementDeliveryEnforcesCreatorDeclaredHostScopeAndRecordsSuccessfulLifecycle()
    {
        string directory = Path.Combine(
            Path.GetTempPath(), "creator-network-placement-scope-tests", Guid.NewGuid().ToString("N"));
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
                    services.AddSingleton<IMediaPlacementAuthority, AllowPlacementAuthority>();
                    services.AddSingleton<ITrustedMediaPlacementIdentityResolver, AuthenticatedIdentityResolver>();
                    services.AddSingleton<RecordingEvidenceSink>();
                    services.AddSingleton<IMediaPlacementUsageEvidenceSink>(provider =>
                        provider.GetRequiredService<RecordingEvidenceSink>());
                });
            });
            using HttpClient client = factory.CreateClient();

            byte[] bytes = "creator-approved-media"u8.ToArray();
            string digest = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();

            using var upload = new HttpRequestMessage(HttpMethod.Put, "/v1/assets/asset-1")
            {
                Content = new ByteArrayContent(bytes)
            };
            upload.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            upload.Headers.TryAddWithoutValidation("X-Content-SHA256", digest);
            using HttpResponseMessage uploaded = await client.SendAsync(upload);
            Assert.Equal(HttpStatusCode.Created, uploaded.StatusCode);

            DateTimeOffset now = DateTimeOffset.UtcNow;
            var publication = new ChannelPublication(
                ChannelPublication.CurrentSchema,
                "publication-1",
                new CreatorIdentity("creator-1"),
                "Creator-approved media",
                null,
                "public",
                1,
                now,
                new[]
                {
                    new ContentReference("asset-1", "application/octet-stream", bytes.Length, digest, version: "v1")
                },
                "Creator attribution",
                new[]
                {
                    new RightsDeclaration(
                        "rights-1",
                        "asset-1",
                        "creator-1",
                        new[] { RightsAction.Display },
                        audienceScope: "public",
                        validFrom: now.AddMinutes(-1),
                        validUntil: now.AddHours(1),
                        allowedHostIds: new[] { "host-1" },
                        allowedExperienceIds: new[] { "experience-1" },
                        allowedPlacementKinds: new[] { "scene" })
                });

            using var publish = new HttpRequestMessage(HttpMethod.Put, "/v1/channels/publication-1")
            {
                Content = JsonContent.Create(publication)
            };
            publish.Headers.IfNoneMatch.Add(EntityTagHeaderValue.Any);
            using HttpResponseMessage published = await client.SendAsync(publish);
            Assert.Equal(HttpStatusCode.NoContent, published.StatusCode);

            MediaPlacementRequest allowedRequest = CreatePlacementRequest(
                "request-allowed", "host-1", digest);
            using HttpResponseMessage delivered = await client.PostAsJsonAsync(
                "/v1/placements/assets/asset-1", allowedRequest);

            Assert.Equal(HttpStatusCode.OK, delivered.StatusCode);
            Assert.Equal(bytes, await delivered.Content.ReadAsByteArrayAsync());

            RecordingEvidenceSink evidenceSink = factory.Services.GetRequiredService<RecordingEvidenceSink>();
            MediaPlacementUsageEvidence[] grantedEvents = evidenceSink.Events.ToArray();
            Assert.Contains(grantedEvents, item =>
                item.RequestId == "request-allowed" &&
                item.Kind == MediaPlacementUsageEvidenceKind.AuthorizationGranted);
            Assert.Contains(grantedEvents, item =>
                item.RequestId == "request-allowed" &&
                item.Kind == MediaPlacementUsageEvidenceKind.ResponseStreamingStarted);
            Assert.Contains(grantedEvents, item =>
                item.RequestId == "request-allowed" &&
                item.Kind == MediaPlacementUsageEvidenceKind.ResponseCompleted);

            MediaPlacementRequest outOfScopeRequest = CreatePlacementRequest(
                "request-out-of-scope", "host-2", digest);
            using HttpResponseMessage denied = await client.PostAsJsonAsync(
                "/v1/placements/assets/asset-1", outOfScopeRequest);

            Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
            Assert.Equal(grantedEvents.Length, evidenceSink.Events.Count);
            Assert.DoesNotContain(evidenceSink.Events, item => item.RequestId == "request-out-of-scope");
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task CreatorUsageHistoryRequiresOwnershipAndReturnsOnlyRequestedPublication()
    {
        string directory = Path.Combine(
            Path.GetTempPath(), "creator-network-usage-history-tests", Guid.NewGuid().ToString("N"));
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
                    services.AddSingleton<ICreatorMediaPlacementUsageHistoryAuthority, HeaderCreatorHistoryAuthority>();
                    services.AddSingleton<IMediaPlacementUsageEvidenceReader, SeededUsageEvidenceReader>();
                });
            });
            using HttpClient client = factory.CreateClient();

            var publication = new ChannelPublication(
                ChannelPublication.CurrentSchema,
                "publication-history",
                new CreatorIdentity("creator-history"),
                "Usage history fixture",
                null,
                "public",
                1,
                DateTimeOffset.UtcNow,
                Array.Empty<ContentReference>(),
                null,
                Array.Empty<RightsDeclaration>());
            using var publish = new HttpRequestMessage(HttpMethod.Put, "/v1/channels/publication-history")
            {
                Content = JsonContent.Create(publication)
            };
            publish.Headers.IfNoneMatch.Add(EntityTagHeaderValue.Any);
            using HttpResponseMessage published = await client.SendAsync(publish);
            Assert.Equal(HttpStatusCode.NoContent, published.StatusCode);

            using HttpResponseMessage denied = await client.GetAsync(
                "/v1/channels/publication-history/usage");
            Assert.Equal(HttpStatusCode.NotFound, denied.StatusCode);

            using var authorizedRequest = new HttpRequestMessage(
                HttpMethod.Get, "/v1/channels/publication-history/usage?page=1&pageSize=1");
            authorizedRequest.Headers.Add("X-Creator-Access", "allow");
            using HttpResponseMessage authorized = await client.SendAsync(authorizedRequest);

            Assert.Equal(HttpStatusCode.OK, authorized.StatusCode);
            Assert.True(authorized.Headers.CacheControl?.Private);
            Assert.True(authorized.Headers.CacheControl?.NoStore);
            using System.Text.Json.JsonDocument document =
                System.Text.Json.JsonDocument.Parse(await authorized.Content.ReadAsStringAsync());
            var root = document.RootElement;
            Assert.Equal("publication-history", root.GetProperty("publicationId").GetString());
            Assert.Equal(2, root.GetProperty("totalCount").GetInt32());
            var records = root.GetProperty("records");
            Assert.Equal(1, records.GetArrayLength());
            Assert.Equal("publication-history", records[0].GetProperty("publicationId").GetString());
            Assert.Equal("history-request-new", records[0].GetProperty("requestId").GetString());

            using var invalidPage = new HttpRequestMessage(
                HttpMethod.Get, "/v1/channels/publication-history/usage?page=0");
            invalidPage.Headers.Add("X-Creator-Access", "allow");
            using HttpResponseMessage invalid = await client.SendAsync(invalidPage);
            Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    private sealed class HeaderCreatorHistoryAuthority : ICreatorMediaPlacementUsageHistoryAuthority
    {
        public ValueTask<bool> CanReadCreatorUsageHistoryAsync(
            HttpContext context,
            string creatorActorId,
            string publicationId,
            CancellationToken cancellationToken) =>
            ValueTask.FromResult(
                creatorActorId == "creator-history" &&
                publicationId == "publication-history" &&
                context.Request.Headers["X-Creator-Access"] == "allow");
    }

    private sealed class SeededUsageEvidenceReader : IMediaPlacementUsageEvidenceReader
    {
        private static readonly IReadOnlyList<MediaPlacementUsageEvidence> Records = new[]
        {
            new MediaPlacementUsageEvidence(
                MediaPlacementUsageEvidenceKind.ResponseCompleted, "history-request-old",
                "authenticated-actor", "host-1", "experience-1", "placement-1", "scene",
                "publication-history", 1, "asset-1", "v1", new string('a', 64),
                RightsAction.Display, "public", null, DateTimeOffset.UtcNow.AddMinutes(-1)),
            new MediaPlacementUsageEvidence(
                MediaPlacementUsageEvidenceKind.ResponseCompleted, "history-request-new",
                "authenticated-actor", "host-1", "experience-1", "placement-2", "scene",
                "publication-history", 1, "asset-2", "v1", new string('b', 64),
                RightsAction.Display, "public", null, DateTimeOffset.UtcNow),
            new MediaPlacementUsageEvidence(
                MediaPlacementUsageEvidenceKind.ResponseCompleted, "other-publication-request",
                "other-actor", "host-2", "experience-2", "placement-3", "scene",
                "publication-other", 1, "asset-3", "v1", new string('c', 64),
                RightsAction.Display, "public", null, DateTimeOffset.UtcNow)
        };

        public Task<MediaPlacementUsageEvidencePage> ReadPageAsync(
            string publicationId, int page, int pageSize, CancellationToken cancellationToken)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(publicationId);
            if (page < 1 || pageSize is < 1 or > 200)
                throw new ArgumentOutOfRangeException(nameof(page));
            MediaPlacementUsageEvidence[] matching = Records
                .Where(item => string.Equals(item.PublicationId, publicationId, StringComparison.Ordinal))
                .OrderByDescending(item => item.OccurredAtUtc)
                .ThenBy(item => item.RequestId, StringComparer.Ordinal)
                .ThenBy(item => item.Kind).ToArray();
            long offset = ((long)page - 1) * pageSize;
            IReadOnlyList<MediaPlacementUsageEvidence> selected = offset >= matching.Length
                ? Array.Empty<MediaPlacementUsageEvidence>()
                : matching.Skip((int)offset).Take(pageSize).ToArray();
            return Task.FromResult(new MediaPlacementUsageEvidencePage(matching.Length, selected));
        }
    }

    private static MediaPlacementRequest CreatePlacementRequest(
        string requestId,
        string hostId,
        string digest) =>
        new(
            requestId,
            "authenticated-host-actor",
            hostId,
            "experience-1",
            "placement-1",
            "scene",
            "publication-1",
            1,
            "asset-1",
            "v1",
            digest,
            RightsAction.Display,
            "public",
            null,
            DateTimeOffset.UtcNow);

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
