![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# Interoperability and Protocol Choices

CreatorNetwork should interoperate with existing protocols where they solve the problem well. A creator-owned network should not become a proprietary island because it has a new repository.

## Evaluate by responsibility

| Concern | What to evaluate |
|---|---|
| Federated activity and notifications | ActivityPub and its ecosystem |
| Portable account identity, data repositories, and client/service interoperability | AT Protocol and its ecosystem |
| Creator-controlled identity and publication authenticity | Established signing, key-rotation, and identity practices |
| Media metadata and delivery | Common media metadata, HTTP semantics, byte-range support, established streaming formats |
| Export and migration | Machine-readable manifests, media inventories, stable identifiers |

These are evaluation starting points, not a claim that one protocol supplies every required capability or should be adopted wholesale.

## Decision criteria

Evaluate independent implementations, identity continuity and recovery, export/import, provider migration, moderation and abuse handling, privacy, content addressing versus mutable URLs, extensibility, operational complexity for a single creator, and rights/attribution requirements.

## Avoid premature protocol invention

Write down required user-visible behaviors and test cases first. Compare existing standards against those requirements. If an extension is necessary, document why it is needed and how implementations can ignore or preserve unknown fields safely.

A protocol is useful when independent implementations exchange real data. Prefer a small compatibility proof over an abstract claim of standards compliance.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>


## Workshop Experience and MicroBundle artifact handoff — source audit (2026-12-17)

The current upstream contracts use two different portable identity shapes, and CreatorNetwork must preserve that distinction:

- **Experience artifact:** Experiences manifest v1 uses a non-zero numeric `ExperienceId`, an authored key/version, and immutable artifact roots. Its manifest source is [`ExperienceManifest.cs`](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/blob/0eb99537ac8215c7d5b7198efd1a48a3d267e0b1/src/Contracts/ExperienceManifest.cs) at Experiences development revision [`0eb99537`](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/commit/0eb99537ac8215c7d5b7198efd1a48a3d267e0b1).
- **MicroBundle artifact:** the portable identity is canonical ontology string + exact version + optional SHA-256, not a repository-private numeric handle or platform-local runtime slot. This is defined by [`PortableMicroBundleReference`](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/fdd45a1ba460b246b673c18d43534aa5aa4dabb3/PortableMicroBundleReference.cs) and its [identity model](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/fdd45a1ba460b246b673c18d43534aa5aa4dabb3/docs/IDENTITY_MODEL.md) at MicroBundleDomain development revision [`fdd45a1b`](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/commit/fdd45a1ba460b246b673c18d43534aa5aa4dabb3).

### CreatorNetwork alignment

CreatorNetwork's portable publication reference now reflects those owners:

- `ContentReference.ForExperienceArtifact` retains the Experiences-owned numeric identity.
- `ContentReference.ForMicroBundleArtifact(string ontology, ...)` records the canonical portable ontology string. The prior numeric overload remains for source compatibility; new portable references should use the ontology overload.
- `PublicationValidator` validates Experience IDs as non-zero unsigned integers, but validates MicroBundle IDs as canonical ontology strings (trimmed, Unicode Form C, no whitespace/control/query/fragment/percent/backslash characters, and no empty, dot, or dot-dot path segments).
- Both immutable artifact reference kinds require an exact version, SHA-256 digest, and HTTP(S) origin hint. The origin is untrusted location metadata, not identity or authorization.

This corrects the previous validator's conflation of MicroBundle portable identity with a numeric runtime/storage handle. It does not change the `creator-network.channel/1` wire schema or add a runtime dependency on MicroBundleDomain.

### What the cross-repository path does—and does not—prove

Experiences' `ExperienceManifestResolver` validates the manifest, selects declared semantic providers, and resolves metadata dependency closure. It is intentionally pure: it does not fetch bytes, materialize executable code, select a host, or activate a runtime. Experiences has a separate Repository integration adapter for resolving and verifying immutable artifact bytes. FSM_COS and the host own later composition/materialization/activation stages.

CreatorNetwork can publish stable references to an Experience artifact and its MicroBundle artifacts. Its current publication validator does not resolve the Experience's dependency closure, fetch `SourceUri`, verify remote bytes, materialize MicroBundles, or invoke FSM_COS. A valid publication reference is therefore not proof that an Experience is executable or enterable.

The intended handoff is:

1. Experiences authors and validates the exact Experience manifest and immutable artifact roots.
2. The Experiences/Repository path resolves and verifies the exact dependency byte closure.
3. A trusted host authenticates the publisher, applies owner/audience policy, and decides whether this exact artifact set may be published.
4. CreatorNetwork records the immutable publication revision and exact portable references, including the origin hint and digest.
5. A consumer independently retrieves from the authorized origin and verifies the returned bytes before any host materialization or activation.

Do not copy Repository handles or FSM_COS runtime slots into CreatorNetwork references. Do not treat a digest as publisher authentication, license evidence, or executable safety.

### Regression evidence and remaining coordination

CreatorNetwork adds regression coverage for canonical MicroBundle ontology publication references and malformed identity rejection in `PublicationValidatorTests`. Exact-head validation is tracked by the workflow links in the current commit history; the full test matrix remains the authority for a green claim.

The upstream Sound Experience still tracks its audible specialist integration separately in [Experiences issue #72](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/72). SingularitySFX's renderer/encoder is not yet an Experiences MicroBundle provider or a CreatorNetwork project-edit integration. Do not claim otherwise.

StoryBuilder remains the authority for Creator Exchange destination and visitor continuity. Its current roster has a general CreatorNetwork responsibility note, but the destination register has no CreatorNetwork / Creator Exchange destination entry. The existing [StoryBuilder coordination issue #26](https://github.com/TrentBest/StoryBuilder/issues/26) remains the handoff; CreatorNetwork must not mint replacement route, scene, or beat identifiers.


### Exact validation record for the identity correction

CreatorNetwork's implementation correction is [\`dc73a761bc33ff399e8aced9401f64f9309fac7a\`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/dc73a761bc33ff399e8aced9401f64f9309fac7a). All four workflows completed successfully at that exact source revision:

- [CreatorNetwork CI #49942394692](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49942394692): 114/114 contract/authoring/Node tests and 8/8 Profiles integration tests passed; museum consumer, independent local publisher/consumer, and benchmark build passed. The full BenchmarkDotNet execution remains manual and was skipped.
- [Sith Policy #49942394760](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49942394760): passed.
- [CiAi evidence #49942394695](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49942394695): passed.
- [Pages artifact #49942395152](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49942395152): passed and uploaded artifact \`github-pages\` ID \`17065107001\` (43,735 bytes). Deployment was skipped.

This is local contract and publication-reference validation. It does not claim a second-provider Experience exchange, remote artifact retrieval, trusted-host authorization, MicroBundle materialization, or runtime activation.


### Follow-up: owner-specific exact-version validation

A second source review found that the portable identity owners also have different exact-version character rules. CreatorNetwork now enforces those owner-specific rules rather than applying one generic version grammar to both artifact kinds:

- MicroBundle artifact versions reject whitespace, controls, path separators, and the reserved characters rejected by \`PortableMicroBundleReference\`, including \`#\`.
- Experience artifact versions follow Experiences' \`ArtifactIdentity\` rules; notably, \`#\` is permitted there while whitespace, controls, path separators, and its other reserved characters are rejected.
- Ordinary non-artifact resource versions retain CreatorNetwork's existing generic safe-segment rule.

Regression tests cover rejected MicroBundle versions and the Experience-specific \`#\` distinction. The implementation checkpoint is [\`3fcdd3fe6c6b7b14dfef5c81a7e50f272fa097be\`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/3fcdd3fe6c6b7b14dfef5c81a7e50f272fa097be). Exact-head CI [#49943071253](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49943071253), Sith Policy [#49943071252](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49943071252), CiAi evidence [#49943071254](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49943071254), and Pages artifact [#49943071565](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49943071565) all passed. The Pages deploy job was skipped.

The crosswalk is still a publication-reference contract only; it does not implement remote artifact resolution, a trusted host, or runtime activation.
