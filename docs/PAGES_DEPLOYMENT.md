# CreatorNetwork Pages build and publication

## Purpose

The Pages site is a public-facing, evidence-labeled introduction to CreatorNetwork. It is a static showcase and prototype; it is not the Creator Node, a hosted creator account service, a public upload endpoint, or a production discovery/payment service.

## Build and validation

The `.github/workflows/pages.yml` workflow runs on pushes and pull requests targeting `development`. It assembles `site/` into `_site/`, adds a `build.json` record containing the exact source ref, commit SHA, workflow, run ID, and run URL, and validates required entry points and local assets.

The build also runs:

```sh
python tools/validate-pages-links.py _site
```

This validator uses only the Python standard library. It checks local `href`, `src`, and `poster` references across generated HTML, including in-site fragment targets. It deliberately does not fetch or certify external websites, remote images, CDN resources, or third-party services.

A successful build uploads a validated Pages artifact. **Artifact validation is not publication and does not prove that a public route is serving that artifact.**

## Publication gate

The deploy job is intentionally separate from the build. It runs only when all of these conditions are true:

1. The event is `workflow_dispatch`.
2. The selected ref is `development`.
3. The `deploy` input is explicitly `true`.
4. The build job succeeds and the reusable CiAi deployment workflow accepts the artifact.

Do not remove this gate or turn ordinary pushes into public deployment. A deployment must be explicitly authorized by the repository owner. After an authorized run, verify the live route independently and compare its published build provenance with the expected source SHA before describing it as deployed.

## StoryBuilder relationship

The Creator Exchange links into StoryBuilder's published Archive, but StoryBuilder remains the authority for canonical destinations, scene/beat identity, chronology, and visitor handoff. This Pages workflow does not mint StoryBuilder IDs or claim a live CreatorNetwork destination in the canonical Workshop map.

## Visitor-facing truth

Keep these distinctions visible in the experience:

- Implemented and tested domain behavior is described as such, with links to its source/test evidence.
- Browser Studio interactions are labeled as local prototypes when they do not call an authenticated Creator Node.
- The offline SingularitySFX integration is not represented as live recording, playback, or device output.
- Rights declarations and provenance records are evidence-bearing assertions, not legal verification or identity authorization.
- Future immersive scenes remain planned until they consume the Workshop's owned runtime/rendering stack and have a StoryBuilder-authored handoff.
