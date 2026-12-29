using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>Визуальный стиль лагеря-крепости (геометрия и коллизии у всех стилей одинаковые).</summary>
public enum CampStyleKind
{
    Forest,
    Swamp,
    Highlands,
    Underground,
}

/// <summary>
/// Палитра лагеря-крепости. Поля повторяют старую палитру ForestWorld, чтобы лесные крепости
/// выглядели и сталкивались в точности как раньше, а новые края отличались только цветами и светом.
/// </summary>
public sealed class CampStyle
{
    public CampStyleKind Kind;

    public Color EarthOuter;
    public Color EarthInner;

    public Color WoodDark;
    public Color WoodBase;
    public Color PlankA;
    public Color PlankB;
    public Color RailTop;
    public Color RailMid;

    public Color TentMain;
    public Color TentSmallA;
    public Color TentSmallB;
    public Color TentDoor;
    public Color TentPole;
    public Color TentTrim;
    public Color TentPennant;
    public Color TentGuy;

    public Color FlagCloth;
    public Color FlagEmblem;
    public Color BannerPole;
    public Color WatchFlag;

    public Color PalisadePost;
    public Color PalisadeCap;
    public Color GatePost;
    public Color GateCap;
    public Color GateRoof;
    public Color GateBeam;
    public Color GateCloth;
    public Color GateEmblem;
    public Color LanternGlow;
    public Color GateLightColor;
    public Color CitadelLightColor;

    public Color FireStone;
    public Color FireLog;
    public Color FireOuter;
    public Color FireInner;
    public Color FireLight;

    public Color CanopyRoof;
    public Color CanopyTable;
    public Color CanopyWood;
    public Color CanopyPot;
    public Color CanopySack;

    public Color WatchWood;
    public Color WatchPost;
    public Color WatchRoof;
    public Color WatchLadder;

    public Color CartWood;
    public Color CartPlank;
    public Color CartWheel;
    public Color CartShaft;
    public Color CartCargo;

    public Color RackWood;
    public Color Blade;

    public Color SupplyA;
    public Color SupplyB;
    public Color SupplyC;
    public Color BarrelA;
    public Color BarrelB;

    public Color WoodpileA;
    public Color WoodpileB;

    public Color StoneAccent;
    public Color CrystalColor;

    public static CampStyle For(CampStyleKind kind, bool isCitadel)
    {
        CampStyle s = kind switch
        {
            CampStyleKind.Swamp => SwampStyle(),
            CampStyleKind.Highlands => HighlandsStyle(),
            CampStyleKind.Underground => UndergroundStyle(),
            _ => ForestStyle(),
        };
        if (isCitadel) s.ApplyCitadel();
        return s;
    }

    private static CampStyle ForestStyle()
    {
        return new CampStyle
        {
            Kind = CampStyleKind.Forest,
            EarthOuter = Palette.Hex("#7e6e52"),
            EarthInner = Palette.Hex("#87765a"),
            WoodDark = Palette.Hex("#5c4330"),
            WoodBase = Palette.Hex("#6b4f36"),
            PlankA = Palette.Hex("#9b7a52"),
            PlankB = Palette.Hex("#8f6f49"),
            RailTop = Palette.Hex("#7a5c3e"),
            RailMid = Palette.Hex("#6b4f36"),
            TentMain = Palette.Hex("#b7a37e"),
            TentSmallA = Palette.Hex("#a8946f"),
            TentSmallB = Palette.Hex("#c0ad86"),
            TentDoor = Palette.Hex("#4f4334"),
            TentPole = Palette.Hex("#5a4029"),
            TentTrim = Palette.Hex("#e0c060"),
            TentPennant = Palette.Hex("#a43c3c"),
            TentGuy = Palette.Hex("#6b5a44"),
            FlagCloth = Palette.Hex("#a43c3c"),
            FlagEmblem = Palette.Hex("#e0c060"),
            BannerPole = Palette.Hex("#5a4029"),
            WatchFlag = Palette.Hex("#a43c3c"),
            PalisadePost = Palette.Hex("#6b4f36"),
            PalisadeCap = Palette.Hex("#7c5d41"),
            GatePost = Palette.Hex("#5c4330"),
            GateCap = Palette.Hex("#7c5d41"),
            GateRoof = Palette.Hex("#4f3a29"),
            GateBeam = Palette.Hex("#6b4f36"),
            GateCloth = Palette.Hex("#a43c3c"),
            GateEmblem = Palette.Hex("#e0c060"),
            LanternGlow = Palette.Hex("#ffd88a"),
            GateLightColor = Palette.Hex("#ffb060"),
            CitadelLightColor = Palette.Hex("#ffe0a0"),
            FireStone = Palette.Hex("#6f6a63"),
            FireLog = Palette.Hex("#5a4029"),
            FireOuter = Palette.Hex("#ff8a2f"),
            FireInner = Palette.Hex("#ffd35a"),
            FireLight = Palette.Hex("#ff9a4a"),
            CanopyRoof = Palette.Hex("#7a5c40"),
            CanopyTable = Palette.Hex("#8a6a45"),
            CanopyWood = Palette.Hex("#6b4f36"),
            CanopyPot = Palette.Hex("#3c3f45"),
            CanopySack = Palette.Hex("#6a5a44"),
            WatchWood = Palette.Hex("#8a6a45"),
            WatchPost = Palette.Hex("#6b4f36"),
            WatchRoof = Palette.Hex("#6b4f36"),
            WatchLadder = Palette.Hex("#7a5c40"),
            CartWood = Palette.Hex("#8a6a45"),
            CartPlank = Palette.Hex("#9b7a52"),
            CartWheel = Palette.Hex("#5a4029"),
            CartShaft = Palette.Hex("#6b4f36"),
            CartCargo = Palette.Hex("#b7a37e"),
            RackWood = Palette.Hex("#5a4029"),
            Blade = Palette.Hex("#cfd6de"),
            SupplyA = Palette.Hex("#8a6a45"),
            SupplyB = Palette.Hex("#9b7a52"),
            SupplyC = Palette.Hex("#a98960"),
            BarrelA = Palette.Hex("#7a5f42"),
            BarrelB = Palette.Hex("#6d553c"),
            WoodpileA = Palette.Hex("#6b4f36"),
            WoodpileB = Palette.Hex("#7a5c3e"),
            StoneAccent = Palette.Hex("#6f757e"),
            CrystalColor = Palette.Hex("#8fe0c8"),
        };
    }

    private static CampStyle SwampStyle()
    {
        return new CampStyle
        {
            Kind = CampStyleKind.Swamp,
            EarthOuter = Palette.Hex("#4a4a36"),
            EarthInner = Palette.Hex("#55553e"),
            WoodDark = Palette.Hex("#2f2b22"),
            WoodBase = Palette.Hex("#3a3428"),
            PlankA = Palette.Hex("#56513c"),
            PlankB = Palette.Hex("#4a4636"),
            RailTop = Palette.Hex("#3e3a2c"),
            RailMid = Palette.Hex("#343126"),
            TentMain = Palette.Hex("#6d7358"),
            TentSmallA = Palette.Hex("#5f684f"),
            TentSmallB = Palette.Hex("#757c60"),
            TentDoor = Palette.Hex("#2c2c22"),
            TentPole = Palette.Hex("#3a3026"),
            TentTrim = Palette.Hex("#b9c47a"),
            TentPennant = Palette.Hex("#6e8a4e"),
            TentGuy = Palette.Hex("#4a4434"),
            FlagCloth = Palette.Hex("#4f7a55"),
            FlagEmblem = Palette.Hex("#c8d48a"),
            BannerPole = Palette.Hex("#3a3026"),
            WatchFlag = Palette.Hex("#6e8a4e"),
            PalisadePost = Palette.Hex("#3d3c2c"),
            PalisadeCap = Palette.Hex("#4f5639"),
            GatePost = Palette.Hex("#2c2a20"),
            GateCap = Palette.Hex("#4a4f36"),
            GateRoof = Palette.Hex("#243024"),
            GateBeam = Palette.Hex("#3a372a"),
            GateCloth = Palette.Hex("#4f7a55"),
            GateEmblem = Palette.Hex("#c8d48a"),
            LanternGlow = Palette.Hex("#b6f0a0"),
            GateLightColor = Palette.Hex("#9fd89a"),
            CitadelLightColor = Palette.Hex("#c8f0a8"),
            FireStone = Palette.Hex("#4f544a"),
            FireLog = Palette.Hex("#2f2b22"),
            FireOuter = Palette.Hex("#8fd86a"),
            FireInner = Palette.Hex("#d8ffa0"),
            FireLight = Palette.Hex("#a8e88a"),
            CanopyRoof = Palette.Hex("#3d4632"),
            CanopyTable = Palette.Hex("#4a4a36"),
            CanopyWood = Palette.Hex("#2f2b22"),
            CanopyPot = Palette.Hex("#2a2e2c"),
            CanopySack = Palette.Hex("#3f3b30"),
            WatchWood = Palette.Hex("#4a4636"),
            WatchPost = Palette.Hex("#2f2b22"),
            WatchRoof = Palette.Hex("#2b3326"),
            WatchLadder = Palette.Hex("#3e3a2c"),
            CartWood = Palette.Hex("#4a4636"),
            CartPlank = Palette.Hex("#56513c"),
            CartWheel = Palette.Hex("#2f2b22"),
            CartShaft = Palette.Hex("#343126"),
            CartCargo = Palette.Hex("#6d7358"),
            RackWood = Palette.Hex("#2f2b22"),
            Blade = Palette.Hex("#b8c8c0"),
            SupplyA = Palette.Hex("#4a4636"),
            SupplyB = Palette.Hex("#56513c"),
            SupplyC = Palette.Hex("#5f5a42"),
            BarrelA = Palette.Hex("#3f3b30"),
            BarrelB = Palette.Hex("#35322a"),
            WoodpileA = Palette.Hex("#343024"),
            WoodpileB = Palette.Hex("#3e3a2c"),
            StoneAccent = Palette.Hex("#4a5548"),
            CrystalColor = Palette.Hex("#9fd89a"),
        };
    }

