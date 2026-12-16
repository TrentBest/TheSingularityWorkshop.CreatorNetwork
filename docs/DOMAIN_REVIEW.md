![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# CreatorNetwork Domain Review — boundaries before expansion

This is an implementation-grounded review checkpoint for [Issue #7](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/7). It is a working domain decision record, not a claim that CreatorNetwork is production-ready or that unresolved legal and trust questions have been solved.

**Product-domain correction (supersedes the earlier narrow distribution-plane framing):** CreatorNetwork is the creator-owned, format-independent Content Creator system. It owns the end-to-end creator product: workspace and project lifecycle, source inventory, non-destructive editing/revision workflow, preview and finalization, publication and distribution choices, portability, and creator economics. It must support all content modalities without requiring a video-first/feed-first format or a third-party editor, host, discovery service, payment processor, or vendor-specific cloud. Workshop specialists provide first-party capabilities behind explicit contracts while retaining their implementation authority: StoryBuilder owns canonical narrative authoring; Experiences owns Experience definitions/composition; UserIO and host adapters own source acquisition and permissions; SingularitySFX owns audio authoring/processing; Renderer owns rendering; Visualize owns visualization; MicroBundleDomain and MicroBundleRepository own MicroBundle meaning and immutable artifact retrieval; FSM_COS owns runtime composition; and FSM_Execution owns general workflow execution. CreatorNetwork integrates these capabilities into one creator workflow rather than duplicating them. Its publication, provenance, rights, and media-delivery contracts remain essential parts of that product, but they are not the whole domain.

**Current implementation boundary (supersedes earlier checkpoints below where they conflict):** the repository now proves a modality-neutral project-revision contract and validator, a host-neutral `ICreatorProjectRepository` port, and `FileCreatorProjectRepository`, a local filesystem adapter that persists owner-scoped immutable revision history and idempotency receipts together. Its tests cover adapter recreation, competing repository instances, independent-process contention/recovery on the GitHub-hosted Linux filesystem, owner isolation, attempt-ID misuse, missing assets, and corrupt-history rejection. This is still not a distributed/multi-host store, a backup service, a production authorization boundary, or a target-Windows/network-filesystem/power-loss guarantee. The browser Creator Studio remains a browser-local prototype and is not connected to the project repository. The Creator Node remains unauthenticated and loopback-only; no project HTTP route, remote hosting, production identity/authorization, independent-provider federation, or general export/import is established. The museum publisher/consumer remains a one-provider proof. Integrity verification does not make executable content safe to load or execute.

**Verified bounded proof (2026-11-29):** [CI run #46232577203](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/46232577203) passed 44 contract tests, 8 Profiles integration tests, the contract-only museum sample, a separate-process publisher/consumer exchange through the local Creator Node, and the benchmark build. The consumer retrieved `museum-gallery-demo`, verified the 485-byte approved SVG alternative, and did not request the restricted original. [Pages deployment](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/46232577425) and [CiAi exact-commit evidence](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/46232577198) succeeded on the same source SHA. This closes only the bounded one-provider transport proof. Provenance/rights/offer declarations remain local sample fixtures rather than provider-published sidecars; the allow-list is illustrative; second-provider import/export, production identity/authorization, and private-audience enforcement remain open. Issue #7 stays open until those gaps and the full domain disposition are addressed.

## 1. Domain glossary

| Term | Meaning and authority |
|---|---|
| **Profile / persona** | Identity meaning, claims, relationships, and observer-specific disclosure owned by [Profiles](https://github.com/TrentBest/TheSingularityWorkshop.Profiles). A display name or profile URI is not authentication. |
| **Creator identity reference** | A portable reference intentionally exposed in a publication. It does not itself prove identity control, authorization, ownership, or permission to publish. |
| **Experience** | An authored, versioned composition of reusable capabilities and content that a host can validate and present or execute. The Experiences domain owns the authoring-to-runtime-composition workflow. |
| **MicroBundle** | A reusable unit defined by [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain). Reference reusable meaning by stable identity/version; do not copy it into every Experience without reason. |
| **Runtime manifest** | A request for capabilities and versions to compose. [FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS) consumes it to resolve and assemble runtime capabilities; it is not an editor project or publication manifest. |
| **Publication** | CreatorNetwork's versioned, portable declaration of an authored artifact, Experience, or resource made available under a stated policy, with stable references and revision semantics. The current channel DTO is a provisional implementation, not yet a complete general artifact publication contract. |
| **Media asset** | Durable or finalized bytes with content type, length when known, integrity evidence, and provider delivery references. |
| **Live session** | A time-bound session with its own authorization, endpoint, reconnect, and termination lifecycle. It is not interchangeable with a durable asset or publication revision. |
| **Source URI** | An untrusted location hint. It is not an identity, integrity proof, authorization grant, or guarantee that fetching is safe. |
| **Creator Node** | A provider implementation for storing/serving CreatorNetwork records and, where explicitly supported, media. The current local prototype is unauthenticated and development-only. |
| **Rights/provenance declaration** | A statement or evidence reference about attribution and permitted uses. Metadata alone does not prove legal ownership or permission. |
| **Host** | The application/service that supplies trusted identity and authorization decisions, chooses presentation, and owns application lifecycle. |

## 2. Actor and authority matrix

| Actor / system | May decide or provide | Must not be assumed to prove |
|---|---|---|
| Creator / publisher | Intended content, metadata, attribution assertions, selected audience, publication request | Legal rights solely by asserting them; authenticated identity merely by naming a profile |
| Authenticated principal | The identity established by the host's authentication mechanism | Permission to publish every asset or disclose every persona |
| Profiles + trusted host adapter | Identity semantics, persona resolution, audience-specific approved projection | Endpoint authorization unless the host explicitly enforces it |
| CreatorNetwork contracts | Publication schema, revisions, content references, validation rules | Authentication, legal permission, media availability, or moderation decisions |
| Experiences authoring workflow | Editability/validation, authored composition, deterministic finalized version, exclusion of development-only tooling | Canonical publication identity or permission to redistribute referenced assets |
| FSM_API | State-machine and lifecycle primitives | Application policy, authoring semantics, or distribution rights |
| FSM_COS | Dependency resolution and runtime capability composition | Editor validation, application scheduling/UI, creator registry, media delivery |
| MicroBundleDomain / Repository | MicroBundle semantics and artifact retrieval contracts | General recorded-media delivery policy or creator rights |
| UserIO / capture adapters | Explicitly selected capture source, permission result, captured output | Publication authorization or creator ownership |
| Media provider / cache | Bounded ingest, byte integrity, storage, range delivery, replication/cache policy | Creator identity or redistribution rights |
| Discovery provider | Indexing, search, feed/recommendation policy | Exclusive authority over which publications exist |
| Client / Experience consumer | User-facing rendering, accessibility, playback and user choice | Canonical ownership or permission to bypass origin access control |
| Moderator / rightsholder / provider operator | Provider-scoped reports, enforcement, takedown and appeals under declared policy | Universal authority across independent providers |
| Importing destination | Validate export, verify bytes, decide whether it is authorized to import/store/serve | Permission to copy merely because an origin is reachable |

## 3. Intended flow and trust boundaries

```text
Creator / author
   │ explicit source selection or authored input
   ▼
UserIO / import adapter ── permission/source result
   │ finalized source material; never silently capture
   ▼
Experiences authoring + validation
   │ deterministic, versioned runtime composition
   │ development-only editor/tooling excluded
   ▼
Host trust gate
   ├─ authenticate principal
   ├─ authorize publication and intended audience
   ├─ resolve approved Profiles persona/projection
   └─ evaluate rights/provenance and provider policy
   ▼
CreatorNetwork publication contract
   │ versioned metadata + stable content references
   ├──────────────► Discovery provider (index/reference only)
   ▼
Media provider / Creator Node
   │ streaming ingest, finalize, integrity check, access control
   ▼
Independent consumer / Experience
   │ resolve publication; independently authorize media read
   ▼
Export package + media inventory
   │ importer checks source trust, import permission, bytes, conflicts
   ▼
Second provider / host
   │ preserve portable publication identity and history
   ▼
Revocation / takedown / dispute
   ├─ deny future authorized reads at serving boundaries
   ├─ propagate policy notices to known replicas/caches where possible
   └─ report remaining copies and appeal state honestly
```

**Trust rules:** a hash proves byte equality, not authorship or legal permission. A visibility field is not access control. A source URI must not be fetched blindly; the importer needs an explicit origin-fetch policy and SSRF protections. Revocation cannot guarantee erasure of copies already lawfully or unlawfully downloaded; providers must report the scope of their control.

## 4. Ecosystem ownership and reuse decisions

| System | Decision | Evidence / boundary |
|---|---|---|
| Profiles | **Reuse through a narrow adapter** | Profiles owns identity/profile semantics, relationships, claims, and observer-specific disclosure. The host/provider still owns authentication and authorization enforcement. Publish only an approved projection, not a full profile. |
| UserIO | **Do not duplicate capture** | Inspected `SemanticIntent` is an application-owned intent boundary, not a universal camera/microphone/device-capture implementation. Consume finalized output from a verified host-owned adapter. |
| SingularityWarehouse | **Investigate a narrow reusable storage/cache contract; no direct coupling yet** | `LocalCacheService` persists data under LocalApplicationData and exposes blob operations, but writes are byte-array based. Caller-provided path components need confinement review; identity fallback and concurrency semantics are not a CreatorNetwork trust boundary. It does not currently establish streaming media, content-addressed immutable artifacts, retention, migration, or publication revocation. MicroBundle cache reuse should avoid repeat downloads when identity/version/digest match, without conflating executable artifacts with mutable media/resources. |
| MicroBundleDomain | **Reuse its canonical meaning** | Defines MicroBundle capability identity, version, dependencies/providers/configuration, loading, and arbitration. Keep the What boundary separate from publication/distribution and from FSM_COS composition. |
| MicroBundleRepository | **Reuse its existing artifact contracts and providers; do not duplicate storage in CreatorNetwork** | Development source now includes `IExperienceRepository` / `ExperienceArtifact` / `ExperienceArtifactAddress` for immutable serialized Experience artifacts, plus `IExperienceCatalog` / `ExperiencePublication` for the mutable publication pointer. The Azure adapter implements `AzureExperienceRepository` and `AzureExperienceCatalog`; the repository README documents a separate Experience artifact and publication REST surface. `ExperienceArtifact` verifies SHA-256, and the Azure repository uses create-only blob writes. Important limits: Azure Experience reads materialize bytes in memory (10 MiB default limit); the catalog is last-write-wins without compare-and-swap; the local adapter currently implements MicroBundle storage but no local Experience repository/catalog was found. The MicroBundle cache is keyed by complete bundle ID/version/digest and verifies origin identity, but is not automatically an Experience cache. Keep Experience artifacts, MicroBundle artifacts, and typed resources distinct. CreatorNetwork must reference these owning contracts and coordinate any missing provider work through MicroBundleRepository; it must not create a competing artifact DTO/store. |
| FSM_API | **Reuse as a lifecycle primitive** | State-machine/context mechanics only; no CreatorNetwork policy belongs in FSM_API. Follow [FSM_API LLM guidance](https://github.com/TrentBest/FSM_API/blob/master/FSM_APILLM.md). |
| FSM_COS | **Use for runtime composition** | Resolves, validates, loads, and arbitrates MicroBundle compositions into a RuntimeAssembly. It does not download artifacts, verify repository hashes, edit content, schedule the application, or render an Experience. Never add editor metadata to `RuntimeManifest`. |
| Experiences | **Own Experience authoring and build/finalization** | Catalogs/manifests and packaging tools exist, but the inspected generic packer does not prove host editability, editor-capability validation, or exclusion of development-only editor roots. The missing authoring-to-finalized-runtime-composition seam belongs here; it is not a CreatorNetwork media feature or an FSM_COS responsibility. |
| StoryBuilder | **Reuse only where its actual domain fits** | The existing workspace/package compiler is not a generic substitute for Experiences' authoring/build contract. Do not repurpose a book-specific compiler to solve arbitrary Experience validation. |
| FSM_Execution | **Reuse for general workflow orchestration** | If Hub-managed, FSM_Execution owns sequencing, cancellation, run status, and structured outcomes. CreatorNetwork should expose narrow domain operations and remain usable headlessly. |
| GUI / The / Architect / AnyApp / WebApp | **Hosts and optional manifestations** | Presentation, interaction, host policy, and runtime lifecycle stay replaceable. A host must declare supported editors/handlers/capabilities; portability does not imply universal compatibility. |
| FSM_REST | **Evaluate only against a concrete transport need** | Inspect request/response and streaming contracts before introducing dependencies. |
| CiAi | **Use as CI authority when integrated** | Do not bypass required CI orchestration or infer domain correctness from a green build. |

The evidence above is source inspection recorded in [Issue #7](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/7); it is not a production-readiness endorsement. Reuse architectural patterns only after the target contract, lifecycle, threat model, and tests are explicit.

## 5. Risk register

| Risk | Status | Required control / next decision |
|---|---|---|
| Unauthenticated local Node exposed beyond loopback | **Blocking for production** | Keep loopback-only; add authentication, authorization, quotas, TLS/reverse-proxy guidance, abuse controls, and threat tests before multi-user/public exposure. |
| Hash confused with ownership/rights | **Blocking domain misunderstanding** | Separate integrity from identity, provenance evidence, license declaration, and legal permission. Obtain qualified legal review where needed. |
| Unauthorized publication update or private read | **Blocking for production** | Enforce authorization at every serving boundary; visibility metadata alone is insufficient. |
| SSRF or hostile source reference during import | **Blocking for remote import** | Treat URI as untrusted; define allowed schemes/origins, redirect handling, private-network denial, size/time limits, and safe parsing. |
| Malicious uploads/parsers, quota exhaustion, path traversal | **High** | Bound streaming and parsing, safe storage names, quotas, cancellation, atomic finalization, and adversarial tests. |
| Stale cache, cache poisoning, or repeated downloads | **High** | Key caches by stable identity/version and verified content digest; define invalidation/revocation and trust provenance. Inspect SingularityWarehouse before choosing reuse. |
| Revocation cannot erase prior copies | **Intrinsic limitation** | Define future serving denial, replica/cache notification, audit and dispute states; never promise universal deletion. |
| Development editor shipped as runtime content | **Domain gap** | Experiences finalization must explicitly classify editor/tooling-only bundles and reject or exclude them from runtime composition. |
| Metadata migrates but media does not | **Known incomplete vertical slice** | Export a media inventory; independently verify bytes, missing assets, stable publication identity, and destination authorization. |
| Live session confused with recorded media | **Domain boundary** | Separate live-session lifecycle and endpoint authorization from durable asset finalization and publication revision. |
| Cross-repository contracts guessed from names | **Process risk** | Inspect actual source and current development branch before referencing types or adding dependencies. |
| ProtocolAi adopted without demonstrated need | **Avoidable complexity** | Evaluate only for semantic identity/reference validation; adopt only with a concrete contract and tests. |

## 6. Current implementation disposition

| Existing area | Disposition | Reason / constraint |
|---|---|---|
| `CreatorNetwork.Contracts` publication/content-reference DTOs and validator | **Keep provisionally; extend only against an approved domain slice** | The provider-neutral channel contract now carries open resource-kind tokens and exact versioned Experience/MicroBundle references with digest validation/factories. It still does not define a general Experience publication lifecycle, remote resolution, origin trust, rights decision, or host authorization. |
| Loopback file-backed Creator Node | **Keep as a local development prototype** | Useful HTTP/persistence proving surface. It is unauthenticated and not a production network or private-audience boundary. Keep loopback-only. |
| Streaming media ingest, SHA-256, finalized descriptor, range delivery | **Keep as one resource-provider fixture** | Useful bounded streaming and integrity primitives, but they do not define CreatorNetwork's root domain. Source review found normal exception cleanup in code, while tests do not assert all temporary-file cleanup paths; crash orphan sweeping is not established. |
| Publication-to-resource linkage and revisions | **Keep the proven local slice; keep provider and trust limits explicit** | `FilePublicationStore` now preserves immutable revision snapshots before advancing the current pointer, supports authorized historical reads with ETags, and binds provider-local media references to finalized descriptors by stable asset ID, media type, length, and SHA-256 before persistence. Typed Experience/MicroBundle references carry exact identity/version/digest but are not fetched here. Writes remain process-local; there is no distributed compare-and-swap, remote origin authorization, retention/legal-hold, or deletion workflow. |
| Profiles adapter | **Keep provisionally** | The adapter is a narrow integration experiment; identity projection/disclosure does not itself authenticate the caller or authorize publication. Require CI and fail-closed projection tests. |
| Experience authoring/build workflow | **Missing domain seam; upstream in Experiences** | Current packaging does not establish editability support, unsupported-content rejection, deterministic finalization, or editor-only root exclusion. Do not try to fix this by adding editor fields to FSM_COS RuntimeManifest. |
| Current README and theory/architecture docs | **Keep and reconcile** | The local runnable provider proof remains channel/media-centered, while the portable contract also expresses typed immutable Experience/MicroBundle references. No independent Experience-artifact consumer or second-provider migration is yet proven. End-user claims must match exact code and tests. |
| Benchmark scaffolding | **Defer expansion** | Select a domain-approved Experience distribution/composition workload first. Then measure end-to-end resolution, integrity, caching, allocations, and latency. |
| New endpoints, federation, custom identity/rights protocols, monetization | **Defer** | Require a concrete behavior, fit analysis, domain decision, and interoperability tests before implementation. |
| Full creator studio inside CreatorNetwork contracts | **Do not implement** | UI/editor belongs in a host or Experience; capture and media tooling remain replaceable capabilities. |
| Editor fields in FSM_COS.RuntimeManifest | **Do not implement** | Runtime composition manifest and authoring project are distinct domain objects. |

## 7. Proposed minimum vertical slice

The first proof should exercise the intended general distribution/composition domain. Keep it local and deliberately small:

1. Publish one versioned **Experience artifact** that references a small runtime composition: at least two MicroBundle capabilities with one declared dependency, plus one non-executable typed resource (for example an image or mesh fixture).
2. Keep the Experience artifact, MicroBundle artifacts, and typed resource distinct; do not assume an Experience is itself a MicroBundle or that every resource is executable.
3. Resolve artifacts through a provider-neutral repository/catalog boundary. Verify stable identity, explicit version, and SHA-256 before content is accepted; persistent caching may reuse a verified artifact only when its identity/version/digest match.
4. Use FSM_COS to compose the requested MicroBundle capabilities after retrieval/integrity verification. Demonstrate a minimal independent host manifestation, but do not execute arbitrary third-party code solely because its hash matches.
5. Validate the Experience's authoring/build path in Experiences: reject unsupported content with actionable diagnostics, deterministically finalize/version the runtime composition, and exclude editor-only/development tooling unless independently required at runtime.
6. Apply a test host's explicit authorization seam to publication and artifact fetch. Keep creator identity projection, rights/provenance claims, and authorization as distinct concepts.
7. Demonstrate a recorded-media asset as an optional resource fixture if useful; it must not define the root abstraction.
8. Export/import the Experience plus its artifact/resource inventory to a second local provider, preserve portable identity/version information, report missing references, and verify all transferred digests.
9. Demonstrate fail-closed behavior for missing dependencies, digest mismatch, unauthorized fetch, and unsupported authoring input. Record revocation/takedown limitations for provider-controlled origins/caches separately; do not promise recall of independent copies.

## 8. Acceptance tests (initial ten)

These are proposed observable gates, not claims that the current implementation passes them.

1. **Artifact identity and integrity:** a versioned artifact with a mismatched digest is rejected before it enters a trusted cache or composition catalog.
2. **Dependency resolution:** a valid Experience resolves all declared MicroBundle dependencies; a missing or incompatible dependency produces a stable diagnostic and no partial accepted composition.
3. **Typed resource distinction:** a non-executable resource can be referenced and integrity-checked without being misclassified as a MicroBundle or executed as code.
4. **Authoring editability:** unsupported or uneditable Experience content is rejected with an actionable diagnostic; no invalid finalized artifact is emitted.
5. **Editor/runtime separation:** editor-only/development-only MicroBundles are absent from the finalized runtime composition unless explicitly and independently declared as runtime-required.
6. **Deterministic finalization:** identical canonical inputs and pinned dependency versions yield the same composition identity/digest, or nondeterministic fields are explicitly excluded/versioned.
7. **Authorization and disclosure:** unauthorized publication/fetch is denied by the host/provider seam; absent or audience-incompatible Profiles projections fail closed without leaking private identity fields.
8. **Independent consumer/host:** a separate client resolves the published Experience, verifies referenced artifacts/resources, composes via FSM_COS, and produces a minimal manifestation without private CreatorNetwork implementation knowledge.
9. **Cache and migration correctness:** cache hits require matching stable identity/version/digest; export/import preserves publication identity, reports missing artifacts, verifies bytes, and rejects unauthorized imports.
10. **Revocation and unsafe inputs:** provider-controlled reads stop when access is revoked; hostile identifiers/path traversal and unapproved remote fetch targets fail closed; known cache/replica limitations are reported honestly.

## 9. Open decisions before production

- Which existing identity/authentication, authorization, federation, object-storage, attribution/rights, media-delivery, and takedown standards fit the requirements?
- What minimum provenance/license fields are required for publication versus copying/migration, and which claims require evidence or human review?
- What are the host's source-fetch rules and origin trust model for import?
- What narrow provider-neutral cache/storage contract is needed to reuse verified MicroBundle artifacts without directly coupling CreatorNetwork to SingularityWarehouse internals? Which mutability, streaming, authorization, retention, and revocation rules differ for media/resources?
- What precise finalized Experience artifact/manifest contract should Experiences own, and what is the smallest missing seam for editability validation, deterministic finalization, and editor exclusion?
- What provider-specific rules govern moderation, appeals, replica notification, and retention?
- Which questions require qualified legal review? Metadata must not be presented as a universal legal-compliance solution.


## 10. Standards fit assessment (initial; no protocol adopted)

This is a scope-fit assessment of existing standards, not a declaration that CreatorNetwork implements them. The goal is to reuse mature protocols where their domain matches and avoid treating any single standard as a complete identity, rights, storage, and federation solution.

| Concern | Candidate / source | Fit | Boundary / decision |
|---|---|---|---|
| Host authentication and delegated authorization | [OAuth 2.0 Security Best Current Practice, RFC 9700](https://www.rfc-editor.org/rfc/rfc9700.html); OpenID Connect should be evaluated for authentication claims if a host needs it | **Strong candidate at the host boundary** | OAuth is an authorization framework, not proof of copyright or ownership. Choose flows and token validation based on the actual host/client deployment; apply current BCP. Do not embed an identity provider or custom login protocol in the portable publication DTO. |
| Rights and usage-policy expression | [W3C ODRL Information Model 2.2](https://www.w3.org/TR/odrl-model/) | **Candidate for interoperable declarations** | ODRL can express permissions, prohibitions, duties, and constraints. A policy document is still an expression of policy, not evidence that the assigner owns rights, that the policy is legally valid, or that a provider enforces it. Define a minimal profile only after the publication/copying use cases and legal review are clear. |
| Media provenance and tamper-evident history | [C2PA Content Credentials specification](https://spec.c2pa.org/specifications/2.5/specs/C2PA_Specification.html) | **Optional media-specific integration** | C2PA can bind signed provenance assertions to media and expose signer-based trust signals. It is opt-in and media-oriented; its own scope does not judge whether assertions are good/true or establish legal redistribution rights. Preserve/validate credentials when present; do not require C2PA for every MicroBundle, Experience, or generic resource. |
| Social/federated publication and activity delivery | [W3C ActivityPub](https://www.w3.org/TR/activitypub/) | **Possible future adapter, not the core artifact contract** | ActivityPub defines client/server and server/server social activity protocols. It may suit announcements, actor-facing activities, or federation adapters, but does not replace versioned artifact identity, repository integrity, editor/runtime validation, resource transfer, or provider authorization. Federation and deletion behavior require an explicit threat/policy model. |
| Media transfer, partial reads, caching validators | [HTTP Semantics, RFC 9110](https://www.rfc-editor.org/rfc/rfc9110.html) | **Reuse standard HTTP behavior where useful** | Range requests, conditional requests, and representation semantics can support large media and resumable reads. HTTP does not define CreatorNetwork's identity, rights, authorization, cache trust, or publication revision semantics; enforce policy before serving each request. |
| Immutable executable-artifact identity and delivery | Existing [MicroBundleRepository contract](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository) | **Reuse the inspected Workshop pattern; no direct dependency decision yet** | Explicit version + digest and replaceable providers fit MicroBundle artifact retrieval. Keep artifact-domain identity separate from mutable media/resource lifecycles and review local adapter immutability/root confinement before reuse. |
| Object storage, cache, and migration | Provider APIs and existing SingularityWarehouse cache | **Unselected** | No storage-provider API should become the portable domain contract by default. First define streaming, object identity, retention, authorization, integrity, eviction, replica notification, and export/import behavior; then compare concrete adapters. |
| Rights enforcement, moderation, takedown and appeal | No single protocol selected | **Unresolved policy and governance** | Wire formats can carry claims and notices but cannot create universal legal authority or guarantee remote deletion. Define provider-scoped process, audit trail, response states, and legal-review questions before implementing automated enforcement. |

### Interim standards conclusion

Use existing standards at replaceable boundaries rather than inventing a universal CreatorNetwork protocol: OAuth/OIDC for host authentication/authorization integration where appropriate; HTTP semantics for transport; ODRL as a possible policy-expression format; C2PA as optional media provenance; ActivityPub only if a concrete social-federation use case is approved. None removes the need for provider-enforced authorization, rights/provenance distinction, stable artifact identities, hostile-input controls, or honest revocation limits.

This assessment is preliminary. It does not constitute a full interoperability review, security audit, or legal opinion. Before selecting any standard, test it against the actual deployment actors and acceptance cases, including independent implementations and failure behavior.

---

## Resources & Support

- [CreatorNetwork source](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork)
- [Issue #7 — domain and trust review](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/7)
- [FSM_COS documentation](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS)
- [FSM_API LLM coordination contract](https://github.com/TrentBest/FSM_API/blob/master/FSM_APILLM.md)

## 11. Source-level implementation audit (2026-10-29; prototype boundaries confirmed)

This audit records behavior visible in the current `development` source. It is not a penetration test or a production security certification.

### Confirmed strengths worth retaining

- `FileMediaStore` streams upload bodies through a fixed 64 KiB buffer, enforces a configurable maximum (512 MiB by default), calculates SHA-256 while writing, and checks declared length and an optional expected digest before finalizing.
- Asset and publication file names are derived from SHA-256 of their logical identifiers, rather than concatenating untrusted identifiers into filesystem paths.
- Managed upload failures clean up the temporary upload/descriptor files. If a process interruption leaves only one member of the asset/descriptor pair, a later upload attempt for that same asset ID removes the incomplete member before retrying.
- `FilePublicationStore` writes a temporary manifest and replaces the destination file, and the current tests exercise the intended local persistence contract.
- These are useful local-provider techniques, not proof of cross-process transactions, durable crash recovery, or production authorization.

### Blocking gaps observed directly in source

1. **Visibility is declarative, not enforced.** `ChannelPublication.Visibility` is validated as `public`, `unlisted`, or `private`, but the current node's publication GET and asset GET handlers have no authentication/authorization check. The asset handler does not consult publication visibility at all. Because the service is bound to loopback, this is a local prototype limitation; do not expose it to a network or describe private assets as protected.
2. **No publisher authority or revision concurrency control.** `PUT /v1/channels/{publicationId}` validates shape and route/body ID equality, then overwrites the current document. The handler does not authenticate the publisher, authorize an update, compare a prior revision/ETag, or require monotonically increasing revisions. The DTO's positive revision number is creator-assigned metadata, not an enforced history.
3. **Crash residue is only partly handled.** A retry for the same asset ID repairs an orphaned content/descriptor pair, but random `.upload` / `.tmp` files left by abrupt termination are not scavenged by startup recovery. The two-file asset finalization is not one filesystem transaction; reads may see an incomplete pair during a crash window, and recovery is opportunistic on a later PUT for that ID. Existing tests cover managed failures, not process termination or power-loss durability.
4. **Concurrency guarantees are process-local.** Per-ID `SemaphoreSlim` gates serialize operations within one instance/process, not multiple node processes sharing the same directory. The code does not claim a multi-process coordination contract.
5. **Cached reads assume one writer.** Publication and descriptor caches can retain values after files are changed or repaired externally. There is no cross-process invalidation or reconciliation protocol; do not treat the current caches as a shared-storage coherence mechanism.
6. **Resource and abuse controls are incomplete.** The store has a per-asset byte ceiling, but the current node has no principal-scoped quota, rate limit, authentication, moderation gate, or production abuse controls. A byte limit alone does not bound request count, metadata growth, storage consumption across many IDs, or total concurrent work.
7. **Integrity is not continuous verification.** SHA-256 is calculated at ingest and exposed in metadata/ETag, but ordinary reads do not re-hash the stored content. This is acceptable as a prototype storage assumption, not evidence that bytes cannot be altered after ingest.

### Disposition update

- **Keep as prototype techniques:** streamed bounded ingest, ingest-time digest validation, identifier hashing for filenames, manifest temp-file replacement, and focused managed-failure cleanup tests.
- **Keep prominently marked provisional:** channel publication DTOs, file-backed local node, descriptor/manifest caches, and two-file media finalization.
- **Do not reuse as production trust controls:** visibility labels, creator ID fields, revision numbers, hashes/ETags, or loopback-only assumptions without an explicit authenticated host/provider authorization boundary and tests.
- **Required before any network exposure:** authenticated publisher identity, per-operation authorization (including reads), visibility/audience enforcement at serving boundaries, revision conflict policy, quotas/rate limits, startup recovery/temporary-file scavenging, multi-process/storage ownership decision, and failure tests for interrupted finalization.
- **Still outside this code audit:** whether a publisher has legal rights to distribute content, whether an origin permits migration, whether a takedown is legally required, and whether remote copies can be recalled. These require separate policy, provider process, and qualified legal review.

### Next acceptance tests suggested by this audit

- A `private` publication cannot be read by an unauthorized principal, and an asset linked only from that publication cannot be fetched without an authorized decision.
- Two updates based on the same prior revision cannot silently overwrite one another; stale writes receive a stable conflict outcome.
- Startup/reopen after simulated interruption identifies and safely handles incomplete asset pairs and orphan temp files without deleting a completed asset.
- A second store instance/process cannot violate asset uniqueness or return a stale cache entry when sharing a directory is supported; otherwise, the provider explicitly rejects/document this deployment mode.
- Post-ingest byte mutation is detected according to a documented integrity-on-read or trusted-storage policy.


## 12. Profiles package integration contract

[TheSingularityWorkshop.Profiles](https://github.com/TrentBest/TheSingularityWorkshop.Profiles) is the authoritative Workshop domain for creator/entity profiles, claims, relationships, personas, and observer-specific disclosure. CreatorNetwork must consume that package through a narrow adapter rather than define a competing creator-profile model.

### Ownership and dependency direction

- **Profiles owns:** Profile, ProfileId, claim definitions/values, disclosure rules, groups and relationships, ProfileIdentityLink / ProfileIdentityLinkStore, ProfileRepresentation, ProfilePublicDataReporter, and the provider-qualified ExternalIdentityReference / ProfileExternalIdentityBinding domain contracts.
- **CreatorNetwork owns:** publication identity and revisions, content/resource references, publication audience intent, provenance/rights declarations, distribution/discovery contracts, and provider-facing publication operations.
- **The trusted host/provider owns:** authentication, validation of external credentials, mapping lifecycle and storage, authorization, persistence of Profiles objects, trusted observer/group context, projection selection, audit recording, and enforcement at every metadata/byte serving boundary.
- **No reverse dependency:** Profiles remains independently usable and must not depend on CreatorNetwork. CreatorNetwork may reference the Profiles package through a small integration assembly or host adapter; the portable CreatorNetwork wire contracts must not require consumers to install Profiles merely to parse a publication.

### Required creator publication flow

~~~text
Authentication provider
   │ validates credential; produces authenticated principal
   ▼
Trusted host identity adapter
   │ resolves provider-qualified issuer + subject
   │ looks up ProfileExternalIdentityBinding
   │ creates/updates mapping only under trusted policy
   ▼
Profiles
   │ resolves the intended publisher/persona Profile
   │ evaluates disclosure for the actual trusted observer
   │ RepresentTo(observerId, trustedObserverGroups)
   ▼
CreatorNetwork projection adapter
   │ allowlists publication-safe fields
   │ keeps canonical/private links and raw Profile out
   ▼
CreatorNetwork publication
   │ stores publisher reference + approved snapshot/reference
   │ enforces publication and resource audience independently
   ▼
Consumer receives only the permitted creator projection
~~~

### Non-negotiable integration rules

1. **Never equate profile identity with authentication.** ProfileId, ExternalIdentityReference, and ProfileExternalIdentityBinding are domain references. The host must validate the external credential and establish the principal before resolving a binding. A binding does not prove current ownership, authenticate a request, or authorize publication.
2. **Publish a persona, not the canonical identity by accident.** Resolve the creator-selected publisher/persona Profile. Private ProfileIdentityLink relationships must remain inside trusted identity infrastructure and must never be serialized into CreatorNetwork publications, discovery results, exports, or consumer-facing errors.
3. **Project for the real observer.** Use Profile.RepresentTo with an observer ID and group memberships supplied by trusted host state—not caller-provided group IDs. A public feed may use an explicitly defined public observer/projection policy; a private share must be projected for its authenticated recipient or audience. Do not use a synthetic observer as a shortcut that bypasses policy.
4. **Treat projection as data minimization, not endpoint authorization.** Every publication, discovery, metadata, asset, range, conditional, cache, and export operation still requires host/provider authorization. DisclosureScope does not authorize an operation or grant a right to download the underlying content.
5. **Allowlist publication fields.** Convert ProfileRepresentation into a versioned CreatorNetwork-owned publisher projection containing only fields intentionally supported by the publication contract. Never serialize a complete Profile, arbitrary raw claim values, private links, external identity bindings, access records, or licensing internals. Avoid arbitrary object serialization; define accepted claim keys/types and size limits.
6. **Respect implementation limits.** Profiles documents that claim values are not deep-cloned and that the default assumption resolver receives the original Profile. Do not pass mutable or untrusted claim objects across trust boundaries. Do not treat Satisfied as independent verification unless a trusted verifier established it.
7. **Keep disclosure, verification, rights, and authorization separate.** A public display name is not proof of legal creator ownership. A verified claim is not permission to redistribute content. A data-license allow-list is not an asset license or a publication authorization.
8. **Audit deliberately.** The host should record relevant identity resolution, disclosure/projection, publication authorization, and access events through its own protected audit implementation. Profiles defines IProfileAccessRecorder but does not automatically persist access events; do not claim audit coverage unless the host invokes and tests it.

### Integration shape and package policy

- Prefer a small CreatorNetwork.Profiles adapter (or a host-owned adapter if that keeps CreatorNetwork's dependency graph cleaner) over adding Profiles types to the core portable DTOs.
- Keep the core CreatorNetwork contracts provider-neutral and usable by a consumer that does not use Profiles. At the integration boundary, map Profiles identifiers and approved representations into CreatorNetwork-owned stable publisher-reference/projection types.
- The adapter must target a framework compatible with the selected Profiles package and CreatorNetwork host. Profiles currently documents .NET 8 and source package version 0.1.0-alpha.1; verify the actual package feed/version before choosing a PackageReference. Do not publish or silently pin a prerelease based solely on README metadata.
- Persistence of Profiles, external bindings, identity links, and access records belongs to the host/provider. Never store provider credentials or bearer tokens in a Profile claim or CreatorNetwork manifest.
- Keep an explicit mapping between the authenticated principal, the selected publisher persona, and the CreatorNetwork publication owner. Do not assume one account maps to one persona or that one persona owns every publication.

### Required adapter acceptance tests

1. An unauthenticated request cannot resolve or create an external identity binding.
2. A valid authenticated principal resolves only its authorized provider-qualified binding; issuer and subject are both matched exactly.
3. An unbound, revoked, ambiguous, or unavailable mapping fails closed and cannot fall back to a caller-supplied ProfileId.
4. A creator can publish through a selected publisher persona without exposing its private canonical identity link.
5. A public observer receives only explicitly public claims; an excluded observer receives no display name or claims; private claims never enter publication metadata, discovery, exports, logs, or cache keys.
6. Explicit and group disclosure uses host-supplied trusted observer/group context; caller-supplied group IDs cannot widen disclosure.
7. Changing a Profile's public projection has a defined publication snapshot/update policy; historical publication revisions do not silently mutate because a live Profile changed.
8. Mutable claim values are copied into validated immutable/serialized primitives before persistence or cross-process transfer.
9. Disclosure success does not bypass independent authorization for publication writes, asset reads, range/conditional requests, exports, or cache hits.
10. Identity-link, external-binding, and access-record data are absent from public wire contracts and consumer responses.
11. Profile access events are recorded only at the intended host policy boundary, with retention and access controls tested; no claim is made that Profiles automatically audits reads.
12. A consumer that does not reference Profiles can still parse and consume the portable CreatorNetwork publication contract.

**Disposition:** Profiles is an approved domain reuse target, subject to the above adapter and enforcement tests. It is not the CreatorNetwork authentication provider, authorization engine, persistence layer, or security boundary. Do not add a second profile/persona model to CreatorNetwork, and do not make Profiles a mandatory dependency of every portable consumer.

---

## 13. Current implementation and cross-platform product review (2026-11-21)

This addendum supersedes only the affected implementation-status statements in the historical 2026-10-29 audit above. The earlier section remains as a dated record of what was observed at that time.

### 13.1 Verified implementation changes since the original audit

Current source on `development` now includes:

- **Host authorization seam:** `ICreatorNetworkAccessPolicy` is invoked for publication reads/writes and asset reads/writes. The test host includes a deny-all policy test covering all four operations. Unauthorized reads return 404; unauthorized writes return 403. The default `LoopbackDevelopmentAccessPolicy` only permits loopback requests and does not authenticate a person or establish private-audience authorization.
- **Publication concurrency controls:** the local store rejects non-increasing revisions. The HTTP PUT requires either create-only `If-None-Match: *` or a strong `If-Match` ETag. Missing preconditions return 428, stale ETags return 412, malformed/conflicting preconditions return 400, and stale/equal revisions return 409. Tests cover the conditional-write path and local-store revision ordering/concurrency.
- **Remaining scope of those controls:** the policy is an injectable host seam, not a production identity provider or audience implementation. Revision history is not an append-only event log. Store synchronization and cache coherence remain process-local; the file provider is not a distributed multi-writer store. The local Node remains loopback-only.
- **CI evidence:** the initial .NET 10 run exposed two TestHost 8.0.11/.NET 10 integration-test failures; aligning `Microsoft.AspNetCore.Mvc.Testing` to 10.0.15 resolved them. Current `development` head `292bb587c0dc00a420b288173fb299b4641d7e57` passed the complete repository CI workflow in [run 44882737293](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/44882737293): contract/authoring/node tests, Profiles integration tests, and benchmark build. Manual BenchmarkDotNet execution was skipped as configured. Do not treat this CI result as proof of domain correctness or production security.

Accordingly, replace the original audit's first two blocking findings with the narrower current statements above. The crash-recovery, multi-process coordination/cache, quotas/rate limits, post-ingest integrity, and production host authentication/audience gaps remain open until separately verified and tested.

### 13.2 Cross-platform creation is a product invariant

The maintainer's 2026-11-21 requirement expands the product goal beyond cross-platform *distribution*. CreatorNetwork must make it possible for creators to combine tools, devices, media, services, MicroBundles, Experiences, data, simulations, and interactive environments to originate new forms of expression—not merely export conventional video, audio, or social posts to several destinations.

This is a CreatorNetwork ecosystem invariant, not a mandate to implement every authoring tool inside this repository:

1. **Cross-platform compatibility:** a publication and its referenced artifacts must be independently resolvable by compatible clients and providers without depending on one vendor's client, runtime, hosting account, or aggregator.
2. **Cross-platform composition:** authored work may combine multiple media and executable/non-executable capabilities. The authored Experience and its deterministic finalization belong to Experiences; MicroBundle meaning belongs to MicroBundleDomain; artifact retrieval belongs to MicroBundleRepository/provider contracts; runtime composition belongs to FSM_COS; host workflow/lifecycle belongs to FSM_Execution. CreatorNetwork publishes portable references, versioned metadata, provenance/rights declarations, and distribution policy without duplicating those domains.
3. **Creator independence:** creators must be able to export and migrate their publications and referenced assets, choose or change hosting providers, and maintain portable creator references. Discovery and aggregation are replaceable services, not the canonical registry or gatekeeper for content or audience relationships.
4. **Capability honesty:** portability does not mean every client can execute every Experience. A consumer must declare supported formats/capabilities and fail with actionable incompatibility information rather than silently flattening, dropping, or misrepresenting unsupported content.
5. **Audience and rights continuity:** migration or federation must not turn a reachable URI into permission to copy, disclose, or execute. Origin authorization, destination import authorization, rights/provenance review, and audience policy remain explicit at each trust boundary.

A future aggregator is one optional consumer/discovery client. It must not become the required authoring surface, exclusive host, canonical identity authority, or owner of creator-audience relationships. Discovery ranking must remain separable from paid promotion; any monetization policy must be transparent, opt-in, auditable, and provider-scoped.

### 13.3 Current gap assessment against the expanded goal

| Capability | Current evidence | Status |
|---|---|---|
| Provider-neutral channel/publication metadata | `ChannelPublication`, `ContentReference`, and `PublicationValidator` exist | **Partial / provisional** — channel and media-shaped fields are not yet a general typed artifact/Experience publication model |
| Host policy enforcement seam | `ICreatorNetworkAccessPolicy` covers four local Node operations | **Partial** — trusted host must supply real authentication, audience policy, and enforcement |
| Revision conflict protection | local monotonic revision check plus HTTP conditional ETags and tests | **Implemented for local prototype** — not distributed history or cross-process compare-and-swap |
| Immutable MicroBundle storage and persistent cache | MicroBundleRepository has a filesystem provider and `CachingMicroBundleRepository`; its current CI passed on commit `ca70fbfddba50d4ab81409b9aa347cd549b7c47e` ([run](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/44876755535)) | **Available upstream for local development** — reuse its address/provider/cache contracts; verify current head and package/host compatibility before integration |
| Experience semantic manifest and dependency resolution | Experiences provides a strict versioned `ExperienceManifest`, deterministic repository-local canonical JSON, and a pure resolver that selects semantic providers and computes dependency-first immutable MicroBundle artifact closure | **Contract/resolver implemented; authoring-to-finalization and host integration remain unproven** — resolver performs no I/O, code loading, or host selection; it does not itself capture/finalize an authored Experience |
| Finalized Experience artifact publication/retrieval | MicroBundleRepository exposes Experience artifact/catalog contracts and REST routes, but its Local host mode registers only the MicroBundle provider; Experience routes return 503 without an Experience provider | **Partially available** — Azure adapter exists; local Experience provider and end-to-end consumer proof remain open under [issue #22](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/22) |
| Non-executable typed resource references | Current CreatorNetwork `ContentReference` is media-shaped; Experiences `ExperienceManifest` roots are MicroBundle artifact identities | **Model gap** — decide whether non-executable resources are attached to CreatorNetwork publications, Experiences manifests, or both, without misclassifying them as executable MicroBundles |
| Multi-medium/interactive authoring | Experiences and MicroBundle domains own authoring/composition concerns; no end-to-end CreatorNetwork proof is present | **Not demonstrated** |
| Independent consumer and capability negotiation | no independent host/consumer proof in this repository | **Not demonstrated** |
| Export/import with complete resource inventory | not present as a tested end-to-end workflow | **Not demonstrated** |
| Discovery and fair ranking | discovery is a future replaceable provider boundary, not a verified implementation | **Not implemented** |
| Rights, license evidence, dispute/takedown | declarations and risks are documented; no complete legal/policy workflow is implemented | **Unresolved / production blocker** |

### 13.4 Revised proof target

The first domain-approved proof should be a small, independently consumable Experience publication—not another channel endpoint:

- start from a valid Experiences `ExperienceManifest` and its pure dependency-closure resolver; separately prove the authored-to-finalized package path before claiming a creator-authoring workflow;
- reference at least two distinct MicroBundle capabilities with pinned versions and verified digests, and model one non-executable typed resource through an explicitly selected resource-reference contract (the current ExperienceManifest does not yet define this resource family);
- publish a provider-neutral CreatorNetwork record that references those existing artifact/resource contracts rather than copying their byte models;
- resolve it from a separate host that declares its supported capabilities, verifies all retrieved bytes, and uses FSM_COS only for the runtime composition it is authorized to assemble;
- enforce publication and resource access through a trusted host policy fixture, with negative tests for unauthorized metadata and byte reads;
- export/import the publication and full artifact/resource inventory between two providers, preserving stable publication identity while independently checking destination authorization and every digest;
- show an explicit incompatibility result when the consumer lacks a required capability; never silently discard required content;
- document revocation, already-downloaded copies, rights disputes, and discovery-provider independence without claiming universal deletion or universal interoperability.

This is a target, not a claim that the upstream Experiences finalization seam or the complete two-provider local path is currently available. MicroBundleRepository's local MicroBundle provider and persistent read-through cache are present. Its current development head `5a87a22b9c49dccc5d79da1b4af31cf6b432e7e1` passed Build and Test in [run 44882384779](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/44882384779); this is test evidence for that repository's current provider suite, not an end-to-end CreatorNetwork integration proof. The unresolved local Experience artifact/catalog provider and end-to-end consumer proof remain tracked under MicroBundleRepository issue #22. Issue #25 remains open administratively even though the filesystem provider, cache, and focused tests are present; do not describe that provider as wholly missing.

### 13.5a Experiences contract and authoring boundary clarified

Source inspection of Experiences `development` confirms that `ExperienceManifest` is a real, strict, versioned contract. It validates stable identity, pinned artifact identities (including SHA-256), semantic capability requirements, and deterministic repository-local JSON. `ExperienceManifestResolver` performs pure provider selection and dependency-closure resolution, rejects missing/ambiguous requirements and cycles, and returns dependency-first artifacts. It intentionally performs no I/O, executable loading, or host selection. These are valuable contracts to reuse; the earlier wording that implied no Experience manifest/resolution contract exists would be inaccurate.

That contract is not the complete authoring/finalization pipeline. The separate StoryBuilder → Experiences → AnyApp handoff explicitly marks the complete captured-package → manifest → artifact verification → FSM_COS → host presentation path as unverified. StoryBuilder is one optional authoring domain for story-rich Experiences, not a mandatory creator tool or a dependency of CreatorNetwork.

The checked-in `WorkshopShowcase/manifest.json` is a different source-definition shape from the generic `ExperienceManifest` JSON contract and currently has `experienceId: null` / `identityStatus: pending-numeric-reservation`. Experiences issue #19 remains open for numeric identity reservation and canonical immutable publication packaging. Do not treat this source manifest as a publishable immutable artifact or invent its numeric identity.

The current generic `ExperienceManifest` artifact roots identify MicroBundle artifacts; they do not define a separate non-executable resource family. CreatorNetwork's current `ContentReference` is media-shaped. The vertical slice must settle a narrow typed-resource reference boundary without making images, meshes, documents, datasets, or other non-executable content masquerade as executable MicroBundles.

### 13.5 Decisions still required before production

The following remain open: concrete identity/authentication and audience policy for trusted hosts; rights declaration/evidence and legal review; origin-fetch and SSRF policy for migration; storage/cache semantics across executable artifacts and mutable resources; editor/runtime finalization guarantees in Experiences; local Experience artifact/catalog provider availability (the local MicroBundle provider/cache now exist upstream); federation and takedown responsibilities; and the discovery/ranking policy that prevents paid placement from becoming the default gatekeeper.

No new protocol dependency, provider SDK, monetization implementation, public endpoint, or aggregator-specific contract is justified by this review alone.



### 13.6 Domain decision: channel identity, publication revision, and resource attachment

The existing `ChannelPublication` is a useful first-generation channel-manifest DTO, but its name and fields currently combine two different lifecycle concepts: it has a stable `PublicationId` and revision while its title/description/visibility are documented as channel metadata. Do not extend this shape indefinitely by adding unrelated fields.

Adopt the following conceptual model for the next compatible contract revision:

- **Channel** is the creator-owned, stable collection. It has its own portable `ChannelId`, creator/persona reference, channel-level descriptive metadata, and channel policy. It can exist before it contains any published work.
- **Publication** is one creator-authorized release within a channel. It has a stable `PublicationId` within the creator's portable namespace, a monotonically increasing revision, publication-time metadata/policy snapshot, and an immutable reference to its primary authored work. Editing the channel description must not silently rewrite a publication revision; updating a published work creates a new publication revision.
- **Experience artifact** is one possible primary work. CreatorNetwork references the finalized Experience artifact using the existing Experiences/MicroBundleRepository address contract once the end-to-end artifact provider path is available. CreatorNetwork must not copy MicroBundle artifact bytes, redefine MicroBundle identity, or treat an Experience as a MicroBundle merely because its manifest resolves to MicroBundles.
- **Typed resource reference** identifies non-executable supporting content (for example image, mesh, document, dataset, or recorded media) independently from executable MicroBundle artifacts. A publication may carry an ordered set of such references and their declared roles (for example thumbnail, attachment, scene resource, or transcript). A resource reference is not a byte store, delivery API, permission grant, or claim that the destination can interpret it.
- **Live session** remains a separate time-bound resource/lifecycle and is not a publication revision or durable asset.

**Attachment boundary:** until Experiences defines a portable non-executable resource family in its own manifest contract, CreatorNetwork's publication envelope is the narrowest current place to reference publication-level supporting resources. Do not inject resource fields into `FSM_COS.RuntimeManifest`, model them as MicroBundles, or invent a second storage/repository contract. If Experiences later owns required in-Experience resource dependencies, CreatorNetwork should reference that finalized Experience contract and avoid duplicating the same dependency list; publication-level resources should remain only for resources intentionally attached by the publisher outside the Experience's own composition.

**Compatibility/disposition:** retain `ChannelPublication` and the existing `creator-network.channel/1` schema identity as the provisional v1 wire contract. Its serialized shape now includes additive optional RightsDeclarations, ProvenanceRecords, and RepresentationOffers collections; older payloads that omit them remain valid and default to empty collections. Do not reinterpret existing fields. A future structural redesign may separate Channel from Publication and refine typed primary/resource references only with an explicit reader/migration policy; never rewrite existing IDs or revision history during migration. Do not introduce a v2 identifier before an actual v1 release.

**Required acceptance proof before implementing the new contract:**

1. A channel can be created and remain empty; multiple publications can belong to the same channel.
2. A publication revision is immutable as a snapshot; a later revision does not mutate prior exports or cached representations.
3. The primary Experience artifact address is preserved across two independent providers without copying MicroBundleRepository storage semantics into CreatorNetwork.
4. Typed non-executable resources remain distinguishable from executable artifacts and media delivery remains provider-owned.
5. A consumer that lacks a required format/capability receives an explicit incompatibility result; optional resources may be omitted only under an explicit publication/consumer policy.
6. Channel metadata edits, publication revision changes, creator identity projection, resource authorization, and origin/destination import authorization are tested as separate concerns.

The first optional evidence-carrying increment is now implemented in the existing v1 DTO and covered by contract/persistence tests. The broader structural redesign remains future work; this is not a production-readiness or independent-provider interoperability claim.


### 13.7 Domain decision: permissions, consent, sharing, and device access

The maintainer's 2026-11-21 direction is that CreatorNetwork must treat permissions and sharing as a first-class part of the creator ecosystem. This does **not** mean that CreatorNetwork should absorb every security, identity, privacy, or device API. The correct design is a set of explicit authority boundaries with reusable contracts where the Workshop has a genuine shared need.

#### What the source review establishes

- **Profiles already exists and should be reused for identity and disclosure.** Its development source models profile claims, observer-specific representations, groups, relationships, exclusions, private identity links, access-record contracts, and opt-in data licensing. Its own architecture explicitly says groups influence disclosure but do not grant interaction permissions; the host must enforce authorization. A ProfileRepresentation is a permitted projection, not endpoint or storage security.
- **FSM_UserIO already exists and should be reused for semantic capability/interaction.** Its development source models source-neutral capabilities, observations, expressions, intent, and feedback. Its theory explicitly distinguishes capability from authority: having a microphone, camera, sensor, or software tool does not authorize its use. The package does not acquire device data, prompt for OS permission, manage capture sessions, or execute actions.
- **CreatorNetwork already has a host authorization seam.** `ICreatorNetworkAccessPolicy` gates publication read/write and asset read/write operations. The loopback implementation is development-only. This is an enforcement hook, not a reusable policy vocabulary, grant store, consent ledger, or production identity provider.
- **SingularityWarehouse contains security concepts and application-specific policy code, but the reviewed implementation is not yet a proven provider-neutral security package.** Reuse its ideas only where a concrete contract and tests demonstrate fit; do not make CreatorNetwork depend on a warehouse application or copy its implementation wholesale.
- **No dedicated Workshop-wide authorization/permissions package was found in the currently indexed Workshop repository set.** Therefore do not pretend Profiles or UserIO already solves authorization, and do not create a speculative package merely to give the concern a home.

#### Separate the decisions that are often called "permission"

| Concern | Authority | Meaning |
|---|---|---|
| Identity and authentication | Trusted host / identity provider, optionally using Profiles identity links | Establish who is acting; a profile ID or display name is not proof |
| Profile disclosure | Profiles | Which profile claims/representation an observer may receive |
| Publication and resource sharing | CreatorNetwork domain policy, enforced by trusted host/provider | Who may discover, read, stream, download, import, embed, remix, redistribute, modify, or administer a creator-owned item |
| Processing consent | The party collecting/processing data, under host and applicable legal policy | Whether a person agreed to a stated purpose, scope, recipient, duration, and handling |
| Device/source permission | OS/platform permission system through a host-owned source adapter | Whether this application/session may acquire a specific source such as microphone, camera, screen, location, or another sensor |
| Semantic capability and interaction | FSM_UserIO | What a form can sense/express/do and what observation or intent was produced; not whether the host should permit it |
| Execution authorization | Trusted host/security enforcement boundary | Whether this particular operation is permitted now, for this subject, resource, context, and policy version |

#### CreatorNetwork's responsibility

CreatorNetwork should own the **creator-facing sharing semantics** attached to channels, publications, live sessions, and typed resources. A future portable policy contract must be able to express, without prescribing a specific identity provider:

- audience scope (public, unlisted-by-reference, named/group audience, owner-only, or provider-defined audience);
- distinct actions (discover, read metadata, stream, download, import, embed, remix, redistribute, edit, moderate, administer);
- policy scope and inheritance (channel defaults, publication snapshot, resource-specific restriction);
- explicit grant/deny, expiry, revocation, and policy version;
- whether onward sharing is allowed and whether attribution or other declared terms must accompany reuse;
- required capability or compatibility constraints, without confusing technical capability with permission.

Discoverability is not readability; readability is not download permission; download permission is not redistribution permission; and access to an Experience does not automatically grant access to every referenced resource. Channel defaults must not silently widen a publication/resource's explicit restriction. The host/provider evaluates and enforces the policy at every serving boundary, including metadata, byte/range delivery, caches, exports, and imports.

The portable contract should describe the creator's declared sharing policy and stable policy/grant references. It must not claim that a remote provider has enforced a policy merely because the declaration was serialized. A destination independently authorizes import and future serving; a reachable URI is never a grant.

#### Consent and device access are a different lifecycle

Microphone, camera, screen capture, location, Bluetooth, files, and other sensors are **source-acquisition permissions**, not publication visibility flags. The flow should be:

1. A host/Experience declares the specific source and purpose it needs.
2. The user is told what will be captured, why, for which experience/recipient, and whether it is local, transmitted, or recorded.
3. The platform/OS permission is requested by the host's source adapter at the point of use; a prior CreatorNetwork publication grant cannot bypass the OS prompt.
4. Acquisition begins only after both platform permission and host policy allow it. Active capture is visibly indicated where the platform supports it, and the user can stop it.
5. The adapter reports source status and finalized output through the appropriate UserIO/capture boundary. UserIO transports semantic interaction; it does not itself acquire the stream.
6. Upload, publication, audience sharing, retention, and onward redistribution each receive their own authorization/consent decision. Permission to use a microphone is not permission to publish its recording.
7. Revocation stops future acquisition or future authorized access where the enforcing system controls it. It cannot promise to erase copies already downloaded by others.

Consent records, where required, should be purpose-bound and versioned: consenting subject, requesting actor/application, specific source/data, purpose, recipients, scope, terms version, time, expiry, and revocation state. Do not treat a generic "allow all" toggle or a one-time OS permission as perpetual consent to every later use.

#### Candidate reusable security package — discovery before creation

A separate provider-neutral security/authorization package may be warranted if at least two independent Workshop domains need the same subject/resource/action/context decision model and testable policy composition. Before creating it, inventory actual consumers and define the minimal shared contract. If justified, it should own generic authorization primitives and evaluation interfaces—not Profiles disclosure, CreatorNetwork sharing vocabulary, device-specific OS prompts, authentication credentials, persistence, HTTP middleware, or UI.

The candidate should be evaluated against least privilege, explicit deny/unknown behavior, policy versioning, expiry/revocation, delegated authority, audit evidence, and deterministic fail-closed outcomes. Avoid a universal "permission manager" singleton or a giant cross-platform device API. FSM_API may supply lifecycle mechanics only where needed; it must not acquire security policy responsibilities.

**Disposition:** reuse Profiles for identity/disclosure, FSM_UserIO for semantic capability/interaction, and the existing CreatorNetwork host enforcement seam. Treat CreatorNetwork sharing policy as a first-class domain requirement. Treat device permission/capture as a host-owned adapter lifecycle. Do not add a new package dependency or change the v1 wire contract until a cross-domain authorization contract and independent consumer tests justify it.

**Acceptance proof before implementation:** tests must distinguish authentication from authorization; public discovery from metadata/byte access; stream from download and redistribution; creator grants from OS device grants; device permission from consent to transmit/publish; policy inheritance and explicit restriction; expired/revoked grants; denied/unknown decisions; cache/range/export/import enforcement; and revocation limits for already-exported copies. A test host must demonstrate microphone/camera/screen denial and revocation without any real device access being required in the portable contract tests.


### 13.8 Domain decision: external rights-holder portal, disputes, and package takedown

The maintainer's 2026-11-21 direction establishes a strong ecosystem rule: creators may publish only material they are authorized to contribute, while external rights-holders must have a clear, usable path to identify allegedly unauthorized material and request enforcement. The Workshop is not expected to proactively discover every infringement. It is expected to respond responsibly when a sufficiently substantiated rights claim is received.

This is a first-class **Rights & Disputes** workflow within CreatorNetwork's trust plane. It is related to sharing policy but is not the same thing as an ordinary permission grant.

#### Rights-holder portal

Provide an external-facing portal that does not require the claimant to be a CreatorNetwork member or to create a creator profile merely to submit a claim. The portal should support:

- claimant identity and contact details, and the capacity in which they act (owner, authorized representative, agent);
- identification of the copyrighted/protected work and the basis for ownership or authority to act;
- precise identification of each challenged item: channel, publication ID/revision, immutable package/artifact identity, resource IDs, and accessible locations;
- explanation of the allegedly infringing material and how it relates to the claimant's work;
- requested disposition (remove, restrict, disable specified use, negotiate a license/royalty, or other resolution);
- good-faith and accuracy attestations, required legal declarations where applicable, and secure evidence attachments;
- a private case reference, status history, evidence trail, and a way to supplement or withdraw the claim.

Do not make public disclosure of claimant contact information or sensitive evidence the default. Preserve the submitted evidence and decision history with access controls and retention rules. The portal must guard against abusive, fraudulent, duplicate, and deliberately overbroad claims.

#### Notice, creator response, and decision lifecycle

A claim is not automatically proof. Establish a documented review threshold that validates claimant authority, identifies the exact material, checks the asserted rights and scope, and distinguishes a genuine rights dispute from a disagreement, criticism, trademark issue, privacy complaint, or unrelated policy report.

The workflow should support explicit states such as:

1. **Submitted** — claim received; receipt and case ID returned.
2. **Validation** — identity/authority, work, challenged material, completeness, and scope are checked.
3. **Notice issued** — a sufficiently substantiated claim is sent to the responsible creator, including the challenged artifact/revision, claim summary, evidence or safe evidence summary, response deadline, and available response paths.
4. **Restricted / quarantined** — where the claim meets the defined interim-action threshold, prevent new discovery, publication, delivery, download, and cache fills for the challenged material while preserving case evidence. Scope the restriction to the implicated items rather than indiscriminately disabling unrelated creator work.
5. **Creator response** — the creator may remove or replace the material, provide authorization/license evidence, explain an exception or mistake, contact the claimant to negotiate permission/royalties, or contest the claim with supporting evidence.
6. **Decision** — an authorized reviewer records findings, reasons, scope, and the applicable policy/legal basis. A claim is not resolved merely because a deadline passed.
7. **Removal / restoration / licensed resolution** — execute and record the selected outcome, including any appeal or review path.
8. **Closed / retained** — preserve the minimum necessary audit record and evidence according to a defined retention schedule.

The creator notice may state a firm deadline: unless the creator submits a response by the stated date, the identified package/publication and controlled copies will be removed or made unavailable. The system must actually enforce that consequence at the deadline; it must not imply that silence proves infringement. The final decision and notice language must be reviewed for applicable law and jurisdiction before production.

#### Takedown scope includes controlled caches and derivatives

A removal decision must resolve the complete Workshop-controlled distribution graph, not just hide a channel listing. It should identify and act on:

- the exact publication revision and immutable primary artifact/package;
- attached typed resources and separately hosted media implicated by the claim;
- provider-origin bytes and all Workshop-controlled replicas, mirrors, CDN objects, cache entries, thumbnails, previews, range caches, and generated derivatives;
- indexes, discovery records, download endpoints, and future import/replication paths;
- known derived or adapted packages where the evidence and decision cover those derivatives.

Use immutable artifact/resource identities and provenance links so the system can find all controlled copies. Cache invalidation must be verifiable, retryable, and auditable; a successful database status update is not proof that bytes have stopped being served. A destination provider must enforce its own import and serving policy. Do not promise deletion of copies already downloaded, exported, independently mirrored, or held by third parties outside Workshop control; record known limitations and send downstream notices where supported.

Preserve the challenged material only where necessary for evidence, dispute handling, legal hold, or audit, under restricted access. Evidence retention must not become a backdoor for continued public or creator access.

#### Creator response is also a business opportunity

The portal should not assume every dispute must end in permanent removal. It should support a rights-holder choosing to offer a license, request attribution, set permitted uses, negotiate royalties, or authorize a specific adaptation/use. If both parties reach a valid agreement, capture the grant as a scoped, versioned rights authorization tied to the exact work, creator, package/resource, permitted actions, territory/audience where relevant, term, compensation/royalty terms, attribution, and onward-use rights. A negotiated license is not inferred from silence or from a creator's willingness to pay; it requires explicit authorization by someone entitled to grant it.

This creates a path for legitimate fan creativity, virtual galleries, music, visual art, character performance, adaptation, and conversion into reusable Experience/MicroBundle content—without treating the existence of an upload or a transformative workflow as permission. A rights-holder may choose broad access or a commercial partnership; CreatorNetwork should make that choice express, granular, and enforceable.

#### Required fairness and safety controls

- Distinguish copyright from trademark, publicity/personality, privacy, contract, and other rights; route them to the appropriate policy rather than applying one generic copyright form.
- Support counter-notices, appeals, claimant withdrawal, creator evidence, duplicate claims, conflicting claimants, and restoration review.
- Protect against malicious takedown campaigns and impersonation; verify claimant authority proportionately and keep a tamper-evident case/audit history.
- Apply consistent deadlines and explain extensions, interim restrictions, decisions, and appeal outcomes to both parties.
- Keep reviewer authority separate from automated triage. Automation may classify, correlate artifact copies, and enforce a recorded decision; it must not fabricate proof of ownership or silently make contested legal findings.
- Establish repeat-abuse and repeat-infringer handling only through a published, reviewable policy with appropriate safeguards and appeal.
- Minimize personal data, restrict evidence access, and define retention/deletion rules.
- Design for applicable notice-and-counter-notice regimes, designated-agent obligations where applicable, and jurisdiction-specific requirements. This domain model is not legal advice and does not itself establish statutory compliance; production forms, deadlines, safe-harbor posture, and reviewer procedures require qualified legal review.

#### Ownership and integration boundaries

CreatorNetwork owns the portable rights-claim, notice, response, decision, license-reference, and takedown-case lifecycle for CreatorNetwork publications and resources. The trusted host/provider owns authentication of portal participants, evidence storage, reviewer authorization, and enforcement at each storage/delivery/cache boundary. MicroBundleRepository remains the artifact storage/retrieval authority; Experiences remains the Experience manifest/composition authority. CreatorNetwork must reference artifact provenance and coordinate removal, not copy repository bytes or invent a second artifact store.

Do not create a new general-purpose legal platform or security package as a prerequisite. First prove the rights workflow against the existing CreatorNetwork publication/resource model and host enforcement seam. If later multiple domains require the same case-management primitives, extract only demonstrated shared contracts.

**Acceptance proof before implementation:**

1. An external rights-holder can submit a claim without becoming a creator/member; incomplete or unverifiable claims are not treated as proven.
2. A claimant must identify the work, authority, and exact challenged artifacts/resources; broad claims can be narrowed and reviewed.
3. The creator receives a traceable notice with a specific response deadline and can submit a license, removal confirmation, explanation, or counter-evidence.
4. No-response deadlines trigger the explicitly stated and authorized disposition, with a recorded decision; silence alone is not represented as proof.
5. A valid removal decision blocks new discovery, fetch, download, import, and cache fill, and invalidates every known Workshop-controlled copy/derivative in the artifact graph.
6. Cache/replica invalidation is independently verified, retryable, and auditable; retained evidence is inaccessible to ordinary users.
7. A creator can contest, appeal, and obtain a reasoned decision; abusive or fraudulent claims are detectable and reviewable.
8. A rights-holder can explicitly grant a scoped license/royalty arrangement, and the resulting rights do not exceed the grant.
9. Already-exported third-party copies are explicitly outside guaranteed deletion; downstream notification is best-effort and recorded.
10. The process distinguishes a rights claim from device consent, profile disclosure, ordinary sharing policy, and generic moderation.

This is a domain decision and design gate, not a claim that a portal, legal process, cache purge, or production takedown capability already exists. No endpoint, schema, public portal, legal deadline, or enforcement automation should be implemented until the case lifecycle, authority model, evidence requirements, and independent acceptance tests are reviewed.



## 13.9 Multi-creator hosting and subscriber release delivery (2026-11-29)

The product model is broader than one creator operating one server for their own work. A single CreatorNetwork server should be able to host multiple independent creators. The server operator supplies infrastructure; each creator retains a distinct identity, publication space, administration boundary, and audience relationship. The operator may itself be a creator, collective, community, or independent hosting provider.

This is a domain requirement only. It does not authorize multi-tenant endpoint expansion or establish that the current loopback Node is safe for shared or public hosting.

### Roles and authority

| Role | Owns / controls | Must not silently inherit |
|---|---|---|
| Infrastructure operator | Server lifecycle, capacity, storage, transport, monitoring, backups, service terms, and operational access | Creator editorial authority, creator identity, ownership of publications, or the creator's subscriber relationship |
| Creator tenant | Creator identity reference, creator space, publication and release choices, audience policy, notification settings, provider choice and supported export | Host infrastructure administration or access to another tenant |
| Subscriber | Explicit follows, channel preferences, mute/pause/unsubscribe choices, and access to content they are authorized to see | Access to private content merely by receiving a notification |

A shared server is not a shared trust domain. Before public multi-creator hosting, the review must prove tenant isolation across identity bindings, credentials, publication metadata, artifacts/resources, authorization decisions, administration, logs, quotas, cache keys, backups, and exports. It must also define operator break-glass access, auditability, tenant suspension, incident response, termination, and migration. The host/provider remains the enforcement authority; a creator ID or tenant label in a DTO is not an isolation control.

### Release notifications are not the subscription itself

A follow relationship, eligibility decision, notification event, delivery preference, and transport attempt are distinct concepts. A release notification should identify a specific creator publication revision and canonical destination, then evaluate current subscription and authorization state before delivery.

Potential delivery channels include in-app activity, email, and browser/device push. They are not interchangeable and none is universally guaranteed. Push depends on platform permission and a live endpoint; email has separate verification, unsubscribe, bounce, and abuse concerns. The model must support channel preferences, mute/pause/digest, deduplication, bounded retries, delivery outcome reporting, and rate limits. It must not leak private titles, destinations, subscriber lists, or audience membership. A notification is not an access grant.

Do not choose a bespoke push protocol or assume ActivityPub solves this lifecycle. Evaluate established delivery mechanisms at replaceable provider boundaries after the portable event, subscription, preference, authorization, and privacy contracts are defined.

### Required acceptance evidence before implementation claims

1. One server hosts at least two creator tenants with separate identities and publication spaces; a tenant cannot read, mutate, administer, or enumerate another tenant's protected data.
2. The operator can perform documented infrastructure operations without silently becoming the creator or gaining editorial ownership; privileged access is explicit and audited.
3. Tenant-specific quotas, logs, backups, export, suspension, deletion, and migration are tested, including cache and artifact boundaries.
4. A creator can publish a public immutable revision and produce one release event tied to that exact revision.
5. Only subscribers with an active, explicit follow and eligible delivery preference receive a notification candidate.
6. Duplicate event delivery and retries do not create duplicate notifications; mute, pause, and unsubscribe suppress subsequent eligible deliveries.
7. Private publication metadata is not disclosed by notifications, previews, logs, or provider callbacks; receiving a notification does not authorize fetching private content.
8. Channel-specific failures, expired push endpoints, email bounces, and provider outages are observable without falsely reporting successful delivery.
9. A creator can migrate away from the operator with supported publications and subscriber relationships, subject to explicit consent, portability, and privacy rules.

### Current disposition

No inspected evidence in this review establishes production multi-tenant isolation, subscriber relationship management, notification-event processing, or push/email delivery in CreatorNetwork. The existing loopback Node remains a development proof and must not be presented as a public multi-tenant host. These requirements extend the Issue #7 domain/trust review; they do not bypass its gate. First audit existing Profiles, host authorization, repository, cache, and provider contracts for reusable boundaries, then propose the smallest independent-host test fixture. No public endpoint, production push integration, or tenant onboarding flow is authorized by this documentation change.

## 13.10 User-directed discovery and cross-server feeds (2026-11-29)

The primary product promise is escaping opaque recommendation algorithms, not eliminating scrolling feeds. Users should be able to choose multiple servers/domains and browse their content in a companion WebApp or AnyApp, with visible provenance, named ordering rules, source controls, and direct canonical-origin paths. Multi-creator hosting remains a supporting capability rather than the headline.

A shared knowledge base is proposed to facilitate cross-server discovery. It may describe servers/domains, creator references, publications and immutable revisions, topics/formats, canonical origins, provenance, freshness, and discovery/update endpoints. It is a coordination/index layer—not a universal identity provider, content host, access-control authority, or exclusive ranking engine. Independent indexes and direct origin access remain necessary so the knowledge base cannot become the next single point of editorial or discovery control.

The domain model must separate:
- Catalog/index records from canonical publication authority.
- Feed-source selection from follow/subscription relationships.
- Feed inclusion and ordering from notification eligibility.
- Discovery metadata from host authentication and current authorization.
- Release/update signals from the transport used to deliver them.

The proposed first proof is two independently addressed test servers, one discovery index, a user-selected two-domain chronological feed, visible source/creator/revision/inclusion reason, source removal without source mutation, deduplicated revision updates, and canonical-origin access enforcement. An index outage must not erase creator origins or prevent direct access.

**Current disposition:** this is product direction and discovery-domain review only. No production knowledge base, federated catalog, cross-server feed, WebApp/AnyApp companion, or notification network is established by current evidence. Issue #7 remains open. Audit existing publication, provenance, Profiles, host authorization, and provider contracts before proposing implementation. Do not add public federation/index endpoints or production companion integrations until the review gate and a small independently testable vertical-slice proposal are satisfied.

### 13.11 Creator-operated origins and the StoryBuilder narrative boundary

Creator independence includes the option for a creator to operate a dedicated origin on hardware and a domain they control, or to choose an independent provider or creator-operated collective. This is an operating model the Workshop should make possible; it is not a claim that CreatorNetwork currently supplies a production installer, secure public host, managed DNS/TLS, or turnkey service.

A creator-operated host assumes responsibility for hardware and storage capacity, bandwidth and ISP constraints, DNS/TLS, secure administration, upgrades, backup/restore, monitoring, incident response, outages and traffic spikes, abuse and rights reports, support, applicable legal/business requirements, and continuity of service. A provider serving multiple creators additionally needs independently tested tenant isolation, explicit operator access, per-creator administration and quotas, auditable actions, export, termination, and migration. Shared infrastructure must not confer editorial ownership or control of a creator's audience.

Before this operating model is advertised as available, require reproducible installation and upgrade evidence, restore-from-backup evidence, security and isolation tests, operational monitoring, documented provider/customer terms and pricing, and a successful creator export/migration/exit exercise. The current loopback Node is not a public or multi-tenant host. No inspected evidence establishes these operational guarantees today.

**StoryBuilder is the narrative continuity authority, not a CreatorNetwork dependency.** StoryBuilder owns shared Workshop canon, places, scenes, chronology, authored claims, provenance, and its own publication editions. CreatorNetwork may be represented in that atlas as the **Creator Exchange**, an optional institution a creator visits after authoring and finalizing work. StoryBuilder can author the visitor's journey and connect the relevant studios; CreatorNetwork owns its technical publication, rights/provenance, hosting, and discovery contracts. A StoryBuilder story link is navigation, not a package dependency, and StoryBuilder's publication edition is not the immutable Experience artifact. Experiences and MicroBundleRepository retain their own authoring/finalization and artifact authorities.

The public Creator Exchange journey should remain truthful and optional: create with an owning Experience or tool; finalize the work; keep it local/private or choose to publish; select a canonical origin and provider; state attribution, rights, and audience intent; let viewers discover it through sources they choose; return to the creator's canonical origin. Creator assertions, verified evidence, host authorization, and legal permission must remain distinct. A static Pages scene can explain and demonstrate a proposed decision, but cannot be described as live hosting, federation, authorization, or delivery.

**Current disposition:** these are product and operating requirements for Issue #7 review. They authorize no new public endpoint, tenant onboarding, self-hosting installer, notification transport, federation, monetization, or Pages deployment. Keep implementation claims tied to domain-owned source and exact evidence.

## 13.12 Cinematic media and original-audio delivery boundary (updated 2026-12-10)

The StoryBuilder-coordinated cinematic Pages contract identifies an audio pilot for CreatorNetwork, but CreatorNetwork remains the publication, provenance/rights, discovery/addressing, and replaceable-provider coordination plane. Audio is one typed resource family alongside other creator-authored resources; it is not a reason to turn CreatorNetwork into a DAW, capture runtime, encoder, or browser player. The maintainer explicitly authorized continued implementation within the CreatorNetwork domain, including Hermit integration. Remote hosting, public deployment, legal conclusions, and production trust claims remain separately gated.

### Ownership decisions

| Concern | Owning boundary | CreatorNetwork relationship |
|---|---|---|
| Compose, synthesize, edit, mix, render, and export original music/effects | [SingularitySFX](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX) | Designated Workshop audio-authoring home; CreatorNetwork accepts only finalized, creator-approved outputs through an approved publication/provider workflow. The repository exists, but currently contains only a placeholder README on `main`; no API or implementation is yet verified. |
| Microphone/device selection and capture permission | Host-owned adapter / FSM_UserIO and platform | Do not duplicate capture or infer consent to publish from device permission |
| Experience scene, cue timing, arrangement, accessibility, and presentation | Experiences and the actual Pages/AnyApp/WebApp host | Publish stable references; do not own playback lifecycle |
| Immutable MicroBundle artifacts and their repository lifecycle | MicroBundleDomain / MicroBundleRepository | Reference owning artifact contracts; do not create a competing artifact store |
| Media byte ingest, storage, integrity, range delivery, and replication | Replaceable media provider | Current Creator Node is only a loopback development fixture |
| Creator identity, persona projection, and disclosure | Profiles plus trusted host | Reference approved identity projection; authentication and authorization remain host-enforced |
| Rights assertions, provenance, disputes, and permitted-use decisions | CreatorNetwork trust domain coordinated with rights-holder/host policy | Preserve claims and evidence distinctions; metadata is not proof of legal permission |

### Verified current capability and explicit non-capability

At the inspected source implementation commit `70288aba5659ca956a2b70836531754ced098322`, `CreatorNetwork.Node` binds to `127.0.0.1:5080`, delegates publication and asset operations to `ICreatorNetworkAccessPolicy`, and defaults to `LoopbackDevelopmentAccessPolicy`. `FileMediaStore` provides bounded streaming ingest, SHA-256/length verification, immutable finalized asset IDs, and range-capable reads. `CreatorNodeClient` transfers already-produced streams and verifies downloaded bytes. These are local transport primitives only.

No inspected evidence establishes CreatorNetwork composition/editing/synthesis, audio encoding/transcoding, microphone capture, browser playback, synchronized stem playback, public media hosting, production authentication/authorization, rights verification, or independent-host media migration. The current CI publisher/consumer proof does not establish a Pages browser audio experience. The cinematic media plan is documented separately in [Cinematic Media Delivery](CINEMATIC_MEDIA_DELIVERY.md).

### Browser and portability boundary

For static Pages, the browser is the playback host and should load immutable, versioned media from the selected static asset origin. It should start audio only after an explicit visitor action, expose mute/volume/replay, retain a useful silent path, and load optional layers only when needed. A Pages scene must not acquire a CreatorNetwork runtime dependency merely to play its own assets. AnyApp/WebApp may provide different host adapters over the same portable references.

A byte digest proves integrity, not authorship, copyright ownership, or permission. A public URL is not an authorization grant. Any future rights-aware publication or migration path must distinguish creator assertion, evidence, rights-holder authority, host authorization, audience scope, and legal permission. A device-capture grant is not consent to upload, publish, redistribute, or commercially use the resulting work.

### Gate disposition

The immediate CreatorNetwork contribution is **discovery and domain alignment**, not a new audio schema, endpoint, playback package, or public media service. The bounded next proof may be proposed only after the Issue #7 deliverables and host/trust decisions are reviewed: a small set of original finalized assets, explicit creator confirmation, exact attribution/rights records, local ingest and independent byte verification, and a separate static Pages consumer that plays without CreatorNetwork runtime calls. Public hosting, real creator publication, deployment, package release, credentials, and live streaming remain outside this authorization.

### SingularitySFX repository status correction — 2026-12-10\n\nRepository discovery now finds [TheSingularityWorkshop.SingularitySFX](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX). The repository is public and currently exposes only the `main` branch; its README contains only the repository heading. This establishes the implementation home, not an implemented engine, portable contract, package, or working audio provider. Route every new Workshop SFX/audio-authoring implementation to that repository. Do not place DSP, synthesis, mixing, audio rendering, or audio export into CreatorNetwork, Experiences, Physics, Visualize, or UserIO. Keep Experiences #72 as the coordinating first-audible-proof issue and update its references to the actual repository.\n\n## 13.13 Workshop ecosystem contract audit (2026-12-06)

The cross-repository source audit is recorded in [Workshop Ecosystem Contract Audit](ECOSYSTEM_CONTRACT_AUDIT.md). It inspects development contracts for Profiles, FSM_UserIO, SingularityWarehouse, MicroBundleDomain, MicroBundleRepository, FSM_COS, FSM_Execution, FSM_REST, GUI, AnyApp, Experiences, and Economy.

The most important reuse finding is concrete: MicroBundleRepository already implements a persistent read-through cache keyed by exact immutable artifact address (bundle ID, version, SHA-256). A verified disk hit avoids downloading the same MicroBundle again; a miss retrieves the exact address from the origin, validates the returned address, and persists it. This is a real MicroBundle capability, not yet evidence of a general media cache. Media has materially different workload and policy requirements (large objects, ranges, streaming, format variants, audience authorization, retention, takedown), so CreatorNetwork must not silently generalize or duplicate that cache without a workload-backed decision.

The audit also confirms that Profiles identity/disclosure is not authentication or endpoint authorization; UserIO capture permission is not publication consent; MicroBundle identity and repository/runtime numeric handles are separate; FSM_COS composes capabilities; FSM_Execution owns workflow lifecycle; FSM_REST is an optional transport boundary; GUI/Experiences/AnyApp own presentation and host capabilities; Economy owns shop/catalog semantics. CreatorNetwork remains an optional publication/discovery/provenance boundary.

**Issue #7 remains open.** The audit is a discovery deliverable, not maintainer approval. The The/Architect contract, further WebPage/StoryBuilder implementation paths, CreatorNetwork publication revision/origin/audience/revocation semantics, standards decisions, and exact consumer integration tests remain incomplete. No new endpoint, public host, federation mechanism, shared media cache, or production vertical slice is authorized by this documentation pass.



## 13.14 StoryBuilder Pages and Workshop narrative alignment (2026-12-06)

The source-grounded coordination review is recorded in [StoryBuilder Pages Alignment](STORYBUILDER_PAGES_ALIGNMENT.md), inspected against StoryBuilder development revision `a458a4357c821f970d95ba29b8d914b7307666e2`. StoryBuilder owns the shared narrative grammar and visitor continuity; CreatorNetwork owns its publication, provenance/rights, discovery and provider-coordination truth. Creator Exchange is an optional Workshop destination, not a new runtime dependency.

The current CreatorNetwork Page already has a distinctive Creator Exchange journey (arrival, building, Experience hall, exchange floor, discovery control booth, proof stage, and atlas handoff). It explicitly labels the discovery feed as simulated, the Studio as a local prototype, and cross-device upload/playback as planned. Preserve these evidence labels. The Page is an authored narrative shell, not a public network service.

StoryBuilder's cinematic contract requires a concise purpose/proof/handoff sequence, skip/replay, accessibility and optional user-initiated original audio. The CreatorNetwork media role remains limited to a future approved publication/provenance/reference path for finalized assets. [SingularitySFX](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX) is now the designated home for all Workshop SFX/audio authoring, synthesis, processing, mixing, rendering, and export. Experiences #72 coordinates the first audible Experience proof and integration; it does not own the audio engine. Experiences owns authored cue/scene intent, while the browser/host owns scene timing, playback, and permission. CreatorNetwork must not become a DAW, capture engine, encoder, or player. Repository existence is verified, but its current `main` branch contains only a placeholder README; no working API or engine capability is claimed.

The/Architect repository identity and consumer contract remain unverified. StoryBuilder's branch list currently includes `development`, `master`, and `feature/surps-storybuilder-pages`; no branch changes were made. CreatorNetwork #7 remains open and continues to gate new media/publication schemas, endpoints, hosting, federation and production vertical-slice work. No deployment or release is authorized by this coordination pass.



## 13.15 Creator Exchange Pages status and exact artifact provenance (2026-12-06)

The StoryBuilder-coordinated Pages contribution is now implemented and recorded in [StoryBuilder Pages Alignment](STORYBUILDER_PAGES_ALIGNMENT.md). The first viewport exposes Build + Tests, Sith Policy, Pages artifact, and CiAi observer status badges, plus a visibly separate manual deployment gate. The field index links the Workshop ecosystem audit, StoryBuilder alignment, and cinematic media-delivery boundary. Navigation numbering was corrected as part of the same presentation pass.

The Pages workflow now generates and validates a `creatornetwork.pages-build.v1` record in the artifact. It binds repository, source ref, exact full SHA, workflow name, run ID, attempt, and run URL. The record is not committed as mutable source; it is generated during artifact assembly. The badge images are latest-branch status projections, while `build.json` is the exact artifact provenance record.

At exact CreatorNetwork source SHA `abb59822ba64fc31cb1a5ec4a0531598d7237058`:
- CreatorNetwork CI [run 47689712629](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47689712629) passed.
- Sith Policy [run 47689712783](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47689712783) passed.
- Pages artifact [run 47689713041](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47689713041) passed; its artifact was downloaded and inspected, and its `build.json` identified the exact SHA/ref/run/attempt. The deploy job was skipped by the explicit manual gate.
- CiAi evidence [run 47689712824](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47689712824) failed before report serialization because GitHub returned a one-second inverted start/completion interval for the intentionally skipped deploy job. This provider/observer compatibility defect is tracked in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126). The observer remains fail-closed; no CreatorNetwork workflow was weakened to hide the provider anomaly.

The Page is still a static artifact, not a deployment or public CreatorNetwork service. This contribution does not close Issue #7 and authorizes no public hosting, endpoint, federation, new media/publication schema, release, or deployment.


## 13.16 Current publication-route and authorization implementation audit (2026-12-06)

A focused source-and-test pass against current CreatorNetwork `development` (source SHA `dd77309e9ce7e56df3c0d32345a3286e8c9d0182`) refines several earlier disposition statements. Exact implementation paths: `src/CreatorNetwork.Node/Program.cs`, `ICreatorNetworkAccessPolicy.cs`, and `FilePublicationStore.cs`; contract paths: `ChannelPublication.cs`, `PublicationValidator.cs`, `ProvenanceGraphValidator.cs`, `RightsDeclaration.cs`, and `RepresentationOffer.cs`. Tests include `CreatorNodeAuthorizationTests.cs`, `FilePublicationStoreTests.cs`, `ProvenanceGraphValidatorTests.cs`, and `RightsAndRepresentationTests.cs`.

### What is implemented now

- Publication GET and asset GET call the host policy before store lookup or returning descriptors, ETags, conditional responses, range metadata, or bytes. Asset PUT calls the policy before ingesting the request body.
- Publication PUT checks route/body identifier consistency and structural `PublicationValidator` errors, then calls `CanWritePublicationAsync`. For requests that reach the policy, a denial returns 403. Read denials return 404 to avoid disclosing resource existence.
- Publication PUT requires either `If-None-Match: *` for create-only or one syntactically valid strong `If-Match` ETag for update. The store rejects non-increasing revisions, serializes writes per publication with an in-process semaphore, writes a temporary file, and atomically replaces the current manifest. Focused tests cover missing/stale/duplicate conditional headers, strictly increasing revisions, concurrent stale writers within one store instance, persistence across store recreation, and denied policy decisions.
- Provenance, rights declarations, and representation offers have separate structural validators. The cross-reference offer validator checks that the supplied provenance output and rights resource match the exact alternative artifact, that the source is an input, and that the referenced rights declaration is asserted rather than disputed/withdrawn.

### What those checks do not establish

- The publication store retains only the latest manifest. It does not preserve a revision ledger or historical snapshots, and it does not resolve publication content references against finalized asset descriptors.
- The write semaphore is process-local. The implementation explicitly does not support concurrent multi-process writers or shared-directory hosting.
- The publication HTTP route does not persist or evaluate provenance, rights declarations, or representation offers as part of the channel write. Their validators do not authenticate the claimant, verify evidence, determine legal permission, or authorize a viewer.
- For channel PUT, route/body mismatch and publication structural validation occur before `CanWritePublicationAsync`. Therefore a malformed or mismatched request may receive a 400 before the host policy is consulted; the 403 guarantee applies to a structurally valid, route-matched request that reaches the policy. The security documentation now states this ordering explicitly. A future host contract should decide whether authentication must be separated from resource-specific authorization so anonymous malformed requests do not receive a validation oracle.
- The built-in policy is loopback-only and is not suitable for public or private multi-user hosting.

### Cross-repository coordination check

The current StoryBuilder `site/destinations.json` at checked revision `9b8a29198c286d8dd75edd8b740881367fce4c92` still contains no CreatorNetwork / Creator Exchange entry. StoryBuilder #21 owns that shared destination register; CreatorNetwork has not edited StoryBuilder's canon unilaterally. A repository-owned Creator Exchange experience brief is being prepared as the owner-reviewable contribution before requesting a roster/register entry. The/Architect's repository identity and host-consumer contract were not established by installed-repository or repository-name searches, so no integration is attributed to it.

**Disposition:** This is a documentation correction and discovery result, not authorization to add endpoint/schema surface or to expose the Node. Issue #7 remains open. Before a vertical slice is approved, decide whether publication revision history is required, how content references bind to finalized artifacts/origins/audiences, and how authentication is separated from resource authorization; then test the chosen contract with an independent consumer and provider.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>


## 13.17 Exact-head validation of Creator Exchange portal and documentation (2026-12-07)

The latest CreatorNetwork `development` checkpoint is [`cfd582eeab8c3f6257b0dc733cafc9fd05f9ec37`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/cfd582eeab8c3f6257b0dc733cafc9fd05f9ec37). All four exact-head repository workflows passed:

- [CreatorNetwork CI #47747836058](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47747836058): .NET 10 build and test passed; manual BenchmarkDotNet job skipped.
- [Sith Policy #47747836051](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47747836051): passed.
- [Pages artifact #47747836405](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47747836405): build, exact-SHA provenance record, required page/local-asset validation, Pages configuration, and artifact upload passed. The deploy job was skipped.
- [CiAi evidence #47747836072](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47747836072): passed.

The validated source includes the five-beat silent opening, keyboard-operable Skip/Replay controls, and reduced-motion behavior introduced at [`f443403`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/f443403019df9d654ecadf18a9bfd8e60c3d1673). This proves the source and Pages artifact validate; it does not prove a live public Pages deployment or production CreatorNetwork service. No deployment was performed.

The [Creator Exchange Experience Brief](CREATOR_EXCHANGE_EXPERIENCE_BRIEF.md) has been reconciled to the exact-head validation and marks the Skip/Replay acceptance item complete. Its owner review remains pending. StoryBuilder's current `development` destination register at [`c2ad4ec3fb14ec912016b3071c8a5a80d081d823`](https://github.com/TrentBest/StoryBuilder/commit/c2ad4ec3fb14ec912016b3071c8a5a80d081d823) contains 30 destination records and still has no CreatorNetwork/Creator Exchange entry. StoryBuilder #21 remains the register owner; CreatorNetwork has not modified shared canon or register files.

This update refreshes evidence and acceptance status only. It does not resolve Issue #7's publication-history, finalized-asset binding, host authentication/authorization, rights, or independent-provider questions, and does not authorize schema/endpoint expansion, hosting, federation, release, or deployment.



## 13.18 Maintainer-directed technical choices and first binding increment (2026-12-08)

The maintainer has explicitly authorized choosing the more capable, less restrictive technical approach, with functionality first and performance immediately behind it. This resolves the need to pause for maintainer selection of the technical trade-offs; it does **not** waive host security, legal review, provider policy, or the explicit deployment/release gates.

### Selected architecture

1. **CreatorNetwork is the publication/discovery control plane, not a competing artifact repository.** For immutable Experience and MicroBundle bytes, prefer the existing MicroBundleRepository provider-neutral artifact contracts and exact identity (semantic ID + version + SHA-256). CreatorNetwork should publish portable references and creator-controlled distribution metadata. Do not duplicate immutable artifact storage or the persistent MicroBundle cache here. The inspected MicroBundleRepository development head is `b757edc76d29a4a22eec7876bd84bdaeb47aacc0`; its `IExperienceRepository` retrieves/stores immutable `ExperienceArtifact` values and its `IExperienceCatalog` owns the mutable current-publication pointer. This is a source-level contract finding, not proof that every local provider is ready or that CreatorNetwork has integrated it.
2. **Keep mutable publication state separate from immutable artifact bytes.** Select append-only publication revision snapshots plus a separately updated current pointer as the intended history model. A revision is immutable once accepted; unpublishing moves/removes the current pointer and does not silently rewrite historical bytes. Retention, legal holds, and provider deletion remain provider policy. This is the more portable and audit-friendly model; optimize indexes/storage only after measuring a real workload.
3. **Bind local resource references at publication time.** A reference without an explicit external `SourceUri` is a provider-local asset reference and must match a finalized descriptor by stable asset ID, media type, byte length, and SHA-256 before the publication is committed. An explicit `SourceUri` is an external location hint and is not fetched or trusted by this path. Remote import remains a separate SSRF-safe, origin-authorized workflow.
4. **Separate authentication from resource authorization.** A production host must authenticate before parsing/validation can expose resource-specific information, then authorize the requested action and audience at the serving boundary. Profiles projection, creator IDs, visibility metadata, and rights declarations do not substitute for either decision. The existing local Node remains loopback-only; this change does not create production identity or authorization.
5. **Keep rights declarations evidence-aware, not verdict-shaped.** Creator assertions, third-party evidence, rights-holder authority, host policy, and legal permission remain distinct. No automatic verified-rights badge or universal compliance claim is selected.

### Implemented first increment

At source commit [`3aafc0c`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/3aafc0c3968f36504cae07d2adb573d454b730d9), the channel PUT path now performs local asset binding after the host write-policy callback and before conditional-write persistence:

- Local references must resolve to a finalized `FileMediaStore` descriptor.
- Byte length, media type, and SHA-256 must match exactly (media type and digest comparisons are case-insensitive).
- Missing assets, omitted integrity identity, and mismatched descriptors produce structured validation errors; no publication is persisted.
- References with an explicit `SourceUri` remain external location hints and are not fetched.
- The existing authorization decision still runs before descriptor lookup, avoiding an asset-existence oracle for denied callers.

The new `PublicationAssetBindingValidator` is deliberately a local-provider validation seam, not a remote origin resolver. Exact-head CI is pending at the time this entry is authored; no test result is claimed until Actions completes.

### Next bounded implementation sequence

1. Validate the local binding increment with exact-head CI and the independent museum publisher/consumer.
2. Add immutable revision snapshots/current-pointer behavior to the local prototype, preserving conditional ETag semantics and explicit process-local concurrency limits.
3. Add a typed Experience publication reference that carries the upstream immutable Experience artifact address without copying artifact bytes or introducing a mandatory UI/runtime dependency.
4. Prove retrieval with an independent consumer and a second provider only after the upstream local Experience provider is available and its contract tests pass.
5. Revisit multi-process coordination, cache policy, quotas, and benchmarks against that end-to-end workload.

This sequence advances real functionality while preserving replaceable providers and avoiding premature generic media-cache infrastructure. It does not authorize public hosting, federation, NuGet publication, or Pages deployment.



## Exact-head validation — local publication binding increment (2026-12-08)

Source revision [`0065580c87f02ee742fe1c90f000c332d0efd237`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/0065580c87f02ee742fe1c90f000c332d0efd237) includes the local publication-to-asset binding implementation and its documentation.

- [CreatorNetwork CI #47957526799](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47957526799): **passed**. Contract/Node tests: 45 passed, 0 failed, 0 skipped. Profiles integration tests: 8 passed, 0 failed, 0 skipped. Build succeeded with 0 warnings and 0 errors. The manual BenchmarkDotNet job was skipped.
- [Sith Policy #47957526856](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47957526856): **passed**.
- [Pages artifact #47957527369](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47957527369): **passed** build and artifact preparation; the separate `deploy` job was skipped by the explicit manual gate. This is artifact validation, not a public deployment.
- [CiAi evidence #47957526935](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47957526935): **failed** during read-only observation because GitHub again returned an inverted timestamp interval for the intentionally skipped Pages deploy job. The observer reports `GitHub job completion timestamp predates its start timestamp`; the report is not serialized. This is the already-tracked provider compatibility defect in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126), not a CreatorNetwork build/test or Pages artifact failure.

The new asset-binding regression test is included in the 45 passing contract/Node tests. The successful CI, Sith, and Pages artifact results remain distinct from the CiAi observer failure. No public deployment, release, merge, branch deletion, or credential setup occurred.



## 13.19 Immutable publication history implementation and exact-head proof (2026-12-08)

The selected revision-history model is now implemented in the local Node.

- `FilePublicationStore` writes an immutable snapshot for each accepted publication revision, then atomically replaces the current manifest pointer. The prior current revision is preserved before advancement. Existing pre-history stores are backfilled for their current revision on the first subsequent update; older overwritten revisions cannot be reconstructed.
- `GET /v1/channels/{publicationId}/revisions/{revision}` returns an exact historical manifest with its own content-derived ETag and conditional `If-None-Match` support.
- Historical reads invoke the same `CanReadPublicationAsync` host decision before store lookup. A production provider may require a more expressive revision/audience policy.
- The history regression test creates two revisions, recreates the host/store, retrieves both snapshots, verifies the current pointer remains revision 2, and confirms an unknown revision returns 404.
- The existing per-publication semaphore remains process-local. No shared-directory multi-process writer guarantee, distributed compare-and-swap, retention/legal-hold policy, tamper-evident audit log, or deletion workflow is claimed.

Source checkpoint [`f27a395`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/f27a395c043647829ae6846f87d8583ff2bbf7f8) passed all four exact-source workflows:

- [CreatorNetwork CI #47958444526](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47958444526): **passed**; 46 contract/Node tests and 8 Profiles integration tests passed, with 0 failures and 0 skipped tests. Build succeeded with 0 warnings and 0 errors. Manual BenchmarkDotNet execution was skipped.
- [Sith Policy #47958444529](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47958444529): **passed**; the permanent branch policy evaluated successfully.
- [Pages artifact #47958444899](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47958444899): **passed** build and artifact preparation; deploy was skipped by the manual gate.
- [CiAi evidence #47958444668](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47958444668): **passed** exact-commit observation for this run. This run did not reproduce the inverted skipped-job timestamp; it does not establish that CiAi #126's focused regression is fixed. [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126) remains open.

This advances the local publication lifecycle but does not resolve multi-provider portability, the Experience artifact reference integration, remote import, production authentication/authorization, rights governance, or StoryBuilder canonical placement. No public deployment or release occurred.



## 13.20 Typed resource identity and Experience artifact reference (2026-12-08)

The portable `ContentReference` contract now distinguishes a resource's stable ID, open `ResourceKind`, exact optional `Version`, content type, byte length, SHA-256, and untrusted `SourceUri`. Existing construction remains source-compatible: omitted kind defaults to `media`. Known kinds include `media`, `experience-artifact`, `microbundle-artifact`, and `typed-resource`; the token vocabulary remains open for future domains.

The validator now requires Experience/MicroBundle artifact references to include an exact version, valid SHA-256, and absolute HTTP(S) location hint without embedded credentials. This is metadata validation only: CreatorNetwork does not dereference the URI. A consumer resolves the typed identity/version/digest through the owning repository and verifies the returned artifact.

The upstream MicroBundleRepository development source [`b757edc`](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/commit/b757edc76d29a4a22eec7876bd84bdaeb47aacc0) now has local filesystem-backed `IExperienceRepository` / `IExperienceCatalog` providers and REST lookup/retrieval routes. Its `RestExperienceClient` validates the returned address and recomputes SHA-256 through `ExperienceArtifact`. The repository's issue #22 still tracks remaining deployed-hosting, operational limits, and full FSM_COS consumer proof. CreatorNetwork will reference this boundary without a direct package dependency or duplicate artifact store.

Regression tests cover valid typed Experience references, missing exact identity fields, unsafe URI schemes, and embedded credentials. The local asset-binding path continues to bind provider-local media references to finalized descriptors.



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


## 13.21 Exact-head status reconciliation — 2026-12-09

This entry supersedes the earlier disposition-table statements that publication history and local finalized-asset binding were still absent. Those statements remain useful as a historical record of the earlier audit, but they are no longer the current implementation status.

The latest verified implementation/Pages source checkpoint is [`9a1c57018ab0951f5f7a906dbea358e608ee906d`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/9a1c57018ab0951f5f7a906dbea358e608ee906d). Exact-source evidence:

- [CreatorNetwork CI #47961642843](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47961642843): passed; 50 contract/Node tests and 8 Profiles integration tests, zero failures/skips, zero build warnings/errors. Manual BenchmarkDotNet execution was skipped.
- [Sith Policy #47961642938](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47961642938): passed.
- [Pages artifact #47961643046](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47961643046): passed build, provenance, page validation, and artifact preparation; deploy was skipped by the explicit manual gate.
- [CiAi evidence #47961642747](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47961642747): passed for this observation only; the separate skipped-job timestamp compatibility issue remains open in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126).

### Current implementation disposition

| Capability | Current evidence-backed status | Remaining boundary |
|---|---|---|
| Local media ingest and finalized descriptor | Bounded streaming ingest, SHA-256, length/type metadata, range reads, and finalized descriptors exist in the loopback-only Node. | No production authentication, multi-user authorization, quotas, abuse controls, or public hosting. |
| Local publication-to-media binding | Provider-local references are checked against finalized asset ID, media type, byte length, and digest before publication persistence. | External SourceUri remains an untrusted hint; no remote fetch or origin authorization occurs. |
| Publication revision history | Immutable revision snapshots, current-pointer replacement, historical reads, ETags, and host read-policy checks are implemented and tested. | Process-local writer coordination only; no distributed compare-and-swap, retention/legal-hold, tamper-evident audit, or unpublish/delete lifecycle. |
| Typed immutable resource references | Experience/MicroBundle kinds carry exact stable IDs, versions, SHA-256, and source location hints; factories and validation are tested. | No independent consumer in CreatorNetwork yet resolves the Experience artifact through MicroBundleRepository and verifies the returned identity/bytes. |
| Provenance and rights declarations | Structural graph, rights, and representation-offer validators; optional evidence collections are part of ChannelPublication and validated before Node persistence. | No claimant authority verification, legal verdict, contextual host authorization, production moderation, dispute, or takedown workflow. |
| Profiles projection | Narrow source-integrated projection/adapter tests exist. | Host authentication and trusted identity-link resolution remain distinct and incomplete production responsibilities. |
| Discovery | Creator Exchange page contains an interactive Resource Observatory with illustrative fixtures. | No live discovery index, remote feed, federation, or live repository lookup. |
| Pages | Exact-source static artifact and provenance validation passed. | Deployment remains manually gated and was skipped; no public route is asserted. |

The next candidate technical proof remains an independent consumer resolving an exact Experience artifact through MicroBundleRepository and verifying returned ID/version/digest, followed by a second-provider portability exercise only when the owning repository's provider contract and the CreatorNetwork trust review support it. This remains a proposed next slice, not authorization to expand endpoints or schemas.

StoryBuilder owns the shared destination register and canonical narrative route. The earlier checked StoryBuilder `development` register snapshot recorded in this section contained 31 records and no CreatorNetwork/Creator Exchange destination. CreatorNetwork's brief remains an owner-review contribution; no destination ID or canonical route is claimed. See [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21).

Issue #7 remains open. The domain review is not complete until the maintainer can review and approve the actor/authority model, ecosystem decisions, risks, implementation disposition, and bounded vertical-slice acceptance criteria. No public deployment, package publication, release, merge, or `master` change is authorized by this documentation update.


## 13.22 Starbase service-panel asset proof candidate — 2026-12-13

This section updates the *sequencing* of the proposed vertical proofs; it does not close this review or approve implementation. Earlier sections describe an independent Experience-artifact consumer through MicroBundleRepository as a candidate. A more concrete creator-selected consumer workload is now documented in [VISUALIZE_ASSET_HANDOFF.md](VISUALIZE_ASSET_HANDOFF.md): one creator-reviewed, self-contained Starbase 01 service-panel GLB, published through the existing finalized-media descriptor and generic media `ContentReference`, then retrieved by an independent consumer and passed to Visualize for model inspection.

For the immediate review decision, treat that single-asset media handoff as the proposed first proof. It exercises the existing media publication path and Visualize's separate model consumer; it does **not** prove Experience-artifact resolution, MicroBundle composition, a general asset catalogue, or a production CreatorNetwork. The earlier Experience-artifact consumer remains a separate future proof and must not be silently conflated with this media workload.

The candidate deliberately adds no model-specific endpoint/schema and no second artifact store/cache. MicroBundleRepository's persistent cache remains scoped to immutable MicroBundle artifacts; SingularityWarehouse's cache/storage capabilities require their own current-contract review before any media reuse decision. The GLB's authored hierarchy, stable part identities, units, root frame, bounds, pivot, and bundled resources must be supplied and reviewed by the authoring pipeline. Visualize owns parsing/presentation; Renderer owns observer-relative detail policy only when its real integration is exercised; Physics owns physical validation. A content digest verifies bytes, not creator identity, rights, authorization, or engineering correctness.

**Approval status:** CreatorNetwork #7 remains open. A maintainer decision has been requested on whether this exact single-panel proof is the next bounded vertical slice. Until approved, do not add endpoints/schemas, upload or publish a real asset, enable remote resolution, expand cache/storage behavior, or implement a competing renderer. If approved, first make the local loopback proof safe and testable within its declared boundary, then prove exact publication revision, byte length, SHA-256, independent retrieval, and Visualize handoff. Rights, identity, audience authorization, revocation/takedown, and operational hosting remain separate blockers—not implied by a passing digest check.

**Cross-repository evidence and narrative status:** Visualize issue [#59](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/59) owns the Live Model Preview Builder. Its development checkpoint [`14c176c`](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/commit/14c176cb1651e21d39a4897c3d3557d3f7bf494b) passed its build/test, observer-presentation, and Capsule Clinic proof workflows ([49072537335](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/49072537335), [49072537356](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/49072537356), [49072537333](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/49072537333)); its Sith and Pages runs were cancelled. This verifies a separate Visualize source slice, not a CreatorNetwork GLB round trip.

StoryBuilder issue [#21](https://github.com/TrentBest/StoryBuilder/issues/21) retains canonical narrative/destination ownership. Its current `development` destination register was re-read at blob ef15555f2b65f802a0d102116dd2e518a5e2f434 and has 37 entries with no CreatorNetwork/Creator Exchange destination. A refreshed handoff asks StoryBuilder to decide whether to add the institution and assign its canonical identity, scene/beat placement, route, pacing, and map position; none has been invented by CreatorNetwork.

The prior CreatorNetwork source checkpoint [`dafa7f2`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/dafa7f205e942dc902766ec49b72a5c95f175ddf) passed exact-head CI, Sith, Pages-artifact, and CiAi evidence. Later README and coordination-doc updates are documentation-only commits; those earlier workflow results are not attributed to the later docs commits. Pages deployment remains manually gated and was not performed.

## 13.23 Hermit-first local creator publication proof — 2026-12-14

The maintainer's current priority is to make CreatorNetwork demonstrable to creators and to use Hermit as the Workshop's first creator, producing tutorials/field notes about actual Workshop work. This changes the **sequencing** of the proposed first consumer workload: the immediate proof is now a reviewed text tutorial/field-note handoff from Hermit, not the previously proposed Starbase service-panel GLB. The GLB remains a separate future media/Visualize proof.

### Existing contracts reused

Hermit's development branch now contains a host-owned local adapter at src/creator-network-local-host-adapter.js. It maps one accepted exact-revision Hermit text draft to:
- the existing CreatorNetwork PUT /v1/assets/{assetId} finalized-media route, with exact descriptor verification for asset ID, media type, byte length and SHA-256; and
- the existing PUT /v1/channels/{publicationId} route using the current creator-network.channel/1 publication shape and a create-only precondition.

No new CreatorNetwork endpoint or parallel publication DTO was added; the existing ChannelPublication DTO was extended with optional evidence collections. The adapter is intentionally host-invoked rather than model-invoked. The Node now accepts an optional CREATORNETWORK_URL setting only when it is an HTTP loopback origin; this enables isolated local instances without enabling remote binding. The source change is included in validation checkpoint [3769106](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/3769106fb30d6633daeeb620856c9364ec2a1c02): CreatorNetwork CI [49188625477](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49188625477), Sith Policy [49188625497](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49188625497), and Pages artifact [49188625750](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49188625750) passed; deployment was skipped. CiAi observer [49188625512](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49188625512) failed on the known inverted timestamp for a skipped deploy job, tracked in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126). It accepts only the unauthenticated development Node over HTTP loopback, forces declared visibility to private, requires an accepted review bound to the exact revision, a creator rights assertion covering the exact draft and all attached source IDs, a host-supplied creator identity projection, and a required host authorization callback.

Hermit's new local migration adapter also copies one private revision-1 Markdown publication between two independent loopback Node instances with separate data directories, verifies source/destination bytes, preserves publication ID/revision, and rewrites the location hint. [Two-origin workflow 49188610461](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49188610461) built and exercised both actual .NET Creator Nodes successfully. Both origins use the same CreatorNetwork implementation; this is not a second-provider interoperability proof or revision-history migration.

Hermit's unit tests passed on exact commit [6bf68fbb3b90089c4d61b386c89a413043231317](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/6bf68fbb3b90089c4d61b386c89a413043231317), [Verify Hermit run 49187342482](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49187342482); Sith Policy also passed. The adapter tests use a fake HTTP transport. The latest dedicated cross-repository integration workflow [49188006261](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49188006261) built the actual .NET Creator Node, started it on loopback, published the Hermit test draft, retrieved the channel and media independently, and verified exact length and SHA-256. Hermit runtime CI [49188006202](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49188006202) and Sith Policy [49188006195](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49188006195) also passed. The integration test exercises Hermit's bounded creative workflow with a deterministic test model adapter; no live model provider is connected. This proves the local round trip only.

### What this proof would establish

- A Hermit-produced text draft can pass through a host-controlled review and authorization seam.
- The exact reviewed bytes can be finalized as a media asset and referenced by a portable channel publication.
- A separate consumer can retrieve the publication and verify the referenced bytes by length and digest.
- CreatorNetwork can carry a real creator work item without becoming the editor, capture engine, or media authoring tool.

The first content is a text tutorial/field note with source and production evidence. It is **not** a finished video, podcast recording, screen capture, or playable Experience. Hermit's live model/search providers, broad authoring catalog, capture and audio/video production remain separate missing capabilities.

### Limits and decision

This remains a local single-creator prototype. The Node is unauthenticated and loopback-only. Its private visibility value is metadata, not access-control enforcement. The host callback must be bound to a real authenticated host session; the adapter itself does not authenticate the creator or reviewer. The creator's rights assertion is not independent ownership/license verification. The channel contract now carries optional resource-scoped rights declarations, provenance records, and representation offers; these remain assertions and structural records, not legal findings or contextual authorization. No moderation, dispute, appeal, takedown, replica/cache revocation, public discovery, feed, remote hosting, second-provider interoperability, revision-history migration, payment, or creator payout is established. If media upload succeeds but publication creation fails, the immutable asset can remain orphaned because the Node has no asset-delete operation.

The cross-repository publication and same-implementation two-origin migration proofs now satisfy the bounded local first vertical slice required by issue #7. It is not approval for public hosting or production claims. Issue #7 remains open for the broader actor/authority model, identity/authentication, audience authorization, rights/provenance, moderation/takedown, storage/cache lifecycle, migration, threat model and standards decisions before remote multi-creator operation. The earlier Starbase GLB proposal remains separate and unapproved.

See [Hermit First Creator Proof](HERMIT_FIRST_CREATOR_PROOF.md), [StoryBuilder Pages Alignment](STORYBUILDER_PAGES_ALIGNMENT.md), and [Hermit #13](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/issues/13).



## Exact-head and StoryBuilder coordination refresh — 2026-12-14 04:27 UTC

The maintainer has authorized continued bounded implementation within the CreatorNetwork domain, including Hermit integration. This evidence refresh records the current implementation and does not authorize remote hosting or public release.

### Hermit-first proof and CreatorNetwork validation

The bounded Hermit-first local publication proof and same-implementation two-origin migration are now recorded in [Hermit First Creator Proof](HERMIT_FIRST_CREATOR_PROOF.md). The cross-repository workflow built and exercised the actual .NET Creator Node, independently read back the publication and Markdown asset, and verified byte length/SHA-256. The migration used two isolated loopback instances of the same CreatorNetwork implementation, preserved one private revision-1 publication identity/revision, rewrote its location hint, and verified destination bytes. These results do not establish a live model provider, independent-provider interoperability, revision-history migration, production authentication/authorization, legal rights verification, audience enforcement, public hosting, moderation/takedown, or payments.

CreatorNetwork code/test checkpoint [f2c04a3](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/f2c04a30b3d1c2344ab8a9d2d39f1149129d15a9) passed all four exact-head workflows:
- [CreatorNetwork CI 49211040685](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49211040685): .NET 10 build/tests, Profiles integration, museum consumer, independent publisher/consumer through the actual Creator Node, and benchmark build passed; manual BenchmarkDotNet execution was skipped.
- [Sith Policy 49211040586](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49211040586): passed.
- [Pages artifact 49211041075](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49211041075): source/provenance/page/local-asset validation and artifact upload passed; deployment was skipped by the manual gate.
- [CiAi evidence 49211040698](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49211040698): exact-commit observation and report validation passed.

The CI correction only aligned a Profiles integration test with the current Profiles constructor contract; valid CreatorNetwork mapper behavior and production implementation were unchanged. Follow-up documentation commit [56530d0](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/56530d0e15d918d79c8679f030e596cc648eea59) records that evidence in the StoryBuilder Pages alignment document. The four workflow results above belong to code/test commit f2c04a3, not to the later documentation-only commit.

### Current StoryBuilder register snapshot

StoryBuilder `development` [site/destinations.json](https://github.com/TrentBest/StoryBuilder/blob/49cf9c29c6b9ca0d812979b12c82de0b990d3146/site/destinations.json) was re-read at blob `49cf9c29c6b9ca0d812979b12c82de0b990d3146`, with checked revision `bfd3d80eedcf23b56e47e7ac1e465e650d3bd886`. It contains 37 destination records and no CreatorNetwork/Creator Exchange entry. The latest relevant CreatorNetwork request in [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21) asks StoryBuilder to assign or explicitly defer the Creator Exchange placement and Hermit's canonical first-creator episode/beat plan. No canonical destination ID, place/scene/revision/beat identity, map position, pacing, return route, or episode roster is asserted here. StoryBuilder retains ownership of those decisions.

### Gate remains active

[CreatorNetwork #7](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/7) remains open. The Hermit-first local proof is the current bounded technical demonstration, not approval for remote multi-creator operation or the previously proposed Starbase GLB proof. Do not add endpoints/schemas, enable remote binding, expand cache/storage behavior, publish a real asset, or claim production trust until the maintainer review explicitly approves the next bounded increment and its prerequisites. No release, merge, deployment, master write, branch deletion, or credential change is included in this refresh.


## Documentation-checkpoint validation — 2026-12-14 04:33 UTC

The current README/domain-review documentation checkpoint is `cbda1b1c9682ddacba304d027f43e45d92334b4b` on `development`. All four workflows for that exact commit completed successfully:

- [CreatorNetwork CI 49212720321](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49212720321): .NET 10 build/tests passed; manual BenchmarkDotNet was skipped.
- [Pages artifact 49212720689](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49212720689): showcase build/validation passed; the separate deploy job was skipped by the manual gate.
- [CiAi evidence 49212720229](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49212720229): exact-commit observation and evidence validation passed.
- [Sith Policy 49212720265](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49212720265): canonical two-branch policy passed.

These are exact-head results for the documentation checkpoint only. The source-level Hermit proof remains tied to its separately recorded implementation/test revisions. The StoryBuilder destination register still has 37 entries and no CreatorNetwork/Creator Exchange entry; no canonical route, scene, beat, or Hermit episode plan is asserted. CreatorNetwork issue #7 remains open as the domain/risk register. The maintainer's authorization permits continued CreatorNetwork domain implementation; deployment, release, merge, `master` write, branch deletion, and credential changes remain separately gated.


## 13.24 Publication-carried evidence implementation update — 2026-12-14

The maintainer has authorized bounded implementation within CreatorNetwork's domain, including Hermit integration. The first increment addresses the gap between standalone evidence contracts and persisted publication state: `ChannelPublication` now has optional immutable snapshots of `RightsDeclarations`, `ProvenanceRecords`, and `RepresentationOffers` in the existing `creator-network.channel/1` DTO. `PublicationEvidenceValidator` is invoked by the existing publication validator and checks structural validity, resource membership, unique IDs, provenance outputs, and representation cross-links before the Node accepts a publication.

The Hermit local host adapter now maps its creator assertion to a rights declaration scoped to the uploaded Markdown asset and a provenance record for the assisted-authoring operation. The host-projected creator is the asserted rights holder; Hermit is the assisting actor; originator status remains explicitly Unknown because a rights-holder assertion does not establish authorship; reviewed source IDs are typed as external evidence. The adapter still requires exact-revision review and host authorization and still forces private loopback publication. The migration proof now asserts preservation of the evidence collections across two instances of the same Node implementation. A CreatorNetwork regression test now exercises evidence persistence across revision writes, process/store recreation, and historical reads.

**Validation status:** the new CreatorNetwork persistence test and Hermit adapter/unit/integration/migration assertions have been committed, but exact-head workflows are pending. Do not report them as passing until their exact-head runs complete. Prior passing results apply only to their recorded commits. Structural consistency does not authenticate the creator, prove rights-holder authority, establish legal permission, or enforce visibility. The Creator Node remains unauthenticated and loopback-only; same-implementation migration is not independent-provider interoperability.

This increment does not authorize remote hosting, public discovery, production authentication/authorization, moderation/takedown, cache revocation, billing, public asset release, deployment, package release, merge, or changes to `master`. StoryBuilder retains exclusive authority over canonical Pages destination and narrative placement.


## 13.25 Exact-head validation and StoryBuilder coordination checkpoint — 2026-12-14 04:48 UTC

CreatorNetwork `development` is `ddc17daae5a39454e64617c00a01b78fed576e13`. Exact-head runs are dispatched but not yet complete: CI [49214669582](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49214669582), Pages artifact [49214669677](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49214669677), CiAi [49214669542](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49214669542) are queued; Sith Policy [49214669588](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49214669588) is pending. Hermit's adapter/test commit [0f40bfd](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/0f40bfdda3b86b31e7d66d1b437d8b423c27c6d3) is the head used by its queued local proof and unit workflows; its Pages showcase build [49214534237](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49214534237) remains in progress. No exact-head pass is claimed.

The current CreatorNetwork implementation has optional rights, provenance, and representation evidence on the existing publication contract; structural validation is integrated into publication acceptance. The Hermit adapter attaches a resource-scoped creator rights assertion and assisted-authoring provenance to the exact finalized artifact, while leaving originator status Unknown. Persistence/history and same-implementation migration assertions are committed. These remain local proofs, not production identity, rights verification, or cross-provider interoperability.

StoryBuilder `development` is `9ff6fdb3a030c54c8e57b3d53577215914b05d67`; the current destination register blob is `49cf9c29c6b9ca0d812979b12c82de0b990d3146`, with 37 records and no CreatorNetwork/Creator Exchange entry. StoryBuilder #21 and #26 remain the coordination channels. Its Sith Policy run [49214315662](https://github.com/TrentBest/StoryBuilder/actions/runs/49214315662) currently fails because the repository has an additional `feature/surps-storybuilder-pages` branch alongside `development` and `master`. No branch cleanup was attempted; it remains owner-controlled. StoryBuilder remains authoritative for destination, scene/beat canon, visitor journey, and placement.

This checkpoint supersedes the earlier pre-authorization statements that bounded implementation was paused. The maintainer's authorization is limited to the evidence-bearing publication lifecycle and its Hermit local proof. It does not authorize remote hosting, public launch, production security, deployment, release, merge, `master` writes, branch deletion, or credentials changes.


## 13.25 Publication evidence and shared Pages alignment — 2026-12-14

The first publication-evidence increment is implemented and exact-head CreatorNetwork CI passed at [e3ec939](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/e3ec939177ac4ea4c62337dadd0b1663a4e5888c), run [49214933776](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49214933776): 54 contract/authoring/Node tests and 8 Profiles integration tests passed; the museum representation consumer and independent publisher/consumer through the actual Creator Node passed; benchmark build passed; manual BenchmarkDotNet was skipped. This validates the code checkpoint, not the later Pages/docs refresh or a public deployment.

Hermit now carries creator-asserted rights and assisted-authoring provenance with originator status Unknown. Its local proof remains private/loopback-only; exact-head Hermit read-back/migration workflow [49214533813](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49214533813) passed both real-Node tests at source commit [0f40bfd](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/0f40bfdda3b86b31e7d66d1b437d8b423c27c6d3). Hermit's Verify [49214533807](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49214533807), Sith Policy [49214533920](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49214533920), and Pages artifact [49214534237](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/actions/runs/49214534237) also passed; deploy was skipped.

StoryBuilder's proposed [Cinematic Pages Experience Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/CINEMATIC_PAGES_EXPERIENCE_CONTRACT.md) requires each repository experience to separate its instrument, evidence, route, and shared narrative authority. It also names a future CreatorNetwork audio pilot: one original rights-declared ambience/music asset and one interaction cue, user-initiated playback, attribution/versioning, and a silent fallback. CreatorNetwork has not yet published an approved audio asset; SingularitySFX owns audio synthesis, CreatorNetwork owns publication/evidence references, and the browser host owns playback. No rights-holder assertion or public audio distribution is inferred.


## 13.26 Evidence Vault Pages update and exact-head validation — 2026-12-14

CreatorNetwork development [1785bb5](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/1785bb5b53e062e7c1af7b9cae3fa31630dc26a5) adds an Evidence Vault room and a fourth Proof Stage card linking the publication-evidence implementation to its source documentation. Exact-head CI [49215879584](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49215879584) passed: 54 contract/authoring/Node tests, 8 Profiles integration tests, museum representation consumer, independent publisher/consumer through the real Creator Node, and benchmark build; manual BenchmarkDotNet was skipped. The exact-head documentation checkpoint [4c58b25](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/4c58b2551f8efa58555582c61ff73f11e0853629) passed all four workflows: [CreatorNetwork CI 49216466274](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49216466274), [Pages artifact 49216466354](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49216466354), [Sith Policy 49216466161](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49216466161), and [CiAi evidence 49216466272](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49216466272). Pages artifact validation and upload passed; the separate deploy job was skipped by the manual gate. No public deployment is claimed.

Hermit's exact-head local publication and migration tests passed on source [0f40bfd](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/commit/0f40bfdda3b86b31e7d66d1b437d8b423c27c6d3); the workflow verifies rights/provenance read-back and preservation across two local Creator Node origins. These origins share the same implementation, so this is not independent-provider interoperability.


## Exact-head museum evidence round trip — 2026-12-14

At source 3559431, the museum publisher publishes the actual resource-scoped source/alternative rights declarations, provenance graph, and representation offer inside the existing ChannelPublication. A separate consumer retrieves that same manifest through the local Creator Node, validates its evidence cross-links, checks the sample host's requested action, audience, territory, and validity window, and downloads only the approved alternative. The consumer does not fetch the restricted original.

Exact-head CI run 49217445203 passed the contract/authoring/Node tests, Profiles integration, in-memory museum consumer, separate-process HTTP publisher/consumer exchange, and benchmark build. Manual BenchmarkDotNet execution was skipped. This proves publication-carried evidence transport and read-back through one local Creator Node implementation; it does not prove a second independent provider, export/import, legal rights, production identity verification, or production authorization.

The Node remains loopback-only and unauthenticated. The museum host allow-list is illustrative. Pages artifact, Sith Policy, and CiAi exact-head runs are tracked separately; artifact assembly does not imply public deployment.

## Deterministic rights declaration scope evaluation — 2026-12-14

The Contracts assembly now provides `RightsDeclarationEvaluator.Evaluate`. It compares one declaration against an exact resource identifier, requested action, opaque audience identifier, opaque territory expression, and supplied UTC evaluation instant. It returns explicit outcomes for missing/invalid/inactive declarations, missing or mismatched context, ungranted actions, and not-yet-effective or expired windows. Audience and territory are compared ordinally; the evaluator performs no wildcard matching, geographic inference, identity verification, legal interpretation, or host authorization.

The museum consumer uses this shared evaluator for both the restricted original and the source-approved alternative. It binds its illustrative publisher allow-list to the publication creator, offer publisher, rights-holder assertions, and provenance actors before using the declaration-scope result. `WithinDeclaredScope` means only that the requested tuple matches the assertion; the host still owns verification and the final decision.

Exact-head source [`737359e`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/737359e6fdd0ed29bee8c8edcab6e6861540a9e8) passed [CreatorNetwork CI #49218279449](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49218279449), [Pages artifact #49218280815](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49218280815), and [Sith Policy #49218279530](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49218279530). CI includes the evaluator's focused tests and the museum evidence-bearing HTTP round trip; benchmark build passed and manual BenchmarkDotNet execution was skipped. The Pages artifact passed assembly, provenance, asset validation, and upload; its deploy job was skipped by the manual gate.

CiAi observation [#49218279532](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49218279532) failed during report production because the pinned observer encountered GitHub's known inverted start/completion timestamps for the intentionally skipped Pages deploy job (tracked in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126)). The exact-commit onboarding admission was eligible and the pinned observer built successfully; the observer could not serialize its report, so the report schema check failed. This is not a CreatorNetwork CI, Pages artifact, or Sith Policy failure. No public Pages deployment is claimed.

The evaluator does not close the remaining second-provider/export-import, rights-change invalidation, cryptographic evidence, production identity/authorization, or legal adjudication work.

## Exact-head Creator Exchange documentation and evidence checkpoint — 2026-12-14 16:41 Pacific

The documentation correction at [`fefe65d`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/fefe65daf22fbfd32f682da5b278c74c82c19b19) is confirmed as the current `development` head. A direct ref comparison reports no commits or file differences between that SHA and `development`.

All four exact-head workflow runs completed successfully:

- [CreatorNetwork CI #49228932108](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49228932108): contract, authoring, Node, Profiles integration, museum representation consumer, independent-process museum publisher/consumer, and benchmark build passed. The separately manual BenchmarkDotNet execution was skipped.
- [Sith Policy #49228932068](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49228932068): passed.
- [CiAi evidence #49228932114](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49228932114): passed exact-head observation.
- [Pages artifact #49228932403](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49228932403): showcase build, validation, and artifact upload passed. The manual publication guard and deploy job were skipped; this is not a public Pages deployment.

The evidence confirms the documentation accurately describes the current boundaries: the project-revision contract remains validated vocabulary, not persisted project lifecycle; the local Creator Node remains loopback-only; the museum consumer exercises one Node implementation, not independent-provider federation; and the Creator Exchange Pages experience remains a prototype rather than a completed integrated editor/atelier.

The next implementation decision remains the smallest real creator-project lifecycle slice. It must reuse the existing project contract, preserve immutable source/revision lineage, and select its first editing capability from verified Workshop contracts. Do not add a speculative editor, media engine, or generalized workflow layer. StoryBuilder retains canonical destination/route/scene/beat authority; no CreatorNetwork narrative identifiers are minted here.

## Exact-head CreatorNetwork implementation and Pages checkpoint — 2026-12-15 00:51 UTC

The current `development` source `489becaa3999cc3c78f5925ac53157a3a0d42056` completed all four exact-head gates:

- [CreatorNetwork CI #49431926816](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49431926816): passed .NET 10 contract/authoring/Node tests, Profiles integration, museum representation consumer, independent-process museum publisher/consumer through Creator Node, and benchmark build. Manual BenchmarkDotNet execution was skipped.
- [Sith Policy #49431926872](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49431926872): passed.
- [CiAi evidence #49431926901](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49431926901): passed exact-head observation and report validation.
- [Pages artifact #49431927410](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49431927410): showcase build, provenance validation, asset validation, and artifact upload passed. The separate deploy job was skipped by the manual publication gate; no public deployment is claimed.

The uploaded `github-pages` artifact (ID `16829022461`, 41,615 bytes) was built from this exact source and has SHA-256 `bd87bb40c9ef5c966f2a7c676ca42a8c02777e9b5e7cd17416eca45382464f9d`. It expires 2026-12-16 00:46:40 UTC.

This checkpoint changes validation evidence, not the product capability boundary. The Creator Exchange Pages experience remains a prototype; the project-revision contract is not yet persisted/exposed by Creator Node or connected to a complete editor. The local Node remains loopback-only and unauthenticated. The museum publisher/consumer exercise demonstrates evidence round-trip through one Creator Node implementation, not independent-provider federation or export/import. The next implementation slice still requires a verified first-party editing capability and a jointly designed project store, authorization boundary, immutable revision history, and recovery semantics. StoryBuilder remains the authority for canonical destination, scene, beat, map, and visitor-route identities.


## Exact-head documentation checkpoint — 2026-12-15 00:53 UTC

The documentation checkpoint is `5d732cb4c307d79159b4b35d364c757f5749aacf` on `development`. All four workflows for this exact commit completed successfully:

- [CreatorNetwork CI #49433067326](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49433067326): .NET 10 contracts/authoring/Node tests, Profiles integration, museum consumer, independent-process publisher/consumer through Creator Node, and benchmark build passed. Manual BenchmarkDotNet execution was skipped.
- [Sith Policy #49433067433](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49433067433): passed.
- [CiAi evidence #49433067437](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49433067437): pinned observer build, exact-commit onboarding, observation, report identity/schema validation, and evidence upload passed.
- [Pages artifact #49433068103](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49433068103): static showcase assembly, exact-source provenance, required-page/local-asset validation, Pages configuration, and artifact upload passed. The deploy job was skipped by the manual publication gate.

This verifies the documentation-only checkpoint; it does not turn the prototype into a complete creator studio. The project-revision contract remains unpersisted and unexposed by Creator Node; the Node remains unauthenticated and loopback-only; the museum proof remains one provider implementation, not independent-provider federation/export-import. The first-creator proof remains Hermit's bounded text tutorial handoff, not completed video/audio/3D editing. StoryBuilder #21 remains the authority for Creator Exchange destination, route, place/scene/revision/beat identities, map placement, and authored visitor journey; no such canonical assignment has been observed.

No public Pages deployment occurred: the deploy job was skipped. No merge, release, package publication, `master` mutation, branch deletion, or credential change was performed.


## Exact-head documentation and showcase checkpoint — 2026-12-15 00:58 UTC

The documentation head `ca4ea5a37503260109d85fe1bb7f3f50375c92e0` completed all four exact-head validation workflows:

- [CreatorNetwork CI #49433441930](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49433441930): .NET 10 contracts/authoring/Node tests, Profiles integration, museum representation consumer, independent-process publisher/consumer through Creator Node, benchmark build, and test-result upload passed. The separate BenchmarkDotNet execution was skipped because it is manually triggered.
- [Sith Policy #49433441904](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49433441904): passed.
- [CiAi evidence #49433441880](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49433441880): pinned observer build, exact-commit onboarding, observation, report identity/schema validation, and evidence upload passed.
- [Pages artifact #49433442466](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49433442466): static showcase assembly, exact-source provenance, required-page/local-asset validation, Pages configuration, and artifact upload passed. The deploy job was skipped by the manual publication gate; no public deployment is claimed.

This remains an evidence checkpoint, not a capability expansion. CreatorProjectRevision is still a validated contract rather than a persisted/exposed Creator Node lifecycle. The Creator Node remains loopback-only and unauthenticated. The museum proof exercises one provider implementation, not independent-provider federation or export/import. The Creator Exchange Pages experience remains a browser-local prototype, not an integrated server-backed editor. No modality editor or production-safe remote project API is inferred from these checks.

The next implementation slice remains a genuine creator operation connected to a coherent project store, authorization boundary, immutable revision history, and recovery semantics. Select the first modality only after verifying its owner repository's implemented capability. CreatorNetwork coordinates; specialist audio, capture, rendering, visualization, and runtime responsibilities remain with their owning repositories.

StoryBuilder #21 handoff remains open. CreatorNetwork still requires StoryBuilder's canonical destination/route/place/scene/revision/beat assignments, authored visitor journey, and map placement. No narrative identities have been minted or destination register modified here.

No public Pages deployment, merge, release, package publication, `master` mutation, branch deletion, or credential change occurred.

## Creator project persistence and modality audit — 2026-12-15

The project-revision contract remains structural only. A new [project repository design record](CREATOR_PROJECT_REPOSITORY_DESIGN.md) now specifies the required host-owned owner scope, append-only linear revision history, compare-and-swap head advancement, idempotent commit receipts, interrupted-upload handling, and recovery validation. It explicitly forbids treating the current unauthenticated loopback Node as production authorization and defers project HTTP routes until the aggregate and recovery semantics can be implemented together. This is a design checkpoint, not a repository implementation.

Cross-repository capability inspection used the owners' current `development` branches where present:

- **Hermit:** its development contracts provide immutable text-draft/review/journal factories and a host-owned local CreatorNetwork adapter. The adapter converts an exact reviewed text revision to finalized Markdown, verifies the returned asset descriptor, and creates a private create-only channel publication through the existing Node routes. The workflow is a text-publication handoff, not a CreatorNetwork project editor or a non-destructive edit operation over a source project. Hermit's journal repository is a host adapter port; it does not supply CreatorNetwork project persistence or production authorization.
- **Visualize:** its development README and environment-scene proof document executable CPU/static-SVG visualization and scene-snapshot contracts. These are useful visual output/preview capabilities, but do not by themselves establish a general editable visual-project workflow or a CreatorNetwork-owned project editor. Rendering/visualization ownership remains with Visualize/Renderer.
- **Experiences:** its development README confirms Experience definitions, MicroBundle artifacts, and the Observatory browser manifestation. It also explicitly distinguishes the browser Sudoku board from the C# domain session and states that the Observatory is not yet the FPS Holodeck runtime. Experiences remains the authoring/composition owner; its showcase does not prove a generic CreatorNetwork editor.
- **SingularitySFX:** the inspected branch listing exposed only `master` in the returned page, and its default-branch README contains only the repository title. No executable development-branch audio authoring contract was verified. CreatorNetwork must not claim an integrated audio editor or implement DSP as a substitute.

**Decision:** no first-party modality currently passes the full first-project-edit gate: an owner-provided executable authoring operation that transforms an identified source project, returns a finalized output and exact input/output lineage, and supplies tool/version evidence. Hermit's text handoff is the closest real end-to-end creation/publication proof, but it is not that edit operation. Keep the modality selection open; next code work should begin with the host-neutral project repository port and deterministic adapter tests defined by the design record, not speculative media endpoints or duplicated specialist engines.

StoryBuilder remains the authority for Creator Exchange canonical destination, route, place/scene/revision/beat identities and authored visitor journey. No narrative identifiers or map placement were minted during this audit.

## Host-neutral project repository port — exact-head checkpoint (2026-12-15)

The project-revision work has advanced from a design-only record to a source-level repository port and deterministic contract-test adapter. The current `development` source is [`64460825c7368f5c00cfb31f89aa2a2f18f58ce9`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/64460825c7368f5c00cfb31f89aa2a2f18f58ce9).

- [`ICreatorProjectRepository`](../src/CreatorNetwork.Authoring/ICreatorProjectRepository.cs) defines create/read/commit-receipt operations over an opaque host-issued owner scope.
- The contract specifies create-only revision 1, exact-parent append, compare-and-swap head conflict, stable attempt-ID idempotency, immutable history, and explicit incomplete reads when referenced assets are unavailable.
- [Contract tests](../tests/CreatorNetwork.Contracts.Tests/CreatorProjectRepositoryContractTests.cs) cover concurrent stale writers, retry identity, owner-scope isolation, missing assets, invalid revisions, and publication-failure isolation.
- [Port documentation](CREATOR_PROJECT_REPOSITORY_PORT.md) specifies the adapter obligations, including atomic durable head/receipt persistence and fail-closed history validation.

Exact-head validation completed:
- [CreatorNetwork CI #49442287985](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49442287985): passed .NET 10 build and tests; the manual BenchmarkDotNet job was skipped.
- [Sith Policy #49442287973](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49442287973): passed.
- [Pages artifact #49442288402](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49442288402): showcase build, validation, and artifact upload passed; the separately gated deploy job was skipped.

**Capability boundary remains unchanged:** the tested adapter is in-memory. There is no durable project-store adapter, cross-process atomicity proof, crash recovery, project HTTP endpoint, or production authorization. The existing Creator Node remains unauthenticated and loopback-only. This port creates a testable persistence seam; it does not close the production trust or persistence gates in Issue #7.

The next implementation decision is still constrained by the domain review: choose a storage mechanism only when the adapter can prove durable compare-and-swap across independent processes, crash-safe revision/receipt recovery, corrupt-history rejection, and owner-scope isolation. Do not expose project routes before the aggregate and host authorization semantics are implemented together. StoryBuilder remains the owner of Creator Exchange destination and visitor-canon assignments.


## Current implementation and evidence addendum — 2026-12-15

This addendum supersedes older dated status statements in this document where they describe the project repository adapter as in-memory-only or say durable persistence has not been implemented.

At CreatorNetwork `development` head [`c820532bf71192db9b517942a30065e894857604`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/c820532bf71192db9b517942a30065e894857604):

- `FileCreatorProjectRepository` is implemented in `src/CreatorNetwork.Authoring`; it persists an owner/project aggregate containing immutable revisions and commit receipts, uses a local exclusive lock to coordinate repository instances, and atomically replaces the aggregate.
- The regression suite covers restart/adapter recreation, independent-process contention and read-back on GitHub-hosted Linux, retry/idempotency, exact-head conflicts, owner-scope isolation, corrupt-history rejection, and missing-asset reporting. These results do not establish behavior on Windows desktop filesystems, network shares, abrupt power loss, distributed hosts, or backups.
- The project repository remains a host-neutral local persistence adapter. There is no trusted production host, project HTTP API, remote project service, or browser Studio connection to it. The browser Studio's editable state remains local to the browser and its export is a demo snapshot.
- The Creator Node still binds to loopback by default, has no production authentication/authorization, and must not be exposed as a public service.
- The Creator Exchange is a repository-owned static Pages artifact. [CI #49499165752](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49499165752), [Sith Policy #49499165759](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49499165759), [CiAi evidence #49499165806](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49499165806), and [Pages artifact #49499166276](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49499166276) passed on this source head. The Pages artifact workflow's deploy job was **skipped**; this is artifact validation, not a public deployment.
- The latest Pages alignment source is [`docs/STORYBUILDER_PAGES_ALIGNMENT.md`](STORYBUILDER_PAGES_ALIGNMENT.md). StoryBuilder remains the sole authority for canonical Creator Exchange destination, route, scene, beat, map, and visitor-continuity identities. CreatorNetwork may supply its domain truth, evidence, and proposed visitor purpose, but must not mint those narrative identifiers.

The next CreatorNetwork implementation gate is not another publication endpoint or another mock Studio panel. It is a host-mediated, authenticated owner-scope boundary that can safely connect a real specialist-owned authoring operation to immutable project revisions, with observable authorization and finalized-asset tests. The specialist operation must be selected from current, verified development contracts; no editor, audio engine, renderer, capture system, or runtime should be duplicated inside CreatorNetwork.
