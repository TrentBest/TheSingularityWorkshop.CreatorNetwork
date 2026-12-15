# Creator project repository port

**Status:** implemented host-neutral contract; no durable project-store adapter or project HTTP routes are implemented.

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

Atomicity must hold across processes/instances, not merely under an in-process lock. The interface contract does not claim that a particular storage adapter already satisfies this requirement.

## Verification

`tests/CreatorNetwork.Contracts.Tests/CreatorProjectRepositoryContractTests.cs` contains deterministic contract tests backed by a deliberately in-memory test adapter. They specify:

- create-only revision 1 and exact-parent append;
- stale concurrent-writer conflict with no duplicate head advancement;
- idempotent retry and rejection of attempt-ID reuse with different content;
- owner-scope isolation;
- explicit incomplete status when a referenced asset disappears;
- invalid revision rejection; and
- project-history preservation when a later publication operation fails.

These tests exercise the port semantics using a test adapter. They are not evidence of durable storage, cross-process atomicity, production authorization, or crash recovery.

## Next implementation gate

The next storage increment must choose an actual persistence mechanism only after it can demonstrate durable atomic compare-and-swap across independent processes, crash-safe revision/receipt recovery, corruption rejection, and owner-scope isolation. Do not add project HTTP routes or remote binding until those aggregate and authorization semantics are implemented and tested together. No database, hosted service, or public project endpoint is implied by this port.