    private static CampStyle HighlandsStyle()
    {
        return new CampStyle
        {
            Kind = CampStyleKind.Highlands,
            EarthOuter = Palette.Hex("#6e6c64"),
            EarthInner = Palette.Hex("#7a7870"),
            WoodDark = Palette.Hex("#5c5650"),
            WoodBase = Palette.Hex("#6a6052"),
            PlankA = Palette.Hex("#8f8168"),
            PlankB = Palette.Hex("#7e725c"),
            RailTop = Palette.Hex("#6e6450"),
            RailMid = Palette.Hex("#5c5648"),
            TentMain = Palette.Hex("#8f9aa8"),
            TentSmallA = Palette.Hex("#7f8a99"),
            TentSmallB = Palette.Hex("#a3adba"),
            TentDoor = Palette.Hex("#3f4650"),
            TentPole = Palette.Hex("#4e4a42"),
            TentTrim = Palette.Hex("#9fc8ff"),
            TentPennant = Palette.Hex("#3a6ea8"),
            TentGuy = Palette.Hex("#6a665e"),
            FlagCloth = Palette.Hex("#3a6ea8"),
            FlagEmblem = Palette.Hex("#d6e4f4"),
            BannerPole = Palette.Hex("#4e4a42"),
            WatchFlag = Palette.Hex("#3a6ea8"),
            PalisadePost = Palette.Hex("#70767e"),
            PalisadeCap = Palette.Hex("#9098a1"),
            GatePost = Palette.Hex("#5a6068"),
            GateCap = Palette.Hex("#858d96"),
            GateRoof = Palette.Hex("#474d56"),
            GateBeam = Palette.Hex("#6a7078"),
            GateCloth = Palette.Hex("#3a6ea8"),
            GateEmblem = Palette.Hex("#d6e4f4"),
            LanternGlow = Palette.Hex("#cfe6ff"),
            GateLightColor = Palette.Hex("#9fc8ff"),
            CitadelLightColor = Palette.Hex("#d0e4ff"),
            FireStone = Palette.Hex("#6f7278"),
            FireLog = Palette.Hex("#4a4038"),
            FireOuter = Palette.Hex("#ffb04a"),
            FireInner = Palette.Hex("#ffe08a"),
            FireLight = Palette.Hex("#ffd08a"),
            CanopyRoof = Palette.Hex("#6a6052"),
            CanopyTable = Palette.Hex("#7e725c"),
            CanopyWood = Palette.Hex("#565b63"),
            CanopyPot = Palette.Hex("#3a3f47"),
            CanopySack = Palette.Hex("#5a5448"),
            WatchWood = Palette.Hex("#7e725c"),
            WatchPost = Palette.Hex("#565b63"),
            WatchRoof = Palette.Hex("#4a5058"),
            WatchLadder = Palette.Hex("#6a6052"),
            CartWood = Palette.Hex("#7e725c"),
            CartPlank = Palette.Hex("#8f8168"),
            CartWheel = Palette.Hex("#4e483e"),
            CartShaft = Palette.Hex("#5c5648"),
            CartCargo = Palette.Hex("#8f9aa8"),
            RackWood = Palette.Hex("#4e4a42"),
            Blade = Palette.Hex("#d8e0e8"),
            SupplyA = Palette.Hex("#6a6052"),
            SupplyB = Palette.Hex("#7e725c"),
            SupplyC = Palette.Hex("#8f8168"),
            BarrelA = Palette.Hex("#5a5448"),
            BarrelB = Palette.Hex("#4c473e"),
            WoodpileA = Palette.Hex("#5c5648"),
            WoodpileB = Palette.Hex("#6a6052"),
            StoneAccent = Palette.Hex("#8a9099"),
            CrystalColor = Palette.Hex("#9fc8ff"),
        };
    }

    private static CampStyle UndergroundStyle()
    {
        return new CampStyle
        {
            Kind = CampStyleKind.Underground,
            EarthOuter = Palette.Hex("#3a3d45"),
            EarthInner = Palette.Hex("#454852"),
            WoodDark = Palette.Hex("#272a31"),
            WoodBase = Palette.Hex("#30333b"),
            PlankA = Palette.Hex("#4a4e58"),
            PlankB = Palette.Hex("#3f434c"),
            RailTop = Palette.Hex("#363a42"),
            RailMid = Palette.Hex("#30333b"),
            TentMain = Palette.Hex("#5a5f6e"),
            TentSmallA = Palette.Hex("#4e5361"),
            TentSmallB = Palette.Hex("#666b7a"),
            TentDoor = Palette.Hex("#22252c"),
            TentPole = Palette.Hex("#343744"),
            TentTrim = Palette.Hex("#a98cff"),
            TentPennant = Palette.Hex("#7b63c9"),
            TentGuy = Palette.Hex("#454956"),
            FlagCloth = Palette.Hex("#7b63c9"),
            FlagEmblem = Palette.Hex("#d8ccff"),
            BannerPole = Palette.Hex("#343744"),
            WatchFlag = Palette.Hex("#7b63c9"),
            PalisadePost = Palette.Hex("#3f434d"),
            PalisadeCap = Palette.Hex("#565b66"),
            GatePost = Palette.Hex("#2e323b"),
            GateCap = Palette.Hex("#545a66"),
            GateRoof = Palette.Hex("#24262d"),
            GateBeam = Palette.Hex("#3b3f49"),
            GateCloth = Palette.Hex("#7b63c9"),
            GateEmblem = Palette.Hex("#d8ccff"),
            LanternGlow = Palette.Hex("#b6d4ff"),
            GateLightColor = Palette.Hex("#8fb7ff"),
            CitadelLightColor = Palette.Hex("#c0b0ff"),
            FireStone = Palette.Hex("#4a4e56"),
            FireLog = Palette.Hex("#2a2630"),
            FireOuter = Palette.Hex("#ff8a2f"),
            FireInner = Palette.Hex("#ffd35a"),
            FireLight = Palette.Hex("#ff9a4a"),
            CanopyRoof = Palette.Hex("#363a42"),
            CanopyTable = Palette.Hex("#444852"),
            CanopyWood = Palette.Hex("#272a31"),
            CanopyPot = Palette.Hex("#1f2228"),
            CanopySack = Palette.Hex("#3a3d45"),
            WatchWood = Palette.Hex("#444852"),
            WatchPost = Palette.Hex("#272a31"),
            WatchRoof = Palette.Hex("#20232a"),
            WatchLadder = Palette.Hex("#343741"),
            CartWood = Palette.Hex("#444852"),
            CartPlank = Palette.Hex("#4e525d"),
            CartWheel = Palette.Hex("#272a31"),
            CartShaft = Palette.Hex("#30333b"),
            CartCargo = Palette.Hex("#666b7a"),
            RackWood = Palette.Hex("#2f3340"),
            Blade = Palette.Hex("#c0c8d8"),
            SupplyA = Palette.Hex("#3f434d"),
            SupplyB = Palette.Hex("#4a4e58"),
            SupplyC = Palette.Hex("#565a66"),
            BarrelA = Palette.Hex("#353840"),
            BarrelB = Palette.Hex("#2c2f36"),
            WoodpileA = Palette.Hex("#30333b"),
            WoodpileB = Palette.Hex("#3a3d45"),
            StoneAccent = Palette.Hex("#4a5364"),
            CrystalColor = Palette.Hex("#7fb7ff"),
        };
    }

