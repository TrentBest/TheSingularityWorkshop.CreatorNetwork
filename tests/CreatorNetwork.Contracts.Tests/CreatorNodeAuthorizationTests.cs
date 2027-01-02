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

public sealed class CreatorNodeAuthorizationTests
{
    [Fact]
    public async Task Node_EnforcesHostPolicyForPublicationAndAssetReadsAndWrites()
    {
        string directory = Path.Combine(Path.GetTempPath(), "creator-network-node-tests", Guid.NewGuid().ToString("N"));
        var policy = new DenyAllAccessPolicy();

        try
        {
            using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseSetting("CREATORNETWORK_DATA", directory);
                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<ICreatorNetworkAccessPolicy>();
                    services.AddSingleton<ICreatorNetworkAccessPolicy>(policy);
                });
            });
            using HttpClient client = factory.CreateClient();

            var publication = new ChannelPublication(
                ChannelPublication.CurrentSchema,
                "publication:denied",
                new CreatorIdentity("creator:denied"),
                "Denied publication",
                null,
                "private",
                1,
                DateTimeOffset.UtcNow);

            using HttpResponseMessage publicationWrite = await client.PutAsJsonAsync(
                "/v1/channels/publication%3Adenied", publication);
            using HttpResponseMessage publicationRead = await client.GetAsync(
                "/v1/channels/publication%3Adenied");

            using var assetBody = new ByteArrayContent([1, 2, 3]);
            assetBody.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
            using HttpResponseMessage assetWrite = await client.PutAsync("/v1/assets/asset-denied", assetBody);
            using HttpResponseMessage assetRead = await client.GetAsync("/v1/assets/asset-denied");
            using HttpResponseMessage historicalPublicationRead = await client.GetAsync(
                "/v1/channels/publication%3Adenied/revisions/1");

            Assert.Equal(HttpStatusCode.Forbidden, publicationWrite.StatusCode);
            Assert.True(publicationRead.StatusCode == HttpStatusCode.NotFound, $"Expected NotFound, received {publicationRead.StatusCode}: {await publicationRead.Content.ReadAsStringAsync()}");
            Assert.Equal(HttpStatusCode.Forbidden, assetWrite.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, assetRead.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, historicalPublicationRead.StatusCode);
            Assert.Equal(5, policy.DecisionCount);
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }


    [Fact]
    public async Task PublicationWrites_RequireAndEnforceConditionalEtags()
    {
        string directory = Path.Combine(Path.GetTempPath(), "creator-network-node-tests", Guid.NewGuid().ToString("N"));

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
            const string route = "/v1/channels/publication%3Aconditional";

            using var missingPrecondition = await client.PutAsJsonAsync(route, CreatePublication(1));
            Assert.True(missingPrecondition.StatusCode == (HttpStatusCode)428, $"Expected PreconditionRequired, received {missingPrecondition.StatusCode}: {await missingPrecondition.Content.ReadAsStringAsync()}");

            using var create = new HttpRequestMessage(HttpMethod.Put, route)
            {
                Content = JsonContent.Create(CreatePublication(1))
            };
            create.Headers.TryAddWithoutValidation("If-None-Match", "*");
            using HttpResponseMessage created = await client.SendAsync(create);
            Assert.Equal(HttpStatusCode.NoContent, created.StatusCode);
            string originalETag = Assert.Single(created.Headers.ETag is null
                ? Array.Empty<string>()
                : new[] { created.Headers.ETag.ToString() });

            using var get = await client.GetAsync(route);
            Assert.Equal(HttpStatusCode.OK, get.StatusCode);
            string fetchedETag = Assert.Single(get.Headers.ETag is null
                ? Array.Empty<string>()
                : new[] { get.Headers.ETag.ToString() });
            Assert.Equal(originalETag, fetchedETag);

            using var duplicatePrecondition = new HttpRequestMessage(HttpMethod.Put, route)
            {
                Content = JsonContent.Create(CreatePublication(2))
            };
            duplicatePrecondition.Headers.TryAddWithoutValidation("If-Match", new[] { originalETag, originalETag });
            using HttpResponseMessage duplicateResult = await client.SendAsync(duplicatePrecondition);
            Assert.Equal(HttpStatusCode.BadRequest, duplicateResult.StatusCode);

            using var update = new HttpRequestMessage(HttpMethod.Put, route)
            {
                Content = JsonContent.Create(CreatePublication(2))
            };
            update.Headers.TryAddWithoutValidation("If-Match", originalETag);
            using HttpResponseMessage updated = await client.SendAsync(update);
            Assert.Equal(HttpStatusCode.NoContent, updated.StatusCode);
            string newETag = updated.Headers.ETag!.ToString();
            Assert.NotEqual(originalETag, newETag);

            using var stale = new HttpRequestMessage(HttpMethod.Put, route)
            {
                Content = JsonContent.Create(CreatePublication(3))
            };
            stale.Headers.TryAddWithoutValidation("If-Match", originalETag);
            using HttpResponseMessage staleResult = await client.SendAsync(stale);
            Assert.Equal(HttpStatusCode.PreconditionFailed, staleResult.StatusCode);

            using var staleRead = await client.GetAsync(route);
            ChannelPublication? current = await staleRead.Content.ReadFromJsonAsync<ChannelPublication>();
            Assert.NotNull(current);
            Assert.Equal(2, current!.Revision);
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task PlacementDelivery_FailsClosedWhenAuthorityIsNotConfigured()
    {
        string directory = Path.Combine(Path.GetTempPath(), "creator-network-node-tests", Guid.NewGuid().ToString("N"));
        try
        {
            using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseSetting("CREATORNETWORK_DATA", directory);
                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<ICreatorNetworkAccessPolicy>();
                    services.AddSingleton<ICreatorNetworkAccessPolicy, AllowAllAccessPolicy>();
                    services.RemoveAll<IMediaPlacementAuthority>();
                });
            });
            using HttpClient client = factory.CreateClient();
            var request = CreatePlacementRequest("asset:placement");
            using HttpResponseMessage response = await client.PostAsJsonAsync(
                "/v1/placements/assets/asset%3Aplacement", request);
            Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
            Assert.Contains("placement.host_services_unavailable", await response.Content.ReadAsStringAsync());
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task PlacementDelivery_FailsClosedWhenTrustedRequesterIdentityResolverIsMissing()
    {
        string directory = Path.Combine(Path.GetTempPath(), "creator-network-node-tests", Guid.NewGuid().ToString("N"));
        var evidenceSink = new RecordingEvidenceSink();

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
                    services.RemoveAll<ITrustedMediaPlacementIdentityResolver>();
                    services.AddSingleton<IMediaPlacementUsageEvidenceSink>(evidenceSink);
                });
            });
            using HttpClient client = factory.CreateClient();

            using HttpResponseMessage response = await client.PostAsJsonAsync(
                "/v1/placements/assets/asset%3Aidentity-unconfigured",
                CreatePlacementRequest("asset:identity-unconfigured"));

            Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
            Assert.Contains("placement.host_services_unavailable", await response.Content.ReadAsStringAsync());
            Assert.Empty(evidenceSink.Events);
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task PlacementDelivery_RejectsRequesterIdentityThatDoesNotMatchAuthenticatedHostIdentity()
    {
        string directory = Path.Combine(Path.GetTempPath(), "creator-network-node-tests", Guid.NewGuid().ToString("N"));
        var evidenceSink = new RecordingEvidenceSink();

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
                    services.AddSingleton<ITrustedMediaPlacementIdentityResolver, MismatchedPlacementIdentityResolver>();
                    services.AddSingleton<IMediaPlacementUsageEvidenceSink>(evidenceSink);
                });
            });
            using HttpClient client = factory.CreateClient();

            using HttpResponseMessage response = await client.PostAsJsonAsync(
                "/v1/placements/assets/asset%3Aidentity-mismatch",
                CreatePlacementRequest("asset:identity-mismatch"));

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.Empty(evidenceSink.Events);
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task PlacementDelivery_RequiresImmutablePublicationRightsAndVerifiedBytes()
    {
        string directory = Path.Combine(Path.GetTempPath(), "creator-network-node-tests", Guid.NewGuid().ToString("N"));
        byte[] bytes = System.Text.Encoding.UTF8.GetBytes("creator-owned media");
        string digest = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant();
        const string assetId = "asset:placement-success";
        try
        {
            using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseSetting("CREATORNETWORK_DATA", directory);
                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<ICreatorNetworkAccessPolicy>();
                    services.AddSingleton<ICreatorNetworkAccessPolicy, AllowAllAccessPolicy>();
                    services.RemoveAll<IMediaPlacementAuthority>();
                    services.AddSingleton<IMediaPlacementAuthority, AllowPlacementAuthority>();
                    services.AddSingleton<ITrustedMediaPlacementIdentityResolver, TestPlacementIdentityResolver>();
                    services.AddSingleton<RecordingEvidenceSink>();
                    services.AddSingleton<IMediaPlacementUsageEvidenceSink>(provider =>
                        provider.GetRequiredService<RecordingEvidenceSink>());
                });
            });
            using HttpClient client = factory.CreateClient();

            using var upload = new ByteArrayContent(bytes);
            upload.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
            using HttpResponseMessage uploaded = await client.PutAsync("/v1/assets/asset%3Aplacement-success", upload);
            Assert.Equal(HttpStatusCode.Created, uploaded.StatusCode);

            var reference = new ContentReference(
                assetId, "application/octet-stream", bytes.Length, digest,
                resourceKind: ContentReference.MediaResourceKind, version: "v1");
            var rights = new RightsDeclaration(
                "rights:placement-success", assetId, "creator:placement",
                new[] { RightsAction.Display }, audienceScope: "public",
                allowedHostIds: new[] { "host:placement" },
                allowedExperienceIds: new[] { "experience:placement" },
                allowedPlacementKinds: new[] { "world-media" });
            var publication = new ChannelPublication(
                ChannelPublication.CurrentSchema, "publication:placement-success",
                new CreatorIdentity("creator:placement"), "Placement test", null,
                "public", 1, DateTimeOffset.UtcNow,
                new[] { reference }, "Creator attribution", new[] { rights });

            using var publicationWrite = new HttpRequestMessage(
                HttpMethod.Put, "/v1/channels/publication%3Aplacement-success")
            {
                Content = JsonContent.Create(publication)
            };
            publicationWrite.Headers.TryAddWithoutValidation("If-None-Match", "*");
            using HttpResponseMessage saved = await client.SendAsync(publicationWrite);
            Assert.Equal(HttpStatusCode.NoContent, saved.StatusCode);
            string publicationETag = saved.Headers.ETag!.ToString();

            using HttpResponseMessage delivered = await client.PostAsJsonAsync(
                "/v1/placements/assets/asset%3Aplacement-success",
                CreatePlacementRequest(assetId, digest, "publication:placement-success"));
            Assert.Equal(HttpStatusCode.OK, delivered.StatusCode);
            Assert.Equal(bytes, await delivered.Content.ReadAsByteArrayAsync());
            Assert.Equal("Creator attribution", delivered.Headers.GetValues("X-CreatorNetwork-Attribution").Single());
            Assert.Equal("request:placement", delivered.Headers.GetValues("X-CreatorNetwork-Placement-Request").Single());
            delivered.Dispose();

            using HttpResponseMessage secondPlacement = await client.PostAsJsonAsync(
                "/v1/placements/assets/asset%3Aplacement-success",
                CreatePlacementRequest(
                    assetId, digest, "publication:placement-success",
                    placementId: "slot:npc-phone", requestId: "request:npc-phone"));
            Assert.Equal(HttpStatusCode.OK, secondPlacement.StatusCode);
            Assert.Equal(bytes, await secondPlacement.Content.ReadAsByteArrayAsync());
            Assert.Equal("Creator attribution", secondPlacement.Headers.GetValues("X-CreatorNetwork-Attribution").Single());

            RecordingEvidenceSink evidenceSink = factory.Services.GetRequiredService<RecordingEvidenceSink>();
            await evidenceSink.WaitForResponseLifecycleCompletionAsync(TimeSpan.FromSeconds(5));
            MediaPlacementUsageEvidence[] evidence = evidenceSink.Events.ToArray();
            Assert.Equal(2, evidence.Select(item => item.RequestId).Distinct().Count());
            Assert.All(evidence.GroupBy(item => item.RequestId), group =>
                Assert.Equal(
                    new[]
                    {
                        MediaPlacementUsageEvidenceKind.AuthorizationGranted,
                        MediaPlacementUsageEvidenceKind.ResponseStreamingStarted,
                        MediaPlacementUsageEvidenceKind.ResponseCompleted
                    },
                    group.Select(item => item.Kind)));
            Assert.All(evidence, item =>
            {
                Assert.Equal("actor:placement", item.AuthenticatedRequesterActorId);
                Assert.Equal("publication:placement-success", item.PublicationId);
                Assert.Equal(1, item.PublicationRevision);
                Assert.Equal(assetId, item.ResourceId);
                Assert.Equal("v1", item.ResourceVersion);
                Assert.Equal(digest, item.ContentSha256);
            });

            // Tampering with the stored bytes after authorization must fail before any
            // response body or additional usage evidence is emitted.
            string assetStem = Convert.ToHexString(
                System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(assetId)))
                .ToLowerInvariant();
            string assetPath = Path.Combine(directory, "media", assetStem + ".asset");
            await File.WriteAllBytesAsync(assetPath, [9, 8, 7]);
            using HttpResponseMessage tamperedPlacement = await client.PostAsJsonAsync(
                "/v1/placements/assets/asset%3Aplacement-success",
                CreatePlacementRequest(assetId, digest, "publication:placement-success"));
            Assert.Equal(HttpStatusCode.Conflict, tamperedPlacement.StatusCode);
            Assert.Contains("placement.resource_integrity_failed", await tamperedPlacement.Content.ReadAsStringAsync());
            Assert.NotEqual(bytes, await tamperedPlacement.Content.ReadAsByteArrayAsync());
            Assert.Equal(6, evidenceSink.Events.Count);
            await File.WriteAllBytesAsync(assetPath, bytes);

            var withdrawnRights = new RightsDeclaration(
                "rights:placement-success", assetId, "creator:placement",
                new[] { RightsAction.Display }, status: RightsDeclarationStatus.Withdrawn,
                audienceScope: "public");
            var withdrawnPublication = new ChannelPublication(
                ChannelPublication.CurrentSchema, "publication:placement-success",
                new CreatorIdentity("creator:placement"), "Placement test", null,
                "public", 2, DateTimeOffset.UtcNow,
                new[] { reference }, "Creator attribution", new[] { withdrawnRights });
            using var revisionUpdate = new HttpRequestMessage(
                HttpMethod.Put, "/v1/channels/publication%3Aplacement-success")
            {
                Content = JsonContent.Create(withdrawnPublication)
            };
            revisionUpdate.Headers.TryAddWithoutValidation("If-Match", publicationETag);
            using HttpResponseMessage updated = await client.SendAsync(revisionUpdate);
            Assert.Equal(HttpStatusCode.NoContent, updated.StatusCode);

            using HttpResponseMessage stalePlacement = await client.PostAsJsonAsync(
                "/v1/placements/assets/asset%3Aplacement-success",
                CreatePlacementRequest(assetId, digest, "publication:placement-success"));
            Assert.Equal(HttpStatusCode.Conflict, stalePlacement.StatusCode);
            Assert.Contains("placement.publication_revision_stale", await stalePlacement.Content.ReadAsStringAsync());
            byte[] staleResponseBody = await stalePlacement.Content.ReadAsByteArrayAsync();
            Assert.False(bytes.SequenceEqual(staleResponseBody));

            using HttpResponseMessage withdrawnPlacement = await client.PostAsJsonAsync(
                "/v1/placements/assets/asset%3Aplacement-success",
                CreatePlacementRequest(assetId, digest, "publication:placement-success", publicationRevision: 2));
            Assert.Equal(HttpStatusCode.Forbidden, withdrawnPlacement.StatusCode);
            Assert.Empty(await withdrawnPlacement.Content.ReadAsByteArrayAsync());
            Assert.Equal(6, evidenceSink.Events.Count);
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task UsageHistory_IsPublicationScopedAuthorizedAndPagedBeforeReturningRecords()
    {
        string directory = Path.Combine(Path.GetTempPath(), "creator-network-node-tests", Guid.NewGuid().ToString("N"));
        var reader = new TestUsageEvidenceReader(new[]
        {
            CreateUsageEvidence("publication:history-a", "request:a1", MediaPlacementUsageEvidenceKind.AuthorizationGranted),
            CreateUsageEvidence("publication:history-a", "request:a2", MediaPlacementUsageEvidenceKind.ResponseCompleted),
            CreateUsageEvidence("publication:history-b", "request:b1", MediaPlacementUsageEvidenceKind.AuthorizationGranted)
        });
        var historyAuthority = new PublicationUsageHistoryAuthority();

        try
        {
            using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseSetting("CREATORNETWORK_DATA", directory);
                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<ICreatorNetworkAccessPolicy>();
                    services.AddSingleton<ICreatorNetworkAccessPolicy, AllowAllAccessPolicy>();
                    services.AddSingleton<ICreatorMediaPlacementUsageHistoryAuthority>(historyAuthority);
                    services.AddSingleton<IMediaPlacementUsageEvidenceReader>(reader);
                });
            });
            using HttpClient client = factory.CreateClient();

            using var publicationWrite = new HttpRequestMessage(
                HttpMethod.Put, "/v1/channels/publication%3Ahistory-a")
            {
                Content = JsonContent.Create(new ChannelPublication(
                    ChannelPublication.CurrentSchema, "publication:history-a",
                    new CreatorIdentity("creator:history-a"), "History A", null,
                    "private", 1, DateTimeOffset.UtcNow))
            };
            publicationWrite.Headers.TryAddWithoutValidation("If-None-Match", "*");
            using HttpResponseMessage saved = await client.SendAsync(publicationWrite);
            Assert.Equal(HttpStatusCode.NoContent, saved.StatusCode);

            using HttpResponseMessage page = await client.GetAsync(
                "/v1/channels/publication%3Ahistory-a/usage?page=1&pageSize=1");
            Assert.Equal(HttpStatusCode.OK, page.StatusCode);
            Assert.Equal("no-store, private", page.Headers.CacheControl!.ToString());
            using System.Text.Json.JsonDocument document = System.Text.Json.JsonDocument.Parse(
                await page.Content.ReadAsStringAsync());
            Assert.Equal(2, document.RootElement.GetProperty("totalCount").GetInt32());
            Assert.Equal(1, document.RootElement.GetProperty("records").GetArrayLength());
            Assert.All(document.RootElement.GetProperty("records").EnumerateArray(), record =>
                Assert.Equal("publication:history-a", record.GetProperty("publicationId").GetString()));

            // Create a second, real publication owned by another creator. The generic
            // publication policy allows the request, but the dedicated creator-ownership
            // authority must deny this creator's attempt to inspect another creator's history.
            using var otherPublicationWrite = new HttpRequestMessage(
                HttpMethod.Put, "/v1/channels/publication%3Ahistory-b")
            {
                Content = JsonContent.Create(new ChannelPublication(
                    ChannelPublication.CurrentSchema, "publication:history-b",
                    new CreatorIdentity("creator:history-b"), "History B", null,
                    "private", 1, DateTimeOffset.UtcNow))
            };
            otherPublicationWrite.Headers.TryAddWithoutValidation("If-None-Match", "*");
            using HttpResponseMessage otherSaved = await client.SendAsync(otherPublicationWrite);
            Assert.Equal(HttpStatusCode.NoContent, otherSaved.StatusCode);

            using HttpResponseMessage denied = await client.GetAsync(
                "/v1/channels/publication%3Ahistory-b/usage");
            Assert.Equal(HttpStatusCode.NotFound, denied.StatusCode);
            // Only the successful owner read reaches the journal; the cross-creator
            // denial happens before any usage evidence is loaded.
            Assert.Equal(1, reader.ReadCount);
            Assert.Collection(
                historyAuthority.Calls,
                call =>
                {
                    Assert.Equal("creator:history-a", call.CreatorActorId);
                    Assert.Equal("publication:history-a", call.PublicationId);
                },
                call =>
                {
                    Assert.Equal("creator:history-b", call.CreatorActorId);
                    Assert.Equal("publication:history-b", call.PublicationId);
                });

            using HttpResponseMessage invalidPage = await client.GetAsync(
                "/v1/channels/publication%3Ahistory-a/usage?page=0&pageSize=201");
            Assert.Equal(HttpStatusCode.BadRequest, invalidPage.StatusCode);

            using HttpResponseMessage veryLargePage = await client.GetAsync(
                "/v1/channels/publication%3Ahistory-a/usage?page=2147483647&pageSize=200");
            Assert.Equal(HttpStatusCode.OK, veryLargePage.StatusCode);
            using System.Text.Json.JsonDocument emptyPage = System.Text.Json.JsonDocument.Parse(
                await veryLargePage.Content.ReadAsStringAsync());
            Assert.Equal(2, emptyPage.RootElement.GetProperty("totalCount").GetInt32());
            Assert.Empty(emptyPage.RootElement.GetProperty("records").EnumerateArray());
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task UsageHistory_ReturnsUnavailableWhenCreatorOwnershipAuthorityIsMissing()
    {
        string directory = Path.Combine(Path.GetTempPath(), "creator-network-node-tests", Guid.NewGuid().ToString("N"));
        var reader = new TestUsageEvidenceReader(Array.Empty<MediaPlacementUsageEvidence>());

        try
        {
            using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseSetting("CREATORNETWORK_DATA", directory);
                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<ICreatorNetworkAccessPolicy>();
                    services.AddSingleton<ICreatorNetworkAccessPolicy, AllowAllAccessPolicy>();
                    services.RemoveAll<ICreatorMediaPlacementUsageHistoryAuthority>();
                    services.AddSingleton<IMediaPlacementUsageEvidenceReader>(reader);
                });
            });
            using HttpClient client = factory.CreateClient();

            using var publicationWrite = new HttpRequestMessage(
                HttpMethod.Put, "/v1/channels/publication%3Ahistory-unconfigured")
            {
                Content = JsonContent.Create(new ChannelPublication(
                    ChannelPublication.CurrentSchema, "publication:history-unconfigured",
                    new CreatorIdentity("creator:history-unconfigured"), "Unconfigured", null,
                    "private", 1, DateTimeOffset.UtcNow))
            };
            publicationWrite.Headers.TryAddWithoutValidation("If-None-Match", "*");
            using HttpResponseMessage saved = await client.SendAsync(publicationWrite);
            Assert.Equal(HttpStatusCode.NoContent, saved.StatusCode);

            using HttpResponseMessage response = await client.GetAsync(
                "/v1/channels/publication%3Ahistory-unconfigured/usage");
            Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
            Assert.Equal(0, reader.ReadCount);
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task UsageHistory_ReturnsUnavailableWhenUsageReaderIsMissing()
    {
        string directory = Path.Combine(Path.GetTempPath(), "creator-network-node-tests", Guid.NewGuid().ToString("N"));

        try
        {
            using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseSetting("CREATORNETWORK_DATA", directory);
                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<ICreatorNetworkAccessPolicy>();
                    services.AddSingleton<ICreatorNetworkAccessPolicy, AllowAllAccessPolicy>();
                    services.AddSingleton<ICreatorMediaPlacementUsageHistoryAuthority, PublicationUsageHistoryAuthority>();
                    services.RemoveAll<IMediaPlacementUsageEvidenceReader>();
                });
            });
            using HttpClient client = factory.CreateClient();

            using var publicationWrite = new HttpRequestMessage(
                HttpMethod.Put, "/v1/channels/publication%3Ahistory-reader-unconfigured")
            {
                Content = JsonContent.Create(new ChannelPublication(
                    ChannelPublication.CurrentSchema, "publication:history-reader-unconfigured",
                    new CreatorIdentity("creator:history-reader-unconfigured"), "Reader Unconfigured", null,
                    "private", 1, DateTimeOffset.UtcNow))
            };
            publicationWrite.Headers.TryAddWithoutValidation("If-None-Match", "*");
            using HttpResponseMessage saved = await client.SendAsync(publicationWrite);
            Assert.Equal(HttpStatusCode.NoContent, saved.StatusCode);

            using HttpResponseMessage response = await client.GetAsync(
                "/v1/channels/publication%3Ahistory-reader-unconfigured/usage");
            Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
            Assert.Contains("placement_usage.host_services_unavailable", await response.Content.ReadAsStringAsync());
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    private static MediaPlacementUsageEvidence CreateUsageEvidence(
        string publicationId, string requestId, MediaPlacementUsageEvidenceKind kind) =>
        new(kind, requestId, "actor:requester", "host:history", "experience:history",
            "slot:hero", "world-media", publicationId, 1, "asset:history", "v1",
            new string('a', 64), RightsAction.Display, "public", null,
            DateTimeOffset.UtcNow);

    private sealed class TestUsageEvidenceReader(
        IReadOnlyList<MediaPlacementUsageEvidence> records) : IMediaPlacementUsageEvidenceReader
    {
        private int _readCount;
        public int ReadCount => Volatile.Read(ref _readCount);

        public Task<MediaPlacementUsageEvidencePage> ReadPageAsync(
            string publicationId, int page, int pageSize, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref _readCount);
            ArgumentException.ThrowIfNullOrWhiteSpace(publicationId);
            if (page < 1 || pageSize is < 1 or > 200)
                throw new ArgumentOutOfRangeException(nameof(page));

            MediaPlacementUsageEvidence[] matching = records
                .Where(item => string.Equals(item.PublicationId, publicationId, StringComparison.Ordinal))
                .OrderByDescending(item => item.OccurredAtUtc)
                .ThenBy(item => item.RequestId, StringComparer.Ordinal)
                .ThenBy(item => item.Kind)
                .ToArray();
            long offset = ((long)page - 1) * pageSize;
            IReadOnlyList<MediaPlacementUsageEvidence> selected = offset >= matching.Length
                ? Array.Empty<MediaPlacementUsageEvidence>()
                : matching.Skip((int)offset).Take(pageSize).ToArray();

            return Task.FromResult(new MediaPlacementUsageEvidencePage(matching.Length, selected));
        }
    }

    private sealed class PublicationUsageHistoryAuthority : ICreatorMediaPlacementUsageHistoryAuthority
    {
        public List<(string CreatorActorId, string PublicationId)> Calls { get; } = new();

        public ValueTask<bool> CanReadCreatorUsageHistoryAsync(
            HttpContext context, string creatorActorId, string publicationId, CancellationToken cancellationToken)
        {
            Calls.Add((creatorActorId, publicationId));
            return ValueTask.FromResult(
                string.Equals(creatorActorId, "creator:history-a", StringComparison.Ordinal) &&
                string.Equals(publicationId, "publication:history-a", StringComparison.Ordinal));
        }
    }

    private static MediaPlacementRequest CreatePlacementRequest(
        string resourceId,
        string digest = "0000000000000000000000000000000000000000000000000000000000000000",
        string publicationId = "publication:placement",
        long publicationRevision = 1,
        string placementId = "slot:hero",
        string requestId = "request:placement") =>
        new(
            requestId, "actor:placement", "host:placement", "experience:placement",
            placementId, "world-media", publicationId, publicationRevision, resourceId, "v1", digest,
            RightsAction.Display, "public", null, DateTimeOffset.UtcNow);

    private sealed class AllowPlacementAuthority : IMediaPlacementAuthority
    {
        public bool IsAuthorizedPlacementRequester(string requesterActorId, string hostId, string experienceId) => true;
        public bool IsAuthorizedRightsHolder(string assertedRightsHolderId, string publicationCreatorId, string publicationId) => true;
    }

    [Fact]
    public void HostComposition_RegistersIndependentAccessAndPlacementAuthorities()
    {
        var services = new ServiceCollection();

        services.AddCreatorNetworkHostAuthorization<
            TestHostAccessPolicy, TestPlacementAuthority, TestPlacementIdentityResolver>();

        Assert.Contains(services, descriptor =>
            descriptor.ServiceType == typeof(ICreatorNetworkAccessPolicy) &&
            descriptor.ImplementationType == typeof(TestHostAccessPolicy));
        Assert.Contains(services, descriptor =>
            descriptor.ServiceType == typeof(IMediaPlacementAuthority) &&
            descriptor.ImplementationType == typeof(TestPlacementAuthority));
        Assert.Contains(services, descriptor =>
            descriptor.ServiceType == typeof(ITrustedMediaPlacementIdentityResolver) &&
            descriptor.ImplementationType == typeof(TestPlacementIdentityResolver));
        Assert.DoesNotContain(services, descriptor =>
            descriptor.ImplementationType == typeof(LoopbackDevelopmentAccessPolicy));
    }

    private sealed class TestHostAccessPolicy : ICreatorNetworkAccessPolicy
    {
        public ValueTask<bool> CanReadPublicationAsync(HttpContext context, string publicationId, CancellationToken cancellationToken) =>
            ValueTask.FromResult(false);
        public ValueTask<bool> CanWritePublicationAsync(HttpContext context, ChannelPublication publication, CancellationToken cancellationToken) =>
            ValueTask.FromResult(false);
        public ValueTask<bool> CanReadAssetAsync(HttpContext context, string assetId, CancellationToken cancellationToken) =>
            ValueTask.FromResult(false);
        public ValueTask<bool> CanWriteAssetAsync(HttpContext context, string assetId, CancellationToken cancellationToken) =>
            ValueTask.FromResult(false);
    }

    private sealed class TestPlacementAuthority : IMediaPlacementAuthority
    {
        public bool IsAuthorizedPlacementRequester(string requesterActorId, string hostId, string experienceId) => false;
        public bool IsAuthorizedRightsHolder(string assertedRightsHolderId, string publicationCreatorId, string publicationId) => false;
    }

    private sealed class RecordingEvidenceSink : IMediaPlacementUsageEvidenceSink
    {
        private readonly System.Collections.Concurrent.ConcurrentQueue<MediaPlacementUsageEvidence> _events = new();
        private readonly System.Threading.Tasks.TaskCompletionSource<int> _responseLifecyclesCompleted =
            new(System.Threading.Tasks.TaskCreationOptions.RunContinuationsAsynchronously);
        private int _completedResponses;

        public IReadOnlyCollection<MediaPlacementUsageEvidence> Events => _events.ToArray();

        public Task<int> WaitForResponseLifecycleCompletionAsync(TimeSpan timeout) =>
            _responseLifecyclesCompleted.Task.WaitAsync(timeout);

        public ValueTask RecordAsync(MediaPlacementUsageEvidence evidence, CancellationToken cancellationToken)
        {
            _events.Enqueue(evidence);
            if (evidence.Kind is MediaPlacementUsageEvidenceKind.ResponseCompleted or MediaPlacementUsageEvidenceKind.ResponseAborted)
            {
                int completed = Interlocked.Increment(ref _completedResponses);
                if (completed >= 2)
                    _responseLifecyclesCompleted.TrySetResult(completed);
            }
            return ValueTask.CompletedTask;
        }
    }

    private sealed class TestPlacementIdentityResolver : ITrustedMediaPlacementIdentityResolver
    {
        public ValueTask<string?> ResolveRequesterActorIdAsync(
            HttpContext context, CancellationToken cancellationToken) =>
            ValueTask.FromResult<string?>("actor:placement");
    }

    private sealed class MismatchedPlacementIdentityResolver : ITrustedMediaPlacementIdentityResolver
    {
        public ValueTask<string?> ResolveRequesterActorIdAsync(
            HttpContext context, CancellationToken cancellationToken) =>
            ValueTask.FromResult<string?>("actor:authenticated-host");
    }


    private static ChannelPublication CreatePublication(long revision) =>
        new(
            ChannelPublication.CurrentSchema,
            "publication:conditional",
            new CreatorIdentity("creator:conditional"),
            "Conditional publication",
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

    private sealed class DenyAllAccessPolicy : ICreatorNetworkAccessPolicy
    {
        private int _decisionCount;
        public int DecisionCount => Volatile.Read(ref _decisionCount);

        public ValueTask<bool> CanReadPublicationAsync(
            HttpContext context, string publicationId, CancellationToken cancellationToken) => Deny();

        public ValueTask<bool> CanWritePublicationAsync(
            HttpContext context, ChannelPublication publication, CancellationToken cancellationToken) => Deny();

        public ValueTask<bool> CanReadAssetAsync(
            HttpContext context, string assetId, CancellationToken cancellationToken) => Deny();

        public ValueTask<bool> CanWriteAssetAsync(
            HttpContext context, string assetId, CancellationToken cancellationToken) => Deny();

        private ValueTask<bool> Deny()
        {
            Interlocked.Increment(ref _decisionCount);
            return ValueTask.FromResult(false);
        }
    }
}
