using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>
/// Визуал вторичных квестовых точек региона: круг испытаний, алтарь и тайник.
/// Все постройки декоративные (без коллизий), чтобы не мешать бою и ИИ.
/// </summary>
public static class SecondaryPointBuilder
{
    private static Vector3 V(float x, float y, float z) => new(x, y, z);

    public static Node3D BuildAll(Node3D parent, RegionLayoutBase layout, CampStyleKind style)
    {
        var root = new Node3D { Name = "SecondaryPoints" };
        parent.AddChild(root);
        if (layout?.SecondaryPoints == null) return root;
        foreach (SecondaryPointDef p in layout.SecondaryPoints)
        {
            Build(root, layout, p, style);
        }
        return root;
    }

    public static Node3D Build(Node3D parent, RegionLayoutBase layout, SecondaryPointDef p, CampStyleKind style)
    {
        float gy = layout.Height(p.X, p.Z);
        var root = new Node3D { Name = p.Id, Position = V(p.X, gy, p.Z) };
        parent.AddChild(root);
        switch (p.Kind)
        {
            case SecondaryKind.Trial:
                BuildTrial(root, layout, p, gy, style);
                break;
            case SecondaryKind.Altar:
                BuildAltar(root, layout, p, gy, style);
                break;
            default:
                BuildCache(root, layout, p, gy, style);
                break;
        }
        return root;
    }

