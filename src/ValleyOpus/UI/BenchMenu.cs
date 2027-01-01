using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Inventories;
using StardewValley.Menus;
using StardewValley.Objects;
using ValleyOpus.Blocks;
using ValleyOpus.Engine.Blocks;
using ValleyOpus.Engine.Codex;
using ValleyOpus.Engine.Conditions;
using ValleyOpus.Engine.Model;
using ValleyOpus.Engine.Products;
using ValleyOpus.Engine.Resolver;
using ValleyOpus.Framework;
using ValleyOpus.Machines;
using SObject = StardewValley.Object;

namespace ValleyOpus.UI;

/// <summary>The Bench's three tabs (doc 16 §3, D33).</summary>
internal enum BenchTab
{
    Transmute,
    Infuse,
    Processes,
}

/// <summary>
/// The Alchemy Bench (doc 16 §3): Transmute (Elements only, tried on the bare canvas or in an equipment zone of the
/// block), Infuse (Element + empty container, previewed before anything is used) and Processes (draw chest →
/// machine + recipe → … → chest; the block's machines take the tasks). The Bench uses carried items (inventory,
/// then the Satchel) before items in the block's chests (D39).
/// </summary>
internal sealed class BenchMenu : IClickableMenu
{
    private const int Pad = 32;
    private const int Width = 12 * 64 + Pad * 2;
    private const int Height = 720;
    private const int TabBaseId = 10;
    private const int ZoneBaseId = 100;
    private const int SlotBaseId = 200;
    private const int ActionId = 300;
    private const int MinusId = 301;
    private const int PlusId = 302;
    private const int ShelfBaseId = 1000;
    private const int MaterialBaseId = 2000;
    private const int MapBaseId = 3000;
    private const int ListBaseId = 4000;
    private const int ButtonBaseId = 5000;
    private const int ShelfColumns = 12;

    /// <summary>Retries per tried signature this session, so near-miss hints get clearer each time (doc 16 §3).</summary>
    private static readonly Dictionary<string, int> Retries = new(StringComparer.Ordinal);

    private readonly SObject bench;
    private readonly ApparatusRow benchRow;
    private readonly GameLocation location;
    private Block block = null!;
    private BenchTab tab;

    private readonly List<ClickableComponent> tabButtons = new();
    private readonly List<ClickableComponent> zoneButtons = new();
    private readonly List<ClickableComponent> slotButtons = new();
    private readonly List<ClickableComponent> shelfButtons = new();
    private readonly List<ClickableComponent> materialButtons = new();
    private readonly ClickableComponent actionButton = new(Rectangle.Empty, "action") { myID = ActionId };
    private readonly ClickableComponent minusButton = new(Rectangle.Empty, "minus") { myID = MinusId };
    private readonly ClickableComponent plusButton = new(Rectangle.Empty, "plus") { myID = PlusId };

    private List<ShelfTile> shelf = new();
    private List<ShelfTile> materials = new();
    private List<Zone> zones = new();
    private int zoneIndex;
    private int shelfTop;
    private int messageTop;
    private int materialTop;
    private string? message;
    private Color messageColor = Color.Black;
    private Item? hovered;
    private string? hoverText;
    private ShelfTile? dragging;

    // Transmute
    private readonly List<(Item Item, IInventory From)> picked = new();
    private int groupSize = 2;

    // Infuse
    private ShelfTile? stagedElement;
    private ShelfTile? stagedContainer;
    private int infuseCount;

    // Processes
    private readonly Processes processes;

    private BenchMenu(SObject bench, BenchTab tab)
    {
        this.bench = bench;
        this.benchRow = ModServices.Content.ApparatusOf(bench)!;
        this.location = bench.Location!;
        this.tab = tab;
        this.processes = new Processes(this);
        this.Reload();
        if (Game1.options.SnappyMenus)
            this.snapToDefaultClickableComponent();
    }

    public static void Open(SObject bench, BenchTab tab = BenchTab.Transmute)
    {
        if (!Context.IsWorldReady || bench.Location is null || ModServices.Content?.ApparatusOf(bench) is not { Kind: ApparatusKinds.Bench })
            return;
        Game1.activeClickableMenu = new BenchMenu(bench, tab);
    }

    /// <summary>Clears per-session hint counts (a new save starts fresh).</summary>
    public static void ResetSession() => Retries.Clear();

    private static Farmer Who => Game1.player;

    private Inventory SatchelItems => ModServices.Satchel.Inventory(Who);

    // ── What the Bench can reach ────────────────────────────────────────────────

    /// <summary>One shelf tile: every stack of one item the Bench can reach, carried stacks first (D39).</summary>
    private sealed class ShelfTile
    {
        public ShelfTile(string id, Item sample)
        {
            this.Id = id;
            this.Sample = sample;
        }

        public string Id { get; }
        public Item Sample { get; }
        public List<(Item Item, IInventory From, bool Carried)> Sources { get; } = new();
        public int Total => this.Sources.Sum(s => s.Item.Stack);
        public int InChests => this.Sources.Where(s => !s.Carried).Sum(s => s.Item.Stack);
    }

    /// <summary>One zone on the Transmute canvas: the bare canvas, or one equipment kind in the block in the state it shows.</summary>
    private sealed record Zone(ApparatusRow Row, string? State, string Icon);

    private void Reload()
    {
        this.block = ModServices.Blocks.BlockOf(this.bench);
        this.groupSize = Math.Max(1, ModServices.Farm.Codex.Data.BenchGroupSize);
        this.shelf = this.Gather(this.IsElement);
        this.materials = this.Gather(item => ModServices.Content.Infusion.IsContainer(item.QualifiedItemId));
        this.zones = this.FindZones();
        this.zoneIndex = Math.Clamp(this.zoneIndex, 0, this.zones.Count - 1);
        this.processes.Reload();
        this.Layout();
    }

    /// <summary>Every reachable stack matching a filter, grouped by item: inventory, Satchel, then the block's chests.</summary>
    private List<ShelfTile> Gather(Func<Item, bool> keep)
    {
        var tiles = new Dictionary<string, ShelfTile>(StringComparer.OrdinalIgnoreCase);
        var order = new List<ShelfTile>();
        void Add(IInventory inventory, bool carried)
        {
            foreach (Item? item in inventory)
            {
                if (item is null || item.Stack <= 0 || !keep(item))
                    continue;
                if (!tiles.TryGetValue(item.QualifiedItemId, out ShelfTile? tile))
                {
                    tile = new ShelfTile(item.QualifiedItemId, item);
                    tiles[item.QualifiedItemId] = tile;
                    order.Add(tile);
                }
                tile.Sources.Add((item, inventory, carried));
            }
        }

        Add(Who.Items, carried: true);
        Add(this.SatchelItems, carried: true);
        foreach ((int X, int Y) tile in this.block.Chests)
        {
            if (BlockService.ObjectAt(this.location, tile) is Chest chest)
                Add(chest.GetItemsForPlayer(), carried: false);
        }
        return order.OrderBy(t => ModServices.Content.Registry.PrimeForItem(t.Id) is null ? 1 : 0)
            .ThenBy(t => t.Sample.DisplayName, StringComparer.CurrentCulture)
            .ToList();
    }

    /// <summary>Elements only: Primes and substances, never vials, fertilizers, containers or tools (D33).</summary>
    private bool IsElement(Item item)
    {
        if (item.HasContextTag("valleyopus_vial") || item.HasContextTag("valleyopus_fertilizer") || item.HasContextTag("valleyopus_container") || item.HasContextTag("valleyopus_tool"))
            return false;
        return ModServices.Content.Registry.PrimeForItem(item.QualifiedItemId) != null || ModServices.Content.Registry.SubstanceForItem(item.QualifiedItemId) != null;
    }

    /// <summary>The bare canvas first, then one icon per equipment kind in the block (Claude's call: it shows a powered or heated state if any machine of that kind has it).</summary>
    private List<Zone> FindZones()
    {
        var list = new List<Zone> { new(this.benchRow, this.benchRow.NeighbourStates.FirstOrDefault()?.Id, this.benchRow.ItemId ?? "") };
        var byRow = new Dictionary<string, (ApparatusRow Row, List<string?> States)>(StringComparer.Ordinal);
        foreach ((SObject machine, ApparatusRow row) in ModServices.Blocks.Apparatus(this.location, this.block))
        {
            if (row.Kind == ApparatusKinds.Bench || row.Operations.Count == 0)
                continue;
            string? state = Neighbours.Read(machine, row, Who).NeighbourState;
            if (!byRow.TryGetValue(row.Id, out var entry))
                byRow[row.Id] = entry = (row, new List<string?>());
            entry.States.Add(state);
        }
        foreach ((ApparatusRow row, List<string?> states) in byRow.Values.OrderBy(v => v.Row.Id, StringComparer.Ordinal))
        {
            string? baseState = row.NeighbourStates.FirstOrDefault()?.Id;
            string? shown = states.FirstOrDefault(s => s != null && s != baseState) ?? states.FirstOrDefault(s => s != null) ?? baseState;
            list.Add(new Zone(row, shown, row.ItemId ?? ""));
        }
        return list;
    }

