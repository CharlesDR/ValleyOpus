# ValleyOpus docs

Start here. These docs follow the design-doc-control skill: a **Design** (what we are building), **Status** (what exists today), the **Plan** (what we do next) and an **Archive** (how we got here). Design minus Status equals Plan.

**Source of truth:** this folder on `main` in github.com/CharlesDR/ValleyOpus. Any other copy, such as an old file in the project's shared files, a Claude Doc or a pasted excerpt, is stale.

## Where things are

| Doc | Answers | Notes |
|---|---|---|
| [design/](design/README.md) | What are we building? | One doc per subject, each with a **Product** part (what a player notices) and a **Technical** part (how it is built). [Doc 01](design/01-vision-and-pillars.md) opens it: purpose, principles in order, out of scope, releases, glossary. [Doc 09](design/09-technical-architecture.md) is the technical hub. |
| [status.md](status.md) | What exists today? | Each product section's state on `main`, live trials, known defects, where code and technical design differ, and the latest result of each check. A snapshot, overwritten each time. |
| [plan.md](plan.md) | What do we do next? | One list (Now, Next, Later) with PL ids, then the open questions (Q) and the ideas (ID). Charles owns the order. |
| [archive/](archive/decisions.md) | How did we get here? | The [decision log](archive/decisions.md) and the [changelog](archive/changelog.md). Don't read it for normal work: open it to look up an id, settle which statement is newer, or answer a question about history. |
| [research/](research/) | Background | Comparators, inspiration, art sources, an outside assessment, and the [ideas backlog](research/ideas/ideas-backlog.md) as last written. Not design. |
| [../README.md](../README.md#how-work-is-released) | How is work released? | The build gate, who does what, pulling plan items into a batch, each batch start to finish. |
| [../TESTING.md](../TESTING.md) | How is a test build tested? | Setup, logs, commands, the spike table, the bug template. |

## What to read for each kind of task

| Task | Read |
|---|---|
| **Build a plan item** | The item in the [plan](plan.md); the product sections it names; the Technical parts that support them (the doc's own and [doc 09](design/09-technical-architecture.md)); its lines in [Status](status.md); the release steps in the [README](../README.md#how-work-is-released). For build 1, also the plan's [Build 1 scope](plan.md#build-1-scope) and [doc 11](design/11-first-playable-slice.md). |
| **Fix a defect** | Its entry under Known defects in [Status](status.md#known-defects), the product section it breaks, its Technical part, and doc 09 §12 (testing). |
| **Settle or change a design rule** | The owning doc from the [design index](design/README.md); [doc 01](design/01-vision-and-pillars.md)'s principles, which break ties in order; the open question in the [plan](plan.md#open-questions) if there is one. |
| **Recipes, substances and Primes** | Docs [12](design/12-recipe-and-process-model.md) (the model), [03](design/03-essences-and-decomposition.md) and [03a](design/03a-substances-catalog.md) (the Elements), [13](design/13-apparatus-catalog.md) (machines and chaining), doc 09 §11 (IDs and sort keys). |
| **Products, prices and balance** | Docs [15](design/15-products-and-outside-uses.md) (products and effects) and [15a](design/15a-infusion-catalogue.md) (the vials by Element), [06](design/06-economy-and-balance.md) (the economy caps and the sweep), [05](design/05-skill-and-professions.md) (perks), and each doc's Balance hooks. |
| **Progression, story and NPCs** | Docs [02](design/02-progression-and-unlocks.md) (the Year 1 curve), [14](design/14-unlock-map-and-workshop-bundles.md) (what opens when), [08](design/08-narrative-and-npcs.md) and [08a](design/08a-cast.md) (story and cast), [18](design/18-laboratory-and-familiars.md) (Labs and Familiars). |
| **Screens and controls** | Doc [16](design/16-ux-and-interface.md), then the owning doc for the system on screen. |
| **Saves, multiplayer, compatibility and tests** | Doc [17](design/17-multiplayer-saves-and-compatibility.md), doc 09 §6 (state and saves) and §15 (supported versions). |
| **A new idea** | Add one line under Ideas in the [plan](plan.md#ideas) with the next free ID; a long write-up can go in `research/ideas/`. It joins the design only when Charles approves it. |
| **The weekly audit** | Design, Status and Plan in full; the archive only to settle which statement is newer. |

## Ids

Ids are stable and never reused.
- **PL** plan items, **Q** open questions and **ID** ideas live in the [plan](plan.md).
- **D1–D25** (decisions) and doc 00's scope ids, written "doc 00 S1", are in the [decision log](archive/decisions.md).
- **S1–S21** are the spikes in doc 09 §14; their results are in [Status](status.md#checks).
- Code and content cite docs by number and section ("doc 12 §3"), so those numbers stay put. Doc numbers 00, 10 and 22 are retired; 19 (capstones), 20 (content script) and 21 (art and audio list) are reserved.
