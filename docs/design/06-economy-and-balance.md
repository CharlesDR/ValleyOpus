# 06 · Economy & Balance

Benchmarks are to be computed in the balance sweep; the targets below are approved policy.

## Product

### Metrics (compare on both)
For any production setup (a machine plus its required neighbours and support):

- **Gold per tile-day (GPTD)** = (output sell value − input market value) ÷ (tiles occupied, including required neighbours, boilers and support) ÷ days per cycle.
- **Value-add ratio (VAR)** = output sell value ÷ input market value, on a per-ingredient-cost basis. "Market value" is the input's sell price, or its buy price where it can only be bought.

- **Player time (new):** hand actions per in-game day (loading, triggering, unloading, walking between Labs) for a representative setup. Target: a heavily invested mid-game player spends about **a quarter of the day** on alchemy. This is a UX check as much as an economy one (doc 16).

Both money metrics are computed at base quality and again at the setup's realistic quality. Arcane setups are measured on **average conditions over a week**, not their best day.

### Vanilla benchmarks
Kegs, Preserves Jars and Dehydrators across representative inputs per season (e.g. wine/juice from fruit and vegetables, jelly/pickles, dried fruit and mushrooms). This uses the vanilla processing formulas from `Data/Machines`, verified in the sweep. Casks, Fish Smokers and Bee Houses are secondary benchmarks.

### Targets
| Phase | Alchemy vs. vanilla (both GPTD and VAR) |
|---|---|
| **Early game** (Y1 Spring–Summer, no Lab or perks) | **below** kegs, jars and dehydrators; alchemy's early draw is buffs, utility and discovery |
| **Mid game** (Lab T2, L5 profession) | roughly at par on its best routes |
| **Late, heavy investment** (Lab T3, L10, adjacency-optimized) | **at most 150%** of the best comparable vanilla machine, *with perks* (Undecided: whether the cap stays at 150%, see [Q22](../plan.md#q22)) |

Rules that keep this honest:
- **Targets apply at default settings.** Players can change economy knobs in GMCM (U3: player choice beats exploit-proofing), so the caps are a promise about the default game only.
- The cap applies **after** stacking all owned professions (see the all-six test in doc 05) and Lab bonuses.
- Essences themselves sell for less than their inputs (decomposition never prints money).
- **Chains are measured end to end** (doc 15 §6): value-add runs from the raw vanilla inputs that were decomposed to the final product, never per step, since markups compound. Product prices derive from their inputs by a tier markup, and the arcane line earns through quality rather than a higher markup.
- Alchemy's main draw is **non-monetary**: buffs, fertilizers, combat aids, tools and capstones (player-experience pillar 1).
- **Selling pays the shipping price everywhere** (the vanilla convention). Finch, Agnes and any other buyer pay an item's shipping price; they are places to sell, never price levers. Finch's own stock respects the caps: he's a valve for bottlenecks, not a money printer.
- **Dr. Sorenson's bulk contracts:** players are cash-motivated, so a contract pays **more per unit than shipping** or gives a significant non-monetary reward (story, an unlock, a unique item). They count toward the caps.
- **Planetary metals** are priced against vanilla bars.
- **Price benchmarks**: the same pattern as consumables: vanilla machines and goods early and mid game, and the top end set by what's possible with vanilla plus SVE.
- **Alternate recipes for vanilla items** never cost more than the vanilla recipe; a discount above about 10% needs a more complex route (crafted ingredients, extra steps). Higher effort for a better ratio is the accepted trade, as in ore processing.
- **Grand rituals** are measured per batch-day *and* per tile (the circle's footprint), averaged over the conditions needed to run them.

Undecided: whether early alchemy may earn less than shipping the raw crop (base Tier 1 is about 0.96×, about 1.2× with the flower Bonus), see [Q5](../plan.md#q5).

### Other benchmarks
- **Power baselines:** product power (consumables, buffs, equipment) is benchmarked against vanilla in the early and mid game; the top end is defined by **SVE's consumables and equipment** (doc 15).
- **Effect rules (doc 15 §3a):** every custom effect has a weak tier (vanilla benchmark) and a strong tier (SVE benchmark). An effect gated by something the player can't control (weekday, weather, season, moon, time of day) gets a **control premium** of about ×1.5 over an always-on effect of its tier. **Indirect boosters** (such as the Azoth Diffuser) use looser rules than direct producers, and several in one area never stack. No effect duplicates a vanilla profession. Money-making animal infusions are checked per animal-day against the animal's normal produce.
- **Combat:** every combat preparation and passive effect is compared with the **Combat Mastery trinkets**, and none may be more impactful than a trinket.
- **Late-game space:** the full endgame production set must fit with room to spare in **four T3 Labs, one per Familiar** (doc 02).
- **Condition stacking:** Tier 3 recipes may stack many conditions (weekday, weather, moon, location, catalyst). Undecided: whether stacking needs a limit, see [Q22](../plan.md#q22); the sweep reports how many days a year each recipe can run.

### Balance sweep
1. Item sweep: decompose every vanilla item (and later, the top content mods) and tabulate Prime yields per season → check the ≥3-source rule (doc 03).
2. Setup sweep: compute GPTD and VAR for each apparatus route and arrangement → check the phase targets.
3. Output: a spreadsheet plus flagged violations, re-run whenever the data changes (scriptable from the data files).
