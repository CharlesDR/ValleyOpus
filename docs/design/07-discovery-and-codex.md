# 07 · Discovery & the Codex

Depends on: 01, 03a, 04, 12, 13 · Feeds: 05, 06, 14, 16, 17, 20

Research: [inspiration-discovery-moments.md](../research/inspiration-discovery-moments.md).

## Product

### Purpose
**Learning and unlocking through experimentation**. The game invites players to try things and celebrates every new discovery with a pleasing animation, popup or toast. Every recipe is discovered by playing with real Elements at the Alchemy Bench. Discovery is also the gate on automation, so it serves pillar 4 (wonder first, then scale) and pillar 1 (the codex shows both routes to a result side by side).

### Player-facing spec

#### Who it's for
- A cozy player can enjoy a partial codex; completing it is a real achievement. Optimizers will probably want a wiki or spreadsheet, and that's acceptable.
- Some recipes are deliberately puzzles: the right pair under the right condition, an adjacency layout, a ritual's catalyst placement. Hints point toward the puzzle; they never hand over the answer.
- Knowledge, not the calendar, is what speeds a replay up. The per-farm secret recipe keeps one surprise even for experts.

#### Ways to discover
1. **The Alchemy Bench** is where every Element recipe is discovered. Its Transmute canvas shows the Elements the player holds and those in the block's chests as tiles, never other items, plus one icon for each kind of equipment in the Bench's block (doc 13 §7). Dropping one tile on another tries that pair: on the bare canvas, or inside an equipment icon's glowing zone to use that equipment's reactions. Two tiles at first, three once the Library is restored. Ignis + Aqua makes Vapor on the bare canvas, but Metallum becomes Orichalcum only inside a charged Lightning Coil's zone. A defined combination plays the discovery, uses up the tiles' real Elements, gives the result and records the recipe. An undefined one uses them up too, yields Caput Mortuum, marks the combination "tried" in the codex so the player never repeats it unknowingly, and gives a tiny bit of XP.
2. **Building equipment** is how the Bench grows: a new kind of machine placed in the block brings its icon and reactions to the canvas, which reopens Elements the player already has.
3. **Assaying:** use the **Assayer's Lens** on any item to reveal its Prime profile (first time only), and on places or objects (ley nodes, the Witch's Hut, the Wizard's tower, the workshop's ruined fixtures) to reveal lore and recipe hints. This is the direct analog of Wizardry's Analyze.
4. **Conditions:** a recipe's Required conditions must hold for the Bench to find it. Power and neighbour states come from the equipment zone it is tried in (doc 12 §3); everything else, such as darkness, a ley node or a planetary day, is checked where the Bench stands.
5. **Research at the workshop:** restoring workshop rooms unlocks blueprints; NPCs working there (Oriel, Tobin, the Curator, Hesper on visiting days) offer research hints.

#### Learning product recipes
The Bench finds Elements, and rituals come at level-ups (below). The recipes that turn Elements into products (doc 15 §1) are learned two other ways:
- **A vial comes with its Element.** The first time the farm holds or reveals an Element (its `item:` key), its vials (every form doc 15a gives it) are known, and the Infuse tab previews them (doc 16 §3a).
- **Every other recipe with an ingredient that isn't an Element** comes the vanilla way: from an Alchemy skill level (doc 05), a letter, a villager's friendship, a shop such as Finch's, or a story or workshop unlock, with vanilla's "learned" notice (doc 14 §1). That covers the kitchen's food and drinks, gear in the crafting menu, fertilizers, gifts, animal infusions and machine rules such as the Furnace's Electrum.

The slice's two fertilizers come from Alchemy levels: Ash Fertilizer at 1, Living Humus at 2 (doc 05 §3). Undecided: which source teaches each other recipe, see [Q45](../plan.md#q45).

