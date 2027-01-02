# 09 · Technical Architecture

Depends on: 00, 01, 03, 03a, 03b, 04, 05, 07, 11, 12, 13, 14, 15, 16, 17, 18 · Feeds: execution planning, every build, 19, 20, 21

## Technical

### Purpose
This doc turns the shapes fixed in docs 03–18 into one buildable design: which projects and packs exist, which code runs where and when, how data flows from Content Patcher rows into the game, how state is saved and synced, which framework and Harmony touchpoints we take on, and which risks the first build must prove. It serves the multiplayer-safe, safe-to-uninstall and extensible promises (doc 01) and Charles's rule of testing from the first commit (doc 11 §6). **It adds no gameplay rules.** Where this doc and an owning doc disagree on a rule, the owning doc wins and this doc is corrected; where they disagree on how something is built, this doc wins.

### Player-facing spec
None of its own. Players meet this architecture only through what docs 07, 13, 16 and 17 already specify: machines that behave like vanilla machines, co-op that just works, saves that survive updates and removal, and other mods left intact.

### Rules & systems

#### 1 · Shape in one picture
```
 Content Patcher packs                 C# mod (SMAPI)                               Game
 ─────────────────────                 ─────────────────────────────────────        ─────────────────
 [CP] ValleyOpus        ─EditData─►   our registries ─► Validator ─► Engine index     Data/Objects
 integration packs                     (CharlesDR.ValleyOpus/…)          │            Data/BigCraftables
 other modders' packs                        │                           ▼            Data/Machines
                                             └─► Data compiler ─────────────────────► Data/CraftingRecipes
                                                                                      Data/Buffs
 players' actions ─► Game adapter (staging layer, neighbour scan, GSQs, menus) ─► Engine (pure) ─► results
 host save data  ◄─► Farm state services (codex, unlocks, Familiars) ◄─► sync messages ◄─► farmhands
```
Three rules hold everywhere:
1. **The engine decides, the adapter acts.** Every rule of docs 03, 05, 07, 12, 13 and 17 that can be stated without game types lives in the engine, so it runs in the test project. The adapter only reads the game into plain records, calls the engine, and writes the answer back.
2. **One entry point per question.** "Can this item go in here?", "what does this tray make?", "is this discovered?", "what is this perk's total?" each have exactly one implementation, used by hand loading, the Satchel picker, Automate, the Bench, the codex and tooltips alike (doc 12 §12).
3. **Vanilla shapes at rest.** Everything saved is a vanilla object, a `modData` string, a vanilla global inventory or our host save envelope. Nothing we save needs our code to deserialize except the envelope, which is plain JSON.

#### 1a · Vanilla first, then widely used frameworks
**Rule.** Before any subsystem builds its own mechanism, it uses, in this order: (1) a base-game system or data asset, (2) a widely used framework we already depend on (SpaceCore, Content Patcher), (3) a widely used optional framework, and only then (4) our own code. The goal is compatibility: a mod that changes friendship gains, gift tastes, machine speed, prices, buffs, quests or skill XP should change ours too. Our own code is allowed only where nothing standard fits, and the reason is recorded in the table below. A new subsystem adds its row here first.

