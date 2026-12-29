using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>
/// Визуал сюжетных точек региона (родовой камень, грамота/печать, подношение).
/// Как и вторичные точки — декоративные примитивы без коллизий, чтобы не мешать бою и ИИ.
/// </summary>
public static class StoryPointBuilder
{
    private static Vector3 V(float x, float y, float z) => new(x, y, z);

    public static Node3D BuildAll(Node3D parent, RegionLayoutBase layout, CampStyleKind style)
    {
        var root = new Node3D { Name = "StoryPoints" };
        parent.AddChild(root);
        if (layout?.StoryPoints == null) return root;
        foreach (StoryPointDef point in layout.StoryPoints)
        {
            Build(root, layout, point, style);
        }
        return root;
    }

    public static Node3D Build(Node3D parent, RegionLayoutBase layout, StoryPointDef point, CampStyleKind style)
    {
        float gy = layout.Height(point.X, point.Z);
        var root = new Node3D { Name = point.Id, Position = V(point.X, gy, point.Z) };
        parent.AddChild(root);
        StoneColors(style, out Color stone, out Color stoneDark, out Color stoneDeep);
        Color glow = GlowFor(style, point.Kind);
        switch (point.Kind)
        {
            case StoryPointKind.Waystone:
                BuildWaystone(root, layout, point, gy, stone, stoneDark, stoneDeep, glow);
                break;
            case StoryPointKind.Offering:
                BuildOffering(root, layout, point, gy, stone, stoneDark, stoneDeep, glow);
                break;
            default:
                BuildCharter(root, layout, point, gy, stone, stoneDark, stoneDeep, glow);
                break;
        }
        return root;
    }

    private static Color GlowFor(CampStyleKind style, StoryPointKind kind)
    {
        if (kind == StoryPointKind.Offering)
        {
            return style switch
            {
                CampStyleKind.Swamp => Palette.Hex("#e6e08a"),
                CampStyleKind.Highlands => Palette.Hex("#ffd08a"),
                CampStyleKind.Underground => Palette.Hex("#d96f4a"),
                _ => Palette.Hex("#ffd98a"),
            };
        }
        if (kind == StoryPointKind.Waystone) return Palette.Hex("#8fe0c8");
        return style switch
        {
            CampStyleKind.Swamp => Palette.Hex("#b6d85a"),
            CampStyleKind.Highlands => Palette.Hex("#9fc8ff"),
            CampStyleKind.Underground => Palette.Hex("#b08fe0"),
            _ => Palette.Hex("#f0d080"),
        };
    }

    private static void StoneColors(CampStyleKind style, out Color light, out Color dark, out Color deep)
    {
        switch (style)
        {
            case CampStyleKind.Swamp:
                light = Palette.Hex("#5a6758");
                dark = Palette.Hex("#465246");
                deep = Palette.Hex("#343f37");
                break;
            case CampStyleKind.Highlands:
                light = Palette.Hex("#8a919b");
                dark = Palette.Hex("#6e7681");
                deep = Palette.Hex("#555d69");
                break;
            case CampStyleKind.Underground:
                light = Palette.Hex("#4a5263");
                dark = Palette.Hex("#3a4150");
                deep = Palette.Hex("#2b303c");
                break;
            default:
                light = Palette.Hex("#7d838a");
                dark = Palette.Hex("#666c74");
                deep = Palette.Hex("#525860");
                break;
        }
    }

    private static float YawToHub(RegionLayoutBase layout, StoryPointDef point)
    {
        return Mathf.Atan2(layout.HubX - point.X, layout.HubZ - point.Z);
    }

