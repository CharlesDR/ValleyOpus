# 15 · Products & Outside Uses

Depends on: 01, 03, 03a, 03b, 05, 06, 07, 12, 13 · Feeds: 03a, 03b, 05, 06, 14, 16, 17, 19, 20

## Product

### Purpose
What leaves the mod. Every alchemical item either feeds another recipe or does something in the rest of the valley: it is eaten, spread on soil, carried into the mines, shipped, given, or used in a vanilla system. This doc gives each product family its rules, its vanilla benchmark and its data shape, and checks every Item-class substance in doc 03a for a use. It serves player-experience pillar 1 (reasons from outside the mod), pillar 2 (don't invalidate kegs, jars and dehydrators, per doc 06's caps), the guiding star (cheap, under-used things such as flowers, honey and residue become worth something), and the combat cap.

### Player-facing spec
- **Six exits.** A product is eaten or drunk, spread on tilled soil, used in combat, sold, given, or used as a material in a vanilla system (a dye, a fuel, an alternate crafting recipe). The tooltip and codex entry show a **Uses** line for each ("Drink: Speed +1, 4 min" · "Dye: strong blue" · "Sold at Agnes's"), so the player never has to guess why an item exists.
- **Elements plus a base.** Every product is made from at least one Element, which decides what it does, and at least one material that isn't an Element, which decides what kind of thing it is (§1). Vials are made on the Bench's Infuse tab, food and drinks at the kitchen, gear in the crafting menu, and the rest by machines or by hand at an apparatus.
- **Familiar handling.** Every exit uses a vanilla verb: eat from the toolbar, place fertilizer on hoed dirt, ship in the bin, give with the gift button, drop into a dye pot. The one new verb is **Apply**: a coating goes onto a melee weapon the way bait goes onto a rod, by dropping it on the weapon in the inventory.
- **Buffs look vanilla.** Alchemical effects appear in the buff bar with an icon, a timer and a tooltip, including the three custom ones.
- **Where products go.** The Reagent Satchel auto-collects **reagents** (Primes and inputs). Finished products whose main use is outside the mod (food, fertilizer, combat, gifts) go to the main inventory, where the player uses them; the player can still put them in the Satchel by hand (doc 03b).
- **Failure state:** none new. A product can't be used wrongly; fertilizer follows vanilla's one-per-tile rule, and a coating dropped on anything but a melee weapon says so and stays put.

### Rules & systems

#### 1 · Families and uses
A **product** is an item made from at least one Element, its **active ingredient**, which decides what it does, and at least one material that isn't an Element, its **base**, which decides what kind of thing it is; it has at least one outside **use**. An Element on its own is never eaten, spread, applied or worn: it keeps only the Sell, Gift and Material uses, and one whose main use is sale is a sellable compound (below). Each product has one **primary family** (P1, for the codex and Satchel tabs) and any number of typed uses:

| Use | What it does | Vanilla plumbing |
|---|---|---|
| **Edible** | restores energy and health, applies effects | `Data/Objects` `Edibility`, `IsDrink`, `Buffs` |
| **Apply** | puts an on-hit effect on a melee weapon for a time (coatings, §2a) | our inventory attach action; state in the weapon's `modData` |
| **Fertilizer** | quality, speed and water-retention boosts on one tile | vanilla fertilizer placement; our fertilizer handler (§4) |
| **Field treatment** | acts on an area of the world (clears weeds) | our use action |
| **Equip** | passive effects while worn (trinket or ring) | `Data/Trinkets` / ring hooks (§5) |
| **Animal infusion** | used on a farm animal, like Golden Animal Crackers; changes its produce or care (§7a) | our use action on `FarmAnimal`, state in its `modData` |
| **Placeable** | a placed helper (the Radicula) | a BigCraftable with `modData` |
| **Material** | an ingredient in a vanilla system: dye, fuel, an alternate crafting recipe | color tags, appended `Data/Machines` rules, `Data/CraftingRecipes` |
| **Sell** | shipping bin plus named buyers (§6) | `Price`, category |
| **Gift** | default gift taste; per-NPC tastes in doc 20 | `Data/NPCGiftTastes` |
| **Quest** | a story-quest delivery | doc 08 / doc 20 |

Every product has **Sell**. "Sellable compound" is the primary family of a product whose only outside use is sale; that is a real use (P1), not a gap.

**Where products are made**, and how their recipes are learned:

| Family | Made at | Base | Learned |
|---|---|---|---|
| Vials: elixirs, potions, coatings (§2a) | the Bench's Infuse tab; an Alembic task in bulk | the empty container of its form: Elixir Flask, Potion Vial or Coating Ampule | with its Element (its `item:` key) |
| Food and drinks (§2) | the kitchen, as vanilla cooking recipes | flour, rice, eggs, milk, juice, tea, coffee | a recipe source (doc 14 §1) |
| Gear: trinkets, rings, the alternate Bomb and Rain Totem recipes, décor (§5, §8) | the crafting menu | bars, gems, quartz, Fiber, Coal, Hardwood | a recipe source |
| Fertilizers and field treatments (§4) | machines, by tasks | Sap, Moss, Clay | a recipe source |
| Gifts and animal infusions (§7, §7a) | by hand at a minor arcane vessel (✋) | a flower, honey, a feed | a recipe source |
| Ritual products: Phiala Stellarum, the strong trinkets, the capstones | by hand at the altar (✋) | set on the altar when it is performed | at an Alchemy level-up (doc 07) |

**No dead ends.** Every Item-class or in-machine substance must either feed a 1.0 recipe or carry an outside use. An intermediate that feeds nothing is bottled and sold until a recipe pass gives it a downstream. The audit in the content inventory lists the ten current gaps.

