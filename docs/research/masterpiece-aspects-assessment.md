# What makes players call a mod a "masterpiece", and where ValleyOpus stands

*Moved from the project files on 2026-12-28. Background research, not design: where it and the [design](../design/README.md) differ, the design wins.*

Date: 2026-10-19. Read-only assessment against `docs/design` on `main` of CharlesDR/ValleyOpus (docs 00–18).

## How this was put together

The aspects come from player and press commentary on mods that are routinely called masterpieces: Stardew Valley Expanded, Ridgeside Village, East Scarp, Visit Mount Vapius, Wildflour's and Cornucopia's artisan mods, UI Info Suite, Minecraft's Create, and Skyrim's Enderal. Web results on the exact word "masterpiece" were thin and partly low quality, so the list also leans on recurring themes in Nexus and Reddit comments generally, and on the earlier research in `docs/research/comparators-and-concepts.md`. Treat it as a well-informed synthesis rather than a measured survey.

One caveat matters more than any rating below: players praise what they *experience*. A design doc can put a mod on track, but polish, writing and art are judged only in play. "On track to excel" means the design makes excellence likely, not that it is achieved.

Ratings: **Excel** = on track to excel · **On track** = covered, nothing standing out yet · **Gap** = known need with no plan · **Not yet** = not addressed (or deliberately scheduled later).

## Summary

**17 aspects. Excel: 7 · On track: 8 · Gap: 1 · Not yet: 1.**

| # | Aspect players praise | Rating | Where the design supports it |
|---|---|---|---|
| 1 | Depth and possibility ("tools, not solutions") | Excel | 12, 13, 03a, 01 |
| 2 | Discovery and wonder | Excel | 07, 16 §celebrations, 01 |
| 3 | Learnable in the game, no wiki needed | Excel | 16, 13 §readable, 08a (Finch) |
| 4 | Respects the base game's balance | Excel | 06, 15, 01 |
| 5 | Works with the rest of the mod ecosystem | Excel | 09, 17 |
| 6 | Safe for saves, safe to uninstall | Excel | 17, 00 S3 |
| 7 | Accessibility and quality of life | Excel | 16, 03b |
| 8 | Feels like it belongs in vanilla | On track | 08 tone, 16, 06 |
| 9 | Story, characters and writing | On track | 08, 08a |
| 10 | Content volume and a long tail | On track | 03a, 02, 14, 15 |
| 11 | A real ending and payoff | On track | 08 §Ending, 14, 02 |
| 12 | Stability, polish and performance | On track | 11 §6, 09, 12 risks |
| 13 | Configurable without being fiddly | On track | 16 settings, 17, 06 |
| 14 | Multiplayer, split-screen, controller | On track | 17, 16, 11 |
| 15 | Translations | On track | 09, 16 |
| 16 | Active, responsive author and updates | Gap | 10 (one line) |
| 17 | Cohesive art and audio | Not yet | 00 (doc 21), 01, 10 |

## Aspect by aspect

### 1. Depth and possibility — Excel
**What players say:** Create's fans name "possibility" as its defining trait: simple parts that combine into many setups, with the player inventing the solution. They criticise add-ons that hand over solutions instead.
**ValleyOpus:** adjacency-driven recipes and directional chaining (doc 13), the condensed apparatus set where arrangements drive processes (doc 12, decision A1), sidegrades over upgrades (doc 01 pillar 3), mechanical vs arcane as separate axes, and the recipe uniqueness rule that keeps every layout deterministic (doc 13 §1a). This is the mod's strongest card.

### 2. Discovery and wonder — Excel
**What players say:** the "aha" moment; and the warning from the Alchemy Factory review that alchemy without wonder becomes a "medieval sweatshop simulator".
**ValleyOpus:** discovery over shopping (doc 01 pillar 4), three celebration tiers (doc 07, doc 16), automation that only runs discovered recipes, residue-funded divination, a per-farm secret recipe, the codex with "???" rows.

### 3. Learnable in the game — Excel
**What players say:** Create's in-game Ponder scenes get as much credit as the machines; East Scarp is criticised for confusing, wiki-dependent event triggers.
**ValleyOpus:** "learnable by looking" is doc 16's stated goal; chaining must be readable without a wiki (doc 13); the Finch and the planetary-weekday hints are in-world channels (doc 08a); hint text for near-miss arrangements (D5). Watch item: every unlock trigger should be hinted in-world, given the East Scarp complaint.

### 4. Respects the base game's balance — Excel
**What players say:** SVE is praised for adding without overshadowing; mods that trivialise the economy are called cheats.
**ValleyOpus:** early game favours kegs and jars, a 150% ceiling over vanilla machines with heavy investment (doc 06), SVE consumables as the top-end ceiling, outputs that matter outside the mod (doc 15).

### 5. Works with the mod ecosystem — Excel
**What players say:** a big mod should either build on popular mods or let them integrate cleanly (Nexus forum consensus).
**ValleyOpus:** tag-driven decomposition so any mod's items work (doc 17 §c), Automate, Lookup Anything, SVE, Ridgeside, East Scarp and Alecto tie-ins chosen from the Nexus top-80 (doc 09), a numbered compatibility test matrix (doc 17), and SVE in testing from the first build.

### 6. Safe for saves — Excel
**What players say:** reviewers and commenters warn off mods that break saves; uninstall safety lowers the barrier to trying.
**ValleyOpus:** uninstall leaves the farm clean (Labs disappear, workshop entrance stops; doc 00 S3, doc 17), save schema versioning from day one (doc 11), version-mismatch handling and read-only loading of newer saves (D12, D13).

