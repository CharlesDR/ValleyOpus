namespace ValleyOpus.Engine.Blocks;

/// <summary>What stands on a tile, as far as blocks care (doc 13 §7).</summary>
public enum BlockTile
{
    /// <summary>Nothing that joins a block.</summary>
    None,

    /// <summary>A machine Automate groups: ours, a vanilla machine or another mod's.</summary>
    Machine,

    /// <summary>A chest Automate connects.</summary>
    Chest,

    /// <summary>An Alchemy Bench: part of the block, never automated.</summary>
    Bench,

    /// <summary>An Automate connector (a path or object named in Automate's settings): joins, but isn't a member.</summary>
    Connector,
}

/// <summary>One block: its members by kind, and every tile it walked.</summary>
public sealed class Block
{
    public Block(IReadOnlyList<(int X, int Y)> machines, IReadOnlyList<(int X, int Y)> chests, IReadOnlyList<(int X, int Y)> benches, IReadOnlySet<(int X, int Y)> walked)
    {
        this.Machines = machines;
        this.Chests = chests;
        this.Benches = benches;
        this.Walked = walked;
    }

    public IReadOnlyList<(int X, int Y)> Machines { get; }
    public IReadOnlyList<(int X, int Y)> Chests { get; }
    public IReadOnlyList<(int X, int Y)> Benches { get; }

    /// <summary>Every tile of the block, connectors included.</summary>
    public IReadOnlySet<(int X, int Y)> Walked { get; }

    public bool Contains((int X, int Y) tile) => this.Walked.Contains(tile);
}

/// <summary>
/// The block finder (doc 13 technical §8): walks out from a tile over touching tiles, diagonals included, and over
/// Automate's connector tiles, collecting machines, chests and Benches. That is the group Automate itself would
/// join. A Junimo chest's farm-wide link is not a tile link, so it never extends a block.
/// </summary>
public static class BlockFinder
{
    /// <summary>The eight neighbours in a fixed order: top row first, then left to right (doc 13 §5 tie-break).</summary>
    public static IEnumerable<(int X, int Y)> Around((int X, int Y) tile)
    {
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
                if (dx != 0 || dy != 0)
                    yield return (tile.X + dx, tile.Y + dy);
    }

    /// <summary>Tiles within a square range (Chebyshev distance), excluding the centre.</summary>
    public static IEnumerable<(int X, int Y)> Within((int X, int Y) tile, int range)
    {
        for (int dy = -range; dy <= range; dy++)
            for (int dx = -range; dx <= range; dx++)
                if (dx != 0 || dy != 0)
                    yield return (tile.X + dx, tile.Y + dy);
    }

    /// <summary>Orders tiles by the fixed tie-break: top row first, then left to right.</summary>
    public static int Compare((int X, int Y) a, (int X, int Y) b) => a.Y != b.Y ? a.Y.CompareTo(b.Y) : a.X.CompareTo(b.X);

    /// <summary>The block that contains <paramref name="start"/>, or an empty block if nothing joins there.</summary>
    /// <param name="start">A machine, chest or Bench tile.</param>
    /// <param name="kindAt">What stands on a tile.</param>
    /// <param name="limit">A safety cap on tiles walked (a huge connector network).</param>
    public static Block Find((int X, int Y) start, Func<(int X, int Y), BlockTile> kindAt, int limit = 4096)
    {
        var walked = new HashSet<(int X, int Y)>();
        var machines = new List<(int X, int Y)>();
        var chests = new List<(int X, int Y)>();
        var benches = new List<(int X, int Y)>();
        if (kindAt(start) == BlockTile.None)
            return new Block(machines, chests, benches, walked);

        var queue = new Queue<(int X, int Y)>();
        queue.Enqueue(start);
        walked.Add(start);
        while (queue.Count > 0 && walked.Count <= limit)
        {
            (int X, int Y) tile = queue.Dequeue();
            switch (kindAt(tile))
            {
                case BlockTile.Machine: machines.Add(tile); break;
                case BlockTile.Chest: chests.Add(tile); break;
                case BlockTile.Bench: benches.Add(tile); break;
            }
            foreach ((int X, int Y) next in Around(tile))
            {
                if (walked.Contains(next) || kindAt(next) == BlockTile.None)
                    continue;
                walked.Add(next);
                queue.Enqueue(next);
            }
        }

        machines.Sort(Compare);
        chests.Sort(Compare);
        benches.Sort(Compare);
        return new Block(machines, chests, benches, walked);
    }

    /// <summary>Steps from <paramref name="from"/> to every tile of the block, walking only block tiles (8-neighbour).</summary>
    public static Dictionary<(int X, int Y), int> Distances((int X, int Y) from, IReadOnlySet<(int X, int Y)> tiles)
    {
        var distance = new Dictionary<(int X, int Y), int> { [from] = 0 };
        var queue = new Queue<(int X, int Y)>();
        queue.Enqueue(from);
        while (queue.Count > 0)
        {
            (int X, int Y) tile = queue.Dequeue();
            int d = distance[tile];
            foreach ((int X, int Y) next in Around(tile))
            {
                if (!tiles.Contains(next) || distance.ContainsKey(next))
                    continue;
                distance[next] = d + 1;
                queue.Enqueue(next);
            }
        }
        return distance;
    }
}
