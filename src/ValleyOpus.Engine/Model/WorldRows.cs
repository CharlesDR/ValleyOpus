namespace ValleyOpus.Engine.Model;

// Rows of doc 14 (Unlocks, WorkshopRooms, WorkshopBundles) and doc 07 (Hints). Ley nodes, contracts, Familiars and
// professions join in later builds.

public static class GrantTypes
{
    public const string CraftingRecipe = "CraftingRecipe";
    public const string Item = "Item";
    public const string Flag = "Flag";
    public const string Mail = "Mail";
    public const string Capacity = "Capacity";

    /// <summary>A big craftable set down once in the workshop's Entrance Hall for the farm to pick up (Charles, SOS Pass A).</summary>
    public const string Place = "Place";
}

public static class UnlockSources
{
    public const string Intro = "Intro";
    public const string WorkshopRoom = "WorkshopRoom";
    public const string Delay = "Delay";
    public const string Skill = "Skill";
    public const string Friendship = "Friendship";
    public const string Storm = "Storm";
    public const string Discoveries = "Discoveries";
    public const string AnyOf = "AnyOf";
    public const string Discovery = "Discovery";
}

public sealed class UnlockGrant
{
    public string Type { get; init; } = "";
    public string Ref { get; init; } = "";
    public int Count { get; init; }
}

public sealed class UnlockSource
{
    public string Type { get; init; } = "";
    public string Ref { get; init; } = "";
}

/// <summary>One farm-wide flag and what it grants (doc 14 §1).</summary>
public sealed class UnlockRow : RowBase
{
    public string Kind { get; init; } = "Feature";
    public List<UnlockGrant> Grants { get; init; } = new();
    public UnlockSource Source { get; init; } = new();

    /// <summary>Unlock IDs (prefixed) or game state queries; all must hold before the source can fire.</summary>
    public List<string> Requires { get; init; } = new();

    /// <summary>Informational only: read by the sweep, never by the game.</summary>
    public string? Pace { get; init; }
    public string? NameKey { get; init; }
    public string? SourceKey { get; init; }
}

public sealed class RoomOpens
{
    public List<string>? AllOf { get; init; }
    public List<string>? AnyOf { get; init; }
}

public sealed class WorkshopRoomRow : RowBase
{
    public int Tier { get; init; }
    public string? Motif { get; init; }
    public string? Host { get; init; }
    public RoomOpens Opens { get; init; } = new();
    public List<string> Bundles { get; init; } = new();
    public List<string> Unlocks { get; init; } = new();
    public string Location { get; init; } = "";
    public string? NameKey { get; init; }
}

public sealed class ItemReward
{
    public string Item { get; init; } = "";
    public int Count { get; init; } = 1;
}

/// <summary>A workshop bundle (doc 14 §3): ingredient-spec slots, N of M, CC-style.</summary>
public sealed class WorkshopBundleRow : RowBase
{
    public string Room { get; init; } = "";
    public List<IngredientSpec> Slots { get; init; } = new();

    /// <summary>How many slots complete the bundle; null = all of them.</summary>
    public int? Required { get; init; }

    /// <summary>Each slot needs a different item from the others.</summary>
    public bool Distinct { get; init; }
    public ItemReward? Reward { get; init; }
    public string? NameKey { get; init; }

    public int RequiredCount => Math.Min(this.Required ?? this.Slots.Count, this.Slots.Count);
}

public sealed class HintRow : RowBase
{
    public string Target { get; init; } = "";
    public string Channel { get; init; } = "";
    public string Reveals { get; init; } = "Inputs";
    public string? Requires { get; init; }
    public int DivinationCost { get; init; }
    public string? TextKey { get; init; }
}
