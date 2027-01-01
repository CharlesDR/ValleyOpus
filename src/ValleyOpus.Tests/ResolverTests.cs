using ValleyOpus.Engine;
using ValleyOpus.Engine.Codex;
using ValleyOpus.Engine.Conditions;
using ValleyOpus.Engine.Model;
using ValleyOpus.Engine.Resolver;
using static ValleyOpus.Tests.TestData;

namespace ValleyOpus.Tests;

/// <summary>Recipe matching, staging and the Table's outcomes (doc 12 §3, doc 13 §6, doc 07), over the fixture pack.</summary>
public class ResolverTests
{
    private readonly ContentPipeline pipeline;
    private readonly ItemCatalog catalog;
    private readonly FarmCodex codex = new();

    public ResolverTests()
    {
        (this.pipeline, _, this.catalog) = LoadFixtures();
        this.codex.ApplySecretPicks(this.pipeline.Registry, "game-1");
    }

    private ApparatusRow App(string name) => this.pipeline.Registry.Apparatus.Get(F + name)!;

    private ItemStack S(string name, int quality = 0, int count = 1) => new(Item(this.catalog, name), quality, count);

    private static MachineContext Ctx(ApparatusRow app, string? state, LoadSource source = LoadSource.Hand, string? task = null, params (string Query, bool Value)[] queries)
        => new(app, new ConditionSnapshot { NeighbourState = state, Queries = queries.ToDictionary(q => q.Query, q => q.Value) }, source, task is null ? null : new HashSet<string> { task });

    private static ConditionSnapshot Snap(string? state) => new() { NeighbourState = state };

    [Fact]
    public void Match_IsOrderInsensitiveAndExact()
    {
        RecipeResolver r = this.pipeline.Resolver;
        this.codex.Record(CodexKeys.Recipe(F + "IgnisTerra"), 1, 1);
        MatchResult m = r.Match(Ctx(App("Retort"), "Cold"), new[] { S("Terra"), S("Ignis") }, this.codex);
        Assert.Equal(MatchKind.Matched, m.Kind);
        Assert.Equal(F + "IgnisTerra", m.Recipe!.Id);

        // An extra item means no match: no partial matches (doc 12 §3).
        Assert.Equal(MatchKind.None, r.Match(Ctx(App("Retort"), "Cold"), new[] { S("Terra"), S("Ignis"), S("Aqua") }, this.codex).Kind);
    }

    [Fact]
    public void Match_MachinesRunOnlyDiscoveredRecipes_AndAutomateOnlyTasks()
    {
        RecipeResolver r = this.pipeline.Resolver;
        var tray = new[] { S("Terra"), S("Ignis") };
        // Discovery gates automation and hand loading alike (doc 07): undiscovered never matches on a machine.
        Assert.Equal(MatchKind.None, r.Match(Ctx(App("Retort"), "Cold"), tray, this.codex).Kind);
        Assert.Equal(MatchKind.None, r.Match(Ctx(App("Retort"), "Cold", LoadSource.Automate, F + "IgnisTerra"), tray, this.codex).Kind);

        this.codex.Record(CodexKeys.Recipe(F + "IgnisTerra"), 1, 1);
        Assert.Equal(MatchKind.Matched, r.Match(Ctx(App("Retort"), "Cold"), tray, this.codex).Kind);
        Assert.Equal(MatchKind.Matched, r.Match(Ctx(App("Retort"), "Cold", LoadSource.Automate, F + "IgnisTerra"), tray, this.codex).Kind);
        Assert.Equal(MatchKind.None, r.Match(Ctx(App("Retort"), "Cold", LoadSource.Automate, F + "Mud"), tray, this.codex).Kind);
    }

    [Fact]
    public void ModeSwitch_SameInputsDifferByNeighbourState()
    {
        RecipeResolver r = this.pipeline.Resolver;
        this.codex.Record(CodexKeys.Recipe(F + "Mud"), 1, 1);
        this.codex.Record(CodexKeys.Recipe(F + "Spirit"), 1, 1);
        var tray = new[] { S("AquaAqua"), S("Terra") };
        Assert.Equal(F + "Mud", r.Match(Ctx(App("Alembic"), "Cold"), tray, this.codex).Recipe!.Id);
        Assert.Equal(F + "Spirit", r.Match(Ctx(App("Alembic"), "Heated"), tray, this.codex).Recipe!.Id);
        Assert.Equal(MatchKind.None, r.Match(Ctx(App("Alembic"), null), tray, this.codex).Kind);
    }

