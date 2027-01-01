# 04 · Machines, Rituals, Adjacency & Automation

Names are working names. Display names may overlap other alchemy mods; IDs must not.

## Product

### Two ways of working (the core axis, voiced by Tobin and Oriel)
| | **Engineered lines** ⚙︎ (Tobin) | **Grand rituals** ✦ (Oriel) |
|---|---|---|
| Philosophy | science focuses and directs magic predictably | magic given room to soar |
| Shape | continuous, scalable, many small cycles | **large, dramatic single-batch processes** |
| Reliability | always works | conditional: weekday, weather, season, time, catalyst |
| Quality ceiling | capped (Albedo/silver, gold with perks) | up to Rubedo/iridium, plus unique results |
| Automate | fully supported | minor apparatus fully automated; altars **staged** by Automate, **triggered by hand** |
| Wonder | low per item, high in aggregate | high: an event the player remembers |

> **Machine list: [doc 13](13-apparatus-catalog.md) owns it.** Charles's A1 kept every operation below but cut the BigCraftables behind them. Doc 13 §3 is the 1.0 list (14 BigCraftables plus the Circle Sigil rug). This doc keeps the philosophy: the two ways of working, the automation classes and the rules below.

#### Engineered apparatus ⚙︎
Tobin's line covers all seven operations with the **Calcinator**, the shared **Process Vat** (Distillation with a Boiler's Vapor, Separation with a Lightning Coil's Fulgur) and the **Press**, powered by the **Boiler** and **Lightning Coil** (doc 13 §3).

#### Arcane apparatus ✦
Arcane apparatus come in two kinds:

**Minor arcane apparatus:** no attunement, **fully automatable**, run **lower-tier recipes** (Tier 1 and basic Tier 2). Conditions such as weekday, weather and darkness still give bonuses, so they stay distinctly magical, but they only gate or add a Bonus to an automated recipe, never switch its output (doc 13 §1a). Quality reaches gold, but throughput is lower than engineered lines. The 1.0 set is the **Athanor**, **Alembic**, **Retort**, **Hermetic Vessel** and Bennet's **Pelican** (doc 13 §3).

**Ritual altars:** run **higher-tier recipes** and reach Rubedo/iridium and ritual-only products. Automate can **load (stage)** materials into them, but the **player must trigger the ritual by hand** (see staged rituals below). One **Ritual Altar** does every operation for altar recipes; Fixing is Coagulation with a Sal Fixum or Mercurius Fixus catalyst (doc 13 §3).

**Glassware:** the starter Alembic and Retort, and one Athanor as Oriel's gift, come at the intro (doc 14 §2). **Bennet** (after the bus repair) adds the Pelican and glassware commissions, which open alternate routes, not faster ones.

