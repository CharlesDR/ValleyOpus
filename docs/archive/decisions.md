# Decision log

Decisions about what ValleyOpus is and how it is built. The design docs state the current rules; this file is history. Read it only to settle which statement is newer or to look up an id.

New entries go at the top of the log: the date, the id if there is one, the decision in one or two lines, and the decision it replaces. Old entries stay as written.

Doc 00's scope-lock ids (S1–S5, R1–R5, A1–A2, P1–P4, U1–U3) are written "doc 00 S1" and so on, because spikes S1–S20 (doc 09 §14) use the same letters.

## Log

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
