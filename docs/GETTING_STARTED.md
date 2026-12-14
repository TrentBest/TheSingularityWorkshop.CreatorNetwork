![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# Getting Started: the first vertical slice

The first bounded proving slice now demonstrates contract validation, a loopback-only publication/media provider, separate publisher and consumer processes exchanging a publication and verified media over HTTP, and a host-owned migration proof between two isolated loopback instances of the same Node implementation. It does not prove complete creator portability: there is still one provider implementation, no cross-provider export/import, and no production trust boundary. CreatorNetwork is the creator-facing Content Creator platform, but this repository's current runnable Node is one local proving component—not the finished creator workspace or production network.

> **Current status:** the `creator-network.channel/1` publication contract, validation tests, a loopback-only file-backed Creator Node, and separate museum publisher/consumer applications exist. CI runs the publisher and consumer as separate processes against a fresh Node. The consumer retrieves the published channel, selects the declared approved alternative, and verifies its streamed bytes against the publication's length and SHA-256. Hermit's two-origin proof also copies a private revision-1 Markdown publication between two separate local Node data stores and verifies the destination bytes. Both origins run this same implementation; cross-provider export/import remains outstanding. The provenance/rights selection fixture and its trust allow-list remain local and illustrative; they are not provider-published, production-verified rights records. Production trust enforcement remains outstanding.

## 1. Run the tests

With the .NET 10 SDK installed, from the repository root:

```bash
dotnet test tests/CreatorNetwork.Contracts.Tests/CreatorNetwork.Contracts.Tests.csproj -c Release
```

The repository CI also runs the Profiles integration tests, contract-only museum consumer, independent HTTP publisher/consumer proof, and benchmark build. See [CreatorNetwork CI](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/workflows/ci.yml) for exact-commit results.

## 2. Start the local Creator Node

```bash
dotnet run -c Release --project src/CreatorNetwork.Node
```

The service binds to `127.0.0.1:5080` by default. Its default data directory is `.creatornetwork-data` in the current working directory. Set `CREATORNETWORK_DATA` to choose another local directory. For local multi-instance tests only, set `CREATORNETWORK_URL` to a different HTTP loopback origin (for example `http://127.0.0.1:5081`). Startup rejects non-loopback URLs, HTTPS, credentials, and non-root paths; this setting does not enable remote hosting.

Check health:

```bash
curl http://127.0.0.1:5080/health
```

## 3. Publish a v1 channel manifest

The current local Node accepts the existing `creator-network.channel/1` shape. There is one publication contract in this release: `creator-network.channel/1`. Keep its shape consistent across the contracts, Node, authoring client, samples, and integrations.

In a second terminal, save this sample as `channel.json`:

```json
{
  "schema": "creator-network.channel/1",
  "publicationId": "demo-channel",
  "creator": {
    "id": "creator:demo",
    "displayName": "Demo Creator",
    "profileUri": null
  },
  "title": "My first portable channel",
  "description": "A local CreatorNetwork proof.",
  "visibility": "public",
  "revision": 1,
  "updatedAt": "2026-10-26T00:00:00Z",
  "content": [
    {
      "id": "content:sample-video",
      "mediaType": "video/mp4",
      "lengthBytes": 0,
      "sha256": null,
      "sourceUri": "https://example.test/sample.mp4"
    }
  ],
  "attribution": "Replace with the actual asset attribution."
}
```

Publish it to the local node:

```bash
curl -i -X PUT http://127.0.0.1:5080/v1/channels/demo-channel \
  -H "Content-Type: application/json" \
  -H 'If-None-Match: *' \
  --data-binary @channel.json
```

A successful write returns `204 No Content`. The media URL is an example reference, not a real asset and not a claim that the media has been downloaded or verified.

## 4. Read the publication

```bash
curl -i http://127.0.0.1:5080/v1/channels/demo-channel
```

The response includes an ETag. Send it back with `If-None-Match` to test conditional reads; an unchanged manifest returns `304 Not Modified`. The node caches validated manifest objects, serialized response bytes, and ETags in memory to avoid repeated disk reads and JSON serialization on the hot path.

## What this prototype does—and does not—guarantee

- It validates the v1 schema, identity references, revision, visibility declaration, timestamp, and content metadata.
- It stores v1 metadata locally and atomically replaces a manifest file.
- It serves media bytes only for assets explicitly uploaded to the local `/v1/assets/{assetId}` endpoint; it does not automatically fetch `ContentReference.SourceUri` locations or prove cross-provider media migration.
- It does **not** enforce private/unlisted authorization, prove creator ownership, sign manifests, or provide a production authentication boundary.
- It is bound to loopback and has no authentication. **Do not expose it to a network or use it for real private content.**
- The museum sample has two distinct modes: contract-only provenance/rights-aware selection in memory, and a separate-process HTTP mode that retrieves a real channel publication and downloads/verifies only the approved alternative. The rights/provenance fixture is not yet retrieved as provider-published sidecar metadata and its allow-list is not production identity verification.
- The two-origin test verifies media bytes between independent instances of this implementation, but does not prove interoperability with a different provider, transfer of revision history, or a standardized export/import package.

## End-to-end acceptance criteria

- Publisher and consumer are separate programs or processes.
- Publication uses a documented, versioned contract.
- Consumer works without a hard-coded creator/channel record.
- Export/import preserves identity references and publication versions.
- Media portability is tested separately from metadata portability.
- Missing media and unsupported manifest versions produce actionable errors.
- At least two origins can serve the same publication contract.
- A showcase Experience consumes the publication through the contract rather than embedding content directly.
- Unauthorized metadata and byte reads fail closed at the trusted host/provider boundary.

## What comes after the slice

The next implementation step is not another media endpoint or a duplicate artifact store. First close the independent immutable-Experience consumer proof: resolve the exact Experience ID, version, and SHA-256 through MicroBundleRepository's owning provider contract, verify the returned artifact identity and bytes, and report missing/mismatched artifacts without trusting `SourceUri` as identity. In parallel, the provenance/rights/representation-offer declarations need a provider-served typed-resource design, followed by a second-provider import proof. The local Experience artifact/catalog provider gap is tracked upstream in [MicroBundleRepository issue #22](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/22); local MicroBundle storage is tracked in [issue #25](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/25). CreatorNetwork must reuse those provider boundaries rather than create competing artifact stores.

Later work can add signed publications, explicit sharing-policy enforcement, multiple discovery providers, subscription export, media replication, and improved streaming. Each addition needs a concrete consumer and a testable contract.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>