    // ── Layout ──────────────────────────────────────────────────────────────────

    private void Layout()
    {
        int height = Math.Min(Height, Game1.uiViewport.Height - 32);
        Vector2 topLeft = Utility.getTopLeftPositionForCenteringOnScreen(Width, height);
        this.initialize((int)topLeft.X, (int)topLeft.Y, Width, height, true);
        int left = this.xPositionOnScreen + Pad;
        int top = this.yPositionOnScreen + Pad;

        this.tabButtons.Clear();
        string[] tabs = { "ui.bench.transmute", "ui.bench.infuse", "ui.bench.processes" };
        for (int i = 0; i < tabs.Length; i++)
        {
            this.tabButtons.Add(new ClickableComponent(new Rectangle(left + i * 208, top + 48, 200, 56), tabs[i])
            {
                myID = TabBaseId + i,
                leftNeighborID = i > 0 ? TabBaseId + i - 1 : -1,
                rightNeighborID = i < tabs.Length - 1 ? TabBaseId + i + 1 : -1,
                downNeighborID = this.tab switch { BenchTab.Transmute => ZoneBaseId, BenchTab.Infuse => SlotBaseId, _ => MapBaseId },
            });
        }
        int body = top + 120;

        this.zoneButtons.Clear();
        this.slotButtons.Clear();
        this.shelfButtons.Clear();
        this.materialButtons.Clear();
        this.actionButton.bounds = Rectangle.Empty;
        this.minusButton.bounds = Rectangle.Empty;
        this.plusButton.bounds = Rectangle.Empty;

        switch (this.tab)
        {
            case BenchTab.Transmute:
                this.LayoutTransmute(left, body);
                break;
            case BenchTab.Infuse:
                this.LayoutInfuse(left, body);
                break;
            default:
                this.processes.Layout(left, body, this.width - Pad * 2, this.yPositionOnScreen + this.height - Pad - body);
                break;
        }

        this.allClickableComponents = new List<ClickableComponent>();
        this.allClickableComponents.AddRange(this.tabButtons);
        this.allClickableComponents.AddRange(this.zoneButtons);
        this.allClickableComponents.AddRange(this.slotButtons);
        this.allClickableComponents.AddRange(this.shelfButtons);
        this.allClickableComponents.AddRange(this.materialButtons);
        foreach (ClickableComponent button in new[] { this.actionButton, this.minusButton, this.plusButton })
            if (button.bounds != Rectangle.Empty)
                this.allClickableComponents.Add(button);
        if (this.tab == BenchTab.Processes)
            this.allClickableComponents.AddRange(this.processes.Components);
        if (this.upperRightCloseButton != null)
            this.allClickableComponents.Add(this.upperRightCloseButton);
    }

    private void LayoutTransmute(int left, int top)
    {
        for (int i = 0; i < this.zones.Count; i++)
        {
            this.zoneButtons.Add(new ClickableComponent(new Rectangle(left + i * 104, top, 88, 88), "zone" + i)
            {
                myID = ZoneBaseId + i,
                leftNeighborID = i > 0 ? ZoneBaseId + i - 1 : -1,
                rightNeighborID = i < this.zones.Count - 1 ? ZoneBaseId + i + 1 : -1,
                upNeighborID = TabBaseId,
                downNeighborID = SlotBaseId,
            });
        }

        int slotsTop = top + 136;
        const int gap = 48;
        int rowWidth = this.groupSize * 64 + (this.groupSize - 1) * gap + 32 + 200;
        int slotX = left + (ShelfColumns * 64 - rowWidth) / 2;
        for (int i = 0; i < this.groupSize; i++)
        {
            this.slotButtons.Add(new ClickableComponent(new Rectangle(slotX + i * (64 + gap), slotsTop, 64, 64), "slot" + i)
            {
                myID = SlotBaseId + i,
                leftNeighborID = i > 0 ? SlotBaseId + i - 1 : -1,
                rightNeighborID = i < this.groupSize - 1 ? SlotBaseId + i + 1 : ActionId,
                upNeighborID = ZoneBaseId,
                downNeighborID = ShelfBaseId,
            });
        }
        this.actionButton.bounds = new Rectangle(slotX + this.groupSize * (64 + gap) - gap + 32, slotsTop, 200, 64);
        this.actionButton.leftNeighborID = SlotBaseId + this.groupSize - 1;
        this.actionButton.upNeighborID = ZoneBaseId;
        this.actionButton.downNeighborID = ShelfBaseId;

        this.messageTop = slotsTop + 80;
        this.shelfTop = this.messageTop + 88;
        this.LayoutShelf(this.shelf, this.shelfButtons, left, this.shelfTop + 36, ShelfBaseId, SlotBaseId, -1);
    }

    private void LayoutInfuse(int left, int top)
    {
        // Worktop: Element, container, count, then the Infuse button; the ghost preview sits between them.
        this.slotButtons.Add(new ClickableComponent(new Rectangle(left + 32, top + 24, 64, 64), "element") { myID = SlotBaseId, rightNeighborID = SlotBaseId + 1, upNeighborID = TabBaseId, downNeighborID = ShelfBaseId });
        this.slotButtons.Add(new ClickableComponent(new Rectangle(left + 160, top + 24, 64, 64), "container") { myID = SlotBaseId + 1, leftNeighborID = SlotBaseId, rightNeighborID = MinusId, upNeighborID = TabBaseId + 1, downNeighborID = ShelfBaseId });
        this.minusButton.bounds = new Rectangle(left + 240, top + 32, 48, 48);
        this.minusButton.leftNeighborID = SlotBaseId + 1;
        this.minusButton.rightNeighborID = PlusId;
        this.minusButton.downNeighborID = ShelfBaseId;
        this.plusButton.bounds = new Rectangle(left + 344, top + 32, 48, 48);
        this.plusButton.leftNeighborID = MinusId;
        this.plusButton.rightNeighborID = ActionId;
        this.plusButton.downNeighborID = ShelfBaseId;
        this.actionButton.bounds = new Rectangle(left + ShelfColumns * 64 - 200, top + 24, 200, 64);
        this.actionButton.leftNeighborID = PlusId;
        this.actionButton.upNeighborID = TabBaseId + 2;
        this.actionButton.downNeighborID = ShelfBaseId;

        this.messageTop = top + 104;
        this.shelfTop = this.messageTop + 72;
        int rows = this.LayoutShelf(this.shelf, this.shelfButtons, left, this.shelfTop + 36, ShelfBaseId, SlotBaseId, MaterialBaseId, maxRows: 3);
        this.materialTop = this.shelfTop + 36 + rows * 68 + 8;
        this.LayoutShelf(this.materials, this.materialButtons, left, this.materialTop + 36, MaterialBaseId, ShelfBaseId, -1, maxRows: 1);
    }

    /// <returns>The rows used.</returns>
    private int LayoutShelf(List<ShelfTile> tiles, List<ClickableComponent> buttons, int left, int top, int baseId, int upId, int downId, int maxRows = 4)
    {
        int count = Math.Min(tiles.Count, ShelfColumns * maxRows);
        int bottom = this.yPositionOnScreen + this.height - Pad;
        for (int i = 0; i < count; i++)
        {
            int row = i / ShelfColumns, col = i % ShelfColumns;
            var bounds = new Rectangle(left + col * 64, top + row * 68, 64, 64);
            if (bounds.Bottom > bottom)
                break;
            buttons.Add(new ClickableComponent(bounds, "tile" + i)
            {
                myID = baseId + i,
                leftNeighborID = col > 0 ? baseId + i - 1 : -1,
                rightNeighborID = col < ShelfColumns - 1 && i + 1 < count ? baseId + i + 1 : -1,
                upNeighborID = row > 0 ? baseId + i - ShelfColumns : upId,
                downNeighborID = i + ShelfColumns < count ? baseId + i + ShelfColumns : downId,
            });
        }
        return Math.Max(1, MenuKit.Rows(Math.Max(1, count), ShelfColumns));
    }