    private static int SeedOf(string id)
    {
        int sum = 17;
        if (string.IsNullOrEmpty(id)) return sum;
        foreach (char ch in id) sum = sum * 31 + ch;
        return sum & 0x7fffffff;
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

    public static Color SecondaryGlow(SecondaryKind kind, CampStyleKind style)
    {
        if (kind == SecondaryKind.Cache) return Palette.Hex("#ffb060");
        if (kind == SecondaryKind.Trial) return Palette.Hex("#ff7a3d");
        return style switch
        {
            CampStyleKind.Swamp => Palette.Hex("#b6d85a"),
            CampStyleKind.Highlands => Palette.Hex("#9fc8ff"),
            CampStyleKind.Underground => Palette.Hex("#b08fe0"),
            _ => Palette.Hex("#5fe3a0"),
        };
    }

    private static void BuildTrial(Node3D root, RegionLayoutBase layout, SecondaryPointDef p, float gy, CampStyleKind style)
    {
        StoneColors(style, out Color stone, out Color stoneDark, out Color stoneDeep);
        var rng = new RandomNumberGenerator { Seed = (ulong)(SeedOf(p.Id) + 101) };
        float gap = Mathf.Atan2(layout.HubZ - p.Z, layout.HubX - p.X);
        float Ground(float lx, float lz) => layout.Height(p.X + lx, p.Z + lz) - gy;

        // Настил арены (декоративные плоские диски, без коллизий).
        Palette.Cylinder(4.5f, 4.5f, 0.06f, stoneDeep, V(0, 0.035f, 0), 30, false, root);
        Palette.Cylinder(2.8f, 2.8f, 0.05f, stoneDark, V(0, 0.07f, 0), 24, false, root);
        Palette.Cylinder(1.2f, 1.2f, 0.04f, stone, V(0, 0.1f, 0), 18, false, root);

        // Круг из низких обелисков; вход со стороны развилки свободен.
        const int stones = 12;
        for (int i = 0; i < stones; i++)
        {
            float a = i * Mathf.Tau / stones;
            if (Mathf.Abs(Mathf.AngleDifference(a, gap)) < 0.36f) continue;
            float x = Mathf.Cos(a) * 5.0f;
            float z = Mathf.Sin(a) * 5.0f;
            float h = 1.45f + (i % 3) * 0.42f + rng.Randf() * 0.25f;
            var node = new Node3D
            {
                Position = V(x, Ground(x, z), z),
                Rotation = V(0, -a + rng.RandfRange(-0.35f, 0.35f), 0),
            };
            root.AddChild(node);
            Color col = i % 2 == 0 ? stone : stoneDark;
            Palette.Box(V(0.72f, h, 0.56f), col, V(0, h * 0.5f - 0.12f, 0), false, node);
            Palette.Box(V(0.82f, 0.18f, 0.66f), stoneDeep, V(0, h - 0.06f, 0), false, node);
            if (i % 3 == 0)
            {
                Palette.Box(V(0.18f, 0.55f, 0.06f), Palette.Hex("#ff7a3d"), V(0, h * 0.55f, 0.3f), true, node);
            }
        }

        // Четыре низкие колонны внутри круга.
        foreach (float off in new[] { 0.95f, -0.95f, 2.2f, -2.2f })
        {
            float a = gap + off + Mathf.Pi;
            float x = Mathf.Cos(a) * 3.15f;
            float z = Mathf.Sin(a) * 3.15f;
            float gy2 = Ground(x, z);
            Palette.Cylinder(0.2f, 0.25f, 0.85f, stone, V(x, gy2 + 0.43f, z), 7, false, root);
            Palette.Box(V(0.54f, 0.14f, 0.54f), stoneDark, V(x, gy2 + 0.92f, z), false, root);
        }

        // Жаровни-факелы по бокам входа.
        int lightIndex = 0;
        foreach (float off in new[] { 0.62f, -0.62f, 2.3f, -2.3f })
        {
            float a = gap + off;
            float x = Mathf.Cos(a) * 4.85f;
            float z = Mathf.Sin(a) * 4.85f;
            float g = Ground(x, z);
            var node = new Node3D { Position = V(x, g, z) };
            root.AddChild(node);
            Palette.Cylinder(0.14f, 0.2f, 1.55f, stoneDark, V(0, 0.78f, 0), 6, false, node);
            Palette.Cylinder(0.36f, 0.2f, 0.24f, stoneDeep, V(0, 1.65f, 0), 8, false, node);
            Palette.Cylinder(0f, 0.24f, 0.55f, Palette.Hex("#ff8a2f"), V(0, 2.03f, 0), 7, true, node);
            Palette.Cylinder(0f, 0.13f, 0.36f, Palette.Hex("#ffd35a"), V(0.02f, 1.94f, 0.02f), 6, true, node);
            if (lightIndex < 2)
            {
                root.AddChild(new OmniLight3D
                {
                    Position = V(x, g + 2.25f, z),
                    LightColor = Palette.Hex("#ff7a3d"),
                    LightEnergy = 1.5f,
                    OmniRange = 9.5f,
                });
            }
            lightIndex++;
        }
    }

    private static void BuildAltar(Node3D root, RegionLayoutBase layout, SecondaryPointDef p, float gy, CampStyleKind style)
    {
        StoneColors(style, out Color stone, out Color stoneDark, out Color stoneDeep);
        Color glow = SecondaryGlow(SecondaryKind.Altar, style);
        float yaw = Mathf.Atan2(layout.HubX - p.X, layout.HubZ - p.Z);
        var node = new Node3D { Rotation = V(0, yaw, 0) };
        root.AddChild(node);
        float Ground(float lx, float lz) => layout.Height(p.X + lx, p.Z + lz) - gy;

        // Ступенчатый постамент.
        Palette.Box(V(3.2f, 0.36f, 3.2f), stoneDeep, V(0, 0.18f, 0), false, node);
        Palette.Box(V(2.35f, 0.34f, 2.35f), stoneDark, V(0, 0.53f, 0), false, node);
        Palette.Box(V(1.45f, 0.48f, 1.45f), stone, V(0, 0.94f, 0), false, node);
        Palette.Box(V(1.9f, 0.16f, 1.9f), stoneDark, V(0, 1.26f, 0), false, node);

        // Угловые столбики.
        foreach (float sx in new[] { -1.3f, 1.3f })
        {
            foreach (float sz in new[] { -1.3f, 1.3f })
            {
                Palette.Box(V(0.3f, 1.35f, 0.3f), stone, V(sx, 0.35f + 0.675f, sz), false, node);
                Palette.Box(V(0.42f, 0.16f, 0.42f), stoneDark, V(sx, 1.74f, sz), false, node);
            }
        }

        // Светящийся кристалл/пламя на плите.
        var disc = Palette.Cylinder(0.52f, 0.52f, 0.04f, glow, V(0, 1.37f, 0), 18, false, node);
        disc.MaterialOverride = Palette.Emissive(glow, 0.85f);
        var orb = Palette.Sphere(0.34f, glow, V(0, 1.78f, 0), false, node);
        orb.MaterialOverride = Palette.Emissive(glow, 1f);
        var spire = Palette.Cylinder(0f, 0.18f, 0.65f, glow, V(0, 2.32f, 0), 6, false, node);
        spire.MaterialOverride = Palette.Emissive(glow, 0.9f);

        // Две чаши-светильника по бокам.
        foreach (float sx in new[] { -2.15f, 2.15f })
        {
            float g = Ground(sx, 1.35f);
            var lamp = new Node3D { Position = V(sx, g, 1.35f) };
            node.AddChild(lamp);
            Palette.Cylinder(0.1f, 0.16f, 1.15f, stoneDark, V(0, 0.58f, 0), 6, false, lamp);
            Palette.Cylinder(0.3f, 0.16f, 0.2f, stoneDeep, V(0, 1.24f, 0), 8, false, lamp);
            var flame = Palette.Cylinder(0f, 0.19f, 0.46f, glow, V(0, 1.56f, 0), 6, false, lamp);
            flame.MaterialOverride = Palette.Emissive(glow, 0.9f);
        }

        root.AddChild(new OmniLight3D
        {
            Position = V(0, 2.15f, 0),
            LightColor = glow,
            LightEnergy = 1.8f,
            OmniRange = 10f,
        });
    }

    private static void BuildCache(Node3D root, RegionLayoutBase layout, SecondaryPointDef p, float gy, CampStyleKind style)
    {
        float yaw = Mathf.Atan2(layout.HubX - p.X, layout.HubZ - p.Z);
        var node = new Node3D { Rotation = V(0, yaw, 0) };
        root.AddChild(node);
        float Ground(float lx, float lz) => layout.Height(p.X + lx, p.Z + lz) - gy;
        Color wood = style == CampStyleKind.Underground ? Palette.Hex("#4a4e58") : Palette.Hex("#7a5c3a");
        Color woodLight = style == CampStyleKind.Underground ? Palette.Hex("#5a5f6b") : Palette.Hex("#8f6d44");
        Color woodDark = style == CampStyleKind.Underground ? Palette.Hex("#2c303a") : Palette.Hex("#4f3b28");
        Color metal = Palette.Hex("#3e3a34");
        Color gold = Palette.Hex("#e0c060");

        // Сундук.
        var chest = new Node3D { Position = V(0, Ground(0f, 0f), 0) };
        node.AddChild(chest);
        Palette.Box(V(1.32f, 0.62f, 0.86f), wood, V(0, 0.31f, 0), false, chest);
        Palette.Box(V(1.36f, 0.22f, 0.9f), woodLight, V(0, 0.7f, 0), false, chest);
        Palette.Box(V(0.1f, 0.86f, 0.92f), metal, V(-0.42f, 0.42f, 0), false, chest);
        Palette.Box(V(0.1f, 0.86f, 0.92f), metal, V(0.42f, 0.42f, 0), false, chest);
        Palette.Box(V(0.2f, 0.24f, 0.08f), gold, V(0, 0.6f, 0.45f), false, chest);
        Palette.Cylinder(0f, 0.5f, 0.35f, Palette.Hex("#c8b070"), V(0.62f, 0.3f, 0.25f), 4, false, chest).Rotation = V(Mathf.Pi / 2f, 0.3f, 0);

        // Ящики.
        (float x, float z, float s, float ry, bool stacked)[] crates =
        {
            (-1.5f, 0.55f, 0.95f, 0.25f, false),
            (1.35f, -0.35f, 0.8f, -0.22f, false),
            (-1.3f, 0.45f, 0.68f, 0.55f, true),
            (0.35f, -1.55f, 0.85f, 0.4f, false),
        };
        foreach (var cr in crates)
        {
            float g = Ground(cr.x, cr.z);
            float y = g + (cr.stacked ? 0.95f + cr.s * 0.5f : cr.s * 0.5f);
            Palette.Box(V(cr.s, cr.s, cr.s), cr.stacked ? woodLight : wood, V(cr.x, y, cr.z), false, node).Rotation = V(0, cr.ry, 0);
            if (!cr.stacked)
            {
                Palette.Box(V(cr.s * 0.95f, 0.08f, cr.s * 1.03f), woodDark, V(cr.x, g + cr.s - 0.05f, cr.z), false, node).Rotation = V(0, cr.ry, 0);
            }
        }

        // Бочки.
        foreach (var (bx, bz) in new[] { (2.25f, 0.55f), (2.15f, -0.55f), (-2.3f, -0.35f) })
        {
            float g = Ground(bx, bz);
            Palette.Cylinder(0.34f, 0.34f, 0.92f, wood, V(bx, g + 0.46f, bz), 10, false, node);
            Palette.Cylinder(0.365f, 0.365f, 0.08f, metal, V(bx, g + 0.24f, bz), 10, false, node);
            Palette.Cylinder(0.365f, 0.365f, 0.08f, metal, V(bx, g + 0.68f, bz), 10, false, node);
        }

        // Тёплый фонарь-огонёк у тайника.
        float lg = Ground(-0.4f, 1.55f);
        var lamp = new Node3D { Position = V(-0.4f, lg, 1.55f) };
        node.AddChild(lamp);
        Palette.Cylinder(0.05f, 0.08f, 0.95f, woodDark, V(0, 0.475f, 0), 5, false, lamp);
        Palette.Box(V(0.26f, 0.3f, 0.26f), Palette.Hex("#ffd080"), V(0, 1.05f, 0), true, lamp);
        Palette.Box(V(0.34f, 0.06f, 0.34f), metal, V(0, 1.23f, 0), false, lamp);
        root.AddChild(new OmniLight3D
        {
            Position = V(0, 1.3f, 0),
            LightColor = Palette.Hex("#ffb060"),
            LightEnergy = 1.35f,
            OmniRange = 7.5f,
        });
    }
}

/// <summary>Простые процедурные растения и каменные формы для регионов (без шейдеров, на примитивах Palette).</summary>
public static class RegionDecor
{
    public static void AddPine(Node3D parent, Vector3 pos, float scale, RandomNumberGenerator rng, Color[] greens, Color trunk)
    {
        var tree = new Node3D { Position = pos, Rotation = new Vector3(0, rng.Randf() * 6.28f, 0) };
        parent.AddChild(tree);
        Palette.Cylinder(0.17f * scale, 0.28f * scale, 2.4f * scale, trunk, new Vector3(0, 1.2f * scale, 0), 6, false, tree);
        float[] ys = { 2.55f, 3.75f, 4.85f, 5.75f };
        float[] radii = { 1.55f, 1.18f, 0.82f, 0.5f };
        float[] hs = { 2.2f, 2.0f, 1.7f, 1.4f };
        for (int i = 0; i < 4; i++)
        {
            Palette.Cylinder(0f, radii[i] * scale, hs[i] * scale, greens[i % greens.Length], new Vector3(0, ys[i] * scale, 0), 7, false, tree);
        }
    }

