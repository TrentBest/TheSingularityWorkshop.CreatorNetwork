# Creator project repository port

**Status:** implemented host-neutral contract and durable local file-backed adapter with deterministic recovery/concurrency tests; no project HTTP routes, remote hosting, or production authorization are implemented.

## Purpose

The project repository is the persistence boundary for creator-owned editable work. It is separate from the publication store: a project commit preserves a complete immutable snapshot, while a publication is a separate decision to make selected finalized representations available to an audience.

## Port

Source: `src/CreatorNetwork.Authoring/ICreatorProjectRepository.cs`

- `ICreatorProjectRepository.CommitAsync` accepts one complete candidate revision, an opaque host-issued owner scope, a stable commit-attempt ID, and the expected current head.
- A null expected head is create-only and requires revision 1 with no parent. An append requires the exact current head and the immediately following revision.
- `FindCommitAsync` resolves an attempt after a lost response.
- `ReadAsync` returns immutable history or an explicit NotFound/Incomplete status. Incomplete results identify unavailable asset IDs; they do not rewrite project history.
- `ICreatorProjectAssetAvailability` is the provider-owned boundary for checking whether exact referenced assets remain available.

The owner scope is not the portable `CreatorIdentity`. The host authenticates the principal, resolves the owner scope, and authorizes every operation before calling the repository. The port itself does not authenticate, authorize, prove rights, execute tools, fetch SourceUri values, publish, or expose a network endpoint.

## Commit semantics required of adapters

1. Validate the complete candidate using `CreatorProjectRevisionValidator` and verify referenced finalized asset descriptors against the trusted provider inventory.
2. Atomically compare the expected head, append the immutable revision, advance the head, and persist the commit receipt as one durable transition.
3. Treat the commit-attempt ID as idempotency identity. Same ID plus same canonical candidate returns the original receipt; same ID plus different candidate is a conflict.
4. Return success only after durable commit. A stale writer or invalid candidate must not change history.
5. On read, validate the entire contiguous history and receipt-to-revision relationships. Corrupt history fails closed; it is never silently truncated or repaired.
6. Keep storage concurrency tokens separate from the creator-visible revision number.

The `FileCreatorProjectRepository` adapter stores one owner/project aggregate per hashed file and uses an exclusive lock file to serialize writers across repository instances sharing the same local filesystem. It validates the full history and receipt fingerprints on read, persists the revision and receipt together in one JSON aggregate, flushes the temporary file before atomic replacement, and reports missing assets without rewriting history. This is a local durable adapter—not a database, distributed lock, remote multi-host consistency guarantee, backup system, or production authorization boundary. Filesystem and deployment-specific durability still require operational validation.

## Verification

`tests/CreatorNetwork.Contracts.Tests/CreatorProjectRepositoryContractTests.cs` contains deterministic in-memory port-contract tests. `FileCreatorProjectRepositoryTests.cs` exercises persistence across adapter recreation, idempotent retry, two-instance writer contention, owner isolation, missing assets, attempt-ID misuse, and fail-closed corruption handling. They specify:

- create-only revision 1 and exact-parent append;
- stale concurrent-writer conflict with no duplicate head advancement;
- idempotent retry and rejection of attempt-ID reuse with different content;
- owner-scope isolation;
- explicit incomplete status when a referenced asset disappears;
- invalid revision rejection; and
- project-history preservation when a later publication operation fails.

The in-memory tests specify the port semantics. The file-adapter tests exercise local filesystem persistence and inter-instance lock behavior; they do not establish power-loss guarantees on every filesystem, multi-host/distributed atomicity, production authorization, backups, or a remote service.

## Next implementation gate

The local file-backed adapter now satisfies the repository's single-filesystem persistence contract within its tested environment. The next gate is not another speculative storage abstraction: it is operational validation on the intended filesystems plus independent-process contention/restart tests, followed by integration behind a trusted host that supplies authenticated owner scope and the asset-availability provider. Host-level tests must prove that callers cannot choose or spoof another owner's scope and that a project commit cannot bypass finalized-asset validation.

Do not add project HTTP routes or remote binding until the trusted host's authentication, authorization, asset-provider, recovery, and audit boundaries are implemented and tested together. No database, hosted service, or public project endpoint is implied by this port.
