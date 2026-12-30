using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game.UI;

/// <summary>Экран древа пассивок (открывается в пещере). Минималистичный, целиком рисуется в _Draw.</summary>
public partial class TreeScreen : Control
{
    private const float BaseRadius = 252f;
    private static readonly Vector2 TreeCenter = new(450f, 360f);
    private const float PanelX = 900f;
    private const float PanelW = 364f;

    private GameRoot _game;
    private float _zoom = 0.73f;
    private Vector2 _pan = Vector2.Zero;
    private string _hoverId;
    private string _debugHoverLock;
    private bool _lmbDown;
    private bool _dragging;
    private Vector2 _pressPos;
    private Vector2 _lastMousePos;
    private bool _mbPanning;
    private Rect2 _respecRect;

    public void Setup(GameRoot game)
    {
        _game = game;
    }

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Stop;
        Visible = false;
        FocusMode = FocusModeEnum.All;
    }

    public void Open()
    {
        Visible = true;
        GrabFocus();
        QueueRedraw();
    }

    public void DebugHover(string id)
    {
        _debugHoverLock = id;
        _hoverId = id;
        QueueRedraw();
    }

    public void Close()
    {
        Visible = false;
        _debugHoverLock = null;
        _hoverId = null;
        _lmbDown = false;
        _dragging = false;
        _mbPanning = false;
    }

    public override void _Process(double delta)
    {
        if (Visible) QueueRedraw();
    }

    private Vector2 NodePos(TreeNodeDef def, float zoom)
    {
        return TreeCenter + _pan + new Vector2(def.X, def.Y) * (BaseRadius * zoom);
    }

    private float NodeRadius(TreeNodeDef def, float zoom)
    {
        float k = Mathf.Clamp(zoom, 0.68f, 1.35f);
        float r = def.Kind switch
        {
            TreeNodeKind.Center => 24f,
            TreeNodeKind.Small => 8.5f,
            TreeNodeKind.Medium => 14.5f,
            TreeNodeKind.Final => 24f,
            TreeNodeKind.IntersectionSmall => 9f,
            TreeNodeKind.IntersectionMedium => 15.5f,
            TreeNodeKind.GrandFinal => 27f,
            TreeNodeKind.IntersectionFinal => 21.5f,
            _ => 9f,
        };
        return r * k;
    }

    private static Color BranchColor(TreeNodeDef def)
    {
        Color c = Palette.Hex(StatInfo.ColorHex(def.Branch));
        if (def.SecondaryBranch.HasValue)
        {
            c = c.Lerp(Palette.Hex(StatInfo.ColorHex(def.SecondaryBranch.Value)), 0.5f);
        }
        return c;
    }

    private string HitTest(Vector2 mouse)
    {
        TreeNodeDef best = null;
        float bestDist = float.MaxValue;
        foreach (TreeNodeDef def in PassiveTreeDefinition.All)
        {
            Vector2 p = NodePos(def, _zoom);
            float r = NodeRadius(def, _zoom) + 5f;
            float d = p.DistanceTo(mouse);
            if (d <= r && d < bestDist)
            {
                bestDist = d;
                best = def;
            }
        }
        return best?.Id;
    }

    public override void _Input(InputEvent @event)
    {
        if (!Visible) return;

        if (@event is InputEventMouseMotion mm)
        {
            Vector2 pos = mm.Position;
            _hoverId = _debugHoverLock ?? HitTest(pos);
            if (_mbPanning || (_lmbDown && _dragging))
            {
                _pan += pos - _lastMousePos;
            }
            else if (_lmbDown && pos.DistanceTo(_pressPos) > 6f)
            {
                _dragging = true;
                _pan += pos - _lastMousePos;
            }
            _lastMousePos = pos;
            return;
        }

        if (@event is InputEventMouseButton mb)
        {
            Vector2 pos = mb.Position;
            _lastMousePos = pos;
            if (mb.ButtonIndex == MouseButton.WheelUp && mb.Pressed)
            {
                ZoomAt(pos, 1.12f);
                return;
            }
            if (mb.ButtonIndex == MouseButton.WheelDown && mb.Pressed)
            {
                ZoomAt(pos, 1f / 1.12f);
                return;
            }
            if (mb.ButtonIndex == MouseButton.Middle)
            {
                _mbPanning = mb.Pressed;
                return;
            }
            if (mb.ButtonIndex == MouseButton.Left)
            {
                if (mb.Pressed)
                {
                    Sfx.Play2D("ui_click", -4f);
                    _lmbDown = true;
                    _dragging = false;
                    _pressPos = pos;
                    if (_respecRect.HasPoint(pos))
                    {
                        _game.RespecTree();
                        _lmbDown = false;
                    }
                }
                else
                {
                    bool wasDrag = _dragging;
                    _lmbDown = false;
                    _dragging = false;
                    if (!wasDrag)
                    {
                        string id = HitTest(pos);
                        if (id != null && !_game.Tree.IsAllocated(id))
                        {
                            _game.TryAllocateNode(id);
                        }
                    }
                }
                return;
            }
            if (mb.ButtonIndex == MouseButton.Right && mb.Pressed)
            {
                string id = HitTest(pos);
                if (id != null && _game.Tree.IsAllocated(id) && id != PassiveTreeDefinition.CenterId)
                {
                    _game.TryDeallocateNode(id);
                }
            }
        }
    }

    private void ZoomAt(Vector2 mouse, float factor)
    {
        Vector2 world = (mouse - TreeCenter - _pan) / _zoom;
        _zoom = Mathf.Clamp(_zoom * factor, 0.6f, 1.9f);
        _pan = mouse - TreeCenter - world * _zoom;
    }

    // ===== Отрисовка =====

    public override void _Draw()
    {
        if (_game == null) return;
        Vector2 size = GetViewportRect().Size;
        Font font = ThemeDB.FallbackFont;
        Color bg = Palette.Hex("#0a0c11");
        DrawRect(new Rect2(0, 0, size.X, size.Y), new Color(bg.R, bg.G, bg.B, 0.97f));

        DrawBackdrop(font, size);
        DrawConnections();
        DrawNodes(font);
        DrawPanel(font, size);
        DrawTooltip(font, size);
    }

    private void DrawBackdrop(Font font, Vector2 size)
    {
        Vector2 c = TreeCenter + _pan;
        foreach (float r in new[] { 0.34f, 0.6f, 0.86f, 1.06f })
        {
            DrawArc(c, r * BaseRadius * _zoom, 0f, Mathf.Tau, 72, new Color(0.55f, 0.62f, 0.75f, 0.055f), 1.5f, true);
        }
        string hints = "ЛКМ — взять  ·  ПКМ — вернуть  ·  колесо — масштаб  ·  перетаскивание — сдвиг  ·  T / Esc — закрыть";
        DrawString(font, new Vector2(30, size.Y - 20), hints, HorizontalAlignment.Left, -1, 11, Palette.Hex("#687286"));
    }

    private void DrawConnections()
    {
        PassiveTreeState tree = _game.Tree;

        // Пунктирные линии-гейты от пересечений к опорным нодам соседних веток.
        for (int i = 0; i < 6; i++)
        {
            var entry = PassiveTreeDefinition.Get($"inter_{i}_1");
            Vector2 pEntry = NodePos(entry, _zoom);
            bool gate = tree.GateSatisfied(i);
            Color colA = Palette.Hex(StatInfo.ColorHex(StatInfo.Order[i]));
            Color colB = Palette.Hex(StatInfo.ColorHex(StatInfo.Order[(i + 1) % 6]));
            var anchorA = PassiveTreeDefinition.Get(PassiveTreeDefinition.GateAnchorId(i));
            var anchorB = PassiveTreeDefinition.Get(PassiveTreeDefinition.GateAnchorId((i + 1) % 6));
            float alpha = gate ? 0.36f : 0.13f;
            DrawDashedLine(pEntry, NodePos(anchorA, _zoom), new Color(colA.R, colA.G, colA.B, alpha), 1.4f, 6f);
            DrawDashedLine(pEntry, NodePos(anchorB, _zoom), new Color(colB.R, colB.G, colB.B, alpha), 1.4f, 6f);
        }

        // Рёбра «родитель → нода».
        foreach (TreeNodeDef def in PassiveTreeDefinition.All)
        {
            if (def.Kind == TreeNodeKind.Center) continue;
            Color col = BranchColor(def);
            Vector2 pChild = NodePos(def, _zoom);
            bool childAlloc = tree.IsAllocated(def.Id);
            bool allParentsAlloc = def.PrereqAll.All(p => tree.IsAllocated(p));
            foreach (string parentId in def.PrereqAll)
            {
                var parent = PassiveTreeDefinition.Get(parentId);
                Vector2 pParent = NodePos(parent, _zoom);
                bool parentAlloc = tree.IsAllocated(parentId);
                Color line;
                float width;
                if (childAlloc)
                {
                    line = new Color(col.R, col.G, col.B, 0.95f);
                    width = 4.2f;
                }
                else if (parentAlloc && allParentsAlloc)
                {
                    line = new Color(col.R, col.G, col.B, 0.52f);
                    width = 2.8f;
                }
                else if (parentAlloc)
                {
                    line = new Color(col.R, col.G, col.B, 0.3f);
                    width = 2.2f;
                }
                else
                {
                    line = new Color(0.42f, 0.47f, 0.56f, 0.2f);
                    width = 1.8f;
                }
                DrawLine(pParent, pChild, line, width, true);
            }
        }
    }

    private void DrawDashedLine(Vector2 from, Vector2 to, Color color, float width, float dash)
    {
        float total = from.DistanceTo(to);
        if (total < 0.01f) return;
        Vector2 dir = (to - from) / total;
        float t = 0f;
        while (t < total)
        {
            float end = Mathf.Min(total, t + dash);
            DrawLine(from + dir * t, from + dir * end, color, width, true);
            t += dash * 2f;
        }
    }

    private static bool CircleIntersectsRect(Vector2 center, float radius, Rect2 rect)
    {
        float cx = Mathf.Clamp(center.X, rect.Position.X, rect.Position.X + rect.Size.X);
        float cy = Mathf.Clamp(center.Y, rect.Position.Y, rect.Position.Y + rect.Size.Y);
        return center.DistanceSquaredTo(new Vector2(cx, cy)) < radius * radius;
    }

    private struct LabelInfo
    {
        public Rect2 Rect;
        public int FontSize;
        public string Text;
        public Color Color;
    }

    private void DrawNodes(Font font)
    {
        PassiveTreeState tree = _game.Tree;
        Vector2 view = GetViewportRect().Size;

        // Позиции и радиусы всех видимых нод — для аккуратного размещения подписей.
        var nodeCircles = new List<(Vector2 pos, float r)>();
        foreach (TreeNodeDef d in PassiveTreeDefinition.All)
        {
            Vector2 np = NodePos(d, _zoom);
            if (np.X < -50 || np.X > 950 || np.Y < -50 || np.Y > view.Y + 50) continue;
            nodeCircles.Add((np, NodeRadius(d, _zoom)));
        }

        // Подписи только у финалов/великих финалов веток и капстоунов пересечений; подбираем свободное место вокруг ноды.
        var labels = new Dictionary<string, LabelInfo>();
        foreach (TreeNodeDef def in PassiveTreeDefinition.All)
        {
            bool isFinal = def.Kind == TreeNodeKind.Final || def.Kind == TreeNodeKind.GrandFinal;
            bool isInterCapstone = def.Kind == TreeNodeKind.IntersectionMedium || def.Kind == TreeNodeKind.IntersectionFinal;
            if (!isFinal && !isInterCapstone) continue;
            if (_zoom < 0.72f && isFinal) continue;
            Vector2 p = NodePos(def, _zoom);
            if (p.X < -50 || p.X > 950 || p.Y < -50 || p.Y > view.Y + 50) continue;
            float r = NodeRadius(def, _zoom);
            bool alloc = tree.IsAllocated(def.Id);
            bool can = !alloc && tree.CanAllocate(def.Id);
            Color branch = BranchColor(def);
            Color textCol = alloc ? branch.Lerp(Colors.White, 0.6f) : (can ? branch.Lerp(Colors.White, 0.35f) : Palette.Hex("#7c869b"));
            int size = isFinal ? 13 : 11;
            float textW = font.GetStringSize(def.Name, HorizontalAlignment.Left, -1, size).X;
            float w = textW + 10f;
            float h = size + 8f;

            Vector2 radial = p - (TreeCenter + _pan);
            if (radial.LengthSquared() < 0.01f) radial = new Vector2(0, -1);
            radial = radial.Normalized();
            float baseAngle = Mathf.Atan2(radial.Y, radial.X);
            float[] offsets = { 0f, 0.28f, -0.28f, 0.55f, -0.55f, 0.82f, -0.82f, 1.1f, -1.1f, 1.38f, -1.38f, 1.65f, -1.65f, 1.92f, -1.92f, 2.2f, -2.2f, 2.48f, -2.48f, 2.75f, -2.75f, 3.14159f };
            Rect2 best = default;
            bool found = false;
            foreach (float off in offsets)
            {
                float ang = baseAngle + off;
                Vector2 dir = new(Mathf.Cos(ang), Mathf.Sin(ang));
                Vector2 tp = p + dir * (r + 11f);
                Rect2 rect;
                if (dir.X > 0.35f) rect = new Rect2(tp.X, tp.Y - h * 0.5f, w, h);
                else if (dir.X < -0.35f) rect = new Rect2(tp.X - w, tp.Y - h * 0.5f, w, h);
                else rect = new Rect2(tp.X - w * 0.5f, dir.Y < 0 ? tp.Y - h : tp.Y, w, h);
                if (rect.Position.X < 6f || rect.Position.X + rect.Size.X > 892f || rect.Position.Y < 6f || rect.Position.Y + rect.Size.Y > view.Y - 34f) continue;
                bool ok = true;
                foreach (var (pos, rad) in nodeCircles)
                {
                    if (CircleIntersectsRect(pos, rad + 3f, rect)) { ok = false; break; }
                }
                if (ok)
                {
                    foreach (var other in labels.Values)
                    {
                        if (other.Rect.Grow(2f).Intersects(rect)) { ok = false; break; }
                    }
                }
                if (ok)
                {
                    best = rect;
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                Vector2 tp = p + radial * (r + 11f);
                best = radial.X >= 0f
                    ? new Rect2(tp.X, tp.Y - h * 0.5f, w, h)
                    : new Rect2(tp.X - w, tp.Y - h * 0.5f, w, h);
                // Крайний случай: не даём подписи уехать за экран или на панель.
                best.Position = new Vector2(
                    Mathf.Clamp(best.Position.X, 6f, 892f - w),
                    Mathf.Clamp(best.Position.Y, 6f, view.Y - 34f - h));
            }
            labels[def.Id] = new LabelInfo { Rect = best, FontSize = size, Text = def.Name, Color = textCol };
        }

        foreach (TreeNodeDef def in PassiveTreeDefinition.All)
        {
            Vector2 p = NodePos(def, _zoom);
            if (p.X < -50 || p.X > 950 || p.Y < -50 || p.Y > view.Y + 50) continue;
            float r = NodeRadius(def, _zoom);
            Color branch = BranchColor(def);
            bool alloc = tree.IsAllocated(def.Id);
            bool can = !alloc && tree.CanAllocate(def.Id);
            bool hovered = _hoverId == def.Id;

            if (def.Kind == TreeNodeKind.Center)
            {
                DrawCircle(p, r + 7f, new Color(0.92f, 0.85f, 0.62f, 0.12f));
                DrawCircle(p, r, Palette.Hex("#d9c27a"));
                DrawCircle(p, r * 0.62f, Palette.Hex("#3c3524"));
                DrawCircle(p, r * 0.3f, Palette.Hex("#f0e2b0"));
                if (hovered) DrawArc(p, r + 4f, 0f, Mathf.Tau, 36, Colors.White, 2f, true);
                continue;
            }

            bool isMedium = def.Kind == TreeNodeKind.Medium || def.Kind == TreeNodeKind.IntersectionMedium;
            bool isFinal = def.Kind == TreeNodeKind.Final || def.Kind == TreeNodeKind.GrandFinal;
            bool isGrand = def.Kind == TreeNodeKind.GrandFinal;
            bool isInterFinal = def.Kind == TreeNodeKind.IntersectionFinal;
            bool hasDiamond = isFinal || isInterFinal;

            // Ореол средней ноды — чтобы она читалась среди малых.
            if (isMedium || isInterFinal)
            {
                float haloAlpha = alloc ? 0.42f : (can ? 0.46f : 0.24f);
                DrawArc(p, r + 4.5f, 0f, Mathf.Tau, 32, new Color(branch.R, branch.G, branch.B, haloAlpha), 1.8f, true);
            }
            if (isFinal)
            {
                float glow = alloc ? 0.3f : (can ? 0.2f : 0.08f);
                DrawCircle(p, r + (isGrand ? 9f : 7f), new Color(branch.R, branch.G, branch.B, glow));
            }

            Color iconColor = Palette.Hex("#55607a");
            Color iconBg = Palette.Hex("#171b24");
            Color diamondDark = Palette.Hex("#1c1f29");
            Color diamondDim = new Color(branch.R * 0.32f, branch.G * 0.32f, branch.B * 0.32f, 1f);
            Color diamondLine = isFinal ? branch.Lerp(Colors.White, 0.15f) : new Color(branch.R, branch.G, branch.B, 0.85f);

            if (alloc)
            {
                Color fill = branch.Lerp(Colors.White, 0.1f);
                DrawCircle(p, r, fill);
                DrawArc(p, r, 0f, Mathf.Tau, 36, Palette.Hex("#f7f1e1"), isFinal ? 2.4f : (isInterFinal ? 2.2f : 1.8f), true);
                if (hasDiamond)
                {
                    Vector2[] diamond = { p + new Vector2(0, -r * 0.72f), p + new Vector2(r * 0.72f, 0), p + new Vector2(0, r * 0.72f), p + new Vector2(-r * 0.72f, 0) };
                    DrawColoredPolygon(diamond, diamondDark);
                    Vector2[] outline = { diamond[0], diamond[1], diamond[2], diamond[3], diamond[0] };
                    DrawPolyline(outline, new Color(0.95f, 0.90f, 0.78f, 0.35f), 1.2f, true);
                    iconBg = diamondDark;
                    iconColor = branch.Lerp(Colors.White, 0.62f);
                }
                else
                {
                    iconBg = fill;
                    iconColor = Palette.Hex("#161a24");
                }
            }
            else if (can)
            {
                Color fill = new Color(branch.R * 0.3f, branch.G * 0.3f, branch.B * 0.3f, 1f);
                DrawCircle(p, r, fill);
                DrawArc(p, r, 0f, Mathf.Tau, 32, branch.Lerp(Colors.White, 0.15f), isMedium || hasDiamond ? 2.6f : 2.2f, true);
                if (hasDiamond)
                {
                    Vector2[] diamond = { p + new Vector2(0, -r * 0.72f), p + new Vector2(r * 0.72f, 0), p + new Vector2(0, r * 0.72f), p + new Vector2(-r * 0.72f, 0) };
                    DrawColoredPolygon(diamond, diamondDim);
                    Vector2[] outline = { diamond[0], diamond[1], diamond[2], diamond[3], diamond[0] };
                    DrawPolyline(outline, diamondLine, 1.6f, true);
                    iconBg = diamondDim;
                }
                else
                {
                    iconBg = fill;
                }
                iconColor = branch.Lerp(Colors.White, 0.42f);
            }
            else
            {
                DrawCircle(p, r, Palette.Hex("#171b24"));
                DrawArc(p, r, 0f, Mathf.Tau, 28, isMedium || hasDiamond ? new Color(branch.R * 0.65f, branch.G * 0.65f, branch.B * 0.65f, 0.55f) : Palette.Hex("#3a4354"), 1.8f, true);
                if (hasDiamond)
                {
                    Vector2[] diamond = { p + new Vector2(0, -r * 0.66f), p + new Vector2(r * 0.66f, 0), p + new Vector2(0, r * 0.66f), p + new Vector2(-r * 0.66f, 0) };
                    DrawColoredPolygon(diamond, diamondDim);
                    Vector2[] outline = { diamond[0], diamond[1], diamond[2], diamond[3], diamond[0] };
                    DrawPolyline(outline, new Color(branch.R * 0.65f, branch.G * 0.65f, branch.B * 0.65f, 0.5f), 1.3f, true);
                    iconBg = diamondDim;
                }
                iconColor = branch.Lerp(Palette.Hex("#55607a"), 0.55f);
            }

            // Пиктограмма ноды: рисуется после фона и до подписей.
            TreeIconKind icon = TreeIcons.KindFor(def);
            if (icon != TreeIconKind.None)
            {
                float iconR = hasDiamond ? r * 0.52f : r * 0.58f;
                TreeIconPainter.Draw(this, icon, p, iconR, iconColor, iconBg);
            }

            if (hovered)
            {
                DrawArc(p, r + 5.5f, 0f, Mathf.Tau, 36, Colors.White, 2.2f, true);
            }

        }

        // Подписи с тёмной подложкой — поверх линий и нод.
        foreach (LabelInfo label in labels.Values)
        {
            DrawRect(label.Rect, new Color(0.04f, 0.05f, 0.07f, 0.82f));
            DrawString(font, new Vector2(label.Rect.Position.X + 5f, label.Rect.Position.Y + label.FontSize + 3f),
                label.Text, HorizontalAlignment.Left, -1, label.FontSize, label.Color);
        }
    }

    private void DrawPanel(Font font, Vector2 size)
    {
        PlayerProgress progress = _game.Progress;
        PassiveTreeState tree = _game.Tree;
        TreeBuild build = _game.Build;

        float x = PanelX;
        float y = 14f;
        float h = 486f;
        DrawRect(new Rect2(x, y, PanelW, h), new Color(0.075f, 0.09f, 0.125f, 0.96f));
        DrawRect(new Rect2(x, y, PanelW, h), new Color(0.36f, 0.42f, 0.55f, 0.5f), false, 1.2f);
        DrawString(font, new Vector2(x + 18, y + 32), "ДРЕВО СИЛЫ", HorizontalAlignment.Left, -1, 20, Palette.Hex("#e9dfc8"));
        string xp = progress.IsMaxLevel ? "макс. уровень" : $"{progress.XpIntoLevel}/{Math.Max(1, progress.XpForNext)} опыта";
        DrawString(font, new Vector2(x + 18, y + 54), $"Уровень {progress.Level}  ·  {xp}  ·  Очки: {tree.Available}/{tree.TotalPoints}", HorizontalAlignment.Left, -1, 11, Palette.Hex("#9aa6bb"));
        DrawLine(new Vector2(x + 16, y + 68), new Vector2(x + PanelW - 16, y + 68), new Color(0.4f, 0.46f, 0.58f, 0.35f), 1f);

        // Характеристики.
        float cy = y + 90;
        DrawString(font, new Vector2(x + 18, cy), "ХАРАКТЕРИСТИКИ", HorizontalAlignment.Left, -1, 11, Palette.Hex("#c8b680"));
        cy += 19;
        foreach (StatType stat in StatInfo.Order)
        {
            Color col = Palette.Hex(StatInfo.ColorHex(stat));
            DrawCircle(new Vector2(x + 25, cy - 4), 4f, col);
            DrawString(font, new Vector2(x + 37, cy), StatInfo.RuName(stat), HorizontalAlignment.Left, -1, 13, Palette.Hex("#dfe5ee"));
            DrawString(font, new Vector2(x + 220, cy), build.Stats[stat].ToString(CultureInfo.InvariantCulture), HorizontalAlignment.Right, 40, 13, col.Lerp(Colors.White, 0.4f));
            cy += 18;
        }

        cy += 10;
        DrawString(font, new Vector2(x + 18, cy), "БОЙ", HorizontalAlignment.Left, -1, 11, Palette.Hex("#c8b680"));
        cy += 19;
        var derived = build.Derived;
        (string label, string value)[] rows =
        {
            ("Здоровье", derived.MaxHealth.ToString(CultureInfo.InvariantCulture)),
            ("Фокус", $"{derived.MaxFocus:0}  (+{derived.FocusRegen:0.0}/с)"),
            ("Урон ближнего боя", $"{derived.MeleeDamage:0.0}"),
            ("Скорость движения", $"{derived.MoveSpeed:0.00} м/с"),
            ("Скорость атаки", $"×{derived.AttackSpeedMult:0.00}"),
            ("Сила магии", $"×{derived.SpellPower:0.00}"),
            ("Сопротивление магии", $"{derived.MagicResist * 100:0}%"),
        };
        foreach (var (label, value) in rows)
        {
            DrawString(font, new Vector2(x + 22, cy), label, HorizontalAlignment.Left, -1, 12, Palette.Hex("#9aa6bb"));
            DrawString(font, new Vector2(x + 210, cy), value, HorizontalAlignment.Right, 136, 12, Palette.Hex("#eef2f8"));
            cy += 17;
        }

        cy += 10;
        DrawString(font, new Vector2(x + 18, cy), "СПОСОБНОСТИ", HorizontalAlignment.Left, -1, 11, Palette.Hex("#c8b680"));
        cy += 19;
        cy = DrawAbilityRow(font, x + 22, cy, "Q", build.Mods.UnlockFireBolt ? "Огненный снаряд" : null);
        cy = DrawAbilityRow(font, x + 22, cy, "E", build.Mods.UnlockSpiritBolt ? "Дух-стрела" : null);
        cy = DrawAbilityRow(font, x + 22, cy, "R", build.Abilities.Count > 0 ? AbilityDefs.Get(build.Abilities[0]).Name : null);

        // Кнопка сброса.
        _respecRect = new Rect2(x + 14, y + h - 48f, 150f, 32f);
        bool canRespec = tree.Spent > 0;
        DrawRect(_respecRect, canRespec ? Palette.Hex("#3b2a2a") : Palette.Hex("#1c2029"));
        DrawRect(_respecRect, canRespec ? Palette.Hex("#b45a4a") : Palette.Hex("#3a4254"), false, 1.2f);
        DrawString(font, new Vector2(_respecRect.Position.X, _respecRect.Position.Y + 21f), "Сбросить всё", HorizontalAlignment.Center, _respecRect.Size.X, 12, canRespec ? Palette.Hex("#ffd9cf") : Palette.Hex("#667085"));
    }

    private float DrawAbilityRow(Font font, float x, float y, string key, string name)
    {
        bool unlocked = name != null;
        Color keyCol = unlocked ? Palette.Hex("#e9dfc8") : Palette.Hex("#4a5262");
        DrawRect(new Rect2(x, y - 13, 18, 17), unlocked ? Palette.Hex("#3a3424") : Palette.Hex("#1a1e27"));
        DrawRect(new Rect2(x, y - 13, 18, 17), keyCol, false, 1f);
        DrawString(font, new Vector2(x, y), key, HorizontalAlignment.Center, 18, 12, keyCol);
        DrawString(font, new Vector2(x + 28, y), unlocked ? name : "не открыто", HorizontalAlignment.Left, -1, 12, unlocked ? Palette.Hex("#eef2f8") : Palette.Hex("#667085"));
        return y + 20;
    }

    private static List<string> WrapLines(Font font, string text, float width, int fontSize)
    {
        var lines = new List<string>();
        if (string.IsNullOrEmpty(text)) return lines;
        string line = "";
        foreach (string word in text.Split(' '))
        {
            string cand = line.Length == 0 ? word : line + " " + word;
            if (font.GetStringSize(cand, HorizontalAlignment.Left, -1, fontSize).X > width && line.Length > 0)
            {
                lines.Add(line);
                line = word;
            }
            else
            {
                line = cand;
            }
        }
        if (line.Length > 0) lines.Add(line);
        return lines;
    }

    /// <summary>Всплывающая подсказка у курсора/ноды: название, тип, описание и статус.</summary>
    private void DrawTooltip(Font font, Vector2 view)
    {
        if (_hoverId == null || !PassiveTreeDefinition.Exists(_hoverId)) return;
        TreeNodeDef def = PassiveTreeDefinition.Get(_hoverId);
        PassiveTreeState tree = _game.Tree;
        bool alloc = tree.IsAllocated(def.Id);
        Color branch = BranchColor(def);

        string kind = def.Kind switch
        {
            TreeNodeKind.Center => "Центр",
            TreeNodeKind.Small => "Малая нода · +1 к стату ветки",
            TreeNodeKind.Medium => "Средняя нода ветки",
            TreeNodeKind.Final => "Финал ветки · активная способность (R)",
            TreeNodeKind.IntersectionSmall => "Пересечение · малая нода · +1 к двум статам",
            TreeNodeKind.IntersectionMedium => "Пересечение · капстоун",
            TreeNodeKind.GrandFinal => "Великий финал ветки · усиливает способность",
            TreeNodeKind.IntersectionFinal => "Пересечение · великий капстоун",
            _ => "",
        };
        TreeIconKind iconKind = TreeIcons.KindFor(def);
        string iconTitle = iconKind != TreeIconKind.None ? "Иконка: " + TreeIcons.TitleRu(iconKind) : null;
        string status;
        Color statusCol;
        if (def.Id == PassiveTreeDefinition.CenterId)
        {
            status = "Открыто всегда";
            statusCol = Palette.Hex("#c8b680");
        }
        else if (alloc)
        {
            status = "Взято  ·  ПКМ — вернуть";
            statusCol = Palette.Hex("#8fd88f");
        }
        else
        {
            string reason = tree.GetBlockReason(def.Id);
            status = reason == null ? "Доступно  ·  ЛКМ — взять (1 очко)" : reason;
            statusCol = reason == null ? Palette.Hex("#8fd88f") : Palette.Hex("#e7a35a");
        }

        const float tipW = 320f;
        const float padX = 14f;
        List<string> lines = WrapLines(font, def.Description, tipW - padX * 2f, 12);
        float height = 14f + 18f + 15f + (iconTitle != null ? 15f : 0f) + 8f + lines.Count * 16f + 10f + 16f + 10f;

        Vector2 anchor = _debugHoverLock != null
            ? NodePos(def, _zoom) + new Vector2(26f, 14f)
            : _lastMousePos;
        Vector2 pos = anchor + new Vector2(18f, 18f);
        pos.X = Mathf.Clamp(pos.X, 8f, PanelX - tipW - 10f);
        pos.Y = Mathf.Clamp(pos.Y, 8f, view.Y - height - 8f);
        Rect2 rect = new(pos.X, pos.Y, tipW, height);

        DrawRect(rect.Grow(2f), new Color(0f, 0f, 0f, 0.4f));
        DrawRect(rect, new Color(0.055f, 0.065f, 0.09f, 0.98f));
        DrawRect(rect, new Color(0.55f, 0.6f, 0.7f, 0.5f), false, 1.2f);

        float tx = pos.X + padX;
        float ty = pos.Y + 14f + 12f;
        DrawString(font, new Vector2(tx, ty), def.Name, HorizontalAlignment.Left, tipW - padX * 2f, 15, alloc ? branch.Lerp(Colors.White, 0.5f) : Palette.Hex("#f0ead9"));
        ty += 17f;
        DrawString(font, new Vector2(tx, ty), kind, HorizontalAlignment.Left, tipW - padX * 2f, 11, Palette.Hex("#9aa6bb"));
        if (iconTitle != null)
        {
            ty += 15f;
            DrawString(font, new Vector2(tx, ty), iconTitle, HorizontalAlignment.Left, tipW - padX * 2f, 11, branch.Lerp(Colors.White, 0.35f));
        }
        ty += 8f;
        foreach (string line in lines)
        {
            ty += 16f;
            DrawString(font, new Vector2(tx, ty), line, HorizontalAlignment.Left, tipW - padX * 2f, 12, Palette.Hex("#d3d9e4"));
        }
        ty += 22f;
        DrawString(font, new Vector2(tx, ty), status, HorizontalAlignment.Left, tipW - padX * 2f, 11, statusCol);
    }

    private float DrawWrapped(Font font, string text, float x, float y, float width, int fontSize, Color color, float lineHeight)
    {
        if (string.IsNullOrEmpty(text)) return y;
        string[] words = text.Split(' ');
        var sb = new StringBuilder();
        float cy = y;
        foreach (string word in words)
        {
            string candidate = sb.Length == 0 ? word : sb + " " + word;
            float w = font.GetStringSize(candidate, HorizontalAlignment.Left, -1, fontSize).X;
            if (w > width && sb.Length > 0)
            {
                DrawString(font, new Vector2(x, cy), sb.ToString(), HorizontalAlignment.Left, -1, fontSize, color);
                cy += lineHeight;
                sb.Clear();
                sb.Append(word);
            }
            else
            {
                sb.Clear();
                sb.Append(candidate);
            }
        }
        if (sb.Length > 0)
        {
            DrawString(font, new Vector2(x, cy), sb.ToString(), HorizontalAlignment.Left, -1, fontSize, color);
            cy += lineHeight;
        }
        return cy;
    }
}