    public override void snapToDefaultClickableComponent()
        => MenuKit.Snap(this, this.tab switch
        {
            BenchTab.Transmute => this.shelfButtons.Count > 0 ? ShelfBaseId : ZoneBaseId,
            BenchTab.Infuse => this.shelfButtons.Count > 0 ? ShelfBaseId : SlotBaseId,
            _ => this.processes.Components.FirstOrDefault()?.myID ?? TabBaseId,
        });

    public override void gameWindowSizeChanged(Rectangle oldBounds, Rectangle newBounds)
    {
        this.Layout();
        if (Game1.options.SnappyMenus)
            this.snapToDefaultClickableComponent();
    }

    // ── Input ───────────────────────────────────────────────────────────────────

    public override void receiveLeftClick(int x, int y, bool playSound = true)
    {
        if (this.upperRightCloseButton?.containsPoint(x, y) == true)
        {
            base.receiveLeftClick(x, y, playSound);
            return;
        }
        try
        {
            this.Click(x, y);
        }
        catch (Exception ex)
        {
            ModServices.Log.Error($"The Bench failed on its {this.tab} tab: {ex}");
            this.Say(ModServices.T("ui.error"), Color.DarkRed);
        }
    }

    private void Click(int x, int y)
    {
        for (int i = 0; i < this.tabButtons.Count; i++)
        {
            if (!this.tabButtons[i].containsPoint(x, y))
                continue;
            if (this.tab != (BenchTab)i)
            {
                this.tab = (BenchTab)i;
                this.message = null;
                this.dragging = null;
                Game1.playSound("smallSelect");
                this.Reload();
            }
            return;
        }

        switch (this.tab)
        {
            case BenchTab.Transmute:
                this.ClickTransmute(x, y);
                break;
            case BenchTab.Infuse:
                this.ClickInfuse(x, y);
                break;
            default:
                this.processes.Click(x, y);
                break;
        }
    }

    public override void releaseLeftClick(int x, int y)
    {
        base.releaseLeftClick(x, y);
        if (this.dragging is not ShelfTile tile)
            return;
        this.dragging = null;
        try
        {
            if (this.tab == BenchTab.Transmute)
            {
                int slot = this.slotButtons.FindIndex(s => s.containsPoint(x, y));
                if (slot >= 0 || this.ShelfAt(this.shelfButtons, this.shelf, x, y) == tile)
                    this.PlaceTile(tile, slot);
            }
        }
        catch (Exception ex)
        {
            ModServices.Log.Error($"The Bench failed placing a tile: {ex}");
        }
    }

    public override void receiveRightClick(int x, int y, bool playSound = true)
    {
        // Right-click takes a tile back off the canvas or worktop.
        int slot = this.slotButtons.FindIndex(s => s.containsPoint(x, y));
        if (slot < 0)
            return;
        if (this.tab == BenchTab.Transmute && slot < this.picked.Count)
        {
            this.picked.RemoveAt(slot);
            Game1.playSound("dwop");
        }
        else if (this.tab == BenchTab.Infuse)
        {
            if (slot == 0)
                this.stagedElement = null;
            else
                this.stagedContainer = null;
            this.UpdateInfuseCount();
            Game1.playSound("dwop");
        }
    }

    public override void receiveKeyPress(Keys key)
    {
        if (key == Keys.Escape || Game1.options.doesInputListContain(Game1.options.menuButton, key))
        {
            if (this.tab == BenchTab.Processes && this.processes.Cancel())
                return;
            this.exitThisMenu();
            return;
        }
        base.receiveKeyPress(key);
    }

    public override void receiveGamePadButton(Buttons b)
    {
        switch (b)
        {
            case Buttons.LeftShoulder:
                this.SwitchTab(-1);
                break;
            case Buttons.RightShoulder:
                this.SwitchTab(1);
                break;
            case Buttons.Y when this.tab == BenchTab.Transmute:
                this.Combine();
                break;
            case Buttons.Y when this.tab == BenchTab.Infuse:
                this.Infuse();
                break;
            case Buttons.X:
                this.receiveRightClick(Game1.getMouseX(), Game1.getMouseY());
                break;
            default:
                base.receiveGamePadButton(b);
                break;
        }
    }

    private void SwitchTab(int delta)
    {
        this.tab = (BenchTab)(((int)this.tab + delta + 3) % 3);
        this.message = null;
        Game1.playSound("shwip");
        this.Reload();
        this.snapToDefaultClickableComponent();
    }

    public override void performHoverAction(int x, int y)
    {
        base.performHoverAction(x, y);
        this.hovered = null;
        this.hoverText = null;
        if (this.tab == BenchTab.Processes)
        {
            this.hoverText = this.processes.Hover(x, y);
            return;
        }
        this.hovered = this.ShelfAt(this.shelfButtons, this.shelf, x, y)?.Sample ?? this.ShelfAt(this.materialButtons, this.materials, x, y)?.Sample;
        if (this.tab == BenchTab.Transmute)
        {
            for (int i = 0; i < this.slotButtons.Count && i < this.picked.Count; i++)
                if (this.slotButtons[i].containsPoint(x, y))
                    this.hovered = this.picked[i].Item;
            for (int i = 0; i < this.zoneButtons.Count; i++)
                if (this.zoneButtons[i].containsPoint(x, y))
                    this.hoverText = this.ZoneName(this.zones[i]);
        }
    }

    public override void update(GameTime time)
    {
        base.update(time);
        // A drag that lost its release (controller, focus change) still places the tile.
        if (this.dragging != null && Game1.input.GetMouseState().LeftButton == ButtonState.Released)
            this.releaseLeftClick(Game1.getMouseX(), Game1.getMouseY());
    }

    private ShelfTile? ShelfAt(List<ClickableComponent> buttons, List<ShelfTile> tiles, int x, int y)
    {
        for (int i = 0; i < buttons.Count && i < tiles.Count; i++)
            if (buttons[i].containsPoint(x, y))
                return tiles[i];
        return null;
    }

    private void Say(string? text, Color? color = null)
    {
        this.message = text;
        this.messageColor = color ?? Color.Black;
    }

    // ── Transmute ───────────────────────────────────────────────────────────────

    private void ClickTransmute(int x, int y)
    {
        for (int i = 0; i < this.zoneButtons.Count; i++)
        {
            if (!this.zoneButtons[i].containsPoint(x, y))
                continue;
            this.zoneIndex = i;
            Game1.playSound("smallSelect");
            return;
        }
        for (int i = 0; i < this.slotButtons.Count; i++)
        {
            if (!this.slotButtons[i].containsPoint(x, y))
                continue;
            if (i < this.picked.Count)
            {
                this.picked.RemoveAt(i);
                Game1.playSound("dwop");
            }
            return;
        }
        if (this.actionButton.containsPoint(x, y))
        {
            this.Combine();
            return;
        }
        if (this.ShelfAt(this.shelfButtons, this.shelf, x, y) is ShelfTile tile)
        {
            // Drag to a slot, or click to drop it in the next free one; a controller places it at once.
            if (Game1.options.gamepadControls || Game1.options.SnappyMenus)
                this.PlaceTile(tile, -1);
            else
                this.dragging = tile;
        }
    }

    /// <summary>Puts one of an item on the canvas; the item stays where it is until the attempt uses it.</summary>
    private void PlaceTile(ShelfTile tile, int slot)
    {
        if (slot < 0 && this.picked.Count >= this.groupSize)
        {
            this.Say(ModServices.T("ui.bench.canvas-full"));
            Game1.playSound("cancel");
            return;
        }
        (Item Item, IInventory From, bool Carried)? source = tile.Sources
            .Cast<(Item Item, IInventory From, bool Carried)?>()
            .FirstOrDefault(s => s!.Value.Item.Stack > this.picked.Count(p => ReferenceEquals(p.Item, s.Value.Item)));
        if (source is null)
        {
            Game1.playSound("cancel");
            return;
        }
        var entry = (source.Value.Item, source.Value.From);
        if (slot >= 0 && slot < this.picked.Count)
            this.picked[slot] = entry;
        else
            this.picked.Add(entry);
        this.message = null;
        Game1.playSound("smallSelect");
        if (Game1.options.SnappyMenus && this.picked.Count >= this.groupSize)
            MenuKit.Snap(this, ActionId);
    }

    private Zone SelectedZone => this.zones[Math.Clamp(this.zoneIndex, 0, this.zones.Count - 1)];

