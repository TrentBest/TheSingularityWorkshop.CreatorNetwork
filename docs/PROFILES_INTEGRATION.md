![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# Profiles Integration: Identity Without Disclosure Leakage

CreatorNetwork uses **TheSingularityWorkshop.Profiles** as the Workshop's shared domain vocabulary for entity identity, claims, relationships, and observer-specific disclosure. CreatorNetwork owns the portable publishing protocol; Profiles owns the meaning and projection of profile information.

- Profiles repository: https://github.com/TrentBest/TheSingularityWorkshop.Profiles
- Profiles API map: https://github.com/TrentBest/TheSingularityWorkshop.Profiles/blob/development/docs/API.md
- Profiles theory: https://github.com/TrentBest/TheSingularityWorkshop.Profiles/blob/development/docs/THEORY.md

## The boundary

| Concern | Authority |
|---|---|
| Canonical entity/profile and claims | Profiles |
| Observer-specific permitted representation | Profiles, through its disclosure model |
| Private links between canonical identity and publisher/persona profiles | Trusted identity infrastructure using Profiles' identity-link contracts |
| Portable creator reference in a publication | CreatorNetwork contract |
| Channel/publication IDs, revisions, attribution, content references | CreatorNetwork |
| Authentication, proof of control, authorization enforcement, storage and transport | Trusted host/integration |
| Media bytes and delivery | Content provider |

A CreatorIdentity in a channel manifest is a **portable, publication-safe projection/reference**, not a replacement for Profile, ProfileRepresentation, or ProfileIdentityLink. Its Id must refer to the identity the creator intentionally publishes under. It must not silently expose a canonical identity behind a publisher persona.

## Required publication flow

1. Resolve the authenticated publisher to the correct Profiles entity through trusted host integration.
2. Select the intended public publisher/persona profile. Do not assume the canonical profile is the public identity.
3. Apply Profiles disclosure rules for the relevant audience and create an observer-appropriate representation. For a public publication, only intentionally public publisher information belongs in the public projection.
4. Map the approved projection into the CreatorNetwork wire contract. Copy only fields the publication contract explicitly supports; do not serialize the complete Profile, its claims dictionary, private identity links, or internal access records.
5. Validate and publish the resulting ChannelPublication.
6. Enforce visibility and authorization at the serving boundary. A filtered representation is not a substitute for endpoint, storage, or transport security.

For private or group-limited publications, the host must evaluate the actual observer and policy before returning protected metadata or content. The current Creator Node prototype is unauthenticated and does not enforce private/unlisted visibility; it is local-development-only.

## Source-integrated adapter

The adapter lives in `src/CreatorNetwork.Profiles` and intentionally references a local Profiles source project instead of a NuGet package. That keeps development integration on the dependency repository's `development` source even before a package is published. The portable `CreatorNetwork.Contracts` project remains independent of Profiles.

- `ProfilesCreatorIdentityMapper` projects an already-approved `ProfileRepresentation` into `CreatorIdentity`, copying only the Profiles ID, disclosed display name, and optional host-approved profile URI. Claims and avatar are not copied because the current wire identity contract has no fields for them.
- `ITrustedProfilesPublisherResolver` is the explicit host-owned boundary for mapping an authenticated publisher to the intended persona and applying audience-specific disclosure. Implementations must return `null` when a mapping is missing, ambiguous, or untrusted.
- `ProfilesCreatorIdentityPublicationAdapter` rejects an unauthenticated principal and uninitialized audience before invoking the resolver, fails closed when the resolver returns no approved representation, and then uses the narrow mapper.

**This adapter cannot authenticate the caller or make an arbitrary resolver trustworthy.** The host must establish authentication, and the resolver implementation must be backed by trusted identity-link data and enforce unambiguous persona selection plus audience-specific disclosure. External identity bindings, names, and URIs are not authentication proof. The optional URI must be approved separately by host policy.

From a workspace with both repositories checked out side-by-side, run PowerShell:

```powershell
$profilesProject = (Resolve-Path ..\TheSingularityWorkshop.Profiles\TheSingularityWorkshop.Profiles.csproj).Path
dotnet test .\TheSingularityWorkshop.CreatorNetwork\tests\CreatorNetwork.Profiles.Tests\CreatorNetwork.Profiles.Tests.csproj -c Release -p:ProfilesProjectPath="$profilesProject"
```

Run this from the parent directory containing both repository folders. The property must resolve to the actual Profiles project in the `development` checkout. CI should check out both repositories, record the exact Profiles commit SHA, and pass the resolved project path. Source-integrated tests are distinct from validation that a downstream package can restore published NuGet dependencies. The source-integrated Profiles test suite passed in [CreatorNetwork CI run #5](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/40636160069) and again in [run #873 on commit `8c4a7c9`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/52452442309). Run #873 includes `UsesRealProfilesObserverProjectionBeforeCreatingPublicationIdentity`: it constructs a real Profiles `Profile`, applies observer-specific disclosure with `Profile.RepresentTo`, and verifies that the adapter maps only the approved representation into the narrow publication identity. The test deliberately uses a stub resolver; it proves the real Profiles projection and adapter boundary, **not** a production host resolver, durable external-identity binding, authenticated persona selection, or end-to-end host-to-publication integration. It also does not prove downstream NuGet restore. CiAi orchestration remains tracked in [CiAi issue #13](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/13).

## Identity links and external accounts

Profiles distinguishes a domain profile from a provider-qualified external identity reference. External account mappings are not proof of authentication and do not grant authorization. CreatorNetwork must not use an email address, display name, profile URL, or host-local username as the sole stable identity key.

Likewise, a publication URI or current hosting URL is a location, not the identity itself. Migration should preserve stable identity references while allowing profile pages, domains, hosts, and delivery locations to change.

## Disclosure, verification, and rights remain separate

- A public display name does not make every claim public.
- A disclosed claim is not necessarily verified.
- A verified proposition does not require revealing its underlying personal value.
- A public media reference does not prove ownership or redistribution rights.
- A licensing declaration is not a completed transaction or a legal authorization.

Profiles can describe claims and disclosure intent; the consuming host remains responsible for authentication, authorization enforcement, trusted verification, legal process, and secure handling.

## Dependency policy

The portable CreatorNetwork wire contracts remain small, versioned, and straightforward to exchange. They do not expose Profiles' entire object model or force every independent reader to load Profiles just to parse a publication. The source-integrated adapter stays at the authoring/host boundary and is tested against the real Profiles API.

This is interoperability, not duplication: Profiles remains authoritative for profile semantics; CreatorNetwork remains authoritative for publication semantics. If a later contract truly requires a shared Profiles type, introduce that dependency only with a demonstrated compatibility and performance benefit.

## Acceptance checks

- [ ] A trusted host resolves the authenticated publisher to one intended persona and fails closed on missing or ambiguous mappings.
- [ ] Resolver implementation is backed by trusted identity-link data and applies disclosure for the requested audience.
- [x] Adapter rejects unauthenticated principals and uninitialized audience IDs before resolving.
- [x] Adapter fails closed when no approved representation is available.
- [x] Mapper copies only the Profiles ID and approved display name, plus an optional host-approved profile URI.
- [x] Mapper rejects an uninitialized Profiles ID and does not copy claims or avatar data.
- [x] Focused tests cover authentication gating, audience validation, resolver failure, serialized identity-field boundaries, and real Profiles observer-disclosure projection through the adapter; source-integrated suite passed in [CI run #873](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/52452442309).
- [ ] Integration tests prove a linked canonical identity cannot leak through the real host-to-publication flow.
- [ ] A host cannot treat CreatorIdentity.DisplayName or ProfileUri as authentication proof.
- [ ] Public manifest reads do not return raw Profile objects, private claims, or access records.
- [ ] Export/import preserves stable identity references without treating old host URLs as identity.
- [x] CI restore/build/tests passed against the Profiles development checkout in [run #5](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/40636160069); downstream package restore and real host-to-publication integration remain unverified.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>
