# User-directed discovery and cross-server feeds

> **Keep the scrolling. Escape the gatekeeper.**

## Product thesis

CreatorNetwork's primary promise is not that many creators can share one server. That is a useful hosting capability, but it is secondary.

The primary promise is that people can discover and consume creator work without surrendering their feed to one opaque recommendation algorithm. We do not need to eliminate scrolling feeds. We give people meaningful control over the **servers and domains that supply those feeds**, the rules used to combine them, and the path back to each creator's canonical origin.

A person should be able to open a companion WebApp or AnyApp, choose several domains, and browse a continuous stream assembled from those chosen sources. They can add or remove domains, follow creators, inspect why an item appears, change ordering, or go directly to a source. The client is a window into a network, not the owner of the network's content.

## Three cooperating planes

### 1. Creator origins and hosting

Creators publish to a canonical origin they control or choose. A host may serve one creator or many independent creator spaces. Hosting operators provide infrastructure; they do not automatically acquire editorial authority, creator identity, or subscriber relationships.

The origin remains authoritative for the publication and its access policy. Discovery systems reference it rather than silently replacing it.

### 2. Shared knowledge and discovery

CreatorNetwork should host a centralized knowledge base that makes cross-server discovery practical. It can maintain or coordinate records describing:

- Servers and domains, their operators, capabilities, declared policies, and trust/provenance information.
- Creator identities and portable references to creator-controlled homes.
- Publications, immutable revisions, canonical origins, content types, topics, formats, and declared metadata.
- Relationships between creators, collections, domains, publications, and compatible experiences.
- Discovery endpoints, update signals, and references to source records.

This knowledge base is a **coordination and knowledge layer**, not a compulsory content host, universal identity provider, access-control authority, or hidden ranking engine. It must distinguish verified facts, operator declarations, creator declarations, imported claims, and inferred classifications. Every record needs provenance, freshness, and a way to correct or withdraw stale information.

Centralizing a useful index does not mean centralizing the right to decide what exists. Independent servers should be able to publish and maintain their own catalogs; compatible indexes should be able to discover and reference them. Users should retain direct access when an index is unavailable or chooses not to list a source.

### 3. User-facing WebApp and AnyApp

The companion clients make the network usable. They should let a person:

- Discover and select servers/domains to include in their feed.
- Browse one domain or combine several selected domains into a continuous stream.
- Follow creators independently of whether they share a host.
- Choose named ordering modes such as chronological, domain-prioritized, creator-curated, or an explicitly explained relevance view.
- See the source domain, creator, publication revision, and reason an item entered the feed.
- Mute, remove, pause, or prioritize a source without losing access to the creator's canonical page.
- Open content at its origin, in an appropriate embedded experience, or in another compatible client.
- Export or reconstruct their selected-domain and follow configuration where supported.

The WebApp and AnyApp should share domain semantics and portable contracts while allowing different interface manifestations. Neither client should be the only way to reach a creator's work.

## What 'escape the algorithm' means

It does not mean that all ordering disappears or that every item receives equal attention. It means that the user can understand and control the sources and rules shaping their feed.

1. **Source choice:** the user selects the domains and creators that contribute.
2. **Named ordering:** every feed mode has an understandable description; chronological order is available as a baseline.
3. **Visible provenance:** every item identifies its creator, source domain, canonical origin, and publication revision where available.
4. **Explainable inclusion:** the client can say why an item is present (followed creator, selected domain, chosen topic, curated collection, etc.).
5. **No silent suppression:** moderation, rights restrictions, source failures, paid placement, and filtering are labeled according to policy; paid placement never masquerades as organic relevance.
6. **Direct paths:** users can reach canonical origins without depending on a feed recommendation.
7. **User controls:** users can remove sources, change ordering, mute topics, and reset their feed composition.
8. **No reach guarantee:** the system promises transparent rules and reachable origins, not equal attention or guaranteed audience size.

A client may offer optional recommendations, but their inputs, controls, and effects must be disclosed. The user must be able to decline them and continue with selected-source or chronological browsing.

## Cross-server feeding: event and query paths

Cross-server discovery needs both a way to find things and a way to learn when things change.

- **Bootstrap / catalog path:** an index discovers a server's declared catalog or discovery endpoint, records provenance and freshness, and stores references rather than assuming ownership of the underlying publication.
- **Incremental update path:** a server announces that a publication or immutable revision was created, updated, withdrawn, or restricted. Consumers deduplicate events and refresh the authoritative source record.
- **Feed query path:** a client requests items from its selected domains or from a user-selected aggregation service. The aggregation must preserve source identity and explain ordering.
- **Dereference path:** when a user opens an item, the client resolves the canonical origin and the origin/provider enforces current access policy.
- **Correction path:** stale, disputed, deleted, or retracted index records can be corrected, tombstoned, or refreshed without pretending that an index controls all independent copies.

The implementation should evaluate established federation, catalog, feed, and event-delivery standards before designing bespoke protocols. No single standard should be assumed to solve identity, rights, authorization, ranking, subscriptions, or content delivery as one problem. Provider adapters should remain replaceable.

## Subscriptions and notifications are not the feed

A user may include a domain in a browse feed without enabling push notifications. They may follow a creator but choose digest rather than immediate alerts. They may receive a release notification but still lack access to a private publication.

Keep these separate:

- Domain selection controls which sources are queried or aggregated.
- Follow relationships express an explicit creator/subscriber relationship.
- Release events identify immutable publication revisions.
- Feed inclusion determines whether an item appears in a selected browsing view.
- Notification preferences determine whether an eligible release generates an alert.
- Delivery providers attempt in-app, email, or browser/device push transport and report observable outcomes.

A notification is a pointer, not an access grant. Recheck current authorization at dereference and delivery time. Deduplicate events, honor mute/pause/unsubscribe, bound retries, and avoid exposing private titles, destinations, or subscriber membership.

## Trust, privacy, and governance boundaries

The shared knowledge base is a high-value coordination service and therefore a potential concentration point. It must not become a new opaque gatekeeper.

- Keep creator-origin authority separate from index/catalog authority.
- Keep host authentication and authorization separate from discovery metadata.
- Record provenance and distinguish verified facts from declarations and inference.
- Minimize personal data; do not expose subscriber lists or private audience membership through public catalogs.
- Make index inclusion, ranking, paid placement, moderation, and source restrictions explicit.
- Support multiple indexes and direct source discovery; document the consequences of central-index outages or policy decisions.
- Provide correction, dispute, withdrawal, and stale-record procedures.
- Do not treat presence in the knowledge base as a license, permission to copy, or grant of access.
- Avoid a global score that silently determines creator worth or audience eligibility.

## Minimal proof sequence

The first useful proof should be small enough to test independently:

1. Two independently addressed test servers publish catalogs for distinct creators and immutable public revisions.
2. A discovery index learns both servers and stores source/provenance references.
3. A companion-client prototype lets a user select both domains and view a single chronological stream.
4. Each item visibly identifies its source, creator, revision, and inclusion reason.
5. Removing one domain removes its items from the composed feed without deleting or altering the source publication.
6. A new revision produces a deduplicated update; stale or withdrawn records are reconciled.
7. Opening an item dereferences its canonical origin, where the host enforces current access policy.
8. An unavailable central index does not erase the underlying creator origins or prevent direct access.

Only after this source-selection and provenance path is proven should the project add optional recommendation modes, richer federation, notifications, and scale-oriented indexing.

## Non-goals and capability honesty

This document defines a product direction and discovery-domain review target. It does not claim that a production knowledge base, federated catalog, cross-server feed, WebApp companion, AnyApp companion, global identity, or notification network currently exists.

The current CreatorNetwork loopback Node and static Creator Studio remain bounded development prototypes. Issue #7 remains the gate for source-backed domain/trust/rights review and a testable vertical-slice proposal. This document authorizes discovery and contract analysis only; it does not authorize new public endpoints, production federation, public indexing, push delivery, or deployment.

## Architectural ownership

- **CreatorNetwork:** portable publication references, discovery/index coordination, provenance, cross-server update semantics, and feed-source metadata.
- **Creator origins and hosts:** canonical publication serving, authentication, authorization, and current access enforcement.
- **Profiles:** identity semantics, creator relationships, and observer-specific disclosure.
- **Experiences:** authoring and deterministic finalization.
- **MicroBundleRepository / Domain:** their existing artifact and capability contracts; discovery references do not replace artifact ownership.
- **WebApp / AnyApp:** user-facing manifestations of source selection, feed composition, browsing, and consumption.
- **Independent indexes/providers:** optional discovery and aggregation services that can interoperate without becoming the sole authority.

**The promise:** Your feed should reflect the domains you choose—not the unexplained priorities of a platform you cannot question.

## Hosting is a network role, not a creator prerequisite

Participation must not be restricted to people who publish content. A host operator may contribute storage, bandwidth, availability, delivery, and operational support for one creator, a community, or multiple independent creators. The operator is an infrastructure participant—not automatically the publisher, editorial owner, identity authority, or owner of creator/subscriber relationships.

A creator should be able to choose whether a host may offer advertising to help fund delivery. The creator marks explicit commercial-break opportunities in the publication or finalized media timeline. A host may fill only those declared opportunities, subject to the creator's category/sponsor restrictions and the user's applicable preferences. Ad insertion must be distinguishable from the creator's original bytes, clearly disclosed, auditable, and removable when the creator withdraws permission. The host must not silently rewrite or splice arbitrary content. Revenue terms and any split must be explicit before use; no percentage or payment capability is implied by this requirement.

Cross-creator references are first-class network links. A reference should identify the creator's stable publication identity, the selected immutable revision where appropriate, and its canonical origin. For time-based media, an optional time offset or fragment can point to the relevant moment without replacing the canonical publication URL. The destination host remains responsible for current access authorization; a link or index record is not a license or access grant. Do not copy another creator's work merely to make a reference convenient.

## The cross-device hosting proof

The first hosting demonstration should prove network delivery, not just a browser file picker:

1. From a Creator Studio page, select a media file and explicitly upload it to a remote development host.
2. The host returns a stable, shareable publication/media URL and an integrity result for the accepted bytes.
3. Open that URL from a second device or a separate browser session that cannot access the uploader's local filesystem.
4. Confirm that the second device receives the media from the remote host, with the request and response observable in host logs or network diagnostics.
5. Show the canonical origin, file size, content type, and host identity; do not imply that a local preview or GitHub Pages static asset is a user upload.

GitHub Pages is static hosting and cannot receive arbitrary user uploads. The current Creator Studio's local draft/JSON export is not a remote media upload. The existing Creator Node is a loopback-only development prototype, not a public hosting service. The cross-device upload/playback demonstration therefore remains an implementation requirement until a separately hosted, authenticated, bounded upload endpoint and remote delivery path are proven.
