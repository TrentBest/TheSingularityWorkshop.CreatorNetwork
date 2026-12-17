# Creator project revision contract

**Schema:** `creator-network.project-revision/1`  
**Source:** `src/CreatorNetwork.Contracts/CreatorProjectRevision.cs`  
**Validation:** `src/CreatorNetwork.Contracts/CreatorProjectRevisionValidator.cs`  
**Tests:** `tests/CreatorNetwork.Contracts.Tests/CreatorProjectRevisionTests.cs`

## Purpose

A CreatorNetwork project is the editable logical work; a publication is the creator's statement that selected finalized representations are available to an audience. They are different lifecycles.

The first project-revision contract is modality-neutral. It does not encode video, audio, image, text, or interactive media as privileged project types. It references exact assets through the existing `ContentReference` abstraction and records declared transformations through `CreatorEditOperation`.

## Model

- **Project ID:** stable logical identity across immutable revisions and provider migration.
- **Creator:** identity assertion associated with the snapshot; the trusted host still verifies identity and authority.
- **Revision / parent revision:** positive revision number; revision 1 has no parent, and every later revision must identify exactly the immediately preceding revision.
- **Assets:** source, intermediate, and finalized asset references present in the immutable snapshot.
- **Operations:** ordered declarations with operation identity/kind, actor, UTC time, exact input/output asset IDs, tool capability ID, and optional tool version.

Constructors snapshot caller-owned lists. The validator checks required identity/title/schema, revision lineage, UTC timestamps, unique asset and operation identities, non-empty outputs, and that every operation input/output references an asset in the same snapshot.

## What validation means

An empty validation result means the snapshot is structurally coherent. It does **not** prove that:
- the named actor or tool is authentic;
- the operation actually executed or produced the claimed output;
- the creator owns the source material or has rights to transform/publish it;
- an asset is reachable, safe to parse, or authorized for the current audience;
- the project can be deterministically rebuilt without the exact tool, version, inputs, and runtime environment.

The project contract is not an editor, timeline engine, codec, renderer, execution engine, or storage provider. It is the portable project/revision/lineage vocabulary needed for CreatorNetwork to integrate first-party modality editors without coupling the project identity to one tool or third-party platform.

## Current implementation boundary

The contract and structural validator are implemented with focused tests for multimodal source-to-output lineage, immutable collection snapshots, dangling references, duplicate identities, invalid or non-adjacent parent revisions, and null input. The host-neutral [project repository port](CREATOR_PROJECT_REPOSITORY_PORT.md) defines owner-scoped create/append, exact-head compare-and-swap, idempotent commit receipts, history reads, and explicit missing-asset status. `FileCreatorProjectRepository` now provides durable local filesystem persistence: one hashed owner/project aggregate contains immutable revisions and commit receipts, an exclusive lock file serializes writers sharing the filesystem, and atomic replacement publishes the aggregate. Tests cover adapter recreation/replay, competing repository instances, owner isolation, missing assets, attempt-ID misuse, and corruption rejection. This does not establish power-loss guarantees on every target filesystem, multi-host consistency, backups, a trusted host, project HTTP routes, a connected editor, or export/import. Do not describe the full creator studio as implemented on the strength of these contracts alone. A separate [SFX-to-project-revision integration test](../tests/CreatorNetwork.SingularitySFX.Integration.Tests/SfxToCreatorProjectRevisionTests.cs) now exercises the real pinned SingularitySFX renderer/encoder, actual local Creator Node asset upload and verified read-back, and immutable project commit with exact tool/version lineage and idempotent replay. The integration uses test-only host authorization and owner scope; it does not authenticate a real creator or connect the browser Studio.

## Next vertical slice

The first specialist artifact → asset → immutable project revision path is now exercised by the SFX integration test described above. The next slice is to make the same path a trusted creator workflow:

1. Integrate the repository behind a trusted host that supplies authenticated owner scope and a finalized-asset availability provider; the repository must never derive authority from portable creator metadata.
2. Add host-level tests proving unauthorized callers cannot select another owner scope and that missing assets remain visible as incomplete history.
3. Authorize the specialist operation and its source/output resources, then preserve the exact tool/version and asset lineage through the existing revision commit.
4. Connect the browser Studio to the trusted host without treating localStorage or creator metadata as authority.
5. Validate the local file adapter on the actual intended desktop/deployment filesystems, including independent-process contention, restart/recovery, and the documented durability boundary.
6. Prove a separate consumer can inspect the committed specialist revision without the originating editor.

The first real modality should be selected from verified Workshop capabilities, not assumed from this generic contract.
