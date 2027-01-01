# 13 · Apparatus Catalog

Depends on: 01, 02, 03, 03a, 04, 12 · Feeds: 05, 06, 07, 09, 14, 15, 16, 17, 18

## Product

### Purpose
Every machine the player places, what operations it offers, how it is fed and automated through Automate and the Alchemy Bench's processes, and how arrangements of a few machines replace the ~25 single-purpose stations proposed in doc 04. The catalog serves pillar 1 (Tobin's engineered line and Oriel's arcane line offer the same operations by different means), pillar 4 (every apparatus asks doc 12's one resolver, so discovery gates automation in one place) and Charles's A1 goal: **fewer BigCraftables, every operation still reachable, and layouts that reward thought**. It also settles doc 12's open `[blocks-arch]` resolver details.

### Player-facing spec
- **A small set of vessels that change with their neighbours.** A player learns about a dozen machines, then learns what each does when a Boiler, a Lightning Coil or a kindled Athanor shares its block, or in darkness. Hover tooltips list the operations an apparatus currently offers and which neighbour enables each one; undiscovered neighbour effects show "?" (doc 07).
- **Loading.** Clicking an apparatus while holding the Satchel opens a picker of the discovered recipes it can run now; picking one loads all of that recipe's inputs at once. Holding a single item and clicking adds it to the apparatus's **staging tray**. The apparatus starts as soon as the tray exactly matches a recipe it can run; if a longer recipe on the same apparatus could still follow, it waits for an empty-hand click to seal it.
- **Power.** Boilers, Lightning Coils and a kindled Athanor glow while they supply power, and a faint line links them to the machines they feed. A machine that needs power and lacks it says so on hover.
- **Blocks.** Machines and chests placed together with an Alchemy Bench form its block: the Bench's canvas shows their reactions, and the processes drawn there tell each machine what to make while Automate moves the items (§7).
- **Rituals.** A staged altar glows and the HUD says "Ritual Altar is staged". Laying a Circle Sigil rug around it turns it into a Ritual Circle for one big batch.
- **Failure state.** An apparatus only accepts items for discovered recipes it can run, so nothing is wasted. Every discovery happens at the Bench (doc 07).

### Rules & systems

#### 1 · How condensation works
An apparatus offers a **set of operations**. Some are always on; others are **enabled by a neighbour**: power or heat from a source in its block (§5), or darkness or a pattern around it. The resolver already matches recipes by their inputs, so one vessel can offer several operations at once: the inputs and the neighbour state decide which recipe runs (§1a). A **mode switch** in doc 04's sense is the same inputs giving different recipes when a different neighbour is present (an Alembic dissolves cold and distills when heated).