    public static void AddWillow(Node3D parent, Vector3 pos, float scale, RandomNumberGenerator rng)
    {
        var tree = new Node3D { Position = pos, Rotation = new Vector3(0, rng.Randf() * 6.28f, 0) };
        parent.AddChild(tree);
        Color bark = Palette.Hex("#3a3226");
        var trunk = Palette.Cylinder(0.16f * scale, 0.3f * scale, 2.7f * scale, bark, new Vector3(0, 1.35f * scale, 0), 6, false, tree);
        trunk.Rotation = new Vector3(rng.RandfRange(-0.12f, 0.12f), 0f, rng.RandfRange(-0.12f, 0.12f));
        for (int i = 0; i < 3; i++)
        {
            float a = i * 2.1f + rng.Randf() * 0.3f;
            var branch = Palette.Cylinder(0.07f * scale, 0.11f * scale, 1.9f * scale, Palette.Hex("#40382a"),
                new Vector3(Mathf.Cos(a) * 0.55f * scale, 2.55f * scale, Mathf.Sin(a) * 0.55f * scale), 5, false, tree);
            branch.Rotation = new Vector3(Mathf.Sin(a) * 0.6f, 0f, -Mathf.Cos(a) * 0.6f);
        }
        Color[] greens = { Palette.Hex("#35492f"), Palette.Hex("#3e5334"), Palette.Hex("#2f422c") };
        float[] ox = { 0f, 0.85f, -0.8f };
        float[] oz = { 0.2f, -0.6f, 0.5f };
        for (int i = 0; i < 3; i++)
        {
            float r = (1.35f - i * 0.15f) * scale;
            var crown = Palette.Sphere(r, greens[i], new Vector3(ox[i] * scale, (2.9f + i * 0.28f) * scale, oz[i] * scale), false, tree);
            crown.Scale = new Vector3(1.25f, 0.52f, 1.1f);
        }
        // Свисающие плети.
        for (int i = 0; i < 4; i++)
        {
            float a = i * 1.6f + rng.Randf() * 0.4f;
            Palette.Cylinder(0.025f * scale, 0.035f * scale, 1.5f * scale, Palette.Hex("#3e5535"),
                new Vector3(Mathf.Cos(a) * 1.15f * scale, 2.05f * scale, Mathf.Sin(a) * 1.15f * scale), 4, false, tree);
        }
    }

