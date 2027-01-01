using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.Menus;
using ValleyOpus.Framework;
using ValleyOpus.Blocks;
using ValleyOpus.Engine.Blocks;
using ValleyOpus.Satchel;
using SObject = StardewValley.Object;

namespace ValleyOpus.UI;

/// <summary>
/// In-world aids (doc 16 §5–6): the apparatus hover tooltip, and while the Satchel is held a light outline of each
/// Bench's block with its drawn processes (chest → machine → … → chest) and any machine its power can't reach.
/// State is per screen; the outline refreshes once a second.
/// </summary>
internal sealed class HudOverlay
{
    private const int LinkRefreshTicks = 60;
    private const int TooltipRefreshTicks = 15;

    private static readonly Color BlockColor = Color.Gold;

    private readonly PerScreen<ScreenState> state = new(() => new ScreenState());
    private bool loggedError;

    /// <summary>One screen's cached overlay and tooltip data.</summary>
    private sealed class ScreenState
    {
        public GameLocation? LinksLocation;
        public int LinksTick = int.MinValue;
        public List<(Vector2 From, Vector2 To, bool Ok)> Links = new();
        public HashSet<(int X, int Y)> Walked = new();
        public List<Vector2> CutOff = new();

        public SObject? TooltipObject;
        public int TooltipTick = int.MinValue;
        public List<string> TooltipLines = new();
    }

    public HudOverlay(IModHelper helper)
    {
        helper.Events.Display.RenderedHud += this.OnRenderedHud;
        helper.Events.Display.RenderedWorld += this.OnRenderedWorld;
    }

    // ── Machine tooltip ─────────────────────────────────────────────────────────

    private void OnRenderedHud(object? sender, RenderedHudEventArgs e)
    {
        if (!Context.IsWorldReady || Game1.activeClickableMenu != null || ModServices.Content is null || Game1.currentLocation is null)
            return;
        try
        {
            SObject? machine = this.HoveredApparatus();
            if (machine is null)
                return;
            ScreenState screen = this.state.Value;
            if (!ReferenceEquals(screen.TooltipObject, machine) || Game1.ticks - screen.TooltipTick >= TooltipRefreshTicks)
            {
                screen.TooltipObject = machine;
                screen.TooltipTick = Game1.ticks;
                screen.TooltipLines = ModServices.Machines.Describe(machine, Game1.player);
            }
            if (screen.TooltipLines.Count > 0)
                IClickableMenu.drawHoverText(e.SpriteBatch, string.Join("\n", screen.TooltipLines), Game1.smallFont, boldTitleText: machine.DisplayName);
            else
                IClickableMenu.drawHoverText(e.SpriteBatch, machine.DisplayName, Game1.smallFont);
        }
        catch (Exception ex)
        {
            this.LogOnce("tooltip", ex);
        }
    }

    /// <summary>The apparatus under the cursor (or the controller's grab tile); a big craftable's sprite also covers the tile above it.</summary>
    private SObject? HoveredApparatus()
    {
        Vector2 tile = Game1.options.gamepadControls && !Game1.lastCursorMotionWasMouse ? Game1.player.GetGrabTile() : Game1.currentCursorTile;
        GameLocation location = Game1.currentLocation;
        foreach (Vector2 candidate in new[] { tile, tile + new Vector2(0, 1) })
        {
            if (location.objects.TryGetValue(candidate, out SObject obj) && ModServices.Content.ApparatusOf(obj) != null)
                return obj;
        }
        return null;
    }

    // ── Block overlay ───────────────────────────────────────────────────────────

    private void OnRenderedWorld(object? sender, RenderedWorldEventArgs e)
    {
        if (!Context.IsWorldReady || !ModServices.Config.ShowOverlay || ModServices.Content is null || Game1.currentLocation is null)
            return;
        if (Game1.player.CurrentItem?.QualifiedItemId != SatchelService.SatchelItemId)
            return;
        try
        {
            ScreenState screen = this.state.Value;
            GameLocation location = Game1.currentLocation;
            if (!ReferenceEquals(screen.LinksLocation, location) || Game1.ticks - screen.LinksTick >= LinkRefreshTicks || Game1.ticks < screen.LinksTick)
            {
                screen.LinksLocation = location;
                screen.LinksTick = Game1.ticks;
                Refresh(screen, location);
            }

            SpriteBatch b = e.SpriteBatch;
            foreach ((int x, int y) in screen.Walked)
            {
                Vector2 origin = Game1.GlobalToLocal(Game1.viewport, new Vector2(x, y) * 64f);
                b.Draw(Game1.staminaRect, new Rectangle((int)origin.X, (int)origin.Y, 64, 64), null, BlockColor * 0.12f, 0f, Vector2.Zero, SpriteEffects.None, 0.98f);
            }
            foreach (Vector2 tile in screen.CutOff)
            {
                Vector2 origin = Game1.GlobalToLocal(Game1.viewport, tile * 64f);
                DrawLine(b, origin + new Vector2(12, 12), origin + new Vector2(52, 52), Color.Red * 0.8f, 4f);
                DrawLine(b, origin + new Vector2(12, 52), origin + new Vector2(52, 12), Color.Red * 0.8f, 4f);
            }
            foreach ((Vector2 from, Vector2 to, bool ok) in screen.Links)
                DrawLink(b, from, to, ok);
        }
        catch (Exception ex)
        {
            this.LogOnce("overlay", ex);
        }
    }

