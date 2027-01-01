using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewValley;
using ValleyOpus.Engine.Codex;
using ValleyOpus.Engine.Model;
using ValleyOpus.Engine.Skill;
using ValleyOpus.Framework;

namespace ValleyOpus.Skill;

/// <summary>
/// The <c>Skill</c> module (doc 05): the SpaceCore skill, levels 1–4 in build 1 with XP banking past 4 (S14), and
/// every XP source with its once-only keys. Keys live in the farmer's own <c>modData</c>, so they travel with a
/// farmhand (doc 17 §1).
/// </summary>
internal sealed class AlchemySkill
{
    public const string SkillId = Ids.RowPrefix + "Alchemy";
    public const string XpKeysKey = Ids.KeyPrefix + "XpKeys";

    private readonly SmapiLog log;
    private readonly Dictionary<long, double> fractions = new();

    public AlchemySkill(SmapiLog log) => this.log = log;

    public static void Register() => SpaceCore.Skills.RegisterSkill(new Definition());

    /// <summary>Creates the skill icon once the graphics device exists.</summary>
    public static void CreateIcons()
    {
        if (SpaceCore.Skills.GetSkill(SkillId) is not SpaceCore.Skills.Skill skill)
            return;
        var icon = new Texture2D(Game1.graphics.GraphicsDevice, 16, 16);
        var pixels = new Color[16 * 16];
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                int dx = x - 8, dy = y - 9;
                bool flask = (dx * dx + dy * dy <= 30 && y >= 6) || (Math.Abs(dx) <= 1 && y is >= 2 and < 6);
                pixels[y * 16 + x] = flask ? (y < 9 ? new Color(200, 230, 240) : new Color(122, 74, 168)) : Color.Transparent;
            }
        icon.SetData(pixels);
        skill.Icon = icon;
        skill.SkillsPageIcon = icon;
    }

    public int Level(Farmer who) => SpaceCore.Skills.GetSkillLevel(who, SkillId);

    public bool HasKey(Farmer who, string key) => Keys(who).Contains(key);

    /// <summary>Grants XP for an event; returns the whole XP added.</summary>
    public int Grant(Farmer who, string xpEvent, string subject, int tier = 1, int count = 1)
    {
        try
        {
            HashSet<string> keys = Keys(who);
            XpGrant? grant = ModServices.Content.Xp.For(xpEvent, subject, tier, count, keys.Contains);
            if (grant is null)
                return 0;
            if (grant.OnceKey != null)
            {
                keys.Add(grant.OnceKey);
                who.modData[XpKeysKey] = string.Join("|", keys);
            }

            double total = grant.Amount * (1 + Effects.VialService.XpBonus(who)) + this.fractions.GetValueOrDefault(who.UniqueMultiplayerID);
            int whole = (int)Math.Floor(total);
            this.fractions[who.UniqueMultiplayerID] = total - whole;
            if (whole > 0)
            {
                SpaceCore.Skills.AddExperience(who, SkillId, whole);
                this.GrantLevelRecipes(who);
            }
            this.log.Trace($"XP: {who.Name} +{whole} for {xpEvent} ({subject}).");
            Diagnostics.SliceReport.Count(who, "xp:" + xpEvent, whole);
            return whole;
        }
        catch (Exception ex)
        {
            this.log.Error($"Couldn't grant {xpEvent} XP to {who.Name}: {ex}");
            return 0;
        }
    }

    /// <summary>
    /// Recipes taught by an Alchemy level (D42: Ash Fertilizer at 1, Living Humus at 2): learned the moment the level
    /// is reached, and caught up each morning for saves that already passed it.
    /// </summary>
    public void GrantLevelRecipes(Farmer who)
    {
        try
        {
            int level = this.Level(who);
            var learned = new List<string>();
            foreach (RecipeRow row in LevelRecipes(level))
                if (!ModServices.Farm.Codex.IsDiscovered(row.Id))
                    learned.Add(row.Id);
            if (learned.Count == 0)
                return;
            ModServices.Farm.Record(who, learned.Select(CodexKeys.Recipe));
            foreach (string id in learned)
                ModServices.Farm.Toast(ModServices.T("skill.learned", new { name = ModServices.Content.NameOf(ModServices.Content.Registry.Recipes.Get(id)!.Output.Id) }));
        }
        catch (Exception ex)
        {
            this.log.Error($"Couldn't grant level recipes to {who.Name}: {ex}");
        }
    }

    private static IEnumerable<RecipeRow> LevelRecipes(int atOrBelow)
        => ModServices.Content.Registry.Recipes.All.Where(r => r.Discovery.AlchemyLevel is int needed && needed <= atOrBelow);

    private static HashSet<string> Keys(Farmer who)
        => who.modData.TryGetValue(XpKeysKey, out string? raw) && raw.Length > 0
            ? new HashSet<string>(raw.Split('|'), StringComparer.Ordinal)
            : new HashSet<string>(StringComparer.Ordinal);

    private sealed class Definition : SpaceCore.Skills.Skill
    {
        public Definition()
            : base(SkillId)
        {
            this.ExperienceCurve = SkillMath.Curve.ToArray();
            this.ExperienceBarColor = new Color(122, 74, 168);
        }

        public override string GetName() => ModServices.T("skill.name");

        public override List<string> GetExtraLevelUpInfo(int level)
        {
            var lines = level == 2 ? new List<string> { ModServices.T("skill.level2") }
                : level == 4 ? new List<string> { ModServices.T("skill.level4") }
                : new List<string>();
            foreach (RecipeRow row in LevelRecipes(level).Where(r => r.Discovery.AlchemyLevel == level))
                lines.Add(ModServices.T("skill.level-recipe", new { name = ModServices.Content.NameOf(row.Output.Id) }));
            return lines;
        }

        public override string GetSkillPageHoverText(int level) => ModServices.T("skill.hover", new { level });
    }
}
