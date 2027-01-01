"""Writes the base pack's world for build 1: the workshop's map and location, Laboratory T1, the three workshop-bound
NPCs (data, dialogue, sprites and portraits), mail, Tobin's shop, the starter chain's quests and the three scenes (the
soft start, the Furnace Room, Tobin's arrival). Ported from the sos.3 trial and cut to the slice. Called by
build_base_pack.py.

Maps reference the game's own tilesheets (townInterior, walls_and_floors) by name; SMAPI loads them from the game's
Content/Maps at runtime, so no vanilla texture is copied into the pack (art license rule)."""

import os
from collections import OrderedDict

import workshop_dressing as D
import world_data as W

P = W.P
TOWN_ENTRANCE = (53, 9)   # behind the Community Center (S13; Charles: never the front door): where the player stands
TOWN_DOOR = (53, 8)       # the cave mouth in the cliff just above it, which holds the Enter action
TOWN_RETURN = (53, 10)

# Tile indices, read from the vanilla Shed map: u = townInterior, w = walls_and_floors.
BORDER = {"tl": 9, "top": 2, "tr": 11, "left": 64, "right": 68, "bl": 160, "br": 167,
          "bottom": 165, "bottom_l": 161, "bottom_r": 166, "door_l": 162, "door_r": 163,
          "sill": 0, "sill_door_l": 96, "sill_door": 165, "sill_door_r": 130}
BOARD = [241, 242, 273, 274]            # a framed chart, 2x2: the bundle board
HEARTH = [666, 667, 698, 699, 730, 731]  # a brick chimney breast, 2x3


