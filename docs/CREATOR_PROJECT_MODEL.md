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

The contract and structural validator are implemented with focused tests for a multimodal source-to-output lineage, immutable collection snapshots, dangling references, duplicate identities, invalid, missing, and non-adjacent parent revisions, and null input. A host-neutral [project repository port](CREATOR_PROJECT_REPOSITORY_PORT.md) now defines owner-scoped create/append, compare-and-swap, idempotent commit receipts, history reads, and explicit missing-asset status; deterministic tests use an in-memory test adapter. No durable project-store adapter, crash-recovery proof, project HTTP route, project editor, or export/import workflow is implemented. Do not describe the full creator studio as implemented on the strength of these contracts alone.

## Next vertical slice

1. A trusted host creates an initial project revision referencing a source asset.
2. A first-party editing capability produces a new finalized asset and declares exact input/output lineage.
3. A new immutable project revision references both source and output plus the operation record.
4. A consumer validates and displays the project revision without needing the originating editor.
5. Tests prove source preservation, output integrity, revision advancement, and graceful handling of a missing tool or asset.

The first real modality should be selected from verified Workshop capabilities, not assumed from this generic contract.
