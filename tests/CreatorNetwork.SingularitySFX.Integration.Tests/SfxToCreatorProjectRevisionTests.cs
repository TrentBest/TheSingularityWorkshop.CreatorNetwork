using System.Net.Http;
using CreatorNetwork.Authoring;
using CreatorNetwork.Contracts;
using CreatorNetwork.Node;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SingularitySFX.Core.Encoding;
using SingularitySFX.Core.Synthesis;
using Xunit;

namespace CreatorNetwork.SingularitySFX.Integration.Tests;

/// <summary>
/// Exercises the real SingularitySFX offline authoring primitive through the actual
/// Creator Node media routes and the immutable local project repository.
/// The test host policy and owner scope are fixtures, not production authentication.
/// </summary>
public sealed class SfxToCreatorProjectRevisionTests
{
    private const string SingularitySfxSourceRevision =
        "758b9b02ae4a8de0add4924b2e19d55561a57b5d18d4f4e10f614416da7cd0df";

    [Fact]
    public async Task RenderedWave_IsUploadedVerifiedAndCommittedAsImmutableProjectRevision()
    {
        string dataDirectory = Path.Combine(
            Path.GetTempPath(), "creator-network-sfx-integration-" + Guid.NewGuid().ToString("N"));
        string projectDirectory = Path.Combine(dataDirectory, "projects");
        Directory.CreateDirectory(dataDirectory);

        try
        {
            using var factory = new TestNodeFactory(dataDirectory);
            using HttpClient http = factory.CreateClient();
            var node = new CreatorNodeClient(http, new Uri("http://localhost/"));

            var request = new SineToneRequest(
                SampleRateHz: 48_000,
                FrequencyHz: 440.0,
                DurationSeconds: 0.125,
                Amplitude: 0.35,
                PhaseRadians: 0.0);
            RenderedSignal signal = new SineToneRenderer().Render(request);
            signal = new LinearAdsrEnvelopeProcessor().Apply(
                signal,
                new LinearAdsrEnvelopeRequest(
                    AttackSeconds: 0.01,
                    DecaySeconds: 0.015,
                    SustainLevel: 0.65,
                    ReleaseSeconds: 0.02));
            signal = new LinearGainProcessor().Apply(
                signal,
                new LinearGainRequest(AmplitudeRatio: 0.8));
            signal = new TremoloProcessor().Apply(
                signal,
                new TremoloRequest(RateHz: 5.0, Depth: 0.15));
            signal = new LowPassFilterProcessor().Apply(
                signal,
                new LowPassFilterRequest(CutoffHz: 8_000.0));
            signal = new HighPassFilterProcessor().Apply(
                signal,
                new HighPassFilterRequest(CutoffHz: 40.0));
            signal = new BandPassFilterProcessor().Apply(
                signal,
                new BandPassFilterRequest(CenterFrequencyHz: 440.0, Q: 1.0));
            signal = new NotchFilterProcessor().Apply(
                signal,
                new NotchFilterRequest(CenterFrequencyHz: 60.0, Q: 2.0));
            WaveAudioArtifact wave = new Pcm16WaveEncoder().Encode(signal);
            byte[] expectedBytes = wave.Bytes.ToArray();

            Assert.Equal("audio/wav", wave.ContentType);
            Assert.Equal(6_000, wave.FrameCount);
            Assert.Equal(expectedBytes.Length, 44 + (wave.FrameCount * sizeof(short)));

            const string assetId = "hermit-tone-440hz-pcm16";
            MediaAssetDescriptor descriptor = await node.UploadAsync(
                assetId,
                wave.ContentType,
                _ => ValueTask.FromResult<Stream>(new MemoryStream(expectedBytes, writable: false)),
                expectedBytes.Length,
                wave.Sha256);

            Assert.Equal(assetId, descriptor.AssetId);
            Assert.Equal(expectedBytes.Length, descriptor.LengthBytes);
            Assert.Equal(wave.Sha256, descriptor.Sha256);

            ContentReference finalizedAsset = node.CreateContentReference(descriptor);
            var operation = new CreatorEditOperation(
                operationId: "sfx-render-and-encode-001",
                operation: "render-and-encode",
                actorId: "test-host:creator-session-001",
                occurredAt: DateTimeOffset.UtcNow,
                inputAssetIds: Array.Empty<string>(),
                outputAssetIds: new[] { assetId },
                toolId: "SingularitySFX.Core.SineToneRenderer+LinearAdsrEnvelopeProcessor+LinearGainProcessor+TremoloProcessor+LowPassFilterProcessor+HighPassFilterProcessor+BandPassFilterProcessor+NotchFilterProcessor+Pcm16WaveEncoder",
                toolVersion: SingularitySfxSourceRevision);
            var revision = new CreatorProjectRevision(
                CreatorProjectRevision.CurrentSchema,
                projectId: "hermit-audio-proof",
                creator: new CreatorIdentity("creator-hermit"),
                title: "Hermit — 440 Hz sound cue",
                revision: 1,
                parentRevision: null,
                updatedAt: DateTimeOffset.UtcNow,
                assets: new[] { finalizedAsset },
                operations: new[] { operation });

            var availability = new NodeAssetAvailability(node);
            var repository = new FileCreatorProjectRepository(projectDirectory, availability);
            var commitRequest = new CreatorProjectCommitRequest(
                ownerScopeId: "test-owner-scope:creator-session-001",
                commitAttemptId: "sfx-render-commit-001",
                expectedHeadRevision: null,
                revision: revision);

            CreatorProjectCommitResult committed = await repository.CommitAsync(commitRequest);

            Assert.Equal(CreatorProjectCommitStatus.Committed, committed.Status);
            Assert.Equal(1, committed.Receipt!.Revision);

            CreatorProjectCommitResult replay = await repository.CommitAsync(commitRequest);
            Assert.Equal(CreatorProjectCommitStatus.Replayed, replay.Status);
            Assert.Equal(committed.Receipt, replay.Receipt);

            CreatorProjectReadResult read = await repository.ReadAsync(
                "test-owner-scope:creator-session-001", "hermit-audio-proof");

            Assert.Equal(CreatorProjectReadStatus.Found, read.Status);
            CreatorProjectRevision stored = Assert.Single(read.Revisions);
            Assert.Equal(1, stored.Revision);
            Assert.Equal(assetId, Assert.Single(stored.Assets).Id);
            Assert.Equal(wave.Sha256, stored.Assets[0].Sha256);
            Assert.Equal(SingularitySfxSourceRevision, Assert.Single(stored.Operations).ToolVersion);

            // A fresh consumer read verifies the bytes from Creator Node independently
            // of the in-memory WaveAudioArtifact returned by the specialist.
            await using var downloaded = new MemoryStream();
            await node.DownloadVerifiedAsync(stored.Assets[0], downloaded);
            Assert.Equal(expectedBytes, downloaded.ToArray());
        }
        finally
        {
            if (Directory.Exists(dataDirectory))
                Directory.Delete(dataDirectory, recursive: true);
        }
    }

