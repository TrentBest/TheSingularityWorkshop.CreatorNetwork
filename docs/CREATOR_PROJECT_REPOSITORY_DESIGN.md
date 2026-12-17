# Creator project repository — persistence and recovery design

**Status:** design decision record plus implemented host-neutral repository port, deterministic in-memory contract adapter, and durable local file-backed adapter. No project HTTP endpoint, remote hosting, distributed consistency, backup service, or production authorization is claimed.

**Related contracts:** [project revision model](CREATOR_PROJECT_MODEL.md), `CreatorProjectRevision`, `CreatorProjectRevisionValidator`, the existing publication/media stores, and the [domain review](DOMAIN_REVIEW.md).

## 1. Why a separate project store is required

A project is the creator's editable logical work. A project revision is an immutable snapshot of that work and its declared asset/operation lineage. A publication is a separate creator-controlled statement that selected finalized representations are available under a publication policy.

Do not use the publication store as an editable-project database. Do not treat a media asset upload as a project commit. Do not add project routes to Creator Node until the aggregate, authorization, immutable-history, and recovery contracts can be implemented and tested together.

The existing project revision DTO is a structural contract, not persistence. Its creator field is an assertion and is not an authenticated owner key. Its operation records are declared lineage and do not prove that a tool actually ran.

## 2. Ownership and trust boundaries

| Concern | Owner |
|---|---|
| Project identity, revision snapshots, source inventory, declared edit lineage | CreatorNetwork project domain |
| Authenticated principal and project-owner scope | Trusted host / identity adapter |
| Authorization to create, read, revise, export, or delete a project | Host-owned policy boundary |
| Source acquisition and device permissions | UserIO / host adapters |
| Editing semantics and finalized outputs | Registered first-party capability and its specialist owner |
| Story, scene, beat, chronology and canonical narrative IDs | StoryBuilder |
| Experience definition and composition | Experiences |
| Audio authoring and processing | SingularitySFX |
| Rendering / visualization | Renderer / Visualize |
| Immutable MicroBundle artifact retrieval | MicroBundleRepository |
| General workflow execution and cancellation | FSM_Execution where integrated |
| Runtime capability composition | FSM_COS |

A profile URI, creator label, project ID, asset ID, digest, or visibility field is not authentication or authorization. A repository adapter must never infer an owner from caller-controlled project metadata.

## 3. Aggregate and immutable history

The logical aggregate is:

- stable `ProjectId`;
- host-issued, opaque owner scope stored outside the portable creator assertion;
- current head revision number and revision identity;
- append-only, validated `CreatorProjectRevision` snapshots;
- commit receipts sufficient to resolve retries after an interrupted response.

The current revision contract is linear: revision 1 has no parent; revision N identifies exactly revision N-1. Keep that invariant until a deliberate schema/version change introduces branching. Do not silently reinterpret the current parent field as a merge graph.

A successful commit appends one complete snapshot and advances the head exactly once. Historical snapshots are immutable and remain addressable by project ID plus revision. A failed or stale commit must not partially advance the head.

Storage revision / concurrency tokens are repository metadata, not content revision numbers. Keep them distinct.

## 4. Commit protocol

The intended host-mediated sequence is:

1. **Authorize intent.** The host authenticates the principal, resolves the opaque owner scope, and authorizes the requested project action before repository access.
2. **Finalize inputs.** Source/capture adapters and editing tools return finalized asset descriptors. CreatorNetwork does not perform capture, editing, encoding, or rendering itself.
3. **Verify assets.** The host/provider verifies bounded bytes, declared length, digest, media type, and immutable asset identity. A digest proves byte equality only.
4. **Build candidate.** Construct the complete next `CreatorProjectRevision`, with exact immediate parent, source/intermediate/final assets, and declared operation lineage.
5. **Validate candidate.** Run the canonical structural validator and validate every referenced asset against the provider's immutable descriptor inventory. Tool/actor authenticity and rights review remain separate trust decisions.
6. **Commit with compare-and-swap.** Append the revision only if the expected current head matches. Atomically persist the immutable revision, new head, and commit receipt as one aggregate transition.
7. **Return durable receipt.** Return the committed revision identity and new head token only after durable commit. The host can then create a separate publication through the publication contract if explicitly authorized.

The repository must not call arbitrary tools, fetch arbitrary source URIs, grant rights, publish, or execute project content.

## 5. Idempotency and interrupted work

The host must supply a stable commit-attempt identity for each logical commit. Persist its receipt with the aggregate transition.

- Repeating the same attempt identity with the same canonical candidate returns the original receipt; it does not append another revision.
- Reusing an attempt identity with different candidate content is a conflict.
- A stale expected head is a conflict; the caller must reload and deliberately reconcile rather than silently rebase.
- If the client loses the response after durable commit, it can query/retry by attempt identity and discover whether the commit succeeded.
- If asset finalization succeeds but project commit does not, the assets remain unreferenced/orphan candidates. They must not appear as a project revision. Cleanup is a separate retention/garbage-collection policy and must account for concurrent pending commits.
- If project commit succeeds but a later publication fails, the project revision remains valid and unpublished. Publication failure must not roll back or mutate project history.

The current DTO does not carry a commit-attempt identity. The repository envelope/receipt contract must define it without changing the portable project-revision schema merely to solve storage retry semantics.

