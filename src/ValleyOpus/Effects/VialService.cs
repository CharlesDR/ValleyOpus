using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Microsoft.Xna.Framework;
using Netcode;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Buffs;
using StardewValley.Locations;
using StardewValley.Menus;
using StardewValley.Monsters;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using ValleyOpus.Engine.Codex;
using ValleyOpus.Engine.Model;
using ValleyOpus.Framework;
using ValleyOpus.UI;
using SObject = StardewValley.Object;

namespace ValleyOpus.Effects;

/// <summary>
/// Vials at work (doc 15 §2a, doc 15a): drinking a potion or an elixir, coating a melee weapon, and the handlers behind
/// each bonus. A potion is its own buff (or instant), the elixir has one shared buff slot, and a coating lives in the
/// weapon's <c>modData</c> for 6 in-game hours. Stats ride on vanilla buffs; everything else is a handler here, keyed by
/// the <c>Effects</c> row's <c>Handler</c> (<see cref="EffectHandlers"/>). Every handler runs for the local player only,
/// and each Harmony patch is applied on its own, so one that fails to apply turns off only its own bonuses.
/// </summary>
internal sealed class VialService
{
    public const string ElixirBuffId = Ids.RowPrefix + "Elixir";
    public const string CoatingBuffId = Ids.RowPrefix + "Coating";
    private const string CoatKey = Ids.KeyPrefix + "Coating";
    private const string CoatDayKey = Ids.KeyPrefix + "CoatingDay";
    private const string CoatEndKey = Ids.KeyPrefix + "CoatingEnd";
    private const string DreamKey = Ids.KeyPrefix + "LunarDream";
    private const float MsPerGameMinute = 700f;

    /// <summary>Vanilla debuff IDs (Data/Buffs) the immunity and cleanse handlers name.</summary>
    private static readonly Dictionary<string, string> DebuffIds = new(StringComparer.OrdinalIgnoreCase)
    {
        ["goblinscurse"] = "12", ["slimed"] = "13", ["jinxed"] = "14", ["tipsy"] = "17", ["burnt"] = "18",
        ["frozen"] = "19", ["nauseous"] = "25", ["darkness"] = "26", ["weakness"] = "27",
    };

    private static readonly string[] Ores = { "(O)378", "(O)380", "(O)384", "(O)386" };

    private static readonly Dictionary<string, string> NodeOre = new()
    {
        ["(O)751"] = "(O)378", ["(O)849"] = "(O)378", ["(O)290"] = "(O)380", ["(O)850"] = "(O)380",
        ["(O)764"] = "(O)384", ["(O)VolcanoGoldNode"] = "(O)384", ["(O)765"] = "(O)386",
    };

    private static VialService self = null!;
    private static int guard; // our own follow-up hits: they don't trigger on-hit effects again

    private readonly IModHelper helper;
    private readonly SmapiLog log;

    /// <summary>Per player: the vial effects behind each of our buffs (potion IDs, the elixir, the held coating).</summary>
    private readonly Dictionary<long, Dictionary<string, List<EffectRow>>> active = new();
    private readonly Dictionary<Monster, MonsterStatus> statuses = new();
    private readonly List<PendingHit> pending = new();
    private readonly List<Blast> blasts = new();
    private readonly Dictionary<long, (int Stacks, double Last)> momentum = new();
    private readonly Dictionary<long, Dictionary<int, double>> xpFractions = new();
    private readonly Dictionary<string, int> lastBuffMs = new();
    private readonly ConditionalWeakTable<TemporaryAnimatedSprite, object> fusedBombs = new();
    private readonly HashSet<string> failed = new();
    private (MeleeWeapon Weapon, string Vial, double Until)? pendingReplace;
    private (GameLocation Location, Vector2 Tile)? ladderStone;
    private float lastBite = -1;
    private string? heldCoating;

    public VialService(IModHelper helper, SmapiLog log)
    {
        self = this;
        this.helper = helper;
        this.log = log;
        helper.Events.GameLoop.UpdateTicked += this.OnUpdateTicked;
        helper.Events.GameLoop.DayStarted += this.OnDayStarted;
        helper.Events.GameLoop.DayEnding += this.OnDayEnding;
        helper.Events.Input.ButtonPressed += this.OnButtonPressed;
        helper.Events.Player.Warped += this.OnWarped;
        helper.Events.World.ObjectListChanged += this.OnObjectListChanged;
        helper.Events.World.TerrainFeatureListChanged += this.OnTerrainFeatureListChanged;
        helper.Events.Display.RenderedWorld += this.OnRenderedWorld;
    }

    private static double Now => Game1.currentGameTime?.TotalGameTime.TotalMilliseconds ?? 0;

    // ── Patches (doc 09 §6: patches 11 and 12, and the H effects of doc 15a) ─────────────

    public static void Patch(Harmony harmony, SmapiLog log)
    {
        void Try(string name, Action apply)
        {
            try
            {
                apply();
            }
            catch (Exception ex)
            {
                log.Error($"Vials: couldn't patch {name}; the bonuses that need it are off. {ex.Message}");
            }
        }

        Try("Farmer.doneEating", () => harmony.Patch(AccessTools.Method(typeof(Farmer), nameof(Farmer.doneEating)),
            prefix: new HarmonyMethod(typeof(VialService), nameof(EatPrefix)), postfix: new HarmonyMethod(typeof(VialService), nameof(EatPostfix))));
        Try("GameLocation.damageMonster", () =>
        {
            MethodInfo method = typeof(GameLocation).GetMethods(BindingFlags.Instance | BindingFlags.Public)
                .Where(m => m.Name == nameof(GameLocation.damageMonster)).OrderByDescending(m => m.GetParameters().Length).First();
            harmony.Patch(method, prefix: new HarmonyMethod(typeof(VialService), nameof(DamagePrefix)),
                finalizer: new HarmonyMethod(typeof(VialService), nameof(DamageFinalizer)));
        });
        Try("Farmer.takeDamage", () => harmony.Patch(AccessTools.Method(typeof(Farmer), nameof(Farmer.takeDamage)),
            prefix: new HarmonyMethod(typeof(VialService), nameof(HurtPrefix)), postfix: new HarmonyMethod(typeof(VialService), nameof(HurtPostfix))));
        Try("Farmer.gainExperience", () => harmony.Patch(AccessTools.Method(typeof(Farmer), nameof(Farmer.gainExperience)),
            prefix: new HarmonyMethod(typeof(VialService), nameof(XpPrefix))));
        Try("Pickaxe.DoFunction", () => harmony.Patch(AccessTools.Method(typeof(Pickaxe), nameof(Pickaxe.DoFunction)),
            postfix: new HarmonyMethod(typeof(VialService), nameof(PickaxePostfix))));
        Try("Object.performObjectDropInAction", () => harmony.Patch(AccessTools.Method(typeof(SObject), nameof(SObject.performObjectDropInAction)),
            postfix: new HarmonyMethod(typeof(VialService), nameof(DropInPostfix))));
        Try("GameLocation.explode", () => harmony.Patch(AccessTools.Method(typeof(GameLocation), nameof(GameLocation.explode)),
            prefix: new HarmonyMethod(typeof(VialService), nameof(ExplodePrefix))));
        Try("MeleeWeapon.getDescription", () => harmony.Patch(AccessTools.Method(typeof(MeleeWeapon), nameof(MeleeWeapon.getDescription)),
            postfix: new HarmonyMethod(typeof(VialService), nameof(DescriptionPostfix))));
    }

    private void Fail(string what, Exception ex)
    {
        if (this.failed.Add(what))
            this.log.Error($"Vials: {what} failed; it stays off until the game restarts if it keeps failing. {ex}");
    }

    // ── Which effects are active ───────────────────────────────────────────────────

    private Dictionary<string, List<EffectRow>> ActiveMap(Farmer who)
    {
        if (!this.active.TryGetValue(who.UniqueMultiplayerID, out var map))
            this.active[who.UniqueMultiplayerID] = map = new Dictionary<string, List<EffectRow>>();
        return map;
    }

