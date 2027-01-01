using ValleyOpus.Engine;
using ValleyOpus.Engine.Codex;
using ValleyOpus.Engine.Conditions;
using ValleyOpus.Engine.Machines;
using ValleyOpus.Engine.Model;
using ValleyOpus.Engine.Packs;
using ValleyOpus.Engine.Pricing;
using ValleyOpus.Engine.Resolver;
using static ValleyOpus.Tests.TestData;

namespace ValleyOpus.Tests;

/// <summary>The base pack's slice content (doc 11): the data test, prices and the slice's machine path.</summary>
public class BasePackTests
{
    private const string P = Ids.RowPrefix;
    private readonly ContentPipeline pipeline;
    private readonly PackReadResult read;
    private readonly ItemCatalog catalog;
    private readonly FarmCodex codex = new();

    public BasePackTests()
    {
        this.read = ContentPackReader.Read(BasePack);
        this.catalog = new ItemCatalog(this.read.Items.All.Concat(VanillaLike).Append(ItemInfo.Create("(O)382", 15, -15, "id_o_382")));
        this.pipeline = ContentPipeline.Build(this.read.Registries, this.catalog, catalogIsComplete: false);
        // Machines only run discovered recipes (doc 07), so the machine-path tests start with every recipe known.
        foreach (RecipeRow recipe in this.pipeline.Registry.Recipes.All)
            this.codex.Record(CodexKeys.Recipe(recipe.Id), 1, 1);
    }

    private ApparatusRow App(string name) => this.pipeline.Registry.Apparatus.Get(P + name)!;

    private ItemStack S(string name, int quality = 0) => new(this.catalog.Get("(O)" + P + name)!, quality);

    private static MachineContext Ctx(ApparatusRow app, string state, LoadSource source = LoadSource.Hand, string? task = null, params NeighbourFact[] neighbours)
        => new(app, new ConditionSnapshot { NeighbourState = state, Neighbours = neighbours }, source, task is null ? null : new HashSet<string> { task });

    [Fact]
    public void DataTest_BasePackHasNoFindings()
    {
        Assert.Empty(this.read.Findings);
        Assert.Empty(this.pipeline.Findings);
    }

    [Fact]
    public void Vials_FollowDoc15SectionTwoA()
    {
        var r = this.pipeline.Registry;
        Assert.All(r.Vials.All, vial =>
        {
            ProductRow product = r.ProductForItem(vial.Vial)!;
            Assert.Equal(ProductFamilies.Vial, product.Family);
            ProductUse use = Assert.Single(product.Uses);
            Assert.NotEmpty(use.Effects);
            Assert.All(use.Effects, e => Assert.True(r.Effects.Contains(e), e));
            int tier = r.Substances.Get(vial.ElementId)!.Tier;
            switch (vial.Form)
            {
                case VialForms.Potion: // instant or a burst of at most 30 s, its own buff
                    Assert.Equal(UseKinds.Edible, use.Kind);
                    Assert.Equal(VialForms.Potion, use.Slot);
                    Assert.InRange(use.Seconds, 0, 30);
                    break;
                case VialForms.Elixir: // the elixir slot, 8 in-game hours at Tier 1, 12 at Tier 2
                    Assert.Equal(UseKinds.Edible, use.Kind);
                    Assert.Equal(VialForms.Elixir, use.Slot);
                    Assert.Equal(tier == 1 ? 480 : 720, use.Minutes);
                    break;
                default: // a coating: on a melee weapon for 6 in-game hours
                    Assert.Equal(UseKinds.Apply, use.Kind);
                    Assert.Equal("MeleeWeapon", use.Requires);
                    Assert.Equal(360, use.Minutes);
                    break;
            }
        });
        // Every effect names a handler the mod runs, or only vanilla buff stats.
        Assert.All(r.Effects.All, e => Assert.True(e.Handler is null ? e.Stats.Count > 0 : EffectHandlers.All.Contains(e.Handler), e.Id));
        // Power Elements and materials make no vials (doc 15a).
        foreach (string none in new[] { "FlammaViva", "Vapor", "Fulgur", "Vitrum", "Smaltum" })
            Assert.DoesNotContain(r.Vials.All, v => v.ElementId == P + none);
        // The vials of 0.1.0 keep their item IDs, so old saves keep them.
        foreach (string kept in new[] { "SalVolatileElixir", "VigorElixir", "RosMaialisPotion" })
            Assert.Contains(r.Vials.All, v => v.Vial == "(O)" + P + kept);
    }

