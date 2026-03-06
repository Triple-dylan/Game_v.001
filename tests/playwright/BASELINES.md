# Playwright visual baselines

This suite uses Playwright screenshot snapshots for visual regression.

## First-time setup

1. Build Unity WebGL to `Build/WebGL` (or run `npm run visual:build`).
2. Run baseline generation once:
   - `npm run visual:baseline`

This creates baseline images under:

- `tests/playwright/baselines/`

It includes:

- Hub scene (`hub/hub-idle.png` snapshot)
- Combat scene (`combat/combat-idle.png` snapshot)

## Normal usage

- Run `npm run visual:test` to compare current render output against saved baselines.
- If art/UI intentionally changed, regenerate with `npm run visual:baseline`.
