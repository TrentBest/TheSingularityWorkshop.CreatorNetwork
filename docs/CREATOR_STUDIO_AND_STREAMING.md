![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# Creator Studio: format-independent creation, editing, and distribution

CreatorNetwork is the Workshop's creator-owned, format-independent Content Creator system. A creator should be able to originate, edit, revise, preview, finalize, publish, distribute, and preserve any kind of work through one coherent product—not reshape every work to fit the preferred format of a video host, short-form feed, social network, or storefront.

**The product boundary is end-to-end; implementation ownership remains composable.** CreatorNetwork owns the creator workspace and workflow, project/work/revision lifecycle, integrated editing experience, publication and distribution choices, and creator economics. Workshop specialist repositories may implement focused capabilities behind stable internal contracts. Those are first-party ecosystem capabilities, not mandatory third-party services. The creator should experience one integrated studio without erasing the technical ownership of Renderer, Visualize, SingularitySFX, Experiences, UserIO/host capture adapters, or other specialists.

External platforms are optional destinations. They must not be required to create, edit, preview, finalize, publish, access, or economically operate a creator's work. Their format constraints, APIs, fees, algorithms, accounts, and monetization terms must not define CreatorNetwork's core workflow or pricing.

## The modality-neutral creator workflow

1. **Create or acquire source material.** Start with authored text/data, structured content, imported files, or explicitly selected capture sources. Capture adapters obtain permission and deliver source material; they do not decide publication rights.
2. **Organize a project.** A project groups a logical work, source assets, editable components, operations, references, and revisions without flattening everything into one opaque output file.
3. **Edit and transform.** Apply first-party editing capabilities appropriate to the content: text and structured-document editing; image/visual composition; audio editing, synthesis, mixing and effects; video/timeline editing; 3D/animation and scene composition; interactive Experience authoring; and hybrid workflows. Unsupported operations must be explicit, not silently delegated to a required external platform.
4. **Preview and validate.** Preview intermediate and finalized forms, inspect accessibility/format metadata, resolve missing dependencies, and validate the target representation before publication.
5. **Finalize and preserve lineage.** Produce an immutable finalized revision with exact source references, operation/provenance records, content identity/integrity, and the project revision from which it came. Preserve editable source projects separately from delivery renditions.
6. **Publish and distribute.** Publish a versioned CreatorNetwork record and deliver approved representations through replaceable first-party/self-hostable provider implementations. Discovery, hosting, and delivery remain replaceable boundaries, not a mandatory single vendor.
7. **Export optionally.** Adapt a finalized representation to an external destination only when the creator chooses. A destination adapter may report unsupported formats or transformations, but cannot become the canonical source project or a prerequisite for normal CreatorNetwork use.
8. **Move and restore.** Export the project manifest, source inventory, revision history, finalized representations, and provenance. Importers verify bytes, identities, compatibility, and authorization and report incomplete transfers honestly.

## Content is broader than a post format

The creator project model must not privilege one medium. The modality inventory includes:

| Modality | First-party editing workflow to support |
|---|---|
| Writing and structured documents | Drafting, rich structure, revision comparison, references, export |
| Data and knowledge artifacts | Typed data, transformations, visual explanation, reproducible derivations |
| Images and visual art | Layered composition, non-destructive adjustments, vector/raster assets, export |
| Audio and sound | Multitrack editing, synthesis, effects, mixing, mastering, stems and renders |
| Video and motion | Timeline/track editing, clips, titles, audio sync, transitions, render profiles |
| 3D, animation and spatial media | Scene/asset composition, animation, materials, camera and render workflows |
| Interactive Experiences and simulations | Structured authoring, composition, validation, deterministic finalization |
| Hybrid works | Linked components and coordinated revisions across modalities |

This is a product-scope inventory, not a claim that every editor is implemented today. The domain audit and Pages experience must label each capability as implemented and tested, available through an internal first-party specialist, or planned/missing.

## Ownership and integration boundaries

| Concern | CreatorNetwork responsibility | Specialist boundary |
|---|---|---|
| Creator workspace and project lifecycle | Own the integrated studio workflow, project identity, revision graph, source inventory, review/finalize/publish lifecycle | Specialist tools expose editing operations without taking over the creator's publication identity |
| Text and structured content | Provide integrated authoring/editing workflows and project revision semantics | Hermit and other authoring tools may contribute domain-specific creation capabilities |
| Audio and SFX | Make audio creation/editing a first-class part of the CreatorNetwork workflow and preserve project/output lineage | SingularitySFX owns its audio engine and DSP. A narrow offline WAV → local Creator Node → immutable project revision integration is now CI-proven with test-only host authorization; broader editing, mixing, capture, and playback remain open. |
| Image, vector, visualization, and rendered output | Integrate editing, preview, and finalized output into the creator project | Visualize owns visualization and visual authoring capabilities; Renderer owns rendering implementation |
| Video and motion | Own the creator-facing edit/project workflow and format-neutral timeline/derivation model | Internal media/codec/render capabilities may be supplied by Workshop specialists; no third-party editor or platform is mandatory |
| Interactive content | Integrate Experience authoring and publication lifecycle without flattening runtime semantics | Experiences owns Experience definitions/composition; FSM_COS owns MicroBundle composition; FSM_Execution owns workflow execution |
| Capture and device permissions | Coordinate explicit source selection and captured material in the creator workflow | UserIO/host adapters own actual source acquisition and permission lifecycle; CreatorNetwork must not fake capture support |
| Portable identity and publication | Own CreatorNetwork publication identity, versions, rights/provenance declarations, references and migration semantics | Profiles owns identity semantics and disclosure; trusted hosts own authentication and authorization |
| Asset storage and delivery | Own creator-facing asset lifecycle and provider-neutral media contracts | First-party provider implementations own storage/streaming; MicroBundleRepository owns its distinct immutable artifact domain |
| Discovery and audience | Offer replaceable discovery/addressing and creator-controlled audience choices | Independent discovery providers and clients own their ranking/presentation policies |
| Pricing and creator economics | Own CreatorNetwork's pricing, monetization, licensing, revenue-sharing and cost policy | External destinations and vendors may not dictate core prices, access, or creator economics |

Internal specialist integration is not the same as an external platform dependency. Contracts must be replaceable and explicit, and the CreatorNetwork product must remain operable without a third-party social network, editor SaaS, proprietary publishing API, or vendor-specific cloud account.

## Project, revision, and provenance requirements

A creator project is not the same thing as a published media asset. Keep these concepts distinct:

- **Project:** the editable workspace and its logical identity.
- **Source asset:** imported or captured original material, retained according to creator-selected policy.
- **Edit operation:** a typed transformation with inputs, parameters, tool/capability identity, and outputs.
- **Project revision:** an immutable snapshot of the editable project state and referenced source versions.
- **Finalized representation:** a derived, deliverable output such as a video render, audio master, image export, document, data package, or runnable Experience.
- **Publication revision:** the versioned CreatorNetwork statement that makes selected finalized representations available to an intended audience.
- **External destination export:** an optional derived copy adapted to a destination's constraints; it never replaces the canonical project or CreatorNetwork publication.

Preserve non-destructive editing where the modality permits it. Record exact input/output identities and tool versions for transformations. Do not claim reproducibility when a tool, model, codec, or external dependency cannot be pinned or recovered. A digest establishes byte integrity, not authorship or permission.

## Creator-owned economics

CreatorNetwork must own the commercial rules of its creator workflow. Pricing, subscriptions, licensing, revenue sharing, paid access, commissions, and service costs must be explicit CreatorNetwork policy with creator-visible terms. Do not silently inherit a destination platform's revenue share, ad model, API fees, reach-based pricing, or account restrictions. A self-hosted/non-monetized path remains a valid choice. Payment, tax, legal, fraud, and dispute obligations require their own reviewed implementations; this document does not claim those systems exist.

## Recorded media and live sessions

Recorded media has durable project/asset identity, finalized length and integrity metadata, and one or more delivery references. A live session is time-bound and requires its own session identity, publish/viewer authorization, lifecycle, reconnect, endpoint resolution, and optional recording transition. Do not represent a live stream as a durable asset until it has been finalized as one.

## Current implementation evidence and honest gaps

The current development source demonstrates a bounded local publication/media slice:

- `creator-network.channel/1` carries publication metadata, content references, optional resource-scoped rights declarations, provenance records, and representation offers.
- The loopback-only .NET Creator Node supports bounded streaming media ingest, SHA-256 verification, finalized asset descriptors, range-enabled delivery, conditional publication updates, and immutable local publication revision snapshots.
- The authoring client can upload an already-finalized stream and publish a manifest through explicit calls.
- Hermit's host-owned adapter demonstrates one typed text-tutorial creator handoff through the real Node and reads back the exact Markdown bytes.
- Museum publisher/consumer tests exercise publication-carried evidence and approved-representation delivery.

These proofs do **not** establish a complete CreatorNetwork editing studio. The current repository does not yet demonstrate the modality-neutral project/revision editor, integrated video/image/audio/3D editors, full project export/import, CreatorNetwork-owned pricing/monetization, independent provider federation, production identity/authorization, or production distribution. The Node remains unauthenticated and loopback-only; do not expose it to a network.

## Delivery roadmap

### 1. Define and prove the creator project core
- [ ] Inventory existing first-party editing capabilities and their exact development-branch contracts.
- [ ] Define project, source asset, edit operation, immutable project revision, finalized representation, and publication revision semantics.
- [ ] Implement a minimal non-destructive edit/revision path for one real modality and test exact source-to-output lineage.
- [ ] Keep editable project data separate from finalized delivery assets.

### 2. Integrate first-party modality editors
- [ ] Demonstrate a real text/structured-content editing path.
- [ ] Integrate first-party image/visual authoring and preview.
- [ ] Integrate SingularitySFX audio editing through its owning contract.
- [ ] Establish the CreatorNetwork video/timeline workflow and an internal render/encode capability.
- [ ] Integrate 3D/spatial and interactive Experience authoring through owning Workshop contracts.
- [ ] Test a hybrid project with coordinated component revisions.

### 3. Complete creator portability
- [ ] Export/import project manifests, source inventory, revision history, provenance, and finalized representations.
- [ ] Prove a genuinely independent provider implementation can import and serve the same work.
- [ ] Preserve publication identity and history while reporting unsupported or missing assets.
- [ ] Define rights withdrawal, dispute, expiry, supersession, cache invalidation, and known-replica notices.

### 4. Establish creator economics and production trust
- [ ] Define CreatorNetwork-owned pricing and creator revenue policies, with transparent cost boundaries.
- [ ] Specify authentication, publication authorization, audience enforcement, abuse reporting, takedown, and appeals before remote exposure.
- [ ] Review legal, payment, tax, privacy, and operational requirements with qualified owners.
- [ ] Keep external destination adapters optional and test core creation/editing/publishing with them disabled.

### 5. Showcase the real product
- [ ] Build a StoryBuilder-coordinated Creator Studio destination using canonical narrative records supplied by StoryBuilder.
- [ ] Demonstrate multiple content modalities and a complete edit → preview → finalize → publish → consume path.
- [ ] Label live capabilities, test evidence, and planned capabilities separately.
- [ ] Keep deployment behind its existing manual approval gate.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>
