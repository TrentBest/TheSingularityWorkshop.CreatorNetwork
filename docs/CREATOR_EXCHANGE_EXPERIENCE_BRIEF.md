# Creator Exchange — repository experience brief

**Status:** owner-review draft  
**Repository:** [TrentBest/TheSingularityWorkshop.CreatorNetwork](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork)  
**Latest exact-head validation:** [`cfd582eeab8c3f6257b0dc733cafc9fd05f9ec37`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/cfd582eeab8c3f6257b0dc733cafc9fd05f9ec37)  
**Domain/evidence review source:** [`dd77309e9ce7e56df3c0d32345a3286e8c9d0182`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/dd77309e9ce7e56df3c0d32345a3286e8c9d0182)  
**Five-beat Pages implementation:** [`f443403019df9d654ecadf18a9bfd8e60c3d1673`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/f443403019df9d654ecadf18a9bfd8e60c3d1673)  
**StoryBuilder coordination:** [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21)  
**Domain gate:** [CreatorNetwork #7](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/7)

## Identity

- **Experience:** The Creator Exchange
- **Purpose in one sentence:** An optional Workshop institution where independent creators retain control of their canonical origins while making work discoverable and distributable through transparent, user-directed networks.
- **Intended visitor:** Creators, publishers, independent hosts, and audiences who want alternatives to opaque platform-controlled distribution.
- **Authoritative domain data:** CreatorNetwork publication contracts, creator-selected origin references, content references, provenance/rights declarations, and provider/discovery metadata. StoryBuilder owns shared narrative canon; CreatorNetwork owns the technical truth.
- **Primary destination:** Candidate GitHub Pages artifact built from `development`; no public deployment is claimed.
- **Return path:** StoryBuilder Archive and the Workshop front door, linked from the portal.

## Visitor journey and current implementation

| Beat | Current experience | Classification |
|---|---|---|
| Arrival | Creator Exchange identity, animated illustrated opening, invitation into the studio | Implemented static Pages source |
| Purpose | Explains creator-controlled origins, transparent discovery, optional distribution, and hosting choice | Implemented explanatory content |
| Explore | Interactive orbit nodes inspect work, discovery, delivery, and origin concepts; the Experience hall links to Workshop destinations | Implemented browser interaction; destination cards are illustrative navigation |
| Discover | Visitor selects sample domains and chronological/domain/mixed-demo ordering; each item explains why it appears | Simulated feed using hard-coded sample records; no live federation, remote index, or personalization |
| Create | Local creator-space prototype edits a name/tagline/accent, adds content cards, filters content types, and previews links/video | Local browser prototype |
| Preserve | Save creator-space draft in browser storage and export a JSON snapshot | Local-only prototype; export is not a publication |
| Prove | First viewport links Build + Tests, Sith Policy, Pages artifact, CiAi evidence, and exact artifact build record | Workflow/status projections plus generated exact-SHA artifact provenance |
| Handoff | StoryBuilder Archive and Workshop front door links | Navigation only; no runtime dependency |

## Opening cinematic

The portal now runs a five-beat CSS/SVG illustrated sequence for approximately 7.6 seconds unless the visitor prefers reduced motion. A keyboard-operable **Skip opening** control is available during the sequence; **Replay the opening** becomes available after the sequence completes. The experience is silent; no audio is required or played automatically. These controls were added at Pages source revision `f443403019df9d654ecadf18a9bfd8e60c3d1673`; exact-head validation subsequently passed at `cfd582eeab8c3f6257b0dc733cafc9fd05f9ec37`.

The five beats are arrival, creative purpose, creator community, origin/user-directed discovery, and invitation into the Exchange. This is a cinematic portal, not yet a five-beat FPS/RPG world. Do not imply that a live CreatorNetwork server or a CreatorNetwork-backed feed powers the page.

**Next presentation increment:** make the domain-specific spaces more explorable while preserving keyboard/touch access, visible evidence boundaries, and the distinction between the simulated feed and a future independent network.

## Navigation and accessibility

- Current navigation is a responsive, section-based portal with scene-dock anchors, opening Skip/Replay controls, a skip link, and reduced-motion handling.
- Orbit controls and feed-order/domain controls are native buttons/inputs with state reflected to assistive technology where implemented.
- The local Studio uses ordinary browser controls and local storage; it is not an authenticated account or remotely hosted creator space.
- The page is not yet a non-scrolling FPS/RPG world. Do not describe it as one.
- No audio playback is implemented by CreatorNetwork. Original music/effects authoring belongs to a separate tool; Experiences and the host own playback and timing.

## Technical truth and evidence

| Claim | Classification | Source / evidence |
|---|---|---|
| Creator Exchange portal and interactive narrative sections | Implemented as static source | `site/index.html`, `site/assets/portal.js`, `site/assets/portal.css` |
| Visitor-directed feed selection and ordering | Simulated | `site/assets/portal.js` hard-coded `sampleItems`; no network fetch |
| Creator-space authoring and preview | Local prototype | `site/experience/index.html`, `site/experience/studio.js` |
| Browser save and JSON export | Local prototype | `localStorage` key `creatornetwork.studio.v1`; exported schema `creator-network.creator-space-demo/1` explicitly marks itself demo-only |
| Publication and media transport | Bounded local proof | .NET contracts, loopback-only Creator Node, museum publisher/consumer samples |
| Cross-device upload/playback, remote feeds, federation, public hosting | Planned / unverified | Not established by current code or Pages artifact |
| Creator authentication, legal rights verification, moderation, dispute/takedown workflow | Not implemented as production capability | See [Security and Trust](SECURITY_AND_TRUST.md) and [Domain Review](DOMAIN_REVIEW.md) |

### Exact source evidence

The following domain/transport evidence was established at source revision `dd77309e9ce7e56df3c0d32345a3286e8c9d0182`; the later Pages/documentation checkpoint `cfd582eeab8c3f6257b0dc733cafc9fd05f9ec37` independently passed all four repository workflows:

- [CreatorNetwork CI run 47693432642](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47693432642) passed. Its .NET 10 job completed contract/authoring/node tests, Profiles integration tests, the contract-only museum sample, separate-process publisher/consumer HTTP exchange through the local Creator Node, and benchmark build. The manual BenchmarkDotNet job was skipped.
- [Sith Policy run 47693432617](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47693432617) passed; the only branches are `development` and `master`.
- [Pages artifact run 47693432851](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47693432851) passed and produced the `github-pages` artifact (38,561 bytes). Its deploy job was skipped by the manual gate.
- [CiAi evidence run 47693432634](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/47693432634) passed.

These are exact-source build/artifact/evidence results. They do not establish a live Pages deployment or a public CreatorNetwork service.

## Ownership and handoffs

- **CreatorNetwork:** portable publication/distribution, provenance/rights assertions, discovery/addressing, and provider portability.
- **Experiences:** authoring, validation, finalization, scene composition, and playback orchestration.
- **MicroBundleDomain / MicroBundleRepository:** MicroBundle meaning and immutable executable artifact retrieval/cache.
- **Profiles:** identity semantics and disclosure projection; trusted hosts enforce authentication and authorization.
- **Economy:** shops, products, offers, and economic intent; CreatorNetwork may eventually publish an optional shop reference.
- **StoryBuilder:** shared world, narrative continuity, destination register, and cross-repository visitor wayfinding.
- **Host/provider:** canonical origin, storage, serving policy, authentication, authorization, availability, and provider-specific enforcement.

CreatorNetwork must not become a parallel authoring editor, DAW, capture engine, encoder, player, identity provider, commerce engine, or runtime composer.

## Next acceptance work

1. Owner-review this brief and approve the Creator Exchange's one-sentence role and visitor journey.
2. Coordinate a **partial** destination entry with StoryBuilder #21 only after the brief is reviewed; keep `canonicalRoute` null until deployment and independent live-route observation are authorized and verified.
3. Continue improving the opening and accessible handoff, while preserving the verified five-beat Skip/Replay controls and avoiding claims of a live backend.
4. Choose one domain-approved publication vertical slice only after CreatorNetwork #7 resolves revision history, finalized-asset binding, and authentication-versus-resource-authorization ordering.
5. Keep all future evidence pinned to exact source SHAs and distinguish build artifacts from published destinations.

## Acceptance record

- [ ] Repository owner reviewed and approved this brief.
- [ ] StoryBuilder destination entry accepted by the StoryBuilder coordinator.
- [x] Opening Skip/Replay and accessible five-beat opening passed exact-head CI and Pages artifact validation; deployment remains a separate manual gate.
- [ ] Visitor-visible claims match implementation and exact evidence.
- [ ] Any future live integration is demonstrated by an independent consumer and owner-controlled host/provider.

**Owner review:** pending  
**Review date:** pending  
**Latest exact-head validation:** `cfd582eeab8c3f6257b0dc733cafc9fd05f9ec37`  
**Latest Pages implementation:** `f443403019df9d654ecadf18a9bfd8e60c3d1673`  
**Domain/evidence review source:** `dd77309e9ce7e56df3c0d32345a3286e8c9d0182`
