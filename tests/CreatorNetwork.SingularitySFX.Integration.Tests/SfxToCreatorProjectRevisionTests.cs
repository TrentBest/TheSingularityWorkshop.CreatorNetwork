using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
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
        "60ee8490294638ee2ebbdf1e2bc25bb1442ea85217800234c9f691a08465a75a";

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
            var pipeline = new SignalProcessorPipeline(
            [
                new SignalProcessorStage("adsr-envelope", input =>
                    new LinearAdsrEnvelopeProcessor().Apply(
                        input,
                        new LinearAdsrEnvelopeRequest(
                            AttackSeconds: 0.01,
                            DecaySeconds: 0.015,
                            SustainLevel: 0.65,
                            ReleaseSeconds: 0.02))),
                new SignalProcessorStage("linear-gain", input =>
                    new LinearGainProcessor().Apply(
                        input,
                        new LinearGainRequest(AmplitudeRatio: 0.8))),
                new SignalProcessorStage("tremolo", input =>
                    new TremoloProcessor().Apply(
                        input,
                        new TremoloRequest(RateHz: 5.0, Depth: 0.15))),
                new SignalProcessorStage("low-pass", input =>
                    new LowPassFilterProcessor().Apply(
                        input,
                        new LowPassFilterRequest(CutoffHz: 8_000.0))),
                new SignalProcessorStage("high-pass", input =>
                    new HighPassFilterProcessor().Apply(
                        input,
                        new HighPassFilterRequest(CutoffHz: 40.0))),
                new SignalProcessorStage("band-pass", input =>
                    new BandPassFilterProcessor().Apply(
                        input,
                        new BandPassFilterRequest(CenterFrequencyHz: 440.0, Q: 1.0))),
                new SignalProcessorStage("notch", input =>
                    new NotchFilterProcessor().Apply(
                        input,
                        new NotchFilterRequest(CenterFrequencyHz: 60.0, Q: 2.0)))
            ]);
            signal = pipeline.Apply(signal);
            Assert.Equal(
                new[] { "adsr-envelope", "linear-gain", "tremolo", "low-pass", "high-pass", "band-pass", "notch" },
                pipeline.StageIds);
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
                toolId: "SingularitySFX.Core.SineToneRenderer+SignalProcessorPipeline+LinearAdsrEnvelopeProcessor+LinearGainProcessor+TremoloProcessor+LowPassFilterProcessor+HighPassFilterProcessor+BandPassFilterProcessor+NotchFilterProcessor+Pcm16WaveEncoder",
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
            byte[] readBackBytes = downloaded.ToArray();
            Assert.Equal(expectedBytes, readBackBytes);

            // Optional CI export: retain the exact bytes that passed independent
            // Creator Node read-back so downstream static review packaging never
            // regenerates or substitutes media from metadata alone.
            string? wavePath = Environment.GetEnvironmentVariable("SINGULARITY_SFX_WAV_PATH");
            if (!string.IsNullOrWhiteSpace(wavePath))
            {
                string fullWavePath = Path.GetFullPath(wavePath);
                Directory.CreateDirectory(Path.GetDirectoryName(fullWavePath)!);
                await File.WriteAllBytesAsync(fullWavePath, readBackBytes);
            }

            // Hermit can consume this evidence only after the integration test has
            // independently verified the stored bytes, immutable revision, and replay.
            // The report contains metadata and digests, never the media bytes or credentials.
            string? evidencePath = Environment.GetEnvironmentVariable("SINGULARITY_SFX_EVIDENCE_PATH");
            if (!string.IsNullOrWhiteSpace(evidencePath))
            {
                string? creatorNetworkSourceRevision = Environment.GetEnvironmentVariable("CREATORNETWORK_SOURCE_REVISION");
                if (creatorNetworkSourceRevision is null || creatorNetworkSourceRevision.Length != 40 ||
                    creatorNetworkSourceRevision.Any(character => !Uri.IsHexDigit(character)) ||
                    creatorNetworkSourceRevision != creatorNetworkSourceRevision.ToLowerInvariant())
                {
                    throw new InvalidOperationException("A full lowercase CreatorNetwork source commit is required for evidence export.");
                }

                const string inputDescriptor =
                    "sampleRateHz=48000;frequencyHz=440;durationSeconds=0.125;amplitude=0.35;phaseRadians=0;" +
                    "stages=adsr-envelope,linear-gain,tremolo,low-pass,high-pass,band-pass,notch";
                string inputDigest = Convert.ToHexString(
                    SHA256.HashData(Encoding.UTF8.GetBytes(inputDescriptor))).ToLowerInvariant();
                string readBackDigest = Convert.ToHexString(SHA256.HashData(readBackBytes)).ToLowerInvariant();

                var evidence = new
                {
                    schema = "singularitysfx.creator-project-proof/1",
                    occurredAt = DateTimeOffset.UtcNow,
                    sourceRevision = SingularitySfxSourceRevision,
                    creatorNetworkSourceRevision,
                    inputDescriptor,
                    inputDigest = "sha-256:" + inputDigest,
                    sampleRateHz = request.SampleRateHz,
                    frequencyHz = request.FrequencyHz,
                    durationSeconds = request.DurationSeconds,
                    amplitude = request.Amplitude,
                    phaseRadians = request.PhaseRadians,
                    stageIds = pipeline.StageIds,
                    frameCount = wave.FrameCount,
                    contentType = wave.ContentType,
                    byteLength = expectedBytes.Length,
                    artifactId = assetId,
                    artifactDigest = "sha-256:" + wave.Sha256.ToLowerInvariant(),
                    readBackDigest = "sha-256:" + readBackDigest,
                    projectId = "hermit-audio-proof",
                    projectRevision = stored.Revision,
                    operationId = "sfx-render-and-encode-001",
                    replayStatus = replay.Status.ToString()
                };

                string fullEvidencePath = Path.GetFullPath(evidencePath);
                Directory.CreateDirectory(Path.GetDirectoryName(fullEvidencePath)!);
                await File.WriteAllTextAsync(
                    fullEvidencePath,
                    JsonSerializer.Serialize(evidence, new JsonSerializerOptions { WriteIndented = true }));
            }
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
