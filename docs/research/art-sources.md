# Open-license art sources for ValleyOpus

*Moved from the project files on 2026-12-28. Background research, not design: where it and the [design](../design/README.md) differ, the design wins.*

Status: research, 2026-10-18. Nothing downloaded, nothing added to the repo.

**Caveat:** this session's network blocks opengameart.org and itch.io pages, so every license below comes from search results quoting those pages, not from reading the license files myself. Open each page and read the license file in the download before anything ships.

## What we need
- 16x16 item icons: Elements/Primes, substances, products (Stardew style: dark outline, saturated palette).
- 16x32 big craftables (1x2 tiles): Retort, Boiler and the other apparatus.
- Lab exterior and interiors (T1 14x9, T2 20x12, T3 20x18), drawn in Stardew's 3/4 front view.

## Licensing rules that decide most of this
1. **"Fair use" is not a usable basis.** Shipping someone's sprite unchanged in a mod is copying the whole work for the same purpose, which is the weakest fair-use case there is. It's also exactly what the Stardew community and Nexus treat as asset theft. Treat any sprite without a license or the author's written permission as off-limits.
2. **A mod redistributes its art.** The PNGs ship loose in the mod folder, so "you may use but not redistribute the assets, even if modified" clauses (most itch.io packs, free and paid) rule a pack out unless the author says in writing that a free mod is fine.
3. **Attribution (CC-BY):** fine. Add a credits file and a Nexus credits line.
4. **Share-alike (CC-BY-SA, the LPC sets):** the art we ship from it, and any edit of it, has to be released under CC-BY-SA too. That's OK for a free mod, and the C# code stays separate. The catch is commissioned art: anything painted *over* SA art inherits SA, so the commissioned 1.0 art should be drawn fresh, not as edits of SA placeholders.
5. **GPL-only art:** avoid. Its terms are awkward for images and mix badly with everything else.
6. **Vanilla Stardew art:** no license, but community norm allows *referencing* it. A mod can point its items, big craftables and maps at the game's own textures without shipping a copy. Shipping edited copies (recolors) is common and tolerated, but it is not licensed.

## Ranked shortlist