## 6. Recovery and integrity

On load, the repository must:

- resolve only within the authenticated owner scope supplied by the host;
- validate the stored aggregate envelope and project key;
- rebuild every revision through the canonical project-revision validator;
- verify that the revision sequence is contiguous and each parent is the exact prior revision;
- verify that the recorded head points to the final committed revision;
- verify commit receipts are unique and refer to the revision they claim;
- distinguish missing/corrupt asset bytes from a structurally valid project snapshot;
- fail closed on an invalid aggregate rather than silently skipping or rewriting history.

Asset availability is independently checked at use/export time. A valid project record with a missing provider asset must be reported as incomplete; it must not be rewritten to pretend the asset never existed.

A recovery tool may produce a diagnostic report or restore from a verified backup, but it must not invent revisions, change creator assertions, or rewrite history in place.

## 7. Authorization model

The repository is not the authentication system. Its public host-facing boundary must require an already-resolved owner scope and a host authorization decision for each operation.

Minimum policy distinctions:

- create project;
- read project and historical revisions;
- append revision;
- export project and assets;
- request deletion / retention disposition.

Deletion must not be implemented as mutation of immutable historical revisions. If legal or policy requirements later require erasure, define a separate tombstone/retention process, replica scope, backup treatment, and audit semantics. Do not promise erasure from copies outside provider control.

The existing loopback-only Creator Node's development access policy is not a substitute for owner-scoped authorization. No remote project route is permitted by this design.

## 8. First implementation boundary

**Checkpoint — 2026-12-15:** `FileCreatorProjectRepository` now persists each owner/project aggregate as one atomically replaced JSON document. An exclusive lock file serializes writers across repository instances sharing the local filesystem; revision snapshots and idempotency receipts are committed together. Reads validate the full linear history, receipt-to-revision identity, and candidate fingerprints. Asset availability is checked independently, and missing assets return Incomplete without rewriting history. The adapter requires an injected `ICreatorProjectAssetAvailability` provider and never derives owner scope from creator metadata.

The file-adapter regression suite now exercises:

- create-only initial revision;
- append-only exact-parent revision;
- compare-and-swap conflict between concurrent writers;
- idempotent retry after a simulated lost response;
- no duplicate append when the same attempt is retried;
- owner-scope isolation;
- rejection of malformed/corrupt aggregate envelopes and broken history;
- explicit incomplete status for missing referenced assets;
- project history remains unchanged when publication subsequently fails.

The file adapter's lock is local-filesystem coordination: it is not a distributed lock or multi-host consensus mechanism. Its atomic replacement and flush behavior must be validated on the actual deployment filesystem before stronger durability claims. The adapter is not yet wired to a trusted host, Creator Node HTTP route, or production authorization policy.

See [Creator Project Repository Port](CREATOR_PROJECT_REPOSITORY_PORT.md) for the implemented host-neutral API and its test-only adapter boundary.

## 9. Modality selection gate

Do not select an editor by the richness of a Pages mockup or by a planned specialist roadmap. Before the first project edit vertical slice, inspect the current `development` contracts and executable tests of the proposed capability owner.

Current cross-repository evidence supports a narrow Hermit text-draft → host-reviewed Markdown asset → existing Creator Node publication path. That proves a private local text publication handoff; it does not yet prove a CreatorNetwork project editor, an edit operation over a source project, or a persisted project revision.

Visualize has executable CPU/static-SVG visualization proofs, but those are not by themselves an editable visual-project workflow. Experiences owns Experience authoring/composition; its browser showcase does not automatically prove a generic CreatorNetwork editor. SingularitySFX `development` now exposes a tested offline mono float32 `SineToneRenderer` and PCM16 WAV encoder. CreatorNetwork's [SFX-to-project-revision integration test](../tests/CreatorNetwork.SingularitySFX.Integration.Tests/SfxToCreatorProjectRevisionTests.cs) pins that source, invokes the real operation, uploads and verifies the WAV through the local Creator Node, and commits immutable asset/tool lineage. This is a narrow test-host proof, not a DAW, playback device, authenticated creator session, or production trusted-host integration.

The first modality's test-level source-to-finalized-output integration is now proven with SingularitySFX checked out at exact source-tree revision `1e91b21`; the immutable operation record separately identifies implementation revision `0c8bed5` as its `ToolVersion`. Exact-head CreatorNetwork CI run [49963465880](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49963465880) passed the 26 specialist tests and the new CreatorNetwork integration test. The next proof is not another modality selection: it is a trusted host that authenticates the creator, protects the opaque owner scope, authorizes the operation/resources, and invokes the same verified artifact-to-revision path. CreatorNetwork owns the project/revision integration, not the specialist's editor engine.

## 10. Explicit non-goals of this design

This document does not implement or authorize:

- project HTTP endpoints or remote Creator Node binding;
- production identity, authentication, authorization, private-audience enforcement, or multi-tenant hosting;
- database selection, backup service, retention policy, or production garbage collection;
- a text, image, audio, video, 3D, or Experience editor;
- media capture, rendering, transcoding, DSP, playback, or execution;
- independent-provider federation or full project export/import;
- public discovery, monetization, payment, or creator payouts.

These are separate implementation and governance gates, not features implied by a design document.
