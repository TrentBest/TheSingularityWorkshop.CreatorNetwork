![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# Security and Trust

Creator-owned publishing changes who can make decisions, but it does not eliminate abuse or operational risk. Trust boundaries must be explicit before the system is used for real creators or audiences.

## Identity and publication authenticity

A stable identifier and a verified publication are different things. The system must define how a creator proves control of an identity, how publication updates are authorized, how keys can be rotated or recovered, and how clients detect stale or conflicting records. A content hash verifies byte identity; it does not prove who created content or who has rights to distribute it.

## Privacy and audience relationships

Subscriptions, viewing history, drafts, private publications, and moderation reports may reveal sensitive information. Minimize collection, avoid public-by-default assumptions for private data, and document what each provider can observe. Exporting a social graph must not silently expose relationships without user consent.

## Content rights and attribution

A publication may carry attribution and rights declarations, but metadata is not legal enforcement. Provenance records describe asserted origin, inputs, actors, transformations, and exact output artifacts; they do not prove that an asserted originator owns the work or that a derivative is licensed. Represent unknown and disputed originator claims explicitly. Hosts and clients need clear behavior for disputed ownership, takedown requests, licensed reuse, and unavailable content. Migration tooling must not imply that an asset may be copied merely because it can be downloaded.

Rights must be scoped to individual resources and actions. A venue/layout grant does not automatically authorize reuse of every work displayed within it. A source-approved alternate representation is a distinct artifact with its own provenance and rights scope. A consumer must not transform a restricted source as a workaround. See [Provenance and Rights-Aware Representations](PROVENANCE_AND_REPRESENTATIONS.md).

## Moderation and abuse response

Independent providers may set different policies, but interoperability still needs mechanisms for reporting abuse, blocking identities, and conveying provider decisions. There should not be a single mandatory global moderator, nor should decentralization be presented as the absence of accountability.

## Availability and integrity

Creators need to understand the difference between a reference and an available asset. Production deployments need backups, recovery, TLS, access control, monitoring, and a plan for compromised credentials or signing keys. Replication improves availability only when replicas are maintained and permitted to hold the content.

## Enforced host authorization seam

The local Node routes delegate every publication read/write and asset-byte read/write to the host-provided `ICreatorNetworkAccessPolicy`. The policy receives the current `HttpContext` and the requested publication or asset identity, allowing a trusted host to evaluate its authenticated principal, audience, ownership mapping, and provider policy at the serving boundary.

The built-in `LoopbackDevelopmentAccessPolicy` is deliberately limited to loopback connections. It is a local-development convenience, not identity-based authentication, not a private-publication guarantee, and not suitable for network exposure or real private data. A production host must replace it with an implementation that authenticates and authorizes each operation. For requests that reach the policy, denied writes return 403 and denied reads return 404 to avoid disclosing whether the requested publication or asset exists. There is an important ordering detail in the current channel PUT route: route/body identifier mismatch and structural publication validation happen before `CanWritePublicationAsync`, so malformed or mismatched requests can receive 400 without invoking the host policy. The current interface has no separate pre-validation authentication hook; a production host must explicitly decide whether that is acceptable or introduce an authentication boundary ahead of validation.

The authorization policy is invoked before publication or asset reads reach the stores and before upload bodies are ingested. Range and conditional asset reads pass through the same asset-read decision before any descriptor, ETag, or bytes are returned. A host must not treat Profiles disclosure, a creator ID, or the publication's visibility string as a substitute for this decision.

Placement-bound media delivery has an additional, independent requester-identity boundary. The route requires all three host services: `IMediaPlacementAuthority`, `ITrustedMediaPlacementIdentityResolver`, and `IMediaPlacementUsageEvidenceSink`. If any is absent, it returns `503 placement.host_services_unavailable` before recording evidence or delivering bytes. The resolver must derive its actor identifier from the host's already-authenticated principal/session and a host-controlled identity mapping; it must not trust the placement request body, query parameters, caller-supplied identity headers, Profiles display data, or model output. The resolved actor must exactly match `MediaPlacementRequest.RequesterActorId`; otherwise delivery is denied with 403. The identity resolver is deliberately an interface, not a built-in authentication provider. Hosts register their implementation together with the access policy and placement authority through `AddCreatorNetworkHostAuthorization<TAccessPolicy, TPlacementAuthority, TPlacementIdentityResolver>()`. The local standalone Node does not register this resolver, so it cannot serve placement-bound media and fails closed. The integration test `PlacementDelivery_FailsClosedWhenTrustedRequesterIdentityResolverIsMissing` verifies the missing-service behavior and that no usage evidence is recorded. No production authentication/session adapter is currently implemented in this repository; a host must supply and security-review that adapter before enabling this route.


## Security review before production

Review identity proof and recovery; authorization of publication updates; access control at private origins; secret storage and key rotation; untrusted media and metadata parsing; denial-of-service risks; rights and takedown handling; privacy of subscription and analytics data; export/import validation; and dependency/build supply-chain controls.

This document states required design concerns; it does not certify the current repository as production-secure.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>



## Local publication-to-asset binding (2026-12-08)

For channel PUT, the route/body identifier and structural publication contract are validated first. The host's `CanWritePublicationAsync` policy then runs. Only after that decision allows the write does `PublicationAssetBindingValidator` resolve references that have no explicit `SourceUri` against finalized local `FileMediaStore` descriptors. A local reference must supply and exactly match the descriptor's media type, byte length, and SHA-256. Missing or mismatched assets are rejected before conditional-write persistence. This ordering prevents a denied caller from using binding errors to probe local asset existence.

An explicit `SourceUri` is treated only as an external location hint and is not fetched by the local binding validator. Do not interpret it as identity, integrity, authorization, or permission to import. Remote resolution requires a separate policy for allowed origins/schemes, DNS and redirect validation, private-network blocking, credential isolation, size/time limits, content validation, and origin authorization.

The binding check proves that the publication references the exact finalized bytes currently known to this local provider. It does not prove authorship, ownership, licensing, safety to execute, or permission to redistribute. The Node remains loopback-only and its development policy is not a production security boundary.



## Immutable publication revision reads

Historical publication reads use `GET /v1/channels/{publicationId}/revisions/{revision}`. The route calls the same host-provided `CanReadPublicationAsync` decision before reading the revision store or returning an ETag/body. A host that has different rules for historical disclosure, legal holds, deleted content, or audience changes must implement that distinction in its policy or extend the policy contract before production use. The local prototype does not infer authorization from a revision number or from the fact that a snapshot exists.

The revision store writes immutable snapshots before atomically replacing the current manifest pointer. This protects accepted local history from ordinary subsequent updates, but it is not a tamper-evident audit log, distributed transaction, backup strategy, or retention/legal-hold system. Writes remain serialized only within one process.


## Actor authority and lifecycle disposition — 2026-12-16

The following matrix separates domain responsibility from what the current code actually enforces. A role name or declaration is not an authorization grant.

| Actor | Authority / responsibility | Current CreatorNetwork boundary |
|---|---|---|
| Creator / uploader | Initiates a draft, selects what to finalize, supplies declarations, and requests publication or withdrawal. | Project/revision and publication contracts exist. The browser Studio remains localStorage-backed; no authenticated creator session is connected to it. |
| Identity / persona owner | Controls the identity or persona represented by a publication and any trusted identity links. | Profiles adapter maps identity data into publication identity. Profiles projection is not authentication or authorization; proof of identity control remains host-owned. |
| Specialist authoring tool | Owns creation semantics and the provenance of its generated output. | SingularitySFX owns offline signal generation and PCM16 encoding. CreatorNetwork accepts finalized media descriptors; no trusted host currently invokes SFX and binds its operation record to a project revision. |
| Publisher | Submits a publication revision and declares its intended audience, rights, and provenance. | Channel manifest, structural evidence validation, immutable publication revisions, and local asset binding are implemented. The declaration remains asserted metadata. |
| Viewer / consumer | Requests a publication or finalized asset under a chosen audience context. | HTTP read routes delegate to ICreatorNetworkAccessPolicy; the built-in policy is loopback-only and does not authenticate an identity or enforce private audiences. |
| Host / operator | Authenticates the principal, resolves opaque owner scope, authorizes each action, applies audience/provider policy, and operates the service. | ICreatorNetworkAccessPolicy is an injectable route-level authorization seam. The local default is development-only. There is no production host/authentication implementation in this repository. |
| Storage provider | Persists bytes and descriptors, enforces storage limits, and supplies stable reads. | FileMediaStore streams bounded uploads, hashes while writing, finalizes bytes plus descriptor, and serves descriptor/byte reads. It is a local file adapter, not a distributed or backed-up service. |
| Discovery provider | Indexes publication references and exposes explainable ordering/source information. | Current browser feed and Resource Observatory are illustrative fixtures. No live federation or production discovery provider is implemented. |
| Moderator / rightsholder | Submits reports or disputes and participates in provider-specific takedown/appeal processes. | No report/dispute/takedown or appeal workflow is implemented. Rights-holder fields and declarations are assertions, not verified authority. |
| Importing destination | Decides whether it may fetch, retain, transform, or republish an external resource. | External SourceUri is an untrusted location hint and is not fetched by the local binding validator. No general remote importer or cross-provider authorization workflow is implemented. |

### Lifecycle states and current implementation

| State / artifact | Meaning | Current status |
|---|---|---|
| Draft project | Mutable creator workspace before an immutable revision is committed. | Browser-local draft/export prototype; not connected to ICreatorProjectRepository. |
| Finalized media asset | Immutable byte sequence with media type, length, and SHA-256 descriptor. | Local FileMediaStore implemented and tested; no production host, quotas per authenticated identity, or distributed storage. |
| Creator project revision | Immutable snapshot of project content and referenced assets, scoped to an opaque owner key. | Contract, validator, port, and local file adapter implemented; host must authenticate and resolve owner scope. |
| Publication revision | Immutable channel-manifest snapshot with typed resources and optional rights/provenance/representation evidence. | Implemented through the local Node and exercised by independent publisher/consumer samples; still loopback-only. |
| Derived representation | A distinct output with its own source lineage and resource/action rights scope. | Contract/evaluator and museum sample exist; general transformation pipeline and rights-change invalidation are not implemented. |
| Live session / capture | Device-backed recording, preview, editing, or collaboration session. | Not a CreatorNetwork responsibility; UserIO and the host own acquisition/device lifecycle. CreatorNetwork has no live capture or DAW session. |

### Minimal trust-sensitive flow

```text
Specialist tool -> finalized bytes + operation provenance
                 -> trusted host authenticates creator
                 -> host authorizes owner scope and asset registration
                 -> asset provider stores bytes + descriptor
                 -> project repository commits immutable revision
                 -> independent reader reopens revision and asset
                 -> digest and lineage are checked again
                 -> optional publication revision references the finalized asset
                 -> viewer access is decided by the serving host
```

Only portions of this flow are currently implemented. The local media-store/project-repository composition test uses deterministic fixture bytes and a test-only owner scope; it does not authenticate a creator, invoke a specialist tool, or prove a production authorization decision.

### Explicit open decisions

- Define report, dispute, takedown, counter-notice/appeal, retention, and replica/cache invalidation behavior before public hosting.
- Select and validate a host authentication and owner-scope mapping contract; do not assume Profiles supplies authentication.
- Define remote-origin import controls before any importer follows SourceUri.
- Evaluate provider-neutral standards and threat mitigations before introducing federation or new protocol surfaces.
- Obtain qualified legal review for unresolved rights and notice-process questions; this document makes no legal conclusion.

This matrix is a domain boundary and implementation inventory, not a security certification. Issue #7 remains open until the remaining discovery and review deliverables are accepted.


## Loopback development-policy regression tests — 2026-12-16

`tests/CreatorNetwork.Contracts.Tests/LoopbackDevelopmentAccessPolicyTests.cs` locks down all four built-in `LoopbackDevelopmentAccessPolicy` decisions: publication read/write and asset read/write.

- IPv4 and IPv6 loopback peer addresses are accepted by the local development policy.
- IPv4 and IPv6 non-loopback peer addresses are rejected.
- Missing peer address is rejected.
- Client-supplied `X-Forwarded-For` and `Forwarded` headers cannot turn a remote transport peer into a loopback peer.

These tests protect the current development-only boundary; they do not make the policy suitable for network exposure. A production reverse-proxy/host integration must explicitly establish trusted proxy handling, authenticate the principal, and authorize the resource and owner scope. Do not enable forwarded-header trust by simply broadening this policy.


## Creator-authorized placement usage history

The Node exposes a publication-scoped usage-history read at `GET /v1/channels/{publicationId}/usage`. It is not a general analytics endpoint and must not be treated as public publication metadata.

- The route first applies the host's publication-read policy, resolves the current stored publication, and then requires both an `IMediaPlacementUsageEvidenceReader` and a separately registered `ICreatorMediaPlacementUsageHistoryAuthority`.
- The dedicated authority receives the current `HttpContext`, the creator actor ID persisted in the publication, and the publication ID. A production host must resolve the authenticated caller from trusted authentication state and prove that the caller controls the publication's creator identity. A creator ID supplied by the caller, publication visibility, or generic permission to read a publication is not sufficient.
- If the reader or creator-ownership authority is not registered, the route fails closed with `503`. If the dedicated authority denies access, the route returns `404` and does not read the usage journal.
- Evidence is filtered to the requested publication before pagination, ordered newest-first, and returned with bounded page/page-size inputs. The response is marked `Cache-Control: private, no-store`.
- `AddCreatorNetworkFileUsageEvidence(dataDirectory)` registers the local append-only JSONL journal as both writer and reader. It persists across process restarts, but it is a single-process local journal—not tamper-evident, distributed, backed up, or a retention/legal-hold system. The host remains responsible for protecting, backing up, exporting, and retaining records.

The endpoint and authority seam are implemented and covered by integration tests. The repository still has no production host authentication/ownership implementation and no authenticated creator session in the browser Studio. Do not describe the endpoint as a production-ready creator dashboard or claim that creator ownership is verified until a real host supplies and tests the authority implementation.


## Creator-declared placement allowlists

A resource-scoped `RightsDeclaration` can optionally narrow in-world placement to exact host IDs, experience IDs, and placement kinds. These are creator-declared allowlists, compared as opaque ordinal identifiers by `MediaPlacementAuthorizationEvaluator`; they do not replace the trusted host's independent requester and rights-holder authority checks.

- A non-empty allowlist permits only the exact listed identifiers.
- An empty allowlist adds no restriction for that dimension; it is not evidence that the host or experience is trusted.
- A placement request still pins the publication revision, resource version, and content digest. The Node rejects a stale revision after the creator publishes a replacement or withdrawn grant.
- The creator can demonstrate withdrawal by publishing a new immutable publication revision with the declaration marked `Withdrawn`; the prior revision remains historical but cannot be used for new placement delivery.
- The local proof covers deterministic contract evaluation and loopback Node delivery only. It does not establish production identity, legal rights, remote-host authorization, or guaranteed erasure of cached/exported copies.