    public static void AddDeadTree(Node3D parent, Vector3 pos, float scale, RandomNumberGenerator rng)
    {
        var tree = new Node3D { Position = pos, Rotation = new Vector3(0, rng.Randf() * 6.28f, 0) };
        parent.AddChild(tree);
        Color bark = Palette.Hex("#3b352b");
        var trunk = Palette.Cylinder(0.1f * scale, 0.24f * scale, 2.4f * scale, bark, new Vector3(0, 1.2f * scale, 0), 6, false, tree);
        trunk.Rotation = new Vector3(rng.RandfRange(-0.18f, 0.18f), 0f, rng.RandfRange(-0.18f, 0.18f));
        for (int i = 0; i < 2; i++)
        {
            float a = i * 2.4f + rng.Randf() * 0.5f;
            var br = Palette.Cylinder(0.04f * scale, 0.08f * scale, 1.3f * scale, bark,
                new Vector3(Mathf.Cos(a) * 0.35f * scale, (2.2f + i * 0.25f) * scale, Mathf.Sin(a) * 0.35f * scale), 5, false, tree);
            br.Rotation = new Vector3(Mathf.Sin(a) * 0.9f, 0f, -Mathf.Cos(a) * 0.9f);
        }
    }

    public static void AddReedCluster(Node3D parent, Vector3 pos, float scale, RandomNumberGenerator rng)
    {
        var node = new Node3D { Position = pos, Rotation = new Vector3(0, rng.Randf() * 6.28f, 0) };
        parent.AddChild(node);
        Color[] cols = { Palette.Hex("#5f6b3f"), Palette.Hex("#77824a"), Palette.Hex("#4f5c38") };
        int count = 5 + rng.RandiRange(0, 2);
        for (int i = 0; i < count; i++)
        {
            float a = rng.Randf() * 6.28f;
            float r = rng.Randf() * 0.55f * scale;
            float h = (1.1f + rng.Randf() * 1.0f) * scale;
            float ox = Mathf.Cos(a) * r, oz = Mathf.Sin(a) * r;
            var stem = Palette.Cylinder(0.02f, 0.035f, h, cols[i % cols.Length], new Vector3(ox, h * 0.5f - 0.06f, oz), 4, false, node);
            stem.Rotation = new Vector3(rng.RandfRange(-0.12f, 0.12f), 0f, rng.RandfRange(-0.12f, 0.12f));
            if (i % 2 == 0)
            {
                Palette.Cylinder(0.06f * scale, 0.06f * scale, 0.24f * scale, Palette.Hex("#5a4029"), new Vector3(ox, h - 0.06f, oz), 5, false, node);
            }
        }
    }

