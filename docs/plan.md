# ValleyOpus Plan

What we do next. Every gap between the [design](design/README.md) and [Status](status.md) has an item here, and every item closes a gap, fixes a defect, reduces a named risk or answers a question. Charles owns the order: **Now** is being built or next up, **Next** is approved and in order, **Later** is approved but not ordered.

Ids are stable and never reused: PL for plan items, Q for open questions, ID for ideas. "Trial" marks work that tests an idea without changing the design.

## Now

<a id="pl3"></a>**PL3 · Trial: play through sos.3** (draft PR #25). Charles plays; Claude sorts the feedback into bugs, design changes, questions and ideas. The trial's `EASY_BUNDLES` setting stays on for trial rounds and must be off in any build meant for others.
Done when: the feedback list is sorted and each part has a home. Blocked by: Charles's play-through.

<a id="pl6"></a>**PL6 · Batch B3: the workshop = build 1 (`0.1.0`).** Delivers doc 11's finish line (through the Bench, [PL23](#pl23)), doc 14 §2 and §4 (the Entrance Hall, the Furnace Room, Tobin), doc 16 §10 and §15, doc 17 §6 and doc 18's Laboratory T1. Scope details are under [Build 1 scope](#build-1-scope).
- `World`: the Town warp behind the CC (vanilla and SVE), the one-screen workshop map with the Entrance Hall and the Furnace Room's area in both states (doc 14 §2), Laboratory T1 at Robin's with hearth, alcove and the Lab Bonus.
- The bundle board (our own, D20) in vanilla's bundle style, showing only open rooms' bundles (doc 16 §10), the Furnace Room's three bundles, `Unlocks` with mail flags and recipe grants.
- Oriel, Tobin and the Curator, workshop-bound; the soft-start cutscene, the Furnace Room scene, Tobin's arrival, the Lab blueprint mail, the five-quest starter chain, the Cyprian journal pages and the slice hints. **Draft scripts** are written for this batch (Charles rewrites them, [PL7](#pl7); doc 20 replaces the rest later).
- GMCM page, the slice report CSV, "prepare for removal", the full `TESTING.md` (setup per configuration, log locations, commands, low-confidence areas, bug template).
- **Done when:** the doc 11 finish line is walked on configurations 1, 2 and 3 (CC route on 1 and 2, Joja late install on 3); the uninstall test passes on configuration 1; an `alpha.2` save carries into `0.1.0` (the first migration check); CI is green and the validator reports zero findings; the spike table has every build-1 spike filled.
- Also in this batch: verify the CC-opening event ID and the Quarry bridge and bus repair flags on both routes (doc 14 §5); the checks alpha.2 never ran (the S3 fix, S9 with 50 apparatus, S15); PL5 and PL23.
Built on branch `claude/project-thread-bhrkyw` (Charles's yes, 2027-01-01). Blocked by: the first compile on Charles's PC, then his runs of `TESTING.md` configurations VO-1 to VO-3. Not in it yet: worn items, fertilizer and the GMCM button for "prepare for removal" (doc 17 §6), and Tobin's Satchel upgrades (doc 03b).

<a id="pl23"></a>**PL23 · Build the Bench redesign.** Brings the code in line with doc 07 (Ways to discover, Rituals and hand-made recipes, Discovery gates automation), doc 12 §3, doc 13 §2, §3, §6, §6a and §7, doc 15 §2a, doc 16 §3, §3a, §5 and §6, doc 09 §14 (patch 10) and doc 17 §5h. In: the Alchemy Bench's three tabs (Transmute: the canvas, an Elements-only shelf from the inventory, Satchel and block chests, equipment zones from its block, the cues; Infuse: vials with a preview; Processes: drawing, tasks, input chests and no overlap, with patch 10), block-wide power and heat, the empty containers, the block finder, tasks, Automate as a required dependency, and the save step that turns Experiment Tables into Benches. Out: directional chaining and its route module, recipe memory and pinning, the locked-output store and its timer patch (doc 09 §13 patch 8).
Done when: Status has no "Differs" rows from the redesign; S2 is re-run with tasks, S21 passes, and S23 passes or its fallback is taken; an `alpha.2` save loads with its Tables as Benches. Built in B3; waits for those in-game checks. Still owed: D47, a lone tile is tried only when dropped on an equipment icon; B3 accepts one anywhere on the canvas.

<a id="pl5"></a>**PL5 · The tooltip Element row** (doc 16 §11): before an item is assayed, its tooltip shows the farm-discovered Elements as icons with no amounts, plus a "?"; assaying adds the units and clears the "?".
Done when: Status shows doc 16 §11 as Built after B3's in-game check. Built in B3; waits for its in-game check.

## Next

<a id="pl7"></a>**PL7 · Charles rewrites the cutscene scripts** (the soft start, the Furnace Room scene, Tobin's arrival); the draft dialogue is awkward. Owner: Charles. B3 ships drafts until then, and doc 20 replaces the rest later.
Done when: the scripts in the build are his. Blocks: nothing in code.

## Later

**Builds after build 1, in this order** (each is one season of a diligent Year 1, following doc 14's room tiers; villager dialogue and the sweep's tooling grow a little in every build rather than all waiting for build 5):

<a id="pl8"></a>**PL8 · Build 2, Summer.** Tier II rooms (Cistern, Library): Process Vat, Press, Boiler, Lightning Coil, the Bench's three-tile groups, Sorenson's contracts, Hesper and her Ley Tap; the Spring and Summer arrivals Finch, Ivo, Delta, Lark and Agnes; professions at level 5; the SVE integration pack. New spike: S20. Delivers: doc 14 Tier II and §4, doc 13 §3, doc 05 §4, doc 15 §10. Done when: its rooms' finish line is walked in the test configurations.

<a id="pl9"></a>**PL9 · Build 3, Fall.** Tier III (Sanctum, Undercroft): Ritual Altar, Gloam Lantern, dark twins, Lab T2, the Witch. New spike: S4. Delivers: doc 14 Tier III, doc 04 Gloam Lanterns, doc 03a dark twins, doc 18 T2. Blocked by: Q2.

<a id="pl10"></a>**PL10 · Build 4, Winter.** Tier IV (Observatory, Crystal Vault): Circle Sigil, ley nodes, Lab T3 and the Familiars; Bennet and the Pelican (after the bus repair) and Agnes's Quarry Crucible (after the Quarry bridge), whose base-game gates usually open by Winter. New spikes: S10, S18, S9 in full. Delivers: doc 14 Tier IV and §4–§5, doc 04 ley nodes, doc 18 T3 and §3–§4.

<a id="pl11"></a>**PL11 · Build 5, the Great Work.** Capstones (doc 19), the remaining tie-ins, villager integration (doc 20), commissioned art (doc 21), the balance sweep. Blocked by: Q18, Q25, Q26.

**Not ordered:**

<a id="pl24"></a>**PL24 · Vials by container, the rest** (doc 15 §2a, doc 15a). Build 0.1.1 has the rules and the vials of every Element the slice has; still to do: the vials of each Element not yet in a build (Tenebrae, Mors, Perditio, Balsamum, Panacea, Cinis Phoenicis, Aqua Vitae, Ectoplasm, Gelum, Venenum, Pulvis Pyrius, Aqua Regia, Argentum) in the build that ships each, the Alembic's "Fill vials" task per form, and the strong tiers that have a carrier.
Done when: Status shows doc 15 §2a and doc 15a as Built for the Elements in a build, after the in-game vial steps pass, and the sweep reports each coating and elixir against the combat cap. Blocks: nothing else.

<a id="pl25"></a>**PL25 · Lunar Dream keeps its hint in the codex** (doc 15 §3, doc 07 Hints). 0.1.1's Luna Elixir shows a morning message naming one undiscovered recipe's operation and apparatus, and the codex doesn't keep it (Charles: a fine workaround for now, fix it once codex hints exist). Once doc 07's hint pool is built, the dream draws its hint from that pool and the codex keeps it, never repeating.
Done when: a Lunar Dream hint appears in the codex like any other hint, and Status drops its "Differs". Blocks: doc 07's hint pool (the Hints row's later column).

<a id="pl12"></a>**PL12 · Content pass** (docs 19 and 20). Player-facing text names quality the vanilla way (doc 16 §2).
- The six profession signature recipes, each with inputs and adjacency that overlap no existing recipe, and the odd-level conveniences at levels 1, 3, 7 and 9 (doc 05).
- Effect and infusion carriers: the Primes' and Tier 3 Elements' vials (doc 15a covers Tiers 1 and 2), which item carries Kindled (Ignis's self-pair is power, so it has no vials), and recipes for the new items (Midas Draught, Hourglass, the worn and placed items, Brimstone Egg, Golden Fleece); Giant's Catalyst and Divining Rod rows; gift tastes for the gift products (doc 15).
- Capstone effects for Perpetuum Mobile, Lapis Philosophorum and the other Tier 3 items (doc 19, after Q18).
- Hint wording and counts per recipe (doc 20, from doc 07).
- Bundle contents, rewards and NPC arrival scenes, and the contract-reward list (doc 20, from doc 14).
- The opening cutscene spec (doc 02); Familiar gift lists and heart events (doc 20, from doc 18).
Done when: each row passes the validator and its doc's checks. Each part joins the build that needs it.

<a id="pl13"></a>**PL13 · Art and sound** (doc 21): icons, overlay shapes, the Bench's three tabs and the three vial shapes, and task icons (doc 13 §6a, §7; doc 16 §3, §5–§6), the anticipation beat; the Element icons now come in four player-picked styles from Charles's sheet (doc 16 §15), and which one 1.0 keeps, or whether the option stays, is his call after play; then the commissioned art before the 1.0 publish (doc 01 Releases).

<a id="pl14"></a>**PL14 · Balance sweep** (doc 06): build its tooling (it grows from the engine, doc 09 §12), compute the vanilla benchmarks, refine doc 03b's item census, and run it whenever data changes. Items it owes: every Lab, Familiar, perk and price number (docs 05, 15, 18); whether Lab T1's 25,000g is reachable in late Spring Y1 (the slice report measures it, doc 11 §4); recalibrating the Tier IV bundles, whose stretch assumed a Fall Quarry bridge though on the CC route it usually comes in Winter (doc 14 §3); Aether yield by source rarity (placeholder 1 : 15–20 per item; docs 03, 14 §7). Settles Q5, Q12, Q14, Q22, Q23.

<a id="pl15"></a>**PL15 · Lore check** (doc 08): read the vanilla and SVE wiki entries for every villager with a planned alchemy angle, and the Alecto the Witch, Ridgeside Village and East Scarp pages for tie-in spots and map edits to avoid. Done when: each angle and tie-in spot is checked. Blocks: PL12's villager lines.

<a id="pl16"></a>**PL16 · Deferred in-game tests:** controller, split-screen and online co-op (doc 17 §8b), with spikes S6 and S7; S9's frame time in a full T3 Lab. Blocked by: Charles being able to run them.

<a id="pl17"></a>**PL17 · Test configuration 8:** pick the fertilizer mod and the machine-harvesting mod that stand in for their kind, from the Nexus ranking, when the configuration is first used (doc 17 §8).

<a id="pl18"></a>**PL18 · Touchpoint register:** add each Familiar meeting place, ley-node site, hidden-area entrance and Hesper's spot as it is chosen, and check it against SVE, RSV and East Scarp (doc 17 §7a). Linked: Q17, Q20, Q39.

<a id="pl19"></a>**PL19 · Dependency re-checks** (doc 09 §15): Stardew 1.7's status and what it changes for us; macOS and Linux; GMCM, Lookup Anything, Better Crafting and the three unchecked tie-ins; whether SpaceCore custom-skill XP feeds 1.6 Mastery XP, and whether Walk of Life's resets see SpaceCore professions (doc 05 Technical). Reduces the risk that a game or framework update breaks the mod unnoticed.

<a id="pl20"></a>**PL20 · Celebration extras** (doc 16 §8): the codex flourish on milestones (it needs a safe moment to open, such as after the Bench closes), the Cauda Pavonis shimmer on the first quality raise (needs a hook for it), and a merged "3 new discoveries" toast that opens the codex; also the look of ley-node markers and Finch's wagon. Each joins the build that ships its system.

<a id="pl26"></a>**PL26 · Particle effects** (doc 16 §8a). Once Q50 settles the list: the `Vfx` service first, then each effect joins the build of the feature it belongs to, and each Element variant is added when an effect needs it. The one-off sparkles already in 0.1.x (the bundle board, a machine finishing, the Bench, Powder Flash) move onto the service.
Done when: every effect on the list plays in game, Reduced motion turns them all off, and S9's frame time holds with the cap. Blocked by: Q50.

<a id="pl21"></a>**PL21 · 2.0.** Everything doc 01's Releases table puts in 2.0, planned once 1.0 is out.

## Build 1 scope

Moved from doc 11. Doc 11 keeps the first season as designed; this is what build 1 ships and checks.

### 1 · In and out
| System | In the slice | Out (later builds) |
|---|---|---|
| **Primes** (doc 03a) | all 8, as items | — |
| **Decomposition** (docs 03, 12 §2) | the full engine: tag weights for every Spring-obtainable vanilla item, category defaults for everything else, overrides, the equivalent-exchange clamp, the Aether source list weighted by rarity (doc 11, edges of the slice). **SVE items decompose from day one** through their context tags and category defaults, with no SVE-specific rows yet | SVE, RSV, East Scarp and Alecto **integration overrides** (hand-tuned profiles and late-area reagents); the SVE integration pack is out, SVE itself is a test configuration from the start (doc 11 §6) |
| **Tier 1 grid** | **all 36 rows** *(default)*: 33 items plus 3 Power substances (Flamma Viva runs the Athanor; Vapor and Fulgur are Bench reveals with a puff, since no Boiler or Coil exists yet) | — |
| **Tier 2** | 4 rows: **Vitrum**, **Terra Viva**, **Vigor**, **Smaltum** | the other ~21; Pulvis Pyrius and anything needing three inputs |
| **Dark twins, metals, Tier 3** | none | Undercroft, Quarry Crucible, Great Work |
| **Alchemy Bench** | Transmute: the canvas with two-tile groups, the Elements-only shelf (inventory, Satchel, block chests), equipment zones from its block, the cues, outcomes 1–3 (doc 07); Infuse: vials with a preview (doc 16 §3a); Processes (doc 16 §6) | three-tile groups (Library) |
| **Apparatus** | **6**: Alchemy Bench; Athanor, Alembic, Retort, Hermetic Vessel (minor arcane ✦); Calcinator (engineered ⚙︎) | Process Vat, Press, Boiler, Lightning Coil, Pelican, Ritual Altar, Circle Sigil, Quarry Crucible, Ley Tap; the Furnace and Keg appended rules |
| **Neighbour states** | *Cold* / *Heated* on the Alembic (heat from a kindled Athanor or a Lab hearth) | *Vapor*, *Fulgur* (no sources yet) |
| **Conditions** | Required power (Flamma Viva, for kindling and heat), one Bonus adjacency (flowers by tag within range 2, on the Athanor, Retort and Hermetic Vessel), the Lab-tier Bonus, the darkness GSQ (built and tested, see §3 below) | weekday, weather, moon, ley node, catalysts, Shades |
| **Blocks and processes** | **in**: the block finder, the Processes tab, tasks, the light block overlay (doc 13 §7, doc 16 §6) | the full overlay, with Tobin's first-line lesson (Cistern) |
| **Automate** | **in, required** (doc 01): its own generic handler runs our apparatus (D25, doc 13 §6.3), feeding each machine only its tasks | — |
| **Codex** | pages: Primes, Tier 1 grid, Tier 2, Apparatus, Unlocks; silhouettes, "tried" marks, warm hints, lore lines at 1/10/50 | Dark twins, Metals, Great Work and Places pages (they exist but stay empty) |
| **Hints** | layer 1 (flavour), layer 2 (the Bench's cues), layer 3 (grid warmth), layer 5 (Oriel, Tobin and the Curator, a few lines each), layer 6 (a handful of Cyprian journal pages in the Entrance Hall) | residue divination (Library), Lunar Dream, Hesper, Finch, Lark |
| **Celebrations** | all three tiers, the anticipation beat, clock freeze, feedback styles (arcane and mechanical) | Cauda Pavonis (first stage advance needs an altar) |
| **Satchel** (doc 03b) | full spec: auto-fill, tabs, picker, ≈24 types; the level 2 extra tab | Tobin's capacity upgrades |
| **Assayer's Lens** | items, places, fixtures; the level 4 whole-chest assay | — |
| **Skill** (doc 05) | SpaceCore skill, every XP source, the vanilla curve, levels 1–4 and their unlocks | professions (L5, L10) and their recipes; XP banks past L4 |
| **Workshop** (doc 14) | the Town warp behind the CC, the Entrance Hall, the Furnace Room (ruined and restored states), the bundle board with all seven rooms laid out | the other six rooms' bundles, scenes and map states |
| **Bundles** | the Furnace Room's three: *Kindling*, *Mine Salts*, *Spring Gleanings* (all vanilla) | the other 22 |
| **NPCs** | **Oriel**, **Tobin**, **the Curator** as workshop-bound characters (Charles, 2026-10-18): the cutscene, short daily presence in the workshop, a few hint and reaction lines; no hearts, gifts or schedules outside the workshop | full villager treatment for all three; Finch, Ivo and every other arrival |
| **Unlocks** (doc 14 §1) | the Intro and Furnace Room rows, with every grant; Finch's and Ivo's unlock flags are set but nothing appears yet | every later row |
| **Laboratory** (doc 18) | T1 at Robin's: cost, interior map, hearth and alcove, Speed +10% and the 5% step chance | T2, T3, Familiars |
| **Products** (doc 15) | energy vials (Sal Volatile, Vigor), **Undine's Gift** weak tier (the Ros Maialis vial), the Empty Elixir Flask and Empty Potion Vial, fertilizers (Ash Fertilizer, Living Humus), the blue dye (Smaltum), derived prices and the Artisan category; every other slice item is sellable only | Second Wind, Cleanse, Glow and the rest of doc 15 §3a; trinkets, rings, combat items, gifts, contracts, the décor set |
| **Villager integration** | none | dialogue, gift tastes and events for vanilla and SVE villagers |
| **GMCM** | toast frequency, the Satchel HUD notice, celebration skip, and the `Decomposition/Settings` economy knobs | hint and economy knobs for later systems |
| **Console commands** | "prepare for removal"; the slice report (doc 11 §4); developer commands (doc 11 §4) | — |

**Why these six apparatus.** They are exactly what doc 14 gives a Spring player (intro plus Furnace Room), and together they offer every operation but Ritual: Calcination and decomposition (Athanor, Calcinator), Dissolution and Distillation (Alembic), Separation and Coagulation (Retort), Conjunction and Fermentation (Hermetic Vessel), Combination (the Bench). Every Item-class Tier 1 recipe except Quinta Essentia and Mercurius Philosophorum (Bench and altar only, doc 03a) therefore runs on a slice apparatus, so the slice tests the full minor-arcane class. The Calcinator is the one engineered machine, which is enough to test the engineered feedback style, fuel as an `AdditionalConsumedItems`, and a mixed line.

**Why the Bench and Automate are in.** Both are the core loop from the first evening: every recipe is discovered at the Bench, and Automate is required (doc 01). Neither is gated by an unlock in doc 13 or doc 14: Tobin's lesson teaches processes, it doesn't switch them on. They also carry the resolver's biggest technical risks (doc 13 §6: Automate claiming our machines, polling cost, the task filter, a Bench inside an Automate group), so they ship in the first build.

### 1a · Critical-path check
Each finish-line step, checked against what the table above actually gives a Spring player (doc 01's internal-consistency rule, doc 14's critical-path rule):
| Step | Reachable with | Result |
|---|---|---|
| 1 · Cutscene and gifts | the soft-start trigger (doc 14) | ✓ |
| 2 · Ten Tier 1 discoveries | the 28 non-Aether cells, all made on the Bench's bare canvas with two tiles; Primes from Spring forage, crops, fish, stone, clay and Mines loot (Sal from minerals, Sulphur from sap and mushrooms, Mercurius from slime) | ✓ A full Tier 1 row needs Aether, so the codex flourish "a Tier 1 row complete" is a milestone, not a finish-line step |
| 3 · Furnace Room | *Kindling* (Hardwood needs the copper axe, Coal, Sap), *Mine Salts* (Copper Bars, Frozen Tear and Earth Crystal by Mines 40), *Spring Gleanings*: all vanilla, all Spring | ✓ |
| 4 · Tobin and the Calcinator | the day after step 3 | ✓ **requirement:** the Calcinator's crafting cost must use only Spring materials (Stone, Copper Bars, Saxum) |
| 5 · Lab T1 with a recipe run inside | 25,000g, 400 Wood, 20 Refined Quartz, 10 Copper Bars and 10 Saxum (Terra + Terra Coagulation on the intro Retort) | ✓ for a diligent player, but **tight:** 25,000g in late Spring Y1 comes from ordinary farming, since mod products sit at or below vanilla. Logged as a pace risk; the slice report measures it, and the cost stays as doc 18 set it unless playtests show it out of reach |
| 6 · An unattended run | a discovered recipe and a block: a Bench, two apparatus and a chest touching (for example an Athanor decomposing and a Retort making Saxum), with a process drawn on the Bench and run by Automate | ✓ |
| 7 · A Tier 2 discovery | Vitrum (Pulvis + Calx) and Smaltum (Caput Mortuum + Calx) need no Aether and fit two-tile groups | ✓ |
| The starter chain | Ignis, Aqua and Coal rewards cover quests 2–4; the Alembic's *Heated* state from a kindled Athanor | ✓ |
| Skill pace | about 75 XP a day from about day 7 gives level 4 by the end of Spring | ✓ level 4 at the end of Spring, 5 in early Summer (doc 05 §2) |

### 2 · The slice's recipe rows
Content for the build, listed here so the scope is countable:
- **Tier 1:** the 36 rows of doc 03a, each on the Bench plus its listed ✦ and ⚙︎ kinds. Cells with no slice apparatus are made on the Bench only: Vapor and Fulgur (⚙︎ plus T) reveal with a puff and wait for the Boiler and Coil; Quinta Essentia and Mercurius Philosophorum (✦A plus T) come off the Bench at Nigredo and wait for the altar.
- **Tier 2:** Vitrum (Pulvis + Calx, Calcination), Terra Viva (Limus + Vitae, Fermentation), Vigor (Spiritus + Ros Maialis, Distillation, so it needs heat), Smaltum (Caput Mortuum + Calx, Calcination). Vitrum and Smaltum need no Aether, so every player sees a Tier 2 discovery in Spring; Terra Viva and Vigor reward a player who found an Aether source.
- **Kindling:** Ignis + Ignis on the Athanor sets its permanent Flamma Viva state (doc 13 §3).
- **Neighbour-state pairs on the Alembic:** every Dissolution recipe lists *Cold*, every Distillation recipe lists *Heated*, and no row lists both unless it means it (doc 13 §1a). This is the slice's test of the uniqueness validator.

Every row follows doc 12's shape exactly; the validator runs on the slice data with zero errors as a build requirement.

### 3 · Darkness in the slice
No slice recipe needs darkness: putrefaction makes only the dark twins, which are out. The darkness GSQ and the Lab alcove tiles still ship, because doc 18's alcove is part of the T1 map, and the condition is tested by a **test content pack** (doc 11 §4) that adds one fixture recipe needing it. Where darkness holds outside a Lab is [Q2](#q2); the slice only needs the alcove.

### Data shape
The slice adds **no new tables**. It fills the assets other docs define with Spring's rows:

| Asset (owner) | Rows in the slice |
|---|---|
| `Primes` (12) | 8 |
| `Substances` (12) | 36 Tier 1 (33 items, 3 Power), 4 Tier 2, Caput Mortuum |
| `Recipes` (12) | 36 Tier 1 plus kindling, 4 Tier 2; their `NeighbourStates` (13) |
| `Conditions` (12) | Flamma Viva power, *Heated*/*Cold*, flowers within range 2, Lab tier ≥ 1, darkness |
| `Decomposition/*` (12) | tag weights for Spring's vanilla items and every category default; overrides only as playtests need |
| `Apparatus`, `Data/Machines`, `Data/BigCraftables` (13) | 6 apparatus |
| `Unlocks`, `WorkshopRooms`, `WorkshopBundles` (14) | Intro and Furnace Room unlocks; all 7 rooms plus the Great Work Chamber as rows (later rooms have no bundles, so the board doesn't show them); 3 bundles |
| `Effects` and fertilizer rows (15) | energy edibility on the Sal Volatile and Vigor vials, Undine's Gift (weak), Ash Fertilizer and Living Humus profiles, Smaltum dye |
| `Codex/Pages`, `Codex/Lore`, `Hints`, `Milestones` (07) | 5 pages; lore lines for slice items; about 40 hints; about 6 milestones (first discovery, first Tier 1 row (a milestone only), first Tier 2, first kindling, Furnace Room restored, first Lab) |
| `Data/Buildings` (18) | Laboratory T1 |
| Skill (05) | the SpaceCore skill, levels 1–4 unlocks |
| Save data (C#, host) | farm codex, unlocks, bundle progress, and a **schema version** (doc 11 §5) |

**Inventory sort order and IDs** (Charles, 2026-10-18): the slice's 46 objects sort as the eight Primes first, then substances by tier, then endgame Elements, alphabetical within each group. Spike S11 settled how: the sorters key on the internal `Name`, which carries a spaced sort key, and item IDs are stable names fixed from `alpha.2` (doc 03b rule 5, doc 09 §11).

**Out-of-build rows** are simply absent, never present-and-disabled, except the seven `WorkshopRooms` rows, kept so the room data is complete (the board shows only open rooms, doc 16 §10).

### Content inventory
- **Items:** 8 Primes, 33 Tier 1 items, 4 Tier 2 items and Caput Mortuum (46 objects), 2 tools (Satchel, Lens), 6 BigCraftables.
- **Recipes:** 41 resolver recipes; 6 apparatus and 2 tool crafting recipes (Bench, Alembic, Retort, Athanor, Hermetic Vessel, Calcinator; Satchel and Lens recipes for replacements).
- **Locations:** the workshop (one screen-sized map: the Entrance Hall and the Furnace Room's area in two states, doc 14 §2), the Town warp patch, the Lab T1 interior.
- **Building:** Laboratory T1.
- **NPCs:** Oriel, Tobin, the Curator (workshop-bound, with portraits and sprites reused or tinted from vanilla).
- **Events and mail:** the soft-start cutscene, the Furnace Room restoration scene, Tobin's arrival, the Lab blueprint mail; the five-quest starter chain. Scripts are drafts written for the slice; doc 20 replaces them later.
- **Readables:** about 5 Cyprian journal pages.
- **Strings:** everything above through i18n, English only.
- **Art** (Charles, 2026-10-18; Element icons 2027-01-01): Element icons come in four styles from Charles's icon sheet, picked by the Element icon style option (doc 16 §15). The fifth choice, and the fallback for an Element a style lacks, is the original placeholder: one stoppered vial sprite recoloured per Element (`Primes.Color` for Primes) with its Idylwild's Alchemical Codex rune (CC0). Charles made the sheet with ChatGPT. OpenAI's terms of use (effective 2026-01-01) give him ownership of the output, so it may ship; they forbid presenting it as human-made, so its credit line says "Element icon styles: made by Charles with ChatGPT (AI-generated)". Every other sprite (apparatus, NPCs, the workshop and Lab maps, tools) comes from open-license packs or references the base game's own textures at load time (never copied into the mod). Every shipped source gets a credit line in the art-sources attribution table, CC0 included. **Placeholder licences** (the project's art-sources notes, 2026-10-18): fair use is never a basis; packs that forbid redistribution are out, since the mod ships its image files; share-alike art (such as LPC) is reference only, so the commissioned art stays free of share-alike terms. A pack offered under two licences may be used under its non-share-alike one (Charles, 2026-10-22: Nila122's 64x64 portrait kit, under OGA-BY 3.0). The apparatus show West intake and East spout even as placeholders (doc 13 §7).

### Balance hooks
The slice is the first data the sweep sees. Placeholders it tunes or checks:
- **XP pace:** about 75 a day in Spring, so a diligent player ends Spring at level 4 and reaches 5 in early Summer (doc 05 §2).
- **Aether by source:** the trace from Solar and Void Essence against the bulk from Prismatic Shards and legendary fish (about 1 : 15–20 per item), checked against how often a Spring player meets each.
- **Discovery pace:** most non-Aether Tier 1 cells by the end of Spring (doc 14 §8).
- **Yield constants** `k`, `e`, `QualityBonus`, `Threshold`, `ExchangeRatio`, and the Athanor's and Calcinator's yield, residue and concentration (docs 12, 13).
- **Gold per tile-day** of the best Spring route against what a Spring player has (no kegs yet; doc 14 §3's state table), at or below vanilla (power baseline).
- **Hand actions per day** for a player running a small line: Spring is hand work, but the slice records the number doc 16's quarter-day budget will be measured against.
- **Bundle stretch:** the Furnace Room's three bundles completable within about a week of Spring play (doc 14 §3).
- **Lab T1 cost** reachable in Spring, including the 10 Saxum; 25,000g is the tight part (doc 11 §1a).
- **Starter-chain rewards:** useful for the next step, never a whole bundle.

## Open questions

Each question says what is open, the options, the recommendation, who settles it and what it blocks. Ids are never reused.

<a id="q2"></a>**Q2 · Where darkness holds outside a Lab.** Darkness is Required for every putrefaction recipe, and doc 18 only guarantees a Lab's dark alcove tiles.
Options: (a) only the mod's painted dark tiles count (Lab alcoves, the restored Undercroft), and the tooltip names where they are; (b) also the Mines and unlit buildings at night; (c) also night outdoors and caves.
Recommendation: (a), the adversarial review's overview. Settles it: Charles (on a card). Blocks: putrefaction recipe content. Marked in: doc 12 §4.

<a id="q3"></a>**Q3 · Choosing a divination target.**
Options: (a) the player picks the target and the cost scales with distance (doc 16 §10's panel); (b) one is drawn at random at a flat price (what the sos.3 build does).
Recommendation: (a). Settles it: Charles (on a card). Blocks: divination pricing and hint content. Marked in: doc 07 Hints, doc 16 §10.

<a id="q4"></a>**Q4 · Kitchen drinks and Coffee.** Vials are settled (doc 15 §2a: elixirs have their own slot, potions stack); this is only about drinks made at the kitchen.
Options: (a) kitchen drinks share vanilla's one drink buff, so a new drink replaces Coffee (doc 15 §2 as written); (b) each drink has its own buff and stacks with Coffee (what sos.3 does).
Recommendation: (a) now, since Fixative and Volatile moved to vials and no longer need drinks to stack. Settles it: Charles (on a card). Blocks: consumable rows. Marked in: doc 15 §2.

<a id="q5"></a>**Q5 · Early alchemy earning below the raw crop.** Base Tier 1 earns about 0.96× shipping the raw crop, and about 1.2× with the flower Bonus.
Options: (a) allowed, since money isn't the early hook (doc 06 Targets); (b) raise early markups to at least 1×.
Recommendation: (a). Settles it: Charles (on a card). Blocks: early price rows. Marked in: doc 06 Targets.

<a id="q6"></a>**Q6 · Trinkets before the trinket slot.** Vanilla's trinket slot opens only with Combat Mastery, but doc 14 §8 hands out the first trinkets in Fall Y1.
Options: (a) the weak tier ships as rings and vanilla's Mastery gate stays; (b) the first trinkets arrive later; (c) open the slot early.
Recommendation: (a), the adversarial review's default. Settles it: Charles. Blocks: combat rows, doc 14 §8. Marked in: doc 15 §5, doc 14 §8.

<a id="q7"></a>**Q7 · Living Humus on sprinkled tiles.** Water retention does nothing there, so it is plain Quality Fertilizer.
Options: (a) accept it; (b) give it a second effect that still works on sprinkled tiles (a proposal is [ID24](#id24)).
Recommendation: (b), since most mid-game fields are sprinkled. Settles it: Charles. Blocks: fertilizer rows. Marked in: doc 15 §4.

<a id="q9"></a>**Q9 · Same-input mode switches.** Doc 13 §1 describes them, but the sos.3 base content has none (only a test fixture).
Options: (a) ship one in the base pack; (b) reword §1 so it doesn't promise one.
Recommendation: (a), picked in the content pass. Settles it: Charles. Blocks: nothing in code. Marked in: doc 13 §1.

<a id="q10"></a>**Q10 · The hearth corner.** Doc 18's T1 hearth corner can't be built as drawn.
Options: (a) redraw the layout; (b) move T1's hearth tiles so the hearth block's Retort, chest and Bench fit outside line 1's power row.
Recommendation: (a), since it leaves the Lab map alone. Settles it: Charles. Blocks: the T1 Lab map. Marked in: doc 18 §2b.

<a id="q12"></a>**Q12 · What a discovery unlocks.** A Bench discovery unlocks only its own recipe, revisited if completing the codex proves too slow.
Options: (a) keep it; (b) a discovery also unlocks the same output's twin route; (c) cheaper divination for already-known items.
Recommendation: (a) unless the balance pass shows a problem. Settles it: the balance pass, then Charles. Blocks: nothing now. Marked in: doc 07 Discovery gates automation, doc 12 §10.

<a id="q13"></a>**Q13 · How many custom effects.** The earlier 2–3 cap is suspended, and doc 15 §3a's catalogue is the 1.0 list for now. The registry handles any number, so this is content, not shape.
Options: (a) the full catalogue ships; (b) cut back to a capped list.
Recommendation: (a). Settles it: Charles. Blocks: effect and carrier rows. Marked in: doc 15 §3a.

<a id="q14"></a>**Q14 · Lightning Coil timing.** The Coil comes by letter after the next storm once the Cistern is restored.
Options: (a) keep it; (b) grant it with the room if a Winter Cistern feels too slow.
Recommendation: (a) until play shows otherwise. Settles it: the balance pass. Blocks: nothing now. Marked in: doc 14 §4.

<a id="q15"></a>**Q15 · The skill's display name.** Working name: Alchemy. The internal ID doesn't change.
Recommendation: keep "Alchemy"; doc 01 accepts names that overlap other mods. Settles it: Charles. Blocks: strings only. Marked in: doc 05 Player-facing spec.

<a id="q16"></a>**Q16 · Lark's family.**
Options: (a) Jodi's; (b) Pam's.
Recommendation: (a), since Lark's tone sits beside Vincent's. Settles it: Charles. Blocks: Lark's dialogue and schedule. Marked in: doc 08a §9.

<a id="q17"></a>**Q17 · Hesper's outdoor spot.**
Options: (a) the Mountain lake; (b) Cindersap Forest.
Recommendation: (a), a stargazer's spot, after a check against SVE's map edits. Settles it: Charles, then the touchpoint check (doc 17 §7a). Blocks: Hesper's schedule. Marked in: doc 08a §2, doc 17 §7a.

<a id="q18"></a>**Q18 · The capstones.** Which capstones 1.0 has, who hosts each and what each does, and which late-game apparatus blend the two disciplines (doc 04). Possible hosts: Ivo (combat), Hesper (exploration), Dr. Sorenson (economy), Tobin (automation, possibly with Perpetuum Mobile), Oriel and Cyprian (the Lapis Philosophorum).
Recommendation: a capstone design pass (doc 19) once progression is coherent, starting from these hosts. Settles it: Charles. Blocks: Tier 3 content and the ending. Marked in: doc 02 Capstones, doc 03a Tier 2, doc 04 Late-game blended machines.

<a id="q19"></a>**Q19 · The workshop's floor plan.** It is one large rectangle; Charles wants something more interesting.
Recommendation: design it with the workshop art. Settles it: Charles. Blocks: the workshop map. Marked in: doc 14 §2.

<a id="q20"></a>**Q20 · Finch's wagon spot.** Out in the world, open with and without SVE. The sos.2 build puts it in Cindersap Forest beside the travelling cart's spot.
Recommendation: keep that spot after a check against SVE's Forest edits. Settles it: Charles, then the touchpoint check. Blocks: Finch's placement. Marked in: doc 17 §7a.

<a id="q21"></a>**Q21 · Relaxing the mine-drop restraint.** Few new monster drops or mine finds (doc 03b rule 1); this could loosen in mid-game if the Sympathetic Band and Lodestone Cairn ideas are approved.
Options: (a) keep the restraint; (b) relax it with those ideas.
Recommendation: (a) unless those ideas are approved. Settles it: Charles, when deciding those ideas. Blocks: nothing now. Marked in: doc 01 Inventory rule, doc 03b rule 1.

<a id="q22"></a>**Q22 · The late-game cap and condition stacking.** The 150% cap is to be revisited, and Tier 3 recipes that stack many conditions are a likely place to rebalance.
Recommendation: keep 150% and decide after the balance sweep reports how many days a year each recipe can run. Settles it: the balance pass, then Charles. Blocks: late price rows. Marked in: doc 06 Targets, doc 06 Other benchmarks.

<a id="q23"></a>**Q23 · Decomposition speed.** Placeholder times are Athanor 30 minutes and Calcinator 10; Charles wants decomposing quick. Open too: whether the Calcinator should arrive earlier.
Recommendation: keep the placeholders and judge both in playtesting. Settles it: the balance pass, then Charles. Blocks: nothing now. Marked in: doc 13 §3.

<a id="q25"></a>**Q25 · Late-game hooks.** Skull Cavern (deeper Ivo bounties, Shade hunting for Gloam Lanterns), Ginger Island (island ley nodes), the Volcano forge (an Ignis ritual site) and Mr. Qi (special orders paid in Qi Gems, a hard late recipe using Qi Beans or Radioactive Ore), with the source columns they add in doc 03.
Options: (a) all four; (b) a subset; (c) none in 1.0.
Recommendation: (a); Charles named these areas fair game for alchemy. Settles it: Charles. Blocks: late-game content. Marked in: doc 02, doc 03 Source-diversity rule, doc 15 §10.

<a id="q26"></a>**Q26 · Where capstone world changes may go.** Proposed rule (doc 02): only in places we own, on tiles no common mod edits, or through vanilla NPCs' dialogue, events and outfits; never redraw shared map areas; check each change against SVE, RSV and East Scarp. Doc 17 §7a's register already says "owned places only".
Recommendation: approve the rule. Settles it: Charles. Blocks: capstone design (Q18). Marked in: doc 02 Capstones.

<a id="q27"></a>**Q27 · Rules behind the substance assignments** (doc 03a): Aether stays arcane, Tier 1 runs on both lines, operation follows the classical process, and the other rules listed there.
Recommendation: approve as written; doc 13 may still move a row with a reason. Settles it: Charles. Blocks: content rows. Marked in: doc 03a Apparatus class.

<a id="q28"></a>**Q28 · Tier 2 recipes** (doc 03a's recipe column).
Recommendation: approve as the 1.0 starting set; the content pass may change a row with a reason. Settles it: Charles. Blocks: Tier 2 content. Marked in: doc 03a Tier 2.

<a id="q29"></a>**Q29 · Seed transmutation and the Radicula.** Seeds turned into another crop's seeds by ritual, and a small plant homunculus that tends one patch.
Options: (a) both in 1.0; (b) seed transmutation only; (c) neither.
Recommendation: (a): together they are the legal edge of living transmutation and a guiding-star use for cheap seeds. Settles it: Charles. Blocks: plant content and doc 01's Releases row. Marked in: doc 01 Releases, doc 03, doc 03a Tier 2, doc 03b census.

<a id="q30"></a>**Q30 · Stannum and Plumbum inputs.** Metallum + Tempestas on Thursday, and Metallum + Mors on Saturday.
Recommendation: approve. Settles it: Charles. Blocks: planetary-metal rows. Marked in: doc 03a Tier 2.

<a id="q31"></a>**Q31 · Tier 3 routes** (doc 03a).
Recommendation: approve as the starting set, revisited in the capstone pass (Q18). Settles it: Charles. Blocks: Tier 3 content. Marked in: doc 03a Tier 3.

<a id="q32"></a>**Q32 · The glazed décor set.** 2–3 crafted Furniture pieces made with Smaltum (such as a glazed urn, a glazed planter and a glazed-tile rug).
Recommendation: approve. Settles it: Charles. Blocks: décor rows and art. Marked in: doc 15 §9, doc 03b census.

<a id="q33"></a>**Q33 · The Wizard's story use of the ban.** He states it when the player first makes Anima, with the gravity of someone who has seen it broken.
Recommendation: approve. Settles it: Charles. Blocks: the Wizard's script. Marked in: doc 08 The forbidden arts.

<a id="q34"></a>**Q34 · Villager dialogue shift.** Dialogue shifts mildly once the player has made dark twins or filled a Gloam Lantern: curiosity from some, polite unease from others, never a friendship penalty.
Recommendation: approve. Settles it: Charles. Blocks: villager scripts. Marked in: doc 08 Alchemy's reputation.

<a id="q35"></a>**Q35 · The gift products.** Rosa Vitrea, Mel Vitae and Phiala Stellarum.
Recommendation: approve all three. Settles it: Charles. Blocks: gift rows and gift tastes. Marked in: doc 15 §7, doc 03b census.

<a id="q36"></a>**Q36 · Product names and working counts** (doc 15's content inventory).
Recommendation: approve as the working list; the content pass adjusts. Settles it: Charles. Blocks: product rows. Marked in: doc 15 Content inventory.

<a id="q37"></a>**Q37 · The shape of the Lab tier bonuses** (doc 18 §1). The balance sweep sets the numbers either way.
Recommendation: approve the shape. Settles it: Charles. Blocks: Lab rows. Marked in: doc 18 §1.

<a id="q38"></a>**Q38 · Lab exteriors.** The sprite grows taller and grander per tier, as the Big Shed's does.
Recommendation: approve. Settles it: Charles. Blocks: Lab sprites. Marked in: doc 18 §2.

<a id="q39"></a>**Q39 · Familiar meeting places.** The Undine's is the forest pond; the other three are open.
Recommendation: the content pass (doc 20) proposes places, each checked in the touchpoint register. Settles it: Charles. Blocks: Familiar meetings. Marked in: doc 18 §4, doc 17 §7a.

<a id="q41"></a>**Q41 · The odd-level conveniences.** Skill levels 1, 3, 7, 8 and 9 each give a small convenience, not yet named.
Recommendation: the content pass ([PL12](#pl12)) proposes five, each a convenience rather than power. Settles it: Charles. Blocks: those level-ups. Marked in: doc 05 §3.

<a id="q45"></a>**Q45 · Which source teaches each product recipe.** Recipes with an ingredient that isn't an Element come from vanilla's recipe sources (D34). The slice's two are set: Ash Fertilizer at Alchemy level 1, Living Humus at level 2 (D42). Open: every other recipe.
Recommendation: the content pass ([PL12](#pl12)) proposes a source for each, mostly Alchemy levels with letters from Oriel, Tobin and Ivo for their own lines. Settles it: Charles, with the content pass. Blocks: the content pass's recipe list. Marked in: doc 07, doc 14 §1.
<a id="q46"></a>**Q46 · Which level teaches each ritual.** Rituals are learned at Alchemy level-ups (D36), and levels are their only source, checked by the pace report (D37, doc 05 guard 1). Open: which level teaches each ritual, and what moves elsewhere if a level holds too many.
Options: the content pass places them, about two per level, each at or after the level where its apparatus, inputs and conditions are reachable; if a level holds too many, some move to a later level or to Oriel's letters.
Recommendation: the content pass proposes the list for Charles to approve. Settles it: Charles, with the content pass. Blocks: the content pass's ritual list. Marked in: doc 07.

<a id="q50"></a>**Q50 · Which particle effects, and when** (doc 16 §8a). A starter list to react to: **reactions**: the Bench resolving (a burst in the result's Element colour), each apparatus finishing (Athanor embers, Alembic bubbles, Calcinator ash, engineered steam puffs), a ritual firing (the circle lighting ring by ring), a vial drunk (a swirl in its Element's colour) or thrown (a splash); **rings and trinkets**: the Censer's embers on each burn, the Ouroboros Ring's coil on a kill, the Rebis Amulet's sun or moon glint at dawn and dusk, the Vial Pendant's flash when it saves you; **in-world events**: a room restored, a Familiar arriving, a discovery's hold-up. Proposed rules: an effect never hides a monster, a crop or a status icon; world effects are seen by every player on the map.
Options for when: (a) the `Vfx` service in the next build, then each effect ships with its feature; (b) one polish pass with the art (PL13) before build 5; (c) its own batch now. Recommendation: (a), so effects are tested alongside what they decorate. Settles it: Charles (on a card). Blocks: PL26.

## Ideas

Not approved, so not in the design and never built. Full write-ups are in [research/ideas/ideas-backlog.md](research/ideas/ideas-backlog.md). An idea moves into the design only when Charles approves it.

**Kept for later from the thematic-bonus brainstorm:**
- <a id="id1"></a>**ID1 · Exchange Tincture:** when energy runs out, health pays instead. Risky for pacing.
- <a id="id2"></a>**ID2 · Scrying Draught:** geode tooltips show their contents. Trivialises geode gambling.
- <a id="id3"></a>**ID3 · Windsight:** forageables on screen sparkle.
- <a id="id4"></a>**ID4 · Hermetic Mirrors:** a linked pair of placed mirrors that warp between each other; overlaps warp totems.

**From Charles's doc 15 review:**
- <a id="id5"></a>**ID5 · Sympathy:** the Sympathetic Band (ring) sends pickups to chests around a Lodestone Cairn when the inventory is full, both made from a new Element, Vinculum (Spiritus + Mercurius Currens). Approving it mid-game could relax the mine-drop restraint (Q21).
- <a id="id6"></a>**ID6 · Garden Hearth:** an expensive all-in-one lamp (the Ever-burning Lamp with Ros Maialis): in radius 1 crops grow out of season, are watered each morning and crows stay away. A capstone could grant it.
- <a id="id7"></a>**ID7 · Ore processing line:** Dissolution, Separation and Coagulation steps turn ore into bars at about 4, then 3, ore per bar, at a cost in time, tiles and Elements.
- <a id="id8"></a>**ID8 · Three bombs:** Prospector's Charge (breaks stone in a cone, more ore), Dragon's Breath (a slowing cloud that fire ignites), Seeker's Flash (stuns, reveals a hidden ladder). They need custom bomb code, which is 2.0.
- <a id="id9"></a>**ID9 · Fish Pond infusions:** Spawning Tide, Pearl Bed, Brine Bloom, Moon Pool and Deep Current, under the animal-infusion guard rails.

**Noticed during the sos.3 art pass:**
- <a id="id10"></a>**ID10 · Workshop furniture that does something:** the telescope tells tomorrow's moon phase, a bookshelf opens a lore page, the hall cauldron shows the discovery count.

**From the adversarial review** (findings against the sos.3 trial; verdict files in the project's `adversarial-review/` folder). Build fixes:
- <a id="id13"></a>**ID13:** hint rows for the four Bond recipes; divination priced by distance, and not every hint reveals the inputs.
- <a id="id14"></a>**ID14:** the Calcinator takes a whole stack per Coal ("fast bulk decomposition").
- <a id="id15"></a>**ID15:** the Ritual Circle runs the stage advance, one trigger per stack; a task only stages the altar, and the stager honours `Trigger: Hand`.
- <a id="id16"></a>**ID16:** Transmutation and Volatile behave as doc 15 says.
- <a id="id17"></a>**ID17:** hover names the cause when a heat cap leaves a machine Cold; the overlay shows heat links.
- <a id="id18"></a>**ID18:** Kindling's Hardwood ×10 becomes a smaller count or an "any of" slot.

Design changes:
- <a id="id19"></a>**ID19:** residue only for a new tried combination, none for single-item misses; divination climbs a hint ladder (Existence, Apparatus, Condition, Inputs).
- <a id="id20"></a>**ID20:** a pairing cue in the flavour text for every Tier 2 pair on the Bench.
- <a id="id21"></a>**ID21:** teach chest-fed decomposition in Spring, not in Tobin's Summer lesson.
- <a id="id24"></a>**ID24:** Terra Viva's second axis for sprinkled tiles, such as quality 2 plus a small speed boost (see Q7).
- <a id="id25"></a>**ID25:** the weak tier of passive combat items is wearable before Combat Mastery, as rings by default (see Q6).
- <a id="id26"></a>**ID26:** Fiber and Trash give at least 1 Prime.

Doc and test fixes:
- <a id="id27"></a>**ID27:** redraw doc 18's T1 hearth corner; drop doc 13 §1's mode-switch promise unless one ships (see Q9, Q10).
- <a id="id28"></a>**ID28:** add pickup and mining effects to doc 06's sweep; match doc 14's trinket text to the trinket fix.
- <a id="id29"></a>**ID29:** the Automate test step: Automate stages the altar and stops; the player triggers.
- <a id="id31"></a>**ID31:** build the slice report's per-day log first (hand loads, Bench tries, processes drawn, residue, refused loads, triggers, fuel, workshop minutes).
- <a id="id32"></a>**ID32:** a fresh player, not Charles, plays Spring to Summer Y1 with `EASY_BUNDLES` off and the 30/10-minute decompose times.
- <a id="id33"></a>**ID33:** sweep calculations: Tier 2 hint cost against a cued blind find, Calcinator gold per load after Coal, comb against stencil layouts and a binding power cap, early and late gold per tile-day, the wait for stacked ritual conditions, Spring coal supply against demand.
- <a id="id34"></a>**ID34:** in-game checks: Coffee, Tailwind, Fixative and Volatile stacking; a Starfruit in a mixed chest in a decomposing Athanor's block; the comb layout under Automate.

**Moonshots** (post-1.0; write-up: Claude Doc "ValleyOpus moonshot ideas", https://claude.ai/artifact/J8AbR3ULPutcMFSdvTiLVM):
- <a id="id36"></a>**ID36 · The Lab that sings:** adaptive Lab music, a stem per working apparatus type.
- <a id="id37"></a>**ID37 · Ley lines and geomancy:** an elemental field over every map, then late reagents that reshape terrain, reversibly.
- <a id="id38"></a>**ID38 · Living cultivars:** breed seed lines with up to two traits; Evelyn's quests.
- <a id="id39"></a>**ID39 · Apothecary counter and Conjunction Fair:** remedies for villagers' complaints, and a yearly fair.
- <a id="id40"></a>**ID40 · The Hermetic Depths:** a seven-operation puzzle dungeon under the workshop, after 1.7's data-driven monsters.
- <a id="id41"></a>**ID41 · Blueprint codes and Opus scores:** shareable Lab layouts with ghost overlays and scores.
- <a id="id42"></a>**ID42 · The Opus API:** a public framework for apparatus, Bench modules, Primes and codex chapters.

**The Bench in the game** (write-up: Claude Doc "The Bench in the game", https://claude.ai/artifact/T4m8QxXEYD4kQeGtmWSvzA):
- <a id="id43"></a>**ID43:** reading items into Elements at the Bench, rumour tiles, a setup mirror, blueprint ghosts, orders, and a ten-step growth ladder ending in the Great Work.
- <a id="id44"></a>**ID44 · Infusing other items** (Charles kept 1.0 to vials, D35): on the Infuse tab, an Element added to a flower or honey makes a gift, to Hay or Corn an animal infusion, to a weapon a hit effect, to a tool a side effect, and to a hat, boots or a ring a mild passive; also elemental slingshot shot, seeds with a trait, and Warp Totems to the Laboratory. Examples: Claude Doc "Products: Elements plus materials", https://claude.ai/artifact/JC7E9MCFxjN5cKKmwut6Ac.
