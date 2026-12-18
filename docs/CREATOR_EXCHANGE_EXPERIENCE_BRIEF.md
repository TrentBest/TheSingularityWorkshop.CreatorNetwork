# Creator Exchange — repository experience brief

**Status:** owner-review draft  
**Repository:** [TrentBest/TheSingularityWorkshop.CreatorNetwork](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork)  
**Latest Node-binding source change:** [`8f0adad9222fce702dbb6f81b091d84b4633b018`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/8f0adad9222fce702dbb6f81b091d84b4633b018) (validated in development checkpoint `3769106`)  
**Latest Pages/Studio evidence correction:** [`85572115e120f475c6ce81a3bef43c0ba94282f0`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/85572115e120f475c6ce81a3bef43c0ba94282f0)  
**Domain/evidence review:** [Domain Review](DOMAIN_REVIEW.md) (current development document)  
**Latest Pages presentation increment:** [`7357aa4`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/7357aa41d760412d89ba2b1f2ba69dabad69d854) (Sound Core and Recording Suite now surface the real SFX → local Creator Node → immutable revision proof; Studio evidence tile links the integration test and CI run). The six-station Exchange ownership rail and optional Economy shop doorway remain from [`8557211`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/85572115e120f475c6ce81a3bef43c0ba94282f0); the five-beat opening remains at [`f443403`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/f443403019df9d654ecadf18a9bfd8e60c3d1673)  
**Latest verified specialist integration:** CreatorNetwork development source [`587e562`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/587e56230d1469a606b0a83db80065c371e08b87) pins SingularitySFX [`2e67468`](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX/commit/2e674684e48077dd13b3d0d6b6371cebe42811e45b434e41b6ed6c50f33d1cb3). The integration now composes sine renderer → linear ADSR → linear gain → PCM16/WAVE encoder → actual local Creator Node upload → independent byte/digest read-back → immutable project revision with exact tool lineage and idempotent replay. Exact-head [CreatorNetwork CI run 49971409728](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49971409728) and [Pages artifact run 49971410316](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49971410316) passed; the Pages deploy job remains separately gated. Host authorization and owner scope remain test fixtures only.
**StoryBuilder coordination:** [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21)  
**Domain gate:** [CreatorNetwork #7](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/7)

## Identity

- **Experience:** The Creator Exchange
- **Purpose in one sentence:** The public-facing Creator Studio and Exchange: one integrated, format-independent home where creators shape projects across modalities, preserve their revisions, finalize work, and choose how it is published and distributed—without surrendering canonical origin or depending on a third-party platform.
- **Intended visitor:** Creators, publishers, independent hosts, and audiences who want alternatives to opaque platform-controlled distribution.
- **Authoritative domain data:** CreatorNetwork publication contracts, creator-selected origin references, content references, provenance/rights declarations, and provider/discovery metadata. StoryBuilder owns shared narrative canon; CreatorNetwork owns the technical truth.
- **Primary destination:** Creator Exchange Pages artifact built from `development`; latest exact-head artifact validation passed, but the deploy job was skipped and no new public deployment is claimed.
- **Return path:** StoryBuilder Archive and the Workshop front door, linked from the portal.

## Product-domain boundary and current handoff — 2026-12-13

The Creator Exchange is the visitor-facing manifestation of CreatorNetwork's larger creator product, not the complete product definition. CreatorNetwork owns the integrated creator workspace, project/source/revision lifecycle, non-destructive editing workflow, preview/finalization, publication and distribution choices, portability, and creator economics. The current Pages Studio remains a local browser prototype: its draft is stored in browser localStorage and exported as a demo JSON snapshot; it is not backed by the Creator Node and does not implement a persisted project editor.

Workshop specialists retain implementation ownership behind CreatorNetwork's creator-facing workflow: StoryBuilder owns canonical narrative authoring; Experiences owns Experience definitions/composition; UserIO and host adapters own capture/source permissions; SingularitySFX owns audio authoring and processing; Renderer owns rendering; Visualize owns visualization; MicroBundleDomain and MicroBundleRepository own MicroBundle meaning and immutable artifact retrieval; FSM_COS owns runtime composition; FSM_Execution owns general workflow execution. The CreatorNetwork project-revision contract now has a host-neutral ICreatorProjectRepository port and a durable local FileCreatorProjectRepository adapter. The file adapter persists immutable owner/project history and idempotency receipts in one aggregate, serializes writers across repository instances sharing a filesystem, validates history and fingerprints on read, and reports missing assets without rewriting history. Deterministic in-memory tests specify the port contract; separate file-adapter tests cover persistence across recreation, same-process instance contention, independent-process competing writers followed by fresh-reader-process recovery/read-back on the GitHub-hosted Linux runner, retry identity, owner isolation, missing assets, and corruption rejection. This is local filesystem persistence, not a distributed store, universal power-loss guarantee, project HTTP route, or production authorization. A separate pinned-SingularitySFX integration test now renders a real signal, applies linear ADSR and linear gain, encodes a PCM16 WAV, uploads it through the actual local Creator Node, independently verifies its bytes/digest, and commits the exact asset plus specialist operation/version lineage through this repository adapter. The test proves idempotent replay and read-back, but its access policy and owner scope are test fixtures, not production creator authentication or authorization.

StoryBuilder's current [Cinematic Pages Experience Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/CINEMATIC_PAGES_EXPERIENCE_CONTRACT.md) sets the shared five-beat opening, immediate Skip/Explore, accessibility, evidence classification, and optional user-initiated audio expectations. CreatorNetwork supplied its destination handoff in [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21#issuecomment-7689749254): proposed framing is **The Creator Exchange / Creator Studio**, a living production atelier showing source material becoming edited/revised work and then a finalized publication, with outside platforms as optional outward routes. The current StoryBuilder `site/destinations.json` register contains no CreatorNetwork/Creator Exchange record. Canonical destination ID/route, place/scene/revision/beat identities, map placement, and return route remain StoryBuilder decisions; CreatorNetwork must not invent them.

The existing Page remains a section-based portal with a simulated discovery feed and local authoring prototype. It is not yet the spatial/FPS/RPG creator atelier, a live federated network, or a server-backed studio. Preserve those distinctions in every visual and narrative claim.

### Economy-owned creator shops — optional discovery integration

Economy remains the commerce authority. Its current source-backed slice includes canonical `EconomyShop` / `CommerceItem` / variant identities, `MarketplaceOffer` as a descriptive offer record, immutable shop snapshots, `CreatorShopCatalog` schema-v1 deterministic export/import, and optional provider-neutral `ShopConnectors`. The existing connector's identity map and native source are in-memory; the catalog is not durably hosted, and the connector does not implement checkout, payment, inventory mutation, orders, or fulfillment. See [Economy #36 — Creator-owned merch shops](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/36).

CreatorNetwork now provides a narrow optional publication reference via `ContentReference.ForCreatorShopCatalog`:
- It carries the canonical Economy shop GUID, the Economy creator-shop-catalog v1 media type, and the creator-selected origin URI.
- It does not copy the catalog, duplicate product/variant/offer identities, or fetch the origin.
- The origin URI is an untrusted location hint, not proof of shop ownership, authentication, authorization, stock, price, or purchase capability.
- The CreatorNetwork host still applies its own publication visibility and rights/provenance policy. A public discovery reference does not grant redistribution or transaction permission.

This is a typed cross-domain reference contract, not yet a live Creator Exchange shop directory, catalog-sync consumer, or storefront renderer. Economy does not depend on CreatorNetwork; the CreatorNetwork contract consumes only the stable shop identity and origin pointer. A host may compose both domains without introducing a dependency from Economy core to publication, discovery, or presentation.

### Pages manifestation of the shop boundary

The Creator Exchange portal now exposes the optional shop relationship in two deliberately bounded exhibits:

- The Exchange ownership rail has a sixth **Optional Shop** station. It states that Economy owns shop/product/variant/offer identities and that CreatorNetwork contributes only a typed discovery pointer.
- The typed-resource observatory has a fourth **Creator Shop** selector. Its fixed sample GUID demonstrates the `creator-shop-catalog` resource kind, schema-v1 media type, unpinned catalog revision, no digest, and creator-selected origin hint.

Both are static contract illustrations, not live shop telemetry. The page does not fetch an Economy catalog or shop origin, and it does not provide checkout, inventory, payment, or fulfillment. The explicit caveat remains visible.



## Project repository port checkpoint — 2026-12-15

The editable-project domain now has a source-level persistence seam in addition to its modality-neutral revision vocabulary:

- [Repository port](../src/CreatorNetwork.Authoring/ICreatorProjectRepository.cs) defines owner-scoped commit, history read, and retry-receipt lookup.
- [Contract tests](../tests/CreatorNetwork.Contracts.Tests/CreatorProjectRepositoryContractTests.cs) exercise create-only revision 1, exact-parent append, stale-writer conflict, idempotency, owner-scope isolation, missing assets, and publication-failure isolation against a deterministic in-memory adapter.
- [Adapter requirements](CREATOR_PROJECT_REPOSITORY_PORT.md) specify durable atomic head/receipt transitions, whole-history validation, and fail-closed corruption behavior.

This does not change the Pages Studio classification: the browser Studio is still a local prototype and is not connected to this repository port. The local durable adapter has regression coverage for adapter recreation, same-process contention, independent-process competing writers, fresh-reader-process recovery/read-back, lock release after forcibly terminating the process holding the exclusive lease, and removal of an abandoned temporary aggregate on the next commit. These process/temporary-file recovery tests pass on the GitHub-hosted Linux runner. The test does not terminate a writer during the actual temporary-file write/flush/rename sequence; power-loss durability and behavior on intended desktop/deployment filesystems still need operational validation. No project endpoint, trusted host authorization, or full persisted browser editor is claimed. The Pages workflow remains artifact validation with a separate manual deploy gate.

The exact source checkpoint 64460825c7368f5c00cfb31f89aa2a2f18f58ce9 passed CreatorNetwork CI, Sith Policy, and Pages artifact validation (deployment skipped). The documentation-only follow-up at 84baf270d020cc9fc0a71967c4f6d79bed997b95 had its exact-head workflow runs queued at the time of this update; see the [development Actions history](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions?query=branch%3Adevelopment). Do not infer verification of a later documentation revision from the preceding source checkpoint.

## Visitor journey and current implementation

| Beat | Current experience | Classification |
|---|---|---|
| Arrival | Creator Exchange identity, animated illustrated opening, invitation into the studio | Implemented static Pages source |
| Purpose | Explains creator-controlled origins, transparent discovery, optional distribution, and hosting choice | Implemented explanatory content |
| Explore | Interactive orbit nodes inspect work, discovery, delivery, and origin concepts; the Experience hall links to Workshop destinations | Implemented browser interaction; destination cards are illustrative navigation |
| Discover | Visitor selects sample domains and chronological/domain/mixed-demo ordering; each item explains why it appears | Simulated feed using hard-coded sample records; no live federation, remote index, or personalization |
| Create | Local creator-space prototype edits a name/tagline/accent, adds content cards, filters content types, and previews links/video | Local browser prototype |
| Preserve | Save creator-space draft in browser storage and export a JSON snapshot | Local-only prototype; export is not a publication |
| Prove | First viewport links Build + Tests, Sith Policy, Pages artifact, CiAi evidence, and exact artifact build record | Workflow/status projections plus generated exact-SHA artifact provenance |
| Handoff | StoryBuilder Archive and Workshop front door links | Navigation only; no runtime dependency |

## Opening cinematic

The portal now runs a five-beat CSS/SVG illustrated sequence for approximately 7.6 seconds unless the visitor prefers reduced motion. A keyboard-operable **Skip opening** control is available during the sequence; **Replay the opening** becomes available after the sequence completes. The experience is silent; no audio is required or played automatically. These controls were added at Pages source revision `f443403019df9d654ecadf18a9bfd8e60c3d1673`; exact-head validation subsequently passed at `cfd582eeab8c3f6257b0dc733cafc9fd05f9ec37`.

The five beats are arrival, creative purpose, creator community, origin/user-directed discovery, and invitation into the Exchange. This is a cinematic portal, not yet a five-beat FPS/RPG world. Do not imply that a live CreatorNetwork server or a CreatorNetwork-backed feed powers the page.

**Next presentation increment:** make the domain-specific spaces more explorable while preserving keyboard/touch access, visible evidence boundaries, and the distinction between the simulated feed and a future independent network.

## Navigation and accessibility

- Current navigation is a responsive, section-based portal with scene-dock anchors, opening Skip/Replay controls, a skip link, and reduced-motion handling.
- Orbit controls and feed-order/domain controls are native buttons/inputs with state reflected to assistive technology where implemented.
- The local Studio uses ordinary browser controls and local storage; it is not an authenticated account or remotely hosted creator space.
- The page is not yet a non-scrolling FPS/RPG world. Do not describe it as one.
- No audio playback or device capture is implemented by CreatorNetwork. [SingularitySFX](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX) provides tested offline sine rendering, linear ADSR, linear gain, and PCM16 WAV encoding; CreatorNetwork has a CI-verified test-host path from that real artifact through local asset storage to immutable project revision. Experiences owns cue/scene intent, and the host owns playback, timing, device permissions, and production authorization. This does not establish a DAW, recording/mixing, live playback, or a connected browser audio editor.

## Technical truth and evidence

| Claim | Classification | Source / evidence |
|---|---|---|
| Creator Exchange portal and interactive narrative sections | Implemented as static source | `site/index.html`, `site/assets/portal.js`, `site/assets/portal.css` |
| Visitor-directed feed selection and ordering | Simulated | `site/assets/portal.js` hard-coded `sampleItems`; no network fetch |
| Creator-space authoring and preview | Local prototype | `site/experience/index.html`, `site/experience/studio.js` |
| Browser save and JSON export | Local prototype | `localStorage` key `creatornetwork.studio.v1`; exported schema `creator-network.creator-space-demo/1` explicitly marks itself demo-only |
| Publication and media transport | Bounded local proof | .NET contracts, loopback-only Creator Node, museum publisher/consumer samples |
| Specialist audio artifact to project revision | Narrow CI-verified integration proof | Pinned SingularitySFX sine renderer, linear ADSR, linear gain, PCM16/WAVE encoder, actual local Creator Node upload/download, SHA-256 verification, immutable project revision and idempotent replay; test-only access policy/owner scope |
| Cross-device upload/playback, remote feeds, federation, public hosting | Planned / unverified | Not established by current code or Pages artifact |
| Creator authentication, legal rights verification, moderation, dispute/takedown workflow | Not implemented as production capability | See [Security and Trust](SECURITY_AND_TRUST.md) and [Domain Review](DOMAIN_REVIEW.md) |

### Exact source evidence

The integrated audio source/test checkpoint [`aaac629`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/aaac62912d9ae3259df0effe2396b2af458d6d3d) pins SingularitySFX [`1e91b21`](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX/commit/1e91b21f4d1d04336751e5793d92855a1092c8f48f16b5803e636f1065622d99) and passed all four exact-head workflows:

- [CreatorNetwork CI 49963465880](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49963465880): 122 CreatorNetwork tests, 8 Profiles tests, 26 SingularitySFX core tests, and 1 SFX-to-project-revision integration test passed. Museum consumer/publisher proofs and benchmark build passed; manual BenchmarkDotNet execution was skipped.
- [Sith Policy 49963465863](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49963465863) passed; exactly `development` and `master` remain.
- [CiAi evidence 49963466109](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49963466109) passed exact-commit observation and report identity/schema validation.
- [Pages artifact 49963466361](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49963466361) passed build, exact-source provenance, required-page/local-asset validation, Pages configuration, and artifact upload. Artifact `github-pages` ID `17074869376` (43,735 bytes); deployment was skipped by the manual gate.

The subsequent Pages presentation update at [`7357aa4`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/7357aa41d760412d89ba2b1f2ba69dabad69d854) was validated in [Pages artifact run 49964228153](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49964228153), artifact `github-pages` ID `17074723863` (43,898 bytes). Exact-head checkpoint [`e2b1ef7`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/e2b1ef7afab6643c014c223e36b1534199d7b588) passed CreatorNetwork CI [#49964227708](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49964227708), Sith [#49964227779](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49964227779), CiAi [#49964227707](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49964227707), and Pages [#49964228153](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49964228153). Pages deployment was skipped.

The audio integration is a real local composition proof, but its host access policy and owner scope are test fixtures. It does not establish production creator authentication, device playback/capture, a live browser editor, a remote Creator Node, or public hosting. The Pages portal remains a static section-based experience with a localStorage-backed Studio prototype; no public deployment or public CreatorNetwork service is claimed.

## Ownership and handoffs

- **CreatorNetwork:** portable publication/distribution, provenance/rights assertions, discovery/addressing, and provider portability.
- **Experiences:** authoring, validation, finalization, scene composition, and playback orchestration.
- **MicroBundleDomain / MicroBundleRepository:** MicroBundle meaning and immutable executable artifact retrieval/cache.
- **Profiles:** identity semantics and disclosure projection; trusted hosts enforce authentication and authorization.
- **Economy:** shops, products, offers, and economic intent; CreatorNetwork may eventually publish an optional shop reference.
- **StoryBuilder:** shared world, narrative continuity, destination register, and cross-repository visitor wayfinding.
- **Host/provider:** canonical origin, storage, serving policy, authentication, authorization, availability, and provider-specific enforcement.

CreatorNetwork must not become a parallel authoring editor, DAW, capture engine, encoder, player, identity provider, commerce engine, or runtime composer.

## Next acceptance work

1. Owner-review this brief and approve the Creator Exchange's one-sentence role and visitor journey.
2. Coordinate a **partial** destination entry with StoryBuilder #21 only after the brief is reviewed; keep `canonicalRoute` null until deployment and independent live-route observation are authorized and verified.
3. Continue improving the opening and accessible handoff, while preserving the verified five-beat Skip/Replay controls and avoiding claims of a live backend.
4. Choose one domain-approved publication vertical slice only after CreatorNetwork #7 resolves revision history, finalized-asset binding, and authentication-versus-resource-authorization ordering.
5. Keep all future evidence pinned to exact source SHAs and distinguish build artifacts from published destinations.

## Acceptance record

- [ ] Repository owner reviewed and approved this brief.
- [ ] StoryBuilder destination entry accepted by the StoryBuilder coordinator.
- [x] Opening Skip/Replay and accessible five-beat opening passed exact-head CI and Pages artifact validation; deployment remains a separate manual gate.
- [ ] Visitor-visible claims match implementation and exact evidence.
- [ ] Any future live integration is demonstrated by an independent consumer and owner-controlled host/provider.

**Owner review:** pending  
**Review date:** pending  
**Latest exact-head validation:** `d19ae1888bf8451124d4e9bc8453f5e5ca296d2d`  
**Latest Pages implementation:** `f443403019df9d654ecadf18a9bfd8e60c3d1673`  
**Domain/evidence review source:** `dd77309e9ce7e56df3c0d32345a3286e8c9d0182`


## Latest exact-head continuation — 2026-12-07

CreatorNetwork development checkpoint [`5edc81e`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/5edc81e26d8758cbc8e7ad4ec87f9a03e85e402b) passed all four exact-head workflows:

- [CreatorNetwork CI 47758223102](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47758223102): passed; the manual BenchmarkDotNet job was skipped.
- [Sith Policy 47758223126](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47758223126): passed.
- [Pages artifact 47758223776](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47758223776): build, provenance, required-page/local-asset validation, Pages configuration, and artifact upload passed. The separate `deploy` job was skipped by the explicit gate.
- [CiAi exact-head evidence 47758223045](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47758223045): passed.

The Pages workflow's skipped deploy job reported equal start/completion timestamps on this run, so the CiAi observer passed without exercising the inverted-timestamp case. [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126) remains open until its focused regression behavior is implemented and verified; this successful run is not evidence that the observer defect has been fixed.

This checkpoint validates the current source and artifact only. It does not claim a public deployment, production CreatorNetwork service, or resolution of Issue #7. The StoryBuilder destination register remains StoryBuilder-owned; no canonical Creator Exchange route is asserted.



## Domain implementation update — 2026-12-08

The first publication-integrity increment now binds local content references to finalized asset descriptors before a channel publication is committed. References without an explicit external `SourceUri` must resolve by asset ID and match media type, byte length, and SHA-256. External source URIs remain untrusted location hints and are not fetched. The host write-policy callback runs before descriptor lookup, so denied callers cannot use validation responses to probe local asset existence.

This improves the actual publication path; it does not turn the local loopback Node into a public network, prove rights, authenticate creators, or establish remote import. The broader architectural choice is to reuse MicroBundleRepository's immutable Experience artifact/address contracts rather than duplicating artifact storage in CreatorNetwork, while keeping CreatorNetwork responsible for publication/discovery references and creator distribution policy.

The next technical slice is immutable publication revision history with a current pointer, followed by a typed reference to the upstream finalized Experience artifact and an independent consumer. The visitor-facing Creator Exchange remains a static portal until a separate authorized deployment; StoryBuilder remains the owner of canonical destination placement.



## Exact-head validation — local publication binding increment (2026-12-08)

Source revision [`0065580c87f02ee742fe1c90f000c332d0efd237`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/0065580c87f02ee742fe1c90f000c332d0efd237) includes the local publication-to-asset binding implementation and its documentation.

- [CreatorNetwork CI #47957526799](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47957526799): **passed**. Contract/Node tests: 45 passed, 0 failed, 0 skipped. Profiles integration tests: 8 passed, 0 failed, 0 skipped. Build succeeded with 0 warnings and 0 errors. The manual BenchmarkDotNet job was skipped.
- [Sith Policy #47957526856](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47957526856): **passed**.
- [Pages artifact #47957527369](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47957527369): **passed** build and artifact preparation; the separate `deploy` job was skipped by the explicit manual gate. This is artifact validation, not a public deployment.
- [CiAi evidence #47957526935](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47957526935): **failed** during read-only observation because GitHub again returned an inverted timestamp interval for the intentionally skipped Pages deploy job. The observer reports `GitHub job completion timestamp predates its start timestamp`; the report is not serialized. This is the already-tracked provider compatibility defect in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126), not a CreatorNetwork build/test or Pages artifact failure.

The new asset-binding regression test is included in the 45 passing contract/Node tests. The successful CI, Sith, and Pages artifact results remain distinct from the CiAi observer failure. No public deployment, release, merge, branch deletion, or credential setup occurred.



## Publication lifecycle implementation update — 2026-12-08

The local Node now retains immutable publication revision snapshots and exposes authorized historical reads at `GET /v1/channels/{publicationId}/revisions/{revision}`. Each revision has its own ETag. The current publication remains the pointer returned by `GET /v1/channels/{publicationId}`; updating it does not overwrite prior snapshots. A new regression test proves two revisions survive a fresh host/store instance.

This is still a single-process local provider. Historical reads use the existing publication-level host authorization callback; there is no separate revision/audience policy, distributed writer coordination, retention/legal-hold system, or tamper-evident audit log. The static Creator Exchange feed remains simulated, and this API change does not make the Pages experience a live network client.



## Typed resource distribution update — 2026-12-08

Publication references now distinguish open resource kinds and exact immutable versions. Existing media references remain compatible; Experience and MicroBundle artifact references must carry an exact version, SHA-256, and HTTP(S) location hint. CreatorNetwork validates that metadata but does not fetch or duplicate upstream artifacts. An Experience artifact reference targets the owning MicroBundleRepository address contract; consumers must resolve and verify the exact identity/digest through that repository.

This is the foundation for a broader Creator Exchange that can distribute Experiences, executable artifacts, media, meshes, datasets, and other typed resources without treating everything as a video or treating every resource as executable. The browser discovery feed is still simulated until a separate provider-backed consumer is implemented.



## Exact-head validation — typed resource reference increment (2026-12-08)

Source checkpoint [`9b3339a`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/9b3339ad477895e6281677694d7b18dca0b79107) includes the open resource-kind/version fields, immutable Experience/MicroBundle reference validation, and regression tests.

- [CreatorNetwork CI #47960180435](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47960180435): **passed**; 49 contract/Node tests and 8 Profiles integration tests passed, with 0 failures and 0 skipped tests. Build succeeded with 0 warnings and 0 errors. Manual BenchmarkDotNet execution was skipped.
- [Sith Policy #47960180523](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47960180523): **passed**.
- [Pages artifact #47960181401](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47960181401): **passed** build and artifact preparation; deploy was skipped by the manual gate.
- [CiAi evidence #47960180437](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47960180437): **failed** because GitHub again supplied an inverted timestamp interval for the intentionally skipped Pages deploy job. This is the known observer defect tracked in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126); it does not invalidate the separate CreatorNetwork CI, Sith, or Pages artifact results.

The typed reference contract does not fetch remote artifacts or assert origin trust. The independent consumer must resolve the exact identity/version/digest through the owning repository and verify returned bytes. The current Pages feed remains simulated.



## Exact-head validation — typed artifact identity factories (2026-12-08)

Source checkpoint [`60da750`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/60da7500142086f89056a9d723d47d5d0033c24b) adds `ContentReference.ForExperienceArtifact` and `ForMicroBundleArtifact` factories. Both preserve the owning domain's non-zero unsigned numeric identity, exact version, SHA-256, source location, and resource-kind token. Validation rejects nonnumeric/zero IDs for these known immutable artifact kinds.

- [CreatorNetwork CI #47960895286](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47960895286): **passed**; 50 contract/Node tests and 8 Profiles integration tests passed, with 0 failures and 0 skipped tests. Build succeeded with 0 warnings and 0 errors. Manual BenchmarkDotNet was skipped.
- [Sith Policy #47960895251](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47960895251): **passed**.
- [Pages artifact #47960895910](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47960895910): **passed** build and artifact preparation; deploy was skipped by the manual gate.
- [CiAi evidence #47960895345](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47960895345): **passed** exact-commit observation. This successful run does not exercise or close the inverted skipped-job timestamp regression tracked in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126).

This makes the portable reference shape easier to construct correctly while preserving provider ownership. It still does not fetch artifacts or prove that a source URI is a trusted origin.



## Creator Exchange typed-resource observatory — 2026-12-08

The Pages source now includes an interactive **Resource Observatory** on the Exchange floor. Visitors can select Experience artifact, MicroBundle artifact, or media/resource and inspect the illustrative resource kind, stable identity, version, digest role, provider ownership, and consumer action. The selectors are keyboard-operable native buttons with `aria-pressed`; the changing readout uses `aria-live`. The layout adapts to narrow screens and respects reduced-motion preferences.

All displayed identities are explicitly demonstration fixtures. The page does not call a repository, retrieve live artifact metadata, or execute a resource. It explains the boundary: CreatorNetwork carries typed references; owning repositories serve immutable artifacts; the consumer verifies exact identity/digest; the host owns composition and execution. The page remains a static, section-based experience rather than an FPS/RPG runtime.

Exact Pages source checkpoint [`9a1c570`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/9a1c57018ab0951f5f7a906dbea358e608ee906d) passed:
- [CreatorNetwork CI #47961642843](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47961642843): **passed**; 50 contract/Node tests + 8 Profiles integration tests, zero failures/skips, build 0 warnings/errors. Manual BenchmarkDotNet skipped.
- [Sith Policy #47961642938](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47961642938): **passed**.
- [Pages artifact #47961643046](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47961643046): **passed** build and artifact preparation; deploy was skipped by the manual gate.
- [CiAi evidence #47961642747](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47961642747): **passed** exact-commit observation. This run does not establish that the CiAi #126 inverted skipped-job timestamp regression is fixed.

This is a validated Pages artifact, not a new public deployment. StoryBuilder still owns the shared destination register and canonical route.


## Exact-head continuation — 2026-12-08

CreatorNetwork development is now at [`5fed15b`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/5fed15b13b35e3d4a46c5086dd860a8573bff682). The latest documentation pass reconciles the independent museum publisher/consumer proof: the separate-process consumer retrieves the published channel, selects the declared approved alternative, and verifies the streamed bytes against the declared length and SHA-256. This remains one local provider boundary, not multi-provider portability or production trust.

Exact-head provider evidence:
- [CreatorNetwork CI #304](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47978348551): passed.
- [Sith Policy #294](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47978348553): passed; the branch inventory remains exactly `development` and `master`.
- [Pages artifact #174](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47978348929): passed artifact build and provenance validation; deployment did not run.
- [CiAi evidence #175](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47978348570): failed report validation after the observer encountered GitHub's inverted timestamp for a skipped job. The defect remains tracked in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126).

The Creator Exchange Resource Observatory is implemented in the Pages source, but its identities remain illustrative fixtures and it does not fetch live artifact metadata. The Creator Exchange brief remains an owner-review draft. A source-grounded contribution has been posted to [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21); StoryBuilder retains authority over the destination register and canonical narrative route. No register edit or Pages deployment is claimed.

Authoring-provider discovery has advanced: [TheSingularityWorkshop.SingularitySFX](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX) now owns a tested offline mono float32 sine renderer and PCM16 WAV encoder on its `development` branch. CreatorNetwork's CI pins SFX `1e91b21` and proves the real artifact-to-local-Node-to-immutable-project-revision path, including exact tool-version lineage and digest read-back. [Experiences #72](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/72) coordinates the first audible Experience proof; it does not own or implement the audio engine. CreatorNetwork's browser Studio remains a local draft/export prototype, not an audio authoring or playback tool.

No public deployment, merge, release, package publication, master change, or branch deletion occurred.


## Exact-head evidence refresh — 2026-12-08

The current CreatorNetwork `development` evidence checkpoint is [`cc860f0`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/cc860f00d8fbf86bcb8ae27d034dd6880350891d). The commit is a documentation-only StoryBuilder alignment update; the preceding implementation and Pages source checkpoint remains [`9a1c570`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/9a1c57018ab0951f5f7a906dbea358e608ee906d). The exact-head workflow results for `cc860f0` are:

- [CreatorNetwork CI #47986186750](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47986186750): **passed**. Contract/Node tests, Profiles integration tests, both museum consumer exercises, and benchmark build all succeeded; the manual BenchmarkDotNet execution was skipped.
- [Sith Policy #47986186766](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47986186766): **passed**.
- [Pages artifact #47986187406](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47986187406): **passed** build, provenance, required-page/local-asset validation, and artifact upload. The deploy job was **skipped** by the manual gate; this is not a public deployment.
- [CiAi evidence #47986186728](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47986186728): exact checkout, pinned observer build, onboarding validation, and observation succeeded; report identity/schema validation failed on the known inverted timestamp for a skipped job, tracked in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126). Do not weaken the evidence gate or treat this as a CreatorNetwork test failure.

The Pages experience includes the Creator Exchange Resource Observatory, but its resource identities remain illustrative fixtures: it does not query MicroBundleRepository or retrieve live artifact metadata. The independent museum HTTP consumer proves one local provider boundary for publication metadata and media bytes, not multi-provider portability. StoryBuilder owns the canonical narrative route and shared destination register; this repository supplies its domain facts and evidence. No StoryBuilder register edit, public Pages deployment, release, package publication, merge, or master change is claimed. The branch inventory remains exactly `development` and `master`.


## Latest verified implementation and StoryBuilder coordination — 2026-12-09

The latest verified implementation/Pages source checkpoint is [`9a1c57018ab0951f5f7a906dbea358e608ee906d`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/9a1c57018ab0951f5f7a906dbea358e608ee906d). The Creator Exchange now includes the interactive Resource Observatory: visitors can switch among Experience artifact, MicroBundle artifact, and media/resource fixtures and inspect the stable identity/version/digest role, owning provider, and consumer action. The selectors are keyboard-operable, expose their selected state, update a live readout, adapt to narrow screens, and respect reduced-motion preferences. The resource records are illustrative fixtures; the page makes no repository calls and does not execute artifacts.

Exact-source evidence:
- [CreatorNetwork CI #47961642843](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47961642843): passed; 50 contract/Node tests and 8 Profiles integration tests, zero failures/skips and zero build warnings/errors. Manual BenchmarkDotNet skipped.
- [Sith Policy #47961642938](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47961642938): passed.
- [Pages artifact #47961643046](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47961643046): passed build/provenance/page validation and artifact preparation; deployment skipped by the manual gate.
- [CiAi evidence #47961642747](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47961642747): passed this observation only; the known skipped-job timestamp compatibility issue remains open in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126).

The underlying implementation now includes local finalized-media reference binding, immutable publication revision snapshots/current-pointer behavior, and typed/versioned Experience and MicroBundle artifact references. It still does not provide an independent Experience-artifact consumer, second-provider migration, production identity/authorization, provider-enforced rights evaluation, live discovery, or a public CreatorNetwork service.

The earlier StoryBuilder `development` destination-register snapshot recorded in this section contained 31 records and no CreatorNetwork/Creator Exchange entry. The StoryBuilder roster contains the generic CreatorNetwork ownership statement but no owner-specific destination brief entry. StoryBuilder #21 remains the register owner; StoryBuilder #26 remains the shared Pages-language coordination work item. The Creator Exchange is therefore still an owner-review candidate with no assigned canonical route or destination ID. This repository supplies the brief and evidence; StoryBuilder owns the shared register and narrative placement.

**Current publication state:** the Pages artifact is validated, but the deploy job was skipped. No public deployment or canonical route is claimed. Owner review remains pending, and [CreatorNetwork #7](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/7) remains the domain/trust approval gate.

## Hermit as the first Workshop creator — 2026-12-14

The immediate creator demonstration is now sequenced around Hermit rather than the earlier Starbase GLB proposal. Hermit already has bounded creative sessions, immutable creator drafts/revisions, evidence-linked production journals, a file-mediated StoryBuilder scene/beat consumer, and a narrow Visualize SVG authoring capability. Its new host-owned local adapter maps an accepted exact-revision text draft to CreatorNetwork's existing finalized-media and channel/1 routes.

The proposed first piece is a text tutorial/field note with source and production evidence. It is not a finished video, podcast recording, screen capture, or playable Experience. The adapter is loopback-only and private-only, requires a host authorization callback and an exact-revision creator review, and preserves a creator rights assertion as an assertion—not independent legal verification. It adds no CreatorNetwork endpoint or wire schema.

The adapter's Hermit unit tests passed, but those tests use a fake HTTP transport. The cross-repository CI job [49188006261](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49188006261) built the actual .NET Creator Node, published the test draft, independently retrieved the publication and media bytes, and verified the exact length/digest. The test uses a deterministic model adapter; live model-provider configuration remains outstanding. The [two-origin migration proof 49188610461](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49188610461) also moved the private revision-1 text publication between two isolated instances of the same Node implementation and verified destination bytes; this is not a second-provider test. See [Hermit First Creator Proof](HERMIT_FIRST_CREATOR_PROOF.md) for the exact boundary and commercial hypotheses.

This local slice does not solve production authentication, authorization, legal rights, moderation/takedown, remote hosting, public discovery, feed delivery, migration, payment, creator payouts, or revenue. The Creator Exchange Page remains a static explanatory experience with illustrative discovery fixtures. The latest Node-binding validation checkpoint passed CreatorNetwork CI, Sith Policy and Pages artifact assembly; Pages deployment was skipped. CiAi read-only observation failed on the known GitHub inverted skipped-job timestamp defect in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126), not on CreatorNetwork build/test or Pages artifact validation. StoryBuilder still owns the canonical Creator Exchange destination and route; a fresh read of StoryBuilder development site/destinations.json at blob ef15555f2b65f802a0d102116dd2e518a5e2f434 contains 37 entries and no CreatorNetwork/Creator Exchange destination, so no ID or route has been assigned. The earlier Starbase service-panel GLB handoff remains a separate future media/Visualize proof, not the first creator workflow.



## Exact-head validation — documentation checkpoint (2026-12-14)

The current documentation checkpoint before this evidence refresh is [`64922dc`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/64922dc6bb169073c2892f65fb43bb845f683a3d). All four workflows completed successfully against that exact commit:

- [CreatorNetwork CI 49190058843](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49190058843): .NET 10 build and tests passed, including contract/authoring/Node tests, Profiles integration, museum representation consumer, and independent museum publisher/consumer through the actual Creator Node. Benchmark build passed; manual BenchmarkDotNet execution was skipped.
- [Sith Policy 49190058781](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49190058781): passed; the two-branch policy evaluation succeeded.
- [Pages artifact 49190059095](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49190059095): static site assembly, exact-source provenance, required-page/local-asset validation, Pages configuration, and artifact upload passed. The separate `deploy` job was skipped by the manual gate; this is not a public deployment.
- [CiAi evidence 49190058801](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49190058801): exact-commit observation, report identity/schema validation, and evidence upload passed.

This is a documentation/evidence checkpoint; it does not expand the CreatorNetwork contract or close [Issue #7](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/7). The Hermit-first private, loopback-only publication and same-implementation two-origin migration remain bounded local proofs, not second-provider interoperability or public hosting. StoryBuilder remains canonical for shared narrative and destination placement. Its latest response to the CreatorNetwork handoff has not yet supplied a destination decision or authored episode/beat roster; the current checked register contains 37 destinations and no CreatorNetwork/Creator Exchange entry. No canonical ID, scene, beat, route, or map position is claimed.


## Exact-head continuation — publication-carried evidence and current CI (2026-12-14 04:50 UTC)

The latest CreatorNetwork `development` head is [`e3ec939`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/e3ec939177ac4ea4c62337dadd0b1663a4e5888c). Its exact-head [CreatorNetwork CI 49214933776](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49214933776) passed: contracts/authoring/Node tests, Profiles integration, museum representation consumer, independent museum publisher/consumer through Creator Node, and benchmark build. The manual BenchmarkDotNet execution was skipped. At this checkpoint, [CiAi 49214933753](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49214933753) remained queued, [Sith Policy 49214933723](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49214933723) remained pending, and [Publish CreatorNetwork Pages 49214934114](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49214934114) was queued. The Pages publication/deployment gate remains owner-controlled; no public deployment is claimed.

The evidence-bearing publication increment is now implemented on the existing `creator-network.channel/1` contract: optional rights declarations, provenance records, and representation offers are persisted as part of publication revisions and structurally validated on publication acceptance. The Hermit local adapter writes a creator rights assertion scoped to the exact finalized Markdown artifact and assisted-authoring provenance, with originator status explicitly Unknown. These assertions do not independently verify ownership, authorship, or permission. The Hermit local publication/migration and unit workflows remain queued at source revision [`0f40bfd`](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/0f40bfdda3b86b31e7d66d1b437d8b423c27c6d3); its Pages showcase build and Sith Policy run succeeded. Hermit's current branch head [`48d7663`](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/48d76632998165e6e4da77c84250eb1689cc8a5f) changes only the generated Sith policy evidence file.

The Creator Exchange Pages remains an evidence-labelled experience with a local draft/export Studio prototype and illustrative Resource Observatory fixtures; it is not a live discovery service or a production publishing console. The StoryBuilder destination register is still blob `49cf9c29c6b9ca0d812979b12c82de0b990d3146` (37 entries, no CreatorNetwork/Creator Exchange entry). StoryBuilder `development` is [`8bf5092`](https://github.com/TrentBest/StoryBuilder/commit/8bf5092391baae5bb9da30a37847c481b546da49); issues [#21](https://github.com/TrentBest/StoryBuilder/issues/21) and [#26](https://github.com/TrentBest/StoryBuilder/issues/26) now carry the shared universe and diegetic Pages coordination directives. No canonical destination, scene, beat, route, or map position is assigned by CreatorNetwork.

This checkpoint supersedes the earlier pre-authorization wording that bounded evidence expansion was still awaiting permission. The maintainer's authorization remains limited to evidence-bearing publication lifecycle work and the Hermit local proof. It does not authorize production hosting, public deployment, package release, merging, `master` writes, branch deletion, credentials changes, or production trust claims.

## Current coordination and exact-head evidence — 2026-12-15

CreatorNetwork `development` is [`94af52a`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/94af52a60cd3ad9d140635d95c54d36d53c942de). Exact-head CreatorNetwork CI [#49442850412](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49442850412), Sith Policy [#49442850435](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49442850435), Pages artifact [#49442850739](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49442850739), and CiAi evidence [#49442850426](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49442850426) passed. Pages artifact validation/upload is not a deployment; the manual deploy gate was not run.

StoryBuilder `development` was inspected at [`6082041`](https://github.com/TrentBest/StoryBuilder/commit/608204157b6a6e988097646b38e42ff4ab0c2ee1). Its destination register currently has 38 records and no CreatorNetwork / Creator Exchange entry (blob [`20bf8eb`](https://github.com/TrentBest/StoryBuilder/blob/development/site/destinations.json)); the register's `checkedRevision` is still `bfd3d80eedcf23b56e47e7ac1e465e650d3bd886`. StoryBuilder has not yet assigned the canonical destination, route, place/scene/revision/beat identities, visitor passage, or map placement requested in [issue #21](https://github.com/TrentBest/StoryBuilder/issues/21#issuecomment-7720527844). CreatorNetwork must not mint those identities.

The project repository port is backed by both a deterministic in-memory contract adapter and a local file-backed adapter. The file adapter persists immutable history and commit receipts together and serializes writers sharing a local filesystem; tests cover restart-by-recreation, inter-instance contention, retry identity, owner isolation, missing assets, and corruption rejection. It does not provide distributed/multi-host consistency, target-filesystem power-loss guarantees, backups, project HTTP routes, or production authorization; the browser Studio is not connected to it.


## Exact-head continuation — durable project history and StoryBuilder handoff — 2026-12-15

CreatorNetwork `development` is at [`5bd53a6`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/5bd53a66002a62342cbdc7f1a0bc7e63290eddbe). The source includes the local `FileCreatorProjectRepository` adapter and its filesystem regression suite. Exact-head CreatorNetwork CI [#514](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49468703974), Sith Policy [#511](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49468703963), CiAi evidence [#385](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49468703981), and Pages artifact validation [#384](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49468704339) passed. The Pages deploy job was skipped by its manual gate; no public deployment is claimed.

A fresh read of StoryBuilder `development` `site/destinations.json` returned blob `20bf8ebbe660abd50ae1c5f2a72800d0bae6826b`, 38 records, and no CreatorNetwork / Creator Exchange entry. Its `checkedRevision` remains `bfd3d80eedcf23b56e47e7ac1e465e650d3bd886`, so the register snapshot is not synchronized to the current StoryBuilder head. The latest CreatorNetwork handoff is [StoryBuilder #21 comment 7725132122](https://github.com/TrentBest/StoryBuilder/issues/21#issuecomment-7725132122). StoryBuilder still owns destination identity, route, place/scene/revision/beat identities, map placement, and the visitor passage; CreatorNetwork will consume those assignments and will not mint parallel narrative canon.

The next engineering gate is operational validation of the local project adapter on intended filesystems and independent-process restart/contention tests, followed by a trusted host integration that supplies authenticated owner scope and finalized-asset availability. The browser Studio remains a local prototype and is not connected to the repository. No project API, remote hosting, production authorization, merge, release, or deployment is claimed.


## Interrupted-writer recovery increment — 2026-12-15

The local file adapter now covers two additional recovery boundaries:

- **Abandoned lease:** a child process opens the aggregate's exclusive lock file and signals that it holds the lease. The test forcibly terminates that process, then proves a new commit can acquire the OS-released file handle and append the next revision.
- **Abandoned temporary aggregate:** the test leaves an incomplete temporary aggregate file beside an already committed aggregate. The next writer acquires the exclusive lease, removes the abandoned temporary file, commits revision 2, and verifies that revisions 1 and 2 remain readable.

Implementation: [9c3da19](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/9c3da19aaa3ed0cb37c714f7ec30e91ff9f343b8). Regression tests: [6fb5446](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/6fb5446f774c8a1297fad15b80557c939ec0c555). Exact-head CI [#49492722419](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49492722419) passed 96 contract/authoring/Node tests and 8 Profiles integration tests, with zero warnings/errors; the museum consumer, independent publisher/consumer through the local Node, and benchmark build also passed. Sith Policy [#49492722385](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49492722385) passed. Pages artifact [#49492722897](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49492722897) passed; deployment was skipped by the manual gate. CiAi [#49492722451](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49492722451) completed its observation but report validation failed on GitHub's inverted job timestamps; no CiAi pass is claimed for this checkpoint.

These tests do not terminate a writer during the actual temporary-file write/flush/rename sequence, simulate OS/power failure, or establish target-filesystem durability. The Creator Studio remains a browser-local prototype and is not connected to the repository port.


## Creator shop Pages exhibit — exact-head evidence — 2026-12-15

Exact-head validation for the Pages/source checkpoint [85572115](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/85572115e120f475c6ce81a3bef43c0ba94282f0):
- [CreatorNetwork CI #49496876845](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49496876845): 99 contract/authoring/Node tests and 8 Profiles integration tests passed; museum consumer, independent publisher/consumer through the local Node, and benchmark build passed with zero warnings/errors.
- [Sith Policy #49496876833](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49496876833): passed.
- [Pages artifact #49496877359](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49496877359): site assembly, provenance, and required-asset validation passed; deployment skipped by the manual gate.
- [CiAi evidence #49496876797](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49496876797): exact-commit observation and report identity/schema validation passed.


## SingularitySFX integration refresh — 2026-12-18

The CreatorNetwork integration test and CI source pin have been updated to SingularitySFX `0815610c272538e10a158c0378c426eb17bb0c13f18ad4775a816cff54af32e1`. The test now executes seven named stages through the specialist's immutable `SignalProcessorPipeline` before PCM16 encoding and the existing local Creator Node → digest read-back → immutable project revision path. SingularitySFX .NET 10 CI and Sith Policy passed at the pinned revision. CreatorNetwork exact-head integration CI is pending; do not promote this new pipeline handoff to verified until that run passes. The previous integration checkpoint remains a valid but narrower proof at its own pinned revision.
