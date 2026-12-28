using System.Collections.Generic;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>Серый бокс леса: одна большая зона с пятью лагерями людей и аркой выхода.</summary>
public partial class ForestWorld : Node3D
{
    private readonly List<(Vector3 a, Vector3 b, float width)> _paths = new();

    public override void _Ready()
    {
        BuildEnvironment();
        BuildGround();
        BuildPaths();
        BuildExitArch();
        BuildCamps();
        BuildTreesAndRocks();
    }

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

    private static Vector3 V(float x, float y, float z) => new(x, y, z);

    private void BuildGround()
    {
        Palette.Box(V(78, 0.5f, 78), Palette.Hex("#5b7745"), V(0, -0.25f, 0), false, this);
        var rng = new RandomNumberGenerator { Seed = 2024 };
        // Травяные пятна для разнообразия
        for (int i = 0; i < 26; i++)
        {
            float a = rng.Randf() * Mathf.Pi * 2f;
            float r = 6f + rng.Randf() * 24f;
            float radius = 2.5f + rng.Randf() * 4f;
            Color c = i % 3 == 0 ? Palette.Hex("#66824c") : (i % 3 == 1 ? Palette.Hex("#527040") : Palette.Hex("#6c8a52"));
            var mi = Palette.Cylinder(radius, radius, 0.03f, c, V(Mathf.Cos(a) * r, 0.012f + i * 0.0006f, Mathf.Sin(a) * r), 18, false, this);
        }
    }

    private void BuildPaths()
    {
        Vector3 spawn = V(ForestLayout.SpawnX, 0, ForestLayout.SpawnZ - 1.5f);
        Vector3 hub = V(0, 0, 2f);
        _paths.Add((spawn, hub, 3.6f));
        foreach (CampDef camp in ForestLayout.Camps)
        {
            Vector3 c = V(camp.X, 0, camp.Z);
            _paths.Add((hub, c, 2.6f));
        }
        foreach (var (a, b, width) in _paths)
        {
            Vector3 d = b - a;
            float len = new Vector2(d.X, d.Z).Length();
            float angle = Mathf.Atan2(d.X, d.Z);
            var mi = Palette.Box(V(width, 0.04f, len), Palette.Hex("#8e7a56"), (a + b) * 0.5f + V(0, 0.03f, 0), false, this);
            mi.Rotation = V(0, angle, 0);
        }
    }

    private float DistanceToPath(float x, float z)
    {
        float best = 999f;
        Vector2 p = new(x, z);
        foreach (var (a, b, _) in _paths)
        {
            Vector2 pa = new(a.X, a.Z);
            Vector2 pb = new(b.X, b.Z);
            Vector2 ab = pb - pa;
            float t = Mathf.Clamp((p - pa).Dot(ab) / ab.LengthSquared(), 0f, 1f);
            Vector2 closest = pa + ab * t;
            best = Mathf.Min(best, p.DistanceTo(closest));
        }
        return best;
    }

    private void BuildExitArch()
    {
        Vector3 c = V(ForestLayout.ExitX, 0, ForestLayout.ExitZ);
        Color stone = Palette.Hex("#8a8f96");
        Color stoneDark = Palette.Hex("#6f747b");
        Palette.Box(V(0.85f, 3.4f, 0.85f), stone, c + V(-1.6f, 1.7f, 0), false, this);
        Palette.Box(V(0.85f, 3.4f, 0.85f), stone, c + V(1.6f, 1.7f, 0), false, this);
        Palette.Box(V(4.4f, 0.75f, 1.0f), stoneDark, c + V(0, 3.65f, 0), false, this);
        Palette.Box(V(5.1f, 0.25f, 1.2f), stone, c + V(0, 4.15f, 0), false, this);
        // Светящийся камень-портал
        Palette.Sphere(0.28f, Palette.Hex("#8fe0c8"), c + V(0, 3.1f, 0), true, this);
        var light = new OmniLight3D
        {
            Position = c + V(0, 2.6f, 0.6f),
            LightColor = Palette.Hex("#8fe0c8"),
            LightEnergy = 1.4f,
            OmniRange = 6f,
        };
        AddChild(light);
        var ring = Palette.Cylinder(1.7f, 1.7f, 0.04f, Palette.Hex("#8fe0c8"), c + V(0, 0.05f, -0.8f), 24, true, this);
        ring.Scale = new Vector3(1f, 1f, 0.6f);
    }