    [Fact]
    public void SliceCounts_MatchDoc11()
    {
        var r = this.pipeline.Registry;
        Assert.Equal(8, r.Primes.Count);
        Assert.Equal(6, r.Apparatus.Count);
        Assert.Equal(46, this.read.Items.All.Count(i => i.QualifiedId.StartsWith("(O)" + P) && !i.HasTag("valleyopus_tool") && !i.HasTag("valleyopus_vial") && !i.HasTag("valleyopus_fertilizer") && !i.HasTag("valleyopus_container")));
        Assert.Equal(36, r.Recipes.All.Count(x => r.Substances.Get(x.Output.Id)?.Tier == 1));
        Assert.Equal(4, r.Recipes.All.Count(x => r.Substances.Get(x.Output.Id)?.Tier == 2));
        // The slice's products: the doc 15a vials of every slice Element (25 potions, 30 elixirs, 25 coatings),
        // three containers, two fertilizers.
        Assert.Equal(80, r.Vials.Count);
        Assert.Equal(25, r.Vials.All.Count(v => v.Form == VialForms.Potion));
        Assert.Equal(30, r.Vials.All.Count(v => v.Form == VialForms.Elixir));
        Assert.Equal(25, r.Vials.All.Count(v => v.Form == VialForms.Coating));
        Assert.Equal(3, this.read.Items.All.Count(i => i.HasTag("valleyopus_container")));
        Assert.Equal(2, r.Recipes.All.Count(x => x.Discovery.AlchemyLevel != null));
        Assert.Equal(ApparatusKinds.Bench, App("AlchemyBench").Kind);
    }

    [Fact]
    public void Ids_AndSortNames_FollowS11()
    {
        // Every authored object's internal Name carries its sort key, so Primes sort before substances (doc 09 §11).
        Assert.All(this.pipeline.Registry.Primes.All, p => Assert.StartsWith("(O)" + P, p.ItemId));
        Assert.Equal(P + "Ignis", this.pipeline.Registry.Primes.All.OrderBy(p => p.SortOrder).First().Id);
    }

    [Fact]
    public void Prices_AreDerivedFromInputs()
    {
        var prices = new PriceCalculator(this.pipeline.Registry, this.catalog);
        // Tier 1: round(1.2 × (1 + 1)) = 2; with Aether: round(1.2 × (1 + 5)) = 7.
        Assert.Equal(2, prices.PriceOf("(O)" + P + "Calx"));
        Assert.Equal(7, prices.PriceOf("(O)" + P + "Sol"));
        // Tier 2: round(1.4 × (Pulvis 2 + Calx 2)) = 6; Caput Mortuum is fixed at 2, so Smaltum = round(1.4 × 4) = 6.
        Assert.Equal(6, prices.PriceOf("(O)" + P + "Vitrum"));
        Assert.Equal(2, prices.PriceOf("(O)" + P + "CaputMortuum"));
        Assert.Equal(6, prices.PriceOf("(O)" + P + "Smaltum"));
        Assert.All(prices.ComputeAll().Values, v => Assert.True(v >= 1));
    }

    [Fact]
    public void Athanor_KindlesWithTwoIgnis()
    {
        var stager = new Stager(this.pipeline);
        var state = new MachineData();
        var ctx = Ctx(App("Athanor"), "Open");
        StagePlan first = stager.Offer(ctx, state, Array.Empty<ItemStack>(), S("Ignis"), this.codex);
        Assert.Equal(StageAction.Stage, first.Action); // a Prime is never decomposed
        StagePlan second = stager.Offer(ctx, state, new[] { S("Ignis") }, S("Ignis"), this.codex);
        Assert.Equal(StageAction.Start, second.Action);
        RunPlan run = stager.BuildRecipeRun(ctx, second.Match!, new[] { S("Ignis"), S("Ignis") });
        Assert.Equal(P + "FlammaViva", run.ProcessState);
        Assert.Null(run.OutputItemId);

        state.Kindled = true;
        Assert.Equal(StageRefusal.AlreadyDone, stager.Offer(ctx, state, new[] { S("Ignis") }, S("Ignis"), this.codex).Refusal);
    }

