# 01 · Vision & Pillars

Sources: the startup context transcript, Charles's answers, and [research](../research/comparators-and-concepts.md).

## Vision
ValleyOpus brings **alchemy and automation** to Stardew Valley in a way that feels native to the valley: mechanical ingenuity and Hermetic magic are two different ways of working the world, and the interesting choices happen where they meet. It should feel like *wonder you can industrialize, a little, at a price*, never "a medieval sweatshop simulator" (the Alchemy Factory warning).

## Core principle: internal consistency (Charles, 2026-10-14)
**Internal consistency is critical.** Naming schemes, elemental affinities, machine behaviour, UI patterns and every other established pattern must hold across the whole mod. **Deviations from an established pattern must be intentional and carefully thought out**, and each one is written down with its reason in the doc that makes it. Before adding anything new, check it against the patterns already set: how similar things are named, which Prime they align with, how comparable machines load, run, chain and report.

## Design pillars (agreed)
1. **Mechanical and magical are separate axes, not tiers.** Mechanical is reliable, bulk and automatable: Tobin's engineered lines. Arcane is conditional (day, weather, season, ritual), reaches higher quality or unique results, and resists full automation: Oriel's grand rituals and dramatic single batches.
2. **Everything decomposes.** Any item from any mod breaks down into the eight Primes by its context tags. That's both the fantasy and the compatibility engine.
3. **Sidegrades over upgrades.** New apparatus open different routes (Satisfactory alternates), not faster copies of old ones. Tradeoffs span several axes (Opus Magnum's cost, cycles and area).
4. **Discovery over shopping.** Players learn and unlock by **experimenting** (Zaikin, Wizardry's Analyze). Each discovery is celebrated with an animation, popup or toast, and recorded in a shared farm codex. **Automation never makes discoveries and requires them in order to function** (doc 07).

## Player-experience pillars (Charles; may grow)
1. **Reasons from outside the mod.** Outputs matter to the rest of the game: food, buffs, money, tools, fertilizer, combat aids.
2. **Don't invalidate other content.** Alchemy can earn money, but not eclipse kegs, jars and dehydrators (see doc 06 for the caps).
3. **Approachability.** Failure is gentle (residue, not ruin). Hints are sprinkled through flavour text, letters, NPCs and in-world objects to point at the next milestone. **Any mandatory animation that stops the player acting freezes the in-game clock**, so celebrations never eat daylight (doc 07 covers multiplayer).

## Lore & Worldbuilding pillar (Charles)
1. **No real-world names in the mod**: no real people, texts or places, and no names borrowed from other media (characters, creatures, items, coined terms). Real sources live in the research files as inspiration only; in-mod things get our own names. Generic alchemical terms (salamander, ouroboros, alembic, Caput Mortuum) are fine.
2. **References are flavour text only.** A nod to pop culture or a real historical figure (e.g. Flamel) may appear in item descriptions, codex lore or readables, never in in-game dialogue and never as an explicit character reference.
3. **Lore must feel native to the valley**: unattributed sayings (the Fourfold Saying), in-world texts (the Verdant Tablet, the Silent Pages) and the cast's own histories. Inspiration: [research/inspiration-lore-and-npcs.md](../research/inspiration-lore-and-npcs.md).

## Guiding star (Charles)
**Boost underwhelming base-game activities and items.** The model is flowers: without the mod, growing them in bulk is suboptimal (honey boosts, the odd gift), but flowers planted beside arcane apparatus give them a Bonus (doc 13 §4) that makes it worthwhile. Look for the same opportunity with other cheap, plentiful, under-used things (fiber, sap, common forage, trash, monster loot, moss) in the balance sweep.

## Inventory rule (Charles)
Inventory space is precious. Few new monster drops or mine finds, and a Reagent Satchel by default (doc 03b). *(2026-10-14: restraint applies only to items that drop in adventure areas such as the mines; there's no overall item cap.)*

## Balance rules
- **No single-source bottlenecks.** Every Prime has at least 3 independent sources across activities (Ignis must not mean "only spicy crops").
- **A mix of quick wins and long goals.** No sharp pain points.
- **Only moderate departures from typical Stardew priorities.** The mod rewards what players already do, but provides reasons to do things that would be underwhelming in the base game.

## Compatibility stance
- Tag-first inputs and flavored outputs, so most content mods work on day one.
- Append to vanilla data, never overwrite it.
- Must work without Walk of Life. Under WoL resets, every combination of our professions must coexist safely.
- Other Stardew alchemy mods (Alchemy of the Valley, Alchemistry, Alchemist's Valley): **distinct IDs, no planned compatibility**. Players choose one or the other. Overlapping display names are acceptable.
- Multiplayer-safe code, but a solo player can experience everything.

## Non-goals for 1.0
- Potion Craft-style brew map (planned for 2.0).
- Prestige / "Ultimate Mastery" perks (2.0).
- Arcane logistics (2.0); 1.0 has directional chaining instead (doc 04).
- Tool and weapon forging (2.0).
- Final art (placeholders until before the 1.0 publish).
