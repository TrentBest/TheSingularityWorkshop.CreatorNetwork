![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# Development Guide

CreatorNetwork starts with contracts and a proving slice. Keep the portable contract layer independent of provider-specific SDKs, and keep end-to-end behavior testable without cloud credentials.

## Working principles

- Keep the portable contract layer free of provider-specific SDKs.
- Define stable identifiers and versioning before building multiple services around them.
- Keep identity, publication, storage, discovery, media delivery, and presentation separate.
- Prefer existing protocols after a documented fit assessment over inventing a replacement.
- Keep examples runnable without cloud credentials.
- Test export/import and cross-origin consumption as first-class behavior.
- Test media portability separately from metadata portability.
- Do not claim a capability is implemented until code and tests demonstrate it.
- Treat performance as a product requirement: measure throughput, allocations, and end-to-end latency on stable workloads.
- Accept extra complexity when repeatable measurements demonstrate a material gain and the operational trade-off is documented.

## Current implementation

- `src/CreatorNetwork.Contracts`: provider-neutral .NET Standard 2.0 models and validation.
- `src/CreatorNetwork.Node`: .NET 10 loopback-only prototype with file-backed publication metadata, bounded streaming media ingest, SHA-256 verification, descriptor persistence, and range-enabled asset delivery. It remains unauthenticated and development-only.
- `src/CreatorNetwork.Authoring`: .NET 10 host-neutral Creator Node client for streaming an already-recorded asset, deriving a portable content reference from the finalized descriptor, and publishing a validated manifest only through a separate explicit call. It does not implement capture or permission prompts.
- `src/CreatorNetwork.Profiles`: .NET 10 source-integrated publication adapter; requires a local Profiles development checkout. It checks the authenticated-principal flag, validates the audience ID, and delegates trusted persona resolution/disclosure to a host-owned resolver. It is not itself an authentication provider or authorization enforcement layer.
- `tests/CreatorNetwork.Contracts.Tests`: contract validation, evidence-bearing publication history/persistence, provenance graph, media asset ingest/integrity/storage, and authoring-client regression tests.
- `tests/CreatorNetwork.Profiles.Tests`: focused projection and publication-boundary tests, exercised by the source-integrated CI workflow against the Profiles development source checkout.
- `PublicationEvidenceValidator`: validates optional rights declarations, provenance records, and representation offers as part of the existing publication acceptance path; legacy publications without these optional collections remain compatible.
- `CreatorProjectRevision` / `CreatorEditOperation`: first modality-neutral immutable project-revision contract, with source/finalized asset references and declared edit lineage. `CreatorProjectRevisionValidator` checks structural consistency and exact in-snapshot input/output references. This is a portable contract only—not a project editor, execution proof, Node persistence/API, or complete studio. See [Creator Project Model](CREATOR_PROJECT_MODEL.md).

**Exact-head evidence checkpoint:** CreatorNetwork `development` at [`e3ec939`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/e3ec939177ac4ea4c62337dadd0b1663a4e5888c) passed [CI run 49214933776](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49214933776), including contract/authoring/Node tests, Profiles integration, museum representation consumer, independent museum publisher/consumer through the Creator Node, and benchmark build. The manual BenchmarkDotNet execution was skipped. The separate Pages publication workflow is queued and remains behind its manual deployment gate; no public deployment is claimed. CiAi and Sith Policy exact-head evaluations were still queued/pending at this checkpoint.
- `benchmarks/CreatorNetwork.Benchmarks`: named BenchmarkDotNet validation workloads.

The Node is a development prototype. It has no authentication or production privacy enforcement and must not be exposed to a network.

## HTTP and REST ownership

Read [HTTP and REST Ownership Map](HTTP_OWNERSHIP.md) before adding network code. FSM_REST is the shared owner for reusable REST capability/transport behavior where its verified contracts fit. CreatorNetwork retains publication and media domain semantics. In particular, JSON publication metadata is a REST integration candidate, while raw media upload/download must remain on streaming-capable paths rather than passing through text-body REST contracts.

## Build and test

With the .NET 10 SDK (the repository pins SDK 10.0.100 with feature-band roll-forward), run the contract tests:

```powershell
dotnet test .\tests\CreatorNetwork.Contracts.Tests\CreatorNetwork.Contracts.Tests.csproj -c Release
```

To test the Profiles adapter, check out `TheSingularityWorkshop.Profiles` on its `development` branch beside this repository and pass the absolute path to its project:

```powershell
$profilesProject = (Resolve-Path ..\TheSingularityWorkshop.Profiles\TheSingularityWorkshop.Profiles.csproj).Path
dotnet test .\tests\CreatorNetwork.Profiles.Tests\CreatorNetwork.Profiles.Tests.csproj -c Release -p:ProfilesProjectPath="$profilesProject"
```

CI records the exact Profiles and pinned SingularitySFX source revisions in `dependencies-source-lock.json`, included with the test-results artifact and job summary. See [CI source dependency provenance](CI_DEPENDENCY_PROVENANCE.md). Source-integrated validation does not prove that a downstream package can restore published NuGet dependencies. CiAi orchestration is tracked in [CiAi issue #13](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/13); until the supported integration is in place, do not claim a green CiAi-driven run.

To run the prototype and benchmarks, see [Local Media Assets](MEDIA_ASSETS.md) for upload/download examples. The media store is loopback-only and must not be exposed to a network.

To run the prototype and benchmarks:

```powershell
dotnet run -c Release --project src/CreatorNetwork.Node
dotnet run -c Release --project benchmarks/CreatorNetwork.Benchmarks -- --filter '*'
```

Benchmark details and rules are in [Performance](PERFORMANCE.md). A numeric baseline must not be claimed until the first benchmark run is executed and preserved.

## Suggested implementation order

1. Contract models and validation.
2. A local/file-backed Creator Node and bounded recorded-media asset store (implementation added; test execution still required).
3. Profiles host adapter and concrete trusted publisher/persona resolver backed by the host's identity-link store.
4. An independent publisher and consumer.
5. Export/import with a media inventory.
6. Cross-origin integration tests.
7. Protocol interoperability proof.
8. Security and operational hardening.

The contract models, local Node prototype, and a narrow identity projection adapter exist. The adapter does not yet implement trusted publisher resolution or prove the full host-to-publication privacy boundary. Independent publisher/consumer programs and export/import remain future proving work.

## Branch and release discipline

Use `development` for active work and `master` as the release reference. Keep the repository to those two long-lived branches. Do not publish packages or create a public release unless explicitly authorized by the maintainer.

## CI and CiAi

Continuous integration should use The Singularity Workshop’s CiAi rather than quietly creating a parallel orchestration system. The onboarding gap is tracked in [CiAi issue #13](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/13). Until the supported integration is confirmed, do not add a misleading green workflow that claims unexecuted build, test, or documentation checks passed.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>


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