    [Fact]
    public void CanExtend_AcceptsOnlyItemsTowardARunnableRecipe()
    {
        RecipeResolver r = this.pipeline.Resolver;
        MachineContext cold = Ctx(App("Alembic"), "Cold");
        Assert.Equal(StageRefusal.NotDiscovered, r.CanExtend(cold, Array.Empty<ItemStack>(), S("Terra"), this.codex).Refusal);
        this.codex.Record(CodexKeys.Recipe(F + "Mud"), 1, 1);
        Assert.True(r.CanExtend(cold, Array.Empty<ItemStack>(), S("Terra"), this.codex).Accepted);
        Assert.True(r.CanExtend(cold, new[] { S("Terra") }, S("AquaAqua"), this.codex).Accepted);
        Assert.Equal(StageRefusal.NoRecipe, r.CanExtend(cold, new[] { S("Terra") }, S("Terra"), this.codex).Refusal);
        Assert.Equal(StageRefusal.NoRecipe, r.CanExtend(cold, Array.Empty<ItemStack>(), S("Ember"), this.codex).Refusal);
        Assert.Equal(StageRefusal.TrayFull, r.CanExtend(cold, new[] { S("Terra"), S("AquaAqua") }, S("Terra"), this.codex).Refusal);
        Assert.Equal(StageRefusal.NoNeighbourState, r.CanExtend(Ctx(App("Alembic"), null), Array.Empty<ItemStack>(), S("Terra"), this.codex).Refusal);
    }

    [Fact]
    public void CanExtend_AutomatedLoadsOnlyTaskRecipes()
    {
        RecipeResolver r = this.pipeline.Resolver;
        ApparatusRow alembic = App("Alembic");
        Assert.Equal(StageRefusal.NoTask, r.CanExtend(Ctx(alembic, "Cold", LoadSource.Automate), Array.Empty<ItemStack>(), S("Terra"), this.codex).Refusal);
        Assert.Equal(StageRefusal.NotDiscovered, r.CanExtend(Ctx(alembic, "Cold", LoadSource.Automate, F + "Mud"), Array.Empty<ItemStack>(), S("Terra"), this.codex).Refusal);
        this.codex.Record(CodexKeys.Recipe(F + "Mud"), 1, 1);
        this.codex.Record(CodexKeys.Recipe(F + "Spirit"), 1, 1);
        Assert.True(r.CanExtend(Ctx(alembic, "Cold", LoadSource.Automate, F + "Mud"), Array.Empty<ItemStack>(), S("Terra"), this.codex).Accepted);
        Assert.Equal(StageRefusal.NoTask, r.CanExtend(Ctx(alembic, "Cold", LoadSource.Automate, F + "Spirit"), Array.Empty<ItemStack>(), S("Terra"), this.codex).Refusal);
        Assert.Equal(StageRefusal.NotAutomatable, r.CanExtend(Ctx(App("Table"), "Table", LoadSource.Automate, F + "IgnisTerra"), Array.Empty<ItemStack>(), S("Terra"), this.codex).Refusal);
    }

    [Fact]
    public void CanExtend_GatedMachineWaitsIdle()
    {
        RecipeResolver r = this.pipeline.Resolver;
        ApparatusRow retort = App("Retort");
        this.codex.Record(CodexKeys.Recipe(F + "Shade"), 1, 1);
        var tray = new[] { S("TerraTerra") };
        StageDecision dark = r.CanExtend(Ctx(retort, "Cold", queries: ("CharlesDR.ValleyOpus_DARKNESS", true)), tray, S("Mud"), this.codex);
        Assert.True(dark.Accepted);
        StageDecision light = r.CanExtend(Ctx(retort, "Cold", queries: ("CharlesDR.ValleyOpus_DARKNESS", false)), tray, S("Mud"), this.codex);
        Assert.Equal(StageRefusal.WaitingForConditions, light.Refusal);
        Assert.Equal(new[] { F + "Dark" }, light.FailedConditions);
    }

