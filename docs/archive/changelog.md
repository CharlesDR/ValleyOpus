# Changelog

Version notes for the design docs, finished work and retired docs. Git history and the merged PRs hold every earlier version in full.

## 2026-12-24 · Docs migration, part 2: two layers and open questions

- Each doc's "Decisions locked" list moved to the [decision log](decisions.md), after the four rules found only there were written into their sections: the skill's SpaceCore ID (doc 05), supported versions and dependencies (doc 09 §15), recipe inputs of any length (doc 12 §3) and drinks over food (doc 15 §2). Doc 01's guiding answers, doc 03b's carrying options and doc 08a's gender and trope notes moved there too.
- Dated and attributed tags stripped from the design text (docs 01–09, 12–18).
- Every doc split into Product and Technical parts with its section numbers kept; doc 09 is all Technical.
- Doc 01 rebuilt as the opening: purpose, principles, out of scope, releases (from doc 10's version scope) and a glossary.
- [plan.md](../plan.md) created with open questions Q1–Q39 (Charles answered Q1, the order of the principles, in the same PR), from the per-doc and doc 10 open-question lists and from the rows marked candidate, proposal or default; each hole is marked in place as "Undecided: …, see Qn". Doc 10 keeps only Charles's action items and upcoming tasks; its open questions and version scope moved out.
- Doc 09 §15 became the supported-versions register.
- History sentences taken out of the design text, as written:
  - 03: "Two v0.2 additions widen sources without adding items."
  - 05 §4, "Changes from v0.5, and why": Engineer's second perk was "Automate groups with ≥4 machines make less residue" (Charles chose fuel saving over a bonus-output chance); Artificer's altar perk read "altars staged by Automate"; Theurgist read "⚙︎-made inputs"; Hermeticist read "the planet's day or matching weather", and the grand-ritual batch bonus moved there from Mystic.
  - 07, version note under the title: "v0.7: retrofitted to the doc 00 template; adopts doc 12's discovery keys and Charles's "a Table discovery unlocks only that recipe" rule; adds the discovery path for recipes the Table can't make, power and heat at the Table, and the codex data shape. v0.6: the target player and complexity ceiling, "feeling clever" as a design goal, the pace of discovery and hand-made-only entries (doc 01). v0.5: Experiment Table input counts (doc 00, R2). v0.4 applies Charles's verdicts on the discovery research."
  - 14 §3: "Checked against §2 and §4, the v0.3 list broke this twice, now fixed: the Sanctum asked for Electrum, which needs Argentum from the Quarry Crucible (a bridge-gated specialist), and the Undercroft asked for Mors and Venenum, the dark twins the Witch teaches only once the Undercroft is restored."
  - 15 §9: "Smaltum: confirmed. Doc 03a v0.8 asked this doc to confirm Smaltum (Caput Mortuum + Calx) or cut it. Kept, because it now has two outside uses that cost no C#"
  - 15 §9: "(the catalyst ideas in v0.1 of this doc)"
  - 03a: "*(The v0.2 "Rust Slimes" idea, feeding residue to a Slime Hutch, is dropped: it would transmute a living creature, which the plants-only rule forbids.)*" (also in the decision log)

## 2026-12-24 · Docs migration, part 1: history out

- Each doc's status line and change log moved here (below). Decisions locked lists move in part 2, when each doc is read in full and any rule found only there goes into its section first. Doc 00 retired: its finished path to the architecture gate is below, and its decisions are in the [decision log](decisions.md). Doc 10's answer and confirmed-default sections moved to the decision log.
- PR #27 (docs cleanup sweep 2026-11-18) merged first. Stale copies in the project files (design/, four research duplicates, two merged review drafts) deleted; every one is in git history.

## Finished: the design path to the architecture gate (doc 00, 2026-10-13 to 2026-10-19)

The gate passed when doc 09 v1.0 merged as PR #19 on 2026-10-19. Doc 00 as it last stood:

### The governing rule
Architecture needs the **shape** of every system, not its **content**. Shape means what kinds of things exist, the rules connecting them, and which of them need C# rather than Content Patcher data. Content means names, numbers, dialogue, art and exact recipes. Content can be filled in during execution as long as it is data-driven, so it never blocks architecture. Rework comes from changing shape late, so the path front-loads shape decisions and pushes content behind the gate.

A doc is **ready for architecture** when every section of the template below is filled, its "Open questions" list has no item tagged `[blocks-arch]`, and it contradicts no other ready doc. **Internal consistency is a core principle (doc 01):** each doc also checks that its names, elemental affinities and machine behaviours follow the established patterns, and records any deliberate deviation with its reason.

---

### Part 1 · Template for every design doc

New docs use this skeleton. Existing docs (01–09) get retrofitted with the missing sections when they come up on the path, not all at once.

```markdown
# NN · Title

Status: **DRAFT vX.Y** (date) · Readiness: not ready | ready for architecture | content complete
Depends on: [docs] · Feeds: [docs]

## Purpose
One paragraph: what player experience this system delivers and which pillars it serves (doc 01).

## Decisions locked
Bullets, each dated and attributed (Charles / default confirmed). Nothing here is reopened without a change-log entry.

## Player-facing spec
What the player sees and does: the loop, the unlock moment, the failure state, the UI touchpoints.

## Rules & systems
The mechanics as rules: inputs, outputs, conditions, interactions with other systems, edge cases (multiplayer, Joja route, SVE, Automate, Walk of Life).

## Data shape
The tables or records this system needs, with their fields (not their rows). Mark each as CP data or C# state, and note save-data and multiplayer ownership.

## Content inventory
The rows: items, machines, recipes, events, NPC lines. Counts and placeholders are fine before the gate. Every new item has a stated purpose, and adventure-area drops follow the restraint rule in doc 03b.

## Tech hooks
Vanilla or framework features used (Data/Machines, GSQs, SpaceCore, Automate), what needs custom C#, known risks, and 1.7 migration notes.

## Balance hooks
Which doc 06 metrics apply, and which numbers are placeholders to tune in the sweep.

## Open questions
Each tagged `[blocks-arch]`, `[blocks-content]` or `[2.0]`, with an owner.

## Change log
- **vX.Y (date):** what changed and why.
```

---

### Part 2 · Doc inventory and gaps

State as of the 2026-10-28 docs cleanup sweep. Each doc's own status line is authoritative; open items for every doc are collected in [doc 10](../plan.md#open-questions).

| # | Doc | State (2026-10-21) | What's still missing before the gate |
|---|---|---|---|
| 01 | Vision & Pillars | v0.8 | nothing; the reference all other docs check against |
| 02 | Progression & Unlocks | v0.7a, the narrative of the Year 1 curve | nothing; the unlock map is doc 14 and the Lab is doc 18 |
| 03 | Essences & Decomposition | v0.4b, data shape done | nothing |
| 03a | Substances Catalog | v0.11a, apparatus column done | nothing; recipe rows are content |
| 03b | Items & Inventory | v0.10 (sort key settled by spike S11) | the census refreshed once doc 11's rows land |
| 04 | Machines & Automation | v0.8a, philosophy only | nothing; the machine list is doc 13 |
| 05 | Skill & Professions | v0.7a, ready | nothing |
| 06 | Economy & Balance | v0.6 | policy is done; numbers come from the sweep (execution) |
| 07 | Discovery & Codex | v0.9b, ready | nothing |
| 08 / 08a | Narrative & Cast | v0.6a / approved | only the hooks architecture needs (triggers, flags, locations); scripts come later |
| 09 | Technical Architecture | v1.1a, the architecture plan (PRs #19 and #22 merged) | nothing; the gate is passed |
| 10 | Roadmap & Open Questions | v0.10j | nothing; it collects every open item |
| **11** | **First Playable Slice** | v0.2d, ready (PR #14 merged) | nothing |
| **12** | **Recipe & Process Model** | v0.5b, ready | nothing |
| **13** | **Apparatus Catalog** | v0.7b, ready | nothing |
| **14** | **Unlock Map & Workshop Bundles** | v0.6a, ready | nothing |
| **15** | **Products & Outside Uses** | v0.8a, ready | nothing |
| **16** | **UX & Interface** | v0.2, ready (PR #17 merged; defaults D15–D19 confirmed) | nothing |
| **17** | **Multiplayer, Saves & Compatibility** | v0.2a, ready (PR #16 merged) | nothing |
| **18** | **Laboratory & Familiars** | v0.3c, ready | nothing |
| 19 | Capstones *(deferred)* | — | after progression is coherent; hook only |
| 20 | Content Script *(after gate)* | — | events, mail, dialogue, schedules; Charles rewrites the cutscene scripts himself (doc 10 action items) |
| 21 | Art & Audio List *(after gate)* | — | sprites, animations, sounds; placeholders until commissioned. All mod art is commissioned, every item icon and the Element icons included (Charles, 2026-10-21); the quote-ready needs list is in the project files (`review/art-commission-needs.xlsx`) until this doc is written |
| 22 | Execution Plan *(after gate)* | v0.4a, approved (PR #20 merged) | the batches to build 1 (B1 and B2 merged, B3 next), the sink-or-swim trials (`sos.3` is the latest), spike order, how to-do and backlog items join a batch |
---

### Part 3 · The critical path

Each phase only starts once the decisions it depends on are made. Inside a phase, docs can be written in parallel.

**Progress (2026-10-21):** Phases 0–4 are done and the architecture gate is passed (doc 09 v1.0 merged as PR #19). Execution follows [doc 22](../design/22-execution-plan.md): three build batches to build 1, the first playable slice, each released by Charles's yes under the build gate. B1 (PR #21) and B2 (PR #22) are merged; B3 is next. Sink-or-swim trial builds of the full 1.0 run beside them (doc 22 §3a).

```
Phase 0  Scope lock ─────────────► decisions S1–S5
              │
Phase 1  12 Recipe & Process Model (keystone) + 03/03a updated
              │
Phase 2  13 Apparatus Catalog ◄──► 07 Discovery (updated)
              │
Phase 3  15 Products ─► 14 Unlock Map ─► 05 Skill (updated) ─► 18 Laboratory ─► 11 Slice
              │
Phase 4  16 UX  ║  17 Multiplayer, Saves & Compat
              │
        ══ ARCHITECTURE GATE ══  → architecture plan (doc 09 rewritten), then execution planning
              │
After    19 Capstones · 20 Content Script · 21 Art List · sweep numbers
```

#### Phase 0 · Scope lock
**Why first:** each answer adds or removes whole C# subsystems. Changing them after the architecture exists is the most expensive kind of rework.
**Output:** decisions S1–S5 recorded in doc 10.

#### Phase 1 · Recipe & Process Model (doc 12)
**Why next:** every other system (machines, discovery, codex, automation gating, quality, economy, the sweep) reads or writes this model. It is the one doc whose shape, if wrong, forces rework everywhere.
**Covers:** what a Prime, substance and product are as data; how decomposition yields are computed; how a recipe is defined (inputs, apparatus class, conditions, output, quality stage rule, residue rule); how one recipe can have twin routes; how discovery state is keyed (per recipe, per pair tried, per condition variant); the per-farm secret recipe seed; how content packs add rows.
**Also:** doc 03a gets an "apparatus class" column, and doc 03 gets its data shape.

#### Phase 2 · Apparatus Catalog (doc 13) with Discovery (doc 07)
**Why together:** "discovery gates automation" ties each machine to recipe discovery state, so the two must agree on the same model from Phase 1.
**Covers:** the behaviour classes (plain Data/Machines, C# OutputMethod, staged ritual, multi-tile circle, Ley Tap, Experiment Table), and which machine falls in which class. The classes, not the individual machines, are what architecture needs.

#### Phase 3 · Products, Unlock Map, Skill, Slice
**Why here:** once the recipe and machine shapes are fixed, you can say what the player gets (15), how and when they get it (14), and how the skill paces it (05). Doc 11 then cuts a thin end-to-end slice from those three.
**Order inside:** 15 before 14, because unlocks are paced around the products players care about. **Doc 18 (Laboratory)** comes after 05 and before the slice: its floorplans need doc 13's machine footprints and adjacency rules, and the slice includes Lab T1 (Charles moved it before the gate on 2026-10-13).

#### Phase 4 · UX and Multiplayer/Saves/Compat
**Why last before the gate:** both are cross-cutting. They can only list every piece of state and every screen once the systems above have stopped moving. Doc 17 is where hidden architecture costs surface (sync, uninstall safety, SVE map edits).

#### The gate
Docs 01, 03, 03a, 03b, 04, 05, 07, 11–18 are "ready for architecture". Then doc 09 is rewritten as the architecture plan, followed by execution planning (milestones, build batches under the build gate).

#### New requirements from the guiding answers (doc 01, 2026-10-13)
- **Doc 12** must support content packs adding **Primes**, substances and recipes (the Tier 1 grid is derived from the Prime list), a **hand-made-only** flag, and condition counts that grow by tier.
- **Doc 13** checks footprints against the late-game target: every endgame setup fits in four T3 Labs with room to spare.
- **Doc 16** budgets hand actions so a heavily invested mid-game day stays near a quarter of the player's time.
- **Doc 17** adds Alecto the Witch, Ridgeside Village and East Scarp to the test matrix, plus a compatibility check for every visible world change and hidden area.
- **Doc 20** (after the gate) grows to cover every vanilla and SVE villager's alchemy dialogue, gift tastes and events.

#### What deliberately waits
Capstones, the cutscene and content script, the art list, and all balance numbers. Architecture reserves hooks for them: a capstone flag table, event triggers as data, and numbers in data files the sweep can rewrite.

---

## Build 1 progress as doc 10 last summarized it (2026-11-18)

Spring Y1 end to end: the intro cutscene, the first workshop room, decomposition, the Experiment Table, 4–6 apparatus (engineered and minor arcane), the codex and the Satchel. Specced in doc 11 (v0.2, merged as PR #14): six apparatus, a five-quest starter chain, four test configurations (chaining-only first, SVE from the first build), unit tests, logging and a testing guide. Built in three batches (doc 22): B1 merged as PR #21 and B2 as PR #22; B3, the workshop, waits for Charles's yes. Sink-or-swim trial builds of the full 1.0 run beside them (doc 22 §3a).

## Doc version notes (imported 2026-12-24)

Each doc's last status line and change log, as written.

### 00 · Design Critical Path to Architecture (retired 2026-12-24)

Status line: **DRAFT v0.5i** (2026-11-18). v0.5i: docs cleanup sweep: inventory versions for docs 11 and 18. v0.5h: docs cleanup sweep: the doc inventory shows the versions after the 2026-11-11 sweep. v0.5g: docs cleanup sweep: the S3 note on custom buildings follows spike S3 and doc 17 §6. v0.5f: docs cleanup sweep: the doc inventory and progress line show B1 and B2 merged. v0.5e: the architecture gate is passed (doc 09 v1.0 merged as PR #19); execution planning is doc 22. v0.5d: the architecture gate is under way (doc 09 v1.0 drafted). v0.5c: pre-gate cleanup sweep: Phase 4 is done and the doc inventory shows current versions. v0.5b: doc 17 drafted; the Satchel storage note points to it. v0.5: docs cleanup sweep: the doc inventory shows each doc's current state, the path shows progress, superseded S3 details are marked, and every open item now lives in doc 10. v0.4: Laboratory design (doc 18) moves before the architecture gate (Charles). v0.3: the guiding answers in doc 01 add requirements for docs 12, 13, 16 and 17 (below), and U2 widens to four tie-in mods. v0.2: Charles answered every Part 4 decision. This doc says which design docs must be "ready" before architecture planning starts, in what order, and which decisions Charles still owns along the way.

- **v0.5i (2026-11-18):** docs cleanup sweep: inventory versions for docs 11 and 18.
- **v0.5h (2026-11-11):** docs cleanup sweep: inventory versions for docs 07, 10, 12, 13, 14, 15 and 18.
- **v0.5g (2026-10-28):** docs cleanup sweep: the S3 cons note on custom buildings now gives spike S3's outcome (Labs stripped into save data on every save; contents return in chests on reinstall, doc 17 §6) instead of "they simply disappear"; inventory versions.
- **v0.5f (2026-10-21):** docs cleanup sweep: inventory versions, B1 and B2 merged, the doc 21 art scope (Charles, 2026-10-21); the v0.5e entry moved here from inside the Part 1 template, where it had landed by mistake.
- **v0.5e (2026-10-19):** gate passed; doc 22 (Execution Plan) added to the inventory and the progress line.
- **v0.5c (2026-10-19):** pre-gate cleanup sweep: Phase 4 marked done; the doc inventory's versions and states brought up to date.
- **v0.5 (2026-10-18):** docs cleanup sweep: doc inventory shows each doc's current state; progress line on the path; S3's Lab conversion and Satchel storage notes marked as superseded or open; P2's suspended cap and the wider Lab tiers noted; doc 00's own v0.3 and v0.4 change-log entries moved out of the template example.
- **v0.4 (2026-10-13):** doc 18 (Laboratory) moved before the gate, with Charles's size and floorplan direction.
- **v0.3 (2026-10-13):** requirements from Charles's guiding answers in doc 01; S5 done; U2 widened to four tie-in mods.
- **v0.2 (2026-10-13):** Charles's answers to Part 4 recorded, with the S3 pros and cons and the new Lab tier direction.
- **v0.1 (2026-10-13):** first draft: template, doc inventory, critical path and decision list.

### 01 · Vision & Pillars

Status line: **DRAFT v0.8** (2026-10-18). v0.8: the guiding star's flower example follows doc 13 (a flower Bonus on existing apparatus, not new machines). v0.7: internal consistency added as a core principle, and the inventory rule loosened to adventure-area drops only (Charles's full review). v0.6: Charles answered every guiding-area stub, and the other docs were revised to match (doc 10 lists the follow-up questions). v0.5: stub sections for guiding areas that still need Charles's direction (see "Open guiding areas"). v0.4: Lore & Worldbuilding pillar, the guiding star, the clock-freeze rule and the discovery gate on automation (Charles's feedback on the inspiration research).

### 02 · Progression & Unlocks

Status line: **DRAFT v0.7a** (2026-10-21). v0.7a: docs cleanup sweep: the soft start points to doc 14, which owns it. v0.7: the Laboratory section is cut to what this curve needs and points to doc 18, which owns the Lab (cleanup sweep). v0.6: the full unlock map and the workshop rooms now live in doc 14; island ley nodes yield Primes. v0.5: Lab size and floorplan direction, Lab design moved before the architecture gate, late-game gates and escalating conditions approved (Charles). v0.4: pacing targets, no calendar gates, escalating conditions, the 1.0 "finished" state, Lab sizing for the late game, and late-game gates (Ginger Island, Volcano, Skull Cavern, Mr. Qi), all from Charles's guiding answers in doc 01. v0.3: Lab tier direction from Charles; the first playable slice is Spring Y1 (doc 00, S1).

### 03 · Essences & Decomposition

Status line: **DRAFT v0.4b** (2026-10-22). v0.4b: docs cleanup sweep: the item tooltip's Element row follows Charles's decision (icons for farm-discovered Elements, units once assayed; doc 16 §11). v0.4a: pre-gate cleanup sweep: Aether yield follows source rarity (Charles, from doc 11). v0.4: the **data shape** of decomposition (tag → Prime weights, category defaults, overrides, the yield formula and its settings), matching doc 12 §2. v0.3: content packs can add Primes, late-game sources (Ginger Island, Volcano, Skull Cavern), and the 1.0 tie-in mods (Charles's guiding answers, doc 01).

### 03a · Substances Catalog (Combinatorics)

Status line: **DRAFT v0.11a** (2026-10-19). v0.11a: pre-gate cleanup sweep: the colour-stage names are marked as internal design terms; in game, quality is "base quality" and the vanilla stars (doc 16 §2). v0.11: Charles confirmed Perpetuum Mobile's altar recipe (power is never an input), Ectoplasm as hand-made only, and Electrum and Rebis as a **counterpart pair** rather than twin routes (a twin route shares its output). v0.10: **Element** is Charles's umbrella term for Primes, substances and their derivatives; Smaltum and Caput Mortuum's defaults approved (doc 15 v0.6). v0.9: doc 15 confirms **Smaltum** as a blue dye and the input of a small glazed décor set (default, pending Charles), Cinnabaris becomes a red dye, Caput Mortuum's fertilizer drops the weed tradeoff (default), and doc 15's dead-end audit lists ten substances still needing a downstream. v0.8: consistency fixes from doc 13 (Charles's content-pass checks): Power substances are never inputs, so Orichalcum, Cinis Phoenicis and Perpetuum Mobile take them as Required power conditions; Stannum and Plumbum get their planetary substances (proposal); Sol's stray "(Lux)" removed; the residue glaze becomes **Smaltum** with an apparatus class; recipes without a T mark get their discovery path (doc 07). v0.7: every substance gets an **apparatus class** (its operation and the apparatus kinds that run it, per doc 12); see the legend below. v0.6: **naming rule, Latin first** (Charles): every material's display name is its Latin or classical form, with an English gloss second; names swept across all docs. v0.5: seed transmutation and the Radicula approved as candidates; trinket-slot items added (Charles). v0.4: the plants-only rule for living transmutation, plant transmutation candidates, hand-made-only products, the combat-strength cap and the immortality rule (Charles's guiding answers, doc 01). v0.3: Golem Clay dropped (doc 00, R5); colour stages confirmed as vanilla quality (R1).

### 03b · Item Budget & Inventory

Status line: **DRAFT v0.10** (2026-10-19). v0.10: B2 docs update: spike S11 settled the sort key (internal `Name`, rule 5). v0.9c: pre-gate cleanup sweep: rule 1 notes that mine-drop restraint may relax with the Sympathetic Band (moved from the to-do list). v0.9b: Satchel storage follows doc 17 §4. v0.9: Charles's inventory sort order (rule 5), moved here from the to-do list (cleanup sweep). v0.8: the Satchel auto-collects reagents only, and the census adds doc 15's gift products and décor (doc 15). v0.7: **the item budget is loosened** (Charles, full review): restraint applies only to items that drop in adventure areas (the mines, Skull Cavern, the Volcano and similar). The ~40-item cap and the general forage ban are gone. v0.6: where late-area reagents appear (with or without SVE), no forage in hidden areas, and alchemical trinkets in the census (Charles). v0.5: rule 1 softened from "no" to "few" new monster drops and mine finds, matching Charles's edit to the inventory rule in doc 01; Radicula added to the census. v0.4: Gloam Lanterns added.

### 04 · Machines, Rituals, Adjacency & Automation

Status line: **DRAFT v0.8a** (2026-10-19). v0.8a: Automate runs our apparatus through its own handler (D25). v0.8: cleanup sweep: the machine tables, adjacency examples and flower-fed apparatus now point to doc 13, which owns the machine list; ley-node examples follow doc 14 (nodes yield Primes); the Ritual Circle is the Circle Sigil arrangement. v0.7: hand-made-only recipes are fully manual, staging included (Charles). v0.6: Automate is expected but optional, automation is encouraged after Tier 1, hand-made-only products, late-game scale across T3 Labs, the combat cap, and late-game ley nodes (Charles's guiding answers, doc 01). v0.5: directional chaining replaces arcane logistics in 1.0 (S2), and fewer BigCraftables for the same operations (A1). v0.4: discovery gate on automation, flower-fed arcane apparatus, Gloam Lanterns and late-game blended machines. v0.3: Charles's automation model replaces attunement decay.

### 05 · Skill & Professions

Status line: **DRAFT v0.7a** (2026-10-21) · Readiness: ready for architecture (no `[blocks-arch]` item open; Charles answered every question on 2026-10-18)

- **Cleanup sweep (2026-10-18):** the odd-level conveniences are listed as an open content item; doc 14 §6 now points here for the skill-level table.
- **v0.7a (2026-10-21):** docs cleanup sweep: one-time XP keys live in the farmer's `modData` (doc 17 §1, B2).
- **v0.7 (2026-10-18):** Charles's review. Perks may lower costs and grant recipes, but never change an existing setup. Automated output gives a quarter of the XP instead of none. Profession-granted recipes give no discovery XP. Engineer's residue perk is replaced by a fuel saving for machine-fed ⚙︎ apparatus (Charles's pick). The odd-level default is approved. Skill levels may also grant recipes, under a critical-path guard and an order-of-operations check (§3).
- **v0.6 (2026-10-17):** retrofitted to the doc 00 template. XP source table with once-only keys and no XP from automation; pace targets (L5 early Summer, L10 late Winter); doc 14 §6 skill-level unlocks adopted; perks made independent of Automate and of item provenance; bridges made physical; the rule that perks never choose recipes; the perk-variable combine table; whose perks apply in multiplayer and under automation; data shape and tech hooks.
- **v0.5 (2026-10-13):** pacing check and the combat cap on perks (Charles's guiding answers, doc 01).
- **v0.4 (2026-10-13):** skill curve decided (doc 00, P4).
- **v0.3:** attunement removed from the perks.

### 06 · Economy & Balance

Status line: **DRAFT v0.6** (2026-10-17). v0.6: selling pays the shipping price everywhere; contracts pay more than shipping or give a non-monetary reward; price benchmarks follow the consumables pattern; the cost rule for alternate vanilla recipes (Charles's doc 15 review). v0.5: value-add is measured end to end along a chain, and prices derive from inputs by tier markup (doc 15 §6); effect rules from Charles's thematic-effect review (tiers, control premium, indirect boosters, no profession overlap). v0.4: time-share and combat benchmarks, condition stacking as a balance risk, and the late-game Lab sizing check (Charles's guiding answers, doc 01). v0.3: economy knobs in GMCM; targets hold at defaults (doc 00, U3).

### 07 · Discovery & the Codex

Status line: **DRAFT v0.9b** (2026-11-11) · Readiness: ready for architecture (no `[blocks-arch]` item open)

- **v0.9b (2026-11-11):** docs cleanup sweep: the divination-target question from the 2026-11-11 adversarial review.
- **v0.9a (2026-10-19):** pre-gate cleanup sweep: Cauda Pavonis and Table outputs say how quality reads on screen (base quality, vanilla stars; doc 16 §2).
- **v0.9 (2026-10-18), Charles's answers:** exact Table matching with the "something here is feeling crowded" line for a valid subset; Table outputs at Nigredo.
- **v0.9 (2026-10-18):** cleanup sweep: each hint channel names its unlock source from doc 14 §4; Finch's curiosity hint stays hidden in his shop tooltip (Charles, 2026-10-17, moved here from the to-do list); open questions moved to doc 10.
- **v0.8 (2026-10-17):** Lunar Dream (doc 15) as a `Dream` hint channel drawing on the same hint pool.
- **v0.7 (2026-10-16):** template retrofit; doc 12 keys and the "only that recipe" rule; discovery path for non-Table recipes; neighbours at the Table; apparatus acceptance as a hint; codex data shape.
- **v0.6 (2026-10-13):** target player, complexity, feeling clever, pace, hand-made-only entries.
- **v0.5:** Table input counts. **v0.4:** Charles's verdicts on the discovery research.

### 08 · Narrative & NPCs

Status line: **DRAFT v0.6a** (2026-10-21). v0.6a: docs cleanup sweep: the workshop is one screen and the Curator's name is revealed in a cutscene, never a letter (Charles, 2026-10-20; doc 14). v0.6: Charles's answers: Evelyn is a secret alchemist, Andy is the skeptic, and the slapstick, dark-past and Witch defaults are confirmed. v0.5: tone, the plants-only ban and who enforces it, alchemy's public reputation, full vanilla and SVE villager integration, careful lore additions, the ending as the 1.0 finished state, and 1.0 tie-ins with Alecto the Witch, Ridgeside Village and East Scarp (Charles's guiding answers, doc 01). v0.4: Gloam Lanterns for the Witch, and the Lore & Worldbuilding pillar (doc 01).

### 08a · Cast

Status line: **APPROVED** (2026-10-13). The apprentice was renamed from Wren to Lark to avoid a Sunberry Village clash. v0.6 pass: fixed Dr. Sorenson's first name in the table (Ulla, as decided), which an earlier rename had overwritten. Cleanup sweep (2026-10-18): the trope check is closed (Ivo approved as written) and the Familiars follow doc 18. Cleanup sweep (2026-10-21): Finch's wagon stands out in the world and the Curator's reveal is a cutscene (Charles, 2026-10-20).

### 09 · Technical Architecture

Status line: **DRAFT v1.1a** (2026-10-21) · Readiness: the architecture plan, approved (v1.0 merged as PR #19, v1.1 with B2 as PR #22; every gate decision is made, no `[blocks-arch]` item is open)

- **v1.1a (2026-10-21):** docs cleanup sweep: marked approved (PRs #19 and #22 merged); one-time XP keys in §5f follow §6; the board's rationale drops sealed doors (Charles's vanilla-style board, doc 16 §10); §14 summarizes the B1 spike results.
- **v1.1 (2026-10-19):** B2 docs update: B1 spike results (S3 replaced by stripping Labs on every save, S11 sort keys in internal `Name`, S13 warp at Town 53,9, S16 Blacksmith patch 9, Charles's option A); `{{ModId}}` in the base pack; trays, Satchels and locked outputs as global inventories; XP keys in the farmer's `modData`.
- **v1.0a (2026-10-19):** Charles chose option B for spike S2 (D25): Automate's generic handler runs our machines; the Automate factory is dropped; Harmony patches 7 and 8 added; §5a, §5d, §9 and the S2 row follow.
- **v1.0a (2026-10-19):** Charles's vanilla-first rule (§1a) with an audit of every area; Sorenson's contracts become vanilla special orders; machine timing keeps vanilla `ReadyTimeModifiers` (spike S19); D22: Charles kept Familiars on their own bond points.
- **v1.0 (2026-10-19):** rewritten as the architecture plan at the gate: the engine and adapter split with one module per owning doc, the repository layout (a game-free engine so CI can test it), the data pipeline (our registries as CP-filled assets, a validator, a compiler that adds computed fields to authored vanilla rows), the staging, neighbour, routing, farm-state and UI designs, the runtime event table, performance budgets, integrations, the framework choices (our own bundle board, chosen by Charles as D20; our own Familiar renderer as D21, both chosen by Charles), the risk register as first-build spikes with fallbacks, and the Harmony patch list. Integration targets and Charles's ID rules carried over.
- **v0.6c (2026-10-19):** pre-gate cleanup sweep: testing from the first commit (doc 11 §6) and the deferred in-game co-op, split-screen and controller tests (doc 17 §8b).
- **v0.6b (2026-10-19):** Satchel storage, multiplayer sync, saves and the test matrix follow doc 17.
- **v0.6 (2026-10-18):** machines, Automate and Lookup Anything follow doc 13 §6; Familiar state follows doc 18; NPC count follows doc 08a; Charles's item ID and sort-key rules.
- **v0.5 (2026-10-14):** integration and compatibility targets from Charles's top-80 export.
- **v0.4 (2026-10-13):** content-pack extensibility, three more 1.0 tie-ins, villager integration, the hand-made-only flag and compatibility-safe world changes (doc 01).
- **v0.3 (2026-10-13):** requirements from the Part 4 decisions.

### 10 · Roadmap & Open Questions

Status line: **DRAFT v0.10j** (2026-11-11). v0.10j: docs cleanup sweep (the open questions raised by the 2026-11-11 adversarial review). v0.10i: docs cleanup sweep (D23's reason brought up to date: the cloud can now compile-check the mod). v0.10h: docs cleanup sweep (B1 and B2 results, Charles's sink-or-swim feedback, his tooltip decision). v0.10g: D25, Automate runs our machines through its generic handler. v0.10f: execution planning (doc 22); Charles decided D23 and D24. v0.10d: the architecture gate (doc 09 v1.0) adds two framework defaults for Charles and turns the gate checks into first-build spikes. v0.10c: pre-gate cleanup sweep (stale review states, quality terms, test deferral, the mine-drop item from the to-do list). v0.10b: Charles confirmed every remaining default (D4, D11–D14). v0.10: doc 17 settles Satchel storage (Charles chose one bag per player) and adds defaults D11–D14. v0.9: this doc now collects **every open item** from all the docs (below), grouped by who or what settles it (cleanup sweep). v0.8: Charles's full-review feedback (item budget loosened, internal consistency principle, integration targets from the top-80 list). v0.7: Charles's answers to the v0.6 questions, and Laboratory design moved before the architecture gate. v0.6: the docs pass against Charles's guiding answers in doc 01, with the questions it raised (below).

- **v0.10j (2026-11-11):** docs cleanup sweep: a new "From the adversarial review" list collects the open questions from the 2026-11-11 review (four on cards to Charles, five more whose proposed fixes are in the ideas backlog), each also in its owning doc (07, 12, 13, 14, 15, 18); the darkness item notes its card; two balance-pass items (the power cap that never binds, Tier IV after the Winter Quarry bridge).
- **v0.10i (2026-10-28):** docs cleanup sweep: D23 no longer says the cloud can't compile (it compile-checks against game DLLs copied from Charles's PC since 2026-10-22; the zip is still made on his PC, doc 22 §2).
- **v0.10h (2026-10-21):** docs cleanup sweep: the sort-key question is closed (spike S11: the internal `Name`, doc 03b rule 5); Charles settled the tooltip question (2026-10-22: farm-discovered Elements as icons, assaying adds the units; doc 16 §11); doc 16's gate checks show their B1 results; B1 and B2 shown as merged and the sink-or-swim trials noted; Charles's 2026-10-20 feedback filed (decomposition speed in the balance pass, the workshop floor plan and Finch's spot deferred, his script rewrite as an action item); all art is commissioned (2026-10-21).
- **v0.10g (2026-10-19):** D25 (spike S2): Charles chose option B, Automate's generic handler runs our machines.
- **v0.10f (2026-10-19):** doc 22 (Execution Plan): D23 (compile on Charles's PC by Remote Control) and D24 (three batches) decided by Charles; upcoming tasks point to its batches.
- **v0.10e (2026-10-19):** Charles's vanilla-first rule (doc 09 §1a); D22 settled: Familiars keep their own bond points.
- **v0.10d (2026-10-19):** architecture gate: D20 (bundle menu, confirmed by Charles: our own board) and D21 (Familiar sprites, confirmed: our own renderer) added; doc 16's gate checks and the sort-key question became doc 09 spikes.
- **v0.10c (2026-10-19):** pre-gate cleanup sweep: docs 11, 16 and 17 shown as merged; the Phase 4 list becomes gate checks; Charles kept the stage names as the Great Work Chamber bundle titles (doc 14 §3); the mine-drop item moved here and to doc 03b from the to-do list.
- **v0.10b (2026-10-19):** Charles approved all remaining defaults: D4 and doc 17's D11–D14; the defaults table is retired.
- **v0.10 (2026-10-18):** doc 17 drafted: Satchel storage moves from the design questions to D10, which Charles confirmed on 2026-10-19 (one bag per player); D11–D14 added (host economy settings, version mismatch, newer saves, test rotation); the doc 17 Phase 4 list is replaced by a pointer.
- **v0.9a (2026-10-18):** doc 16 drafted: its gate checks replace the Phase 4 to-do line; Charles confirmed its defaults D15–D19 and decided no late-install fast start, so that design question is closed.
- **v0.9 (2026-10-18):** cleanup sweep: an Open questions hub collects every open item across the docs (defaults awaiting Charles, design questions, Phase 4, content and balance passes, deferred passes, 2.0); the earlier-decisions list is collapsed; the full-review action item and the Nexus ranking task are marked done; the cast count follows doc 08a (11).
- **v0.8b (2026-10-14):** material names swept to Latin first, English gloss second (Charles's choice); the rule is in doc 03a.
- **v0.8 (2026-10-14):** Charles's full review: the item budget is loosened to adventure-area drops only (doc 03b), internal consistency becomes a core principle (doc 01), and integration and compatibility targets are chosen from his top-80 export (doc 09). 
- **v0.7 (2026-10-13):** Charles answered all 18 v0.6 questions (capstone rituals fully manual, Evelyn as a secret alchemist, Andy as the skeptic, trinket-slot items, late-area reagents placed by SVE presence), and set the Lab direction: T3 is 50% larger than T2, every tier gets aesthetic touches and a unique floorplan, and Lab design now comes before the architecture gate (doc 00).
- **v0.6 (2026-10-13):** a pass over docs 02–09 against Charles's guiding answers in doc 01: pacing targets and no calendar gates, escalating conditions, the 1.0 finished state, hand-made-only gifts, quest items and capstones, Automate expected but optional, late-game Lab sizing, the combat cap, plants-only living transmutation and the Wizard's ban, tone and reputation, full villager integration, 1.0 tie-ins with Alecto the Witch, Ridgeside Village and East Scarp, and Content Patcher extensibility. 18 questions for Charles.
- **v0.5 (2026-10-13):** Charles's Part 4 decisions (doc 00): Spring Y1 slice, directional chaining in 1.0 with arcane logistics moved to 2.0, i18n, Golem Clay dropped, three Experiment Table inputs, vanilla-speed skill, economy knobs in GMCM, SVE-only integration, Lab tiers by size with Familiars at T3. The Charles action items list was added.
- **v0.4 (2026-10-13):** from Charles's review of the inspiration research: Lore & Worldbuilding pillar and the "boost underwhelming base-game activities" guiding star (doc 01); automation can't make discoveries and undiscovered outputs lock in the machine (docs 04, 07); three celebration tiers, clock freeze, residue hints, codex depth and the per-farm secret recipe with re-roll (doc 07); flower-fed arcane apparatus, Gloam Lanterns and late-game blended machines (doc 04).
- **v0.3 (2026-10-13):** automation model: minor arcane apparatus are fully automatable, ritual altars are staged by Automate and triggered by hand, and attunement decay is removed; profession perks revised to match.
- **v0.2 (2026-10-13):** cast approved and renamed (6F/5M, random assignment); the workshop is the hub under the CC; Oriel/Tobin roles revised; grand rituals, ley nodes, Ley Taps, Ivo/Agnes/Bennet gates and the item budget added; #3 merged into Hesper.
- **v0.1 (2026-10-13):** first draft.

### 11 · First Playable Slice

Status line: **DRAFT v0.2d** (2026-11-18) · Readiness: ready for architecture (Charles reviewed and merged it as PR #14; no `[blocks-arch]` item open)

- **v0.2d (2026-11-18):** docs cleanup sweep: §3's darkness note points to doc 12's open question (it left the to-do list in the 2026-10-18 sweep).
- **v0.2c (2026-10-28):** docs cleanup sweep: the placeholder-art licence rules and Charles's 2026-10-22 decision on dual-licensed packs (OGA-BY for the Nila122 portrait kit) are written into Content inventory, moved from the project notes.
- **v0.2b (2026-10-21):** docs cleanup sweep: the board shows only open rooms' bundles (no sealed doors) and the workshop is one screen (Charles, 2026-10-20; doc 14); the soft start never follows the CC-opening cutscene straight away and sends no welcome letter; Automate per D25 and uninstall per S3's fix; the settled sort-key paragraphs point to docs 03b and 09; all art is commissioned (Charles, 2026-10-21); Charles rewrites the cutscene scripts.
- **v0.2a (2026-10-19):** pre-gate cleanup sweep: marked ready (merged as PR #14); co-op, split-screen and controller are built and code-reviewed, in-game runs deferred (doc 17 §8b); settled open questions and the "for other docs" notes removed (each now lives in its doc: 03, 09, 13, 14, 16, 17).
- **v0.2 (2026-10-18):** Charles's review: the starter quests become a five-step chain whose rewards feed the next step; Aether yield follows source rarity (Solar and Void Essence give a trace, Prismatic Shards and legendary fish the bulk); a critical-path check of every finish-line step (§1a), which replaced "a Tier 1 row" with ten Tier 1 discoveries, fixed the end-of-Spring level, required a Spring-only Calcinator cost and flagged Lab T1's 25,000g as tight; a testing section (§6) with four configurations (chaining-only first, SVE from the start), unit tests, logging and a testing guide.
- **v0.1 (2026-10-18):** first draft: the finish line, the first evening and Oriel's starter quests, the Spring loop, the in/out table (six apparatus, all 36 Tier 1 rows, four Tier 2 rows, chaining and Automate in, professions out), recipe rows, darkness via a test pack, build tooling (the slice report, developer commands, a test content pack), edge cases including save carry-forward, the data rows per asset, and the ten technical risks the slice must surface.

### 12 · Recipe & Process Model

Status line: **DRAFT v0.5b** (2026-11-11) · Readiness: ready for architecture (the resolver details are settled in doc 13 §6)

- **v0.5b (2026-11-11):** docs cleanup sweep: the darkness question notes Charles's card (2026-11-11) and the adversarial review's default.
- **v0.5a (2026-10-21):** docs cleanup sweep: the resolver tech hook follows D25 (Automate's generic handler, no factory); the `assay:` row follows Charles's tooltip decision (2026-10-22: farm-discovered Elements as icons, assaying adds units).
- **v0.5 (2026-10-19):** B2 docs update: base-pack rows write the `CharlesDR.ValleyOpus_` prefix literally, since `{{ModId}}` there resolves to the content pack's ID.
- **v0.4a (2026-10-19):** pre-gate cleanup sweep: R1 and §6 note that the stage names are internal; player-facing quality uses vanilla words and stars (doc 16 §2).
- **v0.4 (2026-10-18), Charles's answers:** ValleyOpus items decompose at a loss; a re-roll replaces the discovered secret; Electrum and Rebis are a counterpart pair, and twin routes always share their output.
- **v0.4 (2026-10-18):** cleanup sweep: settled open questions removed (doc 07 already adopted the "releases a locked output" wording); darkness outside a Lab added as an open question from doc 18; the Satchel-storage conflict tagged for doc 17; the Cooling Coil example replaced (doc 13 cut it).
- **v0.3 (2026-10-17):** the environment rule vs "residue instead of failure" is settled: an automated machine waits idle on days its gate isn't met (Charles). Caput Mortuum refuses decomposition (doc 15).
- **v0.2 (2026-10-16):** Charles confirmed the three `[blocks-arch]` defaults (no quality on Primes; a Table discovery unlocks only that recipe, revisit in the balance pass; one resolver behind `OutputMethod`, details to doc 13). `TagWeights` gains `AetherSource` to match doc 03's data shape.
- **v0.1 (2026-10-15):** first draft: records, decomposition, recipe matching, conditions, quality, processes, residue, discovery keys, the secret recipe and the content-pack data shape.

### 13 · Apparatus Catalog

Status line: **DRAFT v0.7b** (2026-11-11) · Readiness: ready for architecture (Charles confirmed the power, Electrum/Rebis and Ectoplasm defaults on 2026-10-18; no `[blocks-arch]` item is left open)

- **v0.7b (2026-11-11):** docs cleanup sweep: two open questions from the 2026-11-11 adversarial review (fuel for lines that chain without Automate; same-input mode switches).
- **v0.7a (2026-10-21):** docs cleanup sweep: decomposition must be quick (Charles, 2026-10-20), with placeholder times in Balance hooks (moved from the to-do list).
- **v0.7 (2026-10-19):** B2 docs update: trays are per-machine global inventories and the locked-output store is named (`CharlesDR.ValleyOpus_LockedOutputs`); D25 wording: no Automate integration code, a patched `AttemptAutoLoad` marks automated loads.
- **v0.6c (2026-10-19):** Charles chose option B for spike S2 (D25): Automate runs our apparatus through its generic handler; locked outputs move to a locked-output store when they finish (§6.3, §6.5).
- **v0.6b (2026-10-19):** Charles confirmed the fresh-machine default (§6a).
- **v0.6a (2026-10-18):** the chaining visual aids are specced in doc 16; only their art stays open (doc 21).
- **v0.6 (2026-10-18), Charles's answers:** the power-inputs rule, Electrum and Rebis as a counterpart pair, and Ectoplasm hand-made only are confirmed; the fresh-machine default stays until playtesting.
- **v0.6 (2026-10-18):** cleanup sweep: unlock columns marked as doc 14's approved sources; §9 points to doc 18 §2c's re-check; settled open questions removed and the four remaining defaults grouped for Charles; doc 04's tables and doc 09's Automate plan now point here.
- **v0.5 (2026-10-17):** the unlock column follows doc 14 (Charles approved): Oriel gives one Athanor at the intro, rooms supply the rest.
- **v0.4 (2026-10-16):** Charles's extension: uncontrollable conditions only gate or bonus automatable recipes, never vary their output. Neighbour state comes from arrangement, not charge. The tension with gentle failure is logged as a follow-up.
- **v0.3 (2026-10-16):** Charles's uniqueness rule (§1a): neighbour states are mutually exclusive and named by every recipe, there is no "any adjacency", and no two recipes share apparatus, state and inputs. Crossed power runs nothing, and overclock is a state, not a blanket bonus.
- **v0.2 (2026-10-16):** Charles's review: rule 2 marked provisional; automated machines run their remembered or pinned recipe, never a "best" one (§6a); Lookup Anything display rules moved to 2.0; chaining visual-aid requirements (§7).
- **v0.1 (2026-10-16):** first draft: condensation rules, seven behaviour classes, 14 BigCraftables plus the Circle Sigil, power and heat as conditions, the resolver details for `OutputMethod`, Automate and caching, chaining with multi-input recipes, and the four-T3-Lab check.

### 14 · Unlock Map & Workshop Bundles

Status line: **DRAFT v0.6a** (2026-11-11) · Readiness: ready for architecture (Charles approved every default on 2026-10-17; no `[blocks-arch]` item is left open)

- **v0.6a (2026-11-11):** docs cleanup sweep, from the 2026-11-11 adversarial review: §3's Tier IV row no longer expects the Quarry bridge by Fall on the CC route (the Crafts Room needs Winter forage), and recalibrating Tier IV is an open question; §2 says what *Pace* means (the season a room is restored; from Tier II on it opens late in the season before), so it no longer reads as a clash with §3; the critical-path check is a review by hand until the sweep tooling exists; trinkets in Fall Y1 are an open question (Combat Mastery slot).
- **v0.6 (2026-10-21):** docs cleanup sweep: Charles's sink-or-swim feedback (2026-10-20) moved here from the to-do list: the soft start never fires straight after the CC-opening cutscene; letters arrive overnight, so the intro sends no welcome letter; the workshop is one screen whose rooms are areas, with a room's bundles appearing only once it opens; bundle rewards stay hidden until done; the Curator's name is revealed in a cutscene, never a letter; Finch's wagon stands out in the world, never in the workshop.
- **v0.5 (2026-10-19):** B2 docs update: workshop entrance warp at Town 53,9 behind the CC (spike S13 passed, vanilla and SVE); never the CC's front door (Charles).
- **v0.4a (2026-10-19):** pre-gate cleanup sweep: the Great Work Chamber keeps stage names as bundle titles only (Charles, 2026-10-19); Spring Aether yield follows source rarity (doc 03).
- **v0.4a (2026-10-18), Charles's answer:** no late-install fast start, not even as a GMCM option; the open question is closed.
- **v0.4 (2026-10-18):** cleanup sweep: "(proposal)" dropped from §2 and §3 (Charles approved them in v0.2); §6's skill table now points to doc 05 §3, which owns it; the Familiar row follows doc 18 §4; doc 07's hint channels now carry their unlock sources; settled open questions removed.
- **v0.3 (2026-10-17):** follows doc 15 v0.6 (PR #11): gated automated recipes wait idle; shops pay the shipping price, so NPCs open places to sell, not prices; Sorenson's contracts may reward an optional unlock (new `Contract` source); "Element" used for the umbrella term. Charles approved the contract-reward rule; "curio" defined; bundles checked against the critical path (Electrum and the dark twins replaced); bundles rebuilt on Charles's stretch rule (a tools, a progress and a gathering bundle per room, against the player's likely state), and the Great Work Chamber gains a Rubedo bundle (25 in all).
- **v0.2 (2026-10-17):** Charles approved every default; doc 02's jungle ley node, doc 13's unlock column and the README updated to match.
- **v0.1 (2026-10-17):** first draft: unlock kinds, "unlocks open means, never recipes", seven workshop rooms in four tiers plus the Great Work Chamber, 24 bundles with a currency rule per tier, NPC arrivals, base-game gates on both routes, skill-level proposals, Aether as the pacing valve, the Year 1 reachability table and the data shape.

### 15 · Products & Outside Uses

Status line: **DRAFT v0.8a** (2026-11-11) · Readiness: ready for architecture (Charles approved every default he owns on 2026-10-17; no `[blocks-arch]` item is open)

- **v0.8a (2026-11-11):** docs cleanup sweep: three open questions from the 2026-11-11 adversarial review (drinks and Coffee, Terra Viva on sprinkled tiles, the trinket slot).
- **v0.8 (2026-10-19):** B2 docs update: spike S16 showed the Blacksmith bonus doesn't reach our bars by category; Charles chose option A, a Harmony postfix on the `valleyopus_metal_bar` tag.
- **v0.7 (2026-10-18), Charles's answers:** Satchel auto-collect of reagents only is confirmed.
- **v0.7 (2026-10-18):** cleanup sweep: the "Prime and famous-substance bonuses wait for picks" question is closed, since Charles approved them with the catalogue (v0.5) and they are in §3a; Satchel auto-collect is listed with the defaults awaiting Charles.
- **v0.6 (2026-10-17):** Charles's review: every default he owns approved; "Element" as the umbrella term; selling pays the shipping price everywhere, so per-vendor pricing is gone and Sorenson's contracts must pay more than shipping or give a non-monetary reward; price benchmarks follow the consumables pattern; more drinks than foods, with every food carrying a custom effect; the cost rule for alternate vanilla recipes; Tailwind loses its grass part and its strong tier adds horse speed (approved); Rebis Amulet's strong window moves to noon–3pm and dusk; Ouroboros wording; the infusion table fixed; the environment rule's wrong-day behaviour is waiting idle.
- **v0.5 (2026-10-17):** Charles approved the thematic-effect catalogue (all but the long list): consumable effects, one bonus per Prime, worn and placed items, capstone tiers, and twelve animal infusions, which close the dead-end audit. Balance rules for indirect boosters and profession overlap added.
- **v0.4 (2026-10-17):** animal infusions added as a sixth family, under Charles's five guard rails, which relax the plants-only rule; the control premium; planetary numbers updated to the ideas backlog.
- **v0.3 (2026-10-16):** P2's cap suspended until the effect list's scale is settled; Charles's seven tiered effects (Fixative, Volatile, Lunar Dream, Undine's Gift, Vial Pendant, Smouldering Censer, Planetary Influence on a weak and a capstone ring); effects gain weak and strong tiers.
- **v0.2 (2026-10-16):** Charles's power baselines: vanilla for early and mid game, SVE's consumables and equipment for the top end.
- **v0.1 (2026-10-16):** first draft: families and typed uses, the effect registry on vanilla buffs with three custom effects, fertilizer sidegrades, combat items under the trinket cap, derived prices with end-to-end value-add, buyers, gifts, vanilla-system materials, Smaltum confirmed as dye and décor, and a dead-end audit of doc 03a.

### 16 · UX & Interface

Status line: **DRAFT v0.2** (2026-10-21) · Readiness: ready for architecture (Charles reviewed and merged it as PR #17; no `[blocks-arch]` item open)

- **v0.2 (2026-10-21):** docs cleanup sweep: Charles's sink-or-swim feedback (2026-10-20) moved here from the to-do list: the board looks like vanilla's bundle menu, shows a room's bundles only once the room is open (no sealed rooms), hides rewards until a bundle is done and shines so players notice it; item tooltips show an item's farm-discovered Elements as icons plus a "?" from the end of the intro, never on key items, and assaying adds the units and clears the "?" (Charles's card, 2026-10-22). Risks follow the B1 spike results.
- **v0.1a (2026-10-19):** pre-gate cleanup sweep: marked ready (merged as PR #17); the in-game test deferral now also covers online co-op (doc 17 §8b).
- **v0.1 (2026-10-18), Charles's review:** the quarter-day budget's "heavily invested" player is the 90th percentile of alchemy investment; bulk surprise divination (up to 10 at once, proportional residue) after 5 divinations; Finch never sells a curiosity whose hint points at something already discovered; quality shows on screen as "base quality" and the vanilla stars, never the Latin stage names; a codex entry's Used in list shows a "???" row for each undiscovered recipe that uses the item, and undiscovered routes use the same "???" mark; controller and split-screen groundwork from the first build, with in-game tests deferred while Charles can't test.
- **v0.1 (2026-10-18), Charles's answers:** no late-install fast start (the GMCM row and open question are removed); defaults D15–D19 confirmed.
- **v0.1 (2026-10-18):** first draft: principles, the interaction model, the screen inventory with slice flags, the Experiment Table menu with its before-Combine result panel, the Satchel tooltip, grid and picker, the machine tooltip order and tray view, the chain overlay in two levels with the placement preview, the codex pages, entries, Notes page and search, celebrations and clock freeze, Finch's shop hiding the curiosity hint, the bundle board and divination panel, the Lens, altar prompts, GMCM options, controller and split-screen rules, and the quarter-day hand-action budget with its levers.

### 17 · Multiplayer, Saves & Compatibility

Status line: **DRAFT v0.2a** (2026-10-21) · Readiness: ready for architecture

- **v0.2a (2026-10-21):** docs cleanup sweep: configuration 3 tests Automate's generic handler (D25), not a factory; Finch's wagon joins the touchpoint register (Charles, 2026-10-20).
- **v0.2 (2026-10-19):** B2 docs update: Labs stripped into save data on every save and restored after (Charles, option C), replacing S3's fallback, with Lab contents returned in chests on a reinstall after play without the mod; workshop warp at Town 53,9 (S13); trays and locked outputs as global inventories; XP keys in the farmer's `modData`; Automate per D25.
- **v0.1e (2026-10-19):** Charles widened the deferral to online co-op: co-op, split-screen and controller get groundwork checked by code review every build; configuration 4's in-game runs are deferred; carry-forward uses a solo save.
- **v0.1d (2026-10-19):** Charles confirmed D11–D14; they move to Decisions locked.
- **v0.1c (2026-10-19):** controller and split-screen get groundwork checked by code review in every build; their in-game tests are deferred (Charles, provisional); configuration 4 tests online co-op.
- **v0.1b (2026-10-19):** Charles chose one Satchel bag per player (§4); it moves from default D10 to Decisions locked.
- **v0.1 (2026-10-18):** first draft: the state register, multiplayer rules, sync protocol, Satchel storage (global inventory per player, default), save envelope and migration, uninstall command, compatibility rules with the touchpoint register, and the eight-configuration test pool with its rotation.

### 18 · Laboratory & Familiars

Status line: **DRAFT v0.3c** (2026-11-18) · Readiness: ready for architecture (no `[blocks-arch]` item open; the remaining questions are content)

- **v0.3c (2026-11-18):** docs cleanup sweep: the dark alcove no longer says doc 12 defines darkness outside a Lab; that definition is still an open question there.
- **v0.3b (2026-11-11):** docs cleanup sweep: §2b(a)'s South chests feed the Vats only, since each Boiler's South tile is its Vat (doc 13 §7); the hearth corner (§2b(b)) is marked not buildable as drawn and listed as an open question (both found by the 2026-11-11 adversarial review).
- **v0.3a (2026-10-21):** docs cleanup sweep: tech-hook risks follow the B1 spike results (S3 replaced by stripping Labs on save, S17 passed).
- **v0.3 (2026-10-19):** B2 docs update: Labs are stripped into save data on every save and restored after; a reinstall after play without the mod returns the Lab's contents in chests (Charles, option C; doc 17 §6).
- **Cleanup sweep (2026-10-18):** settled open questions removed; the darkness-outside-a-Lab item moved to doc 12's open questions.
- **v0.2 (2026-10-18):** T1 costs more and needs Saxum (Charles); every tier 3 tiles wider for a central aisle, and the Undine also appears in snow (Charles). Floorplans redrawn so each tier fits full-width Tobin lines with aisles and walkways round them and the hearths reachable (§2d); Sylph signature is now a small daily charge chance in any weather; the Undine meets the player at the forest pond (Charles). A met but unbonded Familiar waits in the workshop under the CC (Charles). Charles also answered all four cards: built-in hearths and alcoves count as neighbours, condensation rule 2 is final, Lab tier and Familiar are Bonus only, and Familiars specialize by operation. Readiness: ready for architecture.
- **v0.1 (2026-10-18):** first draft: three tiers with costs and bonuses, nested floorplans with hearths, alcoves, a dais and a colonnade, draft process layouts that test doc 13's rule 2, the space check on real floor areas, four Familiars specialized by operation, meeting, bonding by hand-made rite, release and bond hearts, data shape and tech hooks.

### 22 · Execution Plan

Status line: **DRAFT v0.4a** (2026-10-28) · Readiness: the plan for build 1, approved (PR #20 merged); B1 and B2 are done, B3 waits for Charles's yes

- **v0.4a (2026-10-28):** docs cleanup sweep: the cloud now compile-checks the mod against game DLLs copied from Charles's PC (since 2026-10-22); D23 is unchanged, the test build is still compiled and zipped on his PC (§2); the sink-or-swim log adds `sos.2` and `sos.3` (§3a).
- **v0.4 (2026-10-21):** docs cleanup sweep: marked approved (PR #20 merged); the batch log adds B1 (PR #21, `alpha.1`, merged 2026-10-19) and B2 (PR #22, `alpha.2`, merged 2026-10-21); one zip per build (Charles, 2026-10-20); the sink-or-swim trial builds (§3a); B3's workshop and board follow Charles's one-screen workshop and vanilla-style board (docs 14, 16).
- **v0.3 (2026-10-19):** B2 docs update: B2 started on Charles's yes; B1's spike results logged (all wave A/B passed except S3 and S16's Blacksmith bonus).
- **v0.2a (2026-10-19):** S2 settled as D25 (Automate's generic handler runs our machines).
- **v0.2 (2026-10-19):** Charles decided D23 (a Remote Control session on his PC compiles each test build) and D24 (three batches: foundation and spikes, the bench and the line, the workshop); §3 and the spike table follow.
- **v0.1 (2026-10-19):** first draft after the architecture gate: five batches to build 1 (foundation, spike build, the bench, the line, the workshop), who does what, the spike order in three waves with desk checks first, the rules for pulling to-do and backlog items into a batch, and a sketch of builds 2–5. D23 and D24 await Charles.
