![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# CreatorNetwork — The Content Creator Platform

**Creator-facing presentation:** [Independent Creator Network pitch & ideation boards](site/independent-creator-network.html) · [Tracked work](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/16)

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![Repository](https://img.shields.io/badge/GitHub-CreatorNetwork-181717?logo=github)](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork)
[![CreatorNetwork CI](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/workflows/ci.yml/badge.svg?branch=development)](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/workflows/ci.yml)
[![Pages deployment](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/workflows/pages.yml/badge.svg?branch=development)](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/workflows/pages.yml)
[![CiAi evidence](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/workflows/ciai-evidence.yml/badge.svg?branch=development)](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/workflows/ciai-evidence.yml)
[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/workflows/sith-policy.yml)

> **Creators should own their identity, publications, and audience relationships. Viewers should choose how they discover and experience them. Hosting and discovery providers should be replaceable.**

CreatorNetwork is The Singularity Workshop's creator-owned, format-independent **Content Creator system**: one coherent environment to create, edit, organize, revise, preview, finalize, publish, distribute, and preserve every kind of content—without forcing creators into video-first, short-form, or feed-first formats. External platforms remain optional export destinations, never dependencies.

**[Theory](docs/THEORY.md) · [Architecture](docs/ARCHITECTURE.md) · [Publication Contracts](docs/PUBLICATION_CONTRACTS.md) · [Getting Started](docs/GETTING_STARTED.md) · [Full Docs Index](DOCUMENTATION_INDEX.md)**

---

## Why Creators Move to CreatorNetwork

Today's platforms give you reach, then quietly hold your work hostage. Change one format trend, trigger one opaque moderation rule, or lose access to one account, and years of effort vanish overnight.

**CreatorNetwork flips the deal:**

- **You stop renting your audience.** Your identity, publications, and audience links aren't locked inside one app or one vendor's database. If a host gets greedy or shuts down, you take your work and move—without starting over from zero.
- **Make the thing you actually want to make.** You aren't squeezed into 60-second vertical video, algorithmic feeds, or "post daily or die" treadmills. Write a story, ship an interactive world, publish raw audio, or combine all of them in one project. External platforms are just optional places to export a copy—not the boss of your format.
- **Remix and collaborate without getting erased.** Build with reusable assets, characters, audio, and scenes where lineage stays attached to the work. When someone extends what you made, you stay credited—and granular rights declarations let you decide what can be viewed, cached, remixed, or sold.
- **One studio, no duct-tape stack.** Create, revise, preview, finalize, and preserve everything in one place with non-destructive history. You always have the exact version you approved, plus a clean, verifiable record of how it was made.
- **Platform rules don't dictate your livelihood.** CreatorNetwork isn't a middleman built to skim your ad revenue or trap you behind a 30–50% storefront tax. Pricing, distribution, and licensing stay yours to choose.

| Today's platforms | CreatorNetwork |
|---|---|
| You rent an account, an audience, and a feed | You own your identity, publications, and revision history |
| One format wins; everything else gets buried | Format-independent—text, audio, interactive worlds, mixed media |
| "Display" quietly turns into scraping, training, or lock-in | Resource-scoped rights & provenance stay attached to the exact file |

> **The short version:** Build once in a studio you control. Keep your name on it. Let people experience it anywhere. Never rebuild your career because a platform changed its mind.

---

## Current Status & Boundaries

CreatorNetwork is under active **development** (local loopback proofs and CI-verified contracts). Because it is not yet a public service, here is the exact line between what works today and what does not:

| Works today (local / CI-verified) | Not yet implemented / out of scope |
|---|---|
| `creator-network.channel/1` publication contract with structural rights, provenance, and representation evidence | Production authentication, authorization, or legal rights verification |
| Local loopback Node (`127.0.0.1:5080`, override via `CREATORNETWORK_URL` for loopback only) with immutable revision snapshots | Remote/public hosting, distributed storage, or non-loopback binding |
| `CreatorProjectRevision`, `ICreatorProjectRepository`, and local `FileCreatorProjectRepository` with idempotency receipts & writer serialization | Remote project API, backup system, or browser Studio connection |
| `RightsDeclarationEvaluator.Evaluate` for deterministic scope checks (exact resource, action, audience, territory, UTC window) | Wildcard matching, geo-inference, cryptographic evidence, or takedown/moderation |
| One-provider museum publisher/consumer HTTP round trip & `POST /v1/world-contributions/packages` (64 assets / 64 MiB cap, SHA-256 verified) | Second independent provider, federation, or committed-history resolution for packages |
| Pinned offline [SingularitySFX](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX/commit/2e674684e48077dd13b3d0d6b6371cebe42811e45b434e41b6ed6c50f33d1cb3) WAV render → Node upload → SHA-256 read-back → immutable revision lineage | Full DAW, live audio editor, device playback, or production host auth |
| Hermit cross-repo local text-draft proof & same-implementation two-origin migration | Live StoryBuilder destination assignment, public deployment, or payments/monetization |

*Note: Historical commit checkpoints, CI run IDs, and Pages artifact hashes are moved out of this README into `docs/VALIDATION_LOG.md` so the front door stays readable.*

---

## Branch Policy & Pages Pipeline

This repository follows the two-branch **Sith policy**:

- **`development`** — active integration branch for source, dependencies, builds, tests, and docs.
- **`master`** — release-aligned branch preserving the last published/released state.

Every push to `development` builds the static showcase, stamps exact-source provenance, and validates local assets/routes. Pull requests validate without publishing. **Deployment is gated manually** (`deploy: true`): a green Pages badge or workflow run does *not* imply a public deployment. See [Pages build and publication](docs/PAGES_DEPLOYMENT.md).

---

## 01 — Why CreatorNetwork?

Centralized platforms bundle identity, storage, discovery, audience relationships, and monetization behind one vendor's policies. CreatorNetwork separates those concerns:

- **Creator-owned identity** decoupled from any single host.
- **Portable publications** referencing typed Experiences, MicroBundles, and finalized media without vendor lock-in.
- **Replaceable hosting & independent discovery** so work can migrate or replicate without rebuilding identity.
- **Traceable lineage & granular reuse** — provenance records distinguish subjects, logical works, sources, and derivatives; display permission never implies caching, redistribution, or commercial use.
- **Cross-platform, format-independent authoring** across text, audio, media, simulations, and interactive environments.

---

## 02 — System Overview

At the center is a creator project/revision lifecycle connected to the provider-neutral `creator-network.channel/1` contract. Storage, discovery, delivery, and presentation are replaceable providers around that portable center.

<p align="center"><img src="docs/assets/creator-network-overview.svg" alt="Creator-owned identity and publication manifests connect to replaceable hosting and independent discovery; multiple clients consume the same publications." width="100%"></p>

---

## 03 — Where It Fits in The Singularity Workshop

CreatorNetwork owns the end-to-end creator product and workflow while delegating focused technical domains to first-party Workshop specialists through explicit contracts:

| Component | Responsibility |
|---|---|
| **CreatorNetwork** | Integrated creator workflow: modality-neutral projects/revisions, finalized representations, portable publications, provenance/rights, migration, and creator economics. |
| [StoryBuilder](https://github.com/TrentBest/StoryBuilder) | Canonical story records, narrative authoring, scenes, beats, timelines, and story provenance. |
| [Experiences](https://github.com/TrentBest/TheSingularityWorkshop.Experiences) | Reusable Experience definitions, composition, validation, and finalization. |
| [Profiles](https://github.com/TrentBest/TheSingularityWorkshop.Profiles) | Shared domain semantics for entities, claims, relationships, and observer-specific disclosure. |
| [UserIO](https://github.com/TrentBest/FSM_UserIO) | Source-neutral semantic interaction and host-owned device/permission adapters. |
| [SingularitySFX](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX) | Sound-source models, synthesis/DSP, and audio processing. Pinned .NET 10 offline slice: sine-tone, ADSR, gain, tremolo, filters, PCM16 WAV. |
| [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain) | Domain contracts for independently meaningful MicroBundles (referenced, never redefined). |
| [MicroBundleRepository](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository) | Immutable MicroBundle/Experience artifact storage and retrieval. |
| [FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS) | Resolves and assembles runtime capabilities for a host. |

---

## 04 — Current Proofs

1. **Contract & evidence validation:** Structural cross-link validation for rights, provenance, and representation offers inside `creator-network.channel/1`.
2. **Local media & revision binding:** Finalized assets bound by ID, media type, byte length, and SHA-256 alongside immutable revision snapshots and typed Experience/MicroBundle references.
3. **Deterministic rights scope evaluation:** `RightsDeclarationEvaluator.Evaluate` returns explicit outcomes for missing, inactive, mismatched, ungranted, or expired declarations.
4. **Independent museum round trip:** Separate-process publisher attaches evidence; consumer validates cross-links and downloads only the approved representation.
5. **Declarative world contributions:** `POST /v1/world-contributions/packages` exports and validates non-executable props, signs, field notes, and ambient media against local asset digests.
6. **Real specialist integration:** [SfxToCreatorProjectRevisionTests](tests/CreatorNetwork.SingularitySFX.Integration.Tests/SfxToCreatorProjectRevisionTests.cs) invokes pinned SingularitySFX (`2e67468`), uploads the WAV to the local Node, verifies bytes/digest on read-back, and commits immutable lineage with idempotent replay ([CI run](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49971409728)).
7. **Hermit first-creator proof:** Private, loopback-only adapter publishes reviewed Markdown drafts with creator rights assertions and assisted-authoring provenance (originator status `Unknown`), migrating across two isolated instances of the same Node.

---

## 05 — Documentation

| Topic | Guide |
|---|---|
| Concept & ownership | [Theory](docs/THEORY.md) · [Architecture](docs/ARCHITECTURE.md) |
| Contracts & trust | [Publication Contracts](docs/PUBLICATION_CONTRACTS.md) · [Provenance & Representations](docs/PROVENANCE_AND_REPRESENTATIONS.md) · [Security & Trust](docs/SECURITY_AND_TRUST.md) |
| Project & media model | [Creator Project Model](docs/CREATOR_PROJECT_MODEL.md) · [Repository Port](docs/CREATOR_PROJECT_REPOSITORY_PORT.md) · [Repository Design](docs/CREATOR_PROJECT_REPOSITORY_DESIGN.md) · [Local Media Assets](docs/MEDIA_ASSETS.md) |
| Integrations & proofs | [Getting Started](docs/GETTING_STARTED.md) · [Profiles Integration](docs/PROFILES_INTEGRATION.md) · [World Contributions](docs/WORLD_CONTRIBUTIONS.md) · [Hermit First Creator Proof](docs/HERMIT_FIRST_CREATOR_PROOF.md) |
| Samples | [Museum Publisher](samples/CreatorNetwork.MuseumPublisher/README.md) · [Museum Consumer](samples/CreatorNetwork.MuseumConsumer/README.md) |
| Studio, ops & portability | [Studio & Streaming](docs/CREATOR_STUDIO_AND_STREAMING.md) · [Interoperability](docs/INTEROPERABILITY.md) · [Portable Provider Migration](docs/PORTABLE_PROVIDER_MIGRATION.md) · [Pages Deployment](docs/PAGES_DEPLOYMENT.md) · [Performance](docs/PERFORMANCE.md) · [Development](docs/DEVELOPMENT.md) |

---

## Resources & Support

- **Source:** [CreatorNetwork on GitHub](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork)
- **The Singularity Workshop:** [GitHub profile](https://github.com/TrentBest) · [Coder Legion](https://coderlegion.com/user/The%2BSingularity%2BWorkshop)
- **Community:** [Coder Legion](https://coderlegion.com/)
- **Support:** [Patreon](https://www.patreon.com/c/TheSingularityWorkshop) · [PayPal](https://www.paypal.com/donate/?hosted_button_id=3Z7263LCQMV9J)

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>
