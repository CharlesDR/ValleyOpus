"""Build 1's world (docs 11, 14, 08a, 18): the Spring slice's unlocks, workshop rooms and bundles, hints, the three
workshop-bound NPCs, the starter chain, mail and the Lab. Ported from the sos.3 trial's world data and cut to the
slice (plan "Build 1 scope"). build_base_pack.py calls fill() to write the registry rows; world_pack.py writes the
maps, events and NPC assets.

IDs are permanent once shipped (doc 09 §11). Every count, cost and price is a placeholder for the sweep (doc 06).
Dialogue and scene text are drafts until Charles rewrites them (plan PL7)."""

from collections import OrderedDict

P = "CharlesDR.ValleyOpus_"


def o(i):
    return "(O)" + str(i)


def v(local):
    return P + local


# Base-game gates (doc 14 §5): one GSQ each, so the CC and Joja routes never leak into data.
GATES = {
    "CcOpen": "PLAYER_HAS_MAIL Host ccDoorUnlock Received",
    "Guild": "PLAYER_HAS_MAIL Host guildMember Received",
}

# id -> kind, grants [(type, ref, count)], source (type, ref), requires [unlock ids or "gate:<Gate>"], pace, name, how-to line.
# Tier II rows are listed so the codex Unlocks page shows them as silhouettes; their rooms have no bundles in build 1,
# so they never fire, and they grant nothing here.
UNLOCKS = OrderedDict([
    ("Intro", ("Story", [("Item", "(O)" + P + "Satchel", 1), ("Item", "(O)" + P + "Lens", 1),
                         ("Place", "(BC)" + P + "AlchemyBench", 1), ("Place", "(BC)" + P + "Alembic", 1),
                         ("Place", "(BC)" + P + "Retort", 1), ("Place", "(BC)" + P + "Athanor", 1),
                         ("CraftingRecipe", P + "AlchemyBench", 0), ("CraftingRecipe", P + "EmptyElixirFlask", 0),
                         ("CraftingRecipe", P + "EmptyPotionVial", 0), ("CraftingRecipe", P + "EmptyCoatingAmpule", 0),
                         ("CraftingRecipe", P + "Alembic", 0),
                         ("CraftingRecipe", P + "Retort", 0), ("CraftingRecipe", P + "Satchel", 0), ("CraftingRecipe", P + "Lens", 0)],
               ("Intro", ""), ["gate:CcOpen"], "Spring", "The derelict workshop", "Oriel finds you in town after the Community Center opens.")),
    ("FurnaceRoom", ("Apparatus", [("CraftingRecipe", P + "Athanor", 0), ("CraftingRecipe", P + "HermeticVessel", 0),
                                   ("Flag", P + "Blueprint_LabT1", 0), ("Mail", P + "Mail_LabBlueprint", 0)],
                     ("WorkshopRoom", "FurnaceRoom"), [], "Spring", "The Furnace Room", "Restore the Furnace Room.")),
    ("TobinArrives", ("NPC", [("CraftingRecipe", P + "Calcinator", 0), ("Mail", P + "Mail_Tobin", 0)],
                      ("Delay", "1"), ["FurnaceRoom"], "Spring", "Tobin arrives", "Tobin comes the day after the Furnace Room is restored.")),
    # Build 1 sets these flags, but nothing appears yet (plan "Build 1 scope": NPCs).
    ("FinchRoute", ("NPC", [], ("Delay", "7"), ["FurnaceRoom"], "Spring", "Finch's wagon", "Finch starts his route a week after the Furnace Room.")),
    ("IvoGuild", ("NPC", [], ("Delay", "0"), ["FurnaceRoom", "gate:Guild"], "Spring", "Ivo at the Guild", "Ivo turns up at the Adventurer's Guild.")),
    ("Cistern", ("Apparatus", [], ("WorkshopRoom", "Cistern"), [], "Summer", "The Cistern", "Restore the Cistern.")),
    ("Library", ("Capacity", [], ("WorkshopRoom", "Library"), [], "Summer", "The Library", "Restore the Library: the Bench takes three things.")),
])

