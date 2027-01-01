# 12 · Recipe & Process Model

Depends on: 01, 03, 03a, 03b, 04, 07 · Feeds: 03/03a (data shape, apparatus column), 05, 06, 07, 09, 13, 14, 15, 17

## Product

### Purpose
One model for everything that turns items into other items: decomposition into Primes, combination at the Alchemy Bench, apparatus and ritual recipes, quality stages, conditions, residue, and the discovery state that gates automation. Every other system reads or writes it, so this doc fixes its **shape**; names, numbers and exact recipes stay content. It serves pillar 1 (mechanical and arcane routes are two kinds of recipe over the same data), pillar 2 (everything decomposes by context tag), pillar 4 (discovery is keyed per recipe, and automation only runs discovered ones), and the extensibility promise in doc 01 (content packs add Primes, substances and recipes as rows, never code).

### Player-facing spec
The model is invisible; the player meets it through four touchpoints:
1. **Decomposing.** Any item goes into a decomposing apparatus and comes out as a few Prime items plus a little Caput Mortuum. The same item always gives the same profile; better apparatus or routes shift the yield and residue, not the profile.
2. **Experimenting.** At the Alchemy Bench the player combines two (later three) Elements they really hold, on the bare canvas or inside the zone of a piece of equipment in the Bench's block. A defined combination plays the discovery, gives the result and records the recipe. An undefined one gives residue, a tiny bit of XP, and marks that combination "tried" so it's never repeated by accident (doc 07).
3. **Running apparatus.** A discovered recipe runs on any apparatus that offers its operation, loaded by hand or by Automate following a process drawn on the Bench (doc 13 §7). Conditions (weekday, weather, moon, darkness, neighbours, catalysts) either gate a recipe or improve its quality and yield. When conditions are wrong, a ritual altar says which ones are missing and what would help.
4. **The codex.** Every recipe and every item has a codex entry. Silhouettes show what's still to find; "tried" marks show dead ends; twin routes show side by side (⚙︎ / ✦).

**Failure state:** never a total loss. An undefined experiment gives residue. A ritual triggered under partly wrong conditions (where its recipe allows it) gives a lower stage plus extra residue. A machine never accepts inputs for a recipe it can't run, so automation can't waste materials.

### Rules & systems

#### 1 · The things in the model
| Record | What it is | Is it an item? |
|---|---|---|
| **Prime** | one of the base essences (eight by default) | always (R4), held in the Satchel |
| **Substance** | anything made from Primes or other substances: Tier 1–3, dark twins, metals, residue | depends on its **class** (doc 03b): Item, Power, Process state, or In-machine intermediate |
| **Product** | an item made from at least one Element (its active ingredient) and at least one input that isn't an Element (its base), with outside uses: vials, food, fertilizer, gear, gifts (doc 15 §1) | yes; its uses are owned by doc 15, not here |
| **Operation** | a kind of transformation: Calcination, Dissolution, Separation, Conjunction, Fermentation (incl. Putrefaction), Distillation, Coagulation, Combination (the Bench), Ritual, Craft, Cook, Fill | no; a label recipes and apparatus share |
| **Apparatus kind** | Engineered ⚙︎, Minor arcane ✦, Ritual altar ✦, Ritual circle ✦, Alchemy Bench, Vanilla machine, Specialist, Crafting, Kitchen | no; sets the default quality cap and automation class |
| **Recipe** | inputs + operation + kinds + conditions → output, with quality, residue and discovery rules | no |
| **Condition** | a named, reusable test (GSQ, adjacency, location, catalyst, power) | no |

Vanilla items are never redefined. They take part as **inputs** (by item ID, context tag or category) and occasionally as **outputs** (e.g. a recipe that yields a vanilla gem).

