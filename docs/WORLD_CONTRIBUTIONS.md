# Declarative world contributions

CreatorNetwork's world-contribution contract is a portable declaration for creator-authored content that a destination world may choose to stage. It is not a world importer, placement engine, moderation service, execution host, or activation authority.

## Current contract

The .NET 10 contracts project defines `WorldContributionManifest` and `WorldContributionManifestValidator`:

- `creator-network.world-contribution/1` identifies the manifest schema.
- A stable contribution ID, explicit category, title, and destination-world hint identify the proposed contribution.
- The manifest references an existing immutable `CreatorProjectRevision`; it does not duplicate the project/revision/asset/lineage model.
- The initial declarative categories are prop, sign, field note, ambient media, habitat decoration, and placement composition.
- Each referenced asset must use the existing `ContentReference` contract, carry a non-negative declared byte length and SHA-256 digest, and use the media or typed-resource resource kind.
- The validator limits a manifest to 64 assets and a 64 MiB aggregate declared asset budget.
- Unknown categories, unsupported resource kinds, missing integrity metadata, unsupported project revisions, and malformed project lineage are rejected with stable validation errors.

The contract deliberately does not accept executable scripts, plugins, native code, or runtime behavior resources. A typed-resource reference is still only a reference; it is not permission to execute the referenced content.\n\nThe contracts project also defines `WorldContributionPackage` and `WorldContributionPackageValidator`. A package carries one manifest plus the exact byte payloads for its referenced assets. Construction snapshots the supplied payload bytes; validation requires a one-to-one match between manifest references and payload identities, exact media-type and byte-length agreement, and SHA-256 agreement. Missing, duplicate, unreferenced, altered, or mismatched payloads are rejected. This is an in-memory portable package/integrity contract; it is not yet a network export endpoint, durable transfer store, or destination staging service.

## Trust and ownership boundaries

A destination-world ID is a routing hint, not an authorization grant. A creator publication or rights assertion does not grant a destination world permission to instantiate the content. The receiving host must independently resolve the exact immutable revision, verify the bytes against the declared digest and length, apply its own rights and policy checks, enforce world-specific resource and placement limits, and record its own staging and approval decision.

CreatorNetwork owns creator identity assertions, immutable project revisions, content references, and creator publication metadata. StoryBuilder owns canonical narrative and continuity. Destination worlds own import, placement, collision, affordances, protected-entity policy, and active simulation state. Hermit may help create, inspect, explain, or propose a contribution, but cannot approve it or claim it is active without a host-issued result.

## Still not implemented

The manifest and deterministic structural validator are the first contract slice, not the complete visitor workflow. The following remain separate work:

1. A CreatorNetwork export/transfer operation that packages an exact revision and its referenced bytes.
2. A destination-owned staging record and byte-verifying import adapter.
3. Host-owned approval, activation, supersession, and revocation receipts.
4. Rights/provenance enforcement and destination-specific policy evaluation at import time.
5. Creator-facing UI and the StoryBuilder-authored visitor journey.
6. Bunnies-owned protected-entity rules and any explicitly supported, safe interaction affordances.
7. Durable authenticated multi-user hosting; the current local Node remains a loopback development proof.

The first end-to-end sample should be a harmless declarative prop. A baseball bat may exist as a visual prop or as part of a bat-and-ball activity against a safe target, but this contract gives it no ability to strike, frighten, pursue, or otherwise control rabbits. Bunnies remains the authority for rabbit simulation truth and any future rabbit interaction policy.

## Verification

The contract tests cover a valid declarative prop, rejection of executable/runtime resource kinds, required integrity metadata, aggregate declared-size limits, and unsupported categories/missing destination hints. Passing these tests proves structural validation only; it does not prove transfer, host approval, activation, or a public production service.
