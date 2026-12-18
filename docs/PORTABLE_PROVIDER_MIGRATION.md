# Independent-provider portability probe

**Status:** one executable cross-provider migration probe is implemented in the contract test suite. This is not yet a reusable production export/import API or a signed portable package format.

## What the probe does

`tests/CreatorNetwork.Contracts.Tests/PortableProviderMigrationTests.cs` starts the existing loopback Creator Node as the source provider, publishes a channel manifest containing two finalized assets plus rights and provenance evidence, then reads that publication through the public HTTP client.

A deliberately separate test-only archive provider imports the publication using only:

- the portable `ChannelPublication` and `ContentReference` contracts;
- the public verified asset-download client;
- ordinary filesystem operations and JSON serialization.

The destination does not reference or use `FilePublicationStore`, `FileMediaStore`, or Creator Node's on-disk layout. It stores manifests and digest-addressed blobs in its own layout, closes the import staging directory atomically, and is then reopened as a fresh instance. The test verifies stable publication and creator identity, schema and revision, content IDs/media types/lengths/digests, rights declaration identity, provenance identity, and independently re-hashes the imported bytes.

## What this proves

- Publication metadata and finalized media bytes can cross a provider boundary separately.
- A destination implementation can preserve the stable creator/publication/content identities and evidence without adopting the source provider's storage implementation.
- Delivery location is not needed as content identity; the destination addresses imported bytes by the digest in the portable content reference.
- A fresh destination instance can read the imported manifest and independently verify its bytes.

## What it does not prove

- This is a test fixture, not a supported export/import command, archive specification, production provider, federation protocol, or hosted service.
- Both ends are test processes in one test run; there is no third-party operator, network failure simulation, or real-world migration authorization.
- The sample's source host uses a test-only allow-all access policy. Production authentication, owner scope, rights adjudication, privacy, moderation, and authorization remain unimplemented host responsibilities.
- It does not establish signed manifests, cryptographic publisher identity, trust-root exchange, conflict resolution, incremental sync, deletion/retention propagation, or version negotiation beyond the existing channel schema validator.
- It does not change CreatorNetwork's policy that the canonical creator identity and publication revision are independent of the current host URL.

## Next product gate

Turn this proof into an explicit, versioned portability contract with an export inventory and an import receipt. Specify how a provider exports the exact publication revision plus every required finalized asset, how an importer validates and stages all bytes before making the publication visible, how the creator authorizes the destination, and how conflicts, missing assets, unsupported schemas, privacy/visibility, and rights assertions are reported. Keep provider credentials and authentication outside the portable manifest. Do not describe a migration as complete until the imported provider can independently serve the publication and all selected assets after the source is unavailable.

