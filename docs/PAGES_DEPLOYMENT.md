# CreatorNetwork Pages build and publication

## Purpose

The Pages site is a public-facing, evidence-labeled introduction to CreatorNetwork. It is a static showcase and prototype; it is not the Creator Node, a hosted creator account service, a public upload endpoint, or a production discovery/payment service.

## Build and validation

The `.github/workflows/pages.yml` workflow runs on pushes to `development` and pull requests targeting `development`. It assembles `site/` into `_site/`, adds a `build.json` record containing the exact source ref, commit SHA, workflow, run ID, and run URL, and validates required entry points and local assets.

The build also runs:

```sh
python tools/validate-pages-links.py _site
```

This validator uses only the Python standard library. It checks local `href`, `src`, and `poster` references across generated HTML, including in-site fragment targets. It deliberately does not fetch or certify external websites, remote images, CDN resources, or third-party services.

A successful build uploads a validated Pages artifact. **Artifact validation is not publication and does not prove that a public route is serving that artifact.**

## Publication gate

The deploy job is separate from the build and is gated by successful validation:

1. A push to the repository's own `development` branch may deploy after the Pages build succeeds.
2. A successful `CreatorNetwork CI` run for the exact same development SHA is required before the Pages build can project private review packages and publish.
3. The reusable CiAi deployment workflow receives the validated artifact and performs the Pages deployment.
4. Pull requests build and validate but do not deploy.
5. Manual dispatch can publish an explicitly selected review projection only from `development` with `deploy: true`.

This is the repository owner's standing development-publishing policy: validated development pushes are intended to become the live proof site. The exact-head CI and Pages artifact checks remain mandatory; do not bypass them. A successful workflow is not, by itself, proof that the public route is serving the expected revision. After deployment, verify the live route independently and compare its published `build.json` source SHA with the expected commit before describing it as deployed.

## StoryBuilder relationship

The Creator Exchange links into StoryBuilder's published Archive, but StoryBuilder remains the authority for canonical destinations, scene/beat identity, chronology, and visitor handoff. This Pages workflow does not mint StoryBuilder IDs or claim a live CreatorNetwork destination in the canonical Workshop map.

## Visitor-facing truth

Keep these distinctions visible in the experience:

- Implemented and tested domain behavior is described as such, with links to its source/test evidence.
- Browser Studio interactions are labeled as local prototypes when they do not call an authenticated Creator Node.
- The offline SingularitySFX integration is not represented as live recording, playback, or device output.
- Rights declarations and provenance records are evidence-bearing assertions, not legal verification or identity authorization.
- Future immersive scenes remain planned until they consume the Workshop's owned runtime/rendering stack and have a StoryBuilder-authored handoff.