#### Rituals and hand-made recipes
**Rituals**, the recipes performed at a Ritual Altar or Circle (putrefactions and capstones such as Tenebrae, Mors, Perditio, Prima Materia, Alkahest, Azoth and Lapis Philosophorum, and the other altar recipes), are **learned at Alchemy level-ups and performed at the altar**. A level-up names the rituals it teaches, with their inputs and conditions (doc 05); the altar is where the most powerful recipes are performed, by hand and under the right conditions (doc 04).
- **Learning one** needs no altar and no Bench: the level grants it, with no discovery XP, and the codex shows its recipe card. Levels are the only source of rituals, so each one's level must arrive before anything on the critical path needs it (doc 05 §3 guard 1). Undecided: which level teaches each ritual, and what moves elsewhere if a level holds too many, see [Q46](../plan.md#q46).
- **Performing one** takes its inputs on the altar, materials included (the Empty Potion Vial of Phiala Stellarum), while its Required conditions hold; the trigger prompt names any condition that fails (doc 16 §12). The altar works anywhere, in a Bench's block or not (doc 13 §7).
- **Other hand-made-only recipes** are discovered at the Bench like any Element recipe: the Bench consumes nothing for one, plays the discovery and records the recipe (doc 12 §3), and the player makes it by hand.

#### Discovery gates automation
- A machine accepts inputs, by hand or from Automate, only for recipes the farm knows, and a process can only give it a known recipe as a task (doc 13 §6a). Automation never makes discoveries; it repeats them.
- Because machines never meet an undiscovered recipe, no output is ever held back: everything a machine makes can be collected by Automate or by hand.
- **Discovering the item another way** (decomposing, assaying, a gift) shows its codex entry and teaches its vial, but never an Element recipe: each of those is learned on its own at the Bench (doc 12 §10).
- Inspired by Kingdom Come: Deliverance II, where you can only auto-brew potions you've brewed by hand.