    private void BuildCamps()
    {
        var rng = new RandomNumberGenerator { Seed = 777 };
        foreach (CampDef camp in ForestLayout.Camps)
        {
            Vector3 c = V(camp.X, 0, camp.Z);
            // Утоптанная земля
            Palette.Cylinder(4.4f, 4.4f, 0.05f, Palette.Hex("#7e6e52"), c + V(0, 0.028f, 0), 20, false, this);

            // Кострище в центре
            for (int i = 0; i < 7; i++)
            {
                float a = i * Mathf.Pi * 2f / 7f;
                Palette.Sphere(0.15f, Palette.Hex("#6f6a63"), c + V(Mathf.Cos(a) * 0.55f, 0.1f, Mathf.Sin(a) * 0.55f), false, this);
            }
            foreach (float rot in new[] { 0.3f, 1.5f })
            {
                Palette.Cylinder(0.09f, 0.1f, 0.95f, Palette.Hex("#5a4029"), c + V(0, 0.16f, 0), 6, false, this).Rotation = V(Mathf.Pi / 2f, rot, 0);
            }
            Palette.Cylinder(0f, 0.3f, 0.8f, Palette.Hex("#ff8a2f"), c + V(0, 0.48f, 0), 7, true, this);
            Palette.Cylinder(0f, 0.16f, 0.55f, Palette.Hex("#ffd35a"), c + V(0.03f, 0.42f, 0.02f), 7, true, this);
            AddChild(new OmniLight3D
            {
                Position = c + V(0, 1.1f, 0),
                LightColor = Palette.Hex("#ff9a4a"),
                LightEnergy = 1.25f,
                OmniRange = 6.5f,
            });

            // Палатки
            Vector3[] tentPositions = { c + V(-2.6f, 0, -1.9f), c + V(2.7f, 0, -1.6f) };
            foreach (Vector3 tp in tentPositions)
            {
                var tent = new MeshInstance3D
                {
                    Mesh = new PrismMesh { Size = new Vector3(2.3f, 1.9f, 2.7f), LeftToRight = 0.5f },
                    MaterialOverride = Palette.Mat(Palette.Hex("#b7a37e")),
                    Position = tp + V(0, 0.95f, 0),
                    RotationDegrees = new Vector3(0, rng.RandfRange(-35f, 35f), 0),
                    CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
                };
                AddChild(tent);
                Palette.Box(V(0.5f, 1.1f, 0.06f), Palette.Hex("#5e5140"), tp + V(0, 0.55f, 1.35f), false, this);
            }

            // Ящики и бочка
            Palette.Box(V(0.9f, 0.9f, 0.9f), Palette.Hex("#8a6a45"), c + V(3.4f, 0.45f, 1.6f), false, this).Rotation = V(0, 0.3f, 0);
            Palette.Box(V(0.7f, 0.7f, 0.7f), Palette.Hex("#9b7a52"), c + V(3.5f, 1.25f, 1.55f), false, this).Rotation = V(0, -0.2f, 0);
            Palette.Cylinder(0.42f, 0.42f, 1.0f, Palette.Hex("#7a5f42"), c + V(-3.7f, 0.5f, 1.2f), 10, false, this);

            // Знамя
            Vector3 flag = c + V(0.0f, 0, -4.0f);
            Palette.Cylinder(0.06f, 0.07f, 4.0f, Palette.Hex("#5a4029"), flag + V(0, 2.0f, 0), 6, false, this);
            Palette.Box(V(1.5f, 0.95f, 0.05f), Palette.Hex("#a43c3c"), flag + V(0.8f, 3.35f, 0), false, this);
            Palette.Box(V(0.3f, 0.3f, 0.06f), Palette.Hex("#e0c060"), flag + V(0.8f, 3.35f, -0.01f), false, this);

            // Дополнительные детали по типу лагеря
            if (camp.Id == "palisade")
            {
                for (int i = 0; i < 22; i++)
                {
                    float a = i * Mathf.Pi * 2f / 22f;
                    // ворота со стороны тропы (на юг, +Z)
                    float deg = Mathf.RadToDeg(a);
                    if (deg > 68f && deg < 112f) continue;
                    float r = 5.0f;
                    Vector3 p = c + V(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r);
                    float h = 2.3f + (i % 3) * 0.18f;
                    Palette.Cylinder(0.16f, 0.2f, h, Palette.Hex("#6b4f36"), p + V(0, h / 2f, 0), 7, false, this);
                    Palette.Cylinder(0f, 0.2f, 0.4f, Palette.Hex("#7c5d41"), p + V(0, h + 0.2f, 0), 7, false, this);
                }
                Vector3 gateL = c + V(-1.7f, 0, 4.9f);
                Vector3 gateR = c + V(1.7f, 0, 4.9f);
                Palette.Box(V(0.5f, 3.0f, 0.5f), Palette.Hex("#6b4f36"), gateL + V(0, 1.5f, 0), false, this);
                Palette.Box(V(0.5f, 3.0f, 0.5f), Palette.Hex("#6b4f36"), gateR + V(0, 1.5f, 0), false, this);
                Palette.Box(V(4.4f, 0.4f, 0.5f), Palette.Hex("#7c5d41"), c + V(0, 3.1f, 4.9f), false, this);
            }
            else if (camp.Id == "archer_post")
            {
                // Сторожевая вышка
                Vector3 t = c + V(-3.6f, 0, -2.8f);
                foreach (float dx in new[] { -0.9f, 0.9f })
                {
                    foreach (float dz in new[] { -0.9f, 0.9f })
                        Palette.Cylinder(0.1f, 0.13f, 3.2f, Palette.Hex("#6b4f36"), t + V(dx, 1.6f, dz), 6, false, this);
                }
                Palette.Box(V(2.6f, 0.18f, 2.6f), Palette.Hex("#8a6a45"), t + V(0, 3.2f, 0), false, this);
                foreach (float dx in new[] { -1.2f, 1.2f })
                {
                    Palette.Box(V(0.1f, 0.9f, 0.1f), Palette.Hex("#6b4f36"), t + V(dx, 3.7f, 1.2f), false, this);
                }
                Palette.Box(V(2.6f, 0.1f, 0.1f), Palette.Hex("#6b4f36"), t + V(0, 4.0f, 1.2f), false, this);
            }
        }
    }

