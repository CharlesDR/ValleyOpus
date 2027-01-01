namespace ValleyOpus.Engine.Model;

/// <summary>
/// The custom effect handlers the mod implements (doc 15 §3, doc 15a). An <c>Effects</c> row of kind Custom names one;
/// the validator warns on any other name, since nothing would run it.
/// </summary>
public static class EffectHandlers
{
    // Instant, when a potion is drunk
    public const string Restore = "Restore";
    public const string ExtendFood = "ExtendFood";
    public const string Volatile = "Volatile";
    public const string Burst = "Burst";
    public const string Stun = "Stun";
    public const string ShredArea = "ShredArea";
    public const string Smoke = "Smoke";
    public const string Pull = "Pull";

    // While the buff lasts
    public const string UndinesGift = "UndinesGift";
    public const string Immune = "Immune";
    public const string NoKnockback = "NoKnockback";
    public const string Thorns = "Thorns";
    public const string Ward = "Ward";
    public const string ShortFuse = "ShortFuse";
    public const string SpiritSight = "SpiritSight";
    public const string Stonesense = "Stonesense";
    public const string Fixative = "Fixative";
    public const string Eruption = "Eruption";
    public const string XpBoost = "XpBoost";
    public const string Quintessence = "Quintessence";
    public const string PickaxeThrift = "PickaxeThrift";
    public const string WhenStats = "WhenStats";
    public const string Digger = "Digger";
    public const string Sapper = "Sapper";
    public const string Savour = "Savour";
    public const string Tidewise = "Tidewise";
    public const string LadderSense = "LadderSense";
    public const string Stoker = "Stoker";
    public const string Midas = "Midas";
    public const string Glow = "Glow";
    public const string LunarDream = "LunarDream";

    // On a coated weapon's hits
    public const string VsNames = "VsNames";
    public const string VsArmoured = "VsArmoured";
    public const string AfterTime = "AfterTime";
    public const string IgnoreDefense = "IgnoreDefense";
    public const string Momentum = "Momentum";
    public const string OnKillBurn = "OnKillBurn";
    public const string Burn = "Burn";
    public const string Root = "Root";
    public const string Chain = "Chain";
    public const string Blind = "Blind";
    public const string Dot = "Dot";
    public const string Explode = "Explode";
    public const string Searing = "Searing";
    public const string Slow = "Slow";
    public const string Confuse = "Confuse";
    public const string ShredHit = "ShredHit";
    public const string Twice = "Twice";

    public static readonly IReadOnlySet<string> All = new HashSet<string>
    {
        Restore, ExtendFood, Volatile, Burst, Stun, ShredArea, Smoke, Pull,
        UndinesGift, Immune, NoKnockback, Thorns, Ward, ShortFuse, SpiritSight, Stonesense, Fixative, Eruption, XpBoost,
        Quintessence, PickaxeThrift, WhenStats, Digger, Sapper, Savour, Tidewise, LadderSense, Stoker, Midas, Glow, LunarDream,
        VsNames, VsArmoured, AfterTime, IgnoreDefense, Momentum, OnKillBurn, Burn, Root, Chain, Blind, Dot, Explode, Searing,
        Slow, Confuse, ShredHit, Twice,
    };

    /// <summary>The vanilla buff stats a row may set (Data/Buffs <c>Effects</c> field names).</summary>
    public static readonly IReadOnlySet<string> Stats = new HashSet<string>
    {
        "FarmingLevel", "FishingLevel", "MiningLevel", "LuckLevel", "ForagingLevel", "CombatLevel", "MaxStamina", "MagneticRadius",
        "Speed", "Defense", "Attack", "Immunity", "AttackMultiplier", "KnockbackMultiplier", "WeaponSpeedMultiplier",
        "CriticalChanceMultiplier", "CriticalPowerMultiplier", "WeaponPrecisionMultiplier",
    };
}
