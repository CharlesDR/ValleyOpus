using ValleyOpus.Engine;
using ValleyOpus.Engine.Blocks;
using ValleyOpus.Engine.Codex;
using ValleyOpus.Engine.Model;
using ValleyOpus.Engine.Packs;
using ValleyOpus.Engine.Products;
using static ValleyOpus.Tests.TestData;

namespace ValleyOpus.Tests;

/// <summary>Blocks, power by block, processes and the Infuse tab (doc 13 §5, §6a, §7; doc 15 §2a; doc 16 §3a, §6).</summary>
public class BlockTests
{
    private const string P = Ids.RowPrefix;

    private static Func<(int X, int Y), BlockTile> Grid(Dictionary<(int, int), BlockTile> tiles)
        => t => tiles.TryGetValue(t, out BlockTile k) ? k : BlockTile.None;

    [Fact]
    public void BlockFinder_JoinsTouchingTilesDiagonalsAndConnectors()
    {
        var tiles = new Dictionary<(int, int), BlockTile>
        {
            [(0, 0)] = BlockTile.Bench,
            [(1, 1)] = BlockTile.Machine,     // diagonal: joins
            [(2, 1)] = BlockTile.Chest,
            [(3, 1)] = BlockTile.Connector,   // an Automate path carries the block on...
            [(4, 1)] = BlockTile.Connector,
            [(5, 2)] = BlockTile.Machine,     // ...to here
            [(9, 9)] = BlockTile.Chest,       // far away (a Junimo chest's link never counts)
        };
        Block block = BlockFinder.Find((0, 0), Grid(tiles));
        Assert.Equal(new[] { (1, 1), (5, 2) }, block.Machines);
        Assert.Equal(new[] { (2, 1) }, block.Chests);
        Assert.Equal(new[] { (0, 0) }, block.Benches);
        Assert.False(block.Contains((9, 9)));
        Assert.True(block.Contains((3, 1))); // connectors are walked, not members
        Assert.Empty(BlockFinder.Find((7, 7), Grid(tiles)).Walked);
    }

    [Fact]
    public void Power_ReachesTheWholeBlockNearestFirst_UpToMaxConsumers()
    {
        // A kindled Athanor at (0,0) with MaxConsumers 2 and three Alembics at 1, 2 and 3 steps.
        var tiles = new HashSet<(int X, int Y)> { (0, 0), (1, 0), (2, 0), (3, 0) };
        var heat = new PowerSource((0, 0), "Heat", 2);
        var wants = new HashSet<string> { "Heat" };
        var consumers = new[] { new PowerConsumer((3, 0), wants), new PowerConsumer((1, 0), wants), new PowerConsumer((2, 0), wants) };
        PowerAssignment result = PowerNetwork.Assign(tiles, new[] { heat }, consumers);
        Assert.Equal(new[] { (1, 0), (2, 0) }, result.Feeds[(0, 0)]);
        Assert.True(result.CutOff.ContainsKey((3, 0))); // unpowered, and says so on hover
    }

    [Fact]
    public void Power_TheNearerSourceWins_TiesByTile_AndMachinesNeverCross()
    {
        // D45: a machine two kinds of source could reach takes the nearer one; ties go to the top-left source.
        var tiles = new HashSet<(int X, int Y)> { (0, 0), (1, 0), (2, 0), (3, 0), (4, 0) };
        var vapor = new PowerSource((0, 0), "Vapor", 4);
        var fulgur = new PowerSource((4, 0), "Fulgur", 4);
        var both = new HashSet<string> { "Vapor", "Fulgur" };
        var consumers = new[] { new PowerConsumer((1, 0), both), new PowerConsumer((2, 0), both), new PowerConsumer((3, 0), both) };
        PowerAssignment result = PowerNetwork.Assign(tiles, new[] { vapor, fulgur }, consumers);
        Assert.Equal(vapor, result.FedBy[(1, 0)]);
        Assert.Equal(vapor, result.FedBy[(2, 0)]); // a tie: (0,0) is left of (4,0)
        Assert.Equal(fulgur, result.FedBy[(3, 0)]);
        Assert.Equal(3, result.FedBy.Count);
    }

    private sealed class World : IProcessWorld
    {
        public Dictionary<(int, int), ApparatusRow> Machines { get; } = new();
        public HashSet<(int, int)> Chests { get; } = new();

        public ApparatusRow? ApparatusAt((int X, int Y) tile) => this.Machines.TryGetValue(tile, out ApparatusRow? a) ? a : null;

        public bool IsChestAt((int X, int Y) tile) => this.Chests.Contains(tile);

        public bool InBlock((int X, int Y) tile) => true;
    }

