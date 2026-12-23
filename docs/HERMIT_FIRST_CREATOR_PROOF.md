# Hermit — first CreatorNetwork creator proof

**Status:** bounded local host handoff implemented and verified against the real .NET Creator Node in cross-repository CI run [49188006261](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49188006261); a separate same-implementation two-origin migration passed in [49188610461](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49188610461). These are local proofs, not a production publishing service.  
**Creator:** Hermit, operating only through host-registered Workshop capabilities.  
**Coordination:** [Hermit #13](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/issues/13) · [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21) · [CreatorNetwork #7](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/7)

## Why this is the first proof

The Workshop needs a creator demonstration that is concrete enough to show a creator what they gain: a work draft, a reviewable revision, a creator-controlled publication record, exact media bytes, and an independent consumer that can retrieve the work without depending on a social platform's opaque post object.

Hermit is the first Workshop creator because it already has bounded creative sessions, immutable creator drafts and journals, evidence-linked content-production records, a read-only StoryBuilder authored-scene/beat consumer, and a narrow Visualize SVG authoring capability. It can make a useful tutorial or field note about actual Workshop work. CreatorNetwork should then carry the approved result; it must not become Hermit's editor, narrator, capture engine, video renderer, or player.

The first deliverable is intentionally **a text tutorial / field-note asset with its source and production evidence**, not a claim that Hermit already records or edits a finished video or podcast. A later play-through can use the same creator/revision/publication boundary after a real capture and media-authoring capability is registered.

## Ownership

| Stage | Owner |
|---|---|
| Canonical episode/story plan, scene/beat identity, continuity | StoryBuilder |
| Creative objective, bounded orchestration, narration, evidence aggregation, immutable draft/revisions | Hermit |
| Neural graph semantics and actual inference evidence | FSM_NeuralNetworks |
| Diagram/SVG authoring | Visualize through the host-registered capability |
| Audio/video/image authoring, recording, editing and encoding | The relevant creator tool and host; not CreatorNetwork |
| Creator identity projection, authenticated actor, policy and publish authorization | Trusted host, using approved Profiles disclosure semantics where applicable |
| Publication contract, immutable publication revisions, finalized-media references | CreatorNetwork |
| Serving, presentation, discovery and audience interaction | Replaceable host/provider and client |

StoryBuilder remains canonical narrative authority. CreatorNetwork supplies domain facts and publication contracts; it does not invent scene IDs or routes. A fresh read of StoryBuilder development site/destinations.json at blob ef15555f2b65f802a0d102116dd2e518a5e2f434 contains 37 destinations and no CreatorNetwork/Creator Exchange entry.

## Local proof sequence

1. A trusted host supplies Hermit with an exact StoryBuilder authored-scene/beat manifest or an explicitly non-canonical local outline. The current StoryBuilder consumer is file-mediated; live workspace retrieval remains a separate integration.
2. Hermit uses the actual available environment/tool evidence to create an evidence-linked production journal and a bounded text creator draft. The journal records what was proposed, invoked, returned and verified; missing tools or unavailable results remain visible.
3. The host presents the immutable draft revision to the creator. A separate host-attributed review must accept that exact revision.
4. The creator makes a resource-scoped rights assertion for the exact draft revision and explicitly reviews every attached source reference. This assertion is a claim by the creator, not independent proof of ownership, license, or legal permission.
5. The trusted host authenticates the actor and authorizes this exact publication. The model cannot call the handoff or grant itself authority.
6. Hermit's local host adapter converts the reviewed text to Markdown, uploads the finalized bytes through CreatorNetwork's existing PUT /v1/assets/{assetId} route, and verifies the returned asset ID, media type, byte length and SHA-256.
7. The adapter creates a first creator-network.channel/1 publication through the existing PUT /v1/channels/{publicationId} route with a create-only precondition.
8. An independent consumer retrieves the publication and exact asset bytes, then checks the reference, length and digest.

No new CreatorNetwork endpoint or public wire schema is required for this bounded proof. The existing channel/media routes and ContentReference are reused.

## Current implementation evidence

### CreatorNetwork

- creator-network.channel/1 is the existing portable publication contract.
- The local .NET Creator Node supports finalized media upload, descriptor generation, byte-integrity checks, publication-to-media binding, immutable publication revision history, ETags/conditional writes, historical reads and an access-policy seam.
- Existing museum publisher/consumer samples exercise upload, publication and independent consumption.
- The Node binds to loopback and uses LoopbackDevelopmentAccessPolicy. It is unauthenticated and is not safe to expose to a network.
- Publication visibility remains metadata, not access-control enforcement. The channel contract now carries optional resource-scoped rights declarations, provenance records, and representation offers; these are asserted/structural records, not legal verification or contextual authorization.
- The Creator Exchange Pages feed and Resource Observatory remain illustrative fixtures; they are not live discovery or a CreatorNetwork-backed audience service.

The latest Node-binding source change [8f0adad](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/8f0adad9222fce702dbb6f81b091d84b4633b018) is included in development validation checkpoint [3769106](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/3769106fb30d6633daeeb620856c9364ec2a1c02). [CreatorNetwork CI 49188625477](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49188625477), [Sith Policy 49188625497](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49188625497), and [Pages artifact 49188625750](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49188625750) passed; Pages deployment was skipped. [CiAi evidence 49188625512](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49188625512) failed read-only observation because GitHub returned a job completion timestamp earlier than its start timestamp, the known issue tracked in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126). Earlier source checkpoint [dafa7f2](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/dafa7f205e942dc902766ec49b72a5c95f175ddf) passed CiAi observation, but that older result does not override the latest failure. Subsequent CreatorNetwork docs-only commits do not inherit the exact-head validation results.

