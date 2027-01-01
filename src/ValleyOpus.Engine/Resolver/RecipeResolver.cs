using ValleyOpus.Engine.Conditions;
using ValleyOpus.Engine.Model;
using ValleyOpus.Engine.Registry;

namespace ValleyOpus.Engine.Resolver;

/// <summary>Who is putting an item into a machine. Hand and the Satchel picker are manual; Automate is automated.</summary>
public enum LoadSource { Hand, Picker, Automate }

/// <summary>What the farm's codex says about a recipe (implemented by <see cref="Codex.FarmCodex"/>).</summary>
public interface IRecipeAvailability
{
    bool IsDiscovered(string recipeId);

    /// <summary>Disabled on this farm: an unpicked secret candidate (doc 12 §11).</summary>
    bool IsDisabledOnFarm(string recipeId);
}

/// <summary>The machine a staging or match call is about.</summary>
/// <param name="Apparatus">The apparatus row.</param>
/// <param name="Snapshot">The condition snapshot, including the neighbour state.</param>
/// <param name="Source">Who is loading.</param>
/// <param name="Tasks">The machine's task recipes; Automate only ever loads these (doc 13 §6a).</param>
/// <param name="Capacity">The tray capacity if it differs from the row (the Bench's group size, doc 12 §3).</param>
public sealed record MachineContext(ApparatusRow Apparatus, ConditionSnapshot Snapshot, LoadSource Source, IReadOnlySet<string>? Tasks = null, int? Capacity = null)
{
    /// <summary>The Lab's speed: a time multiplier (0.9 = 10% faster, doc 18 §1).</summary>
    public double SpeedMultiplier { get; init; } = 1;

    /// <summary>Quality steps from the Lab, rolled once at load (doc 18 §1).</summary>
    public int ExtraQualitySteps { get; init; }

    public bool Automated => this.Source == LoadSource.Automate;

    public bool HasTask(string recipeId) => this.Tasks?.Contains(recipeId) == true;
    public string? State => this.Snapshot.NeighbourState;
    public int TrayCapacity => this.Capacity ?? this.Apparatus.TrayCapacity;
}

/// <summary>Why a machine refused an item; each maps to one reason line in the UI (doc 16 §2).</summary>
public enum StageRefusal
{
    None,
    TrayFull,
    NoNeighbourState,
    NoRecipe,
    HandMadeOnly,
    NotDiscovered,
    NotAutomatable,

    /// <summary>Automate offered something to a machine with no task (doc 13 §6a).</summary>
    NoTask,
    WaitingForConditions,

    /// <summary>The machine is running or holds an output.</summary>
    Busy,

    /// <summary>The fuel slot is empty (the Calcinator burns Coal).</summary>
    NoFuel,

    /// <summary>The fuel slot is full.</summary>
    FuelFull,

    /// <summary>The process state is already set (an Athanor is kindled once).</summary>
    AlreadyDone,

    /// <summary>The item can't be decomposed and starts no recipe here.</summary>
    NotDecomposable,
}

public sealed record StageDecision(StageRefusal Refusal, IReadOnlyList<string> FailedConditions)
{
    public static readonly StageDecision Accept = new(StageRefusal.None, Array.Empty<string>());

    public bool Accepted => this.Refusal == StageRefusal.None;

    public static StageDecision Refuse(StageRefusal why, IReadOnlyList<string>? failed = null) => new(why, failed ?? Array.Empty<string>());
}

public enum MatchKind { None, Matched, Ambiguous }

/// <summary>The exact match for a full tray. Machines only ever match discovered recipes (doc 12 §3).</summary>
public sealed record MatchResult(MatchKind Kind, CompiledRecipe? Recipe, ConditionOutcome? Conditions)
{
    public static readonly MatchResult NoMatch = new(MatchKind.None, null, null);
}

