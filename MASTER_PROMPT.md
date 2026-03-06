# Master Codex Prompt (hub + portals + combat sandbox + character creator)

Use this as the "generate project" prompt in Codex:

Build a Unity 2022/2023 LTS URP 3D prototype for The Black Ledger.

Goal: deliver a playable vertical slice with a Hades-style angled top-down hub, NPC dialogue + alignment + hub variants + save/load, plus a combat sandbox scene with Balatro-style hand fan layout and Hearthstone-like card play feedback (animations + VFX), and an MVP character creator.

## SCENES:

1) Hub_Undercathedral (playable)  
2) Combat_Sandbox (playable)  
Implement additive-safe scene loading (simple SceneManager.LoadScene by name is fine for MVP).

## FOLDER STRUCTURE:

Assets/  
  Scenes/  
  Scripts/  
    Systems/  
    Hub/  
    Combat/  
    UI/  
    Data/  
  ScriptableObjects/  
    Dialogue/  
    Items/  
    Cards/  
  Prefabs/  
    Player/  
    NPCs/  
    Portals/  
    UI/  
  Materials/  
  VFX/

## HUB REQUIREMENTS:

- Player controller: WASD movement on XZ plane with acceleration/deceleration.
- Animator states: Idle/Walk/Interact (placeholder clips acceptable).
- Cinemachine fixed angled top-down follow camera (no rotation).
- Interaction system:
  - IInteractable interface
  - Proximity trigger shows UI prompt "E Interact"
  - Press E invokes Interact()
- NPCs: 4 placeholder NPC prefabs in hub: Greed, Wrath, Pride, Lust.
  - Each has npcId + startingDialogue ScriptableObject.
- Dialogue system (ScriptableObjects):
  - DialogueNode: speakerName, text, choices[]
  - DialogueChoice: choiceText, alignmentDelta, requiredFlag, grantedFlag, nextNode, endsDialogue
  - UI: speaker name + text + dynamic buttons for valid choices
  - On select: apply flags + alignment delta + go next/end
- Alignment system:
  - int alignment in [-100,100]
  - tier thresholds: Radiant >= +40, Profane <= -40 else Neutral
  - events for alignment/tier changes
- Flag system:
  - string flags stored in a HashSet
  - HasFlag / GrantFlag
- Hub variants:
  - GameObject groups Variant_Neutral / Variant_Radiant / Variant_Profane
  - URP post-processing Volume objects PP_Neutral / PP_Radiant / PP_Profane
  - HubVariantController toggles them based on AlignmentTier
- Portals:
  - Portal interactable with optional requiredFlag and requiredTier
  - Portal_Starter loads Combat_Sandbox
- Save/Load:
  - JSON save file in Application.persistentDataPath
  - Persist: alignment int, flags list, npcStates dictionary (stub), inventory list (stub), character creator selections
  - Autosave on meaningful changes and load on boot

## CHARACTER CREATOR (MVP):

- UI panel (accessible in hub) with:
  - BodyType: A/B (or Gender M/F)
  - Hair: Short/Long (swap hair prefab)
  - SkinTone: 4 preset tones (material swap or color)
- Apply selections live to player model
- Persist selections in save

## COMBAT_SANDBOX REQUIREMENTS:

- Simple 3D stage: player proxy on left, enemy proxy on right, both idle.
- Combat UI:
  - Hand at bottom using Balatro-like fan/arc layout for N cards (start with 5).
  - Card hover: lift + scale + bring to front.
  - Card click/play: animate to center, resolve, then animate to discard area.
- On resolve:
  - Spawn simple VFX prefab at enemy hit point
  - Enemy hit flash (material tint or emission) briefly
  - Optional camera shake hook (small)
- After playing one card, enable a "Return to Hub" portal/button.

## ITEMS & LOSS (SCAFFOLDING):

- ItemDefinition ScriptableObject with itemId + category enum:
  PermanentUnlock, Soulbound, Contraband, CarryInGear, QuestToken
- Inventory model and deterministic DeathResolution method:
  - Contraband always lost on death if held
  - Others retained for now unless flagged later
No randomness.

## DELIVER:

- Working scenes, scripts, prefabs, ScriptableObjects examples (at least 1 dialogue per NPC, 5 sample cards).
- README with exact run steps, how to add dialogue nodes/choices, how to add portals with locks, and how to extend cards/items.
