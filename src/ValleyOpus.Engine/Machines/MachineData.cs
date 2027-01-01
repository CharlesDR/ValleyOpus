using System.Globalization;
using ValleyOpus.Engine.Model;
using ValleyOpus.Engine.State;

namespace ValleyOpus.Engine.Machines;

/// <summary>
/// One apparatus's state, read from and written to its object <c>modData</c> (doc 13 data shape). Plain strings
/// only, so it syncs in multiplayer and is inert without the mod. The tray's items live in a per-machine global
/// inventory named by <see cref="TrayId"/>, which keeps item fidelity (flavour, quality, modData).
/// </summary>
public sealed class MachineData
{
    public const string TrayKey = Ids.KeyPrefix + "Tray";
    public const string TasksKey = Ids.KeyPrefix + "Tasks";
    public const string OwnerKey = Ids.KeyPrefix + "Owner";
    public const string RecipeKey = Ids.KeyPrefix + "Recipe";
    public const string KindledKey = Ids.KeyPrefix + "Kindled";
    public const string FuelKey = Ids.KeyPrefix + "Fuel";
    public const string ExtrasKey = Ids.KeyPrefix + "Extras";
    public const string HandLoadedKey = Ids.KeyPrefix + "HandLoaded";
    public const string BonusKey = Ids.KeyPrefix + "Bonus";

    /// <summary>The global inventory that holds this machine's tray, e.g. <c>CharlesDR.ValleyOpus_Tray_3f2a…</c>.</summary>
    public string? TrayId { get; set; }

    /// <summary>
    /// The machine's tasks (doc 13 §6a): each a recipe ID (or <see cref="Ids.DecomposeRecipe"/>) and the process that
    /// gave it. Automate feeds the machine only these; a machine with none takes nothing from Automate.
    /// </summary>
    public List<(string RecipeId, string ProcessId)> Tasks { get; set; } = new();

    /// <summary>The multiplayer ID of the player who last loaded it by hand or drew its process; automated XP goes to them.</summary>
    public long Owner { get; set; }

    /// <summary>The recipe running now (or <see cref="Ids.DecomposeRecipe"/>).</summary>
    public string? Recipe { get; set; }

    /// <summary>The run was loaded by hand or the picker (full XP), not by Automate.</summary>
    public bool HandLoaded { get; set; }

    /// <summary>A Bonus condition that applied to the running recipe, for the <c>effect:</c> key.</summary>
    public string? Bonus { get; set; }
    public bool Kindled { get; set; }
    public int Fuel { get; set; }

    /// <summary>More outputs of the current run beyond the held object: extra Primes and residue.</summary>
    public List<(string ItemId, int Count)> Extras { get; set; } = new();

    public static MachineData Read(IDictionary<string, string> data)
    {
        var state = new MachineData
        {
            TrayId = Get(data, TrayKey),
            Tasks = ParseTasks(Get(data, TasksKey)),
            Owner = long.TryParse(Get(data, OwnerKey), NumberStyles.Integer, CultureInfo.InvariantCulture, out long owner) ? owner : 0,
            Recipe = Get(data, RecipeKey),
            HandLoaded = Get(data, HandLoadedKey) == "1",
            Bonus = Get(data, BonusKey),
            Kindled = Get(data, KindledKey) == "1",
            Fuel = int.TryParse(Get(data, FuelKey), NumberStyles.Integer, CultureInfo.InvariantCulture, out int fuel) ? fuel : 0,
            Extras = ParseExtras(Get(data, ExtrasKey)),
        };
        return state;
    }

    public void Write(IDictionary<string, string> data)
    {
        Set(data, TrayKey, this.TrayId);
        Set(data, TasksKey, this.Tasks.Count > 0 ? FormatTasks(this.Tasks) : null);
        Set(data, OwnerKey, this.Owner != 0 ? this.Owner.ToString(CultureInfo.InvariantCulture) : null);
        Set(data, RecipeKey, this.Recipe);
        Set(data, HandLoadedKey, this.HandLoaded ? "1" : null);
        Set(data, BonusKey, this.Bonus);
        Set(data, KindledKey, this.Kindled ? "1" : null);
        Set(data, FuelKey, this.Fuel > 0 ? this.Fuel.ToString(CultureInfo.InvariantCulture) : null);
        Set(data, ExtrasKey, this.Extras.Count > 0 ? FormatExtras(this.Extras) : null);
        data[ObjectData.SchemaKey] = ObjectData.CurrentSchemaVersion.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>Clears what belongs to one run, keeping tasks, owner, kindling, fuel and the tray ID.</summary>
    public void EndRun()
    {
        this.Recipe = null;
        this.HandLoaded = false;
        this.Bonus = null;
        this.Extras.Clear();
    }

    /// <summary>Takes the next extra output, one item ID and count at a time, for automated extraction.</summary>
    public (string ItemId, int Count)? TakeNextExtra()
    {
        if (this.Extras.Count == 0)
            return null;
        var next = this.Extras[0];
        this.Extras.RemoveAt(0);
        return next;
    }

    /// <summary>The recipe IDs of the machine's tasks.</summary>
    public IReadOnlySet<string> TaskRecipes => new HashSet<string>(this.Tasks.Select(t => t.RecipeId), StringComparer.Ordinal);

    public static string FormatTasks(IEnumerable<(string RecipeId, string ProcessId)> tasks)
        => string.Join(";", tasks.Select(t => t.RecipeId + "@" + t.ProcessId));

    public static List<(string RecipeId, string ProcessId)> ParseTasks(string? raw)
    {
        var list = new List<(string, string)>();
        if (string.IsNullOrWhiteSpace(raw))
            return list;
        foreach (string part in raw.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            int at = part.LastIndexOf('@');
            list.Add(at > 0 ? (part[..at], part[(at + 1)..]) : (part, ""));
        }
        return list;
    }

    public static string FormatExtras(IEnumerable<(string ItemId, int Count)> extras)
        => string.Join(";", extras.Where(e => e.Count > 0).Select(e => e.ItemId + "=" + e.Count.ToString(CultureInfo.InvariantCulture)));

    public static List<(string ItemId, int Count)> ParseExtras(string? raw)
    {
        var list = new List<(string, int)>();
        if (string.IsNullOrWhiteSpace(raw))
            return list;
        foreach (string part in raw.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            int eq = part.LastIndexOf('=');
            if (eq <= 0 || !int.TryParse(part[(eq + 1)..], NumberStyles.Integer, CultureInfo.InvariantCulture, out int count) || count <= 0)
                continue;
            list.Add((part[..eq], count));
        }
        return list;
    }

    private static string? Get(IDictionary<string, string> data, string key) => data.TryGetValue(key, out string? value) && value != "" ? value : null;

    private static void Set(IDictionary<string, string> data, string key, string? value)
    {
        if (value is null)
            data.Remove(key);
        else
            data[key] = value;
    }
}
