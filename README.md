# The Black Ledger - Vertical Slice Scaffold

This repository contains a Unity 2023 LTS URP prototype scaffold for **The Black Ledger**.

## Core design doc

- Gameplay loop + combat systems working spec:
  - `CORE_GAMEPLAY_LOOP_SYSTEMS_v0.1.md`

## What is implemented

- Service architecture for alignment, flags, inventory, deterministic death resolution, save/load, scene flow, and run-chain progression.
- Persistent runtime settings service (audio/display/quality) with in-game settings panels.
- Hub runtime systems: movement, interaction, NPC dialogue, alignment-driven hub variants, and character creator.
- Combat runtime systems: 66-card deck runtime (52 playing + 14 skill), 9-card opening hand, one-time mulligan, exact 5-normal-card play legality, optional skill overlay, enemy mirrored turns, enemy intent preview, boss phase transition hook, and fatigue when draw piles run dry.
- Main menu scene plus pause menu overlays in hub/combat.
- 4-encounter run chain: Penitent Warden -> Profane Duelist -> Covenant Seer -> Cathedral Inquisitor.
- Totem run setup from main menu with 3 options and one selection per run.
- One-click editor launch commands under `Tools -> Black Ledger`.
- ScriptableObject contracts for dialogue nodes, cards, items, and game config.
- Editor bootstrap utility that generates scenes, authored prefabs, material passes, sample assets, and build settings.
- Edit mode + play mode tests for thresholds, deterministic death logic, scene flow exits, chain progression, and save rehydration.

## Unity setup (exact steps)

1. Open Unity Hub.
2. Use Unity Editor version **2023 LTS** (or the closest installed 2023 LTS patch).
3. Click **Add project from disk** and choose:
   - `/Users/dylandahl/Desktop/Game-1`
4. Open the project and let package import finish.
5. In Unity, open menu:
   - `Tools -> Black Ledger -> Bootstrap Vertical Slice`
6. Wait for completion dialog. This generates:
   - `Assets/Scenes/MainMenu_BlackLedger.unity`
   - `Assets/Scenes/Hub_Undercathedral.unity`
   - `Assets/Scenes/Combat_Sandbox.unity`
   - Sample dialogue/card/item ScriptableObjects
   - Authored prefabs for hub player, sin NPCs, portal, combat proxies, and combat stage
   - Material passes under `Assets/Materials`
   - `Assets/Prefabs/UI/CombatCard.prefab`
   - Build Settings scene list
7. Easy launch options:
   - `Tools -> Black Ledger -> Bootstrap + Open Main Menu`
   - `Tools -> Black Ledger -> Play MVP` (opens main menu and enters Play mode)
8. If launching manually, open `Assets/Scenes/MainMenu_BlackLedger.unity` and press Play.

## How to play/test in editor

### Hub

