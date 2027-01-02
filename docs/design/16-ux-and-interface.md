# 16 · UX & Interface

Depends on: 01, 02, 03b, 04, 05, 07, 11, 12, 13, 14, 15, 18 · Feeds: 09 (the architecture plan), 11 (the slice's menus), 17, 20, 21

## Product

### Purpose
Every screen, prompt, tooltip and in-world indicator the player meets, and the input model that ties them together. The goal is a mod that is **learnable by looking**: the first evening is playable without a wiki, blocks and processes are understood from the Bench and the machines themselves, and a heavily invested mid-game day stays near a quarter of the player's time with no busywork. It serves the approachability pillar (gentle failure, readable hints, clock freeze), discovery over shopping (the codex as the recipe browser and the record of every find), internal consistency (one look and one set of verbs for every apparatus) and U1 (controller and split-screen). Multiplayer sync, save storage and the compatibility test matrix are doc 17's; this doc only says what each player sees.

### Player-facing spec

#### The principles every screen follows
1. **Looks vanilla.** Menus use the game's own frames, fonts, scroll and button sprites, so the mod reads as part of Stardew. New art is limited to icons, machine sprites and a few overlays (doc 21).
2. **One verb, one meaning.** The same button does the same kind of thing on every apparatus (the interaction model below). A new apparatus never introduces a new control.
3. **Nothing needs a mouse.** Every action has a controller path; nothing depends on hover alone, since every hover tooltip also appears for the controller's selected tile or slot.
4. **Silhouette means "not yet known", red means "broken".** Undiscovered things are never shown in red, and a red mark always names what is wrong.
5. **Shape and colour together.** Every state that uses colour (a process step working, idle, broken; Element identity) also has a shape or icon, for colour-blind players.
6. **Say why.** When something refuses (a machine rejects an item, an altar won't trigger, the Bench can't make a pair), one line says why and, where the rules allow, what would help.
7. **No busywork.** No task needs the same menu twice, a walk between buildings to move intermediates, or a trip to check whether something is ready (§17).

#### The interaction model
| Input (keyboard and mouse / controller) | On an apparatus | Elsewhere |
|---|---|---|
| **Action** (right-click / A), holding an item | hand-load it (doc 13 §6.1); if the item can't extend the tray toward any discovered recipe here, the machine shakes and says "This doesn't belong here" | vanilla behaviour |
| **Action**, holding the **Satchel** | open the **picker** (§4) | open the Satchel grid |
| **Action**, empty-handed or holding a tool | collect a ready output; on a loading machine, open the **tray view** (§5); on a staged altar, the **trigger prompt** (§12); on an Alchemy Bench, the **Bench** (§3) | vanilla behaviour |
| **Use tool** (left-click / X), holding the Satchel | open the Satchel grid | open the Satchel grid |
| **Use tool**, holding the **Assayer's Lens** | assay the apparatus (its codex entry and known neighbour effects) | assay the item, place or fixture (§11) |
| **Hover** (mouse) / **selected tile** (controller) | the machine tooltip (§5) | item tooltips show the item's Elements (§11) |
| **Codex key** (GMCM keybind) / the codex button in the Satchel grid | open the codex (§7) | same |
| **Overlay key** (GMCM keybind) / the overlay toggle in the Satchel grid; holding the Satchel | full / light block overlay (§6) | — |

The Satchel is the controller player's home base: holding it gives the light overlay, its grid has a codex button and a full-overlay toggle, and its picker loads machines. A controller player never needs a keybind they don't have.

#### The first evening, as the player sees it
The slice's first ten minutes (doc 11) touch, in order: the cutscene (clock frozen, skippable after the first view); the quest log entry for *Take it apart*; the Satchel's tooltip and its first "+2 Ignis" HUD notice; the Athanor tooltip ("Decomposes: any item"); the Bench's canvas and its anticipation beat; the first toast; the codex opening once to the Tier 1 grid (skippable). Every one of these screens is a slice screen (§2) and must work on a controller in the first build.

### Rules & systems

#### 1 · Screen inventory
| Screen | Kind | Slice | Owner of its rules |
|---|---|---|---|
| Alchemy Bench: Transmute, Infuse and Processes tabs | custom menu | ✓ (all three tabs) | doc 07, doc 12 §3, doc 13 §7 |
| Satchel tooltip, grid and picker | tooltip + custom menus | ✓ | doc 03b |
| Machine tooltip, tray view, in-world indicators | tooltip, small panel, sprites | ✓ | doc 13 |
| Block overlay | world overlay | ✓ (light: block outlines) | doc 13 §7 |
| Codex | custom menu | ✓ (Primes, Tier 1, Tier 2, Apparatus, Unlocks, Notes) | doc 07 |
| Toasts, hold-ups, flourishes, HUD notices | HUD and vanilla hold-up | ✓ (no Cauda Pavonis) | doc 07 |
| Bundle board | bundle menu | ✓ (the Furnace Room only) | doc 14 |
| Assayer's Lens results | small panel | ✓ | doc 07 |
| Skill page and level-up | SpaceCore | ✓ (levels 1–4) | doc 05 |
| GMCM page | GMCM | ✓ (slice options, §15) | this doc |
| Lab mark and overlay tints | tooltip line, overlay | ✓ (T1) | doc 18 |
| Finch's shop | vanilla shop menu | — | doc 07 |
| Altar trigger prompt and staged notice | dialogue box, HUD | — | doc 04 |
| Residue divination | bundle-board panel | — | doc 07 |
| Familiar door hover, greeting, gifts | tooltip, vanilla dialogue | — | doc 18 |

#### 2 · Shared building blocks
- **Element icons and colours.** Every Element has one icon and one colour (`Primes.Color` for Primes); every list, grid, profile bar and overlay tint uses them. The icon carries the Element's rune, so identity never rests on colour alone (placeholder art per the art-sources notes; commissioned art per doc 21).
- **Kind marks.** ⚙︎ engineered, ✦ arcane, both marks for blended machines; shown after every apparatus name in tooltips and the codex, matching doc 13's `FeedbackStyle`.
- **Silhouettes.** An unknown item, recipe or unlock is its icon filled flat in a dark tint, with "?" for its name. A silhouette may carry one hint line when a hint channel has revealed it (`hint:` set).
- **Quality is shown the vanilla way**: in game, quality is always "base quality" and the vanilla silver, gold and iridium star icons, on items, in tooltips, the codex, recipe rows and bonus lines ("chance of a higher quality"). The design docs' stage names (Nigredo, Albedo, Citrinitas, Rubedo = quality 0, 1, 2, 4; doc 12 R1) are internal terms only and never label quality on screen.
- **Status icons** (small, top-right of a machine sprite, never more than one at a time, in this priority): ready bubble (vanilla) → staged glow (altars) → waiting icon (a gated recipe waiting idle for its day, weather or moon; doc 12) → no-fuel icon → nothing.
- **The one-line reason.** Refusals, waits and failures use one i18n line drawn from a small fixed set (missing apparatus, missing neighbour state, wrong day, wrong weather, wrong moon, no fuel, no task, hand-made only, not discovered yet), so the wording is consistent everywhere.

#### 3 · The Alchemy Bench
The Bench has three tabs: **Transmute**, where every Element recipe is discovered (doc 07) and higher Elements are made by hand; **Infuse**, where Elements become vials (§3a); and **Processes**, where processes are drawn (§6). It opens on Transmute. Transmute and Infuse are both canvases but do opposite jobs, so they look different: Transmute is dark slate with chalk circles, glowing zones, smoke and sparks, and Infuse is a bright worktop with ghost previews. The rest of this section is the Transmute tab.

**Layout.** The Transmute canvas fills the middle and a **shelf** of tiles runs along the bottom. The shelf holds Elements only, never other items: one tile per Element on hand, with its count: the player's inventory and Satchel, plus the chests in the Bench's block (a small chest mark shows counts that come from there). A discovered Element with none on hand shows greyed at zero, so the player knows what to fetch. On the canvas sits one icon for each kind of equipment in the Bench's block (doc 13 §7), each with a soft glowing **zone**; power sources appear the same way. An icon with more than one neighbour state names the one it shows ("Heated", "Fulgur: 3 charges").

**Combining.** Drag a tile from the shelf onto the canvas, then drop another tile onto it; once the Library is restored, a third tile can join a pair to make a group of three. Where the group sits decides the attempt: on the bare canvas, or inside one equipment's zone. A recipe that takes one Element (Cinis Phoenicis, Orichalcum) is tried by dropping a lone tile **on the equipment's icon**; a tile set down anywhere else in a zone just waits for a partner, and the bare canvas always takes a group. While a dragged tile hovers over another, the canvas shows what the drop would do from what the codex already knows: a known recipe shows its output and "Known"; a group already tried there shows "Tried before: residue" and asks once before trying again; anything else shows nothing. The canvas never reveals an unknown recipe before the drop.

**After the drop**, in doc 07's outcome order:
1. **A defined recipe for that zone, with its Required conditions met:** the anticipation beat (1–2 seconds of simmer and glow, with the equipment's own flair: the Athanor puffs embers, the Alembic bubbles, the Vessel sparks), then the result tile rises, the toast (or hold-up, for firsts that matter) plays and the codex records it. A Power or Process-state result plays a puff and a reveal card instead of an item. A hand-made-only recipe shows its recipe card, "Make it by hand", and the tiles stay where they were.
2. **The inputs of a defined recipe that can't be made there:** nothing is consumed; the zone hums and the reason line names the missing equipment or condition kind ("This wants heat, and the dark").
3. **Otherwise:** a comic puff, the tiles used up, residue to the Satchel, a small XP number and the group marked tried. Three tiles containing a defined pair add the crowded line: *"Something here is feeling crowded."*

**Cues** (doc 07 hint layer 2), the stronger one winning when two apply:
- **Equipment stirs.** An equipment icon wakes, glowing and pulsing, when a tile in its zone has a combination there whose other tiles the player has discovered. When that combination is still undiscovered, it pulses faster and gives off its flair. When the tile makes it alone, the icon's rim brightens as the tile nears it, in place of a "?" partner. With no such tile in its zone, it stays dim.
- **The empty partner outline.** A tile in a zone that has a combination there whose partner the player hasn't discovered yet gets a faint dashed tile with a "?" beside it, pulsing slowly. It follows the tile while dragged and disappears when the tile leaves the zone or the partner is found.
- **Near misses.** A failed group with one tile that belongs to an undiscovered recipe in that zone turns the smoke gold and says "Something stirs". Each further near miss on the same recipe makes the line a little clearer, without ever naming the answer.

**Convenience.** After a result, the same tiles can be tried again in one drag while the player still holds them. Results go to the Satchel by doc 03b's rule; if it and the inventory are full, the result waits on the canvas until there is room.

**Controller.** The cursor starts on the shelf; A picks up a tile, the stick moves it, and equipment icons, zones and tiles on the canvas are snap targets; A drops it (on an icon, a lone tile is tried), B puts it back. The shoulder buttons switch between the three tabs.

#### 3a · The Infuse tab
Infuse makes products straight from Elements. One Element and one empty container make a vial. The container decides whether it is a potion, an elixir or a coating (an **Empty Potion Vial**, an **Empty Elixir Flask** or an **Empty Coating Ampule**), and the Element decides the bonus (doc 15 §2a, the catalogue in doc 15a). The tab shows the result before anything is used, and nothing is used until the player presses **Infuse**, as at an anvil.

**Layout.** A bright oak-and-brass worktop fills the middle, so the tab never looks like Transmute's dark slate. Two shelf rows run along the bottom, Elements and containers, drawn from the same places as Transmute's shelf (the inventory, the Satchel and the block's chests). Each item has one tile with its total count, never split by where it is: Infuse uses what the player carries first, then the block's chests. There are no equipment zones: the Bench does this alone.

**Staging.** The player drags a stack of containers anywhere on the worktop, and can lay out several. Bringing an Element to a stack draws a thin pour line and raises a **ghost card** over it: the result's icon and name, its Uses line ("Drink: Speed +3, 15 s"), its quality, and the cost ("5 Motus, 5 Empty Potion Vials"). Setting the Element down stages the pair under a glass bell; dragging it off undoes it. Changing a stack's count updates the card. An Element with no effect in that container shows "No effect" and names the containers it does fill ("Hydragenum makes only an elixir: use an Empty Elixir Flask"), and won't stay; a power Element is never on the shelf; a pair short of Elements shows "Needs 2 more Motus" and waits.

**Infuse.** The button strikes every staged pair that has what it needs, each with a short pour, and a line above it totals what will be used. Results go to the inventory, each pair gives a little Alchemy XP (doc 05), and a first result plays its toast and enters the codex (doc 07). There is no failure and no residue on this tab.

**Controller.** As on Transmute: A picks up a stack or a tile, the stick moves it, stacks are snap targets, A stages and B puts back; X presses Infuse.

#### 4 · The Reagent Satchel
**Tooltip** (hovering the Satchel in the toolbar or inventory): a compact grid of the contents with counts, in the sort order of doc 03b rule 5, capped at three rows with "+12 more" when longer. The icon shows a fill state and a count badge (types held / capacity).

**Grid** (Action or Use tool while holding it): a chest-style menu with doc 03b's three category tabs (**Essences**, **Substances**, **Products**) along the top, the player inventory below, a **codex button** and a **full-overlay toggle** in the corner (§6). Items move by click or drag exactly as in a chest; shift-click (or the controller's Y) moves a whole stack. Capacity counts **item types** across all tabs (≈24 at the start). A full Satchel shows its badge in red and the "+3 Ignis" notice says "Satchel full: to your inventory" instead.
- **Level 2's extra tab** (doc 05) is read as **more capacity**, not a fourth category: it adds a second page of type slots to the grid (placeholder +12 types).
- **Tobin's capacity upgrades** (later builds) add slots the same way.

**Picker** (Action on an apparatus while holding the Satchel): a small panel anchored beside the machine.
- **Recipes row:** the discovered recipes this apparatus can run in its **current neighbour state**, as output icons. Selecting one loads its whole input multiset from the Satchel and inventory in one press. Recipes whose inputs the player doesn't hold appear dimmed with the missing input named on hover. Undiscovered recipes never appear here.
- **Items grid:** every carried item that can extend this machine's tray toward a discovered recipe it can run now, for building a load by hand (doc 13 §6.7).
- **Tray strip:** what is already staged, with a take-back button per item (§5).
- **Controller:** opens with the cursor on the machine's first task, so "refill this machine" is two presses (A, A).

**HUD notice.** "+3 Ignis" with the item icon, merged for pickups within about two seconds ("+3 Ignis, +1 Aqua"), toggle in GMCM (doc 03b).

#### 5 · Machines: tooltip, tray view and in-world indicators
**Tooltip**, in a fixed order so every apparatus reads alike; lines that don't apply are omitted:
1. Name and kind mark ("Alembic ✦").
2. **Status:** Empty · Loading (1 of 2 inputs) · Processing (2h 10m) · Ready · Staged (trigger by hand) · Waiting: the recipe runs on Sundays (or another one-line reason, §2).
3. **Tasks:** each task's output icon and name; "No task: draw a process at a Bench" on a machine without one (doc 13 §6a).
4. **Neighbour state:** "Heated by: Athanor" · "Cold" · "Powered by: Boiler, 4h left" · "Unpowered: the Boiler feeds 4 nearer machines".
5. **Block:** "In the block of a Bench" or "In no block" (doc 13 §7). A broken process step reads in red with its reason: "Process step: no heat for Calx".
6. **Room bonus:** "Laboratory I: 10% faster, 5% chance of a higher quality" (doc 18), and a Familiar's boost when it applies.
7. For power sources: what they emit, charges or time left, and which machines they feed, numbered in their fixed N, E, S, W order (doc 13 §5).

**Tray view** (Action, empty-handed, on a loading machine): a small panel showing the staged items and the recipes they are heading toward as silhouettes or icons, with a **take-back** button per item until the recipe completes. Taking back returns items to the Satchel or inventory. This undoes a mis-load without a removal command.

**In-world indicators.**
- The **status icon** (§2) above the sprite.
- **Task icons**: small output icons on the machine's front, one per task. GMCM chooses when they are drawn: always, only with the overlay (default), or never. The default keeps a large Lab from looking cluttered.
- **Feedback styles** when a cycle completes: arcane glow and shimmer, engineered clunk and steam puff, blended machines both (doc 07).

#### 6 · The Processes tab and the block overlay (doc 13 §7)
**The Processes tab** is the Bench's third tab. It shows the block's machines and chests as icons, placed as they stand in the world, and every process drawn there as arrows: chest, machine, machine, chest.
- **Drawing.** The player starts at a chest and drags to a machine, then picks one of that machine's known recipes; from there they drag to the next machine, which offers the known recipes that take the step before's output, and so on, ending at a chest. Each machine on the finished process gets its step's recipe as a task (doc 13 §6a). The chest a process starts at is its input chest; dragging from another chest to the first machine adds it as a second input chest (doc 13 §7).
- **Chests** look as they do in the room: the game's own sprite for the chest's type (Chest, Stone Chest, Big Chest, Big Stone Chest, or another mod's chest) in the colour the player set, with a small intake mark on input chests.
- **Reading it.** A solid arrow is a step that has run today, a dashed arrow a step waiting for inputs, and a red ✕ a broken step with its reason (a machine gone from the block, a recipe the step before can't feed). Machines with no task are greyed.
- **No overlap.** A step can't join a machine or an input chest that another process uses; the tab names that process instead.
- **Editing.** Selecting a step offers "Change recipe" and "Remove step"; selecting a process offers "Delete". Removing a step takes that task off its machine.
- **Plan, not pipes.** One line under the view says so the first time: Automate carries every item through the block's chests, and the arrows say which machine takes it next.

**The block overlay** has two levels:
| | Light (holding the Satchel) | Full (the overlay key, or the toggle in the Satchel grid; stays on until toggled off or the player leaves the location) |
|---|---|---|
| Blocks | each Bench's block outlined | the same |
| Machines | none | each machine's task icons; machines with no task greyed; a broken process step marked with a red ✕ and its reason icon |
| Power | none | each power source's reach: the machines it feeds, numbered nearest first, with "full" when `MaxConsumers` is reached |
| Room | none | hearth-heated tiles tinted warm, dark tiles shaded (doc 18), the Familiar's boosted machines outlined |
| Layout guide (Labs only) | none | optional faint marks of the default floorplan's rows and walkways (doc 18 §2d), GMCM toggle, off by default |

States use shape as well as colour: solid arrow (working), dashed (idle), ✕ (broken).

**Placement preview.** While placing a machine or chest, the block it would join is outlined, so the player sees which Bench will gain it before it lands.

**The slice** (doc 11) has all three Bench tabs and the light overlay. The full overlay arrives with Tobin's first-line lesson (Cistern).

**Teaching moment** (doc 02, doc 13): Tobin's first-line lesson has the player place three machines and a chest beside a Bench, open the Processes tab and draw their first process, then ends with a one-line card naming the overlay key and "or hold your Satchel".

#### 7 · The codex
**Opening it.** The codex key, the button in the Satchel grid, or the bookstand in the Entrance Hall. It opens on the last page viewed (per player), except for the one-time auto-open on a tier's first discovery (doc 07).

**Pages**, in this order (doc 07's `Codex/Pages` groups; pack pages slot in by `SortOrder`): Primes · Tier 1 grid · Tier 2 · Dark twins · Metals · Great Work · Apparatus · Places · **Unlocks** (doc 14) · **Notes**. The shoulder buttons (or tabs on the left edge) move between pages; pages with nothing discovered yet still show, filled with silhouettes, so the scope is visible from day one.

**The Tier 1 grid** is a triangle with the Primes along both edges (n(n+1)/2 cells, derived from the `Primes` asset, so a pack-added Prime grows it). Each cell is one of: **discovered** (the output icon), **warm** (a shimmering silhouette, for a pair adjacent to known ones; doc 07 layer 2), **tried** (a small residue mark: this pair failed at the Bench), or **unknown** (blank). The grid is the codex's front door and the Tier 1 row-complete flourish plays on it.

**An entry** (selecting any cell or item):
- Icon, name, class (Item, Power, Process state) and flavour text.
- **Prime profile** bars, once assayed.
- **Routes:** every discovered recipe that makes it, twin routes side by side (⚙︎ / ✦), each with inputs, apparatus kinds, neighbour state, and Required and Bonus conditions. Undiscovered routes of a discovered item show as "???" rows (doc 04's "?" convention, written the same way as **Used in** below), so the player knows another way exists without learning what it is.
- **Uses** line (doc 15): "Drink: Speed +1, 4 min" · "Dye: strong blue" · "Sold at Agnes's".
- **Used in:** discovered recipes that take it as an input, plus one row marked **"???"** for each undiscovered recipe it is used in, so the entry shows how much is left to learn about it. A "???" row shows nothing else: not the other inputs, the output or the apparatus.
- **Lore:** lines unlocked at 1, 10 and 50 crafted, with a progress pip toward the next (doc 07); hand-made-only entries say "hand-made crafts" beside the count.
- **Discovered by** a player and day, in multiplayer (doc 07).

**Notes page.** Every hint the farm has seen (`hint:` keys), grouped by channel (Oriel, Tobin, Hesper's almanac, Finch's curiosities, Lark, the Curator, divination, dreams, readables), each linked to its target's silhouette. Hints are never lost to a closed dialogue box.

**Finding things.** A search box (vanilla text box; the on-screen keyboard on a controller) matches names in the current language. Filters: by Prime, by apparatus kind, "I can make this now" (discovered recipes whose inputs are in the Satchel and inventory), and "not yet automated" (discovered items with no discovered automatable route). Results list in doc 03b rule 5's order.

**Controller.** The d-pad moves between cells, A opens an entry, B goes back, X opens search, the shoulders change page.

#### 8 · Celebrations and notices
**Toasts** use the vanilla HUD message area (bottom left): icon, name, one flavour line. Discoveries within about two seconds merge into one "3 new discoveries" toast that opens the codex Notes or grid on click. Other players see a quieter one-line notice ("Alex discovered Vapor") without the sound (doc 07).

**Hold-up pose and sound** use vanilla's hold-up-item path for firsts that matter (first Tier 2, first dark twin, capstone items).

**Codex flourish** for milestones: the codex opens on the right page and plays a short page-turn with a sound; one press skips it.

**Cauda Pavonis**: an iridescent shimmer on the machine and the item icon the first time an item is raised from base quality to silver (the design docs' Nigredo → Albedo).

**Clock freeze, precisely.** In single player the clock already stops while a menu is open, so menu-borne celebrations (the Bench, the codex flourish) freeze it for free. World-borne ones (the hold-up, a restoration scene) pause the clock for their duration; to verify that the vanilla hold-up path does so. With farmhands connected, nothing pauses the shared clock: the hold-up plays as a non-blocking overlay and world animations stay under about one second (doc 07; the multiplayer test is doc 17's).

**HUD notices** (non-celebratory) share one style and merge like toasts: the Satchel pickup notice, "Conjunction Altar is staged" (doc 04), "Learned: Calcinator" for crafting recipes (doc 14), "Your next level arrives in a later build" (slice, doc 11). Never more than three notices stack; older ones fold into "+2 more".

#### 8a · Particle effects
Alchemy looks like alchemy: three kinds of moment get flashy, flavourful particle effects.
- **Reactions:** a Bench combination resolving, an apparatus finishing a cycle, a ritual firing, a vial drunk or thrown. They add to the anticipation beat (§3) and the feedback styles (§5).
- **Ring and trinket effects:** a worn item shows its effect as it happens, such as the Smouldering Censer's burn (doc 15).
- **In-world events:** rituals, room restorations and other scripted moments.

**Element variants.** An Element's effects are one family: each kind of effect has its own look for that Element, in the Element's colour and motion. The kinds are reaction flair on the Bench canvas (combining on Transmute, infusing on Infuse), an apparatus finishing a cycle, the glow on a coated weapon, projectiles (a thrown vial, and any elemental shot), ring and trinket effects as they fire, and a ritual both as it fires and while it runs. Variants are generated from the Element rather than drawn one by one, and a variant is made when an effect first needs it, so not every Element has every kind yet; a kind with no variant for an Element plays its default look.

Reduced motion (§15) turns every particle effect off. Undecided: the list of effects, see [Q50](../plan.md#q50).

#### 9 · Finch's shop (enforces doc 07 layer 5)
Finch's shop is the vanilla shop menu, so buying feels like any travelling merchant.
- A curiosity's item **Description** is a generic line ("A curiosity from the road. Its secret is for its owner."). The **hint text** is a separate i18n key, never in the item data.
- Our tooltip code appends the hint text only when the item is **owned**: in the player's inventory, the Satchel, a chest, or as its codex Notes entry. A shop's for-sale list is never "owned", so neither vanilla's shop tooltip nor a mod that reads the item's description (Lookup Anything on the shop stock) can show it.
- **Never a hint for something already known**: Finch stocks a curiosity only if its hint's target is still undiscovered (no `recipe:` key for a recipe target, no `item:` key for an item target). If the farm discovers the target while the curiosity is still on sale, it leaves his stock and an undiscovered one takes its place, so he never sells a hint that points at something the player already knows.
- Buying one sets its `hint:` key, so it joins the Notes page at once and is never sold as new again by divination.

#### 10 · The bundle board (doc 14)
- **Layout**: the board looks like vanilla's bundle menu: an overview of the open rooms' bundles, then a page per bundle with its slots. Like the CC's, a room's bundles appear only once the room is open (doc 14 §2), so the board never shows rooms that aren't open yet and never spells out the order. In the slice only the Furnace Room's bundles appear (doc 11).
- **Rewards stay hidden** until a bundle is complete, as in vanilla.
- **A shining particle effect** on the board, so it's obvious the player should look at it.
- **Bundles:** vanilla items as icons; Elements as silhouettes with a one-line hint until discovered (doc 14). A slot's hover names the item, how many are needed and, for a discovered Element, its codex link.
- **Residue divination** (from the Library): a panel on the board lists the hints divination can buy, each as its target's silhouette with its residue cost, plus "Surprise me" at the lowest cost. **Bulk surprise**: once the farm has divined 5 times, "Surprise me" gets a count selector from 1 to 10, priced at that many times the single cost, and each hint is drawn without repeats from the hints not yet shown (`hint:` unset). If fewer hints are left than the count asked for, the selector stops at what is left. Buying plays a small smoke flourish and adds the hint to the Notes page.
- **Framework:** the board is our own menu, not Unlockable Bundles (doc 09 §10), so the Element silhouettes and the divination panel are all part of it.

Undecided: whether the divination panel lets the player pick the target or draws one at random, see [Q3](../plan.md#q3).

#### 11 · The Assayer's Lens
- **On an item:** a small panel with the item's Prime profile as coloured bars with Element icons, and the codex entry it opened. The first time only, it sets `assay:` (doc 12 §10).
- **Elements in tooltips**: once the intro has played, an item's tooltip shows a row of Element icons for every Element in it that the farm has discovered, as **icons only, with no amounts**, plus one **"?"** icon in the same style when at least one of its Elements is still undiscovered. **Assaying** the item adds the units and clears the "?", so the row becomes its full profile (doc 12 §10). Key items get no row: tools, quest items and irreplaceable items. GMCM chooses always (default), only while holding the Lens, or never.
- **On a place or fixture:** a lore box in the vanilla dialogue style, and a toast if it revealed a hint.
- **Level 4, a whole chest** (doc 05): one panel listing every newly assayed item in the chest with its profile, scrollable.

#### 12 · Altars and rituals
- **Learning:** a level-up that teaches a ritual lists it on the level-up screen (§13), and its codex entry shows the recipe card (doc 07).
- **Staging:** a staged altar shows its ready glow and, if enabled, the HUD notice (doc 04).
- **Trigger prompt** (Action on a staged altar): a vanilla question box listing the recipe and each condition with ✓ or ✕ ("Full moon ✓ · Thunderstorm ✕"), then Trigger / Not yet. If a Required condition fails it says what would help ("Hesper's almanac lists the next storm") and the materials stay staged (doc 04). If the recipe allows a partly wrong trigger, the prompt says it will give a lower stage plus residue.
- **Grand rituals** run for a day or more with a world animation; only their start (under a second) can't be skipped.
- **The Mystic perk** that triggers nearby staged altars together (doc 05) uses the same prompt, with one row per altar.

#### 13 · Skill, Lab and Familiars
- **Skill:** the SpaceCore skills page and level-up screen (doc 05); each level-up lists what it opened. Professions use SpaceCore's two-option menu.
- **Lab:** the hover Lab mark on apparatus (§5) and the overlay tints (§6). Robin's menu text names the tier's bonus (doc 18).
- **Familiars:** the Lab door's hover names the bonded Familiar and its element; greeting and gifts use the vanilla talk and gift verbs; a boosted machine sparkles faintly while the Familiar is near (doc 18).

#### 14 · Products and buffs
Products follow doc 15 with no new UI beyond the Infuse tab (§3a), the **Uses** line in tooltips and the codex, and **Apply** for coatings, which reuses vanilla's bait-on-rod gesture: drop the coating on a melee weapon in the inventory, and the weapon's tooltip then shows the coating and its time left under its enchantments. Buffs, including the custom ones, use the vanilla buff bar with an icon, timer and tooltip.

#### 15 · GMCM options
Grouped as the GMCM page shows them. **Per player** options are saved locally; **farm** options are the host's (their sync is doc 17's).
| Group | Option | Default | Scope | Slice |
|---|---|---|---|---|
| Notifications | Toast frequency: all / milestones only | all | player | ✓ |
| | Satchel pickup notice | on | player | ✓ |
| | Staged-altar notice | on | player | — |
| | Other players' discovery notices | on | player | ✓ |
| Celebrations | Skip celebrations (hold-ups and flourishes become toasts) | off | player | ✓ |
| | Auto-open the codex on a tier's first discovery | on | player | ✓ |
| Hints | Prime profiles in tooltips: always / holding the Lens / never | always | player | ✓ |
| | Warm hints on the codex grid | on | player | ✓ |
| Overlay | Overlay key | unbound *(placeholder; checked against vanilla and common mods' binds)* | player | ✓ |
| | Holding the Satchel shows the light overlay | on | player | ✓ |
| | Task icons on machines: always / with the overlay / never | with the overlay | player | ✓ |
| | Lab layout guide | off | player | — |
| Controls | Codex key | unbound *(placeholder)* | player | ✓ |
| Art | Element icon style: Stardew-inspired pixel / flat and minimal pixel / hand-drawn painterly pixel / bold and expressive / original placeholder vials. Only Elements change; an Element a style has no icon for keeps its placeholder. Shown on the content pack's own GMCM page | Stardew-inspired pixel | player | ✓ |
| Accessibility | Reduced motion (no shimmer, shake or particles; still images instead) | off | player | ✓ |
| Economy | `Decomposition/Settings` knobs: `k`, `e`, `QualityBonus`, `Threshold`, `ExchangeRatio`, default residue (doc 12) | the data's values | farm | ✓ |
| | Breakdown time: how long decomposition takes, as a percent of each apparatus's own minutes (10% to 300%, every run at least 10 minutes) | 100% | farm | ✓ |
| | Later knobs from the sweep (prices, yields; doc 06) | the data's values | farm | — |
| Debug | Verbose logging (doc 11 §6) | off | player | ✓ |

#### 16 · Controller and split-screen
- **Menus** are built on the vanilla menu base with clickable components and neighbour IDs on every control, so the game's own snapping moves the cursor; every menu sets a default component when it opens. Text entry uses the vanilla on-screen keyboard.
- **Button map** inside our menus: A select or place, B back, X search (codex) or take back (tray), Y switches the Bench's tabs or moves a stack (Satchel), shoulders switch tab or page, Start closes. Outside menus, nothing new is bound on the controller by default: the Satchel covers the overlay and codex (§ interaction model).
- **Selected-tile tooltips:** the machine tooltip follows the controller's grab tile as well as the mouse.
- **Split-screen:** every menu, overlay, toast and tooltip is per screen (per-screen state, sized to that screen's viewport); one player's overlay or celebration never draws on the other's screen. Menus are laid out to fit the smallest split-screen viewport at the default zoom.
- **Testing:** until Charles can test in game, the controller and split-screen rules above are kept by construction and by code review (every control has neighbour IDs, every menu a default component, nothing reads the mouse directly); in-game checks join the test plan once he can run them (the same deferral covers online co-op, doc 17 §8b).
- **Two players at one Bench** (co-op or split-screen): the Bench opens for one player at a time and says "Alex is using this", like a chest. How that is synced is doc 17's.

#### 17 · The hand-action budget (doc 02, doc 06)
**The target.** A Stardew day runs 6:00am to 2:00am, about 14 real minutes. A heavily invested mid-game player spends **about a quarter of it, roughly 5 in-game hours, on alchemy**, counting walking to and inside Labs and the workshop, loading, collecting, triggering, Bench attempts and menu time. **"Heavily invested" means the top tenth of players**: someone who strongly prioritizes alchemy over other activities, at about the 90th percentile of investment, not a middle-ground player. The reference setup is sized to match (placeholder: Summer to Fall of Year 1, the largest Labs and lines a diligent alchemy-first player has by then, about 30 apparatus and an altar or two; the sweep sets the real size). A typical player spends well under a quarter of the day.

**How it is measured.** The slice report (doc 11 §4) logs per day: hand loads, collections, Bench attempts, processes drawn, altar triggers, menus opened, and in-game minutes spent in Labs and the workshop. The sweep (doc 06) compares a representative setup against the target. Spring is hand work and may run higher for a player who chooses it; the target is for the mid-game.

**The levers**, each a rule for the screens above:
| Chore | Without the lever | With it |
|---|---|---|
| Load a recipe by hand | one press per input | one press from the picker's Recipes row (§4) |
| Refill a line | visit every machine | a process drawn once on the Bench, with Automate: fill one chest in the block (doc 13 §7) |
| Collect a line's output | visit every machine | Automate puts every output in the block's chests: one place to empty |
| Check what is ready | walk to look | status icons, staged-altar notices and the waiting reason in tooltips (§2, §5, §8) |
| Find a broken step | trial and error | the Processes tab's and the full overlay's red ✕ with its reason (§6) |
| Trigger several altars | one prompt each | the Mystic perk's grouped prompt (§12) |
| Look up a recipe | walk to the workshop | the codex anywhere, from the Satchel (§7) |
| Retry an experiment | rebuild the group | one drag while the tiles are still held (§3) |
| Undo a mis-load | a removal command | the tray view's take-back (§5) |

**Busywork test** for any new screen or mechanic: if a routine daily task needs the same menu twice, a walk between buildings to move intermediates, or a trip just to check a state, it fails and needs a lever.

#### 18 · Strings and readability
- Every string is an i18n key (S4). English sets the length; layouts leave about 40% spare width for longer languages, and long lines wrap rather than shrink.
- No text in sprites; numbers use the game's own number font and the player's locale.
- Item names, flavour and reason lines follow doc 03a's naming rule (Latin first, English gloss second) and doc 01's lore rules.

#### 19 · Edge cases
- **Multiplayer:** all our menus are local to a player; the codex, unlocks and bundle board read the host's farm state (doc 17). Toasts go to the discoverer, quieter notices to everyone else. Clock freeze becomes non-blocking with farmhands (§8).
- **Joja route:** the bundle board and Unlocks page read doc 14's flags, set on both routes; no screen names the CC.
- **SVE and tie-ins:** our screens list pack and tie-in content by the same rules (codex pages by `SortOrder`, sort order by doc 03b rule 5); no screen assumes eight Primes or vanilla items only.
- **Automate:** it is required (doc 01); without it SMAPI doesn't load ValleyOpus, so no screen handles its absence. Automate's own chest options still decide which chest an output lands in.
- **Walk of Life:** a respec changes no menu; level-granted recipes stay visible in the codex (doc 05).
- **Uninstall (S3):** only GMCM config and per-player codex view state are ours; nothing in this doc is stored in the save beyond doc 07's codex keys.
- **Other UI mods:** UI Info Suite 2 and Experience Bars show our skill through SpaceCore; Lookup Anything shows machine state and generic descriptions only (§9); Chests Anywhere does not treat the Satchel as a chest; Better Crafting draws from the Satchel (doc 09). Each is a doc 17 test item.

### Content inventory
- **Custom menus:** 5 (the Bench with its three tabs, Satchel grid, picker, codex, tray view), plus the divination panel and the Lens panel.
- **World overlays:** the block overlay (two levels), placement preview, the Lab layout guide.
- **Icons:** one per Element (with rune), three vial shapes (elixir, potion, coating), the kind marks, five status icons, the process-step shapes (solid, dashed, ✕), about ten reason icons.
- **Sounds:** vanilla cues where one fits (page turn, hold-up, puff, clunk); a few new ones for the anticipation beat and Cauda Pavonis (doc 21).
- **Strings:** about 200 UI keys (menus, reasons, notices, GMCM), separate from item and hint text.

### Balance hooks
- **Hand actions per day** and minutes in alchemy locations (§17), from the slice report, against the quarter-day target.
- **Divination costs** are shown, not set, here (doc 07, doc 06).
- Placeholders: the notice merge window (about 2 seconds), the Satchel level 2 increment (+12 types), the stack cap of three notices, particle caps.

## Technical

### Data shape
| Record | Kind | Fields |
|---|---|---|
| Player UI config | GMCM config, per player, local file | the per-player rows of §15, keybinds |
| Farm config | GMCM config, host (sync by doc 17) | the economy knobs of §15 |
| Codex view state | C# state, per player, local mod data | last page, search text, filters |
| Per-screen UI state | C# state, not saved | open menu, overlay level, notice queue, cached blocks for the current location |
| Reason lines | i18n | one key per reason in §2's fixed set |
| `Hints` (doc 07) | CP data | unchanged; Finch's curiosities use `Channel` = Finch, and the curiosity item's `Description` is the generic line (§9) |
| Machine display | reads doc 13's `modData` | no new fields: status, tasks, neighbour state and processes all come from doc 13's machine and process state |

The UI adds no save data and no CP asset of its own; it reads the assets of docs 07, 12, 13, 14 and 15.

### Tech hooks
- **Menus:** subclasses of the vanilla menu base with clickable components for controller snapping; these are UI classes, never saved, so uninstall safety is unaffected.
- **Tooltips:** our machine tooltip draws on hover through a SMAPI render event; item tooltip lines (profiles, the Finch hint) are appended through a Harmony postfix on the item tooltip path. Block and power lines are computed when the hovered tile changes, from the per-location blocks (doc 13 §6.8) and power reach, cached and rebuilt on object placement, removal and location change (doc 13 and doc 18 both list hover cost as a risk).
- **Overlay:** drawn on the rendered-world event from the cached blocks and processes.
- **HUD:** toasts and notices extend vanilla HUD messages; the hold-up uses vanilla's hold-up path.
- **Particles (§8a):** one `Vfx` service builds every effect from vanilla `TemporaryAnimatedSprite`s (vanilla's sparkle, smoke, fire and splash frames) with code-set tint, motion, scale, rotation and fade, plus a small particle sheet of our own (doc 21). Each effect kind (canvas flair, apparatus finish, coating glow, projectile, worn-item proc, ritual start and loop) is a code template, and each Element has one style row (colour, motion such as rise, drip, swirl or fall, and which frames) that a preset fills from the Element's group; a variant is a template drawn with a style row, so a new variant is at most one data row. Menu effects draw in the menu's own space. A coating glow redraws the held weapon tinted and adds motes along the swing, so it needs no per-weapon art; a projectile uses the sheet's orb with a trail of motes. **The particle sheet** is a 96×208 PNG of 16×16 cells, one shape per row with frames from column 0, drawn white or light grey so code tints it: mote (4 frames), spark (4), ember (4), droplet (4), bubble (4), dust fleck (2), glint (3), rune fleck (4 glyphs), puff (6), swirl (6), ring (4), projectile orb (4), shard (2). Its wireframe is page 13 of the art package. World effects go through vanilla's sprite broadcast so other players on the map see them; a per-screen cap drops the oldest; Reduced motion skips the service.
- **SpaceCore** for the skill page; **GMCM** API for §15.
- **Per-screen state** with SMAPI's per-screen wrapper for everything in the per-screen record.
- **Risks to verify (doc 09 §14):** controller snapping in a triangular grid and the smallest split-screen viewport (S6, S7, run with the in-game controller and split-screen checks); tooltip postfixes alongside UI Info Suite 2 and Lookup Anything; overlay frame time in a full T3 Lab (S9). The hold-up pausing the clock passed in B1 (S5); the bundle menu is settled (D20).
- **1.7:** nothing here depends on 1.7; menu base classes are stable across 1.6.
