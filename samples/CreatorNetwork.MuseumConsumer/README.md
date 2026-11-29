# Museum representation consumer sample

## Contract-only demonstration

Run from the repository root:

```sh
dotnet run --project samples/CreatorNetwork.MuseumConsumer/CreatorNetwork.MuseumConsumer.csproj --configuration Release
```

The default mode constructs an in-memory museum source artifact, an approved low-complexity alternative, separate rights declarations, and a source-publisher representation offer. It validates provenance and cross-references, then demonstrates a consumer requesting `gallery.centerpiece` with `Embed` rights. The original grants only `Display`; the alternate grants `Display` and `Embed`.

## Independent HTTP consumer

The optional provider-backed mode runs as a separate process from the publisher. Start the loopback-only Creator Node, then run the publisher and consumer:

```powershell
dotnet run -c Release --project .\src\CreatorNetwork.Node

dotnet run -c Release --project .\samples\CreatorNetwork.MuseumPublisher -- http://127.0.0.1:5080/

dotnet run -c Release --project .\samples\CreatorNetwork.MuseumConsumer -- http://127.0.0.1:5080/ museum-gallery-demo
```

Use a fresh Node data directory for a repeat because publication and asset IDs are create-only. The consumer retrieves the published channel through HTTP, checks that both source and approved-alternative references are present, and downloads only the selected alternative. The host-neutral client streams and verifies the received byte length and SHA-256 against the publication reference. It ignores `SourceUri` and uses the explicitly configured provider.

The CI workflow runs this publisher and consumer as separate .NET processes against a fresh local Node instance. This proves the bounded publication/asset transport path through an actual HTTP provider boundary, not merely an in-memory mock.

## Limits

**This is not a production consumer or rights engine.** The publisher/rights-holder allow-list and provenance/rights declarations used for selection remain an illustrative local fixture in the consumer; they are not yet retrieved as provider-published sidecar records or verified against production identity. The Node is unauthenticated and loopback-only. There is no legal license verification, multi-provider export/import, private-audience enforcement, production moderation, or cache/takedown propagation.

The sample deliberately does not fetch or transform the restricted original. A content hash proves byte integrity, not authorship or permission to redistribute.