    private static (ContentPipeline Pipeline, ProcessRules Rules, FarmCodex Codex) BasePack()
    {
        PackReadResult read = ContentPackReader.Read(TestData.BasePack);
        var catalog = new ItemCatalog(read.Items.All.Concat(VanillaLike));
        ContentPipeline pipeline = ContentPipeline.Build(read.Registries, catalog, catalogIsComplete: false);
        var codex = new FarmCodex();
        return (pipeline, new ProcessRules(pipeline.Registry, pipeline.Index, catalog), codex);
    }

    [Fact]
    public void Process_ChestDecomposeSaxumChest_IsValid_AndTasksFollow()
    {
        (ContentPipeline pipeline, ProcessRules rules, FarmCodex codex) = BasePack();
        var world = new World();
        world.Machines[(1, 0)] = pipeline.Registry.Apparatus.Get(P + "Athanor")!;
        world.Machines[(2, 0)] = pipeline.Registry.Apparatus.Get(P + "Retort")!;
        world.Chests.Add((0, 0));
        world.Chests.Add((3, 0));
        var book = new ProcessBook();
        var process = new ProcessRecord
        {
            Id = book.NewId(),
            From = { new TilePoint(0, 0) },
            Steps = { new ProcessStep { X = 1, Y = 0, RecipeId = Ids.DecomposeRecipe }, new ProcessStep { X = 2, Y = 0, RecipeId = P + "Saxum" } },
            To = new TilePoint(3, 0),
        };

        // Saxum isn't known yet: a task is always a known recipe (doc 07).
        Assert.Equal(ProcessProblem.NotDiscovered, rules.Check(process, book, world, codex).Problem);
        codex.Record(CodexKeys.Recipe(P + "Saxum"), 1, 1);
        Assert.True(rules.Check(process, book, world, codex).IsOk);
        Assert.Contains(P + "Saxum", rules.Choices(world.Machines[(2, 0)], Ids.DecomposeRecipe, codex));
        Assert.Contains(Ids.DecomposeRecipe, rules.Choices(world.Machines[(1, 0)], null, codex));

        book.Processes.Add(process);
        Assert.Equal(new[] { (Ids.DecomposeRecipe, process.Id) }, book.TasksOf((1, 0)));
        Assert.Equal(new[] { (0, 0) }, book.InputChestsFor((1, 0)));
        Assert.Null(book.InputChestsFor((2, 0)));  // only a first step takes from input chests
        Assert.Equal((3, 0), book.EndChestFor((2, 0)));
        Assert.False(book.MayStoreIn((1, 0), (0, 0))); // nothing goes into an input chest...
        Assert.True(book.MayStoreIn((2, 0), (3, 0)));
        Assert.False(book.MayStoreIn((2, 0), (4, 4))); // a last step stores only in its end chest
        Assert.True(book.MayStoreIn((1, 0), (4, 4)));  // a middle step stores anywhere but an input chest

        // ...except from a process that ends there, which is how processes chain.
        var chained = new ProcessRecord { Id = book.NewId(), From = { new TilePoint(3, 0) }, Steps = { new ProcessStep { X = 5, Y = 0, RecipeId = P + "Saxum" } }, To = new TilePoint(6, 0) };
        world.Machines[(5, 0)] = pipeline.Registry.Apparatus.Get(P + "Retort")!;
        world.Chests.Add((6, 0));
        Assert.True(rules.Check(chained, book, world, codex).IsOk);
        book.Processes.Add(chained);
        Assert.True(book.MayStoreIn((2, 0), (3, 0)));

        Assert.Equal(book.Write(), ProcessBook.Read(book.Write()).Write());
    }

