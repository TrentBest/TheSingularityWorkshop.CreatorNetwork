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
