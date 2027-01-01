using System.Collections;
using System.Reflection;
using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Inventories;
using ValleyOpus.Engine.Blocks;
using ValleyOpus.Framework;
using SObject = StardewValley.Object;

namespace ValleyOpus.Blocks;

/// <summary>
/// Patch 10 (doc 09 §14, D44, spike S23): keeps each drawn process to its own chests under Automate. The input half
/// runs inside our <c>AttemptAutoLoad</c> prefix (Automate loads our machines through it); the output half is a
/// prefix on Automate's private <c>MachineGroup.TryPushOutput</c>: a process's last machine stores only in its end
/// chest, and no machine of ours stores in another process's input chest. If Automate changes the method, the
/// patch logs one warning and Automate's own rules apply (the S23 fallback: mark input chests "don't store items here").
/// </summary>
internal static class AutomatePatch
{
    private static SmapiLog log = null!;
    private static bool warned;

    public static void Patch(Harmony harmony, IModHelper helper, SmapiLog smapiLog)
    {
        log = smapiLog;
        if (!helper.ModRegistry.IsLoaded(AutomateIds.ModId))
        {
            log.Warn("Automate isn't loaded. ValleyOpus needs it to run processes (D29); machines still work by hand.");
            return;
        }
        try
        {
            Type? group = AccessTools.TypeByName("Pathoschild.Stardew.Automate.Framework.MachineGroup");
            MethodInfo? push = group is null ? null : AccessTools.Method(group, "TryPushOutput");
            if (push is null)
            {
                log.Warn("Patch 10: Automate's MachineGroup.TryPushOutput wasn't found, so a process's outputs may land in any chest of the block. Mark input chests \"don't store items here\" in Automate's chest options as a workaround.");
                return;
            }
            string prefix = push.ReturnType == typeof(bool) ? nameof(PushPrefixBool) : nameof(PushPrefixVoid);
            harmony.Patch(push, prefix: new HarmonyMethod(typeof(AutomatePatch), prefix));
            log.Trace($"Patch 10 on {group!.FullName}.{push.Name} ({string.Join(", ", push.GetParameters().Select(p => p.ParameterType.Name + " " + p.Name))}).");
        }
        catch (Exception ex)
        {
            log.Error($"Patch 10 failed to apply; Automate's own chest rules apply. {ex.Message}");
        }
    }

    /// <summary>The input half: whether our machine may take from this inventory (called from the AttemptAutoLoad prefix).</summary>
    public static bool MayTakeFrom(SObject machine, GameLocation location, IInventory inventory)
    {
        if (BlockService.ChestTileOf(location, inventory) is not (int X, int Y) chest)
            return true; // not a chest here (a hopper's own, a mod's inventory): Automate's rules
        ProcessBook book = ModServices.Blocks.Processes(location);
        if (book.Processes.Count == 0)
            return true;
        IReadOnlyList<(int X, int Y)>? inputs = book.InputChestsFor(BlockService.Tile(machine));
        return inputs != null ? inputs.Contains(chest) : !book.IsInputChest(chest);
    }

    private static bool PushPrefixBool(object machine, object storage, object output, ref bool __result)
    {
        if (Redirect(machine, storage, output) is bool pushed)
        {
            __result = pushed;
            return false;
        }
        return true;
    }

    private static bool PushPrefixVoid(object machine, object storage, object output)
        => Redirect(machine, storage, output) is null;

    /// <summary>Pushes one of our machines' outputs itself, into the chests the process allows; null leaves it to Automate.</summary>
    private static bool? Redirect(object machine, object storage, object output)
    {
        try
        {
            if (Get(machine, "Location") is not GameLocation location || Get(machine, "TileArea") is not Rectangle area)
                return null;
            (int X, int Y) tile = (area.X, area.Y);
            if (BlockService.ObjectAt(location, tile) is not SObject obj || ModServices.Content.ApparatusOf(obj) is null)
                return null;
            ProcessBook book = ModServices.Blocks.Processes(location);
            if (book.Processes.Count == 0)
                return null;

            if (Get(storage, "InputContainers") is not IEnumerable containers || Get(output, "Sample") is not Item sample || Get(output, "Count") is not int before)
                return null;
            var allowed = new List<object>();
            foreach (object container in containers)
            {
                if (Get(container, "Location") is GameLocation where && !ReferenceEquals(where, location))
                    continue;
                if (Get(container, "TileArea") is Rectangle chestArea && book.MayStoreIn(tile, (chestArea.X, chestArea.Y)))
                    allowed.Add(container);
            }

            // Like Automate: chests already holding the item first, then the rest.
            foreach (object container in allowed.OrderBy(c => Holds(c, sample) ? 0 : 1))
            {
                if (Get(output, "Count") is int left && left <= 0)
                    break;
                AccessTools.Method(container.GetType(), "Store")?.Invoke(container, new[] { output });
            }
            return Get(output, "Count") is int after && after < before;
        }
        catch (Exception ex)
        {
            if (!warned)
            {
                warned = true;
                log.Error($"Patch 10 (outputs) failed; Automate's own chest rules apply until restart. {ex}");
            }
            return null;
        }
    }

    private static bool Holds(object container, Item sample)
        => Get(container, "Inventory") is IEnumerable items && items.OfType<Item>().Any(i => i.QualifiedItemId == sample.QualifiedItemId && i.Quality == sample.Quality);

    private static object? Get(object target, string property)
        => AccessTools.Property(target.GetType(), property)?.GetValue(target)
            ?? target.GetType().GetInterfaces().Select(i => i.GetProperty(property)).FirstOrDefault(p => p != null)?.GetValue(target);
}