Subsequent CreatorNetwork documentation checkpoint [739d458](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/739d458743fb1c5d008182d7ffe5ce1f7a38f347) was validated independently on its exact head: [CreatorNetwork CI 49189491836](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49189491836) passed the .NET 10 build/test workflow, [Sith Policy 49189491873](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49189491873) passed, and [Pages artifact 49189492194](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49189492194) built and validated the static artifact; its deployment step was skipped by the manual gate. [CiAi evidence 49189491883](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49189491883) completed the exact-commit observation step but failed report validation because GitHub returned a job completion timestamp earlier than its start timestamp, the known observer issue tracked in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126). This is not a CreatorNetwork test failure. These results validate the documentation checkpoint and current source together; they do not establish a public Pages deployment.

### Hermit

- createHermitCreatorWorkflow creates bounded text drafts; creator and rights review remain pending by default.
- Immutable creator revisions and host-attributed review records are implemented.
- The content-production journal and StoryBuilder scene/beat consumer preserve exact source revisions and evidence.
- src/creator-network-local-host-adapter.js provides the host-owned, loopback-only handoff. It requires an accepted review for the exact revision, a creator rights assertion covering the exact draft and every attached source ID, a host-supplied creator identity projection, and a required host authorization callback.
- The adapter forces declared visibility to private, uses create-only revision 1, and does not mutate the immutable Hermit draft. A successful handoff is returned separately.
- Hermit also has a host-owned migration adapter that copies one private revision-1 Markdown publication between two isolated local Creator Node origins. It verifies source and destination bytes, preserves publication identity/revision, and rewrites the destination location hint. [Two-origin workflow 49188610461](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49188610461) built and ran two actual Creator Nodes with separate data directories; the migration passed. Both origins use the same CreatorNetwork implementation, so this is not a second-provider interoperability proof.
- Hermit unit tests and its runtime suite passed on [6bf68fb](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/6bf68fbb3b90089c4d61b386c89a413043231317) in [Verify Hermit CI 49188006202](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49188006202). The dedicated [live integration workflow 49188006261](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49188006261) then built the actual .NET Creator Node, published the test draft, independently retrieved the publication and asset, and verified exact byte length/SHA-256. [Sith Policy 49188006195](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49188006195) also passed.
- The separate [two-origin migration workflow 49188610461](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49188610461) built two actual Creator Nodes with separate data directories and migrated a private revision-1 publication between them. Both origins use the same implementation; this does not prove second-provider interoperability.

