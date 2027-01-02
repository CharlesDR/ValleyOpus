# ValleyOpus Status

What exists today, compared with the [design](design/README.md). This is a snapshot: it is overwritten, never kept as a log.

**Latest version on `main`:** `0.1.1`, batch B3 (the Spring playtest, build 2: build 1's `0.1.0` plus the breakdown-time setting and the doc 15a vials), once its PR merges; before that, `0.1.0`.
**Last checked:** 2027-01-01, against the B3 build 2 code: 88 engine and base-pack tests pass and the validator reports zero findings. The mod project itself compiles only on Charles's PC, and **no in-game run of 0.1.x is recorded yet**, so every in-game behaviour newer than alpha.1 is "not verified". In game, alpha.1's spikes were run on 2026-10-19; alpha.2 never had its test pass.

## Live trials

| Trial | What we want to learn | Where | State |
|---|---|---|---|
| **Sink-or-swim builds**: a full 1.0 build played all at once, built from the B2 code | whether the whole loop is fun, and what breaks when every system runs together | `sos.3` (art and look-and-feel) on draft PR #25, the only open trial build; `1.0.0-sos.1` and `sos.2` are on its base branch (PR #23, closed without merging because #25 supersedes it) | `sos.2` is installed on Charles's PC; `sos.3` waits for his play-through. Not merged, so nothing below counts it. Its bundles use the trial setting `EASY_BUNDLES` (every slot 1 Stone, Wood, Fiber or Sap) |

## Feature states

**Built** means a player can use it and it matches the design; **Partial** says what is missing; **Differs** says how. Every row is based on the code on `main`. "Not verified" means the code exists but no in-game check of 0.1.0 has been recorded.

### Core model and items (docs 03, 03a, 03b, 12)
| Section | State |
|---|---|
| 03 The eight Primes | Built: 8 Primes as items (base-pack test) |
| 03 Decomposition model; 12 §2 | Built: profiles, √price units, largest-remainder split, exchange clamp, residue, Aether weighted by source rarity (engine tests). In game: Athanor and Calcinator, not verified |
| 03 Source-diversity rule | Not verified: needs the balance sweep |
| 03 Combination; 12 §3 | Built: the resolver's exact match and the "does this extend the tray?" check (engine tests) |
| 03 Twin routes; 12 §7 | Partial: only the slice's rows |
| 03 Living transmutation: plants only | Not started: no plant recipes yet; the rule holds, since nothing transmutes a creature |
| 03a Tier 0 and the Tier 1 grid | Built: all 36 Tier 1 rows (33 items, 3 Power) and kindling (base-pack test) |
| 03a Dark twins, metals, Tier 3, animal infusions, combat cap | Not started |
| 03a Tier 2 | Partial: 4 of about 25 (Vitrum, Terra Viva, Vigor, Smaltum) |
| 03a Colour stages; 12 §5 | Built: vanilla quality (engine tests) |
| 03a Waste residue; 12 §8 | Built |
| 03b Rules 1 to 4 | Built: no new drops or mine finds were added |
| 03b Reagent Satchel; 16 §4 | Partial: global inventory, auto-collect, picker and tabs exist; Tobin is in, but his capacity upgrades aren't in his shop yet. In game: not verified |
| 03b Rule 5 · Sort order | Built: internal-name sort keys (S11 passed) |
| 12 §1 The things in the model; 12 §4 Conditions | Built for the slice: power, *Heated*/*Cold*, the flower Bonus, the Lab tier test and the darkness GSQ (fixture pack only) |
| 12 §6 Processes (multi-stage) | Not started |
| 12 §9 Hand-made only, gifts and crafting | Partial: crafting recipes for the Bench, five apparatus, two tools and the two slice containers; no hand-made-only items yet |
| 12 §10 Discovery state | Built: discovery keys and `tried:` signatures (engine tests) |
| 12 §11 The per-farm secret recipe | Not started |

### Apparatus, automation and the skill (docs 04, 05, 13)
| Section | State |
|---|---|
| 04 Two ways of working | Partial: engineered (Calcinator) and minor arcane apparatus; no rituals |
| 04 Ley nodes; Gloam Lanterns; late-game blended machines | Not started |
| 04 Adjacency; 13 §1, §1a | Built for six apparatus; the validator enforces the uniqueness rule (engine tests) |
| 04 Automation stance; 07 Discovery gates automation | Built (not verified in game): Automate is required; its generic handler runs our machines, and a machine only runs discovered recipes that are its tasks. S2 with tasks not run |
| 04 The Mystic garden: flower-fed Bonus | Built (not verified in game) |
| 04 Blocks and processes; 13 §7 | Built (not verified in game): the block finder (touching, diagonals, Automate connectors), processes drawn on the Bench, tasks, input chests and no overlap, with patch 10. S21 and S23 not run |
| 13 §2, §3 The 1.0 machine list | Partial: 6 of 14 (Alchemy Bench, Athanor, Alembic, Retort, Hermetic Vessel, Calcinator) |
| 13 §5 Power and heat | Partial: a kindled Athanor heats its whole block, nearest first, up to its cap (not verified in game); no Vapor or Fulgur sources in the slice |
| 13 §6a Which recipe an automated machine runs | Built (not verified in game): tasks from processes drawn on the Bench |
| 13 §9 Late-game scale check | Not verified: it runs with the balance sweep |
| 05 §1 XP sources | Built (not verified in game) |
| 05 §2 Curve and pace; 05 §3 Skill-level unlocks | Partial: levels 1 to 4, with XP banking past 4 (S14 passed); Ash Fertilizer at level 1 and Living Humus at level 2 (not verified in game) |
| 05 §4 Professions | Not started |

### Discovery, codex and hints (doc 07)
| Section | State |
|---|---|
| Ways to discover | Partial (not verified in game): the Bench's Transmute canvas with equipment zones from its block, vials known with their Elements, and assaying. No rituals or workshop research yet. A lone tile can be tried anywhere on the canvas, where D47 has it dropped on an equipment icon (the bare canvas always takes a group) |
| Rituals and hand-made recipes | Not started: no rituals or hand-made-only recipes in the slice yet |
| Celebration | Built: three tiers with the clock frozen (S5 passed) |
| Hints | Partial (not verified in game): the Bench's stir and near-miss cues, NPC hints (Oriel, Tobin, the Curator), Cyprian's four journal pages and the codex's warm cells; divination is in the board but no slice hint costs residue; no Lunar Dream or Finch hints |
| Failure state | Built: residue, a little XP and the "tried" mark |
| Codex depth | Partial: Primes, Tier 1, Tier 2, Apparatus and Unlocks pages; lore text is a placeholder |
| The farm's secret recipe | Not started |
| The shared farm codex | Built: host-owned with sync messages; co-op not verified |

### Products and economy (docs 06, 15)
| Section | State |
|---|---|
| 15 §1, §2, §2a Families, consumables and vials; doc 15a | Partial (not verified in game): the Bench's Infuse tab makes every doc 15a vial of the Elements the slice has (25 potions, 30 elixirs and 25 coatings from 35 Elements) from the Empty Potion Vial, Elixir Flask and Coating Ampule, all three taught by the Bench recipe. Potions stack, the elixir has its own slot, and coatings go on a melee weapon from the inventory or a chest menu for 6 in-game hours. Differs: Lunar Dream's hint is a morning message the codex doesn't keep ([PL25](plan.md#pl25)). Not yet: the other Elements' vials, Alembic "Fill vials", kitchen recipes and the combat-cap sweep ([PL24](plan.md#pl24)) |
| 15 §3 The effect system | Partial (not verified in game): vanilla-stat effects ride on each vial's own buff, and 48 custom handlers run doc 15a's bonuses (doc 15a Technical), including the weak tiers of the Prime signatures Undine's Gift, Stonesense, Tailwind, Fixative, Eruption, Volatile and Quintessence, plus Midas, Savour, Glow and Lunar Dream; S15 not run |
| 15 §3a Tiered effects | Partial: the weak tiers above and Fixative's strong tier (Mercurius Fixus); no other strong tiers yet |
| 15 §4 Fertilizers | Built (not verified in game): Ash Fertilizer and Living Humus as Hermetic Vessel recipes; S15 not run |
| 15 §5 Combat, trinkets and rings | Not started |
| 15 §6 Sellables and prices | Partial: prices derived from inputs (engine tests); the Blacksmith patch can't be checked until metal bars ship |
| 15 §7 Gifts and quest items; §7a Animal infusions; §10 Bundles and contracts | Not started |
| 15 §8 Materials in vanilla systems; §9 Smaltum | Partial: Smaltum dye (passed by eye in S16); no décor |
| 06 Targets and benchmarks | Not verified: the balance sweep has not run |

### World, story and progression (docs 02, 08, 08a, 11, 14, 18)
| Section | State |
|---|---|
| 02 Soft start; 11 The first evening; 14 §1 to §5 (unlocks, rooms, bundles, NPC arrivals, base-game gates) | Partial (not verified in game): Oriel's scene, the workshop with the Entrance Hall and the Furnace Room's three bundles, the starter chain, Tobin's arrival and shop, unlocks with mail flags and recipe grants. Tier II rooms are listed sealed with no bundles. The scene plays on the first Town visit after the CC scene, not two days later; the CC-opening, Quarry bridge and bus flags are not checked in game |
| 02 Pacing targets; 14 §7 Aether pacing; 14 §8 Year 1 at a diligent pace | Partial: Aether yield follows source rarity; pace not measured |
| 08, 08a Story, NPCs and the cast | Partial: Oriel, Tobin and the Curator with draft scripts (PL7), placeholder dialogue and gift tastes |
| 11 The finish line and the Spring loop | Built (not verified in game): every finish-line step is reachable; the walk is `TESTING.md` VO-1 |
| 14 §6 Skill-level unlocks | Partial: see 05 §3 |
| 18 Laboratory and Familiars | Partial (not verified in game): Laboratory T1 at Robin's with its hearth, dark alcove, the Lab mark and bonus (+10% speed, 5% chance of a better stage); T2, T3 and Familiars not started |

### Interface (doc 16)
| Section | State |
|---|---|
| §2, §5 Building blocks, the machine panel | Built (not verified in game): the panel and tooltip show tasks, the block, heat and power |
| §3 The Alchemy Bench (Transmute); §3a The Infuse tab | Built (not verified in game): the shelf, equipment zones, drag or click placement, stir and near-miss cues, and the Infuse worktop with its preview |
| §6 The Processes tab and the block overlay | Built (not verified in game) |
| §7 The codex | Partial: see doc 07 |
| §8 Celebrations and notices | Partial: no codex flourish on milestones, no Cauda Pavonis shimmer, and a merged toast doesn't open the codex |
| §8a Particle effects | Not started: a few one-off sparkles exist (the bundle board, a machine finishing, the Bench, Powder Flash), but no `Vfx` service, list or Element variants (PL26) |
| §10 The bundle board; §15 GMCM options | Built (not verified in game): the board shows only open rooms' bundles; GMCM has the codex key, overlay, notices, the Element row, breakdown time and verbose logging. Breakdown time is read from each player's own config, since the host's farm settings don't sync yet (doc 17 §3c); the other options in the table are not built |
| §9 Finch's shop; §12 Altars and rituals | Not started |
| §11 The Assayer's Lens | Built (not verified in game): the tooltip Element row, icons only with a "?" before assaying and the full profile after |
| §13 Skill, Lab and Familiars; §14 Products and buffs | Partial: skill and buffs only |
| §16 Controller and split-screen | Partial: groundwork in every menu, checked by code review; in-game runs deferred until Charles can run them |
| §17 The hand-action budget | Not verified: the slice report (`valleyopus_report csv`) now counts hand actions; no playtest has fed it yet |
| §18 Strings | Built: every string through i18n, English only |
| §15 The Element icon style option | Built with the Spring playtest build: four styles plus the original, on the content pack's GMCM page; the Bold style has no icon for Anima, Mercurius Philosophorum, Caput Mortuum or Smaltum, which keep the original. In game: not verified |

### Saves and compatibility (doc 17)
| Section | State |
|---|---|
| §2 Multiplayer rules | Partial: host-owned state and sync messages; co-op not verified |
| §4 Satchel storage | Built: a global inventory per player (S12 passed, solo) |
| §6 Uninstall | Partial (not verified in game): Labs are stripped into save data on every save (the S3 fix, not yet re-run); `valleyopus_prepare_removal` moves Satchels, trays and Lab contents into chests; worn items, fertilizer and the GMCM button are not done |
| §7 Compatibility rules | Partial: the Town warp tile passed with and without SVE (S13); SVE items decompose through tags; the touchpoint register's other rows wait for their content |

## Technical design: where the code differs
- **Co-op:** the Bench takes Elements from block chests without the chest's mutex, and a farmhand's drawn processes are saved on that farmhand's screen. Both wait for the co-op runs.

## Known defects
- None confirmed: 0.1.x has had no recorded in-game run. 0.1.1 compiled on Charles's PC on 2027-01-01 (one missing using) and reached the title screen with no errors, every vial patch installed.

## Checks
The latest result of each check. A pass stands until something it covers changes.

| Check | Latest result |
|---|---|
| Engine and base-pack tests (CI) | Pass on `main` |
| Data validator on the base pack | Zero findings (a CI test) |
| S1 staging and `OutputMethod`; S19 ready-time modifiers | Pass (alpha.1) |
| S2 Automate runs our machines | Pass (alpha.1, Automate 2.6.1); with tasks: not run (0.1.0) |
| S21 a Bench inside an Automate group | Not run (0.1.0) |
| S23 patch 10: input chests and end chests | Not run (0.1.0) |
| alpha.2 save into 0.1.0 (the first migration check) | Not run |
| S3 Lab removal | Failed in alpha.1; the fix (strip on save) is in alpha.2, not run |
| S5 hold-up pauses the clock | Pass (alpha.1) |
| S11 sort keys | Pass (alpha.1, clean and with SVE, English and French) |
| S12 global inventory per player | Pass, solo (alpha.1); co-op deferred |
| S13 Town warp | Pass at 53,9 with and without SVE (alpha.1); the real workshop door (0.1.0) not run |
| S14 SpaceCore skill, banking, Mastery | Pass (alpha.1) |
| S16 categories and professions; dye tags | Pass except Blacksmith (alpha.1); the Blacksmith patch is in alpha.2, not testable until metal bars ship |
| S17 Robin's menu with SVE | Pass: the Lab is listed last (alpha.1) |
| S9 frame time with 50 apparatus | Not run (0.1.0) |
| S15 custom buffs and fertilizer | Not run (0.1.1: the spike now drinks a Ros Maialis Elixir) |
| Vial patches 11 and 13–19 (doc 09) and the doc 15a handlers | Not run: TESTING.md VO-1's Potions, Elixirs, Coatings and field steps |
| S6, S7 codex snapping, split-screen viewport | Deferred with the controller and split-screen runs |
| S4, S8, S10, S18, S20 | Wait for the builds that hold them; S8 is settled by D20 |
| Supported versions (doc 09 §15) | Stardew 1.6.15, SMAPI 4.x, Content Patcher 2.4.0, SpaceCore 1.25.0, Automate 2.6.1: checked in alpha.1's runs. Stardew 1.7 is not out (news reports expect 2027) and SMAPI's current 4.5 line is still 4.x (both checked 2026-12-30) |
