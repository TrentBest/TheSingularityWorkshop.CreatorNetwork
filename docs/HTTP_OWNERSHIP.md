![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# HTTP and REST Ownership Map

This document records the current source-grounded transport boundary for CreatorNetwork. It distinguishes implemented local-provider behavior from cross-provider, production, and host integration that remain unproven.

## Ownership decision

- **FSM_REST** owns reusable REST capability descriptors and text-oriented request/response transport contracts where its current API fits.
- **CreatorNetwork** owns publication/media domain contracts, endpoint paths, validation, integrity rules, conditional publication semantics, and creator workflows.
- **ASP.NET Core / the host** owns incoming HTTP routing, request-body lifecycle, response writing, cancellation propagation, and platform-specific behavior in the local Creator Node.
- **Raw media bytes are not REST text bodies.** Keep media ingest and delivery on streaming-capable HTTP APIs. Do not buffer media or convert it to a string to route it through a generic REST abstraction.
- **HttpClient is an implementation detail, not a second REST framework.** The current authoring client uses the host-supplied HttpClient for streaming asset calls and JSON publication calls; it does not introduce a new generic HTTP package.

## Current call-site inventory

| Source path / operation | Current implementation | Classification and boundary |
|---|---|---|
| `src/CreatorNetwork.Node/Program.cs` — `GET /v1/channels/{publicationId}` | ASP.NET Core minimal API; returns the current validated publication and strong ETag; supports exact `If-None-Match` revalidation | Host-owned REST endpoint plus CreatorNetwork publication semantics |
| `src/CreatorNetwork.Node/Program.cs` — `GET /v1/channels/{publicationId}/revisions/{revision}` | Reads an immutable historical publication snapshot and returns its ETag | CreatorNetwork revision/history endpoint; still guarded by the host access-policy seam |
| `src/CreatorNetwork.Node/Program.cs` — `PUT /v1/channels/{publicationId}` | Validates schema, route identity, rights/provenance/representation evidence and asset bindings; requires `If-None-Match: *` for creation or one strong `If-Match` for update | CreatorNetwork control-plane operation. Returns 428 for a missing precondition, 400 for malformed/combined conditions, 412 for failed conditions, 409 for non-advancing revision |
| `src/CreatorNetwork.Node/Program.cs` — `PUT /v1/assets/{assetId}` | Passes ASP.NET Core request-body stream and request cancellation token to `FileMediaStore`; returns a small finalized JSON descriptor | Binary/media ingest; do not route through FSM_REST text-body transport |
| `src/CreatorNetwork.Node/Program.cs` — `GET /v1/assets/{assetId}` | Returns the finalized media stream with byte-range processing enabled, digest-derived ETag, and conditional `If-None-Match` response | Binary/media delivery; access policy is consulted before opening the file |
| `src/CreatorNetwork.Authoring/CreatorNodeClient.cs` — `UploadAsync` | `StreamContent`, `ResponseHeadersRead`, cancellation-aware source stream and small JSON descriptor parsing | Streaming upload plus control response; cancellation token flows through the HTTP request and stream |
| `src/CreatorNetwork.Authoring/CreatorNodeClient.cs` — `DownloadVerifiedAsync` | `ResponseHeadersRead`, response stream copied with a 64 KiB buffer, incremental SHA-256 and exact byte-count checks | Streaming delivery; failed output may contain untrusted partial bytes and must be discarded |
| `src/CreatorNetwork.Authoring/CreatorNodeClient.cs` — publication reads/writes | JSON manifest operations using the host-supplied `HttpClient`; validates route identity/schema; create-only and strong-ETag update preconditions | JSON REST/control-plane candidate for FSM_REST; not currently integrated with FSM_REST |
| `src/CreatorNetwork.Authoring/CreatorNodeClient.cs` — base URI validation | Rejects remote plaintext HTTP because the prototype has no authentication | CreatorNetwork local-prototype safety guard; HTTPS alone does not make the unauthenticated Node production-ready |

## Media transport behavior verified in source

`FileMediaStore` currently:

- streams uploads through a fixed 64 KiB buffer and incrementally computes SHA-256;
- enforces a configurable maximum asset size (512 MiB by default);
- checks optional declared length and SHA-256 against received bytes;
- writes to a temporary file and exposes the finalized asset only after integrity checks and descriptor finalization succeed;
- removes temporary upload files when finalization fails or cancellation interrupts the operation;
- rejects duplicate finalized asset IDs instead of overwriting prior content;
- derives storage filenames from a hash of the opaque asset ID rather than treating the ID as a path.

The asset GET route enables HTTP byte-range processing and emits an ETag derived from the finalized SHA-256. This is a single local file-provider implementation, not a public CDN, replication system, or independent-provider protocol. The descriptor and digest establish byte identity/integrity only; neither grants read access or proves creator identity, ownership, or redistribution permission.

## Publication revision behavior

The local file publication provider retains immutable JSON snapshots for accepted publication revisions under a per-publication revisions directory. The current publication pointer is stored separately. On update, the provider:

1. obtains its per-publication in-process write gate;
2. checks the create-only or strong-ETag precondition;
3. requires the new revision number to be strictly greater than the current revision;
4. preserves the previous current snapshot (including backfilling it when an older store is first upgraded);
5. writes the new immutable revision snapshot before replacing the current pointer;
6. serves historical snapshots through `GET /v1/channels/{publicationId}/revisions/{revision}`.

The integration test creates revisions 1 and 2, restarts the host/store, reads both historical snapshots, and checks that rights/provenance evidence remains attached to the matching revision. A reused revision number with different serialized content is rejected rather than overwritten.

**Limit:** the gate is process-local. Multiple Node processes sharing one data directory are not supported; this is not a distributed compare-and-swap protocol. The local provider also has no retention/garbage-collection policy, replication, or cross-provider history-import/export protocol. Historical snapshots are not proof that a publisher was authorized to create them.

## Verified FSM_REST fit and limit

The FSM_REST `development` source exposes `IRestTransport`, `RestRequest`, `RestResponse`, and `HttpClientRestTransport`. Its concrete adapter uses `ResponseHeadersRead` at the HTTP layer but constructs `StringContent` from `RestRequest.Body` and materializes response content as a string. Its `RestResponse` also represents the body as text.

Therefore:

- Small JSON publication-manifest reads/writes are a plausible integration candidate, subject to preserving status codes, strong ETags, repeated-header semantics, cancellation, and CreatorNetwork's own validation.
- Media upload/download, byte-range reads, and arbitrary binary payloads do not fit the current text-body contract.
- Do not extend FSM_REST with CreatorNetwork-specific publication policy, media storage, rights evaluation, or identity authorization.
- CreatorNetwork currently has no FSM_REST project/package reference and no source-integrated build proof for this boundary. No integration is claimed.

## Verification inventory and remaining work

Current tests cover media upload persistence across store instances, digest/length mismatch rejection, maximum size, duplicate-ID protection, same-ID upload concurrency, path-like ID containment, verified client download, type/length/digest mismatch, and publication revision history across host restart. The authoring-client tests now also exercise cancellation while streaming an upload source and while consuming a download response.

The `MediaDeliveryHttpTests` integration test uploads an asset through the real ASP.NET Core route, requests bytes 2–5, checks the 206 response and exact `Content-Range`/payload, then verifies digest-ETag `If-None-Match` revalidation returns 304. The authoring-client tests exercise cancellation during upload-source streaming and download-response streaming. The `FileMediaStoreTests` cancellation regression interrupts an upload after partial bytes have reached the temporary file, then verifies cancellation propagates, no descriptor/content is exposed, and the temporary file is removed.

Exact implementation checkpoint [4a54f5f](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/4a54f5f24bdd6a3d90f382950449b64864dcd8c7) passed [CreatorNetwork CI #49224830434](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49224830434): 69 contract/Node tests and 8 Profiles integration tests passed; manual BenchmarkDotNet execution was skipped. The same checkpoint's [Pages artifact #49224830873](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49224830873) passed build/validation/upload (deploy skipped), and [Sith Policy #49224830440](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49224830440) passed. CiAi #49224830442 again reached report validation and failed on the known external GitHub inverted job-timestamp condition tracked in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126).

Remaining deterministic coverage should include:

1. an HTTP-level client-abort/request-abort integration test, confirming server cancellation reaches the upload store;
2. client error/status propagation for upload and download;
3. the JSON publication operation through FSM_REST only after the exact development dependency source and its semantics have been verified;
4. independent-provider export/import with revision and evidence preservation.

No live credentials or network services are required for these tests.

## Security and deployment boundary

The Creator Node binds to `127.0.0.1:5080` and is an unauthenticated, loopback-only development prototype. Its access-policy interface is a seam for a trusted host; the current loopback policy is not production identity or authorization. Do not expose this Node to a network. Media limits, ETags, hashes, byte ranges, and immutable revisions do not substitute for authenticated principals, per-creator quotas, authorization, abuse controls, rights review, takedown/appeal processes, or a production threat model.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>
