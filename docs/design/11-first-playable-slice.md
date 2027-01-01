# 11 · First Playable Slice

Depends on: 02, 03, 03a, 03b, 05, 07, 12, 13, 14, 15, 18 · Feeds: 09 (the architecture plan), 16, 17, execution planning

## Product

### Purpose
The first build a player can install and play: **Spring of Year 1, end to end** (doc 00 S1). It cuts a thin, complete path through every system the merged docs define, so the first build tests the two things that are hardest to fix later: whether the core loop is fun (decompose, experiment, feel clever, set up a first small line), and whether the riskiest architecture holds (the resolver behind `OutputMethod`, the staging tray, the discovery gate, the shared codex, the Satchel, the Bench with Automate, the workshop map, the Lab building, uninstall safety). Content is thin on purpose; **shape is complete**. Nothing in the slice is a throwaway: every system it ships is the 1.0 system, filled with Spring's rows. It serves pillar 4 (wonder first: Spring is hand work and discovery), the approachability pillar (the first evening must be playable and readable without a wiki) and doc 00's governing rule (prove shape early, fill content later).

### Player-facing spec

#### What the slice is, in one paragraph
A new (or existing) save reaches the soft start, meets Oriel, and leaves the ruined workshop that evening with a Reagent Satchel, an Assayer's Lens, an Alchemy Bench, an Alembic, a Retort and Oriel's old Athanor. Over Spring the player decomposes their forage, crops, fish and mine finds into the eight Primes, works through the Tier 1 grid at the Bench, learns that an Alembic distills beside a kindled Athanor, restores the **Furnace Room** with three vanilla bundles, welcomes **Tobin** and his **Calcinator**, builds **Laboratory T1** with Saxum they made themselves, and draws a first small process there for Automate to run. By the end of Spring they have most non-Aether Tier 1 cells, a first Tier 2 compound or two, about Alchemy level 4, and the Tier II rooms waiting for a later build.

#### The finish line
The slice is "played through" when all of these are true. They are the slice's acceptance path, and the build's test plan walks them on both routes:
1. The soft-start cutscene played, and the intro gifts are in the player's hands.
2. The player has decomposed an item and made ten Tier 1 discoveries. A full Tier 1 row is not required, because every Prime's row includes its Aether cell.
3. The Furnace Room is restored, its scene played and its unlocks granted.
4. Tobin has arrived and the Calcinator recipe is learned.
5. A Laboratory T1 is built and at least one apparatus inside has run a recipe with the Lab bonus.
6. A discovered recipe has run unattended, as a task from a process drawn on the Bench and run by Automate.
7. One Tier 2 compound has been discovered.

#### The first evening (the most important ten minutes)
- **The Encounter:** 2 days after the CC opens, the first Town entry between 6:00am and 3:00pm, never straight after the CC-opening cutscene (doc 14). Oriel's short cutscene, the walk behind the CC, the Entrance Hall. The clock is frozen throughout; the scene is skippable after the first view.
- **The gifts:** Satchel, Lens, Alchemy Bench, one Alembic, one Retort (each with its recipe) and one Athanor (gift only; its recipe comes with the Furnace Room). No welcome letter follows: letters only arrive overnight, so the cutscene says what it would have (doc 14).
- **The starter chain**: a walkthrough, not a to-do list. Each quest appears in the vanilla quest log only when the one before it is done, and its reward is **material for the next step**. Oriel gives the first four, Tobin the last:
  1. *"Take it apart"* (given in the cutscene): decompose any item in the Athanor. Teaches the Satchel filling itself. **Reward:** 4 Ignis from Oriel's own jar, enough to try Ignis + Ignis at the Bench and still kindle the Athanor afterwards.
  2. *"Two become one"*: make any discovery at the Alchemy Bench. Teaches the anticipation beat and the first toast. **Reward:** 4 Aqua, for the next quest's distillation.
  3. *"A living flame"*: kindle the Athanor (Ignis + Ignis), put an Alembic in the same block as the Athanor and the Bench, and find a distillation in the Alembic's zone on the Bench, for example Aqua + Aqua into Ros Maialis. Teaches heat, neighbour states and the block, the slice's biggest new ideas. **Reward:** 5 Coal, a slot of the Furnace Room's *Kindling* bundle.
  4. *"The Furnace Room"*: restore the room's three bundles at the Curator's board. **Reward:** 10 Refined Quartz toward Laboratory T1.
  5. *"A room of your own"* (Tobin, the day he arrives): build Laboratory T1 and run a recipe inside it. **Reward:** 10 Coal, fuel for his Calcinator and the first line.
  Nothing in the chain gates anything. If a quest's goal is already met when it appears, it completes at once and the next one follows, so a player who rushes ahead never waits on the log. Reward sizes are placeholders for the sweep; none of them may fill a whole bundle on its own.
