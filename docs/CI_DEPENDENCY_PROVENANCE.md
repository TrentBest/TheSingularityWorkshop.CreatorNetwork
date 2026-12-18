# CI source dependency provenance

CreatorNetwork's source-integrated CI consumes two Workshop repositories in addition to its own source:

| Dependency | Resolution policy | Why |
|---|---|---|
| Profiles | Checkout `development`, then record the exact resolved commit | Its public API is source-integrated into the host adapter tests; the workflow follows current development and records what was actually tested. |
| SingularitySFX | Checkout and verify the explicit full commit pin | The real SFX-to-CreatorProjectRevision integration test must not silently float with specialist development. |

The .NET 10 CI job writes `dependencies-source-lock.json` after checkout and before tests. It records:

- CreatorNetwork source commit;
- Profiles requested ref and exact checked-out commit;
- SingularitySFX requested pin and exact checked-out commit.

The lock is included in the `creator-network-test-results` Actions artifact, alongside test-result files, and the same values are written to the Actions job summary. The workflow fails if the SFX checkout does not equal its declared pin or if either dependency revision has an unexpected Git object-ID length.

This is build/test provenance, not a dependency lockfile consumed by restore. Profiles intentionally follows the `development` branch, so a later run may resolve a different source commit; compare the attached lock before comparing test outcomes across runs. SingularitySFX remains pinned until CreatorNetwork deliberately updates the integration pin after inspecting the specialist's contract and tests.

A source-integrated Profiles run is not downstream NuGet consumer validation. It proves only that the adapter compiled and its tests passed against the exact Profiles source revision recorded for that run. The host still owns authentication, trusted identity-link resolution, audience authorization, and disclosure enforcement.

## Evidence

- [CreatorNetwork CI workflow](../.github/workflows/ci.yml)
- [Profiles integration boundary](PROFILES_INTEGRATION.md)
- [Creator domain and trust review](DOMAIN_REVIEW.md)

## Verified exact-head checkpoint — 2026-12-18

CreatorNetwork source commit `b742caa48b0c7adbeb7fe7e00246be348c37a84a` passed its .NET 10 CI run [#50208483170](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/50208483170).

The downloaded `creator-network-test-results` artifact [17186857673](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/50208483170) contains `dependencies-source-lock.json` with these exact inputs:

| Repository | Requested ref | Resolved source revision |
|---|---|---|
| CreatorNetwork | exact workflow commit | `b742caa48b0c7adbeb7fe7e00246be348c37a84a` |
| Profiles | `refs/heads/development` | `6db023bac93660c628ad8822e5ab8e33bda8b0a7` |
| SingularitySFX | explicit pin | `758b9b02ae4a8de0add4924b2e19d55561a57b5d18d4f4e10f614416da7cd0df` |

The run passed 122 CreatorNetwork contract/authoring/Node tests, 8 Profiles integration tests, 111 pinned SingularitySFX core tests, and 1 SFX-to-project-revision integration test. The independent museum publisher/consumer through Creator Node and benchmark build also passed. The artifact is 56,377 bytes with SHA-256 `674482afc43f1d4cd2dfd029572e4173e38dd851a7a5532c61d6e377da490864`.

Exact-head Sith Policy [#50208483153](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/50208483153), CiAi evidence [#50208483165](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/50208483165), and Pages artifact validation [#50208483652](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/50208483652) also passed. Pages deployment remained skipped by its manual gate. This is artifact validation, not a public deployment.


## SingularitySFX ordered-pipeline integration refresh — 2026-12-18

CreatorNetwork CI is being advanced from the earlier SFX source pin `758b9b02ae4a8de0add4924b2e19d55561a57b5d18d4f4e10f614416da7cd0df` to specialist revision `0815610c272538e10a158c0378c426eb17bb0c13f18ad4775a816cff54af32e1`. SingularitySFX .NET 10 CI and Sith Policy passed at that source revision. The integration test now composes ADSR, gain, tremolo, and four biquad processors through the immutable named `SignalProcessorPipeline`, asserts the exact declared stage order, then encodes and verifies the artifact through Creator Node and immutable project-revision persistence. The updated CreatorNetwork workflow pins the full SHA-256 Git object ID and records it in the Actions dependency lock/summary. **Do not call this refreshed cross-repository integration verified until the exact-head CreatorNetwork CI run passes.** The prior 2026-12-18 checkpoint above remains valid only for its previous pin.