    private void BuildTreesAndRocks()
    {
        var rng = new RandomNumberGenerator { Seed = 1337 };
        var placed = new List<Vector2>();

        // Плотное кольцо по периметру
        for (int i = 0; i < 64; i++)
        {
            float a = i * Mathf.Pi * 2f / 64f + rng.RandfRange(-0.03f, 0.03f);
            float r = 29.5f + rng.Randf() * 2.6f;
            float x = Mathf.Cos(a) * r;
            float z = Mathf.Sin(a) * r;
            if (Mathf.Abs(x) < 4.5f && z > 24f) continue; // проход к арке
            AddTree(x, z, 0.95f + rng.Randf() * 0.35f, rng);
            placed.Add(new Vector2(x, z));
        }

        // Деревья внутри зоны (не на тропах, не в лагерях)
        int attempts = 0;
        int added = 0;
        while (added < 34 && attempts < 300)
        {
            attempts++;
            float a = rng.Randf() * Mathf.Pi * 2f;
            float r = 8f + rng.Randf() * 19f;
            float x = Mathf.Cos(a) * r;
            float z = Mathf.Sin(a) * r;
            if (!IsFreeSpot(x, z, 4.6f, placed)) continue;
            AddTree(x, z, 0.8f + rng.Randf() * 0.4f, rng);
            placed.Add(new Vector2(x, z));
            added++;
        }

        // Кусты и камни
        for (int i = 0; i < 26; i++)
        {
            float a = rng.Randf() * Mathf.Pi * 2f;
            float r = 6f + rng.Randf() * 23f;
            float x = Mathf.Cos(a) * r;
            float z = Mathf.Sin(a) * r;
            if (!IsFreeSpot(x, z, 1.6f, placed)) continue;
            var bush = Palette.Sphere(0.55f + rng.Randf() * 0.45f, i % 2 == 0 ? Palette.Hex("#4a6b3c") : Palette.Hex("#547a42"), V(x, 0.38f, z), false, this);
            bush.Scale = new Vector3(1.25f, 0.72f, 1.25f);
            placed.Add(new Vector2(x, z));
        }
        for (int i = 0; i < 20; i++)
        {
            float a = rng.Randf() * Mathf.Pi * 2f;
            float r = 7f + rng.Randf() * 22f;
            float x = Mathf.Cos(a) * r;
            float z = Mathf.Sin(a) * r;
            if (!IsFreeSpot(x, z, 1.8f, placed)) continue;
            float s = 0.45f + rng.Randf() * 0.7f;
            var rock = Palette.Sphere(s, Palette.Hex("#7d7f82"), V(x, s * 0.45f, z), false, this);
            rock.Scale = new Vector3(1.2f, 0.7f, 1.0f);
            rock.Rotation = V(0, rng.Randf() * 3f, 0.2f);
            placed.Add(new Vector2(x, z));
        }
    }

    private bool IsFreeSpot(float x, float z, float margin, List<Vector2> placed)
    {
        if (DistanceToPath(x, z) < 2.4f + margin * 0.25f) return false;
        if (Vector2.Zero.DistanceTo(new Vector2(x - ForestLayout.SpawnX, z - ForestLayout.SpawnZ)) < 5.5f) return false;
        if (Vector2.Zero.DistanceTo(new Vector2(x - ForestLayout.ExitX, z - ForestLayout.ExitZ)) < 5f) return false;
        foreach (CampDef camp in ForestLayout.Camps)
        {
            if (new Vector2(x - camp.X, z - camp.Z).Length() < 6.5f + margin) return false;
        }
        foreach (Vector2 p in placed)
        {
            if (p.DistanceTo(new Vector2(x, z)) < 2.2f + margin * 0.35f) return false;
        }
        return true;
    }

    private void AddTree(float x, float z, float scale, RandomNumberGenerator rng)
    {
        var tree = new Node3D { Position = V(x, 0, z), Rotation = V(0, rng.Randf() * 6.28f, 0) };
        AddChild(tree);
        Palette.Cylinder(0.22f * scale, 0.34f * scale, 2.6f * scale, Palette.Hex("#5c4631"), V(0, 1.3f * scale, 0), 7, false, tree);
        Color[] greens = { Palette.Hex("#3c5e35"), Palette.Hex("#44693b"), Palette.Hex("#36562f") };
        float[] ys = { 2.7f, 3.9f, 5.0f };
        float[] radii = { 1.65f, 1.3f, 0.9f };
        for (int i = 0; i < 3; i++)
        {
            Palette.Cylinder(0f, radii[i] * scale, 2.2f * scale, greens[i], V(0, ys[i] * scale, 0), 8, false, tree);
        }
    }
}
