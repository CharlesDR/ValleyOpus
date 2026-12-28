# ValleyOpus
Alchemy for the Valley.

## Repository
- `docs`: the design docs, Status, the Plan and the Archive (start with `docs/design/README.md`); `docs/research`: background.
- `src/ValleyOpus.Engine`: the game-free engine (rules, validator, saves); `src/ValleyOpus.Tests`: its unit and data tests; `src/ValleyOpus.Tools`: the validator and packaging tools. CI builds and tests these on every push.
- `src/ValleyOpus`: the SMAPI mod. It needs the game installed to build (`dotnet build src/ValleyOpus/ValleyOpus.csproj`).
- `content`: the Content Patcher packs. `[CP] ValleyOpus - Test Fixtures` and `[CP] ValleyOpus - Spikes` are never shipped to players.
- `TESTING.md`: how to set up, build, install and test each test build.

## How work is released
The terms (batch, test build, milestone, build 1) are in the [glossary](docs/design/01-vision-and-pillars.md#glossary). Each build follows the design-doc-control and feature-build-loop skills.

**The build gate.** No branch, commit or PR for a build without Charles's explicit yes for that build. Bug reports and requests are diagnosed and answered only; any change they need becomes a plan item. Builds are released in batches, and a spike runs before the code that depends on it.

### Who does what
| Step | Cloud thread | Charles |
|---|---|---|
| Propose a batch (scope, test configs, spikes, plan items and ideas pulled) | posts it to the coordinator, who puts it on a card | says yes, trims or defers |
| Engine, tests, tools, content packs, CI | writes them; CI green before review | reviews the PR |
| The SMAPI mod project | writes it; compile-checks it in the cloud against game DLLs copied from Charles's PC (since 2026-10-22; never committed) | a Remote Control session on his computer compiles and packages it (**D23**, below) |
| Spikes | desk-checks every spike it can from public sources first (SMAPI, Automate, SpaceCore and the wiki) | runs the in-game half from `TESTING.md` and shares the SMAPI log |
| Playtest findings | diagnoses and answers; adds items to the plan | plays, reports |
| Design changes found in play | a docs PR first, then the build | approves the docs PR |

**D23 · How the SMAPI mod gets compiled** (Charles, 2026-10-19): a Remote Control session on Charles's computer, in his checkout, runs `dotnet build` against his game install and writes the test-build zip, so he never builds by hand. Alternatives: Charles builds from a short checklist in `TESTING.md`; or reference stubs of the game API in the repo (rejected: fragile, and a licensing risk). **Since 2026-10-22** the cloud thread can also compile the mod against the game DLLs copied from his PC (first done for `sos.3`), which catches compile errors before the hand-off; the DLLs stay out of the repo and the zip, and the test build itself is still compiled and zipped on his PC.

The cloud environment also needs the .NET SDK so engine tests run before each push; batch B1 adds that to the environment's setup script (a setting Charles changes, with the steps in the PR).

### Pulling plan items into a batch
The [plan](docs/plan.md), with its items and its ideas, is read fresh before every batch proposal.
1. **Fixes come first.** Every open fix for a system already built is in the next batch by default. A fix for a system not yet built waits for the batch that builds it.
2. **Tweaks ride along when small.** A tweak joins the next batch if it touches only that batch's systems or ones already built; a bigger one is offered on the batch card as its own line.
3. **Ideas need three things** before a batch can take them: Charles approved the idea, its owning design doc already carries it (design before build), and the systems it needs exist in or before that batch. Ideas that pass are listed on the batch card; the rest stay where they are.
4. **Design changes go through the docs first.** A playtest finding that changes a rule becomes a docs PR, which Charles approves, before the build that implements it.
5. **The batch card** (posted by the coordinator, with an "Other / comments" option) lists: the milestone, the test configurations, the spikes, the plan items and ideas pulled in, and anything deliberately left for later. Charles's yes on that card is the build gate for the batch.
6. **After merge,** each pulled plan item leaves the plan, and Status records what shipped; ideas leave the plan only when their doc changes.
7. **Hotfixes.** A crash or save-loss bug in a test build may be fixed in a small out-of-order build (`alpha.N.1`), still with Charles's yes.

### Each batch, start to finish
1. The batch card gets Charles's yes.
2. One branch fresh from `main`; one PR (two at most) with the doc 09 §12 checklist and the attribution block.
3. CI green; the engine's tests and the data test pass; the PR description lists what changed in `TESTING.md`.
4. Charles reviews and merges; the test build is compiled and zipped (D23) and tagged.
5. Charles plays the configurations in `TESTING.md` and shares logs; findings go to the plan, check results into Status and the spike table, rule changes into a docs PR.
6. The next batch card is drafted from the plan (above).