    /// <summary>Every Bench's block in the location, its processes and its cut-off machines.</summary>
    private static void Refresh(ScreenState screen, GameLocation location)
    {
        screen.Walked.Clear();
        screen.Links.Clear();
        screen.CutOff.Clear();
        var seen = new HashSet<(int X, int Y)>();
        foreach ((Vector2 tile, SObject obj) in location.objects.Pairs)
        {
            if (ModServices.Content.ApparatusOf(obj) is not { Kind: Engine.Model.ApparatusKinds.Bench } || seen.Contains(((int)tile.X, (int)tile.Y)))
                continue;
            Block block = ModServices.Blocks.BlockAt(location, ((int)tile.X, (int)tile.Y));
            foreach ((int X, int Y) walked in block.Walked)
            {
                seen.Add(walked);
                screen.Walked.Add(walked);
            }
            foreach ((int X, int Y) cut in ModServices.Blocks.PowerIn(location, block).CutOff.Keys)
                screen.CutOff.Add(new Vector2(cut.X, cut.Y));
        }

        ProcessBook book = ModServices.Blocks.Processes(location);
        foreach (ProcessRecord process in book.Processes)
        {
            if (process.Steps.Count == 0 || !screen.Walked.Contains((process.Steps[0].X, process.Steps[0].Y)))
                continue;
            Block block = ModServices.Blocks.BlockAt(location, (process.Steps[0].X, process.Steps[0].Y));
            bool ok = ModServices.Content.ProcessRules.Check(process, book, ModServices.Blocks.World(location, block), ModServices.Farm.Codex).IsOk;
            foreach (TilePoint from in process.From)
                screen.Links.Add((new Vector2(from.X, from.Y), new Vector2(process.Steps[0].X, process.Steps[0].Y), ok));
            for (int i = 1; i < process.Steps.Count; i++)
                screen.Links.Add((new Vector2(process.Steps[i - 1].X, process.Steps[i - 1].Y), new Vector2(process.Steps[i].X, process.Steps[i].Y), ok));
            if (process.To is TilePoint to)
                screen.Links.Add((new Vector2(process.Steps[^1].X, process.Steps[^1].Y), new Vector2(to.X, to.Y), ok));
        }
    }

    private static void DrawLink(SpriteBatch b, Vector2 fromTile, Vector2 toTile, bool ok)
    {
        Vector2 from = Game1.GlobalToLocal(Game1.viewport, fromTile * 64f + new Vector2(32, 32));
        Vector2 to = Game1.GlobalToLocal(Game1.viewport, toTile * 64f + new Vector2(32, 32));
        Color color = ok ? Color.LimeGreen : Color.Red;
        Vector2 direction = to - from;
        if (direction.LengthSquared() < 1f)
            return;
        direction.Normalize();
        Vector2 start = from + direction * 16f;
        Vector2 end = to - direction * 16f;

        DrawLine(b, start, end, color, 4f);
        float angle = (float)Math.Atan2(direction.Y, direction.X);
        const float headLength = 14f, headAngle = 2.6f;
        DrawLine(b, end, end + new Vector2((float)Math.Cos(angle + headAngle), (float)Math.Sin(angle + headAngle)) * headLength, color, 4f);
        DrawLine(b, end, end + new Vector2((float)Math.Cos(angle - headAngle), (float)Math.Sin(angle - headAngle)) * headLength, color, 4f);
    }

    private static void DrawLine(SpriteBatch b, Vector2 start, Vector2 end, Color color, float thickness)
    {
        Vector2 delta = end - start;
        float angle = (float)Math.Atan2(delta.Y, delta.X);
        b.Draw(Game1.staminaRect, start, null, color, angle, new Vector2(0f, 0.5f), new Vector2(delta.Length(), thickness), SpriteEffects.None, 1f);
    }

    private void LogOnce(string what, Exception ex)
    {
        if (this.loggedError)
            return;
        this.loggedError = true;
        ModServices.Log.Error($"The {what} drawing failed; further errors are hidden until restart. {ex}");
    }
}