## Explicit limits — do not market these as solved

- This is a local single-creator proof, not a public multi-creator network.
- The Node has no production authentication, identity resolution, multi-user authorization, quotas, abuse controls, remote hosting, or audience access enforcement.
- The creator rights assertion is not a legal verdict. No independent ownership/license verification, moderation, dispute, appeal, takedown, counter-notice or replica/cache revocation lifecycle is implemented.
- The adapter does not authenticate the reviewer or creator. The host callback must bind the supplied review, rights assertion and identity projection to a real authenticated host session.
- The adapter's Markdown publication now carries a RightsDeclaration scoped to the exact finalized asset and a ProvenanceRecord for the assisted-authoring operation. The rights holder is a creator assertion; provenance originator status remains explicitly Unknown.
- The first slice supports create-only revision 1 and private local text assets. It supports migration between two isolated instances of the same CreatorNetwork Node implementation, but not migration to a different provider implementation, revision-history transfer, publication updates, unpublish/delete, public discovery, feeds, subscriptions, comments, or audience analytics.
- If media upload succeeds but channel creation fails, the immutable asset remains orphaned because the current Node has no asset-delete operation.
- Hermit's creator production still lacks live model/search providers, general authoring tools, screen/microphone capture, audio/video authoring and encoding, and a durable authenticated project host. A tutorial script is not a finished video.
- No CreatorNetwork Pages deployment, package release, public service, payment flow, creator payout, or revenue is established by this proof.

## What makes CreatorNetwork valuable to a creator

The product promise is not "another place to upload a video." It is a creator-controlled origin and publication record that can be served by replaceable providers and discovered through user-directed clients. A creator should be able to keep a canonical home, choose where work is hosted, syndicate selected material to existing platforms, and move compatible publications without rebuilding identity and catalog from scratch.

The near-term demonstration should make those choices tangible before pitching a universal replacement for YouTube. The first pilot should validate that a creator can:

- create or import a work without surrendering the source project;
- inspect authorship, source lineage, rights assertions and the exact published revision;
- choose an origin/host and audience declaration;
- retrieve/export the work independently;
- syndicate selected excerpts or links to existing platforms while retaining a creator-controlled canonical home.

These are product acceptance goals, not current feature claims.

## Revenue and backing hypotheses

CreatorNetwork should earn from optional services creators knowingly choose, not from secretly controlling reach or ownership. Candidate experiments—not implemented billing features—include:

- paid managed hosting, storage, bandwidth and delivery with clear quotas and portability/export;
- paid creator workflow tools and production services;
- direct memberships, subscriptions, tips, commissions or storefront transactions where creators choose the terms;
- clearly labeled sponsorship or paid placement with transparent ranking rules;
- provider and discovery services that compete on reliability, reach and creator value rather than locking up identity or audience relationships.

Before building payment infrastructure, recruit a small pilot cohort and measure what creators actually need: reliable origin hosting, migration, discoverability, audience ownership, editing/production tools, analytics, or monetization. Do not promise equal reach, guaranteed revenue, or freedom from every platform policy. A sustainable business must prove creator value and operating costs while keeping export and provider choice real.

## Next gates

1. Connect Hermit's live model/search provider through the Workshop's HeadlessAi host boundary. The integration test currently uses a deterministic model adapter; the host must select a real endpoint/protocol/model and supply credentials through its local secret environment. No provider key belongs in browser code or the repository.
2. Build a second provider implementation and a portable export/import exercise that preserves revision history and content identity. The two-instance proof uses the same Node implementation and is not provider interoperability; do not conflate media storage with executable MicroBundle caching.
3. Complete the actor/authority, rights, moderation, dispute/takedown, retention, cache, migration and threat-model decisions before remote multi-creator hosting.
4. Design transparent discovery and user-selected feeds against existing standards and the actual creator/audience workload.
5. Validate creator willingness to pay and provider economics before implementing billing or promising revenue.
6. Ask StoryBuilder to assign the Creator Exchange's canonical destination, scene/beat placement, route and map position. A fresh register read shows 37 entries and no CreatorNetwork destination; no ID or route is claimed.

