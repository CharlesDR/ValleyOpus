# ValleyOpus Design Docs

An alchemy and automation expansion for Stardew Valley. Start with the [docs index](../README.md), which names the source of truth and what to read for each kind of task. Decisions and earlier versions of these docs are in the archive: the [decision log](../archive/decisions.md) and the [changelog](../archive/changelog.md). **Every open question is in the [plan](../plan.md#open-questions).**

Each doc has a **Product** part (what a player would notice) and a **Technical** part (how it is built), keeping its section numbers. Open points are marked "Undecided: …, see Qn" and the question lives in the plan. Each subject has one owning doc; other docs summarize and link to it. Where an older summary and the owning doc differ, the owning doc wins. Doc 00 (the design path to the architecture gate) is finished and retired; its decisions are in the decision log, written "doc 00 S1" and so on. Docs 10 (roadmap) and 22 (execution plan) are retired too, and retired numbers are never reused: what is built is in [Status](../status.md), what comes next is in the [plan](../plan.md), and how a build is released is in the repo [README](../../README.md#how-work-is-released). Doc numbers 19 (capstones), 20 (content script) and 21 (art and audio list) are reserved for later docs.

| Doc | Topic |
|---|---|
| [01 Vision & Pillars](01-vision-and-pillars.md) | the opening: purpose, principles, out of scope, releases (1.0 vs 2.0), glossary |
| [02 Progression & Unlocks](02-progression-and-unlocks.md) | soft start, pacing targets, the Year 1 curve, the finished state, capstone direction |
| [03 Essences & Decomposition](03-essences-and-decomposition.md) | the eight Primes, decomposition model, source-diversity rule |
| [03a Substances Catalog](03a-substances-catalog.md) | the 36-cell Tier 1 grid, dark twins, Tier 2/3, colour stages, residue |
| [03b Item Budget & Inventory](03b-item-budget-and-inventory.md) | few adventure-area drops (the only item restraint), substance classes, Reagent Satchel, item census |
| [04 Machines, Rituals & Automation](04-machines-and-automation.md) | the philosophy: engineered lines vs grand rituals, automation classes, staged rituals, ley nodes, Gloam Lanterns, blocks and processes (the machine list is doc 13) |
| [05 Skill & Professions](05-skill-and-professions.md) | the Alchemy skill, Mechanist/Mystic tree, combination-safety rules |
| [06 Economy & Balance](06-economy-and-balance.md) | per-tile and per-ingredient metrics, the 150% cap, balance sweep |
| [07 Discovery & Codex](07-discovery-and-codex.md) | experimentation, celebrations, hints, shared codex |
| [08 Narrative & NPCs](08-narrative-and-npcs.md) | the derelict workshop, story arc, Wizard and Witch guidelines |
| [08a Cast](08a-cast.md) | the approved cast, with names and genders |
| [09 Technical Architecture](09-technical-architecture.md) | the technical hub and the supported-versions register (§15): projects and packs, engine and adapter modules, the data pipeline, state and sync, runtime events, integrations, framework choices, the first-build spikes and Harmony patches |
| [11 First Playable Slice](11-first-playable-slice.md) | Spring Y1 end to end: the finish line, the first evening, the Spring loop, edges and failure states; build tooling and testing (build 1's scope is in the [plan](../plan.md#build-1-scope)) |
| [12 Recipe & Process Model](12-recipe-and-process-model.md) | the keystone: Primes, substances, recipes, conditions, quality, residue, discovery keys, pack format |
| [13 Apparatus Catalog](13-apparatus-catalog.md) | the 14 machines, behaviour classes, power and heat, the resolver behind `OutputMethod`, tasks, blocks and processes, the four-Lab check |
| [14 Unlock Map & Workshop Bundles](14-unlock-map-and-workshop-bundles.md) | what opens when: workshop rooms and bundles, NPC arrivals, base-game gates on both routes, Aether pacing |
| [15 Products & Outside Uses](15-products-and-outside-uses.md) | product families, the effect system, fertilizers, combat items, prices and buyers, gifts, Smaltum |
| [15a Infusion Catalogue](15a-infusion-catalogue.md) | what each Tier 1 and Tier 2 Element does as a potion, an elixir and a coating, and the strength bands by tier |
| [16 UX & Interface](16-ux-and-interface.md) | every screen and indicator: the interaction model, the Alchemy Bench and its Transmute, Infuse and Processes tabs, Satchel and picker, machine tooltips, the block overlay, the codex, celebrations, Finch's shop, GMCM options, controller and split-screen, the quarter-day hand-action budget |
| [17 Multiplayer, Saves & Compatibility](17-multiplayer-saves-and-compatibility.md) | every piece of state and who owns it, multiplayer sync, Satchel storage, the save schema and migration, uninstall, map touchpoints, the test matrix |
| [18 Laboratory & Familiars](18-laboratory-and-familiars.md) | the three Lab tiers, costs and bonuses, nested floorplans with hearths and dark alcoves, the space check, the four Familiars and their bonding |