public enum BenchOutcomeKind
{
    /// <summary>A defined recipe for that zone whose Required conditions hold (doc 07 outcome 1).</summary>
    Success,

    /// <summary>A hand-made-only recipe: learned, nothing consumed (doc 12 §3).</summary>
    HandMade,

    /// <summary>A defined recipe that can't be made in that zone, or whose conditions fail: nothing is consumed (outcome 2).</summary>
    Blocked,

    /// <summary>No defined recipe: residue, a little XP and a <c>tried:</c> key (outcome 3).</summary>
    Undefined,

    /// <summary>More tiles than the Bench's group size.</summary>
    TooManyInputs,
}

/// <param name="Kind">The outcome.</param>
/// <param name="Recipe">The recipe found, for success, hand-made and blocked.</param>
/// <param name="Conditions">The condition check, when one ran.</param>
/// <param name="TriedSignature">The inputs plus the zone, for the <c>tried:</c> key (doc 07).</param>
/// <param name="MissingKinds">For a blocked attempt, the apparatus kinds or IDs that could make it (the reason line).</param>
/// <param name="Crowded">A group of three holding a defined pair ("Something here is feeling crowded").</param>
public sealed record BenchOutcome(BenchOutcomeKind Kind, CompiledRecipe? Recipe, ConditionOutcome? Conditions, string TriedSignature, IReadOnlyList<string> MissingKinds, bool Crowded = false);

/// <summary>
/// The one resolver (doc 09 §5a, doc 12 §3, doc 13 §6): every loader asks it whether an item extends a tray, and
/// every machine asks it for the single recipe a full tray makes. It never ranks candidates.
/// </summary>
public sealed class RecipeResolver
{
    private readonly RecipeIndex index;
    private readonly ConditionEvaluator conditions;

    public RecipeResolver(ContentRegistry registry, RecipeIndex index)
    {
        this.Registry = registry;
        this.index = index;
        this.conditions = new ConditionEvaluator(registry);
    }

    public ContentRegistry Registry { get; }

    public RecipeIndex Index => this.index;

    public ConditionEvaluator Conditions => this.conditions;

    /// <summary>Can this item go into this machine's tray now? (doc 13 §6.1)</summary>
    public StageDecision CanExtend(MachineContext context, IReadOnlyList<ItemStack> tray, ItemStack item, IRecipeAvailability codex)
    {
        ApparatusRow apparatus = context.Apparatus;
        if (tray.Sum(t => t.Count) + item.Count > context.TrayCapacity)
            return StageDecision.Refuse(StageRefusal.TrayFull);

        if (apparatus.Kind == ApparatusKinds.Bench)
            return StageDecision.Refuse(StageRefusal.NotAutomatable); // the Bench is a menu, never a machine (doc 13 §2)

        if (context.Automated)
        {
            if (apparatus.Automation == AutomationMode.None)
                return StageDecision.Refuse(StageRefusal.NotAutomatable);
            if (context.Tasks is not { Count: > 0 })
                return StageDecision.Refuse(StageRefusal.NoTask); // no task, no automation (doc 13 §6a)
        }

        if (context.State is null)
            return StageDecision.Refuse(StageRefusal.NoNeighbourState);

        var withItem = tray.Append(item).ToList();
        List<CompiledRecipe> fits = this.index.Using(item.Item)
            .Where(r => r.RunsOn(apparatus, context.State) && !codex.IsDisabledOnFarm(r.Id))
            .Where(r => InputMatcher.CanStillComplete(r.Specs, withItem))
            .ToList();
        if (fits.Count == 0)
            return StageDecision.Refuse(StageRefusal.NoRecipe);

        // Machines only ever run what the farm knows, by hand or from Automate (doc 07: discovery gates automation).
        fits = fits.Where(r => !r.Row.HandMadeOnly).ToList();
        if (fits.Count == 0)
            return StageDecision.Refuse(StageRefusal.HandMadeOnly);
        fits = fits.Where(r => codex.IsDiscovered(r.Id)).ToList();
        if (fits.Count == 0)
            return StageDecision.Refuse(StageRefusal.NotDiscovered);
        if (context.Automated)
        {
            fits = fits.Where(r => context.HasTask(r.Id)).ToList();
            if (fits.Count == 0)
                return StageDecision.Refuse(StageRefusal.NoTask);
        }

        // Auto-trigger machines check Required conditions when loading, so a gated machine waits idle (doc 12 §4);
        // hand-triggered rituals check them at trigger time instead.
        if (apparatus.Trigger == TriggerMode.Auto)
        {
            IReadOnlyList<string>? failed = null;
            fits = fits.Where(r =>
            {
                ConditionOutcome outcome = this.conditions.Check(r.Row, context.Snapshot);
                failed ??= outcome.Runnable ? null : outcome.FailedRequired;
                return outcome.Runnable;
            }).ToList();
            if (fits.Count == 0)
                return StageDecision.Refuse(StageRefusal.WaitingForConditions, failed);
        }

        return StageDecision.Accept;
    }