    /// <summary>The rows of every vial buff the player has now (potions, the elixir, the held weapon's coating).</summary>
    private IEnumerable<EffectRow> Active(Farmer who)
    {
        if (!this.active.TryGetValue(who.UniqueMultiplayerID, out var map))
            yield break;
        foreach ((string buffId, List<EffectRow> rows) in map)
        {
            if (!who.buffs.AppliedBuffs.ContainsKey(buffId))
                continue;
            foreach (EffectRow row in rows)
                yield return row;
        }
    }

    private EffectRow? Find(Farmer who, string handler) => this.Active(who).FirstOrDefault(r => r.Handler == handler);

    /// <summary>The largest value of a handler's param among the active effects, or 0.</summary>
    public static double Best(Farmer who, string handler, string key)
    {
        double best = 0;
        foreach (EffectRow row in self.Active(who))
            if (row.Handler == handler)
                best = Math.Max(best, Param(row, key, 0));
        return best;
    }

    /// <summary>Quintessence: the player's other alchemical effects are stronger (doc 15 §3, Aether's signature).</summary>
    public static double Strength(Farmer who) => 1 + Best(who, EffectHandlers.Quintessence, "Bonus");

    private static double Param(EffectRow row, string key, double fallback)
        => row.Params.TryGetValue(key, out string? raw) && double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ? value : fallback;

    private static string Text(EffectRow row, string key) => row.Params.TryGetValue(key, out string? raw) ? raw : "";

    private static bool Roll(double chance, double strength) => chance > 0 && Game1.random.NextDouble() < chance * strength;

    private static List<EffectRow> Rows(IEnumerable<string> ids)
    {
        var rows = new List<EffectRow>();
        foreach (string id in ids)
            if (ModServices.Content.Registry.Effects.TryGet(id, out EffectRow row))
                rows.Add(row);
        return rows;
    }

    /// <summary>Skill XP bonus for the Alchemy skill, which SpaceCore grants outside vanilla's experience call.</summary>
    public static double XpBonus(Farmer who) => Best(who, EffectHandlers.XpBoost, "Bonus") * Strength(who);

    // ── Drinking ───────────────────────────────────────────────────────────────────

    private static void EatPrefix(Farmer __instance, out Item? __state) => __state = __instance.itemToEat;

    private static void EatPostfix(Farmer __instance, Item? __state)
    {
        try
        {
            if (__instance.IsLocalPlayer && __state is SObject eaten && ModServices.Content?.Registry is not null)
                self.Consumed(__instance, eaten);
        }
        catch (Exception ex)
        {
            self.Fail("drinking a vial", ex);
        }
    }

    /// <summary>Drinks a vial as if eaten (spike S15 and the console).</summary>
    public static void Drink(Farmer who, SObject vial) => self.Consumed(who, vial);

    private void Consumed(Farmer who, SObject eaten)
    {
        // Savour (Sal Marinum's elixir): cooked food restores more.
        double savour = Best(who, EffectHandlers.Savour, "Bonus") * Strength(who);
        if (savour > 0 && eaten.Category == SObject.CookingCategory)
        {
            who.Stamina = Math.Min(who.MaxStamina, who.Stamina + (float)(eaten.staminaRecoveredOnConsumption() * savour));
            who.health = Math.Min(who.maxHealth, who.health + (int)Math.Round(eaten.healthRecoveredOnConsumption() * savour));
        }

        if (ModServices.Content.Registry.ProductForItem(eaten.QualifiedItemId)?.Use(UseKinds.Edible) is not { Slot: not null } use)
            return;
        List<EffectRow> rows = Rows(use.Effects);
        double strength = Strength(who);
        foreach (EffectRow row in rows)
            this.Instant(who, row, strength);

        bool elixir = use.Slot == VialForms.Elixir;
        if (!elixir && use.Seconds <= 0)
            return;
        string buffId = elixir ? ElixirBuffId : eaten.ItemId;
        int ms = elixir ? (int)(Math.Max(1, use.Minutes > 0 ? use.Minutes : 480) * MsPerGameMinute) : Math.Min(30, use.Seconds) * 1000;
        this.ApplyBuff(who, buffId, eaten.QualifiedItemId, ms, rows, strength, visible: true);
        this.ActiveMap(who)[buffId] = rows;
        this.log.Trace($"Vials: {who.Name} drank {eaten.QualifiedItemId} ({(elixir ? "elixir" : "potion")}, {ms / 1000} s).");
    }

    private void ApplyBuff(Farmer who, string buffId, string vialItemId, int ms, IEnumerable<EffectRow> rows, double strength, bool visible, string? suffix = null)
    {
        var effects = new BuffEffects();
        foreach (EffectRow row in rows)
            foreach ((string stat, double value) in row.Stats)
                AddStat(effects, stat, value * strength);
        var data = ItemRegistry.GetDataOrErrorItem(vialItemId);
        string name = data.DisplayName + (suffix ?? "");
        var buff = new Buff(buffId, Ids.ModId, data.DisplayName, ms, data.GetTexture(), data.SpriteIndex, effects, false, name, data.Description);
        if (!visible)
            Reflect.Set(buff, "visible", false);
        who.applyBuff(buff);
    }

    private static void AddStat(BuffEffects effects, string stat, double value)
    {
        if (AccessTools.Field(typeof(BuffEffects), stat)?.GetValue(effects) is NetFloat field)
            field.Value += (float)value;
    }

    private static IEnumerable<NetFloat> StatFields(BuffEffects effects)
        => typeof(BuffEffects).GetFields(BindingFlags.Instance | BindingFlags.Public).Select(f => f.GetValue(effects)).OfType<NetFloat>();

