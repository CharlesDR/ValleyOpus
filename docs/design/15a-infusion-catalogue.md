# 15a · Infusion Catalogue

Parent doc: [15-products-and-outside-uses.md](15-products-and-outside-uses.md). Doc 15 §2a owns the vial rules (forms, containers, slots, durations, stacking); this doc lists what each Element does in each form. Elements and tiers are from [doc 03a](03a-substances-catalog.md).

## Product

### How to read it
- **The container sets the kind of effect, the Element sets the exact bonus, and the Element's tier sets roughly how strong it is** (doc 15 §2a). A **potion** is instant or a burst of at most 30 seconds, an **elixir** is a long buff in its own slot, and a **coating** gives a melee weapon an on-hit effect for 6 in-game hours.
- **Not every Element fills every container.** A dash means that form shows "No effect" on the Infuse tab. An Element whose main job is a material (glass, metals, dyes, residue) makes no vials.
- **Power Elements make no vials.** Vapor, Fulgur and Flamma Viva exist only as power (doc 03b rule 3), so they are never on the Infuse shelf.
- **Bonuses stay distinct.** Where two Elements share a theme, the later one is an upgrade of the earlier one and says so (the speed line, the armour-breaking acids, the explosives, the undead banes); otherwise each bonus belongs to one Element.
- **Every number is a placeholder** for the balance sweep (doc 06). Effects named in bold are rows in doc 15 §3 and §3a; the rest are new rows of the same registry. **H** marks an effect that needs a Harmony patch on vanilla behaviour; everything else is light C# on the handler path.

### Strength by tier
| Form | Tier 1 | Tier 2 |
|---|---|---|
| **Potion** | a small instant restore (about a Field Snack) or a burst of up to 20 s | a large instant restore (below a vanilla Life Elixir or Energy Tonic) or a burst of up to 30 s |
| **Elixir** | one modest effect: a vanilla stat +1 (Speed +2 for Motus, as Charles set it), a skill +1, or a custom effect's weak tier; lasts 8 in-game hours | a stronger stat, or a weak tier plus an augmentation; lasts 12 in-game hours |
| **Coating** | one on-hit effect at a low chance or size | a higher chance or size, or a second effect |

All three stay under the combat cap (doc 15 §5): a coating's or an elixir's whole-day impact, counted with its cost, may not exceed wearing one Combat Mastery trinket all day.