#### 2 · Decomposition
Decomposition is a single built-in rule rather than a recipe per item, because it has to work on every vanilla and modded item.
1. **Profile.** Sum the Prime weights of every context tag and the category the item carries (tag-weight table). If nothing matches, use the category default; if the category has none, the global default. Normalize to 1. Drop Primes below a readability threshold (placeholder 10%) and renormalize, so profiles stay short.
2. **Overrides win.** An item override pins the profile, the yield, or both. Integration packs (SVE, RSV, East Scarp, Alecto) live here.
3. **Yield.** `units = max(1, floor(k · price^e · (1 + q_bonus · quality)))`, with `e ≈ 0.5` (sub-linear, doc 03). Units are split across the profile by largest remainder, so the total is exact and deterministic.
4. **Route modifiers.** The decomposing apparatus applies a yield multiplier, a residue rate and optionally a *concentration* (the Athanor's "better profile" keeps only the top two Primes). The Perditio route raises yield and residue together. They belong to the apparatus (doc 13), not the item.
5. **Equivalent exchange.** The summed value of the Primes produced must stay below `ratio · sell price` (placeholder 0.8). Units are clamped to enforce it, so no item decomposes for profit; the load-time validator and the sweep report every clamp (Tech hooks).
6. **Aether is gated.** Only tags on the explicit Aether source list (prismatic shard, solar and void essence, legendary fish, Mr. Qi items, ley nodes) carry Aether weight; the category defaults never do.
7. **ValleyOpus items** decompose by a pinned override at a loss; Caput Mortuum refuses decomposition (doc 15 §6). Hand-made-only items and capstones refuse decomposition.

#### 3 · Recipes
A recipe is one row. Its inputs are a **multiset** of any length (only the Bench limits how many it accepts, so four or more need no rework): order never matters, and each input is an **ingredient spec**:
- an exact item ID (a Prime, a substance, or a vanilla item), or
- a context tag or category (`category_fish`, `color_red`, `flower_item`), so modded items work without patches,
- each with a count and an optional minimum quality.

**Matching.** Given the apparatus (its operation, kind and modifiers), the loaded inputs and the current context, the resolver:
1. keeps recipes whose operation and kind the apparatus offers, and whose input specs can be satisfied one-to-one by the loaded items, with **exact count of inputs** (no partial matches: a three-tile Bench group containing a defined pair is not that pair);
2. drops recipes that are disabled on this farm (unselected secret candidates, broken pack references) or not discovered, unless this is an attempt at the Bench (below);
3. drops recipes whose **Required** conditions fail;
4. returns the **single** survivor. By construction there is never more than one: no two recipes may share an apparatus kind, a neighbour state and an input set, where tags overlap if any real item satisfies both. Selecting conditions (neighbour states, Variants) are partitions, and no recipe matches "any" state. A pair that could both match is a **load-time validation error** for the pack that added the later one, so the resolver never ranks candidates and ambiguity never reaches play (doc 13 §1a).

Condition snapshots are taken **when inputs are loaded** for apparatus (matching doc 04's adjacency rule) and **at trigger time** for rituals. The snapshot is stored with the machine, so reloads, Automate and multiplayer all see the same result.

**Discovery happens at the Bench.** Every recipe is discovered at the Alchemy Bench (doc 07): an attempt there is the only time the resolver considers an undiscovered recipe. A machine accepts inputs, by hand or from Automate, only for recipes the farm has discovered, so no machine ever starts or finishes an undiscovered recipe.

**One recipe, many places.** A recipe lists every apparatus kind it can run on. On the Bench, the bare canvas is the Combination kind, and each equipment icon is its apparatus kind in the neighbour state it shows (doc 16 §3), so a pair dropped in the Alembic's zone attempts the Alembic's recipes. Discovering Ignis + Aqua → Vapor on the Bench is therefore the same discovery that lets a Boiler run it. What the Bench gives follows the recipe:
- an **Item** output is made there, one batch at base quality;
- a **Power** or **Process-state** output is revealed in the codex and leaves a harmless puff instead of an item;
- a **hand-made-only** recipe is learned, not made: the Bench consumes nothing, plays the discovery and records the recipe, and the player crafts it by hand. A **ritual** (Ritual Altar or Circle kind) is never tried at the Bench: it is granted at an Alchemy level-up (doc 05, doc 07).

**Undefined combinations.** Only the Bench accepts inputs that match no recipe; every apparatus rejects them, so automation can't waste materials. An undefined Bench attempt yields residue, a little XP, and records a **tried** key.

**Input counts.** The Bench's group size is data (2, then 3 after the workshop unlock). Recipes with more inputs than the current size are not attemptable; the codex shows them as "needs a larger bench" once hinted.

#### 4 · Conditions
A condition is a named record with a **kind** and a **use**:
- **Kinds:** a GSQ (weekday, season, weather, time, location, festival); a ValleyOpus GSQ we register in C# (moon phase, planetary day or hour, darkness, ley node, inside a Lab of tier ≥ N, discovered); **adjacency** (a neighbour with a tag, in a direction set, within the 4 or 8 tile setting); **catalyst** (extra consumed items, or Shades from a Gloam Lantern); **power** (adjacent Vapor, Fulgur or a Flamma Viva lamp state).
- **Uses:** **Required** (the recipe won't run without it), **Bonus** (adds quality steps, yield or speed when met), or **Variant** (selects a different recipe; per A2 that's only for named products, which are then separate recipe rows sharing inputs, with the Variant condition as their extra Required condition, while the base row requires its negation, so the two never both match). **For automatable recipes, a Variant may only use player-controlled conditions** (neighbour state, catalyst, location). Weekday, weather, season, moon and time may only gate or add a Bonus there, so an automated line never changes output with the environment (doc 13 §1a). Environmental Variants are for hand-triggered and hand-made recipes. On a day a gate isn't met, an automated machine **waits idle**: it refuses inputs and makes nothing, not even residue.

Conditions are referenced by ID, so the same "Monday" or "heated" record is reused everywhere and the codex can show "?" for an undiscovered neighbour effect. Doc 04's **mode switches** (an Alembic dissolves *Cold* and distills *Heated*) are two recipes on the same apparatus whose neighbour states don't overlap (doc 13 §1a).

Undecided: where darkness holds outside a Lab (night outdoors, caves, unlit rooms), since darkness is Required for every putrefaction recipe, see [Q2](../plan.md#q2).

#### 5 · Quality stages
Each recipe has a **quality rule**:
- **Base mode:** `Fixed` (a set stage), `InheritMin` (the lowest input quality, the default for engineered lines), `InheritAverage` (rounded down), or `Advance` (input quality + N; for stage-advancing rituals).
- **Modifiers**, all additive with one clamp: met Bonus conditions, catalysts (Sal Fixum prevents a drop; Mercurius Fixus locks the current stage), the Lab tier bonus (doc 18), and perks (doc 05's rule: each perk a distinct variable, shared variables add then clamp).
- **Cap:** from the apparatus kind unless the recipe sets a lower one. Defaults (doc 04, doc 13 §3): Engineered = silver (gold with perks), Minor arcane = gold, Ritual altar and circle = iridium. Perks may raise a cap only where doc 05 says so, and never past iridium.
- **Floor:** the recipe's minimum, so a degraded ritual drops at most to its floor.

Vanilla quality has no stage 3, so `Advance` steps over it (gold → iridium is one step).

**Primes carry no quality**. An item's quality raises its decomposition yield instead. Quality enters at the substance stage through apparatus, conditions and rituals, which keeps the Satchel to one stack per Prime and makes the arcane route the way to high stages.

#### 6 · Processes (multi-stage work)
The Great Work is a chain of ordinary recipes, not a special system: a **stage-advance recipe** takes item X at stage *s* and returns X at stage *s+1* (Mode `Advance`). Lapis Philosophorum is Prima Materia advanced through all four stages, then a final hand-made-only ritual whose input spec requires Rubedo. **Process states** (Cauda Pavonis, and the colour stage names) are Process-state substances: codex entries shown in the machine and fired as discovery events (e.g. "first nigredo → albedo advance"), never items. Player-facing text for a stage advance names qualities the vanilla way ("raised to gold quality"), per R1.

#### 7 · Twin routes and dark twins
- **Twin routes:** recipes can share a `TwinGroup` ID. The codex shows a group's mechanical and arcane members side by side, and the sweep compares them. Usually the members share an output and differ in cost, conditions and quality cap; a twin route always shares its output. A group may instead mark a **counterpart pair**: different outputs from different inputs shown side by side, like Electrum (⚙︎) and Rebis (✦A).
- **Dark twins:** a substance may name its `Polarity` twin. Putrefaction recipes (bright → dark) are ordinary Fermentation recipes with a darkness condition and, for higher tiers, a Shades catalyst.

#### 8 · Residue
Each recipe has a **residue rule** with three amounts (count and chance): on success, on a partial ritual (wrong Bonus conditions, or a Required condition the recipe marks as *soft*), and on failure. The Bench's undefined-combination residue is a global default. Residue chances use a deterministic seed (day, location, tile, recipe), so reloading or a farmhand's view never changes the result.

#### 9 · Hand-made only, gifts and crafting
- `HandMadeOnly` on a recipe: Automate can neither stage nor load it, nor collect its output, and no process can make it a task; only the player loads, crafts or triggers it. Codex counts only hand-made crafts for it (doc 07).
- Recipes with operation `Craft` compile into vanilla crafting recipes and `Cook` into vanilla cooking recipes, so the crafting menu, the kitchen and Better Crafting see them. Both are learned from a recipe source (doc 14 §1), never at the Bench.
- A `Fill` recipe is one Element and one empty container (Potion Vial, Elixir Flask or Coating Ampule) that doc 15a gives it a form for; an Element can have up to three. It is known once its Element's `item:` key is set (doc 15 §2a), and runs by hand on the Bench's Infuse tab or as an Alembic task.
- **Products need a base.** A recipe whose output is a product takes at least one Element and at least one input that isn't an Element; the load-time validator disables any that doesn't (doc 15 §1).

#### 10 · Discovery state
Discovery is keyed by **namespaced IDs**, stored once per farm in host save data, and synced to farmhands (doc 07). Keys:
| Key | Set when | Unlocks |
|---|---|---|
| `recipe:<RecipeId>` | the recipe is completed at the Bench, or taught by a recipe source (doc 14 §1) | running it on machines, by hand or by Automate, and as a task |
| `item:<ItemId>` | the item is first obtained or revealed (the Bench, decomposing, assaying, a gift or a shop) | its codex entry and silhouette; for an Element, its vial (doc 15 §2a) |
| `tried:<signature>` | an undefined Bench attempt | the "tried" mark; signature = the sorted list of input item IDs |
| `assay:<ItemId>` | first Assayer's Lens use on it | its tooltip row gains the units and loses the "?", becoming the full profile (doc 16 §11) |
| `effect:<ConditionId>` | a Bonus condition or adjacency effect first fires, at the Bench or on a machine's batch | its "?" replaced in the codex |
| `count:<ItemId>` (+ hand-made count) | each craft | codex depth lines at 1, 10 and 50 |

Each key records the day and the discovering player for the shared-codex notice. A key whose ID no longer resolves (a removed pack) is kept but hidden, so reinstalling the pack restores it.

Undecided: whether a discovery should unlock more than its own recipe if completing the codex proves too slow, see [Q12](../plan.md#q12).

#### 11 · The per-farm secret recipe
- Recipes flagged `SecretCandidate` belong to a named **pool**. On a new save, the farm seed (`hash(game unique ID, reroll count)`) picks the pool's set number of recipes (1–2) for this farm. Unpicked candidates are **disabled**: the resolver ignores them and the Bench treats their inputs as undefined.
- The pick and the re-roll count live in the farm's codex data, so every player shares it.
- Hesper's almanac and readables reference the picked recipe by ID, so hints follow the seed automatically.
- **Re-roll:** the re-roll ritual (doc 07) increments the count and re-picks. A discovered secret is **replaced** on re-roll, and its codex entry stays as lore.

#### 12 · Edge cases
- **Multiplayer:** the host is authoritative for discovery and the secret seed; machines resolve recipes where they are, from the same synced data. Seeded residue makes results identical on every screen.
- **Joja route:** no recipe references a CC-only flag directly; it references unlock flags that doc 14 sets on both routes.
- **SVE and tie-in mods:** they add tag weights, overrides and, where needed, recipes as pack rows. Tag-based input specs mean most of their items need nothing.
- **Automate and hand loads:** both ask the resolver "is this a valid input here?" before moving an item, so discovery gating, hand-made-only refusal and condition checks live in one place.
- **Walk of Life:** perks only touch quality, speed, residue and yield modifiers through the additive-then-clamp rule; no perk adds or removes recipes.
- **Uninstall (S3):** recipes are data; machines keep only a recipe ID and a snapshot in `modData`, which is inert without the mod.

### Content inventory
Placeholder counts for 1.0 (rows, not final names):
- 8 Primes; 36 Tier 1 recipes (one per cell); about 25 Tier 2 recipes plus their twin routes; 4 Tier 3 routes; 3 putrefaction recipes (dark twins); 3 planetary-metal recipes; about 4 stage-advance recipes (per stage, generic by tag where possible).
- About 20–30 conditions (weekdays, weather, moon phases, darkness, ley nodes, a dozen adjacency effects, catalysts).
- Appended vanilla-machine recipes (Furnace accepts Metallum, Keg accepts Vitae for Aqua Vitae; doc 04).
- One secret pool with about 6–8 candidates, 1–2 picked per farm.
- A tag-weight table of roughly 60–100 rows plus a default per vanilla category; overrides only where the sweep shows a need.
No new items are created by this doc; every row's output already exists in doc 03a or 03b.

### Balance hooks
Doc 06 metrics read straight from this data: GPTD and value per tile and per ingredient use recipe inputs, outputs, times and quality caps; arcane recipes are averaged over a week of conditions. Placeholders to tune in the sweep: `k`, `e`, `QualityBonus`, `Threshold`, `ExchangeRatio`, per-apparatus yield and residue rates, quality caps, Bonus condition sizes, ready times, and residue amounts. The sweep also reports days-per-year per recipe (condition stacking), Prime source diversity from the tag table, and the all-six-professions quality clamp.

## Technical

### Data shape
All registries are **public Content Patcher assets** under `CharlesDR.ValleyOpus/…`, edited with `EditData`. Each carries a `FormatVersion`. IDs are namespaced (`{{ModId}}_Name`). In our own base CP pack, `{{ModId}}` resolves to the content pack's ID (`CharlesDR.ValleyOpus.CP`), not the C# mod's, so base-pack rows write the `CharlesDR.ValleyOpus_` prefix literally; third-party packs use their own `{{ModId}}_` prefix. Pack references that don't resolve disable the row with a SMAPI warning, never a crash.

| Asset | Kind | Key fields |
|---|---|---|
| `Primes` | CP data | `Id`, `ItemId`, `Group` (Element / Principle / Rare / pack-defined), `Color`, `NameKey`, `GlossKey`, `SortOrder` |
| `Substances` | CP data | `Id`, `ItemId` (null unless Item class), `Class` (Item / Power / ProcessState / Intermediate), `Bottleable`, `Tier`, `Polarity` twin ID, `Tags`, `NameKey`, `GlossKey`, `FlavorKey` |
| `Recipes` | CP data | `Id`, `Inputs` [{`Item` or `Tag` or `Category`, `Count`, `MinQuality`}], `Operation`, `ApparatusKinds` [], `ApparatusIds` [] (specialists and vanilla machines only), `Conditions` [{`ConditionId`, `Use`, `Soft`, `Effect`}], `Output` {`Id`, `Count`, `Flavor` (optional `DROP_IN`-style)}, `Quality` {`Mode`, `Steps`, `Cap`, `Floor`}, `Residue` {`Success`, `Partial`, `Failure`}, `Minutes` or `Days`, `HandMadeOnly`, `TwinGroup`, `Discovery` {`TableAttemptable`, `Hidden`, `HintKeys`}, `SecretPool` |
| `Conditions` | CP data | `Id`, `Kind`, `Query` (GSQ string) or `Adjacency` {`Tag`, `Directions`, `Range`} or `Catalyst` {`Item`/`Shades`, `Count`} or `Power`, `NameKey`, `HintKey` |
| `Operations` | CP data | `Id`, `NameKey` (packs may add operations; doc 13 maps them to apparatus) |
| `Decomposition/TagWeights` | CP data | `Tag` or `Category` → {`Weights` {`Prime`: weight}, `AetherSource`} (doc 03 has the full shape) |
| `Decomposition/CategoryDefaults` | CP data | `Category` → profile |
| `Decomposition/Overrides` | CP data | `ItemId` → {`Profile`, `Units`, `Refuse`} |
| `Decomposition/Settings` | CP data (GMCM economy knobs read it) | `k`, `e`, `QualityBonus`, `Threshold`, `ExchangeRatio`, default residue |
| `SecretPools` | CP data | `Id`, `PickCount` |
| Farm codex | C# state, host save data | discovery keys (section 10), secret picks, re-roll count, Bench group-size flag |
| Machine state | C# state, object `modData` | recipe ID, condition snapshot, stage, staged inputs, tasks (doc 13) |

**Derived, never stored:** the Tier 1 grid (n Primes give n(n+1)/2 cells; missing pairings are undefined combinations and flagged by the validator), the codex layout, per-recipe "days a year it can run", and the sweep tables.

### Tech hooks
- **Resolver in C#.** One recipe resolver serves the Bench, every apparatus, Automate input acceptance, the codex and Lookup Anything. Approved (details in doc 13): apparatus are `Data/Machines` entries with a C# `OutputMethod` that calls the resolver, and Automate's own generic handler runs them (D25; doc 13 §6.3), so the discovery gate, the task filter, hand-made-only refusal and ritual staging live in our staging layer, which every loader goes through (doc 09 §5a, §9).
- **Custom GSQs** registered in C# (`VALLEYOPUS_DISCOVERED`, moon phase, planetary hour, darkness, ley node, Lab tier) so conditions also work inside plain `Data/Machines` rules and other packs' data.
- **Crafting** and **cooking** recipes compile into `Data/CraftingRecipes` and `Data/CookingRecipes`; vanilla-machine rules are appended to `Data/Machines`, never replacing.
- **Validation at load:** unresolved references, ambiguous matches, missing Tier 1 cells, equivalent-exchange clamps and hand-made-only recipes on automatable-only apparatus are reported in the SMAPI log; a console command dumps the report.
- **Risks:** resolver cost when Automate polls many machines (cache matches per apparatus and input signature; invalidate on discovery or data reload); `OutputMethod` plus Automate behaviour to verify (S2).
- **1.7 migration:** 1.7's `Data/ContextTags` and data-model crafting recipes affect only the tag reader and the crafting compiler; the recipe asset itself is ours and stays.