- Move: `W`, `A`, `S`, `D`
- Interact: `E`
- Pause/settings menu: `Esc`
- Debug overlay toggle: `` ` `` or `F1`
- NPCs: Greed, Wrath, Pride, Lust (each with one dialogue node and two choices)
- Portal: interact with `Portal_Starter` to load `Combat_Sandbox`
- Character creator panel is in the hub UI and updates player body/hair/skin tone live
- Character creator supports cycle controls, presets, and randomize

### Combat sandbox

- Deck: 66 total cards per combatant (52 playing cards + 14 skill cards)
- Opening hand: 9 cards
- Mulligan: one time per combat, replace up to 4 selected cards
- Turn draw: draw 1 each turn; each Ace drawn grants bonus draw(s)
- Play rule: select exactly 5 normal cards, optional 1 skill overlay, then press `Play Selected Hand`
- Controls: `Play Selected Hand`, `End Turn`, `Mulligan Selected` (one-time)
- No emergency hand refill when low on normal cards
- Fatigue starts only when draw pile is empty and escalates each turn-end
- Boss encounter (`Cathedral Inquisitor`) switches to Phase II at low HP with stronger pressure
- Combat UI now includes `EnemyIntent` preview and a last-5 `Event Log` panel
- Hover card: lift + scale + front sort
- Play animation: selected cards animate to center then discard
- Pause/settings menu: `Esc`
- Run chain default: 4 encounters
- Exit behaviors:
  - Enemy reaches 0 HP -> next encounter until chain complete, then return to hub
  - Player reaches 0 HP -> Death return path (Contraband removed)
  - Play `Black Recall` skill overlay -> Rare-item escape return path
- Optional debug buttons:
  - `Sim Death`
  - `Sim Victory`
  - `Debug Boss` (force boss archetype instantly)
- Keyboard debug shortcut:
  - `F8` in combat forces boss profile for quick iteration

### Main menu

- Scene: `Assets/Scenes/MainMenu_BlackLedger.unity`
- Buttons: `Start Run`, `Combat Sandbox`, `Settings`, `Quit`
- `Start Run` opens totem selection (pick 1 of 3) before entering hub

## Save data

- Save file path:
  - `Application.persistentDataPath/black_ledger_save.json`
- Save schema includes:
  - `saveVersion`
  - `alignment`
  - `flags`
  - `npcStates` (stub)
  - `inventory` (stub + deterministic death filtering)
  - `characterSelection`
- Save is versioned (`SaveService.CurrentVersion`) and upgraded on load via `UpgradeToLatest`.

## Settings data

- Settings file path:
  - `Application.persistentDataPath/black_ledger_settings.json`
- Stored fields:
  - master/music/sfx volume
  - fullscreen toggle
  - resolution index
  - quality level

## Extension guide

### Add dialogue nodes/choices

1. Create a new asset:
   - `Create -> Black Ledger -> Dialogue -> Dialogue Node`
2. Fill fields:
   - `speakerName`, `text`, `choices`
3. For each choice set:
   - `choiceText`
   - `alignmentDelta`
   - `requiredFlag` (optional)
   - `grantedFlag` (optional)
   - `nextNode` (optional)
   - `endsDialogue`
4. Assign the node to an NPC's `NpcInteractable.startingDialogue`.

### Add portal locks

1. Add `PortalInteractable` to a hub object with trigger collider.
2. Configure requirement fields:
   - `targetSceneName`
   - `requiredFlag` (optional)
   - `requireTier` and `requiredTier` (optional)
3. Ensure player `HubInteractor` can overlap the portal trigger.

### Add cards

1. Create card asset:
   - `Create -> Black Ledger -> Cards -> Card Definition`
2. Fill:
   - `cardId`, `displayName`, `description`
   - For skills: set sin/role/rarity/overlay/effects
3. Add skill cards to:
   - `GameConfig.skillCardPool`
4. Add skill subsets per enemy in:
   - `EnemyArchetypeProfileSO.skillCards`

### Add items and death behavior

1. Create item asset:
   - `Create -> Black Ledger -> Items -> Item Definition`
2. Choose category enum:
   - `PermanentUnlock`, `Soulbound`, `Contraband`, `CarryInGear`, `QuestToken`
3. On death, `DeathResolutionService` removes only `Contraband` entries.

### Add character presets

1. Create preset asset:
   - `Create -> Black Ledger -> Character -> Character Preset`
2. Set `bodyType`, `hairIndex`, and `skinToneIndex`.
3. Add the preset asset to `CharacterCreatorController.presets` on the player prefab.

## Test execution

Use Unity Test Runner:

1. Open `Window -> General -> Test Runner`
2. Select `EditMode`
3. Run tests in `BlackLedger.EditModeTests`
4. Select `PlayMode`
5. Run tests in `BlackLedger.PlayModeTests`

Included tests cover:

- Alignment tier thresholds and clamp behavior
- Flag duplicate grant behavior
- Deterministic death resolution (Contraband only)
- Save deserialize/upgrade defaults
- Scene flow exit reasons and load targets
- 4-encounter chain progression behavior
- Save-state rehydration after simulated combat/hub transitions

## Notes

- Placeholder geometry is still used, but now delivered through reusable authored prefabs + material passes for faster iteration.
- Uses old Input Manager (`Input.GetAxis` + `KeyCode.E`).
- Cinemachine is included and used for angled follow camera and combat shake hook.

## Asset research starter

- Curated package shortlist (scenes, characters, UI, fonts, VFX):
  - `ASSET_PACKAGE_SHORTLIST.md`

## Visual browser testing (Playwright)

This repo now includes an easy visual test path for Unity WebGL output.

### Quick path

1. Run from Unity menu:
   - `Tools -> Black Ledger -> Visual Tests -> Settings` (set Unity path once)
   - `Tools -> Black Ledger -> Visual Tests -> Preflight Check`
   - `Tools -> Black Ledger -> Visual Tests -> Run Visual Tests (One Click)`
   - Optional shortcuts: `Run Visual Tests (Full Suite)`, `Run Visual Tests (Hub Quick One Click)`, `Run Hub Visual Test`, `Run Combat Visual Test`
2. Or double-click:
   - `/Users/dylandahl/Desktop/Game-1/run_visual_tests.command` (quick hub-only default)
   - `/Users/dylandahl/Desktop/Game-1/run_visual_tests_full.command` (full suite)
3. If WebGL build is missing, the workflow auto-attempts Unity WebGL build.
4. Review output:
   - Screenshots: `artifacts/playwright/screenshots`
   - HTML report: `artifacts/playwright/report/index.html`

### Baseline snapshots (visual regression)

The suite compares current frames against baseline images with per-scene thresholds:

- Hub baseline (`hub/hub-idle.png`) max diff ratio: `0.03`
- Combat baseline (`combat/combat-idle.png`) max diff ratio: `0.035`

First time only, generate baselines:

- Unity menu: `Tools -> Black Ledger -> Visual Tests -> Update Screenshot Baselines`
- Or command: `npm run visual:baseline`

### Optional MCP browser agent

Official Microsoft package used:

- Repo: [microsoft/playwright-mcp](https://github.com/microsoft/playwright-mcp)
- Server command: `npx @playwright/mcp@latest`

If needed, verify MCP registration:

1. Run `codex mcp list`
2. Confirm server name `playwright` is enabled

### Helpful scripts

- `npm run visual:doctor` checks if `Build/WebGL/index.html` exists.
- `npm run visual:deps` installs npm dependencies only when missing, then ensures Playwright Chromium is present.
- `npm run visual:build` builds Unity WebGL output automatically using Unity CLI.
- `npm run visual:build:fast` runs fast visual build mode (strips heavy shader variants for faster iteration).
- `npm run visual:build:hub` runs fast hub-only WebGL build.
- `npm run visual:setup` installs Playwright + Chromium.
- `npm run visual:test` runs visual smoke tests.
- `npm run visual:test:quick` runs quick hub-only test (default one-click path).
- `npm run visual:test:hub` runs only the hub visual baseline test.
- `npm run visual:test:combat` runs only the combat visual baseline test.
- `npm run visual:baseline` updates screenshot baseline files.
- `npm run visual:report` opens HTML test report.