    /// <summary>The single recipe a full tray makes on this machine, if any.</summary>
    public MatchResult Match(MachineContext context, IReadOnlyList<ItemStack> tray, IRecipeAvailability codex)
    {
        if (tray.Count == 0 || context.State is null)
            return MatchResult.NoMatch;

        var survivors = new List<(CompiledRecipe Recipe, ConditionOutcome Outcome)>();
        foreach (CompiledRecipe recipe in this.index.Using(tray[0].Item))
        {
            if (!recipe.RunsOn(context.Apparatus, context.State) || codex.IsDisabledOnFarm(recipe.Id))
                continue;
            if (!InputMatcher.MatchesExactly(recipe.Specs, tray))
                continue;
            if (recipe.Row.HandMadeOnly || !codex.IsDiscovered(recipe.Id) || (context.Automated && !context.HasTask(recipe.Id)))
                continue;
            ConditionOutcome outcome = this.conditions.Check(recipe.Row, context.Snapshot);
            if (!outcome.Runnable)
                continue;
            survivors.Add((recipe, outcome));
        }

        if (survivors.Count == 0)
            return MatchResult.NoMatch;
        if (survivors.Count > 1)
            return new MatchResult(MatchKind.Ambiguous, null, null); // the validator should make this impossible

        (CompiledRecipe match, ConditionOutcome conditions) = survivors[0];
        return new MatchResult(MatchKind.Matched, match, conditions);
    }