    private void Combine()
    {
        if (this.picked.Count == 0)
        {
            Game1.playSound("cancel");
            return;
        }
        Zone zone = this.SelectedZone;
        var inputs = this.picked.ToList();
        BenchOutcome result = ModServices.Machines.AttemptBench(this.bench, zone.Row, zone.State, inputs, Who);
        int tries = Retries.TryGetValue(result.TriedSignature, out int n) ? n + 1 : 1;
        Retries[result.TriedSignature] = tries;

        // Blocked and too-many attempts use nothing, so the tiles stay for another try (doc 16 §3).
        if (result.Kind is not (BenchOutcomeKind.Blocked or BenchOutcomeKind.TooManyInputs))
            this.picked.Clear();
        switch (result.Kind)
        {
            case BenchOutcomeKind.Success:
                this.Say(ModServices.T("ui.bench.success", new { name = ModServices.Content.NameOf(result.Recipe!.Row.Output.Id) }), Color.DarkGreen);
                break;
            case BenchOutcomeKind.HandMade:
                this.Say(ModServices.T("ui.bench.hand-made", new { name = ModServices.Content.NameOf(result.Recipe!.Row.Output.Id) }), Color.DarkGreen);
                break;
            case BenchOutcomeKind.TooManyInputs:
                this.Say(ModServices.T("ui.bench.too-many"), Color.DarkRed);
                break;
            case BenchOutcomeKind.Blocked:
                this.Say(this.NearMiss(result, tries), Color.DarkRed);
                Game1.playSound("cancel");
                break;
            default:
                this.Say(ModServices.T(result.Crowded ? "bench.crowded" : "bench.undefined"));
                break;
        }
        this.Reload();
    }

    /// <summary>The near-miss line, clearer on each retry: something's missing, then what kind, then the equipment's name (doc 16 §3).</summary>
    private string NearMiss(BenchOutcome result, int tries)
    {
        if (result.Conditions is { Runnable: false } conditions)
        {
            string failed = string.Join(", ", conditions.FailedRequired.Select(f => ModServices.Content.Registry.Conditions.Get(f)?.NameKey is string key ? ModServices.T(key) : f));
            return tries <= 1 ? ModServices.T("bench.near.conditions-1") : ModServices.T("bench.near.conditions-2", new { conditions = failed });
        }
        string? wanted = result.MissingKinds.FirstOrDefault();
        if (tries <= 1 || wanted is null)
            return ModServices.T("bench.near.zone-1");
        if (tries == 2)
            return ModServices.T("bench.near.zone-2");
        ApparatusRow? row = ModServices.Content.Registry.Apparatus.Get(wanted)
            ?? ModServices.Content.Registry.Apparatus.All.FirstOrDefault(a => a.Kind == wanted);
        string name = row?.ItemId != null ? MenuKit.ItemName(row.ItemId) : wanted;
        return ModServices.T("bench.near.zone-3", new { name });
    }

    /// <summary>Whether a zone's icon stirs: a tile on the canvas has an undiscovered recipe there (doc 16 §3 cue).</summary>
    private bool Stirs(Zone zone)
        => this.picked.Any(p => ModServices.Content.Pipeline.Resolver.Stirs(zone.Row, zone.State, GameContent.ToInfo(p.Item), ModServices.Farm.Codex));

    private string ZoneName(Zone zone)
    {
        if (zone.Row.Kind == ApparatusKinds.Bench)
            return ModServices.T("ui.bench.bare-canvas");
        string name = zone.Row.ItemId != null ? MenuKit.ItemName(zone.Row.ItemId) : zone.Row.Id;
        return zone.State is null || zone.Row.NeighbourStates.Count <= 1 ? name : $"{name} ({ModServices.T("state." + zone.State)})";
    }

    private bool AlreadyTried
    {
        get
        {
            if (this.picked.Count != this.groupSize)
                return false;
            Zone zone = this.SelectedZone;
            return ModServices.Farm.Codex.Has(CodexKeys.Tried(this.picked.Select(p => p.Item.QualifiedItemId), RecipeResolver.ZoneOf(zone.Row, zone.State)));
        }
    }

    // ── Infuse ──────────────────────────────────────────────────────────────────

    private void ClickInfuse(int x, int y)
    {
        for (int i = 0; i < this.slotButtons.Count; i++)
        {
            if (!this.slotButtons[i].containsPoint(x, y))
                continue;
            if (i == 0)
                this.stagedElement = null;
            else
                this.stagedContainer = null;
            this.UpdateInfuseCount();
            Game1.playSound("dwop");
            return;
        }
        if (this.minusButton.containsPoint(x, y))
        {
            this.infuseCount = Math.Max(1, this.infuseCount - 1);
            Game1.playSound("smallSelect");
            return;
        }
        if (this.plusButton.containsPoint(x, y))
        {
            this.infuseCount = Math.Min(this.stagedContainer?.Total ?? 1, this.infuseCount + 1);
            Game1.playSound("smallSelect");
            return;
        }
        if (this.actionButton.containsPoint(x, y))
        {
            this.Infuse();
            return;
        }
        if (this.ShelfAt(this.shelfButtons, this.shelf, x, y) is ShelfTile element)
        {
            this.stagedElement = element;
            this.UpdateInfuseCount();
            Game1.playSound("smallSelect");
            return;
        }
        if (this.ShelfAt(this.materialButtons, this.materials, x, y) is ShelfTile container)
        {
            this.stagedContainer = container;
            this.UpdateInfuseCount();
            Game1.playSound("smallSelect");
        }
    }

    /// <summary>Stages as many containers as the Element covers (at least one), so the preview starts sensible.</summary>
    private void UpdateInfuseCount()
    {
        this.message = null;
        if (this.stagedContainer is null)
        {
            this.infuseCount = 0;
            return;
        }
        int per = this.stagedElement != null && ModServices.Content.Infusion.VialFor(this.stagedElement.Id, this.stagedContainer.Id) is VialRow vial ? Math.Max(1, vial.ElementCount) : 1;
        int covered = this.stagedElement != null ? this.stagedElement.Total / per : 1;
        this.infuseCount = Math.Clamp(covered, 1, this.stagedContainer.Total);
    }

    private InfusePlan? Preview()
    {
        if (this.stagedElement is null || this.stagedContainer is null)
            return null;
        return ModServices.Content.Infusion.Plan(this.stagedElement.Id, this.stagedElement.Total, this.stagedContainer.Id, this.infuseCount, ModServices.Farm.Codex.Has);
    }

    private void Infuse()
    {
        InfusePlan? plan = this.Preview();
        if (plan is not { Ready: true, Vial: VialRow vial } || this.stagedElement is null || this.stagedContainer is null)
        {
            Game1.playSound("cancel");
            return;
        }
        Take(this.stagedElement, plan.ElementsUsed);
        Take(this.stagedContainer, plan.ContainersUsed);
        Item made = ItemRegistry.Create(vial.Vial, plan.Count);
        string name = made.DisplayName;
        MachineService.GiveOrDrop(Who, made);
        ModServices.Farm.Record(Who, new[] { CodexKeys.Item(vial.Vial) }, new Dictionary<string, int> { [CodexKeys.HandCount(vial.Vial)] = plan.Count });
        ModServices.Skill.Grant(Who, XpEvents.HandCollect, vial.Id, count: plan.Count);
        Diagnostics.SliceReport.Count(Who, "hand:infuse");
        this.bench.Location?.playSound("bubbles");
        ModServices.Log.Trace($"Infused {plan.Count} x {vial.Vial} with {plan.ElementsUsed} x {this.stagedElement.Id} and {plan.ContainersUsed} x {this.stagedContainer.Id}.");
        this.stagedElement = null;
        this.stagedContainer = null;
        this.Reload();
        this.Say(ModServices.T("ui.bench.infused", new { count = plan.Count, name }), Color.DarkGreen);
    }

    /// <summary>Uses up items from a tile's stacks in order: carried first, then chests (D39).</summary>
    private static void Take(ShelfTile tile, int count)
    {
        foreach ((Item item, IInventory from, _) in tile.Sources)
        {
            if (count <= 0)
                return;
            int used = Math.Min(count, item.Stack);
            count -= used;
            item.Stack -= used;
            if (item.Stack <= 0)
            {
                int index = from.IndexOf(item);
                if (index >= 0)
                    from[index] = null;
            }
        }
    }