### Tier 1
| Element | Potion | Elixir | Coating |
|---|---|---|---|
| **Ros Maialis** (May Dew) | **Morning Dew:** restores 30 energy, 60 if drunk before 9am | **Undine's Gift**, weak (Aqua's signature) | – |
| **Saxum** (Living Stone) | **Bulwark:** 20 s: Defense +5 and no knockback | **Stonesense**, weak (Terra's signature) | **Stonebreaker:** +25% damage to stone and shelled monsters (Rock Crabs, Stone Golems, Duggies) |
| **Pneuma** (Breath) | **Held Breath:** 20 s: immune to Darkness, Nauseous and Slimed | **Tailwind**, weak (Aer's signature): Speed +0.5 | **Gale:** hits knock monsters back 50% further |
| **Sal Fixum** (Fixed Salt) | **Preserve:** your active food and drink buffs gain 1 in-game hour | **Fixative**, weak (Sal's signature): food and drink buff timers run at half speed | **Steady Edge:** crit chance ×1.2 |
| **Sulphur Vivum** (Brimstone) | **Brimstone Burst:** a burst of fire hurts monsters within 2 tiles (no damage to terrain or you) | **Eruption**, weak (Sulphur's signature) | **Kindling:** a monster you kill bursts into flame and burns the monsters next to it |
| **Mercurius Currens** (Quicksilver) | **Volatile** (Mercurius's signature): active buffs' stats ×1.5, their remaining time halved | **Quick Study:** skill XP +10% (H) | **Quicksilver Edge:** weapon speed +15% |
| **Quinta Essentia** | **Quintessence Draught:** restores all energy and health | **Quintessence**, weak (Aether's signature) | **Aetherial:** hits ignore monster Defense |
| **Magma** | **Magma Skin:** 20 s: Defense +3, and monsters that hit you take damage | **Forgeheart:** Mining +1, and pickaxe swings cost 1 less energy | **Molten Edge:** 15% of hits set a strong burn that spreads to one nearby monster |
| **Limus** (Silt) | – | **Fertile Hands:** Farming +1 | **Mired:** 15% of hits root the monster in place for 1 s |
| **Tempestas** (Weather) | **Charged:** 20 s: Attack +10% and Speed +1 | **Stormborn:** on rainy and stormy days Fishing +2 and Luck +1, on other days Fishing +1 (control premium) | **Chain Lightning:** 20% of hits arc to up to 2 nearby monsters for half damage |
| **Pulvis** (Dust) | – | **Digger:** hoeing and artifact spots turn up Clay and artifacts 25% more often | **Sandblast:** 20% of hits blind the monster, so its next attack misses |
| **Calx** (Ash) | – | **Potash:** Foraging +1 | **Quicklime:** hits sting for a little damage over 3 s, stacking up to three times |
| **Quebrith** (Kindling Spirit) | **Short Fuse:** for 30 s, bombs you place go off faster and 1 tile wider (H) | **Sapper:** your bombs never hurt you, and stones they break give 10% more ore | **Blasting:** 10% of hits explode, hurting monsters around the target (never terrain) |
| **Phlogiston** | **Heat Surge:** 20 s: weapon speed +20% | **Inner Fire:** immune to Frozen, and Speed +0.5 in winter and in the Mines' frost levels | **Searing Brand:** burning monsters you hit take double burn damage |
| **Sal Marinum** (Brine) | **Brine Draught:** restores 20 energy and removes Nauseous | **Savour**, weak | **Brined:** +25% damage to Slimes and Grubs |
| **Aqua Fortis** (strong water) | **Etch:** acid splashes monsters within 2 tiles: Defense −2 for 10 s | – | **Acid Edge:** +20% damage to armoured monsters (Defense 2 or more) |
| **Hydragenum** | – | **Tidewise:** fish bite 15% sooner | – |
| **Vitreus** (Crystal) | **Crystal Skin:** 20 s: Defense +6, Speed −1 | **Ladder Sense:** in the Mines and Skull Cavern, one stone on each floor shimmers when you arrive, and breaking it always opens a ladder (vanilla has no stone that hides the ladder; never on the Mines' floor 120 or the Quarry Mine) | – |
| **Bitumen** (Earth-Fire) | – | **Stoker:** Furnaces, Charcoal Kilns and Athanors you load finish 10% faster (an indirect booster, doc 15 §3a: never stacks with another) | **Tar:** hit monsters move 30% slower for 2 s |
| **Metallum** (Metal Seed) | – | the **Midas Draught**, weak | **Lodestone:** while you hold the coated weapon, items fly to you from 3 tiles further (the game's magnet can't single out monster drops) |
| **Sal Volatile** (the White Eagle) | **Smelling Salts:** restores 40 energy and removes Darkness | **Rousing:** Max Energy +30 | – |
| **Miasma** (Smoke) | **Smokescreen:** monsters within 4 tiles lose track of you for 5 s (H) | – | **Choking:** 15% of hits make the monster wander, confused, for 2 s (H) |
| **Motus** (Motion) | **Sprint:** 15 s: Speed +3 | **Swift:** Speed +2 (Charles's example; the top of the speed line after Pneuma's Tailwind) | **Momentum:** each hit within 2 s of the last adds +3% damage, up to +15% |
| **Sol** (Sunlight) | **Sunburst:** a flash stuns monsters within 3 tiles for 1.5 s | **Glow** | **Radiant:** +25% damage to Void and shadow monsters (Shadow Brutes, Shamans, Snipers) |
| **Luna** (Moonwater) | **Tidal Pull:** items on the ground within 8 tiles fly to you | **Lunar Dream** (taken before bed) | **Moonlit:** +20% damage after 6pm |
| **Vitae** (Life) | **Vital Surge:** restores 50 health | **Green Thumb:** Farming +1 and Foraging +1 | – |
| **Spiritus** (Spirit) | **Spirit Sight:** 30 s: artifact spots and forage glow, screen-wide | **Attuned:** Luck +1 | **Exorcise:** +25% damage to ghosts (Ghosts, Carbon and Putrid Ghosts, Haunted Skulls) |
| **Vitriol** (the Green Lion) | – | – | **Green Lion's Bite:** hits lower Defense by 2 for 5 s, stacking to −4 (an upgrade of Aqua Fortis) |
| **Mercurius Fixus** (Fixed Mercury) | – | **Fixative**, strong | – |
| **Cinnabaris** (Vermilion) | **Bloodlust:** 20 s: crit chance ×2 | – | **Vermilion Edge:** crit power +30% |
| **Ordo** (Order) | **Ward:** for 30 s, the next hit that would hurt you is absorbed | **Composure:** immune to Tipsy and Nauseous, and Defense +1 | – |
| **Anima** (Soul) | **Soulfire:** restores 40 energy and 20 health | – | **Animate Blade:** 10% of hits strike twice |
| **Mercurius Philosophorum** | – | **Philosopher's Insight:** skill XP +20% (an upgrade of Quick Study; H) | – |
| **Tenebrae** (Void, dark twin) | **Void Step:** you blink 4 tiles the way you face (H) | **Nightwalker:** after 6pm and in the Mines, Defense +2 | **Void Touch:** 10% of hits deal an extra 5% of the monster's maximum health |
| **Mors** (Death, dark twin) | **Death's Door:** 15 s: while below 25% health, Attack +30% | – | **Withering:** hit monsters deal 20% less damage for 5 s |
| **Perditio** (Entropy, dark twin) | – | **Unmaking:** 10% of tool swings break a stone, twig or weed outright | – |
| Flamma Viva, Vapor, Fulgur | power only: no vials | | |
| Caput Mortuum | residue: no vials | | |

### Tier 2
| Element | Potion | Elixir | Coating |
|---|---|---|---|
| **Vigor** | **Vigor Potion:** restores 120 energy | **Enduring:** Max Energy +60 (an upgrade of Sal Volatile's Rousing) | – |
| **Balsamum** (Balm) | **Balsamum Potion:** restores 100 health | **Vitality** | – |
| **Panacea** | **Cleanse** | **Hale:** Immunity +4 | – |
| **Cinis Phoenicis** (Phoenix Ash) | – | **Second Wind** (the elixir ends when it saves you) | – |
| **Aqua Vitae** | **Liquid Courage:** 30 s: Attack +15% and Defense −2, and no Tipsy | **Good Cheer** | – |
| **Ectoplasm** | – | **Spectral** | – |
| **Terra Viva** (Living Soil) | – | **Earthbound:** Farming +2 and Foraging +1 (an upgrade of Vitae's Green Thumb) | – |
| **Gelum** (Frost) | **Frost Nova:** monsters within 3 tiles freeze for 2 s | **Winter's Calm:** Fishing +2 in winter, +1 in other seasons (control premium) | **Frostbite:** 15% of hits freeze the monster for 1.5 s (held below the Ice Rod) |
| **Venenum** (Poison) | – | – | **Poisoned:** hits poison the monster for damage over 5 s, stacking up to three times |
| **Pulvis Pyrius** (Black Powder) | **Powder Flash:** a Cherry Bomb-sized blast around you that hurts only monsters | **Demolitions:** your bombs never hurt you and deal 25% more damage to monsters (an upgrade of Quebrith's Sapper) | **Blasting Edge:** 15% of hits explode (an upgrade of Quebrith's Blasting) |
| **Aqua Regia** | – | – | **Royal Acid:** hits lower Defense by 3 for 5 s, stacking to −6 (an upgrade of Vitriol) |
| **Argentum** (Silver) | – | – | **Silvered:** +30% damage to ghosts, skeletons and mummies (an upgrade of Spiritus's Exorcise) |
| Vitrum, Electrum, Rebis, Orichalcum, Stannum, Plumbum, Smaltum | materials: no vials | | |

Not in this pass: the eight Primes, the Tier 3 capstones and the Hourglass of Mercury's Element (the content pass, [PL12](../plan.md#pl12)).

### Count
Tier 1 gives 26 potions, 30 elixirs and 27 coatings; Tier 2 gives 6 potions, 9 elixirs and 5 coatings: 103 vials in all, from 48 Elements.

## Technical
- **Data:** each vial is a `Products` row with `Family` Vial and one use: a potion or elixir is `Edible` {`Effects`, `Slot`: Potion or Elixir, and a potion's burst `Seconds` or an elixir's `Minutes`}, a coating is `Apply` {`Effects`, `Requires`: MeleeWeapon, `Minutes`: 360}. A `Vials` row, keyed by the vial item, names its `Element`, `Form` and `Container`. The Bench's Infuse preview and the Alembic's "Fill vials" task read the same rows, so an Element's forms are exactly the rows that exist (doc 12 `Fill` recipes). The base pack writes them from `tools/basepack/infusions.py`.
- **Effects** are rows in doc 15's `Effects` registry: vanilla buff stats (`Stats`, Data/Buffs field names) and/or one custom `Handler` with string `Params`. The handler names are fixed in the engine (`EffectHandlers`) and the validator warns on any other. They fall in three groups:
  - **instant**, run when a potion is drunk: Restore, ExtendFood, Volatile, Burst, Stun, ShredArea, Smoke, Pull;
  - **while the buff lasts**: Immune, NoKnockback, Thorns, Ward, ShortFuse, SpiritSight, Stonesense, Fixative, Eruption, XpBoost, Quintessence, PickaxeThrift, WhenStats (stats that hold only in the rain or the cold), Digger, Sapper, Savour, Tidewise, LadderSense, Stoker, Midas, Glow, LunarDream, UndinesGift;
  - **on a coated weapon's hits**: VsNames (a monster family, matched on the monster's internal name so packs and SVE monsters can join), VsArmoured, AfterTime, IgnoreDefense, Momentum, OnKillBurn, Burn, Root, Chain, Blind, Dot, Explode, Searing, Slow, Confuse, ShredHit, Twice.
- **Drinking** (patch 13): a vial applies its buff itself when eaten, so the item has no `Buffs` field. A potion is a buff with its own ID, the vial's item ID; the elixir's buff ID is always `CharlesDR.ValleyOpus_Elixir`, so a new elixir replaces the old. The buff's icon is the vial's sprite.
- **Coatings:** a coating is stored in the weapon's `modData` (the vial's ID, the day and the end time), so it travels with the weapon and ends at day end. It goes on through our own click handler in the inventory and chest menus, with no patch on vanilla's attach path (patch 12 is unused). While the weapon is held, the coating shows as a buff named after it, which also carries its stats (Gale's knockback, Steady Edge's crit chance, Lodestone's magnetism). Its hit effects run in patch 11: before the hit, a per-monster bonus is applied by lowering that monster's Defense for the one call and restoring it after, so a bonus never touches other monsters or the weapon's enchantments; after the hit, the on-hit and on-kill effects run on the monsters whose health dropped. Follow-up damage (chains, burns, stings, second strikes) goes through vanilla's damage call, so damage numbers, kills, drops and XP work as usual, and it never triggers on-hit effects again.
- **Failures stay small:** each patch is applied on its own, and each handler group catches and logs its own errors, so one broken hook turns off only its bonuses.
- **Verification:** the validator checks that every vial row names an existing Element, a form its container allows and a product row with that form's use, and that every effect row names a known handler or stat; a base-pack test checks every vial's slot and duration against doc 15 §2a. In-game checks are in TESTING.md. The balance sweep reports every coating and elixir against the combat cap (doc 06).
