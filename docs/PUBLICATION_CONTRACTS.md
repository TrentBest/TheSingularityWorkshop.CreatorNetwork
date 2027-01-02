![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# CreatorNetwork publication contract

CreatorNetwork is the creator-facing Content Creator platform in The Singularity Workshop. This release has one portable publication contract: `creator-network.channel/1`. The same contract is used by the contracts library, Creator Node, authoring client, samples, and integrations. There are no parallel schema generations in this release.

## One record, one schema

The existing `ChannelPublication` DTO is the authoritative wire contract. It carries the publication identity and revision, creator projection, title and description, declared visibility, update timestamp, content references, and attribution together.

Do not introduce a second channel DTO or a separate publication-snapshot DTO alongside it. Do not reinterpret, rename, or silently change serialized fields. If the existing shape needs improvement, reconcile the change across every consumer and producer as one coordinated interface change before shipping the package.

## Ownership boundaries

- StoryBuilder owns canonical story records and narrative authoring.
- Experiences owns Experience composition and finalization.
- UserIO and host-owned adapters own interaction and source acquisition.
- MicroBundleDomain owns MicroBundle semantics.
- MicroBundleRepository owns immutable artifact storage and retrieval.
- Media providers own media ingest, storage, and delivery.
- Profiles supplies identity and disclosure semantics.
- Trusted hosts/providers authenticate actors and enforce authorization.
- CreatorNetwork coordinates publication, portable references, provenance/rights declarations, discovery/addressing, and migration.

CreatorNetwork must not duplicate artifact or media storage to work around an upstream provider gap.

## Publication-carried rights and provenance evidence

`ChannelPublication` now carries optional `RightsDeclarations`, `ProvenanceRecords`, and `RepresentationOffers` collections in the existing `creator-network.channel/1` DTO. Older manifests that omit these properties deserialize to empty collections, preserving the legacy metadata/content shape. No parallel publication DTO or schema generation was introduced.

At publication validation time, `PublicationEvidenceValidator` checks each rights declaration structurally and requires its exact `ResourceId` to identify content in the same publication. It validates the supplied provenance graph and requires each declared output artifact to be present in the publication. Each representation offer must identify source and alternative artifacts in the publication and cross-reference the exact provenance output and resource-scoped rights declaration for the alternative. Duplicate rights and offer IDs are rejected. These are consistency checks, not identity verification, legal conclusions, proof of ownership, or serving authorization.

The collections are immutable snapshots at construction. Because they are part of `ChannelPublication`, the existing Node persistence, immutable revision snapshots, ETags, authoring client, and independent consumers carry the same evidence without a separate endpoint or storage model. Hosts still own the contextual decision for a requested actor, action, audience, territory, and time. A withdrawn/disputed declaration cannot support an active representation offer; expiration and actual host authorization remain contextual host responsibilities.

A publication without evidence remains valid and backward compatible. This is an opt-in evidence-carrying capability, not a claim that every legacy publication has complete rights or lineage records. The Hermit-first local adapter now emits a creator-asserted rights declaration scoped to its finalized Markdown asset and a provenance record identifying Hermit as the assisting actor while leaving originator status explicitly Unknown; a rights-holder assertion is not treated as authorship evidence. Source IDs are carried as external-evidence inputs. This is a local assertion/lineage handoff, not independent rights verification or authorization; exact-head cross-repository and persistence tests are tracked in the current implementation checkpoint.

## Trust and resource rules

A digest identifies exact bytes; it does not prove authorship, ownership, license, or permission. Provenance and rights declarations are claims that require evaluation. Declared visibility is metadata, not access control. Trusted hosts/providers enforce policy for metadata, bytes, ranges, caches, exports, and imports.

A source URI is an untrusted location hint, not identity, integrity evidence, permission, or an instruction to fetch. Importers must apply explicit origin-fetch policy and SSRF protections.

## Current implementation status

The local Creator Node accepts the existing `creator-network.channel/1` shape. The authoring client and current integrations must continue to use this same contract. The museum consumer supports both an in-memory provenance/rights contract demonstration and a separate-process HTTP mode. The latter retrieves a published channel and verifies the selected alternative media bytes through the local Creator Node; it is a bounded one-provider transport proof, not multi-provider portability or a production trust proof.

The local Creator Node remains loopback-only and unauthenticated. Do not expose it to a network or use it for real private content. Production identity and authorization, provider-served provenance/rights evaluation, export/import, second-provider migration, and independent-host interoperability remain unproven. The museum HTTP sample proves only one local provider boundary for channel metadata and media bytes.

## Release rule

A package release contains one reconciled interface generation. Any contract change must be propagated to all known producers, consumers, tests, examples, documentation, and dependent repositories in the same coordinated change. Do not ship parallel interface generations or leave pre-release consumers to guess which contract to implement.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>



## Immutable publication revision history

The local Creator Node now preserves each accepted publication revision as an immutable JSON snapshot under a publication-ID-derived storage directory. The existing manifest file remains the current-publication pointer. A new revision is written to its immutable snapshot first, then the current pointer is atomically replaced. A failed pointer replacement can be retried with the identical revision bytes; a different payload cannot overwrite an existing revision snapshot.

- Current publication: `GET /v1/channels/{publicationId}`
- Historical revision: `GET /v1/channels/{publicationId}/revisions/{revision}`
- Both return the serialized `ChannelPublication` and a content-derived strong ETag; conditional `If-None-Match` reads are supported.
- Historical reads pass through the host's `CanReadPublicationAsync` policy before the store is queried. A production host may need finer-grained revision/audience policy; the current interface uses the same publication-level read decision.
- The local store backfills the previously current revision when the first update occurs after this feature is introduced. It cannot reconstruct revisions that were overwritten before history existed.
- Revision snapshots are retained by this local prototype; no retention, legal-hold, or deletion policy is implied.
- Per-publication write synchronization remains process-local. Shared-directory multi-process writers and distributed compare-and-swap are not supported.

This is a local history capability, not a complete federation, audit-ledger, or production persistence system.



## Typed immutable resource references

`ContentReference` now carries an open `ResourceKind` token and optional exact `Version`, in addition to stable ID, media type, optional byte length, SHA-256, and source URI. Existing callers remain compatible: omitted `ResourceKind` defaults to `media`, and `Version` is optional for ordinary media references.

Known resource kinds include:

- `media`: provider-local finalized bytes; when `SourceUri` is absent, the local Node binds the reference to a finalized media descriptor.
- `experience-artifact`: immutable Experience artifact address; requires exact version, SHA-256, and an HTTP(S) source location.
- `microbundle-artifact`: immutable MicroBundle artifact address; requires exact version, SHA-256, and an HTTP(S) source location.
- `typed-resource`: an extensible non-executable resource family for domain-specific consumers.

The kind vocabulary is intentionally an open token rather than a closed enum so new Workshop domains can add resource kinds without forcing every consumer to understand or execute them. The validator rejects malformed kind tokens, unsafe version segments, non-HTTP(S) source URIs, and embedded URI credentials.

For Experience artifacts, the reference maps to MicroBundleRepository's existing `ExperienceArtifactAddress(ExperienceId, Version, ContentHash)` and its read-only REST path `/api/experiences/{experienceId}/{version}/{contentHash}`. CreatorNetwork stores the portable reference; it does not fetch, author, compose, or duplicate the artifact. Consumers must resolve the exact identity through the owning repository and verify returned identity and digest. The inspected upstream development contract is [MicroBundleRepository `b757edc`](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/commit/b757edc76d29a4a22eec7876bd84bdaeb47aacc0).

An external `SourceUri` remains an untrusted location hint. Syntax validation does not establish origin identity, availability, authorization, or safe fetch behavior. Remote consumers must use the typed identity/version/digest as the authority for resolution and apply their own origin-fetch and SSRF policy.



## Exact-head validation — typed artifact identity factories (2026-12-08)

Source checkpoint [`60da750`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/60da7500142086f89056a9d723d47d5d0033c24b) adds `ContentReference.ForExperienceArtifact` and `ForMicroBundleArtifact` factories. Both preserve the owning domain's non-zero unsigned numeric identity, exact version, SHA-256, source location, and resource-kind token. Validation rejects nonnumeric/zero IDs for these known immutable artifact kinds.

- [CreatorNetwork CI #47960895286](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47960895286): **passed**; 50 contract/Node tests and 8 Profiles integration tests passed, with 0 failures and 0 skipped tests. Build succeeded with 0 warnings and 0 errors. Manual BenchmarkDotNet was skipped.
- [Sith Policy #47960895251](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47960895251): **passed**.
- [Pages artifact #47960895910](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47960895910): **passed** build and artifact preparation; deploy was skipped by the manual gate.
- [CiAi evidence #47960895345](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47960895345): **passed** exact-commit observation. This successful run does not exercise or close the inverted skipped-job timestamp regression tracked in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126).

This makes the portable reference shape easier to construct correctly while preserving provider ownership. It still does not fetch artifacts or prove that a source URI is a trusted origin.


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

## Creator-declared media placement allowlists — 2027-01-02

A resource-scoped `RightsDeclaration` may optionally carry three creator-declared allowlists:

| Field | Meaning |
|---|---|
| `AllowedHostIds` | Host identities permitted by the declaration |
| `AllowedExperienceIds` | Experience identities permitted by the declaration |
| `AllowedPlacementKinds` | Placement-kind tokens permitted by the declaration |

Each non-empty list is an additional restriction on the grant. Identifiers are compared exactly and ordinally; blank and duplicate identifiers make the declaration structurally invalid. An empty list adds no restriction for that dimension, preserving compatibility with earlier declarations.

These fields express the creator's asserted scope. They do not authenticate a host, requester, Experience, or rights holder. `MediaPlacementAuthorizationEvaluator` independently asks the trusted host authority to validate the requester/host/Experience relationship and rights-holder authority, then checks the creator's allowlists and the ordinary resource/action/audience/territory/time scope. A match in one layer never substitutes for a decision in another.

Consumers should treat these values as evidence to evaluate, not as a UI filter or a self-authorizing capability. Presentation surfaces such as Creator Hall may explain the declared scope and show a host's decision, but must not create, broaden, or override that decision. The evaluator remains the deterministic contract-level decision component; a production host remains responsible for authenticated identity, legal assessment, and policy enforcement at the serving boundary.

The focused regression coverage is in `tests/CreatorNetwork.Contracts.Tests/RightsDeclarationScopeValidationTests.cs` and `MediaPlacementAuthorizationTests.cs`. The former covers identifier validity; the latter covers denied host, Experience, and placement-kind mismatches plus the authorized matching case. The latest scope-validation test commit is `62c7806`; its workflow run has not yet been observed, so this documentation does not claim that commit is CI-verified.
