# Visualize frame-sequence ingestion boundary

CreatorNetwork now has a strict first-party contract for receiving the deterministic SVG frame sequences produced by `TheSingularityWorkshop.Visualize`.

## What is accepted

- Package schema: `creator-network.visualize-frame-sequence/1`.
- Producer manifest schema: `visualize.frame-sequence.v1`.
- Representation: `frame-sequence/animatic-not-video`.
- Ordered, contiguous frame indices and non-overlapping presentation intervals.
- Positive dimensions and durations, stable source scene/session/revision and renderer provenance.
- SVG-only frame media (`image/svg+xml`), exact byte lengths, and lowercase SHA-256 per frame.
- Sequence SHA-256 recomputed over the exact unsigned manifest bytes followed by each frame's little-endian 32-bit byte length and exact ordered frame bytes. This is the same length-framed digest construction used by Visualize.

The contract snapshots its frame descriptors and manifest bytes. The validator fails closed on malformed metadata, missing/mismatched bytes, frame digest mismatch, or sequence digest mismatch.

## What this does not claim

This is an animatic/frame-sequence handoff, not an MP4, playable video, live viewport recording, microphone capture, or GPU framebuffer capture. It does not grant a creator identity, rights, review acceptance, host execution permission, upload authority, or YouTube publication permission. A structurally valid package is only verified input bytes and provenance assertions.

## Implemented vertical slice

`VisualizerFrameSequenceMediaIngestor` in `CreatorNetwork.Node` accepts the validated package, the exact finalized manifest bytes, and the ordered frame bytes. It verifies that the finalized manifest agrees with the package metadata and every frame descriptor, then stores the manifest and frames through the existing `FileMediaStore`. Every asset is independently reopened and checked for exact byte equality, length, media type, and SHA-256 before a `ContentReference` is returned. Deterministic namespace/sequence asset IDs make identical retries idempotent; a conflicting existing asset fails closed.

The caller binds those references to the existing `CreatorProjectRevision` and commits through `FileCreatorProjectRepository` under a host-supplied owner scope. The integration suite exercises this entire local path, including replay of ingestion, independent byte read-back, project commit, and project read. One test uses a deliberately small authored fixture to isolate tamper rejection; another invokes the actual `VisualizerFrameSequenceExporter`, packages its exact `ManifestJson`, `UnsignedManifestBytes`, and SVG frame bytes, then ingests and commits that real exporter artifact. This local test owner scope is a fixture, not production authentication.

The project repository and trusted host remain responsible for durable project identity, owner scope, authorization, review, and publication state. The media ingestor does not decide rights or publish anything. Do not add a parallel media store or codec to CreatorNetwork.

## Test

Run the integration proof from the CreatorNetwork repository root after checking out its source dependencies into `dependencies/`:

```sh
dotnet test tests/CreatorNetwork.SingularitySFX.Integration.Tests/CreatorNetwork.SingularitySFX.Integration.Tests.csproj --configuration Release -p:WorkshopUseRepositorySources=true -p:GeneratePackageOnBuild=false
```

The CI workflow pins Visualize, FSM_API, and MicroBundleDomain to exact source commits and records those revisions in `dependencies-source-lock.json`. The Visualize project is referenced as source; it is not consumed as a NuGet package. Package generation is disabled for the integration build.

The validator tests cover valid ordered input, tampered frame bytes, sequence digest mismatch, overlapping intervals, non-contiguous indices, unsupported video representation, and defensive snapshots. The integration tests cover final-manifest/package agreement, immutable media-store ingestion, exact read-back, idempotent retries, tamper rejection before storage, binding to an immutable project revision, and the actual Visualize exporter-to-CreatorNetwork path.
