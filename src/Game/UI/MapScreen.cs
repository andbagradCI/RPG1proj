using System.Collections.Generic;
using System.Linq;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game.UI;

/// <summary>Карта леса (M в лесу): топография (холмы, овраги, ручей, река), лагеря, тропы и положение игрока.</summary>
public partial class MapScreen : Control
{
    private const float MapX0 = 320f, MapY0 = 66f, MapW = 640f, MapH = 590f;
    private const float WorldXMin = -100f, WorldXMax = 100f, WorldZMin = -92f, WorldZMax = 128f;

    private readonly List<(Vector3 a, Vector3 b)> _trails = new();
    private readonly List<(Vector2 pos, CaptainState cap)> _captainMarkers = new();
    private readonly List<(Vector2 pos, NemesisEventState ev)> _eventMarkers = new();
    private GameRoot _game;
    private ImageTexture _relief;

    public void Setup(GameRoot game)
    {
        _game = game;
        BuildTrails();
        _relief = BuildReliefTexture();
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
        Vector3 hub = new(ForestLayout.HubX, 0, ForestLayout.HubZ);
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

    /// <summary>Гипсометрическая растровая подложка: раскраска по высоте + мягкая отмывка рельефа.</summary>
    private static ImageTexture BuildReliefTexture()
    {
        const int w = 260, h = 280;
        Color water = Palette.Hex("#2f5f88");
        Color ravine = Palette.Hex("#1d3024");
        Color sand = Palette.Hex("#8f8666");
        Color grassLow = Palette.Hex("#2c4a34");
        Color grassMid = Palette.Hex("#38603f");
        Color grassHigh = Palette.Hex("#4a7a4c");
        Color grassTop = Palette.Hex("#648f5c");
        Color beyondTint = Palette.Hex("#14261d");
        var img = Image.CreateEmpty(w, h, false, Image.Format.Rgb8);
        for (int py = 0; py < h; py++)
        {
            float z = Mathf.Lerp(WorldZMin, WorldZMax, (py + 0.5f) / h);
            for (int px = 0; px < w; px++)
            {
                float x = Mathf.Lerp(WorldXMin, WorldXMax, (px + 0.5f) / w);
                float height = Terrain.Height(x, z);
                float nw = Terrain.Height(x - 1.5f, z - 1.5f);
                float shade = Mathf.Clamp(0.96f + (height - nw) * 0.44f, 0.74f, 1.28f);

                bool inRiverBand = Mathf.Abs(z - ForestLayout.RiverCenterZ) < ForestLayout.RiverHalfWidth + 1.6f;
                bool nearRiver = Mathf.Abs(z - ForestLayout.RiverCenterZ) < ForestLayout.RiverHalfWidth + 8.5f;
                bool beyondRiver = z > ForestLayout.RiverSouthBankZ;
                Color c;
                if (inRiverBand && height < Terrain.WaterY + 0.06f)
                {
                    c = water;
                }
                else if (nearRiver && height < 0.32f)
                {
                    // Песчаные берега речной долины, переходящие в траву.
                    c = sand.Lerp(grassLow, Mathf.Clamp((height - 0.03f) / 0.29f, 0f, 1f));
                }
                else if (height < -0.25f)
                {
                    // Дно оврагов.
                    c = ravine.Lerp(grassLow, Mathf.Clamp((height + 1.4f) / 1.15f, 0f, 1f) * 0.65f);
                }
                else if (height < 0.85f)
                {
                    c = grassLow.Lerp(grassMid, Mathf.Clamp((height + 0.25f) / 1.1f, 0f, 1f));
                }
                else if (height < 1.8f)
                {
                    c = grassMid.Lerp(grassHigh, (height - 0.85f) / 0.95f);
                }
                else
                {
                    c = grassHigh.Lerp(grassTop, Mathf.Clamp((height - 1.8f) / 1.5f, 0f, 1f));
                }
                if (beyondRiver && !(inRiverBand && height < Terrain.WaterY + 0.06f))
                {
                    c = c.Lerp(beyondTint, 0.5f);
                }
                c = new Color(
                    Mathf.Clamp(c.R * shade, 0f, 1f),
                    Mathf.Clamp(c.G * shade, 0f, 1f),
                    Mathf.Clamp(c.B * shade, 0f, 1f));
                img.SetPixel(px, py, c);
            }
        }
        return ImageTexture.CreateFromImage(img);
    }

    private static void Peak(Control canvas, Vector2 c, float halfW, float h, Color rock, Color snow)
    {
        Vector2[] tri = { c + new Vector2(-halfW, h * 0.5f), c + new Vector2(0, -h * 0.5f), c + new Vector2(halfW, h * 0.5f) };
        canvas.DrawColoredPolygon(tri, rock);
        Vector2[] cap = { c + new Vector2(-halfW * 0.34f, -h * 0.16f), c + new Vector2(0, -h * 0.5f), c + new Vector2(halfW * 0.34f, -h * 0.16f) };
        canvas.DrawColoredPolygon(cap, snow);
    }

    private void Label(Font font, Vector2 pos, string text, int size, Color color, HorizontalAlignment align = HorizontalAlignment.Left, float width = -1f)
    {
        DrawString(font, pos + new Vector2(1.2f, 1.2f), text, align, width, size, new Color(0, 0, 0, 0.8f * color.A));
        DrawString(font, pos, text, align, width, size, color);
    }


    private static Color EventColor(NemesisEventType type) => type switch
    {
        NemesisEventType.ContestCamp => Palette.Hex("#ff9a5c"),
        NemesisEventType.ChallengeHolder => Palette.Hex("#ff6a5a"),
        NemesisEventType.Ambush => Palette.Hex("#ff7a3d"),
        NemesisEventType.Feud => Palette.Hex("#c98cff"),
        NemesisEventType.Ritual => Palette.Hex("#b070ff"),
        NemesisEventType.Recruit => Palette.Hex("#6fe3d0"),
        _ => Palette.Hex("#9fd89a"),
    };

    private void DrawDiamond(Vector2 c, float r, Color fill, Color outline, float width)
    {
        Vector2[] pts = { c + new Vector2(0, -r), c + new Vector2(r, 0), c + new Vector2(0, r), c + new Vector2(-r, 0) };
        DrawColoredPolygon(pts, fill);
        DrawPolyline(new[] { pts[0], pts[1], pts[2], pts[3], pts[0] }, outline, width, true);
    }

    public override void _Draw()
    {
        if (_game == null) return;
        Font font = ThemeDB.FallbackFont;
        Vector2 view = GetViewportRect().Size;
        DrawRect(new Rect2(0, 0, view.X, view.Y), new Color(0.035f, 0.045f, 0.055f, 0.95f));

        Label(font, new Vector2(MapX0, 42), "КАРТА ЛЕСА", 24, Palette.Hex("#e9dfc8"));
        NemesisWorld world = _game.Nemesis;
        if (world != null)
        {
            Label(font, new Vector2(MapX0 + 170f, 42), $"День {world.Day}  ·  Трофеи: {world.Trophies}", 12, Palette.Hex("#a7b0c2"));
        }
        Label(font, new Vector2(MapX0, MapY0 + MapH + 26), "M / Esc — закрыть", 12, Palette.Hex("#8d97aa"));

        DrawRect(new Rect2(MapX0, MapY0, MapW, MapH), Palette.Hex("#0f1512"));
        Rect2 mapRect = new(MapX0, MapY0, MapW, MapH);
        DrawTextureRect(_relief, mapRect, false);
        DrawRect(mapRect, Palette.Hex("#4c5e49"), false, 1.5f);

        // Игровая зона — тонкий контур.
        Vector2 fTopLeft = ToMap(ForestLayout.MinX, ForestLayout.MinZ);
        Vector2 fBottomRight = ToMap(ForestLayout.MaxX, ForestLayout.MaxZ);
        DrawRect(new Rect2(fTopLeft.X, fTopLeft.Y, fBottomRight.X - fTopLeft.X, fBottomRight.Y - fTopLeft.Y),
            new Color(0.72f, 0.82f, 0.62f, 0.42f), false, 1f);

        // Река: рябь и подпись.
        Vector2 riverTop = ToMap(0f, ForestLayout.RiverNorthBankZ);
        Vector2 riverBottom = ToMap(0f, ForestLayout.RiverSouthBankZ);
        float rw = riverBottom.Y - riverTop.Y;
        for (int i = 0; i < 3; i++)
        {
            float y = riverTop.Y + rw * (0.28f + i * 0.22f);
            DrawLine(new Vector2(MapX0 + 8f, y), new Vector2(MapX0 + MapW - 8f, y), new Color(0.62f, 0.8f, 0.93f, 0.28f), 1.2f);
        }
        Label(font, new Vector2(MapX0, riverTop.Y - 4f), "Р Е К А", 10, Palette.Hex("#b7d5ea"), HorizontalAlignment.Center, MapW);
        Label(font, new Vector2(MapX0, MapY0 + MapH - 9f), "НЕПРОХОДИМЫЙ ЛЕС", 10, new Color(0.55f, 0.68f, 0.58f, 0.6f), HorizontalAlignment.Center, MapW);

        // Ручей в восточном овраге.
        var streamPts = new List<Vector2>();
        for (int i = 0; i <= 24; i++)
        {
            var p = Terrain.SamplePolyline(Terrain.RavineEast, i / 24f);
            streamPts.Add(ToMap(p.x, p.z));
        }
        DrawPolyline(streamPts.ToArray(), new Color(0.36f, 0.62f, 0.86f, 0.9f), 2f, true);

        // Тропы.
        foreach (var (a, b) in _trails)
        {
            DrawLine(ToMap(a.X, a.Z), ToMap(b.X, b.Z), new Color(0.80f, 0.72f, 0.52f, 0.55f), 1.7f, true);
        }

        // Горы по периметру.
        Color rock = Palette.Hex("#5d646e");
        Color rockLight = Palette.Hex("#6e7681");
        Color snow = Palette.Hex("#cdd5dc");
        for (int i = 0; i < 32; i++)
        {
            float x = WorldXMin + 3f + i * 6.25f;
            Vector2 p = ToMap(x, ForestLayout.MinZ - 5.6f);
            Peak(this, p + new Vector2(0, (i % 2 == 0) ? -2f : 2f), 8.5f, 12f, i % 2 == 0 ? rock : rockLight, snow);
        }
        for (int i = 0; i < 26; i++)
        {
            float z = ForestLayout.MinZ - 6f + i * 5.2f;
            if (z > ForestLayout.MaxZ) break;
            Peak(this, ToMap(ForestLayout.MinX - 5.6f, z), 8f, 11.5f, i % 2 == 0 ? rock : rockLight, snow);
            Peak(this, ToMap(ForestLayout.MaxX + 5.6f, z), 8f, 11.5f, i % 2 == 0 ? rockLight : rock, snow);
        }

        // Лагеря-крепости.
        foreach (CampDef camp in ForestLayout.Camps)
        {
            bool cleared = _game.Enemies.Count > 0 && !_game.Enemies.Any(e => e != null && e.IsAlive && e.CampId == camp.Id);
            Vector2 p = ToMap(camp.X, camp.Z);
            Color col = cleared ? Palette.Hex("#8fb88f") : Palette.Hex("#f0c070");
            DrawCircle(p, 9f, new Color(0.04f, 0.05f, 0.06f, 0.92f));
            DrawArc(p, 9f, 0f, Mathf.Tau, 22, col, 1.8f, true);
            // Уголок-ориентир ворот (локальная ось +Z лагеря).
            Vector2 gateDir = new(Mathf.Sin(camp.Yaw), Mathf.Cos(camp.Yaw));
            DrawLine(p + gateDir * 9f, p + gateDir * 14f, col, 2f, true);
            DrawColoredPolygon(new[] { p + new Vector2(-4.5f, 3.5f), p + new Vector2(0, -4.5f), p + new Vector2(4.5f, 3.5f) }, col);
            bool labelLeft = camp.X > 15f;
            if (labelLeft)
                Label(font, new Vector2(p.X - 18f - 160f, p.Y + 4f), camp.Name, 12, col.Lerp(Colors.White, 0.25f), HorizontalAlignment.Right, 160f);
            else
                Label(font, new Vector2(p.X + 16f, p.Y + 4f), camp.Name, 12, col.Lerp(Colors.White, 0.25f));
        }

        // Логово в северной горе.
        Vector2 cave = ToMap(ForestLayout.CaveMouthX, ForestLayout.CaveMouthZ);
        DrawCircle(cave, 8f, Palette.Hex("#0a0c10"));
        DrawArc(cave, 8f, 0f, Mathf.Tau, 20, Palette.Hex("#8fe0c8"), 2f, true);
        DrawArc(cave, 4f, Mathf.Pi, Mathf.Tau, 12, Palette.Hex("#8fe0c8"), 2f, true);
        Label(font, new Vector2(cave.X + 13f, cave.Y + 4f), "Логово", 12, Palette.Hex("#8fe0c8"));

        _captainMarkers.Clear();
        _eventMarkers.Clear();
        DrawNemesisMarkers(font);

        // Панель активных событий справа от карты.
        DrawEventsPanel(font, view, world);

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

        DrawMapTooltip(font, view);
    }

    /// <summary>Метки держателей лагерей и известных активных событий Nemesis (с подписями, без наведения).</summary>
    private void DrawNemesisMarkers(Font font)
    {
        NemesisWorld world = _game.Nemesis;
        if (world == null) return;

        // Держатели лагерей: золотой ромб с засечками ранга.
        foreach (CampDef camp in ForestLayout.Camps)
        {
            CaptainState holder = world.HolderOf(camp.Id);
            if (holder == null) continue;
            Vector2 cp = ToMap(camp.X, camp.Z);
            Vector2 mp = cp + new Vector2(5f, -17f);
            Color col = Palette.Hex("#ffd98a");
            DrawDiamond(mp, 7f, col, Palette.Hex("#2a2010"), 1.4f);
            for (int r = 0; r < holder.Rank; r++)
            {
                DrawRect(new Rect2(mp.X - 5f + r * 5f, mp.Y + 9f, 4f, 3f), col);
            }
            _captainMarkers.Add((mp, holder));
        }

        // События: у лагеря — цветное кольцо и подпись под названием лагеря; в удалённом урочище — крупный маркер с подписью.
        foreach (NemesisEventState ev in world.GetKnownActiveEvents())
        {
            if (!world.TryEventPoint(ev, out float ex, out float ez)) continue;
            Color col = EventColor(ev.Type);
            Vector2 mp = ToMap(ex, ez);
            bool battle = world.IsBattleEvent(ev.Type);
            if (ev.CampId.Length > 0)
            {
                CampDef camp = ForestLayout.GetCamp(ev.CampId);
                DrawArc(mp, 13.5f, 0f, Mathf.Tau, 30, col, 2.6f, true);
                if (battle) DrawArc(mp, 17.5f, 0f, Mathf.Tau, 30, new Color(col.R, col.G, col.B, 0.55f), 2f, true);
                string text = $"{ev.ShortRu} · {ev.DaysLeft(world.Day)} дн.";
                bool labelLeft = camp.X > 15f;
                if (labelLeft) Label(font, new Vector2(mp.X - 18f - 170f, mp.Y + 21f), text, 11, col.Lerp(Colors.White, 0.15f), HorizontalAlignment.Right, 170f);
                else Label(font, new Vector2(mp.X + 20f, mp.Y + 21f), text, 11, col.Lerp(Colors.White, 0.15f));
                _eventMarkers.Add((mp, ev));
            }
            else
            {
                if (battle) DrawArc(mp, 13f, 0f, Mathf.Tau, 24, col, 2f, true);
                DrawCircle(mp, 11f, new Color(col.R, col.G, col.B, 0.2f));
                DrawDiamond(mp, 8f, col, Palette.Hex("#141018"), 1.6f);
                string l1 = world.EventPlaceName(ev);
                string l2 = $"{ev.ShortRu} · {ev.DaysLeft(world.Day)} дн.";
                bool labelLeft = ex > 20f;
                if (labelLeft)
                {
                    Label(font, new Vector2(mp.X - 14f - 120f, mp.Y - 2f), l1, 11, col.Lerp(Colors.White, 0.45f), HorizontalAlignment.Right, 120f);
                    Label(font, new Vector2(mp.X - 14f - 120f, mp.Y + 11f), l2, 10, col.Lerp(Colors.White, 0.15f), HorizontalAlignment.Right, 120f);
                }
                else
                {
                    Label(font, new Vector2(mp.X + 14f, mp.Y - 2f), l1, 11, col.Lerp(Colors.White, 0.45f));
                    Label(font, new Vector2(mp.X + 14f, mp.Y + 11f), l2, 10, col.Lerp(Colors.White, 0.15f));
                }
                _eventMarkers.Add((mp, ev));
            }
        }
    }

    /// <summary>Постоянная панель «События в лесу» справа от карты: все известные активные события видны сразу.</summary>
    private void DrawEventsPanel(Font font, Vector2 view, NemesisWorld world)
    {
        if (world == null) return;
        float px = MapX0 + MapW + 22f;
        float py = MapY0;
        float pw = view.X - px - 22f;
        if (pw < 170f) return;
        var events = world.GetKnownActiveEvents()
            .OrderBy(e => world.IsBattleEvent(e.Type) ? 0 : 1)
            .ThenBy(e => e.DaysLeft(world.Day))
            .ThenBy(e => e.Id)
            .ToList();
        DrawRect(new Rect2(px, py, pw, MapH), new Color(0.03f, 0.04f, 0.055f, 0.85f));
        DrawRect(new Rect2(px, py, pw, MapH), new Color(0.35f, 0.4f, 0.5f, 0.35f), false, 1f);
        Label(font, new Vector2(px + 14f, py + 24f), "СОБЫТИЯ В ЛЕСУ", 14, Palette.Hex("#e9dfc8"));
        DrawLine(new Vector2(px + 14f, py + 32f), new Vector2(px + 140f, py + 32f), new Color(0.6f, 0.52f, 0.36f, 0.5f), 1.2f);
        float y = py + 54f;
        if (events.Count == 0)
        {
            Label(font, new Vector2(px + 14f, y), "В лесу тихо.", 12, Palette.Hex("#7f8a9f"));
            return;
        }
        foreach (NemesisEventState ev in events)
        {
            if (y + 32f > py + MapH - 4f) break;
            Color col = EventColor(ev.Type);
            DrawDiamond(new Vector2(px + 20f, y - 4f), 5f, col, Palette.Hex("#141018"), 1.2f);
            Label(font, new Vector2(px + 32f, y), ev.ShortRu, 13, col.Lerp(Colors.White, 0.2f));
            string place = world.EventPlaceName(ev);
            Label(font, new Vector2(px + 32f, y + 14f), Fit(font, place, pw - 42f, 11), 11, Palette.Hex("#c8d0dc"));
            string tail = $"осталось {ev.DaysLeft(world.Day)} дн.";
            if (ev.IsPublic && ev.Participants.Count > 1)
            {
                var names = new List<string>();
                foreach (int pid in ev.Participants)
                {
                    if (world.Captains.TryGetValue(pid, out CaptainState p) && p.IsAlive) names.Add(p.FirstName);
                }
                if (names.Count > 0) tail += " · " + string.Join(" / ", names);
            }
            Label(font, new Vector2(px + 32f, y + 27f), Fit(font, tail, pw - 42f, 10), 10, Palette.Hex("#8d97aa"));
            y += 46f;
        }
    }

    private string Fit(Font font, string text, float width, int size)
    {
        if (string.IsNullOrEmpty(text)) return "";
        if (font.GetStringSize(text, HorizontalAlignment.Left, -1, size).X <= width) return text;
        for (int len = text.Length - 1; len > 3; len--)
        {
            string cand = text[..len].TrimEnd() + "…";
            if (font.GetStringSize(cand, HorizontalAlignment.Left, -1, size).X <= width) return cand;
        }
        return "…";
    }

    private void DrawMapTooltip(Font font, Vector2 view)
    {
        Vector2 mouse = GetViewport().GetMousePosition();
        CaptainState cap = null;
        NemesisEventState evHit = null;
        Vector2 anchor = Vector2.Zero;
        NemesisWorld world = _game.Nemesis;
        foreach (var (mpos, capState) in _captainMarkers)
        {
            if (mpos.DistanceTo(mouse) <= 12f) { cap = capState; anchor = mpos; break; }
        }
        if (cap == null && world != null)
        {
            foreach (CampDef camp in ForestLayout.Camps)
            {
                CaptainState holderAt = world.HolderOf(camp.Id);
                if (holderAt == null) continue;
                Vector2 cp = ToMap(camp.X, camp.Z);
                if (cp.DistanceTo(mouse) <= 14f) { cap = holderAt; anchor = cp; break; }
            }
        }
        if (cap == null)
        {
            foreach (var (mpos, ev) in _eventMarkers)
            {
                if (mpos.DistanceTo(mouse) <= 13f) { evHit = ev; anchor = mpos; break; }
            }
        }
        if (cap == null && evHit == null) return;

        var lines = new List<(string text, Color col, int size)>();
        string title;
        Color accent = Palette.Hex("#ffd98a");
        if (cap != null)
        {
            title = cap.Name;
            lines.Add(($"{cap.ArchetypeNameRu} · {cap.RankRu} · {cap.StatusRu}", Palette.Hex("#a7b0c2"), 11));
            lines.Add(("Черты: " + string.Join(", ", cap.Traits.Select(t => NemesisDefs.Trait(t).NameRu)), Palette.Hex("#dfe5ee"), 11));
            if (cap.Adaptations.Count > 0)
            {
                lines.Add(("Адаптации: " + string.Join(", ", cap.Adaptations.Select(a => NemesisDefs.Adaptation(a).NameRu)), Palette.Hex("#c9a6ff"), 11));
            }
            NemesisEventState evNow = world?.GetActiveEventForCaptain(cap.Id);
            string goal = evNow != null
                ? $"{evNow.ShortRu} — {evNow.DaysLeft(world.Day)} дн. ({world.EventPlaceName(evNow)})"
                : $"{NemesisDefs.Agenda(cap.Agenda).NameRu} — через {Mathf.Max(1, cap.AgendaDaysLeft)} дн.";
            lines.Add(("Затея: " + goal, Palette.Hex("#f0c070"), 11));
            lines.Add(($"Свита {CaptainRules.RetinueCount(cap)} · защита +{cap.BonusArmor * 8}%" + (cap.ScarLevel > 0 ? $" · шрамы {cap.ScarLevel}" : ""), Palette.Hex("#9aa6bb"), 10));
        }
        else
        {
            title = evHit.ShortRu;
            accent = EventColor(evHit.Type);
            lines.Add((world.EventPlaceName(evHit), Palette.Hex("#a7b0c2"), 11));
            lines.Add(($"Осталось дней: {evHit.DaysLeft(world.Day)}", Palette.Hex("#f0c070"), 11));
            var names = new List<string>();
            foreach (int pid in evHit.Participants)
            {
                if (world != null && world.Captains.TryGetValue(pid, out CaptainState p) && p.IsAlive)
                {
                    names.Add($"{p.Name} ({p.ArchetypeNameRu}, {p.RankRu})");
                }
            }
            if (names.Count > 0) lines.Add((string.Join("\n", names), Palette.Hex("#dfe5ee"), 11));
            lines.Add((world.IsBattleEvent(evHit.Type) ? "Битва начнётся при вашем приближении." : "Вмешайтесь или ждите развязки.", Palette.Hex("#9aa6bb"), 10));
        }

        float w = 300f;
        float innerW = w - 24f;
        float h = 40f;
        var wrapped = new List<(string text, Color col, int size, float h)>();
        foreach (var (text, col, size) in lines)
        {
            string[] parts = text.Split('\n');
            foreach (string part in parts)
            {
                float lh = EstimateWrappedHeight(font, part, innerW, size, size + 4f);
                wrapped.Add((part, col, size, lh));
                h += lh + 5f;
            }
        }
        h += 8f;
        Vector2 pos = anchor + new Vector2(18f, -h * 0.4f);
        if (pos.X + w > MapX0 + MapW - 4f && anchor.X > MapX0 + MapW * 0.6f) pos.X = anchor.X - w - 18f;
        if (pos.X + w > MapX0 + MapW - 4f) pos.X = anchor.X - w - 18f;
        if (pos.X < 8f) pos.X = 8f;
        if (pos.Y < 10f) pos.Y = 10f;
        if (pos.Y + h > view.Y - 10f) pos.Y = view.Y - h - 10f;
        DrawRect(new Rect2(pos.X, pos.Y, w, h), new Color(0.04f, 0.05f, 0.07f, 0.96f));
        DrawRect(new Rect2(pos.X, pos.Y, w, h), new Color(accent.R, accent.G, accent.B, 0.7f), false, 1.2f);
        Label(font, pos + new Vector2(12f, 22f), title, 15, accent);
        float cy = pos.Y + 30f;
        foreach (var (text, col, size, lh) in wrapped)
        {
            WrapText(font, text, pos.X + 12f, cy, innerW, size, col, size + 4f);
            cy += lh + 5f;
        }
    }

    private static float EstimateWrappedHeight(Font font, string text, float width, int size, float lineH)
    {
        string[] words = text.Split(' ');
        string line = "";
        int lines = 1;
        foreach (string word in words)
        {
            string cand = line.Length == 0 ? word : line + " " + word;
            if (font.GetStringSize(cand, HorizontalAlignment.Left, -1, size).X > width && line.Length > 0)
            {
                lines++;
                line = word;
            }
            else line = cand;
        }
        return lines * lineH;
    }

    private void WrapText(Font font, string text, float x, float y, float width, int size, Color color, float lineH)
    {
        string[] words = text.Split(' ');
        string line = "";
        float cy = y + size;
        foreach (string word in words)
        {
            string cand = line.Length == 0 ? word : line + " " + word;
            if (font.GetStringSize(cand, HorizontalAlignment.Left, -1, size).X > width && line.Length > 0)
            {
                DrawString(font, new Vector2(x, cy), line, HorizontalAlignment.Left, -1, size, color);
                cy += lineH;
                line = word;
            }
            else line = cand;
        }
        if (line.Length > 0) DrawString(font, new Vector2(x, cy), line, HorizontalAlignment.Left, -1, size, color);
    }
}