    [Fact]
    public void Bench_SuccessBlockedAndUndefined_ByZone()
    {
        RecipeResolver r = this.pipeline.Resolver;
        ApparatusRow bench = App("Table");
        ConditionSnapshot bare = Snap("Table");

        BenchOutcome success = r.AttemptAtBench(bench, bare, new[] { S("Aqua"), S("Ignis") }, 2, this.codex);
        Assert.Equal(BenchOutcomeKind.Success, success.Kind);
        Assert.Equal(SubstanceClass.Power, this.pipeline.Registry.Substances.Get(success.Recipe!.Row.Output.Id)!.Class); // revealed with a puff

        BenchOutcome doubled = r.AttemptAtBench(bench, bare, new[] { S("Ignis", count: 2) }, 2, this.codex);
        Assert.Equal(F + "IgnisIgnis", doubled.Recipe!.Id);

        // Terra + Aqua-Aqua is an Alembic recipe: the bare canvas names the missing equipment and consumes nothing...
        BenchOutcome blocked = r.AttemptAtBench(bench, bare, new[] { S("Terra"), S("AquaAqua") }, 2, this.codex);
        Assert.Equal(BenchOutcomeKind.Blocked, blocked.Kind);
        Assert.NotEmpty(blocked.MissingKinds);
        // ...and in the Alembic's zone it is made: cold dissolves, heated distils (doc 12 One recipe, many places).
        Assert.Equal(F + "Mud", r.AttemptAtBench(App("Alembic"), Snap("Cold"), new[] { S("Terra"), S("AquaAqua") }, 2, this.codex).Recipe!.Id);
        Assert.Equal(F + "Spirit", r.AttemptAtBench(App("Alembic"), Snap("Heated"), new[] { S("Terra"), S("AquaAqua") }, 2, this.codex).Recipe!.Id);

        BenchOutcome undefined = r.AttemptAtBench(bench, bare, new[] { S("Ember"), S("Puddle") }, 2, this.codex);
        Assert.Equal(BenchOutcomeKind.Undefined, undefined.Kind);
        Assert.Equal(r.AttemptAtBench(bench, bare, new[] { S("Puddle"), S("Ember") }, 2, this.codex).TriedSignature, undefined.TriedSignature);
        // The same pair in a zone is a separate try (doc 07 tried signatures).
        Assert.NotEqual(undefined.TriedSignature, r.AttemptAtBench(App("Alembic"), Snap("Cold"), new[] { S("Ember"), S("Puddle") }, 2, this.codex).TriedSignature);

        // Three tiles on a two-tile Bench aren't attemptable (doc 12 §3); with three-tile groups they are.
        Assert.Equal(BenchOutcomeKind.TooManyInputs, r.AttemptAtBench(bench, bare, new[] { S("Ignis"), S("Aqua"), S("Terra") }, 2, this.codex).Kind);
        Assert.Equal(BenchOutcomeKind.Success, r.AttemptAtBench(bench, bare, new[] { S("Ignis"), S("Aqua"), S("Terra") }, 3, this.codex).Kind);
    }

    [Fact]
    public void Secret_UnpickedCandidatesAreUndefined()
    {
        RecipeResolver r = this.pipeline.Resolver;
        ApparatusRow bench = App("Table");
        string picked = Assert.Single(this.codex.Data.SecretPicks[F + "Pool"]);
        var trays = new Dictionary<string, ItemStack[]>
        {
            [F + "SecretA"] = new[] { S("IgnisIgnis"), S("AquaAqua") },
            [F + "SecretB"] = new[] { S("IgnisIgnis"), S("TerraTerra") },
            [F + "SecretC"] = new[] { S("AquaAqua"), S("TerraTerra") },
        };
        foreach ((string id, ItemStack[] tray) in trays)
            Assert.Equal(id == picked ? BenchOutcomeKind.Success : BenchOutcomeKind.Undefined, r.AttemptAtBench(bench, Snap("Table"), tray, 2, this.codex).Kind);
    }

    [Fact]
    public void Conditions_BonusesAreCollected()
    {
        ConditionOutcome outcome = this.pipeline.Resolver.Conditions.Check(
            this.pipeline.Registry.Recipes.Get(F + "Spirit")!,
            new ConditionSnapshot { Neighbours = new[] { NeighbourFact.Of(2, -2, "flower_item") } });
        Assert.True(outcome.Runnable);
        Assert.Equal(1, outcome.BonusQualitySteps);
    }
}
