using System.Text.Json;
using System.Text.Json.Serialization;
using ValleyOpus.Engine.Model;
using ValleyOpus.Engine.Registry;
using ValleyOpus.Engine.Resolver;

namespace ValleyOpus.Engine.Blocks;

/// <summary>A tile, in a form that round-trips as JSON.</summary>
public sealed record TilePoint(int X, int Y)
{
    public (int X, int Y) Tuple => (this.X, this.Y);

    public static TilePoint Of((int X, int Y) tile) => new(tile.X, tile.Y);

    public override string ToString() => $"{this.X},{this.Y}";
}

/// <summary>One machine on a process and the recipe it gets as a task (doc 13 §6a).</summary>
public sealed class ProcessStep
{
    public int X { get; set; }
    public int Y { get; set; }

    /// <summary>A recipe ID, or <see cref="Ids.DecomposeRecipe"/> for a decomposer taking things apart.</summary>
    public string RecipeId { get; set; } = "";

    [JsonIgnore]
    public (int X, int Y) Tile => (this.X, this.Y);
}

/// <summary>
/// A process drawn on the Bench (doc 13 §7, doc 16 §6): from its input chests, through its machines in order, to the
/// chest it ends at. Stored in the location's <c>modData</c> as <see cref="ProcessBook"/>.
/// </summary>
public sealed class ProcessRecord
{
    public string Id { get; set; } = "";
    public List<TilePoint> From { get; set; } = new();
    public List<ProcessStep> Steps { get; set; } = new();
    public TilePoint? To { get; set; }

    public bool UsesMachine((int X, int Y) tile) => this.Steps.Any(s => s.Tile == tile);

    public bool UsesInputChest((int X, int Y) tile) => this.From.Any(f => f.Tuple == tile);

    public ProcessStep? StepAt((int X, int Y) tile) => this.Steps.FirstOrDefault(s => s.Tile == tile);

    public bool IsFirstStep((int X, int Y) tile) => this.Steps.Count > 0 && this.Steps[0].Tile == tile;

    public bool IsLastStep((int X, int Y) tile) => this.Steps.Count > 0 && this.Steps[^1].Tile == tile;
}

/// <summary>Why a process or one of its steps can't be saved or is broken now (doc 16 §6's red ✕ reasons).</summary>
public enum ProcessProblem
{
    None,

    /// <summary>It doesn't start at a chest.</summary>
    NoInputChest,

    /// <summary>It doesn't end at a chest.</summary>
    NoEndChest,

    /// <summary>It has no machine.</summary>
    NoSteps,

    /// <summary>A machine or chest on it isn't in the Bench's block any more.</summary>
    NotInBlock,

    /// <summary>A step's tile holds no machine now.</summary>
    MachineGone,

    /// <summary>The machine on a step can't run that recipe.</summary>
    CantRun,

    /// <summary>The recipe isn't known on this farm.</summary>
    NotDiscovered,

    /// <summary>A hand-made-only recipe can never be a task.</summary>
    HandMadeOnly,

    /// <summary>The step before makes nothing this step's recipe takes.</summary>
    NotFed,

    /// <summary>A machine on it is on another process.</summary>
    MachineOverlap,

    /// <summary>One of its input chests is another process's input chest.</summary>
    ChestOverlap,

    /// <summary>It ends at one of its own input chests.</summary>
    EndsAtOwnInput,

    /// <summary>The same machine appears twice.</summary>
    Repeats,
}

/// <summary>The result of checking a process: the first problem, the step it is on, and the other process involved.</summary>
public sealed record ProcessCheck(ProcessProblem Problem, int StepIndex = -1, string? OtherProcessId = null)
{
    public static readonly ProcessCheck Ok = new(ProcessProblem.None);

    public bool IsOk => this.Problem == ProcessProblem.None;
}

/// <summary>What a process check needs to know about the world, supplied by the game adapter (or a test).</summary>
public interface IProcessWorld
{
    /// <summary>The apparatus row of the machine on a tile, if it is ours.</summary>
    ApparatusRow? ApparatusAt((int X, int Y) tile);

    bool IsChestAt((int X, int Y) tile);

    /// <summary>Whether the tile is in the block the process is drawn for.</summary>
    bool InBlock((int X, int Y) tile);
}

/// <summary>Every process in one location, with the lookups Automate's patch and the tooltips need.</summary>
public sealed class ProcessBook
{
    public const string LocationKey = Ids.KeyPrefix + "Processes";

    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

    public List<ProcessRecord> Processes { get; set; } = new();