    private static void BuildWaystone(Node3D root, RegionLayoutBase layout, StoryPointDef point, float gy,
        Color stone, Color stoneDark, Color stoneDeep, Color glow)
    {
        float yaw = YawToHub(layout, point);
        var node = new Node3D { Rotation = V(0, yaw, 0) };
        root.AddChild(node);
        float Ground(float lx, float lz) => layout.Height(point.X + lx, point.Z + lz) - gy;

        // Основание из плит.
        Palette.Cylinder(2.3f, 2.5f, 0.18f, stoneDeep, V(0, 0.09f, 0), 12, false, node);
        Palette.Cylinder(1.55f, 1.75f, 0.16f, stoneDark, V(0, 0.25f, 0), 10, false, node);
        // Наклонный родовой камень.
        var stele = Palette.Box(V(1.05f, 3.2f, 0.48f), stone, V(0, 1.86f, 0), false, node);
        stele.Rotation = V(0.06f, 0f, -0.04f);
        Palette.Box(V(0.72f, 0.38f, 0.4f), stoneDark, V(0, 3.52f, 0.02f), false, node);
        // Светящиеся руны-царапины на лицевой стороне.
        foreach (float ry in new[] { 1.25f, 1.75f, 2.25f, 2.75f })
        {
            Palette.Box(V(0.5f + (ry > 2f ? 0.12f : 0f), 0.055f, 0.05f), glow, V(0.02f, ry, 0.26f), true, node);
        }
        Palette.Box(V(0.06f, 1.7f, 0.05f), glow, V(0.12f, 2.0f, 0.27f), true, node);
        // Пара страж-камней и траурные ленты.
        foreach (float sx in new[] { -1.55f, 1.55f })
        {
            float g = Ground(sx, -0.7f);
            Palette.Box(V(0.46f, 1.15f, 0.42f), stoneDark, V(sx, g + 0.575f, -0.7f), false, node).Rotation = V(0f, sx * 0.35f, 0f);
            Palette.Box(V(0.08f, 0.72f, 0.06f), glow, V(sx * 0.96f, g + 0.66f, -0.49f), true, node);
        }
        root.AddChild(new OmniLight3D
        {
            Position = V(0, 2.25f, 0.55f),
            LightColor = glow,
            LightEnergy = 1.2f,
            OmniRange = 8.5f,
        });
    }

    private static void BuildCharter(Node3D root, RegionLayoutBase layout, StoryPointDef point, float gy,
        Color stone, Color stoneDark, Color stoneDeep, Color glow)
    {
        float yaw = YawToHub(layout, point);
        var node = new Node3D { Rotation = V(0, yaw, 0) };
        root.AddChild(node);
        float Ground(float lx, float lz) => layout.Height(point.X + lx, point.Z + lz) - gy;
        Color wood = Palette.Hex("#6a4f35");
        Color woodDark = Palette.Hex("#4a3524");
        Color paper = Palette.Hex("#e6dcc0");
        Color wax = Palette.Hex("#a83232");

        // Каменный постамент и два столба с перекладиной.
        Palette.Box(V(2.6f, 0.28f, 2.0f), stoneDeep, V(0, 0.14f, 0), false, node);
        Palette.Box(V(2.1f, 0.2f, 1.55f), stoneDark, V(0, 0.38f, 0), false, node);
        foreach (float sx in new[] { -0.82f, 0.82f })
        {
            Palette.Box(V(0.2f, 2.35f, 0.2f), wood, V(sx, 1.55f, 0), false, node);
            Palette.Box(V(0.3f, 0.16f, 0.3f), woodDark, V(sx, 2.78f, 0), false, node);
        }
        Palette.Box(V(2.2f, 0.22f, 0.26f), woodDark, V(0, 2.58f, 0), false, node);

        // Наклонный пюпитр с грамотой.
        var board = new Node3D { Position = V(0, 1.62f, 0.1f), Rotation = V(-0.52f, 0f, 0f) };
        node.AddChild(board);
        Palette.Box(V(1.5f, 0.1f, 1.0f), wood, V(0, 0, 0), false, board);
        Palette.Box(V(1.28f, 0.035f, 0.8f), paper, V(0, 0.07f, 0), false, board);
        // Строки «текста» и печать.
        foreach (float ly in new[] { 0.26f, 0.12f, -0.02f, -0.16f })
        {
            Palette.Box(V(0.88f, 0.012f, 0.035f), Palette.Hex("#6b6252"), V(-0.08f, 0.092f, ly), false, board);
        }
        var seal = Palette.Cylinder(0.17f, 0.17f, 0.06f, wax, V(0.44f, 0.12f, -0.2f), 8, false, board);
        seal.MaterialOverride = Palette.Emissive(wax.Lerp(Colors.White, 0.15f), 0.25f);
        Palette.Cylinder(0.07f, 0.07f, 0.07f, glow, V(0.44f, 0.135f, -0.2f), 6, true, board);

        // Факел-светильник сбоку.
        float g = Ground(-1.3f, 0.6f);
        Palette.Cylinder(0.09f, 0.13f, 1.35f, woodDark, V(-1.3f, g + 0.675f, 0.6f), 6, false, node);
        Palette.Cylinder(0.24f, 0.16f, 0.2f, stoneDark, V(-1.3f, g + 1.42f, 0.6f), 8, false, node);
        var flame = Palette.Cylinder(0f, 0.17f, 0.38f, glow, V(-1.3f, g + 1.7f, 0.6f), 6, false, node);
        flame.MaterialOverride = Palette.Emissive(glow, 0.9f);

        root.AddChild(new OmniLight3D
        {
            Position = V(0, 2.2f, 1.0f),
            LightColor = glow,
            LightEnergy = 1.35f,
            OmniRange = 8.5f,
        });
    }