    /// <summary>"No effect", naming the containers this Element does fill (doc 15a: not every Element fills every one).</summary>
    private string NoEffectLine()
    {
        if (this.stagedElement is null)
            return ModServices.T("infuse.no-effect");
        var forms = ModServices.Content.Infusion.VialsFor(this.stagedElement.Id).Select(v => MenuKit.ItemName(Ids.QualifyItem(v.Container))).Distinct().ToList();
        return forms.Count == 0 ? ModServices.T("infuse.no-effect") : ModServices.T("infuse.no-effect-forms", new { forms = string.Join(", ", forms) });
    }

    private string InfuseLine(InfusePlan? plan)
    {
        if (this.stagedElement is null && this.stagedContainer is null)
            return ModServices.T("ui.bench.infuse-hint");
        if (plan is null)
            return ModServices.T(this.stagedElement is null ? "ui.bench.infuse-need-element" : "ui.bench.infuse-need-container");
        return plan.Problem switch
        {
            InfuseProblem.None => ModServices.T("ui.bench.infuse-preview", new { count = plan.Count, name = MenuKit.ItemName(plan.Vial!.Vial), elements = plan.ElementsUsed, containers = plan.ContainersUsed })
                + (MenuKit.ItemDescription(plan.Vial.Vial) is string uses ? " " + uses : ""),
            InfuseProblem.NoVialForm => this.NoEffectLine(),
            InfuseProblem.Short => ModServices.T("infuse.short", new { count = plan.Short, name = this.stagedElement!.Sample.DisplayName }),
            InfuseProblem.NotKnown => ModServices.T("infuse.not-known"),
            _ => ModServices.T("infuse.not-infusable"),
        };
    }

    // ── Drawing ─────────────────────────────────────────────────────────────────

    public override void draw(SpriteBatch b)
    {
        MenuKit.DrawBackdrop(b);
        Color panel = this.tab switch { BenchTab.Transmute => new Color(70, 78, 92), BenchTab.Infuse => new Color(196, 150, 96), _ => new Color(44, 84, 140) };
        MenuKit.DrawPanel(b, this.xPositionOnScreen, this.yPositionOnScreen, this.width, this.height);
        int left = this.xPositionOnScreen + Pad;
        int innerWidth = this.width - Pad * 2;
        MenuKit.DrawText(b, ModServices.T("ui.bench.title"), left, this.yPositionOnScreen + Pad - 8, font: Game1.dialogueFont);

        for (int i = 0; i < this.tabButtons.Count; i++)
            MenuKit.DrawButton(b, this.tabButtons[i], ModServices.T(this.tabButtons[i].name) + ((int)this.tab == i ? " ◆" : ""), (int)this.tab == i);

        // The tab's own surface: dark slate, oak worktop or blueprint (the mockup).
        int surfaceTop = this.tabButtons[0].bounds.Bottom + 8;
        b.Draw(Game1.staminaRect, new Rectangle(left - 8, surfaceTop, innerWidth + 16, this.yPositionOnScreen + this.height - Pad - surfaceTop + 8), panel * 0.35f);

        switch (this.tab)
        {
            case BenchTab.Transmute:
                this.DrawTransmute(b, left, innerWidth);
                break;
            case BenchTab.Infuse:
                this.DrawInfuse(b, left, innerWidth);
                break;
            default:
                this.processes.Draw(b);
                break;
        }

        base.draw(b);
        if (this.dragging != null)
            this.dragging.Sample.drawInMenu(b, new Vector2(Game1.getMouseX() - 32, Game1.getMouseY() - 32), 1f, 0.8f, 1f, StackDrawType.Hide);
        if (this.hovered != null)
            drawToolTip(b, this.hovered.getDescription(), this.hovered.DisplayName, this.hovered);
        else if (this.hoverText != null)
            drawHoverText(b, this.hoverText, Game1.smallFont);
        this.drawMouse(b);
    }

    private void DrawTransmute(SpriteBatch b, int left, int innerWidth)
    {
        double time = Game1.currentGameTime?.TotalGameTime.TotalMilliseconds ?? 0;
        for (int i = 0; i < this.zoneButtons.Count; i++)
        {
            Rectangle r = this.zoneButtons[i].bounds;
            Zone zone = this.zones[i];
            bool stirring = this.Stirs(zone);
            if (i == this.zoneIndex)
                b.Draw(Game1.staminaRect, new Rectangle(r.X - 4, r.Y - 4, r.Width + 8, r.Height + 8), Color.Gold * 0.6f);
            if (stirring)
                b.Draw(Game1.staminaRect, r, Color.LightGoldenrodYellow * (0.35f + 0.25f * (float)Math.Sin(time / 180.0)));
            MenuKit.DrawSlot(b, r);
            int wobble = stirring ? (int)Math.Round(Math.Sin(time / 90.0) * 3) : 0;
            var icon = new Rectangle(r.X + 12 + wobble, r.Y + 8, 64, 64);
            if (zone.Row.Kind == ApparatusKinds.Bench)
                MenuKit.DrawText(b, "◇", r.X + 30, r.Y + 20, font: Game1.dialogueFont);
            else
                MenuKit.DrawItemIcon(b, zone.Icon, icon, Color.White);
            if (zone.State != null && zone.Row.NeighbourStates.Count > 1 && zone.State != zone.Row.NeighbourStates[0].Id)
                b.Draw(Game1.staminaRect, new Rectangle(r.Right - 18, r.Y + 6, 12, 12), Color.OrangeRed);
        }
        MenuKit.DrawText(b, MenuKit.Fit(this.ZoneName(this.SelectedZone), innerWidth), left, this.zoneButtons[0].bounds.Bottom + 8, Color.White);

        bool partnerCue = this.picked.Count == 1 && this.Stirs(this.SelectedZone);
        for (int i = 0; i < this.slotButtons.Count; i++)
        {
            Rectangle r = this.slotButtons[i].bounds;
            MenuKit.DrawSlot(b, r);
            if (i < this.picked.Count)
                this.picked[i].Item.drawInMenu(b, new Vector2(r.X, r.Y), 1f, 1f, 0.9f, StackDrawType.Hide);
            else if (partnerCue)
                DrawOutline(b, r, Color.Gold * (0.5f + 0.3f * (float)Math.Sin(time / 200.0)));
            if (i < this.slotButtons.Count - 1)
                MenuKit.DrawText(b, "+", r.Right + 16, r.Y + 16, Color.White, font: Game1.dialogueFont);
        }
        MenuKit.DrawButton(b, this.actionButton, ModServices.T("ui.bench.combine"), this.picked.Count > 0);

        int lineY = this.messageTop;
        if (this.AlreadyTried)
            lineY += MenuKit.DrawWrapped(b, ModServices.T("bench.already-tried"), left, lineY, innerWidth, Color.Pink);
        if (this.message != null)
            MenuKit.DrawWrapped(b, this.message, left, lineY, innerWidth, this.messageColor == Color.Black ? Color.White : Color.Lerp(this.messageColor, Color.White, 0.5f));
        else if (this.picked.Count == 0 && !this.AlreadyTried)
            MenuKit.DrawWrapped(b, ModServices.T("ui.bench.transmute-hint"), left, lineY, innerWidth, Color.LightGray);

        MenuKit.DrawText(b, ModServices.T(this.shelf.Count == 0 ? "ui.bench.no-elements" : "ui.bench.elements"), left, this.shelfTop, Color.White);
        this.DrawShelf(b, this.shelf, this.shelfButtons, t => this.picked.Count(p => string.Equals(p.Item.QualifiedItemId, t.Id, StringComparison.OrdinalIgnoreCase)));
    }

