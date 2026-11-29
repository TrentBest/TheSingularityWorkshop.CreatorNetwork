![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# CreatorNetwork — CiAi and Pages integration

## Purpose

CreatorNetwork uses CiAi for two deliberately separate capabilities:

1. **Pages deployment composition:** the repository builds and validates its own static showcase artifact; a pinned reusable workflow in CiAi deploys that exact artifact to GitHub Pages.
2. **Read-only development evidence:** a separate workflow checks the exact target commit's `AgentOnboarding.md`, resolves the authoritative Pages workflow run for that exact SHA, and asks a pinned CiAi observer to report workflow evidence.

GitHub Actions remains authoritative for build, test, and deployment execution. CiAi observes and evaluates evidence; it does not grant repository permissions or authorize model output, merge, release, or deployment.

## Workflows

| Workflow | Responsibility | Authority |
|---|---|---|
| `.github/workflows/ci.yml` | .NET 10 tests, Profiles integration, museum consumer, benchmark build | GitHub Actions |
| `.github/workflows/sith-policy.yml` | Exact `master` + `development` branch inventory | GitHub Actions |
| `.github/workflows/pages.yml` | Build/validate static showcase, upload exact Pages artifact, call pinned CiAi deployment workflow | GitHub Actions; deploy implementation pinned to CiAi |
| `.github/workflows/ciai-evidence.yml` | Validate exact-SHA onboarding and observe exact Pages workflow attempt | CiAi observer is read-only; GitHub Actions remains authoritative |

## Pages publication

The Pages workflow builds only the checked-in `site/` directory. It validates the landing page, documentation gateway, 404 page, CSS, SVG marks, and local references before uploading the artifact. It configures Pages and then calls:

```text
TrentBest/TheSingularityWorkshop.CiAi/.github/workflows/deploy-pages.yml
```

The reusable workflow is pinned to a full immutable CiAi source commit. The deploy job consumes the artifact produced by the build job; it does not rebuild different content. Deployment runs on pushes to `development` and explicit manual dispatch. Pull requests build and validate but do not deploy.

The workflow uses non-cancelling per-repository concurrency so an in-flight Pages deployment is not cancelled by a later push. Manual dispatch is fail-closed to `refs/heads/development`; pull requests build and validate but do not deploy. The public site is a showcase, not a substitute for implementation documentation or source evidence.

## Exact-commit evidence

The evidence workflow:
- resolves a full 40-character target SHA;
- checks out that exact CreatorNetwork commit without persisting credentials;
- polls for one matching `pages.yml` push run for that exact SHA and records its run ID and attempt;
- checks out CiAi at a full immutable source SHA;
- invokes CiAi's actual `AgentOnboardingValidator` against the exact target's root `AgentOnboarding.md`;
- runs the read-only CiAi workflow observer with the Pages run ID/attempt as the required workflow selector;
- validates the observation schema, repository identity, target SHA, and required workflow binding;
- uploads JSON/Markdown evidence and onboarding admission output.

Missing or ambiguous Pages runs remain missing or ambiguous evidence. The observer does not convert an unsuccessful Pages deployment into success. An eligible onboarding result is necessary but not sufficient for ADP participation; host allowlists, task scope, workflow policy, permissions, budgets, and human authorization remain separate gates.

## Security and authority

- No token is written to the repository or uploaded as an artifact.
- Checkout credentials are not persisted.
- Workflow actions and CiAi source are pinned to immutable full commit SHAs.
- CiAi observation is read-only.
- A successful build or evidence report does not authorize deployment or any repository mutation.
- No autonomous package publication, release, merge, branch deletion, or public-service launch is implied.

## Current status

The first complete exact-commit cycle is verified on `development` at SHA `45cd83f5c732adee530f51161031b7c08c325122`:

| Evidence | Result |
|---|---|
| [CreatorNetwork CI run #46232577203](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/46232577203) | Success — 44 contract tests, 8 Profiles integration tests, museum contract sample, separate-process HTTP publisher/consumer proof, benchmark build |
| [Pages run #46232577425](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/46232577425) | Success — static artifact validation, Pages configuration, pinned CiAi deployment |
| [CiAi evidence run #46232577198](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/46232577198) | Success — exact-commit onboarding `ELIGIBLE`, unique Pages run/attempt resolved, observer exit code 0, `ciai.commit-observation.v2` identity/schema checks passed |
| [Sith Policy run #46232577245](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/46232577245) | Success — branch inventory policy passed |

The public showcase is live at https://trentbest.github.io/TheSingularityWorkshop.CreatorNetwork/. This is the first verified integration baseline; every later target SHA still needs its own CI, Pages, and CiAi evidence. A successful observer report remains read-only evidence, not authorization for merge, release, package publication, or future production-service deployment.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>
