using StardewModdingAPI;
using ValleyOpus.Engine.Model;
using ValleyOpus.Blocks;
using ValleyOpus.Effects;
using ValleyOpus.Machines;
using ValleyOpus.Satchel;
using ValleyOpus.Skill;
using ValleyOpus.State;

namespace ValleyOpus.Framework;

/// <summary>
/// The adapter's services (doc 09 §3), one instance each, reachable from Harmony patches and menus. Set once in
/// <see cref="ModEntry.Entry"/>; dependencies run one way: UI → services → engine.
/// </summary>
internal static class ModServices
{
    public static IModHelper Helper { get; set; } = null!;
    public static IMonitor Monitor { get; set; } = null!;
    public static IManifest Manifest { get; set; } = null!;
    public static SmapiLog Log { get; set; } = null!;
    public static ModConfig Config { get; set; } = new();
    public static GameContent Content { get; set; } = null!;
    public static FarmState Farm { get; set; } = null!;
    public static AlchemySkill Skill { get; set; } = null!;
    public static MachineService Machines { get; set; } = null!;
    public static BlockService Blocks { get; set; } = null!;
    public static SatchelService Satchel { get; set; } = null!;
    public static EffectService Effects { get; set; } = null!;

    public static World.WorldService World { get; set; } = null!;

    /// <summary>The asset the base pack fills with its row strings (names, hints, letters), already translated by CP.</summary>
    public const string StringsAsset = Ids.KeyPrefix + "Strings";

    /// <summary>
    /// A translated UI string (every player-facing string is i18n, doc 11 §6): the mod's own i18n first, then the
    /// content packs' row strings, so a pack's <c>NameKey</c> translates with the pack.
    /// </summary>
    public static string T(string key, object? tokens = null)
    {
        Translation own = Helper.Translation.Get(key, tokens);
        if (own.HasValue())
            return own.ToString();
        try
        {
            if (StardewValley.Game1.content?.Load<Dictionary<string, string>>(StringsAsset) is { } strings && strings.TryGetValue(key, out string? text))
                return Fill(text, tokens);
        }
        catch (Exception)
        {
            // before the asset exists (title screen): fall through
        }
        return own.ToString();
    }

    /// <summary>Whether a key has text in either source.</summary>
    public static bool HasT(string key)
    {
        if (Helper.Translation.Get(key).HasValue())
            return true;
        try
        {
            return StardewValley.Game1.content?.Load<Dictionary<string, string>>(StringsAsset)?.ContainsKey(key) == true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static string Fill(string text, object? tokens)
    {
        if (tokens is null)
            return text;
        foreach (var property in tokens.GetType().GetProperties())
            text = text.Replace("{{" + property.Name + "}}", property.GetValue(tokens)?.ToString() ?? "", StringComparison.OrdinalIgnoreCase);
        return text;
    }
}

/// <summary>The player's config.json, also on the Generic Mod Config Menu page when GMCM is installed (doc 16 §15).</summary>
internal sealed class ModConfig
{
    /// <summary>Trace every resolver decision, Bench attempt and Automate load at Debug level.</summary>
    public bool Verbose { get; set; }

    /// <summary>Opens the codex; unbound by default (doc 16: keys unbound, reached through the Satchel).</summary>
    public SButton CodexKey { get; set; } = SButton.None;

    /// <summary>Show the Bench's block outline while the Satchel is held.</summary>
    public bool ShowOverlay { get; set; } = true;

    /// <summary>Discovery toasts: All, FirstOnly, or None (doc 16 §15).</summary>
    public string Toasts { get; set; } = "All";

    /// <summary>
    /// How long breaking an item down takes, as a percent of each apparatus's own time (Athanor 120 minutes,
    /// Calcinator 30): 50 halves it, 200 doubles it. 10 to 300; every run still takes at least 10 minutes.
    /// </summary>
    public int DecomposeTimePercent { get; set; } = 100;

    /// <summary>The Element row in item tooltips: Always, WithLens (only while holding the Assayer's Lens), or Never (doc 16 §11).</summary>
    public string ElementRow { get; set; } = "Always";
}