    private void DrawInfuse(SpriteBatch b, int left, int innerWidth)
    {
        InfusePlan? plan = this.Preview();
        Rectangle elementSlot = this.slotButtons[0].bounds, containerSlot = this.slotButtons[1].bounds;
        MenuKit.DrawSlot(b, elementSlot);
        MenuKit.DrawSlot(b, containerSlot);
        this.stagedElement?.Sample.drawInMenu(b, new Vector2(elementSlot.X, elementSlot.Y), 1f, 1f, 0.9f, StackDrawType.Hide);
        this.stagedContainer?.Sample.drawInMenu(b, new Vector2(containerSlot.X, containerSlot.Y), 1f, 1f, 0.9f, StackDrawType.Hide);
        MenuKit.DrawText(b, "+", elementSlot.Right + 20, elementSlot.Y + 12, font: Game1.dialogueFont);
        if (this.stagedContainer != null)
        {
            MenuKit.DrawButton(b, this.minusButton, "-", this.infuseCount > 1);
            MenuKit.DrawText(b, "x" + this.infuseCount, this.minusButton.bounds.Right + 12, this.minusButton.bounds.Y + 8, font: Game1.dialogueFont);
            MenuKit.DrawButton(b, this.plusButton, "+", this.infuseCount < this.stagedContainer.Total);
        }

        // The ghost card: the vial the pair makes, faded until Infuse strikes it (doc 16 §3a).
        var ghost = new Rectangle(this.plusButton.bounds.Right + 48, elementSlot.Y, 64, 64);
        MenuKit.DrawText(b, "=", ghost.X - 36, ghost.Y + 12, font: Game1.dialogueFont);
        MenuKit.DrawSlot(b, ghost);
        if (plan?.Vial is VialRow vial && plan.Stays)
            MenuKit.DrawItemIcon(b, vial.Vial, ghost, Color.White * (plan.Ready ? 0.9f : 0.4f));
        MenuKit.DrawButton(b, this.actionButton, ModServices.T("ui.bench.infuse-button"), plan?.Ready == true);

        string line = this.message ?? this.InfuseLine(plan);
        Color color = this.message != null ? this.messageColor : plan is { Ready: true } ? Color.DarkGreen : plan is null ? Color.DimGray : Color.DarkRed;
        MenuKit.DrawWrapped(b, line, left, this.messageTop, innerWidth, color);

        MenuKit.DrawText(b, ModServices.T(this.shelf.Count == 0 ? "ui.bench.no-elements" : "ui.bench.elements"), left, this.shelfTop);
        this.DrawShelf(b, this.shelf, this.shelfButtons, t => ReferenceEquals(t, this.stagedElement) ? 1 : 0);
        MenuKit.DrawText(b, ModServices.T(this.materials.Count == 0 ? "ui.bench.no-containers" : "ui.bench.containers"), left, this.materialTop);
        this.DrawShelf(b, this.materials, this.materialButtons, t => ReferenceEquals(t, this.stagedContainer) ? 1 : 0);
    }

    /// <summary>Shelf tiles with their count; a small chest mark shows how many wait in the block's chests.</summary>
    private void DrawShelf(SpriteBatch b, List<ShelfTile> tiles, List<ClickableComponent> buttons, Func<ShelfTile, int> staged)
    {
        for (int i = 0; i < buttons.Count && i < tiles.Count; i++)
        {
            Rectangle r = buttons[i].bounds;
            ShelfTile tile = tiles[i];
            MenuKit.DrawSlot(b, r);
            bool used = staged(tile) > 0;
            tile.Sample.drawInMenu(b, new Vector2(r.X, r.Y), 1f, used ? 0.5f : 1f, 0.9f, StackDrawType.Hide);
            Utility.drawTinyDigits(tile.Total, b, new Vector2(r.Right - Utility.getWidthOfTinyDigitString(tile.Total, 3f) - 4, r.Bottom - 22), 3f, 1f, Color.White);
            if (tile.InChests > 0)
                b.Draw(Game1.staminaRect, new Rectangle(r.X + 4, r.Bottom - 14, 10, 10), tile.InChests == tile.Total ? Color.SaddleBrown : Color.Peru);
        }
    }

    private static void DrawOutline(SpriteBatch b, Rectangle r, Color color)
    {
        const int t = 3;
        for (int x = r.X; x < r.Right; x += 12)
        {
            b.Draw(Game1.staminaRect, new Rectangle(x, r.Y, 6, t), color);
            b.Draw(Game1.staminaRect, new Rectangle(x, r.Bottom - t, 6, t), color);
        }
        for (int y = r.Y; y < r.Bottom; y += 12)
        {
            b.Draw(Game1.staminaRect, new Rectangle(r.X, y, t, 6), color);
            b.Draw(Game1.staminaRect, new Rectangle(r.Right - t, y, t, 6), color);
        }
    }

    // ── Processes ───────────────────────────────────────────────────────────────

    /// <summary>
    /// The Processes tab (doc 16 §3c, D41, D43, D44): a blueprint map of the block; draw a process by clicking its
    /// input chests, then each machine (choosing its recipe), then the end chest. Saved processes become the
    /// machines' tasks; a broken step says why.
    /// </summary>
    private sealed class Processes
    {
        private readonly BenchMenu menu;
        private readonly List<ClickableComponent> cells = new();
        private readonly List<(int X, int Y)> cellTiles = new();
        private readonly List<ClickableComponent> rows = new();
        private readonly List<ClickableComponent> choiceRows = new();
        private readonly ClickableComponent newButton = new(Rectangle.Empty, "new") { myID = ButtonBaseId };
        private readonly ClickableComponent deleteButton = new(Rectangle.Empty, "delete") { myID = ButtonBaseId + 1 };
        private readonly ClickableComponent editButton = new(Rectangle.Empty, "edit") { myID = ButtonBaseId + 2 };
        private readonly ClickableComponent undoButton = new(Rectangle.Empty, "undo") { myID = ButtonBaseId + 3 };
        private ProcessBook book = new();
        private ProcessRecord? draft;
        private (int X, int Y)? choosingFor;
        private IReadOnlyList<string> choices = Array.Empty<string>();
        private string? selected;
        private string? line;
        private int cell = 48;
        private (int X, int Y) origin;
        private Rectangle map;

        public Processes(BenchMenu menu) => this.menu = menu;

        public IEnumerable<ClickableComponent> Components
            => this.cells.Concat(this.rows).Concat(this.choiceRows)
                .Concat(new[] { this.newButton, this.deleteButton, this.editButton, this.undoButton }.Where(c => c.bounds != Rectangle.Empty));

        private GameLocation Location => this.menu.location;

        private Block Block => this.menu.block;

        public void Reload()
        {
            this.book = ModServices.Blocks.Processes(this.Location);
            if (this.selected != null && this.book.Get(this.selected) is null)
                this.selected = null;
        }

        /// <summary>The block's processes: those whose machines are in this Bench's block.</summary>
        private IEnumerable<ProcessRecord> Mine
            => this.book.Processes.Where(p => p.Steps.Any(s => this.Block.Contains(s.Tile)) || p.From.Any(f => this.Block.Contains(f.Tuple)));

        public void Layout(int left, int top, int width, int height)
        {
            int listWidth = 272;
            this.map = new Rectangle(left, top + 32, width - listWidth - 16, height - 32 - 72);
            IReadOnlySet<(int X, int Y)> walked = this.Block.Walked;
            int minX = walked.Count > 0 ? walked.Min(t => t.X) : 0, maxX = walked.Count > 0 ? walked.Max(t => t.X) : 0;
            int minY = walked.Count > 0 ? walked.Min(t => t.Y) : 0, maxY = walked.Count > 0 ? walked.Max(t => t.Y) : 0;
            int cols = maxX - minX + 1, rowsCount = maxY - minY + 1;
            this.cell = Math.Clamp(Math.Min(this.map.Width / Math.Max(1, cols), this.map.Height / Math.Max(1, rowsCount)), 20, 64);
            this.origin = (minX, minY);

            this.cells.Clear();
            this.cellTiles.Clear();
            int id = MapBaseId;
            foreach ((int X, int Y) tile in walked.OrderBy(t => t.Y).ThenBy(t => t.X))
            {
                BlockTile kind = ModServices.Blocks.KindAt(this.Location, tile);
                if (kind is not (BlockTile.Machine or BlockTile.Chest))
                    continue;
                this.cells.Add(new ClickableComponent(this.CellRect(tile), "cell") { myID = id++ });
                this.cellTiles.Add(tile);
            }
            WireCells(this.cells);

            int listLeft = this.map.Right + 16;
            this.rows.Clear();
            int y = top + 32;
            foreach (ProcessRecord _ in this.Mine.Take(8))
            {
                this.rows.Add(new ClickableComponent(new Rectangle(listLeft, y, listWidth, 44), "process") { myID = ListBaseId + this.rows.Count });
                y += 48;
            }
            this.choiceRows.Clear();
            if (this.choosingFor != null)
            {
                int cy = top + 32;
                foreach (string _ in this.choices.Take(8))
                {
                    this.choiceRows.Add(new ClickableComponent(new Rectangle(listLeft, cy, listWidth, 44), "choice") { myID = ListBaseId + 100 + this.choiceRows.Count });
                    cy += 48;
                }
            }

            int buttonsTop = top + height - 64;
            this.newButton.bounds = new Rectangle(left, buttonsTop, 180, 56);
            this.undoButton.bounds = new Rectangle(left + 192, buttonsTop, 160, 56);
            this.editButton.bounds = new Rectangle(left + 364, buttonsTop, 160, 56);
            this.deleteButton.bounds = new Rectangle(left + 536, buttonsTop, 180, 56);
            this.newButton.rightNeighborID = this.undoButton.myID;
            this.undoButton.leftNeighborID = this.newButton.myID;
            this.undoButton.rightNeighborID = this.editButton.myID;
            this.editButton.leftNeighborID = this.undoButton.myID;
            this.editButton.rightNeighborID = this.deleteButton.myID;
            this.deleteButton.leftNeighborID = this.editButton.myID;
            foreach (ClickableComponent c in new[] { this.newButton, this.undoButton, this.editButton, this.deleteButton })
                c.upNeighborID = this.cells.Count > 0 ? this.cells[^1].myID : -1;
        }

