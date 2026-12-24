# ValleyOpus Plan

What we do next. Every gap between the [design](design/README.md) and what exists gets an item here; the design marks each open point in place as "Undecided: …, see Qn".

The prioritized list (Now, Next, Later, with PL ids) and Status are built in the next migration step. Until then, the work items carried over from doc 10 are listed unordered below the open questions.

## Open questions

Each question says what is open, the options, the recommendation, who settles it and what it blocks. Ids are never reused.

<a id="q1"></a>**Q1 · The order of the principles.** Doc 01's principles have no order as tie-breakers.
Recommendation: 1 compatibility stance (saves and other mods never break), 2 don't invalidate other content, 3 internal consistency, 4 approachability, 5 the four design pillars, 6 lore and worldbuilding, 7 the guiding star, 8 the inventory and balance rules.
Settles it: Charles. Blocks: nothing now; it settles future trade-offs. Marked in: doc 01 Principles.

<a id="q2"></a>**Q2 · Where darkness holds outside a Lab.** Darkness is Required for every putrefaction recipe, and doc 18 only guarantees a Lab's dark alcove tiles.
Options: (a) only the mod's painted dark tiles count (Lab alcoves, the restored Undercroft), and the tooltip names where they are; (b) also the Mines and unlit buildings at night; (c) also night outdoors and caves.
Recommendation: (a), the adversarial review's overview. Settles it: Charles (on a card). Blocks: putrefaction recipe content. Marked in: doc 12 §4.