Undecided: whether a discovery should unlock more than its own recipe if completing the codex proves too slow, see [Q12](../plan.md#q12).

#### Celebration
Three tiers, from small to large:
- **Toast** for every new entry: icon, name and one line of flavour. Several at once collapse into one "3 new discoveries" toast.
- **Hold-up pose + sound** for firsts that matter (first Tier 2, first dark twin, capstone items), using vanilla's hold-up-item pose.
- **Codex flourish** for milestones (a Tier 1 row complete, first Tier 2, first dark twin): a short page-turn animation with a sound. The first discovery of each Tier opens the codex to its page once (skippable).
- **Anticipation beat:** a 1–2 second simmer and glow on the Bench before the result, with the equipment's own flair when it happens in a zone (the Athanor flares, the Alembic bubbles).
- **Clock freeze:** every mandatory animation above pauses the in-game clock so it never eats daylight; optional ones can be skipped with one press. In multiplayer the clock is shared and can't pause for one player (to verify), so there these play as non-blocking overlays or stay under ~1 second.
- **Feedback styles:** arcane apparatus get glow and shimmer, engineered ones a crisp mechanical clunk; **blended machines mix the two** to show the disciplines approaching harmony (doc 04; doc 13's `FeedbackStyle`).
- **Cauda Pavonis** iridescent shimmer for the first time an item passes nigredo → albedo (on screen: from base quality to silver; the stage names never label quality in game, doc 16 §2).
- Settings in GMCM: toast frequency (all / milestones only) for players who find it noisy.

#### Hints (approachability pillar)
A layered hint system, from subtle to explicit:
1. Item flavour text ("It smells faintly of brimstone…").
2. **The Bench's cues** (doc 16 §3): an equipment icon stirs when a tile in its zone has a combination there, more eagerly when that combination is undiscovered; a faint "?" outline appears beside a tile whose partner there the player hasn't found yet, and the icon's rim brightens for a tile that makes something there alone; and a failed pair that is one tile away from an undiscovered recipe gives a near-miss hint that gets clearer on each retry.
3. The codex grid shows silhouettes and "warmer" hints for pairs adjacent to known ones. A three-tile Bench group that contains a defined pair fails as usual but adds a **"something here is feeling crowded"** line: exact matching only, so a valid subset never quietly succeeds.
4. **Residue divination (opens with the Library, doc 14 §2):** spend Caput Mortuum at the bundle board to divine a hint (cost may scale with how far the target is from what's known). Every pile of residue is a choice: fertilizer, a tiny sale, saving it for late recipes that turn residue into valuable materials, or hints. Working things out yourself stays optimal; savings get you unstuck.
   - **Lunar Dream** (doc 15 §3a): a Luna food or drink taken before bed shows a hint from the same pool when the player wakes (weak tier: an `Existence` hint; strong tier: an `Inputs` hint). It sets `hint:` like divination, so it never repeats a hint already shown. Channel: `Dream`.
5. NPC channels, one per owner (vanilla and SVE villagers add flavour reactions, not new hint channels; doc 08). Each opens when its NPC arrives (doc 14 §4): **Oriel** (ritual and concept advice; from the soft start), **Tobin** (machine and layout tips; the day after the Furnace Room), **Hesper** (the weekly almanac letter: planetary days, weather, celestial events; from the Library), **Finch** (curiosity items; the week after the Furnace Room), **Lark** (gentle comic attempts that point at untried pairs; after the farm's 10th discovery), **the Curator** (workshop lore; from the start).
   - **Finch's curiosity hint stays hidden in his shop**: the curiosity's hint flavour text never shows in his shop inventory tooltip; it appears only once the item is owned (bought, then in the inventory or the codex). Doc 16 owns the shop UI that enforces it.
6. In-world readables in the derelict workshop under the CC (Cyprian's journals, from the Library; half-burned notes; the wordless Silent Pages).

Hints never cost real money and are never gated outside the game.

Undecided: whether the player picks the divination target (cost scaling with distance) or draws one at random at a flat price, see [Q3](../plan.md#q3).

#### Failure state
Gentle: residue (low value, minor uses: fertilizer, Smaltum glaze, ballast, hint divination, and later Prima Materia), the combination marked tried, and a little XP. No explosions that destroy machines. Comic "puffs" are fine.

#### Codex depth
Entries gain a lore line at 1, 10 and 50 crafted, with a progress pip toward the next. Automated output counts once the recipe is discovered, which gives players who automate a reason to come back to the codex. Hand-made-only entries (gifts, quest items, capstones; doc 04) count only hand-made crafts.

#### The farm's secret recipe
- One or two late-game **secret recipes are seeded per farm** from a candidate pool, so guides can't spoil them. They're revealed through in-world readables and Hesper's almanac, which hints early at *which* secret this farm holds.
- **Re-roll:** an expensive, time-consuming and difficult way to re-seed it (e.g. a multi-day grand ritual needing Quinta Essentia and rare catalysts). Restarting a Stardew save is a huge undertaking, so players aiming for a specific late recipe must never be stuck without it.
- A re-roll **replaces** a discovered secret; its codex entry stays as lore.
- Multiplayer-safe: stored with the farm's shared codex.

#### The shared farm codex
- **One codex per farm; every discovery is shared** across all players.
- Toasts show for the discovering player; others get a quieter "Alex discovered Vapor" notice.

### Rules & systems
- **Keys.** Discovery state is doc 12 §10's keys (`recipe:`, `item:`, `tried:`, `assay:`, `effect:`, `count:`), plus two owned here: `hint:<HintId>` (a hint was shown, so divination never sells it twice) and `milestone:<MilestoneId>` (a flourish played).
- **What sets `recipe:`.** A success at the Bench. Nothing else: assaying, hints and obtaining the item elsewhere never set it.
- **What sets `item:`.** Obtaining or revealing the item by any route. It shows the item's codex entry; it doesn't make any recipe automatable.
- **The Bench.** Takes 1 to its group size of tiles, on the bare canvas or in one equipment zone; a lone tile is tried only when dropped on an equipment's icon (doc 16 §3). Matching is exact (doc 12 §3). Tiles draw on the player's inventory and Satchel first, then the block's chests. Outcomes, in order: (1) a defined recipe for that zone whose Required conditions hold → an Item output at Nigredo, shown in game as base quality (the Bench discovers, apparatus and rituals produce quality; doc 16 §2), or a reveal and a puff for a Power or Process-state output, or, for a hand-made-only recipe, the recipe learned with nothing consumed (doc 12 §3); (2) the inputs of a defined recipe whose equipment isn't in the block, or whose Required conditions fail → nothing consumed, a line naming the missing equipment or condition kind; (3) otherwise → the tiles consumed, residue, a little XP and a `tried:` key. A disabled secret candidate counts as undefined.
- **Tried signatures** are the sorted input item IDs plus the zone (the bare canvas, or an equipment kind in one neighbour state), so "A + B" and "B + A" are one entry, while the same pair in the Athanor's zone is a separate try. Other conditions don't change the signature (the codex's "tried" mark means "tried in these conditions" only in its tooltip).
- **Edge cases.** Multiplayer: a farmhand's discovery is sent to the host, recorded, then broadcast; two players discovering the same thing in one tick both get a toast, and the first recorded wins attribution. Joja route: hints tied to workshop rooms use doc 14's unlock flags, set on both routes. Removed packs: their keys stay hidden, not deleted (doc 12). Uninstall: codex data is mod save data and is simply ignored.

### Content inventory
- One codex entry per Prime, substance, product, apparatus and ley node: about 65 substances (doc 03a), 14 apparatus (doc 13), 6–10 ley nodes.
- About 3 lore lines per craftable entry; about 150 hints (at least one input-naming hint for every hand-made recipe); about 15 milestones.
- Cyprian's journal pages and the Silent Pages as readables (scripts in doc 20).

### Balance hooks
Doc 06 reads discovery pace from this data: hints per recipe, divination costs, XP per discovery and per tried combination, and the number of recipes reachable before each unlock. The sweep reports how many recipes a player must make separately for codex completion (the Q12 revisit) and how many ritual and hand-made recipes have only one hint.

## Technical

### Data shape
| Asset | Kind | Key fields |
|---|---|---|
| `Codex/Pages` | CP data | `Id`, `Group` (Primes / Tier 1 grid / Tier 2 / Dark twins / Metals / Great Work / Apparatus / Places / pack-defined), `SortOrder`, `TitleKey`; entries are **derived** from `Primes`, `Substances` and `Recipes` (doc 12) and placed by their tier and tags, so packs get pages without extra rows |
| `Codex/Lore` | CP data | `TargetId` (item or recipe), `Threshold` (1, 10, 50), `TextKey` |
| `Hints` | CP data | `Id`, `Target` (recipe, item or condition ID), `Channel` (Flavour / Grid / Divination / Dream / NPC name / Readable), `Reveals` (Inputs / Apparatus / Condition / Existence), `Requires` (GSQ or unlock flag), `DivinationCost` (residue count), `TextKey` |
| `Milestones` | CP data | `Id`, `Trigger` (first of a tier, a row complete, a process state), `Celebration` (Toast / HoldUp / Flourish), `TextKey` |
| Farm codex | C# state, host save data | doc 12 §10 keys plus `hint:` and `milestone:`, each with day and player; secret picks and re-roll count; Bench group-size flag |
| Player prefs | GMCM config, per player | toast frequency, staged-altar HUD notice, celebration skip |

### Tech hooks
- The farm codex lives in host save data, synced through SMAPI multiplayer messages.
- Our `VALLEYOPUS_DISCOVERED` GSQ lets plain `Data/Machines` rules (Furnace, Keg) respect discovery.
- The discovery gate and the task filter are enforced by doc 13's staging layer (doc 13 §6), which every load passes through, so the gate lives in one place.
- The codex UI, toasts and flourishes are doc 16's; clock freeze in multiplayer is a doc 17 test item.
