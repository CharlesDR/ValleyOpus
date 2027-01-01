using System.Text.Json;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;
using ValleyOpus.Engine.Blocks;
using ValleyOpus.Engine.Model;
using ValleyOpus.Framework;
using ValleyOpus.Machines;
using SObject = StardewValley.Object;

namespace ValleyOpus.Blocks;

/// <summary>
/// The <c>Blocks</c> module (doc 13 §5, §7 and technical §8): finds each Bench's block the way Automate joins a
/// machine group (touching tiles, diagonals included, and Automate's connector paths), works out who power and heat
/// feed, and keeps each location's drawn processes. Results are cached per location and dropped when an object,
/// floor or chest in it changes.
/// </summary>
internal sealed class BlockService
{
    private readonly IModHelper helper;
    private readonly SmapiLog log;
    private readonly Dictionary<string, LocationCache> caches = new(StringComparer.Ordinal);
    private HashSet<string>? connectors;

    public BlockService(IModHelper helper, SmapiLog log)
    {
        this.helper = helper;
        this.log = log;
        helper.Events.World.ObjectListChanged += (_, e) =>
        {
            this.Invalidate(e.Location);
            foreach (KeyValuePair<Vector2, SObject> removed in e.Removed)
                if (ModServices.Content?.ApparatusOf(removed.Value) != null)
                    ClearTasks(removed.Value);
        };
        helper.Events.World.TerrainFeatureListChanged += (_, e) => this.Invalidate(e.Location);
        helper.Events.World.FurnitureListChanged += (_, e) => this.Invalidate(e.Location);
        helper.Events.GameLoop.DayStarted += (_, _) => this.caches.Clear();
        helper.Events.GameLoop.ReturnedToTitle += (_, _) => this.caches.Clear();
        helper.Events.GameLoop.SaveLoaded += (_, _) => this.connectors = null;
    }

    private sealed class LocationCache
    {
        public Dictionary<(int X, int Y), Block> Blocks { get; } = new();
        public Dictionary<(int X, int Y), PowerAssignment> Power { get; } = new();
        public string? ProcessJson { get; set; }
        public ProcessBook Processes { get; set; } = new();
    }

    private LocationCache Cache(GameLocation location)
    {
        string key = location.NameOrUniqueName;
        if (!this.caches.TryGetValue(key, out LocationCache? cache))
            this.caches[key] = cache = new LocationCache();
        return cache;
    }

    /// <summary>Drops a location's cached blocks and power (an object, floor or kindling changed).</summary>
    public void Invalidate(GameLocation? location)
    {
        if (location is null)
            return;
        LocationCache cache = this.Cache(location);
        cache.Blocks.Clear();
        cache.Power.Clear();
    }

    // ── What stands on a tile ──────────────────────────────────────────────────

    /// <summary>Automate's connector names (its <c>ConnectorNames</c> setting), read once per save.</summary>
    private HashSet<string> Connectors => this.connectors ??= this.ReadConnectors();

