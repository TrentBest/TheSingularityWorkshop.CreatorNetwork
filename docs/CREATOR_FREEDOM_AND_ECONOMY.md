# CreatorNetwork: creator freedom and a fairer creator economy

> **Your work. Your audience. Your infrastructure. Your terms.**

CreatorNetwork exists to give creators meaningful control over the work they make, the people who discover it, the systems that deliver it, and the money it earns.

This is a creator-controlled publishing and delivery ecosystem. It is designed to reduce dependence on any single platform by giving creators choices over their canonical home, hosting, distribution, discovery, advertising, and revenue arrangements.

The product principle is straightforward: **creators should retain control of their work and audience relationships, and receive the largest share of the value their work generates.**

This document records the product's intended principles. It is not a claim that every capability described below is implemented today.

## 1. Why this technology?

The reason to use this technology should be visible before a creator is asked to learn its architecture:

- The creator is not required to surrender their audience relationship to a platform.
- The creator can choose their own origin/host, storage and delivery providers, and distribution destinations.
- The creator can publish through existing channels while directing interested people toward a durable home and experience they control.
- The creator can move between providers without having to rebuild their identity, content catalog, or audience relationship from scratch.
- The creator can start with a provider they trust, including infrastructure they operate themselves, and change providers as their needs evolve.

The product should explain the practical requirements and trade-offs before asking a creator to self-host. Independence is a choice with real operating responsibilities, not a claim that infrastructure becomes effortless.

## 2. No opaque visibility machine

CreatorNetwork must not reproduce the central failure it is intended to help creators escape.

There must be no undisclosed algorithmic gatekeeper deciding, without explanation or meaningful creator control, whose work deserves to be seen.

Discovery is a first-class responsibility, not an afterthought. The product must make work easy to find and enjoyable to explore through understandable mechanisms such as:

- Direct creator pages, stable links, and portable catalogs.
- Search over declared, useful metadata and content types.
- Browseable categories, topics, formats, and creator-selected collections.
- Explicit subscriptions and user-chosen following.
- Transparent chronological, relevance, or curated views whose rules are named.
- Recommendations that disclose their inputs and controls, where recommendations are offered at all.
- Interoperable indexes and independent discovery providers, so no single index becomes the authority over what exists.

No system can promise every creator equal attention or guarantee an audience. The commitment is that visibility must not be secretly throttled by an unaccountable ranking system. Users should be able to understand why a result appears, choose how to browse, and reach a creator's canonical origin.

Paid placement, sponsorship, moderation, safety restrictions, and editorial curation must be clearly labeled and governed by explicit policies. Payment must never masquerade as organic relevance.

## 2.1 User-directed feeds and cross-server discovery

CreatorNetwork must let people keep the familiar continuous browsing experience while changing who supplies and governs the feed. The primary product promise is escaping opaque recommendation algorithms, not eliminating scrolling. A companion WebApp and AnyApp should let users select multiple servers/domains, combine their content into a coherent feed, inspect why each item appears, choose named ordering rules, and follow creators across host boundaries.

A shared CreatorNetwork knowledge base should describe servers, domains, creators, publications, immutable revisions, topics, formats, provenance, canonical origins, and discovery/update endpoints. It facilitates cross-server feeding by making catalogs and changes discoverable. It must not become the sole authority over whether content exists, the canonical host for every creator, or an undisclosed ranking gatekeeper. Independent indexes and direct origin links remain important.

Keep these responsibilities distinct:
- **Knowledge/index:** what sources and publication references are known, who declared them, provenance, freshness, and how to discover updates.
- **Feed composition:** which user-selected domains contribute, which ordering mode is active, and why an item is included.
- **Origin serving:** the canonical host resolves the publication and enforces current access policy.
- **Notifications:** opt-in alerts about releases, separate from ordinary feed queries and from authorization to view content.

The user-facing clients should expose source/domain selection, chronological browsing, transparent named ordering, visible provenance, per-source mute/remove controls, and direct canonical links. Optional recommendations may exist only with disclosed inputs and controls; users must be able to decline them. Paid placement, moderation, rights restrictions, and source failures must never be disguised as organic relevance.

