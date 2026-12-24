![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# CreatorNetwork documentation

Use this index to find the right level of explanation. The README introduces the user problem and payoff; these documents define concepts, boundaries, and the working path.

## Start here

| Repository guidance | [Agent onboarding](AgentOnboarding.md) · [CreatorNetwork LLM contract](CreatorNetworkLLM.md) · [Domain and trust review](docs/DOMAIN_REVIEW.md) · [Creator ecosystem model](docs/CREATOR_ECOSYSTEM_MODEL.md) |

| If you want to… | Read |
|---|---|
| Understand the problem CreatorNetwork solves | [Theory learning path](docs/theory/README.md) · [Theory overview](docs/THEORY.md) |
| See who owns each responsibility | [Architecture](docs/ARCHITECTURE.md) |
| Review actual Workshop ecosystem contracts, cache reuse, trust boundaries and open risks | [Ecosystem Contract Audit](docs/ECOSYSTEM_CONTRACT_AUDIT.md) |
| See which creator modalities and end-to-end workflows are implemented, integrated, prototype-only, or still missing | [Creator Domain Capability Inventory](docs/CREATOR_DOMAIN_CAPABILITY_INVENTORY.md) |
| Align CreatorNetwork's Creator Exchange Pages, media boundaries and evidence with StoryBuilder's shared Workshop narrative | [StoryBuilder Pages Alignment](docs/STORYBUILDER_PAGES_ALIGNMENT.md) · [Creator Exchange Experience Brief](docs/CREATOR_EXCHANGE_EXPERIENCE_BRIEF.md) · [StoryBuilder Repository Experience Brief](docs/STORYBUILDER_EXPERIENCE_BRIEF.md) |
| Follow Hermit's first creator workflow through a reviewed local publication and independent byte-verifying consumer | [Hermit First Creator Proof](docs/HERMIT_FIRST_CREATOR_PROOF.md) |
| Plan the creator-approved 3D asset handoff from publication/provenance to Visualize model inspection | [CreatorNetwork to Visualize 3D Asset Handoff](docs/VISUALIZE_ASSET_HANDOFF.md) |
| Validate deterministic Visualize SVG frame-sequence/animatic packages and their exact byte digests | [Visualize Frame-Sequence Ingestion](docs/VISUALIZE_FRAME_SEQUENCE_INGESTION.md) |
| Understand the single publication contract | [Publication contracts](docs/PUBLICATION_CONTRACTS.md) |
| Understand provenance, source-work identity, museum reuse, approved representations, creator venues, royalties, and exploratory advertising | [Creator ecosystem model](docs/CREATOR_ECOSYSTEM_MODEL.md) · [Provenance and rights-aware representations](docs/PROVENANCE_AND_REPRESENTATIONS.md) |
| Integrate profile identity and disclosure safely | [Profiles Integration](docs/PROFILES_INTEGRATION.md) |
| Upload and retrieve a local recorded-media asset | [Local Media Assets](docs/MEDIA_ASSETS.md) |
| Understand creator authoring, capture, recorded media, and live streaming boundaries | [Creator Studio, Capture, and Streaming](docs/CREATOR_STUDIO_AND_STREAMING.md) |
| Understand the modality-neutral project/revision and edit-lineage contract | [Creator Project Model](docs/CREATOR_PROJECT_MODEL.md) |
| Understand the declarative creator-to-world contribution manifest, validation limits, and remaining host-owned staging work | [World Contributions](docs/WORLD_CONTRIBUTIONS.md) |
| Understand owner-scoped project persistence, compare-and-swap, idempotency, and local file-backed recovery semantics | [Creator Project Repository Port](docs/CREATOR_PROJECT_REPOSITORY_PORT.md) · [Repository Design](docs/CREATOR_PROJECT_REPOSITORY_DESIGN.md) |
| Plan original audio delivery for cinematic Pages without a CreatorNetwork runtime dependency | [Cinematic Media Delivery](docs/CINEMATIC_MEDIA_DELIVERY.md) |
| Follow the intended end-to-end proof | [Getting Started](docs/GETTING_STARTED.md) · [Museum Publisher](samples/CreatorNetwork.MuseumPublisher/README.md) · [Museum Consumer](samples/CreatorNetwork.MuseumConsumer/README.md) |
| Compare interoperability approaches | [Interoperability](docs/INTEROPERABILITY.md) |
| Understand security, trust, and moderation limits | [Security and Trust](docs/SECURITY_AND_TRUST.md) |
| Understand how performance is measured | [Performance](docs/PERFORMANCE.md) |
| Understand CiAi evidence and Pages deployment | [CiAi integration](docs/CIAI_INTEGRATION.md) |
| Contribute without breaking boundaries | [Development](docs/DEVELOPMENT.md) |

## The central model

CreatorNetwork is the creator-owned, format-independent **Content Creator system** in The Singularity Workshop: one integrated workflow to create, edit, revise, preview, finalize, publish, distribute, and preserve every content modality. It owns the creator workspace/project lifecycle, editing experience, publication/distribution choices, and creator economics while integrating first-party Workshop specialist capabilities behind explicit contracts. External platforms are optional destinations, never required editors, hosts, format authorities, or pricing authorities. Its portable technical core includes **publication, provenance/rights, and trust plane** connecting stable channel/publication references to replaceable repositories, discovery providers, and independent hosts. MicroBundleDomain defines capability meaning; MicroBundleRepository supplies artifact retrieval; FSM_COS composes verified MicroBundle capabilities; Experiences owns authored composition and build/finalization; UserIO and host-owned adapters handle semantic interaction and source acquisition; the host owns execution policy and manifestation. Media is one resource family, not the root abstraction. Profiles supplies identity/disclosure semantics, while trusted hosts/providers enforce authentication and authorization. The current channel/media endpoints remain a local proving slice, not proof that the general artifact/Experience lifecycle is complete.

## Documentation quality rule

Documentation explains the user problem and payoff first, then practical use, examples, ownership boundaries, and deliberate exclusions. Architecture and theory are living explanations of the intended system—not private design notes, CI transcripts, or unresolved TODO lists. Implementation claims must be verified against code and runnable examples.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>

- [Independent-provider portability probe](docs/PORTABLE_PROVIDER_MIGRATION.md) — cross-provider publication and finalized-media migration evidence and limits.