| # | Source | License | Fits | Notes |
|---|--------|---------|------|-------|
| 1 | **Vanilla sprites by reference** | None needed (nothing is redistributed) | Placeholders for all three needs | Data/Objects and Data/BigCraftables take a `Texture` + `SpriteIndex`, and Content Patcher maps can use vanilla tilesheets (Shed, house, Wizard tower interiors). No files ship, so there's zero license risk. Downside: placeholders look the same as vanilla items. Best placeholder route. |
| 2 | **Idylwild's Alchemical Codex** (OpenGameArt / itch, idylwild) | CC0 | Element/Prime icons, codex UI, room signage | 75 hand-pixeled 16x16 alchemical symbols, 3 styles each. These are symbols, not bottles, which suits Elements well. |
| 3 | **Ninja Adventure Asset Pack** (pixel-boy, itch) | CC0 (creator's statements; confirm on the page) | 16x16 items: potions, food, materials | Large, cohesive and top-down. Its style is cuter and flatter than Stardew. |
| 4 | **496 pixel art icons for medieval/fantasy RPG** (7Soul1 / Henrique Lazarini, OpenGameArt) | CC0 (per the DeviantArt originals) | Substance/product icons: potions, gems, ingots, herbs | Icons are larger than 16x16 (check size), so they would need a downscale and redraw pass. Uploader removed icons copied from other games. |
| 5 | **DawnLike 16x16 Universal Rogue-like Tileset** (DragonDePlatino, OpenGameArt) | CC-BY 4.0 | 16x16 items, potions, some furniture | Attribution only. Roguelike palette, so it needs recoloring to match Stardew. |
| 6 | **Shikashi's Fantasy Icons Pack** (Matt Firth, itch) | Free, commercial use OK, credit "Matt Firth (shikashipx)" and game-icons.net (CC BY) | Potions, ingredients, gems | No redistribution clause showed up in search, but confirm in the license file. Likely 32x32 (check). The newer 600+ pack asks for credit to Matt Firth only. |
| 7 | **Kenney Tiny series** (Tiny Farm, Tiny Dungeon, Tiny Town) | CC0 | 16x16 filler items and tiles | Very clean and flat, so it's a weak match for Stardew. Use it only for filler. |
| 8 | **[LPC] Alchemy** (OpenGameArt) | CC-BY-SA 3.0/4.0 | Best *content* match for apparatus: flasks, condensers, calciners, pulverizers, centrifuges, furnaces, burners, pipes | Built on a 32x32 grid in LPC style, and share-alike applies (rule 4). Furniture comes from a separate "[LPC] Wooden Furniture" set with its own credit. Better as visual reference for our artist than as shipped art. |

## Ruled out or needs the author's permission
- **Sprout Lands** (Cup Nooble): the free version is non-commercial and can't be redistributed even if modified. The paid version also can't be redistributed. Out, unless the artist gives written mod permission.
- **Paid itch alchemy packs** (1,440 Potions, cyangmou Alchemy Icons, JohnChase Alchemist's Lab, Seliel Potion Pack): licenses usually bar redistribution. Possible only with the author's written OK for a free Stardew mod. Seliel's Mana Seed license is at selieltheshaper.weebly.com/user-license.html, and I couldn't read it here.
- **Alchemy Tools** (SCaydi, OpenGameArt): GPL-only, tagged "NOT CC0".
- **RPG potions 16x16** (Bonsaiheldin): CC-BY-SA 3.0. Usable under rule 4, but the CC0 options above already cover the same ground.
- **Stardew Nexus resource mods** (e.g. furniture tilesheet mod 9599, Himetarts & Wildflour 20139): they say not to redistribute, but we can **depend** on them (list as a requirement, load their tilesheets) without shipping anything. Their content is décor, not machines.
- **Repixels of vanilla items** (e.g. misnina's Stardew item repixel): the artist offers them freely, but they're derived from ConcernedApe's art, so they're no cleaner than option 1.

## Recommendation
- **Now (placeholders):** reference vanilla sprites (option 1) for machines and Lab maps. Use Idylwild's Codex (CC0) for Element icons and Ninja Adventure or 7Soul1 (CC0) for distinct substance/product icons. Everything except option 1 is CC0, so no credits file is needed yet.
- **Before 1.0:** commission original art as planned. Use LPC Alchemy and the vanilla machines as reference only, so the commissioned art is free of share-alike. Get a written license from the artist that allows redistribution in a free mod and future updates.

## Sources
- https://opengameart.org/content/idylwilds-alchemical-codex
- https://opengameart.org/node/39455 (7Soul1 496 icons)
- https://opengameart.org/content/dawnlike-16x16-universal-rogue-like-tileset-v181
- https://opengameart.org/content/lpc-alchemy
- https://opengameart.org/content/rpg-potions-16x16
- https://shikashipx.itch.io/shikashis-fantasy-icons-pack
- https://itch.io/post/5390864 (pixel-boy on Ninja Adventure CC0)
- https://cupnooble.itch.io/sprout-lands-asset-pack
- https://opengameart.org/content/tiny-dungeon, https://gamedev.net/news/4237-tiny-farm/ (Kenney)
- https://nexusmods.com/stardewvalley/mods/9599, https://nexusmods.com/stardewvalley/mods/20139
- https://stardewmodding.wiki.gg/wiki/Tutorial:_Adding_New_Machines_(Or_New_Rules_To_Existing_Machines) (machines are 1x2 big craftables)
- https://forums.stardewvalley.net/threads/is-it-allowed-to-use-game-assets-for-helpers.4107/post-24771 (community norm on vanilla assets)

## Decision: Element icons (Charles, 2026-10-18)
- **Placeholder (now):** one stoppered glass vial base sprite, recolored per Element, with the Idylwild's Alchemical Codex rune (CC0) glowing on it.
- **Go-live target (commissioned 1.0 art):** a distinct shape per group so players can sort by silhouette: the four classical Elements in vials, Salt/Sulfur/Mercury in a different vessel (stoppered jar or crucible), Aether as a crystal or star. Runes stay on each.

- **Slice 1 art rule (Charles, 2026-10-18 23:52):** slice 1 uses the vial + Idylwild rune icons for Elements; every other sprite is open-license (CC0 preferred, from the shortlist) or a base-game texture referenced by the mod (not shipped). No other art sources.

## Attribution (for the eventual art acknowledgment)
Credit every source we actually ship, CC0 included (not required, but courteous). Fill in the exact version/date downloaded when an asset is added.

| Source | Credit line | License | Link |
|--------|-------------|---------|------|
| Idylwild's Alchemical Codex | Alchemical runes by Idylwild | CC0 1.0 | https://opengameart.org/content/idylwilds-alchemical-codex |
| Ninja Adventure Asset Pack | Art by Pixel-Boy (Ninja Adventure) | CC0 1.0 | https://pixel-boy.itch.io/ninja-adventure-asset-pack |
| 496 RPG icons | Icons by Henrique Lazarini (7Soul1) | CC0 1.0 | https://opengameart.org/node/39455 |
| DawnLike | DawnLike tileset by DragonDePlatino, palette by DawnBringer | CC-BY-SA 3.0 per the pack README; OGA lists CC-BY 4.0. Treat as SA until checked (**required**) | https://opengameart.org/content/dawnlike-16x16-universal-rogue-like-tileset-v181 |
| Shikashi's Fantasy Icons | Icons by Matt Firth (shikashipx); based on game-icons.net designs (CC BY) | Free with credit (**required**) | https://shikashipx.itch.io/shikashis-fantasy-icons-pack |
| Kenney Tiny packs | Art by Kenney (kenney.nl) | CC0 1.0 | https://kenney.nl |
| [LPC] Alchemy (reference only unless shipped) | Copy the author list from the pack's credits file; it has several contributors | CC-BY-SA 3.0/4.0 (**required**, share-alike) | https://opengameart.org/content/lpc-alchemy |
| More sources | see research/art-needs-and-options.md for the full catalog; add a row here when an asset from it ships | | |
| Stardew Valley textures (referenced, not shipped) | Stardew Valley art by ConcernedApe | n/a (community norm) | https://www.stardewvalley.net |

Required credits (CC-BY, SA, free-with-credit) must appear in the mod's credits file and the Nexus page if that asset ships. For any author granting written permission, save the permission text and date here.