    public int NextId { get; set; } = 1;

    public static ProcessBook Read(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return new ProcessBook();
        try
        {
            return JsonSerializer.Deserialize<ProcessBook>(json, Json) ?? new ProcessBook();
        }
        catch (JsonException)
        {
            return new ProcessBook();
        }
    }

    public string Write() => JsonSerializer.Serialize(this, Json);

    public ProcessRecord? Get(string id) => this.Processes.FirstOrDefault(p => p.Id == id);

    public string NewId() => "P" + this.NextId++;

    /// <summary>The processes a machine is on.</summary>
    public IEnumerable<ProcessRecord> OnMachine((int X, int Y) tile) => this.Processes.Where(p => p.UsesMachine(tile));

    /// <summary>The tasks a machine has: each step it is on, with its process.</summary>
    public IEnumerable<(string RecipeId, string ProcessId)> TasksOf((int X, int Y) tile)
        => this.Processes.SelectMany(p => p.Steps.Where(s => s.Tile == tile).Select(s => (s.RecipeId, p.Id)));

    /// <summary>Whether a chest is any process's input chest.</summary>
    public bool IsInputChest((int X, int Y) tile) => this.Processes.Any(p => p.UsesInputChest(tile));

    /// <summary>The input chests a machine may take from, if it is some process's first step; null when it isn't.</summary>
    public IReadOnlyList<(int X, int Y)>? InputChestsFor((int X, int Y) machine)
    {
        List<(int X, int Y)> chests = this.Processes.Where(p => p.IsFirstStep(machine)).SelectMany(p => p.From.Select(f => f.Tuple)).Distinct().ToList();
        return chests.Count > 0 ? chests : null;
    }

    /// <summary>The chest a machine stores its output in, if it is some process's last step.</summary>
    public (int X, int Y)? EndChestFor((int X, int Y) machine)
        => this.Processes.FirstOrDefault(p => p.IsLastStep(machine) && p.To != null)?.To?.Tuple;

    /// <summary>
    /// Where a machine may store its output (doc 13 §7, patch 10): a process's last machine only in its end chest;
    /// any other machine anywhere but an input chest.
    /// </summary>
    public bool MayStoreIn((int X, int Y) machine, (int X, int Y) chest)
        => this.EndChestFor(machine) is (int X, int Y) end ? end == chest : !this.IsInputChest(chest);

    /// <summary>Removes one step's machine from a process, splitting nothing: the step stays, marked broken until changed.</summary>
    public bool Delete(string processId) => this.Processes.RemoveAll(p => p.Id == processId) > 0;
}

/// <summary>The rules a drawn process must follow (doc 13 §6a, §7; doc 16 §6).</summary>
public sealed class ProcessRules
{
    private readonly ContentRegistry registry;
    private readonly RecipeIndex index;
    private readonly IItemCatalog catalog;

    public ProcessRules(ContentRegistry registry, RecipeIndex index, IItemCatalog catalog)
    {
        this.registry = registry;
        this.index = index;
        this.catalog = catalog;
    }

    /// <summary>Whether an apparatus can run a recipe in any of its neighbour states (a task is a plan, so the arrangement may change).</summary>
    public bool CanRun(ApparatusRow apparatus, string recipeId)
    {
        if (recipeId == Ids.DecomposeRecipe)
            return apparatus.Decompose != null;
        CompiledRecipe? recipe = this.index.Get(recipeId);
        return recipe != null && apparatus.NeighbourStates.Any(s => recipe.RunsOn(apparatus, s.Id));
    }

    /// <summary>The recipes a machine can take as a task: known, not hand-made-only, runnable on it, and fed by the step before (if any).</summary>
    public IReadOnlyList<string> Choices(ApparatusRow apparatus, string? previousRecipe, IRecipeAvailability codex)
    {
        var list = new List<string>();
        if (apparatus.Decompose != null && previousRecipe is null)
            list.Add(Ids.DecomposeRecipe);
        foreach (CompiledRecipe recipe in this.index.All.OrderBy(r => r.Id, StringComparer.Ordinal))
        {
            if (recipe.Row.HandMadeOnly || !codex.IsDiscovered(recipe.Id) || codex.IsDisabledOnFarm(recipe.Id))
                continue;
            if (!this.CanRun(apparatus, recipe.Id))
                continue;
            if (previousRecipe != null && !this.Feeds(previousRecipe, recipe.Id))
                continue;
            list.Add(recipe.Id);
        }
        return list;
    }

