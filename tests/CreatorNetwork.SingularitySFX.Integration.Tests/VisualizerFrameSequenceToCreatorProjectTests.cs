using System.Security.Cryptography;
using System.Text.Json;
using CreatorNetwork.Authoring;
using CreatorNetwork.Contracts;
using CreatorNetwork.Node;
using Xunit;

namespace CreatorNetwork.SingularitySFX.Integration.Tests;

/// <summary>
/// Proves a Visualize animatic can be validated, ingested into the existing media store,
/// read back byte-for-byte, and bound to the existing immutable owner-scoped project history.
/// </summary>
public sealed class VisualizerFrameSequenceToCreatorProjectTests
{
    [Fact]
    public async Task ValidatedAnimatic_IsStoredReadBackAndCommittedAsImmutableProjectRevision()
    {
        string root = Path.Combine(Path.GetTempPath(), "creator-network-visualize-" + Guid.NewGuid().ToString("N"));
        string mediaDirectory = Path.Combine(root, "media");
        string projectDirectory = Path.Combine(root, "projects");
        Directory.CreateDirectory(root);

        try
        {
            byte[][] frameBytes =
            [
                System.Text.Encoding.UTF8.GetBytes("<svg xmlns=\"http://www.w3.org/2000/svg\"><text>Opening</text></svg>"),
                System.Text.Encoding.UTF8.GetBytes("<svg xmlns=\"http://www.w3.org/2000/svg\"><text>First lap</text></svg>")
            ];

            var frameDescriptors = frameBytes.Select((bytes, index) =>
                new VisualizerFrameSequenceFrameDescriptor(
                    index, index * 1_000_000L, 1_000_000L,
                    VisualizerFrameSequencePackage.SvgMediaType,
                    bytes.LongLength, Hash(bytes))).ToArray();

            byte[] unsignedManifest = JsonSerializer.SerializeToUtf8Bytes(new
            {
                schema = VisualizerFrameSequencePackage.VisualizeManifestSchema,
                sequenceId = "hermits-first-lap",
                representation = VisualizerFrameSequencePackage.AnimaticRepresentation,
                width = 800,
                height = 600,
                sourceSceneId = "model-railway-layout",
                sourceSessionId = "railway-session-001",
                sourceRevision = "experience-revision-17",
                rendererRevision = "visualize-revision-23",
                backendName = "cpu-svg",
                backendApi = "svg",
                frames = frameDescriptors.Select(frame => new
                {
                    frameIndex = frame.FrameIndex,
                    presentationTimestampTicks = frame.PresentationTimestampTicks,
                    durationTicks = frame.DurationTicks,
                    mediaType = frame.MediaType,
                    byteLength = frame.ByteLength,
                    sha256 = frame.Sha256
                }),
                sequenceSha256 = string.Empty
            });

            string sequenceDigest = VisualizerFrameSequencePackageValidator.ComputeSequenceDigest(unsignedManifest, frameBytes);
            var package = new VisualizerFrameSequencePackage(
                VisualizerFrameSequencePackage.CurrentSchema,
                VisualizerFrameSequencePackage.VisualizeManifestSchema,
                "hermits-first-lap",
                VisualizerFrameSequencePackage.AnimaticRepresentation,
                800, 600,
                "model-railway-layout",
                "railway-session-001",
                "experience-revision-17",
                "visualize-revision-23",
                "cpu-svg",
                "svg",
                frameDescriptors,
                unsignedManifest,
                sequenceDigest);

            byte[] finalizedManifest = JsonSerializer.SerializeToUtf8Bytes(new
            {
                schema = VisualizerFrameSequencePackage.VisualizeManifestSchema,
                sequenceId = package.SequenceId,
                representation = package.Representation,
                width = package.Width,
                height = package.Height,
                sourceSceneId = package.SourceSceneId,
                sourceSessionId = package.SourceSessionId,
                sourceRevision = package.SourceRevision,
                rendererRevision = package.RendererRevision,
                backendName = package.BackendName,
                backendApi = package.BackendApi,
                frames = package.Frames.Select(frame => new
                {
                    frameIndex = frame.FrameIndex,
                    presentationTimestampTicks = frame.PresentationTimestampTicks,
                    durationTicks = frame.DurationTicks,
                    mediaType = frame.MediaType,
                    byteLength = frame.ByteLength,
                    sha256 = frame.Sha256
                }),
                sequenceSha256 = package.SequenceSha256
            });

            var store = new FileMediaStore(mediaDirectory);
            var ingestor = new VisualizerFrameSequenceMediaIngestor(store);
            IReadOnlyList<ContentReference> references = await ingestor.IngestAsync(
                "hermit-first-lap-rev-1", package, finalizedManifest, frameBytes);

            Assert.Equal(frameBytes.Length + 1, references.Count);
            Assert.Equal(VisualizerFrameSequenceMediaIngestor.ManifestMediaType, references[0].MediaType);
            Assert.Equal(sequenceDigest, references[0].Version);

            // Ingest is idempotent for the same immutable namespace and exact content.
            IReadOnlyList<ContentReference> replayedReferences = await ingestor.IngestAsync(
                "hermit-first-lap-rev-1", package, finalizedManifest, frameBytes);
            Assert.Equal(references.Select(asset => asset.Id), replayedReferences.Select(asset => asset.Id));

            // Independently reopen every stored asset and compare exact bytes and digests.
            byte[][] expectedAssets = [finalizedManifest, .. frameBytes];
            for (int i = 0; i < references.Count; i++)
            {
                await using FileStream stream = store.OpenRead(references[i].Id)!;
                using var output = new MemoryStream();
                await stream.CopyToAsync(output);
                byte[] actual = output.ToArray();
                Assert.Equal(expectedAssets[i], actual);
                Assert.Equal(Hash(expectedAssets[i]), references[i].Sha256);
            }

            var operation = new CreatorEditOperation(
                "visualize-animatic-ingest-001",
                "render-and-ingest-animatic",
                "test-host:hermit-session-001",
                DateTimeOffset.UtcNow,
                Array.Empty<string>(),
                references.Select(asset => asset.Id).ToArray(),
                "TheSingularityWorkshop.Visualize.VisualizerFrameSequenceExporter",
                "visualize.frame-sequence.v1");

            var revision = new CreatorProjectRevision(
                CreatorProjectRevision.CurrentSchema,
                "hermits-first-lap",
                new CreatorIdentity("creator-hermit"),
                "Hermit's First Lap — experimental animatic",
                1,
                null,
                DateTimeOffset.UtcNow,
                references,
                new[] { operation });

            var repository = new FileCreatorProjectRepository(
                projectDirectory, new FileStoreAssetAvailability(store));
            var request = new CreatorProjectCommitRequest(
                "test-owner-scope:hermit-session-001",
                "visualize-animatic-commit-001",
                null,
                revision);

            CreatorProjectCommitResult committed = await repository.CommitAsync(request);
            Assert.Equal(CreatorProjectCommitStatus.Committed, committed.Status);

            CreatorProjectReadResult read = await repository.ReadAsync(
                "test-owner-scope:hermit-session-001", "hermits-first-lap");
            Assert.Equal(CreatorProjectReadStatus.Found, read.Status);
            CreatorProjectRevision storedRevision = Assert.Single(read.Revisions);
            Assert.Equal(references.Select(asset => asset.Id), storedRevision.Assets.Select(asset => asset.Id));
            Assert.Equal(sequenceDigest, storedRevision.Assets[0].Version);
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task IngestRejectsTamperedFrameBeforeWritingAnyAsset()
    {
        string directory = Path.Combine(Path.GetTempPath(), "creator-network-visualize-reject-" + Guid.NewGuid().ToString("N"));
        try
        {
            byte[] unsignedManifest = System.Text.Encoding.UTF8.GetBytes("{}");
            byte[] original = System.Text.Encoding.UTF8.GetBytes("<svg>original</svg>");
            byte[] tampered = System.Text.Encoding.UTF8.GetBytes("<svg>tampered</svg>");
            var descriptor = new VisualizerFrameSequenceFrameDescriptor(
                0, 0, 1, VisualizerFrameSequencePackage.SvgMediaType,
                original.Length, Hash(original));
            byte[][] originalFrames = [original];
            var package = new VisualizerFrameSequencePackage(
                VisualizerFrameSequencePackage.CurrentSchema,
                VisualizerFrameSequencePackage.VisualizeManifestSchema,
                "tamper-check", VisualizerFrameSequencePackage.AnimaticRepresentation,
                800, 600, "scene", "session", "source-rev", "renderer-rev",
                "cpu-svg", "svg", new[] { descriptor }, unsignedManifest,
                VisualizerFrameSequencePackageValidator.ComputeSequenceDigest(unsignedManifest, originalFrames));

            var store = new FileMediaStore(directory);
            var ingestor = new VisualizerFrameSequenceMediaIngestor(store);
            await Assert.ThrowsAsync<VisualizerFrameSequencePackageValidationException>(() =>
                ingestor.IngestAsync("test-tamper", package, System.Text.Encoding.UTF8.GetBytes("{}"), [tampered]));

            Assert.Null(await store.GetDescriptorAsync("test-tamper:tamper-check:manifest", CancellationToken.None));
            Assert.Null(await store.GetDescriptorAsync("test-tamper:tamper-check:frame-000000", CancellationToken.None));
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    private static string Hash(byte[] bytes) =>
        Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();

    private sealed class FileStoreAssetAvailability(FileMediaStore store) : ICreatorProjectAssetAvailability
    {
        public async Task<IReadOnlyList<string>> FindMissingAssetsAsync(
            IReadOnlyList<ContentReference> assets,
            CancellationToken cancellationToken = default)
        {
            var missing = new List<string>();
            foreach (ContentReference asset in assets)
            {
                MediaAssetDescriptor? descriptor = await store.GetDescriptorAsync(asset.Id, cancellationToken);
                if (descriptor is null ||
                    descriptor.LengthBytes != asset.LengthBytes ||
                    !string.Equals(descriptor.MediaType, asset.MediaType, StringComparison.Ordinal) ||
                    !string.Equals(descriptor.Sha256, asset.Sha256, StringComparison.Ordinal))
                    missing.Add(asset.Id);
            }
            return missing;
        }
    }
}
