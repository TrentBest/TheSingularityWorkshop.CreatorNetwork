# CreatorNetwork — Repository Experience Brief

> Owner-maintained handoff for StoryBuilder coordination. This brief describes the current evidence and a proposed visitor experience; it does not assign canonical StoryBuilder IDs or authorize publication.

## Identity

- **Repository:** TrentBest/TheSingularityWorkshop.CreatorNetwork
- **Accountable owner:** TrentBest
- **Purpose in one sentence:** CreatorNetwork is the creator-owned, format-independent studio and exchange for authoring projects, preserving immutable revisions, carrying rights/provenance evidence, and choosing how finalized work is published and discovered.
- **Intended visitor:** Independent creators, collaborators, and viewers who want creator-owned work without platform-format lock-in.
- **What the visitor should understand after the opening:** The creator owns the project, its revisions, its publication choices, and the evidence attached to every finalized asset.
- **Primary destination / Pages URL:** Candidate CreatorNetwork Pages experience; public route remains unverified. StoryBuilder has not yet assigned a canonical destination ID.
- **Return path to the Workshop:** Pending StoryBuilder canonical route and return-passage assignment; do not invent a parallel destination.

## Opening cinematic

**Premise:** A creator enters a working studio where drafts, assets, revisions, and publication choices are visible as parts of one creator-owned project. The visitor follows one finalized asset from specialist production into an immutable project revision and inspects its provenance.

**Target duration:** 20–45 seconds for a future authored opening.

| Beat | Visitor sees / hears | Purpose | Evidence classification |
|---|---|---|---|
| Threshold | A quiet studio threshold and a project awaiting its creator | Establish creator ownership rather than platform ownership | Planned |
| Reveal | Project, asset, revision, rights, and provenance layers resolve into one workspace | Show the actual CreatorNetwork abstraction | Illustrative until the Pages scene is implemented |
| Demonstration | A finalized WAV asset is uploaded, digest-verified, and committed into an immutable project revision | Show the verified specialist-to-project handoff | Live in automated integration tests; not a public hosted workflow |
| Identity | CreatorNetwork is named as the project/revision/publication authority | Make ownership boundaries explicit | Factual |
| Invitation | Visitor opens a project record and inspects revision lineage | Give control to the visitor | Current site has a local/browser Studio surface; repository-backed authoring is not yet demonstrated there |

- **Skip:** Required for a future cinematic opening; not yet verified.
- **Replay:** Required for a future cinematic opening; not yet verified.
- **Sound-off equivalent:** All essential meaning must be visible in text, diagrams, and captions.
- **Captions / transcript:** Required before any voiced opening is accepted.
- **Reduced-motion behavior:** Required; provide a static equivalent and respect reduced-motion preferences.
- **Media sources and rights/provenance:** Use Workshop-owned assets or assets with explicit source, license, attribution, and redistribution evidence.
- **Autoplay audio:** Off. Any sound preview requires an explicit visitor gesture.

## Navigation model

- [x] Static / guided authoring journey — current Pages artifact model.
- [ ] FPS / first-person — desired future diegetic Studio/Exchange manifestation; not implemented or claimed.
- [ ] Domain-specific controls — future project/asset/revision inspection controls.

The current site must not be described as a live hosted CreatorNetwork service. The browser Studio surface is not evidence of a production authenticated connection to Creator Node or the project repository.

## Technical truth and evidence