    [Fact]
    public void Process_NoOverlap_NoHandMade_AndEachStepFeedsTheNext()
    {
        (ContentPipeline pipeline, ProcessRules rules, FarmCodex codex) = BasePack();
        foreach (RecipeRow r in pipeline.Registry.Recipes.All)
            codex.Record(CodexKeys.Recipe(r.Id), 1, 1);
        var world = new World();
        world.Machines[(1, 0)] = pipeline.Registry.Apparatus.Get(P + "Retort")!;
        world.Machines[(2, 0)] = pipeline.Registry.Apparatus.Get(P + "Athanor")!;
        world.Chests.UnionWith(new[] { (0, 0), (3, 0), (4, 0) });
        var book = new ProcessBook();
        book.Processes.Add(new ProcessRecord { Id = "P1", From = { new TilePoint(0, 0) }, Steps = { new ProcessStep { X = 1, Y = 0, RecipeId = P + "Saxum" } }, To = new TilePoint(3, 0) });

        var sameMachine = new ProcessRecord { Id = "P2", From = { new TilePoint(4, 0) }, Steps = { new ProcessStep { X = 1, Y = 0, RecipeId = P + "SalFixum" } }, To = new TilePoint(3, 0) };
        Assert.Equal(ProcessProblem.MachineOverlap, rules.Check(sameMachine, book, world, codex).Problem);
        var sameInput = new ProcessRecord { Id = "P3", From = { new TilePoint(0, 0) }, Steps = { new ProcessStep { X = 2, Y = 0, RecipeId = P + "Calx" } }, To = new TilePoint(4, 0) };
        Assert.Equal(ProcessProblem.ChestOverlap, rules.Check(sameInput, book, world, codex).Problem);

        // Saxum feeds nothing on the Athanor, so Saxum then Calx is refused; decomposing can only start a process.
        var unfed = new ProcessRecord { Id = "P4", From = { new TilePoint(4, 0) }, Steps = { new ProcessStep { X = 5, Y = 0, RecipeId = P + "Saxum" }, new ProcessStep { X = 2, Y = 0, RecipeId = P + "Calx" } }, To = new TilePoint(3, 0) };
        world.Machines[(5, 0)] = pipeline.Registry.Apparatus.Get(P + "Retort")!;
        Assert.Equal(ProcessProblem.NotFed, rules.Check(unfed, book, world, codex).Problem);
        // Pulvis (Athanor) feeds Vitrum (Athanor): a two-step line on two Athanors.
        world.Machines[(6, 0)] = pipeline.Registry.Apparatus.Get(P + "Athanor")!;
        var line = new ProcessRecord { Id = "P5", From = { new TilePoint(4, 0) }, Steps = { new ProcessStep { X = 2, Y = 0, RecipeId = P + "Pulvis" }, new ProcessStep { X = 6, Y = 0, RecipeId = P + "Vitrum" } }, To = new TilePoint(3, 0) };
        Assert.True(rules.Check(line, book, world, codex).IsOk);
        Assert.Equal(ProcessProblem.EndsAtOwnInput, rules.Check(new ProcessRecord { Id = "P6", From = { new TilePoint(4, 0) }, Steps = { new ProcessStep { X = 2, Y = 0, RecipeId = P + "Pulvis" } }, To = new TilePoint(4, 0) }, book, world, codex).Problem);

        // A machine that left the block, or was picked up, breaks its step.
        world.Machines.Remove((1, 0));
        Assert.Equal(ProcessProblem.MachineGone, rules.Check(book.Get("P1")!, book, world, codex).Problem);
    }

    [Fact]
    public void Infuse_TheContainerSetsTheForm()
    {
        (ContentPipeline pipeline, _, FarmCodex codex) = BasePack();
        var infusion = new Infusion(pipeline.Registry);
        string vigor = "(O)" + P + "Vigor", calx = "(O)" + P + "Calx";
        string flask = "(O)" + P + "EmptyElixirFlask", vial = "(O)" + P + "EmptyPotionVial", ampule = "(O)" + P + "EmptyCoatingAmpule";

        // A vial is known once its Element's item: key is set (doc 15 §2a).
        Assert.Equal(InfuseProblem.NotKnown, infusion.Plan(vigor, 5, flask, 5, codex.Has).Problem);
        codex.Record(CodexKeys.Item(vigor), 1, 1);

        InfusePlan plan = infusion.Plan(vigor, 5, flask, 5, codex.Has);
        Assert.True(plan.Ready);
        Assert.Equal(5, plan.Count);
        Assert.Equal("(O)" + P + "VigorElixir", plan.Vial!.Vial);

        // The same Element in another container makes that container's form (doc 15a: Vigor has a potion and an elixir).
        InfusePlan potion = infusion.Plan(vigor, 5, vial, 5, codex.Has);
        Assert.True(potion.Ready);
        Assert.Equal("(O)" + P + "VigorPotion", potion.Vial!.Vial);
        Assert.Equal(VialForms.Potion, potion.Vial.Form);
        Assert.Equal(InfuseProblem.NoVialForm, infusion.Plan(vigor, 5, ampule, 5, codex.Has).Problem);
        Assert.Equal(2, infusion.VialsFor(vigor).Count);

        InfusePlan shortOf = infusion.Plan(vigor, 3, flask, 5, codex.Has);
        Assert.Equal(InfuseProblem.Short, shortOf.Problem);
        Assert.Equal(2, shortOf.Short); // "Needs 2 more Vigor", and it waits
        Assert.True(shortOf.Stays);

        codex.Record(CodexKeys.Item(calx), 1, 1);
        Assert.Equal(InfuseProblem.NoVialForm, infusion.Plan(calx, 5, vial, 5, codex.Has).Problem);
        Assert.Equal("(O)" + P + "CalxCoating", infusion.Plan(calx, 5, ampule, 5, codex.Has).Vial!.Vial);
        Assert.Equal(InfuseProblem.NotInfusable, infusion.Plan(calx, 5, "(O)390", 5, codex.Has).Problem);
    }
}
