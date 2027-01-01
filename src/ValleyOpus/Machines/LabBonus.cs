using StardewValley;
using StardewValley.Buildings;
using ValleyOpus.Engine.Model;
using ValleyOpus.Framework;
using SObject = StardewValley.Object;

namespace ValleyOpus.Machines;

/// <summary>
/// The Laboratory's bonus (doc 18 §1): our apparatus inside a Lab work faster and may make one step better. Build 1
/// has Laboratory T1 only (+10% speed, a 5% step chance, placeholders). The step is rolled once at load, like every
/// other quality step, and never changes which recipe runs.
/// </summary>
internal static class LabBonus
{
    public const string LabTierField = Ids.RowPrefix + "LabTier";

    /// <summary>Speed and quality-step chance per Lab tier (index = tier).</summary>
    private static readonly (double Speed, double Chance)[] Tiers = { (0, 0), (0.10, 0.05), (0.15, 0.10), (0.20, 0.15) };

    /// <summary>The Lab tier of the building a location is inside, or 0.</summary>
    public static int TierOf(GameLocation? location)
    {
        Building? building = location?.ParentBuilding;
        if (building?.GetData()?.CustomFields is { } fields && fields.TryGetValue(LabTierField, out string? raw) && int.TryParse(raw, out int tier))
            return Math.Clamp(tier, 0, Tiers.Length - 1);
        return 0;
    }

    /// <summary>The time multiplier and quality steps for a load (the Bench gets none).</summary>
    public static (double SpeedMultiplier, int ExtraSteps, int Tier) For(SObject machine, ApparatusRow apparatus, bool roll)
    {
        if (apparatus.Kind == ApparatusKinds.Bench)
            return (1, 0, 0);
        int tier = TierOf(machine.Location);
        if (tier == 0)
            return (1, 0, 0);
        int steps = roll && Game1.random.NextDouble() < Tiers[tier].Chance ? 1 : 0;
        return (1 - Tiers[tier].Speed, steps, tier);
    }

    /// <summary>The tooltip line for a machine inside a Lab.</summary>
    public static string? Note(SObject machine, ApparatusRow apparatus)
    {
        (_, _, int tier) = For(machine, apparatus, roll: false);
        return tier == 0 ? null : ModServices.T("bonus.lab", new { tier, speed = (int)(Tiers[tier].Speed * 100), chance = (int)(Tiers[tier].Chance * 100) });
    }
}
