using HarmonyLib;
using StardewValley;
using ValleyOpus.Engine.Model;
using ValleyOpus.Framework;

namespace ValleyOpus.World;

/// <summary>
/// Our villagers' extra talk (doc 08a, doc 14 §4): once an NPC has said their line for the day, talking again with
/// empty hands gives one of their hints (doc 07 hint layer 5), at most one per NPC per day, or else opens their
/// shop (Tobin's). Gifts and the day's first line stay vanilla.
/// </summary>
internal static class Npcs
{
    private const string HintDayKey = Ids.KeyPrefix + "HintDay_";

    public static void Patch(Harmony harmony)
        => harmony.Patch(AccessTools.Method(typeof(NPC), nameof(NPC.checkAction)),
            prefix: new HarmonyMethod(typeof(Npcs), nameof(CheckActionPrefix)));

    private static bool CheckActionPrefix(NPC __instance, Farmer who, ref bool __result)
    {
        try
        {
            if (!__instance.Name.StartsWith(Ids.RowPrefix, StringComparison.Ordinal) || !who.IsLocalPlayer || who.ActiveObject != null
                || __instance.CurrentDialogue.Count > 0 || Game1.activeClickableMenu != null)
                return true;
            if (Talk(__instance, who))
            {
                __result = true;
                return false;
            }
        }
        catch (Exception ex)
        {
            ModServices.Log.Error($"Talking to {__instance.Name} failed: {ex}");
        }
        return true;
    }

    private static bool Talk(NPC npc, Farmer who)
    {
        string local = WorldService.Local(npc.Name);
        if (TryHint(npc, who, local))
            return true;
        if (DataLoader.Shops(Game1.content).ContainsKey(npc.Name))
            return Utility.TryOpenShopMenu(npc.Name, npc.Name);
        return false;
    }

    /// <summary>One hint a day from an NPC channel, for a target the farm hasn't discovered.</summary>
    private static bool TryHint(NPC npc, Farmer who, string channel)
    {
        string key = HintDayKey + channel;
        int day = (int)Game1.stats.DaysPlayed;
        if (who.modData.TryGetValue(key, out string? last) && last == day.ToString())
            return false;
        List<HintRow> hints = ModServices.World.AvailableHints(channel);
        if (hints.Count == 0)
            return false;
        who.modData[key] = day.ToString();
        string text = ModServices.World.Reveal(who, hints[0]);
        npc.CurrentDialogue.Push(new Dialogue(npc, null, text));
        Game1.drawDialogue(npc);
        return true;
    }
}