    private sealed class TestNodeFactory(string dataDirectory) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["CREATORNETWORK_DATA"] = dataDirectory
                }));

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<ICreatorNetworkAccessPolicy>();
                services.AddSingleton<ICreatorNetworkAccessPolicy, TestAccessPolicy>();
            });
        }
    }

    /// <summary>Test-only authorization seam; it must never be registered by a production host.</summary>
    private sealed class TestAccessPolicy : ICreatorNetworkAccessPolicy
    {
        public ValueTask<bool> CanReadPublicationAsync(
            Microsoft.AspNetCore.Http.HttpContext context,
            string publicationId,
            CancellationToken cancellationToken) => ValueTask.FromResult(true);

        public ValueTask<bool> CanWritePublicationAsync(
            Microsoft.AspNetCore.Http.HttpContext context,
            ChannelPublication publication,
            CancellationToken cancellationToken) => ValueTask.FromResult(true);

        public ValueTask<bool> CanReadAssetAsync(
            Microsoft.AspNetCore.Http.HttpContext context,
            string assetId,
            CancellationToken cancellationToken) => ValueTask.FromResult(true);

        public ValueTask<bool> CanWriteAssetAsync(
            Microsoft.AspNetCore.Http.HttpContext context,
            string assetId,
            CancellationToken cancellationToken) => ValueTask.FromResult(true);
    }

    private sealed class NodeAssetAvailability(CreatorNodeClient node) : ICreatorProjectAssetAvailability
    {
        public async Task<IReadOnlyList<string>> FindMissingAssetsAsync(
            IReadOnlyList<ContentReference> assets,
            CancellationToken cancellationToken = default)
        {
            var missing = new List<string>();
            foreach (ContentReference asset in assets)
            {
                if (!asset.LengthBytes.HasValue || string.IsNullOrWhiteSpace(asset.Sha256))
                {
                    missing.Add(asset.Id);
                    continue;
                }

                try
                {
                    await node.DownloadVerifiedAsync(asset, Stream.Null, cancellationToken);
                }
                catch (Exception exception) when (
                    exception is HttpRequestException or InvalidDataException or ArgumentException)
                {
                    missing.Add(asset.Id);
                }
            }

            return missing;
        }
    }
}