A centralized knowledge base is a coordination service, not a centralized content authority. It should distinguish verified facts, creator/operator declarations, imported claims, and inference; preserve provenance and freshness; support correction and withdrawal; minimize personal data; and avoid exposing private subscriber relationships. Cross-server catalog and update mechanisms should be evaluated against established standards before bespoke protocol design.

This is a product direction, not a claim that the shared knowledge base, federated discovery, cross-server feeds, WebApp companion, or AnyApp companion are implemented. The proposed first proof is two independent test servers, one index, a user-selected two-domain chronological feed, visible provenance/inclusion reasons, source removal, deduplicated revision updates, and canonical-origin access enforcement. Issue #7 remains the domain/trust review gate.

## 3. Creators control distribution and presentation

A creator should be able to:

- Host work on infrastructure they operate or choose.
- Use an independent hosting provider without making that provider the owner of their audience or identity.
- Syndicate selected work to YouTube, Facebook, Twitch, and other destinations where that makes sense.
- Maintain a canonical creator-controlled home and catalog.
- Decide which formats, excerpts, embeds, previews, and links are distributed to each destination.
- Control advertising appearances and sponsorship placements in their own work, subject to applicable law and the policies of the services they choose to use.
- Set and communicate licensing, attribution, reuse, and audience terms.
- Export their publications and supported assets, and move to another provider.

External platforms may remain useful distribution endpoints. They are not required to be the creator's permanent home, canonical archive, or sole route to an audience.

## 4. Put the economics back in creators' hands

The economic design should make the value flow legible.

- Creators retain the largest share of revenue generated by their work.
- Any CreatorNetwork fee is small, explicit, predictable, and disclosed before a creator relies on the service. No hidden deductions.
- Creators choose which revenue mechanisms to enable: direct support, subscriptions, paid access, licensing, sponsorship, advertising, or other lawful models.
- Creators control whether advertisements appear, where they appear, and which categories or sponsors they accept, within the capabilities of the host and applicable law.
- Revenue reporting shows gross receipts, every fee, provider/processor costs, refunds, taxes where applicable, and the creator's net amount.
- Payment and rights terms are explicit; the system does not imply that a creator owns rights they do not have.
- A creator can use a third-party host or payment provider and see exactly what that provider charges.

The proposed model may include a small, transparent infrastructure fee to sustain shared tooling and services. The actual rate, payment flow, tax responsibilities, refund handling, and provider obligations remain decisions requiring validation. Do not invent a percentage or promise a payment capability before it exists.

## 5. Creators can become infrastructure providers

The network should not force every creator to become a systems operator. It should, however, make it possible for creators and creator collectives who have the skills and capacity to provide infrastructure to others.

A larger creator or independent operator could choose to:

- Host streaming and media delivery for other creators.
- Offer storage, transcoding, caching, or bandwidth as a paid service.
- Operate a discovery index or community catalog.
- Provide migration and technical support.
- Share infrastructure costs across a creator cooperative or collective.

This creates a path for successful creators to help smaller creators become independent—and to earn revenue by providing useful services rather than extracting control over someone else's audience.

Provider choice, portability, published service terms, transparent pricing, and the ability to leave are essential. A creator-host must not become a new unaccountable gatekeeper.

## 6. One server can host a network of creators

CreatorNetwork should support more than one creator operating one server per creator. A server operator—an individual creator, collective, community, or independent provider—should be able to host multiple creator spaces on shared infrastructure. This makes hosting capacity a service that can be shared, while preserving each creator's own identity, publications, audience relationships, and administration.

The product must distinguish three roles:

- **Infrastructure operator:** operates the server, capacity, storage, delivery, monitoring, and service-level commitments.
- **Creator / tenant:** controls their creator space, publication choices, audience settings, release schedule, and supported integrations.
- **Subscriber / visitor:** chooses which creators to follow, what notifications to receive, and how to access published work.

Shared hardware must not mean shared authority. Before multi-creator hosting is offered, the implementation needs independently tested tenant isolation for data, credentials, administration, publication permissions, storage quotas, logs, backups, and export. The operator's infrastructure privileges must not silently grant editorial control over a creator's work or ownership of the creator's audience. Provider terms must explain what the operator can access and what happens on suspension, outage, termination, or migration.

