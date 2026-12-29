using System.Collections.Generic;
using System.Linq;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game.UI;

/// <summary>
/// Карта текущего региона (M в походе): гипсометрическая подложка по рельефу региона,
/// тропы, лагеря, цитадель полководца, вторичные точки, события Nemesis, игрок и подсказки.
/// Лес выглядит как раньше (подложка, подписи), остальные края — в своей палитре.
/// </summary>
public partial class MapScreen : Control
{
    private const float MapX0 = 320f, MapY0 = 66f, MapW = 640f, MapH = 590f;

    private readonly List<(Vector3 a, Vector3 b)> _trails = new();
    private readonly List<(Vector2 pos, CaptainState cap)> _captainMarkers = new();
    private readonly List<(Vector2 pos, NemesisEventState ev)> _eventMarkers = new();
    private readonly List<(Vector2 pos, SecondaryPointDef pt)> _pointMarkers = new();
    private readonly List<(Vector2 pos, StoryPointDef pt)> _storyMarkers = new();
    private readonly List<(Vector2 pos, float r, RegionHazardDef def)> _hazardMarkers = new();
    private readonly Dictionary<string, ImageTexture> _reliefCache = new();
    private GameRoot _game;
    private ImageTexture _relief;
    private RegionLayoutBase _layout;
    private string _builtRegionId = "";
    private float _worldXMin = -100f, _worldXMax = 100f, _worldZMin = -92f, _worldZMax = 128f;
    private Vector2 _citadelMarker = new(-9999f, -9999f);
    private bool _citadelCleared;

