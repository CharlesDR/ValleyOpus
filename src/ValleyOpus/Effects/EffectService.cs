using HarmonyLib;
using StardewValley;
using StardewValley.GameData.Buffs;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using ValleyOpus.Engine.Model;
using ValleyOpus.Framework;
using SObject = StardewValley.Object;

namespace ValleyOpus.Effects;

/// <summary>
/// The <c>Effects</c> module (doc 15): Undine's Gift on the watering can, our fertilizers through vanilla's fertilizer
/// queries, and the Blacksmith bonus on our metal bars (Charles, option A). The vials' own effects are in
/// <see cref="VialService"/>; the Smaltum dye needs no code (plain <c>Data/Objects</c> tags).
/// </summary>
internal sealed class EffectService
{
    public const string MetalBarTag = "valleyopus_metal_bar";
    private const int BlacksmithProfession = 20;

    private static int waterBefore = -1;
    private readonly SmapiLog log;

    public EffectService(SmapiLog log) => this.log = log;

    private static EffectService Self => ModServices.Effects;

    public static void Patch(Harmony harmony)
    {
        harmony.Patch(AccessTools.Method(typeof(WateringCan), nameof(WateringCan.DoFunction)),
            prefix: new HarmonyMethod(typeof(EffectService), nameof(WaterPrefix)),
            postfix: new HarmonyMethod(typeof(EffectService), nameof(WaterPostfix)));
        harmony.Patch(AccessTools.Method(typeof(HoeDirt), nameof(HoeDirt.GetFertilizerSpeedBoost)),
            postfix: new HarmonyMethod(typeof(EffectService), nameof(SpeedPostfix)));
        harmony.Patch(AccessTools.Method(typeof(HoeDirt), nameof(HoeDirt.GetFertilizerQualityBoostLevel)),
            postfix: new HarmonyMethod(typeof(EffectService), nameof(QualityPostfix)));
        harmony.Patch(AccessTools.Method(typeof(HoeDirt), nameof(HoeDirt.GetFertilizerWaterRetentionChance)),
            postfix: new HarmonyMethod(typeof(EffectService), nameof(RetentionPostfix)));
        harmony.Patch(AccessTools.Method(typeof(SObject), nameof(SObject.sellToStorePrice)),
            postfix: new HarmonyMethod(typeof(EffectService), nameof(SellPricePostfix)));
    }

    // ── Undine's Gift: a share of waterings use no water (weak tier, doc 15 §3a) ──

    /// <summary>The chance of a free watering from an active custom buff with this handler, or 0.</summary>
    public static double HandlerChance(Farmer who, string handler)
    {
        // A vial's effect (doc 15a), then any Data/Buffs row that names the handler (a pack's kitchen drink).
        double best = VialService.Best(who, handler, "Chance") * VialService.Strength(who);
        IDictionary<string, BuffData> data = DataLoader.Buffs(Game1.content);
        foreach (string id in who.buffs.AppliedBuffs.Keys)
        {
            if (!data.TryGetValue(id, out BuffData? row) || row.CustomFields is null
                || !row.CustomFields.TryGetValue(GameContent.HandlerField, out string? name) || name != handler)
                continue;
            if (row.CustomFields.TryGetValue(Ids.KeyPrefix + "Chance", out string? raw) && double.TryParse(raw, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double chance))
                best = Math.Max(best, chance);
        }
        return best;
    }

    private static void WaterPrefix(WateringCan __instance) => waterBefore = __instance.WaterLeft;

    private static void WaterPostfix(WateringCan __instance, Farmer who)
    {
        try
        {
            if (waterBefore < 0 || __instance.WaterLeft >= waterBefore)
                return;
            double chance = HandlerChance(who, "UndinesGift");
            if (chance > 0 && Game1.random.NextDouble() < chance)
                __instance.WaterLeft = waterBefore;
        }
        catch (Exception ex)
        {
            Self.log.Error($"Undine's Gift failed: {ex}");
        }
        finally
        {
            waterBefore = -1;
        }
    }

    // ── Fertilizer (doc 15 §4) ───────────────────────────────────────────────────

    private static ProductUse? OurFertilizer(HoeDirt dirt)
    {
        string? value = dirt.fertilizer.Value;
        if (string.IsNullOrEmpty(value) || !value.Contains(Ids.RowPrefix, StringComparison.Ordinal) || ModServices.Content is null)
            return null;
        foreach (string id in value.Split(new[] { '|', ',' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (ModServices.Content.Registry.ProductForItem(ItemRegistry.QualifyItemId(id) ?? id)?.Use(UseKinds.Fertilizer) is { } use)
                return use;
        }
        return null;
    }

    private static void SpeedPostfix(HoeDirt __instance, ref float __result)
    {
        if (OurFertilizer(__instance) is { SpeedBoost: > 0 } use)
            __result = Math.Max(__result, (float)use.SpeedBoost);
    }

    private static void QualityPostfix(HoeDirt __instance, ref int __result)
    {
        if (OurFertilizer(__instance) is { QualityLevel: > 0 } use && Game1.random.NextDouble() < use.QualityChance)
            __result = Math.Max(__result, use.QualityLevel);
    }

    private static void RetentionPostfix(HoeDirt __instance, ref float __result)
    {
        if (OurFertilizer(__instance) is { WaterRetention: > 0 } use)
            __result = Math.Max(__result, (float)use.WaterRetention);
    }

    // ── Blacksmith on our metal bars (spike S16; Charles chose the small patch, option A) ──

    private static void SellPricePostfix(SObject __instance, long specificPlayerID, ref int __result)
    {
        if (__instance.Category == SObject.metalResources || !__instance.HasContextTag(MetalBarTag))
            return;
        Farmer who = specificPlayerID == -1 ? Game1.player : Game1.getFarmerMaybeOffline(specificPlayerID) ?? Game1.player;
        if (who.professions.Contains(BlacksmithProfession))
            __result = (int)(__result * 1.5f);
    }
}