def wall_tiles(style):
    base = (style % 16) + 48 * (style // 16)
    return base, base + 16, base + 32


def floor_tiles(style):
    base = 336 + (style % 8) * 2 + (style // 8) * 32
    return base, base + 1, base + 16, base + 17


class TileMap:
    """A small Stardew map in Tiled's TMX format: Back, Buildings, Front and AlwaysFront, plus tile properties."""

    SHEETS = [("untitled tile sheet", "townInterior", 512, 1088), ("walls_and_floors", "walls_and_floors", 256, 688),
              ("townInterior_2", "townInterior_2", 512, 656)]

    def __init__(self, w, h):
        self.w, self.h = w, h
        # Front2 draws over Front (the game sorts layers by their number), for props that stack two things on one tile.
        self.layers = OrderedDict((name, [[None] * w for _ in range(h)]) for name in ["Back", "Buildings", "Front", "Front2", "AlwaysFront"])
        self.tile_props = OrderedDict((name, {}) for name in self.layers)
        self.props = OrderedDict()

    def set(self, layer, x, y, sheet, index):
        if 0 <= x < self.w and 0 <= y < self.h:
            self.layers[layer][y][x] = (sheet, index)

    def clear(self, layer, x, y):
        self.layers[layer][y][x] = None

    def prop(self, layer, x, y, key, value):
        self.tile_props[layer].setdefault((x, y), OrderedDict())[key] = value

    def walkable(self, x, y):
        return self.layers["Back"][y][x] is not None and self.layers["Buildings"][y][x] is None

    def tmx(self):
        firstgid, gids = 1, {}
        sets = []
        for sid, image, iw, ih in self.SHEETS:
            count = (iw // 16) * (ih // 16)
            gids[sid] = firstgid
            sets.append(f' <tileset firstgid="{firstgid}" name="{sid}" tilewidth="16" tileheight="16" tilecount="{count}" columns="{iw // 16}">\n'
                        f'  <image source="{image}.png" width="{iw}" height="{ih}"/>\n </tileset>')
            firstgid += count
        out = ['<?xml version="1.0" encoding="UTF-8"?>',
               f'<map version="1.10" tiledversion="1.10.2" orientation="orthogonal" renderorder="right-down" width="{self.w}" height="{self.h}" tilewidth="16" tileheight="16" infinite="0">']
        if self.props:
            out.append(" <properties>")
            for k, v in self.props.items():
                out.append(f'  <property name="{k}" value="{xml(v)}"/>')
            out.append(" </properties>")
        out += sets
        lid = 1
        for name, rows in self.layers.items():
            data = ",\n".join(",".join(str(gids[t[0]] + t[1]) if t else "0" for t in row) for row in rows)
            out.append(f' <layer id="{lid}" name="{name}" width="{self.w}" height="{self.h}">\n  <data encoding="csv">\n{data}\n  </data>\n </layer>')
            lid += 1
        oid = 1
        for name, props in self.tile_props.items():
            if not props:
                continue
            out.append(f' <objectgroup id="{lid}" name="{name}">')
            lid += 1
            for (x, y), kv in props.items():
                out.append(f'  <object id="{oid}" name="TileData" x="{x * 16}" y="{y * 16}" width="16" height="16">\n   <properties>')
                oid += 1
                for k, v in kv.items():
                    out.append(f'    <property name="{k}" value="{xml(v)}"/>')
                out.append("   </properties>\n  </object>")
            out.append(" </objectgroup>")
        out.append("</map>")
        return "\n".join(out) + "\n"


def xml(v):
    return str(v).replace("&", "&amp;").replace('"', "&quot;").replace("<", "&lt;").replace(">", "&gt;")


U, WF, U2 = "untitled tile sheet", "walls_and_floors", "townInterior_2"


def place(m, name, x, y):
    """Lays a prop from workshop_dressing at (x, y), its top-left tile."""
    for layer, rows in D.PROPS[name].items():
        for dy, row in enumerate(rows):
            for dx, t in enumerate(row):
                if t is not None:
                    m.set(layer, x + dx, y + dy, *((U2, t - D.U2) if t >= D.U2 else (U, t)))


def room_shell(w, h, wall_style, floor_style, door_x):
    """A Shed-style room: a three-tile wall at the top, a floor, and a door in the bottom wall at door_x."""
    m = TileMap(w, h)
    wt = wall_tiles(wall_style)
    ft = floor_tiles(floor_style)
    for x in range(w):
        for layer in ("Buildings", "Front"):
            m.set(layer, x, 0, U, BORDER["tl"] if x == 0 else BORDER["tr"] if x == w - 1 else BORDER["top"])
        if 0 < x < w - 1:
            m.set("Back", x, 1, WF, wt[0])
            m.set("Back", x, 2, WF, wt[1])
            m.set("Buildings", x, 3, WF, wt[2])
        for y in range(3, h):
            m.set("Back", x, y, WF, ft[(x % 2) + 2 * (y % 2)])
    for y in range(1, h - 2):
        for layer in ("Buildings", "Front"):
            m.set(layer, 0, y, U, BORDER["left"])
            m.set(layer, w - 1, y, U, BORDER["right"])
    m.set("Buildings", 0, h - 2, U, BORDER["bl"])
    m.set("Buildings", w - 1, h - 2, U, BORDER["br"])
    for x in range(w):
        if x == 0:
            front = BORDER["bl"]
        elif x == w - 1:
            front = BORDER["br"]
        elif x == 1:
            front = BORDER["bottom_l"]
        elif x == w - 2:
            front = BORDER["bottom_r"]
        elif x == door_x - 1:
            front = BORDER["door_l"]
        elif x == door_x + 1:
            front = BORDER["door_r"]
        elif x == door_x:
            front = None
        else:
            front = BORDER["bottom"]
        if front is not None:
            m.set("Front", x, h - 2, U, front)
        sill = {door_x - 1: BORDER["sill_door_l"], door_x: BORDER["sill_door"], door_x + 1: BORDER["sill_door_r"]}.get(x, BORDER["sill"])
        m.set("Front", x, h - 1, U, sill)
        if x != door_x:
            m.set("Buildings", x, h - 1, U, 0)
    m.props["AmbientLight"] = "255 255 255"
    m.props["AmbientNightLight"] = "180 180 0"
    return m


def stamp(m, layer_bottom, x, y, tiles, cols=2):
    """Puts a cols-wide piece of furniture with its bottom row on Buildings and the rest on Front."""
    rows = len(tiles) // cols
    for r in range(rows):
        for c in range(cols):
            layer = layer_bottom if r == rows - 1 else "Front"
            m.set(layer, x + c, y + r, U, tiles[r * cols + c])


# The workshop door behind the CC is a timbered mouth cut into the cliff, three tiles wide, laid out like the mine
# entrance on the Mountain map with tile indices into the Town's own landscape sheet. The sheet keeps the Town's
# tilesheet id and image, so SMAPI reuses the Town's sheet: it follows the seasons and any recolour mod, and nothing
# vanilla is shipped. The cliff face behind the CC (rows 6-8) is the same in vanilla and SVE.
ENTRANCE_ORIGIN = (TOWN_DOOR[0] - 1, TOWN_DOOR[1] - 2)
ENTRANCE_TILES = {
    # Under the frame posts the Back keeps what the Town has there (the same in vanilla and SVE): shaded grass at the foot.
    "Back": [[352, 217, 175], [1094, 509, 326], [1094, 534, 1094]],
    # The mouth's floor tile is repeated on Buildings at the bottom so it can hold the Enter action.
    "Buildings": [[483, None, 485], [508, None, 510], [533, 534, 535]],
    "Front": [[483, 484, 485], [None, None, None], [None, None, None]],
}


def entrance_map(pack):
    """A 3x3 map of the workshop door for an EditMap patch onto the Town's cliff."""
    def csv(rows):
        return ",\n".join(",".join(str(t + 1 if t is not None else 0) for t in row) for row in rows)
    layers = "\n".join(f''' <layer id="{i + 1}" name="{name}" width="3" height="3">
  <data encoding="csv">
{csv(rows)}
  </data>
 </layer>''' for i, (name, rows) in enumerate(ENTRANCE_TILES.items()))
    tmx = f'''<?xml version="1.0" encoding="UTF-8"?>
<map version="1.10" tiledversion="1.10.2" orientation="orthogonal" renderorder="right-down" width="3" height="3" tilewidth="16" tileheight="16" infinite="0">
 <tileset firstgid="1" name="Landscape" tilewidth="16" tileheight="16" tilecount="1975" columns="25">
  <image source="spring_outdoorsTileSheet.png" width="400" height="1264"/>
 </tileset>
{layers}
</map>
'''
    out_dir = os.path.join(pack, "assets", "maps")
    stale = os.path.join(out_dir, "z_valleyopus_entrance.png")
    if os.path.exists(stale):
        os.remove(stale)
    with open(os.path.join(out_dir, "TownEntrance.tmx"), "w", encoding="utf-8") as f:
        f.write(tmx)


WORKSHOP = P + "Workshop"
WORKSHOP_SIZE = (60, 20)
ZONE_W = 7          # each room's corner of the workshop (doc 14 §2), left to right along the back wall
ZONE_ROWS = (3, 9)  # floor rows a room's corner covers


def location_name(room):
    """Every room is a corner of the one workshop (Charles, SOS Pass B: one screen, like the vanilla CC)."""
    return WORKSHOP


def zone_x(room):
    rooms = [r for r in W.ROOMS if r != "EntranceHall"]
    return 2 + ZONE_W * rooms.index(room)


def home_tile(loc, x, y):
    """Maps a room-relative home (the old 15x12 room maps) into the room's corner; hall homes go to the hall floor."""
    if loc == "EntranceHall":
        return 20 + min(x, 20), 12 + min(y, 4) // 2
    return zone_x(loc) + min(max(x // 2, 1), ZONE_W - 2), 5 + min(y, 8) // 4


def workshop_maps():
    """One big room: each workshop room is a corner along the back wall whose bundle board appears once the room is
    open (drawn in by the mod from the ValleyOpus_Boards map property). Returns {map asset suffix: TileMap}."""
    maps = OrderedDict()
    w, h = WORKSHOP_SIZE
    m = room_shell(w, h, 12, 0, w // 2)
    # The hall's floor is the plank floor the vanilla rugs are drawn on, so they sit in it without a seam.
    for y in range(4, h - 2):
        for x in range(1, w - 1):
            m.set("Back", x, y, U, D.WOOD_FLOOR[y % 2][x % 2])
    boards = []
    for room in [r for r in W.ROOMS if r != "EntranceHall"]:
        tier, motif, host, opens, bundles, display, floor, wall = W.ROOMS[room]
        x0 = zone_x(room)
        ft, wt = floor_tiles(floor), wall_tiles(wall)
        for x in range(x0, x0 + ZONE_W):
            m.set("Back", x, 1, WF, wt[0])
            m.set("Back", x, 2, WF, wt[1])
            m.set("Buildings", x, 3, WF, wt[2])
            for y in range(ZONE_ROWS[0] + 1, ZONE_ROWS[1] + 1):
                m.set("Back", x, y, WF, ft[(x % 2) + 2 * (y % 2)])
        boards.append(f"{room} {x0 + 1} 1")
        for prop, dx, y in D.ROOM_PROPS.get(room, []):
            place(m, prop, x0 + dx, y)
        # The board, its Action tile and the floor in front of it must stay clear of furniture.
        board = [(x, y) for x in (x0 + 1, x0 + 2) for y in (1, 2, 4) if m.layers["Buildings"][y][x] or m.layers["Front"][y][x]]
        board += [(x, 3) for x in (x0 + 1, x0 + 2) if m.layers["Front"][3][x] or m.layers["Buildings"][3][x] != (WF, wt[2])]
        if board:
            raise SystemExit(f"Workshop props cover the {room} bundle board at {board}")
    for prop, x, y in D.HALL_PROPS:
        place(m, prop, x, y)
    # Cyprian's journal pages (doc 07 hint layer 6) lie on hall props: the middle of the prop's bottom row holds the action.
    for hid, prop in W.JOURNAL_PROPS.items():
        px, py = next((x, y) for name, x, y in D.HALL_PROPS if name == prop)
        rows = D.PROPS[prop]["Buildings"]
        m.prop("Buildings", px + len(rows[-1]) // 2, py + len(rows) - 1, "Action", P + "Journal " + P + hid)
    x0, y0, x1, y1 = D.HALL_CLEAR
    blocked = [(x, y) for x in range(x0, x1 + 1) for y in range(y0, y1 + 1) if m.layers["Buildings"][y][x]]
    if blocked:
        raise SystemExit(f"Workshop props block the hall's open middle at {blocked}")
    m.props["ValleyOpus_Boards"] = " ".join(boards)
    m.props["Warp"] = f"{w // 2} {h} Town {TOWN_RETURN[0]} {TOWN_RETURN[1]}"
    maps["Workshop"] = m
    return maps


# Laboratory floorplans (doc 18 §2): the floor is (fw × fh) inside the walls; each tier nests the last.
LABS = [(1, 14, 9)]  # build 1 has Laboratory T1 only (doc 18; T2 and T3 come with Fall and Winter)


def lab_map(tier, fw, fh):
    w, h = fw + 2, fh + 5
    door = 7
    m = room_shell(w, h, 12, 2, door)
    # Hearths in the back wall: the floor tiles in front of them are heated (doc 18 §2a).
    hearth_cols = [5] + ([15] if tier >= 2 else [])
    for hx in hearth_cols:
        stamp(m, "Buildings", hx, 1, HEARTH)
        for x in (hx, hx + 1):
            m.prop("Back", x, 4, "ValleyOpus_Heat", "T")
    # Dark alcoves: shuttered corners that always count as dark.
    alcoves = [(1, 5)] + ([(1, 12)] if tier >= 3 else [])
    for ax, ay in alcoves:
        for dx in (0, 1):
            for dy in (0, 1):
                m.set("Back", ax + dx, ay + dy, WF, floor_tiles(D.LAB_ALCOVE_FLOOR)[dx + 2 * dy])
                m.prop("Back", ax + dx, ay + dy, "ValleyOpus_Dark", "T")
    for prop, x, y in D.lab_props(tier, w):
        place(m, prop, x, y)
    m.props["Warp"] = f"{door} {h} Farm 0 0"
    return m


def walk_check(maps, homes):
    problems = []
    for (map_name, x, y), who in homes.items():
        m = maps.get(map_name)
        if m and not m.walkable(x, y):
            problems.append(f"{who}'s home {map_name} {x},{y} is not walkable")
    return problems


def write(pack, i18n, write_json, header, art_root):
    import npc_portraits
    import npc_sprites
    files = []
    maps = workshop_maps()
    for tier, fw, fh in LABS:
        maps[f"Lab{tier}"] = lab_map(tier, fw, fh)
    os.makedirs(os.path.join(pack, "assets", "maps"), exist_ok=True)
    for name, m in maps.items():
        with open(os.path.join(pack, "assets", "maps", name + ".tmx"), "w", encoding="utf-8") as f:
            f.write(m.tmx())

    changes = []
    for name in maps:
        changes.append({"Action": "Load", "Target": "Maps/" + P + name, "FromFile": f"assets/maps/{name}.tmx"})

    locations = OrderedDict()
    w, h = WORKSHOP_SIZE
    i18n["location.Workshop.name"] = "The Workshop"
    locations[WORKSHOP] = OrderedDict([
        ("DisplayName", "{{i18n:location.Workshop.name}}"),
        ("DefaultArrivalTile", {"X": w // 2, "Y": h - 3}),
        ("CreateOnLoad", {"MapPath": "Maps/" + WORKSHOP, "AlwaysActive": True}),
        ("CanPlantHere", False)])
    changes.append({"Action": "EditData", "Target": "Data/Locations", "Entries": locations})
    # The workshop door behind the CC: a cave mouth in the cliff, used with the action button from the grass below it.
    entrance_map(pack)
    changes.append({"Action": "EditMap", "Target": "Maps/Town", "FromFile": "assets/maps/TownEntrance.tmx",
                    "FromArea": {"X": 0, "Y": 0, "Width": 3, "Height": 3},
                    "ToArea": {"X": ENTRANCE_ORIGIN[0], "Y": ENTRANCE_ORIGIN[1], "Width": 3, "Height": 3},
                    "PatchMode": "ReplaceByLayer"})
    changes.append({"Action": "EditMap", "Target": "Maps/Town", "MapTiles": [
        {"Position": {"X": TOWN_DOOR[0], "Y": TOWN_DOOR[1]}, "Layer": "Buildings", "SetProperties": {"Action": P + "Enter"}}]})

    # ── Laboratories (doc 18 §1) ──
    # doc 18 §1 / plan "Build 1 scope" 1a: 25,000g, 400 Wood, 20 Refined Quartz, 10 Copper Bars and 10 Saxum.
    costs = {1: (25000, [("(O)388", 400), ("(O)338", 20), ("(O)334", 10), ("(O)" + P + "Saxum", 10)], 2, None, "Buildings/Shed", "FurnaceRoom")}
    names = {1: ("Still Room", "A small alchemy laboratory. ValleyOpus apparatus inside work 10% faster and now and then one step better, with a hearth and a dark alcove.")}
    buildings = OrderedDict()
    for tier, (gold, mats, days, upgrade_from, texture, unlock) in costs.items():
        i18n[f"building.LabT{tier}.name"] = "Laboratory: " + names[tier][0]
        i18n[f"building.LabT{tier}.desc"] = names[tier][1]
        row = OrderedDict([
            ("Name", "{{i18n:building.LabT%d.name}}" % tier), ("Description", "{{i18n:building.LabT%d.desc}}" % tier),
            ("Texture", texture), ("Size", {"X": 7, "Y": 3}), ("Builder", "Robin"), ("BuildCost", gold),
            ("BuildMaterials", [{"ItemId": i, "Amount": n} for i, n in mats]), ("BuildDays", days),
            ("BuildCondition", f"PLAYER_HAS_MAIL Host {P}Unlock_{unlock} Received"),
            ("HumanDoor", {"X": 3, "Y": 2}), ("IndoorMap", P + f"Lab{tier}"), ("IndoorMapType", "StardewValley.GameLocation"),
            ("CustomFields", {P + "LabTier": str(tier)})])
        if upgrade_from:
            row["BuildingToUpgrade"] = upgrade_from
        buildings[P + f"LabT{tier}"] = row
    changes.append({"Action": "EditData", "Target": "Data/Buildings", "Entries": buildings})

    # ── NPCs (doc 08a, doc 14 §4) ──
    characters, gifts = OrderedDict(), OrderedDict()
    homes = {}
    os.makedirs(os.path.join(pack, "data", "dialogue"), exist_ok=True)
    for nid, (display, gender, age, home, birthday, unlock, (loves, likes), lines) in W.NPCS.items():
        name = P + nid
        loc, hx, hy = home
        location = location_name(loc) if loc in W.ROOMS else loc
        if loc in W.ROOMS:
            hx, hy = home_tile(loc, hx, hy)
            homes[("Workshop", hx, hy)] = nid
        i18n[f"npc.{nid}.name"] = display
        row = OrderedDict([
            ("DisplayName", "{{i18n:npc.%s.name}}" % nid), ("BirthSeason", birthday[0]), ("BirthDay", birthday[1]),
            ("HomeRegion", "Town"), ("Gender", gender), ("Age", age), ("Manner", "Neutral"), ("SocialAnxiety", "Neutral"),
            ("Optimism", "Neutral"), ("CanBeRomanced", False), ("Calendar", "HiddenUntilMet"), ("SocialTab", "UnknownUntilMet"),
            ("IntroductionsQuest", False), ("ItemDeliveryQuests", "FALSE"), ("PerfectionScore", False), ("EndSlideShow", "Hidden"),
            ("FlowerDanceCanDance", False), ("WinterStarParticipant", "FALSE"), ("CanVisitIsland", "FALSE"),
            ("UnlockConditions", f"PLAYER_HAS_MAIL Host {P}Unlock_{unlock} Received"),
            ("Home", [{"Id": "Default", "Location": location, "Tile": {"X": hx, "Y": hy}, "Direction": "down"}]),
            ("CustomFields", {P + "Npc": "true"})])
        if nid == "Curator":
            # He floats, so his chest doesn't rise and fall.
            row["Breather"] = False
        characters[name] = row
        strip = lambda ids: " ".join(i[3:] if i.startswith("(O)") else i for i in ids)
        # Placeholder reactions, with the portrait codes that pick the happy and sad faces.
        gifts[name] = f"This is wonderful. Thank you!$h/{strip(loves)}/Thank you!$h/{strip(likes)}/Oh. Thanks.$s/ /Hm.$s/ /Thanks./ "
        dialogue = OrderedDict((k, v) for k, v in lines.items())
        write_json(os.path.join(pack, "data", "dialogue", nid + ".json"), dialogue)
        changes.append({"Action": "Load", "Target": "Characters/Dialogue/" + name, "FromFile": f"data/dialogue/{nid}.json"})
        changes.append({"Action": "Load", "Target": "Characters/" + name, "FromFile": f"assets/npcs/{nid}.png"})
        changes.append({"Action": "Load", "Target": "Portraits/" + name, "FromFile": f"assets/npcs/{nid}_portrait.png"})
    problems = walk_check(maps, homes)
    if problems:
        raise SystemExit("\n".join(problems))
    changes.append({"Action": "EditData", "Target": "Data/Characters", "Entries": characters})
    changes.append({"Action": "EditData", "Target": "Data/NPCGiftTastes", "Entries": gifts})
    npc_dir = os.path.join(pack, "assets", "npcs")
    os.makedirs(npc_dir, exist_ok=True)
    for nid in W.NPCS:
        npc_sprites.build(nid).save(os.path.join(npc_dir, nid + ".png"))
        npc_portraits.build(art_root, nid, os.path.join(npc_dir, nid + "_portrait.png"))

    # ── Mail ──
    mail = OrderedDict()
    for mid, text in W.MAIL.items():
        mail[P + mid] = text + "[#]" + mid.replace("Mail_", "")
    changes.append({"Action": "EditData", "Target": "Data/mail", "Entries": mail})

    # ── The starter chain (doc 11): plain vanilla quests; the mod completes each and hands out the next ──
    quests = OrderedDict()
    for qid, (giver, title, desc, objective, reward) in W.STARTER_QUESTS.items():
        for part, text in (("title", title), ("desc", desc), ("objective", objective)):
            i18n[f"quest.{qid}.{part}"] = text
        quests[P + qid] = "/".join(["Basic", "{{i18n:quest.%s.title}}" % qid, "{{i18n:quest.%s.desc}}" % qid,
                                    "{{i18n:quest.%s.objective}}" % qid, "null", "-1", "0", "-1", "false"])
    changes.append({"Action": "EditData", "Target": "Data/Quests", "Entries": quests})

    # ── Shops (opened by talking to their owner once their dialogue for the day is done) ──
    shops = OrderedDict()
    for sid, (owner, items) in W.SHOPS.items():
        rows = []
        for n, (item, price, unlock) in enumerate(items):
            r = OrderedDict([("Id", f"{sid}_{n}"), ("ItemId", item), ("Price", price)])
            if unlock:
                r["Condition"] = f"PLAYER_HAS_MAIL Host {P}Unlock_{unlock} Received"
            rows.append(r)
        shops[P + sid] = OrderedDict([("Owners", [{"Name": P + owner, "Id": "Default"}]), ("Items", rows)])
    changes.append({"Action": "EditData", "Target": "Data/Shops", "Entries": shops})

    # ── The soft start (doc 14 §2): Oriel meets the player in town behind the Community Center ──
    oriel = P + "Oriel"
    script = "/".join([
        "continue", f"{TOWN_ENTRANCE[0]} {TOWN_ENTRANCE[1] + 4}",
        f"farmer {TOWN_ENTRANCE[0]} {TOWN_ENTRANCE[1] + 6} 0 {oriel} {TOWN_ENTRANCE[0]} {TOWN_ENTRANCE[1] + 2} 2",
        "skippable", "pause 500",
        f"speak {oriel} \"{{{{i18n:event.intro.1}}}}\"",
        f"move farmer 0 -2 0", "pause 300",
        f"speak {oriel} \"{{{{i18n:event.intro.2}}}}\"",
        f"faceDirection {oriel} 0", "pause 600", f"faceDirection {oriel} 2",
        f"speak {oriel} \"{{{{i18n:event.intro.3}}}}\"",
        "pause 300", "end"])
    i18n["event.intro.1"] = "Oh! You must be the farmer who opened the Community Center. I'm Oriel.#$b#I study the older kind of craft. Alchemy."
    i18n["event.intro.2"] = "There's a workshop under this building. Derelict, but not dead. A spirit keeps it.#$b#He calls himself the Curator."
    i18n["event.intro.3"] = ("The door's just here, behind the Center. Come and see. I've set out a few things for you down there; take them home."
                             "#$b#The Curator will show you the bundle board. Take things apart in the Athanor, combine Primes at the Alchemy Bench, and write down everything."
                             "#$b#And if you meet a man called Tobin, he's the one who could get the machines running again.")
    # The intro waits for the next Town visit after the CC opening scene (Charles, SOS Pass A): the mod sets IntroReady
    # when the player leaves Town with ccDoorUnlock, so the two scenes never play back to back.
    precondition = (f"G PLAYER_HAS_MAIL Host ccDoorUnlock Received, PLAYER_HAS_MAIL Current {P}IntroReady Received, "
                    f"!PLAYER_HAS_MAIL Host {P}Unlock_Intro Received/t 600 1500")
    changes.append({"Action": "EditData", "Target": "Data/Events/Town", "Entries": {f"{P}Intro/{precondition}": script}})

    # ── The Furnace Room scene (doc 14 §2) and Tobin's arrival (doc 14 §4): both play in the workshop. Drafts (PL7). ──
    curator, oriel_n, tobin = P + "Curator", P + "Oriel", P + "Tobin"
    fx = zone_x("FurnaceRoom") + 3
    furnace = "/".join([
        "continue", f"{fx} 7",
        f"farmer {fx} 10 0 {curator} {fx} 6 2 {oriel_n} {fx + 2} 8 3",
        "skippable", "pause 600",
        f"speak {curator} \"{{{{i18n:event.furnace.1}}}}\"",
        "move farmer 0 -1 0", "pause 300",
        f"speak {oriel_n} \"{{{{i18n:event.furnace.2}}}}\"",
        f"faceDirection {curator} 1", "pause 400", f"faceDirection {curator} 2",
        f"speak {curator} \"{{{{i18n:event.furnace.3}}}}\"",
        "pause 300", "end"])
    i18n["event.furnace.1"] = "Warm. It is warm again.#$b#The Furnace Room was the first room lit in this house, and the last to go cold."
    i18n["event.furnace.2"] = "The old Athanor plans were on the wall behind the forge, @. Now you can build them, and a Hermetic Vessel too.#$b#Robin will want to see the laboratory drawings as well."
    i18n["event.furnace.3"] = "Someone will have heard the flue draw. Someone who likes machines.#$b#Expect a visitor."
    furnace_pre = f"G PLAYER_HAS_MAIL Host {P}Unlock_FurnaceRoom Received"
    tx, ty = WORKSHOP_SIZE[0] // 2, WORKSHOP_SIZE[1] - 5
    arrival = "/".join([
        "continue", f"{tx} {ty}",
        f"farmer {tx} {ty + 2} 0 {tobin} {tx} {ty - 2} 2",
        "skippable", "pause 500",
        f"speak {tobin} \"{{{{i18n:event.tobin.1}}}}\"",
        "move farmer 0 -1 0", "pause 300",
        f"speak {tobin} \"{{{{i18n:event.tobin.2}}}}\"",
        f"speak {tobin} \"{{{{i18n:event.tobin.3}}}}\"",
        "pause 300", "end"])
    i18n["event.tobin.1"] = "So you're the one who lit the old furnace. Name's Tobin. I fix things, and I build the things that fix things."
    i18n["event.tobin.2"] = "That Athanor's lovely, but it's slow. I've plans for a Calcinator: coal in, Primes out, twice as fast.#$b#I'll leave the plans with you."
    i18n["event.tobin.3"] = "And you'll want a proper laboratory. Talk to Robin. Bring Saxum.#$b#Then draw your lines on that Bench and let Automate do the carrying."
    tobin_pre = f"G PLAYER_HAS_MAIL Host {P}Unlock_TobinArrives Received/e {P}FurnaceRoom"
    write_json(os.path.join(pack, "data", "events_empty.json"), {})   # our location has no vanilla event file to edit
    changes.append({"Action": "Load", "Target": "Data/Events/" + WORKSHOP, "FromFile": "data/events_empty.json"})
    changes.append({"Action": "EditData", "Target": "Data/Events/" + WORKSHOP, "Entries": {
        f"{P}FurnaceRoom/{furnace_pre}": furnace, f"{P}TobinArrives/{tobin_pre}": arrival}})

    write_json(os.path.join(pack, "data", "world.json"), {"Changes": changes}, header)
    files.append("data/world.json")
    return files