# Workshop rooms (doc 14 §2): id -> tier, motif, host NPC, opens (mode, rooms), bundles, display name, floor style, wall style.
# All seven rooms are laid out on the board; only the Furnace Room has bundles in build 1.
ROOMS = OrderedDict([
    ("EntranceHall", (0, None, "Curator", ("AllOf", []), [], "Entrance Hall", 0, 0)),
    ("FurnaceRoom", (1, "Calcination", "Curator", ("AllOf", ["EntranceHall"]), ["Kindling", "MineSalts", "SpringGleanings"], "Furnace Room", 7, 19)),
    ("Cistern", (2, "Dissolution", "Tobin", ("AllOf", ["FurnaceRoom"]), [], "Cistern", 8, 27)),
    ("Library", (2, "Separation", "Oriel", ("AllOf", ["FurnaceRoom"]), [], "Library", 16, 11)),
    ("Sanctum", (3, "Conjunction", "Oriel", ("AnyOf", ["Cistern", "Library"]), [], "Sanctum", 6, 39)),
    ("Undercroft", (3, "Fermentation", "Curator", ("AnyOf", ["Cistern", "Library"]), [], "Undercroft", 51, 23)),
    ("Observatory", (4, "Distillation", "Curator", ("AnyOf", ["Sanctum", "Undercroft"]), [], "Observatory", 15, 3)),
    ("CrystalVault", (4, "Coagulation", "Curator", ("AnyOf", ["Sanctum", "Undercroft"]), [], "Crystal Vault", 53, 16)),
    ("GreatWorkChamber", (5, "Ritual", "Curator", ("AllOf", ["FurnaceRoom", "Cistern", "Library", "Sanctum", "Undercroft", "Observatory", "CrystalVault"]),
                          [], "Great Work Chamber", 58, 30)),
])

# The Furnace Room's bundles (doc 14 §3, plan "Build 1 scope" 1a): all vanilla, all Spring.
# id -> room, display, slots [(spec, count, min quality)], required (None = all), distinct, reward (item, count).
# A spec is an item ID, "#tag" (space-separated tags must all match) or "cat:<n>".
BUNDLES = OrderedDict([
    ("Kindling", ("FurnaceRoom", "Kindling", [(o(709), 10, 0), (o(382), 5, 0), (o(92), 20, 0)], None, False, (o(388), 50))),
    ("MineSalts", ("FurnaceRoom", "Mine Salts", [(o(334), 5, 0), (o(84), 1, 0), (o(86), 1, 0), (o(80), 3, 0)], None, False, (o(390), 50))),
    ("SpringGleanings", ("FurnaceRoom", "Spring Gleanings", [("#forage_item season_spring", 1, 0)] * 4, None, True, (o(368), 10))),
])

# Hints (doc 07 layers 5 and 6): id -> target recipe (local), channel, text. NPC channels give one a day when talked to
# after their daily line; "Journal" hints are Cyprian's pages, read from the Entrance Hall's lectern and shelves.
HINTS = OrderedDict([
    ("Oriel1", ("Calx", "Oriel", "Oriel: \"Burn salt with fire and you get something white and dry. Builders pay for it.\"")),
    ("Oriel2", ("Limus", "Oriel", "Oriel: \"Mud is just water that has made friends with earth. An Alembic kept cold does the introducing.\"")),
    ("Oriel3", ("SalVolatile", "Oriel", "Oriel: \"Air and salt together make a smell that wakes you up. Try them apart, in a Retort.\"")),
    ("Tobin1", ("Saxum", "Tobin", "Tobin: \"Earth on earth, pressed hard. That's your building stone. I need ten for a Lab.\"")),
    ("Tobin2", ("Magma", "Tobin", "Tobin: \"Fire and earth. Calcine them and you get something that remembers the volcano.\"")),
    ("Tobin3", ("Bitumen", "Tobin", "Tobin: \"Earth and sulphur, set firm. Pitch. Burns slow, and my Calcinator likes it.\"")),
    ("Curator1", ("RosMaialis", "Curator", "The Curator: \"Water, twice over, warmed and gathered again... the May dew. I remember the smell of it.\"")),
    ("Curator2", ("Vitrum", "Curator", "The Curator: \"Dust and lime, in the fire. Glass. The windows here were mine, once.\"")),
    ("Journal1", ("FlammaViva", "Journal", "A burnt page, signed C.: \"Fire fed to fire does not go out. Give the Athanor two measures of Ignis and it will burn for good.\"")),
    ("Journal2", ("Pulvis", "Journal", "A page in a cramped hand, signed C.: \"Earth and air, calcined, fall to a dust finer than flour. Dust is where glass begins.\"")),
    ("Journal3", ("Smaltum", "Journal", "A stained page, signed C.: \"The dead head and white lime, burned together, give the blue of old windows.\"")),
    ("Journal4", ("TerraViva", "Journal", "A page torn from a ledger, signed C.: \"Mud that has been given life ferments into earth that wants to grow things.\"")),
])