- **The Curator** appears once, half-seen, at the board. The mystery starts here (doc 08); he says almost nothing in the slice.

#### The Spring loop
| Step | What the player does | Systems it proves |
|---|---|---|
| Gather | play Spring as usual: forage, crops, fish, the Mines to about 40 | nothing new; the mod rides on ordinary play |
| Assay | point the Lens at items, the board, the workshop's ruined fixtures | `assay:` keys, profiles in tooltips, place hints |
| Decompose | feed items to the Athanor (slow, top two Primes, little residue), later the Calcinator (fast, coal fuel, more residue) | the decomposition engine, route modifiers, residue, the Satchel |
| Experiment | try pairs at the Bench, on the bare canvas or in an equipment's zone; dead ends give residue and a "tried" mark | the resolver, Bench outcomes and cues, `tried:` keys, celebrations, XP |
| Arrange | kindle the Athanor (Ignis + Ignis) and put an Alembic in its block, or use the Lab's hearth; put Spring flowers within range 2 of an Athanor or Retort for a quality Bonus | neighbour states (*Cold* / *Heated*), power state, Bonus conditions, `effect:` keys |
| Run | load apparatus with the Satchel picker; build machines and a chest into the Bench's block and draw a process | the staging tray, blocks, processes and tasks, Automate |
| Restore | fill the Furnace Room's bundles; watch the scene; Tobin arrives the next day | bundles, unlocks, mail flags, restoration scenes, NPC arrival |
| Build | buy Laboratory T1 from Robin (with 10 Saxum) and move a line inside | `Data/Buildings`, the Lab interior, hearth and alcove tiles, Lab Bonus |
| Use | infuse Sal Volatile, Vigor and Ros Maialis on the Bench's Infuse tab, into Empty Potion Vials for energy and Empty Elixir Flasks for Max Energy or Undine's Gift (doc 15a), and drink them; make Ash Fertilizer and Living Humus and spread them; ship Calx and Smaltum; dye with Smaltum | the Infuse tab, recipe sources, the effect registry (vanilla and one custom handler), fertilizer queries, derived prices |

#### What the player sees at the edges of the slice
- **The bundle board** shows only the Furnace Room's bundles: a room's bundles appear only once the room is open, and the slice has none for later rooms (doc 14 §2, doc 16 §10).
- **The codex Unlocks page** lists Tier II unlocks as silhouettes with their sources, marked the same way.
- **Aether** is rare, as doc 14 §7 intends, and its yield follows how common each source is. **Solar and Void Essence** are common monster drops, so they decompose mostly into their own Primes with only a trace of Aether (placeholder: about 1 Aether per essence). **Prismatic Shards and legendary fish** are rare, so they decompose mostly into Aether, and their price (1,000g and up, against 40–50g for an essence) already gives them several times the units under the √price yield. Placeholder ratio: one Prismatic Shard gives about as much Aether as 15–20 essences. That is enough to discover an Aether pair or make the odd Vigor or Terra Viva in Spring, not to run them. The weights are `Decomposition/TagWeights` rows (doc 12 §2), so the sweep tunes them without a shape change.
- **Alchemy level 5:** the slice ships no professions. XP keeps banking past level 4; a player who reaches the level 5 threshold sees "Your next level arrives in a later build", and the level and its choice apply when the build with professions is installed.