<a id="q3"></a>**Q3 · Choosing a divination target.**
Options: (a) the player picks the target and the cost scales with distance (doc 16 §10's panel); (b) one is drawn at random at a flat price (what the sos.3 build does).
Recommendation: (a). Settles it: Charles (on a card). Blocks: divination pricing and hint content. Marked in: doc 07 Hints, doc 16 §10.

<a id="q4"></a>**Q4 · Drinks and Coffee.**
Options: (a) drinks share vanilla's one drink buff, so a new drink replaces Coffee (doc 15 §2 as written); (b) each drink has its own buff and stacks with Coffee (what sos.3 does).
Recommendation: (b), since Fixative and Volatile only work stacked. Settles it: Charles (on a card). Blocks: consumable rows. Marked in: doc 15 §2.

<a id="q5"></a>**Q5 · Early alchemy earning below the raw crop.** Base Tier 1 earns about 0.96× shipping the raw crop, and about 1.2× with the flower Bonus.
Options: (a) allowed, since money isn't the early hook (doc 06 Targets); (b) raise early markups to at least 1×.
Recommendation: (a). Settles it: Charles (on a card). Blocks: early price rows. Marked in: doc 06 Targets.

<a id="q6"></a>**Q6 · Trinkets before the trinket slot.** Vanilla's trinket slot opens only with Combat Mastery, but doc 14 §8 hands out the first trinkets in Fall Y1.
Options: (a) the weak tier ships as rings and vanilla's Mastery gate stays; (b) the first trinkets arrive later; (c) open the slot early.
Recommendation: (a), the adversarial review's default. Settles it: Charles. Blocks: combat rows, doc 14 §8. Marked in: doc 15 §5, doc 14 §8.

<a id="q7"></a>**Q7 · Terra Viva on sprinkled tiles.** Water retention does nothing there, so it is plain Quality Fertilizer.
Options: (a) accept it; (b) give it a second effect that still works on sprinkled tiles (a proposal is in the ideas backlog).
Recommendation: (b), since most mid-game fields are sprinkled. Settles it: Charles. Blocks: fertilizer rows. Marked in: doc 15 §4.

<a id="q8"></a>**Q8 · Fuel for lines that chain without Automate.** A Boiler refuels itself only from its own South chest (doc 13 §7), but in doc 18's Vapor spine each Boiler's South tile is its Vat, so those Boilers are refuelled by hand.
Options: (a) adopt the fuel route from the ideas backlog that fits the 3-row line; (b) accept hand refuelling; (c) change the spine layout.
Recommendation: (a). Settles it: Charles. Blocks: Lab line layouts. Marked in: doc 13 §7, doc 18 §2b.

<a id="q9"></a>**Q9 · Same-input mode switches.** Doc 13 §1 describes them, but the sos.3 base content has none (only a test fixture).
Options: (a) ship one in the base pack; (b) reword §1 so it doesn't promise one.
Recommendation: (a), picked in the content pass. Settles it: Charles. Blocks: nothing in code. Marked in: doc 13 §1.

<a id="q10"></a>**Q10 · The hearth corner.** Doc 18's T1 hearth corner can't be built as drawn.
Options: (a) redraw the layout; (b) move T1's hearth tiles so both hearth Alembics chain East with their chests outside line 1's power row.
Recommendation: (a), since it leaves the Lab map alone. Settles it: Charles. Blocks: the T1 Lab map. Marked in: doc 18 §2b.

<a id="q11"></a>**Q11 · A fresh machine and automation (D4).** A machine takes nothing from automation until it's set once by hand.
Options: (a) keep it; (b) run the first satisfiable recipe in codex order.
Recommendation: (a) until Charles has playtested it. Settles it: Charles, after playtesting. Blocks: nothing now. Marked in: doc 13 §6a.

<a id="q12"></a>**Q12 · What a discovery unlocks.** A Table discovery unlocks only its own recipe, revisited if completing the codex proves too slow.
Options: (a) keep it; (b) a discovery also unlocks the same output's twin route; (c) cheaper divination for already-known items.
Recommendation: (a) unless the balance pass shows a problem. Settles it: the balance pass, then Charles. Blocks: nothing now. Marked in: doc 07 Discovery gates automation, doc 12 §10.

<a id="q13"></a>**Q13 · How many custom effects.** The earlier 2–3 cap is suspended, and doc 15 §3a's catalogue is the 1.0 list for now. The registry handles any number, so this is content, not shape.
Options: (a) the full catalogue ships; (b) cut back to a capped list.
Recommendation: (a). Settles it: Charles. Blocks: effect and carrier rows. Marked in: doc 15 §3a.

<a id="q14"></a>**Q14 · Lightning Coil timing.** The Coil comes by letter after the next storm once the Cistern is restored.
Options: (a) keep it; (b) grant it with the room if a Winter Cistern feels too slow.
Recommendation: (a) until play shows otherwise. Settles it: the balance pass. Blocks: nothing now. Marked in: doc 14 §4.

<a id="q15"></a>**Q15 · The skill's display name.** Working name: Alchemy. The internal ID doesn't change.
Recommendation: keep "Alchemy"; doc 01 accepts names that overlap other mods. Settles it: Charles. Blocks: strings only. Marked in: doc 05 Player-facing spec.

<a id="q16"></a>**Q16 · Lark's family.**
Options: (a) Jodi's; (b) Pam's.
Recommendation: (a), since Lark's tone sits beside Vincent's. Settles it: Charles. Blocks: Lark's dialogue and schedule. Marked in: doc 08a §9.

<a id="q17"></a>**Q17 · Hesper's outdoor spot.**
Options: (a) the Mountain lake; (b) Cindersap Forest.
Recommendation: (a), a stargazer's spot, after a check against SVE's map edits. Settles it: Charles, then the touchpoint check (doc 17 §7a). Blocks: Hesper's schedule. Marked in: doc 08a §2, doc 17 §7a.

<a id="q18"></a>**Q18 · The capstones.** Which capstones 1.0 has, who hosts each and what each does. Possible hosts: Ivo (combat), Hesper (exploration), Dr. Sorenson (economy), Tobin (automation, possibly with Perpetuum Mobile), Oriel and Cyprian (the Lapis Philosophorum).
Recommendation: a capstone design pass (doc 19) once progression is coherent, starting from these hosts. Settles it: Charles. Blocks: Tier 3 content and the ending. Marked in: doc 02 Capstones, doc 03a Tier 2.

<a id="q19"></a>**Q19 · The workshop's floor plan.** It is one large rectangle; Charles wants something more interesting.
Recommendation: design it with the workshop art. Settles it: Charles. Blocks: the workshop map. Marked in: doc 14 §2.

<a id="q20"></a>**Q20 · Finch's wagon spot.** Out in the world, open with and without SVE. The sos.2 build puts it in Cindersap Forest beside the travelling cart's spot.
Recommendation: keep that spot after a check against SVE's Forest edits. Settles it: Charles, then the touchpoint check. Blocks: Finch's placement. Marked in: doc 17 §7a.

<a id="q21"></a>**Q21 · Relaxing the mine-drop restraint.** Few new monster drops or mine finds (doc 03b rule 1); this could loosen in mid-game if the Sympathetic Band and Lodestone Cairn ideas are approved.
Options: (a) keep the restraint; (b) relax it with those ideas.
Recommendation: (a) unless those ideas are approved. Settles it: Charles, when deciding those ideas. Blocks: nothing now. Marked in: doc 01 Inventory rule, doc 03b rule 1.

<a id="q22"></a>**Q22 · The late-game cap and condition stacking.** The 150% cap is to be revisited, and Tier 3 recipes that stack many conditions are a likely place to rebalance.
Recommendation: keep 150% and decide after the balance sweep reports how many days a year each recipe can run. Settles it: the balance pass, then Charles. Blocks: late price rows. Marked in: doc 06 Targets, doc 06 Other benchmarks.

<a id="q23"></a>**Q23 · Decomposition speed.** Placeholder times are Athanor 30 minutes and Calcinator 10; Charles wants decomposing quick. Open too: whether the Calcinator should arrive earlier.
Recommendation: keep the placeholders and judge both in playtesting. Settles it: the balance pass, then Charles. Blocks: nothing now. Marked in: doc 13 §3.

<a id="q24"></a>**Q24 · Boiler and Coil `MaxConsumers`.** The placeholder 4 never binds, since a source has only four sides, so Mechanist's extra neighbour (doc 05) can never apply.
Options: (a) set it below 4; (b) change the perk.
Recommendation: (a). Settles it: Charles. Blocks: power balance and the Mechanist perk. Marked in: doc 13 §5.

<a id="q25"></a>**Q25 · Late-game hooks.** Skull Cavern (deeper Ivo bounties, Shade hunting for Gloam Lanterns), Ginger Island (island ley nodes), the Volcano forge (an Ignis ritual site) and Mr. Qi (special orders paid in Qi Gems, a hard late recipe using Qi Beans or Radioactive Ore), with the source columns they add in doc 03.
Options: (a) all four; (b) a subset; (c) none in 1.0.
Recommendation: (a); Charles named these areas fair game for alchemy. Settles it: Charles. Blocks: late-game content. Marked in: doc 02, doc 03 Source-diversity rule, doc 15 §10.

<a id="q26"></a>**Q26 · Where capstone world changes may go.** Proposed rule (doc 02): only in places we own, on tiles no common mod edits, or through vanilla NPCs' dialogue, events and outfits; never redraw shared map areas; check each change against SVE, RSV and East Scarp. Doc 17 §7a's register already says "owned places only".
Recommendation: approve the rule. Settles it: Charles. Blocks: capstone design (Q18). Marked in: doc 02 Capstones.

<a id="q27"></a>**Q27 · Rules behind the substance assignments** (doc 03a): Aether stays arcane, Tier 1 runs on both lines, operation follows the classical process, and the other rules listed there.
Recommendation: approve as written; doc 13 may still move a row with a reason. Settles it: Charles. Blocks: content rows. Marked in: doc 03a Apparatus class.

<a id="q28"></a>**Q28 · Tier 2 recipes** (doc 03a's recipe column).
Recommendation: approve as the 1.0 starting set; the content pass may change a row with a reason. Settles it: Charles. Blocks: Tier 2 content. Marked in: doc 03a Tier 2.

<a id="q29"></a>**Q29 · Seed transmutation and the Radicula.** Seeds turned into another crop's seeds by ritual, and a small plant homunculus that tends one patch.
Options: (a) both in 1.0; (b) seed transmutation only; (c) neither.
Recommendation: (a): together they are the legal edge of living transmutation and a guiding-star use for cheap seeds. Settles it: Charles. Blocks: plant content and doc 01's Releases row. Marked in: doc 01 Releases, doc 03, doc 03a Tier 2, doc 03b census.

<a id="q30"></a>**Q30 · Stannum and Plumbum inputs.** Metallum + Tempestas on Thursday, and Metallum + Mors on Saturday.
Recommendation: approve. Settles it: Charles. Blocks: planetary-metal rows. Marked in: doc 03a Tier 2.

<a id="q31"></a>**Q31 · Tier 3 routes** (doc 03a).
Recommendation: approve as the starting set, revisited in the capstone pass (Q18). Settles it: Charles. Blocks: Tier 3 content. Marked in: doc 03a Tier 3.

<a id="q32"></a>**Q32 · The glazed décor set.** 2–3 crafted Furniture pieces made with Smaltum (such as a glazed urn, a glazed planter and a glazed-tile rug).
Recommendation: approve. Settles it: Charles. Blocks: décor rows and art. Marked in: doc 15 §9, doc 03b census.

<a id="q33"></a>**Q33 · The Wizard's story use of the ban.** He states it when the player first makes Anima, with the gravity of someone who has seen it broken.
Recommendation: approve. Settles it: Charles. Blocks: the Wizard's script. Marked in: doc 08 The forbidden arts.

<a id="q34"></a>**Q34 · Villager dialogue shift.** Dialogue shifts mildly once the player has made dark twins or filled a Gloam Lantern: curiosity from some, polite unease from others, never a friendship penalty.
Recommendation: approve. Settles it: Charles. Blocks: villager scripts. Marked in: doc 08 Alchemy's reputation.

<a id="q35"></a>**Q35 · The gift products.** Rosa Vitrea, Mel Vitae and Phiala Stellarum.
Recommendation: approve all three. Settles it: Charles. Blocks: gift rows and gift tastes. Marked in: doc 15 §7, doc 03b census.

<a id="q36"></a>**Q36 · Product names and working counts** (doc 15's content inventory).
Recommendation: approve as the working list; the content pass adjusts. Settles it: Charles. Blocks: product rows. Marked in: doc 15 Content inventory.

<a id="q37"></a>**Q37 · The shape of the Lab tier bonuses** (doc 18 §1). The balance sweep sets the numbers either way.
Recommendation: approve the shape. Settles it: Charles. Blocks: Lab rows. Marked in: doc 18 §1.

<a id="q38"></a>**Q38 · Lab exteriors.** The sprite grows taller and grander per tier, as the Big Shed's does.
Recommendation: approve. Settles it: Charles. Blocks: Lab sprites. Marked in: doc 18 §2.

<a id="q39"></a>**Q39 · Familiar meeting places.** The Undine's is the forest pond; the other three are open.
Recommendation: the content pass (doc 20) proposes places, each checked in the touchpoint register. Settles it: Charles. Blocks: Familiar meetings. Marked in: doc 18 §4, doc 17 §7a.

## Work items (carried from doc 10; they become PL items in the next step)

- **Content pass** (docs 19 and 20). Player-facing text names quality the vanilla way (doc 16 §2).
  - The six profession signature recipes, each with inputs and adjacency that overlap no existing recipe, and the odd-level conveniences at levels 1, 3, 7 and 9 (doc 05).
  - Effect and infusion carriers: which item carries each Prime's bonus, and recipes for the new items (Midas Draught, Hourglass, the worn and placed items, Brimstone Egg, Golden Fleece); Giant's Catalyst and Divining Rod rows; gift tastes for the gift products (doc 15).
  - Capstone effects for Perpetuum Mobile, Lapis Philosophorum and the other Tier 3 items (doc 19, after Q18).
  - Hint wording and counts per recipe (doc 20, from doc 07).
  - Bundle contents, rewards and NPC arrival scenes, and the contract-reward list (doc 20, from doc 14).
  - Slice scripts: the soft-start cutscene, the Furnace Room scene and the starter chain (doc 11); the opening cutscene spec (doc 02).
  - Familiar gift lists and heart events (doc 20, from doc 18).
- **Art and sound** (doc 21): icons, overlay shapes, chaining visual aids and the recipe-memory icon (doc 13 §6a, §7; doc 16 §5–§6), and the anticipation beat.
- **Balance pass** (doc 06): run the balance sweep; set every Lab, Familiar, perk and price number (docs 05, 15, 18); check that Lab T1's 25,000g in late Spring Y1 isn't too tight (the slice report measures it, doc 11 §1a); recalibrate the Tier IV bundles, whose stretch assumed a Fall Quarry bridge, though on the CC route it usually comes in Winter (doc 14 §3); Aether yield by source rarity, a trace from Solar and Void Essence and the bulk from Prismatic Shards and legendary fish (placeholder 1 : 15–20 per item; docs 03, 11, 14 §7).
- **Deferred in-game tests:** controller, split-screen and online co-op, including spikes S6 (codex snapping) and S7 (the smallest split-screen viewport), once Charles can run them (doc 17 §8b); spike S9's overlay frame time in a full T3 Lab.
- **Test plan:** pick the fertilizer mod and the machine-harvesting mod that stand in for their kind in test configuration 8, from the Nexus ranking (doc 17 §8).
- **Touchpoint register:** add Familiar meeting places, ley-node sites, hidden-area entrances and Hesper's spot as each is chosen (doc 17 §7a).
- **Dependency re-checks** (doc 09 §15): Stardew 1.7's status and what it changes for us; macOS and Linux; GMCM, Lookup Anything, Better Crafting and the three unchecked tie-ins; whether SpaceCore custom-skill XP feeds 1.6 Mastery XP, and whether Walk of Life's resets see SpaceCore professions (doc 05 Tech hooks).

## For Status (next step)

Carried from doc 10 so the Status build can confirm them against the code: the hold-up that pauses the clock passed in B1 (S5); the bundle board is our own menu (D20, S8); overlay frame time (S9) was measured with 50 apparatus in `alpha.2`; doc 17's test items are carried into each build's test plan (doc 17 §8c).

## 2.0

Approved for 2.0, to be sorted in the next step: arcane logistics (a second item route; Hesper teaches it; Phlogiston in it), tool and weapon forging (Orichalcum, Electrum and Magma uses), the brew map (a new operation with its own resolver, and brew-map potions), the ritual mini-game, prestige and Ultimate Mastery perks, content-pack professions, Lookup Anything recipe rules (doc 13 §6.6), flower-fed trickles (a world tap in a garden), blended late-game machines designed with the capstones, tie-in Familiars, Familiar heart perks and more Lab specializations, custom-effect bombs, integration packs beyond the four tie-ins (each its own test configuration), Table recipes with four or more inputs (no model change), more mod tie-ins by Nexus ranking, maybe an Essence Reservoir, and an endless long tail after the Great Work.

## Ideas

Not approved, so not in the design and never built. They live in the project's ideas backlog until the next step moves them here, along with the to-do list; the adversarial review's proposed fixes are among them.