    private HashSet<string> ReadConnectors()
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            IModInfo? automate = this.helper.ModRegistry.Get(AutomateIds.ModId);
            string? folder = automate?.GetType().GetProperty("DirectoryPath")?.GetValue(automate) as string;
            string? file = folder is null ? null : Path.Combine(folder, "config.json");
            if (file is null || !File.Exists(file))
                return names;
            using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(file), new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
            foreach (JsonProperty property in doc.RootElement.EnumerateObject())
                if (property.Name.Equals("ConnectorNames", StringComparison.OrdinalIgnoreCase) && property.Value.ValueKind == JsonValueKind.Array)
                    foreach (JsonElement name in property.Value.EnumerateArray())
                        if (name.GetString() is string s && !string.IsNullOrWhiteSpace(s))
                            names.Add(s.Trim());
            this.log.Trace($"Automate connectors: {(names.Count == 0 ? "none" : string.Join(", ", names))}.");
        }
        catch (Exception ex)
        {
            this.log.Warn($"Couldn't read Automate's connector settings; blocks join by touching only. {ex.Message}");
        }
        return names;
    }

    /// <summary>What a tile holds, the way Automate would group it.</summary>
    public BlockTile KindAt(GameLocation location, (int X, int Y) tile)
    {
        var vector = new Vector2(tile.X, tile.Y);
        if (location.objects.TryGetValue(vector, out SObject? obj))
        {
            if (ModServices.Content.ApparatusOf(obj) is ApparatusRow row)
                return row.Kind == ApparatusKinds.Bench ? BlockTile.Bench : BlockTile.Machine;
            if (obj is Chest chest && chest.playerChest.Value)
                return BlockTile.Chest;
            if (this.Connectors.Count > 0 && (this.Connectors.Contains(obj.QualifiedItemId) || this.Connectors.Contains(obj.Name)))
                return BlockTile.Connector;
            if (obj.bigCraftable.Value && obj.GetMachineData() != null)
                return BlockTile.Machine;
        }
        if (this.Connectors.Count > 0 && location.terrainFeatures.TryGetValue(vector, out TerrainFeature? feature) && feature is Flooring floor
            && floor.GetData()?.ItemId is string floorItem && ItemRegistry.GetData(floorItem) is { } data
            && (this.Connectors.Contains(data.QualifiedItemId) || this.Connectors.Contains(data.InternalName)))
            return BlockTile.Connector;
        return BlockTile.None;
    }

    // ── Blocks ─────────────────────────────────────────────────────────────────

    /// <summary>The block a tile belongs to (empty if nothing joins there).</summary>
    public Block BlockAt(GameLocation location, (int X, int Y) tile)
    {
        LocationCache cache = this.Cache(location);
        if (cache.Blocks.TryGetValue(tile, out Block? block))
            return block;
        block = BlockFinder.Find(tile, t => this.KindAt(location, t));
        foreach ((int X, int Y) walked in block.Walked)
            cache.Blocks[walked] = block;
        if (block.Walked.Count == 0)
            cache.Blocks[tile] = block;
        return block;
    }

    public Block BlockOf(SObject obj) => obj.Location is GameLocation location ? this.BlockAt(location, Tile(obj)) : BlockFinder.Find((0, 0), _ => BlockTile.None);

    public static (int X, int Y) Tile(SObject obj) => ((int)obj.TileLocation.X, (int)obj.TileLocation.Y);

    public static SObject? ObjectAt(GameLocation location, (int X, int Y) tile)
        => location.objects.TryGetValue(new Vector2(tile.X, tile.Y), out SObject? obj) ? obj : null;

    /// <summary>The machines of a block that are ours, with their rows.</summary>
    public IEnumerable<(SObject Machine, ApparatusRow Row)> Apparatus(GameLocation location, Block block)
    {
        foreach ((int X, int Y) tile in block.Machines)
            if (ObjectAt(location, tile) is SObject obj && ModServices.Content.ApparatusOf(obj) is ApparatusRow row)
                yield return (obj, row);
    }

    // ── Power and heat (doc 13 §5, D40, D45) ───────────────────────────────────

    /// <summary>The kind a source gives now: "Heat" for a kindled Athanor, else its Power substance; null if it gives nothing.</summary>
    public static string? SourceKind(SObject obj, ApparatusRow row)
    {
        if (row.Heat is { } heat && (heat.RequiresFlag is null || (heat.RequiresFlag == "Kindled" && MachineService.State(obj).Kindled)))
            return PowerKinds.Heat;
        return row.Power?.Emits;
    }

    private static int MaxConsumers(ApparatusRow row) => row.Heat?.MaxConsumers ?? row.Power?.MaxConsumers ?? 0;

    /// <summary>What kinds a machine has a neighbour state for.</summary>
    public static IReadOnlySet<string> Wants(ApparatusRow row)
    {
        var wants = new HashSet<string>(StringComparer.Ordinal);
        foreach (NeighbourStateRow state in row.NeighbourStates)
        {
            if (state.Test.Heat == true)
                wants.Add(PowerKinds.Heat);
            wants.UnionWith(state.Test.Power);
        }
        return wants;
    }

    /// <summary>Who feeds whom in a block, nearest first, up to each source's <c>MaxConsumers</c>.</summary>
    public PowerAssignment PowerIn(GameLocation location, Block block)
    {
        LocationCache cache = this.Cache(location);
        (int X, int Y) key = block.Walked.Count == 0 ? (int.MinValue, int.MinValue) : block.Walked.OrderBy(t => t.Y).ThenBy(t => t.X).First();
        if (cache.Power.TryGetValue(key, out PowerAssignment? assignment))
            return assignment;

        var sources = new List<PowerSource>();
        var consumers = new List<PowerConsumer>();
        foreach ((SObject obj, ApparatusRow row) in this.Apparatus(location, block))
        {
            (int X, int Y) tile = Tile(obj);
            if (SourceKind(obj, row) is string kind)
                sources.Add(new PowerSource(tile, kind, MaxConsumers(row)));
            IReadOnlySet<string> wants = Wants(row);
            if (wants.Count > 0)
                consumers.Add(new PowerConsumer(tile, wants));
        }
        assignment = PowerNetwork.Assign(block.Walked, sources, consumers);
        cache.Power[key] = assignment;
        return assignment;
    }

    /// <summary>The source feeding a machine, if any, and the source that would but is full.</summary>
    public (PowerSource? FedBy, PowerSource? CutOffBy) PowerOf(SObject machine)
    {
        if (machine.Location is not GameLocation location)
            return (null, null);
        (int X, int Y) tile = Tile(machine);
        PowerAssignment power = this.PowerIn(location, this.BlockAt(location, tile));
        return (power.FedBy.GetValueOrDefault(tile), power.CutOff.GetValueOrDefault(tile));
    }

    // ── Processes (doc 13 §7, doc 16 §6) ───────────────────────────────────────

    /// <summary>A location's processes, parsed once per change of its <c>modData</c>.</summary>
    public ProcessBook Processes(GameLocation location)
    {
        LocationCache cache = this.Cache(location);
        location.modData.TryGetValue(ProcessBook.LocationKey, out string? json);
        if (json != cache.ProcessJson)
        {
            cache.ProcessJson = json;
            cache.Processes = ProcessBook.Read(json);
        }
        return cache.Processes;
    }

    /// <summary>Saves a location's processes and rewrites every machine's tasks from them (doc 13 §6a). Host only.</summary>
    public void SaveProcesses(GameLocation location, ProcessBook book, Farmer by)
    {
        Diagnostics.SliceReport.Count(by, "hand:process");
        location.modData[ProcessBook.LocationKey] = book.Write();
        LocationCache cache = this.Cache(location);
        cache.ProcessJson = location.modData[ProcessBook.LocationKey];
        cache.Processes = book;

        foreach (SObject obj in location.objects.Values)
        {
            if (ModServices.Content.ApparatusOf(obj) is not ApparatusRow row || row.Kind == ApparatusKinds.Bench)
                continue;
            var state = MachineService.State(obj);
            var tasks = book.TasksOf(Tile(obj)).ToList();
            if (tasks.SequenceEqual(state.Tasks))
                continue;
            state.Tasks = tasks;
            if (tasks.Count > 0)
                state.Owner = by.UniqueMultiplayerID;
            MachineService.Save(obj, state);
        }
    }

    /// <summary>Picking a machine up clears its tasks (doc 13 §6a): the object leaves with no task, and its step shows broken.</summary>
    public static void ClearTasks(SObject obj)
    {
        var state = MachineService.State(obj);
        if (state.Tasks.Count == 0)
            return;
        state.Tasks.Clear();
        MachineService.Save(obj, state);
    }

    /// <summary>The world as a process check sees it, for one block.</summary>
    public IProcessWorld World(GameLocation location, Block block) => new ProcessWorld(location, block);

    private sealed class ProcessWorld : IProcessWorld
    {
        private readonly GameLocation location;
        private readonly Block block;

        public ProcessWorld(GameLocation location, Block block)
        {
            this.location = location;
            this.block = block;
        }

        public ApparatusRow? ApparatusAt((int X, int Y) tile)
            => ObjectAt(this.location, tile) is SObject obj && ModServices.Content.ApparatusOf(obj) is ApparatusRow row && row.Kind != ApparatusKinds.Bench ? row : null;

        public bool IsChestAt((int X, int Y) tile) => ObjectAt(this.location, tile) is Chest { playerChest.Value: true };

        public bool InBlock((int X, int Y) tile) => this.block.Contains(tile);
    }

    /// <summary>The chest whose inventory this is, in the machine's location (for patch 10).</summary>
    public static (int X, int Y)? ChestTileOf(GameLocation location, StardewValley.Inventories.IInventory inventory)
    {
        // Automate offers every chest to every machine each cycle, so remember where each inventory was last seen.
        if (ChestTiles.TryGetValue(inventory, out System.Runtime.CompilerServices.StrongBox<(int X, int Y)>? seen)
            && ObjectAt(location, seen.Value) is Chest known && ReferenceEquals(known.GetItemsForPlayer(), inventory))
            return seen.Value;
        foreach (SObject obj in location.objects.Values)
        {
            if (obj is Chest chest && ReferenceEquals(chest.GetItemsForPlayer(), inventory))
            {
                ChestTiles.AddOrUpdate(inventory, new System.Runtime.CompilerServices.StrongBox<(int X, int Y)>(Tile(chest)));
                return Tile(chest);
            }
        }
        return null;
    }

    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<StardewValley.Inventories.IInventory, System.Runtime.CompilerServices.StrongBox<(int X, int Y)>> ChestTiles = new();
}

/// <summary>Power kinds as blocks see them: heat, or a Power substance's ID.</summary>
internal static class PowerKinds
{
    public const string Heat = "Heat";
}

/// <summary>Automate's mod ID.</summary>
internal static class AutomateIds
{
    public const string ModId = "Pathoschild.Automate";
}
