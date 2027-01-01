using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Internal;
using StardewValley.Inventories;
using ValleyOpus.Engine.Codex;
using ValleyOpus.Engine.Machines;
using ValleyOpus.Engine.Model;
using ValleyOpus.Engine.State;
using ValleyOpus.Framework;
using ValleyOpus.Machines;
using SObject = StardewValley.Object;

namespace ValleyOpus.State;

/// <summary>
/// The world half of doc 17 §5h (the Bench redesign), run once by the host after the farm envelope loads:
/// every Experiment Table becomes an Alchemy Bench on the same tile (and in every chest and inventory), each of our
/// objects' modData is brought to the current schema (recipe memory, pins and the locked flag dropped), and
/// outputs held in the old locked store go back into their machines as ready outputs, with their recipe recorded
/// as discovered. Then <see cref="FarmEnvelope.ObjectsMigratedTo"/> moves to the current object schema.
/// </summary>
internal sealed class WorldMigration
{
    private const string LegacyTableId = "(BC)" + Ids.RowPrefix + "ExperimentTable";
    private const string BenchId = "(BC)" + Ids.RowPrefix + "AlchemyBench";
    private const string LockedStoreId = Ids.RowPrefix + "LockedOutputs";
    private const string HeldOutputKey = Ids.KeyPrefix + "HeldOutput";

    private readonly SmapiLog log;

    public WorldMigration(IModHelper helper, SmapiLog log)
    {
        this.log = log;
        helper.Events.GameLoop.SaveLoaded += this.OnSaveLoaded; // after FarmState's handler, so the envelope is loaded
    }

    private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
    {
        if (!Context.IsMainPlayer || !ModServices.Farm.CanWrite)
            return;
        FarmEnvelope envelope = ModServices.Farm.Envelope;
        if (envelope.ObjectsMigratedTo >= ObjectData.CurrentSchemaVersion)
            return;
        try
        {
            this.Run();
            envelope.ObjectsMigratedTo = ObjectData.CurrentSchemaVersion;
        }
        catch (Exception ex)
        {
            // Left at the old version, so the next load tries again; nothing here deletes an item.
            this.log.Error($"The world save step for the Bench redesign failed; it will try again next load. {ex}");
        }
    }

    private void Run()
    {
        Inventory store = Game1.player.team.GetOrCreateGlobalInventory(LockedStoreId);
        int benches = 0, objects = 0, returned = 0;

        Utility.ForEachLocation(location =>
        {
            foreach (var pair in location.objects.Pairs.ToList())
            {
                SObject obj = pair.Value;
                if (obj.QualifiedItemId == LegacyTableId)
                {
                    var bench = (SObject)ItemRegistry.Create(BenchId);
                    bench.TileLocation = pair.Key;
                    location.objects[pair.Key] = bench;
                    benches++;
                    continue;
                }
                if (ModServices.Content.ApparatusOf(obj) is null)
                    continue;
                if (obj.modData.TryGetValue(HeldOutputKey, out string? entry))
                {
                    if (this.ReturnHeld(obj, entry, store))
                        returned++;
                }
                var data = obj.modData.Pairs.ToDictionary(p => p.Key, p => p.Value);
                if (ObjectData.Migrate(data))
                {
                    foreach (string key in obj.modData.Keys.Where(k => k.StartsWith(Ids.KeyPrefix, StringComparison.Ordinal) && !data.ContainsKey(k)).ToList())
                        obj.modData.Remove(key);
                    foreach ((string key, string value) in data)
                        obj.modData[key] = value;
                    objects++;
                }
            }
            return true;
        }, includeInteriors: true, includeGenerated: false);

        // Tables carried or stored anywhere else (chests, inventories, the Satchel, machines) become Benches too.
        int carried = 0;
        Utility.ForEachItemContext((in ForEachItemContext context) =>
        {
            if (context.Item.QualifiedItemId == LegacyTableId)
            {
                Item bench = ItemRegistry.Create(BenchId, context.Item.Stack);
                context.ReplaceItemWith(bench);
                carried += bench.Stack;
            }
            return true;
        });

        // Anything left in the old store had no machine to go back to: hand it to the host.
        var leftovers = store.Where(i => i != null).ToList();
        foreach (Item item in leftovers)
        {
            store.Remove(item);
            item.modData.Remove(HeldOutputKey);
            MachineService.GiveOrDrop(Game1.MasterPlayer, item);
        }
        store.RemoveEmptySlots();

        this.log.Info($"Bench redesign save step: {benches} Experiment Table(s) placed as Alchemy Benches, {carried} carried or stored, {objects} machine(s) updated, {returned} held output(s) returned{(leftovers.Count > 0 ? $", {leftovers.Count} orphaned output(s) given to the host" : "")}.");
    }

    /// <summary>Puts a locked output back in its machine as a ready output, recording its recipe as discovered.</summary>
    private bool ReturnHeld(SObject machine, string entry, Inventory store)
    {
        machine.modData.Remove(HeldOutputKey);
        Item? output = store.FirstOrDefault(i => i != null && i.modData.TryGetValue(HeldOutputKey, out string? e) && e == entry);
        if (output is not SObject held)
        {
            this.log.Warn($"{machine.QualifiedItemId} at {machine.TileLocation} pointed to a held output that's gone; freeing the machine.");
            return false;
        }
        store.Remove(output);
        held.modData.Remove(HeldOutputKey);
        machine.heldObject.Value = held;
        machine.readyForHarvest.Value = true;
        machine.MinutesUntilReady = 0;
        MachineData state = MachineService.State(machine);
        if (state.Recipe is string recipe)
            ModServices.Farm.Record(Game1.getFarmerMaybeOffline(state.Owner) ?? Game1.MasterPlayer, new[] { CodexKeys.Recipe(recipe) });
        return true;
    }
}
