# ValleyOpus Status

What exists today, compared with the [design](design/README.md). This is a snapshot: it is overwritten, never kept as a log.

**Latest version on `main`:** `0.1.0-alpha.2`, batch B2 (the bench and the line).
**Last checked:** 2026-12-30, by the weekly audit's spot-check of the code and content on `main` (unchanged since 2026-10-19) and the spike table in `TESTING.md`. CI builds the game-free projects and runs the engine and base-pack tests on every push; they pass on `main`. In game, alpha.1's spikes were run on 2026-10-19. **alpha.2's in-game test pass has no recorded results**, so every in-game behaviour below that is newer than alpha.1 is "not verified". On 2026-12-31 the rows the Bench redesign touches were compared again with the same code.

## Live trials

| Trial | What we want to learn | Where | State |
|---|---|---|---|
| **Sink-or-swim builds**: a full 1.0 build played all at once, built from the B2 code | whether the whole loop is fun, and what breaks when every system runs together | `sos.3` (art and look-and-feel) on draft PR #25, the only open trial build; `1.0.0-sos.1` and `sos.2` are on its base branch (PR #23, closed without merging because #25 supersedes it) | `sos.2` is installed on Charles's PC; `sos.3` waits for his play-through. Not merged, so nothing below counts it. Its bundles use the trial setting `EASY_BUNDLES` (every slot 1 Stone, Wood, Fiber or Sap) |

## Feature states