#### Failure states
As in 1.0: an undefined Bench pair gives residue, a little XP and a "tried" mark; apparatus refuse items for recipes the farm hasn't discovered. Nothing in the slice can destroy an item without giving residue or XP.

### Rules & systems

#### 1 · In and out
Build 1's scope (what is in and what waits) is in the [plan](../plan.md#build-1-scope).

#### 1a · Critical-path check
The check of each finish-line step against build 1's scope is in the [plan](../plan.md#build-1-scope).

#### 2 · The slice's recipe rows
Build 1's recipe rows are in the [plan](../plan.md#build-1-scope).

#### 3 · Darkness in the slice
Build 1's darkness scope is in the [plan](../plan.md#build-1-scope); where darkness holds outside a Lab is [Q2](../plan.md#q2).

#### 5 · Edge cases
- **Multiplayer:** the slice must run in two-player co-op and in split-screen. Unlocks, bundles and the codex are farm-wide (host save data, mirrored mail flags); each player has their own Satchel; a farmhand's discovery reaches the host and is broadcast; toasts show to the discoverer and a quieter notice to others; clock freeze becomes a non-blocking overlay when farmhands are connected (doc 07). The slice builds this and code review checks it; in-game co-op and split-screen runs are deferred until Charles can run them (doc 17 §8b), and they stay 1.0 requirements.
- **Joja route:** the soft start fires before any route choice; the workshop stays reachable behind the warehouse. The test plan walks the finish line on both routes.
- **Late install:** adding the slice to an existing save fires the soft start on the next eligible Town entry, whatever the season (doc 14 §9). No fast start.
- **SVE:** no integration pack in the slice, but **SVE is a test configuration from the first build** (§6), so nothing in the slice may assume vanilla-only maps or items: the Town warp behind the CC must stay reachable and must not overlap SVE's Town edits, SVE items must decompose through tags and category defaults without errors, and SVE's own events must not collide with the soft start (doc 17 test items, brought forward).
- **Controller:** every slice menu (Bench, Satchel grid, picker, codex, bundle board) is playable with a gamepad (U1): built and code-reviewed in the slice, tested in game later (doc 17 §8b).
- **Uninstall (S3):** the slice test plan removes the mod from a played save and loads it: the Lab disappears cleanly, the workshop entrance does nothing, apparatus become inert items, no crash. "Prepare for removal" empties Satchels and staging trays into a chest and offers to empty Labs first. This is doc 09's "test early" item for building removal.
- **Save carry-forward**: slice save data carries a schema version from day one, and later builds migrate it, so a slice save continues into the next build. That tests migration early (doc 17 owns the mechanism).
- **Festival days:** a soft start, restoration scene or Tobin's arrival due on a festival moves to the next day (doc 14 §9).

## Technical

### 4 · Build tooling the slice needs
- **The slice report** (console command): discoveries per day, XP per day by source, Primes made per source, residue made and spent, gold earned from mod items, hand actions per day (loads, collections, Bench attempts, processes drawn). It reads the save and writes a small CSV, so playtests feed doc 06's sweep and doc 05's pace targets (about 75 XP a day in Spring).
- **Developer commands**, off by default: grant an unlock, mark a recipe discovered, reset the codex, spawn Primes, jump to the soft start. They exist for testing and for players recovering a broken save.
- **A test content pack**, never shipped to players: fixture recipes that exercise rules no slice row uses (darkness, a three-input recipe on a two-tile Bench, a deliberate collision the validator must reject, a pack-added Prime). It proves the content-pack promise (doc 01) in the first build.

### 6 · Testing
**Test configurations.** No more than four, each covering the combination that matters most. Automate is required (doc 01), so every configuration has it:
| # | Mods | Play | Route | What it covers first |
|---|---|---|---|---|
| 1 | slice + Automate | solo, new save | CC | the core loop, the finish line, then remove the mod and reload (uninstall) |
| 2 | slice + Automate + **SVE** | solo, new save | CC | maps (Town warp), SVE items decomposing, event collisions; runs from the first build alongside test 1 |
| 3 | slice + Automate, **late install** | solo, late install on an existing Spring save | Joja | Automate claiming our machines, a Bench inside a big Automate group, polling cost, late-install soft start, the Joja route |
| 4 | slice + SVE + Automate | two-player online co-op, plus a split-screen session with a controller | CC | codex sync, farmhand discoveries, clock freeze with farmhands, per-screen menus. **Deferred**: the slice builds and code-reviews the groundwork; in-game runs start once Charles can run them (doc 17 §8b). Carry-forward into the next build uses a solo save |

