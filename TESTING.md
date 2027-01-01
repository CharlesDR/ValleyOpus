# Testing ValleyOpus

**This build:** `0.1.1` (batch B3, the Spring playtest, build 2). It is the game rebuilt around the **Alchemy Bench**: you discover recipes on the Bench's canvas, make potions, elixirs and weapon coatings on its Infuse tab (each Element's bonuses from doc 15a), and draw processes on its Processes tab for Automate to run. It also has the workshop under the Community Center, the Furnace Room with three bundles, Oriel, Tobin and the Curator, the five starter quests, Laboratory T1 and the swappable Element icon styles. **alpha.2 farms carry forward:** the first load turns their Experiment Tables into Alchemy Benches.

**Checked with:** Stardew Valley 1.6.15, SMAPI 4.x, Content Patcher 2.4+, SpaceCore 1.25+, Automate 2.x, Stardew Valley Expanded (VO-2 only). Write the exact versions you used in the spike table's notes.

Contents: [1 · First-time PC setup](#1--first-time-pc-setup) · [2 · Building and installing](#2--building-and-installing-a-test-build) · [3 · Test configurations](#3--test-configurations) · [4 · Logs and console commands](#4--logs-and-console-commands) · [5 · Test scripts](#5--test-scripts-by-configuration) · [6 · Spike table](#6--spike-table) · [7 · Low-confidence areas](#7--low-confidence-areas) · [8 · Bug report template](#8--bug-report-template)

---

## 1 · First-time PC setup

You did this for alpha.1; skip it unless something changed on your PC, except 1d: **Automate is now required**, so it goes into every configuration. A Remote Control session (Claude Code on your PC) does the building for you (D23), but it needs these tools to work, and you need to know they're there. Every command below is typed into **PowerShell**: press the Windows key, type `PowerShell`, press Enter. A blue or black window opens; type the command, press Enter, and wait for the prompt (`PS C:\Users\you>`) to come back before typing the next one.

### 1a · Check .NET works
```
dotnet --list-sdks
```
**It worked if** you see at least one line starting with `6.` or higher, such as `6.0.428 [C:\Program Files\dotnet\sdk]`.
**If you see** "dotnet is not recognized": close PowerShell, open a new one and try again (the installer only updates new windows). If it still fails, re-run the .NET 6 **SDK** installer (not the "Runtime" one) from https://dotnet.microsoft.com/download/dotnet/6.0 and choose the "x64" Windows installer under "SDK".

### 1b · Tell Git who you are
Git stamps every change with a name and email. Use the email on your GitHub account:
```
git --version
git config --global user.name "Charles"
git config --global user.email "charles.d.rose@gmail.com"
```
**It worked if** the first line prints something like `git version 2.47.0.windows.1` and the other two print nothing (no news is good news).

### 1c · Sign Git in to GitHub
The first time Git talks to GitHub it opens a sign-in window from "Git Credential Manager". Trigger it now by downloading the repository (this also creates the folder the builds use):
```
cd $HOME\Documents
git clone https://github.com/CharlesDR/ValleyOpus.git
```
If a window asks how to sign in, choose **Sign in with your browser**, approve it in the browser, and come back. **It worked if** PowerShell ends with `Resolving deltas: 100%, done.` and a `ValleyOpus` folder now exists in your Documents. You never need to type Git commands again unless you want to; the Remote Control session uses this folder.

### 1d · Check SMAPI and the required mods
1. Start the game through SMAPI once. The black SMAPI window's first lines show `SMAPI 4.x.x with Stardew Valley 1.6.15`.
2. Install, if you don't have them, into the game's `Mods` folder: **Content Patcher**, **SpaceCore** and **Automate** (all from Nexus; Automate 2.0 or newer). ValleyOpus won't load without Automate (D30). **Generic Mod Config Menu** is optional and shows the settings pages. For VO-2 also **Stardew Valley Expanded** and its requirements.
3. Your `Mods` folder is usually `C:\Program Files (x86)\Steam\steamapps\common\Stardew Valley\Mods`. In Steam: right-click Stardew Valley → Manage → Browse local files.

---

## 2 · Building and installing a test build

### 2a · With the Remote Control session (the normal way)
When the build is ready, Claude asks for a Remote Control session on your PC in the `Documents\ValleyOpus` folder; allow it when the card appears. That session:
1. fetches the build's branch and runs `dotnet build src/ValleyOpus/ValleyOpus.csproj -c Release`, which compiles the mod and copies it into your game's `Mods\ValleyOpus` folder;
2. copies `[CP] ValleyOpus` and `[CP] ValleyOpus - Spikes` (it only holds the spike Lab building for S3) from the repo's `content` folder into `Mods`;
3. writes one zip of the same files with the packaging tool, `ValleyOpus-0.1.1.zip`.

**It worked if** your `Mods` folder holds `ValleyOpus`, `[CP] ValleyOpus` and `[CP] ValleyOpus - Spikes`, and SMAPI's window at launch lists `ValleyOpus 0.1.1` with no red lines under it.

### 2b · By hand (only if you ever want to)
From the `Documents\ValleyOpus` folder in PowerShell:
```
git pull
dotnet build src/ValleyOpus/ValleyOpus.csproj -c Release
dotnet run --project src/ValleyOpus.Tools -c Release -- package --mod "<your Mods folder>\ValleyOpus" --content content --out ValleyOpus-0.1.1.zip --with-spikes
```
Copy the two `[CP] …` folders from `content` into `Mods` too. The last line only writes the zip (it needs the .NET 8 SDK).

### 2c · Removing the mod (for the uninstall test)
First type `valleyopus_prepare_removal` twice in the SMAPI window (§4), then save. Quit, and move the `ValleyOpus`, `[CP] ValleyOpus` and `[CP] ValleyOpus - Spikes` folders out of `Mods` (onto the Desktop, say). Moving them back reinstalls.

---

## 3 · Test configurations
At most four per build (doc 11 §6). This build uses three. Add Automate to the `VO1` launcher's mod set first; it's required now.

| # | Launcher | Mods | Farm |
|---|---|---|---|
| VO-1 | `VO1` (clean) | ValleyOpus + Content Patcher + SpaceCore + Automate (+ GMCM if you like) | **new** farm `VO1-b3`, solo, Community Center route |
| VO-2 | your normal launch | your full mod list with **SVE** | **new** farm `VO2-b3`, solo, Community Center route |
| VO-3 | `VO3` | same as VO-1 | your **alpha.2** farm `VO3-a2` (the migration check), then the Joja route |
| 4 | co-op, split-screen, controller | deferred until you can run them (doc 17 §8b) | none this build |

**Back up your saves first:** copy `%appdata%\StardewValley\Saves` somewhere safe. This build changes alpha.2 saves on load (the Table becomes a Bench).

---

## 4 · Logs and console commands

**Where the log is:** `%appdata%\StardewValley\ErrorLogs\SMAPI-latest.txt` (paste `%appdata%` into the File Explorer address bar). **Sharing it:** open https://smapi.io/log, drop the file in, upload, and paste the link here. Every ValleyOpus line is marked `[ValleyOpus]`.

**Console commands** go into the black SMAPI window while the game runs. Item names are the English name with no spaces (`Ignis`, `CaputMortuum`, `RosMaialis`).

| Command | What it does |
|---|---|
| `valleyopus_dev on` | turns on the test helpers below (off by default so normal play isn't affected) |
| `valleyopus_dev kit` | gives the Satchel, the Lens, the Alchemy Bench and five apparatus (with recipes), 4 Ignis, 5 Empty Potion Vials and 10 Coal |
| `valleyopus_dev give <Name> [count]` | gives any ValleyOpus item, e.g. `valleyopus_dev give Terra 10` |
| `valleyopus_dev discover all` | marks every recipe as discovered, to look at a full codex |
| `valleyopus_dev xp <amount>` | adds Alchemy XP (levels at 100, 380, 770 and 1300) |
| `valleyopus_dev unlock <id\|all>` | grants an unlock now, e.g. `valleyopus_dev unlock Intro` skips the wait for Oriel's scene |
| `valleyopus_dev room <id\|all>` | fills a workshop room's bundles, e.g. `valleyopus_dev room FurnaceRoom` |
| `valleyopus_dev workshop` | opens the workshop door and takes you inside |
| `valleyopus_dev place50` | places 50 Retorts with chests of Terra and a Saxum task (for S9) |
| `valleyopus_dev worldreset` | clears unlocks and bundles (items and recipes you hold stay) |
| `valleyopus_dev prices` | prints every item's sell price |
| `valleyopus_inspect` | prints what the machine you face holds: tray, tasks, block, heat and power, fuel |
| `valleyopus_report` | prints your codex, skill, Satchel and workshop numbers |
| `valleyopus_report csv` | writes the slice report (per day: discoveries, XP by source, Primes by source, residue, gold from our items, hand actions) to `Mods\ValleyOpus\slice-report.csv`. Attach it when you report a play session |
| `valleyopus_prepare_removal` | host only, type it twice: moves every Satchel, machine tray and Lab's contents into chests beside the farmhouse |
| `valleyopus_validate` | checks the content and prints problems (you want "No findings.") |
| `valleyopus_verbose` | toggles detailed logging; turn it on before reproducing a bug |
| `valleyopus_spike list`, `valleyopus_spike <id> [args]` | runs a spike (S3, S9 and S15 in this build) |

Spike lines read `[S3] PASS …`, `FAIL …` or `LOOK …`. **LOOK** means only your eyes can judge: do what the line says and write down what you saw.

---

## 5 · Test scripts by configuration
Work through one configuration at a time and tick what passes. For anything odd, fill in the bug template (§8). If a step crashes or prints `ERROR`, share the log and move on.

**How it plays, in short.** The **Alchemy Bench** is where you discover: open it and use the **Transmute** tab to drag (or click) Elements onto the canvas and press Combine. Every machine touching the Bench (diagonals count) or joined to it by Automate connectors is in its **block**, and each one adds a zone icon along the canvas: pick a zone before combining to try recipes that need that machine. Machines only run recipes you've discovered. The **Infuse** tab makes vials: an Element plus an empty container, with a preview before anything is used. The **Processes** tab is a map of the block: draw chest → machine (pick its recipe) → … → chest, and Automate runs it. Hold the **Satchel** to see the block shaded, with process arrows.

### VO-1 · clean (farm `VO1-b3`): the doc 11 finish line
Play normally until the Community Center opens (the wizard's letter, then the CC's opening scene, around day 5). To go faster you can type `valleyopus_dev on` then `valleyopus_dev unlock Intro` at any time and skip to "The workshop".
- [ ] **Load check.** `valleyopus_validate` prints "No findings." No red ValleyOpus lines at launch.
- [ ] **Oriel's scene.** After the CC opening scene, leave Town and come back between 6am and 3pm: Oriel meets you behind the CC. It never plays straight after the CC scene.
- [ ] **The door.** Behind the CC (the cave mouth, action button on it): it's locked before the scene and opens after it.
- [ ] **The workshop.** The Entrance Hall holds the Bench, Alembic, Retort and Athanor in a 2×2 square; the Satchel and Lens are in your backpack and quest 1 *Take it apart* is in the quest log. A pickaxe or axe picks the machines up. Read the four journal pages on the hall's furniture (action button): each opens like a letter.
- [ ] **Quest 1.** Put any item in the Athanor: it decomposes, the Primes go into the Satchel, the quest completes and gives 4 Ignis.
- [ ] **Clock stops at the Bench.** Note the time, open the Bench and stay in it for a real-time minute or two (any tab): the clock hasn't moved when you close it. (Solo only: with another player connected, no menu stops the shared clock, as in vanilla.)
- [ ] **Transmute (quest 2).** Open the Bench. The shelf shows only Elements, from your backpack, the Satchel and the block's chests (carried ones used first). Try Ignis + Ignis in the Athanor zone. A discovery gives a toast and XP, and quest 2 gives 4 Aqua. A pair that makes nothing gives Caput Mortuum and says so; trying it again says it was tried. An undiscovered combo makes the zone icon stir, and a retry's hint gets clearer.
- [ ] **Kindling (quest 3).** Load Ignis + Ignis into the Athanor by hand: it's kindled for good (`valleyopus_inspect`). With the Alembic in the same block, its zone on the Bench shows it heated; Aqua + Aqua there makes Ros Maialis and quest 3 completes. Move the Alembic out of the block and the heated zone is gone.
- [ ] **Infuse.** The Bench recipe also teaches the three containers (Empty Potion Vial, Empty Elixir Flask, Empty Coating Ampule). On the Infuse tab, put Saxum and Empty Potion Vials on the worktop: the ghost preview shows the Saxum Potion, its count and its bonus before you press Infuse. Swap in the flask and then the ampule: each makes that container's form (Saxum Elixir, Saxum Coating). An Element with no vial of that form, such as Limus in a potion vial, says "No effect" and names the containers it does fill.
- [ ] **Potions.** `valleyopus_dev vials Motus` gives 3 of each Motus vial. Drink a Motus Potion: a buff with the vial's icon says Sprint for 15 seconds and you run faster. Drink a second one and its timer restarts (no second buff). Eat a food with a buff too: the potion sits beside it, neither replaces the other. `valleyopus_dev vials QuintaEssentia`, then drink its potion tired and hurt: energy and health fill up.
- [ ] **Elixirs.** Drink a Motus Elixir (Swift, Speed +2 for 8 hours), then a Pneuma Elixir: Tailwind replaces Swift (one elixir at a time), and your food or coffee buff stays. Drink Ros Maialis Elixir and water: about half the waterings use no water.
- [ ] **Coatings.** Open the inventory, pick up a Saxum Coating and drop it on your sword: the sword's tooltip says "Coated: Saxum Coating, about 6 h left", and holding the sword shows a buff named after the coating. Drop a Motus Coating on it: it asks first; drop it again to replace. Dropping a coating on a slingshot says slingshots take none. In the mines, with a Tempestas Coating, some hits arc to nearby monsters; with a Sulphur Vivum Coating, a kill sets its neighbours burning. Coatings are gone the next morning.
- [ ] **A few bonuses in the field.** Pick any three of: Vitreus Elixir on a mine floor (one stone shimmers, and breaking it opens a ladder), Spiritus Potion (artifact spots and forage glow for 30 s), Sol Elixir (a light circle around you), Ordo Potion (the next hit on you is blocked), Hydragenum Elixir (fish bite sooner), Luna Elixir before bed (a dream message the next morning). Note any that do nothing.
- [ ] **Processes and Automate.** Put a chest touching the Retort, fill it with Terra, and discover Saxum at the Bench in the Retort's zone. On the Processes tab draw chest → Retort (Saxum) → a second chest. Within a couple of in-game hours Automate fills the Retort from the first chest only and puts the Saxum in the end chest only. A machine with no task stays idle (its hover says so).
- [ ] **Furnace Room (quest 4).** The Curator's board in the Furnace Room corner opens with three bundles. Donate from the board; a finished room plays the Furnace Room scene the next time you enter. Quest 4 gives 10 Refined Quartz; the Athanor and Hermetic Vessel recipes are learned and Robin's letter about the Laboratory arrives.
- [ ] **Tobin (quest 5).** The day after the room is restored, Tobin arrives (scene), the Calcinator recipe is learned and his shop opens when you talk to him again. Villagers give at most one hint a day when you talk twice.
- [ ] **Laboratory T1.** Robin's menu lists it once the Furnace Room is restored (25,000g, 400 Wood, 20 Refined Quartz, 10 Copper Bars, 10 Saxum; `debug money 30000` in the SMAPI window is fine for testing). Inside, a machine's hover shows the Lab bonus, and running any recipe there completes quest 5.
- [ ] **Tooltips.** Once Oriel's scene has played, an item's tooltip shows the Elements you've found in it as icons with a "?" for any you haven't; after assaying it with the Lens the row shows every Element with its units.
- [ ] **Skill.** `valleyopus_dev xp 1300`: Alchemy reaches level 4 with level-up screens; the level 1 and 2 screens teach Ash Fertilizer and Living Humus.
- [ ] **Breakdown time.** In GMCM set ValleyOpus's *Breakdown time* to 50%, then load an item into the Athanor: it finishes in about 1 hour instead of 2. Set it to 200%: about 4 hours. The change applies to runs started after it.
- [ ] **Settings.** With GMCM: the ValleyOpus page has the codex key, overlay, notices, Elements in tooltips, breakdown time and verbose logging; the `[CP] ValleyOpus` page has **Element icon style**. From the title screen try each style, load the farm and check the Element icons change in the Satchel and Bench while vials, fertilizers, Satchel and Lens don't (Bold keeps the old vial for Anima, Mercurius Philosophorum, Caput Mortuum and Smaltum).
- [ ] **Saves carry over.** Sleep, quit to title and load again: Satchel, trays, tasks and processes, codex, XP, quests, bundles and unlocks are all still there.
- [ ] **Slice report.** `valleyopus_report csv` writes `slice-report.csv`; open it in Excel and check each day has rows.
- [ ] **S15 spike.** `valleyopus_spike S15` (it drinks a Ros Maialis Elixir for you); face tilled empty soil and run it again. You want PASS both times, then do the LOOK step.
- [ ] **S3 spike and uninstall.** On the farm, `valleyopus_spike S3 build`, sleep, then `valleyopus_spike S3 check` should PASS. Then do §2c: prepare for removal, save, quit, move the folders out. Load the farm: **no red errors** and no Lab. Sleep to save, quit, move the folders back, load and `valleyopus_spike S3 check`: PASS, with the Lab's contents in chests beside the farmhouse.

### VO-2 · your full mod list with SVE (farm `VO2-b3`)
- [ ] **Load check.** "No findings.", no red ValleyOpus lines at launch.
- [ ] **Door with SVE.** Oriel's scene plays behind the CC and the door at the cave mouth works (`valleyopus_dev unlock Intro` to skip the wait).
- [ ] **A quick pass of VO-1:** quests 1 to 3, Transmute, Infuse, one drawn process. Watch for clashes: inventory and chest mods with the Satchel and the Bench shelf, sorting mods with our items, UI mods with the Bench menu.
- [ ] **Saves carry over.**

### VO-3 · your alpha.2 farm `VO3-a2`, then the Joja route
- [ ] **Migration.** Load `VO3-a2`. Every Experiment Table, placed or carried or in a chest, is now an Alchemy Bench; machines that held a finished locked output give it when you click them; the log has a `Bench redesign save step` line and no errors.
- [ ] **S2 with tasks.** Draw a process for a machine that already ran under Automate in alpha.2 (chest → machine → chest): Automate runs it. A machine with no task stays idle.
- [ ] **S23 patch 10.** Two processes in one block, each with its own input chest: each machine only takes from its own process's input chests, and the last machine of each only stores in its end chest.
- [ ] **S21 Bench in an Automate group.** Put the Bench between two machines that Automate links (or on a connector path): the block still counts them, and Automate still moves items between their chests.
- [ ] **S9 spike (performance).** In a big open area, `valleyopus_dev place50`. Hold the Satchel and walk around for an in-game hour, then `valleyopus_spike S9 measure`. Note whether the game felt slower.
- [ ] **Joja route.** `debug money 10000`, then buy the Joja membership from Morris in the CC. The workshop door and the Furnace Room's bundles still work, and Oriel's scene plays if it hadn't yet.

---

## 6 · Spike table
Earlier builds' rows stay as the record; this build adds rows for the redesign.

| Spike | Build | Desk result | In-game result | Fallback taken |
|---|---|---|---|---|
| S11 sort keys | alpha.1 | Can't be settled from public sources (the game's sort code isn't published). The spike tries all four candidate fields at once. | **PASS** on the full mod list and again on a clean configuration 1 (2026-10-19): the internal name is the key; item ID and display name sort in reverse; category doesn't sort. The chest order after vanilla Organize also passed. The chest order also passed by eye in configuration 2 (SVE, full mod list). The French rerun also passed. Each sort mod's button wasn't checked one by one. | none; the spaced sort key goes in the internal name (doc 09 §11; done in B2, PR #22) |
| S16 categories, professions, dye tags | alpha.1 | Expected: Artisan ×1.4 on category −26, Gemologist ×1.3 on gems and minerals; Blacksmith on category −15 to be confirmed; dye reads `color_*` tags. | **PASS except Blacksmith** (2026-10-19, Charles's full mod list with SVE, not a clean configuration): Artisan and Gemologist apply; Blacksmith gives ×1.0 on our Resource items (expected ×1.5), so it seems to apply only to specific vanilla bars. The dye pot check passed (Charles, by eye). | metal-type items need another route to Blacksmith (design item, to-do list) |
| S1 staging → output path; `OutputMethod` | alpha.1 | Likely PASS. The `OutputMethod` signature (machine, input, probe, output data, player, out minutes) matches the published machine docs. | **PASS** (2026-10-19, Charles's full mod list with SVE), and again in a clean configuration 3 with Automate (120 minutes). | none |
| S19 `ReadyTimeModifiers` over our minutes | alpha.1 | Unknown: the docs don't say whether the modifiers apply when `OutputMethod` overrides the minutes. | **PASS** (2026-10-19, Charles's full mod list with SVE), and again in a clean configuration 3 (60 minutes with the ×0.5 modifier). Runs inside S1. | none |
| S2 Automate runs our machines | alpha.1 | **Decided (D25, Charles chose option B).** Automate's own default factory claims every object with a `Data/Machines` entry before any mod's factory is asked, so we let its generic handler run our machines. It loads through vanilla's auto-load, one item per pass, into our staging tray. Locked outputs move to a hidden store the moment they finish. The in-game run checks both. | **PASS** in a clean configuration 3 (2026-10-19, Automate 2.6.1): Automate loaded the apparatus one item per pass, 4 loads reached the tray, and `OutputMethod` made Coal in 120 minutes. **Lock PASS:** the locked Coal was held out of the machine, the next Coal started, and no Coal reached the chest. | none (D25 as designed) |
| S3 missing building; Error Items | alpha.1 | Expected: the building is dropped on a save made without the mod; BigCraftables keep their item ID and work again when the data returns. | **FAIL (building), PASS (Error Items)**, 2026-10-19, run with Charles's full mod list, not a clean configuration 1. Without the mod the save loaded but threw an error (`RequireLayer` from `updateDoors`; the Lab's indoor map can't load once its data is gone) and left a ghost Lab footprint; after reinstalling, 1 Lab was still on the farm (expected 0). All 4 Spike Apparatus (Farm, FarmHouse ×2, Lab interior) were machines again. | Not doc 09's fallback: on save, our buildings and their interiors move into our own save data and are restored after the save. Charles chose that on reinstall the Lab stays gone and its contents go to chests beside the farmhouse. Built in B2 and written into doc 17 §6 (PR #22); rerun in alpha.2 below. |
| S12 global inventory per player | alpha.1 | Expected PASS (1.6 global inventories are saved with the team). Chest mods: to be seen. Co-op part deferred. | **PASS** (solo) (2026-10-19, Charles's full mod list with SVE, not a clean configuration). Co-op part deferred. | none |
| S13 Town warp with and without SVE | alpha.1 | Can't be settled from public sources (SVE's Town map isn't readable here). The spike checks the tile and can list open tiles. | **PASS at 53,9, with and without SVE** after a FAIL at 52,7 with SVE (2026-10-19, full mod list): the tile behind the CC isn't walkable. A test warp at 52,20 (the CC's front door) worked with SVE, but the front door was for testing only. Fixed in the installed build: with SVE the warp sits at **53,9**, behind the CC on a tile SVE leaves empty (chosen from SVE's map files on Charles's PC); without SVE it stayed at 52,7. **With SVE: PASS at 53,9** (2026-10-19; 52,9 turned out to be a bush). Then 52,7 turned out to be blocked without SVE too, so the build now uses **53,9 for both** (open in Charles's VO-1 scan). **Without SVE: PASS at 53,9** too. | a new tile behind the CC: 53,9 for both, with and without SVE (docs 09 §5h, 14 and 17 §7a; PR #22) |
| S17 Robin's menu with SVE | alpha.1 | Order follows building data order; SVE's buildings may come first. Accept and note it. | Spike Lab is **last** in Robin's menu (22 of 22) (2026-10-19, Charles's full mod list with SVE, not a clean configuration). Clean configuration 1: **PASS**, building 13, last of those available to build. | accept the order; note it in the guide |
| S5 hold-up pauses the clock | alpha.1 | Unknown from public sources. | **PASS** (2026-10-19, Charles's full mod list with SVE, not a clean configuration). | none |
| S14 SpaceCore skill and banking | alpha.1 | Likely PASS. SpaceCore's source: a skill's level is the highest step of its experience curve reached, and XP is never capped, so a four-step curve banks XP past level 4 with no code of ours. Its skill code has no Mastery hook, so our XP shouldn't count toward 1.6 Mastery (the documented default). Walk of Life: to be seen. | **PASS** (2026-10-19, Charles's full mod list with SVE, not a clean configuration). The level-up screens and the unmoved Mastery bar passed (Charles, by eye). | none |
| S3 Lab removal (fix) | alpha.2 → 0.1.0 | On save, our buildings and their interiors move into our own save data and come back right after; after a save played without the mod, reinstalling leaves the Lab gone and puts its contents beside the farmhouse. | | |
| S16 Blacksmith on our metal bars (fix) | alpha.2 | A small patch gives ×1.5 to items tagged `valleyopus_metal_bar` with Blacksmith. No metal bars in this slice, so first testable when they arrive. | | |
| S9 performance, 50 machines | 0.1.0 | Expected fine: no chaining any more; blocks are cached per location and rebuilt only when objects change. | | |
| S15 custom buffs, fertilizer | alpha.2 → 0.1.1 | Expected PASS: the Ros Maialis Elixir starts Undine's Gift in the elixir slot; fertilizer reads our numbers through three small patches. | | |
| S2 Automate runs our machines, with tasks | 0.1.0 | Automate's generic handler still loads our machines; our auto-load prefix now refuses a recipe that isn't one of the machine's tasks. | | |
| S21 a Bench inside an Automate group | 0.1.0 | The Bench isn't a `Data/Machines` object, so Automate ignores it; whether it splits an Automate group is what the check finds out. | | fallback: the guide says to place the Bench at a block's edge |
| S23 patch 10 (input chests, end chest) | 0.1.0 | Prefixes on Automate's machine input (our auto-load) and its private `TryPushOutput` (found by name). | | fallback: Automate's own "don't store items here" setting on input chests |

---

## 7 · Low-confidence areas
This build was written in the cloud and compiles for the first time on your PC, so the first compile may need fixes (the Remote Control session makes them and reports what changed). After that, watch these:
- **The Bench menu.** Three brand-new tabs. Anything cut off, overlapping or unreadable is worth a screenshot; so is anything that doesn't work with a controller.
- **Automate patch 10.** It patches a private Automate method by name, so an Automate update could break it. If Automate stops moving items for our machines, say so first.
- **The migration.** The Table-to-Bench swap walks every item everywhere, including chests and other players' backpacks.
- **Blocks.** Which machines count as one block (touching, diagonals, Automate connectors).
- **The world.** The workshop map, events, NPCs and bundle board are ported from the sos.3 trial and cut down; the scene scripts are drafts (PL7).
- **Satchel auto-collect**, **S3 Lab strip on save**, **Undine's Gift (Ros Maialis)**: as in alpha.2.
- **Vials.** About 80 vials and 48 effect handlers, all new and none played yet. Each patch and handler turns itself off with one red line if it fails, so a vial that does nothing is worth a note with the log. The likeliest to misbehave: coatings' on-hit effects on unusual monsters (SVE's), Smokescreen and Choking (some monsters keep chasing), and the buff timers when several vials run at once.
- **Co-op** isn't tested: chest use by the Bench has no lock against another player using the chest at the same moment.

---

## 8 · Bug report template
Paste this into the thread, filled in:
```
Configuration: VO-1 / VO-2 / VO-3
Build: 0.1.1
Save day: (e.g. Spring 3, Year 1)
What I did:
What happened:
What I expected:
Log: (smapi.io/log link)
Slice report: (attach slice-report.csv if it's a play session)
Screenshot: (if it's a menu or something you saw)
```
