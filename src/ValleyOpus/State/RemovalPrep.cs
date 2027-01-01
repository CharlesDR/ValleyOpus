using StardewModdingAPI;
using StardewValley;
using StardewValley.Buildings;
using StardewValley.Inventories;
using StardewValley.Objects;
using ValleyOpus.Engine.Machines;
using ValleyOpus.Framework;
using ValleyOpus.Machines;
using SObject = StardewValley.Object;

namespace ValleyOpus.State;

/// <summary>
/// "Prepare for removal" (doc 17 §6), host only: every Satchel (offline farmhands' included), every machine tray and
/// every Lab's contents go into new chests beside the farmhouse, so nothing is left where the game can't reach it once
/// the mod is gone. Nothing is deleted. Worn trinkets and our fertilizer are left as they are in this build.
/// </summary>
internal static class RemovalPrep
{
    public static int Run(IMonitor monitor)
    {
        int moved = 0;

        // 1. Satchels: one batch of chests per player.
        foreach (Farmer who in Game1.getAllFarmers())
        {
            Inventory bag = ModServices.Satchel.Inventory(who);
            List<Item> items = bag.Where(i => i != null).ToList();
            bag.Clear();
            if (items.Count == 0)
                continue;
            int chests = BuildingStrip.PlaceInChests(items);
            monitor.Log($"Prepare for removal: {who.Name}'s Satchel, {items.Count} stack(s) into {chests} chest(s).", LogLevel.Info);
            moved += items.Count;
        }

        // 2. Machine trays: whatever is staged in our machines, everywhere.
        var trayItems = new List<Item>();
        Utility.ForEachLocation(location =>
        {
            foreach (SObject obj in location.objects.Values)
            {
                if (ModServices.Content.ApparatusOf(obj) is null)
                    continue;
                MachineData state = MachineService.State(obj);
                if (state.TrayId is null)
                    continue;
                Inventory tray = MachineService.Tray(obj, state, create: false);
                trayItems.AddRange(tray.Where(i => i != null));
                tray.Clear();
            }
            return true;
        });
        if (trayItems.Count > 0)
            monitor.Log($"Prepare for removal: machine trays, {trayItems.Count} stack(s) into {BuildingStrip.PlaceInChests(trayItems)} chest(s).", LogLevel.Info);
        moved += trayItems.Count;

        // 3. Labs: their machines, chests and furniture come out; the empty building stays until the mod is removed.
        foreach (Building lab in Game1.getFarm().buildings.Where(BuildingStrip.IsOurs).ToList())
        {
            List<Item> items = BuildingStrip.Contents(lab).ToList();
            if (lab.GetIndoors() is GameLocation indoors)
            {
                indoors.objects.Clear();
                indoors.furniture.Clear();
            }
            if (items.Count == 0)
                continue;
            monitor.Log($"Prepare for removal: {lab.buildingType.Value} at {lab.tileX.Value},{lab.tileY.Value}, {items.Count} item(s) into {BuildingStrip.PlaceInChests(items)} chest(s).", LogLevel.Info);
            moved += items.Count;
        }
        return moved;
    }
}
