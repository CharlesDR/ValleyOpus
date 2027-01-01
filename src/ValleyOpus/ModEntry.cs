using HarmonyLib;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using ValleyOpus.Blocks;
using ValleyOpus.Diagnostics;
using ValleyOpus.Effects;
using ValleyOpus.Framework;
using ValleyOpus.Machines;
using ValleyOpus.Satchel;
using ValleyOpus.Skill;
using ValleyOpus.Spikes;
using ValleyOpus.State;
using ValleyOpus.UI;

namespace ValleyOpus;

/// <summary>
/// The SMAPI entry point. Build 0.1.1 (batch B3, the Spring playtest): the adapter modules of doc 09 §3 behind the
/// engine, built around the Alchemy Bench and its block, with the Spring workshop and the remaining spike commands.
/// </summary>
public sealed class ModEntry : Mod
{
    public override void Entry(IModHelper helper)
    {
        var log = new SmapiLog(this.Monitor);
        ModServices.Helper = helper;
        ModServices.Monitor = this.Monitor;
        ModServices.Manifest = this.ModManifest;
        ModServices.Log = log;
        ModServices.Config = helper.ReadConfig<ModConfig>();
        log.Verbose = ModServices.Config.Verbose;

        helper.Events.GameLoop.SaveLoaded += this.OnSaveLoaded; // first, so the registries load before the services read them

        ModServices.Content = new GameContent(helper, log);
        ModServices.Farm = new FarmState(helper, log);
        _ = new WorldMigration(helper, log); // after FarmState: the Bench redesign's world step (doc 17 §5h)
        ModServices.Skill = new AlchemySkill(log);
        ModServices.Blocks = new BlockService(helper, log);
        ModServices.Machines = new MachineService(helper, log);
        ModServices.Satchel = new SatchelService(helper, log);
        ModServices.Effects = new EffectService(log);
        _ = new VialService(helper, log);
        ModServices.World = new World.WorldService(helper, log);
        _ = new HudOverlay(helper);
        _ = new Commands(helper, this.Monitor);
        _ = new SpikeRunner(helper, this.Monitor, new ISpike[] { new BuildingSpike(), new PerfSpike(helper), new EffectsSpike() });

        var harmony = new Harmony(this.ModManifest.UniqueID);
        MachineService.Patch(harmony, this.Monitor);
        AutomatePatch.Patch(harmony, helper, log);
        SatchelService.Patch(harmony);
        EffectService.Patch(harmony);
        VialService.Patch(harmony, log);
        ProfileTooltip.Patch(harmony);
        World.Npcs.Patch(harmony);
        World.Workshop.Register(helper);
        World.StarterQuests.Register(helper);
        SliceReport.Register(helper);

        AlchemySkill.Register();
        Neighbours.RegisterQueries();
        ModServices.Content.Reloaded += Neighbours.ClearCache;

        helper.Events.GameLoop.GameLaunched += this.OnGameLaunched;
        helper.Events.GameLoop.ReturnedToTitle += (_, _) => BenchMenu.ResetSession();
        helper.Events.GameLoop.DayStarted += this.OnDayStarted;
    }

    private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
    {
        this.Monitor.Log($"ValleyOpus {this.ModManifest.Version}: test build. Type 'valleyopus_dev on' then 'valleyopus_dev kit' to start, or see TESTING.md.", LogLevel.Info);
        this.Monitor.Log("Automate runs ValleyOpus machines through its generic handler; processes drawn at the Bench set their tasks (D25, D30).", LogLevel.Trace);
        AlchemySkill.CreateIcons();
        ConfigMenu.Register(this.Helper, this.ModManifest);
    }

    /// <summary>Morning catch-up: level recipes already earned, and the containers the Bench recipe teaches (D38).</summary>
    private void OnDayStarted(object? sender, DayStartedEventArgs e)
    {
        Farmer who = Game1.player;
        ModServices.Skill.GrantLevelRecipes(who);
        if (who.craftingRecipes.ContainsKey(Engine.Model.Ids.RowPrefix + "AlchemyBench"))
        {
            foreach (string local in new[] { "EmptyElixirFlask", "EmptyPotionVial", "EmptyCoatingAmpule" })
                if (!who.craftingRecipes.ContainsKey(Engine.Model.Ids.RowPrefix + local))
                    who.craftingRecipes.Add(Engine.Model.Ids.RowPrefix + local, 0);
        }
    }

    private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
    {
        var timer = System.Diagnostics.Stopwatch.StartNew();
        _ = ModServices.Content.Load();
        this.Monitor.Log($"Resolver ready in {timer.ElapsedMilliseconds} ms.", LogLevel.Info);
    }
}
