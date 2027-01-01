namespace ValleyOpus.Engine.Blocks;

/// <summary>A power or heat source in a block.</summary>
/// <param name="Tile">Where it stands.</param>
/// <param name="Kind">What it gives: <c>Heat</c> for a kindled Athanor, or a Power substance ID.</param>
/// <param name="MaxConsumers">The most machines it feeds.</param>
public sealed record PowerSource((int X, int Y) Tile, string Kind, int MaxConsumers);

/// <summary>A machine that has a neighbour state for one or more power kinds.</summary>
public sealed record PowerConsumer((int X, int Y) Tile, IReadOnlySet<string> Wants);

/// <summary>Who feeds whom in one block.</summary>
public sealed class PowerAssignment
{
    /// <summary>Each fed machine and the source feeding it.</summary>
    public Dictionary<(int X, int Y), PowerSource> FedBy { get; } = new();

    /// <summary>Machines that chose a source whose <c>MaxConsumers</c> was already full, with that source.</summary>
    public Dictionary<(int X, int Y), PowerSource> CutOff { get; } = new();

    /// <summary>Each source's machines, nearest first (the order the overlay numbers them in, doc 16 §6).</summary>
    public Dictionary<(int X, int Y), List<(int X, int Y)>> Feeds { get; } = new();
}

/// <summary>
/// Power and heat by block (doc 13 §5, D40, D45): a source reaches every machine in its block that has a neighbour
/// state for what it gives. Each machine takes the nearest usable source by steps through the block, ties broken by
/// the source's tile (top row first, then left to right); each source keeps the nearest of the machines that chose
/// it, up to its <c>MaxConsumers</c>. The result depends only on the arrangement, never on load order or charge.
/// </summary>
public static class PowerNetwork
{
    public static PowerAssignment Assign(IReadOnlySet<(int X, int Y)> blockTiles, IReadOnlyList<PowerSource> sources, IReadOnlyList<PowerConsumer> consumers)
    {
        var result = new PowerAssignment();
        if (sources.Count == 0 || consumers.Count == 0)
            return result;

        var distances = sources.ToDictionary(s => s.Tile, s => BlockFinder.Distances(s.Tile, blockTiles));
        var chosen = new Dictionary<(int X, int Y), (PowerSource Source, int Distance)>();
        foreach (PowerConsumer consumer in consumers)
        {
            (PowerSource Source, int Distance)? best = null;
            foreach (PowerSource source in sources)
            {
                if (source.Tile == consumer.Tile || !consumer.Wants.Contains(source.Kind))
                    continue;
                if (!distances[source.Tile].TryGetValue(consumer.Tile, out int d))
                    continue;
                if (best is null || d < best.Value.Distance || (d == best.Value.Distance && BlockFinder.Compare(source.Tile, best.Value.Source.Tile) < 0))
                    best = (source, d);
            }
            if (best != null)
                chosen[consumer.Tile] = best.Value;
        }

        foreach (PowerSource source in sources)
        {
            List<(int X, int Y)> mine = chosen
                .Where(c => c.Value.Source == source)
                .OrderBy(c => c.Value.Distance)
                .ThenBy(c => c.Key.Y)
                .ThenBy(c => c.Key.X)
                .Select(c => c.Key)
                .ToList();
            var fed = mine.Take(Math.Max(0, source.MaxConsumers)).ToList();
            result.Feeds[source.Tile] = fed;
            foreach ((int X, int Y) tile in fed)
                result.FedBy[tile] = source;
            foreach ((int X, int Y) tile in mine.Skip(fed.Count))
                result.CutOff[tile] = source;
        }
        return result;
    }
}