    /// <summary>
    /// An attempt at the Bench (doc 07, doc 12 §3): the tiles in one zone, the bare canvas (the Bench's own row and
    /// state) or an equipment icon's zone (that apparatus in the neighbour state the icon shows). The only time the
    /// resolver considers an undiscovered recipe.
    /// </summary>
    /// <param name="zone">The zone's apparatus: the Bench for the bare canvas, or the equipment's row.</param>
    /// <param name="snapshot">The Bench's conditions, with the zone's neighbour state.</param>
    /// <param name="groupSize">The Bench's group size (2, then 3).</param>
    public BenchOutcome AttemptAtBench(ApparatusRow zone, ConditionSnapshot snapshot, IReadOnlyList<ItemStack> tiles, int groupSize, IRecipeAvailability codex)
    {
        string signature = Codex.CodexKeys.TriedSignature(tiles.SelectMany(t => Enumerable.Repeat(t.Item.QualifiedId, t.Count)), ZoneOf(zone, snapshot.NeighbourState));
        if (tiles.Sum(t => t.Count) > groupSize)
            return new BenchOutcome(BenchOutcomeKind.TooManyInputs, null, null, signature, Array.Empty<string>());
        if (tiles.Count == 0)
            return new BenchOutcome(BenchOutcomeKind.Undefined, null, null, signature, Array.Empty<string>());

        List<CompiledRecipe> defined = this.index.Using(tiles[0].Item)
            .Where(r => !codex.IsDisabledOnFarm(r.Id) && InputMatcher.MatchesExactly(r.Specs, tiles) && !IsRitual(r))
            .ToList();

        List<CompiledRecipe> here = defined
            .Where(r => r.Row.Discovery.BenchAttemptable && r.RunsOn(zone, snapshot.NeighbourState))
            .ToList();
        if (here.Count == 1)
        {
            CompiledRecipe recipe = here[0];
            ConditionOutcome outcome = this.conditions.Check(recipe.Row, snapshot);
            if (!outcome.Runnable)
                return new BenchOutcome(BenchOutcomeKind.Blocked, recipe, outcome, signature, Array.Empty<string>());
            return new BenchOutcome(recipe.Row.HandMadeOnly ? BenchOutcomeKind.HandMade : BenchOutcomeKind.Success, recipe, outcome, signature, Array.Empty<string>());
        }

        if (defined.Count > 0)
        {
            CompiledRecipe recipe = defined[0];
            var kinds = recipe.Row.ApparatusIds.Concat(recipe.Row.ApparatusKinds)
                .Where(k => k != zone.Id && k != zone.Kind && k != ApparatusKinds.Bench && this.Registry.Apparatus.Get(k)?.Kind != ApparatusKinds.Bench)
                .Distinct()
                .ToList();
            return new BenchOutcome(BenchOutcomeKind.Blocked, recipe, null, signature, kinds);
        }

        bool crowded = tiles.Sum(t => t.Count) >= 3 && this.ContainsDefinedPair(tiles, codex);
        return new BenchOutcome(BenchOutcomeKind.Undefined, null, null, signature, Array.Empty<string>(), crowded);
    }

    /// <summary>
    /// The stir cue (doc 16 §3): whether a tile has an undiscovered Bench recipe in this zone, so the zone's icon
    /// stirs when the tile is on the canvas. It never says which recipe or which partner.
    /// </summary>
    public bool Stirs(ApparatusRow zone, string? state, ItemInfo tile, IRecipeAvailability codex)
        => this.index.Using(tile).Any(r => r.Row.Discovery.BenchAttemptable && !IsRitual(r) && !codex.IsDisabledOnFarm(r.Id)
            && !codex.IsDiscovered(r.Id) && r.RunsOn(zone, state));

    /// <summary>The zone part of a tried signature: empty for the bare canvas, else the apparatus and its state.</summary>
    public static string? ZoneOf(ApparatusRow zone, string? state)
        => zone.Kind == ApparatusKinds.Bench ? null : zone.Id + ":" + (state ?? "");

    /// <summary>Rituals are learned at level-ups, never tried at the Bench (doc 07).</summary>
    private bool IsRitual(CompiledRecipe recipe)
        => recipe.Row.ApparatusKinds.Any(k => k is ApparatusKinds.RitualAltar or ApparatusKinds.RitualCircle)
            && !recipe.Row.ApparatusKinds.Contains(ApparatusKinds.Bench)
            && !recipe.Row.ApparatusIds.Any(id => this.Registry.Apparatus.Get(id)?.Kind == ApparatusKinds.Bench);

    private bool ContainsDefinedPair(IReadOnlyList<ItemStack> tiles, IRecipeAvailability codex)
    {
        List<ItemStack> flat = tiles.SelectMany(t => Enumerable.Repeat(t with { Count = 1 }, t.Count)).ToList();
        for (int i = 0; i < flat.Count; i++)
            for (int j = i + 1; j < flat.Count; j++)
            {
                var pair = new List<ItemStack> { flat[i], flat[j] };
                if (this.index.Using(flat[i].Item).Any(r => !codex.IsDisabledOnFarm(r.Id) && InputMatcher.MatchesExactly(r.Specs, pair)))
                    return true;
            }
        return false;
    }
}
