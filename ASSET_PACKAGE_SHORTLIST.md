# The Black Ledger - Asset Package Shortlist (Curated)

This list prioritizes dark fantasy/gothic tone, Unity URP compatibility, and rapid MVP integration.

## Quick Theme-Fit Picks (Menus/Settings/Scenes/Creator)

- **Scene fidelity (gothic ruins)**
  - [Dark Fantasy Environment (Souls-Like)](https://assetstore.unity.com/packages/3d/environments/fantasy/dark-fantasy-environment-souls-like-313969)
  - [Medieval Fantasy Ruins - Dark Forest Environment](https://assetstore.unity.com/packages/3d/environments/fantasy/medieval-fantasy-ruins-dark-forest-environment-258405)
- **Fast scene blockout (lighter package)**
  - [GameDev Polygon Kit - Dark Dungeon](https://assetstore.unity.com/packages/3d/environments/dungeons/gamedev-polygon-kit-dark-dungeon-243655)
- **Character creator base**
  - [Fantasy Heroes: Modular Character Creator Kit](https://assetstore.unity.com/packages/3d/characters/fantasy-heroes-modular-character-creator-kit-185676)
- **Menus/settings visual skin**
  - [Gothic UI](https://marketplace.unity.com/packages/2d/gui/gothic-ui-135882)
  - [Fantasy Royal UI — RPG & Adventure Pack](https://assetstore.unity.com/packages/2d/gui/fantasy-royal-ui-rpg-adventure-pack-314227)
- **Combat impact/VFX**
  - [Fantasy RPG Magic Spell Pack](https://assetstore.unity.com/packages/vfx/particles/spells/fantasy-rpg-magic-spell-pack-220687)
  - [Stylized Hit Particle Effects](https://assetstore.unity.com/packages/vfx/particles/stylized-hit-particle-effects-237836)
- **Fonts (dark-gothic friendly)**
  - [Cormorant (GitHub)](https://github.com/CatharsisFonts/Cormorant)
  - [Cinzel Decorative (Adobe Fonts)](https://fonts.adobe.com/fonts/cinzel-decorative)
  - [UnifrakturCook (Google Fonts)](https://fonts.google.com/specimen/UnifrakturCook)

## 1) Environments / Hub + Combat Backdrops

- **Dark Fantasy Environment (Souls-Like)**
  - Link: https://assetstore.unity.com/packages/3d/environments/fantasy/dark-fantasy-environment-souls-like-313969
  - Why: Closest visual match to gothic cathedrals/ruins and dark fantasy mood.
  - Notes: Higher detail and heavier package size.

- **Medieval Fantasy Ruins - Dark Forest Environment**
  - Link: https://assetstore.unity.com/packages/3d/environments/fantasy/medieval-fantasy-ruins-dark-forest-environment-258405
  - Why: Strong atmosphere, modular ruin workflow for hub variant set dressing.
  - Notes: Very large download; plan for optimization passes.

- **GameDev Polygon Kit - Dark Dungeon**
  - Link: https://assetstore.unity.com/packages/3d/environments/dungeons/gamedev-polygon-kit-dark-dungeon-243655
  - Why: Fast iteration, low-poly readability for combat sandbox prototyping.
  - Notes: More stylized than realistic gothic packs.

## 2) Characters / Creator Foundation

- **Fantasy Heroes: Modular Character Creator Kit**
  - Link: https://assetstore.unity.com/packages/3d/characters/fantasy-heroes-modular-character-creator-kit-185676
  - Why: Direct fit for MVP character creator (modular parts + fantasy silhouettes).
  - Notes: Best first pick for rapid creator implementation.

- **GanzSe Modular Hero Kit**
  - Link: https://marketplace.unity.com/packages/3d/characters/humanoids/fantasy/ganzse-modular-hero-kit-322480
  - Why: Deeper modular hero options and newer release cadence.
  - Notes: Heavier and more complex than the Fantasy Heroes kit.

- **Low Poly Character - Monster Creature 2 - Fantasy RPG**
  - Link: https://assetstore.unity.com/packages/3d/characters/creatures/low-poly-character-monster-creature-2-fantasy-rpg-173771
  - Why: Good enemy stand-ins for combat sandbox iteration.
  - Notes: Useful as interim enemy content before custom roster.

## 3) Menus / HUD / Card UI Support

- **Gothic UI**
  - Link: https://assetstore.unity.com/packages/2d/gui/gothic-ui-135882
  - Why: Most directly on-theme for dark gothic menu framing.
  - Notes: Older package; evaluate TMP workflow and scaling.

- **Pixel Art UI (Gothic, RPG, Fantasy)**
  - Link: https://assetstore.unity.com/packages/2d/gui/pixel-art-ui-gothic-rpg-fantasy-266571
  - Why: Strong mood if you want stylized card/menu overlays.
  - Notes: Pixel style; verify visual coherence with 3D assets.

- **Fantasy Royal UI - RPG & Adventure Pack**
  - Link: https://assetstore.unity.com/packages/2d/gui/fantasy-royal-ui-rpg-adventure-pack-314227
  - Why: Newer UI pack with broad menu coverage.
  - Notes: Less grim than strict gothic, but easy to skin darker.

## 4) Fonts (Commercial-safe, Open Source)

- **Cormorant** (display serif)
  - Link: https://github.com/CatharsisFonts/Cormorant
  - License: OFL
  - Use for: Titles, chapter cards, NPC nameplates.

- **UnifrakturCook** (blackletter accent font)
  - Link: https://github.com/cyrealtype/UnifracturCook
  - License: OFL-1.1
  - Use for: Accent headings only (not body text).

- **Cinzel Decorative** (gothic-classical display option)
  - Link: https://fonts.adobe.com/fonts/cinzel-decorative
  - Use for: Alternate title treatment and logo exploration.

## 5) VFX (Card play / hit feedback)

- **Fantasy RPG Magic Spell Pack**
  - Link: https://assetstore.unity.com/packages/vfx/particles/spells/fantasy-rpg-magic-spell-pack-220687
  - Why: Fast spell-hit and card resolve punch-in effects.

- **Stylized Hit Particle Effects**
  - Link: https://assetstore.unity.com/packages/vfx/particles/stylized-hit-particle-effects-237836
  - Why: Immediate enemy impact readability in combat sandbox.

## Suggested Buy Order (Lowest Risk)

1. Fantasy Heroes: Modular Character Creator Kit
2. One UI pack (Gothic UI first)
3. One environment pack (Dark Dungeon for speed OR Souls-Like for fidelity)
4. One VFX pack for hit/resolve feedback
5. Upgrade environment fidelity once combat loop is stable

## Integration Guardrails

- Keep imported assets behind prefab wrappers so replacing packs later is cheap.
- Normalize materials to URP standards early (avoid mixed custom shader pipelines).
- Lock typography system: one title font + one readable body font.
- Import one package per category first; avoid bulk-buying before fit tests.