        private Rectangle CellRect((int X, int Y) tile)
            => new(this.map.X + (tile.X - this.origin.X) * this.cell, this.map.Y + (tile.Y - this.origin.Y) * this.cell, this.cell, this.cell);

        private static void WireCells(List<ClickableComponent> cells)
        {
            // Nearest cell in each direction, so a controller walks the map.
            foreach (ClickableComponent c in cells)
            {
                c.leftNeighborID = Nearest(cells, c, (dx, dy) => dx < 0 && Math.Abs(dy) <= Math.Abs(dx));
                c.rightNeighborID = Nearest(cells, c, (dx, dy) => dx > 0 && Math.Abs(dy) <= Math.Abs(dx));
                c.upNeighborID = Nearest(cells, c, (dx, dy) => dy < 0 && Math.Abs(dx) <= Math.Abs(dy));
                c.downNeighborID = Nearest(cells, c, (dx, dy) => dy > 0 && Math.Abs(dx) <= Math.Abs(dy), ButtonBaseId);
            }
        }

        private static int Nearest(List<ClickableComponent> cells, ClickableComponent from, Func<int, int, bool> inDirection, int fallback = -1)
        {
            ClickableComponent? best = null;
            int bestDistance = int.MaxValue;
            foreach (ClickableComponent c in cells)
            {
                int dx = c.bounds.Center.X - from.bounds.Center.X, dy = c.bounds.Center.Y - from.bounds.Center.Y;
                if (c == from || !inDirection(dx, dy))
                    continue;
                int distance = dx * dx + dy * dy;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = c;
                }
            }
            return best?.myID ?? fallback;
        }

        public bool Cancel()
        {
            if (this.draft is null)
                return false;
            this.draft = null;
            this.choosingFor = null;
            this.line = null;
            this.menu.Layout();
            return true;
        }

        public void Click(int x, int y)
        {
            if (this.choosingFor is (int X, int Y) machineTile)
            {
                for (int i = 0; i < this.choiceRows.Count; i++)
                {
                    if (!this.choiceRows[i].containsPoint(x, y))
                        continue;
                    this.draft!.Steps.Add(new ProcessStep { X = machineTile.X, Y = machineTile.Y, RecipeId = this.choices[i] });
                    this.choosingFor = null;
                    this.line = ModServices.T("ui.processes.next-machine");
                    Game1.playSound("smallSelect");
                    this.menu.Layout();
                    return;
                }
            }

            if (this.newButton.containsPoint(x, y))
            {
                this.draft = new ProcessRecord { Id = "" };
                this.choosingFor = null;
                this.selected = null;
                this.line = ModServices.T("ui.processes.pick-inputs");
                Game1.playSound("smallSelect");
                this.menu.Layout();
                return;
            }
            if (this.undoButton.containsPoint(x, y) && this.draft != null)
            {
                if (this.choosingFor != null)
                    this.choosingFor = null;
                else if (this.draft.To != null)
                    this.draft.To = null;
                else if (this.draft.Steps.Count > 0)
                    this.draft.Steps.RemoveAt(this.draft.Steps.Count - 1);
                else if (this.draft.From.Count > 0)
                    this.draft.From.RemoveAt(this.draft.From.Count - 1);
                Game1.playSound("dwop");
                this.menu.Layout();
                return;
            }
            if (this.editButton.containsPoint(x, y) && this.selected != null && this.book.Get(this.selected) is ProcessRecord editing)
            {
                this.draft = new ProcessRecord
                {
                    Id = editing.Id,
                    From = editing.From.ToList(),
                    Steps = editing.Steps.Select(s => new ProcessStep { X = s.X, Y = s.Y, RecipeId = s.RecipeId }).ToList(),
                    To = null,
                };
                this.line = ModServices.T("ui.processes.editing");
                Game1.playSound("smallSelect");
                this.menu.Layout();
                return;
            }
            if (this.deleteButton.containsPoint(x, y) && this.selected != null)
            {
                ProcessBook changed = ModServices.Blocks.Processes(this.Location);
                changed.Delete(this.selected);
                ModServices.Blocks.SaveProcesses(this.Location, changed, Who);
                this.selected = null;
                this.line = ModServices.T("ui.processes.deleted");
                Game1.playSound("trashcan");
                this.Reload();
                this.menu.Layout();
                return;
            }

            for (int i = 0; i < this.rows.Count; i++)
            {
                if (!this.rows[i].containsPoint(x, y) || this.draft != null)
                    continue;
                ProcessRecord process = this.Mine.ElementAt(i);
                this.selected = this.selected == process.Id ? null : process.Id;
                Game1.playSound("smallSelect");
                return;
            }

            for (int i = 0; i < this.cells.Count; i++)
            {
                if (!this.cells[i].containsPoint(x, y))
                    continue;
                this.ClickTile(this.cellTiles[i]);
                return;
            }
        }

        private void ClickTile((int X, int Y) tile)
        {
            if (this.draft is null)
            {
                this.line = ModServices.T("ui.processes.press-new");
                Game1.playSound("cancel");
                return;
            }
            BlockTile kind = ModServices.Blocks.KindAt(this.Location, tile);
            if (kind == BlockTile.Chest)
            {
                if (this.draft.Steps.Count == 0)
                {
                    // Input chests: click to add, click again to take it off (D44).
                    int at = this.draft.From.FindIndex(f => f.Tuple == tile);
                    if (at >= 0)
                        this.draft.From.RemoveAt(at);
                    else
                        this.draft.From.Add(TilePoint.Of(tile));
                    this.line = ModServices.T(this.draft.From.Count > 0 ? "ui.processes.pick-machine" : "ui.processes.pick-inputs");
                    Game1.playSound("smallSelect");
                }
                else
                {
                    this.draft.To = TilePoint.Of(tile);
                    this.Finish();
                }
                this.menu.Layout();
                return;
            }
            if (kind == BlockTile.Machine)
            {
                if (this.draft.From.Count == 0)
                {
                    this.line = ModServices.T("ui.processes.inputs-first");
                    Game1.playSound("cancel");
                    return;
                }
                if (ModServices.Blocks.World(this.Location, this.Block).ApparatusAt(tile) is not ApparatusRow row)
                {
                    this.line = ModServices.T("ui.processes.not-ours");
                    Game1.playSound("cancel");
                    return;
                }
                string? previous = this.draft.Steps.Count > 0 ? this.draft.Steps[^1].RecipeId : null;
                this.choices = ModServices.Content.ProcessRules.Choices(row, previous, ModServices.Farm.Codex);
                if (this.choices.Count == 0)
                {
                    this.line = ModServices.T(previous is null ? "ui.processes.no-choices" : "ui.processes.not-fed");
                    Game1.playSound("cancel");
                    return;
                }
                this.choosingFor = tile;
                this.line = ModServices.T("ui.processes.pick-recipe", new { name = row.ItemId != null ? MenuKit.ItemName(row.ItemId) : row.Id });
                Game1.playSound("smallSelect");
                this.menu.Layout();
            }
        }

        /// <summary>Checks the drawn process and saves it, or says what's wrong and keeps the drawing.</summary>
        private void Finish()
        {
            ProcessRecord process = this.draft!;
            ProcessBook changed = ModServices.Blocks.Processes(this.Location);
            bool editing = process.Id.Length > 0;
            if (!editing)
                process.Id = changed.NewId();
            ProcessCheck check = ModServices.Content.ProcessRules.Check(process, changed, ModServices.Blocks.World(this.Location, this.Block), ModServices.Farm.Codex);
            if (!check.IsOk)
            {
                if (!editing)
                    process.Id = "";
                process.To = null;
                this.line = Problem(check);
                Game1.playSound("cancel");
                return;
            }
            if (editing)
                changed.Delete(process.Id);
            changed.Processes.Add(process);
            ModServices.Blocks.SaveProcesses(this.Location, changed, Who);
            this.draft = null;
            this.selected = process.Id;
            this.line = ModServices.T("ui.processes.saved");
            Game1.playSound("reward");
            this.Reload();
        }