**Current decision:** the Hermit-first local text publication and same-implementation two-origin migration are now verified transport/creative-workflow proofs. They are not yet a live-model creator session, second-provider interoperability, or a public service. The earlier Starbase service-panel GLB remains a separate future media/Visualize proof.


## Exact-head validation — documentation checkpoint (2026-12-14)

The current documentation checkpoint before this evidence refresh is [`64922dc`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/64922dc6bb169073c2892f65fb43bb845f683a3d). All four workflows completed successfully against that exact commit:

- [CreatorNetwork CI 49190058843](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49190058843): .NET 10 build and tests passed, including contract/authoring/Node tests, Profiles integration, museum representation consumer, and independent museum publisher/consumer through the actual Creator Node. Benchmark build passed; manual BenchmarkDotNet execution was skipped.
- [Sith Policy 49190058781](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49190058781): passed; the two-branch policy evaluation succeeded.
- [Pages artifact 49190059095](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49190059095): static site assembly, exact-source provenance, required-page/local-asset validation, Pages configuration, and artifact upload passed. The separate `deploy` job was skipped by the manual gate; this is not a public deployment.
- [CiAi evidence 49190058801](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49190058801): exact-commit observation, report identity/schema validation, and evidence upload passed.

This is a documentation/evidence checkpoint; it does not expand the CreatorNetwork contract or close [Issue #7](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/7). The Hermit-first private, loopback-only publication and same-implementation two-origin migration remain bounded local proofs, not second-provider interoperability or public hosting. StoryBuilder remains canonical for shared narrative and destination placement. Its latest response to the CreatorNetwork handoff has not yet supplied a destination decision or authored episode/beat roster; the current checked register contains 37 destinations and no CreatorNetwork/Creator Exchange entry. No canonical ID, scene, beat, route, or map position is claimed.


## Publication-carried evidence update — 2026-12-14

The Hermit host-owned local adapter now populates the existing `creator-network.channel/1` optional evidence collections after verifying the finalized Markdown asset descriptor:

- One `RightsDeclaration` scopes the creator's assertion to the exact uploaded asset, identifies the host-projected creator as the asserted rights holder, and lists only the local workflow's declared Host and Display actions with private audience scope.
- One `ProvenanceRecord` identifies Hermit as the assisting actor, leaves originator status explicitly Unknown, records the assisted-authoring operation and exact output asset ID, and carries reviewed source IDs as external-evidence inputs. A rights-holder assertion is not treated as authorship evidence.
- The creator review and host authorization remain separate prerequisites. The rights declaration is not independent verification, and the Node remains unauthenticated and loopback-only.
- The two-origin migration integration test now checks that rights and provenance collections are preserved byte-for-byte at the object level while the delivery location hint changes.

Implementation commits: [corrected adapter](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/d870f244288361155f335f2c5b179c1e09c4b445), [unit assertions](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/d212ede71dc249754342834b59fef79d9de022b7), [real-Node integration assertions](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/0f40bfdda3b86b31e7d66d1b437d8b423c27c6d3), and [migration preservation assertions](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/a33134c9d9d8942e803490550354701e75cf1222). The Hermit development head has since advanced to `48d7663` only to refresh the Sith policy evidence file; its source/tests remain the `0f40bfd` tree. The Hermit local publication/migration run [49214533813](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49214533813) and unit run [49214533807](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49214533807) are queued, so these new assertions are not yet reported as passed. The same source revision's [Pages showcase build 49214534237](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49214534237) and [Sith Policy 49214533920](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49214533920) succeeded. CreatorNetwork's current `e3ec939` CI also passed [49214933776](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49214933776); its separate Pages publication workflow remains queued behind the manual deployment gate. No public deployment is claimed.


## Current evidence-carrying publication checkpoint — 2026-12-14

CreatorNetwork's existing creator-network.channel/1 publication now carries optional rights declarations, provenance records, and representation offers. The Node validates their resource/record cross-links before persisting a revision; the persistence/history regression exercises serialization, store recreation, and historical reads. CreatorNetwork exact-head CI [49214933776](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49214933776) passed on [e3ec939](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/e3ec939177ac4ea4c62337dadd0b1663a4e5888c): 54 contract/authoring/Node tests, 8 Profiles integration tests, museum representation consumer, independent museum publisher/consumer through the actual Creator Node, and benchmark build; manual BenchmarkDotNet was skipped.

Hermit source [0f40bfd](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/0f40bfdda3b86b31e7d66d1b437d8b423c27c6d3) now asserts the real-Node read-back includes the rights declaration and provenance record and explicitly checks originator status Unknown. The same-implementation migration test checks that both collections survive migration. Exact-head Hermit Verify [49214533807](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49214533807) and local creator/origin proof [49214533813](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49214533813) both passed. The local proof passed both real-Node tests: exact publication read-back with rights/provenance evidence and private publication migration between two separate local Creator Nodes with evidence preservation and byte verification. Hermit's Pages artifact build [49214534237](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49214534237) passed assembly/validation; its separate deploy job was skipped. The latest Hermit development head is [48d7663](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/48d76632998165e6e4da77c84250eb1689cc8a5), a generated Sith policy evidence refresh after the source/test commit.

The Node remains unauthenticated and loopback-only. Same-implementation two-origin migration is not independent-provider interoperability. Rights declarations are creator assertions, not legal findings; provenance records are not authorship proof. No public hosting, production authorization, moderation/takedown, discovery, payment, deployment, or release is established.


## Current CreatorNetwork and StoryBuilder handoff — 2026-12-14

CreatorNetwork development now includes the Evidence Vault room and fourth Proof Stage card in [1785bb5](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/1785bb5b53e062e7c1af7b9cae3fa31630dc26a5). Exact-head CreatorNetwork CI [49215879584](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49215879584) passed: 54 contract/authoring/Node tests, 8 Profiles integration tests, museum representation consumer, independent museum publisher/consumer through the actual Creator Node, and benchmark build; manual BenchmarkDotNet was skipped. The follow-on exact-head documentation checkpoint [4c58b25](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/4c58b2551f8efa58555582c61ff73f11e0853629) passed CreatorNetwork CI [49216466274](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49216466274), Pages artifact [49216466354](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49216466354), Sith Policy [49216466161](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49216466161), and CiAi evidence [49216466272](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49216466272). Pages artifact validation and upload passed; deploy was skipped by the manual gate. No CreatorNetwork deployment is claimed.

StoryBuilder development was checked at [dd8da61](https://github.com/TrentBest/StoryBuilder/commit/dd8da61594e3169f3f839d75aa427c9445fc5c5c); its destination register remains 37 records and has no CreatorNetwork / Creator Exchange entry. The proposed Cinematic Pages Experience Contract calls for a future CreatorNetwork audio pilot, but no approved original audio asset or rights-holder assertion has been supplied. The Creator Exchange remains a static interactive prototype; its Creator Studio is browser-local draft/export UI and its Resource Observatory/feed are illustrative fixtures.

## Hermit content-format preservation — 2026-12-14

Hermit's local publication adapter now carries the selected Hermit draft format and immutable draft/revision identity inside the finalized Markdown asset's YAML front matter:

- `contract_version` preserves the Hermit draft contract version.
- `draft_id` and `revision_id` bind the asset envelope to the reviewed Hermit source revision.
- `format` preserves the selected Hermit content form. Hermit creator-draft contract `1.1.0` adds `tutorial`, `podcast-script`, and `video-script` while retaining backward import support for `1.0.0` journals; existing `article`, `field-note`, `story`, `poem`, `diagram-brief`, `interactive-concept`, and `other` remain available. Production plans map `tutorial` to `tutorial`, `podcast` to a text `podcast-script`, `video` to a text `video-script`, and `interactive-experience` to `interactive-concept`. These labels describe the text draft's intent, not completed media.

This is content-level metadata, not a new CreatorNetwork channel field or endpoint. The existing `text/markdown; charset=utf-8` media type, asset descriptor integrity checks, `creator-network.channel/1` publication, rights assertion, and provenance record remain unchanged. A tutorial can be authored as an article/field note with explicit steps in its Markdown body; the current proof publishes a tutorial text/script, not captured video or an executable Experience.

Implementation: Hermit [adapter change 35e38fb](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/35e38fb6e217f31995e0578176645cf3bfd25103), [format/revision assertions 570c40d](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/570c40df00f979d4c778fe15451434691fcc7a5e), and [Hermit workflow documentation f98690d](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/f98690d96e573bf78d820d8a785d95166896bd40). Exact-head unit, live Creator Node, Sith, and Pages artifact validation for this new increment is pending. The previous source checkpoint [0f40bfd](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/0f40bfdda3b86b31e7d66d1b437d8b423c27c6d3) passed Verify, Sith, and the two-Node local creator/origin proof [49214533807](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49214533807) [49214533920](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49214533920) [49214533813](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49214533813).

## Exact-head Hermit tutorial metadata validation — 2026-12-14

The Hermit Markdown front-matter increment is now validated. The first Verify attempt exposed an over-escaped test regex; the assertion was corrected in [d47e05d](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/d47e05d2db2e85af5dfbbed6ebdbf73176f73006), then the exact-head checks passed:

- [Verify Hermit 49221560081](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49221560081): all deterministic runtime/lesson tests passed (390 total; 387 passed, 2 skipped, 0 failed).
- [Hermit × CreatorNetwork local proof 49221560210](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49221560210): built the actual Creator Node and passed publication, independent read-back, and two-origin migration tests.
- [Sith Policy 49221560089](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49221560089): passed.
- [Hermit Pages artifact 49221560499](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49221560499): static showcase build/validation passed; its separate deploy job was skipped by the manual gate.

The latest Hermit `development` head is [d2812ca](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/d2812ca021a530492eaf7a86b12be710efd4f100), a generated Sith policy evidence refresh after the validated source/test commit; the compare shows no additional source changes. CreatorNetwork's matching documentation checkpoint [472116f](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/472116f5fda6e47be816ba88e529b22fcdebe433) also passed all four exact-head gates: [CI 49221322050](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49221322050), [Sith 49221322068](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49221322068), [CiAi 49221322058](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49221322058), and [Pages artifact 49221322532](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49221322532). CreatorNetwork Pages deployment was skipped by its manual gate. Neither repository's static artifact build is represented as a public deployment.

## Typed tutorial and creator-draft compatibility proof — 2026-12-14

Hermit's creator-draft contract is now `1.1.0`. The production journal handoff no longer downgrades every production to `other`: tutorial plans remain `tutorial`; podcast and video plans become text-only `podcast-script` and `video-script`; interactive-experience plans become `interactive-concept`. Existing `1.0.0` creator-journal exports remain importable, and the compatibility test exercises a legacy journal round-trip.

The real-Node integration fixture now publishes a typed `tutorial` and reads back the exact finalized Markdown bytes, asserting the contract version, draft ID, reviewed revision ID, and tutorial format in the asset front matter. It still uses the existing `creator-network.channel/1` manifest and existing asset/channel routes; no CreatorNetwork wire schema or endpoint was added.

Exact source proof at Hermit [9b9adce](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/9b9adce8defe9985a155c845d7c333c5475826d2):
- [Verify Hermit 49222906934](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49222906934): passed.
- [Real Creator Node tutorial publication/read-back and two-origin migration 49222906892](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49222906892): passed.
- [Sith Policy 49222906867](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49222906867): passed.
- [Hermit Pages artifact 49222907224](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49222907224): build/validation passed; deploy skipped by manual gate.

Hermit development has since advanced to [384b0dc](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/384b0dc4717c6b7857e6143251a9f861e5f56e3f), a generated Sith policy evidence refresh only; its source tree is identical to the validated 9b9adce checkpoint.

CreatorNetwork [9640c7c](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/9640c7c2fb9f27b3c42dd243dfd573924319f644) passed [CI 49222373660](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49222373660), [Sith 49222373550](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49222373550), and [Pages artifact 49222373963](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49222373963). CiAi [49222373573](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49222373573) and its retry reproduced the known GitHub inverted job-timestamp issue tracked in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126); CreatorNetwork CI, Sith, and Pages artifact remain independently green. The CreatorNetwork deploy job was skipped by its manual gate.

These checks prove the typed private local text tutorial handoff and exact-byte retrieval. They do not prove finished video/podcast media, a public Creator Node, a production identity/rights authority, independent-provider federation, or public Pages deployment.

## Host-adapter read-back verification — 2026-12-15

Hermit's local host adapter now verifies the completed publication through the same consumer-facing read routes after a successful create-only channel write:

- It retrieves the created channel and checks the channel schema, publication identity, revision, private visibility, exact asset reference, and the presence of the matching resource-scoped rights and provenance records.
- It retrieves the finalized Markdown asset and checks the returned media type, byte length, and SHA-256 against the exact bytes Hermit uploaded.
- The adapter reports `readbackVerified: true` only after both reads match. If read-back fails after the channel has been created, the typed handoff error records `publicationCreated: true` and `assetUploaded: true` so the host does not mistake an uncertain response for a failed create.
- Unit coverage includes a deliberately tampered asset read-back and requires a fail-closed mismatch result.

Implementation: Hermit [read-back implementation 79b2766](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/79b276674b5b92e9f51be731c18bac72e82e9405), [read-back tests 39fe41f](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/39fe41f906fe3f3e84635aa6624f687a31b877b0), and [workflow documentation ba61ef8](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/ba61ef816fc6215f80ce91ee3f58a164fce20355). Exact-head Verify, Creator Node integration, Sith Policy, and Pages artifact validation have been queued for the Hermit documentation checkpoint; results are not yet reported as passed.

This strengthens the local transport proof only. The Node remains unauthenticated and loopback-only; publication visibility is not audience access control; rights remain creator assertions; model input in CI remains deterministic; and the two-origin migration still uses the same CreatorNetwork implementation. No public deployment or production publishing service is claimed.

### Interrupted-write recovery semantics — 2026-12-15

Hermit's adapter now distinguishes a confirmed publication from an uncertain write: after a confirmed channel-create response, a later read-back failure reports `publicationCreated: true`; if the channel PUT loses its response, `publicationCreated` is `null` and `publicationState` is `unknown`. This avoids telling a host that publication failed when the server may have committed before the connection was lost. A regression test simulates that exact interruption after the test server stores the channel.

Implementation: [Hermit adapter 4359ea8](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/4359ea8abdda92b418cac32415d80c5e131e77f3), [interrupted-write test 5deba8c](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/5deba8c9e3469ce24d33def314f4ffb5bbfd66cb), and [recovery-state documentation 72b4d3c](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/72b4d3ced078d50da61f0e24da92d5d7021ca77c). Exact-head validation is queued; no pass is claimed yet.

These changes improve the host's recovery signal; they do not add a durable idempotency key, publication update protocol, or production authenticated host.

## Optional external creative source — OpenClaw exploration (2026-12-16)

OpenClaw is being considered as **one optional upstream source of creative proposals for Hermit**, not as a replacement for Hermit, CreatorNetwork, StoryBuilder, or the Workshop's specialist authoring tools. This is an interoperability experiment only: no OpenClaw adapter, connection, provider contract, deployment, or end-to-end evidence is currently claimed by this repository.

The intended authority flow is:

1. **OpenClaw proposes.** It may contribute ideas, research leads, draft material, or bounded creative suggestions through an explicitly selected adapter. Its output is untrusted input, not a tool result or an authoritative fact.
2. **The trusted host mediates.** The host owns process/network access, credentials, tool registration, context selection, budgets, timeouts, cancellation, and audit records. OpenClaw must not receive ambient CreatorNetwork, project-repository, StoryBuilder-canon, or publication credentials.
3. **Hermit directs the creative work.** Hermit owns the creative objective, bounded orchestration, focus selection, narration, provenance aggregation, and immutable draft/revision lifecycle. It evaluates candidate output against the accepted objective and any exact StoryBuilder-authored plan; it does not silently promote model output to canon.
4. **Specialist tools make artifacts.** Actual media or Experience outputs must come from the owning Workshop capability and carry its own execution evidence, version, input lineage, and finalized artifact identity. A model's statement that it created or verified something is not evidence that a tool ran.
5. **CreatorNetwork receives only the reviewed handoff.** The existing local handoff remains the boundary: exact immutable draft review, resource-scoped rights assertion, host-supplied creator identity projection, explicit host authorization, finalized asset upload, immutable publication creation, and independent read-back. OpenClaw cannot approve, assert rights, authenticate a creator, or publish.

### Required acceptance before calling this an integration

- Select and inspect the actual OpenClaw interface and deployment model; do not invent an endpoint or assume its permissions model.
- Use an explicit, bounded host adapter with request/response correlation, strict payload limits, timeout/cancellation, and a deterministic fake for tests.
- Treat prompts, retrieved material, and OpenClaw responses as untrusted; test prompt-injection attempts, malformed/oversized output, replay or correlation mismatch, attempted tool-scope escalation, and provider failure.
- Keep credentials out of browser code, repository content, logs, publication metadata, and model-visible context unless a specific capability explicitly requires a host-mediated secret operation.
- Preserve provider/adapter/model identifiers and relevant non-secret configuration, request correlation, input references, timestamps, output digest, and subsequent specialist-tool evidence in Hermit's production journal.
- Prove that OpenClaw cannot mutate StoryBuilder canon, register or widen capabilities, write CreatorNetwork projects, satisfy review, assert rights, or trigger publication.
- Retain the deterministic existing path as the baseline and compare the external-source path against the same creator review and publication gates.

The desired result is not “OpenClaw runs Hermit.” It is a replaceable creative input that can collaborate with Hermit while the Workshop retains authority over context, tools, identity, execution, artifacts, narrative continuity, and publication. A successful experiment would validate interoperability at those boundaries; it would not by itself establish production security, a public creator network, or a complete streaming pipeline.

## SingularitySFX first-principles lesson

The real SFX → CreatorNetwork project-revision test is now also the source of Hermit's first Workshop teaching lesson. The Hermit integration workflow pins CreatorNetwork at `934e69f364e454faf0bfba188915adca2e65db62` and SingularitySFX at `60ee8490294638ee2ebbdf1e2bc25bb1442ea85217800234c9f691a08465a75a`. The test can emit a metadata-only evidence report after it has independently verified the uploaded WAV bytes, immutable project revision, and idempotent commit replay. Hermit's consumer validates the exact SingularitySFX source revision and artifact/read-back digests, then creates an evidence-linked, unpublished tutorial draft through its existing production journal and creator-draft contracts.

- [SingularitySFX integration test](../tests/CreatorNetwork.SingularitySFX.Integration.Tests/SfxToCreatorProjectRevisionTests.cs)
- [Hermit evidence adapter](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/blob/development/src/hermit-sfx-first-principles-lesson.js)
- [Hermit cross-repository workflow](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/blob/development/.github/workflows/creatornetwork-local-publication.yml)
- [Hermit production issue #13](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/issues/13)

The report is emitted only when the trusted test host supplies `SINGULARITY_SFX_EVIDENCE_PATH`; it contains no WAV bytes, credentials, or public asset URL. The same CI job separately retains the exact WAV bytes that passed independent Creator Node read-back in its review artifact. CreatorNetwork's public Revision Listening Room publishes evidence metadata only and lets a reviewer import the matching WAV and optional Markdown draft locally; it validates the RIFF/WAVE PCM16 structure, byte length, sample rate, frame count, and artifact/read-back digests before enabling browser-local playback. The browser does not upload the media, and Pages does not publish the WAV. This remains a local CI proof and unpublished draft, not a public media-distribution service or live recording/device-output integration.
