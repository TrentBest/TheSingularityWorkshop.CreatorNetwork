![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# Cinematic media: author, publish, and play without coupling

CreatorNetwork participates in the Workshop's cinematic Pages work by carrying finalized, rights-described media through its portable publication boundary and recording specialist outputs in immutable project history. [SingularitySFX](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX) remains the first-party owner of sound synthesis and PCM16 encoding; CreatorNetwork now has a CI-verified narrow SFX artifact → local Creator Node → immutable project revision proof. The integration uses test-only host authorization and owner scope, so it is not a production creator workflow. Experiences owns authored cue/scene intent; the host that presents an Experience owns playback, scheduling, and permission. CreatorNetwork is not itself a playback runtime and must not become a runtime dependency of a static Pages destination.

## The smallest honest vertical slice

Start with one short, original, creator-produced cinematic cue set:

1. **Opening motif** — a short, recognizable identity cue.
2. **Ambient bed** — a loopable layer that can sit under exploration.
3. **Transition** — a brief cue for the handoff from cinematic introduction to the interactive world.
4. **Optional later layer** — tension/resolve or narration, added only when a real scene needs it. Narration must have a transcript/caption asset.

Keep stems as separate finalized assets rather than baking every scene into one opaque soundtrack. The Experience or Pages host owns the arrangement, cue timing, mix/gain, and scene transitions. The first proof does not need a DAW inside CreatorNetwork, a universal audio graph, live streaming, or a new CreatorNetwork schema.

### Who does what

| Responsibility | Owner | Current status |
|---|---|---|
| Offline tone synthesis and PCM16 WAV encoding | [SingularitySFX](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX) | Implemented and tested on `development`; CreatorNetwork CI pins the source and proves the actual WAV-to-project-revision path. This is not a DAW or device renderer. |
| Select/capture microphone or other input | Host-owned adapter / FSM_UserIO | Separate capability; not CreatorNetwork capture |
| Finalize Experience composition and scene timing | Experiences / the owning Pages project | Outside CreatorNetwork |
| Describe finalized media bytes and portable publication references | CreatorNetwork contracts | Implemented locally as a bounded proving slice |
| Store and deliver media bytes | Media provider; current Creator Node is local and loopback-only | Local prototype only |
| Play, mix layers, expose mute/volume, and honor user gesture | The presentation host: browser for a Pages destination; AnyApp/WebApp for those manifestations | No CreatorNetwork playback implementation or browser playback proof |
| Establish identity, audience authorization, rights review, moderation and takedown | Trusted host/provider and the relevant policy owners | Not established by the local Node |

## Browser and Pages playback boundary

For a cinematic Pages destination, the browser page is the playback host. It should load versioned media directly from its selected static asset origin and own the interaction. A simple single cue can use native browser media controls; synchronized stems can be coordinated by the page's own Web Audio/media layer. Neither path should call a CreatorNetwork API at runtime merely to start the intro.

Playback requirements:

- No surprise autoplay. Start audio only after a clear visitor action; respect browser autoplay restrictions.
- Provide visible mute/volume and replay controls, and allow the visitor to continue silently.
- Keep the visual intro useful without audio; reduced-motion and accessibility behavior must not depend on sound.
- Use browser-supported encoded variants selected by an actual target-browser test. Preserve the original/master separately from delivery encodes.
- Preload metadata or a small opening cue only when useful; do not eagerly download every optional stem. Load ambient/tension layers when the scene needs them.
- Keep narration, transcript/captions, music, and effects as distinct assets with their own attribution and rights declarations.
- Use immutable, versioned asset locations. A Pages scene manifest may reference those locations plus media type, byte length, digest, attribution, declared license/permission basis, and revision. The page can resolve this manifest at build time or consume a static manifest; it must not need a CreatorNetwork client library.
- A digest is integrity evidence, not proof of authorship, copyright ownership, or permission. A public URL is not an authorization grant.

The same immutable media references can later be consumed by AnyApp/WebApp through their own host adapters. They should not require the same UI or playback implementation.

## What the repository actually implements

Inspected on **development** at CreatorNetwork integration checkpoint [**aaac629**](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/aaac62912d9ae3259df0effe2396b2af458d6d3d), with SingularitySFX pinned at [**1e91b21**](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX/commit/1e91b21f4d1d04336751e5793d92855a1092c8f48f16b5803e636f1065622d99): The revision record's `ToolVersion` identifies implementation commit [`0c8bed5`](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX/commit/0c8bed5172f12271bdab562d84be126913c44128d6ab0ca6fa625b2ba9688e21); `1e91b21` is the exact source-tree checkout pin verified by CI.

- **src/CreatorNetwork.Node/Program.cs** binds the Node to **127.0.0.1:5080**. It exposes local asset upload and read routes. Reads support HTTP byte ranges and a SHA-256-derived ETag.
- **src/CreatorNetwork.Node/FileMediaStore.cs** streams uploads through a 64 KiB buffer, computes SHA-256, checks optional expected length/digest, limits one asset to 512 MiB by default, rejects duplicate finalized IDs, and finalizes temporary files before exposing the descriptor.
- **src/CreatorNetwork.Contracts/MediaAssetDescriptor.cs** describes the finalized asset ID, media type, actual length, and digest.
- **src/CreatorNetwork.Contracts/ContentReference.cs** provides a portable reference to bytes; the reference does not itself make those bytes portable or authorized.
- **src/CreatorNetwork.Authoring/CreatorNodeClient.cs** uploads an already-produced stream and can download/verify it as an independent consumer. It does not record, synthesize, edit, encode, transcode, or play audio.
- **tests/CreatorNetwork.SingularitySFX.Integration.Tests/SfxToCreatorProjectRevisionTests.cs** invokes the actual pinned SFX renderer/encoder, uploads the real WAV through the Node HTTP route, verifies the descriptor and independent download/digest, and commits the asset plus exact specialist operation/version into `FileCreatorProjectRepository`. The test verifies idempotent replay and project-history read-back. Its Node access policy and owner scope are fixtures only.
- Exact-head [CreatorNetwork CI run 49963465880](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49963465880) passed the 26 SFX core tests and the new integration test, alongside the CreatorNetwork and Profiles suites.
- **docs/MEDIA_ASSETS.md**, **docs/CREATOR_STUDIO_AND_STREAMING.md**, and [Issue #4](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/4) describe the current media ingest/delivery proof and its remaining portability/security gaps.

The local Node has no authentication or authorization, no per-creator quotas, no replication, and no production public-network safety. It must remain loopback-only. The existing independent publisher/consumer CI proof is local HTTP transport, not public hosting, browser playback, multi-host migration, or a rights determination.

## Updated SingularitySFX instrument and evidence boundary

SingularitySFX development has expanded beyond the original sine-tone proof. Its current source includes additive harmonic, seeded-noise, and swept-sine excitation; offline envelope/gain/modulation/filter stages; versioned performance-control streams; and a deterministic ideal-string plucked-instrument model. The plucked-string consumer accepts exact-frame, named position/displacement/amplitude/trigger controls and preserves overlapping response tails. Instrument definitions retain stable identity/revision, SI-unit parameters, estimated/measured/calibrated provenance, optional measurement context, and declared parameter uncertainty. A first-order uncertainty helper and Hann-windowed targeted modal-projection analyzer provide bounded analytical evidence; neither claims calibrated acoustic output or measured modal peaks.

CreatorNetwork's integration remains deliberately narrower: its automated SFX-to-project test exercises the pinned offline renderer/ADSR/gain/PCM16 path, then uploads the resulting WAV through the local Creator Node and verifies immutable project-revision lineage and byte/digest read-back. The new instrument/control/analysis capabilities are SFX-owned and are **not** yet claimed as CreatorNetwork-recorded performance sessions, device captures, or published media. CI pins SingularitySFX at [\u006060ee849\u0060](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX/commit/60ee8490294638ee2ebbdf1e2bc25bb1442ea85217800234c9f691a08465a75a) so the tested dependency is explicit and reproducible.

## Proposed proof sequence

1. Produce three short original stems outside CreatorNetwork, initially with an existing creator audio tool. Record source/work identity, creator attribution, declared rights/license basis, allowed audience/use, and revision. Do not use unlicensed recordings.
2. Preview the cue set in the owning host and require an explicit creator confirmation before ingest or publication.
3. Upload each finalized stem to the local Node using distinct immutable asset IDs. Verify returned media type, byte length, and SHA-256 against the source files.
4. Build the existing **ContentReference** values and publish them only through the existing **creator-network.channel/1** contract after a separate explicit publish action. Do not add a parallel audio publication schema or put playback timing/host-specific device data into CreatorNetwork contracts.
5. Run the independent consumer path and verify downloaded bytes and digests. Exercise byte-range reads on a supported encoded file.
6. In a separate static Pages/browser fixture, reference immutable versioned files directly, play only after a user gesture, test mute/volume/replay and silent fallback, and verify the page works with no CreatorNetwork runtime request.
7. Change one stem by creating a new immutable asset/revision; prove the old reference remains stable and the new publication points to the new revision.
8. Only after the domain/trust gate is satisfied should a separate proposal cover authenticated remote media hosting, origin authorization, quotas, abuse/takedown, cache/replication, and export/import to a second host.

### Acceptance evidence

- Three original stems and their source/rights/attribution records are inspectable.
- Creator preview and explicit ingest/publish actions are distinguishable.
- The local transport consumer verifies exact bytes, length, and digest; range behavior is tested.
- A static Pages consumer plays after user interaction and has no CreatorNetwork runtime dependency.
- Mute, volume, replay, no-audio fallback, reduced-motion, and captions/transcript behavior are tested where applicable.
- Asset revision changes do not overwrite prior immutable bytes.
- Tests report the exact source SHA and actual commands/results. No public hosting, remote exposure, publication of real creator media, deployment, package release, or credentials are implied by this proof.

## Current disposition

**Implemented:** local loopback recorded-media upload/download, bounded streaming, digest/length verification, immutable asset IDs, range-enabled reads, and a .NET authoring/consumer transport client.

**Implemented in SingularitySFX:** bounded offline mono float32 sine generation and PCM16 RIFF/WAVE encoding. **Integrated proof:** one real WAV artifact passes through the local Creator Node and immutable project-revision history in a test-host CI run. **Not implemented or not evidenced:** a DAW/timeline, composition and mixing, general DSP graph, microphone capture, device or browser playback, synchronized stem playback, public media hosting, production creator authentication/authorization, production rights enforcement, cross-host media migration, or live streaming.

The next CreatorNetwork contribution is to put the proven specialist artifact/revision path behind an authenticated trusted host: map the real creator session to an opaque owner scope, authorize the specialist operation and its resources, and preserve audit/capability/budget/cancellation boundaries. Broader audio editing, composition, capture, and playback remain future work. [SingularitySFX](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX) owns the audio engine implementation; CreatorNetwork owns the creator-facing project/revision and publication lifecycle. The first audible Experience proof remains coordinated through [Experiences #72](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/72), with Experiences owning scene/cue semantics and the host owning playback. This document does not bypass the mandatory [CreatorNetwork Issue #7 domain/trust gate](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/7).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>
