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

## Current vertical-slice boundary

The validator is deliberately separate from `FileMediaStore` and project persistence. The next integration step is to ingest the exact validated manifest and frame bytes through the existing immutable media store, independently read them back, and bind the resulting descriptors to a `CreatorProjectRevision`. The project repository and trusted host remain responsible for durable project identity, owner scope, authorization, review, and publication state. Do not add a parallel media store or codec to CreatorNetwork.

## Test

Run:

```sh
dotnet test tests/CreatorNetwork.Contracts.Tests/CreatorNetwork.Contracts.Tests.csproj
```

The validator tests cover valid ordered input, tampered frame bytes, sequence digest mismatch, overlapping intervals, non-contiguous indices, unsupported video representation, and defensive snapshots.