### 7. Accessibility and quality of life — Excel
**What players say:** UI Info Suite style comments: "this should be in the base game". Inventory bloat is a frequent complaint about content mods.
**ValleyOpus:** shape-and-colour for colour-blind players and a reduced-motion setting (doc 16), the Reagent Satchel and item budget against inventory bloat (doc 03b), clock freeze during blocking animations, controller from the start.

### 8. Feels like it belongs in vanilla — On track
**What players say:** the single most repeated SVE compliment ("feels like an official expansion"); Ridgeside is sometimes called "a separate place".
**ValleyOpus:** PG-dark tone close to vanilla (doc 08), vanilla UI paths for toasts, hold-up pose and star icons (doc 16 §2: no internal stage names in-game), lore that never contradicts vanilla or SVE (doc 08). Not Excel yet because the look and the writing, which carry most of this impression, are unwritten (see 9 and 17).

### 9. Story, characters and writing — On track
**What players say:** SVE and Ridgeside fans cite heart events, characters with depth, and dialogue that sounds like ConcernedApe.
**ValleyOpus:** a full arc to an ending (doc 08), an approved cast with naming rules (doc 08a), Evelyn's slow reveal, Sorenson's questline. Not yet specified: friendship depth for the new cast. Heart events are mentioned for only a few characters and the Familiars; the rest waits on doc 20 scripts. Worth deciding how many heart events each new NPC gets before doc 20 starts.

### 10. Content volume and a long tail — On track
**What players say:** "hundreds of events", replay value; Vapius and Wildflour praised for bundles that change the town.
**ValleyOpus:** the substances catalog (03a), Year 1 seasonal rollout into a Year 2 Great Work (doc 02, 08), restoration bundles that stretch the player (doc 14), the seeded secret recipe for replay. Volume is reasonable for a systems mod; it will not match SVE's scale and doesn't need to.

### 11. A real ending and payoff — On track
**ValleyOpus:** the Great Work ending with arcs resolved and the valley changed (doc 08 §7), the Great Work Chamber (doc 14), multiple capstones with tradeoffs (doc 02). Capstone specifics come after the architecture gate.

### 12. Stability, polish and performance — On track
**What players say:** "stability and polish are 1a and 1b, everything else is gravy" (Nexus forum).
**ValleyOpus:** unit tests and logging from the first commit, TESTING.md every build, a four-config test rotation (doc 11 §6), resolver caching for Automate load (doc 12 risks), the beta-first release plan (doc 10). There is no explicit performance budget (for example, worst-case tick cost with many Labs under Automate); worth adding at the architecture gate.

### 13. Configurable — On track
**ValleyOpus:** GMCM settings table with scope per player or host (doc 16), economy knobs with balance targets at defaults (doc 06, U3), host settings rule in multiplayer (D11).

### 14. Multiplayer, split-screen, controller — On track
**ValleyOpus:** shared codex, per-player Satchel, host rules (doc 17), controller in every menu (doc 16). In-game tests are deferred until Charles can run them, so this cannot be Excel until they happen.

### 15. Translations — On track
**ValleyOpus:** i18n from day one (S4, doc 09); translations themselves come after 1.0 (doc 10).

### 16. Active, responsive author — Gap
**What players say:** long-lived favourites (SVE above all) are praised for updates after each game patch, changelogs, and an author who answers bug reports.
**ValleyOpus:** doc 10 says the mod is maintained after 1.0 (game updates, fixes, content, translations), and TESTING.md has a bug template. There is no plan for the public side: Nexus page and in-mod player guide, changelog convention, where players report bugs, how compatibility reports are triaged, or how 1.7 breakage is handled publicly. This could be a short release-and-support doc before the public beta.

### 17. Cohesive art and audio — Not yet
**What players say:** art that matches vanilla is the first thing screenshots and reviews judge; mismatched sprites are one of the most common complaints about otherwise good mods.
**ValleyOpus:** deliberately scheduled for doc 21 after the gate, with placeholders until commissioned art before the 1.0 publish (doc 00, 01, 10) and the art license and icon rules already set. It is the largest risk to aspect 8, so commissioning lead time is worth planning early.

## Sources
- [PC Gamer: The Stardew Valley Expanded mod feels like a proper expansion](https://www.pcgamer.com/au/the-stardew-valley-expanded-mod-feels-like-a-proper-expansion)
- [Sportskeeda: top expansion-like Stardew mods](https://sportskeeda.com/esports/top-5-expansion-like-mods-stardew-valley-add-new-locations-npcs)
- [Stardew forums: "East Scarp is driving me nuts"](https://forums.stardewvalley.net/threads/east-scarp-is-driving-me-nuts.31461/latest)
- [Steam discussion on expansion mods](https://steamcommunity.com/app/413150/discussions/0/4297067919531653555)
- [Steam discussion on Cornucopia and Wildflour](https://steamcommunity.com/app/413150/discussions/0/8059829384741461406)
- [Nexus forums: most important mod qualities](https://forums.nexusmods.com/topic/679066-most-important-mod-qualities)
- [moddex.gg: Create reviews](https://moddex.gg/mod/create/reviews/3422)
- [PC Gamer: Enderal review](https://www.pcgamer.com/uk/enderal-the-shards-of-order-skyrim-mod-review)
- [RPG Site: Enderal Forgotten Stories](https://www.rpgsite.net/feature/8322-enderal-forgotten-stories-isn-t-a-just-a-mod-for-skyrim-it-s-a-damn-good-rpg-in-its-own-right)
- Internal: `docs/research/comparators-and-concepts.md` (Alchemy Factory review, SVE, Wizardry)
