![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# CreatorNetwork — The Content Creator platform

**Creator-facing presentation:** [Independent Creator Network pitch and visual ideation boards](site/independent-creator-network.html) · [Tracked work](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/16)

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![Repository](https://img.shields.io/badge/GitHub-CreatorNetwork-181717?logo=github)](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork)
[![Pages artifact](https://img.shields.io/badge/Pages-artifact%20validated-64748b)](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/workflows/pages.yml)
[![CreatorNetwork CI](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/workflows/ci.yml/badge.svg?branch=development)](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/workflows/ci.yml)
[![Pages deployment](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/workflows/pages.yml/badge.svg?branch=development)](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/workflows/pages.yml)
[![CiAi evidence](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/workflows/ciai-evidence.yml/badge.svg?branch=development)](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/workflows/ciai-evidence.yml)
[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/workflows/sith-policy.yml)

## Branch policy

This repository follows the two-branch Sith policy:

- **`development`** is the active integration branch for current source, dependency integration, builds, tests, and documentation.
- **`master`** is the release-aligned branch and preserves the last published/released state. It is not the place for ongoing development work.

Keep routine changes on `development`. Promotion to `master`, package publication, and external releases are separate governed actions. Site deployment, where configured, follows this repository's explicit workflow and does not change the roles of the two branches.

**Pages pipeline:** every push to `development` builds the static showcase, stamps exact-source provenance, validates required assets plus every local HTML route/anchor, and deploys the validated artifact through the reusable CiAi Pages workflow. Pull requests validate the build but do not publish. Manual dispatch remains available for an explicitly selected review projection with `deploy: true`. A successful workflow is not, by itself, proof that the public route is serving the expected revision; verify live build provenance before claiming publication. See [Pages build and publication](docs/PAGES_DEPLOYMENT.md).

**Creators should own their identity, publications, and audience relationships. Viewers should choose how they discover and experience them. Hosting and discovery providers should be replaceable.**

CreatorNetwork is The Singularity Workshop's creator-owned, format-independent **Content Creator system**: one coherent environment to create, edit, organize, revise, preview, finalize, publish, distribute, and preserve every kind of content. It must not force creators into video-first, short-form, feed-first, or any other platform-defined format. External platforms are optional export destinations—not dependencies for the core creative workflow, access to work, or creator economics.

CreatorNetwork owns the end-to-end creator product: workspace/project/revision lifecycle, integrated editing workflow, publication and distribution choices, and creator economics. It composes first-party Workshop specialist capabilities through explicit internal contracts rather than duplicating their implementation: StoryBuilder owns canonical narrative authoring; Experiences owns Experience definitions/composition; UserIO and host adapters own source acquisition; SingularitySFX owns the specialist sound-generation boundary; the CreatorNetwork-pinned .NET 10 offline pipeline now includes sine-tone rendering, linear ADSR envelope shaping, linear gain, tremolo, low-pass/high-pass/band-pass/notch filtering, and PCM16 WAV encoding; this remains a bounded offline authoring slice, not a complete audio engine; Renderer owns rendering; Visualize owns visualization; MicroBundleDomain owns capability meaning; MicroBundleRepository owns immutable artifact retrieval; FSM_COS owns runtime composition; and FSM_Execution owns workflow execution. Internal specialist boundaries remain intact while the creator experiences one integrated studio. CreatorNetwork connects finalized outputs through channel/publication identity, provenance, rights and sharing declarations, portable references, discovery/addressing, and migration.

**Current implementation:** the existing `creator-network.channel/1` publication carries optional resource-scoped rights declarations, provenance records, and representation offers. The Node validates their structural consistency before persistence; the evidence is serialized with current and historical publication revisions. The local Node binds media references to finalized asset descriptors, preserves revision snapshots, and accepts typed/versioned Experience and MicroBundle references without duplicating their storage. The Node defaults to `127.0.0.1:5080`; optional `CREATORNETWORK_URL` permits another HTTP loopback origin for isolated local instances and rejects remote/non-loopback binding. It remains unauthenticated and is not a public service. Evidence is asserted metadata—not identity verification, proof of rights, or contextual authorization. The museum publisher/consumer now exercises the evidence-bearing publication round trip through the actual Node: the publisher attaches rights, provenance, and representation records to the channel manifest; a separate consumer retrieves those records, validates the cross-links and illustrative request scope, and downloads only the approved alternative. This is a one-provider proof, not independent-provider federation or export/import. The project domain now also defines `CreatorProjectRevision` and `CreatorProjectRevisionValidator`, plus a host-neutral `ICreatorProjectRepository` port and `FileCreatorProjectRepository` local persistence adapter. The adapter stores immutable owner-scoped history and idempotency receipts together, serializes writers across local repository instances, validates history/fingerprints on read, and reports missing assets without rewriting history. It is not a distributed store, remote project API, backup system, or production authorization boundary. A separate CI integration project now invokes the real pinned SingularitySFX renderer, ADSR processor, linear gain processor, and PCM16 encoder; uploads the WAV through the actual local Creator Node; independently verifies downloaded bytes/digest; and commits immutable asset/tool lineage with idempotent replay. The current source pin is [SingularitySFX `2e67468`](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX/commit/2e674684e48077dd13b3d0d6b6371cebe42811e45b434e41b6ed6c50f33d1cb3), validated in [CreatorNetwork CI](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49971409728). Its host policy and owner scope are test fixtures only. The browser Creator Studio is not connected to this port. The Creator Exchange Resource Observatory remains fixture-backed, with illustrative identities and simulated discovery. The Starbase service-panel GLB remains a separate future Visualize proof.


**Declarative world contributions:** the contracts project defines `WorldContributionManifest` and `WorldContributionPackage` over the existing immutable `CreatorProjectRevision` and `ContentReference` models. The initial envelope allows props, signs, field notes, ambient media, habitat decoration, and placement compositions; it rejects executable/runtime resource kinds, requires per-asset length and SHA-256 metadata, and caps manifests at 64 assets / 64 MiB of declared content. The package validator verifies an exact one-to-one payload/reference match, media type, byte length, and SHA-256 digest, rejecting missing, duplicate, unreferenced, or altered payloads. The loopback Node now exposes `POST /v1/world-contributions/packages`, which checks each referenced asset against the local finalized media descriptor, reads the stored bytes, and returns a validated portable package. This is a local media-backed export proof only: the manifest is still caller-supplied rather than resolved from committed owner-scoped project history, and destination staging, host approval, activation/revocation receipts, and Bunnies-specific interaction policy remain unimplemented. See [Declarative World Contributions](docs/WORLD_CONTRIBUTIONS.md).

**Hermit first-creator integration (cross-repository, not a CreatorNetwork server feature):** Hermit's host-owned local adapter publishes an exact-revision reviewed text draft through the existing asset and channel routes. It attaches a resource-scoped creator rights assertion and assisted-authoring provenance to the exact finalized Markdown asset, while originator status remains explicitly Unknown. The local migration adapter carries that evidence between two isolated instances of the same Creator Node implementation; the proof does not establish a second provider. Hermit's current Pages source remains a 2.5D prototype pending the StoryBuilder-authored first-contact scene and the Visualize-owned reusable browser WebGPU frame/backend path. The Hermit integration remains private-only and development-only, not production identity, rights enforcement, public hosting, or discovery. See [Hermit First Creator Proof](docs/HERMIT_FIRST_CREATOR_PROOF.md). OpenClaw is being evaluated only as an optional upstream creative-proposal source for Hermit; no adapter or live integration is claimed. Hermit and its trusted host retain orchestration, capability, provenance, review, and authorization boundaries, and CreatorNetwork remains downstream of the reviewed handoff.

The earlier Node-binding source change [`8f0adad`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/8f0adad9222fce702dbb6f81b091d84b4633b018) is included in development validation checkpoint [`3769106`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/3769106fb30d6633daeeb620856c9364ec2a1c02). [CreatorNetwork CI #49188625477](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49188625477), [Sith Policy #49188625497](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49188625497), and [Pages artifact #49188625750](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49188625750) passed; Pages deployment was skipped by the explicit gate. [CiAi evidence #49188625512](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49188625512) failed read-only observation because GitHub returned a job completion timestamp earlier than its start timestamp. This is the known observer compatibility defect tracked in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126), not a CreatorNetwork build/test or Pages artifact failure. Earlier source checkpoint [`dafa7f2`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/dafa7f205e942dc902766ec49b72a5c95f175ddf) had passed CiAi observation; that earlier result does not override the latest failure.

**Earlier showcase baseline (2026-12-16):** exact development checkpoint [`1e0e0a1f`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/1e0e0a1f01231c893b79f61d36634ec041b38027) passed all four exact-head workflows: CreatorNetwork CI [#49944226055](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49944226055), Sith Policy [#49944226068](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49944226068), CiAi evidence [#49944226061](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49944226061), and Pages artifact [#49944226311](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49944226311). The Pages build/provenance/asset-validation job succeeded, while the separate `deploy` job was skipped by the explicit manual gate. The documentation-only OpenClaw creative-source boundary note at [`fa039c82`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/fa039c829f16a5ce8190516d5112e8810377e8d2) was included in the later exact-head checkpoint [`aaac629`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/aaac62912d9ae3259df0effe2396b2af458d6d3d), whose four workflow results are recorded below. Do not infer public deployment from a successful Pages workflow or badge.

**Latest integrated audio checkpoint (2026-12-16):** implementation/test source [`aaac629`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/aaac62912d9ae3259df0effe2396b2af458d6d3d) pins SingularitySFX [`1e91b21`](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX/commit/1e91b21f4d1d04336751e5793d92855a1092c8f48f16b5803e636f1065622d99) and passed all four exact-head workflows: CreatorNetwork CI [#49963465880](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49963465880) (122 CreatorNetwork tests, 8 Profiles tests, 26 SFX tests, 1 new integration test, museum proofs, benchmark build), Sith Policy [#49963465863](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49963465863), CiAi evidence [#49963466109](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49963466109), and Pages artifact [#49963466361](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49963466361). The Pages artifact was retained as `github-pages` ID `17074869376` (43,735 bytes); deployment was skipped by the manual gate. The exact branch inventory remains `development` and `master`. The Creator Exchange is still a static portal and local Studio prototype, not the requested immersive spatial destination or a public CreatorNetwork service. The updated Sound Core/Studio evidence station was built and validated from [Pages source checkpoint `7357aa4`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/7357aa41d760412d89ba2b1f2ba69dabad69d854) in [Pages artifact run 49964228153](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49964228153), retaining artifact `17074723863` (43,898 bytes); deployment remained skipped.

**Latest full-stack validation checkpoint:** [`aa29b8f`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/aa29b8f8a57cceb59cbf4f5561c19fd2ac76b266) passed all four exact-head workflows: CreatorNetwork CI [#49964459731](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49964459731), Sith Policy [#49964459787](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49964459787), CiAi evidence [#49964459656](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49964459656), and Pages artifact [#49964459879](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49964459879). CI passed 157 tests across CreatorNetwork, Profiles, SingularitySFX, and the specialist integration; benchmark build succeeded. Pages artifact `github-pages` ID `17076016471` (43,897 bytes) was retained; the manual deploy gate skipped deployment. Subsequent development adds the direct specialist-to-project-revision proof station and reconciles the implementation/tool-version identities in the docs. The current site remains a section-based prototype rather than the immersive spatial atelier, and no public deployment is claimed.

**[Start with the concept](docs/THEORY.md) · [Understand the architecture](docs/ARCHITECTURE.md) · [Publication contracts](docs/PUBLICATION_CONTRACTS.md) · [First vertical slice](docs/GETTING_STARTED.md) · [Hermit first creator proof](docs/HERMIT_FIRST_CREATOR_PROOF.md) · [Local media assets and authoring client](docs/MEDIA_ASSETS.md) · [Creator project/revision model](docs/CREATOR_PROJECT_MODEL.md) · [Host-neutral project repository port](docs/CREATOR_PROJECT_REPOSITORY_PORT.md) · [Project repository, concurrency, and recovery design](docs/CREATOR_PROJECT_REPOSITORY_DESIGN.md) · [Independent museum publisher/consumer proof](samples/CreatorNetwork.MuseumPublisher/README.md) · [Creator studio, capture, and streaming](docs/CREATOR_STUDIO_AND_STREAMING.md) · [Profiles integration](docs/PROFILES_INTEGRATION.md) · [Provenance and rights-aware representations](docs/PROVENANCE_AND_REPRESENTATIONS.md) · [Museum representation consumer sample](samples/CreatorNetwork.MuseumConsumer/README.md) · [Pages build and publication](docs/PAGES_DEPLOYMENT.md) · [Documentation index](DOCUMENTATION_INDEX.md)**

## 🟣 01 — Why CreatorNetwork?

A centralized platform commonly bundles identity, publishing, storage, discovery, recommendations, audience relationships, monetization, and playback. That is convenient, but makes creators dependent on one platform’s policies, reach, and continued existence.

CreatorNetwork separates those concerns:

- **Creator-owned identity:** identity is not merely an account at one hosting provider.
- **Portable publications:** channels, Experiences, and typed resources can be referenced without tying them to one app or hosting provider.
- **Replaceable hosting:** content can move or replicate without rebuilding creator identity.
- **Independent discovery:** clients and communities choose discovery and recommendation policies.
- **Many manifestations:** one publication can be experienced through a website, desktop application, educational experience, virtual environment, or independent player.
- **Cross-platform creation:** creators can combine tools, devices, media, services, data, simulations, MicroBundles, and interactive environments to invent forms of expression beyond today's platform-specific post formats.
- **Composable meaning:** MicroBundles compose meaning by reference, not duplication. Reusable content should be referenced rather than copied into every experience.
- **Traceable creative lineage:** provenance records distinguish real-world subjects, logical works, exact source files, modifiers, and derivatives. Lineage is an assertion to verify—not proof of ownership or permission.
- **Granular reuse:** rights declarations are scoped to exact resources and explicit actions. Cache, replication, transformation, redistribution, and commercial use are not implied by display permission.
- **Creator independence:** creators can move their work between compatible providers and clients. Discovery and aggregation are optional services, not owners of creator content or audience relationships.

This is a complete creator-product ambition, not merely a protocol layer. CreatorNetwork owns its pricing, creator monetization, licensing and distribution policy; it must not inherit a third-party platform's fees or business model. Payment, tax, legal, moderation and production operations still require explicit implementations and review.

## 🟦 02 — What is the system?

At the center is a creator project and revision lifecycle connected to the provider-neutral `creator-network.channel/1` publication contract. The project layer is responsible for editable work, source inventory, non-destructive operations, immutable revisions, previews, and finalized representations across modalities. The publication contract carries creator projection, publication identity/revision, declared visibility, content references, attribution, and optional resource-scoped rights/provenance/representation records. Media storage, rendering engines, capture adapters, Experience semantics, and runtime composition remain first-party specialist implementations behind CreatorNetwork's integrated creator workflow.

<p align="center"><img src="docs/assets/creator-network-overview.svg" alt="Creator-owned identity and publication manifests connect to replaceable hosting and independent discovery; multiple clients consume the same publications." width="100%"></p>

The publication contract is the portable center. Storage, discovery, delivery, and presentation are providers around it—not a single mandatory platform.

## 🩵 03 — Where it fits in The Singularity Workshop

| Component | Responsibility |
|---|---|
| **CreatorNetwork** | Integrated creator studio and end-to-end creator workflow: modality-neutral projects/revisions, first-party editing integration, finalized representations, portable publications, provenance/rights, distribution choices, migration, and creator economics. |
| [StoryBuilder](https://github.com/TrentBest/StoryBuilder) | Canonical story records, narrative authoring, scenes, beats, timelines, and story provenance. |
| [Experiences](https://github.com/TrentBest/TheSingularityWorkshop.Experiences) | Reusable Experience definitions, composition, validation, and finalization. |
| [Profiles](https://github.com/TrentBest/TheSingularityWorkshop.Profiles) | Shared domain semantics for entities, claims, relationships, and observer-specific disclosure. CreatorNetwork carries only an approved publication-safe projection. |
| [UserIO](https://github.com/TrentBest/FSM_UserIO) | Source-neutral semantic interaction; host-owned adapters acquire devices and handle OS permissions. |
| [SingularitySFX](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX) | First-party owner of sound-source models, synthesis/DSP, and audio processing. CreatorNetwork now has a CI-verified narrow integration: the real offline renderer/PCM16 encoder produces WAV bytes that pass through the local Creator Node, verified asset read-back, and immutable project-revision lineage. Test-only host authorization; no production audio studio or device preview. |
| [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain) | Domain contracts for independently meaningful MicroBundles. CreatorNetwork references them through Experience artifacts; it does not redefine them. |
| [MicroBundleRepository](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository) | Immutable MicroBundle/Experience artifact storage and retrieval through replaceable providers. |
| [FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS) | Resolves and assembles runtime capabilities for a host. It is not the creator registry, media host, or recommendation authority. |
| First-party and optional external providers / application hosts | Provide replaceable storage, delivery, rendering, and execution capabilities; external platforms remain optional and do not define CreatorNetwork formats, workflow, or pricing. |

**Audio integration:** [SingularitySFX](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX) remains the first-party owner of sound synthesis and processing. The current real vertical slice is proven in [SfxToCreatorProjectRevisionTests](tests/CreatorNetwork.SingularitySFX.Integration.Tests/SfxToCreatorProjectRevisionTests.cs): CI checks out the exact SFX source tree at `2e67468`; the actual renderer, ADSR processor, linear gain processor, and PCM16 encoder produce a WAV; the local Creator Node stores it; an independent read verifies the bytes/digest; and `FileCreatorProjectRepository` commits the exact asset and specialist operation/version in an immutable revision. The immutable operation record's `ToolVersion` identifies the exact source revision `2e674684e48077dd13b3d0d6b6371cebe42811e45b434e41b6ed6c50f33d1cb3`. The test also proves idempotent commit replay. Its host policy and owner scope are test fixtures only; this is not production authentication, a DAW, a live editor, recording/capture, device playback, or Hermit's live authoring path. See [Cinematic Media Delivery](docs/CINEMATIC_MEDIA_DELIVERY.md) and [Creator Studio boundaries](docs/CREATOR_STUDIO_AND_STREAMING.md).\n\n**Core principle:** CreatorNetwork owns the integrated creator product and end-to-end workflow; Workshop specialist domains remain authoritative for their focused technical implementations.

## 🟢 04 — See the current proof

The current code proves important parts, not the complete platform:

1. Validate provider-neutral provenance, rights, and representation declarations.
2. Validate and publish the single `ChannelPublication` contract.
3. Bind local content references to finalized provider assets by ID, media type, byte length, and SHA-256 before a publication is committed; external `SourceUri` values remain untrusted location hints.
4. Carry open typed resource kinds and exact versions for Experience and MicroBundle artifact references without duplicating their storage or retrieval.
5. Preserve immutable publication revision snapshots and expose authorized historical reads while keeping the current manifest as the latest pointer.
6. Preserve creator, publication identity, revision, visibility, content references, and attribution consistently across producers and consumers.
7. Keep provenance, rights evaluation, artifact storage, and media delivery behind their owning domain/provider boundaries.
8. Run an in-memory museum consumer that selects a source-approved representation for a requested action.
9. Exercise the local v1 Creator Node and its host authorization/conditional-write seams.
10. Define a modality-neutral immutable creator project revision with source/finalized asset references and structurally validated edit lineage.
11. Exercise one real specialist operation end-to-end: pinned SingularitySFX render/encode → Creator Node upload → independent SHA-256 read-back → immutable project revision with exact operation/version lineage and idempotent replay. This is a test-host integration proof, not production creator authorization or a connected browser editor.

The existing `creator-network.channel/1` contract and current vertical slice passed in [CI run #46232577203](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/46232577203). The separate-process publisher/consumer proves one local HTTP provider boundary; the default Node remains loopback-only. A second independent provider, two-provider export/import, and production identity/rights/sharing enforcement remain the next proofs—not claims about the current implementation.

## 🟪 05 — Build the open network

- **Understand the why:** [Theory](docs/THEORY.md).
- **Understand ownership and boundaries:** [Architecture](docs/ARCHITECTURE.md).
- **Understand the single publication contract:** [Publication Contracts](docs/PUBLICATION_CONTRACTS.md).
- **Understand source lineage, museum-approved representations, and rights boundaries:** [Provenance and rights-aware representations](docs/PROVENANCE_AND_REPRESENTATIONS.md).
- **Follow the first proving path:** [Getting Started](docs/GETTING_STARTED.md).
- **Integrate profile identity and disclosure safely:** [Profiles Integration](docs/PROFILES_INTEGRATION.md).
- **Upload and retrieve a local recorded-media asset:** [Local Media Assets](docs/MEDIA_ASSETS.md). This prototype is loopback-only and not production-secure.
- **Understand authoring, capture, recorded media, and live-stream boundaries:** [Creator Studio, Capture, and Streaming](docs/CREATOR_STUDIO_AND_STREAMING.md).
- **Understand editable project revisions and modality-neutral edit lineage:** [Creator Project Model](docs/CREATOR_PROJECT_MODEL.md).
- **Review protocol choices:** [Interoperability](docs/INTEROPERABILITY.md).
- **Understand trust limits:** [Security and Trust](docs/SECURITY_AND_TRUST.md).
- **Measure performance:** [Performance](docs/PERFORMANCE.md).
- **Contribute deliberately:** [Development](docs/DEVELOPMENT.md) and [Documentation Index](DOCUMENTATION_INDEX.md).

Keep the portable contract layer dependency-light. Provider-specific integrations belong behind explicit interfaces and must not force every creator or client to use the same vendor. Performance improvements should be measured against stable workloads, with allocations and end-to-end latency considered alongside throughput.

---

## Resources & Support

- **Source:** [CreatorNetwork on GitHub](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork)
- **The Singularity Workshop:** [GitHub profile](https://github.com/TrentBest) · [Coder Legion](https://coderlegion.com/user/The%2BSingularity%2BWorkshop)
- **Community:** [Coder Legion](https://coderlegion.com/)
- **Support:** [Patreon](https://www.patreon.com/c/TheSingularityWorkshop) · [PayPal](https://www.paypal.com/donate/?hosted_button_id=3Z7263LCQMV9J)

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>


## Verified implementation and Pages artifact checkpoint — 2026-12-09

The latest verified implementation and Creator Exchange Pages source checkpoint is [`9a1c57018ab0951f5f7a906dbea358e608ee906d`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/9a1c57018ab0951f5f7a906dbea358e608ee906d). It includes the interactive typed-resource observatory; its Experience, MicroBundle, and media/resource identities are explicitly illustrative fixtures, not live repository queries.

Exact-source workflow evidence for `9a1c570`:

- [CreatorNetwork CI #47961642843](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47961642843): passed; 50 contract/Node tests and 8 Profiles integration tests, zero failures/skips, zero build warnings/errors. Manual BenchmarkDotNet execution was skipped.
- [Sith Policy #47961642938](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47961642938): passed; the repository branch inventory is exactly `development` and `master`.
- [Pages artifact #47961643046](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47961643046): passed build, provenance, page validation, and artifact preparation. The separate deployment job was skipped by the manual gate.
- [CiAi evidence #47961642747](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47961642747): passed this exact observation. This does not close the skipped-job timestamp edge case tracked in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126).

The local Node now has finalized local-media reference binding and immutable publication revision snapshots/current-pointer behavior; portable references can identify exact Experience and MicroBundle artifacts by kind, stable identity, version, and digest. These capabilities do not establish remote artifact retrieval, a second-provider migration, production authentication/authorization, legal rights verification, or a live discovery network.

The Creator Exchange remains a validated Pages artifact, not a newly deployed public destination. [CreatorNetwork #7](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/7) remains open as the domain/trust approval gate. No public deployment, package publication, release, merge, or `master` change is claimed.


## Exact-head validation — documentation checkpoint (2026-12-14)

The current documentation checkpoint before this evidence refresh is [`64922dc`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/64922dc6bb169073c2892f65fb43bb845f683a3d). All four workflows completed successfully against that exact commit:

- [CreatorNetwork CI 49190058843](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49190058843): .NET 10 build and tests passed, including contract/authoring/Node tests, Profiles integration, museum representation consumer, and independent museum publisher/consumer through the actual Creator Node. Benchmark build passed; manual BenchmarkDotNet execution was skipped.
- [Sith Policy 49190058781](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49190058781): passed; the two-branch policy evaluation succeeded.
- [Pages artifact 49190059095](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49190059095): static site assembly, exact-source provenance, required-page/local-asset validation, Pages configuration, and artifact upload passed. The separate `deploy` job was skipped by the manual gate; this is not a public deployment.
- [CiAi evidence 49190058801](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49190058801): exact-commit observation, report identity/schema validation, and evidence upload passed.

This is a documentation/evidence checkpoint; it does not expand the CreatorNetwork contract or close [Issue #7](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/7). The Hermit-first private, loopback-only publication and same-implementation two-origin migration remain bounded local proofs, not second-provider interoperability or public hosting. StoryBuilder remains canonical for shared narrative and destination placement. Its latest response to the CreatorNetwork handoff has not yet supplied a destination decision or authored episode/beat roster; the current checked register contains 37 destinations and no CreatorNetwork/Creator Exchange entry. No canonical ID, scene, beat, route, or map position is claimed.


## Latest exact-head validation and domain-review status — 2026-12-14

The corrected CreatorNetwork code/test checkpoint [f2c04a3](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/f2c04a30b3d1c2344ab8a9d2d39f1149129d15a9) passed all four exact-head workflows: [CreatorNetwork CI 49211040685](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49211040685), [Sith Policy 49211040586](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49211040586), [Pages artifact 49211041075](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49211041075), and [CiAi evidence 49211040698](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49211040698). The Profiles test correction aligns its invalid-identity expectation with the current Profiles constructor contract; it does not change CreatorNetwork production behavior. The Pages artifact and provenance validation passed, while the separate deployment job was skipped by the manual gate.

The latest domain-review evidence refresh is [d420a66](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/d420a662c940608127218abf74a3c9e3b64ceb6d), which records the Hermit-first local publication proof, its same-implementation two-origin migration boundary, the exact-head workflow evidence, and the current StoryBuilder destination-register snapshot. StoryBuilder `development` currently has 37 destination records and no CreatorNetwork/Creator Exchange entry; StoryBuilder #21 remains the authority for destination placement and Hermit's canonical episode/beat plan. No canonical IDs or route are invented.

CreatorNetwork #7 remains open as the domain/risk register. The maintainer explicitly authorized continued implementation within the CreatorNetwork domain, including Hermit integration. The Node remains unauthenticated and loopback-only; private visibility is metadata rather than access control. The local proofs do not establish production identity/authorization, legal rights verification, audience enforcement, independent-provider interoperability, public hosting, moderation/takedown, or payments. Deployment, release, merge, master change, branch deletion, and credential changes remain separately gated.


## Documentation-checkpoint validation — 2026-12-14 04:33 UTC

The current README/domain-review documentation checkpoint is `cbda1b1c9682ddacba304d027f43e45d92334b4b` on `development`. All four workflows for that exact commit completed successfully:

- [CreatorNetwork CI 49212720321](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49212720321): .NET 10 build/tests passed; manual BenchmarkDotNet was skipped.
- [Pages artifact 49212720689](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49212720689): showcase build/validation passed; the separate deploy job was skipped by the manual gate.
- [CiAi evidence 49212720229](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49212720229): exact-commit observation and evidence validation passed.
- [Sith Policy 49212720265](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49212720265): canonical two-branch policy passed.

These are exact-head results for the documentation checkpoint only. The source-level Hermit proof remains tied to its separately recorded implementation/test revisions. The StoryBuilder destination register still has 37 entries and no CreatorNetwork/Creator Exchange entry; no canonical route, scene, beat, or Hermit episode plan is asserted. CreatorNetwork issue #7 remains open as the domain/risk register. The maintainer explicitly authorized continued CreatorNetwork domain implementation on 2026-12-14, including Hermit integration; remote hosting, production trust claims, deployment, release, merge, master mutation, branch deletion, and credential changes remain separately gated. No public hosting, deployment, package release, merge, `master` write, branch deletion, or credential change is claimed.


## Publication evidence — exact-head validation checkpoint (2026-12-14 04:48 UTC)

The current `development` head is [`ddc17da`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/ddc17daae5a39454e64617c00a01b78fed576e13). The publication-evidence implementation, Hermit adapter, regression tests, and documentation are committed. The exact-head workflows have been dispatched but remain queued; do not infer success from the earlier documentation-only checkpoint:

- [CreatorNetwork CI 49214669582](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49214669582) — queued.
- [Pages artifact 49214669677](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49214669677) — queued; deployment is separately gated and not authorized.
- [CiAi evidence 49214669542](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49214669542) — queued.
- [Sith Policy 49214669588](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49214669588) — pending.
- Hermit's latest adapter/test head is [`0f40bfd`](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/0f40bfdda3b86b31e7d66d1b437d8b423c27c6d3); its local proof and unit workflows are queued. Hermit's Pages showcase build is still running at [49214534237](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49214534237).

Both CreatorNetwork and Hermit currently retain only `development` and `master`; their `master` branches are unchanged. StoryBuilder `development` is currently `9ff6fdb`; its checked destination register remains 37 entries with no CreatorNetwork/Creator Exchange entry. StoryBuilder #21 and #26 remain open coordination issues. StoryBuilder's own Sith Policy run [49214315662](https://github.com/TrentBest/StoryBuilder/actions/runs/49214315662) failed because its branch set includes `feature/surps-storybuilder-pages` in addition to `development` and `master`. No branch was deleted or modified; branch cleanup remains owner-controlled.


## Current publication-evidence implementation checkpoint — 2026-12-14

The existing creator-network.channel/1 publication now carries optional resource-scoped rights declarations, provenance records, and representation offers. Structural cross-links are validated before Node persistence, and the same evidence is retained with immutable revision history. Publications without evidence remain valid. These records do not authenticate the creator, prove ownership/authorship, decide legal permission, or authorize a contextual audience/use.

Exact-head CreatorNetwork CI [49214933776](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49214933776) passed on [e3ec939](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/e3ec939177ac4ea4c62337dadd0b1663a4e5888c): 54 contract/authoring/Node tests, 8 Profiles integration tests, museum representation consumer, independent publisher/consumer through the real Creator Node, and benchmark build passed; manual BenchmarkDotNet was skipped. Hermit's adapter now carries the same rights/provenance evidence, with originator status Unknown; its current cross-repository read-back/migration run remains pending. The latest Pages source [1785bb5](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/1785bb5b53e062e7c1af7b9cae3fa31630dc26a5) adds an Evidence Vault room and fourth Proof Stage card. The follow-on exact-head documentation checkpoint [4c58b25](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/4c58b2551f8efa58555582c61ff73f11e0853629) passed CreatorNetwork CI, Pages artifact validation, Sith Policy, and CiAi evidence. The Pages deploy job was skipped by the manual gate; no public deployment is claimed.


## Evidence Vault Page and cross-repository validation — 2026-12-14

The Creator Exchange Page now exposes a dedicated Rights & Lineage room and a fourth Proof Stage card. The new surface links to the source-backed contract and distinguishes creator assertions from legal verification. The Studio remains browser-local draft/export UI; the Resource Observatory and feed remain illustrative fixtures; no live discovery or publishing console is claimed.

CreatorNetwork exact-head CI [49215879584](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49215879584) passed on [1785bb5](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/1785bb5b53e062e7c1af7b9cae3fa31630dc26a5): 54 contract/authoring/Node tests, 8 Profiles integration tests, museum representation consumer, independent publisher/consumer through the real Creator Node, and benchmark build; manual BenchmarkDotNet was skipped. The exact-head Pages artifact [49215879833](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49215879833), Sith Policy [49215879549](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49215879549), and CiAi [49215879566](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49215879566) remain pending/queued at the latest check.

Hermit's exact-head local creator and two-origin migration proof [49214533813](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49214533813) passed both real-Node tests. Hermit Verify, Sith Policy, and Pages artifact assembly/validation also passed; the separate deploy job was skipped. The two origins use the same Node implementation, and the rights declaration remains an assertion.


## Exact-head CreatorNetwork validation — 2026-12-14 05:02 UTC

The exact-head documentation checkpoint [4c58b25](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/4c58b2551f8efa58555582c61ff73f11e0853629) passed all four workflows:

- [CreatorNetwork CI 49216466274](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49216466274): 54 contract/authoring/Node tests, 8 Profiles integration tests, museum representation consumer, independent museum publisher/consumer through the actual Creator Node, and benchmark build passed; manual BenchmarkDotNet was skipped.
- [Pages artifact 49216466354](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49216466354): exact-source provenance, required pages/local assets, Pages configuration, and artifact upload passed; deploy was skipped by the manual gate.
- [Sith Policy 49216466161](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49216466161): passed with only development and master branches.
- [CiAi evidence 49216466272](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49216466272): exact-commit observation and evidence report validation passed.

The artifact is validated and ready for an explicitly authorized publication decision; it is not deployed. The Hermit local publication/migration proof also passed its exact-head tests on source 0f40bfd; see the Hermit First Creator Proof.


## Exact-head evidence-bearing publication checkpoint — 2026-12-14

CreatorNetwork development [`78ebe28`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/78ebe281dd6b6caa699d161c64cc939f5628a757) includes the evidence-bearing museum publisher/consumer round trip and fail-closed handling for ambiguous evidence resolution. Exact-head [CI #49217836512](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49217836512), [Pages artifact #49217836750](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49217836750), [Sith Policy #49217836534](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49217836534), and [CiAi evidence #49217836554](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49217836554) all passed. CI exercised contract/authoring/Node tests, Profiles integration, the in-memory museum consumer, and the separate-process publisher/consumer through the real local Creator Node; benchmark build passed and manual BenchmarkDotNet execution was skipped. Pages artifact assembly, exact-source provenance, asset validation, and upload passed; the deploy job was skipped by its manual gate. No public deployment is claimed. The proof remains one-provider and the local Node remains loopback-only/unauthenticated; sample trust is illustrative, not production identity or legal-rights verification.


## Deterministic rights declaration scope evaluation — 2026-12-14

The Contracts assembly now provides `RightsDeclarationEvaluator.Evaluate`. It compares one declaration against an exact resource identifier, requested action, opaque audience identifier, opaque territory expression, and supplied UTC evaluation instant. It returns explicit outcomes for missing/invalid/inactive declarations, missing or mismatched context, ungranted actions, and not-yet-effective or expired windows. Audience and territory are compared ordinally; the evaluator performs no wildcard matching, geographic inference, identity verification, legal interpretation, or host authorization.

The museum consumer uses this shared evaluator for both the restricted original and the source-approved alternative. It binds its illustrative publisher allow-list to the publication creator, offer publisher, rights-holder assertions, and provenance actors before using the declaration-scope result. `WithinDeclaredScope` means only that the requested tuple matches the assertion; the host still owns verification and the final decision.

Exact-head source [`737359e`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/737359e6fdd0ed29bee8c8edcab6e6861540a9e8) passed [CreatorNetwork CI #49218279449](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49218279449), [Pages artifact #49218280815](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49218280815), and [Sith Policy #49218279530](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49218279530). CI includes the evaluator's focused tests and the museum evidence-bearing HTTP round trip; benchmark build passed and manual BenchmarkDotNet execution was skipped. The Pages artifact passed assembly, provenance, asset validation, and upload; its deploy job was skipped by the manual gate.

CiAi observation [#49218279532](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49218279532) failed during report production because the pinned observer encountered GitHub's known inverted start/completion timestamps for the intentionally skipped Pages deploy job (tracked in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126)). The exact-commit onboarding admission was eligible and the pinned observer built successfully; the observer could not serialize its report, so the report schema check failed. This is not a CreatorNetwork CI, Pages artifact, or Sith Policy failure. No public Pages deployment is claimed.

The evaluator does not close the remaining second-provider/export-import, rights-change invalidation, cryptographic evidence, production identity/authorization, or legal adjudication work.

## Current development checkpoint — 2026-12-15

The current source is [`fffd01e`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/fffd01e9e816a492a20c3f01701373f4b44922d8). The local `FileCreatorProjectRepository` adapter now has a passing exact-head regression suite for immutable owner-scoped history, exact-head compare-and-swap, idempotent receipts, repository-instance writer serialization, missing-asset reporting, attempt-ID misuse, and fail-closed corruption handling. This remains a local filesystem adapter—not a remote project API, distributed store, backup service, or production authorization boundary. The browser Creator Studio is not connected to it.

All four exact-head workflows passed:

- [CreatorNetwork CI 49467717754](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49467717754): 89 contract/authoring/Node tests and 8 Profiles integration tests passed (97 total, zero failures or skips); museum consumer and independent publisher/consumer exercises passed; benchmark project build passed with 0 warnings and 0 errors. The manual BenchmarkDotNet run was skipped.
- [Sith Policy 49467717736](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49467717736): passed; only `development` and `master` remain.
- [Pages artifact 49467718214](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49467718214): build, provenance/page validation, and artifact upload passed; the deploy job was skipped by the manual gate.
- [CiAi evidence 49467717741](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49467717741): passed exact-source observation and report validation.

StoryBuilder remains the canonical owner of the Creator Exchange destination and Hermit's first-contact scene/beat plan. Its current development register has 38 records and no CreatorNetwork / Creator Exchange destination. Handoffs are recorded in [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21#issuecomment-7724036327) and [StoryBuilder #48](https://github.com/TrentBest/StoryBuilder/issues/48#issuecomment-7724170951).

Hermit's local text-publication proof remains private and loopback-only, with deterministic model fixtures in CI. The authenticated .NET HeadlessAi host bridge is not yet implemented. AnyApp is a candidate local/private host; no host selection or provider credential has been assumed. No public Pages deployment, remote hosting, production identity/authorization, independent-provider federation, package release, merge, or `master` change is claimed.

## Current satellite evidence — 2026-12-16

SingularitySFX now has a `development` branch and a first executable .NET 10 offline mono float32 sine-tone renderer with focused tests. This is an initial specialist synthesis primitive, not a complete DAW, recording engine, DSP graph, spatial renderer, venue solver, or host device adapter. At this historical checkpoint, CreatorNetwork provided finalized-media transport only for audio and had no SFX-to-project-revision integration. That gap was subsequently closed at [`aaac629`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/aaac62912d9ae3259df0effe2396b2af458d6d3d) by the test-host integration described above; no authenticated production trusted host is yet connected. See the [SFX domain README](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX/blob/development/README.md), [current satellite inventory](docs/CREATOR_DOMAIN_CAPABILITY_INVENTORY.md), and [StoryBuilder Pages alignment](docs/STORYBUILDER_PAGES_ALIGNMENT.md).


**Audio artifact update — 2026-12-16 (historical checkpoint):** SingularitySFX returns a mono PCM16 RIFF/WAVE artifact with metadata and SHA-256 digest from its offline renderer. At this point in the development sequence it was not yet connected to CreatorNetwork project history. The later [`aaac629`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/aaac62912d9ae3259df0effe2396b2af458d6d3d) integration checkpoint now proves the real artifact-to-immutable-project-revision path in CI, under test-only host authorization.

## Exact-head continuation — 2026-12-16 04:16 UTC

Current `development` source: [`60ed74bc`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/60ed74bc81d356d2ca39233a39f064c99c75808b).

- [CI #49716661610](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49716661610) passed the .NET 10 tests, Profiles integration, museum consumer, independent publisher/consumer through the local Creator Node, and benchmark build. Manual BenchmarkDotNet execution was skipped.
- [Pages artifact #49716662074](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49716662074) passed exact-source provenance, site/asset validation, and artifact upload (43,734 bytes). Deployment was skipped by the manual gate.
- [CiAi #49716661628](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49716661628) was queued; [Sith Policy #49716661964](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49716661964) was pending at this checkpoint.

The new asset/project lifecycle test at this historical checkpoint composed finalized local media with immutable project revision persistence and independent digest read-back using deterministic fixture bytes. It was distinct from the later real SingularitySFX-to-CreatorNetwork test-host integration at [`aaac629`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/aaac62912d9ae3259df0effe2396b2af458d6d3d); neither test establishes production trusted-host authentication/authorization. StoryBuilder remains the owner of Creator Exchange destination and scene identities; its checked development roster has no CreatorNetwork / Creator Exchange entry. No public deployment, release, merge, or production trust claim is implied.

## Verified exact-head baseline — 2026-12-16 16:41 PST

Verified `development` checkpoint: [`a97f7ee4`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/a97f7ee4ec8aba8250603c00c2f863a3aca8e2e7). This commit corrects Markdown code formatting in the interoperability evidence; it is documentation-only. All four workflows completed successfully against this exact checkpoint:

- [CreatorNetwork CI #49943445863](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49943445863): .NET 10 build/test job passed; the manual BenchmarkDotNet job was skipped.
- [Sith Policy #49943445934](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49943445934): passed.
- [CiAi evidence #49943445872](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49943445872): exact-commit observation and report validation passed.
- [Pages artifact #49943446315](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49943446315): static showcase build and validation passed; the separate deployment job was skipped by the manual gate.

The repository still has exactly `development` and `master`; no PR is open. The latest successful Pages artifact is not a public deployment. No merge, NuGet publication, public hosting, credential change, or `master` mutation is claimed.


The subsequent StoryBuilder coordination refresh is recorded in [CreatorNetwork commit `bb1d4ea7`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/bb1d4ea7326db11cb4ca1ddabb971c63b3909eec) and [StoryBuilder issue #21 comment](https://github.com/TrentBest/StoryBuilder/issues/21#issuecomment-7790794873). StoryBuilder's live branch set is exactly `development` and `master`; its 38-record destination register and Repository Experience Roster still contain no CreatorNetwork / Creator Exchange destination. The request for a canonical assignment or explicit deferral is now recorded with StoryBuilder. The Creator Exchange route remains unset.


Independent-provider migration proof and remaining portability contract: [Portable Provider Migration](docs/PORTABLE_PROVIDER_MIGRATION.md).
