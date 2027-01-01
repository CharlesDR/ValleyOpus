using System.Text;
using System.Text.Json;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using ValleyOpus.Engine.Model;
using ValleyOpus.Framework;

namespace ValleyOpus.Diagnostics;

/// <summary>
/// The slice report (doc 11 §4): per-day counters for playtests (discoveries, XP by source, Primes made by source,
/// residue made, gold from our items, hand actions). Counts are kept in memory per player and written to that
/// farmer's <c>modData</c> at the end of each day, so each player's numbers save with the farm and survive a
/// reload; <c>valleyopus_report csv</c> writes them to <c>slice-report.csv</c> in the mod's folder.
/// </summary>
internal static class SliceReport
{
    private const string DataKey = Ids.KeyPrefix + "SliceReport";

    /// <summary>Player ID → day → counter → value, for the days since the last flush.</summary>
    private static readonly Dictionary<long, Dictionary<int, Dictionary<string, int>>> Pending = new();

    public static void Register(IModHelper helper)
    {
        helper.Events.GameLoop.DayEnding += (_, _) =>
        {
            CountShipped(Game1.player);
            Flush(Game1.player);
        };
        helper.Events.GameLoop.ReturnedToTitle += (_, _) => Pending.Clear();
    }

    /// <summary>Adds to a counter for today. Never throws: the report must never break play.</summary>
    public static void Count(Farmer? who, string counter, int amount = 1)
    {
        if (who is null || amount == 0)
            return;
        try
        {
            int day = (int)Game1.stats.DaysPlayed;
            if (!Pending.TryGetValue(who.UniqueMultiplayerID, out var days))
                Pending[who.UniqueMultiplayerID] = days = new Dictionary<int, Dictionary<string, int>>();
            if (!days.TryGetValue(day, out var counters))
                days[day] = counters = new Dictionary<string, int>(StringComparer.Ordinal);
            counters[counter] = counters.GetValueOrDefault(counter) + amount;
        }
        catch (Exception ex)
        {
            ModServices.Log.Trace($"Slice report count {counter} failed: {ex.Message}");
        }
    }

    /// <summary>Gold from our items in tonight's shipping bin (before the game empties it).</summary>
    private static void CountShipped(Farmer who)
    {
        try
        {
            int gold = Game1.getFarm().getShippingBin(who)
                .Where(i => i?.ItemId?.StartsWith(Ids.RowPrefix, StringComparison.Ordinal) == true)
                .Sum(i => i.sellToStorePrice(who.UniqueMultiplayerID) * i.Stack);
            Count(who, "gold:shipped", gold);
        }
        catch (Exception ex)
        {
            ModServices.Log.Trace($"Slice report couldn't read the shipping bin: {ex.Message}");
        }
    }

    private static Dictionary<int, Dictionary<string, int>> Saved(Farmer who)
    {
        try
        {
            if (who.modData.TryGetValue(DataKey, out string? json) && json.Length > 0)
                return JsonSerializer.Deserialize<Dictionary<int, Dictionary<string, int>>>(json) ?? new();
        }
        catch (JsonException)
        {
            // a damaged report is dropped, never the save
        }
        return new();
    }

    private static void Flush(Farmer who)
    {
        if (!Pending.Remove(who.UniqueMultiplayerID, out var days))
            return;
        var saved = Saved(who);
        foreach ((int day, var counters) in days)
        {
            if (!saved.TryGetValue(day, out var into))
                saved[day] = into = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach ((string counter, int value) in counters)
                into[counter] = into.GetValueOrDefault(counter) + value;
        }
        who.modData[DataKey] = JsonSerializer.Serialize(saved);
    }

    /// <summary>Writes every online player's counters (saved and today's) as day, player, counter, value.</summary>
    public static string WriteCsv(IModHelper helper)
    {
        var csv = new StringBuilder("day,player,counter,value\n");
        foreach (Farmer who in Game1.getOnlineFarmers().OrderBy(f => f.UniqueMultiplayerID))
        {
            var all = Saved(who);
            if (Pending.TryGetValue(who.UniqueMultiplayerID, out var today))
                foreach ((int day, var counters) in today)
                {
                    if (!all.TryGetValue(day, out var into))
                        all[day] = into = new Dictionary<string, int>(StringComparer.Ordinal);
                    foreach ((string counter, int value) in counters)
                        into[counter] = into.GetValueOrDefault(counter) + value;
                }
            foreach ((int day, var counters) in all.OrderBy(d => d.Key))
                foreach ((string counter, int value) in counters.OrderBy(c => c.Key, StringComparer.Ordinal))
                    csv.Append(day).Append(',').Append(who.Name.Replace(",", " ")).Append(',').Append(counter).Append(',').Append(value).Append('\n');
        }
        string path = Path.Combine(helper.DirectoryPath, "slice-report.csv");
        File.WriteAllText(path, csv.ToString());
        return path;
    }
}
