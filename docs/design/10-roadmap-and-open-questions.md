# 10 · Roadmap & Open Questions

Decisions made so far are in the [decision log](../archive/decisions.md).

## Version scope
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
| Plant transmutation (seeds, the Radicula) | ✓ (candidates) | |
| Ending | a definitive finished state (the Great Work) | an endless long tail |
| Reagent Satchel (item restraint for adventure-area drops only) | ✓ | maybe an Essence Reservoir |
| Directional chaining (West → East, South chests) | ✓ | |
| Arcane logistics | ✗ | ✓ |
| Tool and weapon forging (Orichalcum) | ✗ | ✓ |
| Potion Craft-style **brew map** | ✗ | ✓ (needs more design before it's scoped) |
| Commissioned art | before the 1.0 publish: all of it, every item icon and the Element icons included; open-license art is placeholder only (Charles, 2026-10-21) | |

**Release plan (Charles, doc 01):** what we call 1.0 is a **public beta**, released after a lot of polish. It ships as version 1.0.0, marked beta on Nexus. Success means technical polish, satisfying loops and a fun experience. After 1.0 the mod is maintained: game updates, bug fixes, new content and translations.

## Charles's action items
1. ~~**Nexus popularity export**~~: done (2026-10-14). Charles supplied the top-80 list; the targets are in doc 09.
2. ~~Full review of the design docs~~: done (2026-10-14, applied in v0.8).
3. ~~Answer the questions from the v0.6 pass~~: done (below).
4. **Rewrite the cutscene scripts** (Charles, 2026-10-20, after the sink-or-swim run: the draft dialogue is awkward). Doc 11's draft-scripts item.

## Open questions
The one list of everything still open, across all docs (collected in the 2026-10-18 cleanup sweep). Each doc's own Open questions section keeps its items with a tag and owner; when an item is settled, it is written into its owning doc and removed from both lists.

### Design questions still open
- `[blocks-content]` **Where darkness holds outside a Lab** (night outdoors, caves, unlit rooms), since darkness is Required for every putrefaction recipe. On a card to Charles (2026-11-11). The adversarial review's verdicts disagreed (03: only the mod's painted dark tiles; 06: also the Mines and unlit buildings at night); its overview takes 03's, which is the card's default. *Owner: doc 12.*
- `[blocks-content]` **Effect count:** the 2–3 cap stays suspended; doc 15 §3a's catalogue is the 1.0 list for now. *Owner: Charles (doc 15).*

### From the adversarial review (2026-11-11)
A one-time review tested six of the design's claims against the docs and the sos.3 build. Its verdicts are in the project files (`adversarial-review/`, overview in `00-cross-cutting.md`), and every change it proposes (build fixes, design changes, tests) is in the ideas backlog's "Ideas from the adversarial review" section; none is approved. Listed here are the places where a doc's text doesn't hold, or where the build and a doc disagree, each with the review's default.
- **On cards to Charles (2026-11-11):**
  - Where darkness holds outside a Lab (above).
  - `[blocks-content]` **Choosing a divination target:** pick it, with the cost scaling by distance (doc 07, doc 16 §10), or a random draw at a flat price (sos.3). Default: choose. *Owner: Charles (doc 07).*
  - `[blocks-content]` **Drinks and Coffee:** share vanilla's one drink buff (doc 15 §2), or stack as separate buffs (sos.3). Default: stack, since Fixative and Volatile only work stacked. *Owner: Charles (doc 15).*
  - `[blocks-content]` **Early alchemy below the raw crop:** base Tier 1 earns about 0.96× shipping the raw crop, and about 1.2× with the flower Bonus. Default: allowed, since money isn't the early hook (doc 06 Targets). *Owner: Charles (doc 06).*
- **Also open (no card; the ideas backlog holds each proposed fix):**
  - `[blocks-content]` **Trinket slot:** vanilla's opens only with Combat Mastery, but doc 14 §8 hands out the first trinkets in Fall Y1. Default: the weak tier ships as rings. *Owner: Charles (doc 15 §5).*
  - `[blocks-content]` **Terra Viva on sprinkled tiles:** its water retention does nothing there, so it is plain Quality Fertilizer (doc 15 §4). *Owner: Charles (doc 15).*
  - `[blocks-content]` **Fuel for lines that chain without Automate:** their Boilers can't refuel, since each Boiler's South tile is its Vat (doc 13 §7, doc 18 §2b(a)). *Owner: doc 13.*
  - `[blocks-content]` **Same-input mode switches:** doc 13 §1 describes them, but the sos.3 base content has none. *Owner: doc 13 and the content pass.*
  - `[blocks-content]` **Doc 18's hearth corner** can't be built as drawn on T1 (§2b(b)). *Owner: doc 18.*

