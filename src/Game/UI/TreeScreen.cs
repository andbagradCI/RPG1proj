using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game.UI;

/// <summary>Экран древа пассивок (открывается в пещере). Рисуется целиком в _Draw.</summary>
public partial class TreeScreen : Control
{
    private const float BaseRadius = 292f;
    private static readonly Vector2 TreeCenter = new(438f, 372f);
    private const float PanelX = 900f;
    private const float PanelW = 364f;

    private GameRoot _game;
    private float _zoom = 1f;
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
        return TreeCenter + _pan + new Vector2(Mathf.Cos(def.Angle), Mathf.Sin(def.Angle)) * (def.Radius * BaseRadius * zoom);
    }

    private float NodeRadius(TreeNodeDef def, float zoom)
    {
        float k = Mathf.Clamp(zoom, 0.7f, 1.35f);
        float r = def.Kind switch
        {
            TreeNodeKind.Center => 26f,
            TreeNodeKind.Small => 10.5f,
            TreeNodeKind.Medium => 16f,
            TreeNodeKind.Final => 25f,
            TreeNodeKind.IntersectionSmall => 11.5f,
            TreeNodeKind.IntersectionMedium => 18f,
            _ => 12f,
        };
        return r * k;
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
        DrawHoverTooltip(font, size);
    }

    private void DrawBackdrop(Font font, Vector2 size)
    {
        Vector2 c = TreeCenter + _pan;
        float[] rings = { 0.3f, 0.55f, 0.78f, 0.94f };
        foreach (float r in rings)
        {
            DrawArc(c, r * BaseRadius * _zoom, 0f, Mathf.Tau, 72, new Color(0.55f, 0.62f, 0.75f, 0.07f), 2f, true);
        }
        // Заголовок слева сверху
        DrawString(font, new Vector2(30, 44), "ДРЕВО СИЛЫ", HorizontalAlignment.Left, -1, 26, Palette.Hex("#e9dfc8"));
        DrawString(font, new Vector2(31, 66), "Путь тролля определяет, кем он станет", HorizontalAlignment.Left, -1, 12, Palette.Hex("#8d97aa"));
        // Подсказки
        string hints = "ЛКМ — взять ноду   ·   ПКМ — вернуть   ·   Колесо — масштаб   ·   Перетаскивание — сдвиг   ·   T / Esc — закрыть";
        DrawString(font, new Vector2(30, size.Y - 20), hints, HorizontalAlignment.Left, -1, 12, Palette.Hex("#768095"));
    }

    private void DrawConnections()
    {
        // Лучи
        foreach (StatType stat in StatInfo.Order)
        {
            Color col = Palette.Hex(StatInfo.ColorHex(stat));
            string prevId = PassiveTreeDefinition.CenterId;
            for (int pos = 1; pos <= PassiveTreeDefinition.RayNodes; pos++)
            {
                string id = $"{stat.ToString().ToLowerInvariant()}_{pos}";
                var a = PassiveTreeDefinition.Get(prevId);
                var b = PassiveTreeDefinition.Get(id);
                Vector2 pa = NodePos(a, _zoom);
                Vector2 pb = NodePos(b, _zoom);
                bool aAlloc = _game.Tree.IsAllocated(a.Id);
                bool bAlloc = _game.Tree.IsAllocated(b.Id);
                Color line;
                float width;
                if (bAlloc)
                {
                    line = new Color(col.R, col.G, col.B, 0.95f);
                    width = 4.5f;
                }
                else if (aAlloc && _game.Tree.CanAllocate(b.Id))
                {
                    line = new Color(col.R, col.G, col.B, 0.55f);
                    width = 3f;
                }
                else if (aAlloc)
                {
                    line = new Color(col.R, col.G, col.B, 0.28f);
                    width = 2.5f;
                }
                else
                {
                    line = new Color(0.42f, 0.47f, 0.56f, 0.28f);
                    width = 2f;
                }
                DrawLine(pa, pb, line, width, true);
                prevId = id;
            }
        }

        // Подветки-пересечения
        for (int i = 0; i < 6; i++)
        {
            StatType aStat = StatInfo.Order[i];
            StatType bStat = StatInfo.Order[(i + 1) % 6];
            Color colA = Palette.Hex(StatInfo.ColorHex(aStat));
            Color colB = Palette.Hex(StatInfo.ColorHex(bStat));
            Color col = colA.Lerp(colB, 0.5f);

            var first = PassiveTreeDefinition.Get($"inter_{i}_1");
            Vector2 pFirst = NodePos(first, _zoom);
            // Пунктирные линии-гейты к 4-й ноде каждого луча
            string rayAId = $"{aStat.ToString().ToLowerInvariant()}_{PassiveTreeDefinition.IntersectionGatePoints}";
            string rayBId = $"{bStat.ToString().ToLowerInvariant()}_{PassiveTreeDefinition.IntersectionGatePoints}";
            Vector2 pa = NodePos(PassiveTreeDefinition.Get(rayAId), _zoom);
            Vector2 pb = NodePos(PassiveTreeDefinition.Get(rayBId), _zoom);
            bool gate = _game.Tree.GateSatisfied(i);
            float gateAlpha = gate ? 0.42f : 0.16f;
            DrawDashedLine(pFirst, pa, new Color(colA.R, colA.G, colA.B, gateAlpha), 1.5f, 7f);
            DrawDashedLine(pFirst, pb, new Color(colB.R, colB.G, colB.B, gateAlpha), 1.5f, 7f);

            string prevId = null;
            for (int pos = 1; pos <= PassiveTreeDefinition.IntersectionNodes; pos++)
            {
                string id = $"inter_{i}_{pos}";
                var def = PassiveTreeDefinition.Get(id);
                if (prevId == null)
                {
                    // входная нода: соединяем с соседними 4-ми нодами лучей тонкой линией, если взята
                    if (_game.Tree.IsAllocated(id))
                    {
                        DrawLine(pFirst, pa, new Color(col.R, col.G, col.B, 0.5f), 2.5f, true);
                        DrawLine(pFirst, pb, new Color(col.R, col.G, col.B, 0.5f), 2.5f, true);
                    }
                    prevId = id;
                    continue;
                }
                var prev = PassiveTreeDefinition.Get(prevId);
                Vector2 p0 = NodePos(prev, _zoom);
                Vector2 p1 = NodePos(def, _zoom);
                bool bAlloc = _game.Tree.IsAllocated(id);
                bool aAlloc = _game.Tree.IsAllocated(prevId);
                Color line;
                float width;
                if (bAlloc)
                {
                    line = new Color(col.R, col.G, col.B, 0.95f);
                    width = 4.5f;
                }
                else if (aAlloc && _game.Tree.CanAllocate(id))
                {
                    line = new Color(col.R, col.G, col.B, 0.6f);
                    width = 3f;
                }
                else
                {
                    line = new Color(0.42f, 0.47f, 0.56f, 0.28f);
                    width = 2f;
                }
                DrawLine(p0, p1, line, width, true);
                prevId = id;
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

    private void DrawNodes(Font font)
    {
        PassiveTreeState tree = _game.Tree;
        foreach (TreeNodeDef def in PassiveTreeDefinition.All)
        {
            Vector2 p = NodePos(def, _zoom);
            if (p.X < -40 || p.X > 940 || p.Y < -40 || p.Y > GetViewportRect().Size.Y + 40) continue;
            float r = NodeRadius(def, _zoom);
            Color branch = Palette.Hex(StatInfo.ColorHex(def.Branch));
            if (def.Kind == TreeNodeKind.IntersectionSmall || def.Kind == TreeNodeKind.IntersectionMedium)
            {
                StatType b = def.SecondaryBranch ?? def.Branch;
                branch = branch.Lerp(Palette.Hex(StatInfo.ColorHex(b)), 0.5f);
            }
            bool alloc = tree.IsAllocated(def.Id);
            bool can = !alloc && tree.CanAllocate(def.Id);
            bool hovered = _hoverId == def.Id;

            if (def.Kind == TreeNodeKind.Center)
            {
                DrawCircle(p, r + 7f, new Color(0.92f, 0.85f, 0.62f, 0.16f));
                DrawCircle(p, r, Palette.Hex("#d9c27a"));
                DrawCircle(p, r * 0.62f, Palette.Hex("#3c3524"));
                DrawCircle(p, r * 0.3f, Palette.Hex("#f0e2b0"));
                DrawString(font, p + new Vector2(-40, r + 20), "ДРЕВО", HorizontalAlignment.Center, 80, 12, Palette.Hex("#e9dfc8"));
                if (hovered) DrawArc(p, r + 4f, 0f, Mathf.Tau, 36, Colors.White, 2f, true);
                continue;
            }

            // Соединение со следующим узлом уже нарисовано; рисуем саму ноду
            if (alloc)
            {
                if (def.Kind == TreeNodeKind.Final)
                {
                    DrawCircle(p, r + 8f, new Color(branch.R, branch.G, branch.B, 0.25f));
                    DrawArc(p, r + 3.5f, 0f, Mathf.Tau, 40, new Color(branch.R, branch.G, branch.B, 0.9f), 2.5f, true);
                }
                DrawCircle(p, r, branch.Lerp(Colors.White, 0.12f));
                DrawArc(p, r, 0f, Mathf.Tau, 36, Palette.Hex("#f7f1e1"), 2.2f, true);
                if (def.Kind == TreeNodeKind.Medium || def.Kind == TreeNodeKind.IntersectionMedium)
                {
                    DrawCircle(p, r * 0.42f, Palette.Hex("#f7f1e1"));
                }
                if (def.Kind == TreeNodeKind.Final)
                {
                    Vector2[] diamond = { p + new Vector2(0, -r * 0.55f), p + new Vector2(r * 0.5f, 0), p + new Vector2(0, r * 0.55f), p + new Vector2(-r * 0.5f, 0) };
                    DrawColoredPolygon(diamond, Palette.Hex("#1c1f29"));
                    DrawCircle(p, r * 0.16f, branch.Lerp(Colors.White, 0.35f));
                }
            }
            else if (can)
            {
                DrawCircle(p, r, new Color(branch.R * 0.3f, branch.G * 0.3f, branch.B * 0.3f, 1f));
                DrawArc(p, r, 0f, Mathf.Tau, 32, branch.Lerp(Colors.White, 0.15f), 2.6f, true);
                if (def.Kind == TreeNodeKind.Final)
                {
                    DrawArc(p, r + 5f, 0f, Mathf.Tau, 40, new Color(branch.R, branch.G, branch.B, 0.45f), 2f, true);
                    Vector2[] diamond = { p + new Vector2(0, -r * 0.55f), p + new Vector2(r * 0.5f, 0), p + new Vector2(0, r * 0.55f), p + new Vector2(-r * 0.5f, 0) };
                    DrawColoredPolygon(diamond, new Color(branch.R, branch.G, branch.B, 0.85f));
                }
            }
            else
            {
                DrawCircle(p, r, Palette.Hex("#171b24"));
                DrawArc(p, r, 0f, Mathf.Tau, 28, Palette.Hex("#3a4354"), 1.8f, true);
                if (def.Kind == TreeNodeKind.Final)
                {
                    DrawArc(p, r + 5f, 0f, Mathf.Tau, 40, new Color(0.35f, 0.4f, 0.5f, 0.35f), 1.5f, true);
                }
            }

            if (hovered)
            {
                DrawArc(p, r + 5f, 0f, Mathf.Tau, 36, Colors.White, 2.2f, true);
            }

            // Подписи средних и финальных нод
            if (def.Kind == TreeNodeKind.Final || def.Kind == TreeNodeKind.Medium || def.Kind == TreeNodeKind.IntersectionMedium)
            {
                if (_zoom < 0.72f && def.Kind != TreeNodeKind.Final) continue;
                Vector2 dir = new(Mathf.Cos(def.Angle), Mathf.Sin(def.Angle));
                Color textCol = alloc ? branch.Lerp(Colors.White, 0.55f) : (can ? branch.Lerp(Colors.White, 0.25f) : Palette.Hex("#7c869b"));
                float width = 170f;
                HorizontalAlignment align;
                Vector2 pos;
                int size;
                if (def.Kind == TreeNodeKind.Medium)
                {
                    // Средние ноды луча подписываем сбоку (по касательной), чтобы не наезжать на соседей по лучу.
                    Vector2 perp = new Vector2(-dir.Y, dir.X) * (r + 9f);
                    Vector2 lp = p + perp;
                    align = perp.X >= 0f ? HorizontalAlignment.Left : HorizontalAlignment.Right;
                    pos = new Vector2(perp.X >= 0f ? lp.X : lp.X - width, lp.Y + 4f);
                    size = 10;
                }
                else if (def.Kind == TreeNodeKind.Final)
                {
                    size = 13;
                    if (dir.Y > 0.5f)
                    {
                        align = HorizontalAlignment.Left;
                        pos = new Vector2(p.X + r + 10f, p.Y + 4f);
                    }
                    else if (dir.Y < -0.5f)
                    {
                        align = HorizontalAlignment.Center;
                        pos = new Vector2(p.X - width / 2f, p.Y - r - 12f);
                    }
                    else if (dir.X > 0f)
                    {
                        align = HorizontalAlignment.Left;
                        pos = new Vector2(p.X + r + 12f, p.Y + 4f);
                    }
                    else
                    {
                        align = HorizontalAlignment.Right;
                        pos = new Vector2(p.X - r - 12f - width, p.Y + 4f);
                    }
                }
                else
                {
                    size = 12;
                    Vector2 tp = p + dir * (r + 9f);
                    if (dir.X > 0.25f)
                    {
                        align = HorizontalAlignment.Left;
                        pos = new Vector2(tp.X, tp.Y + 4);
                    }
                    else if (dir.X < -0.25f)
                    {
                        align = HorizontalAlignment.Right;
                        pos = new Vector2(tp.X - width, tp.Y + 4);
                    }
                    else
                    {
                        align = HorizontalAlignment.Center;
                        pos = new Vector2(tp.X - width / 2f, dir.Y < 0 ? tp.Y - 2 : tp.Y + 14);
                    }
                }
                DrawString(font, pos, def.Name, align, width, size, textCol);
            }
        }
    }

    private void DrawPanel(Font font, Vector2 size)
    {
        PlayerProgress progress = _game.Progress;
        PassiveTreeState tree = _game.Tree;
        TreeBuild build = _game.Build;

        float x = PanelX;
        float y = 14f;
        float h = size.Y - 28f;
        DrawRect(new Rect2(x, y, PanelW, h), new Color(0.075f, 0.09f, 0.125f, 0.96f));
        DrawRect(new Rect2(x, y, PanelW, h), new Color(0.36f, 0.42f, 0.55f, 0.55f), false, 1.5f);
        DrawString(font, new Vector2(x + 18, y + 34), "ДРЕВО СИЛЫ", HorizontalAlignment.Left, -1, 22, Palette.Hex("#e9dfc8"));
        DrawString(font, new Vector2(x + 18, y + 58), $"Уровень {progress.Level}   ·   Опыт {progress.XpIntoLevel}/{Math.Max(1, progress.XpForNext)}   ·   Очки: {tree.Available} из {tree.TotalPoints}", HorizontalAlignment.Left, -1, 12, Palette.Hex("#9aa6bb"));
        DrawLine(new Vector2(x + 16, y + 72), new Vector2(x + PanelW - 16, y + 72), new Color(0.4f, 0.46f, 0.58f, 0.4f), 1f);

        // Характеристики
        float cy = y + 96;
        DrawString(font, new Vector2(x + 18, cy), "ХАРАКТЕРИСТИКИ", HorizontalAlignment.Left, -1, 12, Palette.Hex("#c8b680"));
        cy += 20;
        foreach (StatType stat in StatInfo.Order)
        {
            Color col = Palette.Hex(StatInfo.ColorHex(stat));
            DrawCircle(new Vector2(x + 26, cy - 4), 4.5f, col);
            DrawString(font, new Vector2(x + 38, cy), StatInfo.RuName(stat), HorizontalAlignment.Left, -1, 13, Palette.Hex("#dfe5ee"));
            DrawString(font, new Vector2(x + 208, cy), build.Stats[stat].ToString(CultureInfo.InvariantCulture), HorizontalAlignment.Right, 40, 13, col.Lerp(Colors.White, 0.4f));
            cy += 18;
        }

        cy += 6;
        DrawString(font, new Vector2(x + 18, cy), "БОЕВЫЕ ПОКАЗАТЕЛИ", HorizontalAlignment.Left, -1, 12, Palette.Hex("#c8b680"));
        cy += 20;
        var derived = build.Derived;
        (string label, string value)[] rows =
        {
            ("Здоровье", derived.MaxHealth.ToString(CultureInfo.InvariantCulture)),
            ("Выносливость", derived.MaxStamina.ToString("0", CultureInfo.InvariantCulture)),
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

        cy += 8;
        DrawString(font, new Vector2(x + 18, cy), "АКТИВНЫЕ СПОСОБНОСТИ", HorizontalAlignment.Left, -1, 12, Palette.Hex("#c8b680"));
        cy += 20;
        cy = DrawAbilityRow(font, x + 22, cy, "Q", "Огненный снаряд", build.Mods.UnlockFireBolt);
        cy = DrawAbilityRow(font, x + 22, cy, "E", "Дух-стрела", build.Mods.UnlockSpiritBolt);
        string finalName = build.Abilities.Count > 0 ? AbilityDefs.Get(build.Abilities[0]).Name : "не открыт (финал ветки)";
        cy = DrawAbilityRow(font, x + 22, cy, "R", finalName, build.Abilities.Count > 0);
        cy += 6;
        DrawString(font, new Vector2(x + 22, cy), $"Модификаторы: урон магии ×{build.Mods.SpellDamageMult * (1 + build.Mods.SpellDamageBonusAll):0.00}, блок −{Math.Round((1 - build.Mods.BlockStaminaMult) * 100)}%, КД рывка ×{build.Mods.DodgeCooldownMult:0.00}", HorizontalAlignment.Left, -1, 10, Palette.Hex("#7f8a9f"));

        // Блок выбранной/наведённой ноды
        float infoY = y + h - 200f;
        DrawRect(new Rect2(x + 14, infoY, PanelW - 28, 138f), new Color(0.04f, 0.05f, 0.075f, 0.95f));
        DrawRect(new Rect2(x + 14, infoY, PanelW - 28, 138f), new Color(0.34f, 0.4f, 0.52f, 0.5f), false, 1f);
        if (_hoverId != null)
        {
            TreeNodeDef def = PassiveTreeDefinition.Get(_hoverId);
            bool alloc = tree.IsAllocated(def.Id);
            string kind = def.Kind switch
            {
                TreeNodeKind.Center => "Центр",
                TreeNodeKind.Small => "Малая нода",
                TreeNodeKind.Medium => "Средняя нода · пассивка",
                TreeNodeKind.Final => "Финал ветки · активная способность",
                TreeNodeKind.IntersectionSmall => "Пересечение · малая нода",
                TreeNodeKind.IntersectionMedium => "Пересечение · капстоун",
                _ => "",
            };
            Color col = Palette.Hex(StatInfo.ColorHex(def.Branch));
            DrawString(font, new Vector2(x + 26, infoY + 24), def.Name, HorizontalAlignment.Left, -1, 15, alloc ? col.Lerp(Colors.White, 0.5f) : Palette.Hex("#f0ead9"));
            DrawString(font, new Vector2(x + 26, infoY + 42), kind, HorizontalAlignment.Left, -1, 11, Palette.Hex("#9aa6bb"));
            float ty = DrawWrapped(font, def.Description, x + 26, infoY + 60, PanelW - 52, 12, Palette.Hex("#d3d9e4"), 16f);
            if (def.Id == PassiveTreeDefinition.CenterId)
            {
                DrawString(font, new Vector2(x + 26, ty + 4), "Открыто всегда", HorizontalAlignment.Left, -1, 11, Palette.Hex("#c8b680"));
            }
            else if (alloc)
            {
                DrawString(font, new Vector2(x + 26, ty + 4), "Взято · ПКМ — вернуть (если не тянет следующие)", HorizontalAlignment.Left, -1, 11, Palette.Hex("#8fd88f"));
            }
            else
            {
                string reason = tree.GetBlockReason(def.Id);
                if (reason == null)
                    DrawString(font, new Vector2(x + 26, ty + 4), "Доступно · ЛКМ — взять (1 очко)", HorizontalAlignment.Left, -1, 11, Palette.Hex("#8fd88f"));
                else
                    DrawString(font, new Vector2(x + 26, ty + 4), reason, HorizontalAlignment.Left, -1, 11, Palette.Hex("#e7a35a"));
            }
        }
        else
        {
            DrawString(font, new Vector2(x + 26, infoY + 26), "Наведите на ноду", HorizontalAlignment.Left, -1, 13, Palette.Hex("#9aa6bb"));
            DrawWrapped(font, "Стрелки-линии показывают связи: от центра расходятся 6 лучей, между соседними лучами спрятаны 6 подветок-пересечений (нужно по 4 очка в каждом из соседних лучей).", x + 26, infoY + 46, PanelW - 52, 11, Palette.Hex("#7f8a9f"), 15f);
        }

        // Кнопка сброса
        _respecRect = new Rect2(x + 14, y + h - 48f, 150f, 32f);
        bool canRespec = tree.Spent > 0;
        DrawRect(_respecRect, canRespec ? Palette.Hex("#3b2a2a") : Palette.Hex("#1c2029"));
        DrawRect(_respecRect, canRespec ? Palette.Hex("#b45a4a") : Palette.Hex("#3a4254"), false, 1.5f);
        DrawString(font, new Vector2(_respecRect.Position.X, _respecRect.Position.Y + 21f), "Сбросить всё (бесплатно)", HorizontalAlignment.Center, _respecRect.Size.X, 12, canRespec ? Palette.Hex("#ffd9cf") : Palette.Hex("#667085"));
    }

    private float DrawAbilityRow(Font font, float x, float y, string key, string name, bool unlocked)
    {
        Color keyCol = unlocked ? Palette.Hex("#e9dfc8") : Palette.Hex("#4a5262");
        DrawRect(new Rect2(x, y - 13, 18, 17), unlocked ? Palette.Hex("#3a3424") : Palette.Hex("#1a1e27"));
        DrawRect(new Rect2(x, y - 13, 18, 17), keyCol, false, 1f);
        DrawString(font, new Vector2(x, y), key, HorizontalAlignment.Center, 18, 12, keyCol);
        DrawString(font, new Vector2(x + 28, y), name, HorizontalAlignment.Left, -1, 12, unlocked ? Palette.Hex("#eef2f8") : Palette.Hex("#667085"));
        return y + 20;
    }

    private void DrawHoverTooltip(Font font, Vector2 size)
    {
        if (_hoverId == null) return;
        // Всплывающая подсказка не нужна: вся информация уже в панели справа.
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
