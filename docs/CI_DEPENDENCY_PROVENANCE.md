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
