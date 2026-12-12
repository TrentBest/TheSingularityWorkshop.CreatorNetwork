![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# Creator-authored 3D assets — CreatorNetwork to Visualize handoff

**Status:** bounded integration design; not an implemented 3D authoring, parsing, or rendering capability.  
**Primary consumer:** [Visualize Live Model Preview Builder #59](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/59).  
**Domain/trust gate:** [CreatorNetwork #7](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/7).  
**Narrative coordination:** [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21).

## Purpose

The Workshop's high-fidelity worlds should be assembled from authored engineering content, not from a handful of large placeholder primitives. A starbase should resolve into a hierarchy of structures, modules, assemblies, and individually inspectable parts. A close inspection of one hull panel should eventually reveal its frame, skin, fasteners, welds, markings, access cover, hinges, latches, inner service panel, conduit, and attachment details.

CreatorNetwork's role is to help creators retain control over finalized content as it is attributed, versioned, rights-described, published, and delivered to independent consumers. **CreatorNetwork does not create meshes, author materials, generate geometry, simulate physical properties, or render a model.** This handoff connects that creator/publishing responsibility to Visualize's presentation capability without creating a second renderer or asset-authoring system.

## First proof: one Starbase 01 service-panel assembly

Use one deliberately bounded, creator-approved panel assembly as the proving asset. Do not begin by attempting to model the entire station at microscopic fidelity.

The intended authored hierarchy is:

```text
Starbase 01
└── Hangar Bay 01
    └── Port bulkhead
        └── Service panel P-07
            ├── Structural frame
            ├── Outer panel skin
            ├── Fastener set (instanced repeated parts)
            ├── Weld seams / weld beads
            ├── Access cover
            │   ├── Hinges
            │   ├── Latches
            │   └── Seal / gasket
            ├── Inner service plate
            ├── Conduit and cable clips
            └── Stencils, serials, warning labels, inspection marks
```

This is a content target, not a claim that these parts are already present in the Starbase sample. The authoring source must provide real geometry and stable component identities. Visualize should be able to select or highlight a child assembly without reverse-engineering meaning from triangle offsets or display names.

## Asset representation candidate

For the first interchange test, evaluate a self-contained **glTF 2.0 binary (.glb)** assembly:

- Keep node/mesh/material hierarchy in the asset; use stable authored node names and explicit extras/metadata for component identity where supported by the authoring pipeline.
- Preserve parent-child relationships, local transforms, pivots, and a declared root coordinate frame.
- Declare units and coordinate conventions at the handoff boundary; the Starbase sample currently uses right-handed metres, +Y up, +Z forward. Any conversion must be explicit and tested.
- Include the textures/material resources needed for the selected assembly in the GLB for the first transport proof, avoiding an untested multi-file dependency resolver.
- Use physically meaningful thickness, bevels/chamfers, fastener heads, weld profiles, panel gaps, and marking geometry/decals where the close-up camera can resolve them. Do not use random surface noise as a substitute for authored engineering detail.
- Keep repeated bolts, clips, rivets, and other repeated geometry instanced where the format/consumer path supports it. Preserve semantic part identity even when many instances share one mesh.
- Record source project/tool/version, creator assertion, exact inputs, transformation steps, and output digest in the provenance workflow. A hash establishes byte identity, not authorship, permission, or physical correctness.

A GLB is a candidate interchange container, not a new CreatorNetwork contract. Confirm that the actual authoring exporter and Visualize consumer can round-trip the required hierarchy, metadata, materials, transforms, and instance semantics before standardizing any additional sidecar.

## Use the existing CreatorNetwork path first

The current local media path already accepts finalized binary assets and computes/verifies byte length and SHA-256. The existing publication contracts can reference finalized content. The first proof should therefore test whether the existing generic media reference is sufficient for a model asset:

1. An external authoring tool creates and exports the panel GLB. The creator reviews the actual result and explicitly approves the exact file for upload/publication.
2. The loopback-only Creator Node receives the finalized bytes through its existing asset endpoint and returns the asset ID, media type, byte length, and digest.
3. The publisher creates a normal content reference using the existing media-reference shape and a GLB media type such as `model/gltf-binary`, then publishes it through the existing versioned channel path.
4. The consumer retrieves the publication and the exact asset through the authorized local proof path, verifies length and digest, and passes the bytes to Visualize.
5. Visualize parses and presents the assembly, preserving the authored hierarchy and stable component identities. This is a Visualize consumer responsibility, not a CreatorNetwork endpoint.

Do not add a model-specific endpoint, asset database, duplicate immutable MicroBundle storage, or new public schema unless this existing-path proof demonstrates a concrete missing requirement and the domain gate approves it.

**Current limitations matter:** the Creator Node is unauthenticated and loopback-only; the current media endpoint verifies bytes and serves them but does not parse GLB, validate model semantics, authorize public access, replicate assets, or provide a production remote resolver. Its configured upload limit is 512 MiB. The current Creator Exchange resource observatory is illustrative and does not query the Node or Visualize. Passing a byte-integrity test is not a 3D interoperability test.

## Progressive detail belongs to the consumer and renderer pipeline

A high-detail asset should not force every viewer to draw every bolt at every distance. The intended presentation progression is:

| Inspection distance | Expected representation |
|---|---|
| Orbital / station view | Station silhouette, major modules, solar wings, docking arms, hangar massing |
| Approach | Structural bays, trusses, bulkheads, hangar ribs, major equipment |
| Hangar walkabout | Individual doors, rails, conduits, lights, hull plates, service assemblies |
| Panel inspection | Panel frame, skin, fasteners, weld seams, markings, hinges, access cover |
| Close technical inspection | Fastener profiles, weld bead shape, gasket edges, serials, warning stencils, sub-panel hardware |

This progression is a target, not an implemented LOD system. Visualize owns geometry/material execution, GPU resource lifetime, and visual presentation. Renderer owns observer-relative representation/detail and cadence policy when a real Renderer integration is present. The consumer/asset authoring pipeline owns source geometry and semantic hierarchy. A standalone Visualize preview must not claim that it is already using Renderer selection.

Implementation considerations for the owning repositories:

- preserve stable part IDs across revisions when the part's identity is continuous; create new IDs when the authored part is genuinely replaced or split;
- use instancing for repeated hardware rather than issuing one independent draw for every identical bolt;
- partition large assemblies spatially so invisible regions can be culled and streamed independently when the delivery contract supports it;
- use mesh/texture LOD or authored alternate representations for distance, but retain the high-detail source for close inspection;
- keep selection/highlight identity independent from transient GPU buffer offsets;
- make coordinate frames, bounds, pivots, units, material slots, and revision explicit and testable;
- measure actual frame time, memory, upload cost, draw/instance counts, and close-up visual quality on named hardware before making performance claims.

## Ownership

| Domain | Owns | Does not take over |
|---|---|---|
| Creator / authoring tool | Source geometry, dimensions, part hierarchy, materials, sockets/attachment metadata, export and creator approval | CreatorNetwork publication authority or Visualize GPU execution |
| CreatorNetwork | Stable publication and content references, exact asset identity/digest, creator attribution assertions, provenance and rights declarations, publication revision, provider coordination | Mesh generation, 3D parsing/rendering, Physics validation, MicroBundle artifact storage |
| Visualize | Model ingestion for presentation, geometry/material execution, preview transforms, inspection camera, GPU resources, visual evidence | Canonical asset authorship, gameplay semantics, Physics authority |
| Renderer | Observer-relative detail, representation and cadence policy through its real contract | Asset authoring or the preview catalogue |
| Physics | Authoritative dimensions/mass/property interpretation, collision/contact, physical validation and simulation | Cosmetic rendering or CreatorNetwork publication |
| Experiences / raWWar | World meaning, placement, selection, mission/gameplay context, authored scene composition | Portable publication identity or renderer internals |
| StoryBuilder | Canonical narrative identity, authored beats, destination continuity and provenance of story claims | 3D model authoring or domain implementation |

ConstructorBots' authored/generated vehicle and construction assets are another future consumer, but the first proof remains the single Starbase panel. Its existing asset-generation work should not be duplicated here.

## Acceptance for the first vertical proof

- One self-contained, creator-approved Starbase panel GLB exists as an exact versioned artifact.
- The artifact has a documented root frame, units, bounds, pivot, stable assembly/part identities, and a reproducible source/provenance account.
- The current CreatorNetwork upload and publication path accepts it without a new endpoint or schema, and the published reference matches the finalized byte length and SHA-256.
- A separate consumer retrieves the exact published revision and bytes, rejects digest/length mismatch, and passes the verified asset to Visualize.
- Visualize can frame, orbit, zoom, pan, reset, and inspect the same assembly, and can identify at least one child part without relying on mesh buffer offsets.
- The sample documents what is authored content, what is a presentation approximation, what is a Renderer-selected representation, and what remains Physics-owned.
- CI proves byte-contract behavior and deterministic model-handoff tests. Visual inspection records front, side, rear, top, and close-up views; a Pages artifact is not called a live deployment.

## Decision gate and next step

CreatorNetwork issue #7 remains the authority for the domain/trust review and approval of a bounded vertical slice. This document proposes a consumer workload and reuse of existing contracts; it does not authorize a new schema, endpoint, public hosting, remote fetching, publication of unreviewed creator content, or deployment.

The next decision is to approve or reject this single-asset proof against the existing content-reference contract. If it passes, implement only the smallest missing consumer seam in the owning repository. If it fails, record the precise missing contract and revisit it through the domain review rather than adding speculative infrastructure.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>
