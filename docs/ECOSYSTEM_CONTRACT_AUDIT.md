![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# Workshop ecosystem contract audit

**Review date:** 2026-12-06  
**CreatorNetwork source reviewed:** `dd77309e9ce7e56df3c0d32345a3286e8c9d0182`  
**Status:** source-grounded discovery snapshot for [CreatorNetwork #7](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/7). This is not maintainer approval of a new vertical slice.

This audit records what the inspected development contracts actually own, what can be reused, and what they do not prove. A repository link or a domain type is not evidence of a deployed integration.

## 1. Actor and authority model

| Actor / system | Authority it may hold | It does not gain automatically |
|---|---|---|
| Creator / rights claimant | Author work, assert provenance, choose whether and where to publish, request revocation | Verified copyright ownership or authority over third-party contributions |
| Identity provider | Authenticate an external subject under its configured issuer | CreatorNetwork profile ownership, shop ownership, or publication rights |
| Profiles | Model profile identity, private persona links, observer-specific disclosure and opt-in data-use policy | Authentication, endpoint authorization, durable identity-link storage, legal verification |
| Creator-operated origin / host | Enforce its own access, persistence, delivery and operational policy | Authority over independent copies or another host's audience |
| CreatorNetwork | Optional publication metadata, provenance/rights assertions, audience intent, discovery/addressing and takedown coordination | Universal identity/rights oracle, media authoring, host authentication, guaranteed recall |
| Storage/media provider | Store and return bytes under its own access and lifecycle controls | Creator ownership or publication permission merely because a digest matches |
| Discovery provider / feed operator | Index and return sources according to its policy | Permission to republish, copy private content, or change the creator's canonical origin |
| Viewer / importing destination | Consume content within the permission actually granted by its source and host | Redistribution or migration rights inferred from a public URL |
| Moderator / rights holder | Submit evidence, report abuse, exercise authority established by the applicable process | Automatic final legal determination from metadata alone |

### Identity, authentication, disclosure and authorization are separate

Profiles' `ProfileId` is an opaque domain identity, not proof of real-world identity or login. `ExternalIdentityReference` stores an issuer/subject pair but constructing it does not validate the issuer, authenticate the subject, or validate a token. `ProfileIdentityLink` and its in-memory store model private canonical-to-persona/publisher/commercial associations; the store is neither durable nor an authentication/authorization engine.

Profiles' `DisclosureRule` and `Profile.RepresentTo` govern a projection. They do not protect an original Profile object already passed to untrusted code and do not enforce API, database, or transport access. `ProfileDataLicensePolicy` is an explicit local allow-list for potential licensing eligibility; it does not create a transaction, obtain transaction-specific authorization, implement expiry/revocation, or settle payment.

SingularityWarehouse's documented target trust boundary uses configured OIDC/OAuth validation and server-side roster mapping by exact issuer and subject. Its own document explicitly records that current development still lacks authentication middleware and contains permissive/synthetic authorization paths. Therefore that document is a target model, not proof that Warehouse is currently safe to expose. CreatorNetwork must not treat Profiles or Warehouse domain IDs as a substitute for a verified host principal.

## 2. Ecosystem contract map

| Concern | Verified owner / inspected contract | Reuse decision for CreatorNetwork |
|---|---|---|
| Profile identity, persona links, observer disclosure | Profiles: `ProfileIdentityLink`, `ExternalIdentityReference`, `DisclosureRule`, `ProfileDataLicensePolicy` | Reuse as optional host-supplied identity/disclosure semantics. Never embed raw Profile objects, credentials, or assume profile IDs are authenticated principals. |
| Capture and device permissions | FSM_UserIO: semantic interaction contracts, audio capture contracts and ownership matrix | Consume finalized output only. Capture permission is not consent to upload, publish, redistribute or commercially license. |
| Durable warehouse identity and access policy | SingularityWarehouse: OIDC trust-boundary design, roster and silo governance; DataWarehouse integration is explicitly not wired | Do not use Warehouse as a media store or infer current production auth from its design doc. |
| MicroBundle meaning and portable identity | MicroBundleDomain: `PortableMicroBundleReference`, `PortableMicroBundleDependency`, `IPortableMicroBundle` | Reuse the distinction between portable ontology + exact version + optional SHA-256 and runtime-local numeric IDs. A digest is integrity, not publisher trust. |
| Immutable executable artifact storage | MicroBundleRepository: `IMicroBundleRepository`, `MicroBundleArtifactAddress`, `CachingMicroBundleRepository` | Reuse the verified immutable-address pattern conceptually, not its executable artifact store as an assumed general media CDN. |
| Persistent MicroBundle cache | `CachingMicroBundleRepository` wraps an origin with disk cache keyed by exact bundle ID/version/hash; cold misses fetch exact origin bytes and persist; corrupt entries are replaced after verified origin retrieval | Evidence that the Workshop already has a persistent, content-addressed cache for MicroBundles. No evidence yet that it is suitable for large media, range delivery, eviction/retention, audience-specific media access or CDN workloads. Do not download the same exact MicroBundle repeatedly when the cache adapter is selected. |
| Runtime composition | FSM_COS: resolves dependency closure, validates composition, loads prerequisites, returns a `RuntimeAssembly` | Own composition; CreatorNetwork publishes references and must not become another runtime resolver. |
| Workflow execution | FSM_Execution: `WorkflowRunner` and `WorkflowExecutionCoordinator` own ordered workflow validation, execution, cancellation and run snapshots | Host workflows may orchestrate approved operations. Do not duplicate workflow scheduling or mistake a workflow definition for authority to invoke unregistered handlers. |
| REST capability and transport | FSM_REST: REST API/operation descriptors, request construction and replaceable transport boundary | Optional provider adapter transport only. It is not a universal service registry or proof that a remote endpoint is trusted. |
| Presentation | GUI: neutral semantic GUI model with Blazor/WPF/SVG/Markdown adapters | Optional UI manifestation; CreatorNetwork's static Pages is a narrative/evidence surface, not a backend. |
| Experience definition and presentation | Experiences: manifests, semantic requirements, authored scene/room and manifestation ownership | Experience owns the visitor journey and host-specific presentation; CreatorNetwork remains optional publication/discovery. |
| Native host and device capabilities | AnyApp #64 / #66: native launch, user consent, local capability grants, GPU compute capability and fallback | Optional local-power handoff. Browser-origin requests cannot directly invoke privileged native capabilities. No editor, microphone, filesystem, network or GPU permission is implied by opening a CreatorNetwork page. |
| Shop/product/offer vocabulary | Economy: `EconomyShop`, `CommerceItem`, `MarketplaceOffer`, catalog export/import, `IShopConnector` | Economy owns commerce semantics. CreatorNetwork may optionally publish a creator-selected shop reference; it must not own the catalog, checkout, inventory, fulfillment or settlement. |
| Story continuity and Pages narrative | StoryBuilder coordinates shared Workshop atlas and narrative continuity | StoryBuilder owns shared narrative canon; CreatorNetwork owns accurate local product/domain truth. Static Pages must not imply live hosting, federation or payment. |

### Critical inspected implementation detail: persistent cache

The MicroBundleRepository cache is a real reusable Workshop capability, not a proposal:

- `CachingMicroBundleRepository.GetAsync` checks the exact local address first.
- A cache miss or hash-invalid cache file falls back to the origin.
- The origin response must have the exact requested address before it is cached.
- The local file repository verifies immutable bytes and persists them between adapter instances.
- `PutAsync` writes to the origin first and then warms the local cache; a local-only write is not represented as a successful origin publication.

The cache's key is the complete immutable MicroBundle address (bundle ID, exact version, SHA-256). It does not yet prove a media cache. Media has different needs: much larger objects, byte ranges, streaming, format variants, audience authorization, retention, takedown, and potentially separate delivery origins. A shared byte-cache abstraction should not be proposed until those workloads and policy differences are measured.

## 3. Creator journey and trust-boundary flow

```mermaid
flowchart TD
  A["Author locally in creator-selected tool / Experience"] --> B["Finalize immutable work or media"]
  B --> C["Record creator assertion, source, revision and rights basis"]
  C --> D{"Creator explicitly chooses to publish?"}
  D -->|No| L["Remain local / private at creator origin"]
  D -->|Yes| E["Host authenticates principal and authorizes this action"]
  E --> F["Host checks audience, rights evidence and policy"]
  F -->|Denied / unresolved| Q["Hold as draft; request clarification or review"]
  F -->|Approved under host policy| P["Publish a revision at creator-selected origin"]
  P --> X["Optional CreatorNetwork discovery reference"]
  X --> V["Viewer chooses source / follows creator"]
  V --> H["Source host authenticates and authorizes each read"]
  H -->|Allowed| R["Deliver authorized representation / bytes"]
  H -->|Denied| N["Deny; do not leak private content"]
  P --> Z["Revocation / dispute / takedown request"]
  Z --> T["Origin applies policy; notify known mirrors and caches"]
  T --> U["Independent copies may remain; record residual limits"]
  R --> I["Importer validates origin, permission, identity and integrity"]
  I --> M["Optional destination import; retain provenance and source revision"]
```

The flow is intentionally host-enforced. CreatorNetwork can carry declarations and references; it cannot turn those declarations into proof or enforce access at a host it does not control.

## 4. Reuse / non-reuse decisions

### Reuse

1. Profiles' separate canonical/persona identity model and claim-level disclosure vocabulary, only through trusted host adapters.
2. MicroBundleDomain's portable immutable identity distinction: semantic identity + exact revision + digest, separate from repository handles and runtime slots.
3. MicroBundleRepository's existing persistent exact-address cache for MicroBundle artifacts. It already prevents repeated downloads of the same verified immutable MicroBundle revision when used by a consumer.
4. Economy's stable creator shop/product IDs and provider capability declarations, while keeping connector identity-map durability as a host concern.
5. FSM_REST as an optional transport for provider adapters and FSM_Execution for host-owned orchestration where those contracts actually fit.

### Do not reuse or conflate

1. Do not use Profiles as authentication, authorization, durable identity storage, or legal rights verification.
2. Do not use SingularityWarehouse's volatile DataWarehouse substrate or local JSON cache as a media/object store. Its own integration doc says DataWarehouse is an in-memory fixed-record substrate, not durable persistence; its OIDC target is not yet implemented in the current API.
3. Do not use MicroBundle executable artifact storage as a media delivery system without a separately validated media workload and access policy.
4. Do not reuse repository-private artifact handles or FSM_COS runtime slots as portable CreatorNetwork identifiers.
5. Do not make FSM_UserIO capture or AnyApp native permissions implicit consequences of a CreatorNetwork session.
6. Do not move storefront UI, order execution, payments, fulfillment or catalog persistence into CreatorNetwork; those belong to Economy and selected creator/provider hosts.
7. Do not make CreatorNetwork mandatory for a creator's local/private authoring or local shop workflow.

## 5. Standards and security questions

The inspected source confirms some protocol choices but does not complete the CreatorNetwork threat model.

- **External identity:** evaluate and use maintained OIDC/OAuth implementations at the host boundary. Warehouse's documented target is OIDC/OAuth with issuer, audience, signature and lifetime validation, then exact issuer/subject roster mapping. No provider or credential is assumed.
- **Authorization:** define resource/action/audience decisions at the host and origin; a profile disclosure projection is not endpoint authorization.
- **Portable artifacts:** MicroBundle's ontology + exact version + SHA-256 is a strong immutable-address pattern. The digest is integrity evidence only.
- **Media delivery:** existing Creator Node is loopback-only and has no authentication/authorization. It must not be exposed. Public media delivery needs a separately selected object-storage/HTTP delivery model, origin allowlist and importer fetch policy.
- **Untrusted references:** any `SourceUri` / media URI is a location hint only. Define SSRF-safe resolution: allowed schemes, DNS/IP policy, redirect policy, private/link-local address blocking, size/time limits, content-type sniffing, and no credential forwarding across origins.
- **Revocation:** origin takedown can stop future origin reads under that host's policy and request removal from known replicas. It cannot guarantee recall of independently downloaded copies. Preserve audit and residual-copy disclosure.
- **Abuse and legal process:** define report, dispute, counter-notice/appeal, repeat-abuse, evidence retention and qualified legal-review items before promising a universal takedown or rights-compliance system.

## 6. Risk register

| ID | Risk / unresolved question | Status | Blocking consequence |
|---|---|---|---|
| R1 | Who is the trusted principal for creator, publisher, moderator and importer actions? | Open | No remote publication or private audience enforcement |
| R2 | How is a creator's authority over a profile, persona, shop and source origin established? | Open | No assumption that a ProfileId or shop owner GUID proves control |
| R3 | What evidence level is required for creator assertion, third-party license, rights-holder authority and legal permission? | Open | No automated “verified rights” badge or rights pass |
| R4 | Which host applies audience policy to reads, previews, caches and exports? | Open | Visibility metadata cannot protect private content |
| R5 | Which media provider supports large objects, range reads, cache policy, quotas and takedown? | Open | Loopback Node remains local-only |
| R6 | How does importer safely resolve a source URI and obtain permission without SSRF or credential leakage? | Open | No general remote importer |
| R7 | What is the cache invalidation / retention / legal hold model for revocation and disputes? | Open | No claim of universal deletion or recall |
| R8 | What moderation/report/counter-notice process and audit trail applies across independently operated hosts? | Open | No cross-server enforcement claim |
| R9 | Is a shared media cache beneficial, or should media use a distinct provider/cache from MicroBundles? | Needs workload evidence | No shared storage abstraction until tested |
| R10 | What is the minimal provider-neutral publication contract needed by The/Architect and other hosts? | Open | No new contract until consumer paths are inspected and agreed |
| R11 | Which legal questions vary by jurisdiction, work type, license and commercial use? | Legal review | No legal conclusions from metadata or code |

## 7. Current implementation disposition

| Existing capability | Disposition | Evidence / limitation |
|---|---|---|
| Creator Node loopback media ingest/read | **Keep as provisional local fixture** | Bounded streaming, length/SHA-256 verification, immutable IDs and range reads. No auth; loopback only. |
| `ContentReference` / media descriptors | **Keep, review before remote use** | Useful byte/reference vocabulary; does not itself grant permission, prove rights or provide portable authorization. |
| CreatorNodeClient | **Keep as local transport proof** | Transfers already-produced bytes; not composition, capture, encoding or playback. |
| Local sample feed / Creator Exchange page | **Keep as labelled demonstration** | Sample data and local prototype must remain visibly non-production. |
| Local Creator Studio draft/JSON prototype | **Keep as authoring UX experiment** | Does not prove durable multi-creator isolation or hosted publishing. |
| `creator-network.channel/1` | **Provisional contract** | Needs authority, revision, audience, revocation and provenance semantics reviewed before remote publication. |
| Current local file store as public media service | **Do not expose** | No authentication, authorization, quota isolation, replication or production abuse controls. |
| Any implication of cross-server federation / private audience / guaranteed takedown | **Do not claim implemented** | These are open trust and operations problems. |

## 8. Minimum vertical slice proposal (not yet authorized)

A safe first slice should avoid public hosting and real creator publication:

1. A local creator creates one shop/media/Experience artifact with stable creator-selected identity and an explicit local/private state.
2. The host supplies a verified principal and explicit action grant; tests demonstrate denial for anonymous, wrong-owner and wrong-audience cases. If no real host auth exists, keep the proof in a test-owned fake policy and label it as such.
3. The creator records a rights assertion with source, attribution, declared license basis, audience/use scope, revision and evidence references. Assertion and independently verified evidence remain distinct.
4. A separate explicit publish command creates a new immutable publication revision at a creator-operated test origin. Editing produces a new revision; it does not mutate old bytes or references.
5. An independent consumer resolves the exact revision, verifies digest and origin identity, and enforces its own fetch policy. It does not receive credentials or treat the URI as permission.
6. A revocation test stops future origin reads, emits a takedown event for known replicas, and reports that previously downloaded independent copies cannot be guaranteed recalled.
7. Run the consumer without CreatorNetwork to prove local/private authoring remains useful. Run it with CreatorNetwork only as an optional discovery index.

**Acceptance tests:** wrong principal denied; unauthorized audience denied; changed bytes rejected; stale revision does not silently update; unsafe URI rejected; cross-origin redirect/private IP rejected; duplicate publish is idempotent or explicitly conflicting; revoke blocks future origin fetch; known cache receives invalidation; independent offline copy is reported as non-recallable.

This is a proposal for review, not permission to implement new endpoints or public infrastructure. It must be narrowed to one actual consumer workload after the remaining ecosystem and standards review is complete.

## 9. Evidence still missing for Issue #7

This pass materially advances the ecosystem map and cache/storage reuse decision, but Issue #7 is **not done**. Remaining work before the maintainer can approve a vertical slice:

- Inspect The/Architect's actual manifest/host contracts and confirm the smallest common consumer API; the repository identity and current branch were not established in this pass.
- Inspect WebPage/StoryBuilder/AnyApp source paths and current development SHAs for the precise host launch, consent, and static Pages integration seams; the linked AnyApp issues are requirements, not implementation evidence.
- Inspect CreatorNetwork's current publication/provenance/rights contract and tests against the actor matrix; specifically publication revisions, origin binding, audience enforcement, takedown/dispute and importer fetch authorization.
- Evaluate current standards/protocol choices and record explicit accept/reject decisions for federation, media object delivery, content attribution/licensing metadata, and takedown interoperability.
- Add or reconcile the dedicated data-flow/trust-boundary diagram, risk register and disposition into the central domain review; get maintainer challenge/approval before implementation.
- Run exact-source CI/tests for any consumer contracts used by the selected vertical slice. Source inspection alone is not an integration test.

## 9.1 Current CreatorNetwork source trace — publication revisions and host-policy ordering (2026-12-06)

A follow-up trace against CreatorNetwork `development` SHA `fed551d0342e3cf55af9f86cd958cd7ba3b4997a` corrected the earlier broad statement that publication writes lacked monotonic revision enforcement.

- `Program.cs` checks route/body publication ID equality, runs `PublicationValidator`, then invokes `ICreatorNetworkAccessPolicy.CanWritePublicationAsync`. It subsequently requires create-only `If-None-Match: *` or one strong `If-Match` ETag.
- `FilePublicationStore.PutAsync` rejects attempted revisions less than or equal to the current revision, uses a per-publication in-process semaphore, writes a temporary file, and atomically replaces the current manifest. It caches the current model/bytes/ETag. It does **not** retain historical revisions, resolve content references against media descriptors, or support shared-directory multi-process writers.
- `CreatorNodeAuthorizationTests` verifies policy denial for valid publication and asset operations, and `FilePublicationStoreTests` verifies revision ordering, stale concurrent writes within one store instance, and persistence after store recreation.
- The channel route performs route-ID and structural validation before calling the write policy. Thus malformed or mismatched input can receive 400 before the host authorization callback; the documented 403 result applies only after a valid request reaches that policy. This ordering is now explicit in `SECURITY_AND_TRUST.md` and `DOMAIN_REVIEW.md`.
- Provenance, rights, and representation validators exist as separate provider-neutral contract checks. They are not currently part of the channel PUT persistence path and do not establish identity, authority, legal permission, or access decisions.

This makes the current disposition more precise: keep the conditional/revision guard as a useful local fixture; do not call it revision history, publication-to-asset binding, production authorization, or a rights engine. The multi-process limitation and pre-policy validation ordering are open design constraints for any future host adapter.

## 10. Inspected source snapshots

The following are exact development branch commits inspected for this audit:

| Repository | Development SHA | Primary evidence |
|---|---|---|
| [Profiles](https://github.com/TrentBest/TheSingularityWorkshop.Profiles/tree/development) | `27a0f5a2049bd1e14c58d70dc298d6d6d386d9dd` | `docs/DOMAIN_DEFINITION.md`, `docs/PRIVACY.md`, `docs/Types/DisclosureRule.md`, `docs/Types/ProfileIdentityLink.md`, `docs/Types/ExternalIdentityReference.md`, `docs/Types/ProfileDataLicensePolicy.md` |
| [FSM_UserIO](https://github.com/TrentBest/FSM_UserIO/tree/development) | `6e8289857a5bd563fb299ac8a014e40fa3f3365a` | `docs/OWNERSHIP_MATRIX.md`, `docs/AUDIO_CAPTURE_CONTRACT.md`, `docs/THEORY/04-CAPABILITY-IS-NOT-AUTHORITY.md` |
| [SingularityWarehouse](https://github.com/TrentBest/SingularityWarehouse/tree/development) | `e4d787cc128d15ad8658a5e5bee990475dce7d43` | `docs/IDENTITY_TRUST_BOUNDARY.md`, `docs/DATAWAREHOUSE_INTEGRATION.md` |
| [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/tree/development) | `15c86ce6956af52f9f6070a2096fb19cf46f020f` | `docs/IDENTITY_MODEL.md`, `docs/PORTABLE_DEPENDENCY_CONTRACT.md` |
| [MicroBundleRepository](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/tree/development) | `0eea2ad5ea69f73778767cc06a164c7e335b50c0` | `docs/PERSISTENT_LOCAL_CACHE.md`, `CachingMicroBundleRepository.cs`, `IMicroBundleRepository.cs` |
| [FSM_Execution](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/tree/development) | `cacc0de8b46fcccab287770d3895f3f58d5f5aeb` | `docs/WORKFLOW_SEMANTICS.md` |
| [FSM_REST](https://github.com/TrentBest/TheSingularityWorkshop.FSM_REST/tree/development) | `59822807787f8cc58ac93c32ab2b829177200da9` | `docs/DOMAIN.md` |
| [FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/tree/development) | `ffa0fb46a4b8f10257a05abccc2db085e4f3ba1b` | `README.md` |
| [GUI](https://github.com/TrentBest/TheSingularityWorkshop.GUI/tree/development) | `179ab647d1131a49140b50105bec2f615fabcaa6` | `README.md`, neutral model/adapters boundary |
| [AnyApp](https://github.com/TrentBest/AnyApp/tree/development) | `b532d83736c4ddce4efed25105d56b9bd581bd8e` | `docs/EXPERIENCE_HOST_ADAPTER_CONTRACT.md`, `docs/GPU_COMPUTE_HOST_CAPABILITY.md`; requirements tracked in [#64](https://github.com/TrentBest/AnyApp/issues/64) and [#66](https://github.com/TrentBest/AnyApp/issues/66) |
| [Experiences](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/tree/development) | `d72d204ce61f3cab8e298a648800b01891e35ecd` | `docs/EXPERIENCE_COMPOSITION_MODEL.md`, `docs/MANIFESTATION_ARCHITECTURE.md`; sound work in [#72](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/72) |
| [Economy](https://github.com/TrentBest/TheSingularityWorkshop.Economy/tree/development) | `96b6bca07943a092b56beebf0edb881a28b8a479` | `docs/CREATOR_SHOP_CATALOG_CONTRACT.md`, `docs/SHOP_CONNECTORS.md`, `CreatorShopCatalog.cs`, `ShopConnectorContracts.cs`; creator shop work in [#36](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/36) |

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>
