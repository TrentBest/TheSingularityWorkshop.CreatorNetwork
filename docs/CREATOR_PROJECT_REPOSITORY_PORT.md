# Creator project repository port

**Status:** implemented host-neutral contract and durable local file-backed adapter with same-process and independent-process persistence, contention, retry, and recovery tests. A pinned SingularitySFX-to-local-Creator-Node-to-immutable-project-revision integration test now passes in CI; its host access policy/owner scope are fixtures only. No project HTTP routes, remote hosting, or production authorization are implemented.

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

`tests/CreatorNetwork.Contracts.Tests/CreatorProjectRepositoryContractTests.cs` contains deterministic in-memory port-contract tests. File-adapter tests exercise:

- create-only revision 1 and exact-parent append;
- persistence across adapter recreation;
- stale concurrent-writer conflict with no duplicate head advancement;
- idempotent retry after a simulated lost response and rejection of attempt-ID reuse with different content;
- owner-scope isolation;
- explicit incomplete status when a referenced asset disappears;
- invalid revision rejection and fail-closed corruption handling;
- project-history preservation when a later publication operation fails;
- competing writers using separate repository instances;
- competing writer processes against the same project head, with exactly one commit and one compare-and-swap conflict;
- a fresh reader process reopening and validating the committed contiguous history after both writer processes exit;
- termination of a separate process while it holds the exclusive lock, followed by successful lock acquisition and commit by a new writer process; and
- removal of an abandoned temporary aggregate under the exclusive writer lease while preserving the previously committed history.

The independent-process contention, fresh-reader recovery, lock-release, and orphan-temporary-file tests have been exercised on the GitHub-hosted Linux runner's local filesystem. They establish those specific behaviors in that environment. They do **not** establish Windows or other target-filesystem semantics, network-share behavior, multi-host/distributed atomicity, backup/restore, power-loss durability, or recovery when a writer is terminated during the actual temporary-file write/flush/rename sequence.

The in-memory tests specify the port semantics. The file-adapter tests exercise local filesystem persistence and the listed concurrency/recovery cases. Neither set establishes production authorization or a remote service.

### Finalized asset → project revision composition proof

`tests/CreatorNetwork.Contracts.Tests/CreatorAssetProjectLifecycleTests.cs` now composes the existing local `FileMediaStore` and `FileCreatorProjectRepository` adapters in one end-to-end test. It uploads deterministic fixture bytes, takes the finalized descriptor produced by the media store, commits a project revision referencing that exact media type/length/SHA-256, recreates both adapters to discard process-local caches, independently reads the stored bytes, recomputes their SHA-256, and reopens the project history through the repository port.

This closes a narrow local composition-test gap between asset finalization and immutable project persistence. The fixture is not output from SingularitySFX or another specialist tool; it does not establish a live CreatorNetwork editor, host authentication/authorization, a project HTTP endpoint, independent-provider interoperability, or a production asset lifecycle. The test uses a test-only owner scope and a test adapter that resolves project asset availability against the local media store.

### Specialist-owned artifact → project revision proof

`tests/CreatorNetwork.SingularitySFX.Integration.Tests/SfxToCreatorProjectRevisionTests.cs` is a separate cross-repository integration test. CI checks out the SingularitySFX source tree at [`1e91b21`](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX/commit/1e91b21f4d1d04336751e5793d92855a1092c8f48f16b5803e636f1065622d99) and asserts that exact SHA-256 Git revision before compiling or running tests. The test invokes the actual `SineToneRenderer` and `Pcm16WaveEncoder`, uploads the resulting WAV through the actual local Creator Node HTTP routes, verifies the finalized descriptor and an independent download/digest, commits the exact asset and specialist operation/version lineage through `FileCreatorProjectRepository`, and proves same-attempt idempotent replay plus project-history read-back. The revision's `CreatorEditOperation.ToolVersion` is [`0c8bed5`](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX/commit/0c8bed5172f12271bdab562d84be126913c44128d6ab0ca6fa625b2ba9688e21), the implementation commit recorded by the integration test; `1e91b21` is the later pinned checkout revision that includes the same implementation plus subsequent SFX documentation/CI metadata.

The test replaces the Node access policy with a test-only policy and supplies a test-only owner scope. It proves the real specialist/media/revision composition, not creator authentication, production authorization, a trusted remote host, or a connected browser editor.

To reproduce locally, check out SingularitySFX at the pinned commit into `dependencies/TheSingularityWorkshop.SingularitySFX` so the integration project's default `SingularitySfxProjectPath` resolves, then run:

```bash
dotnet test dependencies/TheSingularityWorkshop.SingularitySFX/tests/SingularitySFX.Core.Tests/SingularitySFX.Core.Tests.csproj --configuration Release -p:EnableSourceControlManagerQueries=false -p:PublishRepositoryUrl=false
dotnet test tests/CreatorNetwork.SingularitySFX.Integration.Tests/CreatorNetwork.SingularitySFX.Integration.Tests.csproj --configuration Release -p:EnableSourceControlManagerQueries=false -p:PublishRepositoryUrl=false
```

The CI workflow checks out the SFX `development` branch using its SHA-256 Git object format and then asserts the exact pinned commit before running either test project. The SourceLink metadata switches apply only to these cross-repository test invocations; the explicit Git revision assertion is the source identity evidence.

## Independent-provider migration probe

The first separate-provider migration probe now lives in `tests/CreatorNetwork.Contracts.Tests/PortableProviderMigrationTests.cs`. It publishes a manifest and finalized media through the loopback Creator Node, then imports the manifest and verified bytes into a deliberately separate test-only archive provider. The destination uses only the portable contract types and verified byte stream; it does not reuse Creator Node's publication/media stores or disk layout. A fresh destination instance reopens the manifest and independently verifies content identity, length, SHA-256, rights declaration identity, and provenance identity.

See [Portable Provider Migration](PORTABLE_PROVIDER_MIGRATION.md) for the exact proof boundary. This closes an independent-provider *test probe* gap; it does not yet satisfy the complete portable export/import product contract. A reusable versioned export inventory, import receipt, creator-authorized transfer workflow, third-party provider implementation, and source-unavailable destination-serving test remain outstanding.

## Remaining implementation gate

The next work is not another speculative storage abstraction or a premature project HTTP route. It is:

1. Test interruption at the actual temporary-file write, flush, and atomic-replacement boundaries, without corrupting or silently rewriting the last committed history.
2. Validate the adapter on the intended Windows desktop/deployment filesystems before making stronger durability claims.
3. Integrate the repository behind a trusted host that authenticates the caller, resolves an opaque owner scope, authorizes each project action, and supplies finalized-asset availability.
4. Add host-level tests proving callers cannot choose or spoof another owner's scope and cannot commit references to unavailable or unfinalized assets.
5. Replace the integration test's fixture policy/owner scope with a trusted host that authenticates the creator, resolves and protects the opaque owner scope, authorizes the specialist operation, and supplies audited capability/resource/budget/cancellation boundaries.

The browser Creator Studio remains a localStorage-backed prototype and is not connected to this repository port. The local Creator Node remains loopback-only and unauthenticated. Do not add project HTTP routes or remote binding until the trusted host's authentication, authorization, asset-provider, recovery, and audit boundaries are implemented and tested together.

No database, hosted service, production trust claim, or public project endpoint is implied by this port.
