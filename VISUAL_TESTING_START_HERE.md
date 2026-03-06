# Visual Testing Start Here (No Dev Experience Needed)

This project now supports **visual browser testing** with Playwright, plus an optional **MCP browser agent** (official Microsoft package).

## 1) One-time setup in Unity

1. Open Unity project at `/Users/dylandahl/Desktop/Game-1`.
2. Run `Tools -> Black Ledger -> Bootstrap Vertical Slice`.
3. Optional manual WebGL build (usually no longer required):
   - `File -> Build Profiles -> WebGL -> Build`
   - Output folder: `Build/WebGL`

## 2) Easiest run method (double-click)

1. In Finder, open `/Users/dylandahl/Desktop/Game-1`.
2. Double-click `run_visual_tests.command` (quick hub-only test).
3. Optional full suite: double-click `run_visual_tests_full.command`.
3. Wait for completion.
4. The HTML report opens automatically.
5. If WebGL build is missing, the script now tries to auto-build it using Unity CLI.

If it fails, read the message in the terminal window. It tells you exactly what is missing.

## 3) Easiest run method inside Unity (no terminal)

In Unity menu:

- `Tools -> Black Ledger -> Visual Tests -> Settings` (set Unity editor path once)
- `Tools -> Black Ledger -> Visual Tests -> Preflight Check` (single-screen readiness view)
- `Tools -> Black Ledger -> Visual Tests -> Run Visual Tests (One Click)`
- `Tools -> Black Ledger -> Visual Tests -> Run Visual Tests (Full Suite)`
- `Tools -> Black Ledger -> Visual Tests -> Run Visual Tests (Hub Quick One Click)`
- `Tools -> Black Ledger -> Visual Tests -> Run Hub Visual Test`
- `Tools -> Black Ledger -> Visual Tests -> Run Combat Visual Test`
- `Tools -> Black Ledger -> Visual Tests -> Update Screenshot Baselines`
- `Tools -> Black Ledger -> Visual Tests -> Open Latest Report`
- `Tools -> Black Ledger -> Visual Tests -> Build WebGL For Visual Tests`
- `Tools -> Black Ledger -> Visual Tests -> Build WebGL (Fast Visual Mode)`
- `Tools -> Black Ledger -> Visual Tests -> Build WebGL (Fast Hub Only)`

Optional baseline one-click file:

- Double-click `update_visual_baselines.command`

## 4) What you get visually

- Screenshots saved to:
  - `artifacts/playwright/screenshots`
- Full HTML report:
  - `artifacts/playwright/report/index.html`
- JSON test output:
  - `artifacts/playwright/results.json`

## 5) Optional: use MCP browser agent (already registered)

I already added the official MCP server using Microsoft’s package:

- Server name: `playwright`
- Command: `npx @playwright/mcp@latest`

Verification command:

```bash
codex mcp list
```

## 6) Minimal commands (if you prefer terminal)

```bash
cd /Users/dylandahl/Desktop/Game-1
npm run visual:doctor
npm run visual:deps
npm run visual:setup
npm run visual:build
npm run visual:build:fast
npm run visual:build:hub
npm run visual:test
npm run visual:test:quick
npm run visual:baseline
npm run visual:report
```

## 7) Common issues

- "WebGL build not found"
  - Run `npm run visual:build` (auto build), or rebuild from Unity to `Build/WebGL`.
- "Unity editor executable not found"
  - In Unity open `Tools -> Black Ledger -> Visual Tests -> Settings`, choose Unity editor path, then Save.
  - Fallback: set `UNITY_EDITOR_PATH` manually and run `npm run visual:build`.
- "network / npm registry error"
  - Your machine needs internet access for first-time dependency install.
  - After first successful install, reruns are lighter because dependencies are reused.
- Unity loads but test fails on canvas
  - Re-run after a fresh WebGL build.
- First-time baseline snapshot error
  - Run `npm run visual:baseline` once to create approved baseline images.