    /// <summary>Цитадель полководца: те же формы и коллизии, но больше золота, знамён и флагов.</summary>
    private void ApplyCitadel()
    {
        Color gold = Palette.Hex("#ffe08a");
        FlagEmblem = gold;
        GateEmblem = gold;
        TentTrim = gold;
        TentPennant = gold;
        WatchFlag = gold;
        if (Kind == CampStyleKind.Forest)
        {
            FlagCloth = Palette.Hex("#b23c3c");
            GateCloth = Palette.Hex("#b23c3c");
        }
    }
}

/// <summary>
/// Строитель крепости-лагеря (единая геометрия и коллизии для всех регионов).
/// Локальные координаты: X — вбок, +Z — к воротам, -Z — к помосту. Корень ставится в (camp.X, groundY, camp.Z)
/// с поворотом camp.Yaw.
/// </summary>
public static class CampBuilder
{
    private static Vector3 V(float x, float y, float z) => new(x, y, z);

    public static Node3D Build(Node3D parent, CampDef camp, CampStyleKind style, float groundY, bool isCitadel = false)
    {
        CampStyle s = CampStyle.For(style, isCitadel);
        var root = new Node3D
        {
            Name = camp.Id,
            Position = V(camp.X, groundY, camp.Z),
            Rotation = V(0, camp.Yaw, 0),
        };
        parent.AddChild(root);
        var body = new StaticBody3D { Name = "FortColliders" };
        root.AddChild(body);

        // Утоптанная земля.
        Palette.Cylinder(17.2f, 17.2f, 0.04f, s.EarthOuter, V(0, 0.035f, 0), 32, false, root);
        Palette.Cylinder(9.0f, 9.0f, 0.05f, s.EarthInner, V(0, 0.045f, 0), 26, false, root);

        BuildDeck(root, body, s, isCitadel);
        BuildRamps(root, body, s);
        BuildSideWalkways(root, body, s);
        BuildCourtyard(root, body, s, isCitadel);
        BuildPalisade(root, body, s, isCitadel);

        if (s.Kind == CampStyleKind.Swamp)
        {
            // Мшистые пятна на утоптанной земле (без коллизий).
            Color moss = Palette.Hex("#41503a");
            Palette.Cylinder(1.7f, 1.7f, 0.025f, moss, V(-7.4f, 0.055f, 6.4f), 14, false, root);
            Palette.Cylinder(1.3f, 1.3f, 0.025f, moss, V(7.8f, 0.055f, 6.8f), 12, false, root);
            Palette.Cylinder(1.1f, 1.1f, 0.025f, moss, V(0.8f, 0.055f, 13.8f), 12, false, root);
        }
        else if (s.Kind == CampStyleKind.Underground)
        {
            // Кристальные акценты у ворот и на земле (без коллизий).
            AddCrystal(root, V(-4.7f, 0f, 16.4f), 0.9f, s.CrystalColor);
            AddCrystal(root, V(4.7f, 0f, 16.4f), 0.9f, s.CrystalColor);
            AddCrystal(root, V(-13.2f, 0f, 6.8f), 0.75f, Palette.Hex("#a98cff"));
            AddCrystal(root, V(13.4f, 0f, 2.4f), 0.7f, s.CrystalColor);
        }

        // Свет у ворот (и дополнительный над помостом в цитадели).
        root.AddChild(new OmniLight3D
        {
            Position = V(0, 4.6f, 15.0f),
            LightColor = s.GateLightColor,
            LightEnergy = 1.0f,
            OmniRange = 9f,
        });
        if (isCitadel)
        {
            root.AddChild(new OmniLight3D
            {
                Position = V(0, 6.4f, -6.0f),
                LightColor = s.CitadelLightColor,
                LightEnergy = 0.9f,
                OmniRange = 12f,
            });
        }
        return root;
    }

    private static void AddCrystal(Node3D root, Vector3 localPos, float scale, Color color)
    {
        var node = new Node3D { Position = localPos };
        root.AddChild(node);
        Color dark = color.Darkened(0.35f);
        var a = Palette.Cylinder(0f, 0.2f * scale, 1.0f * scale, color, V(0, 0.5f * scale, 0), 5, false, node);
        a.MaterialOverride = Palette.Emissive(color, 0.95f);
        a.Rotation = V(0.08f, 0.4f, 0.16f);
        var b = Palette.Cylinder(0f, 0.14f * scale, 0.7f * scale, color, V(0.24f * scale, 0.35f * scale, 0.08f * scale), 5, false, node);
        b.MaterialOverride = Palette.Emissive(color, 0.8f);
        b.Rotation = V(-0.1f, 1.2f, -0.35f);
        var c = Palette.Cylinder(0f, 0.12f * scale, 0.55f * scale, dark, V(-0.2f * scale, 0.27f * scale, -0.06f * scale), 5, false, node);
        c.Rotation = V(0.22f, 0.1f, 0.32f);
    }

    private static void AddBoxShape(StaticBody3D body, Vector3 pos, Vector3 size, float pitchX = 0f)
    {
        body.AddChild(new CollisionShape3D
        {
            Shape = new BoxShape3D { Size = size },
            Position = pos,
            Rotation = new Vector3(pitchX, 0f, 0f),
        });
    }