    /// <summary>A potion's instant part: restores, cleanses, bursts and pulls (doc 15a potions).</summary>
    private void Instant(Farmer who, EffectRow row, double strength)
    {
        GameLocation? loc = who.currentLocation;
        switch (row.Handler)
        {
            case EffectHandlers.Restore:
                if (Text(row, "Full") == "true")
                {
                    who.Stamina = who.MaxStamina;
                    who.health = who.maxHealth;
                }
                double energy = Param(row, "Energy", 0);
                if (Param(row, "EarlyEnergy", 0) > 0 && Game1.timeOfDay < Param(row, "EarlyBefore", 900))
                    energy = Param(row, "EarlyEnergy", 0);
                if (energy > 0)
                    who.Stamina = Math.Min(who.MaxStamina, who.Stamina + (float)(energy * strength));
                double health = Param(row, "Health", 0);
                if (health > 0)
                    who.health = Math.Min(who.maxHealth, who.health + (int)Math.Round(health * strength));
                foreach (string name in Text(row, "Cleanse").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    if (DebuffIds.TryGetValue(name, out string? id))
                        who.buffs.Remove(id);
                break;

            case EffectHandlers.ExtendFood:
                foreach (string id in new[] { "food", "drink" })
                    if (who.buffs.AppliedBuffs.TryGetValue(id, out Buff? buff) && buff.millisecondsDuration > 0)
                        buff.millisecondsDuration += (int)(Param(row, "Minutes", 60) * strength * MsPerGameMinute);
                break;

            case EffectHandlers.Volatile:
                double scale = 1 + (Param(row, "Scale", 1.5) - 1) * strength;
                foreach (Buff buff in who.buffs.AppliedBuffs.Values.ToList())
                {
                    List<NetFloat> stats = StatFields(buff.effects).Where(f => f.Value != 0).ToList();
                    if (stats.Count == 0 || stats.Any(f => f.Value < 0) || buff.millisecondsDuration <= 0)
                        continue;
                    foreach (NetFloat stat in stats)
                        stat.Value *= (float)scale;
                    buff.millisecondsDuration = (int)(buff.millisecondsDuration * Param(row, "Time", 0.5));
                    who.buffs.Remove(buff.id);
                    who.applyBuff(buff); // re-applied, so the player's totals pick up the new stats
                }
                break;

            case EffectHandlers.Burst when loc != null:
                int radius = (int)Param(row, "Radius", 2);
                int damage = (int)(Param(row, "Damage", 20) * strength);
                foreach (Monster m in Near(loc, who.getStandingPosition(), radius).ToList())
                    FollowHit(loc, m, damage, who);
                Fx(loc, who.getStandingPosition(), Color.OrangeRed, radius);
                loc.playSound("fireball");
                break;

            case EffectHandlers.Stun when loc != null:
                foreach (Monster m in Near(loc, who.getStandingPosition(), Param(row, "Radius", 3)))
                    SetStun(m, (int)(Param(row, "Ms", 1500) * strength));
                Fx(loc, who.getStandingPosition(), Color.LightYellow, (int)Param(row, "Radius", 3));
                loc.playSound("wand");
                break;

            case EffectHandlers.ShredArea when loc != null:
                foreach (Monster m in Near(loc, who.getStandingPosition(), Param(row, "Radius", 2)))
                    this.Status(m, loc, who).AddShred((int)Param(row, "Amount", 2), (int)Param(row, "Amount", 2), Now + Param(row, "Ms", 10000) * strength);
                Fx(loc, who.getStandingPosition(), Color.YellowGreen, (int)Param(row, "Radius", 2));
                loc.playSound("slimeHit");
                break;

            case EffectHandlers.Smoke when loc != null:
                foreach (Monster m in Near(loc, who.getStandingPosition(), Param(row, "Radius", 4)))
                    this.Status(m, loc, who).LoseTrack(Now + Param(row, "Ms", 5000) * strength);
                Fx(loc, who.getStandingPosition(), Color.DimGray, (int)Param(row, "Radius", 4));
                loc.playSound("fireball");
                break;

            case EffectHandlers.Pull when loc != null:
                double reach = Param(row, "Radius", 8) * 64 * strength;
                Vector2 to = who.getStandingPosition();
                foreach (Debris debris in loc.debris)
                {
                    if (debris.item is null && string.IsNullOrEmpty(Reflect.Get<NetString>(debris, "itemId")?.Value))
                        continue;
                    foreach (Chunk chunk in debris.Chunks)
                        if (Vector2.Distance(chunk.position.Value, to) <= reach)
                            chunk.position.Value = to;
                }
                loc.playSound("wand");
                break;
        }
    }

    // ── Every tick: immunities, timers, conditional stats, lights, bombs, fishing, the held coating, monster statuses ──

    private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
    {
        if (!Context.IsWorldReady || ModServices.Content?.Registry is null)
            return;
        Farmer who = Game1.player;
        try
        {
            this.TickPlayer(who, e.Ticks);
        }
        catch (Exception ex)
        {
            this.Fail("the vial timers", ex);
        }
        try
        {
            this.TickMonsters(who, e.IsMultipleOf(60));
        }
        catch (Exception ex)
        {
            this.Fail("the coating effects on monsters", ex);
        }
    }

    private void TickPlayer(Farmer who, uint ticks)
    {
        // Forget buffs that ended.
        if (this.active.TryGetValue(who.UniqueMultiplayerID, out var map))
            foreach (string id in map.Keys.Where(id => !who.buffs.AppliedBuffs.ContainsKey(id)).ToList())
                if (id != CoatingBuffId || this.heldCoating is null)
                    map.Remove(id);

        this.TickCoating(who);
        List<EffectRow> rows = this.Active(who).ToList();

        foreach (EffectRow row in rows.Where(r => r.Handler == EffectHandlers.Immune))
            foreach (string name in Text(row, "Buffs").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                if (DebuffIds.TryGetValue(name, out string? id) && who.buffs.AppliedBuffs.ContainsKey(id))
                    who.buffs.Remove(id);

        // Fixative: food and drink timers run slower (weak) or stop, and debuffs run faster (strong).
        EffectRow? fix = rows.Where(r => r.Handler == EffectHandlers.Fixative).OrderBy(r => Param(r, "Rate", 0.5)).FirstOrDefault();
        foreach ((string id, Buff buff) in who.buffs.AppliedBuffs)
        {
            bool food = id is "food" or "drink";
            bool debuff = DebuffIds.ContainsValue(id);
            if ((!food && !debuff) || buff.millisecondsDuration <= 0)
                continue;
            if (fix != null && this.lastBuffMs.TryGetValue(id, out int last))
            {
                int spent = last - buff.millisecondsDuration;
                if (spent is > 0 and < 5000)
                {
                    if (food)
                        buff.millisecondsDuration += (int)(spent * (1 - Param(fix, "Rate", 0.5)));
                    else if (Param(fix, "DebuffRate", 1) > 1)
                        buff.millisecondsDuration = Math.Max(1, buff.millisecondsDuration - (int)(spent * (Param(fix, "DebuffRate", 1) - 1)));
                }
            }
            this.lastBuffMs[id] = buff.millisecondsDuration;
        }

        // Conditional stats (Stormborn in the rain, Inner Fire in the cold): a hidden buff while the condition holds.
        if (ticks % 30 == 0)
            foreach (EffectRow row in this.WhenRows(who))
            {
                string subId = Ids.RowPrefix + "When_" + row.Id;
                bool holds = Holds(who, Text(row, "When"));
                bool has = who.buffs.AppliedBuffs.ContainsKey(subId);
                if (holds == has)
                    continue;
                if (!holds)
                {
                    who.buffs.Remove(subId);
                    continue;
                }
                var effects = new BuffEffects();
                foreach (string pair in Text(row, "Stats").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                {
                    string[] parts = pair.Split(':');
                    if (parts.Length == 2 && double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                        AddStat(effects, parts[0], value * Strength(who));
                }
                var sub = new Buff(subId, Ids.ModId, null, this.ParentMs(who, row), null, -1, effects, false, null, null);
                Reflect.Set(sub, "visible", false);
                who.applyBuff(sub);
            }

        this.TickGlow(who, rows.FirstOrDefault(r => r.Handler == EffectHandlers.Glow));
        if (rows.FirstOrDefault(r => r.Handler == EffectHandlers.ShortFuse) is EffectRow fuse && who.currentLocation != null)
            this.TickBombs(who, fuse);
        if (rows.FirstOrDefault(r => r.Handler == EffectHandlers.Tidewise) is EffectRow tide)
            this.TickFishing(who, Param(tide, "Bonus", 0.15) * Strength(who));
        if (this.ladderStone is null && who.currentLocation is MineShaft && rows.Any(r => r.Handler == EffectHandlers.LadderSense))
            this.PickLadderStone(who.currentLocation);
        this.blasts.RemoveAll(b => Now - b.At > 3000);
    }

    /// <summary>The WhenStats rows still running, and the hidden buffs of ones that ended removed.</summary>
    private IEnumerable<EffectRow> WhenRows(Farmer who)
    {
        List<EffectRow> rows = this.Active(who).Where(r => r.Handler == EffectHandlers.WhenStats).ToList();
        foreach (string id in who.buffs.AppliedBuffs.Keys.Where(k => k.StartsWith(Ids.RowPrefix + "When_", StringComparison.Ordinal)).ToList())
            if (rows.All(r => Ids.RowPrefix + "When_" + r.Id != id))
                who.buffs.Remove(id);
        return rows;
    }

    private int ParentMs(Farmer who, EffectRow row)
    {
        foreach ((string buffId, List<EffectRow> rows) in this.ActiveMap(who))
            if (rows.Contains(row) && who.buffs.AppliedBuffs.TryGetValue(buffId, out Buff? parent))
                return Math.Max(1000, parent.millisecondsDuration);
        return 60000;
    }

    private static bool Holds(Farmer who, string when)
    {
        GameLocation? loc = who.currentLocation;
        return when switch
        {
            "rain" => loc?.IsRainingHere() ?? Game1.isRaining,
            "cold" => Game1.currentSeason == "winter" || loc is MineShaft { mineLevel: >= 40 and < 80 },
            _ => false,
        };
    }

    private void TickGlow(Farmer who, EffectRow? glow)
    {
        string id = Ids.RowPrefix + "Glow_" + who.UniqueMultiplayerID;
        bool has = Game1.currentLightSources.TryGetValue(id, out LightSource? light);
        if (glow is null)
        {
            if (has)
                Game1.currentLightSources.Remove(id);
            return;
        }
        Vector2 at = new(who.Position.X + 21f, who.Position.Y + 64f);
        if (has && light != null)
            light.position.Value = at;
        else
            Game1.currentLightSources[id] = new LightSource(id, 1, at, (float)Param(glow, "Radius", 10), new Color(0, 50, 170), LightSource.LightContext.None, who.UniqueMultiplayerID);
    }

    private void TickBombs(Farmer who, EffectRow fuse)
    {
        foreach (TemporaryAnimatedSprite sprite in who.currentLocation.temporarySprites)
        {
            int radius = Reflect.Get<int>(sprite, "bombRadius");
            if (radius <= 0 || this.fusedBombs.TryGetValue(sprite, out _) || !ReferenceEquals(Reflect.Get<Farmer>(sprite, "owner"), who))
                continue;
            this.fusedBombs.Add(sprite, new object());
            Reflect.Set(sprite, "bombRadius", radius + (int)Param(fuse, "Radius", 1));
            int loops = Reflect.Get<int>(sprite, "totalNumberOfLoops");
            if (loops > 1)
                Reflect.Set(sprite, "totalNumberOfLoops", Math.Max(1, (int)Math.Round(loops * Param(fuse, "Fuse", 0.6))));
        }
    }

    private void TickFishing(Farmer who, double bonus)
    {
        if (who.CurrentTool is not FishingRod rod || !Reflect.Get<bool>(rod, "isFishing"))
        {
            this.lastBite = -1;
            return;
        }
        float bite = Reflect.Get<float>(rod, "timeUntilFishingBite");
        if (bite <= 0 || Reflect.Get<bool>(rod, "isNibbling") || Math.Abs(bite - this.lastBite) < 1)
            return;
        this.lastBite = (float)(bite * (1 - Math.Min(0.9, bonus)));
        Reflect.Set(rod, "timeUntilFishingBite", this.lastBite);
    }

    // ── Coatings (doc 15 §2a): on a melee weapon for 6 in-game hours or until the day ends ──────

    private static int MinutesNow => Game1.timeOfDay / 100 * 60 + Game1.timeOfDay % 100;

    /// <summary>The weapon's active coating (its vial item ID) and minutes left, or null.</summary>
    public static (string Vial, int MinutesLeft)? CoatingOf(Item? item)
    {
        if (item is not MeleeWeapon weapon || !weapon.modData.TryGetValue(CoatKey, out string? vial)
            || !weapon.modData.TryGetValue(CoatDayKey, out string? day) || day != Game1.Date.TotalDays.ToString(CultureInfo.InvariantCulture)
            || !weapon.modData.TryGetValue(CoatEndKey, out string? end) || !int.TryParse(end, out int endMinutes) || endMinutes <= MinutesNow)
            return null;
        return (vial, endMinutes - MinutesNow);
    }

    private static List<EffectRow> CoatingRows(Item? item)
        => CoatingOf(item) is { } coat && ModServices.Content.Registry.ProductForItem(coat.Vial)?.Use(UseKinds.Apply) is { } use ? Rows(use.Effects) : new List<EffectRow>();

    private static bool IsCoating(Item? item)
        => item is SObject && ModServices.Content?.Registry?.ProductForItem(item.QualifiedItemId)?.Use(UseKinds.Apply) is { Requires: "MeleeWeapon" };

    /// <summary>The held weapon's coating shows as a buff, and carries its stats (Gale, Steady Edge, Lodestone...).</summary>
    private void TickCoating(Farmer who)
    {
        var coat = CoatingOf(who.CurrentTool);
        string? key = coat is { } c ? c.Vial + "@" + who.CurrentTool.GetHashCode() : null;
        if (key == this.heldCoating && (key is null || who.buffs.AppliedBuffs.ContainsKey(CoatingBuffId)))
            return;
        who.buffs.Remove(CoatingBuffId);
        this.ActiveMap(who).Remove(CoatingBuffId);
        this.heldCoating = key;
        if (coat is null)
            return;
        List<EffectRow> rows = CoatingRows(who.CurrentTool);
        this.ApplyBuff(who, CoatingBuffId, coat.Value.Vial, (int)(coat.Value.MinutesLeft * MsPerGameMinute), rows, Strength(who), visible: true);
        this.ActiveMap(who)[CoatingBuffId] = rows;
    }

    /// <summary>Drop a coating on a melee weapon in the inventory, the way bait goes on a rod (doc 15 §2a).</summary>
    private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        if (!Context.IsWorldReady || e.Button is not (SButton.MouseLeft or SButton.ControllerA))
            return;
        try
        {
            Item? held;
            InventoryMenu? inventory;
            Action<Item?> setHeld;
            switch (Game1.activeClickableMenu)
            {
                case GameMenu menu when menu.GetCurrentPage() is InventoryPage page:
                    held = Game1.player.CursorSlotItem;
                    inventory = page.inventory;
                    setHeld = item => Game1.player.CursorSlotItem = item;
                    break;
                case ItemGrabMenu grab:
                    held = grab.heldItem;
                    inventory = grab.inventory;
                    setHeld = item => grab.heldItem = item;
                    break;
                default:
                    return;
            }
            if (!IsCoating(held) || inventory is null)
                return;
            Item? target = inventory.getItemAt(Game1.getMouseX(true), Game1.getMouseY(true));
            if (target is Slingshot)
            {
                this.helper.Input.Suppress(e.Button);
                Game1.showRedMessage(ModServices.T("coating.slingshot"));
                return;
            }
            if (target is not MeleeWeapon weapon || weapon.isScythe())
                return;
            this.helper.Input.Suppress(e.Button);
            if (CoatingOf(weapon) is { } old && !(this.pendingReplace is { } p && ReferenceEquals(p.Weapon, weapon) && p.Vial == held!.QualifiedItemId && p.Until > Now))
            {
                this.pendingReplace = (weapon, held!.QualifiedItemId, Now + 5000);
                Game1.showRedMessage(ModServices.T("coating.replace", new { old = MenuKit.ItemName(old.Vial) }));
                return;
            }
            this.pendingReplace = null;
            weapon.modData[CoatKey] = held!.QualifiedItemId;
            weapon.modData[CoatDayKey] = Game1.Date.TotalDays.ToString(CultureInfo.InvariantCulture);
            int minutes = ModServices.Content.Registry.ProductForItem(held.QualifiedItemId)?.Use(UseKinds.Apply)?.Minutes ?? 360;
            weapon.modData[CoatEndKey] = Math.Min(26 * 60, MinutesNow + (minutes > 0 ? minutes : 360)).ToString(CultureInfo.InvariantCulture);
            held.Stack--;
            if (held.Stack <= 0)
                setHeld(null);
            this.heldCoating = null;
            Game1.playSound("bubbles");
            Game1.addHUDMessage(new HUDMessage(ModServices.T("coating.applied", new { name = MenuKit.ItemName(weapon.QualifiedItemId), coating = held.DisplayName })));
            this.log.Trace($"Vials: coated {weapon.QualifiedItemId} with {weapon.modData[CoatKey]} until {weapon.modData[CoatEndKey]} min.");
        }
        catch (Exception ex)
        {
            this.Fail("applying a coating", ex);
        }
    }

    private static void DescriptionPostfix(Item __instance, ref string __result)
    {
        try
        {
            if (CoatingOf(__instance) is { } coat)
                __result += "\n" + ModServices.T("coating.tooltip", new { name = MenuKit.ItemName(coat.Vial), hours = Math.Max(1, (coat.MinutesLeft + 30) / 60) });
        }
        catch (Exception)
        {
            // a tooltip never breaks
        }
    }

    // ── Hits (patch 11): per-monster bonuses before the hit, on-hit effects after ──────────

    private sealed class HitState
    {
        public readonly List<(Monster Monster, int Health)> Before = new();
        public readonly List<(Monster Monster, int Resilience)> Changed = new();
        public Farmer? Who;
        public List<EffectRow>? Coating;
    }

    private static void DamagePrefix(GameLocation __instance, object[] __args, out HitState? __state)
    {
        __state = null;
        try
        {
            if (__args.Length < 10 || __args[0] is not Rectangle area || ModServices.Content?.Registry is null)
                return;
            Farmer? who = __args[9] as Farmer;
            bool bomb = __args[3] is true;
            bool projectile = __args.Length > 10 && __args[10] is true;
            int min = __args[1] is int lo ? lo : 0, max = __args[2] is int hi ? hi : min;
            var state = new HitState { Who = who };
            if (guard == 0 && who is { IsLocalPlayer: true } && !bomb && !projectile && who.CurrentTool is MeleeWeapon weapon && !weapon.isScythe())
            {
                List<EffectRow> coating = CoatingRows(weapon);
                if (coating.Count > 0)
                    state.Coating = coating;
            }
            double strength = who is { IsLocalPlayer: true } ? Strength(who) : 1;
            double average = (min + max) / 2.0;
            foreach (NPC npc in __instance.characters)
            {
                if (npc is not Monster m || m.Health <= 0 || !m.GetBoundingBox().Intersects(area))
                    continue;
                state.Before.Add((m, m.Health));
                int resilience = m.resilience.Value;
                int lower = self.statuses.TryGetValue(m, out MonsterStatus? status) ? status.ShredNow : 0;
                bool ignore = false;
                if (state.Coating != null)
                    foreach (EffectRow row in state.Coating)
                    {
                        double bonus = row.Handler switch
                        {
                            EffectHandlers.VsNames => Text(row, "Names").Split(',').Any(n => n.Trim().Equals(m.Name, StringComparison.OrdinalIgnoreCase)) ? Param(row, "Bonus", 0) : 0,
                            EffectHandlers.VsArmoured => resilience >= Param(row, "MinDefense", 2) ? Param(row, "Bonus", 0) : 0,
                            EffectHandlers.AfterTime => Game1.timeOfDay >= Param(row, "Time", 1800) ? Param(row, "Bonus", 0) : 0,
                            EffectHandlers.Momentum => self.momentum.TryGetValue(who!.UniqueMultiplayerID, out var mo) && Now - mo.Last <= Param(row, "Window", 2000)
                                ? Math.Min(Param(row, "Max", 0.15), mo.Stacks * Param(row, "Step", 0.03)) : 0,
                            _ => 0,
                        };
                        lower += (int)Math.Round(average * bonus * strength);
                        ignore |= row.Handler == EffectHandlers.IgnoreDefense;
                    }
                int now = (ignore ? Math.Min(resilience, 0) : resilience) - lower;
                if (now != resilience)
                {
                    state.Changed.Add((m, resilience));
                    m.resilience.Value = now;
                }
            }
            __state = state;
        }
        catch (Exception ex)
        {
            self.Fail("the coating bonuses before a hit", ex);
        }
    }

    private static void DamageFinalizer(GameLocation __instance, HitState? __state)
    {
        if (__state is null)
            return;
        foreach ((Monster m, int resilience) in __state.Changed)
            m.resilience.Value = resilience;
        if (__state.Coating is null || __state.Who is not Farmer who)
            return;
        try
        {
            bool any = false;
            foreach ((Monster m, int before) in __state.Before)
            {
                bool killed = m.Health <= 0 || !__instance.characters.Contains(m);
                int dealt = before - Math.Max(0, m.Health);
                if (dealt <= 0 && !killed)
                    continue;
                any = true;
                self.OnHit(__instance, who, m, Math.Max(1, dealt), killed, __state.Coating);
            }
            if (any)
            {
                var mo = self.momentum.TryGetValue(who.UniqueMultiplayerID, out var last) ? last : (0, 0);
                double window = __state.Coating.Where(r => r.Handler == EffectHandlers.Momentum).Select(r => Param(r, "Window", 2000)).DefaultIfEmpty(2000).Max();
                self.momentum[who.UniqueMultiplayerID] = (Now - mo.Item2 <= window ? Math.Min(10, mo.Item1 + 1) : 0, Now);
            }
        }
        catch (Exception ex)
        {
            self.Fail("the coating effects after a hit", ex);
        }
    }

    private void OnHit(GameLocation loc, Farmer who, Monster m, int dealt, bool killed, List<EffectRow> coating)
    {
        double strength = Strength(who);
        foreach (EffectRow row in coating)
        {
            switch (row.Handler)
            {
                case EffectHandlers.OnKillBurn when killed:
                    foreach (Monster other in Near(loc, m.getStandingPosition(), Param(row, "Radius", 1.5)).Where(o => o != m))
                        this.Status(other, loc, who).AddDot("burn", (int)Param(row, "Damage", 4), (int)Param(row, "Seconds", 3), 1);
                    Fx(loc, m.getStandingPosition(), Color.OrangeRed, 1);
                    break;
                case EffectHandlers.Burn when !killed && Roll(Param(row, "Chance", 0), strength):
                    this.Status(m, loc, who).AddDot("burn", (int)Param(row, "Damage", 6), (int)Param(row, "Seconds", 4), 1);
                    if (Param(row, "Spread", 0) > 0 && Near(loc, m.getStandingPosition(), 2).FirstOrDefault(o => o != m) is Monster next)
                        this.Status(next, loc, who).AddDot("burn", (int)Param(row, "Damage", 6), (int)Param(row, "Seconds", 4), 1);
                    Fx(loc, m.getStandingPosition(), Color.OrangeRed, 0);
                    break;
                case EffectHandlers.Root when !killed && Roll(Param(row, "Chance", 0), strength):
                    SetStun(m, (int)Param(row, "Ms", 1000));
                    Fx(loc, m.getStandingPosition(), Color.SaddleBrown, 0);
                    break;
                case EffectHandlers.Chain when Roll(Param(row, "Chance", 0), strength):
                    int arc = Math.Max(1, (int)(dealt * Param(row, "Scale", 0.5)));
                    foreach (Monster other in Near(loc, m.getStandingPosition(), Param(row, "Radius", 3)).Where(o => o != m).Take((int)Param(row, "Targets", 2)).ToList())
                    {
                        FollowHit(loc, other, arc, who);
                        Fx(loc, other.getStandingPosition(), Color.LightSkyBlue, 0);
                    }
                    loc.playSound("thunder_small");
                    break;
                case EffectHandlers.Blind when !killed && Roll(Param(row, "Chance", 0), strength):
                    this.Status(m, loc, who).BlindUntil = Now + 10000;
                    Fx(loc, m.getStandingPosition(), Color.Khaki, 0);
                    break;
                case EffectHandlers.Dot when !killed:
                    this.Status(m, loc, who).AddDot("lime", (int)Param(row, "Damage", 2), (int)Param(row, "Seconds", 3), (int)Param(row, "Stacks", 3));
                    break;
                case EffectHandlers.Explode when Roll(Param(row, "Chance", 0), strength):
                    int blast = Math.Max(1, (int)(dealt * Param(row, "Scale", 0.5)));
                    Point c = m.GetBoundingBox().Center;
                    int r = (int)(Param(row, "Radius", 1) * 64 + 32);
                    guard++;
                    try
                    {
                        loc.damageMonster(new Rectangle(c.X - r, c.Y - r, r * 2, r * 2), blast, blast, false, 0f, 0, 0f, 1f, false, who);
                    }
                    finally
                    {
                        guard--;
                    }
                    Fx(loc, m.getStandingPosition(), Color.Orange, 1);
                    loc.playSound("explosion");
                    break;
                case EffectHandlers.Searing when !killed && this.statuses.TryGetValue(m, out MonsterStatus? burning):
                    burning.Searing = Math.Max(burning.Searing, Param(row, "Scale", 2));
                    break;
                case EffectHandlers.Slow when !killed:
                    this.Status(m, loc, who).SlowFor(Param(row, "Scale", 0.3), Now + Param(row, "Ms", 2000));
                    break;
                case EffectHandlers.Confuse when !killed && Roll(Param(row, "Chance", 0), strength):
                    this.Status(m, loc, who).Confuse(Now + Param(row, "Ms", 2000));
                    Fx(loc, m.getStandingPosition(), Color.MediumPurple, 0);
                    break;
                case EffectHandlers.ShredHit when !killed:
                    this.Status(m, loc, who).AddShred((int)Param(row, "Amount", 2), (int)Param(row, "Max", 4), Now + Param(row, "Ms", 5000));
                    break;
                case EffectHandlers.Twice when !killed && Roll(Param(row, "Chance", 0), strength):
                    this.pending.Add(new PendingHit(m, loc, who, dealt, Now + 250));
                    break;
            }
        }
    }

    /// <summary>One of our own hits on one monster: vanilla's damage call, so numbers, kills and drops work as usual.</summary>
    private static void FollowHit(GameLocation loc, Monster m, int damage, Farmer who)
    {
        if (m.Health <= 0 || damage <= 0)
            return;
        guard++;
        try
        {
            Reflect.Set(m, "invincibleCountdown", 0);
            loc.damageMonster(m.GetBoundingBox(), damage, damage, false, 0f, 0, 0f, 1f, false, who);
        }
        finally
        {
            guard--;
        }
    }

    private static IEnumerable<Monster> Near(GameLocation loc, Vector2 at, double tiles)
        => loc.characters.OfType<Monster>().Where(m => m.Health > 0 && Vector2.Distance(m.getStandingPosition(), at) <= tiles * 64 + 32)
            .OrderBy(m => Vector2.Distance(m.getStandingPosition(), at));

    private static void SetStun(Monster m, int ms)
    {
        if (Reflect.Get<object>(m, "stunTime") is NetInt net)
            net.Value = Math.Max(net.Value, ms);
        else
            Reflect.Set(m, "stunTime", Math.Max(Reflect.Get<int>(m, "stunTime"), ms));
    }

    private static void Fx(GameLocation loc, Vector2 at, Color colour, int radius)
    {
        for (int dx = -radius; dx <= radius; dx++)
            for (int dy = -radius; dy <= radius; dy++)
                if (dx * dx + dy * dy <= radius * radius)
                    loc.temporarySprites.Add(new TemporaryAnimatedSprite(5, at + new Vector2(dx * 64 - 32, dy * 64 - 48), colour));
    }

    private MonsterStatus Status(Monster m, GameLocation loc, Farmer who)
    {
        if (!this.statuses.TryGetValue(m, out MonsterStatus? status))
            this.statuses[m] = status = new MonsterStatus(m, loc, who);
        return status;
    }

    private void TickMonsters(Farmer who, bool second)
    {
        double now = Now;
        foreach (PendingHit hit in this.pending.Where(h => h.At <= now && ReferenceEquals(h.Who, who)).ToList())
        {
            this.pending.Remove(hit);
            if (hit.Monster.Health > 0 && hit.Location.characters.Contains(hit.Monster))
                FollowHit(hit.Location, hit.Monster, hit.Damage, hit.Who);
        }
        foreach (MonsterStatus status in this.statuses.Values.Where(s => ReferenceEquals(s.Who, who)).ToList())
        {
            if (status.Monster.Health <= 0 || !status.Location.characters.Contains(status.Monster) || status.Location != who.currentLocation)
            {
                status.Restore();
                this.statuses.Remove(status.Monster);
                continue;
            }
            status.Tick(now);
            if (second)
            {
                int damage = status.DotDamage();
                if (damage > 0)
                {
                    FollowHit(status.Location, status.Monster, damage, who);
                    Fx(status.Location, status.Monster.getStandingPosition(), status.Dots.Any(d => d.Kind == "burn") ? Color.OrangeRed : Color.WhiteSmoke, 0);
                }
            }
            if (status.Idle(now))
            {
                status.Restore();
                this.statuses.Remove(status.Monster);
            }
        }
    }

    // ── Getting hurt: Ward, Sandblast's blinded monsters, Magma Skin, Bulwark ─────────────

    private static bool HurtPrefix(Farmer __instance, int damage, Monster damager, out bool __state)
    {
        __state = false;
        try
        {
            if (!__instance.IsLocalPlayer || damage <= 0 || ModServices.Content?.Registry is null)
                return true;
            if (damager != null && self.statuses.TryGetValue(damager, out MonsterStatus? status) && status.BlindUntil > Now)
            {
                status.BlindUntil = 0;
                __state = true;
            }
            else
            {
                string? ward = self.ActiveMap(__instance).FirstOrDefault(p => p.Value.Any(r => r.Handler == EffectHandlers.Ward) && __instance.buffs.AppliedBuffs.ContainsKey(p.Key)).Key;
                if (ward != null)
                {
                    __instance.buffs.Remove(ward);
                    __state = true;
                }
            }
            if (!__state)
                return true;
            __instance.currentLocation?.playSound("parry");
            Reflect.Set(__instance, "temporarilyInvincible", true);
            Reflect.Set(__instance, "temporaryInvincibilityTimer", 0);
            Reflect.Set(__instance, "currentTemporaryInvincibilityDuration", 1200);
            return false;
        }
        catch (Exception ex)
        {
            self.Fail("Ward and Sandblast", ex);
            return true;
        }
    }

    private static void HurtPostfix(Farmer __instance, Monster damager, bool __state)
    {
        try
        {
            if (__state || !__instance.IsLocalPlayer || ModServices.Content?.Registry is null)
                return;
            if (self.Find(__instance, EffectHandlers.NoKnockback) != null)
            {
                Reflect.Set(__instance, "xVelocity", 0f);
                Reflect.Set(__instance, "yVelocity", 0f);
            }
            if (damager != null && __instance.currentLocation is GameLocation loc && self.Find(__instance, EffectHandlers.Thorns) is EffectRow thorns)
                FollowHit(loc, damager, (int)(Param(thorns, "Damage", 15) * Strength(__instance)), __instance);
        }
        catch (Exception ex)
        {
            self.Fail("Magma Skin and Bulwark", ex);
        }
    }

    // ── Skills, tools and machines ─────────────────────────────────────────────────

    private static void XpPrefix(Farmer __instance, int which, ref int howMuch)
    {
        try
        {
            if (howMuch <= 0 || !__instance.IsLocalPlayer || ModServices.Content?.Registry is null)
                return;
            double bonus = XpBonus(__instance);
            if (bonus <= 0)
                return;
            if (!self.xpFractions.TryGetValue(__instance.UniqueMultiplayerID, out var fractions))
                self.xpFractions[__instance.UniqueMultiplayerID] = fractions = new Dictionary<int, double>();
            double total = howMuch * (1 + bonus) + fractions.GetValueOrDefault(which);
            howMuch = (int)Math.Floor(total);
            fractions[which] = total - howMuch;
        }
        catch (Exception ex)
        {
            self.Fail("Quick Study", ex);
        }
    }

    private static void PickaxePostfix(Farmer who)
    {
        try
        {
            if (who is { IsLocalPlayer: true } && ModServices.Content?.Registry is not null && Best(who, EffectHandlers.PickaxeThrift, "Energy") is double energy and > 0)
                who.Stamina = Math.Min(who.MaxStamina, who.Stamina + (float)energy);
        }
        catch (Exception ex)
        {
            self.Fail("Forgeheart", ex);
        }
    }

    private static void DropInPostfix(SObject __instance, bool probe, Farmer who, bool __result)
    {
        try
        {
            if (probe || !__result || who is not { IsLocalPlayer: true } || ModServices.Content?.Registry is null || __instance.MinutesUntilReady <= 0)
                return;
            if (self.Find(who, EffectHandlers.Stoker) is not EffectRow stoker || !Text(stoker, "Machines").Split(',').Contains(__instance.QualifiedItemId))
                return;
            __instance.MinutesUntilReady = Math.Max(10, (int)Math.Round(__instance.MinutesUntilReady * (1 - Param(stoker, "Bonus", 0.1) * Strength(who))));
        }
        catch (Exception ex)
        {
            self.Fail("Stoker", ex);
        }
    }

    private static void ExplodePrefix(GameLocation __instance, Vector2 tileLocation, int radius, Farmer who, ref bool damageFarmers)
    {
        try
        {
            if (who is not { IsLocalPlayer: true } || ModServices.Content?.Registry is null)
                return;
            self.blasts.Add(new Blast(__instance, tileLocation, radius, Now, self.erupting));
            if (self.Find(who, EffectHandlers.Sapper) != null)
                damageFarmers = false;
        }
        catch (Exception ex)
        {
            self.Fail("Sapper", ex);
        }
    }

    private bool erupting;

    // ── Stones, ore, ladders and digging (Stonesense, Eruption, Midas, Sapper, Ladder Sense, Digger) ──────

    private void OnObjectListChanged(object? sender, ObjectListChangedEventArgs e)
    {
        if (!e.IsCurrentLocation || ModServices.Content?.Registry is null)
            return;
        Farmer who = Game1.player;
        try
        {
            List<EffectRow> rows = this.Active(who).ToList();
            bool ladder = this.ladderStone is { } ls && ls.Location == e.Location;
            if (rows.Count == 0 && !ladder)
                return;
            double strength = Strength(who);
            foreach ((Vector2 tile, SObject obj) in e.Removed)
            {
                if (ladder && tile == this.ladderStone!.Value.Tile && e.Location is MineShaft mine)
                {
                    this.ladderStone = null;
                    ladder = false;
                    mine.createLadderDown((int)tile.X, (int)tile.Y);
                }
                if (obj.QualifiedItemId is "(O)590" or "(O)SeedSpot")
                {
                    if (who.CurrentTool is Hoe && rows.FirstOrDefault(r => r.Handler == EffectHandlers.Digger) is EffectRow dig && Roll(Param(dig, "Chance", 0.25), strength))
                        e.Location.digUpArtifactSpot((int)tile.X, (int)tile.Y, who);
                    continue;
                }
                if (obj.Name != "Stone")
                    continue;
                Blast? blast = this.blasts.FirstOrDefault(b => b.Location == e.Location && Vector2.Distance(b.Tile, tile) <= b.Radius + 1);
                bool byPick = who.CurrentTool is Pickaxe && Vector2.Distance(who.Tile, tile) <= 3;
                if (!byPick && blast is null)
                    continue;
                foreach (EffectRow row in rows)
                {
                    if (row.Handler == EffectHandlers.Stonesense && Roll(Param(row, "Chance", 0.08), strength))
                        Drop(e.Location, OreFor(e.Location), tile);
                    else if (row.Handler == EffectHandlers.Sapper && blast is { Eruption: false } && Roll(Param(row, "OreChance", 0.1), strength))
                        Drop(e.Location, OreFor(e.Location), tile);
                    else if (row.Handler == EffectHandlers.Midas && NodeOre.TryGetValue(obj.QualifiedItemId, out string? ore) && Roll(Param(row, "Chance", 0.05), strength))
                        Upgrade(e.Location, tile, ore, Param(row, "Iridium", 0) > 0);
                    else if (row.Handler == EffectHandlers.Eruption && byPick && blast is null && (e.Location is MineShaft || e.Location is VolcanoDungeon)
                             && Roll(Param(row, "Chance", 0.05), strength))
                    {
                        this.erupting = true;
                        try
                        {
                            e.Location.explode(tile, (int)Param(row, "Radius", 1), who, false);
                        }
                        finally
                        {
                            this.erupting = false;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            this.Fail("the stone and ore bonuses", ex);
        }
    }

    private void OnTerrainFeatureListChanged(object? sender, TerrainFeatureListChangedEventArgs e)
    {
        if (!e.IsCurrentLocation || ModServices.Content?.Registry is null || Game1.player.CurrentTool is not Hoe)
            return;
        try
        {
            if (this.Find(Game1.player, EffectHandlers.Digger) is not EffectRow dig)
                return;
            foreach ((Vector2 tile, TerrainFeature feature) in e.Added)
                if (feature is HoeDirt && Roll(Param(dig, "Chance", 0.25), Strength(Game1.player)))
                    e.Location.checkForBuriedItem((int)tile.X, (int)tile.Y, false, false, Game1.player);
        }
        catch (Exception ex)
        {
            this.Fail("Digger", ex);
        }
    }

    private static string OreFor(GameLocation loc)
    {
        if (loc is MineShaft mine)
        {
            if (mine.mineLevel > 120)
                return Game1.random.NextDouble() < 0.1 ? "(O)386" : "(O)384";
            return mine.mineLevel >= 80 ? "(O)384" : mine.mineLevel >= 40 ? "(O)380" : "(O)378";
        }
        return loc is VolcanoDungeon ? "(O)384" : "(O)378";
    }

    private static void Drop(GameLocation loc, string itemId, Vector2 tile)
        => Game1.createItemDebris(ItemRegistry.Create(itemId), tile * 64f + new Vector2(32, 32), Game1.random.Next(4), loc);

    /// <summary>Midas: one piece of the node's ore comes out one metal higher (gold to iridium only at the strong tier).</summary>
    private static void Upgrade(GameLocation loc, Vector2 tile, string ore, bool iridium)
    {
        int index = Array.IndexOf(Ores, ore);
        if (index < 0 || index >= Ores.Length - 1 || (Ores[index + 1] == "(O)386" && !iridium))
            return;
        string better = Ores[index + 1];
        Vector2 at = tile * 64f + new Vector2(32, 32);
        foreach (Debris debris in loc.debris)
        {
            NetString? id = Reflect.Get<NetString>(debris, "itemId");
            if (id is null || ItemRegistry.QualifyItemId(id.Value) != ore || debris.Chunks.Count == 0 || Vector2.Distance(debris.Chunks[0].position.Value, at) > 160)
                continue;
            id.Value = better;
            return;
        }
        Drop(loc, better, tile);
    }

    private void OnWarped(object? sender, WarpedEventArgs e)
    {
        if (!e.IsLocalPlayer)
            return;
        foreach (MonsterStatus status in this.statuses.Values.Where(s => ReferenceEquals(s.Who, e.Player)).ToList())
        {
            status.Restore();
            this.statuses.Remove(status.Monster);
        }
        this.pending.RemoveAll(p => ReferenceEquals(p.Who, e.Player));
        this.ladderStone = null;
        if (e.NewLocation is MineShaft && ModServices.Content?.Registry is not null && this.Find(e.Player, EffectHandlers.LadderSense) != null)
            this.PickLadderStone(e.NewLocation);
    }

    /// <summary>
    /// Ladder Sense: vanilla has no stone that hides the ladder (ladders appear by chance as stones break), so one stone
    /// per floor is picked when you arrive; it shimmers, and breaking it always opens a ladder.
    /// </summary>
    private void PickLadderStone(GameLocation loc)
    {
        // Never on the mines' bottom floor or the Quarry Mine, whose "ladder" would lead somewhere it shouldn't.
        List<Vector2> stones = loc is MineShaft { mineLevel: > 0 and not 120 and < 77377 }
            ? loc.Objects.Pairs.Where(p => p.Value.Name == "Stone").Select(p => p.Key).ToList()
            : new List<Vector2>();
        this.ladderStone = stones.Count == 0 ? (loc, new Vector2(-1, -1)) : (loc, stones[Game1.random.Next(stones.Count)]);
    }

    private void OnRenderedWorld(object? sender, RenderedWorldEventArgs e)
    {
        if (!Context.IsWorldReady || ModServices.Content?.Registry is null || Game1.currentLocation is not GameLocation loc)
            return;
        try
        {
            float pulse = 0.35f + 0.25f * (float)Math.Sin(Now / 200.0);
            if (this.ladderStone is { } stone && stone.Location == loc && stone.Tile.X >= 0)
                Shimmer(e, stone.Tile, Color.Cyan * pulse);
            if (this.Find(Game1.player, EffectHandlers.SpiritSight) != null)
                foreach ((Vector2 tile, SObject obj) in loc.Objects.Pairs)
                    if (obj.QualifiedItemId is "(O)590" or "(O)SeedSpot" || obj.IsSpawnedObject)
                        Shimmer(e, tile, Color.Gold * pulse);
        }
        catch (Exception ex)
        {
            this.Fail("the shimmer overlay", ex);
        }
    }

    private static void Shimmer(RenderedWorldEventArgs e, Vector2 tile, Color colour)
    {
        Vector2 at = Game1.GlobalToLocal(Game1.viewport, tile * 64f);
        e.SpriteBatch.Draw(Game1.staminaRect, new Rectangle((int)at.X + 4, (int)at.Y + 4, 56, 56), colour);
    }

    // ── Days: Lunar Dream, fresh state ─────────────────────────────────────────────

    private void OnDayEnding(object? sender, DayEndingEventArgs e)
    {
        try
        {
            Farmer who = Game1.player;
            if (ModServices.Content?.Registry is null || this.Find(who, EffectHandlers.LunarDream) is null)
                return;
            var registry = ModServices.Content.Registry;
            var codex = ModServices.Farm.Codex;
            List<RecipeRow> open = registry.Recipes.All
                .Where(r => r.Discovery.BenchAttemptable && r.Inputs.Count > 0 && r.Id != Ids.DecomposeRecipe
                            && !codex.Has(CodexKeys.Recipe(r.Id)) && !codex.Has(CodexKeys.Hint(r.Id)))
                .ToList();
            if (open.Count == 0)
                return;
            RecipeRow pick = open[Game1.random.Next(open.Count)];
            ModServices.Farm.Record(who, new[] { CodexKeys.Hint(pick.Id) });
            string operation = registry.Operations.TryGet(pick.Operation, out OperationRow op) && op.NameKey != null ? ModServices.T(op.NameKey) : pick.Operation;
            string place = pick.ApparatusIds.Count > 0 ? ModServices.Content.NameOf(pick.ApparatusIds[0]) : ModServices.T("vial.dream.somewhere");
            who.modData[DreamKey] = ModServices.T("vial.dream", new { operation, place });
        }
        catch (Exception ex)
        {
            this.Fail("Lunar Dream", ex);
        }
    }

    private void OnDayStarted(object? sender, DayStartedEventArgs e)
    {
        foreach (MonsterStatus status in this.statuses.Values)
            status.Restore();
        this.statuses.Clear();
        this.pending.Clear();
        this.blasts.Clear();
        this.lastBuffMs.Clear();
        this.heldCoating = null;
        this.ladderStone = null;
        if (this.active.TryGetValue(Game1.player.UniqueMultiplayerID, out var map))
            map.Clear();
        if (Game1.player.modData.TryGetValue(DreamKey, out string? dream))
        {
            Game1.player.modData.Remove(DreamKey);
            Game1.addHUDMessage(new HUDMessage(dream));
        }
    }

    // ── Small types ────────────────────────────────────────────────────────────────

    private sealed record PendingHit(Monster Monster, GameLocation Location, Farmer Who, int Damage, double At);

    private sealed record Blast(GameLocation Location, Vector2 Tile, int Radius, double At, bool Eruption);

    private sealed class Dot
    {
        public string Kind = "";
        public int Damage;
        public int SecondsLeft;
        public int Stacks = 1;
    }

    /// <summary>What our effects have done to one monster: burns and stings, lowered Defense, slows, lost tracking.</summary>
    private sealed class MonsterStatus
    {
        public readonly Monster Monster;
        public readonly GameLocation Location;
        public readonly Farmer Who;
        public readonly List<Dot> Dots = new();
        public double BlindUntil;
        public double Searing = 1;
        private int shred;
        private double shredUntil;
        private double slowUntil;
        private int? speed;
        private double lostUntil;
        private double confuseUntil;
        private int? threshold;
        private double nextNudge;

        public MonsterStatus(Monster monster, GameLocation location, Farmer who)
        {
            this.Monster = monster;
            this.Location = location;
            this.Who = who;
        }

        public int ShredNow => this.shredUntil > Now ? this.shred : 0;

        public void AddShred(int amount, int max, double until)
        {
            this.shred = this.shredUntil > Now ? Math.Min(Math.Max(max, amount), this.shred + amount) : amount;
            this.shredUntil = Math.Max(this.shredUntil, until);
        }

        public void AddDot(string kind, int damage, int seconds, int maxStacks)
        {
            Dot? dot = this.Dots.FirstOrDefault(d => d.Kind == kind);
            if (dot is null)
                this.Dots.Add(new Dot { Kind = kind, Damage = damage, SecondsLeft = seconds });
            else
            {
                dot.Damage = Math.Max(dot.Damage, damage);
                dot.SecondsLeft = Math.Max(dot.SecondsLeft, seconds);
                dot.Stacks = Math.Min(Math.Max(1, maxStacks), dot.Stacks + 1);
            }
        }

        public int DotDamage()
        {
            int total = 0;
            foreach (Dot dot in this.Dots)
            {
                total += (int)Math.Round(dot.Damage * dot.Stacks * (dot.Kind == "burn" ? this.Searing : 1));
                dot.SecondsLeft--;
            }
            this.Dots.RemoveAll(d => d.SecondsLeft <= 0);
            if (!this.Dots.Any(d => d.Kind == "burn"))
                this.Searing = 1;
            return total;
        }

        public void SlowFor(double scale, double until)
        {
            this.speed ??= this.Monster.speed;
            this.Monster.speed = Math.Max(1, (int)Math.Round(this.speed.Value * (1 - scale)));
            this.slowUntil = Math.Max(this.slowUntil, until);
        }

        public void LoseTrack(double until)
        {
            this.threshold ??= Reflect.Get<int>(this.Monster, "moveTowardPlayerThreshold");
            Reflect.Set(this.Monster, "moveTowardPlayerThreshold", 0);
            Reflect.Set(this.Monster, "focusedOnFarmers", false);
            this.lostUntil = Math.Max(this.lostUntil, until);
        }

        public void Confuse(double until)
        {
            this.LoseTrack(until);
            this.confuseUntil = Math.Max(this.confuseUntil, until);
        }

        public void Tick(double now)
        {
            if (this.speed != null && this.slowUntil <= now)
            {
                this.Monster.speed = this.speed.Value;
                this.speed = null;
            }
            if (this.threshold != null && this.lostUntil <= now)
            {
                Reflect.Set(this.Monster, "moveTowardPlayerThreshold", this.threshold.Value);
                this.threshold = null;
            }
            if (this.confuseUntil > now && this.nextNudge <= now)
            {
                this.nextNudge = now + 400;
                Reflect.Call(this.Monster, "setTrajectory", new Vector2(Game1.random.Next(-6, 7), Game1.random.Next(-6, 7)));
            }
        }

        public bool Idle(double now)
            => this.Dots.Count == 0 && this.BlindUntil <= now && this.shredUntil <= now && this.speed is null && this.threshold is null && this.confuseUntil <= now;

        public void Restore()
        {
            if (this.speed != null)
                this.Monster.speed = this.speed.Value;
            if (this.threshold != null)
                Reflect.Set(this.Monster, "moveTowardPlayerThreshold", this.threshold.Value);
            this.speed = null;
            this.threshold = null;
        }
    }
}

/// <summary>
/// Reads and writes game fields by name, whether they are plain fields, properties or net fields, so a field that a
/// game update renames turns one bonus off instead of breaking the build.
/// </summary>
internal static class Reflect
{
    private static readonly Dictionary<(Type, string), MemberInfo?> Members = new();

    private static MemberInfo? Member(Type type, string name)
    {
        if (!Members.TryGetValue((type, name), out MemberInfo? member))
            Members[(type, name)] = member = (MemberInfo?)AccessTools.Field(type, name) ?? AccessTools.Property(type, name);
        return member;
    }

    private static object? Raw(object target, string name) => Member(target.GetType(), name) switch
    {
        FieldInfo f => f.GetValue(target),
        PropertyInfo p when p.CanRead => p.GetValue(target),
        _ => null,
    };

    public static T? Get<T>(object target, string name)
    {
        object? value = Raw(target, name);
        if (value is T direct)
            return direct;
        object? inner = value switch
        {
            NetInt n => n.Value,
            NetFloat n => n.Value,
            NetBool n => n.Value,
            NetString n => n.Value,
            _ => null,
        };
        return inner is T t ? t : default;
    }

    public static void Set(object target, string name, object value)
    {
        MemberInfo? member = Member(target.GetType(), name);
        object? current = Raw(target, name);
        switch (current)
        {
            case NetInt n:
                n.Value = Convert.ToInt32(value, CultureInfo.InvariantCulture);
                return;
            case NetFloat n:
                n.Value = Convert.ToSingle(value, CultureInfo.InvariantCulture);
                return;
            case NetBool n:
                n.Value = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
                return;
        }
        switch (member)
        {
            case FieldInfo f when !f.IsInitOnly:
                f.SetValue(target, Convert.ChangeType(value, f.FieldType, CultureInfo.InvariantCulture));
                break;
            case PropertyInfo p when p.CanWrite:
                p.SetValue(target, Convert.ChangeType(value, p.PropertyType, CultureInfo.InvariantCulture));
                break;
        }
    }

    public static void Call(object target, string name, params object[] args)
        => AccessTools.Method(target.GetType(), name, args.Select(a => a.GetType()).ToArray())?.Invoke(target, args);
}