    [Fact]
    public void Alembic_DistillsOnlyWhenHeated()
    {
        var stager = new Stager(this.pipeline);
        var tray = new[] { S("Aqua") };
        Assert.Equal(StageAction.Start, stager.Offer(Ctx(App("Alembic"), "Heated"), new MachineData(), tray, S("Aqua"), this.codex).Action);
        Assert.Equal(StageAction.Refuse, stager.Offer(Ctx(App("Alembic"), "Cold"), new MachineData(), tray, S("Aqua"), this.codex).Action);
        Assert.Equal(StageAction.Start, stager.Offer(Ctx(App("Alembic"), "Cold"), new MachineData(), new[] { S("Aqua") }, S("Terra"), this.codex).Action); // Limus
    }

    [Fact]
    public void Decomposition_SubstanceWaitsForSeal_WhenALongerRecipeCouldFollow()
    {
        var stager = new Stager(this.pipeline);
        var ctx = Ctx(App("Athanor"), "Open");
        // Pulvis can start Vitrum (with Calx), so a hand load waits for a second item or an empty-hand seal.
        Assert.Equal(StageAction.AwaitSeal, stager.Offer(ctx, new MachineData(), Array.Empty<ItemStack>(), S("Pulvis"), this.codex).Action);
        Assert.Equal(StageAction.Decompose, stager.Seal(ctx, new MachineData(), new[] { S("Pulvis") }, this.codex).Action);
        // Limus starts nothing on the Athanor, so it decomposes at once.
        Assert.Equal(StageAction.Decompose, stager.Offer(ctx, new MachineData(), Array.Empty<ItemStack>(), S("Limus"), this.codex).Action);
        // Caput Mortuum refuses decomposition (doc 15), so it only stages, waiting for Calx (Smaltum).
        Assert.False(stager.CanDecompose(App("Athanor"), S("CaputMortuum").Item));
        Assert.Equal(StageAction.Stage, stager.Offer(ctx, new MachineData(), Array.Empty<ItemStack>(), S("CaputMortuum"), this.codex).Action);
    }

    [Fact]
    public void Decomposition_RunPutsFirstPrimeInTheSlot()
    {
        var stager = new Stager(this.pipeline);
        ItemInfo tuna = this.catalog.Get("(O)130")!;
        RunPlan? run = stager.BuildDecomposeRun(App("Athanor"), new ItemStack(tuna), null);
        Assert.NotNull(run);
        Assert.Equal(Ids.DecomposeRecipe, run!.RecipeId);
        Assert.Equal("(O)" + P + "Aqua", run.OutputItemId);
        Assert.True(run.Count + run.Extras.Sum(e => e.Count) >= 2);
    }

    [Fact]
    public void LabSpeed_ShortensDecompositionAndRecipeRuns()
    {
        var stager = new Stager(this.pipeline);
        ItemInfo tuna = this.catalog.Get("(O)130")!;
        int plain = stager.BuildDecomposeRun(App("Athanor"), new ItemStack(tuna), null)!.Minutes;
        int lab = stager.BuildDecomposeRun(App("Athanor"), new ItemStack(tuna), null, speedMultiplier: 0.9)!.Minutes;
        Assert.True(lab < plain);
    }

    [Fact]
    public void Stirs_OnlyForAnUndiscoveredRecipeInThatZone()
    {
        var fresh = new FarmCodex();
        ApparatusRow athanor = App("Athanor");
        ApparatusRow bench = App("AlchemyBench");
        // Ignis + Ignis (Flamma Viva) runs in the Athanor's zone and on the bare canvas (doc 13 §2).
        Assert.True(this.pipeline.Resolver.Stirs(athanor, "Open", S("Ignis").Item, fresh));
        Assert.True(this.pipeline.Resolver.Stirs(bench, "Bench", S("Ignis").Item, fresh));
        // Once every recipe is known, nothing stirs.
        Assert.False(this.pipeline.Resolver.Stirs(athanor, "Open", S("Ignis").Item, this.codex));
        // The Athanor never stirs for a tile with no recipe there.
        Assert.False(this.pipeline.Resolver.Stirs(athanor, "Open", S("Limus").Item, fresh));
    }

