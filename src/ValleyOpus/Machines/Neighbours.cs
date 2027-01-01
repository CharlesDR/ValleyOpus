using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.Delegates;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;
using ValleyOpus.Engine.Conditions;
using ValleyOpus.Engine.Machines;
using ValleyOpus.Engine.Model;
using ValleyOpus.Blocks;
using ValleyOpus.Engine.Blocks;
using ValleyOpus.Framework;
using SObject = StardewValley.Object;

namespace ValleyOpus.Machines;

/// <summary>
/// The <c>Neighbours</c> module (doc 09 §5b): reads an apparatus's surroundings once into a condition snapshot:
/// its neighbour state (heat or power from a source in its block, or a Lab hearth's warm tiles), objects and crops
/// within range 2 with their tags, and every game state query our conditions use.
/// </summary>
internal static class Neighbours
{
    public const string DarknessQuery = Ids.RowPrefix + "DARKNESS";
    public const string InLabQuery = Ids.RowPrefix + "IN_LAB";

    /// <summary>The map tile property that makes a tile dark (Lab alcoves, doc 18).</summary>
    public const string DarkTileProperty = "ValleyOpus_Dark";

    /// <summary>The map tile property a Lab hearth puts on the floor tiles beside it: heated (doc 18, doc 13 §5).</summary>
    public const string HeatTileProperty = "ValleyOpus_Heat";

    private static readonly Dictionary<string, IReadOnlySet<string>> TagCache = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Registers our game state queries (doc 11 §3, doc 18).</summary>
    public static void RegisterQueries()
    {
        GameStateQuery.Register(DarknessQuery, (string[] query, GameStateQueryContext context) =>
        {
            if (context.TargetItem is not SObject machine || (machine.Location ?? context.Location) is not GameLocation location)
                return false;
            return location.doesTileHaveProperty((int)machine.TileLocation.X, (int)machine.TileLocation.Y, DarkTileProperty, "Back") != null;
        });
        GameStateQuery.Register(InLabQuery, (string[] query, GameStateQueryContext context) =>
            context.Location?.ParentBuilding?.buildingType.Value?.StartsWith(Ids.RowPrefix, StringComparison.Ordinal) == true);
    }

    public static void ClearCache() => TagCache.Clear();

    /// <summary>The snapshot for one apparatus now.</summary>
    public static ConditionSnapshot Read(SObject machine, ApparatusRow apparatus, Farmer? who)
    {
        GameLocation? location = machine.Location;
        if (location is null)
            return ConditionSnapshot.Empty;
        var tile = ((int)machine.TileLocation.X, (int)machine.TileLocation.Y);

        (bool heat, IReadOnlySet<string> power) = Supply(machine, location, tile);
        string? state = NeighbourStates.Resolve(apparatus, power, heat);

        var facts = new List<NeighbourFact>();
        foreach ((int x, int y) in BlockFinder.Within(tile, 2))
        {
            IReadOnlySet<string>? tags = TagsAt(location, x, y);
            if (tags is { Count: > 0 })
                facts.Add(new NeighbourFact(x - tile.Item1, y - tile.Item2, tags));
        }

        var queries = new Dictionary<string, bool>(StringComparer.Ordinal);
        foreach (ConditionRow row in ModServices.Content.Registry.Conditions.All.Where(c => c.Kind == ConditionKind.Gsq && c.Query != null))
            queries[row.Query!] = GameStateQuery.CheckConditions(row.Query, location, who ?? Game1.player, targetItem: machine);

        return new ConditionSnapshot { NeighbourState = state, Neighbours = facts, Queries = queries };
    }

    /// <summary>
    /// What reaches this machine: heat from the source in its block that feeds it (nearest first, up to the source's
    /// <c>MaxConsumers</c>, D40) or from a Lab hearth's warm floor, and the power kind feeding it, if any (D45).
    /// </summary>
    public static (bool Heat, IReadOnlySet<string> Power) Supply(SObject machine, GameLocation location, (int X, int Y) tile)
    {
        (PowerSource? fed, _) = ModServices.Blocks.PowerOf(machine);
        bool heat = fed?.Kind == PowerKinds.Heat || IsWarmTile(location, tile);
        IReadOnlySet<string> power = fed != null && fed.Kind != PowerKinds.Heat ? new HashSet<string> { fed.Kind } : new HashSet<string>();
        return (heat, power);
    }

    /// <summary>A floor tile a Lab hearth heats (doc 18).</summary>
    public static bool IsWarmTile(GameLocation location, (int X, int Y) tile)
        => location.doesTileHaveProperty(tile.X, tile.Y, HeatTileProperty, "Back") != null;

    /// <summary>Tags of what stands on a tile: a placed object, or a crop's harvest item (flowers by tag).</summary>
    private static IReadOnlySet<string>? TagsAt(GameLocation location, int x, int y)
    {
        var tile = new Vector2(x, y);
        if (location.objects.TryGetValue(tile, out SObject? obj))
        {
            if (obj is IndoorPot pot && pot.hoeDirt.Value?.crop is Crop potted)
                return HarvestTags(potted);
            if (obj.bigCraftable.Value)
                return null;
            return new HashSet<string>(obj.GetContextTags(), StringComparer.OrdinalIgnoreCase);
        }
        if (location.terrainFeatures.TryGetValue(tile, out TerrainFeature? feature) && feature is HoeDirt { crop: Crop crop })
            return HarvestTags(crop);
        return null;
    }

    private static IReadOnlySet<string>? HarvestTags(Crop crop)
    {
        string? harvest = crop.indexOfHarvest.Value;
        if (string.IsNullOrEmpty(harvest) || crop.dead.Value)
            return null;
        if (!TagCache.TryGetValue(harvest, out IReadOnlySet<string>? tags))
            TagCache[harvest] = tags = ItemRegistry.Create(harvest, allowNull: true) is Item item
                ? new HashSet<string>(item.GetContextTags(), StringComparer.OrdinalIgnoreCase)
                : new HashSet<string>();
        return tags;
    }
}