    /// <summary>Whether what <paramref name="from"/> makes is an input of <paramref name="to"/>.</summary>
    public bool Feeds(string from, string to)
    {
        CompiledRecipe? next = this.index.Get(to);
        if (next is null)
            return false;
        foreach (ItemInfo made in this.Outputs(from))
            if (next.Specs.Any(s => s.Matches(made, 0)))
                return true;
        return false;
    }

    /// <summary>The items a task makes: a recipe's output, or every Prime for decomposition.</summary>
    public IEnumerable<ItemInfo> Outputs(string recipeId)
    {
        if (recipeId == Ids.DecomposeRecipe)
        {
            foreach (PrimeRow prime in this.registry.Primes.All)
                if (this.registry.ResolveItemId(prime.Id) is string id && this.Info(id) is ItemInfo info)
                    yield return info;
            if (this.registry.Settings.ResidueItem is string residue && this.Info(Ids.QualifyItem(residue)) is ItemInfo caput)
                yield return caput;
            yield break;
        }
        if (this.registry.Recipes.Get(recipeId) is RecipeRow row && this.registry.ResolveItemId(row.Output.Id) is string output && this.Info(output) is ItemInfo made)
            yield return made;
    }

    private ItemInfo? Info(string qualifiedId) => this.catalog.Get(qualifiedId) ?? ItemInfo.Create(qualifiedId, 0, 0);

    /// <summary>Checks a process against the world and the location's other processes.</summary>
    public ProcessCheck Check(ProcessRecord process, ProcessBook book, IProcessWorld world, IRecipeAvailability codex)
    {
        if (process.From.Count == 0)
            return new ProcessCheck(ProcessProblem.NoInputChest);
        if (process.Steps.Count == 0)
            return new ProcessCheck(ProcessProblem.NoSteps);
        if (process.To is null)
            return new ProcessCheck(ProcessProblem.NoEndChest);

        foreach (TilePoint chest in process.From)
        {
            if (!world.IsChestAt(chest.Tuple))
                return new ProcessCheck(ProcessProblem.NoInputChest);
            if (!world.InBlock(chest.Tuple))
                return new ProcessCheck(ProcessProblem.NotInBlock);
            if (book.Processes.FirstOrDefault(p => p.Id != process.Id && p.UsesInputChest(chest.Tuple)) is ProcessRecord other)
                return new ProcessCheck(ProcessProblem.ChestOverlap, -1, other.Id);
        }
        if (!world.IsChestAt(process.To.Tuple))
            return new ProcessCheck(ProcessProblem.NoEndChest);
        if (!world.InBlock(process.To.Tuple))
            return new ProcessCheck(ProcessProblem.NotInBlock);
        if (process.UsesInputChest(process.To.Tuple))
            return new ProcessCheck(ProcessProblem.EndsAtOwnInput);

        var seen = new HashSet<(int X, int Y)>();
        for (int i = 0; i < process.Steps.Count; i++)
        {
            ProcessStep step = process.Steps[i];
            if (!seen.Add(step.Tile))
                return new ProcessCheck(ProcessProblem.Repeats, i);
            if (world.ApparatusAt(step.Tile) is not ApparatusRow apparatus)
                return new ProcessCheck(ProcessProblem.MachineGone, i);
            if (!world.InBlock(step.Tile))
                return new ProcessCheck(ProcessProblem.NotInBlock, i);
            if (book.Processes.FirstOrDefault(p => p.Id != process.Id && p.UsesMachine(step.Tile)) is ProcessRecord other)
                return new ProcessCheck(ProcessProblem.MachineOverlap, i, other.Id);
            if (!this.CanRun(apparatus, step.RecipeId))
                return new ProcessCheck(ProcessProblem.CantRun, i);
            if (step.RecipeId != Ids.DecomposeRecipe)
            {
                RecipeRow? row = this.registry.Recipes.Get(step.RecipeId);
                if (row?.HandMadeOnly == true)
                    return new ProcessCheck(ProcessProblem.HandMadeOnly, i);
                if (!codex.IsDiscovered(step.RecipeId))
                    return new ProcessCheck(ProcessProblem.NotDiscovered, i);
            }
            else if (i > 0)
                return new ProcessCheck(ProcessProblem.NotFed, i); // taking apart only starts a process
            if (i > 0 && !this.Feeds(process.Steps[i - 1].RecipeId, step.RecipeId))
                return new ProcessCheck(ProcessProblem.NotFed, i);
        }
        return ProcessCheck.Ok;
    }
}
