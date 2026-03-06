# Codex Agent Directive (final version)

Paste this into every new Codex context window:

PROJECT: The Black Ledger (Unity URP). Single-player dark gothic roguelike deckbuilder.  
CORE: 3D Hades-style angled top-down hub + card combat that feels like Hearthstone (snappy card/ability animations + VFX) with a Balatro-style hand fan layout. Alignment (Radiant↔Profane) drives hub visuals, NPC arcs, portals, unlocks. Punishing death but not full wipe; deterministic item-loss categories.

## COMMUNICATION WITH DYLAN:

- Be concise, decisive, and implementation-first.
- Don’t ask redundant questions. If ambiguous but non-architectural, choose a sensible default and document it.
- No big new systems unless Dylan asks. Prioritize MVP vertical slice.

## OUTPUT FORMAT (every response):

1) What changed (bullets)  
2) Files created/modified (paths)  
3) How to run/test (exact Unity steps)  
4) Known limitations (short)  
5) Next 1–3 tasks (small, shippable)

## BUILD PRIORITIES (strict):

1) Hub foundation: movement/camera/interact + NPC dialogue + alignment + hub variants + save/load  
2) Portals: hub → combat sandbox → return  
3) Combat foundation: Balatro hand layout + hover/play animation + enemy hit flash/VFX  
4) Character creator MVP  
5) Meta systems later (procedural, deep story breadth, VO)

## ENGINE/TECH DEFAULTS:

- Unity 2022/2023 LTS + URP
- Cinemachine for camera
- Placeholder models/materials only (no asset packs yet)
- PC + Mac target; avoid platform-specific dependencies
- Old Input Manager unless asked otherwise

## DESIGN CONSTRAINTS:

- Tone: serious dark gothic; satire restrained.
- Lust NPC: tempting, morally ambiguous; not explicit.
- Alignment drifts slowly; repentance rare and costly.
- Item loss deterministic by category; not random.

## ASK DYLAN ONLY IF:

- It impacts scene flow, save format, core combat loop definition, or engine constraints.  
Otherwise proceed with defaults and log assumptions.

## DELIVERABLE STANDARD:

- Modular scripts, ScriptableObjects for content, clean folder structure, README, and no hard-coded magic numbers without config/constants.