| Area | What we use | Status |
|---|---|---|
| Villager friendship, gifts, heart events | vanilla `Data/Characters`, `Data/NPCGiftTastes`, events with friendship preconditions | vanilla (docs 08, 08a, 20) |
| Familiar bonds and hearts | own bond points (doc 18 §4) | own (D22): Familiars are spirits, not villagers, and their hearts give no power |
| Skill, XP, professions, level-up | SpaceCore | framework |
| Machines, timers, ready bubble, collection | `Data/Machines` with `OutputMethod` | vanilla; our minutes are the base, and vanilla `ReadyTimeModifiers` (ours empty, other mods' kept) apply on top (spike S19) |
| Crafting and cooking recipes and learning | `Data/CraftingRecipes`, `Data/CookingRecipes`, each farmer's `craftingRecipes` and `cookingRecipes` | vanilla |
| Buffs and effects | `Data/Buffs`, the `Buffs` field on objects | vanilla; custom handlers only for effects vanilla lacks |
| Prices and profession bonuses | vanilla prices and categories (Artisan for sellables) | vanilla, so price and profession mods apply |
| Fertilizer | vanilla `HoeDirt` fertilizer, with postfixes only for our IDs | vanilla |
| Rings and trinkets | vanilla ring and `Data/Trinkets` slots | vanilla |
| Shops | `Data/Shops` | vanilla |
| Starter quests and story quests | vanilla quest log (`Data/Quests`) | vanilla (doc 11) |
| **Sorenson's contracts** | vanilla **special orders** (`Data/SpecialOrders`) with our own `OrderType`, on Sorenson's own board in the Cistern (vanilla's board menu, opened by a tile action we register for that type; spike S20), with money or a mail-flag unlock as the reward | vanilla (changed here; doc 15 §6) |
| Unlock flags | mail flags plus our GSQ | vanilla |
| Mail, events, dialogue, schedules, maps | Content Patcher data | framework |
| Celebrations | the vanilla hold-up and HUD messages | vanilla |
| Satchel storage | 1.6 global inventories | vanilla |
| Labs | `Data/Buildings` | vanilla |
| Config | GMCM | optional framework |
| Item logistics | Automate | required framework: processes drawn on the Bench only set machines' tasks, and Automate moves every item (doc 13 §7) |
| Workshop bundle board | our own (D20) | own: vanilla bundles can't add rooms, and the board needs Element silhouettes and divination; it looks like vanilla's bundle menu (doc 16 §10); Unlockable Bundles is the alternative (§10) |
| Codex, hints, discovery | our own | own: no base-game equivalent |
| Recipe resolver, adjacency, the Bench and its blocks and processes, rituals, ley nodes, Shades | our own | own: these are the mod's new mechanics |

#### 2 · Repository and packaging
```
ValleyOpus/
  src/
    ValleyOpus.Engine/     net6.0 class library; references nothing from the game, SMAPI or Harmony
    ValleyOpus/            the SMAPI mod: game adapter, UI, integrations; references Engine
    ValleyOpus.Tests/      unit and data tests over Engine and the shipped JSON
    ValleyOpus.Tools/      console tools over Engine: validator, balance sweep, item census, slice-report reader
  content/
    [CP] ValleyOpus/                 the base content pack
    [CP] ValleyOpus - SVE/           one integration pack per 1.0 tie-in (SVE, Alecto, RSV, East Scarp)
    [CP] ValleyOpus - Test Fixtures/ the test content pack (doc 11 §4); never shipped to players
  docs/  TESTING.md  .github/workflows/
```
- **Why the engine is its own project:** the game's assemblies can't be redistributed, so CI can't build the SMAPI mod. CI builds `Engine`, `Tests` and `Tools`, runs the tests, and validates every shipped JSON file on every push (doc 11 §6). The mod project builds locally with the standard SMAPI build package.
- **One download, several folders:** the release zip holds the C# mod, the base CP pack and the integration packs. Each integration pack is gated by `HasMod`, so installing them all is always safe.
- **Shipped split:**

| Component | Kind | Contents |
|---|---|---|
| **ValleyOpus** | SMAPI C# mod | engine, adapter, menus and overlay, SpaceCore skill, sync, save envelope, block finder, GMCM page, custom GSQs, Harmony patches (§13), console commands, UI strings in `i18n/` |
| **[CP] ValleyOpus** | Content Patcher pack | registry rows (docs 03, 05, 07, 12–15, 18), authored vanilla rows (`Data/Objects`, `Data/BigCraftables`, `Data/Buildings`, `Data/Furniture`, `Data/Trinkets`, shops, mail, events, NPCs, schedules, dialogue, gift tastes), maps, sprites, content strings in `i18n/` |
| **Integration packs** | CP, `HasMod`-gated | tag weights and overrides for the tie-in's items, gift tastes, dialogue, small events, ley nodes in the tie-in's own areas (doc 17 §7a) |

#### 3 · Layers and modules
**The engine** (`ValleyOpus.Engine`, pure C#):

| Module | Owns | Owning doc |
|---|---|---|
| `Model` | immutable records for every registry row (Prime, Substance, Recipe, Condition, Apparatus, Arrangement, Unlock, Room, Bundle, Product, Effect, Profession, Perk, LabTier, Familiar, Hint, Milestone, LeyNode, IdAlias) | 03, 05, 07, 12–15, 18 |
| `Registry` | loads rows, upgrades older `FormatVersion`s in memory, resolves references, disables broken rows with a reason | 12 |
| `Validation` | the uniqueness rule with tag overlap, `NeighbourStates` checks, missing Tier 1 cells, Aether weights outside the source list, hand-made-only on automatable-only apparatus, unknown Primes; one report | 12 §3, 13 §1a |
| `Decomposition` | profile, √price units, largest-remainder split, exchange clamp, route modifiers, residue | 03, 12 §2 |
| `Resolver` | the runnable-recipe index per apparatus kind and operation set; "does this item extend the tray?"; the exact match; Bench attempts (doc 07's outcome order); the "nothing loadable" memo | 12 §3, 13 §6 |
| `Conditions` | evaluates condition records against a context snapshot the adapter supplies; Required, Bonus and Variant uses; waits idle | 12 §4 |
| `Quality` | base modes, additive modifiers with one clamp, caps and floors, the stage-3 skip | 12 §5 |
| `Perks` | the perk service: sums perk rows from the player, Lab tier and Familiar by the combine table, clamped | 05, 18 |
| `Codex` | discovery keys, attribution, `tried:` signatures, counts, hints, milestones, the secret pick and re-roll | 07, 12 §10–11 |
| `Unlocks` | unlock evaluation, bundle slot progress, room opening rules | 14 |
| `Blocks` | block membership rules and process validation (a step's recipe can take the step before's output) (§5d) | 13 §7 |
| `Rituals` | staging completeness, trigger checks with their reason line, arrangement matching against a tile grid | 04, 13 |
| `Effects` | effect tiers, day schedules and the Shades split (`0.75^log₂(n)`) | 04, 15 |
| `Xp` | XP sources, one-time keys, automated XP rules | 05 |
| `State` | the save envelope, ordered migration steps, alias sweeps, snapshot and delta merge, use locks, the version handshake | 17 |
| `Random` | the deterministic seed: a stable hash (never .NET's per-process `string.GetHashCode`) over day, location, tile and recipe, and over game ID and re-roll count for the secret pick | 12 §8, §11 |

**The game adapter** (`ValleyOpus`, SMAPI):

| Module | Does | Owning doc |
|---|---|---|
| `Content` | provides our registry assets, the data compiler (§4c), asset invalidation | 12 |
| `Catalog` | snapshots every item's ID, price, category and base context tags for the engine; rebuilt after data reloads | 03, 12 |
| `Machines` | the staging layer and drop-in prefix, the `OutputMethod`, the per-location machine index, power ticking, tasks | 13 |
| `Neighbours` | builds the neighbour-state and condition snapshot from objects **and map tile properties** (`ValleyOpus_Heat`, `ValleyOpus_Dark`, `ValleyOpus_Shrine`) | 13, 18 |
| `Queries` | registers our GSQs (`VALLEYOPUS_DISCOVERED`, `VALLEYOPUS_UNLOCKED`, moon phase, planetary day and hour, darkness, ley node, `CharlesDR.ValleyOpus_IN_LAB`, `CharlesDR.ValleyOpus_LAB_FAMILIAR`, one per base-game gate) | 12, 14, 18 |
| `Blocks` | the block finder over a location's tiles and Automate's connector settings; process records | 13 §6.8, §7 |
| `FarmState` | host-authoritative services for codex, unlocks, Familiars and per-player records; the local mirror every screen reads | 07, 14, 17, 18 |
| `Net` | the message router: request → delta → snapshot, locks, `ConfigSync`, `VersionHello` | 17 §3 |
| `Saves` | reads and writes the envelope, runs migrations, the one-time `modData` sweep, read-only mode | 17 §5 |
| `Satchel` | per-player global inventory, auto-collect of reagents, the trash and ship guard, the picker | 03b, 16 §4, 17 §4 |
| `Effects` | the effect-handler registry, buff handlers, fertilizer patches, trinket effect class, ring hooks, use actions | 15 |
| `Rituals` | altar trigger, Circle Sigil detection, the batch animation, clock freeze in single player | 04, 07, 13 |
| `World` | the workshop location and Town warp, Labs, Familiar sprites and interactions, ley nodes, hidden areas, the Gloam Lantern | 08, 14, 18 |
| `Vfx` | particle effects and their per-Element variants, the per-screen cap, the multiplayer broadcast, Reduced motion | 16 §8a |
| `Skill` | the SpaceCore skill, professions, level unlocks | 05 |
| `UI` | every custom menu, tooltip, overlay and HUD notice of doc 16, with `PerScreen<T>` state | 16 |
| `Integrations` | GMCM, Better Crafting, each optional and isolated; Automate, required, read only for its connector settings (§9) | §9 |
| `Diagnostics` | logging, verbose mode, console commands, the slice report | 11 §4, §6 |

Dependencies run one way: `UI` → adapter services → `Engine`. No engine type references the adapter, and no UI code writes state except through a service.

#### 4 · The data pipeline
**a. Our registries are game assets.** Each registry (`CharlesDR.ValleyOpus/Primes`, `/Substances`, `/Recipes`, `/Apparatus`, … as the owning docs list) is a `Dictionary<string, Row>` asset that the C# mod provides empty at `AssetLoadPriority.Exclusive`. Every pack, our own base pack included, fills it with Content Patcher `EditData`. So the base content goes through the same door as every other modder's, and the content-pack promise is tested by our own content every day.

**b. Load, validate, index.** On the first read after launch, after a save loads and whenever a registry asset is invalidated: the adapter reads all registries and the item catalog → `Registry` upgrades and links rows → `Validation` disables any row that breaks a rule (Warn line with the pack and the reason; the later pack's row loses a collision, doc 13 §1a) → `Resolver` rebuilds its indexes → derived prices and profiles are recomputed. A broken row is **disabled, never a crash** (doc 12).

**c. The data compiler.** Vanilla rows our items need are **authored** in the CP pack (names, descriptions, textures, categories, context tags), so vanilla tools and other mods read normal data. The compiler only adds what is computed from our registries, editing at `AssetEditPriority.Early` so other packs can still override:

| Vanilla asset | What the compiler writes | Source |
|---|---|---|
| `Data/Objects` | derived `Price`; `Buffs` and edibility from `Effects` and `Uses`; `valleyopus_reagent` / `valleyopus_product` tags | docs 12, 15 |
| `Data/Machines` | one `ItemPlacedInMachine` rule per `Apparatus` row with our `OutputMethod`; `DayUpdate` for the Ley Tap; `AdditionalConsumedItems` for fuel; appended Furnace and Keg rules with `VALLEYOPUS_DISCOVERED` | doc 13 |
| `Data/CraftingRecipes` | one entry per `Craft` recipe | doc 12 §9 |
| `Data/CookingRecipes` | one entry per `Cook` recipe | doc 12 §9 |
| `Data/Buffs` | one row per effect; custom ones name their handler in `CustomFields` | doc 15 |

When a registry is invalidated, the compiler invalidates exactly the vanilla assets it writes. The validator warns when an Item-class substance has no authored `Data/Objects` row.

**d. Pack rules that keep data testable.** Base-pack registry rows use only the `{{ModId}}` and `{{i18n:…}}` tokens; anything conditional (`HasMod`, config) goes in an integration pack. The test project reads our packs' `content.json` with a small reader that resolves just those two tokens, so CI validates the same rows the game loads. In our own base CP pack, `{{ModId}}` resolves to the content pack's ID (`CharlesDR.ValleyOpus.CP`), not the C# mod's, so base-pack rows write the `CharlesDR.ValleyOpus_` prefix literally; third-party packs use their own `{{ModId}}_` prefix (doc 12).

**e. Strings.** Content strings (item names, registry text fields such as `NameKey`, dialogue) are translated by Content Patcher's `{{i18n:…}}` token in each pack's own `i18n/` folder, so every pack translates its own rows; the registry field then holds the resolved text. UI strings (menus, the fixed reason lines of doc 16 §2) live in the C# mod's `i18n/`. No player-facing string is hard-coded.

#### 5 · Subsystems
**a. The resolver and the staging layer** (doc 13 §6). All three loaders (hand drop-in, the Satchel picker, Automate) call one method, `TryStage(machine, item, who, source)`. Hand loads and Automate reach it through the drop-in prefix (Harmony patch 1); Automate and vanilla hoppers load through vanilla's auto-load method, which patch 7 marks so `source` is *automated* (D25):
```
TryStage ─► engine: does item extend the tray toward a recipe runnable here, now?
            (index lookup by item ID and tags → neighbour state → discovered? → among its tasks, if automated? → Required conditions)
   no  ─► refuse with one reason line (doc 16 §2)
   yes ─► move the item into the tray (the machine's tray global inventory)
          tray exact match? ─► call the vanilla output path with the last item as trigger
                               └► our OutputMethod asks the engine for the match, returns the output,
                                  sets minutes from the recipe and perks, writes recipe ID, snapshot
                                  and owner to modData
```
Vanilla then runs the timer, ready bubble, sprite frames and collection. The resolver re-validates the tray at match time, which settles the hand-load and Automate race (doc 17 §2d): an item that no longer fits goes back to its loader or drops at the machine, never deleted.

**b. Neighbours and conditions.** At load time (and at trigger time for rituals) the adapter builds one **context snapshot**: the apparatus's neighbour state from the power and heat sources that feed it in its block (doc 13 §5) and heat tiles, condition facts (darkness tiles, flowers within range 2, ley node, Lab tier and Familiar, weekday, weather, season, moon, time), and the loading player. The engine evaluates every condition from that snapshot only, so the same snapshot gives the same answer on every screen and in tests. Where darkness holds outside a Lab is undecided ([Q2](../plan.md#q2)); its definition will be a condition record plus at most one new snapshot fact, not a new subsystem.

**c. Machine runtime.** Each location keeps an index of its ValleyOpus objects, built at save load and kept current through SMAPI's object-list events. Power sources tick on the host on time change, in game time (Vapor durations, Fulgur charges, the Sylph's day-start roll). A gated machine on a wrong day **waits idle**: its `TryStage` refuses everything with the waiting reason (doc 12 §4).

**d. Blocks, processes and Automate.** ValleyOpus moves no items on its own; Automate is required and is the only automated loader (D25, doc 13 §7). The `Blocks` module finds each Bench's block (doc 13 §6.8) and keeps processes: drawing one writes the process record to the location's `modData` and each step's `Tasks` entry to its machine; deleting a step removes both. `TryStage` reads a machine's `Tasks` for every automated load, so the task filter lives in the same one place as discovery and hand-made-only refusal. Blocks are cached per location and marked dirty by object-list and terrain-feature events. 2.0 arcane logistics will be a mechanic inside the same staging rules, not a second router.

**e. Farm state.** Codex, unlocks, bundle progress, Familiars and per-player records live in one host-owned envelope (doc 17 §5). Each is a service with a local mirror: the host writes and broadcasts; farmhands send requests and read their mirror, so no menu waits on the network. Unlock state is mirrored into mail flags and crafting recipes for every player on connect and at day start (doc 14). Bundle deposits wait for the host's confirmation (doc 17 §3b).

**f. Perks, effects and XP.** The perk service is called by the resolver for speed, quality, fuel, batch and catalyst chances, and by ritual triggers. It reads the loader's perks for hand loads and the owner's for Automate loads, from saved farmer data even when the owner is offline (doc 17 §2e). Effects are a registry of handlers keyed by ID with a small public C# API, so new effects are a data row plus a handler (P2). XP goes through SpaceCore; one-time keys sit in each farmer's `modData` (§6).

**g. Rituals and arrangements.** Altars are resolver apparatus with `Trigger: Hand`. The trigger checks Required conditions on a fresh snapshot, says why it can't run if it can't, and otherwise plays the batch animation. The Circle Sigil check reads the rug under the altar and the catalyst tiles of its `Arrangements` row; a matched arrangement changes the centre's apparatus kind for that run only.

**h. World.** The workshop is a CP location whose rooms change through map patches keyed on our unlock flags, entered by a warp on a minimal Town tile patch at Town tile 53,9, behind the Community Center (spike S13 passed, vanilla and SVE; Charles's rule: behind the CC or a side stairwell, never its front door; doc 17 §7a). Labs are `Data/Buildings` entries with nested interiors; their tier is read from `CustomFields` and their Familiar from the building's `modData` mirror. Ley nodes are `LeyNodes` rows read by the Ley Tap's `DayUpdate` rule. The Gloam Lantern listens for monster kills near its carrier and fills its own `modData`.

**i. UI.** Menus subclass the vanilla menu base with clickable components and neighbour IDs, so the game's own snapping drives the controller (doc 16 §16). All runtime UI state is `PerScreen<T>`, never static. The block overlay, the Bench's Processes tab and block tooltips read the **per-location blocks** (§5d), rebuilt only on placement, removal and location change, never per frame.

#### 6 · State, sync and saves
Doc 17 owns the rules; this is how they are built.
- **The state register is the checklist.** Every row of doc 17 §1 maps to exactly one owner module above; a system that adds state adds its row there first.
- **The envelope** `CharlesDR.ValleyOpus/Farm` is read on the host at save load and written on `Saving`, with the previous version kept as `Backup_v<N>`. Migrations are engine functions over plain JSON, unit-tested on fixtures from the previous build. A save from a newer build switches the mod to **read-only mode** (doc 17 §5d): every `FarmState` write is refused at one gate.
- **Global inventories** hold item state with full fidelity (flavour, quality, `modData`): a per-machine tray `CharlesDR.ValleyOpus_Tray_<guid>` (guid in the machine's `modData` `CharlesDR.ValleyOpus/Tray`), and a per-player Satchel `CharlesDR.ValleyOpus_Satchel_<multiplayerId>`. Process records live in each location's `modData` `CharlesDR.ValleyOpus/Processes`. One-time XP keys live in each farmer's own `modData` `CharlesDR.ValleyOpus/XpKeys`, so they travel with the farmhand (doc 17 §1).
- **Labs are stripped on every save:** on `Saving` the host serializes every ValleyOpus building into the envelope's `StrippedBuildings` (with `StrippedAtDay`) and removes it from the farm, then restores it on `Saved` and on load, so the saved farm never holds a building the game can't load (doc 17 §6).
- **Object `modData`** uses the `CharlesDR.ValleyOpus/` prefix and a per-object schema entry; one accessor class reads and writes it, migrating lazily, plus the one-time sweep at the first day start after an upgrade.
- **Messages** are small records in the engine (so the merge logic is tested), sent by `Net` through SMAPI's multiplayer API and filtered to our mod ID. Bursts of `tried:` keys are batched per tick (doc 17 risks).
- **Who runs what in multiplayer:** the host runs farm state, power ticks, Automate, the block finder and migrations; every client runs its own player's hand actions, menus, buffs, Satchel and mail-flag mirroring.

#### 7 · Runtime model: when code runs
| SMAPI event | Host | Every client |
|---|---|---|
| `GameLaunched` | register GSQs, Harmony patches, SpaceCore skill, optional APIs (each switches off with one log line if missing or too old) | same |
| `SaveLoaded` | read envelope, migrate or enter read-only mode, load registries, build indexes and machine index | load registries, build indexes; farmhands ask for snapshots |
| `PeerConnected` | `VersionHello` check, send snapshots and `ConfigSync` | n/a |
| `DayStarted` | one-time `modData` sweep after an upgrade, rebuild resolver indexes, day-start rolls, re-grant unlock recipes | mirror mail flags and crafting recipes |
| `TimeChanged` | power ticks, waits idle re-checked | none |
| object-list and location-change events | update machine index, mark blocks dirty | same |
| `AssetsInvalidated` (our registries) | rebuild the pipeline (§4b), invalidate compiled assets | same |
| `Saving` | write envelope and backup | none |
| `RenderedWorld`, `RenderedHud` | overlay, tooltips, notices for each screen | same |

#### 8 · Performance budgets
Placeholders until the slice measures them (doc 11 §4's report logs resolver time per day).
- **Resolver:** an indexed lookup per staging call; condition checks once per successful match, not per poll; "nothing loadable" remembered per machine until a connected chest changes (doc 13 §6.4). Target: 50 apparatus under Automate in one location with no visible frame-time cost (doc 11).
- **Block finder:** runs only when a location's blocks are dirty, bounded by the location's object count; target no visible hitch when placing a machine in a full T3 Lab.
- **Overlay and tooltips:** drawn from the cached blocks; target no visible cost with about 75 machines in a full T3 Lab (doc 13 §9, doc 16).
- **Decomposition profiles:** cached per item ID, cleared on data reload.
- **Network:** deltas only after the snapshot; per-tick batching.

#### 9 · Integrations
| Mod | How | If absent or too old |
|---|---|---|
| **SpaceCore** (required) | `Skills.RegisterSkill`; per-farmer skill data and its sync | SMAPI won't load us; the manifest names the minimum version |
| **Content Patcher** (required) | our packs and every content pack | same |
| **Automate** | no code beyond patch 10 (D25, D44): its generic `Data/Machines` handler runs our apparatus. It loads through vanilla's auto-load, one item per pass, so `TryStage` enforces discovery, tasks, waiting idle and hand-made-only refusal; staged-but-untriggered altars read as *empty* to Automate and refuse its loads (doc 13 §6.3). Required: ValleyOpus lists it as a dependency, and the block finder reads its connector settings (doc 13 §6.8) | none: SMAPI won't load ValleyOpus without it |
| **GMCM** | API: per-player options, host economy knobs, the "prepare for removal" button (doc 16 §15) | config file only |
| **Better Crafting** | its public API: the Satchel as an extra ingredient source; hand-made-only recipes listed normally | vanilla crafting menu |
| **Lookup Anything** | nothing: it reads our machines as `Data/Machines` machines (doc 13 §6.6) | n/a |
| **Tie-in mods** | CP integration packs only, `HasMod`-gated | the pack does nothing |

Every optional integration is looked up once at launch, version-checked, and isolated so its absence costs one log line (doc 17 §7d).

#### 10 · Framework choices
| Choice | We use | Instead of | Why |
|---|---|---|---|
| **Bundle menu** (doc 14, doc 16 §10) | **our own bundle board** (D20) | Unlockable Bundles | the board needs Element silhouettes with hints, the divination panel and host-confirmed deposits, and bundle progress belongs in our envelope with the rest of farm state. UB would save the slot UI but bring its own state, sync and layout, plus a dependency. |
| **Familiar sprites** (doc 18) | **our own light renderer** (D21): a non-colliding sprite that wanders between favoured machines in its Lab or the workshop | Custom Companions | four sprites in known rooms is little code; greeting, gifts and bonding are our own handlers in either case, so the framework would add a dependency for the drawing alone. |
| Ring effects (doc 15) | our own equip and unequip hooks (§13) | a ring framework | only a couple of rings in 1.0 |
| Extra Machine Configs | not used | — | the resolver covers every case doc 13 lists |

#### 11 · IDs, sort keys and naming
- Every item, recipe, unlock, Prime and row ID is a **stable name** (`CharlesDR.ValleyOpus_<LatinPascal>`, e.g. `CharlesDR.ValleyOpus_FlammaViva`) that never changes and carries no order; IDs are permanent from build `alpha.2`. Renames go through `IdAliases` only as a last resort (doc 17 §5e).
- **Ordering numbers live separately and are spaced at every level**: for example groups by 1000, tiers by 100, items by 10, so a new item fits anywhere without reassigning anything.
- **Inventory sort order** (doc 03b rule 5, doc 11): Primes first, then substances by tier, then endgame Elements, alphabetical within groups. Vanilla Organize and the sort mods sort by the item's internal `Name` (checked by spike S11), so each item's internal Name is `CharlesDR.ValleyOpus_<sortkey>_<Latin>` with spaced numeric sort keys:

| Group | Sort-key block |
|---|---|
| Primes | 1000s |
| Tier 1 substances | 2100s |
| Tier 2 substances | 2200s |
| Caput Mortuum | 2500 |
| Endgame Elements | 9000s |

- Display names come from i18n, so the internal Name is never shown. Consumable and fertilizer products sit in other vanilla categories (Artisan −26, Fertilizer −19), so they sort with those categories, not with reagents.
- `modData` keys, mail flags, global-inventory keys and message types all use the `CharlesDR.ValleyOpus` prefix (doc 17).

#### 12 · Testing, logging and tooling
Doc 11 §6 and doc 17 §8 own the test plan; this is where the pieces live.
- **`ValleyOpus.Tests`:** decomposition math, recipe matching and the uniqueness validator, neighbour states, quality modes and clamps, the perk combine table (including the all-six-professions fixture), discovery keys and `tried:` signatures (with the zone), Bench outcomes, process validation and the task filter, the secret pick, migrations and the envelope round trip, snapshot and delta merge, use locks, the version handshake, and a **data test** that loads every shipped pack's rows and fails on any validator finding. Runs on every push in GitHub Actions.
- **`ValleyOpus.Tools`:** the validator report, the balance sweep (GPTD/VAR and source diversity, doc 06), the item census (doc 03b), and a reader for the slice report CSV. Written in C# over the engine, so the sweep's numbers come from the same code as the game's.
- **The test content pack** exercises rules no shipped row uses (darkness, a three-input recipe on a two-tile Bench, a collision the validator must reject, a pack-added Prime; doc 11 §4).
- **Logging:** one `[ValleyOpus]` prefix; Info, Warn and Error as doc 11 §6 sets; verbose mode traces every resolver decision, block rebuild and Automate load.
- **Console commands:** `valleyopus_report`, `valleyopus_inspect`, `valleyopus_verbose`, `valleyopus_validate`, `valleyopus_prepare_removal`, and developer commands off by default (doc 11 §4).
- **Code review checklist** every build: controller neighbour IDs and default components in every menu, no static per-player state, host-only writes to farm state, every Harmony patch in the §13 list.

#### 13 · Extensibility for other modders
- **Content packs** add Primes, substances, apparatus, recipes and every other registry row through Content Patcher in 1.0. Registries are documented public assets with a `FormatVersion`; the Tier 1 grid and codex layout are derived, so a new Prime needs no code (doc 12).
- **C# mods** get a small public API: register an effect handler, query discovery and unlock state, and ask the resolver what an item makes on an apparatus. Content-pack professions are 2.0 (doc 05).
- **Discovery keys** are namespaced, so removing a pack hides its entries and reinstalling restores them (doc 12 §10).
- We ship a short content-pack guide and an example pack, which is the test fixture pack minus its deliberate errors.

#### 14 · Risk register and spikes
Every platform question below is a spike, run in the first build that needs it and before the code that depends on it. Each has a fallback, so no answer forces a redesign. S5–S9 are the checks docs 16 and 17 need. The latest result of each is in [Status](../status.md#checks).

| # | Risk or question | Raised by | Fallback if the spike fails |
|---|---|---|---|
| S1 | Our staging layer calling the vanilla output path with `probe`, and `OutputMethod` returning the resolver's match | 11, 13 | set the held object and minutes ourselves; vanilla still draws and collects |
| S2 | Automate's generic handler runs our machines (D25; its default factory claims every `Data/Machines` object first, and no option skips one). In game: its loads reach `TryStage`, and multi-input trays fill across passes | 11, 13 | trays that never fill: when a task's first input arrives, the staging layer pulls the rest of that recipe's inputs from the block's chests itself |
| S3 | A building with missing data dropped cleanly on load (S3); Error Items of our BigCraftables turning back into machines on reinstall | 09, 17 | none needed: Labs are stripped into save data on every save and restored after (§6, doc 17 §6), so a missing Lab never reaches the loader |
| S4 | A Lab upgrade with a different indoor map keeping every placed object | 18 | nested floorplans keep coordinates; else move objects across in code at upgrade |
| S5 | The vanilla hold-up pausing the clock in single player | 07, 16 | a single-player-only postfix on the time-pass check |
| S6 | Controller snapping in the codex's triangular grid | 16 | explicit neighbour IDs per cell instead of auto-snapping |
| S7 | The smallest split-screen viewport at default zoom | 16 | a compact layout for small viewports |
| S8 | The bundle board fitting our needs (§10) | 14, 16 | n/a once §10 is answered |
| S9 | Overlay and tooltip frame time in a full T3 Lab | 13, 16, 18 | draw task icons only for the hovered block |
| S10 | Rugs (Furniture) under a BigCraftable, in either placement order | 13 | the Sigil becomes a floor-placed object the altar sits beside |
| S11 | What vanilla Organize and the common sort mods key on | 03b, 11 | they key on internal `Name`, so sort keys go there (§11) |
| S12 | Global inventories per player syncing to farmhands, and staying out of chest mods' lists | 17 | guard the key from those mods through their APIs or config |
| S13 | The Town warp with and without SVE | 11, 17 | the warp is Town tile 53,9 behind the CC, vanilla and SVE (§5h) |
| S14 | SpaceCore registration, level-up, banking XP past level 4; SpaceCore XP and 1.6 Mastery; Walk of Life seeing SpaceCore professions | 05, 11 | our own cap on displayed levels; the documented default (no Mastery XP) |
| S15 | A custom buff handler on the vanilla `Data/Buffs` path; the fertilizer queries for our IDs; other fertilizer mods patching the same methods | 15 | per-tick buff checks; patch priority and a compatibility note |
| S16 | Category numbers and the professions they trigger (Artisan, Blacksmith for bars); dye context-tag names | 15 | Artisan and Gemologist apply by category; Blacksmith keys on specific bar IDs, so patch 9 applies it to ours (doc 15) |
| S17 | Robin's menu ordering with SVE's extra buildings | 18 | accept the order; mention it in the guide |
| S18 | Hover cost of power links and the Lab mark in large Labs | 13, 18 | computed on hovered-tile change only (already the plan) |
| S20 | The vanilla special-orders board menu showing only our `OrderType` when opened from our tile action | 09 §1a, 15 | a small board menu of our own over the same vanilla special-order data |
| S21 | A Bench (a `Data/Machines` object with no output rules) counts in Automate's group, so it never splits one; our block finder matches Automate's groups, connector paths included | 13 §6.8 | the Bench as an Automate connector by name in its settings, or the guide tells players to place a Bench at a block's edge |
| S22 | Vanilla cooking and crafting can use Elements held in the Reagent Satchel (a postfix on the ingredient lookup), Better Crafting included | 15 §2a, 12 §9 | the player takes the Elements out of the Satchel first, and the kitchen and crafting menu name what is missing |
| S23 | Patch 10 can narrow an Automate machine's inputs to chosen chests and send its output to a chosen chest, in the Automate version we pin | 13 §7 | Automate's own per-chest "don't store items here" setting on input chests no process ends at, which protects them from outputs; processes that need their own inputs go in a block of their own |
| S19 | Vanilla `ReadyTimeModifiers` (other mods' machine-speed edits) applying on top of our `OutputMethod` minutes | 09 §1a | apply the rule's modifiers ourselves after setting minutes |

**Harmony patches** (the compatibility surface). Each is registered in one place with an ID and a guard that logs and disables the patch on error, and each is checked against the configuration-6 and 8 mods (doc 17 §8a):
1. a prefix on object drop-in, for our machines only (the staging layer);
2. postfixes on the three fertilizer queries, for our item IDs only (doc 15);
3. a postfix on the item tooltip path for profile and hint lines (doc 16);
4. ring equip and unequip hooks for our rings (doc 15);
5. the Satchel guard: our Satchel can't be trashed or shipped while its bag holds anything, and reagents go to the bag even when the main inventory is full (doc 17 §4);
6. S5's fallback, only if the spike needs it;
7. a prefix and postfix on vanilla's machine auto-load (`Object.AttemptAutoLoad`), for our machines only: marks the load as automated (Automate and hoppers; D25);
8. unused (patch numbers are never reused);
9. a postfix on the sell-price path that applies the Blacksmith ×1.5 to items tagged `valleyopus_metal_bar` (doc 15). Build 1 ships no metal bars.
10. a prefix on Automate's machine input and output steps, for our machines only: a machine whose task is a process's first step sees only that process's input chests, a process's last machine stores in its end chest, and other outputs skip every input chest (doc 13 §7; spike S23).
11. a prefix and finalizer on monster damage (`GameLocation.damageMonster`, its longest overload): before the hit, a coating's per-monster bonus and any Defense our effects lowered are applied by changing that monster's Defense for the one call; after it, the Defense is restored and a coating's on-hit and on-kill effects run on the monsters whose health dropped. Bombs, slingshots and our own follow-up hits never trigger coatings. The weapon's enchantments are untouched (doc 15 §2a, doc 15a);
12. unused: coatings go on through our own click handler in the inventory and chest menus, so vanilla's attach path needs no patch;
13. a prefix and postfix on `Farmer.doneEating`, for our vials and cooked food: a vial applies its own potion or elixir buff and instant effects, and Savour adds to cooked food (doc 15a);
14. a prefix and postfix on `Farmer.takeDamage`, for the local player with a vial active: Ward and a blinded monster's attack skip the hit, Magma Skin returns damage, Bulwark clears knockback;
15. a prefix on `Farmer.gainExperience`, only while Quick Study or Philosopher's Insight is active (the H effect of doc 15a);
16. a postfix on `Pickaxe.DoFunction`, only while Forgeheart is active;
17. a postfix on object drop-in (`Object.performObjectDropInAction`), only while Stoker is active, for Furnaces, Charcoal Kilns and Athanors;
18. a prefix on `GameLocation.explode`: notes the local player's blasts (Sapper's ore, Eruption's own bursts) and, while Sapper is active, stops the player's bombs hurting the player;
19. a postfix on the melee weapon's description, which adds the coating and its time left.

Each effect marked H in doc 15a adds its own patch here when it is built; Short Fuse, Ladder Sense, Smokescreen and Choking needed none (they change the bomb, stone or monster directly each tick).

A new patch is added to this list before it is written.

#### 15 · Dependencies and compatibility targets
**Supported versions.** The manifests state the minimums. When a dependency changes, the checks that cover it go back to "not run" and the Plan gets a re-check item.

| Dependency | Kind | Supported | How it was checked | What breaks if it changes |
|---|---|---|---|---|
| Stardew Valley | game | 1.6.15 on Windows, macOS and Linux; Android is not a 1.0 target | the B1 spike runs (§14) on Charles's PC (clean, with SVE, with Automate); macOS and Linux not verified | data assets (`Data/Machines`, `Data/Buildings`, context tags) and every Harmony patch target (§14). Recipe and tag reading is isolated so the 1.7 migration stays cheap (doc 12; 1.7 notes under Tech hooks) |
| SMAPI | required | 4.x (`MinimumApiVersion` 4.0.0) | the B1 spike runs | the C# mod's events, save data, multiplayer messages and `PerScreen<T>` |
| Content Patcher | required | 2.4.0 or later | the B1 spike runs | the content packs' format and tokens (`{{ModId}}`, `{{i18n:…}}`; §4) |
| SpaceCore | required | 1.25.0 or later | the B1 spike runs | the skill, professions and level-up menu (doc 05) |
| Automate | **required** (a manifest dependency) | no minimum stated (2.6.1 current, 2026-03) | the B1 spike run with Automate installed | our machines run through its generic `Data/Machines` handler (§9); a change there can stop Automate feeding them |
| GMCM, Lookup Anything, Better Crafting | optional | no minimum stated | not verified | their integrations (§9) |
| SVE, Ridgeside Village, East Scarp, Alecto the Witch | optional tie-ins | no minimum stated | SVE in the B1 spike run with SVE installed; the other three not verified | their integration packs (below) and the touchpoint register (doc 17 §7a) |
| Producer Framework Mod, Json Assets | avoided | — | — | nothing: 1.6 makes them unnecessary, and their items decompose through tags like any other (doc 17 §7c) |

The mod's unique ID is `CharlesDR.ValleyOpus`, and every ID it adds carries the `CharlesDR.ValleyOpus_` prefix (§11).

**Compatibility targets.** Chosen from Charles's export of the 80 most-downloaded Stardew mods. The test configurations they join are doc 17 §8's.

**Content tie-ins (1.0), one CP integration pack each:** **Stardew Valley Expanded** (new items to map as sources, late-game locations for specialty reagents, Town edits near the workshop entrance), **Ridgeside Village** (NPCs, items, a location for a ley node or tie-in event), **East Scarp** (an area, NPCs, tie-in lines and sources), **Alecto the Witch** (Charles's pick for the Witch's storyline; the Witch's content switches to Alecto when installed, and stays the unnamed vanilla Witch otherwise).

**Integrations (1.0):** Automate (required), GMCM, Lookup Anything and Better Crafting (§9).

**Compatibility to test (1.0), no integration code planned:**
| Mod | Risk |
|---|---|
| **Romanceable Rasmodia** | replaces the Wizard; our Wizard lines have no hard-coded pronouns or appearance |
| **Canon-Friendly Dialogue Expansion**, **Miss Coriel's Unique Courtship Responses** | our villager lines use our own keys or conditions, so neither side overwrites the other |
| **Chests Anywhere**, **Convenient Inventory** | the Satchel's global inventory and staged altars behave with both (S12) |
| **UI Info Suite 2**, **Experience Bars** | our skill and machines display sensibly; tooltip postfixes coexist |
| **Wear More Rings** | our rings stack with extra slots (combat cap, doc 03a) |
| **Skull Cavern Elevator** | changes how fast players reach late-area reagents |
| **Item Extensions**, **Producer Framework Mod**, **Json Assets** | their items decompose through tags and category defaults; we never depend on them |

**Villagers:** every vanilla and SVE villager gets alchemy dialogue, gift tastes and, where it fits, events, all as appended CP data conditioned on our flags and fully translated (doc 20). New NPCs (11, doc 08a) get SVE-aware schedules. **World changes** from capstones go only on places we own or tiles no common mod edits (doc 17 §7a).

### Data shape
This doc adds **no registry and no saved state**; every asset and state row belongs to the doc named in §3 and doc 17 §1. It adds three build-level records:

| Record | Kind | Fields |
|---|---|---|
| Harmony patch list | code registry | patch ID, target, owning module, guard (§14) |
| Optional integration table | code registry | mod ID, minimum version, isolated entry point (§9) |
| Spike results | design table in `TESTING.md` per build | spike ID, build, result, fallback taken |

Clarification for every owning doc: registry fields named `…Key` (such as `NameKey`) carry text resolved by Content Patcher's `{{i18n:…}}` token in the pack that adds the row (§4e).

### Content inventory
None. Rows belong to the owning docs; the slice's are listed in doc 11.

### Tech hooks
This whole doc. In short: `Data/Machines` with `OutputMethod`, custom GSQs, `Data/Buildings` with `CustomFields`, global inventories, `modData`, SMAPI save data, multiplayer messages and `PerScreen<T>`, SpaceCore skills, the GMCM API, and the Harmony patches listed in §14.
**1.7:** `Data/ContextTags` and data-model crafting recipes touch only `Catalog` (tag reading) and the data compiler's crafting step; our registries, the engine and the save envelope don't change. Any 1.7 change to saved state ships as a normal migration step (doc 17).

### Balance hooks
Every number lives in data the sweep can rewrite (doc 06), and the sweep runs on the engine itself (§12), so its numbers always match the game's. The GMCM economy knobs edit `Decomposition/Settings` and the other economy rows, with the host's values ruling in multiplayer (doc 17 §3c).