    public void Setup(GameRoot game)
    {
        _game = game;
        SyncRegion(true);
    }

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        Visible = false;
    }

    public void Open()
    {
        SyncRegion(false);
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

    /// <summary>Синхронизация с текущим регионом: кэш подложки по RegionId, тропы и границы мира.</summary>
    private void SyncRegion(bool force)
    {
        RegionLayoutBase layout = RegionLayouts.Current;
        if (!force && _layout != null && _layout.RegionId == layout.RegionId && _builtRegionId == layout.RegionId) return;
        _layout = layout;
        _builtRegionId = layout.RegionId;
        if (layout.RegionId == "forest")
        {
            // Для леса сохраняем прежние границы карты (как в M1–M5).
            _worldXMin = -100f;
            _worldXMax = 100f;
            _worldZMin = -92f;
            _worldZMax = 128f;
        }
        else
        {
            _worldXMin = layout.WorldMinX;
            _worldXMax = layout.WorldMaxX;
            _worldZMin = layout.WorldMinZ;
            _worldZMax = layout.WorldMaxZ;
        }
        BuildTrails();
        if (!_reliefCache.TryGetValue(layout.RegionId, out _relief))
        {
            _relief = BuildReliefTexture(layout);
            _reliefCache[layout.RegionId] = _relief;
        }
    }

    private void BuildTrails()
    {
        _trails.Clear();
        RegionLayoutBase layout = _layout;
        if (layout == null) return;
        if (layout is UndergroundRegionLayout ug)
        {
            // В тоннелях тропы повторяют коридоры сети (включая наклонные пандусы между горизонтами).
            foreach (TunnelCorridorDef c in ug.Corridors)
            {
                _trails.Add((new Vector3(c.Ax, 0f, c.Az), new Vector3(c.Bx, 0f, c.Bz)));
            }
            return;
        }
        foreach (var (a, b, _) in layout.GetTrails())
        {
            _trails.Add((new Vector3(a.X, 0f, a.Z), new Vector3(b.X, 0f, b.Z)));
        }
    }

    private Vector2 ToMap(float x, float z)
    {
        return new Vector2(
            MapX0 + (x - _worldXMin) / (_worldXMax - _worldXMin) * MapW,
            MapY0 + (z - _worldZMin) / (_worldZMax - _worldZMin) * MapH);
    }

    // ===== Растровая подложка рельефа =====

    private ImageTexture BuildReliefTexture(RegionLayoutBase layout)
    {
        const int w = 260, h = 280;
        var img = Image.CreateEmpty(w, h, false, Image.Format.Rgb8);
        if (layout.RegionId == "forest")
        {
            BuildForestRelief(img, layout, w, h);
        }
        else if (layout.RegionId == "swamp")
        {
            BuildSwampRelief(img, layout, w, h);
        }
        else if (layout.RegionId == "highlands")
        {
            BuildHighlandsRelief(img, layout, w, h);
        }
        else
        {
            BuildUndergroundRelief(img, layout, w, h);
        }
        return ImageTexture.CreateFromImage(img);
    }

    /// <summary>Лес: прежняя гипсометрическая раскраска (холмы, овраги, ручей, река) без изменений.</summary>
    private void BuildForestRelief(Image img, RegionLayoutBase layout, int w, int h)
    {
        Color water = Palette.Hex("#2f5f88");
        Color ravine = Palette.Hex("#1d3024");
        Color sand = Palette.Hex("#8f8666");
        Color grassLow = Palette.Hex("#2c4a34");
        Color grassMid = Palette.Hex("#38603f");
        Color grassHigh = Palette.Hex("#4a7a4c");
        Color grassTop = Palette.Hex("#648f5c");
        Color beyondTint = Palette.Hex("#14261d");
        for (int py = 0; py < h; py++)
        {
            float z = Mathf.Lerp(_worldZMin, _worldZMax, (py + 0.5f) / h);
            for (int px = 0; px < w; px++)
            {
                float x = Mathf.Lerp(_worldXMin, _worldXMax, (px + 0.5f) / w);
                float height = layout.Height(x, z);
                float nw = layout.Height(x - 1.5f, z - 1.5f);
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
    }

    /// <summary>Болото: тёмно-зелёные/бурые кочки и мох, сине-зелёная вода с глубиной.</summary>
    private void BuildSwampRelief(Image img, RegionLayoutBase layout, int w, int h)
    {
        Color deepWater = Palette.Hex("#1e3836");
        Color shallowWater = Palette.Hex("#31584e");
        Color mud = Palette.Hex("#343a2b");
        Color mossLow = Palette.Hex("#2a3a2d");
        Color mossMid = Palette.Hex("#394a33");
        Color mossHigh = Palette.Hex("#4d5438");
        Color bog = Palette.Hex("#353b2b");
        float waterY = layout.WaterY;
        for (int py = 0; py < h; py++)
        {
            float z = Mathf.Lerp(_worldZMin, _worldZMax, (py + 0.5f) / h);
            for (int px = 0; px < w; px++)
            {
                float x = Mathf.Lerp(_worldXMin, _worldXMax, (px + 0.5f) / w);
                float height = layout.Height(x, z);
                float nw = layout.Height(x - 1.5f, z - 1.5f);
                float shade = Mathf.Clamp(0.96f + (height - nw) * 0.44f, 0.74f, 1.28f);
                Color c;
                if (height < waterY + 0.05f)
                {
                    float depth = Mathf.Clamp((waterY - height) / 0.9f, 0f, 1f);
                    c = shallowWater.Lerp(deepWater, depth);
                }
                else if (height < waterY + 0.25f)
                {
                    c = mud.Lerp(mossLow, Mathf.Clamp((height - (waterY + 0.05f)) / 0.2f, 0f, 1f));
                }
                else if (height < 0.24f)
                {
                    c = mossLow.Lerp(mossMid, Mathf.Clamp((height - (waterY + 0.25f)) / 0.24f, 0f, 1f));
                }
                else if (height < 0.42f)
                {
                    c = mossMid.Lerp(mossHigh, Mathf.Clamp((height - 0.24f) / 0.18f, 0f, 1f));
                }
                else
                {
                    c = mossHigh.Lerp(bog, Mathf.Clamp((height - 0.42f) / 0.2f, 0f, 1f));
                }
                float blot = 0.94f + 0.06f * Mathf.Sin(x * 0.31f + 1.1f) * Mathf.Cos(z * 0.27f - 0.6f);
                float k = shade * blot;
                if (!layout.IsInsidePlayable(x, z, 6f) && height >= waterY + 0.05f)
                {
                    c = c.Lerp(Palette.Hex("#24302a"), 0.35f);
                }
                c = new Color(
                    Mathf.Clamp(c.R * k, 0f, 1f),
                    Mathf.Clamp(c.G * k, 0f, 1f),
                    Mathf.Clamp(c.B * k, 0f, 1f));
                img.SetPixel(px, py, c);
            }
        }
    }

    /// <summary>Нагорье: трава на низинах, камень на плато, снег на вершинах.</summary>
    private void BuildHighlandsRelief(Image img, RegionLayoutBase layout, int w, int h)
    {
        Color grassLow = Palette.Hex("#3f5a3c");
        Color grassHigh = Palette.Hex("#657a4a");
        Color rockLow = Palette.Hex("#6b727a");
        Color rockHigh = Palette.Hex("#8e959d");
        Color snowLow = Palette.Hex("#dfe7ee");
        Color snowHigh = Palette.Hex("#f2f6fa");
        Color coldTint = Palette.Hex("#55606d");
        for (int py = 0; py < h; py++)
        {
            float z = Mathf.Lerp(_worldZMin, _worldZMax, (py + 0.5f) / h);
            for (int px = 0; px < w; px++)
            {
                float x = Mathf.Lerp(_worldXMin, _worldXMax, (px + 0.5f) / w);
                float height = layout.Height(x, z);
                float nw = layout.Height(x - 1.5f, z - 1.5f);
                float shade = Mathf.Clamp(0.96f + (height - nw) * 0.44f, 0.74f, 1.28f);
                Color c;
                if (height < 2.2f)
                {
                    c = grassLow.Lerp(grassHigh, Mathf.Clamp(height / 2.2f, 0f, 1f));
                }
                else if (height < 4.5f)
                {
                    c = rockLow.Lerp(rockHigh, Mathf.Clamp((height - 2.2f) / 2.3f, 0f, 1f));
                }
                else
                {
                    c = snowLow.Lerp(snowHigh, Mathf.Clamp((height - 4.5f) / 0.8f, 0f, 1f));
                }
                if (!layout.IsInsidePlayable(x, z, 4f))
                {
                    c = c.Lerp(coldTint, 0.35f);
                }
                c = new Color(
                    Mathf.Clamp(c.R * shade, 0f, 1f),
                    Mathf.Clamp(c.G * shade, 0f, 1f),
                    Mathf.Clamp(c.B * shade, 0f, 1f));
                img.SetPixel(px, py, c);
            }
        }
    }

    /// <summary>
    /// Подземелье: связная сеть тоннелей на трёх горизонтах (0 / −3.2 / −6.4) на фоне тёмной породы.
    /// Пол комнат и коридоров окрашен по горизонту, на пандусах — плавный переход; у стен — тёмная кромка.
    /// </summary>
    private void BuildUndergroundRelief(Image img, RegionLayoutBase layout, int w, int h)
    {
        UndergroundRegionLayout ug = layout as UndergroundRegionLayout ?? UndergroundRegionLayout.Instance;
        Color level0 = Palette.Hex("#6f8494");
        Color level1 = Palette.Hex("#4f6f86");
        Color level2 = Palette.Hex("#5a4f86");
        Color rockA = Palette.Hex("#101318");
        Color rockB = Palette.Hex("#171b22");
        for (int py = 0; py < h; py++)
        {
            float z = Mathf.Lerp(_worldZMin, _worldZMax, (py + 0.5f) / h);
            for (int px = 0; px < w; px++)
            {
                float x = Mathf.Lerp(_worldXMin, _worldXMax, (px + 0.5f) / w);
                Color c;
                if (ug.TryGetTunnelFloor(x, z, out float fy))
                {
                    float depth = Mathf.Clamp(-fy / 3.2f, 0f, 2f);
                    c = depth <= 1f ? level0.Lerp(level1, depth) : level1.Lerp(level2, depth - 1f);
                    // Мягкая отмывка по соседям, если оба соседа тоже пол.
                    float shade = 1f;
                    if (ug.TryGetTunnelFloor(x - 1.5f, z - 1.5f, out float nwy) && ug.TryGetTunnelFloor(x + 1.5f, z + 1.5f, out float sey))
                    {
                        shade = Mathf.Clamp(0.98f + (fy - (nwy + sey) * 0.5f) * 0.14f, 0.82f, 1.18f);
                    }
                    bool nearRock = !ug.IsTunnelFloor(x - 1.6f, z) || !ug.IsTunnelFloor(x + 1.6f, z)
                        || !ug.IsTunnelFloor(x, z - 1.6f) || !ug.IsTunnelFloor(x, z + 1.6f);
                    if (nearRock) shade *= 0.78f;
                    float variation = 0.96f + 0.04f * Mathf.Sin(x * 0.31f + 0.6f) * Mathf.Cos(z * 0.27f - 0.4f);
                    float k = shade * variation;
                    c = new Color(Mathf.Clamp(c.R * k, 0f, 1f), Mathf.Clamp(c.G * k, 0f, 1f), Mathf.Clamp(c.B * k, 0f, 1f));
                }
                else
                {
                    // Монолитная порода: тёмный фон с лёгкой вариацией.
                    float mix = 0.5f + 0.5f * Mathf.Sin(x * 0.17f + z * 0.13f + 0.4f) * Mathf.Cos(z * 0.11f - x * 0.09f);
                    c = rockA.Lerp(rockB, Mathf.Clamp(mix, 0f, 1f));
                    float rv = 0.94f + 0.06f * Mathf.Sin(x * 0.43f + 0.2f) * Mathf.Cos(z * 0.39f - 0.5f);
                    c = new Color(Mathf.Clamp(c.R * rv, 0f, 1f), Mathf.Clamp(c.G * rv, 0f, 1f), Mathf.Clamp(c.B * rv, 0f, 1f));
                }
                img.SetPixel(px, py, c);
            }
        }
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

    private static Color SecondaryColor(SecondaryKind kind, string regionId)
    {
        if (kind == SecondaryKind.Trial) return Palette.Hex("#ff9a5c");
        if (kind == SecondaryKind.Cache) return Palette.Hex("#e8b86a");
        return regionId switch
        {
            "swamp" => Palette.Hex("#b6d85a"),
            "highlands" => Palette.Hex("#9fc8ff"),
            "underground" => Palette.Hex("#b08fe0"),
            _ => Palette.Hex("#6fe0a0"),
        };
    }

    private Color SecondaryColor(SecondaryKind kind) => SecondaryColor(kind, _layout.RegionId);

    private Color LairColor() => _layout.RegionId switch
    {
        "swamp" => Palette.Hex("#9fd89a"),
        "highlands" => Palette.Hex("#9fc8ff"),
        "underground" => Palette.Hex("#8fb7ff"),
        _ => Palette.Hex("#8fe0c8"),
    };

    private Color FrameFillColor() => _layout.RegionId switch
    {
        "swamp" => Palette.Hex("#0b1412"),
        "highlands" => Palette.Hex("#11161c"),
        "underground" => Palette.Hex("#0a0d13"),
        _ => Palette.Hex("#0f1512"),
    };

    private Color FrameBorderColor() => _layout.RegionId switch
    {
        "swamp" => Palette.Hex("#44605a"),
        "highlands" => Palette.Hex("#5c6b7e"),
        "underground" => Palette.Hex("#46557a"),
        _ => Palette.Hex("#4c5e49"),
    };

    private Color TrailColor() => _layout.RegionId switch
    {
        "swamp" => new Color(0.74f, 0.66f, 0.46f, 0.62f),
        "highlands" => new Color(0.82f, 0.80f, 0.72f, 0.58f),
        "underground" => new Color(0.62f, 0.70f, 0.88f, 0.58f),
        _ => new Color(0.80f, 0.72f, 0.52f, 0.55f),
    };

    private Color PlayableColor() => _layout.RegionId switch
    {
        "swamp" => new Color(0.65f, 0.80f, 0.72f, 0.40f),
        "highlands" => new Color(0.80f, 0.86f, 0.95f, 0.45f),
        "underground" => new Color(0.60f, 0.72f, 0.95f, 0.42f),
        _ => new Color(0.72f, 0.82f, 0.62f, 0.42f),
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
        if (_layout == null || _layout.RegionId != RegionLayouts.Current.RegionId) SyncRegion(false);
        if (_layout == null) return;

        Font font = ThemeDB.FallbackFont;
        Vector2 view = GetViewportRect().Size;
        DrawRect(new Rect2(0, 0, view.X, view.Y), new Color(0.035f, 0.045f, 0.055f, 0.95f));

        string title = _layout.RegionId == "forest" ? "КАРТА ЛЕСА" : $"КАРТА: {_layout.NameRu.ToUpperInvariant()}";
        Label(font, new Vector2(MapX0, 42), title, 24, Palette.Hex("#e9dfc8"));
        NemesisWorld world = _game.Nemesis;
        if (world != null)
        {
            float titleW = font.GetStringSize(title, HorizontalAlignment.Left, -1, 24).X;
            float dayX = MapX0 + Mathf.Max(170f, titleW + 18f);
            Label(font, new Vector2(dayX, 42), $"День {world.Day}", 12, Palette.Hex("#a7b0c2"));
        }
        Label(font, new Vector2(MapX0, MapY0 + MapH + 26), "M / Esc — закрыть", 12, Palette.Hex("#8d97aa"));

        DrawRect(new Rect2(MapX0, MapY0, MapW, MapH), FrameFillColor());
        Rect2 mapRect = new(MapX0, MapY0, MapW, MapH);
        if (_relief != null) DrawTextureRect(_relief, mapRect, false);
        DrawRect(mapRect, FrameBorderColor(), false, 1.5f);

        // Игровая зона — тонкий контур.
        Vector2 pTopLeft = ToMap(_layout.MinX, _layout.MinZ);
        Vector2 pBottomRight = ToMap(_layout.MaxX, _layout.MaxZ);
        DrawRect(new Rect2(pTopLeft.X, pTopLeft.Y, pBottomRight.X - pTopLeft.X, pBottomRight.Y - pTopLeft.Y), PlayableColor(), false, 1f);

        DrawRegionOverlay(font);

        // Тропы.
        Color trailCol = TrailColor();
        foreach (var (a, b) in _trails)
        {
            DrawLine(ToMap(a.X, a.Z), ToMap(b.X, b.Z), trailCol, 1.7f, true);
        }

        // Опасные зоны (топи болота, обвалы тоннелей) — под маркерами лагерей и событий.
        DrawHazardMarkers();

        // Лагеря-крепости.
        foreach (CampDef camp in _layout.Camps)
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

        DrawCitadelMarkers(font);
        DrawSecondaryMarkers(font);
        DrawStoryMarkers(font);

        // Логово / выход из региона в северной стене.
        Color lairCol = LairColor();
        float lairX = _layout.RegionId == "forest" ? ForestLayout.CaveMouthX : _layout.ExitX;
        float lairZ = _layout.RegionId == "forest" ? ForestLayout.CaveMouthZ : _layout.ExitZ;
        Vector2 cave = ToMap(lairX, lairZ);
        DrawCircle(cave, 8f, Palette.Hex("#0a0c10"));
        DrawArc(cave, 8f, 0f, Mathf.Tau, 20, lairCol, 2f, true);
        DrawArc(cave, 4f, Mathf.Pi, Mathf.Tau, 12, lairCol, 2f, true);
        Label(font, new Vector2(cave.X + 13f, cave.Y + 4f), "Логово", 12, lairCol);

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

    /// <summary>Биомные подписи и ориентиры на карте (лес — река, ручей, горы; остальные края — свои).</summary>
    private void DrawRegionOverlay(Font font)
    {
        if (_layout.RegionId == "forest")
        {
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

            // Горы по периметру.
            Color rock = Palette.Hex("#5d646e");
            Color rockLight = Palette.Hex("#6e7681");
            Color snow = Palette.Hex("#cdd5dc");
            for (int i = 0; i < 32; i++)
            {
                float x = _worldXMin + 3f + i * 6.25f;
                Vector2 p = ToMap(x, _layout.MinZ - 5.6f);
                Peak(this, p + new Vector2(0, (i % 2 == 0) ? -2f : 2f), 8.5f, 12f, i % 2 == 0 ? rock : rockLight, snow);
            }
            for (int i = 0; i < 26; i++)
            {
                float z = _layout.MinZ - 6f + i * 5.2f;
                if (z > _layout.MaxZ) break;
                Peak(this, ToMap(_layout.MinX - 5.6f, z), 8f, 11.5f, i % 2 == 0 ? rock : rockLight, snow);
                Peak(this, ToMap(_layout.MaxX + 5.6f, z), 8f, 11.5f, i % 2 == 0 ? rockLight : rock, snow);
            }
        }
        else if (_layout.RegionId == "swamp")
        {
            Color ripple = new(0.55f, 0.75f, 0.68f, 0.22f);
            var rr = new RandomNumberGenerator { Seed = 8801 };
            for (int i = 0; i < 26; i++)
            {
                float x = rr.RandfRange(_worldXMin + 4f, _worldXMax - 4f);
                float z = rr.RandfRange(_worldZMin + 4f, _worldZMax - 4f);
                if (_layout.IsInsidePlayable(x, z, 3f)) continue;
                Vector2 p = ToMap(x, z);
                DrawLine(p, p + new Vector2(rr.RandfRange(10f, 24f), 0f), ripple, 1.2f);
            }
            Label(font, new Vector2(MapX0, MapY0 + MapH - 9f), "Т О П Ь", 10, new Color(0.55f, 0.75f, 0.68f, 0.6f), HorizontalAlignment.Center, MapW);
        }
        else if (_layout.RegionId == "highlands")
        {
            Color rock = Palette.Hex("#5d646e");
            Color rockLight = Palette.Hex("#6e7681");
            Color snow = Palette.Hex("#dfe7ee");
            for (int i = 0; i < 32; i++)
            {
                float x = _worldXMin + 3f + i * 6.25f;
                Vector2 p = ToMap(x, _layout.MinZ - 5.6f);
                Peak(this, p + new Vector2(0, (i % 2 == 0) ? -2f : 2f), 8.5f, 12f, i % 2 == 0 ? rock : rockLight, snow);
            }
            for (int i = 0; i < 26; i++)
            {
                float z = _layout.MinZ - 6f + i * 5.2f;
                if (z > _layout.MaxZ) break;
                Peak(this, ToMap(_layout.MinX - 5.6f, z), 8f, 11.5f, i % 2 == 0 ? rock : rockLight, snow);
                Peak(this, ToMap(_layout.MaxX + 5.6f, z), 8f, 11.5f, i % 2 == 0 ? rockLight : rock, snow);
            }
            for (int i = 0; i < 20; i++)
            {
                float x = _layout.MinX + 4f + i * 8.0f;
                Vector2 p = ToMap(x, _layout.MaxZ + 7.5f);
                Peak(this, p + new Vector2(0, (i % 2 == 0) ? 2f : -2f), 8f, 11f, i % 2 == 0 ? rock : rockLight, snow);
            }
        }
        else if (_layout.RegionId == "underground")
        {
            Label(font, new Vector2(MapX0, MapY0 + MapH - 9f), "Г Л У Б И Н Ы", 10, new Color(0.6f, 0.72f, 0.9f, 0.55f), HorizontalAlignment.Center, MapW);
        }
    }

    /// <summary>Маркеры опасных зон: зелёные круги-топи с пузырями и оранжевые значки обвалов.</summary>
    private void DrawHazardMarkers()
    {
        _hazardMarkers.Clear();
        RegionHazardDef[] hazards = _layout.Hazards;
        if (hazards == null) return;
        float pxPerMeter = MapW / (_worldXMax - _worldXMin);
        foreach (RegionHazardDef h in hazards)
        {
            if (h == null) continue;
            Vector2 p = ToMap(h.X, h.Z);
            float r = Mathf.Clamp(h.Radius * pxPerMeter, 7f, 18f);
            if (h.Kind == RegionHazardKind.PoisonBog)
            {
                Color fill = new(0.24f, 0.40f, 0.22f, 0.30f);
                Color edge = new(0.50f, 0.74f, 0.38f, 0.70f);
                DrawCircle(p, r, fill);
                DrawArc(p, r, 0f, Mathf.Tau, 22, edge, 1.2f, true);
                DrawCircle(p + new Vector2(-r * 0.28f, r * 0.12f), 1.6f, edge);
                DrawCircle(p + new Vector2(r * 0.22f, -r * 0.24f), 1.3f, edge);
                DrawCircle(p + new Vector2(r * 0.05f, r * 0.34f), 1.1f, edge);
                _hazardMarkers.Add((p, r, h));
            }
            else if (h.Kind == RegionHazardKind.Rockfall)
            {
                Color fill = new(0.72f, 0.42f, 0.20f, 0.14f);
                Color edge = new(0.95f, 0.62f, 0.36f, 0.80f);
                DrawCircle(p, r, fill);
                DrawArc(p, r, 0f, Mathf.Tau, 20, new Color(edge.R, edge.G, edge.B, 0.48f), 1.1f, true);
                Vector2[] tri = { p + new Vector2(0f, -6.2f), p + new Vector2(5.6f, 4.2f), p + new Vector2(-5.6f, 4.2f) };
                DrawColoredPolygon(tri, edge);
                DrawPolyline(new[] { tri[0], tri[1], tri[2], tri[0] }, Palette.Hex("#2a1a10"), 1.2f, true);
                DrawLine(p + new Vector2(0f, -2.2f), p + new Vector2(0f, 1.3f), Palette.Hex("#2a1a10"), 1.5f, true);
                DrawCircle(p + new Vector2(0f, 2.7f), 0.9f, Palette.Hex("#2a1a10"));
                _hazardMarkers.Add((p, r, h));
            }
        }
    }

    /// <summary>Метка цитадели полководца (корона) с подписью; при зачистке — приглушённая и с крестом.</summary>
    private void DrawCitadelMarkers(Font font)
    {
        _citadelMarker = new Vector2(-9999f, -9999f);
        _citadelCleared = false;
        CampDef cit = _layout.Citadel;
        if (cit == null) return;
        _citadelCleared = _game.Enemies.Count > 0 && !_game.Enemies.Any(e => e != null && e.IsAlive && e.CampId == cit.Id);
        WarlordDef wdef = WarlordDefs.ForRegion(_layout.RegionId);
        Color col = _citadelCleared ? Palette.Hex("#8a919d") : Palette.Hex("#ffd98a");
        Vector2 cp = ToMap(cit.X, cit.Z);
        _citadelMarker = cp;
        DrawCircle(cp, 11.5f, new Color(0.04f, 0.05f, 0.06f, 0.92f));
        DrawArc(cp, 11.5f, 0f, Mathf.Tau, 26, col, 2f, true);
        Vector2[] crown =
        {
            cp + new Vector2(-7.5f, 4.5f), cp + new Vector2(-8.5f, -5f), cp + new Vector2(-3.6f, -1.2f),
            cp + new Vector2(0f, -8.5f), cp + new Vector2(3.6f, -1.2f), cp + new Vector2(8.5f, -5f), cp + new Vector2(7.5f, 4.5f),
        };
        DrawColoredPolygon(crown, col);
        DrawPolyline(new[] { crown[0], crown[1], crown[2], crown[3], crown[4], crown[5], crown[6], crown[0] }, Palette.Hex("#2a2010"), 1.3f, true);
        DrawCircle(cp + new Vector2(0f, 0.5f), 1.7f, Palette.Hex("#2a2010"));
        if (_citadelCleared)
        {
            DrawLine(cp + new Vector2(-5f, -6f), cp + new Vector2(5f, 5f), Palette.Hex("#2a2010"), 1.8f, true);
            DrawLine(cp + new Vector2(5f, -6f), cp + new Vector2(-5f, 5f), Palette.Hex("#2a2010"), 1.8f, true);
        }
        string label = _citadelCleared ? "Цитадель взята" : _game.AssaultArmed ? "Цитадель: штурм готов" : $"Цитадель: {wdef.TitleRu}";
        Color lc = col.Lerp(Colors.White, 0.2f);
        if (cit.X > 15f)
            Label(font, new Vector2(cp.X - 20f - 170f, cp.Y + 4f), label, 12, lc, HorizontalAlignment.Right, 170f);
        else
            Label(font, new Vector2(cp.X + 20f, cp.Y + 4f), label, 12, lc);
    }

    /// <summary>Три вторичные точки региона: испытание (ромб), алтарь (круг) и тайник (сундук).</summary>
    private void DrawSecondaryMarkers(Font font)
    {
        _pointMarkers.Clear();
        if (_layout.SecondaryPoints == null) return;
        foreach (SecondaryPointDef sp in _layout.SecondaryPoints)
        {
            Vector2 p = ToMap(sp.X, sp.Z);
            Color col = SecondaryColor(sp.Kind);
            DrawCircle(p, 8f, new Color(0.04f, 0.05f, 0.06f, 0.9f));
            switch (sp.Kind)
            {
                case SecondaryKind.Trial:
                    DrawDiamond(p, 6f, col, Palette.Hex("#1a1210"), 1.3f);
                    break;
                case SecondaryKind.Altar:
                    DrawArc(p, 6f, 0f, Mathf.Tau, 18, col, 2f, true);
                    DrawCircle(p, 2.4f, col);
                    break;
                default:
                    DrawRect(new Rect2(p.X - 5f, p.Y - 4f, 10f, 8f), col);
                    DrawRect(new Rect2(p.X - 5f, p.Y - 4f, 10f, 8f), Palette.Hex("#1a1208"), false, 1.2f);
                    DrawLine(p + new Vector2(-5f, -1f), p + new Vector2(5f, -1f), Palette.Hex("#1a1208"), 1.2f);
                    break;
            }
            string lab = Fit(font, sp.NameRu, 130f, 10);
            Color lc = col.Lerp(Colors.White, 0.35f);
            lc = new Color(lc.R, lc.G, lc.B, 0.88f);
            if (sp.X > 15f)
                Label(font, new Vector2(p.X - 12f - 130f, p.Y + 4f), lab, 10, lc, HorizontalAlignment.Right, 130f);
            else
                Label(font, new Vector2(p.X + 12f, p.Y + 4f), lab, 10, lc);
            _pointMarkers.Add((p, sp));
        }
    }

    /// <summary>Метки сюжетных точек региона: родовой камень, грамоты/печати, подношения; текущая цель подсвечена.</summary>
    private void DrawStoryMarkers(Font font)
    {
        _storyMarkers.Clear();
        if (_layout.StoryPoints == null || _layout.StoryPoints.Length == 0) return;
        StoryState st = _game.Story;
        StoryStageDef cur = StoryDefs.CurrentStage(st);
        foreach (StoryPointDef sp in _layout.StoryPoints)
        {
            Vector2 p = ToMap(sp.X, sp.Z);
            bool read = st != null && st.HasFlag(StoryRules.PointFlag(sp.Id));
            bool hasChoice = StoryDefs.Choice(sp.ChoiceId) != null;
            bool chosen = hasChoice && st != null && st.HasChoice(sp.ChoiceId);
            bool done = read && (!hasChoice || chosen);
            bool active = cur != null && cur.Trigger == StoryTriggerKind.PointRead && cur.Target == sp.Id;
            Color baseCol = sp.Kind switch
            {
                StoryPointKind.Waystone => Palette.Hex("#8fe0c8"),
                StoryPointKind.Offering => Palette.Hex("#e6b86a"),
                _ => Palette.Hex("#e2c98a"),
            };
            Color col = active ? Palette.Hex("#ffd98a") : done ? Palette.Hex("#77839a") : baseCol;
            float pulse = 0.5f + 0.5f * Mathf.Sin(_game.PlayTime * 3.2f);
            if (active)
            {
                DrawCircle(p, 15f, new Color(1f, 0.85f, 0.55f, 0.10f + 0.08f * pulse));
                DrawArc(p, 15f + pulse * 2f, 0f, Mathf.Tau, 26, new Color(1f, 0.85f, 0.55f, 0.75f), 1.8f, true);
            }
            DrawCircle(p, 9.5f, new Color(0.04f, 0.05f, 0.06f, 0.92f));
            DrawArc(p, 9.5f, 0f, Mathf.Tau, 22, col, done && !active ? 1.2f : 1.8f, true);
            switch (sp.Kind)
            {
                case StoryPointKind.Waystone:
                    DrawColoredPolygon(new[] { p + new Vector2(-3.6f, 5.2f), p + new Vector2(-2.6f, -5.6f), p + new Vector2(2.6f, -5.6f), p + new Vector2(3.6f, 5.2f) }, col);
                    DrawLine(p + new Vector2(0f, -3.2f), p + new Vector2(0f, 2.6f), Palette.Hex("#1a2224"), 1.3f, true);
                    break;
                case StoryPointKind.Offering:
                    DrawArc(p + new Vector2(0f, 0.6f), 5.2f, 0.15f, Mathf.Pi - 0.15f, 12, col, 2f, true);
                    DrawCircle(p + new Vector2(0f, -2.4f), 1.9f, col);
                    break;
                default:
                    DrawRect(new Rect2(p.X - 5.2f, p.Y - 6.2f, 10.4f, 12.4f), col);
                    DrawRect(new Rect2(p.X - 5.2f, p.Y - 6.2f, 10.4f, 12.4f), Palette.Hex("#1a1810"), false, 1.1f);
                    DrawLine(p + new Vector2(-3.2f, -2.4f), p + new Vector2(3.2f, -2.4f), Palette.Hex("#1a1810"), 1.1f);
                    DrawLine(p + new Vector2(-3.2f, -0.2f), p + new Vector2(1.6f, -0.2f), Palette.Hex("#1a1810"), 1.1f);
                    DrawCircle(p + new Vector2(1.6f, 3.4f), 1.7f, Palette.Hex("#a83232"));
                    break;
            }
            string lab = active ? $"{sp.NameRu} · цель" : sp.NameRu;
            Color lc = col.Lerp(Colors.White, active ? 0.3f : 0.2f);
            lc = new Color(lc.R, lc.G, lc.B, done && !active ? 0.7f : 0.95f);
            const float lw = 150f;
            if (sp.X > 15f)
                Label(font, new Vector2(p.X - 13f - lw, p.Y + 4f), Fit(font, lab, lw, 10), 10, lc, HorizontalAlignment.Right, lw);
            else
                Label(font, new Vector2(p.X + 13f, p.Y + 4f), Fit(font, lab, lw, 10), 10, lc);
            _storyMarkers.Add((p, sp));
        }
    }

    /// <summary>Метки держателей лагерей и известных активных событий Nemesis (с подписями, без наведения).</summary>
    private void DrawNemesisMarkers(Font font)
    {
        NemesisWorld world = _game.Nemesis;
        if (world == null) return;

        // Держатели лагерей: золотой ромб с засечками ранга.
        foreach (CampDef camp in _layout.Camps)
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
            CampDef evCamp = ev.CampId.Length > 0 ? _layout.GetCamp(ev.CampId) : null;
            float ex, ez;
            if (evCamp != null)
            {
                ex = evCamp.X;
                ez = evCamp.Z;
            }
            else if (!world.TryEventPoint(ev, out ex, out ez))
            {
                continue;
            }
            Color col = EventColor(ev.Type);
            Vector2 mp = ToMap(ex, ez);
            bool battle = world.IsBattleEvent(ev.Type);
            if (evCamp != null)
            {
                DrawArc(mp, 13.5f, 0f, Mathf.Tau, 30, col, 2.6f, true);
                if (battle) DrawArc(mp, 17.5f, 0f, Mathf.Tau, 30, new Color(col.R, col.G, col.B, 0.55f), 2f, true);
                string text = $"{ev.ShortRu} · {ev.DaysLeft(world.Day)} дн.";
                bool labelLeft = evCamp.X > 15f;
                if (labelLeft) Label(font, new Vector2(mp.X - 18f - 170f, mp.Y + 21f), text, 11, col.Lerp(Colors.White, 0.15f), HorizontalAlignment.Right, 170f);
                else Label(font, new Vector2(mp.X + 20f, mp.Y + 21f), text, 11, col.Lerp(Colors.White, 0.15f));
                _eventMarkers.Add((mp, ev));
            }
            else
            {
                if (battle) DrawArc(mp, 13f, 0f, Mathf.Tau, 24, col, 2f, true);
                DrawCircle(mp, 11f, new Color(col.R, col.G, col.B, 0.2f));
                DrawDiamond(mp, 8f, col, Palette.Hex("#141018"), 1.6f);
                string l1 = EventPlaceName(world, ev);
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

    /// <summary>Название места события с учётом лагерей всех регионов (NemesisDefs знает только лес).</summary>
    private string EventPlaceName(NemesisWorld world, NemesisEventState ev)
    {
        if (ev == null) return "";
        if (!string.IsNullOrEmpty(ev.CampId))
        {
            CampDef camp = _layout?.GetCamp(ev.CampId);
            if (camp != null) return camp.Name;
        }
        return world != null ? world.EventPlaceName(ev) : "";
    }

    /// <summary>Постоянная панель активных событий справа от карты.</summary>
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
        string header = _layout.RegionId == "forest"
            ? "СОБЫТИЯ В ЛЕСУ"
            : Fit(font, $"СОБЫТИЯ: {_layout.NameRu.ToUpperInvariant()}", pw - 28f, 14);
        Label(font, new Vector2(px + 14f, py + 24f), header, 14, Palette.Hex("#e9dfc8"));
        DrawLine(new Vector2(px + 14f, py + 32f), new Vector2(px + 140f, py + 32f), new Color(0.6f, 0.52f, 0.36f, 0.5f), 1.2f);
        float y = py + 54f;
        if (events.Count == 0)
        {
            string empty = _layout.RegionId == "forest" ? "В лесу тихо." : "В краю тихо.";
            Label(font, new Vector2(px + 14f, y), empty, 12, Palette.Hex("#7f8a9f"));
            return;
        }
        foreach (NemesisEventState ev in events)
        {
            if (y + 32f > py + MapH - 4f) break;
            Color col = EventColor(ev.Type);
            DrawDiamond(new Vector2(px + 20f, y - 4f), 5f, col, Palette.Hex("#141018"), 1.2f);
            Label(font, new Vector2(px + 32f, y), ev.ShortRu, 13, col.Lerp(Colors.White, 0.2f));
            string place = EventPlaceName(world, ev);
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
        SecondaryPointDef ptHit = null;
        StoryPointDef storyHit = null;
        RegionHazardDef hazHit = null;
        bool citadelHit = false;
        Vector2 anchor = Vector2.Zero;
        NemesisWorld world = _game.Nemesis;
        foreach (var (mpos, capState) in _captainMarkers)
        {
            if (mpos.DistanceTo(mouse) <= 12f) { cap = capState; anchor = mpos; break; }
        }
        if (cap == null && world != null)
        {
            foreach (CampDef camp in _layout.Camps)
            {
                CaptainState holderAt = world.HolderOf(camp.Id);
                if (holderAt == null) continue;
                Vector2 cp = ToMap(camp.X, camp.Z);
                if (cp.DistanceTo(mouse) <= 14f) { cap = holderAt; anchor = cp; break; }
            }
        }
        if (cap == null)
        {
            foreach (var (mpos, pt) in _pointMarkers)
            {
                if (mpos.DistanceTo(mouse) <= 12f) { ptHit = pt; anchor = mpos; break; }
            }
        }
        if (cap == null && ptHit == null)
        {
            foreach (var (mpos, st) in _storyMarkers)
            {
                if (mpos.DistanceTo(mouse) <= 13f) { storyHit = st; anchor = mpos; break; }
            }
        }
        if (cap == null && ptHit == null && storyHit == null && _layout.Citadel != null && _citadelMarker.X > -9000f && _citadelMarker.DistanceTo(mouse) <= 14f)
        {
            citadelHit = true;
            anchor = _citadelMarker;
        }
        if (cap == null && ptHit == null && storyHit == null && !citadelHit)
        {
            foreach (var (mpos, ev) in _eventMarkers)
            {
                if (mpos.DistanceTo(mouse) <= 13f) { evHit = ev; anchor = mpos; break; }
            }
        }
        if (cap == null && ptHit == null && storyHit == null && !citadelHit && evHit == null)
        {
            foreach (var (hpos, hr, hdef) in _hazardMarkers)
            {
                if (hpos.DistanceTo(mouse) <= Mathf.Max(hr, 9f)) { hazHit = hdef; anchor = hpos; break; }
            }
        }
        if (cap == null && evHit == null && ptHit == null && storyHit == null && !citadelHit && hazHit == null) return;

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
                ? $"{evNow.ShortRu} — {evNow.DaysLeft(world.Day)} дн. ({EventPlaceName(world, evNow)})"
                : $"{NemesisDefs.Agenda(cap.Agenda).NameRu} — через {Mathf.Max(1, cap.AgendaDaysLeft)} дн.";
            lines.Add(("Затея: " + goal, Palette.Hex("#f0c070"), 11));
            lines.Add(($"Свита {CaptainRules.RetinueCount(cap)} · защита +{cap.BonusArmor * 8}%" + (cap.ScarLevel > 0 ? $" · шрамы {cap.ScarLevel}" : ""), Palette.Hex("#9aa6bb"), 10));
        }
        else if (ptHit != null)
        {
            title = ptHit.NameRu;
            accent = SecondaryColor(ptHit.Kind);
            string kindRu = ptHit.Kind switch
            {
                SecondaryKind.Trial => "Испытание",
                SecondaryKind.Altar => "Алтарь",
                _ => "Тайник",
            };
            lines.Add(($"{kindRu} · {_layout.NameRu}", Palette.Hex("#a7b0c2"), 11));
            lines.Add((ptHit.DescriptionRu, Palette.Hex("#dfe5ee"), 11));
            lines.Add((ptHit.Kind switch
            {
                SecondaryKind.Trial => "Стражи пробуждаются при взаимодействии (F).",
                SecondaryKind.Altar => $"Постоянный дар: +1 {StatInfo.RuName(_layout.AltarStat)}.",
                _ => "Схрон с припасами края.",
            }, Palette.Hex("#9aa6bb"), 10));
        }
        else if (storyHit != null)
        {
            StoryState st = _game.Story;
            StoryStageDef cur = StoryDefs.CurrentStage(st);
            bool read = st != null && st.HasFlag(StoryRules.PointFlag(storyHit.Id));
            StoryChoiceDef choice = StoryDefs.Choice(storyHit.ChoiceId);
            bool chosen = choice != null && st != null && st.HasChoice(choice.Id);
            bool done = read && (choice == null || chosen);
            bool active = cur != null && cur.Trigger == StoryTriggerKind.PointRead && cur.Target == storyHit.Id;
            title = storyHit.NameRu;
            accent = active ? Palette.Hex("#ffd98a") : done ? Palette.Hex("#8d97aa") : storyHit.Kind switch
            {
                StoryPointKind.Waystone => Palette.Hex("#8fe0c8"),
                StoryPointKind.Offering => Palette.Hex("#e6b86a"),
                _ => Palette.Hex("#e2c98a"),
            };
            string kindRu = storyHit.Kind switch
            {
                StoryPointKind.Waystone => "Древний камень",
                StoryPointKind.Offering => "Подношение",
                _ => "Грамота и печать",
            };
            lines.Add(($"{kindRu} · {_layout.NameRu}", Palette.Hex("#a7b0c2"), 11));
            lines.Add((storyHit.DescriptionRu, Palette.Hex("#dfe5ee"), 11));
            string status;
            if (active) status = "Текущая цель летописи: осмотреть (F).";
            else if (read && choice != null && !chosen) status = "Решение ещё не принято (F).";
            else if (done) status = "Уже осмотрено.";
            else status = "Сюжетная точка края: можно осмотреть по пути (F).";
            lines.Add((status, active ? Palette.Hex("#f0c070") : Palette.Hex("#9aa6bb"), 10));
        }
        else if (citadelHit)
        {
            WarlordDef wdef = WarlordDefs.ForRegion(_layout.RegionId);
            title = $"Цитадель: {wdef.TitleRu}";
            accent = _citadelCleared ? Palette.Hex("#a7b0c2") : Palette.Hex("#ffd98a");
            lines.Add(($"Полководец: {wdef.FirstName} {wdef.Epithet} ({NemesisDefs.Captain(wdef.Archetype).NameRu})", Palette.Hex("#dfe5ee"), 11));
            lines.Add((_citadelCleared ? "Полководец повержен, цитадель пуста." : _game.AssaultArmed ? "Штурм подготовлен: начните его у «шва» на воротах (F)." : "Цитадель запечатана «швом». Активируйте «Штурм цитадели» в пещере.",
                _citadelCleared ? Palette.Hex("#8fd88f") : Palette.Hex("#f0c070"), 11));
            lines.Add(("В штурме: полководец, капитаны лагерей и орда; выход из арены запирает «шов».", Palette.Hex("#cfd6e2"), 10));
            lines.Add(($"Край: {_layout.NameRu}", Palette.Hex("#9aa6bb"), 10));
        }
        else if (hazHit != null)
        {
            bool bog = hazHit.Kind == RegionHazardKind.PoisonBog;
            title = bog ? $"Топь: {hazHit.NameRu}" : $"Обвал: {hazHit.NameRu}";
            accent = bog ? Palette.Hex("#8fd86a") : Palette.Hex("#ffb27a");
            lines.Add((bog ? "Ядовитая топь" : "Зона обвала", Palette.Hex("#a7b0c2"), 11));
            lines.Add((bog ? "Замедляет и отравляет всех, кто входит в зону." : "После телеграфа с потолка падают камни: урон и оглушение.", Palette.Hex("#dfe5ee"), 11));
            lines.Add(($"Радиус: {hazHit.Radius:0.#} м", Palette.Hex("#9aa6bb"), 10));
        }
        else
        {
            title = evHit.ShortRu;
            accent = EventColor(evHit.Type);
            lines.Add((EventPlaceName(world, evHit), Palette.Hex("#a7b0c2"), 11));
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