### Gate checks from the Phase 4 docs (16 UX, 17 Multiplayer, Saves & Compat)
- **Doc 16:** merged (PR #17). Charles confirmed its defaults D15–D19 and decided no late-install fast start (2026-10-18); only art and sound remain (doc 21). Its gate checks became spikes S5–S9 (doc 09 §14): the hold-up pausing the clock passed in B1 (S5); codex snapping and the smallest split-screen viewport (S6, S7) wait with the deferred controller and split-screen runs; the bundle menu is D20 (S8); overlay frame time (S9) is measured with 50 apparatus in `alpha.2` and in a full T3 Lab later.
- **Doc 17:** merged (PR #16). Satchel storage (D10) and its other defaults (D11–D14) are confirmed; its test items are carried into each build's test plan (doc 17 §8c). New touchpoints (Familiar meeting places, ley-node sites, hidden-area entrances, Hesper's spot) join its register when chosen.

### Content pass (rows, docs 19 and 20)
- All player-facing text (scripts, hints, toasts, bundle slots, stage-advance lines) names quality the vanilla way: "base quality" and the silver, gold and iridium stars, never the stage names (doc 16 §2).
- The six profession signature recipes and the odd-level conveniences (doc 05).
- Effect and infusion carriers, Giant's Catalyst and Divining Rod rows, gift tastes for the three gift products (doc 15).
- Capstone effects (doc 19, from doc 15).
- Hint wording and counts (doc 20, from doc 07); bundle contents, rewards and arrival scenes; the contract-reward list (doc 20, from doc 14).
- Slice draft scripts: the soft-start cutscene, the Furnace Room scene and the starter chain (doc 11).
- Familiar meeting places, gift lists and heart events (doc 20, from doc 18).

### Balance pass (the sweep, doc 06)
- Table unlock scope: "only that recipe" is revisited if codex completion is too obnoxious (docs 07, 12).
- The Lightning Coil letter in Winter; grant it with the room if it feels too slow (doc 14).
- The 150% late-game cap is to be revisited later (Charles, doc 06); condition stacking (docs 02, 06).
- Every Lab, Familiar, perk and price number (docs 05, 15, 18).
- Lab T1's 25,000g in late Spring Y1 is tight; the slice report measures it (doc 11 §1a).
- Decomposition speed: placeholder times Athanor 30 minutes, Calcinator 10 (Charles wants decomposing quick, 2026-10-20); whether the Calcinator should also arrive earlier (doc 13).
- Boiler and Coil `MaxConsumers`: the placeholder 4 never binds, since a source has only four sides, so Mechanist's extra neighbour (doc 05) can never apply. Set it below 4 or change the perk (doc 13; adversarial review, 2026-11-11).
- Tier IV's stretch assumed a Fall Quarry bridge; on the CC route the bridge usually comes in Winter, so the Tier IV bundles need recalibrating (doc 14 §3).
- Aether yield by source rarity: a trace from Solar and Void Essence, the bulk from Prismatic Shards and legendary fish (placeholder 1 : 15–20 per item; doc 11, for docs 03 and 14 §7).

### Deferred design passes (agreed to come later)
- Opening cutscene spec (doc 02).
- Capstones, once progression is coherent (doc 19).
- Skill display name (working name: Alchemy).
- Lark's family (Jodi's or Pam's) and Hesper's outdoor spot.
- A more interesting workshop floor plan; one big rectangle for now (Charles, 2026-10-20; doc 14 §2).
- Finch's wagon spot, open with and without SVE (doc 17 §7a).
- Mine-drop restraint may relax if the Sympathetic Band and Lodestone Cairn (ideas backlog) are approved for mid-game (docs 01, 03b rule 1).

### 2.0
Collected in the version-scope table above and tagged `[2.0]` in each doc: arcane logistics, forging, the brew map, the ritual mini-game, prestige perks, Lookup Anything recipe rules, flower-fed trickles, tie-in Familiars and more Lab specializations, custom-effect bombs.

## Upcoming tasks
- Execution: the three batches to build 1 in [doc 22](22-execution-plan.md), each released by Charles's yes. B1 and B2 are merged; B3 is next.
- Balance sweep tooling (doc 06), including the item census (doc 03b).
- Lore check: read the vanilla and SVE wiki entries for every villager with a planned alchemy angle (doc 08), and the Alecto the Witch, Ridgeside Village and East Scarp pages for tie-in spots and map edits to avoid.
- Verify the CC-opening event ID and the Quarry bridge and bus repair flags (both CC and Joja routes). The Town warp behind the CC is settled (spike S13: Town 53,9, vanilla and SVE).