Undecided: whether the base pack ships a same-input mode switch or this section stops promising one, see [Q9](../plan.md#q9).

#### 1a · One valid recipe, never a priority check
A player who controls the arrangement and the inputs must be able to **guarantee** the output. So the resolver never ranks candidates: by construction, at most one recipe can match.
- **Neighbour state.** Each apparatus has a small, fixed set of **neighbour states**, evaluated once in the load-time snapshot and mutually exclusive. For example, the Process Vat's states are *No power*, *Vapor* and *Fulgur*. The Alembic's are *Cold* and *Heated*. Every recipe **names the states it runs in**. "Any neighbour is fine" is never allowed: a recipe that doesn't care lists every state explicitly, so adding a new state later forces a decision.
- **Uniqueness.** No two recipes may share an apparatus kind, a neighbour state and an input set. Two recipes with the same inputs on the same apparatus are fine **only** when their state lists don't overlap. An example is Dissolution in *Cold* and Distillation in *Heated*.
- **Overlap includes tags.** Two recipes overlap if any single set of real items could satisfy both, so `category_fish` and Tuna collide. The load-time validator checks every pair against the loaded item list and disables the later pack's row with a SMAPI error, so a collision never reaches play.
- **Other selecting conditions follow the same rule.** A Variant (doc 12 §4) is a partition too: the named-product recipe requires its condition, and the base recipe requires the negation. Bonus conditions only change quality, yield or speed, so they never select.
- **The environment never switches an automated line's output**. For automatable recipes (everything except hand-triggered rituals and ✋), conditions the player doesn't control, such as weekday, weather, season, moon and time, may only **gate** a recipe (Required: it runs or it doesn't; storm-only and storm-excluded recipes are both fine) or add a **Bonus**. They may never be a Variant: two automatable recipes may not be identical apart from such a condition. A setup valid only in a storm does nothing in other weather; it never makes something else, so lines built on its output don't break. On those days the machine **waits idle**: it refuses inputs, consumes nothing, makes no residue, and resumes when the condition returns. "Residue instead of failure" covers failed experiments and hand rituals, not a machine that is simply waiting. Variants on automatable recipes use player-controlled factors only: neighbour states, catalysts, location (a ley node; a Lab tier is Bonus only, doc 18 §1a). Environmental Variants stay allowed on **hand-triggered** rituals and hand-made recipes, where the player chooses the moment.
- **Neighbour state is arrangement, not charge.** A Boiler or Lightning Coil puts the machines it feeds (§5) in the *Vapor* or *Fulgur* state, charged or not. An empty source only pauses recipes that need its power. So a storm charging a Coil never flips a Vat from one recipe to another.
- **The nearer source wins.** A machine that a Vapor and a Fulgur source could both reach takes the nearer one's power, ties broken by tile position (§5), so a machine is never in two power states and one block can run both kinds of line.
- **Overclock as a state.** The Lightning Coil's overclock is a recipe that lists the *Fulgur* state with a speed and residue effect. It isn't a blanket bonus, so a Coil never silently changes which recipe a machine runs.

Three rules keep it readable:
1. **At most two always-on operations per vessel**, plus at most two neighbour-enabled ones.
2. **Neighbours are other apparatus, never decorations.** No item exists only to sit beside another one (the 03b purpose rule), so there is no Salt Lamp, Bellows or Cooling Coil. Doc 18's draft layouts showed every neighbour slot of an automated machine is already a chest or power slot, so the room (Lab tier, Familiar, hearths, alcoves) and range-2 conditions carry those bonuses instead.
3. **Power and heat are the only neighbours that make up neighbour states.** Everything else (darkness, flowers, ley nodes, the Lab tier) gives Bonus effects or satisfies a recipe's Required condition, as doc 12 §4 conditions, under the same partition rule (§1a) whenever it selects between recipes.

#### 2 · The behaviour classes
These are what architecture needs; the rows in §3 are content.

| Class | What it is | Built on | Automation |
|---|---|---|---|
| **Resolver apparatus** | a staging tray, the resolver picks the recipe, timed processing | `Data/Machines` entry, one output rule calling our `OutputMethod`; C# staging layer | full (engineered, minor arcane) |
| **Power source** | a resolver apparatus whose recipe output is a **power state** held in the machine, not an item | same, plus a power-state record in `modData` | full: Automate refuels it through a task like any input |
| **Staged ritual** | an altar that fills to a complete recipe, then waits for a hand trigger | resolver apparatus with `Trigger: Hand` | staging only; output collected after the rite |
| **Arrangement** | a multi-tile pattern that upgrades a centre apparatus to another kind (the Ritual Circle) | a walkable rug-type Furniture plus the centre apparatus | as its centre |
| **World tap** | produces from its location each day, with no input (Ley Tap) | `Data/Machines` with a `DayUpdate` rule and a location condition | output only |
| **Alchemy Bench** | where recipes are discovered (doc 07) and processes drawn for its block (§7): instant, never automated | a BigCraftable with a custom menu and a `Data/Machines` entry with no output rules, so Automate counts it in its group | none |
| **Appended vanilla rule** | Furnace and Keg rules for discovered recipes | plain `Data/Machines` rules with the `VALLEYOPUS_DISCOVERED` GSQ; no C# | Automate's native support |

Tools (Assayer's Lens, Gloam Lantern, Reagent Satchel) are not apparatus; docs 07, 04 and 03b own them.

#### 3 · The 1.0 machine list (14 BigCraftables)
Kinds and caps follow doc 12 §5. Names are working names; unlock sources are set by doc 14 (§2, §4), summarized here.

**Engineered ⚙︎ (Tobin)**
| Apparatus | Always on | Enabled by a neighbour | Notes | Unlock (doc 14) |
|---|---|---|---|---|
| **Calcinator** | Calcination; **decomposition** | — | fast bulk decomposition; burns a fuel (coal or Bitumen) as an additional consumed item | Tobin, who arrives after the Furnace Room |
| **Process Vat** | Dissolution; Fermentation | **Distillation** with Vapor; **Separation** with Fulgur (electrolysis) | the shared engineered vessel; most of Tobin's line is Vats in a row | Cistern |
| **Press** | Conjunction; Coagulation | — | alloys and moulds; Electrum, Pulvis Pyrius, Saxum | Cistern |
| **Boiler** | Distillation of its own fuel recipe (Ignis + Aqua → Vapor) | — | power source: **Vapor** to up to N machines in its block, nearest first (placeholder 4) for a set time per charge | Cistern |
| **Lightning Coil** | Conjunction of its own fuel recipe (Ignis + Aer → Fulgur) | storms charge it free, like a lightning rod | power source: **Fulgur**, stored as charges; also **overclocks**: recipes that list the *Fulgur* state may run faster with more residue (§1a), which replaces doc 04's Bellows | Tobin's letter after the first storm once the Cistern is restored |

**Minor arcane ✦ (Oriel)**
| Apparatus | Always on | Enabled by a neighbour | Notes | Unlock (doc 14) |
|---|---|---|---|---|
| **Athanor** | Calcination; **decomposition** | — | slow, better profile (top two Primes), little residue. Fed Ignis + Ignis it **kindles** (Flamma Viva) and stays lit for good, and is then an arcane **heat** source for up to 2 machines in its block, nearest first | one given by Oriel at the intro; recipe from the Furnace Room |
| **Alembic** | Dissolution; Fill | **Distillation** with heat (a kindled Athanor or a Boiler) | starter glassware; fills empty flasks, vials and ampules as a task, the bulk route for vials (doc 15 §2a) | intro (recipe + one) |
| **Retort** | Separation; Coagulation | — | starter glassware; the neighbour-sensitive one (most adjacency Bonus effects target it) | intro (recipe + one) |
| **Hermetic Vessel** (Vas Hermeticum) | Conjunction; Fermentation | — | the sealed egg of the Work: unions in the light, putrefaction in darkness (darkness is the Required condition of every putrefaction recipe) | Furnace Room |
| **Pelican** | Distillation | — | Bennet's advanced shape: runs `Advance` recipes (doc 12 §5) up to gold, a slow arcane route to quality | Bennet, after the bus repair |

**Ritual ✦A / ✦C**
| Apparatus | Offers | Notes | Unlock (doc 14) |
|---|---|---|---|
| **Ritual Altar** | every operation, for recipes marked ✦A, plus Ritual | merges doc 04's Conjunction and Fixing Altars; catalysts are staged on it; Required planetary day, hour or moon conditions live on the recipes | Sanctum |
| **Circle Sigil** *(Furniture, not a BigCraftable)* | turns the altar at its centre into a **Ritual Circle** (✦C): one batch of up to a stack, catalysts at the four points | a 5×5 walkable rug, so it costs floor but no machine slot | Crystal Vault |

**Specialists and discovery**
| Apparatus | Offers | Notes | Unlock (doc 14) |
|---|---|---|---|
| **Alchemy Bench** | Combination on the bare canvas, plus every operation offered by the equipment in its block (§7); Fill on its Infuse tab (doc 15 §2a) | two-tile groups, three after a workshop unlock (a flag, not a new item); every Bench in a block shows the same canvas | intro; three-tile groups from the Library |
| **Quarry Crucible** | Conjunction for metals (S) | planetary metals on their weekday; Orichalcum with Fulgur | Agnes, after the Quarry bridge |
| **Ley Tap** | none (world tap) | placeable only on a ley-node tile; yields that node's Primes daily | Hesper, 2 hearts |

**Appended vanilla rules:** Furnace (Gold Bar + Argentum → Electrum; Metallum rules), Keg (Vitae + Ros Maialis → Aqua Vitae). They only accept known recipes. The Keg's is discovered at the Bench like any other, with a Keg in its block; the Furnace's takes a Gold Bar, so it comes from a recipe source (doc 14 §1).

**Every operation stays reachable on both lines** where Aether allows:
| Operation | Engineered ⚙︎ | Minor arcane ✦ | Ritual ✦A |
|---|---|---|---|
| Calcination (+ decomposition) | Calcinator | Athanor | Altar |
| Dissolution | Process Vat | Alembic | Altar |
| Separation | Process Vat + Fulgur | Retort | Altar |
| Conjunction | Press | Hermetic Vessel | Altar |
| Fermentation (incl. Putrefaction) | Process Vat | Hermetic Vessel (dark) | Altar |
| Distillation | Process Vat + Vapor | Alembic + heat; Pelican | Altar |
| Coagulation | Press | Retort | Altar |
| Combination | Alchemy Bench | Alchemy Bench | — |
| Ritual | — | — | Altar, Circle |

Doc 04 proposed about 25 machines (7 engineered, 2 support, 5 minor arcane, 2 altars, a circle, 4 specialists, a Cooling Coil, a Salt Lamp, a Bellows and unnamed flower-fed apparatus). This list has **14 BigCraftables plus one rug**.

Undecided: decomposition speed (Athanor and Calcinator times) and whether the Calcinator arrives earlier, see [Q23](../plan.md#q23).

#### 5 · Power, heat and the "power inputs" rule
Vapor, Fulgur and Flamma Viva are **Power class** (doc 03b): never items. Three recipes in doc 03a listed them as inputs (consistency check 1). **Rule**: a Power substance is never a recipe input; a recipe that needs one carries a **Required `power` condition** instead (doc 12 §4 already has the kind), met when a supplying source is adjacent or, for Flamma Viva, when the apparatus itself is a kindled Athanor.
| Recipe | Was | Now |
|---|---|---|
| **Orichalcum** | Metallum + Fulgur | Metallum, Required Fulgur, at the Quarry Crucible (or on the Bench, in a charged Coil's zone) |
| **Cinis Phoenicis** | Flamma Viva + Vitae | Vitae, Required Flamma Viva: calcined in a kindled Athanor (or on the Bench, in a kindled Athanor's zone) |
| **Perpetuum Mobile** | Motus + Vapor + Ordo, crafted | Motus + Ordo + Orichalcum, Required Vapor, as a hand-made **ritual at the Altar with a Boiler beside it**. Crafting can't read neighbours, and an altar fed by Tobin's steam is the first of doc 04's **blended** moments, fitting a Mechanist capstone. Orichalcum keeps it late (doc 03a) |

**Supplying power.** A power or heat source reaches every machine in its **block**: everything joined to it by touching, diagonals included, or by Automate's connector paths, as §7 joins a Bench's block, whether or not a Bench is among them. It feeds only machines that have a neighbour state for what it gives, nearest first, up to its `MaxConsumers`; a machine two sources could reach takes the nearer (§1a); a machine it can't reach because the cap is full stays unpowered and says so on hover. Which machines a source feeds depends only on the arrangement; charge only decides whether a powered recipe can run now (§1a). A Lab hearth is the exception: it heats only the floor tiles beside it (doc 18). A source holds a power state in `modData`: Vapor and kindled Flamma Viva run for a duration (Vapor) or for good (Flamma Viva); Fulgur holds charges, and each powered cycle it feeds spends one. Power is checked in the **load-time snapshot** (doc 12 §3), so a Boiler going cold mid-cycle never ruins a batch.

#### 6a · Which recipe an automated machine runs
"Best" is never decided by the mod, so a line makes exactly the output the player wants even when a more advanced recipe is unlocked. A machine's **tasks** are an **input filter**: they say which multisets Automate pulls from the block's chests. Once inputs are loaded, the recipe is fixed by inputs plus neighbour state (§1a), so tasks never choose between recipes.
- **Tasks come from processes.** The player draws processes on the Alchemy Bench (§7, doc 16 §6). Each machine on a process gets that step's recipe as a task. A machine on several processes has several tasks and runs whichever one's inputs arrive first.
- **No task, no automation.** A machine takes nothing from Automate until a process gives it a task, so a new line never starts on a surprise recipe. Hand loading is separate: the player can load any discovered recipe by hand, and doing so never changes the tasks.
- **Visible:** each task's output shows as a small icon on the machine and in its hover tooltip.
- Stored in `modData` (`Tasks`), so it syncs in multiplayer and is inert without the mod. Picking a machine up clears its tasks, and the process shows that step as broken until another machine takes it.

#### 7 · Blocks and processes (Automate)
Automate moves every item that moves on its own. ValleyOpus has no logistics of its own, and Automate is a required mod (doc 01).
- **The block.** An Alchemy Bench's block is the Bench plus every machine and chest joined to it by touching, diagonals included, or by Automate's connector paths: what Automate would join into one machine group. A Junimo chest's farm-wide link doesn't extend a block. Every Bench in a block shows the same block.
- **The canvas follows the block.** Each kind of equipment in the block appears once on the Bench's canvas, with its reactions (doc 16 §3). Building a machine and placing it in the block adds it; taking away the last one of a kind removes it. Altars and Ritual Circles never appear on the canvas, because rituals are learned at Alchemy level-ups (doc 07).
- **Processes.** On the Bench the player draws a process: from a chest, through one machine after another, to a chest, choosing at each machine one of its known recipes that the step before can feed. Each machine on the process gets that recipe as a task (§6a).
- **Input chests.** The chest a process starts at is its **input chest**, and the player can add more. Only the process's first machine takes from its input chests, and nothing is put into one except by a process that ends there, so a machine that breaks items down never eats the block's products. One process can end at another's input chest, which is how processes chain.
- **Several processes, no overlap.** A block runs any number of processes, as long as no machine and no input chest is on two of them.
- **Links are a plan, not pipes.** Automate still moves every item through the block's chests. A process's last machine puts its output in the chest the process ends at; between steps, an output waits in the block's other chests, where the next machine's task picks it up. A drawn link says which machine takes an item next, never that the item skips the chests.
- **Multi-input recipes** fill over several Automate passes, one item each (doc 09 §9).
- **Power sources** are refuelled by a task like any machine: a Boiler with a Vapor task takes Ignis and Aqua from the block's chests.
- **Altars and hand-made-only recipes:** an altar works anywhere. One inside a block can be staged by a task, never triggered; one outside any block is staged by hand. Hand-made-only recipes can't be tasks at all (doc 04).
- **Readable in play:** the Bench's Processes tab is where a block is read. Every process shows as arrows between machine and chest icons, machines with no task are greyed out, and a broken step (a machine that left the block, a recipe the step before can't feed) shows in red (doc 16 §6). Hovering a machine in the world says "Tasks: Calx, Vitrum".
- **Teaching moment:** Tobin's first-line lesson (doc 02, Summer) walks the player through placing three machines and a chest beside a Bench, then drawing their first process.

#### 8 · Edge cases
- **Multiplayer:** machine state lives on the object's `modData`, so it syncs with the location; the resolver reads the host-synced codex. Power-state expiry uses in-game time, not a per-screen timer.
- **Joja route:** unlock flags come from doc 14, set on both routes; no apparatus names a CC flag.
- **SVE and tie-in mods:** they add recipes and tag weights, never machines, in 1.0. A content pack that adds an apparatus adds an `Apparatus` row plus its BigCraftable (data only).
- **Walk of Life and perks:** perks modify speed, yield, residue and caps through doc 12's additive-then-clamp rule; no perk adds an operation to an apparatus.
- **Uninstall (S3):** apparatus are vanilla BigCraftables with `modData`; without the mod they become inert. Staged trays are emptied into a chest by the "prepare for removal" command.

#### 9 · Late-game scale check (doc 02)
Target: one T3 Lab per Familiar (four) is **more than enough** for a setup producing every item. The first rough count is below; **doc 18 §2c re-ran it on the real floorplans** (T3 ≈330 usable tiles): one Lab can't hold everything, two can, four are more than enough.
- About 75 recipes in 1.0 (36 Tier 1, ~25 Tier 2, 3 dark twins, 3 metals, ~4 stage advances, 4 Tier 3). Recipes sharing an apparatus kind can share a machine over a week, but a "produce everything at once" setup needs about one machine each: **~75 machines**.
- Each needs its share of a chest, a power source and a walkway: about **5 tiles per machine**, so ~375 tiles; plus 2–3 Ritual Circles at 25 tiles each: **~450 tiles**.
- Taking the Big Shed interior as roughly 200 usable tiles (to verify) and T3 as 1.5× that (~300), four T3 Labs hold ~1,200 tiles. The full setup fits in two, leaving room for scale and decoration. ✓

### Content inventory
- 14 BigCraftables (§3) and 1 Furniture rug (Circle Sigil); 2 appended vanilla machines.
- 3 power sources with their fuel recipes (already Tier 1 rows in 03a: Vapor, Fulgur, Flamma Viva).
- About a dozen adjacency conditions (power, heat, darkness, flowers by tag, ley node, Lab tier, overclock), sharing doc 12's `Conditions` asset.
- 6–10 ley nodes (examples in doc 04; sources and reveals in doc 14).
- Crafting recipes for every apparatus (doc 14 sets their unlocks; Vitrum for glassware, Saxum and metals for Tobin's machines).
- Slice (S1): all six of Alchemy Bench, Athanor, Alembic, Retort, Hermetic Vessel and Calcinator (doc 11 §1).

### Balance hooks
Doc 06 metrics per apparatus: GPTD per tile including its share of power and chest tiles; Boiler `MaxConsumers` and duration (the Factorio ratio); Coil storm charge rate and overclock size; Athanor heat range; decomposition `YieldMultiplier`, `ResidueRate` and `Concentration` per decomposer; Ley Tap units per day; Circle batch size. All placeholders.

**Decomposition is quick**: breaking items into Elements is a basic step done constantly, so neither decomposer may feel slow. Placeholder times: Athanor 30 minutes, Calcinator 10; the sweep tunes them. Whether the Calcinator should also arrive earlier is undecided ([Q23](../plan.md#q23)). The sweep also reports machines per endgame setup against §9.

## Technical

### 6 · The resolver behind `OutputMethod`
1. **Input never goes through vanilla's one-item drop-in alone.** Every ValleyOpus apparatus keeps a **staging tray**: a per-machine global inventory `CharlesDR.ValleyOpus_Tray_<guid>`, which keeps full item fidelity (flavour, quality, `modData`), with the guid in the machine's `modData` `CharlesDR.ValleyOpus/Tray`. All three loaders write to it through one C# entry point: hand loading (a Harmony prefix on drop-in for our machines), the Satchel picker, and Automate (through vanilla's auto-load, which reaches the same prefix). Each asks the resolver "can this item extend the tray toward a recipe this apparatus can run now?" before moving anything.
2. **When the tray exactly matches**, the C# layer calls the vanilla machine output path with the last item as the trigger. The single `Data/Machines` output rule's `OutputMethod` asks the resolver for the match, returns the output item, sets `overrideMinutesUntilReady` from the recipe, and writes recipe ID and condition snapshot to `modData`. Vanilla then handles the processing timer, ready bubble, sprite frames and hand collection, which is why Lookup Anything and most HUD mods show our machines' state with no extra work.
3. **Automate: its own generic handler** (D25; replaces the one-factory plan after spike S2's desk check showed Automate's default factory claims every `Data/Machines` object before any mod's factory is asked). Automate loads our apparatus through vanilla's auto-load, which offers chest items one at a time to the drop-in prefix, so every Automate load goes through `TryStage`: only a **discovered**, non-hand-made recipe among the machine's **tasks** (§6a) is accepted, a machine with no task takes nothing, and a waiting machine refuses everything. A multi-input tray fills over several Automate passes, one item each. **Altars:** a staged-but-untriggered altar looks empty to Automate, which keeps offering items; `TryStage` refuses them, and the refusal is cached (point 4). Automate can't show such an altar as *processing*, which is cosmetic. No code of ours calls into Automate's machine handling: our staging layer still sees every Automate load because a patched `AttemptAutoLoad` marks it as automated. Appended vanilla rules (Furnace, Keg) stay on Automate's native support.
4. **Caching under Automate polling.** The resolver keeps, per apparatus kind and enabled-operation set, an **index of runnable recipes keyed by input item ID and tag**, built at load and rebuilt on discovery events, asset reloads and day start. `SetInput` looks up only recipes whose first input appears in the connected chests' item set, and remembers a "nothing loadable" result per machine until a connected chest's contents change. Condition checks run once per successful match, not per poll.
5. **No held outputs.** Machines only run discovered recipes (doc 07), so every output can be taken by Automate or by hand the moment it is ready.
6. **Lookup Anything and recipe browsing.** Lookup Anything sees each apparatus as a machine with one C#-driven rule, so it can't list our recipes. In 1.0 the **codex is the recipe browser** (doc 07). Display-only output rules that mirror our recipes for Lookup Anything go on the 2.0 list.
7. **Hand loading.** Hand loading accepts an item only if it extends the tray toward a discovered recipe this apparatus can run now, so a machine never takes something it can't use.
8. **Blocks.** A block finder walks out from a Bench over touching tiles, diagonals included, and over Automate's connector tiles, read from Automate's own settings, collecting machines and chests; it ignores the Junimo-chest link. It reruns when an object or floor tile in the location changes, and the result is cached per Bench. The same walk, run from each power or heat source, finds the machines it feeds (§5): each machine picks its nearest usable source by steps through the block, ties broken by tile position (top row first, then left to right), and each source keeps the nearest of those up to its `MaxConsumers`, so the result never depends on load order. The Bench is a `Data/Machines` object with no output rules, so Automate's default factory counts it in the group and a Bench never splits one (spike S21). Input and end chests (§7) are enforced by Harmony patch 10 (doc 09 §14).

### Data shape
All assets are public Content Patcher data under `CharlesDR.ValleyOpus/…`, with `FormatVersion`, namespaced IDs and the doc 12 "disable the row, never crash" rule.

| Asset | Kind | Key fields |
|---|---|---|
| `Apparatus` | CP data | `Id` (= BigCraftable ID), `Kind` (Engineered / MinorArcane / RitualAltar / Bench / Specialist), `NeighbourStates` [{`Id`, `Test` (power kinds or heat feeding it, or none; mutually exclusive)}], `Operations` [{`Operation`, `States` [state IDs]}], `Decompose` {`YieldMultiplier`, `ResidueRate`, `Concentration`, `Minutes`} or null, `QualityCap` (null = the kind's default), `TrayCapacity`, `Trigger` (Auto / Hand), `Automation` (Full / StageOnly / None), `Power` {`Emits` (substance ID), `MaxConsumers`, `Mode` (Duration / Charges / Permanent), `Amount`, `StormCharge`} or null, `FeedbackStyle` (Mechanical / Arcane / Blended), `UnlockFlag` (doc 14), `NameKey`, `HintKey` |
| `Arrangements` | CP data | `Id`, `FurnitureId` (the rug), `Centre` (apparatus kind it upgrades), `BecomesKind`, `Points` [tile offsets for catalysts], `BatchSize` |
| `LeyNodes` | CP data | `Location`, `Tile`, `Profile` {Prime → weight}, `UnitsPerDay`, `RevealFlag` |
| `Data/Machines` entries | CP data (generated pattern) | one `OutputRule` per apparatus: trigger `ItemPlacedInMachine`, `OutputMethod` = our resolver; Ley Tap uses `DayUpdate`; vanilla Furnace and Keg get appended rules |
| Machine state | C# state, object `modData` | tray contents, recipe ID, condition snapshot, stage, power state (`Emits`, `Until` or `Charges`), kindled flag, `Tasks` [{`RecipeId`, `ProcessId`}] |
| Processes | C# state, location `modData` `CharlesDR.ValleyOpus/Processes` | per process: `Id`, `Steps` [{machine tile, `RecipeId`}], `From` and `To` chest tiles; the Bench redraws each process from it and marks a step broken when its machine is gone |

Recipes keep `ApparatusKinds` and `ApparatusIds` as doc 12 defines; an apparatus runs a recipe when its `Kind` is listed (or its `Id`, for specialists and vanilla) and the recipe's `Operation` is offered in the current neighbour state. Recipes gain one field for this: `NeighbourStates` [state IDs], which is required and never empty (§1a). The validator checks it against each listed apparatus kind's states.

### Tech hooks
- **`Data/Machines`:** one rule per apparatus with `OutputMethod`; `AdditionalConsumedItems` for the Calcinator's fuel; `ReadyTimeModifiers` empty in our rows but never blocked, so other mods' machine-speed edits apply on top of the resolver's minutes (doc 09 §1a, spike S19); `DayUpdate` for the Ley Tap. Appended vanilla rules use our `VALLEYOPUS_DISCOVERED` GSQ.
- **C#:** the staging layer and drop-in prefix; the resolver index; power-state ticking; the block finder (point 8); the Circle Sigil arrangement check (rug under the altar with the centre tile matching); custom GSQs from doc 12.
- **Risks to verify (doc 09):** that calling the vanilla output path from our staging layer behaves with `probe`; that Automate's generic handler, loading one item per pass, fills our trays (S2, D25); that a Bench joins Automate's groups (S21); Furniture rugs under a BigCraftable (placement order); hover-tooltip cost for power links in large Labs.
- **1.7:** nothing here depends on the crafting or context-tag changes beyond doc 12's notes.