**Built** means a player can use it and it matches the design; **Partial** says what is missing; **Differs** says how. Every row is based on the code on `main`. "Not verified" means the code exists but no in-game check of alpha.2 has been recorded.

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
| 03b Reagent Satchel; 16 §4 | Partial: global inventory, auto-collect, picker and tabs exist; Tobin's capacity upgrades wait for Tobin. In game: not verified |
| 03b Rule 5 · Sort order | Built: internal-name sort keys (S11 passed) |
| 12 §1 The things in the model; 12 §4 Conditions | Built for the slice: power, *Heated*/*Cold*, the flower Bonus, the Lab tier test and the darkness GSQ (fixture pack only) |
| 12 §6 Processes (multi-stage) | Not started |
| 12 §9 Hand-made only, gifts and crafting | Partial: crafting recipes for the six apparatus and two tools; no hand-made-only items yet |
| 12 §10 Discovery state | Built: discovery keys and `tried:` signatures (engine tests) |
| 12 §11 The per-farm secret recipe | Not started |

### Apparatus, automation and the skill (docs 04, 05, 13)
| Section | State |
|---|---|
| 04 Two ways of working | Partial: engineered (Calcinator) and minor arcane apparatus; no rituals |
| 04 Ley nodes; Gloam Lanterns; late-game blended machines | Not started |
| 04 Adjacency; 13 §1, §1a | Built for six apparatus; the validator enforces the uniqueness rule (engine tests) |
| 04 Automation stance; 07 Discovery gates automation | Differs: Automate's generic handler runs our machines (S2 passed in alpha.1), but the code treats Automate as optional, feeds machines by recipe memory instead of tasks, and lets a hand-loaded machine discover a recipe, holding its output locked until collected |
| 04 The Mystic garden: flower-fed Bonus | Built (not verified in game) |
| 04 Blocks and processes; 13 §7 | Differs: the code has directional chaining (West in, East out, South chests) with a minimal overlay; no blocks, processes or tasks |
| 13 §2, §3 The 1.0 machine list | Partial: 6 of 14 (Athanor, Alembic, Retort, Hermetic Vessel, Calcinator, and an Experiment Table where the design has the Alchemy Bench) |
| 13 §5 Power and heat | Differs: Flamma Viva (kindling) and *Heated* reach only touching machines, and the design reaches the whole block; no Vapor or Fulgur sources |
| 13 §6a Which recipe an automated machine runs | Differs: the code has recipe memory and pinning (a machine repeats the last recipe loaded by hand) where the design has tasks from processes drawn on the Bench |
| 13 §9 Late-game scale check | Not verified: it runs with the balance sweep |
| 05 §1 XP sources | Built (not verified in game) |
| 05 §2 Curve and pace; 05 §3 Skill-level unlocks | Partial: levels 1 to 4, with XP banking past 4 (S14 passed); no recipe grants at levels 1 and 2 yet |
| 05 §4 Professions | Not started |

### Discovery, codex and hints (doc 07)
| Section | State |
|---|---|
| Ways to discover | Differs: the code discovers at an Experiment Table (slots and a Combine button) and by hand-loaded first attempts in machines, plus assaying; the design has the Bench's Transmute canvas, with equipment from its block, as the only place Element recipes are found, rituals learned at level-ups, vials known with their Elements, and recipe sources for other products. No workshop research yet |
| Rituals and hand-made recipes | Not started: no rituals or hand-made-only recipes in the slice yet |
| Celebration | Built: three tiers with the clock frozen (S5 passed) |
| Hints | Partial: flavour text and the codex grid's warm cells; no Bench cues, NPC, journal, divination, Lunar Dream or Finch hints |
| Failure state | Built: residue, a little XP and the "tried" mark |
| Codex depth | Partial: Primes, Tier 1, Tier 2, Apparatus and Unlocks pages; lore text is a placeholder |
| The farm's secret recipe | Not started |
| The shared farm codex | Built: host-owned with sync messages; co-op not verified |

### Products and economy (docs 06, 15)
| Section | State |
|---|---|
| 15 §1, §2, §2a Families, consumables and vials | Differs: the code has Sal Volatile and Vigor drunk straight, and the design fills them into vials first; no empty containers or kitchen recipes yet |
| 15 §3 The effect system | Partial: one custom buff handler (Undine's Gift, weak tier); S15 not run |
| 15 §3a Tiered effects | Not started, beyond Undine's Gift |
| 15 §4 Fertilizers | Differs: the code spreads Caput Mortuum and Terra Viva directly, and the design makes Ash Fertilizer and Living Humus from them; S15 not run |
| 15 §5 Combat, trinkets and rings | Not started |
| 15 §6 Sellables and prices | Partial: prices derived from inputs (engine tests); the Blacksmith patch can't be checked until metal bars ship |
| 15 §7 Gifts and quest items; §7a Animal infusions; §10 Bundles and contracts | Not started |
| 15 §8 Materials in vanilla systems; §9 Smaltum | Partial: Smaltum dye (passed by eye in S16); no décor |
| 06 Targets and benchmarks | Not verified: the balance sweep has not run |

### World, story and progression (docs 02, 08, 08a, 11, 14, 18)
| Section | State |
|---|---|
| 02 Soft start; 11 The first evening; 14 §1 to §5 (unlocks, rooms, bundles, NPC arrivals, base-game gates) | Not started: the workshop is batch B3 |
| 02 Pacing targets; 14 §7 Aether pacing; 14 §8 Year 1 at a diligent pace | Partial: Aether yield follows source rarity; pace not measured |
| 08, 08a Story, NPCs and the cast | Not started |
| 11 The finish line and the Spring loop | Partial: steps 2, 6 and 7 are possible in alpha.2; steps 1, 3, 4 and 5 need B3 |
| 14 §6 Skill-level unlocks | Partial: see 05 §3 |
| 18 Laboratory and Familiars | Not started. The Lab strip on save (doc 17 §6) is built and waits for a Lab |

### Interface (doc 16)
| Section | State |
|---|---|
| §2, §5 Building blocks, the machine panel | Differs: the panel shows recipe memory, the pin and the locked-output sparkle where the design shows tasks and the block (not verified in game) |
| §3 The Alchemy Bench (Transmute); §3a The Infuse tab | Differs: the code has the Experiment Table menu; the three tabs, the shelf, equipment zones, cues and vials are not built |
| §6 The Processes tab and the block overlay | Not started: the code has a minimal chain overlay instead (see 13 §7) |
| §7 The codex | Partial: see doc 07 |
| §8 Celebrations and notices | Partial: no codex flourish on milestones, no Cauda Pavonis shimmer, and a merged toast doesn't open the codex |
| §9 Finch's shop; §10 The bundle board; §12 Altars and rituals; §15 GMCM options | Not started |
| §11 The Assayer's Lens | Differs: before an item is assayed its tooltip shows nothing; the design shows the farm's discovered Elements as icons with a "?" |
| §13 Skill, Lab and Familiars; §14 Products and buffs | Partial: skill and buffs only |
| §16 Controller and split-screen | Partial: groundwork in every menu, checked by code review; in-game runs deferred until Charles can run them |
| §17 The hand-action budget | Not verified: the slice report that measures it is batch B3 |
| §18 Strings | Built: every string through i18n, English only |
| §15 The Element icon style option | Built with the Spring playtest build: four styles plus the original, on the content pack's GMCM page; the Bold style has no icon for Anima, Mercurius Philosophorum, Caput Mortuum or Smaltum, which keep the original. In game: not verified |

### Saves and compatibility (doc 17)
| Section | State |
|---|---|
| §2 Multiplayer rules | Partial: host-owned state and sync messages; co-op not verified |
| §4 Satchel storage | Built: a global inventory per player (S12 passed, solo) |
| §6 Uninstall | Partial: Labs are stripped into save data on every save (the S3 fix, not yet re-run); the "prepare for removal" command is batch B3 |
| §7 Compatibility rules | Partial: the Town warp tile passed with and without SVE (S13); SVE items decompose through tags; the touchpoint register's other rows wait for their content |

## Technical design: where the code differs
- **Doc 22 citations.** Four files still cite doc 22, which is retired: `Spikes.cs`, `SpikeRunner.cs`, `BasePackTests.cs` and the Spikes pack's `content.json` (comments only).
- **Sealed runs:** alpha.2's own notes say a sealed run ignores speed-up modifiers. Which design section this departs from isn't confirmed yet; the plan item checks it.
- **The Bench redesign (2026-12-31).** The code predates it: it has the Experiment Table, directional chaining with its route module, recipe memory and pinning, the locked-output store with its timer patch, and Automate as an optional integration. The "Differs" rows above for doc 04, 07, 13 and 16 all come from it, and [PL23](plan.md#pl23) brings the code in line.
- **Flamma Viva** is one recipe, made on the Experiment Table or the Athanor, where doc 11's kindling has Ignis + Ignis on the Athanor.
- The "Differs" row for 16 §11 comes from the same build.

## Known defects
- None confirmed on `main`: alpha.2 has had no recorded in-game run. The differences above are deliberate and listed for a decision in the [plan](plan.md).

## Checks
The latest result of each check. A pass stands until something it covers changes.

| Check | Latest result |
|---|---|
| Engine and base-pack tests (CI) | Pass on `main` |
| Data validator on the base pack | Zero findings (a CI test) |
| S1 staging and `OutputMethod`; S19 ready-time modifiers | Pass (alpha.1) |
| S2 Automate runs our machines | Pass (alpha.1, Automate 2.6.1); re-run with tasks once the Bench is built |
| S21 a Bench inside an Automate group | Not run: waits for the Bench |
| S3 Lab removal | Failed in alpha.1; the fix (strip on save) is in alpha.2, not run |
| S5 hold-up pauses the clock | Pass (alpha.1) |
| S11 sort keys | Pass (alpha.1, clean and with SVE, English and French) |
| S12 global inventory per player | Pass, solo (alpha.1); co-op deferred |
| S13 Town warp | Pass at 53,9 with and without SVE (alpha.1); re-check on the real workshop in B3 |
| S14 SpaceCore skill, banking, Mastery | Pass (alpha.1) |
| S16 categories and professions; dye tags | Pass except Blacksmith (alpha.1); the Blacksmith patch is in alpha.2, not testable until metal bars ship |
| S17 Robin's menu with SVE | Pass: the Lab is listed last (alpha.1) |
| S9 frame time with 50 apparatus | Not run (alpha.2) |
| S15 custom buffs and fertilizer | Not run (alpha.2) |
| S6, S7 codex snapping, split-screen viewport | Deferred with the controller and split-screen runs |
| S4, S8, S10, S18, S20 | Wait for the builds that hold them; S8 is settled by D20 |
| Supported versions (doc 09 §15) | Stardew 1.6.15, SMAPI 4.x, Content Patcher 2.4.0, SpaceCore 1.25.0, Automate 2.6.1: checked in alpha.1's runs. Stardew 1.7 is not out (news reports expect 2027) and SMAPI's current 4.5 line is still 4.x (both checked 2026-12-30) |