        private static string Problem(ProcessCheck check)
            => ModServices.T("process." + check.Problem, new { step = check.StepIndex + 1, other = check.OtherProcessId ?? "" });

        private string Describe(ProcessRecord process)
        {
            string steps = string.Join(" > ", process.Steps.Select(s => MachineService.TaskName(s.RecipeId)));
            return $"{process.Id}: {steps}";
        }

        public string? Hover(int x, int y)
        {
            for (int i = 0; i < this.cells.Count; i++)
            {
                if (!this.cells[i].containsPoint(x, y))
                    continue;
                SObject? obj = BlockService.ObjectAt(this.Location, this.cellTiles[i]);
                if (obj is null)
                    return null;
                var lines = new List<string> { obj.DisplayName };
                if (obj is Chest)
                {
                    if (this.book.IsInputChest(this.cellTiles[i]))
                        lines.Add(ModServices.T("ui.processes.input-chest"));
                }
                else
                    lines.AddRange(ModServices.Machines.Describe(obj, Who));
                return string.Join("\n", lines);
            }
            for (int i = 0; i < this.rows.Count; i++)
            {
                if (this.rows[i].containsPoint(x, y) && this.Mine.ElementAtOrDefault(i) is ProcessRecord process)
                {
                    ProcessCheck check = ModServices.Content.ProcessRules.Check(process, this.book, ModServices.Blocks.World(this.Location, this.Block), ModServices.Farm.Codex);
                    return this.Describe(process) + (check.IsOk ? "" : "\n" + Problem(check));
                }
            }
            for (int i = 0; i < this.choiceRows.Count; i++)
                if (this.choiceRows[i].containsPoint(x, y))
                    return MachineService.TaskName(this.choices[i]);
            return null;
        }

        public void Draw(SpriteBatch b)
        {
            BenchMenu m = this.menu;
            int left = this.map.X;
            MenuKit.DrawWrapped(b, this.line ?? ModServices.T(this.cells.Count == 0 ? "ui.processes.empty-block" : "ui.processes.hint"), left, this.map.Y - 32, this.map.Width + 288, Color.White);

            // Blueprint grid.
            b.Draw(Game1.staminaRect, this.map, new Color(20, 50, 100) * 0.6f);
            foreach ((int X, int Y) tile in this.Block.Walked)
            {
                Rectangle r = this.CellRect(tile);
                DrawOutline(b, r, Color.LightSkyBlue * 0.25f);
                BlockTile kind = ModServices.Blocks.KindAt(this.Location, tile);
                SObject? obj = BlockService.ObjectAt(this.Location, tile);
                if (kind == BlockTile.Connector)
                    b.Draw(Game1.staminaRect, new Rectangle(r.X + r.Width / 3, r.Y + r.Height / 3, r.Width / 3, r.Height / 3), Color.LightSkyBlue * 0.5f);
                else if (obj is Chest chest)
                {
                    // D43: the chest's own in-game type and colour.
                    float scale = r.Width / 64f;
                    chest.drawInMenu(b, new Vector2(r.X, r.Y), scale * 0.9f, 1f, 0.9f, StackDrawType.Hide, Color.White, false);
                    if (chest.playerChoiceColor.Value != Color.Black)
                        b.Draw(Game1.staminaRect, new Rectangle(r.X + 2, r.Bottom - 8, r.Width - 4, 6), chest.playerChoiceColor.Value);
                }
                else if (obj != null)
                    obj.drawInMenu(b, new Vector2(r.X, r.Y), r.Width / 64f * 0.9f, kind == BlockTile.Bench ? 0.6f : 1f, 0.9f, StackDrawType.Hide, Color.White, false);
            }

            // Saved processes: green when fine, red when a step is broken; the selected one is brighter.
            IProcessWorld world = ModServices.Blocks.World(this.Location, this.Block);
            foreach (ProcessRecord process in this.Mine)
            {
                bool ok = ModServices.Content.ProcessRules.Check(process, this.book, world, ModServices.Farm.Codex).IsOk;
                Color color = (ok ? Color.LimeGreen : Color.Red) * (process.Id == this.selected ? 1f : 0.55f);
                this.DrawPath(b, process, color);
            }
            if (this.draft != null)
            {
                this.DrawPath(b, this.draft, Color.White);
                foreach (TilePoint from in this.draft.From)
                    DrawOutline(b, this.CellRect(from.Tuple), Color.White);
                if (this.choosingFor is (int X, int Y) choosing)
                    DrawOutline(b, this.CellRect(choosing), Color.Gold);
            }

            // The list on the right: recipe choices while picking, else the block's processes.
            int listLeft = this.map.Right + 16;
            if (this.choosingFor != null)
            {
                MenuKit.DrawText(b, ModServices.T("ui.processes.choose"), listLeft, this.map.Y - 4 - 28, Color.White);
                for (int i = 0; i < this.choiceRows.Count; i++)
                    MenuKit.DrawButton(b, this.choiceRows[i], MenuKit.Fit(MachineService.TaskName(this.choices[i]), this.choiceRows[i].bounds.Width - 24));
            }
            else
            {
                int i = 0;
                foreach (ProcessRecord process in this.Mine.Take(this.rows.Count))
                {
                    bool ok = ModServices.Content.ProcessRules.Check(process, this.book, world, ModServices.Farm.Codex).IsOk;
                    string label = MenuKit.Fit((ok ? "" : "! ") + this.Describe(process), this.rows[i].bounds.Width - 24);
                    MenuKit.DrawButton(b, this.rows[i], label, process.Id == this.selected || this.selected is null);
                    i++;
                }
                if (this.rows.Count == 0)
                    MenuKit.DrawWrapped(b, ModServices.T("ui.processes.none"), listLeft, this.map.Y, 272, Color.LightGray);
            }

            MenuKit.DrawButton(b, this.newButton, ModServices.T("ui.processes.new"), this.draft is null);
            MenuKit.DrawButton(b, this.undoButton, ModServices.T("ui.processes.undo"), this.draft != null);
            MenuKit.DrawButton(b, this.editButton, ModServices.T("ui.processes.edit"), this.draft is null && this.selected != null);
            MenuKit.DrawButton(b, this.deleteButton, ModServices.T("ui.processes.delete"), this.draft is null && this.selected != null);
        }

        private void DrawPath(SpriteBatch b, ProcessRecord process, Color color)
        {
            if (process.Steps.Count > 0)
            {
                foreach (TilePoint from in process.From)
                    this.Arrow(b, from.Tuple, process.Steps[0].Tile, color);
                for (int i = 1; i < process.Steps.Count; i++)
                    this.Arrow(b, process.Steps[i - 1].Tile, process.Steps[i].Tile, color);
                if (process.To is TilePoint to)
                    this.Arrow(b, process.Steps[^1].Tile, to.Tuple, color);
            }
        }

        private void Arrow(SpriteBatch b, (int X, int Y) fromTile, (int X, int Y) toTile, Color color)
        {
            Vector2 from = this.CellRect(fromTile).Center.ToVector2();
            Vector2 to = this.CellRect(toTile).Center.ToVector2();
            Vector2 delta = to - from;
            if (delta.LengthSquared() < 1f)
                return;
            Vector2 direction = Vector2.Normalize(delta);
            Vector2 start = from + direction * (this.cell / 3f), end = to - direction * (this.cell / 3f);
            Line(b, start, end, color, 3f);
            float angle = (float)Math.Atan2(direction.Y, direction.X);
            Line(b, end, end + new Vector2((float)Math.Cos(angle + 2.6f), (float)Math.Sin(angle + 2.6f)) * 10f, color, 3f);
            Line(b, end, end + new Vector2((float)Math.Cos(angle - 2.6f), (float)Math.Sin(angle - 2.6f)) * 10f, color, 3f);
        }

        private static void Line(SpriteBatch b, Vector2 start, Vector2 end, Color color, float thickness)
        {
            Vector2 delta = end - start;
            b.Draw(Game1.staminaRect, start, null, color, (float)Math.Atan2(delta.Y, delta.X), new Vector2(0f, 0.5f), new Vector2(delta.Length(), thickness), SpriteEffects.None, 1f);
        }
    }
}