**Unit tests and CI.** The engine's pure logic is written without game types where practical, so it runs in a plain C# test project: decomposition (profiles, √price yield, largest-remainder split, the exchange clamp, Aether weights), recipe matching and the uniqueness validator, neighbour states, quality modes and clamps, discovery keys and `tried:` signatures, and save-schema migration. The tests run on every push (GitHub Actions) and on the slice's data files, so a bad content row fails before anyone plays it. Doc 09's architecture plan must keep these pieces separable.

**Logging.** One `[ValleyOpus]` prefix in the SMAPI log. *Info*: discoveries, unlocks, bundle completions, schema migrations. *Warn*: disabled content rows and validator findings. *Error*: anything caught, with the machine, tile, recipe and save day. A **verbose mode** (GMCM or console toggle, off by default) traces every resolver decision, block rebuild and Automate load. An **inspect** console command prints the hovered machine's tray, recipe memory, pin, neighbour state, lock and power state.

**The testing guide** (`TESTING.md` in the repo, shipped with every test build) tells Charles:
- how to set up each configuration, and which build and mod versions it was checked with;
- **where the logs are:** Windows `%appdata%\StardewValley\ErrorLogs\SMAPI-latest.txt`, macOS and Linux `~/.config/StardewValley/ErrorLogs/SMAPI-latest.txt`; how to share one through smapi.io/log; where the slice report CSV is written;
- the console commands (report, inspect, verbose, developer commands) and when to use them;
- the **known low-confidence areas** to watch in game, updated each build: machines under Automate (do multi-input trays fill? does a Bench ever split a group?), many machines in one Lab (frame time), the Town warp with SVE, clock freeze with a farmhand connected and controller navigation in the Bench and Satchel menus (both once their deferred in-game runs start, doc 17 §8b), removing the mod from a save with a Lab, and loading a slice save in the next build;
- a short bug-report template: configuration, save day, what happened, the log link.

### Tech hooks
The slice is where doc 09's architecture plan is first proven. The risks it must surface, each a test in the build's plan:
1. **The staging layer calling the vanilla output path** with `probe`, and `OutputMethod` returning the resolver's match (doc 13 §6.1–2).
2. **Automate's generic handler on our machines** (D25): its loads reach the staging layer one item per pass, only for a machine's tasks (doc 13 §6.3); and a Bench counts in Automate's group without splitting it (S21, doc 13 §6.8).
3. **Resolver caching under polling:** a target of 50 apparatus under Automate in one location with no visible frame-time cost (placeholder; the slice report logs resolver time per day).
4. **Codex sync** host → farmhands, including late joiners: built and code-reviewed in the slice, tested in game later (doc 17 §8b).
5. **Clock freeze** in single player, and its non-blocking form with farmhands (doc 07); the farmhand form is tested in game later (doc 17 §8b).
6. **Uninstall with a Lab** (S3): Labs are stripped into save data on every save (doc 17 §6), and removal is checked on a real Lab.
7. **The Town warp** with and without SVE.
8. **SpaceCore skill** registration, level-up screen, and banking XP past level 4.
9. **Custom buff handler** (Undine's Gift) on the vanilla `Data/Buffs` path, and the **fertilizer queries** for our item IDs (doc 15).
10. **Controller support** in every custom menu and per-screen state in split-screen: built and code-reviewed in the slice, tested in game later (doc 17 §8b).

Framework choices at the gate (doc 09 §10): the bundle menu (our own board, D20) and the Familiar renderer (not in the slice). The Satchel's storage is a global inventory per player (doc 17 §4). The platform risks above are the first build's spikes, each with a fallback (doc 09 §14).

**1.7:** nothing in the slice depends on 1.7.