# The Entrance Hall's journal pages: hint id -> the hall prop (workshop_dressing.HALL_PROPS) the page lies on.
JOURNAL_PROPS = OrderedDict([("Journal1", "potion_table"), ("Journal2", "desk_lamp"), ("Journal3", "mortar_table"), ("Journal4", "cauldron")])

# NPCs (doc 08a, doc 14 §4): workshop-bound in build 1: no hearts, gifts or schedules outside the workshop.
# id -> display, gender, age, home (room, x, y), birthday, unlock id, gifts (loves, likes), lines
NPCS = OrderedDict([
    ("Oriel", ("Oriel", "Female", "Adult", ("Library", 7, 5), ("Spring", 9), "Intro",
               ([v("Vitrum"), o(74)], [v("Calx"), o(66)]),
               {"Introduction": "So you're the one who opened the old Community Center. I'm Oriel. I study... the older kind of craft.",
                "Mon": "The Primes are everywhere, @. Everything you own is made of seven or eight of them.",
                "Tue": "My old teacher still thinks alchemy is cookery with pretensions. He isn't wrong, exactly.",
                "Wed": "Put your machines and a chest right up against the Bench. Whatever touches it, the Bench can use.",
                "Thu": "An Alembic beside a kindled Athanor is warm. Warm Alembics distill; cold ones dissolve.",
                "Fri": "The Curator and I go back further than he remembers.",
                "Sat": "Gold is not the goal. Gold is the proof.",
                "Sun": "Rest today. The Work keeps."})),
    ("Tobin", ("Tobin", "Male", "Adult", ("Cistern", 7, 5), ("Summer", 14), "TobinArrives",
               ([v("Vitrum"), o(335)], [o(382), o(334), v("Saxum")]),
               {"Introduction": "Name's Tobin. Clint said someone was fixing up the old works under the Community Center. Let's see what she can do.",
                "Mon": "Draw it on the Bench: chest, machine, machine, chest. Automate does the carrying.",
                "Tue": "One process per machine. Two lines fighting over one Retort is how you get a mess.",
                "Wed": "A kindled Athanor heats its whole block, nearest first. It can only spread so far.",
                "Thu": "The Curator and I had words about my Calcinator. He'll come round. Coal's honest.",
                "Fri": "A Lab's worth the Saxum. Everything in it works a little quicker.",
                "Sat": "If it can be done twice, it can be done by a machine.",
                "Sun": "Even engines need a day off. Not mine, but some engines."})),
    ("Curator", ("The Curator", "Male", "Adult", ("EntranceHall", 14, 5), ("Fall", 13), "Intro",
                 ([v("Spiritus")], [v("Anima")]),
                 {"Introduction": "Ah. A visitor. I keep the workshop. Or it keeps me. Will you help me restore it?",
                  "Mon": "Each room asks for things. The board will tell you what.",
                  "Tue": "This workshop was built for the Great Work. It was never finished.",
                  "Wed": "Tobin's coal-furnace offends me. It also works. I am... reconsidering.",
                  "Thu": "There were pages here once. Some of them are still lying about.",
                  "Fri": "I remember a name. It might have been mine.",
                  "Sat": "The Furnace Room was the first room lit, and the last to go cold.",
                  "Sun": "Sunday. Once, there were bells."})),
])

# Shops (Data/Shops): id -> owner, items [(item, price, condition unlock)]
SHOPS = OrderedDict([
    ("Tobin", ("Tobin", [(o(382), 150, None), (o(334), 400, None), ("(BC)" + P + "Calcinator", 1500, "TobinArrives")])),
])