    private static void BuildOffering(Node3D root, RegionLayoutBase layout, StoryPointDef point, float gy,
        Color stone, Color stoneDark, Color stoneDeep, Color glow)
    {
        float yaw = YawToHub(layout, point);
        var node = new Node3D { Rotation = V(0, yaw, 0) };
        root.AddChild(node);
        float Ground(float lx, float lz) => layout.Height(point.X + lx, point.Z + lz) - gy;

        // Невысокий алтарь-подставка.
        Palette.Cylinder(1.45f, 1.6f, 0.16f, stoneDeep, V(0, 0.08f, 0), 10, false, node);
        Palette.Box(V(1.45f, 0.55f, 1.2f), stoneDark, V(0, 0.43f, 0), false, node);
        Palette.Box(V(1.6f, 0.14f, 1.35f), stone, V(0, 0.78f, 0), false, node);

        // Чаша с подношением и светящийся огонёк.
        Palette.Cylinder(0.5f, 0.34f, 0.26f, stoneDeep, V(0, 0.97f, 0), 12, false, node);
        Palette.Cylinder(0.42f, 0.42f, 0.05f, Palette.Hex("#2b2b2b"), V(0, 1.1f, 0), 12, false, node);
        Color grease = Palette.Hex("#ffb060");
        foreach (float ox in new[] { -0.2f, 0.15f })
        {
            var item = Palette.Sphere(0.13f, grease, V(ox, 1.18f, 0.08f - ox * 0.4f), false, node);
            item.Scale = new Vector3(1.4f, 0.7f, 1f);
        }
        var shard = Palette.Cylinder(0f, 0.13f, 0.42f, glow, V(0.02f, 1.36f, -0.12f), 5, false, node);
        shard.Rotation = V(0.2f, 0f, 0.28f);
        shard.MaterialOverride = Palette.Emissive(glow, 0.85f);

        // Две свечи-столбика по краям (или обереги на шесте).
        foreach (float sx in new[] { -0.68f, 0.68f })
        {
            float g = Ground(sx, -0.48f);
            Palette.Cylinder(0.07f, 0.09f, 0.55f, Palette.Hex("#d8c89a"), V(sx, g + 0.3f, -0.48f), 6, false, node);
            var tip = Palette.Sphere(0.075f, glow, V(sx, g + 0.62f, -0.48f), false, node);
            tip.MaterialOverride = Palette.Emissive(glow, 1f);
        }
        // Шест с лентами (у подношений нагорья/болота).
        float sg = Ground(1.25f, -0.6f);
        Palette.Cylinder(0.055f, 0.075f, 1.7f, stoneDeep, V(1.25f, sg + 0.85f, -0.6f), 5, false, node);
        Palette.Box(V(0.06f, 0.45f, 0.2f), Palette.Hex("#a43c3c"), V(1.25f, sg + 1.45f, -0.42f), false, node).Rotation = V(0.25f, 0f, 0f);

        root.AddChild(new OmniLight3D
        {
            Position = V(0, 1.6f, 0.35f),
            LightColor = glow,
            LightEnergy = 1.15f,
            OmniRange = 7.5f,
        });
    }
}
