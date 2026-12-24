using System.Security.Cryptography;
using System.Text.Json;
using CreatorNetwork.Authoring;
using CreatorNetwork.Contracts;
using CreatorNetwork.Node;
using Xunit;
using TheSingularityWorkshop.Visualize;
using System.Numerics;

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
                })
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
    public async Task ActualVisualizeExporterArtifact_IsIngestedAndBoundToImmutableProjectRevision()
    {
        string root = Path.Combine(Path.GetTempPath(), "creator-network-real-visualize-" + Guid.NewGuid().ToString("N"));
        string mediaDirectory = Path.Combine(root, "media");
        string projectDirectory = Path.Combine(root, "projects");
        Directory.CreateDirectory(root);

        try
        {
            var resources = new VisualizerResourceCatalog();
            var geometryId = new VisualizerResourceId(1);
            resources.SetGeometry(geometryId, new VisualizerGeometry(1,
            [
                new VisualizerVertex(new Vector3(-0.5f, -0.5f, 0), Vector3.UnitZ, Vector2.Zero, Vector4.One),
                new VisualizerVertex(new Vector3(0.5f, -0.5f, 0), Vector3.UnitZ, Vector2.UnitX, Vector4.One),
                new VisualizerVertex(new Vector3(0.5f, 0.5f, 0), Vector3.UnitZ, Vector2.One, Vector4.One),
                new VisualizerVertex(new Vector3(-0.5f, 0.5f, 0), Vector3.UnitZ, Vector2.UnitY, Vector4.One)
            ], [0, 1, 2, 0, 2, 3]));

            var trackMaterial = new VisualizerResourceId(10);
            var locomotiveMaterial = new VisualizerResourceId(11);
            resources.SetMaterial(trackMaterial, new VisualizerMaterial(1, new Vector4(0.18f, 0.20f, 0.24f, 1f)));
            resources.SetMaterial(locomotiveMaterial, new VisualizerMaterial(1, new Vector4(0.82f, 0.25f, 0.13f, 1f)));

            var inputs = new List<VisualizerFrameSequenceInput>();
            for (int index = 0; index < 3; index++)
            {
                float position = -0.35f + index * 0.25f;
                var commands = new List<VisualizerDrawCommand>
                {
                    new(geometryId, trackMaterial,
                        Matrix4x4.CreateScale(1.5f, 0.08f, 1f) * Matrix4x4.CreateTranslation(0, -0.45f, 0.2f),
                        6, 0, 0, VisualizerRepresentation.Near,
                        entity: new VisualizerEntityId(100), partId: new VisualizerEntityPartId(1)),
                    new(geometryId, locomotiveMaterial,
                        Matrix4x4.CreateScale(0.32f, 0.24f, 1f) * Matrix4x4.CreateTranslation(position, -0.15f, 0.1f),
                        6, 0, 0, VisualizerRepresentation.Near,
                        entity: new VisualizerEntityId(200), partId: new VisualizerEntityPartId(1))
                };
                var frame = new VisualizerFrame(
                    new VisualizerView(new Vector3(0, 0, 3), Matrix4x4.Identity, Matrix4x4.Identity),
                    commands);
                inputs.Add(new VisualizerFrameSequenceInput(
                    index, frame, resources, "model-railway-layout",
                    "visualize-exporter-test-session", "experience-revision-17",
                    index * TimeSpan.TicksPerSecond, TimeSpan.TicksPerSecond,
                    "visualize-exporter-test-revision"));
            }

            // This is the real production Visualize exporter, not a hand-authored SVG fixture.
            VisualizerFrameSequenceArtifact artifact = VisualizerFrameSequenceExporter.Export(
                "hermits-first-lap-real-export", inputs, width: 800, height: 450, background: "#101827");

            byte[][] frameBytes = artifact.Frames.Select(frame => frame.Content.ToArray()).ToArray();
            var descriptors = artifact.Frames.Select(frame => new VisualizerFrameSequenceFrameDescriptor(
                frame.FrameIndex, frame.PresentationTimestampTicks, frame.DurationTicks,
                frame.MediaType, frame.Content.Length, frame.Sha256)).ToArray();

            var package = new VisualizerFrameSequencePackage(
                VisualizerFrameSequencePackage.CurrentSchema,
                VisualizerFrameSequencePackage.VisualizeManifestSchema,
                artifact.SequenceId,
                artifact.Representation,
                artifact.Width,
                artifact.Height,
                artifact.SourceSceneId,
                artifact.SourceSessionId,
                artifact.SourceRevision,
                artifact.RendererRevision,
                artifact.BackendName,
                artifact.BackendApi,
                descriptors,
                artifact.UnsignedManifestBytes,
                artifact.SequenceSha256);

            byte[] finalizedManifest = System.Text.Encoding.UTF8.GetBytes(artifact.ManifestJson);
            var store = new FileMediaStore(mediaDirectory);
            var ingestor = new VisualizerFrameSequenceMediaIngestor(store);
            IReadOnlyList<ContentReference> references = await ingestor.IngestAsync(
                "hermit-first-lap-real-export-rev-1", package, finalizedManifest, frameBytes);

            Assert.Equal(artifact.Frames.Count + 1, references.Count);
            Assert.Equal(artifact.SequenceSha256, references[0].Version);

            var operation = new CreatorEditOperation(
                "visualize-real-export-ingest-001",
                "render-and-ingest-animatic",
                "test-host:hermit-session-001",
                DateTimeOffset.UtcNow,
                Array.Empty<string>(),
                references.Select(asset => asset.Id).ToArray(),
                "TheSingularityWorkshop.Visualize.VisualizerFrameSequenceExporter",
                artifact.RendererRevision);

            var revision = new CreatorProjectRevision(
                CreatorProjectRevision.CurrentSchema,
                artifact.SequenceId,
                new CreatorIdentity("creator-hermit"),
                "Hermit's First Lap — Visualize exporter proof",
                1,
                null,
                DateTimeOffset.UtcNow,
                references,
                new[] { operation });

            var repository = new FileCreatorProjectRepository(
                projectDirectory, new FileStoreAssetAvailability(store));
            var request = new CreatorProjectCommitRequest(
                "test-owner-scope:hermit-session-001",
                "visualize-real-export-commit-001",
                null,
                revision);

            CreatorProjectCommitResult committed = await repository.CommitAsync(request);
            Assert.Equal(CreatorProjectCommitStatus.Committed, committed.Status);

            CreatorProjectReadResult read = await repository.ReadAsync(
                "test-owner-scope:hermit-session-001", artifact.SequenceId);
            Assert.Equal(CreatorProjectReadStatus.Found, read.Status);
            CreatorProjectRevision storedRevision = Assert.Single(read.Revisions);
            Assert.Equal(references.Select(asset => asset.Id), storedRevision.Assets.Select(asset => asset.Id));

            // Independent read-back proves the stored manifest and each rendered SVG are exact.
            byte[][] expectedAssets = [finalizedManifest, .. frameBytes];
            for (int index = 0; index < references.Count; index++)
            {
                await using FileStream stream = store.OpenRead(references[index].Id)!;
                using var output = new MemoryStream();
                await stream.CopyToAsync(output);
                byte[] actual = output.ToArray();
                Assert.Equal(expectedAssets[index], actual);
                Assert.Equal(Hash(expectedAssets[index]), references[index].Sha256);
            }

            // CI can project this exact exporter output into a portable, read-only review package.
            WriteReviewPackage(artifact, references);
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


    private static void WriteReviewPackage(
        VisualizerFrameSequenceArtifact artifact,
        IReadOnlyList<ContentReference> references)
    {
        string? outputDirectory = Environment.GetEnvironmentVariable("CREATORNETWORK_VISUALIZE_REVIEW_PATH");
        if (string.IsNullOrWhiteSpace(outputDirectory))
            return;

        Directory.CreateDirectory(outputDirectory);
        File.WriteAllText(Path.Combine(outputDirectory, "manifest.json"), artifact.ManifestJson);
        File.WriteAllBytes(Path.Combine(outputDirectory, "unsigned-manifest.bin"), artifact.UnsignedManifestBytes);

        var frameRecords = new List<object>();
        for (int index = 0; index < artifact.Frames.Count; index++)
        {
            VisualizerFrameSequenceFrame frame = artifact.Frames[index];
            string fileName = $"frame-{frame.FrameIndex:D6}.svg";
            File.WriteAllBytes(Path.Combine(outputDirectory, fileName), frame.Content.ToArray());
            ContentReference reference = references[index + 1];
            frameRecords.Add(new
            {
                frameIndex = frame.FrameIndex,
                presentationTimestampTicks = frame.PresentationTimestampTicks,
                durationTicks = frame.DurationTicks,
                file = fileName,
                mediaType = frame.MediaType,
                byteLength = frame.Content.Length,
                sha256 = frame.Sha256,
                contentReference = new { reference.Id, reference.Sha256, reference.LengthBytes, reference.MediaType }
            });
        }

        var review = new
        {
            schema = "creatornetwork.visualize-animatic-review.v1",
            creatorNetworkSourceRevision = Environment.GetEnvironmentVariable("CREATORNETWORK_SOURCE_REVISION"),
            visualizeSourceRevision = Environment.GetEnvironmentVariable("VISUALIZE_SOURCE_REVISION"),
            projectId = artifact.SequenceId,
            projectRevision = 1,
            sequenceId = artifact.SequenceId,
            representation = artifact.Representation,
            width = artifact.Width,
            height = artifact.Height,
            sourceSceneId = artifact.SourceSceneId,
            sourceSessionId = artifact.SourceSessionId,
            sourceRevision = artifact.SourceRevision,
            rendererRevision = artifact.RendererRevision,
            backendName = artifact.BackendName,
            backendApi = artifact.BackendApi,
            sequenceSha256 = artifact.SequenceSha256,
            manifestSha256 = Hash(System.Text.Encoding.UTF8.GetBytes(artifact.ManifestJson)),
            unsignedManifestSha256 = Hash(artifact.UnsignedManifestBytes),
            manifestContentReference = new
            {
                references[0].Id,
                references[0].Sha256,
                references[0].LengthBytes,
                references[0].MediaType
            },
            authoredTestScene = true,
            liveExperienceCapture = false,
            encodedVideo = false,
            frames = frameRecords
        };
        File.WriteAllText(
            Path.Combine(outputDirectory, "review.json"),
            JsonSerializer.Serialize(review, new JsonSerializerOptions { WriteIndented = true }) + Environment.NewLine);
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