    private static MeshInstance3D AddPrism(Node parent, Vector3 size, Color color, Vector3 pos, float rotY = 0f)
    {
        var mi = new MeshInstance3D
        {
            Mesh = new PrismMesh { Size = size, LeftToRight = 0.5f },
            MaterialOverride = Palette.Mat(color),
            Position = pos,
            Rotation = V(0, rotY, 0),
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        parent.AddChild(mi);
        return mi;
    }

    /// <summary>Приподнятый деревянный помост (16×9 м, верх на высоте 2.6 м) с командным шатром.</summary>
    private static void BuildDeck(Node3D root, StaticBody3D body, CampStyle s, bool isCitadel)
    {
        // Опоры.
        foreach (float px in new[] { -7.5f, -3.2f, 3.2f, 7.5f })
        {
            foreach (float pz in new[] { -2.0f, -10.0f })
            {
                Palette.Cylinder(0.2f, 0.26f, 2.45f, s.WoodDark, V(px, 1.22f, pz), 6, false, root);
            }
        }
        // Основание и доски настила.
        Palette.Box(V(16f, 0.3f, 9f), s.WoodBase, V(0, 2.45f, -6.0f), false, root);
        for (int i = 0; i < 8; i++)
        {
            Color plank = i % 2 == 0 ? s.PlankA : s.PlankB;
            Palette.Box(V(1.95f, 0.05f, 8.94f), plank, V(-7.0f + i * 2.0f, 2.625f, -6.0f), false, root);
        }
        // Передняя балка.
        Palette.Box(V(16.2f, 0.4f, 0.28f), s.WoodDark, V(0, 2.42f, -1.44f), false, root);
        AddBoxShape(body, V(0, 2.45f, -6.0f), V(16f, 0.3f, 9f));

        // Командный шатёр на помосте (с коллизией).
        AddPrism(root, V(RegionLayoutBase.TentHalfWidth * 2f, 3.4f, 4.4f), s.TentMain, V(0, RegionLayoutBase.DeckTopY + 1.7f, -8.0f));
        Palette.Box(V(1.4f, 2.2f, 0.09f), s.TentDoor, V(0, RegionLayoutBase.DeckTopY + 1.1f, -5.76f), false, root);
        Palette.Box(V(2.4f, 0.35f, 0.09f), s.TentTrim, V(0, RegionLayoutBase.DeckTopY + 2.55f, -5.76f), false, root);
        Palette.Cylinder(0.04f, 0.05f, 1.5f, s.TentPole, V(0, RegionLayoutBase.DeckTopY + 3.4f + 0.75f, -8.0f), 5, false, root);
        Palette.Box(V(0.9f, 0.5f, 0.05f), s.TentPennant, V(0.45f, RegionLayoutBase.DeckTopY + 3.4f + 1.15f, -8.0f), false, root);
        AddBoxShape(body, V(0, RegionLayoutBase.DeckTopY + 1.45f, -8.0f), V(RegionLayoutBase.TentHalfWidth * 2f - 0.2f, 2.9f, 4.2f));

        // Перила помоста (с коллизиями): проёмы под пандусы и мостки.
        float top = RegionLayoutBase.DeckTopY;
        RailZ(root, body, s, -10.42f, -8f, 8f, top);          // задний край
        RailX(root, body, s, -7.92f, -10.4f, -6.62f, top);     // левый бок до мостков
        RailX(root, body, s, -7.92f, -4.58f, -1.58f, top);     // левый бок после мостков
        RailX(root, body, s, 7.92f, -10.4f, -6.62f, top);
        RailX(root, body, s, 7.92f, -4.58f, -1.58f, top);
        RailZ(root, body, s, -1.58f, -7.9f, -6.95f, top);      // передний край: простенки у пандусов
        RailZ(root, body, s, -1.58f, -4.05f, 4.05f, top);
        RailZ(root, body, s, -1.58f, 6.95f, 7.9f, top);

        // Знамя на помосте.
        BuildBanner(root, s, V(-7.4f, top, -9.6f));
        BuildBanner(root, s, V(7.4f, top, -9.6f));
        if (isCitadel)
        {
            BuildBanner(root, s, V(-7.4f, top, -2.2f));
            BuildBanner(root, s, V(7.4f, top, -2.2f));
        }
    }

    private static void BuildRamps(Node3D root, StaticBody3D body, CampStyle s)
    {
        float rise = RegionLayoutBase.DeckTopY;
        float run = RegionLayoutBase.RampBottomZ - RegionLayoutBase.RampTopZ;
        float length = Mathf.Sqrt(rise * rise + run * run);
        float beta = Mathf.Atan2(rise, run);
        // Центр плиты пандуса смещён так, чтобы ВЕРХНЯЯ грань шла ровно от земли (z=3.1, y=0) к помосту (z=-1.5, y=2.6).
        float halfThick = 0.1f;
        float rampCy = 1.3f - halfThick * Mathf.Cos(beta);
        float rampCz = 0.8f - halfThick * Mathf.Sin(beta);
        foreach (float xc in new[] { -RegionLayoutBase.RampCenterX, RegionLayoutBase.RampCenterX })
        {
            var ramp = new Node3D { Position = V(xc, rampCy, rampCz), Rotation = V(beta, 0, 0) };
            root.AddChild(ramp);
            for (int i = 0; i < 3; i++)
            {
                Color plank = i % 2 == 0 ? s.PlankB : s.PlankA;
                Palette.Box(V(0.9f, 0.16f, length), plank, V(-0.92f + i * 0.92f, 0, 0), false, ramp);
            }
            // Боковые тетивы и низкие бортики.
            Palette.Box(V(0.14f, 0.3f, length), s.WoodDark, V(-1.4f, 0.04f, 0), false, ramp);
            Palette.Box(V(0.14f, 0.3f, length), s.WoodDark, V(1.4f, 0.04f, 0), false, ramp);
            Palette.Box(V(0.1f, 0.26f, length), s.RailTop, V(-1.3f, 0.32f, 0), false, ramp);
            Palette.Box(V(0.1f, 0.26f, length), s.RailTop, V(1.3f, 0.32f, 0), false, ramp);
            // Входная площадка у земли.
            Palette.Box(V(3.0f, 0.08f, 0.6f), s.PlankB, V(xc, 0.045f, RegionLayoutBase.RampBottomZ + 0.3f), false, root);
            AddBoxShape(body, V(xc, rampCy, rampCz), V(2.8f, 0.2f, length), beta);
        }
    }

    private static void BuildSideWalkways(Node3D root, StaticBody3D body, CampStyle s)
    {
        float top = RegionLayoutBase.DeckTopY;
        foreach (float side in new[] { -1f, 1f })
        {
            float bridgeMidX = (RegionLayoutBase.DeckHalfWidth + RegionLayoutBase.SidePlatformInnerX) * 0.5f * side;
            float bridgeLen = RegionLayoutBase.SidePlatformInnerX - RegionLayoutBase.DeckHalfWidth;
            // Мостки от помоста к боковой площадке.
            for (int i = 0; i < 3; i++)
            {
                Color plank = i % 2 == 0 ? s.PlankA : s.PlankB;
                Palette.Box(V(bridgeLen, 0.14f, 0.62f), plank, V(bridgeMidX, top - 0.07f, RegionLayoutBase.BridgeCenterZ - 0.68f + i * 0.68f), false, root);
            }
            AddBoxShape(body, V(bridgeMidX, top - 0.1f, RegionLayoutBase.BridgeCenterZ), V(bridgeLen, 0.2f, RegionLayoutBase.BridgeHalfWidth * 2f));
            // Перила мостков.
            RailZ(root, body, s, RegionLayoutBase.BridgeCenterZ - RegionLayoutBase.BridgeHalfWidth - 0.04f,
                Mathf.Min(RegionLayoutBase.DeckHalfWidth * side, RegionLayoutBase.SidePlatformInnerX * side),
                Mathf.Max(RegionLayoutBase.DeckHalfWidth * side, RegionLayoutBase.SidePlatformInnerX * side), top);
            RailZ(root, body, s, RegionLayoutBase.BridgeCenterZ + RegionLayoutBase.BridgeHalfWidth + 0.04f,
                Mathf.Min(RegionLayoutBase.DeckHalfWidth * side, RegionLayoutBase.SidePlatformInnerX * side),
                Mathf.Max(RegionLayoutBase.DeckHalfWidth * side, RegionLayoutBase.SidePlatformInnerX * side), top);
            // Опора мостков.
            Palette.Cylinder(0.16f, 0.2f, top - 0.3f, s.WoodDark, V(bridgeMidX, (top - 0.3f) * 0.5f, RegionLayoutBase.BridgeCenterZ), 6, false, root);

            // Боковая площадка (стрелковая галерея).
            float platCx = (RegionLayoutBase.SidePlatformInnerX + RegionLayoutBase.SidePlatformOuterX) * 0.5f * side;
            float platW = RegionLayoutBase.SidePlatformOuterX - RegionLayoutBase.SidePlatformInnerX;
            Palette.Box(V(platW, 0.28f, RegionLayoutBase.SidePlatformMaxZ - RegionLayoutBase.SidePlatformMinZ), s.WoodBase,
                V(platCx, top - 0.14f, RegionLayoutBase.BridgeCenterZ), false, root);
            for (int i = 0; i < 4; i++)
            {
                Color plank = i % 2 == 0 ? s.PlankA : s.PlankB;
                Palette.Box(V(0.8f, 0.05f, 3.36f), plank,
                    V((RegionLayoutBase.SidePlatformInnerX + 0.45f + i * 0.86f) * side, top + 0.02f, RegionLayoutBase.BridgeCenterZ), false, root);
            }
            foreach (float dx in new[] { RegionLayoutBase.SidePlatformInnerX + 0.25f, RegionLayoutBase.SidePlatformOuterX - 0.25f })
            {
                foreach (float dz in new[] { RegionLayoutBase.SidePlatformMinZ + 0.25f, RegionLayoutBase.SidePlatformMaxZ - 0.25f })
                {
                    Palette.Cylinder(0.17f, 0.22f, top - 0.28f, s.WoodDark, V(dx * side, (top - 0.28f) * 0.5f, dz), 6, false, root);
                }
            }
            AddBoxShape(body, V(platCx, top - 0.14f, RegionLayoutBase.BridgeCenterZ), V(platW, 0.28f, RegionLayoutBase.SidePlatformMaxZ - RegionLayoutBase.SidePlatformMinZ));
            // Перила площадки (кроме проёма к мосткам с внутренней стороны).
            RailX(root, body, s, (RegionLayoutBase.SidePlatformOuterX + 0.06f) * side, RegionLayoutBase.SidePlatformMinZ, RegionLayoutBase.SidePlatformMaxZ, top);
            RailZ(root, body, s, RegionLayoutBase.SidePlatformMinZ - 0.06f,
                Mathf.Min(RegionLayoutBase.SidePlatformInnerX * side, RegionLayoutBase.SidePlatformOuterX * side),
                Mathf.Max(RegionLayoutBase.SidePlatformInnerX * side, RegionLayoutBase.SidePlatformOuterX * side), top);
            RailZ(root, body, s, RegionLayoutBase.SidePlatformMaxZ + 0.06f,
                Mathf.Min(RegionLayoutBase.SidePlatformInnerX * side, RegionLayoutBase.SidePlatformOuterX * side),
                Mathf.Max(RegionLayoutBase.SidePlatformInnerX * side, RegionLayoutBase.SidePlatformOuterX * side), top);
            RailX(root, body, s, RegionLayoutBase.SidePlatformInnerX * side, RegionLayoutBase.SidePlatformMinZ, RegionLayoutBase.BridgeCenterZ - RegionLayoutBase.BridgeHalfWidth - 0.06f, top);
            RailX(root, body, s, RegionLayoutBase.SidePlatformInnerX * side, RegionLayoutBase.BridgeCenterZ + RegionLayoutBase.BridgeHalfWidth + 0.06f, RegionLayoutBase.SidePlatformMaxZ, top);
        }
    }

    private static void BuildCourtyard(Node3D root, StaticBody3D body, CampStyle s, bool isCitadel)
    {
        // Кострище в центре двора.
        Vector3 fire = V(0, 0, 3.8f);
        for (int i = 0; i < 9; i++)
        {
            float a = i * Mathf.Pi * 2f / 9f;
            Palette.Sphere(0.17f, s.FireStone, fire + V(Mathf.Cos(a) * 0.85f, 0.1f, Mathf.Sin(a) * 0.85f), false, root);
        }
        foreach (float rot in new[] { 0.3f, 1.4f, 2.5f })
        {
            Palette.Cylinder(0.09f, 0.1f, 1.3f, s.FireLog, fire + V(0, 0.16f, 0), 6, false, root).Rotation = V(Mathf.Pi / 2f, rot, 0);
        }
        Palette.Cylinder(0f, 0.44f, 1.0f, s.FireOuter, fire + V(0, 0.64f, 0), 8, true, root);
        Palette.Cylinder(0f, 0.25f, 0.72f, s.FireInner, fire + V(0.03f, 0.54f, 0.02f), 8, true, root);
        var light = new OmniLight3D
        {
            Position = fire + V(0, 1.35f, 0),
            LightColor = s.FireLight,
            LightEnergy = 1.6f,
            OmniRange = 10f,
        };
        root.AddChild(light);

        // Палатки во дворе.
        AddTent(root, s, V(-9.6f, 0, 4.4f), V(3.3f, 2.7f, 4.0f), s.TentSmallA, V(0, 0, 3.8f), withPennant: isCitadel);
        AddTent(root, s, V(9.6f, 0, 4.4f), V(3.3f, 2.7f, 4.0f), s.TentSmallB, V(0, 0, 3.8f), withPennant: isCitadel);
        // Навес-кухня.
        BuildCanopy(root, s, V(-8.6f, 0, 11.4f), Mathf.Atan2(8.6f, -7.6f));
        // Высокая сторожевая башня (декоративная, выше помоста).
        BuildWatchtower(root, s, V(10.2f, 0, 12.0f));
        // Телега, стойка с оружием, припасы, поленница.
        BuildCart(root, s, V(3.6f, 0, 12.2f), 0.42f);
        BuildWeaponRack(root, s, V(-3.6f, 0, 12.9f), 0.1f);
        BuildSupplies(root, s, V(6.4f, 0, 9.4f));
        BuildWoodpile(root, s, V(12.8f, 0, 7.0f), 0.25f);
        BuildBanner(root, s, V(-13.0f, 0, 8.4f));

        if (isCitadel)
        {
            // Дополнительные знамёна и вторая башня (только визуал, без коллизий).
            BuildBanner(root, s, V(13.0f, 0, 8.4f));
            BuildBanner(root, s, V(-12.2f, 0, 1.2f));
            BuildBanner(root, s, V(12.2f, 0, 1.2f));
            BuildWatchtower(root, s, V(-11.6f, 0, -9.6f));
        }
    }

    private static void RailZ(Node3D root, StaticBody3D body, CampStyle s, float z, float x1, float x2, float yBase)
    {
        if (x2 < x1) (x1, x2) = (x2, x1);
        float len = x2 - x1;
        if (len < 0.15f) return;
        float mid = (x1 + x2) * 0.5f;
        Palette.Box(V(len, 0.1f, 0.13f), s.RailTop, V(mid, yBase + 1.02f, z), false, root);
        Palette.Box(V(len, 0.08f, 0.09f), s.RailMid, V(mid, yBase + 0.55f, z), false, root);
        int posts = Mathf.Max(1, Mathf.RoundToInt(len / 1.6f));
        for (int i = 0; i <= posts; i++)
        {
            float px = Mathf.Lerp(x1, x2, posts == 0 ? 0.5f : i / (float)posts);
            Palette.Box(V(0.13f, 1.06f, 0.13f), s.WoodDark, V(px, yBase + 0.53f, z), false, root);
        }
        AddBoxShape(body, V(mid, yBase + 0.53f, z), V(len, 1.06f, 0.2f));
    }

    private static void RailX(Node3D root, StaticBody3D body, CampStyle s, float x, float z1, float z2, float yBase)
    {
        if (z2 < z1) (z1, z2) = (z2, z1);
        float len = z2 - z1;
        if (len < 0.15f) return;
        float mid = (z1 + z2) * 0.5f;
        Palette.Box(V(0.13f, 0.1f, len), s.RailTop, V(x, yBase + 1.02f, mid), false, root);
        Palette.Box(V(0.09f, 0.08f, len), s.RailMid, V(x, yBase + 0.55f, mid), false, root);
        int posts = Mathf.Max(1, Mathf.RoundToInt(len / 1.6f));
        for (int i = 0; i <= posts; i++)
        {
            float pz = Mathf.Lerp(z1, z2, posts == 0 ? 0.5f : i / (float)posts);
            Palette.Box(V(0.13f, 1.06f, 0.13f), s.WoodDark, V(x, yBase + 0.53f, pz), false, root);
        }
        AddBoxShape(body, V(x, yBase + 0.53f, mid), V(0.2f, 1.06f, len));
    }

    private static void AddTent(Node3D root, CampStyle s, Vector3 localPos, Vector3 size, Color color, Vector3 towardLocal, bool withPennant)
    {
        Vector3 dir = towardLocal - localPos;
        dir.Y = 0;
        float yaw = Mathf.Atan2(dir.X, dir.Z);
        var node = new Node3D { Position = localPos, Rotation = V(0, yaw, 0) };
        root.AddChild(node);
        AddPrism(node, size, color, V(0, size.Y / 2f, 0));
        Palette.Box(V(size.X * 0.34f, size.Y * 0.55f, 0.08f), s.TentDoor, V(0, size.Y * 0.28f, size.Z * 0.5f + 0.05f), false, node);
        Palette.Cylinder(0.03f, 0.03f, 0.9f, s.TentGuy, V(size.X * 0.42f, 0.45f, size.Z * 0.5f + 0.5f), 5, false, node).Rotation = V(0.6f, 0, 0);
        Palette.Cylinder(0.03f, 0.03f, 0.9f, s.TentGuy, V(-size.X * 0.42f, 0.45f, size.Z * 0.5f + 0.5f), 5, false, node).Rotation = V(0.6f, 0, 0);
        if (withPennant)
        {
            Palette.Cylinder(0.04f, 0.045f, 1.4f, s.TentPole, V(0, size.Y + 0.65f, 0), 5, false, node);
            Palette.Box(V(0.75f, 0.45f, 0.04f), s.TentPennant, V(0.4f, size.Y + 1.05f, 0), false, node);
        }
    }

    private static void BuildCanopy(Node3D root, CampStyle s, Vector3 localPos, float rot)
    {
        var node = new Node3D { Position = localPos, Rotation = V(0, rot, 0) };
        root.AddChild(node);
        foreach (float dx in new[] { -1.8f, 1.8f })
        {
            foreach (float dz in new[] { -1.5f, 1.5f })
                Palette.Cylinder(0.07f, 0.08f, 2.45f, s.CanopyWood, V(dx, 1.22f, dz), 6, false, node);
        }
        var roof = Palette.Box(V(4.2f, 0.12f, 3.6f), s.CanopyRoof, V(0, 2.52f, 0), false, node);
        roof.Rotation = V(0, 0, 0.04f);
        Palette.Box(V(2.0f, 0.1f, 0.9f), s.CanopyTable, V(0.2f, 0.86f, 0.25f), false, node);
        Palette.Box(V(0.12f, 0.82f, 0.75f), s.CanopyWood, V(-0.6f, 0.42f, 0.25f), false, node);
        Palette.Box(V(0.12f, 0.82f, 0.75f), s.CanopyWood, V(1.0f, 0.42f, 0.25f), false, node);
        Palette.Cylinder(0.25f, 0.21f, 0.32f, s.CanopyPot, V(0.2f, 1.07f, 0.25f), 10, false, node);
        Palette.Cylinder(0.4f, 0.4f, 0.5f, s.CanopySack, V(-1.1f, 0.25f, 0.9f), 9, false, node);
    }

    private static void BuildWatchtower(Node3D root, CampStyle s, Vector3 localPos)
    {
        var node = new Node3D { Position = localPos };
        root.AddChild(node);
        foreach (float dx in new[] { -1.1f, 1.1f })
        {
            foreach (float dz in new[] { -1.1f, 1.1f })
                Palette.Cylinder(0.1f, 0.14f, 6.2f, s.WatchPost, V(dx, 3.1f, dz), 6, false, node);
        }
        // Ярус-балкон на 3.2 м.
        Palette.Box(V(3.4f, 0.2f, 3.4f), s.WatchWood, V(0, 3.25f, 0), false, node);
        foreach (float side in new[] { -1.6f, 1.6f })
        {
            Palette.Box(V(3.3f, 0.12f, 0.12f), s.WatchPost, V(0, 3.85f, side), false, node);
            Palette.Box(V(0.12f, 0.12f, 3.3f), s.WatchPost, V(side, 3.85f, 0), false, node);
        }
        // Верхняя площадка и крыша.
        Palette.Box(V(2.6f, 0.16f, 2.6f), s.WatchWood, V(0, 5.55f, 0), false, node);
        AddPrism(node, V(3.8f, 1.3f, 3.8f), s.WatchRoof, V(0, 6.85f, 0));
        Palette.Cylinder(0.05f, 0.05f, 1.4f, s.BannerPole, V(0, 7.9f, 0), 5, false, node);
        Palette.Box(V(0.9f, 0.5f, 0.05f), s.WatchFlag, V(0.45f, 8.4f, 0), false, node);
        // Лестница-брус.
        Palette.Box(V(0.55f, 0.12f, 4.2f), s.WatchLadder, V(0, 1.9f, 2.4f), false, node).Rotation = V(-1.08f, 0, 0);
    }

    private static void BuildCart(Node3D root, CampStyle s, Vector3 localPos, float rot)
    {
        var node = new Node3D { Position = localPos, Rotation = V(0, rot, 0) };
        root.AddChild(node);
        Palette.Box(V(2.1f, 0.35f, 1.2f), s.CartWood, V(0, 0.72f, 0), false, node);
        Palette.Box(V(2.1f, 0.32f, 0.08f), s.CartPlank, V(0, 0.98f, 0.58f), false, node);
        Palette.Box(V(2.1f, 0.32f, 0.08f), s.CartPlank, V(0, 0.98f, -0.58f), false, node);
        foreach (float sx in new[] { -0.58f, 0.58f })
        {
            foreach (float sz in new[] { -0.68f, 0.68f })
            {
                var wheel = Palette.Cylinder(0.46f, 0.46f, 0.13f, s.CartWheel, V(sx, 0.46f, sz), 12, false, node);
                wheel.Rotation = V(Mathf.Pi / 2f, 0, 0);
            }
        }
        Palette.Box(V(1.5f, 0.08f, 0.08f), s.CartShaft, V(1.75f, 0.7f, 0.36f), false, node);
        Palette.Box(V(1.5f, 0.08f, 0.08f), s.CartShaft, V(1.75f, 0.7f, -0.36f), false, node);
        Palette.Box(V(1.0f, 0.55f, 0.85f), s.CartCargo, V(-0.25f, 1.15f, 0), false, node).Rotation = V(0, 0.2f, 0);
    }

    private static void BuildWeaponRack(Node3D root, CampStyle s, Vector3 localPos, float rot)
    {
        var node = new Node3D { Position = localPos, Rotation = V(0, rot, 0) };
        root.AddChild(node);
        Palette.Box(V(0.14f, 1.55f, 0.14f), s.RackWood, V(-1.0f, 0.77f, 0), false, node);
        Palette.Box(V(0.14f, 1.55f, 0.14f), s.RackWood, V(1.0f, 0.77f, 0), false, node);
        Palette.Box(V(2.2f, 0.12f, 0.14f), s.RackWood, V(0, 1.46f, 0), false, node);
        foreach (float wx in new[] { -0.6f, 0.0f, 0.6f })
        {
            var weapon = Palette.Box(V(0.07f, 1.9f, 0.07f), s.Blade, V(wx, 0.95f, 0.12f), false, node);
            weapon.Rotation = V(0.12f, 0, wx * 0.12f);
        }
    }

    private static void BuildSupplies(Node3D root, CampStyle s, Vector3 localPos)
    {
        var node = new Node3D { Position = localPos };
        root.AddChild(node);
        Palette.Box(V(0.95f, 0.95f, 0.95f), s.SupplyA, V(-0.45f, 0.48f, 0), false, node).Rotation = V(0, 0.25f, 0);
        Palette.Box(V(0.8f, 0.8f, 0.8f), s.SupplyB, V(0.5f, 0.4f, 0.15f), false, node).Rotation = V(0, -0.2f, 0);
        Palette.Box(V(0.7f, 0.7f, 0.7f), s.SupplyC, V(-0.35f, 1.32f, 0.05f), false, node).Rotation = V(0, 0.5f, 0);
        Palette.Cylinder(0.34f, 0.34f, 0.9f, s.BarrelA, V(1.35f, 0.45f, 0.25f), 10, false, node);
        Palette.Cylinder(0.34f, 0.34f, 0.9f, s.BarrelB, V(-1.25f, 0.45f, 0.35f), 10, false, node);
    }

    private static void BuildBanner(Node3D root, CampStyle s, Vector3 localPos)
    {
        var node = new Node3D { Position = localPos };
        root.AddChild(node);
        Palette.Cylinder(0.06f, 0.07f, 4.8f, s.BannerPole, V(0, 2.4f, 0), 6, false, node);
        Palette.Box(V(1.6f, 1.0f, 0.06f), s.FlagCloth, V(0.8f, 3.95f, 0), false, node);
        Palette.Box(V(0.3f, 0.3f, 0.08f), s.FlagEmblem, V(0.8f, 3.95f, 0), false, node);
    }

    private static void BuildWoodpile(Node3D root, CampStyle s, Vector3 localPos, float rot)
    {
        var node = new Node3D { Position = localPos, Rotation = V(0, rot, 0) };
        root.AddChild(node);
        float[] ys = { 0.17f, 0.17f, 0.48f };
        int[] counts = { 2, 1, 2 };
        for (int row = 0; row < 3; row++)
        {
            for (int i = 0; i < counts[row]; i++)
            {
                float z = (i - (counts[row] - 1) * 0.5f) * 0.34f;
                var log = Palette.Cylinder(0.16f, 0.16f, 1.7f, row == 2 ? s.WoodpileB : s.WoodpileA, V(0, ys[row], z), 8, false, node);
                log.Rotation = V(0, 0, Mathf.Pi / 2f);
            }
        }
    }

    private static void BuildPalisade(Node3D root, StaticBody3D body, CampStyle s, bool isCitadel)
    {
        const int posts = 36;
        float radius = RegionLayoutBase.PalisadeRadius;
        const float gapAngle = Mathf.Pi * 0.5f; // локальная +Z (ворота)
        for (int i = 0; i < posts; i++)
        {
            float a = i * Mathf.Tau / posts;
            if (Mathf.Abs(Mathf.AngleDifference(a, gapAngle)) < 0.2f) continue;
            float x = Mathf.Cos(a) * radius;
            float z = Mathf.Sin(a) * radius;
            float h = 3.1f + (i % 3) * 0.25f;
            Palette.Cylinder(0.16f, 0.23f, h, s.PalisadePost, V(x, h / 2f, z), 6, false, root);
            Palette.Cylinder(0f, 0.21f, 0.46f, s.PalisadeCap, V(x, h + 0.23f, z), 6, false, root);
        }
        // Воротные башни-столбы и перекладина.
        foreach (float side in new[] { -1f, 1f })
        {
            float gx = side * 3.35f;
            float gz = 16.55f;
            Palette.Box(V(0.75f, 5.2f, 0.75f), s.GatePost, V(gx, 2.6f, gz), false, root);
            Palette.Box(V(1.05f, 0.45f, 1.05f), s.GateCap, V(gx, 5.35f, gz), false, root);
            AddPrism(root, V(1.4f, 0.7f, 1.4f), s.GateRoof, V(gx, 5.95f, gz));
            AddBoxShape(body, V(gx, 2.6f, gz), V(0.75f, 5.2f, 0.75f));
            if (isCitadel)
            {
                // Золотое знамя на воротной башне.
                Palette.Cylinder(0.05f, 0.06f, 2.0f, s.BannerPole, V(gx, 7.2f, gz), 6, false, root);
                Palette.Box(V(0.95f, 0.55f, 0.05f), s.FlagCloth, V(gx + 0.48f, 7.85f, gz), false, root);
                Palette.Box(V(0.26f, 0.26f, 0.07f), s.FlagEmblem, V(gx + 0.48f, 7.85f, gz), false, root);
            }
        }
        Palette.Box(V(7.6f, 0.55f, 0.6f), s.GateBeam, V(0, 5.0f, 16.55f), false, root);
        Palette.Box(V(2.8f, 0.5f, 0.06f), s.GateCloth, V(0, 4.4f, 16.22f), false, root);
        Palette.Box(V(0.45f, 0.45f, 0.08f), s.GateEmblem, V(0, 4.4f, 16.18f), false, root);
        // Фонари на перекладине (свет у ворот даёт OmniLight в Build).
        foreach (float lx in new[] { -2.1f, 2.1f })
        {
            Palette.Box(V(0.22f, 0.32f, 0.22f), s.LanternGlow, V(lx, 4.62f, 16.28f), true, root);
            Palette.Box(V(0.28f, 0.06f, 0.28f), s.GatePost, V(lx, 4.83f, 16.28f), false, root);
        }
    }

    // ===== Цитадель полководца: обширная арена со «швом» на входе =====

    private static void AddRotatedBoxShape(StaticBody3D body, Vector3 pos, Vector3 size, float yaw)
    {
        body.AddChild(new CollisionShape3D
        {
            Shape = new BoxShape3D { Size = size },
            Position = pos,
            Rotation = new Vector3(0f, yaw, 0f),
        });
    }

    /// <summary>
    /// Цитадель: круглая арена радиусом ~26,5 м (диаметр ~53 м) с просторным двором для кайта большого скопища,
    /// частоколом с прочным кольцом коллизий, воротами под «шов» и шатром-ставкой в глубине.
    /// </summary>
    public static Node3D BuildCitadel(Node3D parent, CampDef camp, CampStyleKind style, float groundY)
    {
        CampStyle s = CampStyle.For(style, true);
        const float R = RegionLayoutBase.CitadelRadius;
        const float gateZ = RegionLayoutBase.CitadelGateZ;
        var root = new Node3D
        {
            Name = camp.Id,
            Position = V(camp.X, groundY, camp.Z),
            Rotation = V(0, camp.Yaw, 0),
        };
        parent.AddChild(root);
        var body = new StaticBody3D { Name = "CitadelColliders" };
        root.AddChild(body);

        // Утоптанная земля и каменные круги арены.
        Palette.Cylinder(R + 0.35f, R + 0.35f, 0.05f, s.EarthOuter, V(0, 0.03f, 0), 56, false, root);
        Palette.Cylinder(21.5f, 21.5f, 0.05f, s.EarthInner, V(0, 0.04f, 0), 48, false, root);
        Color arenaStone = s.Kind == CampStyleKind.Underground ? Palette.Hex("#3a4252") : s.StoneAccent.Darkened(0.12f);
        Palette.Cylinder(15.5f, 15.5f, 0.05f, arenaStone, V(0, 0.05f, 0), 40, false, root);
        Palette.Cylinder(9.0f, 9.0f, 0.05f, s.EarthInner.Lerp(arenaStone, 0.35f), V(0, 0.06f, 0), 32, false, root);
        // Светящиеся рунные кольца (плоские диски с прозрачностью).
        foreach (var (radius, alpha) in new[] { (8.6f, 0.16f), (15.2f, 0.10f), (20.8f, 0.07f) })
        {
            var ring = Palette.Cylinder(radius, radius, 0.02f, s.CitadelLightColor, V(0, 0.072f, 0), 48, true, root);
            ring.MaterialOverride = Palette.Unshaded(s.CitadelLightColor, alpha);
        }
        // Каменные плиты перед воротами (подход к «шву»).
        for (int i = 0; i < 5; i++)
        {
            Palette.Box(V(6.8f - i * 0.5f, 0.08f, 0.9f), arenaStone.Lerp(s.EarthOuter, 0.35f), V(0, 0.05f, R + 0.9f + i * 1.05f), false, root);
        }

        // Частокол по кругу (64 столба), с проёмом под ворота и кольцом коллизий.
        const int posts = 64;
        for (int i = 0; i < posts; i++)
        {
            float a = i * Mathf.Tau / posts;
            if (Mathf.Abs(Mathf.AngleDifference(a, Mathf.Pi * 0.5f)) < 0.135f) continue;
            float x = Mathf.Cos(a) * R;
            float z = Mathf.Sin(a) * R;
            float h = 4.0f + (i % 3) * 0.3f;
            Palette.Cylinder(0.22f, 0.32f, h, s.PalisadePost, V(x, h / 2f, z), 6, false, root);
            Palette.Cylinder(0f, 0.28f, 0.62f, s.PalisadeCap, V(x, h + 0.31f, z), 6, false, root);
            AddRotatedBoxShape(body, V(x * 0.985f, 2.2f, z * 0.985f), V(2.72f, 4.4f, 0.55f), a + Mathf.Pi * 0.5f);
            // Верхняя обвязка (визуально стягивает частокол).
            if (i % 2 == 0)
            {
                var beam = Palette.Box(V(2.7f, 0.16f, 0.18f), s.RailTop, V(x * 0.985f, 2.85f, z * 0.985f), false, root);
                beam.Rotation = V(0, a + Mathf.Pi * 0.5f, 0);
            }
        }

        // Ворота: две высокие башни, перекладина, знамёна и фонари.
        foreach (float side in new[] { -1f, 1f })
        {
            float gx = side * (RegionLayoutBase.CitadelGateHalfWidth + 0.55f);
            Palette.Box(V(1.15f, 6.6f, 1.15f), s.GatePost, V(gx, 3.3f, gateZ), false, root);
            Palette.Box(V(1.55f, 0.5f, 1.55f), s.GateCap, V(gx, 6.85f, gateZ), false, root);
            AddPrism(root, V(1.9f, 0.95f, 1.9f), s.GateRoof, V(gx, 7.55f, gateZ));
            AddBoxShape(body, V(gx, 3.3f, gateZ), V(1.15f, 6.6f, 1.15f));
            Palette.Cylinder(0.055f, 0.07f, 2.3f, s.BannerPole, V(gx, 8.6f, gateZ), 6, false, root);
            Palette.Box(V(1.15f, 0.66f, 0.05f), s.FlagCloth, V(gx + 0.58f, 9.35f, gateZ), false, root);
            Palette.Box(V(0.3f, 0.3f, 0.07f), s.FlagEmblem, V(gx + 0.58f, 9.35f, gateZ), false, root);
            // Створка-пилон у самого проёма.
            Palette.Box(V(0.5f, 5.2f, 0.5f), s.GatePost, V(side * (RegionLayoutBase.CitadelGateHalfWidth + 0.05f), 2.6f, gateZ + 0.15f), false, root);
            Palette.Box(V(0.62f, 0.22f, 0.62f), s.GateCap, V(side * (RegionLayoutBase.CitadelGateHalfWidth + 0.05f), 5.3f, gateZ + 0.15f), false, root);
            AddBoxShape(body, V(side * (RegionLayoutBase.CitadelGateHalfWidth + 0.05f), 2.6f, gateZ + 0.15f), V(0.5f, 5.2f, 0.5f));
        }
        Palette.Box(V(RegionLayoutBase.CitadelGateHalfWidth * 2f + 2.6f, 0.75f, 0.75f), s.GateBeam, V(0, 6.15f, gateZ), false, root);
        Palette.Box(V(5.0f, 0.62f, 0.06f), s.GateCloth, V(0, 5.35f, gateZ - 0.42f), false, root);
        Palette.Box(V(0.7f, 0.7f, 0.08f), s.GateEmblem, V(0, 5.35f, gateZ - 0.48f), false, root);
        foreach (float lx in new[] { -2.9f, 2.9f })
        {
            Palette.Box(V(0.3f, 0.42f, 0.3f), s.LanternGlow, V(lx, 5.42f, gateZ + 0.42f), true, root);
            Palette.Box(V(0.38f, 0.08f, 0.38f), s.GatePost, V(lx, 5.68f, gateZ + 0.42f), false, root);
        }

        // Командный шатёр-ставка в глубине арены.
        AddPrism(root, V(7.4f, 4.4f, 5.2f), s.TentMain, V(0, 2.2f, -24.0f));
        Palette.Box(V(1.7f, 2.5f, 0.1f), s.TentDoor, V(0, 1.25f, -21.36f), false, root);
        Palette.Box(V(2.8f, 0.4f, 0.1f), s.TentTrim, V(0, 3.0f, -21.36f), false, root);
        Palette.Cylinder(0.05f, 0.06f, 1.8f, s.TentPole, V(0, 5.3f, -24.0f), 5, false, root);
        Palette.Box(V(1.1f, 0.58f, 0.05f), s.TentPennant, V(0.55f, 5.85f, -24.0f), false, root);
        AddBoxShape(body, V(0, 2.0f, -24.0f), V(6.9f, 4.0f, 4.7f));
        // Ступени-помост перед ставкой (без коллизий, низкие).
        Palette.Box(V(6.2f, 0.14f, 1.2f), s.EarthInner, V(0, 0.08f, -21.2f), false, root);
        Palette.Box(V(4.6f, 0.12f, 0.9f), s.EarthInner, V(0, 0.16f, -21.7f), false, root);

        // Боковые шатры и укрытия у частокола (оставляют центр свободным).
        AddTent(root, s, V(-17.6f, 0, -14.6f), V(4.4f, 3.1f, 5.0f), s.TentSmallA, V(0, 0, -8f), withPennant: true);
        AddTent(root, s, V(17.6f, 0, -14.6f), V(4.4f, 3.1f, 5.0f), s.TentSmallB, V(0, 0, -8f), withPennant: true);
        AddRotatedBoxShape(body, V(-17.6f, 1.5f, -14.6f), V(3.8f, 2.8f, 4.4f), 0.32f);
        AddRotatedBoxShape(body, V(17.6f, 1.5f, -14.6f), V(3.8f, 2.8f, 4.4f), -0.32f);
        AddTent(root, s, V(-18.8f, 0, 12.6f), V(3.8f, 2.8f, 4.4f), s.TentSmallB, V(0, 0, 2f), withPennant: false);
        AddTent(root, s, V(18.8f, 0, 12.6f), V(3.8f, 2.8f, 4.4f), s.TentSmallA, V(0, 0, 2f), withPennant: false);
        AddRotatedBoxShape(body, V(-18.8f, 1.4f, 12.6f), V(3.3f, 2.6f, 3.9f), -0.45f);
        AddRotatedBoxShape(body, V(18.8f, 1.4f, 12.6f), V(3.3f, 2.6f, 3.9f), 0.45f);

        // Башни и знамёна по краю арены.
        BuildWatchtower(root, s, V(-19.8f, 0, 6.8f));
        BuildWatchtower(root, s, V(19.8f, 0, 6.8f));
        foreach (float sx in new[] { -1f, 1f })
        {
            BuildBanner(root, s, V(sx * 8.6f, 0, 20.6f));
            BuildBanner(root, s, V(sx * 21.2f, 0, -5.4f));
            BuildBanner(root, s, V(sx * 5.6f, 0, -19.4f));
        }

        // Жаровни-костры по диагоналям арены (свет и ориентиры для кайта).
        foreach (var (bx, bz) in new[] { (-11.8f, 10.2f), (11.8f, 10.2f), (-11.8f, -10.2f), (11.8f, -10.2f) })
        {
            AddBrazier(root, s, V(bx, 0, bz));
        }

        // Припасы, телеги, стойки с оружием и поленницы у частокола.
        BuildCanopy(root, s, V(-20.2f, 0, -3.4f), Mathf.Atan2(20.2f, -5.0f));
        BuildCart(root, s, V(15.8f, 0, 17.2f), 0.6f);
        BuildCart(root, s, V(-15.6f, 0, -18.2f), -0.4f);
        BuildWeaponRack(root, s, V(7.2f, 0, -19.0f), 0.15f);
        BuildSupplies(root, s, V(20.6f, 0, 2.6f));
        BuildSupplies(root, s, V(-20.4f, 0, 1.8f));
        BuildWoodpile(root, s, V(-15.6f, 0, 18.2f), 0.25f);
        BuildWoodpile(root, s, V(20.4f, 0, -8.4f), 1.1f);

        if (s.Kind == CampStyleKind.Underground)
        {
            AddCrystal(root, V(-8.4f, 0, 21.2f), 1.1f, s.CrystalColor);
            AddCrystal(root, V(8.4f, 0, 21.2f), 1.1f, s.CrystalColor);
            AddCrystal(root, V(-22.2f, 0, -10.2f), 0.9f, Palette.Hex("#a98cff"));
            AddCrystal(root, V(22.2f, 0, -10.2f), 0.9f, s.CrystalColor);
        }
        else if (s.Kind == CampStyleKind.Swamp)
        {
            Color moss = Palette.Hex("#41503a");
            Palette.Cylinder(2.1f, 2.1f, 0.03f, moss, V(-16.8f, 0.06f, 8.4f), 16, false, root);
            Palette.Cylinder(1.6f, 1.6f, 0.03f, moss, V(16.4f, 0.06f, -9.4f), 14, false, root);
            Palette.Cylinder(1.3f, 1.3f, 0.03f, moss, V(4.6f, 0.06f, 19.4f), 12, false, root);
        }

        // Свет: ворота и ставка полководца.
        root.AddChild(new OmniLight3D
        {
            Position = V(0, 5.4f, gateZ - 1.6f),
            LightColor = s.GateLightColor,
            LightEnergy = 1.15f,
            OmniRange = 12f,
        });
        root.AddChild(new OmniLight3D
        {
            Position = V(0, 6.2f, -20.5f),
            LightColor = s.CitadelLightColor,
            LightEnergy = 1.2f,
            OmniRange = 15f,
        });
        return root;
    }

    private static void AddBrazier(Node3D root, CampStyle s, Vector3 pos)
    {
        for (int i = 0; i < 7; i++)
        {
            float a = i * Mathf.Tau / 7f;
            Palette.Sphere(0.2f, s.FireStone, pos + V(Mathf.Cos(a) * 0.72f, 0.12f, Mathf.Sin(a) * 0.72f), false, root);
        }
        foreach (float rot in new[] { 0.2f, 1.25f, 2.3f })
        {
            Palette.Cylinder(0.1f, 0.11f, 1.15f, s.FireLog, pos + V(0, 0.16f, 0), 6, false, root).Rotation = V(Mathf.Pi / 2f, rot, 0);
        }
        // Каменная чаша-жаровня.
        Palette.Cylinder(0.95f, 0.72f, 0.55f, s.FireStone, pos + V(0, 0.42f, 0), 10, false, root);
        Palette.Cylinder(0.82f, 0.82f, 0.12f, s.FireStone.Darkened(0.2f), pos + V(0, 0.72f, 0), 10, false, root);
        Palette.Cylinder(0f, 0.42f, 1.15f, s.FireOuter, pos + V(0, 1.32f, 0), 8, true, root);
        Palette.Cylinder(0f, 0.24f, 0.82f, s.FireInner, pos + V(0.03f, 1.2f, 0.02f), 8, true, root);
        root.AddChild(new OmniLight3D
        {
            Position = pos + V(0, 1.9f, 0),
            LightColor = s.FireLight,
            LightEnergy = 1.15f,
            OmniRange = 9.5f,
        });
    }
}