Creators should be able to join a host, leave it, and move their supported publications and audience relationships without being trapped by the operator. The network should support creator-operated hosts as well as third-party providers; neither should become a mandatory central authority.

This is a product requirement, not a claim that production-grade multi-tenant isolation, onboarding, metering, or migration is already implemented.

## 7. Subscriber relationships and release notifications

A subscription should represent an explicit relationship between a subscriber and a creator (or a clearly defined creator publication stream). It must not be inferred from a view, import, or one-time visit. Subscribers should be able to inspect, change, pause, and revoke those relationships.

When a followed creator publishes a release, CreatorNetwork should be able to create a notification event for the eligible subscribers. The event and its delivery are separate concerns:

- **Release event:** identifies the creator, publication, immutable revision, release time, and canonical destination.
- **Subscription policy:** determines whether the subscriber follows that creator or stream and whether this release is eligible for notification.
- **Delivery preference:** records the subscriber's chosen channels and controls, such as immediate notification, digest, pause, or mute.
- **Delivery provider:** sends through a supported channel and reports the outcome it can actually observe.

In-app activity, email, and browser/device push are possible channels to evaluate; no channel should be assumed available or successful for every subscriber. Push requires explicit platform permission and a valid subscription endpoint, can expire or be revoked, and must not be represented as guaranteed delivery. Email requires its own consent, address verification, unsubscribe, bounce, and abuse controls. Delivery attempts need bounded retries, deduplication, failure visibility, and rate limits so a retry or republish does not spam subscribers.

The notification model must preserve privacy: do not expose a subscriber list to creators or other tenants by default; do not leak private publication titles or destinations in previews; and evaluate the subscriber's current authorization and disclosure policy at delivery time. A notification is a pointer to a release, not a grant of access to private content. Unsubscribe and preference changes must take effect predictably, and delivery logs must retain only the information needed for operation and dispute resolution.

The first proof should be modest and measurable: a creator publishes a new public revision; only subscribers who opted into that creator's release stream become eligible; a test delivery adapter records one deduplicated notification per eligible subscriber; unsubscribe and mute suppress later events; and private content is never disclosed through notification metadata. Actual browser push, email-provider integration, and cross-host federation remain separate implementation decisions.

This is a product requirement and acceptance target, not a claim that subscriber management or push delivery is implemented today.

## 8. Self-hosting: control comes with operating responsibility

A creator who wants to run a dedicated content server can use the Workshop stack to establish a creator-controlled origin and publish their finalized content there. A practical starting point may be a dedicated machine in a home or studio, with the creator's own domain pointing to the service. This is a possible operating model, not a plug-and-play capability claim: the server setup, deployment workflow, security posture, and production support still need to be proven.

A self-hosting creator is taking responsibility for more than buying hardware. They need to plan for:

- Suitable server hardware, storage capacity, and replacement parts.
- Reliable broadband, upload capacity, power, cooling, and possibly battery backup.
- Domain registration, DNS, certificates, firewall rules, and secure remote administration.
- Operating-system and application updates, vulnerability response, access control, and credential/key protection.
- Backups, restore tests, monitoring, incident response, and recovery when the home connection or machine is unavailable.
- Bandwidth limits, traffic spikes, storage growth, abuse reports, rights complaints, and service expectations for anyone they host.
- Any ISP, local-law, insurance, tax, and business obligations that apply to operating a paid hosting service.

A creator does not need to do all of this alone. They can choose a specialist provider or a creator-operated hosting collective instead. But the trade-off must be visible: self-hosting can increase control and create a service opportunity, while also transferring operational cost and responsibility to the operator.

## 7. Creator-operated infrastructure services

A creator who has an established audience, suitable hardware, connectivity, and operational skills may be able to turn that infrastructure into a dedicated service for other creators. Using the Workshop stack, they could offer agreed storage, content hosting, streaming/media delivery, caching, or technical support for a disclosed price. This can help spread the cost of capable equipment and let creators earn service revenue by helping other creators establish independent homes.

The provider and customer must have clear terms covering capacity, pricing, uptime expectations, support, backups, data access, security responsibilities, portability, termination, and what happens during outages or disputes. A provider must not claim ownership of a customer's content or audience merely because it hosts the files. Customers need a workable export and migration path, and the ability to choose another provider.

