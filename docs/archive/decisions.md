# Decision log

Decisions about what ValleyOpus is and how it is built. The design docs state the current rules; this file is history. Read it only to settle which statement is newer or to look up an id.

New entries go at the top of the log: the date, the id if there is one, the decision in one or two lines, and the decision it replaces. Old entries stay as written.

Doc 00's scope-lock ids (S1–S5, R1–R5, A1–A2, P1–P4, U1–U3) are written "doc 00 S1" and so on, because spikes S1–S20 (doc 09 §14) use the same letters.

## Log

- **2027-01-02** · **D56** · Charles (card): particle effects are built with each feature: the `Vfx` service lands in the next build and each effect ships with what it decorates, not in a polish pass (PL26).
- **2027-01-02** · **D55** · Charles: reactions, ring and trinket effects and certain in-world events get flashy, flavourful particle effects, made in code; effects tied to an Element have that Element's variant, generated from the Element when a need for one comes up, with no full coverage required now (doc 16 §8a, PL26, Q50).
- **2027-01-01** · **D54** · Ladder Sense and Lodestone stay as built in 0.1.1 and doc 15a now says so (one shimmering stone per floor that always opens a ladder; every item, not only monster drops, while the coated weapon is held). Lunar Dream keeps its morning-message workaround until the codex hint pool exists, then moves into it (PL25). Closes Q49 (Charles).
- **2027-01-01** · **D53** · How vials are built (Claude's technical calls, PL24): a vial applies its own buff when drunk (doc 09 patch 13) rather than through the `Buffs` field; coatings go on through our own click handler in the inventory and chest menus, so patch 12 is unused; a coating's per-monster bonus is a Defense change for the one damage call (patch 11), so it never touches other monsters or enchantments; Short Fuse, Ladder Sense, Smokescreen and Choking need no patch. Q49 holds the three vials built differently from doc 15a.
- **2027-01-01** · **D52** · How long breaking an item into Elements takes is a setting: "Breakdown time", a percent of each apparatus's own minutes, 10% to 300% (Charles asked; Claude chose the percent form and range). Doc 16 §15.
- **2027-01-01** · **D51** · The Tier 1 and Tier 2 infusion catalogue (doc 15a, 103 vials from 48 Elements) and Claude's calls with it: coatings attach like bait on a rod and melee weapons only; elixirs last 8 in-game hours at Tier 1 and 12 at Tier 2; Fixative's weak tier becomes "timers run at half speed"; Motus's Speed +1 becomes its elixir's Speed +2 and Tempestas takes the chain lightning; Q4 now recommends (a). Approved by merging the PR that adds doc 15a (Charles). Replaces doc 15's "about 17 vials".
- **2027-01-01** · **D50** · Power Elements (Vapor, Fulgur, Flamma Viva) make no vials: they stay power only, and the Fulgur example moves to Tempestas and Motus (Charles, card).
- **2027-01-01** · **D49** · The container sets a vial's kind of effect, the Element sets the exact bonus and the Element's tier roughly sets its strength, so one Element can make a potion, an elixir and a coating. Potions are instant or last at most 30 seconds and stack with everything; elixirs have their own buff slot, apart from food and drink, one at a time; coatings last 6 in-game hours, one per weapon, and stack with its enchantments without changing them (Charles, thread message). Replaces the one vial form per Element (D32, D39) and doc 15 §5's coating-as-player-buff.
- **2027-01-01** · **D48** · The slice report's counters live in each farmer's `modData`, flushed at the end of each day, so each player's numbers save with the farm and the CSV has a player column (Claude, technical). Replaces doc 17 §1's "host save data" row.
- **2027-01-01** · The tool was ChatGPT (Charles, project chat). OpenAI's terms of use (effective 2026-01-01) assign the output to the user and forbid presenting it as human-made, so the icons may ship with a credit line that says they are AI-generated. Closes Q48.
- **2027-01-01** · The Element icon sheet was made by Charles with an AI image tool (Charles, card). Narrows Q48 to the tool and its terms.
- **2027-01-01** · **D46** · Element icons come in the four styles of Charles's icon sheet, swappable in the mod settings (Charles, thread message). Claude's calls: the original vials stay as a fifth choice and as the fallback for an icon a style lacks; the default is the Stardew-inspired style; the option lives on the content pack's GMCM page. Adds to the 2026-10-18 placeholder-art rule.
- **2027-01-01** · **D47** · The Bench tries a one-Element recipe (Cinis Phoenicis, Orichalcum) when a lone tile is dropped on the equipment's icon; anywhere else in a zone the tile waits for a partner (Charles, card). Claude's calls: the icon's rim brightens as the cue in place of the "?" partner; the bare canvas always takes a group. D46 is taken by the Element icon styles on another branch.
- **2027-01-01** · **D45** · A machine that a Vapor and a Fulgur source could both reach takes the nearer source's power, ties broken by tile position, so there is no *Crossed* state (Charles, card). Answers Q47; replaces the crossed-power rule from doc 13 §1a.
- **2027-01-01** · **D44** · On the Processes tab the player picks which chests feed each process, so a machine that breaks items down takes only from those, and one block can run several processes as long as they don't overlap; a compatibility patch on Automate is fine to enforce it (Charles, three messages). Claude's calls: "overlap" means a machine or an input chest on two processes; nothing is stored into an input chest except by a process that ends there, so processes still chain; a process's last machine stores in its end chest; Harmony patch 10 and spike S23 enforce it. Replaces D28's "a machine pulls from any chest in the group".
- **2027-01-01** · **D43** · The Processes tab draws each chest as its in-game type, in the colour the player set (Charles).
- **2027-01-01** · **D42** · Ash Fertilizer is learned at Alchemy level 1 and Living Humus at level 2; the content pass places the other product recipes (Charles, card). Narrows Q45. Claude's fix in passing: level 8's pinning picker, left from before D29, becomes an unnamed convenience under Q41.
- **2027-01-01** · **D41** · Processes are drawn chest, machine and recipe, next machine, chest, as doc 16 §6 sketched (Charles, card). Answers Q44.
- **2027-01-01** · **D40** · A power or heat source reaches every machine in its block, nearest first, up to its `MaxConsumers` (Charles, card). Answers Q42; closes Q24, since the cap now binds and Mechanist's extra machine applies, and drops ID23. Claude's calls: a source outside any Bench's block reaches what it is joined to the same way; it feeds only machines with a state for what it gives; a Lab hearth still heats only the tiles beside it. Q47 opened on crossed power.
- **2027-01-01** · **D39** · Each vial form has its own empty container: an Empty Elixir Flask for elixirs, an Empty Potion Vial for potions, an Empty Coating Ampule for coatings (Charles: his message, and the card "Their own Empty Elixir Flask"). Replaces the single Empty Vial of D32. Claude's calls: all three cost 1 Refined Quartz for 5 and are taught by the Bench's recipe; an Element brought to the wrong container names the right one; Phiala Stellarum takes a Potion Vial.
- **2027-01-01** · **D38** · The Infuse tab shows one tile per item with its total count, never split by source; it uses what the player carries before the block's chests (Charles).
- **2027-01-01** · **D37** · Rituals are the exception to doc 05's guard 1: levels are their only source, and the pace report checks that each arrives before anything on the critical path needs it (Charles, card). Narrows Q46 to which level teaches each ritual.
- **2027-01-01** · **D36** · Rituals are learned at Alchemy level-ups instead of at the Bench, to be adjusted if there end up being too many (Charles). Replaces the learning half of D26 and the altar icon on the canvas in D31 (the altar still works outside the block), and Claude's reading in D34 that rituals are learned at the Bench with their Elements. Q46 opened.
- **2027-01-01** · **D35** · For 1.0 the Infuse tab fills Empty Vials only, which covers elixirs, potions and coatings (Charles). Infusing other items (gift bases, animal feed, gear, ammo, seeds, totems) is idea ID44. Claude's reading, shown in the docs PR: gifts and animal infusions stay in 1.0 on their hand-made vessel routes, each with a base.
- **2027-01-01** · **D34** · How product recipes are learned (Charles): a vial comes with its Element; every other recipe with an ingredient that isn't an Element (kitchen, crafting menu, machines) comes from vanilla's recipe sources, such as skill levels, letters, friendship and shops. Replaces doc 14 §1's rule that crafting recipes are learned when their defining substance is discovered, and "known only through discovery" for those recipes; Q45 asks which source teaches each. Claude's reading: rituals are still learned at the Bench, with their Elements only.
- **2027-01-01** · **D33** · The Bench has three tabs (Charles: his comment, and the cards "Transmute" and "A third tab, Processes"). **Transmute** combines Elements to find recipes and make higher Elements by hand, and shows only Elements, never other items (closes Q43, option c). **Infuse** makes vials directly: an Element plus an Empty Vial makes an elixir, a potion or a coating, the Element deciding which, with a preview before anything is used, like an anvil but on a free-form canvas. **Processes** holds the process drawing. The two canvases look different. Replaces doc 16 §3's canvas with a process view beside it.
- **2027-01-01** · **D32** · Products use Elements plus other materials (Charles): every product recipe takes at least one Element as the active ingredient and at least one material that isn't an Element; food and drinks are made at the kitchen, gear and equipment in the crafting menu, everything else by machines or other Alchemy equipment. Replaces doc 15's consumables, fertilizers and coatings made of an Element alone. Claude's proposals in the same change, shown in the docs PR: the Element Elixir is renamed Balsamum; an Alembic task fills vials in bulk; vials are named by Element and form; Ash Fertilizer, Living Humus and Pulvis Mortis are the fertilizer and field products; animal infusions take a feed as their base.
- **2027-01-01** · **D31** · The Ritual Altar works outside the Bench's block: once one stands anywhere, its icon and zone show on every Bench's canvas, so rituals are learned at any Bench and performed at any altar; an altar in a block can be staged by a task, one outside is staged by hand (Charles). Claude's earlier proposal, that the altar must be in the block, was not adopted.
- **2026-12-31** · **D26** · The Alchemy Bench replaces the Experiment Table and is the only place recipes are discovered: the player combines Element tiles on its canvas, with the equipment in its block as zones. Rituals and hand-made recipes are learned there and performed by hand at the altar (Charles, "Agreed" to Bench for discovery, altar for performance). Replaces manual first attempts on machines and the locked-output rule (doc 01 2026-10-13 "undiscovered outputs lock in the machine"); machines never discover. Claude's proposal in the same change, shown to Charles in the docs PR: the locked-output store goes.
- **2026-12-31** · **D27** · The equipment on the Bench's canvas is what is built and placed in its block: machines and chests touching each other (diagonals too) or linked by Automate's connector paths; a Junimo chest's farm-wide link doesn't count (Charles's card).
- **2026-12-31** · **D28** · The Bench's process view is where automation is set up: the player draws a whole process (chest, machine, machine, chest) and the block's machines take the matching tasks (Charles's card "Draw the whole process"). Replaces recipe memory and pinning (D4, a machine set once by hand); Q11 closed with it.
- **2026-12-31** · **D29** · The Bench's tiles are real Elements from the inventory, the Satchel and the block's chests, not an infinite supply (Charles). ID12 (vanilla items at the Table) became Q43.
- **2026-12-31** · **D30** · Directional chaining is removed and Automate becomes a required dependency; ValleyOpus moves nothing between machines itself (Charles: chaining is "too clunky", and his card "Required"). Replaces "Automate optional, never required" (doc 01 guiding answers, 2026-10-13) and directional chaining (Charles, 2026-10-18). Q8 and ID22 (fuel for lines that chain without Automate) closed with it.
- **2026-12-31** · PL2, the Bench minigame trial, ended: kept, and grown into D26 to D30. What it taught: drag and drop alone, without the bar-clicking, is the fun part; equipment icons need cues (stirring, the empty partner outline, near-miss hints that sharpen). ID35 (the Bench as a Tend-action minigame) and ID11 (near-miss hints) are superseded by doc 07's Bench cues.
- **2026-12-31** · Q40 withdrawn (chaining or Automate first on a machine both reach). Charles: chaining "is set to receive a large shakeup that will allow us to rely almost entirely on Automate", so the order isn't settled; doc 04's table and doc 09 §5d stay as they are until that redesign.
- **2026-12-31** · PL22 placed (Charles's card "By season their trigger hits"): Finch, Ivo, Delta, Lark, Agnes and Hesper's Ley Tap join Build 2 (PL8); Bennet, the Pelican and the Quarry Crucible follow their bus and bridge gates into Build 4 (PL10). PL22 is closed.
- **2026-12-31** · The next weekly audit moves the remaining mechanism out of the Product parts of docs 07, 13, 15 and 17 into their Technical parts, as one docs-only PR (Charles's card).
- **2026-12-28** · Docs migration part 4: doc 13 §4 (the machines cut under A1 and where their jobs went) moved to this log; the design now states only what exists.
- **2026-12-25** · On the plan order from docs migration part 3, Charles: keep going on the docs move; the Bench prototype (PL2) is an ongoing side experiment, not baked into the mod, so nothing in the plan waits on it. He asked for no other change to the proposed order.
- **2026-12-24** · Docs migration part 3: Status and the rebuilt Plan replace docs 10 and 22, the project's to-do list and its ideas backlog; doc 11 keeps the first season as designed, and its build scope moves to the plan.
- **2026-12-24** · Q1 answered: the principles in doc 01 rank as tie-breakers in this order: compatibility, don't invalidate other content, internal consistency, approachability, the design pillars, lore and worldbuilding, the guiding star, the inventory and balance rules (Charles's card).
- **2026-12-24** · Rejected (recorded from doc 03a): the "Rust Slimes" idea, feeding residue to a Slime Hutch, because it would transmute a living creature, which the plants-only rule forbids.
- **2026-12-24** · The docs follow the design-doc-control skill: a Design (Product and Technical parts), Status, Plan and this Archive. Charles approved the migration map as written: same files and section numbers, stale project-file copies deleted, PR #27 merged first.
- **2026-12-24** · During the migration, everything merged to main counts as approved, except rows marked candidate, proposal, default or pending, which become open questions for Charles (Charles's card). Doc 03a's "candidate list" header is dropped.
- **2026-12-24** · The weekly docs cleanup sweep becomes a weekly audit against the design-doc-control skill, same day and time, keeping the 2026-12-07 skip rule (Charles).

## Imported 2026-12-24

Copied as written from the docs that held them. Earlier entries are in git history and the merged PRs.

### From doc 00 (2026-10-13)

All Part 4 items are answered. Each is recorded below and applied to the doc it affects.

#### Phase 0 · Scope lock
- **S1 · First playable slice:** ✅ Spring Y1 end to end: the intro cutscene, the first workshop room, decomposition, the Experiment Table, 4–6 apparatus (engineered and minor arcane), the codex and the Satchel.
- **S2 · Arcane logistics:** ✅ moved to 2.0, and chaining is built so arcane logistics can **replace or extend** it later. 1.0 gets **directional chaining** between adjacent ValleyOpus machines instead (doc 04): inputs come from the West machine first, then a South chest, then Automate; outputs go to the East machine first, then a South chest, then Automate.
- **S3 · Uninstall safety:** ✅ confirmed (2026-10-13): the save loads and plays without the mod, and mod content is lost, plus a "prepare for removal" command. Without the mod, **Labs simply disappear** (no Shed conversion, so Lab sizes are a free design choice), and the **workshop entrance behind the CC simply does nothing**.
- **S4 · Localization:** ✅ i18n from the first build.
- **S5 · Docs location:** ✅ done (2026-10-13): the docs live in the `CharlesDR/ValleyOpus` repo under `docs/`, which is now their source of truth.

##### S3 · "Safe to uninstall": pros and cons
"Safe" here means a save made with ValleyOpus still loads and plays after the mod is removed. Mod items and machines are lost (or show as Error Items), but nothing crashes or corrupts.

**Pros**
- Players can try the mod without risking their farm, which lowers the barrier to installing it and protects the mod's reputation on Nexus.
- Items stay vanilla object types (`Data/Objects`, `Data/BigCraftables`), so Automate, chest sorters, Lookup Anything and CJB tools all handle them with no extra work.
- Saves stay plain vanilla data plus `modData` and mod-owned save files. That is simpler to sync in multiplayer and cheaper to migrate to 1.7.
- It forces clean state boundaries (codex, discovery, bonds and staged rituals in mod save data), which also makes save migration between ValleyOpus versions easier.

**Cons**
- No custom C# item or object subclasses. Behaviour that would naturally live in a subclass (the Satchel, staged altars, the Ritual Circle) has to sit in C# handlers keyed off `modData`. That is somewhat more code and more care.
- The **Satchel's contents** must live outside the item, for example in a 1.6 global inventory keyed by the satchel's ID. Without the mod, those contents are orphaned, so an uninstall needs a helper that empties satchels into a chest first. *(Settled by doc 17 §4: a global inventory keyed by the owning player, so contents are never orphaned and survive an uninstall intact; Charles chose it on 2026-10-19.)*
- **Custom buildings and locations** (the Laboratory, the workshop under the CC) need testing to confirm how 1.6 handles them once their data is gone. Mitigation is part of the same uninstall helper. *(Settled for Labs by doc 17 §6: without the mod they disappear, with no conversion to Sheds (the S3 answer above). Because a missing building broke the load in spike S3 (B1), Labs are stripped into the mod's save data on every save and restored after it; on reinstall the Lab stays gone and its contents return in chests beside the farmhouse (Charles, 2026-10-19, option C). The workshop entrance simply does nothing.)*
- Some rich features get harder: anything that stores complex state on a placed object has to serialize into `modData` strings.
- Ongoing test cost: every release adds a "remove the mod and load the save" check.

**Recommendation:** go with safe-to-uninstall, defined as "the save loads and plays, mod content is lost", plus a console command (and a GMCM button) that prepares a save for removal by emptying satchels, unstaging altars and emptying Labs into chests (Labs then disappear; no conversion, per the S3 answer). That costs a little architecture now and is very hard to add later.

#### Phase 1 · Recipe & Process Model
- **R1 · Quality model:** ✅ colour stages are exactly vanilla quality.
- **R2 · Experiment Table inputs:** ✅ two at first, three after a workshop unlock. **Architecture requirement:** a recipe's input count is data, not a fixed shape, so four or more inputs can be added later without rework.
- **R3 · Recipes:** ✅ fixed for every farm, except the per-farm secret recipe.
- **R4 · Primes:** ✅ carried items, kept in the Satchel.
- **R5 · Golem Clay:** ✅ dropped. It was only an "automation capstone candidate" with no spec. That niche is already covered by Perpetuum Mobile (the Mechanist capstone candidate) and the late-game blended machines, so it needs no replacement.

#### Phase 2 · Apparatus and Discovery
- **A1 · Machine count:** ✅ keep the proposed set of *operations*, but cut down the number of **BigCraftables** behind them. Doc 13 should route operations through combinations and arrangements of a smaller machine set (a shared vessel plus a heat source, catalyst or neighbour) rather than one machine per step. **Doc 13 goal:** a 1.0 machine count well below the ~20 proposed, with every operation still reachable.
- **A2 · Condition variants:** ✅ separate codex entries only for named products; otherwise a quality or yield bonus.

#### Phase 3 · Products, Unlocks, Skill, Slice
- **P1 · Product families:** ✅ consumables, fertilizers, combat preparations, sellable compounds and gifts in 1.0; tool and weapon forging in 2.0.
- **P2 · Buffs:** ✅ vanilla buff stats plus 2–3 custom effects. The effect system must be **extensible**, since more custom effects will come up during the build. *Update (Charles, 2026-10-16): the 2–3 cap is suspended until the effect list's scale is settled; doc 15 §3a's approved catalogue is the 1.0 list.*
- **P3 · Bundle currency:** ✅ both vanilla items and mod substances, with early bundles all vanilla.
- **P4 · Skill curve:** ✅ vanilla speed. **Level 10 does not mean the player has discovered everything.** Recipe discovery, the codex, workshop restoration and NPC hearts are progression tracks separate from XP.

#### Phase 4 · UX, Multiplayer, Compatibility
- **U1 · Controller and split-screen:** ✅ required for 1.0.
- **U2 · Integration targets:** ✅ widened (Charles, doc 01): **SVE, Alecto the Witch, Ridgeside Village and East Scarp** in 1.0; others in 2.0, ordered by the Nexus export (doc 10).
- **U3 · Config:** ✅ hints, celebrations **and economy knobs**. Player choice matters more than preventing exploits through options. Balance targets (doc 06) apply at default settings.

#### Deferred items with new direction
- **Laboratory tiers (Charles, 2026-10-13):** three buildings. *Update 21:47: T3 is 50% larger than T2; every tier gets aesthetic touches and a unique floorplan that encourages creative automation; Lab design moves before the gate as doc 18.*
  - **T1** matches the base Shed's footprint and interior, and **T2** matches the Big Shed's. **T3** is larger again, and more expensive.
  - T1 and T2 give **small but escalating bonuses** to apparatus inside. That is enough reason to choose a Lab over a Shed for alchemy, but not enough to replace Sheds for anything else.
  - T3 gives a modestly stronger version of the same bonus, **plus Familiar assignment**. Assigning a Familiar is the lateral specialization, so three buildings give the variety of more. One Familiar per Lab; a Familiar can be assigned to only one Lab.
  - *Update (Charles, 2026-10-18):* T1 and T2 are each 3 tiles wider than the Shed and Big Shed, for a central aisle. Doc 18 (v0.2) owns the Lab design.
- Still deferred: capstones, the cutscene spec, the skill's display name, Lark's family, Hesper's outdoor spot, and all balance numbers (listed in doc 10).

---

### From doc 10: answers to the v0.6 questions (2026-10-13 21:47)

All 18 answered and applied in v0.7.
1. **Capstone rituals are fully manual.** Automate can't stage them; the player loads and triggers them by hand, to keep their gravitas. The same applies to every hand-made-only recipe (doc 04).
2. Quest items are story-quest deliveries only; contracts, bounties and workshop bundles accept automated output.
3. Products made mainly for gifting are hand-made only; any alchemy item can still be gifted.
4. Four T3 Labs, one per Familiar, hold a setup for every item with room to spare.
5. Slapstick: Finch and Tobin, with Lark kept restrained; Oriel, Hesper and Cyprian stay dry.
6. The dark-alchemy past is a named fictional incident, elsewhere and decades ago, not the cause of the workshop's ruin.
7. Without Alecto the Witch, the Witch stays the unnamed vanilla Witch.
8. "Sofia" is SVE's Sophia.
9. The villager angles stand. **New:** **Evelyn** is a secret alchemist, and **Andy** (SVE), a gruff hillbilly type, is the resident skeptic (doc 08).
10. Seed transmutation and the Radicula are approved as candidates.
11. Passive combat effects come from buffs and a couple of rings, **plus some trinket-slot items** (doc 03a).
12. New drops are high-value specialty reagents found only in late-game areas. **With SVE installed they appear in SVE's late locations; without it, they're grouped into fitting vanilla places** (doc 03b).
13. No new forage in hidden areas.
14. The late-game gates (Skull Cavern, Ginger Island, Volcano, Mr. Qi) are approved as proposals.
15. Conditions escalate: none or one for Tier 1, one or two for Tier 2, two or more for Tier 3 and capstones.
16. Completing the Great Work is the 1.0 finished state.
17. All the added scope stays in 1.0.
18. The public beta ships as 1.0.0, marked beta on Nexus.

### From doc 10: earlier decisions

All Part 4 decisions (doc 00) and the earlier pending items were answered by 2026-10-13: cast names (the apprentice is Lark), the Reagent Satchel (doc 03b), the arcane automation model (doc 04), the ritual mini-game in 2.0, the Gloam Lantern collecting Shades (doc 04), and the defaults (mod ID, 36-cell grid, dark twins, perks-only-add, residue → Prima Materia).

### From doc 10: defaults D1–D19, all confirmed

Every default once listed here is confirmed and written into its owning doc. **Confirmed by Charles on 2026-10-18:** D1 power is never a recipe input (Perpetuum Mobile is an altar ritual beside a Boiler), D2 Electrum and Rebis are a counterpart pair, D3 Ectoplasm is hand-made only, D7 a re-roll replaces the discovered secret, D8 ValleyOpus items decompose at a loss, D9 the Satchel auto-collects reagents only, D5 exact Table matching with a "something here is feeling crowded" line for a valid subset, D6 Table outputs at Nigredo. **Confirmed on 2026-10-19:** D10 Satchel contents live in one global inventory per player (doc 17 §4); D4 a fresh machine takes nothing from automation until set once by hand (doc 13 §6a; Charles may still revisit it after playtesting); D11 the host's economy settings rule in multiplayer (doc 17 §3c); D12 the version-mismatch rule (doc 17 §3e); D13 a save from a newer build loads read-only (doc 17 §5d); D14 the test rotation (doc 17 §8b), with online co-op, split-screen and controller built and code-reviewed every build and their in-game tests deferred until Charles can run them. Doc 16's D15–D19 (confirmed 2026-10-18): the Satchel's level 2 tab adds a page of capacity, staged items can be taken back from a tray, recipe-memory icons show with the overlay, the codex keeps a Notes page of seen hints, and the overlay and codex keys start unbound.

### From doc 10: architecture gate decisions D20–D22 (2026-10-19)

- **D20 · Bundle menu: confirmed** (Charles, 2026-10-19): our own bundle board, not Unlockable Bundles (doc 09 §10).
- **D21 · Familiar sprites: confirmed** (Charles, 2026-10-19): our own light renderer, not Custom Companions (doc 09 §10).

- **D22 · Familiar bonds: confirmed** (Charles, 2026-10-19): they keep doc 18's own bond points rather than vanilla friendship (doc 09 §1a).

### From doc 10: execution plan decisions D23–D25 (2026-10-19)

- **D23 · Compiling: confirmed** (Charles, 2026-10-19): a Remote Control session on Charles's computer compiles and zips each test build (doc 22 §2). Since 2026-10-22 the cloud can also compile-check the mod against game DLLs copied from his PC (never committed), so a compile error shows up before the hand-off; the test zip is still made on his PC.
- **D24 · Batches: confirmed** (Charles, 2026-10-19): three batches to build 1: foundation and spikes, the bench and the line, the workshop (doc 22 §3).
- **D25 · Automate: decided** (Charles, 2026-10-19, option B after spike S2's desk check): Automate's own generic handler runs our machines, with no factory and no patch on Automate; our staging layer enforces discovery and recipe memory, and locked outputs are held outside the machine slot until collected by hand (doc 09 §9, doc 13 §6.3). Automate can't show a staged altar as busy.

### From doc 01: guiding answers (2026-10-13)

Charles's direction on the areas that were open stubs in v0.5. The other docs were revised against these in the v0.6 pass; follow-up questions are in doc 10.

#### Tone and feel
- The tone of the mod can be dark in a "rated PG" sort of way. Dark alchemy should feel spooky and ominous but not grotesque; ghosts and skeletons are okay but blood and gore is not. It should be close to the Vanilla Stardew thematic tone (which includes ghosts, zombies, skeletons, etc).
- Humour should be mostly gentle whimsy with some characters occasionally getting sassy in cutscenes. Slapstick should be reserved for the characters it fits particularly well.
- Homunculi and living transmutation should only include plants as subjects. Immortality is on the table thematically for worldbuilding purposes (as an aspirational goal) but not for gameplay mechanics. Homunculi/transmutation of animals and people is explicitly forbidden, and the Wizard enforces the ban.
- *Relaxed slightly (Charles, 2026-10-17):* **animal infusions** may change how a farm animal lives or what it gives, never what it is, under the guard rails in doc 15 §7a.
- After a big day of Alchemy, the player should feel accomplished, and frequently they should feel clever for having worked out a tricky solution.

#### Target player and complexity ceiling
- Both cozy players and factory enthusiasts should enjoy this mod, but unlocking all of the secrets of Alchemy requires dedication and hard work. Diligent pursuit will be needed to unlock everything; automation is heavily encouraged after the first tier of recipes.
- Optimization-minded players will likely want a spreadsheet or wiki. High complexity is okay since we have many mechanisms for discovering clues about next steps.
- No upper bound on simultaneous conditions for now; the number of conditions to be met should naturally increase as the player advances through the mod. However, simultaneous condition tuning is a likely place we may need to balance around later on in development.

#### Pacing and the daily loop
- Mid-game, Alchemy should take about 1/4 of your day if you are heavily invested in it.
- A diligent player chasing progress should be able to discover most things in Year 1 and everything by the end of Year 2, but it may require some insider knowledge from prior playthroughs to do so. Most players won't unlock everything until about year 4, but not because of any hard time-gating steps.
- Alchemy is a new activity and will naturally compete for the player's time against other content, but it shouldn't be intentionally taking up time for no reason.

#### Automation scale and the Automate dependency
- Automate is expected but technically optional.
- A late game Alchemy setup producing all of the endgame items should spread through multiple top tier Lab buildings. One of each specialized T3 Lab building should be more than enough space for a setup for each item in the mod.
- Gifts, quest items, and capstones should always be handmade, either through crafting recipes or, preferably, through the Ritual mechanic.

#### Endgame and capstones
- The last achievement should be a mixture of powerful items, story conclusions, and some aesthetic changes to the world.
- 1.0 will have a definitive "Finished" state, but we will design a long-tail without a defined endpoint for 2.0.
- Capstones should change the Valley and/or its residents in visible ways, but we need to maintain compatibility when designing how that works.

#### Place in the world
- Vanilla and SVE NPCs should be fully integrated into Alchemy with dialogue, gift tastes, events, etc. Notable inclusions to have a unique perspective on Alchemy would be Gunther, Abigail, Maru, Emily, the Wizard, Witch (Alecto), Sofia, Krobus, the Dwarf, and Andy.
- The mod can add onto Vanilla and SVE lore, but in careful ways that don't contradict any established facts or undercut existing characterizations.
- Alchemy as a craft is a respected discipline, but the public knows that dark Alchemical magics were once a problem for public safety, so there is a bit of wariness when Alchemists start working on the more esoteric subjects.

#### Combat and exploration
- Alchemy should provide useful consumables and passive effects, but no more impactful than the Trinkets added from Combat Mastery.
- Ginger Island, the Volcano, Skull Cavern and Mr. Qi's content is all fair game for Alchemy to tweak or draw from.
- Some intriguing new Alchemy-related areas would be nice to add, if we can find compatibility-friendly places to hide them.

#### Extensibility and the modding ecosystem
- Other modders should be able to add Primes, substances, apparatus or recipes through Content Patcher in 1.0.
- Beyond SVE, players of the mods Alecto, RSV, and East Scarp should find some fun Alchemy tie-ins. Other mods to be added in 2.0.

#### What success looks like
- 1.0 will be a success if it is technically polished, with satisfying gameplay loops and a fun experience.
- What we are calling 1.0 will serve as a public beta, but I expect to do a lot of polish before that happens.
- After 1.0 we will maintain the mod with game updates, bug fixes, new content, and implementing translations.

### From doc 03b: carrying alchemy items, the options (2026-10-13)

| Option | How it works | Pros | Cons |
|---|---|---|---|
| **A. Reagent Satchel** (recommended) | a one-slot tool that holds every ValleyOpus substance; auto-collects on pickup; hand-loading a machine pulls from it | one inventory slot for the whole mod; familiar "bag" pattern; Automate is unaffected because chests still work | C# UI work; must handle multiplayer and item-grab menus |
| **B. Farm Essence Reservoir** | Primes aren't items at all: they're farm-wide fluid quantities (like Alchemy Factory liquids), drawn by apparatus inside Labs | zero inventory cost for Primes; strong flavour | needs a custom Automate integration; less tactile; breaks "item in, item out" |
| **C. Items only, aggressive pruning** | everything is a normal stackable item, kept to the budget | simplest; maximum compatibility | still costs slots in play |

**Decided (Charles, 2026-10-13): A + rules 1–4**, keeping B as a possible later addition for Primes inside Laboratories.

### From doc 08a: how the cast's genders were assigned (2026-10-13)

**Gender assignment:** two were fixed by Charles's direction (the Mentor is female; the Glassblower is Sandy's *nephew*). The other nine were shuffled with a cryptographic RNG into a split that makes 11 humans come out as near 50/50 as possible. The result is **6 female, 5 male**. The Familiars are spirits and have no gender.

**Trope check:** after assignment, one combination leaned on a stereotype: the Reagent Hunter came out male with a "scarred, gruff" characterization. Charles approved Ivo as written (2026-10-13). The rest read as counter-trope or neutral.

### From doc 05 · Skill & Professions: Decisions locked, as last written

- **SpaceCore custom skill**, working name **Alchemy**; internal ID `CharlesDR.ValleyOpus_Alchemy`; the display name is still deferred (doc 10).
- **Vanilla-speed curve** (Charles, P4): level 10 arrives around late Year 1, and level 10 never means everything is discovered.
- **Perks only add, never forbid**, and every combination of the six professions is safe (doc 01, Walk of Life).
- **Combat cap** (Charles, doc 01): no perk pushes a combat preparation past a Combat Mastery trinket.
- **Skill levels give capacity, tools and conveniences** (doc 14 §6; odd levels picked in the content pass, approved 2026-10-18), **and may also grant recipes** (Charles, 2026-10-18), under the critical-path guard in §3.
- **Perks may lower costs and grant new recipes, but never change an existing setup** (Charles, 2026-10-18). Profession and level recipes are the one exception to doc 14's "no unlock grants a recipe".
- **Automated output gives reduced XP, not none** (Charles, 2026-10-18), as vanilla crab pots still give Fishing XP.
- **Recipes granted by a profession give no discovery XP** (Charles, 2026-10-18).
- **Each of the six professions grants one signature recipe** (Charles, 2026-10-18), on its own inputs and adjacency so no existing setup changes.
- **No perk duplicates a vanilla profession** (Charles, doc 15 §3a): no sell-price perk, because our products are Artisan Goods and Artisan already applies (doc 15 §6).
- **No prestige in 1.0**; "Ultimate Mastery" perks are 2.0.

### From doc 07 · Discovery & the Codex: Decisions locked, as last written

- **Who it's for** (Charles, doc 01): both cozy players and factory builders; unlocking every secret takes dedication; high complexity is fine because the hint layers make everything reachable in-game; **feeling clever is the goal**.
- **Pace** (Charles, doc 01): a diligent player discovers most entries in Year 1 and all by the end of Year 2; most players take until about Year 4. Nothing is time-gated.
- **Table inputs** (Charles, R2): two, three after a workshop unlock; input count is data.
- **Discovery gates automation** (Charles, doc 04 v0.4): automation can't make discoveries and requires them.
- **A Table discovery unlocks only that recipe** (Charles, 2026-10-16, default confirmed). **Conditional:** revisit in the balance pass if completing the codex turns out too obnoxious (open questions).
- **Celebration tiers, residue divination, codex depth, the per-farm secret and the shared farm codex** (approved v0.4).
- **Hand-made-only entries count only hand-made crafts** (Charles, doc 01).

### From doc 09 · Technical Architecture: Decisions locked, as last written

Carried from earlier versions of this doc and from the owning docs; nothing here is reopened without an entry in the [decision log](../archive/decisions.md).
- **Targets:** Stardew Valley 1.6.15, SMAPI 4.x; Windows, macOS and Linux; Android is not a 1.0 target. Recipe and tag reading is isolated so the 1.7 migration is cheap (doc 12).
- **Unique ID** `CharlesDR.ValleyOpus`; every ID is prefixed `CharlesDR.ValleyOpus_` (Charles, 2026-10-13).
- **IDs are stable names that carry no order**; ordering lives in separately spaced sort keys (Charles, 2026-10-18; §11).
- **Required dependencies:** SMAPI, Content Patcher, SpaceCore. **Optional:** Automate (first-class, never required), GMCM, Better Crafting, the four 1.0 tie-ins. **Avoid:** Producer Framework Mod, Json Assets (1.6 makes them unnecessary).
- **Safe to uninstall** (S3): vanilla object types only, no custom item or object subclasses; state in `modData`, host save data and per-player global inventories; a "prepare for removal" command (doc 17 §6).
- **One C# resolver** behind every apparatus's `Data/Machines` `OutputMethod`, fed by a staging tray (Charles, 2026-10-16; doc 13 §6).
- **Automate runs our machines through its own generic `Data/Machines` handler** (Charles, 2026-10-19, D25, after spike S2's desk check): no Automate factory and no patch on Automate. Every rule we need is enforced in our staging layer and in vanilla methods (doc 13 §6.3).
- **Directional chaining is ours**, runs without Automate, and sits behind an item-route interface that 2.0 arcane logistics can replace or extend (S2).
- **i18n from the first build** (S4); **controller and split-screen** required for 1.0, with groundwork and code review every build and in-game tests deferred until Charles can run them (U1; doc 17 §8b).
- **Testing from the first commit:** pure engine logic in a plain C# test project on every push, one `[ValleyOpus]` log prefix, at most four test configurations per build with SVE among them, `TESTING.md` in every test build (Charles, 2026-10-18; doc 11 §6).
- **Satchel contents** in a 1.6 global inventory per player (Charles, 2026-10-19; doc 17 §4).
- **Vanilla first, then widely used frameworks** (Charles, 2026-10-19): where the base game or a widely used framework (such as SpaceCore) already has a system, we use it instead of building our own, so other mods that change that system also change our content (§1a).

### From doc 12 · Recipe & Process Model: Decisions locked, as last written

- **R1 · Quality is vanilla quality** (Charles, 2026-10-13). Nigredo, Albedo, Citrinitas and Rubedo are quality 0, 1, 2 and 4. No parallel quality system. The stage names are internal design terms: in game, quality is shown as "base quality" and the vanilla silver, gold and iridium stars (Charles, 2026-10-18; doc 16 §2).
- **R2 · Input count is data** (Charles, 2026-10-13). The Experiment Table holds two inputs, then three after a workshop unlock; a recipe's inputs are a list of any length, so four or more can be added later without rework.
- **R3 · Recipes are fixed for every farm**, except the per-farm secret recipe (Charles, 2026-10-13).
- **R4 · Primes are carried items**, kept in the Reagent Satchel (Charles, 2026-10-13).
- **A1 · Recipes name operations, not machines** (Charles, 2026-10-13). A recipe says which *operation* and *apparatus kind* it needs; doc 13 decides which BigCraftable or arrangement (a vessel plus a heat source, catalyst or neighbour) provides that operation. That is what lets the machine count drop while every operation stays reachable.
- **A2 · Condition variants** (Charles, 2026-10-13): a variant that makes a **named product** is its own recipe and codex entry; any other variant is a quality or yield bonus on the same recipe.
- **Automation only runs discovered recipes** and never makes discoveries (Charles, v0.4 of doc 04). Undiscovered output is locked in the machine until unloaded by hand.
- **Hand-made-only flag** (Charles, doc 01 and doc 04 v0.7): such recipes refuse Automate and chaining entirely, staging included.
- **Latin-first naming** (Charles, 2026-10-14, doc 03a): every material record carries a Latin display name and an English gloss as separate i18n keys.
- **Content packs add Primes, substances and recipes** through Content Patcher in 1.0 (Charles, doc 01). The Tier 1 grid is derived from the Prime list, never fixed at eight.
- **Condition counts grow by tier, with no upper bound** (Charles, doc 01); stacking is a balance risk the sweep reports (doc 06).
- **Primes carry no quality** (Charles, 2026-10-16, default confirmed). An input's quality raises decomposition yield instead.
- **A Table discovery unlocks only that recipe** on apparatus, not other routes to the same item (Charles, 2026-10-16, default confirmed). **Conditional:** revisit in the balance pass if completing the codex turns out too obnoxious.
- **One C# resolver behind `Data/Machines` `OutputMethod`** (Charles, 2026-10-16, default confirmed). The details (caching, Automate and Lookup Anything visibility, locked outputs) settle in doc 13.

### From doc 13 · Apparatus Catalog: Decisions locked, as last written

- **A1 · Operations stay, BigCraftables shrink** (Charles, 2026-10-13). Doc 04's tables are a list of operations; this doc is the machine list.
- **Recipes name operations and apparatus kinds, never machines** (doc 12, A1). Specialists and vanilla machines are the only exceptions.
- **One C# resolver behind `Data/Machines` `OutputMethod`** (Charles, 2026-10-16). Details settled below (§6).
- **Automation classes** (doc 04 v0.7): engineered and minor arcane run unattended; altars and the circle are staged by Automate and triggered by hand; hand-made-only recipes are fully manual, staging included.
- **Directional chaining** (S2): West in, East out, South chest second, works without Automate, built behind an item-route interface.
- **Aether stays arcane** (doc 03a v0.7): no engineered apparatus runs a recipe with Aether among its direct inputs.

### From doc 14 · Unlock Map & Workshop Bundles: Decisions locked, as last written

- **Soft start** (Charles, doc 02): 2 days after the Community Center opens, the first entry into Town between 6:00am and 3:00pm; Oriel walks the player to the workshop behind the CC. It never fires straight after the CC-opening cutscene; it waits for the next Town entry with the other conditions met (Charles, 2026-10-20).
- **Letters arrive overnight** (Charles, 2026-10-20): as vanilla mail does, a letter comes the next morning. What a scene's follow-up letter would say belongs in the scene itself, so the intro sends no welcome letter.
- **One-screen workshop** (Charles, 2026-10-20): the workshop is one map that fits on one screen; its rooms are areas of it, not separate maps (§2).
- **No hard calendar gates** (Charles, doc 01): every unlock is gated by progress (a bundle, a skill level, friendship, a base-game milestone, a discovery). Recurring conditions (weekday, weather, season, moon) are allowed because they come round again. Seasons in this doc are the **expected pace for a diligent player**, never a requirement.
- **Discovery over shopping** (Charles, doc 01): automation only runs discovered recipes, and **no unlock grants a recipe**. Unlocks give apparatus, tools, places, people and hints; the recipes themselves are learned by experimenting (doc 07). *One exception (Charles, 2026-10-18): Alchemy professions and skill levels may grant new recipes that change no existing setup, and nothing on the critical path may depend on one (doc 05 §3, §5).*
- **Workshop bundles** (P3, Charles): they take vanilla items and mod substances; early bundles are all vanilla; they never ask for a ✋ item (doc 15 §10).
- **Both routes** (doc 08): the workshop sits under the CC on both routes; no unlock names a CC-only flag (docs 12 and 13 already rely on this).
- **Power baselines** (Charles, 2026-10-16): early and mid-game unlocks are paced so products stay at or below vanilla; the late tier is benchmarked against SVE (doc 15).
- **The v0.1 defaults** (Charles, 2026-10-17): the seven rooms with the "any one room" tier rule, the Athanor as an intro gift, the bundle currency by tier, Tier 3 recipes requiring the Great Work, product crafting recipes learned from their defining substance, the Lightning Coil letter after a storm (granted with the room as the fallback if Winter proves a problem), and no automatic fast start on a late install.
- **Recipe uniqueness and the environment rule** (Charles, 2026-10-16; doc 13 §1a): unlocks never add a recipe, so they can't create a collision; an unlock that is itself gated by weather (the Lightning Coil letter) only delays, it never changes what a line makes. A gated automated recipe **waits idle** on days its condition isn't met (Charles, 2026-10-17; doc 13 §1a), so an unlock schedule never has to plan around wasted inputs.
- **Selling and contracts** (Charles, 2026-10-17; doc 06 v0.6, doc 15 §6): every shop pays the shipping price, so an NPC arrival opens a **place to sell**, never a better price. Dr. Sorenson's contracts pay more than shipping **or** give a significant non-monetary reward, and an unlock may be that reward (§4).
- **Element** (Charles, 2026-10-17; doc 03a): the umbrella term for Primes, substances and anything derived from them; this doc uses it wherever a rule covers all of them.

### From doc 15 · Products & Outside Uses: Decisions locked, as last written

- **P1 · Product families** (Charles, 2026-10-13): consumables, fertilizers, combat preparations, sellable compounds and gifts in 1.0. Tool and weapon forging is 2.0. **Added (Charles, 2026-10-17):** a sixth family, **animal infusions** (§7a).
- **P2 · Effects** (Charles, 2026-10-13; widened 2026-10-16): vanilla buff stats plus custom effects, through an **extensible** effect system. The 2–3 cap is **suspended** (Charles, 2026-10-16) until the scale of the effect list is dialled in; more feedback on the list is coming. Charles approved the thematic-effect catalogue for 1.0 on 2026-10-17 (§3a), and **every custom effect is tiered**, weak for early items and strong for late items and capstones.
- **Defaults approved** (Charles, 2026-10-17): every default this doc proposed that Charles owns is confirmed: Smaltum kept (§9); Second Wind, Cleanse and Glow kept; Caput Mortuum as fertilizer without a weed tradeoff, and refusing decomposition; the Artisan category; the three gift products; Pulvis Pyrius making vanilla bombs; trinket upgrades at the altar; the SVE top end applying with or without SVE, under the trinket cap. Defaults owned by later docs are settled there.
- **Element** (Charles, 2026-10-17): Charles's umbrella term for Primes, substances and anything derived from them. "Prime" and "substance" still name those specific things.
- **P3 · Bundles** (Charles, 2026-10-13): workshop bundles take both vanilla items and mod substances; early bundles are all vanilla.
- **Economy caps** (doc 06, approved): early alchemy earns **below** kegs, jars and dehydrators; mid-game reaches par on its best routes; heavy late investment with every perk reaches **at most 150%** of the best comparable vanilla machine. Compared on gold per tile-day and value-add per ingredient cost, at default settings.
- **Residue** (doc 03a, approved): Caput Mortuum has minor uses and a very low price; late, it becomes the source of Prima Materia.
- **Hand-made only** (Charles, doc 01 and doc 10 #3): gifts, quest items and capstones are hand-made. Products made mainly for gifting are ✋; any other item can still be gifted.
- **Power baselines** (Charles, 2026-10-16): early- and mid-game product power is benchmarked against **vanilla**; the **top end** (late game) is benchmarked against **SVE's consumables and equipment**. The SVE ceiling applies whether or not SVE is installed, so a player without SVE gets the same items. **Prices** follow the same pattern (§6).
- **Combat cap** (Charles, doc 01): no combat preparation, trinket or ring is more impactful than a Combat Mastery trinket.
- **Plants only, relaxed for animal infusions** (Charles, doc 01; relaxed 2026-10-17): no product transmutes or animates an animal or a person. Charles relaxed this slightly for **animal infusions**, under the five guard rails in §7a: an infusion changes how an animal lives or what it gives, never what it is.
- **Control premium** (Charles, 2026-10-16): an effect that depends on something the player can't control (weekday, weather, season, moon) is about ×1.5 the size of an always-on effect of the same tier, since the player has to plan to get the full benefit (placeholder).
- **Latin first** (Charles, 2026-10-14): every product is a material and follows doc 03a's naming rule. Effects, trinkets, rings and furniture are not materials and take plain English working names, like vanilla buffs and the Gloam Lantern.
- **Recipe uniqueness and the environment rule** (Charles, 2026-10-16; doc 13 §1a): every product recipe here names its neighbour states, no two share apparatus, state and inputs, and weather or calendar only gates or adds a Bonus to an automatable recipe. On a day the gate isn't met, the machine **waits idle** (Charles, 2026-10-17): it refuses inputs and resumes later, so nothing is consumed and no residue is made. Power is never an input (doc 13 §5).
- **Selling pays the shipping price everywhere** (Charles, 2026-10-17): as in vanilla, any shop that buys an item pays its shipping price. There is no per-vendor pricing.
- **Drinks over food** (Charles, 2026-10-17): content lists carry more drinks than foods, since vanilla has many good foods and few drinks. Every food we add carries at least one of our custom effects, so it sits on a different axis from vanilla and SVE food.
- **Alternate recipes for vanilla items** (Charles, 2026-10-17): never cost more than the vanilla recipe. A discount above about 10% needs a reason, such as crafted ingredients or extra steps: higher effort for a better ratio is the accepted trade.

### From doc 16 · UX & Interface: Decisions locked, as last written

Everything below was already decided elsewhere; this doc gathers it and adds no rule that contradicts it.
- **Controller and split-screen are required for 1.0** (Charles, U1): every custom menu is fully playable on a gamepad, with per-screen state. **Groundwork first, in-game tests later** (Charles, 2026-10-18, widened to online co-op on 2026-10-19): Charles can't test controller, split-screen or online co-op play for a while, so every build lays the groundwork (snapping IDs, per-screen state, no mouse-only actions) from the first menu and code review checks it, while their in-game tests are deferred until he can run them (§16; doc 17 §8b owns the rotation). All three stay 1.0 requirements.
- **GMCM holds hints, celebrations and economy knobs** (Charles, U3). Balance targets apply at the defaults.
- **Clock freeze** (Charles, doc 01): any mandatory animation that stops the player acting freezes the in-game clock; optional ones skip with one press. With farmhands connected, celebrations become non-blocking overlays or stay under about one second (doc 07).
- **Three celebration tiers** (toast, hold-up, codex flourish), the anticipation beat, feedback styles by apparatus kind and the toast-frequency option (approved, doc 07).
- **Chaining is learnable by looking** (Charles, 2026-10-16; doc 13 §7): direction on the sprites, live links, a chain overlay, tooltips naming links, and Tobin's lesson.
- **Recipe memory is visible** on the machine and in its tooltip, with a pin mark (doc 13 §6a).
- **The codex is the recipe browser in 1.0**; Lookup Anything recipe rules are 2.0 (Charles, 2026-10-16).
- **The Table's crowded line**: a three-item load containing a defined pair fails as usual and adds "something here is feeling crowded" (Charles, 2026-10-18; doc 07).
- **Finch's curiosity hint never shows in his shop tooltip**, only once the item is owned (Charles, 2026-10-17; doc 07 layer 4). This doc enforces it (§9).
- **Inventory sort order**: base Primes first, then substances by tier, then endgame Elements, alphabetical within groups (Charles, 2026-10-18; doc 03b rule 5). Every list in our own menus uses the same order.
- **Quarter-day time share** without busywork (Charles, doc 02): this doc sets the budget and the levers that meet it (§17).
- **No late-install fast start** (Charles, 2026-10-18): GMCM offers no option to skip ahead; every save, however late it installs the mod, plays from the soft start (doc 14 §9).
- **Quality uses vanilla words and stars** (Charles, 2026-10-18): screens say "base quality" and show the silver, gold and iridium star icons, never the Latin stage names (§2).
- **This doc's defaults, confirmed** (Charles, 2026-10-18): level 2's extra Satchel tab adds capacity, a second page of type slots (§4); staged items can be taken back from the tray until the recipe completes (§5); recipe-memory icons draw only with the overlay by default (§5, §15); the codex keeps every seen hint on a Notes page (§7); the overlay and codex keys start unbound, since the Satchel covers both (§15).
- **i18n from the first build** (S4): no player-facing string is hard-coded or baked into a sprite.
- **Reagent Satchel** behaviour (doc 03b, Charles 2026-10-13 and 2026-10-18): tooltip contents, chest-style grid with tabs, auto-collect of reagents only, the picker filtered to a machine's valid inputs.

### From doc 17 · Multiplayer, Saves & Compatibility: Decisions locked, as last written

- **Multiplayer:** one shared codex per farm; all discoveries are shared (Charles, 2026-10-13). Controller and split-screen are required for 1.0 (U1).
- **Safe to uninstall** (S3, Charles, 2026-10-13): the save loads and plays without the mod and mod content is lost; Labs simply disappear; the workshop entrance does nothing; a "prepare for removal" command exists. Labs are stripped out of the farm on every save so removal can't crash a save (§6; Charles, 2026-10-19, option C).
- **Slice saves carry forward** with a schema version from day one (Charles, 2026-10-18, doc 11).
- **Item IDs** are stable strings that never change and carry no order; ordering lives in separately spaced sort keys (Charles, 2026-10-18, doc 09).
- **Whose perks apply:** hand loads use the loader's perks; chain and Automate loads use the machine's owner, the player who placed it (Charles, 2026-10-18, doc 05 §6).
- **Hourglass of Mercury** does nothing with farmhands connected, since the clock is shared (doc 15).
- **1.0 tie-ins:** SVE, Alecto the Witch, Ridgeside Village and East Scarp (U2, widened). **SVE installed is a test configuration from the very first build** (Charles, 2026-10-18, doc 11 §6).
- **Satchel storage: one bag per player**, a 1.6 global inventory keyed by the owning player (Charles, 2026-10-19; §4).
- **Testing:** at most four test configurations per build; test 1 is chaining only, without Automate (Charles, 2026-10-18).
- **Host economy settings, version mismatch, newer saves and test rotation** (§3c, §3e, §5d, §8b): proposed here, confirmed by Charles on 2026-10-19 (doc 10 D11–D14).

### From doc 18 · Laboratory & Familiars: Decisions locked, as last written

- **Three tiers** (Charles, 2026-10-13): T1 starts from the Shed's floor, T2 from the Big Shed's, and **T3 is 50% larger than T2** and more expensive.
- **Three tiles wider for a central aisle** (Charles, 2026-10-18): T1 and T2 are each 3 tiles wider than the Shed and Big Shed, and T3 keeps T2's width, so every tier has a central aisle from front to back.
- **Small, escalating bonuses** (Charles, 2026-10-13): T1 and T2 give small bonuses to apparatus inside, enough to choose a Lab over a Shed for alchemy but not to replace Sheds for anything else; T3 gives a modestly stronger version of the same bonus.
- **Familiars at T3 only; one per Lab; a Familiar bonds to one Lab** (Charles, 2026-10-13), so at most four Labs per farm are specialized and further Labs still work without one. Assigning a Familiar **is** the lateral specialization.
- **Unique floorplans and aesthetic touches** (Charles, 2026-10-13): every tier has its own shape (alcoves, pillars, a hearth wall, a dais) that encourages creative automation, and décor that takes no working floor.
- **Without the mod, Labs simply disappear** (Charles, S3); no conversion to Sheds, so sizes are free choices.
- **Unlocks** (doc 14, approved): T1 at Robin's after the Furnace Room, T2 after the Sanctum, T3 and Familiar bonding after the Great Work Chamber.
- **Late-game space** (Charles, doc 01): four T3 Labs, one per Familiar, hold a setup for every item with room to spare, and one Lab does not hold everything.
- **Built-in features count** (Charles, 2026-10-18): hearth tiles give the *Heated* neighbour state and alcove tiles are always dark (§2a).
- **Condensation rule 2 is final** (Charles, 2026-10-18): no modifier blocks; the room and range-2 conditions give those bonuses (§2b).
- **Lab tier and Familiar are Bonus only** in ValleyOpus's own recipes (Charles, 2026-10-18; §1a): no product needs a Lab.
- **Familiars specialize by operation** (Charles, 2026-10-18; §3), not by the Primes in a recipe's output.
- **Perk rules apply** (doc 05): Lab and Familiar bonuses are variables in doc 05's combine table; they add, then clamp, and never change which recipe a machine runs.

### From doc 11 · First Playable Slice: Decisions locked, as last written

- **S1 · Slice scope** (Charles, 2026-10-13): Spring Y1 end to end: the intro cutscene, the first workshop room, decomposition, the Experiment Table, 4–6 apparatus (engineered and minor arcane), the codex and the Satchel.
- **Chaining and Automate are in the slice** (Charles, 2026-10-18), so their technical risks surface in the first build (§1). They are **tested separately**: the first test runs chaining only, without Automate (Charles, 2026-10-18; §6).
- **Oriel, Tobin and the Curator are workshop-bound in the slice** (Charles, 2026-10-18): the cutscene, a few hint and reaction lines, time in the workshop; hearts, gift tastes and town schedules come later.
- **Slice saves carry forward** (Charles, 2026-10-18): save data has a schema version from day one and later builds migrate it (§5).
- **Defaults confirmed** (Charles, 2026-10-18): XP banks past level 4 with professions later, Oriel's starter quests (now a chain, §Player-facing spec), a slice for Charles and a few testers (not Nexus), darkness tested through a test pack.
- **Lab T1 is in the slice**, with its hearth and dark alcove (Charles, 2026-10-13; doc 18).
- **Everything already locked in docs 12, 13, 14, 05, 07, 15 and 18 applies unchanged.** The slice adds no rule of its own; where it differs from 1.0, it ships *fewer rows*, never a different behaviour.
- **i18n from the first build** (S4): every string is an i18n key, English only in the slice.
- **Safe to uninstall** (S3) and **multiplayer-safe** from the first build: both are cheaper to prove now than to retrofit.
- **Testing is built in** (Charles, 2026-10-18): at most four test configurations, unit tests and logging from the first commit, and a testing guide for Charles (§6).
- **SVE from the start** (Charles, 2026-10-18): the slice is tested with SVE installed from the very first build; nothing in it may assume vanilla maps or items only (§6).
- **Slice art** (Charles, 2026-10-18): Element icons follow the placeholder decision in the project's art-sources notes (one stoppered vial recoloured per Element, with its Idylwild's Alchemical Codex rune, CC0); everything else uses open-license assets or the base game's own sprites. Commissioned art comes before the 1.0 publish, and all of it is commissioned, every item icon and the Element icons included; open-license art is placeholder only (Charles, 2026-10-21).

### From doc 22 · Execution Plan: Decisions locked, as last written

- **Build gate** (Charles, 2026-10-13): no branch, commit or PR for a build without Charles's explicit yes for that build. Bug reports and requests are diagnosed and answered only; any change they need becomes a to-do item. Builds are released in batches.
- **Plan first** (Charles, 2026-10-19): this plan is written and reviewed before any code or scaffolding.
- **Architecture** is doc 09 v1.0: the game-free `ValleyOpus.Engine`, the SMAPI mod as the adapter, `ValleyOpus.Tests` and `ValleyOpus.Tools`; CI builds and tests only the game-free projects, because the game's assemblies can't be redistributed (doc 09 §2).
- **Vanilla first, then widely used frameworks** (Charles, 2026-10-19; doc 09 §1a): a batch that adds a subsystem adds its doc 09 §1a row first.
- **Testing rules** (Charles, 2026-10-18; doc 11 §6): unit tests and logging from the first commit; at most four test configurations per build; configuration 1 runs chaining only, with no Automate; SVE installed is a test configuration from the first test build; every test build ships `TESTING.md`.
- **Co-op, split-screen and controller** (Charles, 2026-10-19; doc 17 §8b): groundwork built and code-reviewed in every batch; in-game runs deferred until Charles can run them; still 1.0 requirements.
- **Slice saves carry forward** (Charles, 2026-10-18): from the first build with fixed IDs, every save migrates into the next build (doc 17 §5).
- **D23 · Compiling** (Charles, 2026-10-19): a Remote Control session on Charles's computer compiles and zips each test build.
- **D24 · Three batches to build 1** (Charles, 2026-10-19): foundation and spikes, the bench and the line, the workshop (§3).
- **Spikes run before the code that depends on them**, and S11 (sort keys) runs before any item ID is fixed (doc 09 §11, §14).

### From doc 13 §4 · What was cut, and where its job went, as last written (moved 2026-12-28)

The machines doc 04 first proposed and rejected under A1, with where each job went.

| Doc 04 proposal | Now |
|---|---|
| Leaching Vat, Centrifuge, Digester, Steam Still | the **Process Vat**, with Vapor or Fulgur for Distillation and Separation |
| Alloy Press, Mould Press | one **Press** |
| Putrefaction Vessel, minor Conjunction | one **Hermetic Vessel** (light: Conjunction; dark: putrefaction) |
| Conjunction Altar, Fixing Altar | one **Ritual Altar**; Fixing is Coagulation with a Sal Fixum or Mercurius Fixus catalyst |
| Ritual Circle as a separate machine | the **Circle Sigil** arrangement around the altar |
| Cooling Coil (condensing mode switch) | cut: condensing products are Coagulation recipes on the Retort or Press |
| Salt Lamp (quality stabilizer) | cut: Sal Fixum as a catalyst does this per recipe (doc 12 §5) |
| Bellows (speed for residue) | the **Lightning Coil's overclock** |
| Flower-fed apparatus | an **adjacency Bonus condition** (crops or flowers with a tag within range 2) on the Athanor, Hermetic Vessel and Retort; flowers wilt as they feed, so it stays a real crop. No new machine |
