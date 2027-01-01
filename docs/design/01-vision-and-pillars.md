# 01 · Vision & Pillars

Research: [comparators and concepts](../research/comparators-and-concepts.md).

This doc opens the design. It says what ValleyOpus is for, the principles that settle trade-offs, what is out of scope, what each release holds, and the names used everywhere else.

## Product

### Purpose
ValleyOpus brings **alchemy and automation** to Stardew Valley in a way that feels native to the valley: mechanical ingenuity and Hermetic magic are two different ways of working the world, and the interesting choices happen where they meet. It should feel like *wonder you can industrialize, a little, at a price*, never "a medieval sweatshop simulator" (the Alchemy Factory warning).

**Who it's for.** Both cozy players and factory builders. Unlocking every secret takes dedication: diligent pursuit is needed to unlock everything, and automation is encouraged after the first tier of recipes. High complexity is fine, because hints in flavour text, letters, NPCs and the codex make everything reachable in-game, though optimization-minded players will likely still want a spreadsheet or wiki. After a big day of alchemy the player feels accomplished, and often clever for having worked out a tricky solution: **feeling clever is the goal**. Pace is set in doc 02.

**What success looks like.** 1.0 is technically polished, with satisfying gameplay loops and a fun experience. It is maintained after release: game updates, bug fixes, new content and translations.

### Principles
When two goals pull against each other, the earlier principle wins:
1. **Compatibility:** saves and other mods never break (Compatibility stance, below).
2. **Don't invalidate other content** (player-experience pillar 2).
3. **Internal consistency.**
4. **Approachability** (player-experience pillar 3).
5. **The four design pillars.**
6. **Lore and worldbuilding.**
7. **The guiding star.**
8. **The inventory and balance rules.**

