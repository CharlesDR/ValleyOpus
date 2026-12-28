# Art needs and options

*Moved from the project files on 2026-12-28. Background research, not design: where it and the [design](../design/README.md) differ, the design wins.*

Status: research, 2026-10-19. A list of every art need the merged design docs imply (docs 03a, 11, 13, 14, 15, 16, 18, 08a), with open-license options for each. Licenses and credit lines: [art-sources.md](art-sources.md). Downloaded files: `art-stockpile/` in the project's shared files (not in the repo).

**Caveats.**
- Licenses come from search results quoting OpenGameArt and itch.io pages. This cloud session can't open those sites, so check each page before shipping.
- **Downloads only work from GitHub here.** So far that means DawnLike is in the stockpile. Everything else needs Charles to download it, or a session with wider network access.
- Rules from art-sources.md still apply. CC0 is preferred. Share-alike (SA) art is fine for placeholders only if we accept SA on what we ship, so keep commissioned art free of it. "No redistribution" packs are out.
- **Fit to Stardew:** vanilla items are 16x16 with dark outlines. Big craftables are 16x32 (1x2 tiles). NPC sprites are 16x32 with 4-direction walk frames, and portraits are 64x64 with several expressions. Maps use 16x16 tiles in 3/4 front view.

## 1 · Item icons (16x16)
| Need | Count (approx) | Options | Notes |
|---|---|---|---|
| Elements / Primes | 8 | **Decided:** vial recolor + Idylwild rune (CC0). Vial bases: **DawnLike Items/Potion.png** (in stockpile; 40 bottles), Ninja Adventure, 7Soul1 | Go-live: shape per group (art-sources.md) |
| Substances (Metallum, Saxum, Vitrum, Smaltum, Electrum, Pulvis Pyrius...) | ~30 within the ~40-item budget (doc 03b) | 7Soul1 496 icons (CC0: ingots, gems, powders), DawnLike Rock/Money/Ore, Shikashi (credit), Kenney Tiny Dungeon (CC0), Henry/Puny-style CC0 sets | Recolor to a shared palette |
| Products (Sal Volatile, Vigor, Undine's Gift, fertilizers, dyes, tinctures) | ~25 | DawnLike Potion/Food/Scroll, 7Soul1 potions, Ninja Adventure food/potions, "pixel potion set 16x16" (CC0), "Original 16x16 Items" (CC0, provenance caveat) | Fertilizers can reference vanilla fertilizer sprites |
| Residue (Caput Mortuum) | 1 | vanilla coal/clay sprite by reference, DawnLike Rock | |
| Tools: Reagent Satchel, Assayer's Lens | 2 | DawnLike Tool/Chest/Amulet, 7Soul1 bags and lenses | Satchel needs a closed and open look |
| Gloam Lantern + Shades | 2–3 | DawnLike Light.png, vanilla lantern by reference | |
| Curios / lore keepsakes (Sorenson contract) | ~10 | DawnLike Decor/Amulet/Ring/Book, 7Soul1 | No effect, so any good-looking icon works |
| Codex / recipe pages | a few | DawnLike Book/Scroll, vanilla lost-book sprite by reference | |

## 2 · Big craftables (16x32): 14 apparatus (doc 13 §3)
Calcinator, Process Vat, Press, Boiler, Lightning Coil, Athanor, Alembic, Retort, Hermetic Vessel, Pelican, Ritual Altar, Experiment Table, Quarry Crucible, Ley Tap. Each one needs an **intake on the West face and a spout on the East face** (doc 16 §5), plus idle, working and ready frames. The Athanor also needs a kindled glow, and the Lightning Coil a charged state.
| Options | License | Notes |
|---|---|---|
| **Vanilla big craftables by reference** (furnace, keg, preserves jar, crystalarium, cask, still, lightning rod, slime incubator) | none needed | Best slice placeholder. Doesn't show West/East faces, so a direction overlay would have to be drawn on top |
| **[LPC] Alchemy** (flasks, condensers, calciners, pulverizers, centrifuges, furnaces, burners, pipes) | CC-BY-SA | Best content match. Built on a 32x32 grid, so it needs downscaling. Reference for the commission |
| **[LPC] Blacksmith / Ore and Forge** | OGA-BY / CC-BY (author allows instead of GPL) | Furnace and anvil shapes for Calcinator and Press. Attribution only |
| Laboratory tileset PixelArt 16px (OpenGameArt) | CC-BY 4.0 | Lab benches and equipment at 16px |
| DawnLike Decor0/1 (tables, shelves, braziers) | CC-BY-SA 3.0 (see stockpile note) | Altar and Table stand-ins |
| Kenney Tiny Dungeon/Town furniture | CC0 | Simple, flat |

## 3 · Furniture and décor
| Need | Options |
|---|---|
| **Circle Sigil** (5x5 rug) | DawnLike Decor0 has two ornate rugs (stockpile); Idylwild runes composited on a vanilla rug; Ragnar Random CC0 magic circles |
| Sorenson décor, Lab decoration, shelves of jars | DawnLike Decor0 (jars, bookshelves, candles, rugs, tables); "Interior spritesheet 16x16" by InThePixel (CC0); "16x16 indoor rpg tileset: the baseline" (OpenGameArt, check license); vanilla furniture by reference (Data/Furniture can point at vanilla sheets) |
| Lab layout guide markings | drawn as an overlay in code, no art file |

## 4 · Buildings and maps
| Need | Options | Notes |
|---|---|---|
| **Lab T1/T2/T3 exteriors** (Robin's menu, farm) | Vanilla Shed / Big Shed textures by reference (`Data/Buildings` can point at vanilla building textures), optionally with small overlays we draw ourselves; Zelda-like tilesets by ArMM1998 (CC0, houses); Puny World (CC0, buildings); Kenney Tiny Town (CC0) | Stardew's 3/4 building view is rare in free packs, so vanilla by reference is the strongest option |
| **Lab interiors** (14x9, 20x12, 20x18; hearths; dark alcoves) | Vanilla tilesheets referenced from our .tmx maps (shed, house, Wizard tower, sewer, mine, witch hut: hearths, stone floors, dark corners all exist); DawnLike Wall/Floor (48 sets); Zelda-like interior (CC0) | Referencing vanilla tilesheets in a map ships no art |
| **Workshop under the CC:** Entrance Hall + 7 rooms, ruined and restored states, sealed doors, bundle board | Vanilla CC interior (ruined/restored tiles already exist in-game), sewer and mine tilesheets by reference; 16x16 Puny Dungeon (CC0, Shade); 4-Color Dungeon Bricks Extended (CC0); Oliver's stony tileset (CC0, itch); pebonius dungeon tileset (CC0); Adventure Awaits pack (CC0) | The vanilla CC's ruined→restored swap is a ready-made model |
| Workshop entrance behind the CC (Town map patch) | vanilla Town / mine-entrance tiles by reference | |
| Ley-node tiles, forest pond spot, Great Work Chamber | vanilla tiles plus a glow overlay; Ragnar Random CC0 effects | |

## 5 · NPCs (doc 08a): 11 characters + 4 Familiars
| Need | Options | Notes |
|---|---|---|
| **Overworld sprites** (16x32, 4-dir walk), slice: Oriel, Tobin, the Curator | cyanowl "32-pixel Human Sprites" (CC0, 16x32 templates); "Nude NPC Sprite Templates" (gabstractgs, itch, CC-BY 4.0, 16x32 bases to dress); vanilla villager sprites recolored only for private testing (not shippable) | **The weakest category.** Few free 16x32 sets. Expect to commission NPCs first |
| Portraits (64x64, ~6 expressions) | DezrasDragons modular portrait kit (CC-BY / OGA-BY); Hollander CC0 girl portraits (3 only); RangerFox 64x64 (credit asked, license unclear, ask) | Vanilla portrait boxes accept any 64x64. A silhouette portrait is a fine slice stand-in |
| **The Curator (ghost)** | Balmer "Skeleton and Ghost spritesheets (Ars Notoria)" (CC0); "Ghost monster" remix (CC0, 32x32); translucency is applied in code | |
| **Familiars**: Salamander, Undine, Sylph, Gnome | **DawnLike Characters/Elemental0-1** (stockpile: fire, water, air, earth elementals); Tiny Creatures (Clint Bellanger, CC0, Kenney-style); vanilla critters/pets by reference (frog, bird, junimo-like shapes) | |
| Cutscene extras | vanilla NPCs appear as themselves (no art needed) | |

## 6 · UI
| Need | Options |
|---|---|
| Menus, frames, buttons, scroll, quality stars | **vanilla** (doc 16 principle 1), by reference |
| Six status icons, pin, link shapes (solid/dashed/✕), ~10 reason icons, kind marks (⚙︎ ✦ ✦A) | Kenney Game Icons + expansion (CC0, 105 + 64 icons, downscale to 9–10px); game-icons.net (CC BY 3.0, vector, redraw at pixel size); vanilla emote and cursor sheets by reference |
| Skill icon (16x16 and 10x10) + 2 profession icons per level tier (SpaceCore) | 7Soul1 / Shikashi icons recolored; Idylwild runes |
| Buff icons for custom effects (doc 15, 16x16) | vanilla buff sheet by reference where a vanilla buff applies; 7Soul1 / Shikashi for new effects |
| Tier 1 triangle grid, codex tabs, silhouettes | silhouettes come from the item icons in code; grid cells use vanilla slot frames |
| Bundle board, sealed doors | vanilla Community Center bundle menu art by reference (Junimo note, bundle slots) |

## 7 · Effects and animation
| Need | Options |
|---|---|
| Anticipation beat (simmer and glow), discovery flourish, Cauda Pavonis shimmer | Kenney Particle Pack (CC0, tint in code); CodeManu pixel effects (CC0); Ragnar Random special effects collection (CC0, check each); "item popup starburst" (OpenGameArt) |
| Link particles, ritual world animation | vanilla TemporaryAnimatedSprite sheets by reference (sparkles, smoke, steam, lightning are in `TileSheets/animations`); DevWizard elemental spells (CC0, recolorable) |
| Machine working frames (smoke, steam, bubbles) | vanilla `TileSheets/animations` by reference |

## 8 · Outside the game
| Need | Options |
|---|---|
| Nexus banner and mod icon | composite of our own icons and in-game screenshots (screenshots of a mod are normal to post) |
| Sound (doc 16 says doc 21 owns it; noted here only) | vanilla cues by reference (`Game1.playSound`); Kenney audio packs (CC0); freesound.org CC0 filter |

## Coverage summary
- **Covered for the slice:** item icons, furniture, Lab and workshop maps (vanilla by reference plus CC0), effects, UI icons.
- **Thin coverage, commission early:** NPC overworld sprites and portraits, and the 14 apparatus in final form. No free set gives Stardew-style 16x32 machines with West/East faces.
- **Next download wishlist** (needs a manual download, since this session can't reach the sites): Idylwild's Alchemical Codex, 7Soul1 496 icons, Kenney Tiny Dungeon/Town + Tiny Creatures + Game Icons + Particle Pack, cyanowl 32-pixel Human Sprites, Puny Dungeon + Puny World, ArMM1998 Zelda-like, Balmer ghost, LPC Alchemy (reference). Drop zips in `/mnt/project-files/uploads/` and I'll unpack, license-check and catalog them into the stockpile.

## Sources (new in this pass; earlier ones in art-sources.md)
- https://github.com/hadean-mirrors/dawnlike (DawnLike mirror, downloaded)
- https://github.com/LiberatedPixelCup/Universal-LPC-Spritesheet-Character-Generator (per-file licenses in CREDITS.csv: about 1,000 CC0 files, most others OGA-BY/CC-BY-SA/GPL; 64x64 frames, too big for Stardew NPCs)
- https://opengameart.org/content/zelda-like-tilesets-and-sprites (ArMM1998, CC0)
- https://opengameart.org/content/tiny-16-basic (Sharm, CC-BY / OGA-BY)
- https://opengameart.org/content/interior-spritesheet-16x16-tiles (InThePixel, CC0)
- https://opengameart.org/content/16x16-puny-dungeon-tileset (Shade, CC0); https://merchant-shade.itch.io/16x16-puny-characters (CC0, 32x32 canvas)
- https://opengameart.org/content/laboratory-tileset-pixelart-16px (CC-BY 4.0)
- https://opengameart.org/content/lpc-blacksmith, https://opengameart.org/content/lpc-ore-and-forge
- https://opengameart.org/content/particle-pack-80-sprites (Kenney, CC0); https://opengameart.org/content/item-popup-starburst
- https://opengameart.org/content/pixel-art-spells (DevWizard, CC0)
- https://opengameart.org/content/game-icons (Kenney, CC0)
- https://opengameart.org/content/skeleton-and-ghost-spritesheets-ars-notoria (Balmer, CC0); https://opengameart.org/content/ghost-monster
- https://opengameart.org/content/tiny-creatures (Clint Bellanger, CC0); https://opengameart.org/content/tiny-town, https://opengameart.org/content/tiny-dungeon
- https://gabstractgs.itch.io/earthbound-inspired-nude-sprites-for-artists (CC-BY 4.0)
- https://ultrageek.itch.io/free-pixel-art-tileset (CC0)
- https://opengameart.org/content/pixel-potion-set-16x16 (CC0)
