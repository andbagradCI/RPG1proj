using System.Collections.Generic;
using System.Linq;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game.UI;

/// <summary>Карта леса (M в лесу): горы, логово, лагеря, река, недостижимый лес и положение игрока.</summary>
public partial class MapScreen : Control
{
    private const float MapX0 = 320f, MapY0 = 70f, MapW = 640f, MapH = 580f;
    private const float WorldXMin = -62f, WorldXMax = 62f, WorldZMin = -52f, WorldZMax = 66f;

    private readonly List<(Vector3 a, Vector3 b)> _trails = new();

    private GameRoot _game;

    public void Setup(GameRoot game)
    {
        _game = game;
        BuildTrails();
    }

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        Visible = false;
    }

    public void Open()
    {
        Visible = true;
        QueueRedraw();
    }

    public void Close()
    {
        Visible = false;
    }

    public override void _Process(double delta)
    {
        if (Visible) QueueRedraw();
    }

    private void BuildTrails()
    {
        Vector3 mouth = new(ForestLayout.SpawnX, 0, ForestLayout.SpawnZ - 2f);
        Vector3 hub = new(0, 0, -20f);
        Vector3 c1 = new(ForestLayout.Camps[0].X, 0, ForestLayout.Camps[0].Z);
        Vector3 c2 = new(ForestLayout.Camps[1].X, 0, ForestLayout.Camps[1].Z);
        Vector3 c3 = new(ForestLayout.Camps[2].X, 0, ForestLayout.Camps[2].Z);
        Vector3 c4 = new(ForestLayout.Camps[3].X, 0, ForestLayout.Camps[3].Z);
        Vector3 c5 = new(ForestLayout.Camps[4].X, 0, ForestLayout.Camps[4].Z);
        _trails.Add((mouth, hub));
        _trails.Add((hub, c5));
        _trails.Add((hub, c1));
        _trails.Add((hub, c2));
        _trails.Add((c5, c4));
        _trails.Add((c5, c3));
        _trails.Add((c2, c3));
        _trails.Add((c1, c4));
    }

    private static Vector2 ToMap(float x, float z)
    {
        return new Vector2(
            MapX0 + (x - WorldXMin) / (WorldXMax - WorldXMin) * MapW,
            MapY0 + (z - WorldZMin) / (WorldZMax - WorldZMin) * MapH);
    }

    private Rect2 WorldRect(float minX, float minZ, float maxX, float maxZ)
    {
        Vector2 a = ToMap(minX, minZ);
        Vector2 b = ToMap(maxX, maxZ);
        return new Rect2(a.X, a.Y, b.X - a.X, b.Y - a.Y);
    }

    private static void Peak(Font font, Control canvas, Vector2 c, float halfW, float h, Color rock, Color snow)
    {
        Vector2[] tri = { c + new Vector2(-halfW, h * 0.5f), c + new Vector2(0, -h * 0.5f), c + new Vector2(halfW, h * 0.5f) };
        canvas.DrawColoredPolygon(tri, rock);
        Vector2[] cap = { c + new Vector2(-halfW * 0.34f, -h * 0.16f), c + new Vector2(0, -h * 0.5f), c + new Vector2(halfW * 0.34f, -h * 0.16f) };
        canvas.DrawColoredPolygon(cap, snow);
    }

    private void Label(Font font, Vector2 pos, string text, int size, Color color, HorizontalAlignment align = HorizontalAlignment.Left, float width = -1f, bool shadow = true)
    {
        if (shadow)
            DrawString(font, pos + new Vector2(1.2f, 1.2f), text, align, width, size, new Color(0, 0, 0, 0.75f * color.A));
        DrawString(font, pos, text, align, width, size, color);
    }

    public override void _Draw()
    {
        if (_game == null) return;
        Font font = ThemeDB.FallbackFont;
        Vector2 view = GetViewportRect().Size;
        DrawRect(new Rect2(0, 0, view.X, view.Y), new Color(0.035f, 0.045f, 0.055f, 0.94f));

        // Заголовок и подсказка.
        Label(font, new Vector2(MapX0, 46), "КАРТА ЛЕСА", 24, Palette.Hex("#e9dfc8"));
        Label(font, new Vector2(MapX0, MapY0 + MapH + 28), "M / Esc — закрыть", 12, Palette.Hex("#8d97aa"));
        Label(font, new Vector2(MapX0, MapY0 + MapH + 28), "Логово — север · Река — юг", 12, Palette.Hex("#8d97aa"), HorizontalAlignment.Right, MapW);

        // Рамка карты.
        DrawRect(new Rect2(MapX0, MapY0, MapW, MapH), Palette.Hex("#0f1512"));
        DrawRect(new Rect2(MapX0, MapY0, MapW, MapH), Palette.Hex("#4c5e49"), false, 1.5f);

        // Недостижимый лес за рекой.
        Rect2 beyond = WorldRect(WorldXMin, ForestLayout.RiverSouthBankZ, WorldXMax, WorldZMax);
        DrawRect(beyond, Palette.Hex("#16261c"));
        for (int i = 0; i < 16; i++)
        {
            float x = WorldXMin + 4f + i * 7.4f;
            Vector2 p = ToMap(x, 57f + (i % 3) * 1.4f);
            DrawColoredPolygon(new[] { p + new Vector2(-5, 5), p + new Vector2(0, -6), p + new Vector2(5, 5) }, Palette.Hex("#24402f"));
            Vector2 p2 = ToMap(x + 3.2f, 61.5f + (i % 2) * 1.5f);
            DrawColoredPolygon(new[] { p2 + new Vector2(-4, 4), p2 + new Vector2(0, -5), p2 + new Vector2(4, 4) }, Palette.Hex("#1d3528"));
        }
        Label(font, new Vector2(MapX0, beyond.Position.Y + beyond.Size.Y - 10f), "НЕПРОХОДИМЫЙ ЛЕС", 10, new Color(0.55f, 0.68f, 0.58f, 0.6f), HorizontalAlignment.Center, MapW);

        // Игровая зона.
        Rect2 field = WorldRect(ForestLayout.MinX, ForestLayout.MinZ, ForestLayout.MaxX, ForestLayout.MaxZ);
        DrawRect(field, Palette.Hex("#2a3d2a"));
        DrawRect(field, Palette.Hex("#5c7a52"), false, 1.5f);

        // Река.
        Rect2 river = WorldRect(WorldXMin, ForestLayout.RiverNorthBankZ, WorldXMax, ForestLayout.RiverSouthBankZ);
        DrawRect(river, Palette.Hex("#326287"));
        DrawLine(new Vector2(MapX0, river.Position.Y + river.Size.Y * 0.36f), new Vector2(MapX0 + MapW, river.Position.Y + river.Size.Y * 0.36f), new Color(0.55f, 0.75f, 0.9f, 0.35f), 1.5f);
        DrawLine(new Vector2(MapX0, river.Position.Y + river.Size.Y * 0.7f), new Vector2(MapX0 + MapW, river.Position.Y + river.Size.Y * 0.7f), new Color(0.55f, 0.75f, 0.9f, 0.25f), 1.5f);
        Label(font, new Vector2(MapX0, river.Position.Y - 4f), "Р Е К А", 11, Palette.Hex("#a9cbe6"), HorizontalAlignment.Center, MapW);

        // Тропы.
        foreach (var (a, b) in _trails)
        {
            DrawLine(ToMap(a.X, a.Z), ToMap(b.X, b.Z), new Color(0.72f, 0.64f, 0.46f, 0.42f), 2f, true);
        }

        // Горы: север, запад, восток.
        Color rock = Palette.Hex("#5d646e");
        Color rockLight = Palette.Hex("#6e7681");
        Color snow = Palette.Hex("#cdd5dc");
        for (int i = 0; i < 22; i++)
        {
            float x = WorldXMin + 4f + i * 5.4f;
            Vector2 p = ToMap(x, ForestLayout.MinZ - 3.4f);
            Peak(font, this, p + new Vector2(0, (i % 2 == 0) ? -3f : 2f), 11f, 15f, i % 2 == 0 ? rock : rockLight, snow);
        }
        for (int i = 0; i < 16; i++)
        {
            float z = WorldZMin + 5f + i * 5.9f;
            if (z > ForestLayout.MaxZ - 1f) break;
            Vector2 pw = ToMap(ForestLayout.MinX - 3.6f, z);
            Peak(font, this, pw, 10f, 14f, i % 2 == 0 ? rock : rockLight, snow);
            Vector2 pe = ToMap(ForestLayout.MaxX + 3.6f, z);
            Peak(font, this, pe, 10f, 14f, i % 2 == 0 ? rockLight : rock, snow);
        }

        // Лагеря.
        foreach (CampDef camp in ForestLayout.Camps)
        {
            bool cleared = _game.Enemies.Count > 0 && !_game.Enemies.Any(e => e != null && e.IsAlive && e.CampId == camp.Id);
            Vector2 p = ToMap(camp.X, camp.Z);
            Color col = cleared ? Palette.Hex("#7fa37f") : Palette.Hex("#e0b36a");
            DrawCircle(p, 7f, new Color(0.04f, 0.05f, 0.06f, 0.9f));
            DrawArc(p, 7f, 0f, Mathf.Tau, 20, col, 2f, true);
            // Иконка лагеря (шатёр).
            DrawColoredPolygon(new[] { p + new Vector2(-4.5f, 3.5f), p + new Vector2(0, -4.5f), p + new Vector2(4.5f, 3.5f) }, col);
            bool labelLeft = camp.X > 15f;
            if (labelLeft)
                Label(font, new Vector2(p.X - 14f - 160f, p.Y + 4f), camp.Name, 12, col.Lerp(Colors.White, 0.25f), HorizontalAlignment.Right, 160f);
            else
                Label(font, new Vector2(p.X + 12f, p.Y + 4f), camp.Name, 12, col.Lerp(Colors.White, 0.25f));
        }

        // Логово в северной горе.
        Vector2 cave = ToMap(ForestLayout.CaveMouthX, ForestLayout.CaveMouthZ);
        DrawCircle(cave, 8f, Palette.Hex("#0a0c10"));
        DrawArc(cave, 8f, 0f, Mathf.Tau, 20, Palette.Hex("#8fe0c8"), 2f, true);
        DrawArc(cave, 4f, Mathf.Pi, Mathf.Tau, 12, Palette.Hex("#8fe0c8"), 2f, true);
        Label(font, new Vector2(cave.X + 13f, cave.Y + 4f), "Логово", 12, Palette.Hex("#8fe0c8"));

        // Игрок.
        PlayerController player = _game.Player;
        if (player != null)
        {
            Vector2 p = ToMap(player.GlobalPosition.X, player.GlobalPosition.Z);
            float yaw = player.Yaw;
            Vector2 dir = new(-Mathf.Sin(yaw), -Mathf.Cos(yaw));
            Vector2 perp = new(-dir.Y, dir.X);
            Vector2 tip = p + dir * 11f;
            Vector2 left = p - dir * 5f + perp * 6.5f;
            Vector2 right = p - dir * 5f - perp * 6.5f;
            DrawCircle(p, 12f, new Color(0.55f, 0.88f, 0.78f, 0.18f));
            DrawColoredPolygon(new[] { tip, left, right }, Palette.Hex("#f2efe4"));
            DrawPolyline(new[] { tip, left, right, tip }, Palette.Hex("#1b2224"), 1.6f, true);
        }
    }
}
