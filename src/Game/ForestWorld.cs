using System.Collections.Generic;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>
/// Серый бокс леса: большая зона, горы с трёх сторон (север, запад, восток) с логовом в северной горе,
/// река на юге и недостижимый лес за ней, пять укреплённых лагерей людей.
/// </summary>
public partial class ForestWorld : Node3D
{
    private readonly List<(Vector3 a, Vector3 b, float width)> _paths = new();

    public override void _Ready()
    {
        BuildEnvironment();
        BuildTerrain();
        BuildPaths();
        BuildCaveMouth();
        for (int i = 0; i < ForestLayout.Camps.Length; i++)
        {
            BuildCamp(ForestLayout.Camps[i], i);
        }
        BuildMountains();
        BuildBackdropForest();
        BuildTreesAndRocks();
    }

    private static Vector3 V(float x, float y, float z) => new(x, y, z);

    private void BuildEnvironment()
    {
        var env = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Color,
            BackgroundColor = Palette.Hex("#a9c1d4"),
            AmbientLightSource = Godot.Environment.AmbientSource.Color,
            AmbientLightColor = Palette.Hex("#d5e0ea"),
            AmbientLightEnergy = 0.72f,
        };
        AddChild(new WorldEnvironment { Environment = env });
        var sun = new DirectionalLight3D
        {
            RotationDegrees = new Vector3(-48f, -38f, 0f),
            LightColor = Palette.Hex("#fff2dd"),
            LightEnergy = 1.15f,
            ShadowEnabled = false,
        };
        AddChild(sun);
    }

    // ===== Земля, река, лес за рекой =====

    private void BuildTerrain()
    {
        // Невидимая коллизия земли: верхняя грань на y = 0.
        var groundBody = new StaticBody3D { Name = "GroundCollider" };
        groundBody.AddChild(new CollisionShape3D
        {
            Shape = new BoxShape3D { Size = new Vector3(140, 1, 156) },
            Position = V(0, -0.5f, 16),
        });
        AddChild(groundBody);

        // Основная земля (включает полосу под горами и берег).
        Palette.Box(V(140, 0.5f, 156), Palette.Hex("#587343"), V(0, -0.25f, 16), false, this);
        // Игровая зона — чуть светлее.
        Palette.Box(V(ForestLayout.MaxX - ForestLayout.MinX, 0.03f, ForestLayout.MaxZ - ForestLayout.MinZ),
            Palette.Hex("#5f7d48"), V(0, 0.012f, (ForestLayout.MaxZ + ForestLayout.MinZ) * 0.5f), false, this);

        var rng = new RandomNumberGenerator { Seed = 2024 };
        for (int i = 0; i < 36; i++)
        {
            float x = rng.RandfRange(ForestLayout.MinX + 3f, ForestLayout.MaxX - 3f);
            float z = rng.RandfRange(ForestLayout.MinZ + 3f, ForestLayout.MaxZ - 3f);
            float radius = 2.5f + rng.Randf() * 4.5f;
            Color c = i % 3 == 0 ? Palette.Hex("#66824c") : (i % 3 == 1 ? Palette.Hex("#527040") : Palette.Hex("#6c8a52"));
            var mi = Palette.Cylinder(radius, radius, 0.03f, c, V(x, 0.018f + i * 0.0004f, z), 18, false, this);
            mi.Scale = new Vector3(1f, 1f, 0.75f + rng.Randf() * 0.4f);
        }

        // Река на юге (непроходимая).
        float riverZ = ForestLayout.RiverCenterZ;
        Palette.Box(V(140, 0.12f, ForestLayout.RiverHalfWidth * 2f), Palette.Hex("#3c6b99"), V(0, 0.07f, riverZ), false, this);
        for (int i = 0; i < 9; i++)
        {
            float x = rng.RandfRange(-62f, 62f);
            float z = riverZ + rng.RandfRange(-3.4f, 3.4f);
            float w = 6f + rng.Randf() * 12f;
            Palette.Box(V(w, 0.03f, 0.3f), Palette.Hex("#79add6"), V(x, 0.14f, z), false, this);
        }
        // Песчаные берега.
        Palette.Box(V(140, 0.09f, 1.4f), Palette.Hex("#9a8a66"), V(0, 0.05f, ForestLayout.RiverNorthBankZ - 0.55f), false, this);
        Palette.Box(V(140, 0.09f, 1.4f), Palette.Hex("#9a8a66"), V(0, 0.05f, ForestLayout.RiverSouthBankZ + 0.55f), false, this);
    }

    private void BuildBackdropForest()
    {
        // Земля за рекой и дальняя стена леса.
        Palette.Box(V(140, 0.5f, 40), Palette.Hex("#465e3a"), V(0, -0.24f, 73), false, this);
        Palette.Box(V(144, 13f, 2.2f), Palette.Hex("#39523a"), V(0, 6.2f, 93), false, this);
        var rng = new RandomNumberGenerator { Seed = 4815 };
        for (int row = 0; row < 3; row++)
        {
            for (int i = 0; i < 12; i++)
            {
                float x = -62f + i * 11.2f + (row % 2 == 0 ? 0f : 5.4f) + rng.RandfRange(-1.6f, 1.6f);
                if (x > 67f) continue;
                float z = ForestLayout.BackdropForestMinZ + 2.5f + row * 8.4f + rng.RandfRange(-1.5f, 1.5f);
                AddTree(x, z, 1.25f + rng.Randf() * 0.5f, rng, backdrop: true);
            }
        }
    }

    // ===== Тропы =====

    private void BuildPaths()
    {
        _paths.Clear();
        Vector3 mouth = V(ForestLayout.SpawnX, 0, ForestLayout.SpawnZ - 2.0f);
        Vector3 hub = V(0, 0, -20f);
        Vector3 mid = V(0, 0, 4f);
        Vector3 c1 = V(ForestLayout.Camps[0].X, 0, ForestLayout.Camps[0].Z);
        Vector3 c2 = V(ForestLayout.Camps[1].X, 0, ForestLayout.Camps[1].Z);
        Vector3 c3 = V(ForestLayout.Camps[2].X, 0, ForestLayout.Camps[2].Z);
        Vector3 c4 = V(ForestLayout.Camps[3].X, 0, ForestLayout.Camps[3].Z);
        Vector3 c5 = V(ForestLayout.Camps[4].X, 0, ForestLayout.Camps[4].Z);

        _paths.Add((mouth, hub, 4.2f));
        _paths.Add((hub, c5, 3.8f));
        _paths.Add((hub, c1, 3.0f));
        _paths.Add((hub, c2, 3.0f));
        _paths.Add((c5, c4, 2.8f));
        _paths.Add((c5, c3, 2.8f));
        _paths.Add((c2, c3, 2.6f));
        _paths.Add((c1, c4, 2.6f));

        foreach (var (a, b, width) in _paths)
        {
            Vector3 d = b - a;
            float len = new Vector2(d.X, d.Z).Length();
            if (len < 0.1f) continue;
            float angle = Mathf.Atan2(d.X, d.Z);
            var mi = Palette.Box(V(width, 0.04f, len), Palette.Hex("#8e7a56"), (a + b) * 0.5f + V(0, 0.03f, 0), false, this);
            mi.Rotation = V(0, angle, 0);
        }
    }

    private float DistanceToPath(float x, float z, out float halfWidth)
    {
        float best = 999f;
        halfWidth = 0f;
        Vector2 p = new(x, z);
        foreach (var (a, b, width) in _paths)
        {
            Vector2 pa = new(a.X, a.Z);
            Vector2 pb = new(b.X, b.Z);
            Vector2 ab = pb - pa;
            float t = Mathf.Clamp((p - pa).Dot(ab) / ab.LengthSquared(), 0f, 1f);
            Vector2 closest = pa + ab * t;
            float d = p.DistanceTo(closest);
            if (d < best)
            {
                best = d;
                halfWidth = width * 0.5f;
            }
        }
        return best;
    }

    // ===== Логово в северной горе =====

    private void BuildCaveMouth()
    {
        float z = ForestLayout.CaveMouthZ;
        // Каменный фасад, врезанный в северную гору.
        Palette.Box(V(17, 10, 3.2f), Palette.Hex("#565b64"), V(0, 4.9f, z - 2.4f), false, this);
        Palette.Box(V(5.2f, 7.2f, 2.6f), Palette.Hex("#626871"), V(-7.4f, 3.5f, z - 0.6f), false, this).Rotation = V(0, 0.25f, 0.08f);
        Palette.Box(V(5.2f, 7.2f, 2.6f), Palette.Hex("#5d636c"), V(7.4f, 3.5f, z - 0.6f), false, this).Rotation = V(0, -0.25f, -0.08f);
        // Тёмный зев пещеры.
        Palette.Box(V(3.9f, 4.4f, 0.25f), Palette.Hex("#050608"), V(0, 2.1f, z + 0.3f), true, this);
        // Каменная арка.
        Color stone = Palette.Hex("#7c828a");
        Color stoneDark = Palette.Hex("#666c75");
        Palette.Box(V(1.0f, 4.8f, 1.1f), stone, V(-2.45f, 2.4f, z + 0.85f), false, this);
        Palette.Box(V(1.0f, 4.8f, 1.1f), stone, V(2.45f, 2.4f, z + 0.85f), false, this);
        Palette.Box(V(6.6f, 1.0f, 1.25f), stoneDark, V(0, 4.95f, z + 0.85f), false, this);
        Palette.Box(V(2.6f, 0.55f, 1.2f), stone, V(0, 5.72f, z + 0.85f), false, this);
        // Светящийся камень-портал.
        Palette.Sphere(0.26f, Palette.Hex("#8fe0c8"), V(0, 4.25f, z + 1.45f), true, this);
        AddChild(new OmniLight3D
        {
            Position = V(0, 3.6f, z + 2.4f),
            LightColor = Palette.Hex("#8fe0c8"),
            LightEnergy = 1.4f,
            OmniRange = 8f,
        });
        var ring = Palette.Cylinder(1.9f, 1.9f, 0.04f, Palette.Hex("#8fe0c8"), V(0, 0.06f, ForestLayout.ExitZ + 0.2f), 26, true, this);
        ring.MaterialOverride = Palette.Unshaded(Palette.Hex("#8fe0c8"), 0.32f);
        ring.Scale = new Vector3(1f, 1f, 0.6f);
    }

    // ===== Лагеря =====

    private void BuildCamp(CampDef camp, int index)
    {
        Vector3 c = V(camp.X, 0, camp.Z);
        var rng = new RandomNumberGenerator { Seed = (ulong)(777 + index * 131) };

        // Утоптанная земля.
        Palette.Cylinder(8.6f, 8.6f, 0.04f, Palette.Hex("#7e6e52"), c + V(0, 0.035f, 0), 26, false, this);
        Palette.Cylinder(5.0f, 5.0f, 0.05f, Palette.Hex("#87765a"), c + V(0, 0.045f, 0), 22, false, this);

        // 1. Кострище с котлом.
        BuildCampfire(c);

        // 2. Большой шатёр (командный).
        AddTent(c + V(-3.6f, 0, -3.3f), new Vector3(3.4f, 2.9f, 4.8f), Palette.Hex("#b7a37e"), c, withPennant: true);
        // 3-4. Малые палатки.
        AddTent(c + V(3.5f, 0, -3.7f), new Vector3(2.4f, 2.0f, 2.8f), Palette.Hex("#a8946f"), c, withPennant: false);
        AddTent(c + V(-4.4f, 0, 2.9f), new Vector3(2.2f, 1.8f, 2.6f), Palette.Hex("#c0ad86"), c, withPennant: false);
        // 5. Навес-кухня со столом.
        BuildCanopy(c + V(4.4f, 0, 2.6f), 0.22f);
        // 6. Сторожевая вышка.
        BuildWatchtower(c + V(-6.3f, 0, -0.3f));
        // 7. Телега.
        BuildCart(c + V(2.7f, 0, 5.7f), 0.38f);
        // 8. Оружейная стойка.
        BuildWeaponRack(c + V(6.3f, 0, -0.5f), Mathf.Pi * 0.5f);
        // 9. Припасы: ящики и бочки.
        BuildSupplies(c + V(-1.2f, 0, 5.3f));
        // 10. Знамя.
        BuildBanner(c + V(0.2f, 0, -6.4f));
        // 11. Поленница.
        BuildWoodpile(c + V(-6.2f, 0, 4.5f), 0.45f);
        // 12. Частокол по периметру с воротами со стороны, ведущей к центру леса.
        BuildPalisade(c, index);
    }

    private void BuildCampfire(Vector3 c)
    {
        for (int i = 0; i < 9; i++)
        {
            float a = i * Mathf.Pi * 2f / 9f;
            Palette.Sphere(0.16f, Palette.Hex("#6f6a63"), c + V(Mathf.Cos(a) * 0.8f, 0.1f, Mathf.Sin(a) * 0.8f), false, this);
        }
        foreach (float rot in new[] { 0.3f, 1.4f, 2.5f })
        {
            Palette.Cylinder(0.09f, 0.1f, 1.25f, Palette.Hex("#5a4029"), c + V(0, 0.16f, 0), 6, false, this).Rotation = V(Mathf.Pi / 2f, rot, 0);
        }
        Palette.Cylinder(0f, 0.42f, 0.95f, Palette.Hex("#ff8a2f"), c + V(0, 0.62f, 0), 8, true, this);
        Palette.Cylinder(0f, 0.24f, 0.7f, Palette.Hex("#ffd35a"), c + V(0.03f, 0.52f, 0.02f), 8, true, this);
        AddChild(new OmniLight3D
        {
            Position = c + V(0, 1.25f, 0),
            LightColor = Palette.Hex("#ff9a4a"),
            LightEnergy = 1.5f,
            OmniRange = 8.5f,
        });
    }

    private MeshInstance3D AddPrism(Node parent, Vector3 size, Color color, Vector3 pos, float rotY = 0f)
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

    private void AddTent(Vector3 pos, Vector3 size, Color color, Vector3 toward, bool withPennant)
    {
        Vector3 dir = toward - pos;
        dir.Y = 0;
        float yaw = Mathf.Atan2(dir.X, dir.Z);
        var node = new Node3D { Position = pos, Rotation = V(0, yaw, 0) };
        AddChild(node);
        AddPrism(node, size, color, V(0, size.Y / 2f, 0));
        // Вход-полог на переднем торце.
        Palette.Box(V(size.X * 0.34f, size.Y * 0.55f, 0.08f), Palette.Hex("#4f4334"), V(0, size.Y * 0.28f, size.Z * 0.5f + 0.05f), false, node);
        // Растяжки-колышки.
        Palette.Cylinder(0.03f, 0.03f, 0.9f, Palette.Hex("#6b5a44"), V(size.X * 0.42f, 0.45f, size.Z * 0.5f + 0.5f), 5, false, node).Rotation = V(0.6f, 0, 0);
        Palette.Cylinder(0.03f, 0.03f, 0.9f, Palette.Hex("#6b5a44"), V(-size.X * 0.42f, 0.45f, size.Z * 0.5f + 0.5f), 5, false, node).Rotation = V(0.6f, 0, 0);
        if (withPennant)
        {
            Palette.Cylinder(0.04f, 0.045f, 1.4f, Palette.Hex("#5a4029"), V(0, size.Y + 0.65f, 0), 5, false, node);
            Palette.Box(V(0.75f, 0.45f, 0.04f), Palette.Hex("#a43c3c"), V(0.4f, size.Y + 1.05f, 0), false, node);
        }
    }

    private void BuildCanopy(Vector3 pos, float rot)
    {
        var node = new Node3D { Position = pos, Rotation = V(0, rot, 0) };
        AddChild(node);
        foreach (float dx in new[] { -1.6f, 1.6f })
        {
            foreach (float dz in new[] { -1.4f, 1.4f })
                Palette.Cylinder(0.07f, 0.08f, 2.35f, Palette.Hex("#6b4f36"), V(dx, 1.17f, dz), 6, false, node);
        }
        var roof = Palette.Box(V(3.8f, 0.12f, 3.4f), Palette.Hex("#7a5c40"), V(0, 2.42f, 0), false, node);
        roof.Rotation = V(0, 0, 0.04f);
        // Стол под навесом.
        Palette.Box(V(1.8f, 0.1f, 0.85f), Palette.Hex("#8a6a45"), V(0.2f, 0.86f, 0.25f), false, node);
        Palette.Box(V(0.12f, 0.82f, 0.7f), Palette.Hex("#6b4f36"), V(-0.5f, 0.42f, 0.25f), false, node);
        Palette.Box(V(0.12f, 0.82f, 0.7f), Palette.Hex("#6b4f36"), V(0.9f, 0.42f, 0.25f), false, node);
        Palette.Cylinder(0.24f, 0.2f, 0.3f, Palette.Hex("#3c3f45"), V(0.2f, 1.06f, 0.25f), 10, false, node);
    }

    private void BuildWatchtower(Vector3 pos)
    {
        var node = new Node3D { Position = pos };
        AddChild(node);
        foreach (float dx in new[] { -0.95f, 0.95f })
        {
            foreach (float dz in new[] { -0.95f, 0.95f })
                Palette.Cylinder(0.09f, 0.13f, 4.2f, Palette.Hex("#6b4f36"), V(dx, 2.1f, dz), 6, false, node);
        }
        Palette.Box(V(3.1f, 0.2f, 3.1f), Palette.Hex("#8a6a45"), V(0, 4.25f, 0), false, node);
        foreach (float s in new[] { -1.45f, 1.45f })
        {
            Palette.Box(V(3.0f, 0.12f, 0.12f), Palette.Hex("#6b4f36"), V(0, 4.85f, s), false, node);
            Palette.Box(V(0.12f, 0.12f, 3.0f), Palette.Hex("#6b4f36"), V(s, 4.85f, 0), false, node);
        }
        AddPrism(node, new Vector3(3.6f, 1.2f, 3.6f), Palette.Hex("#6b4f36"), V(0, 6.0f, 0));
        // Лестница-брус.
        Palette.Box(V(0.5f, 0.12f, 4.6f), Palette.Hex("#7a5c40"), V(0, 2.1f, 2.4f), false, node).Rotation = V(-1.05f, 0, 0);
    }

    private void BuildCart(Vector3 pos, float rot)
    {
        var node = new Node3D { Position = pos, Rotation = V(0, rot, 0) };
        AddChild(node);
        Palette.Box(V(2.0f, 0.35f, 1.15f), Palette.Hex("#8a6a45"), V(0, 0.72f, 0), false, node);
        Palette.Box(V(2.0f, 0.32f, 0.08f), Palette.Hex("#9b7a52"), V(0, 0.98f, 0.56f), false, node);
        Palette.Box(V(2.0f, 0.32f, 0.08f), Palette.Hex("#9b7a52"), V(0, 0.98f, -0.56f), false, node);
        foreach (float sx in new[] { -0.55f, 0.55f })
        {
            foreach (float sz in new[] { -0.66f, 0.66f })
            {
                var wheel = Palette.Cylinder(0.45f, 0.45f, 0.13f, Palette.Hex("#5a4029"), V(sx, 0.46f, sz), 12, false, node);
                wheel.Rotation = V(Mathf.Pi / 2f, 0, 0);
            }
        }
        Palette.Box(V(1.5f, 0.08f, 0.08f), Palette.Hex("#6b4f36"), V(1.7f, 0.7f, 0.35f), false, node);
        Palette.Box(V(1.5f, 0.08f, 0.08f), Palette.Hex("#6b4f36"), V(1.7f, 0.7f, -0.35f), false, node);
    }

    private void BuildWeaponRack(Vector3 pos, float rot)
    {
        var node = new Node3D { Position = pos, Rotation = V(0, rot, 0) };
        AddChild(node);
        Palette.Box(V(0.14f, 1.5f, 0.14f), Palette.Hex("#5a4029"), V(-0.9f, 0.75f, 0), false, node);
        Palette.Box(V(0.14f, 1.5f, 0.14f), Palette.Hex("#5a4029"), V(0.9f, 0.75f, 0), false, node);
        Palette.Box(V(2.0f, 0.12f, 0.14f), Palette.Hex("#5a4029"), V(0, 1.42f, 0), false, node);
        foreach (float wx in new[] { -0.55f, 0.0f, 0.55f })
        {
            var weapon = Palette.Box(V(0.07f, 1.85f, 0.07f), Palette.Hex("#cfd6de"), V(wx, 0.92f, 0.12f), false, node);
            weapon.Rotation = V(0.12f, 0, wx * 0.12f);
        }
    }

    private void BuildSupplies(Vector3 pos)
    {
        var node = new Node3D { Position = pos };
        AddChild(node);
        Palette.Box(V(0.95f, 0.95f, 0.95f), Palette.Hex("#8a6a45"), V(-0.45f, 0.48f, 0), false, node).Rotation = V(0, 0.25f, 0);
        Palette.Box(V(0.8f, 0.8f, 0.8f), Palette.Hex("#9b7a52"), V(0.5f, 0.4f, 0.15f), false, node).Rotation = V(0, -0.2f, 0);
        Palette.Box(V(0.7f, 0.7f, 0.7f), Palette.Hex("#a98960"), V(-0.35f, 1.32f, 0.05f), false, node).Rotation = V(0, 0.5f, 0);
        Palette.Cylinder(0.34f, 0.34f, 0.9f, Palette.Hex("#7a5f42"), V(1.35f, 0.45f, 0.25f), 10, false, node);
        Palette.Cylinder(0.34f, 0.34f, 0.9f, Palette.Hex("#6d553c"), V(-1.25f, 0.45f, 0.35f), 10, false, node);
    }

    private void BuildBanner(Vector3 pos)
    {
        var node = new Node3D { Position = pos };
        AddChild(node);
        Palette.Cylinder(0.06f, 0.07f, 4.8f, Palette.Hex("#5a4029"), V(0, 2.4f, 0), 6, false, node);
        Palette.Box(V(1.6f, 1.0f, 0.06f), Palette.Hex("#a43c3c"), V(0.8f, 3.95f, 0), false, node);
        Palette.Box(V(0.3f, 0.3f, 0.08f), Palette.Hex("#e0c060"), V(0.8f, 3.95f, 0), false, node);
    }

    private void BuildWoodpile(Vector3 pos, float rot)
    {
        var node = new Node3D { Position = pos, Rotation = V(0, rot, 0) };
        AddChild(node);
        float[] ys = { 0.17f, 0.17f, 0.48f };
        int[] counts = { 2, 1, 2 };
        for (int row = 0; row < 3; row++)
        {
            for (int i = 0; i < counts[row]; i++)
            {
                float z = (i - (counts[row] - 1) * 0.5f) * 0.34f;
                var log = Palette.Cylinder(0.16f, 0.16f, 1.7f, Palette.Hex(row == 2 ? "#7a5c3e" : "#6b4f36"), V(0, ys[row], z), 8, false, node);
                log.Rotation = V(0, 0, Mathf.Pi / 2f);
            }
        }
    }

    private void BuildPalisade(Vector3 c, int index)
    {
        const int posts = 18;
        const float radius = 9.1f;
        // Ворота смотрят в сторону внутренних троп (к центру леса / северу).
        Vector3 gateTarget = index == 4 ? new Vector3(0, 0, -20f) : new Vector3(0, 0, -14f);
        float gapAngle = Mathf.Atan2(gateTarget.Z - c.Z, gateTarget.X - c.X);
        for (int i = 0; i < posts; i++)
        {
            float a = i * Mathf.Tau / posts;
            float diff = Mathf.Abs(Mathf.AngleDifference(a, gapAngle));
            if (diff < 0.5f) continue;
            float x = c.X + Mathf.Cos(a) * radius;
            float z = c.Z + Mathf.Sin(a) * radius;
            float h = 2.5f + (i % 3) * 0.18f;
            Palette.Cylinder(0.14f, 0.2f, h, Palette.Hex("#6b4f36"), V(x, h / 2f, z), 6, false, this);
            Palette.Cylinder(0f, 0.18f, 0.38f, Palette.Hex("#7c5d41"), V(x, h + 0.19f, z), 6, false, this);
        }
        // Створки ворот: два столба по краям проёма.
        foreach (float side in new[] { -0.52f, 0.52f })
        {
            float a = gapAngle + side;
            float x = c.X + Mathf.Cos(a) * radius;
            float z = c.Z + Mathf.Sin(a) * radius;
            Palette.Box(V(0.42f, 3.1f, 0.42f), Palette.Hex("#5c4330"), V(x, 1.55f, z), false, this).Rotation = V(0, -a, 0);
            Palette.Box(V(0.55f, 0.32f, 0.55f), Palette.Hex("#7c5d41"), V(x, 3.25f, z), false, this).Rotation = V(0, -a, 0);
        }
    }

    // ===== Горы =====

    private void BuildMountains()
    {
        Color[] rocks = { Palette.Hex("#646a73"), Palette.Hex("#596068"), Palette.Hex("#6f757e"), Palette.Hex("#5f656c") };
        Color snow = Palette.Hex("#dfe5ea");
        var rng = new RandomNumberGenerator { Seed = 90210 };

        // Северная гряда (за логовом).
        for (int i = 0; i < 15; i++)
        {
            float x = -66f + i * 9.4f + rng.RandfRange(-1.4f, 1.4f);
            if (Mathf.Abs(x) < 6.5f) continue;
            float z = -53f - rng.Randf() * 5f;
            AddMountain(x, z, 7.8f + rng.Randf() * 2.2f, 15f + rng.Randf() * 6.5f, rng, rocks, snow, i);
        }
        AddMountain(0f, -57f, 13f, 24f, rng, rocks, snow, 1);

        // Западная гряда.
        for (int i = 0; i < 11; i++)
        {
            float z = -47f + i * 9.4f + rng.RandfRange(-1.4f, 1.4f);
            float x = -55.5f - rng.Randf() * 3.2f;
            AddMountain(x, z, 7.4f + rng.Randf() * 2.0f, 13f + rng.Randf() * 5.5f, rng, rocks, snow, i + 1);
        }
        // Восточная гряда.
        for (int i = 0; i < 11; i++)
        {
            float z = -47f + i * 9.4f + rng.RandfRange(-1.4f, 1.4f);
            float x = 55.5f + rng.Randf() * 3.2f;
            AddMountain(x, z, 7.4f + rng.Randf() * 2.0f, 13f + rng.Randf() * 5.5f, rng, rocks, snow, i + 2);
        }
    }

    private void AddMountain(float x, float z, float baseRadius, float height, RandomNumberGenerator rng, Color[] rocks, Color snow, int colorIndex)
    {
        float rot = rng.Randf() * Mathf.Pi;
        var body = Palette.Cylinder(0f, baseRadius, height, rocks[colorIndex % rocks.Length], V(x, height / 2f - 0.3f, z), 6, false, this);
        body.Rotation = V(0, rot, 0);
        float capH = height * 0.34f;
        var cap = Palette.Cylinder(0f, baseRadius * 0.34f, capH, snow, V(x, height * 0.66f + capH / 2f, z), 6, false, this);
        cap.Rotation = V(0, rot + 0.0f, 0);
    }

    // ===== Деревья, кусты, камни =====

    private void BuildTreesAndRocks()
    {
        var rng = new RandomNumberGenerator { Seed = 1337 };
        var placed = new List<Vector2>();
        int added = 0;
        int attempts = 0;
        while (added < 58 && attempts < 2600)
        {
            attempts++;
            float x = rng.RandfRange(ForestLayout.MinX + 2.5f, ForestLayout.MaxX - 2.5f);
            float z = rng.RandfRange(ForestLayout.MinZ + 2.5f, ForestLayout.MaxZ - 2.5f);
            if (!IsFreeSpot(x, z, 4.2f, placed)) continue;
            AddTree(x, z, 0.82f + rng.Randf() * 0.45f, rng);
            placed.Add(new Vector2(x, z));
            added++;
        }

        // Кусты.
        for (int i = 0; i < 34; i++)
        {
            float x = rng.RandfRange(ForestLayout.MinX + 2f, ForestLayout.MaxX - 2f);
            float z = rng.RandfRange(ForestLayout.MinZ + 2f, ForestLayout.MaxZ - 2f);
            if (!IsFreeSpot(x, z, 1.9f, placed)) continue;
            var bush = Palette.Sphere(0.55f + rng.Randf() * 0.45f, i % 2 == 0 ? Palette.Hex("#4a6b3c") : Palette.Hex("#547a42"), V(x, 0.36f, z), false, this);
            bush.Scale = new Vector3(1.25f, 0.7f, 1.25f);
            placed.Add(new Vector2(x, z));
        }

        // Камни.
        for (int i = 0; i < 22; i++)
        {
            float x = rng.RandfRange(ForestLayout.MinX + 2f, ForestLayout.MaxX - 2f);
            float z = rng.RandfRange(ForestLayout.MinZ + 2f, ForestLayout.MaxZ - 2f);
            if (!IsFreeSpot(x, z, 1.6f, placed)) continue;
            float s = 0.45f + rng.Randf() * 0.7f;
            var rock = Palette.Sphere(s, Palette.Hex("#7d7f82"), V(x, s * 0.42f, z), false, this);
            rock.Scale = new Vector3(1.2f, 0.7f, 1.0f);
            rock.Rotation = V(0, rng.Randf() * 3f, 0.2f);
            placed.Add(new Vector2(x, z));
        }
    }

    private bool IsFreeSpot(float x, float z, float margin, List<Vector2> placed)
    {
        if (!ForestLayout.IsInsidePlayable(x, z, 1.8f)) return false;
        // Не загораживаем подход к логову и стартовую площадку.
        if (Mathf.Abs(x) < 7f && z < -29f) return false;
        if (new Vector2(x, z).DistanceTo(new Vector2(ForestLayout.SpawnX, ForestLayout.SpawnZ)) < 8f) return false;
        if (new Vector2(x, z).DistanceTo(new Vector2(ForestLayout.ExitX, ForestLayout.ExitZ)) < 8f) return false;
        // Тропы.
        float pathDist = DistanceToPath(x, z, out float halfWidth);
        if (pathDist < halfWidth + 2.4f) return false;
        // Лагеря (включая частокол).
        foreach (CampDef camp in ForestLayout.Camps)
        {
            if (new Vector2(x - camp.X, z - camp.Z).Length() < 11.2f + margin * 0.3f) return false;
        }
        foreach (Vector2 p in placed)
        {
            if (p.DistanceTo(new Vector2(x, z)) < margin + 0.9f) return false;
        }
        return true;
    }

    private void AddTree(float x, float z, float scale, RandomNumberGenerator rng, bool backdrop = false)
    {
        var tree = new Node3D { Position = V(x, 0, z), Rotation = V(0, rng.Randf() * 6.28f, 0) };
        AddChild(tree);
        Palette.Cylinder(0.22f * scale, 0.34f * scale, 2.6f * scale, backdrop ? Palette.Hex("#4c4034") : Palette.Hex("#5c4631"), V(0, 1.3f * scale, 0), 6, false, tree);
        Color[] greens = backdrop
            ? new[] { Palette.Hex("#34513a"), Palette.Hex("#3b5a3e"), Palette.Hex("#2f4a35") }
            : new[] { Palette.Hex("#3c5e35"), Palette.Hex("#44693b"), Palette.Hex("#36562f") };
        float[] ys = { 2.7f, 3.9f, 5.0f };
        float[] radii = { 1.65f, 1.3f, 0.9f };
        for (int i = 0; i < 3; i++)
        {
            Palette.Cylinder(0f, radii[i] * scale, 2.2f * scale, greens[i], V(0, ys[i] * scale, 0), 7, false, tree);
        }
    }
}