    public static void AddStalagmite(Node3D parent, Vector3 basePos, float radius, float height, Color color, RandomNumberGenerator rng)
    {
        var node = new Node3D { Position = basePos, Rotation = new Vector3(0, rng.Randf() * 6.28f, 0) };
        parent.AddChild(node);
        Palette.Cylinder(0f, radius, height, color, new Vector3(0, height * 0.5f - 0.06f, 0), 7, false, node);
        var baseBlob = Palette.Sphere(radius * 1.05f, color.Darkened(0.12f), new Vector3(0, 0.06f, 0), false, node);
        baseBlob.Scale = new Vector3(1.15f, 0.4f, 1.15f);
    }

    public static void AddStalactite(Node3D parent, Vector3 ceilingPos, float radius, float height, Color color, RandomNumberGenerator rng)
    {
        var node = new Node3D { Position = ceilingPos, Rotation = new Vector3(0, rng.Randf() * 6.28f, 0) };
        parent.AddChild(node);
        Palette.Cylinder(radius, 0f, height, color, new Vector3(0, -height * 0.5f, 0), 7, false, node);
    }

    public static void AddColumn(Node3D parent, Vector3 basePos, float radius, float height, Color color, RandomNumberGenerator rng)
    {
        var node = new Node3D { Position = basePos, Rotation = new Vector3(0, rng.Randf() * 6.28f, 0) };
        parent.AddChild(node);
        Color dark = color.Darkened(0.18f);
        Palette.Cylinder(radius * 0.62f, radius * 0.95f, height, color, new Vector3(0, height * 0.5f, 0), 7, false, node);
        Palette.Cylinder(radius * 1.15f, radius * 1.55f, 0.7f, dark, new Vector3(0, 0.35f, 0), 8, false, node);
        Palette.Cylinder(radius * 1.15f, radius * 0.9f, 0.6f, dark, new Vector3(0, height - 0.3f, 0), 8, false, node);
    }

