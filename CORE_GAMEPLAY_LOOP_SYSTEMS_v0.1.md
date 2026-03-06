# Core Gameplay Loop & Systems (Working Design Spec v0.1)

Project: **The Black Ledger**
Engine target: **Unity URP**

## 1) Game Identity

### Genre blend
- Roguelike
- Deckbuilder
- Poker-hand-based combat
- Morality-driven progression
- NPC arc-driven specialization

### Combat feel targets
- 1v1 battlefield framing (Hearthstone-like readability)
- Character action presentation with impactful feedback (Hades-like energy)
- Hand readability and combinatorial emphasis (Balatro-style fan layout)
- Skill cards overlay onto poker hands to modify outcomes

## 2) Core Combat System

### Baseline rules
- Player HP: `100`
- Standard enemy HP: `100`
- 1v1 engagements
- Turn flow:
  1. Draw cards
  2. Form poker hand
  3. Optionally apply skill card
  4. Resolve effects
  5. Enemy turn
- Target encounter length: `4-8` turns average (longer for bosses)

### Base poker hand damage

| Hand Type | Base Damage |
|---|---:|
| High Card | 2 |
| Pair | 5 |
| Two Pair | 8 |
| Three of a Kind | 10 |
| Straight | 12 |
| Flush | 15 |
| Full House | 20 |
| Four of a Kind | 25 |
| Straight Flush | 30 |

### Rank scaling
- Add `+1` damage per rank above `5`
- Example:
  - Pair of 3s = `5`
  - Pair of Jacks = `5 + 6 = 11`

### Suit flavor layer (optional)
- Hearts: `+2` healing
- Spades: `+10%` crit chance
- Diamonds: `+1` energy
- Clubs: `+1` shield
- Constraint: suit effects must not overpower hand hierarchy

## 3) Skill Card System

### Core mechanic
- Skill cards are played on top of a poker hand
- Skill cards modify hand resolution; they do not replace base hand damage

### Rarity tiers

| Rarity | Color | Design Goal |
|---|---|---|
| Common | Green | Simple modifier |
| Rare | Blue | Tactical utility |
| Epic | Purple | Build-defining |
| Legendary | Orange | Run-defining |

### Example archetypes
- Pair: healing/shield/poison/echo/sacrifice/royal conversion
- Three-of-a-kind: multi-hit, poison burst, lifesteal style
- Straight: momentum, rush, dodge utility
- Flush: elemental add-ons, siphon, cascading effects
- Full house: reset/cleanse/refill effects
- Four-of-a-kind: execute/silence/destruction utility
- Straight flush: run-defining legendary effects

## 4) Totem / Joker System

- Passive modifiers that alter deck behavior
- Examples:
  - Convert one card per turn to wild
  - Pairs gain bonus damage
  - Straights cost less energy
  - Poison duration extension
  - Low-HP draw boost
- Totems are rare, NPC-linked, and build-defining

## 5) Morality System -> Gameplay Styles

Sins as build identities:
- Pride: taunt, reflection, multi-attack control
- Wrath: burst, multi-hit, risk/reward
- Greed: resource generation, draw scaling
- Envy: copy/steal effects
- Sloth: delayed burst, ramp, defensive scaling
- Gluttony: play-volume scaling, buff consumption
- Lust: charm/control/confusion style (non-explicit tone)

Morality shifts should drive:
- Visual character changes
- Unique final bosses
- Three endings: Light, Dark, Neutral

## 6) Run Structure

### Main core run
- Goal: teach loop, establish morality drift, unlock full structure
- Structure: 3-4 major sections + section bosses + final boss

### Gauntlet mode (post-core)
- 4 themed gauntlets
- Multi-stage escalating challenge
- Narrative continuation, non-linear order

### NPC arcs
- 7 stages each, stage 7 as finale boss
- Rewards every stage
- Major rewards at stages 3 and 6
- Unique legendary at stage 7

### Endless mode
- Unlock after first full core clear
- Infinite scaling + leaderboard-ready structure

## 7) Difficulty Philosophy

Scale difficulty through:
- Enemy deck complexity
- Better enemy hand usage
- Enemy totem use
- Multi-phase bosses
- Status effect pressure

Avoid pure HP inflation as primary difficulty lever.

## 8) Visual Direction

- Painterly 3D / 2.5D
- Mythic stylization
- Strong silhouettes
- High-contrast lighting
- Burst feedback on impact moments

References:
- Character/action tone: Hades
- Combat UI readability: Hearthstone + Balatro

## 9) Implementation Priority for Codex

### Phase 1
- 52-card runtime deck
- Hand evaluator
- Base damage calculation
- HP and turn loop

### Phase 2
- Skill overlay logic
- Status effect system
- Totem passive framework

### Phase 3
- Enemy AI decisioning
- NPC arc progression hooks
- Morality tracking expansion

### Phase 4
- Gauntlet systems
- Endless scaling
- Ending resolution

## North Star

- Base poker hands define damage
- Skill cards define identity
- Totems define builds
- Morality defines destiny
