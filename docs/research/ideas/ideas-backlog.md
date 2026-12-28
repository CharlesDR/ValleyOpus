# Ideas backlog (moved from the project files)

Copied word for word from the project's `ideas/backlog.md` on 2026-12-24, when the plan took over its job. The approved sections (the thematic bonuses and animal infusions) are already in doc 15; everything else is listed one line each under the plan's Ideas, and nothing here is approved.

---

# Ideas backlog

Ideas waiting for Charles's picks. Nothing here is approved until it moves into a design doc.

## Thematic bonus effects (brainstorm 2026-10-16, thread "Thematic bonus effects")

**STATUS: APPROVED (Charles, 2026-10-17 01:30) and INTEGRATED into doc 15 §3a and §7a (PRs #9 and #11); the doc is now authoritative and this section is the brainstorm record.** Everything in this section is approved except the "Long list". That includes the picks, the prioritized items, Planetary Influence, the Prime and famous-substance bonuses, the animal infusions (with their guardrails), and the "Not picked from the first shortlist (kept)" items. Main targets: doc 15 (effects, trinkets, rings, the infusion family, and the plants-only line), doc 07 (Lunar Dream hints), doc 19 (capstone tiers) and doc 06 (balance rules). Numbers stay placeholders for the sweep.

Goal (Charles): effects beyond vanilla buffs so potions, tools/artifacts, trinkets and food feel distinct.
Balance baseline (Charles, 2026-10-16): early and mid game benchmark against vanilla; the late-game top end is set by SVE's consumables and equipment. Combat cap, plants-only, perks-only-add and doc 06's economy caps still apply.
Scope note: doc 15 P2's cap of 2–3 custom effects is SUSPENDED (Charles, 2026-10-16) until the sense of scale is dialled in; the effect registry in doc 15 §3 already supports it (one handler, many parameterised rows).

Numbers in every table are placeholders for the balance sweep.
Feasibility key: **D** = data only (vanilla buff fields) · **L** = light C# (an event hook, tooltip or per-tick check on the handler path doc 15 §3 already needs) · **H** = Harmony patch on vanilla behaviour (more test cost, mod-conflict risk). Custom buffs and trinket effects all need our C# (SpaceCore not required; trinkets use one `TrinketEffect` subclass).

### Picked by Charles (2026-10-16): #1, #2, #3, #5, #7, #8, #10
Every picked effect is **tiered**: one effect row with a numeric strength, plus a secondary augmentation that only the strong tier gets. The weak tier goes on early items (an early ring, a Tier 1 drink); the strong tier goes on late items and capstones. Early and mid tiers are benchmarked against vanilla; the strong tier against SVE's late consumables and equipment.

| # | Name | Carrier | Weak tier | Strong tier (adds) | Theme | Feas. | Feeds |
|---|---|---|---|---|---|---|---|
| 1 | **Fixative** | drink from Sal Fixum; later Mercurius Fixus | pauses your food and drink buff timers for 2 min | 8 min, and your debuffs' timers run twice as fast | coagula: fixing the volatile | L | doc 15 §3 |
| 2 | **Volatile** | drink from Mercurius Currens | active buffs' stats ×1.5, remaining time halved | ×2, and time only drops by a third | solve: the pair to #1 | L | doc 15 §3; combat cap |
| 3 | **Lunar Dream** | food or drink from Luna, taken before bed | a vague codex hint toward one undiscovered recipe | a precise hint (names one input), and sleep restores +10% extra energy | dream divination, Hesper | L | doc 07 hints |
| 5 | **Undine's Gift** | drink from Ros Maialis | 50% chance each watering uses no water | no water used, and each swing waters one extra tile | water elemental | L | doc 15 §2 |
| 7 | **Vial Pendant** (trinket) | crafted trinket | below 25% health, auto-drinks one Elixir (once per 3 in-game hours) | below 35%, once per hour, and the drink also grants Cleanse | the alchemist's emergency vial | L | doc 15 §5 |
| 8 | **Smouldering Censer** (trinket) | crafted trinket | Glow, plus burn damage to every monster in a small radius | wider radius, and burning monsters move slower | Ice Rod's fire twin | L | doc 15 §5 |
| 10 | **Planetary Influence** (rings) | see the section below | | | | L | doc 15 §3/§5, Agnes |

### Prioritized by Charles (2026-10-17)
| Name | Carrier | Weak tier | Strong tier (adds) | Notes | Feas. |
|---|---|---|---|---|---|
| **Midas Draught** | drink, mid-late game (Aurum or Metallum line) | 5% chance mined ore comes out one metal higher (copper → iron → gold) | 12%, and gold can become iridium at a lower chance | doc 06 economy check on ore value | L |
| **Ouroboros Ring** | ring | items you trash return as Caput Mortuum, and each monster kill restores 1 energy | each kill restores 3 energy and 1 health, and an expiring buff refunds a little energy | the cycle: nothing is wasted | L |
| **Rebis Amulet** | trinket or ring (Sol + Luna) | by day Attack +6%; by night Defense +2 | Attack +15% / Defense +4, and at dusk and dawn both apply for an hour | time of day is partly uncontrollable, so a small control premium applies | L |
| **Azoth Diffuser** | an Azoth infusion that you place; lasts a few days, then crumbles to Caput Mortuum | every machine (vanilla, modded and ours) within radius 7 works 10% faster | 25% | radius is a config setting, default 7 (Charles, 2026-10-17); placing it removes the incentive to stand in the Lab; it speeds up kegs too. **Indirect-benefit rule (Charles, 2026-10-17):** boosters like this use looser balance rules than direct producers, and several in the same area don't stack (a machine takes only the strongest one in range) | L |
| **Ever-burning Lamp** | placeable, very expensive (Flamma Viva fuel, the flame that never goes out) | any crop within a small radius keeps growing out of season, winter included | a larger radius | by winter most players already have the greenhouse, so it adds flexibility rather than power | H (per-tile season check) |

**Hourglass of Mercury (prioritized; single-player only, Charles 2026-10-17).** A late-game drink: the clock runs 25% slower for a while (strong tier: 40%). It does nothing when farmhands are connected, because the multiplayer clock is shared. It still needs a compatibility test with TimeSpeed, which drives the same timer. Feas. L–H.

### Planetary Influence: one effect that changes with the weekday
One effect row; its buff on any day comes from that day's planet. The weak version is an early ring (cheap metal, e.g. **Planetary Band**); the strong version is a late capstone ring (e.g. **Ring of the Seven**, from all seven metals plus Aether). Stardew's week starts on Monday. It's a worn item, not a recipe, so the weekday rule for automated recipes doesn't apply.

| Day | Planet · metal | Theme | Weak ring | Strong ring (adds) |
|---|---|---|---|---|
| Mon | Moon · Argentum (silver) | tides, night, water | Fishing +2 | Fishing +4, and treasure chance up |
| Tue | Mars · Ferrum (iron) | war | Attack +8% | Attack +20%, and crit power up |
| Wed | Mercury · Mercurius (quicksilver) | swiftness, messengers | Speed +0.75 | Speed +1.5, and tools charge faster (the "Quicksilver Hands" idea) |
| Thu | Jupiter · Stannum (tin) | fortune, bounty, storms | Luck +1 | Luck +3, and a small chance of an extra crop at harvest |
| Fri | Venus · Cuprum (copper) | love, beauty, flowers | friendship from gifts and talk +15% | +35%, and one gift that day doesn't count toward the two-per-week limit |
| Sat | Saturn · Plumbum (lead) | endurance, time, the harvest god | tools cost 15% less energy | 35% less, and Defense +3 |
| Sun | Sun · Aurum (gold) | light, vitality | Glow and Farming +1 | Farming +3, and slow health regeneration |

**Control premium (Charles, 2026-10-16):** an effect that depends on something the player can't control (weekday, weather, season, moon) counts as having a malus. It can be planned for, but the player has to plan to get the full benefit, so it needs a better outcome to be worth it. Placeholder: about ×1.5 the size of an always-on effect of the same tier. The numbers above already include it. Friday's flower-quality bonus was cut because the Botanist profession already makes forage iridium.

Balance note: the strong ring's daily peak (Tuesday attack) is checked against the combat cap and SVE's late rings. Players can plan around the week, which is the point.

### Animal infusions (new output category, Charles 2026-10-17)
A one-time item fed to a farm animal the same way as **Golden Animal Crackers**; the animal keeps the effect permanently. This relaxes doc 01's plants-only rule a little, with care.

**Guardrails (confirmed by Charles, 2026-10-17):**
1. An infusion changes **how an animal lives or what it gives**, never **what it is**: no change of species, body, size or mind, and nothing is created or animated.
2. It is a **tonic, not a transformation**: flavour text speaks of health, vigour and attunement.
3. **One infusion per animal**, in its own slot (separate from the Crackers). A Panacea washes it out, so the choice is reversible.
4. A subtle visual tell (a faint shimmer in the animal's colour), and the animal's info card shows the infusion.
5. Hand-made only (✋), since each one is a deliberate choice for one animal.

**Direction (Charles):** the first set was dull. Build infusions from substances with no use yet, so animals do or produce things they normally don't. Kept: Featherlight. Draft 2 below gives every dead-end substance from doc 15's audit a use.

| Infusion (working name) | From | Animals | Weak tier | Strong tier (adds) | Flavour | Feas. |
|---|---|---|---|---|---|---|
| **Featherlight** *(kept)* | Pneuma | birds, rabbits | rare drops come more often (Duck Feather, Rabbit's Foot) | a small chance of a second drop | breath, lightness | L |
| **Gizzard Stones** | Vitreus | chickens, ducks | now and then leaves a quartz or common mineral with its eggs | rarer gems and geodes | real birds swallow stones; here they come out polished | L |
| **Ember Snout** | Magma | pigs | some days digs up Coal or Cinder Shards instead of a truffle | Fire Quartz and Magma Caps too | pigs root for heat as well as truffles | H (truffle hook) |
| **Tidecaller** | Hydragenum | ducks | after a day outside near water, leaves seaweed, clams or a small fish by the coop door | crab-pot catches and an occasional rarer fish | "water-silver": the duck at one with the pond | L–H |
| **Projection** | Mercurius Currens | all | small chance the produce comes out already processed (milk → cheese, wool → cloth, egg → mayonnaise) | higher chance, and it can be gold quality | the projection agent, ripening matter in the body | L; doc 06 check (skips a machine) |
| **Warmblood** | Phlogiston | all | the animal heats its building like a Heater, and the animals near it stay content in winter | a hen sometimes lays a Fried Egg, already cooked | "fire that moves" carried in the blood | L |
| **Iron Stomach** | Vitriol | goats | eats a stone now and then and leaves copper or iron ore | gold ore, rarely | goats eat anything; the Green Lion devours metal | L; doc 06 ore check |
| **Golden Fleece** (Vellus Aureum) | Aqua Regia | sheep | wool sometimes comes threaded with gold: a Gold Ore or two alongside it | a rare Golden Fleece, a high-value sellable and gift | the fleece read as an alchemical allegory (flavour-text nod only) | L |
| **Brimstone Egg** | Sulphur Vivum | chickens | sometimes lays a Brimstone Egg: decomposes into extra Sulphur and Ignis, or crafts into a Cherry Bomb | crafts into a Bomb, and it decomposes better | rotten eggs smell of sulphur, after all | L |
| **Void-touched** | Tenebrae | chickens, ducks | sometimes lays a Void Egg (the bird stays what it is) | Void Essence now and then | the Witch's art; a nod to the vanilla void chicken without changing the bird | L |
| **Kindred Spirit** | Spiritus | all | at full hearts, now and then brings you a forage item like a pet does | rarer finds, and Junimo-favoured items | a spirit companion in a farm animal | L |
| **Frostcoat** | Gelum | cows, goats | in winter, milk sometimes comes as Ice Cream | in every season | salt-ice freezing mixtures | L |

Dead-end substances now covered: Pneuma, Vitreus, Magma, Hydragenum, Mercurius Currens, Phlogiston, Vitriol, Aqua Regia, Sulphur Vivum and Tenebrae (all ten in doc 15's audit).
Balance: Iron Stomach, Golden Fleece, Projection and Ember Snout make money and must be checked against doc 06 (per animal-day against the animal's normal produce value). One infusion per animal keeps any one of them from stacking.
Implementation: per-animal `modData` holds the infusion; produce, truffle and day-update hooks need Harmony on FarmAnimal (the Crackers flag is hard-coded, so we can't reuse it).

### Brainstorm: one bonus per Prime
Each scales numerically and has a strong-tier augmentation. **(=)** marks an overlap with the effects above.
| Prime | Bonus | Weak tier | Strong tier (adds) | Overlap |
|---|---|---|---|---|
| **Ignis** | **Kindled**: your hits set monsters burning | small burn on 20% of hits | burn on every hit, and you take no lava or burn damage (the old "Salamander Skin") | (=) Censer #8 |
| **Aqua** | **Undine's Gift** | chance of free watering | always free, plus one extra tile | (=) #5 |
| **Terra** | **Stonesense**: rocks give more | chance of an extra ore from stones | higher chance, and rocks break in one hit | Divining Rod idea |
| **Aer** | **Tailwind**: grass and crops don't slow you | Speed +0.5 and no slowdown | Speed +1, and forageables on screen sparkle | (=) Wednesday |
| **Sal** | **Fixative** | pauses buff timers | longer, debuffs end faster | (=) #1 |
| **Sulphur** | **Eruption**: brimstone, the volcano's fire | 5% chance a broken stone bursts and breaks the stones around it | 15% and a wider burst that also damages monsters; extra Cinder Shards in the volcano | mining; distinct from Ignis's burn |
| **Mercurius** | **Volatile** | stronger, shorter buffs | stronger, less time lost | (=) #2 |
| **Aether** | **Quintessence**: the fifth binds the four | your other alchemical effects are 10% stronger | 25% stronger, and Luck +1 | multiplies all of the above |

### Brainstorm: famous substances
| Substance | Bonus | Weak tier | Strong tier (adds) | Overlap |
|---|---|---|---|---|
| **Lapis Philosophorum** | **Transmutation** (lead into gold) | 5% chance an item you pick up comes out one quality higher | 15%, and mined ore can come out one metal higher | capstone, doc 19; "Midas" idea |
| **Elixir of Life** (Elixir) | **Vitality** | slow health regeneration | faster regeneration, and Max Health +X while active | (=) Sunday |
| **Cinis Phoenicis** | **Second Wind** (doc 15) | survive one knockout at low health, then Weakness | survive at higher health, no Weakness | doc 15 §3 |
| **Panacea** | **Cleanse** (doc 15) | removes debuffs | also immune to new debuffs for a while | (=) Vial Pendant strong tier |
| **Alkahest** | **Dissolution**: the universal solvent | stones, wood and weeds break in one hit for N swings | longer, and stumps and boulders too | (=) Terra strong tier |
| **Azoth** | **Quickening**: the universal agent | see **Azoth Diffuser** in the prioritized section | | |
| **Sal Marinum** (Brine) | **Savour**: seasoning (moved from Sulphur) | cooked food restores 15% more energy and health | 30% more, and food buffs last 25% longer | food family |
| **Mandrake / Radicula** | **Shriek** (companion) | the plant companion stuns nearby monsters now and then | more often, wider radius | old #9 |
| **Ectoplasm** | **Spectral**: pass through monsters | no contact damage for a few seconds after you're hit | longer, and ghosts ignore you | Witch quests |
| **Aqua Vitae** | **Good Cheer** | friendship +5% while active, no Tipsy | +15%, and Luck +1 | (=) Friday |

### Not picked from the first shortlist (kept)
Salamander Skin (#4, now the Ignis strong tier), Quicksilver Hands (#6, now Wednesday's strong tier), Mandrake Sprout (#9, now the Radicula row above), Giant's Catalyst (#11), Divining Rod (#12).

### Long list (not recommended for 1.0, kept for later)
- **Exchange Tincture**: when energy runs out, health pays instead (equivalent exchange). L. Risky for pacing.
- **Scrying Draught**: geode tooltips show their contents. L. Cute but trivialises geode gambling.
- **Windsight** (Sylph): forageables on screen sparkle. L.
- **Hermetic Mirrors**: a linked pair of placed mirrors that warp between each other ("as above, so below"). H, overlaps warp totems.
- Custom-effect bombs (Miasma smoke, frost) are already `[2.0]` in doc 15.

## Ideas from Charles's doc 15 review (2026-10-17)
Waiting for Charles's picks unless marked approved. Numbers are placeholders.

### Sympathy: the remote-pickup ring and its anchor (Charles's idea; names proposed)
- **Effect: Sympathy.** While the **Sympathetic Band** (ring) is worn, items can be picked up even when the inventory is full; those go to a chest touching the **Lodestone Cairn** (placeable), cardinal or diagonal. When every chest around the Cairn is full, the ring stops working and items stay on the ground as usual, until space opens up.
- **New Element: Vinculum (Bond)** = Spiritus + Mercurius Currens, Conjunction, minor arcane. "Spirit carried by the messenger metal": a link between two places. It's a Tier 2 compound that fills the grid without touching a Tier 1 cell. Both the ring and the Cairn are crafted from it, so the item is reachable mid-game (Spiritus needs Aether, so it lands after the first Aether sources).
- **Rules (proposals):** one Cairn per ring, set by using the ring on the Cairn; the Cairn may be in any location, including a Lab; multiplayer, each player's ring keeps its own link. Items that wouldn't fit in a chest (tools, furniture) stay on the ground.
- **Knock-on (Charles):** if this lands mid-game, the "few new mine drops" restraint (doc 01, doc 03b rule 1) can relax.
- Feas.: L–H (a pickup hook when the inventory is full).

### Garden Hearth: the all-in-one lamp (Charles's idea; name proposed)
- An even more expensive placeable that combines the **Ever-burning Lamp** with an aquatic Element (proposal: **Ros Maialis**, the dew). In radius 1 it keeps crops growing out of season, waters them each morning, and repels crows. Radius 1 only for now. **Mark for close review in the balance pass.**
- **Capstone concept (added, replaces nothing):** a capstone whose reward is the ability to make Garden Hearths. Doc 19 decides.

### Ore processing line (Charles's idea)
- Higher effort, higher output, like Satisfactory alternates or Minecraft ore-doubling mods. Vanilla Furnace: 5 ore to 1 bar. Proposal: ore + Aqua Fortis (Dissolution) → ore solution; Separation (Fulgur, or the Retort) → a purer concentrate; Coagulation → bars at about 4 ore per bar. A late step with Aqua Regia or Vitriol reaches about 3 per bar. Each extra step costs time, tiles and Elements, which is the trade. This also gives Vitriol and Aqua Regia a recipe downstream. Checked against doc 06 per ore and per tile.

### Bombs: the three best ideas (inspired by Witcher bombs, Atelier's utility bombs, and Terraria's specialist explosives)
- **Prospector's Charge** (Terra + Metallum line): a shaped charge that breaks every stone in a short cone in front of you and gives a higher chance of ore from them, but does no damage to monsters. A miner's tool that stays out of combat balance.
- **Dragon's Breath** (Miasma + Phlogiston; after Witcher's "Dragon's Dream"): leaves a lingering cloud that slows monsters inside. Any fire touching it (another bomb, a Kindled hit, the Smouldering Censer) ignites the whole cloud for heavy damage. It rewards combining our own effects.
- **Seeker's Flash** (Sol): a burst of light that briefly blinds and stuns monsters in a radius, and reveals the ladder or shaft on that mine floor if one is hidden under a stone. A utility bomb with no damage at all.
- All three need custom bomb code, which doc 15 had parked as `[2.0]`; picking any pulls custom bombs into 1.0.

### Fish Pond infusions (concepts; same guard rails as animal infusions)
- **Spawning Tide** (Vitae): the pond's population grows faster (fewer days between new fish).
- **Pearl Bed** (Vitreus): pond output sometimes includes a mineral or, rarely, a Pearl.
- **Brine Bloom** (Sal Marinum): roe comes out higher quality more often, and aged roe ages faster in a cask.
- **Moon Pool** (Luna): on full-moon nights the pond's next output doubles. This is gated by the moon, so it gets the control premium.
- **Deep Current** (Hydragenum): the pond holds one more fish than its normal cap.

## Ideas noticed during the sos.3 art pass (2026-10-22; not built, gameplay so waiting for Charles)
- **Workshop furniture that does something:** each room's new furniture could carry one small action. For example, the Observatory telescope tells tomorrow's moon phase, a Library bookshelf opens a lore page in the codex, and the hall cauldron shows the farm's discovery count.
- **Near-miss hints at the Table:** when a failed mix shares an input with an undiscovered recipe, the comic puff could tint warm (hot or cold, as on the codex grid's warm cells). This would be a new hint layer for doc 07.


## Ideas from the adversarial review (2026-11-11)
Findings only, from the one-time adversarial review (verdicts in `/mnt/project-files/adversarial-review/`, overview in `00-cross-cutting.md`). Nothing here is approved yet; each item names its verdict file. Questions for Charles went out as cards in the review thread.

**Build fixes (sos.3 doesn't match a settled doc, or a plain bug)**
- The Table accepts the vanilla items a recipe uses (Gold Bar for Electrum, vegetables for Radicula). (01)
- Hint rows for the four Bond recipes; divination priced by distance, and not every hint reveals the inputs. (01)
- The Calcinator takes a whole stack per Coal, as doc 13:66's "fast bulk decomposition" says. (02)
- The Ritual Circle runs the stage advance, one trigger per stack; the altar chains for staging only, and the Stager honours `Trigger: Hand` (ready glow, waits). (05)
- Transmutation and Volatile behave as doc 15 says (ore clause, base-quality items, "active buffs"). (04)
- Hover names the cause when a heat cap leaves a machine Cold; the overlay shows heat links; with Automate, "Sends to" says the item may go to the Automate group. (03)
- Kindling's Hardwood ×10 becomes a smaller count or an "any of" slot. (06)

**Design changes**
- Residue only for a new tried combination, none for single-item misses; divination climbs the hint ladder (Existence, Apparatus, Condition, Inputs), with Inputs hints at 15 or more. (01)
- A pairing cue in the flavour text for every Tier 2 Table pair; the picker's Items grid lists discovered recipes only. (01)
- Teach chest-fed decomposition in Spring (starter quest 1 or 5), not in Tobin's Summer lesson. (02)
- A fuel route for powered lines that works with chaining alone (spine Boilers can't refuel today). (03)
- Boiler and Coil `MaxConsumers` below 4, or a Mechanist perk that can actually fire. (03)
- Terra Viva gets a second axis that still works on sprinkled tiles (for example quality 2 plus a small speed boost). (04)
- The weak tier of passive combat items is wearable before Combat Mastery (rings by default). (04)
- Fiber and Trash give at least 1 Prime (override rows that skip the 0.8 clamp), if Charles agrees. (02)

**Doc fixes**
- Doc 18: redraw the T1 hearth corner; fix §2b(a)'s "Boilers' Ignis + Aqua" label. Doc 13 §1: drop the mode-switch promise unless one ships. (03)
- Doc 06: add pickup and mining effects to the sweep; doc 14:165: match the trinket fix. (04)
- VO-3 test step: Automate stages the altar and stops; the player triggers. (05)
- Doc 14:97 and doc 02:35: on the CC route the Quarry bridge comes in Winter at the earliest; recalibrate Tier IV. Reconcile Tier II's pace (14:95 vs 71–72); call 14:113's critical-path check a review by hand. (06)

**Test further (one per-day log covers most of them)**
- Build the slice report's per-day log first (hand loads, Table tries, residue made and spent, refused hand-loads, triggers, fuel, workshop minutes, CSV). (00, 06)
- A fresh player, not Charles, plays Spring to Summer Y1 with EASY_BUNDLES off and the 30/10 decompose times. (01, 02, 06)
- Calculations for the sweep: Tier 2 hint cost vs a cued blind find (01); Calcinator gold per load after Coal (02); comb vs stencil and a binding power cap (03); early Tier 1 GPTD with and without flowers, and late GPTD fully stacked (04); expected wait for stacked ritual conditions (05); Spring coal supply vs demand, and Rot and Return's count from measured net residue (06).
- In game: Coffee + Tailwind + Fixative + Volatile buff stacking (04); a Starfruit in a mixed South chest under a decomposing Athanor (02); the comb layout under Automate (03).


## Moonshot brainstorm (2026-12-22, thread "Brainstorm moonshot mod ideas")
Suggestions only, not approved, all post-1.0. Full write-up with guard rails and hard parts: Claude Doc "ValleyOpus moonshot ideas", https://claude.ai/artifact/J8AbR3ULPutcMFSdvTiLVM
1. **The Bench** (XL): a Zaikin's Alchemy-style pop-up minigame on the Tend action; each operation in the connected setup adds a module (heat dial, vapour column, balance scale...). Changes quality/yield/residue only, never the output; plain loads and automation stay instant at base. Absorbs the 2.0 ritual minigame and could host the brew map. Mastery auto-resolves after 5 gold runs.
2. **The Lab that sings** (L): adaptive Lab music; each working apparatus type adds a synced stem; a full four-element Lab completes the chord.
3. **Ley lines and geomancy** (XL): an elemental field over every map (lens overlay, seeded ley lines boost apparatus), then late reagents that reshape farm terrain, reversible by the opposite charge.
4. **Living cultivars** (L): breed seed lines with up to 2 traits (Hardy, Swift, Bountiful...); the harvest stays the vanilla crop; Evelyn's quests.
5. **Apothecary counter + Conjunction Fair** (L): villagers bring complaints, you diagnose by element and brew a remedy for vanilla friendship; a yearly fair judged on a Bench round.
6. **The Hermetic Depths** (XL): seven-operation puzzle dungeon under the workshop (Cyprian's Great Work) where brews are the keys; after 1.7's data-driven monsters.
7. **Blueprint codes + Opus scores** (M): shareable Lab layout codes with ghost overlays; footprint/cost/output scores vs shipped histograms; Finch's seasonal layout puzzles.
8. **The Opus API** (M): public CP/C# framework for apparatus, Bench modules, Primes, codex chapters; auto codex entries for every modded item.

## Bench in the game (2026-12-23, thread "Prototype the Bench minigame")
Suggestions only, not approved. Charles liked Bench v3 (drag-and-drop) and asked how it could discover information, set up automation and grow with progression. Full write-up: Claude Doc "The Bench in the game: discovery, automation and growth", https://claude.ai/artifact/T4m8QxXEYD4kQeGtmWSvzA (reading items into elements, near-miss hints, rumour tiles, setup mirror, equipment icons as adjacency, recipe cards onto machines, chain drawing, blueprint ghosts, orders, a 10-step growth ladder ending in the Great Work).