    public static void AddCrystalCluster(Node3D parent, Vector3 pos, float scale, Color[] colors, RandomNumberGenerator rng)
    {
        var node = new Node3D { Position = pos, Rotation = new Vector3(0, rng.Randf() * 6.28f, 0) };
        parent.AddChild(node);
        int count = 4 + rng.RandiRange(0, 2);
        for (int i = 0; i < count; i++)
        {
            Color col = colors[i % colors.Length];
            float h = (0.8f + rng.Randf() * 1.3f) * scale;
            float r = (0.13f + rng.Randf() * 0.12f) * scale;
            float a = i * 1.7f + rng.Randf() * 0.4f;
            float d = i == 0 ? 0f : (0.25f + rng.Randf() * 0.35f) * scale;
            var mi = Palette.Cylinder(0f, r, h, col, new Vector3(Mathf.Cos(a) * d, h * 0.42f, Mathf.Sin(a) * d), 5, false, node);
            mi.MaterialOverride = Palette.Emissive(col, 0.95f);
            mi.Rotation = new Vector3(Mathf.Sin(a) * 0.28f, 0f, -Mathf.Cos(a) * 0.28f);
        }
    }

    public static void AddMushroomCluster(Node3D parent, Vector3 pos, float scale, RandomNumberGenerator rng)
    {
        var node = new Node3D { Position = pos };
        parent.AddChild(node);
        Color[] caps = { Palette.Hex("#6fa8d0"), Palette.Hex("#9a7fd0"), Palette.Hex("#5fd0c8") };
        int count = 3 + rng.RandiRange(0, 2);
        for (int i = 0; i < count; i++)
        {
            float a = rng.Randf() * 6.28f;
            float r = rng.Randf() * 0.5f * scale;
            float h = (0.35f + rng.Randf() * 0.5f) * scale;
            float ox = Mathf.Cos(a) * r, oz = Mathf.Sin(a) * r;
            Palette.Cylinder(0.03f * scale, 0.045f * scale, h, Palette.Hex("#7d8a98"), new Vector3(ox, h * 0.5f, oz), 5, false, node);
            Color capCol = caps[i % caps.Length];
            var cap = Palette.Sphere((0.16f + rng.Randf() * 0.1f) * scale, capCol, new Vector3(ox, h, oz), false, node);
            cap.Scale = new Vector3(1.25f, 0.55f, 1.25f);
            cap.MaterialOverride = Palette.Emissive(capCol, 0.85f);
        }
    }

    public static void AddMountain(Node3D parent, float x, float z, float baseRadius, float height, RandomNumberGenerator rng, Color[] rocks, Color snow, int colorIndex)
    {
        float rot = rng.Randf() * Mathf.Pi;
        var body = Palette.Cylinder(0f, baseRadius, height, rocks[colorIndex % rocks.Length], new Vector3(x, height * 0.5f - 0.3f, z), 6, false, parent);
        body.Rotation = new Vector3(0, rot, 0);
        float capH = height * 0.34f;
        var cap = Palette.Cylinder(0f, baseRadius * 0.34f, capH, snow, new Vector3(x, height * 0.66f + capH * 0.5f, z), 6, false, parent);
        cap.Rotation = new Vector3(0, rot, 0);
    }
}
