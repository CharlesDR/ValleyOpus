"""The slice's vials (doc 15a, approved by Charles 2027-01-01): for each Element the game already has, its potion,
elixir and coating. The container sets the kind of effect, the Element the exact bonus, the tier roughly how strong.

Each form is (bonus name, description, effects). A potion's effects may carry "Seconds" (a burst of at most 30 s;
none = instant). Each effect is one Effects row: vanilla buff stats ("Stats", Data/Buffs field names) and/or one
custom handler with string params (Effects/VialService.cs). Every number is a placeholder for the balance sweep.

Vial item IDs are Element + form (SaxumPotion); the three vials of build 0.1.0 keep their IDs. A vial is named
"<Element> <Form>" unless NAMES gives it one (the Midas Draught)."""

ELIXIR_MINUTES = {1: 480, 2: 720}   # 8 and 12 in-game hours (doc 15 §2a)
COATING_MINUTES = 360               # 6 in-game hours, or until the day ends

NAMES = {("Metallum", "Elixir"): "Midas Draught"}

# Monster families for the "more damage to" coatings: matched on the monster's internal name, so packs can join.
STONE_MONSTERS = "Rock Crab,Lava Crab,Iridium Crab,Stone Golem,Wilderness Golem,Duggy,Magma Duggy"
SHADOW_MONSTERS = "Shadow Brute,Shadow Shaman,Shadow Sniper,Shadow Girl,Shadow Guy"
GHOSTS = "Ghost,Carbon Ghost,Putrid Ghost,Haunted Skull"
SLIMES = "Green Slime,Frost Jelly,Sludge,Tiger Slime,Big Slime,Grub,Mutant Grub,Cave Fly"


def fx(id, stats=None, handler=None, seconds=None, **params):
    row = {"Id": id}
    if stats:
        row["Stats"] = stats
    if handler:
        row["Handler"] = handler
        row["Params"] = {k: str(v) for k, v in params.items()}
    if seconds:
        row["Seconds"] = seconds
    return row