| Claim shown to visitor | Classification | Implementation location | Test / source evidence | Last verified SHA |
|---|---|---|---|---|
| Creator project revisions preserve creator/project identity, ordered assets, and edit-operation lineage | Live | `src/CreatorNetwork.Contracts/CreatorProjectRevision.cs` | Contract and repository test suites | `0c2b28c7a6d3fd97a7a09d431acc4973a3864cc2` baseline |
| Creator Node stores finalized media and serves verified asset bytes | Live | `src/CreatorNetwork.Node`, `src/CreatorNetwork.Authoring/CreatorNodeClient.cs` | Media delivery, asset binding, and project repository tests | `0c2b28c7a6d3fd97a7a09d431acc4973a3864cc2` baseline |
| SingularitySFX offline pipeline creates a WAV and CreatorNetwork records it in an immutable project revision with idempotent replay and independent digest read-back | Live in automated local integration test | `tests/CreatorNetwork.SingularitySFX.Integration.Tests/SfxToCreatorProjectRevisionTests.cs` | Exact-source integration test; CreatorNetwork development checkpoint `0fc6380e55d37d120ef5543042e12306155ae7f0` passed the .NET 10 CI workflow #50445948393, Sith Policy #50445948456, CiAi evidence #50445948465, and Pages workflow #50445948642. The SFX source pin remains `60ee8490294638ee2ebbdf1e2bc25bb1442ea85217800234c9f691a08465a75a`. | CreatorNetwork source at the CI run SHA; SingularitySFX pin `60ee8490294638ee2ebbdf1e2bc25bb1442ea85217800234c9f691a08465a75a` |
| Pages artifact assembly, provenance, local links, and required assets validate | Live at exact development checkpoint | `.github/workflows/pages.yml`, `site/` | [Pages workflow #50445948642](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/50445948642) completed successfully for `0fc6380e55d37d120ef5543042e12306155ae7f0`; this is workflow/artifact evidence, not by itself proof of a public production service | `0fc6380e55d37d120ef5543042e12306155ae7f0` |
| Public CreatorNetwork route is deployed and connected to a live creator service | Not claimed | — | No deployment or production service proof | — |

## Visual and audio ownership

- **Visualization source / owner:** Visualize owns visualization and scene realization; CreatorNetwork owns project/revision meaning.
- **Rendering source / owner:** Renderer owns rendering policy and representations.
- **Audio or score source / owner:** SingularitySFX owns sound synthesis/DSP; Experiences owns score/performance intent where applicable.
- **Asset provenance and approval:** CreatorNetwork records creator-supplied rights/provenance declarations; declarations are not independent identity verification or proof of legal rights.
- **Fallback when an optional provider is unavailable:** Preserve the project record and show a clear unavailable-provider state; never silently substitute an unverified asset.
- **Unverified integrations that must not be implied:** Production authentication/authorization, remote/federated Creator Nodes, live playback, external-platform publishing, and a live hosted creator network.

## Status and visitor handoff

- **Build status source:** [CreatorNetwork CI](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/workflows/ci.yml)
- **Test status source:** [CreatorNetwork CI](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/workflows/ci.yml)
- **Pages artifact / workflow evidence:** [Pages workflow](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/workflows/pages.yml); exact development checkpoint `0fc6380e55d37d120ef5543042e12306155ae7f0` completed successfully in workflow #50445948642.
- **Known limitations:** Creator Node's default local host is unauthenticated; the integration test substitutes a permissive test-only access policy. Browser Studio state is not yet a repository-backed production authoring session. Publication/distribution and external channels remain bounded by the implemented contracts and authorization gates.
- **Next meaningful action for the visitor:** Inspect a project revision and trace a finalized asset to its specialist operation and byte digest.
- **Related repository handoffs and why they matter:** SingularitySFX generates and processes sound; StoryBuilder assigns shared narrative destination and visitor continuity; Visualize/Renderer provide future presentation capabilities without taking ownership of creator records.

## Acceptance record

- [ ] Opening explains CreatorNetwork's actual project/revision/publication authority.
- [ ] Skip and Replay are available.
- [ ] Essential meaning survives sound-off and reduced-motion settings.
- [ ] Navigation model is introduced before required interaction.
- [ ] Controls behave as described, or prototype status is explicit.
- [x] Status and source evidence are linked.
- [ ] Live, simulated, illustrative, and planned claims are distinguishable throughout the final experience.
- [ ] Return-to-Workshop path works.
- [ ] Owning repository build and tests pass at the exact revision presented.

**Reviewed by repository owner:** Pending
**Review date (UTC):** Pending
**Source revision:** `0fc6380e55d37d120ef5543042e12306155ae7f0` (exact-head CI, Sith Policy, CiAi evidence, and Pages workflow passed)
**Outstanding decisions:** StoryBuilder canonical destination/route/scene/beat/map/return IDs; production authentication boundary; repository-backed Studio workflow; approval for public deployment.


## StoryBuilder coordination — 2026-12-18

Canonical narrative and visitor-route coordination is tracked in [StoryBuilder issue #60 — The Creator's Studio and Exchange](https://github.com/TrentBest/StoryBuilder/issues/60). StoryBuilder owns canonical destination/place/route/scene/beat identities, campaign continuity, and the Workshop return passage; this repository must not mint parallel canonical IDs. The issue coordinates the creator journey with [CreatorNetwork #10](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/10) and [Hermit #13](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/issues/13) / [Hermit #16](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/issues/16).

Until StoryBuilder assigns those identities and the owner verifies the final experience, this brief remains an implementation-owned proposal. The existing Pages artifact and local Creator Node must not be represented as a deployed production creator network.