#### Grand rituals ✦ (implied by Oriel's role)
- A **Ritual Circle** (the **Circle Sigil**, a 5×5 walkable rug, laid around a Ritual Altar; doc 13 §3) runs **one big batch**: for example, up to a full stack of one input, plus catalysts placed at the circle's points.
- Materials can be staged by hand or by Automate. The rite must be **triggered by hand** under the right conditions (planetary day or hour, weather, moon phase from Hesper's almanac). It runs for a day or more with a visible, dramatic animation.
- **Outcome:** the whole batch is raised in quality stage, or transformed into a ritual-only product. A misjudged ritual degrades gracefully: lower stage plus extra residue, never total loss.
- **Why:** it delivers the "wonder" moments Alchemy Factory lacked, and gives a real alternative to throughput. One great rite versus a week of engineered output is a genuine choice.

#### Specialist stations
- **Quarry Crucible** (Agnes; after the Quarry bridge): advanced metal transmutation and planetary-metal production.
- **Ley Tap** (Hesper; ley nodes, below): slowly gathers location-specific Primes.
- **Alchemy Bench** and **Assayer's Lens**: discovery (doc 07). The Bench also draws its block's processes (below).
- **Combat preparations** (Ivo): bombs, blade coatings and combat elixirs, made in the crafting menu and, for coatings and elixirs, as vials on the Bench's Infuse tab (doc 15 §2a), not a new machine family. Useful, but **never more impactful than a Combat Mastery trinket** (doc 03a).

### Ley nodes (from Hesper)
- Fixed spots across the world map that **yield Primes** (doc 14; e.g. Secret Woods → Terra, Mountain lake → Aqua, beach → Sal, desert → Ignis; later the Volcano → Ignis and Terra and Ginger Island's jungle → Terra and Aether), revealed by Hesper, the Wizard or by assaying (doc 14 §2, §5). Rows live in doc 13's `LeyNodes` asset.
- **Hidden alchemy areas (nice to have):** a few small new pockets, reached from compatibility-friendly spots (a sealed door in the workshop, a ley-node clearing off an existing path), can host the rarest nodes. Each needs a compatibility check against SVE, RSV and East Scarp map edits (doc 17).
- **Ley Tap:** a placeable that gathers that node's Primes slowly and **directly**, adding no new forage items (the inventory rule, doc 03b).
- Grand rituals performed on a ley node get a bonus, which gives exploration a reason to carry rituals into the world.
- Ley nodes will anchor **arcane logistics** in 2.0 (below).

### Adjacency
Doc 13 §1 and §1a own the adjacency rules; in short:
- Power and heat reach a machine from the sources in its block, nearest first up to each source's limit (doc 13 §5); flowers and darkness are checked on the tiles around it. All of it is evaluated when input is loaded.
- **Mode switches:** the same inputs give a different recipe in a different **neighbour state**: an Alembic dissolves *Cold* and distills *Heated* (fed by a kindled Athanor or a Boiler in its block). Only power and heat make up neighbour states, and every recipe names the states it runs in, so a layout always guarantees one output (Charles's uniqueness rule, doc 13 §1a).
- **No modifier blocks** (final): neighbours are other apparatus, never decorations. There is no Salt Lamp, Bellows or Cooling Coil: Sal Fixum as a catalyst, the Lightning Coil's overclock and Coagulation recipes do those jobs, and the room (Lab tier, Familiar, hearths, alcoves) and range-2 conditions (flowers, darkness) give Bonus effects (doc 13 §1a, doc 18 §2b).
- **Shared resources:** one Boiler powers up to N machines in its block with Vapor, nearest first (a Factorio-style ratio).
- **Cost, cycles and area:** compact arrangements are slower or lower-yield; sprawling ones are faster but use more tiles (doc 06 counts tiles).
- **Readability:** hover tooltips; codex pages list known neighbour effects, with "?" until discovered.
- **Implementation:** the one C# resolver behind `OutputMethod` (doc 13 §6), reading neighbour states and conditions from data.

### Automation stance
**Automate is required** (doc 01), and it is the only thing that moves items on its own. Every apparatus can still be loaded and emptied by hand; Automate feeds a machine once a process drawn on the Alchemy Bench gives it a task (doc 13 §6a, §7). **Automation is heavily encouraged after the first tier of recipes:** Spring is hand work and discovery, and from Summer Tobin's engineered lines make automating discovered Tier 1 recipes the natural next step (doc 02).

| Kind | Automate loads inputs (for its tasks)? | Automate collects output? | Player action needed |
|---|---|---|---|
| Engineered apparatus ⚙︎ | yes | yes | none |
| Minor arcane apparatus ✦ | yes | yes | none (conditions still matter) |
| Ritual altars ✦ | **yes (staging)** | yes, after the ritual completes | **trigger the ritual by hand** |
| Ritual Circle (grand rituals) | yes (staging) | yes, after completion | trigger by hand |
| **Hand-made-only recipes** (gifts, quest items, capstones) | **no, not even staging** | no | the player loads, crafts or performs the ritual by hand |

There is **no attunement decay** in this model; the manual trigger replaces it.

**Hand-made only (doc 01):** gifts, quest items and capstones are always hand-made, by crafting recipe or, preferably, by ritual. Such recipes carry a hand-made-only flag: machines refuse them from Automate, no process can make them a task, and they never run unattended. **Decided:** Automate can't even *stage* materials for these rituals. Capstone rituals are manual from loading to trigger, to keep their gravitas.

**Discovery gate (all kinds):** automation can't make discoveries and requires them. Every recipe is discovered at the Alchemy Bench, and a machine only accepts inputs, by hand or from Automate, for recipes the farm has discovered (doc 07).

#### Staged rituals
1. **Staging:** an altar accepts inputs and catalysts until its recipe is complete, then shows a *ready* glow. A Lab HUD notice says "Conjunction Altar is staged" (GMCM toggle).
2. **Triggering:** the player interacts with the staged altar. If conditions are wrong, it says why and what would help (approachability pillar), and the materials stay staged.
3. **Execution:** a **short animation** with the in-game clock frozen while it plays (a few seconds: circle lights, catalysts consumed, colour-stage shimmer), then processing runs as normal and Automate can collect the output.
4. **Mini-game (2.0):** 1.0 ships with the animation only. A mini-game version of ritual execution is on the 2.0 list.

Why this works: Automate does the logistics (pillar 1's "mechanical" half), while the moment of transformation stays a hands-on, memorable act (the "magical" half). Scaling altars means more manual triggers, which is the natural brake on wonder at scale, as Tobin would note.

**Time budget:** a heavily invested mid-game player spends about a quarter of the day on alchemy (doc 02). Hand triggers, hand unloading of discoveries and hand-made crafting all count against that, so the Mystic perk that triggers nearby staged altars together (doc 05) and a clear "staged" HUD are what keep a large ritual setup inside it.

### The Mystic garden: flower-fed Bonus
Inspired thematically by Botania; **none of its names are reused** (doc 01).
- The Athanor, Hermetic Vessel and Retort draw a **Bonus** from **flowers planted within range 2** (an adjacency Bonus condition, doc 13 §1a; no new machine), so part of the Mystic branch lives in the garden. A flower-fed Prime trickle with no input is `[2.0]` (doc 13).
- Different flowers feed different Primes or effects (e.g. sunflowers → Ignis/Sulphur, blue jazz → Aqua/Aer, fairy roses → Aether trace), using context tags so modded flowers work too.
- Flowers are consumed or wilt slowly while feeding, so it's a real crop, not decoration.
- This is the guiding star in action: growing flowers in bulk becomes worthwhile.

### Gloam Lanterns and the dark arts
A **Gloam Lantern** collects **Shades**, the currency of the dark arts (names chosen by Charles). Inspired by Graveyard Keeper.
- A lantern carried in the **main inventory** (not the Reagent Satchel, so it costs a real slot) fills as monsters die near the player. No new monster drops (doc 03b).
- Several lanterns split each kill's Shades with diminishing returns: *per lantern = 0.75^log₂(n)*. One lantern gets 1.0, two get 0.75 each, three ≈0.63 each, four ≈0.56 each.
- Base capacity is fixed; higher-quality lanterns unlocked later hold more.
- Shades fuel **higher-intensity dark magic and alchemy**: the Witch's rituals, higher-tier dark twins (Tenebrae, Mors, Perditio), and Hermetic Vessel or altar catalysts (doc 13). The charge is spent, the lantern kept.
- Some potions add a % bonus to Shades gathered.
- Multiplayer: lanterns fill from deaths near their carrier, whoever got the kill.

### Late-game blended machines
Some late-game apparatus deliberately **blend the two disciplines**, looking and behaving partly engineered and partly arcane (clockwork that shimmers, an altar with gauges). They symbolize approaching the ideal harmony of the two, and fit the Great Work's ending. Undecided: which apparatus these are, designed with the capstones, see [Q18](../plan.md#q18).

### Blocks and processes (1.0)
An **Alchemy Bench** and the machines and chests joined to it (touching, diagonals included, or linked by Automate's connector paths) form a **block** (doc 13 §7).
- The Bench's canvas shows the block's equipment, so building a machine into the block is how new reactions reach the Bench (doc 07).
- On the Bench the player **draws processes**: chest, machine, machine, chest. Each machine on a process gets that step's recipe as a **task**, and takes nothing from Automate without one (doc 13 §6a).
- **Automate does all the moving.** Machines pull their tasks' inputs from the block's chests and put their outputs back there, where the next task picks them up. There is no machine-to-machine transfer of our own.
- Staged ritual altars accept staging from a task but still need a hand trigger.
- **Why:** logistics of our own beside Automate would be clunky and would fight its model, which already joins machines and chests into groups, so ValleyOpus builds on Automate instead of competing with it.

### Arcane logistics (2.0; taught by Hesper)
Long-range, low-bandwidth magical transport (paired sympathetic vessels; aether conduits between ley nodes) versus Automate's short-range, high-bandwidth chests and conveyors. **Moved to 2.0**; Automate and the Bench's processes cover 1.0.

### Vanilla machines
We **append** rules to vanilla machines (e.g. the Furnace accepts Metallum; the Keg accepts Vitae for Aqua Vitae) and never overwrite them.

### Late-game scale (doc 01)
A setup producing every endgame item **spreads across several T3 Labs**. One T3 Lab of each specialization (one per Familiar, four in all) must be more than enough room for a setup for every item in the mod. Doc 13's footprints and adjacency layouts are checked against that target.

## Technical

### Blocks and Automate
- ValleyOpus ships no item-moving code of its own. Automate's own generic handler loads and empties our apparatus (D25, doc 13 §6.3), and our staging layer accepts only discovered recipes among a machine's tasks.
- A later logistics system (arcane logistics, 2.0) works within the same staging rules.