# The starter chain (doc 11, the first evening): each quest appears when the last is done; its reward is material for
# the next step. id -> giver, title, description, objective, reward (item, count). Mirrors StarterQuests.cs.
STARTER_QUESTS = OrderedDict([
    ("Q1", ("Oriel", "Take it apart", "Oriel: \"Everything is made of Primes. Put something into the Athanor and it gives them back. The Satchel will catch them.\"",
            "Decompose any item in the Athanor.", ("(O)" + P + "Ignis", 4))),
    ("Q2", ("Oriel", "Two become one", "Oriel: \"Now open the Alchemy Bench and put two Primes on its canvas. Try Ignis with Ignis.\"",
            "Make any discovery at the Alchemy Bench.", ("(O)" + P + "Aqua", 4))),
    ("Q3", ("Oriel", "A living flame", "Oriel: \"Kindle the Athanor with Ignis and Ignis. Then set an Alembic in the same block as the Athanor and the Bench, and try Aqua with Aqua in the Alembic's zone on the Bench.\"",
            "Kindle the Athanor and make a discovery in a heated Alembic's zone.", (o(382), 5))),
    ("Q4", ("Oriel", "The Furnace Room", "Oriel: \"The Curator's board in the workshop wants things for the Furnace Room. Fill its three bundles.\"",
            "Restore the Furnace Room.", (o(338), 10))),
    ("Q5", ("Tobin", "A room of your own", "Tobin: \"A proper alchemist needs a proper laboratory. Robin can build you one. Then run something in it.\"",
            "Build a Laboratory and run a recipe inside it.", (o(382), 10))),
])

# Mail (Data/mail): id -> text. "@" is the farmer's name.
MAIL = OrderedDict([
    ("Mail_Tobin", "Heard you got the old furnace lit.^I'll be in the workshop from today. I've brought plans for a coal-fired Calcinator. Faster than that old Athanor, if less pretty.^   -Tobin"),
    ("Mail_LabBlueprint", "@,^Oriel came by with some old drawings for an alchemy laboratory. I can build it for you: a small stone room with a hearth and a dark corner.^Come by the shop when you have the materials.^   -Robin"),
])


def fill(registries, i18n):
    """Writes the world's registry rows and strings into the base pack's tables."""
    for uid, (kind, grants, source, requires, pace, name, how) in UNLOCKS.items():
        registries["Unlocks"][P + uid] = OrderedDict([
            ("Kind", kind),
            ("Grants", [OrderedDict([("Type", t), ("Ref", r)] + ([("Count", c)] if c else [])) for t, r, c in grants]),
            ("Source", {"Type": source[0], "Ref": source[1]}),
            ("Requires", [GATES[r[5:]] if r.startswith("gate:") else P + r for r in requires]),
            ("Pace", pace), ("NameKey", "unlock." + uid + ".name"), ("SourceKey", "unlock." + uid + ".how")])
        i18n["unlock." + uid + ".name"] = name
        i18n["unlock." + uid + ".how"] = how

    for rid, (tier, motif, host, opens, bundles, display, floor, wall) in ROOMS.items():
        registries["WorkshopRooms"][P + rid] = OrderedDict([
            ("Tier", tier), ("Motif", P + motif if motif else None), ("Host", P + host),
            ("Opens", {opens[0]: [P + r for r in opens[1]]}), ("Bundles", [P + b for b in bundles]),
            ("Unlocks", [P + rid] if rid in UNLOCKS else []),
            ("Location", P + "Workshop"), ("NameKey", "room." + rid + ".name")])
        i18n["room." + rid + ".name"] = display

    for bid, (room, display, slots, required, distinct, reward) in BUNDLES.items():
        slot_rows = []
        for spec, count, quality in slots:
            s = OrderedDict()
            if spec.startswith("#"):
                s["Tag"] = spec[1:]
            elif spec.startswith("cat:"):
                s["Category"] = int(spec[4:])
            else:
                s["Item"] = spec
            if count > 1:
                s["Count"] = count
            if quality:
                s["MinQuality"] = quality
            slot_rows.append(s)
        row = OrderedDict([("Room", P + room), ("Slots", slot_rows), ("Distinct", distinct),
                           ("Reward", {"Item": reward[0], "Count": reward[1]}), ("NameKey", "bundle." + bid + ".name")])
        if required:
            row["Required"] = required
        registries["WorkshopBundles"][P + bid] = row
        i18n["bundle." + bid + ".name"] = display

    requires = {"Oriel": "Intro", "Curator": "Intro", "Tobin": "TobinArrives", "Journal": "Intro"}
    for hid, (target, channel, text) in HINTS.items():
        registries["Hints"][P + hid] = OrderedDict([
            ("Target", P + target), ("Channel", channel), ("Reveals", "Inputs"), ("Requires", P + requires[channel]),
            ("DivinationCost", 0), ("TextKey", "hint." + hid)])
        i18n["hint." + hid] = text