#### Compatibility stance
- **Vanilla first, then widely used frameworks.** Where the base game or a widely used framework (such as SpaceCore or Content Patcher) already has a system, ValleyOpus uses it instead of its own, so other mods that change that system (a friendship-gain tweak, say) also change our content (doc 09 §1a).
- Tag-first inputs and flavored outputs, so most content mods work on day one.
- Append to vanilla data, never overwrite it.
- Must work without Walk of Life. Under WoL resets, every combination of our professions must coexist safely.
- Other Stardew alchemy mods (Alchemy of the Valley, Alchemistry, Alchemist's Valley): **distinct IDs, no planned compatibility**. Players choose one or the other. Overlapping display names are acceptable.
- **Automate is required.** It is the only thing that moves items on its own, and ValleyOpus designs its processes around Automate's groups of machines and chests instead of adding logistics of its own (doc 13 §7).
- Multiplayer-safe code, but a solo player can experience everything.

#### Player-experience pillars
1. **Reasons from outside the mod.** Outputs matter to the rest of the game: food, buffs, money, tools, fertilizer, combat aids.
2. **Don't invalidate other content.** Alchemy can earn money, but not eclipse kegs, jars and dehydrators (see doc 06 for the caps).
3. **Approachability.** Failure is gentle (residue, not ruin). Hints are sprinkled through flavour text, letters, NPCs and in-world objects to point at the next milestone. **Any mandatory animation that stops the player acting freezes the in-game clock**, so celebrations never eat daylight (doc 07 covers multiplayer).

#### Internal consistency
**Internal consistency is critical.** Naming schemes, elemental affinities, machine behaviour, UI patterns and every other established pattern must hold across the whole mod. **Deviations from an established pattern must be intentional and carefully thought out**, and each one is written down with its reason in the doc that makes it. Before adding anything new, check it against the patterns already set: how similar things are named, which Prime they align with, how comparable machines load, run, chain and report.

#### Design pillars
1. **Mechanical and magical are separate axes, not tiers.** Mechanical is reliable, bulk and automatable: Tobin's engineered lines. Arcane is conditional (day, weather, season, ritual), reaches higher quality or unique results, and resists full automation: Oriel's grand rituals and dramatic single batches.
2. **Everything decomposes.** Any item from any mod breaks down into the eight Primes by its context tags. That's both the fantasy and the compatibility engine.
3. **Sidegrades over upgrades.** New apparatus open different routes (Satisfactory alternates), not faster copies of old ones. Tradeoffs span several axes (Opus Magnum's cost, cycles and area).
4. **Discovery over shopping.** Players learn and unlock by **experimenting** (Zaikin, Wizardry's Analyze). Each discovery is celebrated with an animation, popup or toast, and recorded in a shared farm codex. **Automation never makes discoveries and requires them in order to function** (doc 07). Elements are discovered at the Bench and each brings its vial; rituals are learned at Alchemy level-ups; the recipes that turn Elements into food, gear and other products come from vanilla's recipe sources (doc 14 §1).

#### Lore & Worldbuilding pillar
1. **No real-world names in the mod**: no real people, texts or places, and no names borrowed from other media (characters, creatures, items, coined terms). Real sources live in the research files as inspiration only; in-mod things get our own names. Generic alchemical terms (salamander, ouroboros, alembic, Caput Mortuum) are fine.
2. **References are flavour text only.** A nod to pop culture or a real historical figure (e.g. Flamel) may appear in item descriptions, codex lore or readables, never in in-game dialogue and never as an explicit character reference.
3. **Lore must feel native to the valley**: unattributed sayings (the Fourfold Saying), in-world texts (the Verdant Tablet, the Silent Pages) and the cast's own histories. Inspiration: [research/inspiration-lore-and-npcs.md](../research/inspiration-lore-and-npcs.md).

#### Guiding star
**Boost underwhelming base-game activities and items.** The model is flowers: without the mod, growing them in bulk is suboptimal (honey boosts, the odd gift), but flowers planted beside arcane apparatus give them a Bonus (doc 04, the Mystic garden) that makes it worthwhile. Other cheap, plentiful, under-used things (fiber, sap, common forage, trash, monster loot, moss) get the same treatment wherever the balance sweep (doc 06) finds an opening.

#### Inventory rule
Inventory space is precious. Few new monster drops or mine finds, and a Reagent Satchel by default (doc 03b). Restraint applies only to items that drop in adventure areas such as the mines; there's no overall item cap. Undecided: whether the mine-drop restraint relaxes in mid-game, see [Q21](../plan.md#q21).

#### Balance rules
- **No single-source bottlenecks.** Every Prime has at least 3 independent sources across activities (Ignis must not mean "only spicy crops").
- **A mix of quick wins and long goals.** No sharp pain points.
- **Only moderate departures from typical Stardew priorities.** The mod rewards what players already do, but provides reasons to do things that would be underwhelming in the base game.

### Out of scope
- **Living transmutation of animals or people**, in any release (doc 08). Animal infusions change how a farm animal lives or what it gives, never what it is (doc 15 §7a).
- **Immortality as a mechanic**: it is lore only (doc 08).
- **Compatibility with other Stardew alchemy mods** (above).
- **Android** as a 1.0 target (doc 09 §15).
- Everything marked ✗ for 1.0 under Releases waits for 2.0.

### Releases
| | 1.0 | 2.0 |
|---|---|---|
| Primes, decomposition, Tier 1–3 substances | ✓ | expansions |
| Engineered and arcane apparatus, **adjacency**, **grand rituals**, staged altars (animation) | ✓ | **ritual mini-game** |
| Ley nodes and Ley Taps | ✓ | |
| Skill with L5/L10 professions (vanilla-speed curve) | ✓ | **prestige / Ultimate Mastery** perks |
| Laboratory, 3 tiers by interior size, Familiars specialize T3 Labs (max 4; doc 18) | ✓ | more specializations |
| Derelict workshop, storyline, cast of 11 + Familiars (doc 08a) | ✓ | more arcs |
| Shared codex and discovery celebrations | ✓ | |
| Content Patcher extensibility (Primes, substances, apparatus, recipes) | ✓ | |
| Vanilla and SVE villagers integrated (dialogue, gift tastes, events) | ✓ | |
| Mod tie-ins | SVE, Alecto the Witch, Ridgeside Village, East Scarp | others, by Nexus ranking |
| Plant transmutation (seeds, the Radicula) | Undecided: which ship, see [Q29](../plan.md#q29) | |
| Ending | a definitive finished state (the Great Work) | an endless long tail |
| Reagent Satchel (item restraint for adventure-area drops only) | ✓ | maybe an Essence Reservoir |
| The Alchemy Bench: discovery, blocks and drawn processes | ✓ | |
| Arcane logistics | ✗ | ✓ |
| Tool and weapon forging (Orichalcum) | ✗ | ✓ |
| Potion Craft-style **brew map** | ✗ | ✓ (needs more design before it's scoped) |
| Other 2.0 additions | | content-pack professions; Lookup Anything recipe rules; flower-fed trickles; more blended late-game machines, designed with the capstones; tie-in Familiars and Familiar heart perks; custom-effect bombs and brew-map potions; forging uses of Orichalcum, Electrum and Magma; integration packs beyond the four tie-ins; Table recipes with four or more inputs |
| Commissioned art | all of it, every item icon and the Element icons included, before the 1.0 publish; open-license art is placeholder only | |

**1.0 is a public beta**, released after a lot of polish. It ships as version 1.0.0, marked beta on Nexus. Until the commissioned art arrives, builds use placeholders.

### Glossary
One name per concept. The recipe model's terms (Prime, substance, product, operation, apparatus kind, recipe, condition) are defined in doc 12 §1; this list covers the rest.

| Term | Meaning |
|---|---|
| **Element** | a Prime, a substance, or anything derived from them at any depth (doc 03a) |
| **Apparatus** | any ValleyOpus machine the player places (doc 13) |
| **Engineered ⚙︎ / arcane ✦** | the two disciplines of design pillar 1: Tobin's mechanical lines and Oriel's magic |
| **Adjacency** | what changes what an apparatus makes: power and heat from its block, and conditions around it such as flowers and darkness (doc 13 §1) |
| **Bonus** | a quality or yield gain from a met condition, never a different output (doc 12 §4) |
| **Residue** | Caput Mortuum, what a failed or reducing process leaves (doc 12 §8) |
| **Grand ritual / staged altar** | an arcane batch set up at an altar or circle and triggered by hand (doc 04) |
| **Alchemy Bench (the Bench)** | where Elements are combined and every recipe is discovered, and where processes are drawn for its block (doc 07, doc 16 §3) |
| **Block** | a Bench plus the machines and chests joined to it by touching, diagonals included, or by Automate's connector paths (doc 13 §7) |
| **Process / task** | a line drawn on the Bench from a chest through machines to a chest; each machine on it gets its step's recipe as a task, which is all Automate will feed it (doc 13 §6a) |
| **Codex** | the farm's shared record of discoveries and hints (doc 07) |
| **Reagent Satchel** | the bag that carries Primes and reagents (doc 03b, doc 16 §4) |
| **Workshop** | the derelict workshop in a basement under the Community Center, entered from behind it and restored room by room (docs 08, 14) |
| **Laboratory (Lab)** | the farm building where large setups run, in three tiers (doc 18) |
| **Familiar** | an elemental spirit that specializes a T3 Lab (doc 18) |
| **Ley node / Ley Tap** | a place where Primes rise from the land, and the apparatus that draws them (doc 04) |
| **Base quality** | the in-game name for the lowest quality; the stage names Nigredo to Rubedo are internal only (doc 16 §2) |
| **Build 1** | the first playable slice of doc 11: Spring Y1 end to end, walked through its finish line; it ships as `0.1.0` |
| **Batch** | one unit of build work Charles releases with one yes; it ends in one PR (two when review size calls for it) and one test build |
| **Test build** | one zip Charles installs and plays from `TESTING.md`, holding the C# mod and `[CP] ValleyOpus`, made on his PC after compiling; named `0.1.0-alpha.N`, and each is a git tag on `main`. Trial builds are named `1.0.0-sos.N` and stay on their own branch |
| **Milestone** | the state a batch reaches, stated as what Charles can do in game at the end of it |