#### 2 · Consumables
- **Benchmarks** (Charles's baselines, above). Early and mid game: energy, health and buffs per item are compared with vanilla foods at the same stage (early: Salad, Field Snack; mid: Seafoam Pudding-class buff foods). Late game: the ceiling is SVE's top consumables (its late-game foods and drinks, listed in the sweep), not vanilla's Triple Shot Espresso or Squid Ink Ravioli. An alchemical consumable may match the benchmark of its tier on one axis, never beat the best item of its tier on all of them.
- **Effects** come from the effect registry (§3), so a product names effect IDs, not buff fields.
- **Stacking** follows vanilla for kitchen food and drinks: one food buff and one drink buff at a time; a new one of the same kind replaces the old. Custom effects ride on those same buffs (§3), so they follow the same rule. Vials have their own rules (§2a): elixirs have a slot of their own, potions stack with everything, and coatings sit on the weapon.
- **Drinks over food:** there are more drinks than foods, and every food carries at least one custom effect.
- **Automatable** unless marked ✋: consumables are ordinary production goods, and Sorenson's contracts may ask for them.

Undecided: whether drinks share vanilla's one drink buff with Coffee or stack as separate buffs, see [Q4](../plan.md#q4).

#### 2a · Vials
- **One Element and one empty container make a vial. The container sets the kind of effect, the Element sets the exact bonus, and the Element's tier sets roughly how strong it is.** So one Element can make up to three vials, one per container, each with its own bonus: an **Empty Potion Vial** makes a potion, an **Empty Elixir Flask** an elixir, an **Empty Coating Ampule** a coating. Which Elements fill which containers, and with what, is the catalogue in [doc 15a](15a-infusion-catalogue.md); a form an Element lacks shows "No effect". Where §3 says an effect is drunk from an Element, the drink is that Element's vial, or a kitchen drink made with it.
- **Potions** are instant (a restore, a burst, a cleanse) or last at most 30 seconds. They **stack with everything**: food, drinks, the elixir, coatings and other potions. Each potion is its own buff, so drinking the same one again restarts its timer instead of adding a second.
- **Elixirs** are long buffs (placeholder: 8 in-game hours at Tier 1, 12 at Tier 2) in **their own slot**, separate from vanilla's food and drink buffs, so an elixir never replaces a meal or a coffee. **One elixir at a time:** drinking another replaces it.
- **Coatings** go on a melee weapon, not on the player: drop the coating on the weapon in the inventory, the way bait goes on a rod. A coating lasts **6 in-game hours**, or until the day ends, and works whenever that weapon hits, whoever holds it. **One coating per weapon:** a new one asks before it replaces the old. A coating **stacks with the weapon's enchantments** (innate, Forge and Prismatic) and never changes them: its effect is added on its own hit hook, and the weapon's tooltip shows the coating and its time left under the enchantments. Slingshots take no coatings.
- **Power Elements make no vials.** Vapor, Fulgur and Flamma Viva exist only as power (doc 03b rule 3).
- **Learned with the Element.** A vial needs no discovery of its own: every form an Element has is known once its Element's `item:` key is set (doc 12 §10).
- **Made** on the Bench's Infuse tab, which shows the result and its cost before anything is used (doc 16 §3a), or in bulk by an Alembic given "Fill vials" as a task (doc 13 §2), which makes exactly what the preview shows. Vials are consumables, so they are automatable, and contracts and bundles may ask for them.
- **Quality:** the Element's quality sets the vial's.
- **Names:** a vial takes its Element's name and its form (Motus Potion, Motus Elixir, Venenum Coating), unless §3 or doc 15a names it (the Midas Draught, the Hourglass of Mercury).
- **Vials and kitchen drinks.** A vial holds one Element's effect and nothing else. A kitchen drink mixes an Element into a real drink, so it also restores energy and health like food and usually lasts longer or adds a second effect. Kitchen drinks use vanilla's drink buff (Q4); vials don't.
- **The three containers** are crafting-menu materials (placeholder: 1 Refined Quartz makes 5 of any one), all learned with the Alchemy Bench's own recipe. Drinking a vial or applying a coating uses it up.
- **Icons:** each vial form has its own shape: a round flask for an elixir, a tall bottle for a potion, a slim sealed ampule for a coating. Each empty container has its form's shape.

#### 3 · The effect system (P2)
One registry, used by consumables, Apply items, trinkets, rings and any pack:
- **An effect** has a kind (**Vanilla stats** or **Custom**), its stat changes or custom behaviour (its **handler**), a duration, an icon and its text.
- **Every effect is a vanilla buff**, so the buff bar, timers, save data, multiplayer and the food-and-drink rule all work as in vanilla. How custom effects ride on vanilla buffs is under Tech hooks.
- **Extensible.** A content pack adds effects by adding rows that reuse an existing handler with new parameters. A C# mod registers a new handler through our API (doc 09). A row naming an unknown handler is disabled with a SMAPI warning.
- **Passive effects** (trinkets, rings) use the same rows: while the item is worn, its effects are applied as an unending buff that ends when it is unequipped.

**The first three custom effects** (kept, alongside the catalogue in §3a):
| Effect | Does | Carried by | Why custom |
|---|---|---|---|
| **Second Wind** | while active, the next time health hits zero the player stays up at low health instead of passing out; the buff ends and leaves a vanilla Weakness debuff for the rest of the day | Cinis Phoenicis (its elixir) | vanilla has no death softening; the Weakness debuff is the tradeoff doc 03a asks for |
| **Cleanse** | removes active debuffs (Slimed, Jinxed, Darkness, Nauseous, Weakness, Tipsy and pack-added ones) and grants a short vanilla Immunity bonus | Panacea | vanilla can resist debuffs but can't remove them |
| **Glow** | a light circle around the player, like a Glow Ring, for the duration | Sol (its elixir), the Smouldering Censer (passive) | vanilla light comes only from rings and placed objects |

Everything else uses vanilla stats: Speed, Defense, Attack, Immunity, MaxStamina, MagneticRadius, the skill levels, Luck, and the 1.6 multipliers (attack, crit chance, crit power, weapon speed, knockback).

#### 3a · Tiered effects
- **One effect, two tiers.** Each custom effect row has a numeric **strength** and an optional **augmentation** (a secondary effect). The **weak tier** uses a low strength and no augmentation and goes on early items (an early ring, a Tier 1 drink). The **strong tier** raises the strength and adds the augmentation, and goes on late items and capstones. Packs can add tiers as rows.
- **Balance rules** (doc 06): the weak tier is benchmarked against vanilla items of its stage, the strong tier against SVE's late consumables and equipment, and both stay under the combat cap (§5). Effects gated by something the player can't control get the **control premium**. **Indirect boosters** (effects that speed other machines rather than produce) use looser rules, and several in one area never stack: a machine takes only the strongest in range. **No effect duplicates a vanilla profession** (a flower-quality bonus was cut because Botanist already makes forage iridium).
- **The catalogue** below is approved for 1.0. Every number is a placeholder for the sweep; the brainstorm notes are in [research/ideas/ideas-backlog.md](../research/ideas/ideas-backlog.md). Feasibility follows this key: **L** is light C# on the handler path, **H** needs a Harmony patch on vanilla behaviour.

**Effects carried by consumables**
| Effect | Carrier | Weak tier | Strong tier adds | Feas. |
|---|---|---|---|---|
| **Fixative** | Sal Fixum's elixir; strong from Mercurius Fixus's | food and drink buff timers run at half speed | they stop entirely, and debuff timers run twice as fast | L |
| **Volatile** | Mercurius Currens's potion | active buffs' stats ×1.5, remaining time halved | ×2, and time only drops by a third | L |
| **Lunar Dream** | food or drink from Luna, taken before bed | a vague codex hint toward one undiscovered recipe | a precise hint naming one input, and sleep restores 10% more energy | L (doc 07's hint pool, never a repeat) |
| **Undine's Gift** (Aqua) | drink from Ros Maialis | 50% chance each watering uses no water | no water used, and each swing waters one extra tile | L |
| **Midas Draught** | drink, mid-late game (Metallum line) | 5% chance mined ore comes out one metal higher | 12%, and gold can become iridium at a lower chance | L |
| **Hourglass of Mercury** | late drink | the clock runs 25% slower for a while | 40% | L–H; **single-player only**: does nothing with farmhands connected (shared clock); TimeSpeed test |
| **Vitality** | Balsamum | slow health regeneration | faster, and Max Health up while active | L |
| **Savour** | Sal Marinum | cooked food restores 15% more energy and health | 30%, and food buffs last 25% longer | L |
| **Good Cheer** | Aqua Vitae | friendship +5% while active, and no Tipsy | +15%, and Luck +1 | L |
| **Spectral** | Ectoplasm (its quest use stays) | no contact damage for a few seconds after a hit | longer, and ghosts ignore you | L |
| **Dissolution** | Alkahest (capstone) | stones, wood and weeds break in one hit for N swings | longer, and stumps and boulders too | L |
| **Second Wind** | Cinis Phoenicis | as §3 | survive at higher health, with no Weakness | L |
| **Cleanse** | Panacea | as §3 | also immune to new debuffs for a while | L |

**One bonus per Prime** (each Prime's signature effect; its weak tier is the elixir or potion of the Prime's self-pair, doc 15a, except Ignis's, whose self-pair Flamma Viva is power: its carrier is set in the content pass)
| Prime | Effect | Weak tier | Strong tier adds |
|---|---|---|---|
| Ignis | **Kindled** | your hits set monsters burning on 20% of hits | every hit, and no lava or burn damage |
| Aqua | **Undine's Gift** | (above) | |
| Terra | **Stonesense** | a chance of an extra ore from stones | higher, and rocks break in one hit |
| Aer | **Tailwind** | Speed +0.5 | Speed +1, and your horse also moves faster |
| Sal | **Fixative** | (above) | |
| Sulphur | **Eruption** | 5% chance a broken stone bursts and breaks the stones around it | 15%, a wider burst that also hurts monsters, and extra Cinder Shards in the volcano |
| Mercurius | **Volatile** | (above) | |
| Aether | **Quintessence** | your other alchemical effects are 10% stronger | 25%, and Luck +1 |

**Worn and placed items**
| Item | Kind | Weak tier | Strong tier adds | Feas. |
|---|---|---|---|---|
| **Vial Pendant** | trinket | below 25% health, drinks one Balsamum Elixir from your inventory (once per 3 in-game hours) | below 35%, once an hour, and the drink also grants Cleanse | L |
| **Smouldering Censer** | trinket | Glow, plus burn damage to every monster in a small radius (about 40% of the Magic Quiver's damage per target, so the Quiver wins on 1–2 targets and the Censer on 3+) | wider radius, and burning monsters slow down | L |
| **Rebis Amulet** | trinket | by day Attack +6%, by night Defense +2 | +15% / +4, and both apply from noon to 3pm and from dusk to 3 hours after (control premium) | L |
| **Ouroboros Ring** | ring | trashed items return as Caput Mortuum; each kill restores 1 energy | each kill restores 3 energy and 1 health, and when one of your food or drink buffs runs out on its own you get a little energy back | L |
| **Planetary Band** / **Ring of the Seven** | rings | Planetary Influence, weak (below) | strong (below); the Ring of the Seven is a hand-made capstone ring | L |
| **Azoth Diffuser** | placed, lasts a few days, then crumbles to Caput Mortuum | every machine (vanilla, modded and ours) within radius 7 works 10% faster | 25% | L; radius is a config setting (default 7); an indirect booster, so it never stacks |
| **Ever-burning Lamp** | placed, very expensive (Flamma Viva) | crops in a small radius keep growing out of season, winter included | a larger radius | H (per-tile season check) |
| **Radicula** | placed plant companion (§1) | **Shriek**: now and then stuns nearby monsters | more often, wider radius | L |

**Capstone tiers.** **Transmutation** (Lapis Philosophorum: 5% chance a picked-up item comes out one quality higher; strong 15%, and mined ore can come out one metal higher) and the strong tiers of Dissolution and the Ring of the Seven are capstone effects. Doc 19 places them; the rows live here.

**Kept for the content pass** (not yet given rows): Giant's Catalyst and Divining Rod from the first shortlist. Salamander Skin, Quicksilver Hands and Mandrake Sprout are already folded into Kindled, Wednesday and the Radicula.

**Planetary Influence.** One effect whose buff on any day comes from that day's planet, matching the planetary weekdays the recipes already use (doc 03a). The weak ring, the **Planetary Band**, is an early ring of cheap metal. The strong ring, the **Ring of the Seven**, is a hand-made capstone ring of all seven metals plus Aether. It is a worn item, not a recipe, so the environment rule for automated recipes doesn't apply.
| Day | Planet · metal | Weak ring | Strong ring adds |
|---|---|---|---|
| Mon | Moon · Argentum | Fishing +2 | Fishing +4, and a higher treasure chance |
| Tue | Mars · iron | Attack +8% | Attack +20%, and more crit power |
| Wed | Mercury · Mercurius | Speed +0.75 | Speed +1.5, and tools charge faster |
| Thu | Jupiter · Stannum | Luck +1 | Luck +3, and a small chance of an extra crop at harvest |
| Fri | Venus · copper | gifts and talk give 15% more friendship | 35%, and one gift that day doesn't count toward the two-a-week limit |
| Sat | Saturn · Plumbum | tools cost 15% less energy | 35% less, and Defense +3 |
| Sun | Sun · gold | Glow and Farming +1 | Farming +3, and slow health regeneration |
The numbers include the control premium, since the buff depends on the weekday. The Tuesday peak of the strong ring is checked against the combat cap and SVE's late rings.

**Not in 1.0:** the backlog's long list (Exchange Tincture, Scrying Draught, Windsight, Hermetic Mirrors) stays in the backlog.

Undecided: how many custom effects 1.0 has; the catalogue above is the 1.0 list until then, see [Q13](../plan.md#q13).

#### 4 · Fertilizers and field treatments
- **Sidegrades, not upgrades** (pillar 3, doc 03a): an alchemical fertilizer may match a vanilla tier on one axis and add a second axis vanilla can't combine, but it never beats Deluxe Fertilizer, Hyper Speed-Gro or Deluxe Retaining Soil on their own axis. Vanilla allows one fertilizer per tile, so combining axes is the whole appeal.
- **Fertilizer profile.** A fertilizer use carries three numbers: `QualityLevel` (vanilla 0–3), `SpeedBoost` (vanilla 0.10–0.33) and `WaterRetention` (vanilla 0.33–1). Our C# handler answers vanilla's three fertilizer queries for our item IDs from this data, so packs can add fertilizers as rows.
- **1.0 rows** (placeholders):
  - **Ash Fertilizer** (Caput Mortuum + Sap): quality level 1 at a reduced chance (below Basic Fertilizer). The "slight weed growth" tradeoff in doc 03a is dropped: residue is cheap enough that it needs no drawback, and the weed hook costs a farm-spawn patch.
  - **Living Humus** (Humus Vivum; Terra Viva + Moss ×2): quality level 2 (Quality Fertilizer) **plus** 33% water retention (Basic Retaining Soil). It competes with Deluxe Fertilizer without beating its quality.
- **Field treatment: Pulvis Mortis** (Blight Dust; Mors + Clay) clears weeds in a small radius (placeholder 2 tiles) when used on the ground; crops, trees and placed objects are untouched (doc 03a: "weed-killing"). It never kills a planted crop, so it can't be used against the plants-only rule's spirit.
- Fertilizers are ordinary production goods: automatable, bundle-eligible, contract-eligible. They are machine recipes, learned from a recipe source (doc 14 §1).

Undecided: what Living Humus adds on sprinkled tiles, where water retention does nothing, see [Q7](../plan.md#q7).

#### 5 · Combat preparations, trinkets and rings
- **The cap.** Each item is benchmarked against the **Combat Mastery trinkets** (Basilisk Paw, Fairy Box, Frog Egg, Golden Spur, Ice Rod, Magic Hair Gel, Magic Quiver, Parrot Egg). Early and mid-game items are also held to vanilla equipment of their stage (rings, the Mines' weapons' buffs). At the top end, SVE's late equipment and consumables set the ceiling; where SVE's ceiling sits above the trinkets, the trinket cap still holds until Charles says otherwise. A passive item is held to the weakest-to-middle of the trinket set; a consumable's whole-day impact (effect × uptime, counting its cost) may not exceed wearing one trinket all day. The sweep reports both (doc 06).
- **Explosives through vanilla bombs.** Pulvis Pyrius is a **Material**: alternate crafting recipes turn it into vanilla **Bombs** and **Mega Bombs**, more per craft than the vanilla recipe; the discount is justified by Pulvis Pyrius being a three-input compound made from other Elements (Decisions locked: alternate recipes). No custom explosive in 1.0, because vanilla bomb behaviour is hard-coded by item ID and a custom one needs its own C#. Custom-effect bombs (Miasma smoke, frost) are `[2.0]`.
- **Coatings** (§2a; the list is doc 15a). An on-hit effect on one melee weapon for 6 in-game hours, one per weapon, stacking with its enchantments without changing them.
- **Phoenix Ash (Cinis Phoenicis's elixir).** Drunk for Second Wind (§3); the elixir ends when it saves you. Benchmarked against Fairy Box-class sustain.
- **Trinkets:** the **Vial Pendant**, the **Smouldering Censer** and the **Rebis Amulet** (§3a), each in a weak and a strong version (the strong one is made by upgrading the weak one at the altar). Crafted, never dropped (doc 03b rule 1 doesn't apply). They use one C# trinket class that applies the trinket's effect rows while equipped, so a new trinket is a data row plus art.
- **Rings:** the **Planetary Band**, the **Ring of the Seven** and the **Ouroboros Ring** (§3a), through the ring equip and unequip hooks.
- The Balsamum and Vigor potions (health, energy) and the other vials are combat-useful but sit in the vial family, and the sweep counts them against the cap like any consumable.

Undecided: how the weak-tier trinkets are worn before vanilla's trinket slot opens with Combat Mastery, see [Q6](../plan.md#q6).

#### 6 · Sellables and prices
- **Every product has a price; most are derived.** Default rule: `Price = round(Markup × Σ input prices + Flat)`, computed at load from the product's **reference recipe** (the recipe flagged as such, else the cheapest route). A row may pin a fixed `Price` instead (metals, gifts, residue). Primes' prices come from doc 03's equivalent-exchange rule, so every chain starts below the price of what was decomposed.
- **Benchmarks**: the same pattern as consumables: vanilla machines and goods for early and mid game, and the top end set by what's possible with vanilla plus SVE.
- **Markup bands** (placeholders, tuned in the sweep): Tier 1 about ×1.2, Tier 2 about ×1.4, Tier 3 and capstones not priced for profit. **The arcane line earns through quality, not markup:** both lines share a band, and arcane apparatus reach higher quality, which vanilla's quality price multipliers (×1.25, ×1.5, ×2) turn into money. That keeps pillar 1 (mechanical is bulk, arcane is quality) visible in the price.
- **Chains are measured end to end.** Markups compound along a chain, so value-add is measured from the raw vanilla inputs that were decomposed to the final product, never per step. A short chain is the early game; mid-game par comes from quality, Lab bonuses, perks and speed (gold per tile-day), not from higher markups; the 150% ceiling is checked with every perk and Lab bonus stacked (doc 05's all-six test). For orientation (vanilla formulas, verified in the sweep): a Keg makes about ×3 the fruit price, a Preserves Jar about ×2 + 50, a Dehydrator about ×1.5 per fruit.
- **Category**: sellable compounds, consumables, gifts and dyes use the vanilla **Artisan Goods** category, so the Artisan profession applies to them exactly as it does to wine and jelly. That keeps the comparison with kegs fair, and doc 06's caps already count it. Primes, intermediates and residue use a category no vanilla profession boosts. Metals use the metal-bar category like Copper or Gold Bars and carry the tag `valleyopus_metal_bar`.
- **Professions on our items** (spike S16, B1): in game the Artisan and Gemologist bonuses apply to our items by category, but the **Blacksmith bonus does not**: vanilla keys it to specific bar item IDs. Build 1 ships no metal bars, so nothing is lost yet. **Decided:** a small Harmony postfix applies the Blacksmith ×1.5 to items tagged `valleyopus_metal_bar` (doc 09 §14, patch 9). Options considered: A, the postfix on the tag (chosen); B, no bonus; C, fold the premium into the base price.
- **Where to sell.** The shipping bin buys everything, and every shop that buys an item pays its **shipping price**, as in vanilla. Shops are places to sell, never price levers:
  - **Finch** buys Primes and substances and sells rare reagents, a valve for bottlenecks.
  - **Agnes** buys the planetary metals and certifies Electrum and Orichalcum. The metals' prices are benchmarked between vanilla bars (placeholders: Stannum near Copper-to-Iron, Plumbum near Iron, Argentum between Iron and Gold).
- **Dr. Sorenson's contracts.** Players are cash-motivated, so a bulk contract must offer **a higher unit price than shipping**, or a significant non-monetary reward: a story step, an unlock or a unique item. A contract never pays less than the bin. Contracts accept automated output and count toward doc 06's caps. They are vanilla **special orders** (`Data/SpecialOrders`) with Sorenson as the requester and **their own order type**, posted on **Sorenson's own board in the Cistern** (not the town board), so special-order mods and the vanilla quest UI handle them (doc 09 §1a, Charles's vanilla-first rule).
- **Residue:** Caput Mortuum sells for a token price (placeholder 2g), the lowest of any mod item. Its value is its uses: fertilizer, Smaltum, ballast in apparatus recipes, hint divination (doc 07) and, late, Prima Materia. It **refuses decomposition**: it is what decomposition leaves, and decomposing it would loop.

#### 7 · Gifts and quest items
- **Any item can be gifted.** Gift tastes for every vanilla and tie-in villager are content (doc 20); this doc sets each product's **default taste** (most alchemy is a neutral gift, Primes and residue a dislike).
- **Gift products are hand-made** (✋): made by hand at an apparatus or altar, never automated or staged. Rosa Vitrea and Mel Vitae come from a recipe source (doc 14 §1). Three gift products (Undecided, see [Q35](../plan.md#q35)), all built from cheap, under-used inputs (the guiding star):
  - **Rosa Vitrea** (Glass Rose): Vitrum + any flower, Conjunction on a minor arcane vessel, ✋. Flavoured by its flower like vanilla honey ("Glass Tulip"). A broadly liked gift, loved by a few.
  - **Mel Vitae** (Living Honey): Vitae + any honey, Conjunction on a minor arcane vessel, ✋. A loved sweet for a few villagers, also edible (small health, Luck +1).
  - **Phiala Stellarum** (Star Phial): Luna + Vitrum, with an Empty Potion Vial set on the altar, a Ritual at night, ✋; learned at a level-up like any ritual (doc 07). Hesper, the Wizard, Emily and Abigail are natural fans.
  Each recipe has its own input set, so none collides with an existing recipe (doc 13 §1a). The night condition is allowed because the ritual is hand-triggered.
- **Quest items** (Ectoplasm, and any story delivery doc 08 adds) are ✋ and are only asked for by story quests. Contracts, bounties and workshop bundles never ask for a ✋ item.

#### 7a · Animal infusions
A one-time item fed to a farm animal the same way as **Golden Animal Crackers**; the animal keeps the effect permanently. Each is made by hand (✋) at a minor arcane vessel from its Element (the From column) and a feed that animal eats (Hay, Corn or Wheat, set per row in the content pass), from a recipe a source teaches (doc 14 §1). Infusions make animals do or produce things they usually don't, drawing on natural, elemental and magical materials, as long as the flavour fits. The rows below are approved; numbers are placeholders.

**Guard rails** (these are what relax the plants-only rule):
1. An infusion changes **how an animal lives or what it gives**, never **what it is**: no change of species, body, size or mind, and nothing is created or animated.
2. It is a **tonic, not a transformation**: flavour text speaks of health, vigour and attunement.
3. **One infusion per animal**, in its own slot, separate from the Crackers, so the two stack. A **Panacea** washes it out, so the choice is reversible.
4. A subtle visual tell (a faint shimmer in the infusion's colour), and the animal's info card names the infusion.
5. **Hand-made only** (✋), since each one is a deliberate choice for one animal.

- **Benchmark.** Infusions stack with the Crackers, so produce gains count toward doc 06's caps, including the animal goods that then go into kegs and jars. Early and mid-game infusions are compared with vanilla animal upkeep and the Rancher and Coopmaster professions; strong-tier ones with SVE's late animal items.

**The 1.0 infusions** (each one gives a use to a substance that had none, per his direction to make animals do or produce things they usually don't):

| Infusion | From | Animals | Weak tier | Strong tier adds | Feas. |
|---|---|---|---|---|---|
| **Featherlight** | Pneuma | birds, rabbits | rare drops (Duck Feather, Rabbit's Foot) come more often | a small chance of a second drop | L |
| **Gizzard Stones** | Vitreus | chickens, ducks | now and then leaves a quartz or common mineral with its eggs | rarer gems and geodes | L |
| **Ember Snout** | Magma | pigs | some days digs up Coal or Cinder Shards instead of a truffle | Fire Quartz and Magma Caps too | H (truffle hook) |
| **Tidecaller** | Hydragenum | ducks | after a day outside near water, leaves seaweed, clams or a small fish by the coop door | crab-pot catches and now and then a rarer fish | L–H |
| **Projection** | Mercurius Currens | all | a small chance the produce comes out already processed (milk → cheese, wool → cloth, egg → mayonnaise) | higher, and it can be gold quality | L |
| **Warmblood** | Phlogiston | all | heats its building like a Heater, so the animals near it stay content in winter | a hen sometimes lays a Fried Egg | L |
| **Iron Stomach** | Vitriol | goats | now and then eats a stone and leaves copper or iron ore | gold ore, rarely | L |
| **Vellus Aureum** (Golden Fleece) | Aqua Regia | sheep | wool sometimes comes with a Gold Ore or two | a rare Golden Fleece, a high-value sellable and gift | L |
| **Brimstone Egg** | Sulphur Vivum | chickens | sometimes lays a Brimstone Egg, which decomposes into extra Sulphur and Ignis or crafts into a Cherry Bomb | crafts into a Bomb, and decomposes better | L |
| **Void-touched** | Tenebrae | chickens, ducks | sometimes lays a Void Egg (the bird stays what it is) | Void Essence now and then | L |
| **Kindred Spirit** | Spiritus | all | at full hearts, now and then brings you a forage item, like a pet | rarer finds, and Junimo-favoured items | L |
| **Frostcoat** | Gelum | cows, goats | in winter, milk sometimes comes as Ice Cream | in every season | L |
New items: Brimstone Egg and the Golden Fleece. Iron Stomach, Vellus Aureum, Projection and Ember Snout make money and are checked per animal-day against the animal's normal produce (doc 06); one infusion per animal keeps any one of them from stacking.

- **Data:** an `AnimalInfusion` use {`Animals` (types or tags), `Effects` []}; the animal keeps the infusion ID in its `modData`. Effects are rows in the same registry (§3), with handlers for things like produce timing, produce quality, extra or new produce, and mood.
- **Tech:** a use action on `FarmAnimal`, Panacea's wash-out, and a day-start hook that reads `modData`; vanilla's produce rules in `Data/FarmAnimals` are read, not replaced, and new produce goes through our handler. Multiplayer: the animal's `modData` syncs with its location. Uninstall: the data is inert.

#### 8 · Materials in vanilla systems
- **Dyes.** Pigment substances carry vanilla color tags and a strong dye strength, so they work in Emily's dye pots and tailoring with no code: **Cinnabaris** (red) and **Smaltum** (blue).
- **Fuel.** **Bitumen** is a coal substitute: the Calcinator burns it (doc 13), and appended Furnace rules accept it in place of Coal. Both rules give the same bar, so uniqueness isn't affected; when a chest holds both, vanilla rule order uses Coal first.
- **Alternate crafting recipes for vanilla items.** Pulvis Pyrius → Bombs and Mega Bombs; **Tempestas** + Hardwood → a vanilla **Rain Totem** (doc 03a: "links to rain totems"). These add crafting recipes, never change vanilla ones, and follow the cost rule in Decisions locked: never dearer than vanilla, and a discount above about 10% only for a more complex route.
- **Vanilla seeds** from seed transmutation (doc 03a) leave the mod as ordinary seeds.

#### 9 · Smaltum
Smaltum (Caput Mortuum + Calx) has two outside uses that cost no C#:
1. a **strong blue dye** (§8), the classical use of smalt, pairing with Cinnabaris red as a pigment family;
2. the ingredient of a small **glazed décor set** (Undecided, see [Q32](../plan.md#q32); 2–3 crafted Furniture pieces, such as a glazed urn, a glazed planter and a glazed-tile rug), which lets a residue pile end up in the house.

It sells just above its inputs. Cutting it would leave Caput Mortuum with four minor uses, which is still within the approved direction, so the cut is a clean fallback. Décor is Furniture rather than flooring because unknown Furniture becomes an error item on uninstall, like the Circle Sigil, while custom flooring is riskier (doc 17).

#### 10 · Bundles, contracts and other sinks (P3)
- **Workshop bundles** (doc 14 owns the list): early bundles ask only for vanilla items; later ones may ask for any automatable product, including automated output. They never ask for ✋ items. ValleyOpus never edits the Community Center's bundles.
- **Qi special orders** (Undecided, see [Q25](../plan.md#q25)) may ask for products in volume or at a quality stage.
- **Ivo's bounties** count kills or ask for vanilla drops (doc 03b), not products.

#### 11 · Edge cases
- **Multiplayer:** buffs and custom effects are per player and synced by vanilla; our handlers run on each player's own screen. Fertilizer lives on the tile as vanilla's fertilizer ID; the Radicula's state is its object `modData`.
- **Walk of Life and perks:** perks may change product yield, quality and speed through doc 12's additive-then-clamp rule; no perk changes an effect's strength past the combat cap.
- **SVE and tie-ins:** their items enter as inputs by tag (flowers, honey, fish), so Rosa Vitrea and Mel Vitae accept modded flowers and honey with no patch. Their villagers get gift tastes in doc 20.
- **Joja route:** no product depends on a CC flag; Sorenson's contracts carry more story weight on that route (doc 08), as their non-monetary reward.
- **Uninstall (S3):** products become error items; a buff with a missing ID is dropped; fertilizer with an unknown ID on a tile must do nothing (a doc 17 test item). Trinkets and rings are emptied from slots by the "prepare for removal" command.

### Content inventory
Working counts for 1.0 (Undecided: the names and numbers, see [Q36](../plan.md#q36)):

**Products by family**
| Family | Products |
|---|---|
| **Vial** (§2a) | 103 vials from 48 Tier 1 and Tier 2 Elements: potions, elixirs and coatings, listed in doc 15a; the Primes' and Tier 3 vials come in the content pass |
| **Consumable** (kitchen) | food and drinks made with an Element, more drinks than foods (§2); names in the content pass |
| **Fertilizer** | Ash Fertilizer (Caput Mortuum + Sap: weak quality), Living Humus (Terra Viva + Moss: quality + retention); field treatment: Pulvis Mortis (Mors + Clay: weed clearing) |
| **Combat and worn** | Pulvis Pyrius (→ vanilla bombs), Vial Pendant, Smouldering Censer and Rebis Amulet (weak and strong), Ouroboros Ring, Planetary Band, Ring of the Seven (✋, capstone) |
| **Placed** | Azoth Diffuser, Ever-burning Lamp |
| **Sellable compound** | Vitrum, Gelum, Aqua Regia, Electrum, Rebis, Orichalcum, the planetary metals (to Agnes), Smaltum (also dye and décor), Cinnabaris (also dye), Bitumen (also fuel), Tempestas (also the Rain Totem), plus the bottled Tier 1 substances |
| **Gift** | Rosa Vitrea, Mel Vitae, Phiala Stellarum (all ✋) |
| **Quest** | Ectoplasm (✋) |
| **Animal infusion** | the twelve infusions in §7a (✋) |
| **Placeable** | Radicula (✋, doc 03a): waters or nudges one small crop patch; never better than the sprinkler of its tier |
| **Capstone** | Perpetuum Mobile, the four Tier 3 items: their outside effects belong to doc 19 |

New items this doc adds to the census: the three empty containers (Elixir Flask, Potion Vial, Coating Ampule) and 103 vials (doc 15a), the kitchen's food and drinks, 3 fertilizer and field products, 3 gifts, 2–3 décor Furniture pieces, and the trinkets and rings doc 03b already counts. Effects: 3 custom, about 10 vanilla-stat rows.

**No dead ends:** ten substances whose only other use is sale (Pneuma, Sulphur Vivum, Hydragenum, Mercurius Currens, Magma, Phlogiston, Vitreus, Vitriol, Aqua Regia, Tenebrae) each carry an animal infusion (§7a), and Mercurius Currens also carries Volatile. They stay sellable, and doc 03a's content pass may still give them recipe downstreams.

### Balance hooks
Doc 06 metrics: value-add measured end to end from raw inputs; gold per tile-day for each production route to a product; quality-weighted at realistic quality. Placeholders to tune in the sweep: markup bands, `Flat`, Primes' prices, metal prices, residue price, every effect's size and duration, fertilizer numbers, Mors's radius, bomb yields, contract prices. The sweep also reports each consumable against its tier's benchmark (vanilla early and mid, SVE late), each combat item against the trinket benchmark, and the all-six-professions ceiling.

## Technical

### Data shape
All assets are public Content Patcher data under `CharlesDR.ValleyOpus/…`, with `FormatVersion`, namespaced IDs and doc 12's "disable the row, never crash" rule.

| Asset | Kind | Key fields |
|---|---|---|
| `Products` | CP data | `ItemId` (key), `Family` (Vial / Consumable / Fertilizer / Combat / Sellable / Gift / AnimalInfusion / Reagent / pack-defined), `Uses` [typed records below], `Price` {`Mode` (Derived / Fixed), `Markup`, `Flat`, `Value`, `ReferenceRecipe`}, `CategoryRole` (Artisan / Reagent / MetalBar), `SoldAt` [Shipping, Finch, Agnes, pack-defined] (where it can be sold; the price is always the shipping price), `AutoCollect` (null = from `Family`: only Reagent goes to the Satchel), `GiftDefault` (Love / Like / Neutral / Dislike / Hate), `UsesKeys` (i18n for the Uses line) |
| `Effects` | CP data | `Id`, `Kind` (VanillaStats / Custom), `Stats` {vanilla buff fields} or `Handler` + `Params`, `Tiers` {`Weak`, `Strong`, pack-defined: {`Strength`, `Augment` (bool or params)}}, `DaySchedule` (optional: weekday → effect ID, for Planetary Influence), `Duration` (minutes, or `Passive`), `Slot` (Food / Drink / Potion / Elixir / Coating / Passive), `IconKey`, `NameKey`, `DescKey`, `CombatBenchmark` (a trinket ID, for the sweep) |
| `Data/Buffs` entries | CP data (generated from `Effects`) | one row per effect; custom ones carry `CustomFields` naming the handler |
| `Data/Objects` entries | CP data (generated from `Products` + doc 12 `Substances`) | `Price`, `Category`, `Edibility`, `IsDrink`, `Buffs`, `ContextTags` (color and dye tags, `valleyopus_reagent` or `valleyopus_product`) |
| `Data/Trinkets` / ring data | CP data | one row per trinket; `TrinketEffectClass` = our passive-effect class; effect IDs in `CustomFields` |
| `Data/CraftingRecipes` | CP data (compiled from doc 12 `Craft` recipes) | alternate recipes for vanilla Bombs, Mega Bombs and the Rain Totem; trinkets, rings, décor; the three empty containers |
| `Data/CookingRecipes` | CP data (compiled from doc 12 `Cook` recipes) | the kitchen's food and drinks |
| `Data/Machines` appends | CP data | Furnace rules with Bitumen as fuel |
| Contracts | CP data (`Data/SpecialOrders` entries) | `Id`, `ItemId` or tag, `Quality`, `Count`, `Price` (the reward money), `UnlockFlag` (a mail-flag reward), story key (doc 08 owns the arc) |
| Effect handler registry | C# | handler ID → class; public API for C# mods |
| Player effect state | C# state, none saved | derived each tick from the player's vanilla buffs |

Typed use records in `Uses`: `AnimalInfusion` {`Animals`, `Effects` []}, `Edible` {`Energy`, `Health`, `IsDrink`, `Slot` (Food / Drink / Potion / Elixir), `Effects` []}, `Apply` {`Effects` [], `Requires` (MeleeWeapon), `Hours` (6)}, `Fertilizer` {`QualityLevel`, `QualityChance`, `SpeedBoost`, `WaterRetention`}, `FieldTreatment` {`Target` (Weeds / pack-defined), `Radius`}, `Equip` {`Slot` (Trinket / Ring), `Effects` []}, `Placeable` {`ObjectId`}, `Material` {`System` (Dye / Fuel / Crafting), `Ref`}, `Gift` {`Taste`}, `Quest` {`QuestKey`}.

**Derived, never stored:** derived prices (recomputed on asset reload), the Uses line, value-add per chain and per tile-day (the sweep), and each combat item's benchmark ratio.

### Tech hooks
- **Buffs:** each effect is a row: an ID, a kind, its stat changes and/or handler ID with parameters, a duration, an icon and its text keys. Every row also compiles to a `Data/Buffs` row (a custom one carries a `CustomFields` entry naming its handler), for packs' kitchen drinks and other carriers that use the `Buffs` field on `Data/Objects`. Vials don't: a vial applies its own buff when drunk (doc 09 patch 13, doc 15a Technical), and our C# knows which handlers each vial buff carries while the buff is active. C# reads active buffs each tick (cheap: a handful per player).
- **Vial slots:** an elixir's buff always uses one shared buff ID (`CharlesDR.ValleyOpus_Elixir`), so vanilla's same-ID rule makes a new elixir replace the old one and leaves the `food` and `drink` buffs alone. Each potion uses its own buff ID, so potions stack with everything and a repeat restarts its timer.
- **Coatings:** the coating's ID and its end time (in-game time, cleared at day end) live in the weapon's `modData`, so a coating travels with the weapon, syncs in multiplayer and is inert after an uninstall. Attaching is our own click handler in the inventory and chest menus (the bait-on-rod gesture, for melee weapons and our coatings; doc 09 patch 12 stays unused); on-hit effects run from doc 09 patch 11, on monster damage, which reads the weapon's coating and never touches its enchantments.
- **Fertilizer:** 1.6 hard-codes fertilizer behaviour by item ID, so one Harmony postfix per fertilizer query (quality, speed, retention) returns our data for our IDs. Vanilla placement and one-per-tile rules stay. *Risk:* other fertilizer mods patch the same methods; test with the popular ones (doc 17).
- **Field-treatment actions:** one use-action handler for non-edible products other than coatings.
- **Kitchen and crafting menu reach the Satchel:** vanilla cooking and crafting look in the inventory and fridges, not in the Satchel; spike S22 checks that a postfix can offer the Satchel's Elements too (doc 09 §14).
- **Trinkets:** one `TrinketEffect` subclass for all our trinkets. **Rings:** Harmony on equip and unequip, or a framework if doc 09 picks one.
- **Dyes:** color and dye-strength context tags (exact tag names to verify against 1.6).
- **Category numbers** and the professions they trigger: verified by spike S16 (Artisan and Gemologist by category); the Blacksmith bonus comes from a Harmony postfix keyed on `valleyopus_metal_bar` (§6, doc 09 patch 9).
- **Prices:** derived prices are computed in C# at load and written into the generated `Data/Objects` rows, so every shop, the shipping bin and Lookup Anything read a plain vanilla price.
- **1.7:** `Data/ContextTags` may let crafting recipes take tags, which would let the Glass Rose become a crafting recipe; nothing here depends on it.