This is a potential network model, not a currently proven commercial hosting service. Before it is offered publicly, the stack needs independently tested installation and upgrade paths, secure multi-tenant isolation where applicable, resource metering, operational monitoring, abuse handling, and provider/customer acceptance tests.

## 8. Product principles that follow

| Principle | Required product behavior |
|---|---|
| Creator sovereignty | Creator chooses canonical origin, providers, distribution, and monetization settings. |
| Audience relationship | Stable creator-controlled destinations and portable links; no forced lock-in to a feed. |
| Discoverability | Search, browse, direct links, and transparent discovery are core capabilities. |
| No secret throttling | No undisclosed ranking or reach suppression; explain any ordering, curation, paid placement, or restriction. |
| Economic fairness | Disclose every fee and revenue split; creators receive the largest share by design. |
| Advertising agency | Creator controls accepted ad categories, placement opportunities, and sponsorship decisions where technically and legally possible. |
| Provider pluralism | Independent hosts, caches, indexes, and delivery providers can compete and interoperate. |
| Portability | Export and migration are designed in, not offered as a last-resort exception. |
| Trust and rights | Identity, authorization, attribution, licenses, claims, and takedowns remain distinct and auditable. |
| Honest capability claims | Clearly distinguish implemented, tested behavior from prototypes, plans, and aspirations. |

## 9. What this means for the technical architecture

CreatorNetwork is the portable publication, discovery/addressing, provenance, rights-policy, and distribution coordination layer—not a replacement for every system in the Workshop.

The implementation must preserve the existing domain boundaries:

- **Experiences** owns authoring and deterministic finalization of Experiences.
- **Profiles** owns identity meaning, persona relationships, and observer-specific disclosure; the trusted host still authenticates and authorizes.
- **MicroBundleDomain** owns capability identity and meaning.
- **MicroBundleRepository** owns its established immutable artifact and Experience repository contracts.
- **CreatorNetwork** connects finalized work to portable publications, discovery, provider selection, rights declarations, and distribution.
- **Independent hosts and providers** enforce access control, serve content, and account for their own costs.
- **FSM_API / FSM_COS and the host stack** provide lifecycle and runtime composition where their actual contracts fit; they do not become monetization or editorial policy engines.

The architecture should support a creator-owned origin with replaceable providers and independent discovery indexes. A directory or recommendation service may help people find work, but it must not become the sole authority over visibility or publication existence.

## 10. A first honest demonstration

The first compelling demonstration should let a person experience the difference, not merely read a promise:

1. A creator publishes a finalized Experience or work item to an origin they control.
2. The publication receives a stable, portable identity and an inspectable revision.
3. The creator chooses an independent delivery provider and selected external syndication destinations.
4. A visitor can find the work through direct link, search, or browse without being admitted by a hidden feed-ranking system.
5. The visitor opens the creator's own destination and experiences the work there.
6. The creator can inspect the actual route, provider, permissions, and costs involved.
7. The creator can export the publication and move it to another compatible provider.

A later economic proof should show a real transaction with an explicit fee and creator net—not a decorative revenue dashboard. A later advertising proof should show creator-controlled ad policy and placement—not a mock toggle that has no effect on delivery.

The current Creator Node and channel/media transport prototype do not yet demonstrate this full experience or a production creator economy. They remain bounded development proofs. This document does not authorize public service launch, payment processing, or new endpoint expansion.

## 11. Questions that must be resolved before monetization claims

- What is the exact fee basis, and how is the tiny infrastructure share calculated and disclosed?
- Which payment processors and jurisdictions are supported, and who is merchant of record?
- How are chargebacks, refunds, taxes, fraud, and creator payouts handled?
- What does an independent host charge, and how can creators compare providers?
- How are ad categories, sponsor approvals, placement, disclosure, and revenue attribution represented?
- How do creators prove or license rights for third-party material, and how are disputes handled?
- What discovery signals are allowed, disclosed, user-controlled, and resistant to manipulation?
- What governance prevents CreatorNetwork itself, a dominant host, or a large creator-provider from becoming the next opaque gatekeeper?

These are product and trust decisions, not details to hide in implementation.

---

**The promise:** You made the work. You should control where it lives, how people find it, how it is presented, and how it earns. The infrastructure should serve the creator—not turn the creator into the product.