    [Fact]
    public void Calcinator_NeedsFuel()
    {
        var stager = new Stager(this.pipeline);
        var ctx = Ctx(App("Calcinator"), "Open");
        Assert.Equal(StageRefusal.NoFuel, stager.Offer(ctx, new MachineData(), Array.Empty<ItemStack>(), S("Limus"), this.codex).Refusal);
        Assert.Equal(StageAction.Fuel, stager.Offer(ctx, new MachineData(), Array.Empty<ItemStack>(), new ItemStack(this.catalog.Get("(O)382")!), this.codex).Action);
        Assert.Equal(StageAction.Decompose, stager.Offer(ctx, new MachineData { Fuel = 1 }, Array.Empty<ItemStack>(), S("Limus"), this.codex).Action);
    }

    [Fact]
    public void Automated_LoadsOnlyTaskRecipes()
    {
        var stager = new Stager(this.pipeline);
        var fresh = new FarmCodex();
        var auto = Ctx(App("Retort"), "Open", LoadSource.Automate, task: P + "Saxum");
        // Undiscovered: refused even as a task (doc 07: discovery gates automation).
        Assert.Equal(StageAction.Refuse, stager.Offer(auto, new MachineData(), Array.Empty<ItemStack>(), S("Terra"), fresh).Action);
        Assert.Equal(StageAction.Stage, stager.Offer(auto, new MachineData(), Array.Empty<ItemStack>(), S("Terra"), this.codex).Action);
        // Another recipe's input is refused (the task is Saxum).
        Assert.Equal(StageAction.Refuse, stager.Offer(auto, new MachineData(), Array.Empty<ItemStack>(), S("Sal"), this.codex).Action);
        // No task, no automation (doc 13 §6a).
        var none = Ctx(App("Retort"), "Open", LoadSource.Automate);
        Assert.Equal(StageRefusal.NoTask, stager.Offer(none, new MachineData(), Array.Empty<ItemStack>(), S("Terra"), this.codex).Refusal);
        // Hand loading an undiscovered recipe is refused too: no machine starts an unknown recipe.
        Assert.Equal(StageRefusal.NotDiscovered, stager.Offer(Ctx(App("Retort"), "Open"), new MachineData(), Array.Empty<ItemStack>(), S("Terra"), fresh).Refusal);
    }

    [Fact]
    public void Automated_DecomposesOnlyWithATakeApartTask()
    {
        var stager = new Stager(this.pipeline);
        ItemInfo tuna = this.catalog.Get("(O)130")!;
        var apart = Ctx(App("Athanor"), "Open", LoadSource.Automate, task: Ids.DecomposeRecipe);
        Assert.Equal(StageAction.Decompose, stager.Offer(apart, new MachineData(), Array.Empty<ItemStack>(), new ItemStack(tuna), this.codex).Action);
        var calx = Ctx(App("Athanor"), "Open", LoadSource.Automate, task: P + "Calx");
        Assert.Equal(StageAction.Refuse, stager.Offer(calx, new MachineData(), Array.Empty<ItemStack>(), new ItemStack(tuna), this.codex).Action);
    }

    [Fact]
    public void Fertilizers_RunOnTheVessel_AndAreNeverBenchAttempts()
    {
        var stager = new Stager(this.pipeline);
        var sap = ItemInfo.Create("(O)92", 2, -81, "id_o_92");
        var ctx = Ctx(App("HermeticVessel"), "Open");
        Assert.Equal(StageAction.Stage, stager.Offer(ctx, new MachineData(), Array.Empty<ItemStack>(), S("CaputMortuum"), this.codex).Action);
        Assert.Equal(StageAction.Start, stager.Offer(ctx, new MachineData(), new[] { S("CaputMortuum") }, new ItemStack(sap), this.codex).Action);
        Assert.False(this.pipeline.Registry.Recipes.Get(P + "AshFertilizer")!.Discovery.BenchAttemptable);
        Assert.Equal(1, this.pipeline.Registry.Recipes.Get(P + "AshFertilizer")!.Discovery.AlchemyLevel);
        Assert.Equal(2, this.pipeline.Registry.Recipes.Get(P + "LivingHumus")!.Discovery.AlchemyLevel);
    }