VIALS = {
    # ── Tier 1 ──
    "RosMaialis": {
        "Potion": ("Morning Dew", "Restores 30 energy, or 60 before 9am.",
                   [fx("MorningDew", handler="Restore", Energy=30, EarlyEnergy=60, EarlyBefore=900)]),
        "Elixir": ("Undine's Gift", "Half of your waterings use no water.", [fx("UndinesGift", handler="UndinesGift", Chance=0.5)]),
    },
    "Saxum": {
        "Potion": ("Bulwark", "For 20 seconds: Defense +5, and hits don't knock you back.",
                   [fx("Bulwark", {"Defense": 5}, "NoKnockback", seconds=20)]),
        "Elixir": ("Stonesense", "Stones you break sometimes give an extra ore.", [fx("Stonesense", handler="Stonesense", Chance=0.08)]),
        "Coating": ("Stonebreaker", "+25% damage to stone and shelled monsters (Rock Crabs, Stone Golems, Duggies).",
                    [fx("Stonebreaker", handler="VsNames", Bonus=0.25, Names=STONE_MONSTERS)]),
    },
    "Pneuma": {
        "Potion": ("Held Breath", "For 20 seconds: immune to Darkness, Nauseous and Slimed.",
                   [fx("HeldBreath", handler="Immune", seconds=20, Buffs="darkness,nauseous,slimed")]),
        "Elixir": ("Tailwind", "Speed +0.5.", [fx("Tailwind", {"Speed": 0.5})]),
        "Coating": ("Gale", "Hits knock monsters back 50% further.", [fx("Gale", {"KnockbackMultiplier": 0.5})]),
    },
    "SalFixum": {
        "Potion": ("Preserve", "Your active food and drink buffs gain 1 in-game hour.", [fx("Preserve", handler="ExtendFood", Minutes=60)]),
        "Elixir": ("Fixative", "Food and drink buff timers run at half speed.", [fx("Fixative", handler="Fixative", Rate=0.5)]),
        "Coating": ("Steady Edge", "Critical hit chance x1.2.", [fx("SteadyEdge", {"CriticalChanceMultiplier": 0.2})]),
    },
    "SulphurVivum": {
        "Potion": ("Brimstone Burst", "A burst of fire hurts monsters within 2 tiles. It never harms you or the ground.",
                   [fx("BrimstoneBurst", handler="Burst", Radius=2, Damage=25, Look="fire")]),
        "Elixir": ("Eruption", "Now and then a stone you break bursts and breaks the stones around it (in the mines).",
                   [fx("Eruption", handler="Eruption", Chance=0.05, Radius=1)]),
        "Coating": ("Kindling", "A monster you kill bursts into flame and burns the monsters next to it.",
                    [fx("Kindling", handler="OnKillBurn", Radius=1.5, Damage=4, Seconds=3)]),
    },
    "MercuriusCurrens": {
        "Potion": ("Volatile", "Your active buffs' stats x1.5, and their time left is halved.",
                   [fx("Volatile", handler="Volatile", Scale=1.5, Time=0.5)]),
        "Elixir": ("Quick Study", "Skill experience +10%.", [fx("QuickStudy", handler="XpBoost", Bonus=0.1)]),
        "Coating": ("Quicksilver Edge", "Weapon speed +15%.", [fx("QuicksilverEdge", {"WeaponSpeedMultiplier": 0.15})]),
    },
    "QuintaEssentia": {
        "Potion": ("Quintessence Draught", "Restores all your energy and health.", [fx("QuintessenceDraught", handler="Restore", Full="true")]),
        "Elixir": ("Quintessence", "Your other alchemical effects are 10% stronger.", [fx("Quintessence", handler="Quintessence", Bonus=0.1)]),
        "Coating": ("Aetherial", "Hits ignore monster Defense.", [fx("Aetherial", handler="IgnoreDefense")]),
    },
    "Magma": {
        "Potion": ("Magma Skin", "For 20 seconds: Defense +3, and monsters that hit you take damage.",
                   [fx("MagmaSkin", {"Defense": 3}, "Thorns", seconds=20, Damage=15)]),
        "Elixir": ("Forgeheart", "Mining +1, and pickaxe swings cost 1 less energy.",
                   [fx("Forgeheart", {"MiningLevel": 1}, "PickaxeThrift", Energy=1)]),
        "Coating": ("Molten Edge", "15% of hits set a strong burn that spreads to one nearby monster.",
                    [fx("MoltenEdge", handler="Burn", Chance=0.15, Damage=6, Seconds=4, Spread=1)]),
    },
    "Limus": {
        "Elixir": ("Fertile Hands", "Farming +1.", [fx("FertileHands", {"FarmingLevel": 1})]),
        "Coating": ("Mired", "15% of hits root the monster in place for 1 second.", [fx("Mired", handler="Root", Chance=0.15, Ms=1000)]),
    },
    "Tempestas": {
        "Potion": ("Charged", "For 20 seconds: Attack +10% and Speed +1.",
                   [fx("Charged", {"AttackMultiplier": 0.1, "Speed": 1}, seconds=20)]),
        "Elixir": ("Stormborn", "On rainy and stormy days Fishing +2 and Luck +1; on other days Fishing +1.",
                   [fx("Stormborn", {"FishingLevel": 1}, "WhenStats", When="rain", Stats="FishingLevel:1,LuckLevel:1")]),
        "Coating": ("Chain Lightning", "20% of hits arc to up to 2 nearby monsters for half damage.",
                    [fx("ChainLightning", handler="Chain", Chance=0.2, Targets=2, Scale=0.5, Radius=3)]),
    },
    "Pulvis": {
        "Elixir": ("Digger", "Hoeing and artifact spots turn up clay and artifacts 25% more often.",
                   [fx("Digger", handler="Digger", Chance=0.25)]),
        "Coating": ("Sandblast", "20% of hits blind the monster, so its next attack misses.", [fx("Sandblast", handler="Blind", Chance=0.2)]),
    },
    "Calx": {
        "Elixir": ("Potash", "Foraging +1.", [fx("Potash", {"ForagingLevel": 1})]),
        "Coating": ("Quicklime", "Hits sting for a little damage over 3 seconds, stacking up to three times.",
                    [fx("Quicklime", handler="Dot", Damage=2, Seconds=3, Stacks=3)]),
    },
    "Quebrith": {
        "Potion": ("Short Fuse", "For 30 seconds, bombs you place go off faster and 1 tile wider.",
                   [fx("ShortFuse", handler="ShortFuse", seconds=30, Fuse=0.6, Radius=1)]),
        "Elixir": ("Sapper", "Your bombs never hurt you, and stones they break give 10% more ore.",
                   [fx("Sapper", handler="Sapper", OreChance=0.1)]),
        "Coating": ("Blasting", "10% of hits explode, hurting monsters around the target (never the ground).",
                    [fx("Blasting", handler="Explode", Chance=0.1, Radius=1, Scale=0.5)]),
    },
    "Phlogiston": {
        "Potion": ("Heat Surge", "For 20 seconds: weapon speed +20%.", [fx("HeatSurge", {"WeaponSpeedMultiplier": 0.2}, seconds=20)]),
        "Elixir": ("Inner Fire", "Immune to Frozen, and Speed +0.5 in winter and on the mines' frost levels.",
                   [fx("InnerFireWarmth", handler="Immune", Buffs="frozen"),
                    fx("InnerFireSpeed", handler="WhenStats", When="cold", Stats="Speed:0.5")]),
        "Coating": ("Searing Brand", "Burning monsters you hit take double burn damage.", [fx("SearingBrand", handler="Searing", Scale=2)]),
    },
    "SalMarinum": {
        "Potion": ("Brine Draught", "Restores 20 energy and removes Nauseous.",
                   [fx("BrineDraught", handler="Restore", Energy=20, Cleanse="nauseous")]),
        "Elixir": ("Savour", "Cooked food restores 15% more energy and health.", [fx("Savour", handler="Savour", Bonus=0.15)]),
        "Coating": ("Brined", "+25% damage to slimes and grubs.", [fx("Brined", handler="VsNames", Bonus=0.25, Names=SLIMES)]),
    },
    "AquaFortis": {
        "Potion": ("Etch", "Acid splashes monsters within 2 tiles: Defense -2 for 10 seconds.",
                   [fx("Etch", handler="ShredArea", Radius=2, Amount=2, Ms=10000)]),
        "Coating": ("Acid Edge", "+20% damage to armoured monsters (Defense 2 or more).",
                    [fx("AcidEdge", handler="VsArmoured", Bonus=0.2, MinDefense=2)]),
    },
    "Hydragenum": {
        "Elixir": ("Tidewise", "Fish bite 15% sooner.", [fx("Tidewise", handler="Tidewise", Bonus=0.15)]),
    },
    "Vitreus": {
        "Potion": ("Crystal Skin", "For 20 seconds: Defense +6, Speed -1.", [fx("CrystalSkin", {"Defense": 6, "Speed": -1}, seconds=20)]),
        "Elixir": ("Ladder Sense", "In the mines and Skull Cavern, one stone on each floor shimmers: it hides a ladder.",
                   [fx("LadderSense", handler="LadderSense")]),
    },
    "Bitumen": {
        "Elixir": ("Stoker", "Furnaces, Charcoal Kilns and Athanors you load finish 10% faster.",
                   [fx("Stoker", handler="Stoker", Bonus=0.1, Machines="(BC)13,(BC)114,(BC)HeavyFurnace,(BC)CharlesDR.ValleyOpus_Athanor")]),
        "Coating": ("Tar", "Hit monsters move 30% slower for 2 seconds.", [fx("Tar", handler="Slow", Scale=0.3, Ms=2000)]),
    },
    "Metallum": {
        "Elixir": ("Midas Draught", "5% of the ore you mine comes out one metal higher.", [fx("Midas", handler="Midas", Chance=0.05)]),
        "Coating": ("Lodestone", "While you hold the weapon, items fly to you from 3 tiles further.",
                    [fx("Lodestone", {"MagneticRadius": 192})]),
    },
    "SalVolatile": {
        "Potion": ("Smelling Salts", "Restores 40 energy and removes Darkness.",
                   [fx("SmellingSalts", handler="Restore", Energy=40, Cleanse="darkness")]),
        "Elixir": ("Rousing", "Max energy +30.", [fx("Rousing", {"MaxStamina": 30})]),
    },
    "Miasma": {
        "Potion": ("Smokescreen", "Monsters within 4 tiles lose track of you for 5 seconds.",
                   [fx("Smokescreen", handler="Smoke", Radius=4, Ms=5000)]),
        "Coating": ("Choking", "15% of hits leave the monster wandering, confused, for 2 seconds.",
                    [fx("Choking", handler="Confuse", Chance=0.15, Ms=2000)]),
    },
    "Motus": {
        "Potion": ("Sprint", "For 15 seconds: Speed +3.", [fx("Sprint", {"Speed": 3}, seconds=15)]),
        "Elixir": ("Swift", "Speed +2.", [fx("Swift", {"Speed": 2})]),
        "Coating": ("Momentum", "Each hit within 2 seconds of the last adds +3% damage, up to +15%.",
                    [fx("Momentum", handler="Momentum", Step=0.03, Max=0.15, Window=2000)]),
    },
    "Sol": {
        "Potion": ("Sunburst", "A flash stuns monsters within 3 tiles for 1.5 seconds.", [fx("Sunburst", handler="Stun", Radius=3, Ms=1500)]),
        "Elixir": ("Glow", "A light circle around you, like a Glow Ring.", [fx("Glow", handler="Glow", Radius=10)]),
        "Coating": ("Radiant", "+25% damage to void and shadow monsters.", [fx("Radiant", handler="VsNames", Bonus=0.25, Names=SHADOW_MONSTERS)]),
    },
    "Luna": {
        "Potion": ("Tidal Pull", "Items on the ground within 8 tiles fly to you.", [fx("TidalPull", handler="Pull", Radius=8)]),
        "Elixir": ("Lunar Dream", "Take it before bed: you dream of one recipe you haven't found yet.", [fx("LunarDream", handler="LunarDream")]),
        "Coating": ("Moonlit", "+20% damage after 6pm.", [fx("Moonlit", handler="AfterTime", Bonus=0.2, Time=1800)]),
    },
    "Vitae": {
        "Potion": ("Vital Surge", "Restores 50 health.", [fx("VitalSurge", handler="Restore", Health=50)]),
        "Elixir": ("Green Thumb", "Farming +1 and Foraging +1.", [fx("GreenThumb", {"FarmingLevel": 1, "ForagingLevel": 1})]),
    },
    "Spiritus": {
        "Potion": ("Spirit Sight", "For 30 seconds, artifact spots and forage glow, screen-wide.",
                   [fx("SpiritSight", handler="SpiritSight", seconds=30)]),
        "Elixir": ("Attuned", "Luck +1.", [fx("Attuned", {"LuckLevel": 1})]),
        "Coating": ("Exorcise", "+25% damage to ghosts.", [fx("Exorcise", handler="VsNames", Bonus=0.25, Names=GHOSTS)]),
    },
    "Vitriol": {
        "Coating": ("Green Lion's Bite", "Hits lower Defense by 2 for 5 seconds, stacking to -4.",
                    [fx("GreenLionsBite", handler="ShredHit", Amount=2, Max=4, Ms=5000)]),
    },
    "MercuriusFixus": {
        "Elixir": ("Fixative", "Food and drink buff timers stop, and debuff timers run twice as fast.",
                   [fx("FixativeStrong", handler="Fixative", Rate=0, DebuffRate=2)]),
    },
    "Cinnabaris": {
        "Potion": ("Bloodlust", "For 20 seconds: critical hit chance x2.", [fx("Bloodlust", {"CriticalChanceMultiplier": 1.0}, seconds=20)]),
        "Coating": ("Vermilion Edge", "Critical hit power +30%.", [fx("VermilionEdge", {"CriticalPowerMultiplier": 0.3})]),
    },
    "Ordo": {
        "Potion": ("Ward", "For 30 seconds, the next hit that would hurt you is absorbed.", [fx("Ward", handler="Ward", seconds=30)]),
        "Elixir": ("Composure", "Immune to Tipsy and Nauseous, and Defense +1.",
                   [fx("Composure", {"Defense": 1}, "Immune", Buffs="tipsy,nauseous")]),
    },
    "Anima": {
        "Potion": ("Soulfire", "Restores 40 energy and 20 health.", [fx("Soulfire", handler="Restore", Energy=40, Health=20)]),
        "Coating": ("Animate Blade", "10% of hits strike twice.", [fx("AnimateBlade", handler="Twice", Chance=0.1)]),
    },
    "MercuriusPhilosophorum": {
        "Elixir": ("Philosopher's Insight", "Skill experience +20%.", [fx("PhilosophersInsight", handler="XpBoost", Bonus=0.2)]),
    },
    # ── Tier 2 ──
    "Vigor": {
        "Potion": ("Vigor", "Restores 120 energy.", [fx("VigorPotion", handler="Restore", Energy=120)]),
        "Elixir": ("Enduring", "Max energy +60.", [fx("Enduring", {"MaxStamina": 60})]),
    },
    "TerraViva": {
        "Elixir": ("Earthbound", "Farming +2 and Foraging +1.", [fx("Earthbound", {"FarmingLevel": 2, "ForagingLevel": 1})]),
    },
}