    [Fact]
    public void FlowerBonus_RaisesQualityOneStep()
    {
        var stager = new Stager(this.pipeline);
        var flowers = NeighbourFact.Of(1, 1, "flower_item");
        var ctx = Ctx(App("Retort"), "Open", neighbours: flowers);
        StagePlan plan = stager.Offer(ctx, new MachineData(), new[] { S("Terra") }, S("Terra"), this.codex);
        RunPlan run = stager.BuildRecipeRun(ctx, plan.Match!, new[] { S("Terra"), S("Terra") });
        Assert.Equal(1, run.Quality);
        Assert.Equal(P + "Flowers", run.Bonus);
    }

    [Fact]
    public void Bench_SucceedsOnBenchOnlyRecipes_AndEveryCellIsOnTheBareCanvas()
    {
        var bench = App("AlchemyBench");
        var bare = new ConditionSnapshot { NeighbourState = "Bench" };
        var fresh = new FarmCodex();
        BenchOutcome outcome = this.pipeline.Resolver.AttemptAtBench(bench, bare, new[] { S("Aether"), S("Aether") }, 2, fresh);
        Assert.Equal(BenchOutcomeKind.Success, outcome.Kind);
        Assert.Equal(P + "QuintaEssentia", outcome.Recipe!.Id);
        Assert.Equal(BenchOutcomeKind.Undefined, this.pipeline.Resolver.AttemptAtBench(bench, bare, new[] { S("Calx"), S("Saxum") }, 2, fresh).Kind);
        // Ros Maialis is made on the bare canvas and in a heated Alembic's zone (doc 11 quest 3), not in a cold one.
        Assert.Equal(BenchOutcomeKind.Success, this.pipeline.Resolver.AttemptAtBench(bench, bare, new[] { S("Aqua"), S("Aqua") }, 2, fresh).Kind);
        Assert.Equal(BenchOutcomeKind.Success, this.pipeline.Resolver.AttemptAtBench(App("Alembic"), new ConditionSnapshot { NeighbourState = "Heated" }, new[] { S("Aqua"), S("Aqua") }, 2, fresh).Kind);
        BenchOutcome cold = this.pipeline.Resolver.AttemptAtBench(App("Alembic"), new ConditionSnapshot { NeighbourState = "Cold" }, new[] { S("Aqua"), S("Aqua") }, 2, fresh);
        Assert.Equal(BenchOutcomeKind.Blocked, cold.Kind);
        // Every Tier 1 and Tier 2 row can be found on the bare canvas (doc 11 §1a: the 28 non-Aether cells need no equipment).
        Assert.All(this.pipeline.Registry.Recipes.All.Where(r => this.pipeline.Registry.Substances.Contains(r.Output.Id)),
            r => Assert.Contains(P + "AlchemyBench", r.ApparatusIds));
    }

    [Fact]
    public void CodexGrid_HasEveryPairAndWarmsNeighbours()
    {
        var grid = new CodexGrid(this.pipeline.Registry);
        var codex = new FarmCodex();
        IReadOnlyList<GridCell> cells = grid.TierOne(codex);
        Assert.Equal(36, cells.Count);
        Assert.All(cells, c => Assert.NotNull(c.RecipeId));

        codex.Record(CodexKeys.Recipe(P + "Saxum"), 1, 1); // Terra + Terra
        cells = grid.TierOne(codex);
        GridCell saxum = cells.Single(c => c.RecipeId == P + "Saxum");
        Assert.Equal(CellState.Known, saxum.State);
        Assert.Contains(cells, c => c.State == CellState.Warm && Math.Abs(c.Row - saxum.Row) + Math.Abs(c.Column - saxum.Column) == 1);
        Assert.Contains(grid.NewMilestones(codex), m => m.Id == P + "FirstTier1");
    }
}
