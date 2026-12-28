using System.Collections.Generic;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>
/// Серый бокс леса: большая зона (~164×145 м), горы с севера, запада и востока с логовом в северной горе,
/// река на юге и недостижимый лес за ней, пять укреплённых лагерей-крепостей с двухуровневой архитектурой
/// (земля + деревянный помост/мостки/площадки на высоте 2.6 м, соединённые пандусами).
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
        BuildTerrainMesh();

        // Река на юге: водная гладь в вырытой долине (рельеф опускается к руслу).
        float riverZ = ForestLayout.RiverCenterZ;
        float waterCenterY = Terrain.WaterY - 0.06f;
        Palette.Box(V(210, 0.12f, ForestLayout.RiverHalfWidth * 2f + 2f), Palette.Hex("#3c6b99"), V(0, waterCenterY, riverZ), false, this);
        var rng = new RandomNumberGenerator { Seed = 2024 };
        for (int i = 0; i < 16; i++)
        {
            float x = rng.RandfRange(-96f, 96f);
            float z = riverZ + rng.RandfRange(-3.4f, 3.4f);
            float w = 8f + rng.Randf() * 16f;
            Palette.Box(V(w, 0.03f, 0.3f), Palette.Hex("#79add6"), V(x, Terrain.WaterY + 0.015f, z), false, this);
        }
    }

    /// <summary>Сетка рельефа с вершинами, нормалями и цветами + коллизия по тем же треугольникам.</summary>
    private void BuildTerrainMesh()
    {
        const float step = 1.25f;
        const float xMin = -100f, xMax = 100f, zMin = -92f, zMax = 126.25f;
        const float eps = 0.7f;
        int nx = Mathf.RoundToInt((xMax - xMin) / step) + 1;
        int nz = Mathf.RoundToInt((zMax - zMin) / step) + 1;
        var verts = new Vector3[nx * nz];
        var normals = new Vector3[nx * nz];
        var colors = new Color[nx * nz];
        for (int iz = 0; iz < nz; iz++)
        {
            float z = zMin + iz * step;
            for (int ix = 0; ix < nx; ix++)
            {
                float x = xMin + ix * step;
                float h = Terrain.Height(x, z);
                float dhdx = (Terrain.Height(x + eps, z) - Terrain.Height(x - eps, z)) / (2f * eps);
                float dhdz = (Terrain.Height(x, z + eps) - Terrain.Height(x, z - eps)) / (2f * eps);
                Vector3 n = new Vector3(-dhdx, 1f, -dhdz).Normalized();
                int idx = iz * nx + ix;
                verts[idx] = new Vector3(x, h, z);
                normals[idx] = n;
                colors[idx] = TerrainVertexColor(x, z, h, 1f - n.Y);
            }
        }
        var indices = new List<int>((nx - 1) * (nz - 1) * 6);
        for (int iz = 0; iz < nz - 1; iz++)
        {
            for (int ix = 0; ix < nx - 1; ix++)
            {
                int a = iz * nx + ix;
                int b = a + 1;
                int c = a + nx;
                int d = c + 1;
                // Godot: лицевая сторона — по часовой стрелке (вид сверху).
                indices.Add(a); indices.Add(b); indices.Add(c);
                indices.Add(b); indices.Add(d); indices.Add(c);
            }
        }

        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = verts;
        arrays[(int)Mesh.ArrayType.Normal] = normals;
        arrays[(int)Mesh.ArrayType.Color] = colors;
        arrays[(int)Mesh.ArrayType.Index] = indices.ToArray();
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        var mat = new StandardMaterial3D
        {
            VertexColorUseAsAlbedo = true,
            VertexColorIsSrgb = true,
            Roughness = 0.96f,
            Metallic = 0f,
        };
        AddChild(new MeshInstance3D
        {
            Mesh = mesh,
            MaterialOverride = mat,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        });

        // Коллизия — та же триангулированная поверхность.
        var faces = new Vector3[indices.Count];
        for (int i = 0; i < indices.Count; i++) faces[i] = verts[indices[i]];
        var shape = new ConcavePolygonShape3D { BackfaceCollision = false };
        shape.SetFaces(faces);
        var body = new StaticBody3D { Name = "TerrainCollider" };
        body.AddChild(new CollisionShape3D { Shape = shape });
        AddChild(body);
    }

    private static Color TerrainVertexColor(float x, float z, float h, float slope)
    {
        Color low = Palette.Hex("#46653a");
        Color mid = Palette.Hex("#5f7d48");
        Color high = Palette.Hex("#7b9157");
        Color grass = h < 0.8f
            ? low.Lerp(mid, Mathf.Clamp(h / 0.8f, 0f, 1f))
            : mid.Lerp(high, Mathf.Clamp((h - 0.8f) / 2.4f, 0f, 1f));
        float variation = 0.93f + 0.07f * Mathf.Sin(x * 0.21f + 0.4f) * Mathf.Cos(z * 0.17f - 0.8f) + 0.03f * Mathf.Sin((x + z) * 0.37f);
        grass = new Color(grass.R * variation, grass.G * variation, grass.B * variation);
        Color c = grass;
        Color sand = Palette.Hex("#9a8a66");
        Color mud = Palette.Hex("#6b6450");
        Color rock = Palette.Hex("#7d7666");
        if (h < 0.18f)
        {
            float k = Mathf.Clamp((0.18f - h) / 0.5f, 0f, 1f);
            c = c.Lerp(sand, k);
        }
        if (h < Terrain.WaterY + 0.02f)
        {
            float k = Mathf.Clamp((Terrain.WaterY + 0.02f - h) / 0.35f, 0f, 1f);
            c = c.Lerp(mud, k);
        }
        if (slope > 0.10f)
        {
            float k = Mathf.Clamp((slope - 0.10f) / 0.22f, 0f, 0.75f);
            c = c.Lerp(rock, k);
        }
        return c;
    }

    /// <summary>Ленты, повторяющие рельеф: тропы и ручей в овраге.</summary>
    private void AddRibbonMesh(List<(List<Vector2> pts, float halfWidth)> strips, float yOffset, Color color, float roughness)
    {
        var verts = new List<Vector3>();
        var normals = new List<Vector3>();
        var colors = new List<Color>();
        var indices = new List<int>();
        foreach (var (pts, halfWidth) in strips)
        {
            if (pts.Count < 2) continue;
            int baseIndex = verts.Count;
            for (int i = 0; i < pts.Count; i++)
            {
                Vector2 prev = pts[Mathf.Max(0, i - 1)];
                Vector2 next = pts[Mathf.Min(pts.Count - 1, i + 1)];
                Vector2 tan = next - prev;
                if (tan.LengthSquared() < 1e-6f) tan = new Vector2(0, 1);
                tan = tan.Normalized();
                Vector2 perp = new Vector2(-tan.Y, tan.X) * halfWidth;
                Vector2 l = pts[i] + perp;
                Vector2 r = pts[i] - perp;
                verts.Add(new Vector3(l.X, Terrain.Height(l.X, l.Y) + yOffset, l.Y));
                verts.Add(new Vector3(r.X, Terrain.Height(r.X, r.Y) + yOffset, r.Y));
                normals.Add(Vector3.Up);
                normals.Add(Vector3.Up);
                float v = 0.94f + 0.06f * Mathf.Sin(pts[i].X * 0.3f + pts[i].Y * 0.2f);
                Color c = new Color(color.R * v, color.G * v, color.B * v);
                colors.Add(c);
                colors.Add(c);
                if (i < pts.Count - 1)
                {
                    int a = baseIndex + i * 2;
                    indices.Add(a); indices.Add(a + 1); indices.Add(a + 2);
                    indices.Add(a + 1); indices.Add(a + 3); indices.Add(a + 2);
                }
            }
        }
        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = verts.ToArray();
        arrays[(int)Mesh.ArrayType.Normal] = normals.ToArray();
        arrays[(int)Mesh.ArrayType.Color] = colors.ToArray();
        arrays[(int)Mesh.ArrayType.Index] = indices.ToArray();
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        var mat = new StandardMaterial3D
        {
            VertexColorUseAsAlbedo = true,
            VertexColorIsSrgb = true,
            Roughness = roughness,
            Metallic = 0f,
        };
        AddChild(new MeshInstance3D
        {
            Mesh = mesh,
            MaterialOverride = mat,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        });
    }

    private void BuildBackdropForest()
    {
        // Дальняя стена леса (земля за рекой — часть рельефа).
        Palette.Box(V(214, 17f, 2.6f), Palette.Hex("#39523a"), V(0, 8.6f, 130), false, this);
        var rng = new RandomNumberGenerator { Seed = 4815 };
        for (int row = 0; row < 3; row++)
        {
            for (int i = 0; i < 20; i++)
            {
                float x = -95f + i * 10.0f + (row % 2 == 0 ? 0f : 5.0f) + rng.RandfRange(-1.8f, 1.8f);
                if (x > 97f) continue;
                float z = ForestLayout.BackdropForestMinZ + 2.6f + row * 8.8f + rng.RandfRange(-1.6f, 1.6f);
                AddTree(x, z, 1.25f + rng.Randf() * 0.55f, rng, backdrop: true);
            }
        }
    }

    // ===== Тропы =====

    private void BuildPaths()
    {
        _paths.Clear();
        Vector3 mouth = V(ForestLayout.SpawnX, 0, ForestLayout.SpawnZ - 2.0f);
        Vector3 hub = V(ForestLayout.HubX, 0, ForestLayout.HubZ);
        Vector3 c1 = V(ForestLayout.Camps[0].X, 0, ForestLayout.Camps[0].Z);
        Vector3 c2 = V(ForestLayout.Camps[1].X, 0, ForestLayout.Camps[1].Z);
        Vector3 c3 = V(ForestLayout.Camps[2].X, 0, ForestLayout.Camps[2].Z);
        Vector3 c4 = V(ForestLayout.Camps[3].X, 0, ForestLayout.Camps[3].Z);
        Vector3 c5 = V(ForestLayout.Camps[4].X, 0, ForestLayout.Camps[4].Z);

        _paths.Add((mouth, hub, 4.4f));
        _paths.Add((hub, c5, 4.0f));
        _paths.Add((hub, c1, 3.0f));
        _paths.Add((hub, c2, 3.0f));
        _paths.Add((c5, c4, 2.8f));
        _paths.Add((c5, c3, 2.8f));
        _paths.Add((c2, c3, 2.6f));
        _paths.Add((c1, c4, 2.6f));

        BuildTrailRibbons();
    }

    /// <summary>Ленты троп и ручья, повторяющие рельеф.</summary>
    private void BuildTrailRibbons()
    {
        var trails = new List<(List<Vector2> pts, float halfWidth)>();
        foreach (var (a, b, width) in _paths)
        {
            var pts = new List<Vector2>();
            float len = new Vector2(b.X - a.X, b.Z - a.Z).Length();
            int n = Mathf.Max(1, Mathf.CeilToInt(len / 2.5f));
            for (int i = 0; i <= n; i++)
            {
                float t = i / (float)n;
                pts.Add(new Vector2(a.X + (b.X - a.X) * t, a.Z + (b.Z - a.Z) * t));
            }
            trails.Add((pts, width * 0.5f));
        }
        AddRibbonMesh(trails, 0.055f, Palette.Hex("#8e7a56"), 0.95f);

        // Ручей на дне восточного оврага (течёт к реке).
        var stream = new List<Vector2>();
        for (int i = 0; i <= 70; i++)
        {
            var p = Terrain.SamplePolyline(Terrain.RavineEast, i / 70f);
            stream.Add(new Vector2(p.x, p.z));
        }
        AddRibbonMesh(new List<(List<Vector2>, float)> { (stream, 0.85f) }, 0.07f, Palette.Hex("#3f75a6"), 0.3f);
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
        Palette.Box(V(18, 11, 3.4f), Palette.Hex("#565b64"), V(0, 5.4f, z - 2.4f), false, this);
        Palette.Box(V(5.6f, 7.8f, 2.8f), Palette.Hex("#626871"), V(-7.6f, 3.8f, z - 0.6f), false, this).Rotation = V(0, 0.25f, 0.08f);
        Palette.Box(V(5.6f, 7.8f, 2.8f), Palette.Hex("#5d636c"), V(7.6f, 3.8f, z - 0.6f), false, this).Rotation = V(0, -0.25f, -0.08f);
        Palette.Box(V(4.0f, 4.5f, 0.25f), Palette.Hex("#050608"), V(0, 2.15f, z + 0.3f), true, this);
        Color stone = Palette.Hex("#7c828a");
        Color stoneDark = Palette.Hex("#666c75");
        Palette.Box(V(1.05f, 4.9f, 1.15f), stone, V(-2.5f, 2.45f, z + 0.85f), false, this);
        Palette.Box(V(1.05f, 4.9f, 1.15f), stone, V(2.5f, 2.45f, z + 0.85f), false, this);
        Palette.Box(V(6.8f, 1.05f, 1.3f), stoneDark, V(0, 5.05f, z + 0.85f), false, this);
        Palette.Box(V(2.7f, 0.6f, 1.25f), stone, V(0, 5.85f, z + 0.85f), false, this);
        Palette.Sphere(0.28f, Palette.Hex("#8fe0c8"), V(0, 4.35f, z + 1.5f), true, this);
        AddChild(new OmniLight3D
        {
            Position = V(0, 3.7f, z + 2.5f),
            LightColor = Palette.Hex("#8fe0c8"),
            LightEnergy = 1.5f,
            OmniRange = 9f,
        });
        var ring = Palette.Cylinder(2.0f, 2.0f, 0.04f, Palette.Hex("#8fe0c8"), V(0, 0.06f, ForestLayout.ExitZ + 0.2f), 26, true, this);
        ring.MaterialOverride = Palette.Unshaded(Palette.Hex("#8fe0c8"), 0.32f);
        ring.Scale = new Vector3(1f, 1f, 0.6f);
    }

    // ===== Лагеря-крепости =====

    private void AddBoxShape(StaticBody3D body, Vector3 pos, Vector3 size, float pitchX = 0f)
    {
        body.AddChild(new CollisionShape3D
        {
            Shape = new BoxShape3D { Size = size },
            Position = pos,
            Rotation = new Vector3(pitchX, 0f, 0f),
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

    private void BuildCamp(CampDef camp, int index)
    {
        // Корень лагеря: локальные координаты (X — вбок, +Z — к воротам, -Z — к помосту).
        var root = new Node3D { Position = V(camp.X, 0, camp.Z), Rotation = V(0, camp.Yaw, 0) };
        AddChild(root);
        var body = new StaticBody3D { Name = "FortColliders" };
        root.AddChild(body);

        // Утоптанная земля.
        Palette.Cylinder(17.2f, 17.2f, 0.04f, Palette.Hex("#7e6e52"), V(0, 0.035f, 0), 32, false, root);
        Palette.Cylinder(9.0f, 9.0f, 0.05f, Palette.Hex("#87765a"), V(0, 0.045f, 0), 26, false, root);

        BuildDeck(root, body);
        BuildRamps(root, body);
        BuildSideWalkways(root, body);
        BuildCourtyard(root, body);
        BuildPalisade(root, body);
    }

    /// <summary>Приподнятый деревянный помост (16×9 м, верх на высоте 2.6 м) с командным шатром.</summary>
    private void BuildDeck(Node3D root, StaticBody3D body)
    {
        // Опоры.
        foreach (float px in new[] { -7.5f, -3.2f, 3.2f, 7.5f })
        {
            foreach (float pz in new[] { -2.0f, -10.0f })
            {
                Palette.Cylinder(0.2f, 0.26f, 2.45f, Palette.Hex("#5c4330"), V(px, 1.22f, pz), 6, false, root);
            }
        }
        // Основание и доски настила.
        Palette.Box(V(16f, 0.3f, 9f), Palette.Hex("#6b4f36"), V(0, 2.45f, -6.0f), false, root);
        for (int i = 0; i < 8; i++)
        {
            Color plank = i % 2 == 0 ? Palette.Hex("#9b7a52") : Palette.Hex("#8f6f49");
            Palette.Box(V(1.95f, 0.05f, 8.94f), plank, V(-7.0f + i * 2.0f, 2.625f, -6.0f), false, root);
        }
        // Передняя балка.
        Palette.Box(V(16.2f, 0.4f, 0.28f), Palette.Hex("#5c4330"), V(0, 2.42f, -1.44f), false, root);
        AddBoxShape(body, V(0, 2.45f, -6.0f), V(16f, 0.3f, 9f));

        // Командный шатёр на помосте (с коллизией).
        AddPrism(root, V(ForestLayout.TentHalfWidth * 2f, 3.4f, 4.4f), Palette.Hex("#b7a37e"), V(0, ForestLayout.DeckTopY + 1.7f, -8.0f));
        Palette.Box(V(1.4f, 2.2f, 0.09f), Palette.Hex("#4f4334"), V(0, ForestLayout.DeckTopY + 1.1f, -5.76f), false, root);
        Palette.Box(V(2.4f, 0.35f, 0.09f), Palette.Hex("#e0c060"), V(0, ForestLayout.DeckTopY + 2.55f, -5.76f), false, root);
        Palette.Cylinder(0.04f, 0.05f, 1.5f, Palette.Hex("#5a4029"), V(0, ForestLayout.DeckTopY + 3.4f + 0.75f, -8.0f), 5, false, root);
        Palette.Box(V(0.9f, 0.5f, 0.05f), Palette.Hex("#a43c3c"), V(0.45f, ForestLayout.DeckTopY + 3.4f + 1.15f, -8.0f), false, root);
        AddBoxShape(body, V(0, ForestLayout.DeckTopY + 1.45f, -8.0f), V(ForestLayout.TentHalfWidth * 2f - 0.2f, 2.9f, 4.2f));

        // Перила помоста (с коллизиями): проёмы под пандусы и мостки.
        float top = ForestLayout.DeckTopY;
        RailZ(root, body, -10.42f, -8f, 8f, top);          // задний край
        RailX(root, body, -7.92f, -10.4f, -6.62f, top);     // левый бок до мостков
        RailX(root, body, -7.92f, -4.58f, -1.58f, top);     // левый бок после мостков
        RailX(root, body, 7.92f, -10.4f, -6.62f, top);
        RailX(root, body, 7.92f, -4.58f, -1.58f, top);
        RailZ(root, body, -1.58f, -7.9f, -6.95f, top);      // передний край: простенки у пандусов
        RailZ(root, body, -1.58f, -4.05f, 4.05f, top);
        RailZ(root, body, -1.58f, 6.95f, 7.9f, top);

        // Знамя на помосте.
        BuildBanner(root, V(-7.4f, top, -9.6f));
        BuildBanner(root, V(7.4f, top, -9.6f));
    }

    private void BuildRamps(Node3D root, StaticBody3D body)
    {
        float rise = ForestLayout.DeckTopY;
        float run = ForestLayout.RampBottomZ - ForestLayout.RampTopZ;
        float length = Mathf.Sqrt(rise * rise + run * run);
        float beta = Mathf.Atan2(rise, run);
        // Центр плиты пандуса смещён так, чтобы ВЕРХНЯЯ грань шла ровно от земли (z=3.1, y=0) к помосту (z=-1.5, y=2.6).
        float halfThick = 0.1f;
        float rampCy = 1.3f - halfThick * Mathf.Cos(beta);
        float rampCz = 0.8f - halfThick * Mathf.Sin(beta);
        foreach (float xc in new[] { -ForestLayout.RampCenterX, ForestLayout.RampCenterX })
        {
            var ramp = new Node3D { Position = V(xc, rampCy, rampCz), Rotation = V(beta, 0, 0) };
            root.AddChild(ramp);
            for (int i = 0; i < 3; i++)
            {
                Color plank = i % 2 == 0 ? Palette.Hex("#8f6f49") : Palette.Hex("#9b7a52");
                Palette.Box(V(0.9f, 0.16f, length), plank, V(-0.92f + i * 0.92f, 0, 0), false, ramp);
            }
            // Боковые тетивы и низкие бортики.
            Palette.Box(V(0.14f, 0.3f, length), Palette.Hex("#5c4330"), V(-1.4f, 0.04f, 0), false, ramp);
            Palette.Box(V(0.14f, 0.3f, length), Palette.Hex("#5c4330"), V(1.4f, 0.04f, 0), false, ramp);
            Palette.Box(V(0.1f, 0.26f, length), Palette.Hex("#7a5c3e"), V(-1.3f, 0.32f, 0), false, ramp);
            Palette.Box(V(0.1f, 0.26f, length), Palette.Hex("#7a5c3e"), V(1.3f, 0.32f, 0), false, ramp);
            // Входная площадка у земли.
            Palette.Box(V(3.0f, 0.08f, 0.6f), Palette.Hex("#8f6f49"), V(xc, 0.045f, ForestLayout.RampBottomZ + 0.3f), false, root);
            AddBoxShape(body, V(xc, rampCy, rampCz), V(2.8f, 0.2f, length), beta);
        }
    }

    private void BuildSideWalkways(Node3D root, StaticBody3D body)
    {
        float top = ForestLayout.DeckTopY;
        foreach (float side in new[] { -1f, 1f })
        {
            float bridgeMidX = (ForestLayout.DeckHalfWidth + ForestLayout.SidePlatformInnerX) * 0.5f * side;
            float bridgeLen = ForestLayout.SidePlatformInnerX - ForestLayout.DeckHalfWidth;
            // Мостки от помоста к боковой площадке.
            for (int i = 0; i < 3; i++)
            {
                Color plank = i % 2 == 0 ? Palette.Hex("#9b7a52") : Palette.Hex("#8f6f49");
                Palette.Box(V(bridgeLen, 0.14f, 0.62f), plank, V(bridgeMidX, top - 0.07f, ForestLayout.BridgeCenterZ - 0.68f + i * 0.68f), false, root);
            }
            AddBoxShape(body, V(bridgeMidX, top - 0.1f, ForestLayout.BridgeCenterZ), V(bridgeLen, 0.2f, ForestLayout.BridgeHalfWidth * 2f));
            // Перила мостков.
            RailZ(root, body, ForestLayout.BridgeCenterZ - ForestLayout.BridgeHalfWidth - 0.04f,
                Mathf.Min(ForestLayout.DeckHalfWidth * side, ForestLayout.SidePlatformInnerX * side),
                Mathf.Max(ForestLayout.DeckHalfWidth * side, ForestLayout.SidePlatformInnerX * side), top);
            RailZ(root, body, ForestLayout.BridgeCenterZ + ForestLayout.BridgeHalfWidth + 0.04f,
                Mathf.Min(ForestLayout.DeckHalfWidth * side, ForestLayout.SidePlatformInnerX * side),
                Mathf.Max(ForestLayout.DeckHalfWidth * side, ForestLayout.SidePlatformInnerX * side), top);
            // Опора мостков.
            Palette.Cylinder(0.16f, 0.2f, top - 0.3f, Palette.Hex("#5c4330"), V(bridgeMidX, (top - 0.3f) * 0.5f, ForestLayout.BridgeCenterZ), 6, false, root);

            // Боковая площадка (стрелковая галерея).
            float platCx = (ForestLayout.SidePlatformInnerX + ForestLayout.SidePlatformOuterX) * 0.5f * side;
            float platW = ForestLayout.SidePlatformOuterX - ForestLayout.SidePlatformInnerX;
            Palette.Box(V(platW, 0.28f, ForestLayout.SidePlatformMaxZ - ForestLayout.SidePlatformMinZ), Palette.Hex("#6b4f36"),
                V(platCx, top - 0.14f, ForestLayout.BridgeCenterZ), false, root);
            for (int i = 0; i < 4; i++)
            {
                Color plank = i % 2 == 0 ? Palette.Hex("#9b7a52") : Palette.Hex("#8f6f49");
                Palette.Box(V(0.8f, 0.05f, 3.36f), plank,
                    V((ForestLayout.SidePlatformInnerX + 0.45f + i * 0.86f) * side, top + 0.02f, ForestLayout.BridgeCenterZ), false, root);
            }
            foreach (float dx in new[] { ForestLayout.SidePlatformInnerX + 0.25f, ForestLayout.SidePlatformOuterX - 0.25f })
            {
                foreach (float dz in new[] { ForestLayout.SidePlatformMinZ + 0.25f, ForestLayout.SidePlatformMaxZ - 0.25f })
                {
                    Palette.Cylinder(0.17f, 0.22f, top - 0.28f, Palette.Hex("#5c4330"), V(dx * side, (top - 0.28f) * 0.5f, dz), 6, false, root);
                }
            }
            AddBoxShape(body, V(platCx, top - 0.14f, ForestLayout.BridgeCenterZ), V(platW, 0.28f, ForestLayout.SidePlatformMaxZ - ForestLayout.SidePlatformMinZ));
            // Перила площадки (кроме проёма к мосткам с внутренней стороны).
            RailX(root, body, (ForestLayout.SidePlatformOuterX + 0.06f) * side, ForestLayout.SidePlatformMinZ, ForestLayout.SidePlatformMaxZ, top);
            RailZ(root, body, ForestLayout.SidePlatformMinZ - 0.06f,
                Mathf.Min(ForestLayout.SidePlatformInnerX * side, ForestLayout.SidePlatformOuterX * side),
                Mathf.Max(ForestLayout.SidePlatformInnerX * side, ForestLayout.SidePlatformOuterX * side), top);
            RailZ(root, body, ForestLayout.SidePlatformMaxZ + 0.06f,
                Mathf.Min(ForestLayout.SidePlatformInnerX * side, ForestLayout.SidePlatformOuterX * side),
                Mathf.Max(ForestLayout.SidePlatformInnerX * side, ForestLayout.SidePlatformOuterX * side), top);
            RailX(root, body, ForestLayout.SidePlatformInnerX * side, ForestLayout.SidePlatformMinZ, ForestLayout.BridgeCenterZ - ForestLayout.BridgeHalfWidth - 0.06f, top);
            RailX(root, body, ForestLayout.SidePlatformInnerX * side, ForestLayout.BridgeCenterZ + ForestLayout.BridgeHalfWidth + 0.06f, ForestLayout.SidePlatformMaxZ, top);
        }
    }

    private void BuildCourtyard(Node3D root, StaticBody3D body)
    {
        // Кострище в центре двора.
        Vector3 fire = V(0, 0, 3.8f);
        for (int i = 0; i < 9; i++)
        {
            float a = i * Mathf.Pi * 2f / 9f;
            Palette.Sphere(0.17f, Palette.Hex("#6f6a63"), fire + V(Mathf.Cos(a) * 0.85f, 0.1f, Mathf.Sin(a) * 0.85f), false, root);
        }
        foreach (float rot in new[] { 0.3f, 1.4f, 2.5f })
        {
            Palette.Cylinder(0.09f, 0.1f, 1.3f, Palette.Hex("#5a4029"), fire + V(0, 0.16f, 0), 6, false, root).Rotation = V(Mathf.Pi / 2f, rot, 0);
        }
        Palette.Cylinder(0f, 0.44f, 1.0f, Palette.Hex("#ff8a2f"), fire + V(0, 0.64f, 0), 8, true, root);
        Palette.Cylinder(0f, 0.25f, 0.72f, Palette.Hex("#ffd35a"), fire + V(0.03f, 0.54f, 0.02f), 8, true, root);
        var light = new OmniLight3D
        {
            Position = fire + V(0, 1.35f, 0),
            LightColor = Palette.Hex("#ff9a4a"),
            LightEnergy = 1.6f,
            OmniRange = 10f,
        };
        root.AddChild(light);

        // Палатки во дворе.
        AddTent(root, V(-9.6f, 0, 4.4f), V(3.3f, 2.7f, 4.0f), Palette.Hex("#a8946f"), V(0, 0, 3.8f), withPennant: false);
        AddTent(root, V(9.6f, 0, 4.4f), V(3.3f, 2.7f, 4.0f), Palette.Hex("#c0ad86"), V(0, 0, 3.8f), withPennant: false);
        // Навес-кухня.
        BuildCanopy(root, V(-8.6f, 0, 11.4f), Mathf.Atan2(8.6f, -7.6f));
        // Высокая сторожевая башня (декоративная, выше помоста).
        BuildWatchtower(root, V(10.2f, 0, 12.0f));
        // Телега, стойка с оружием, припасы, поленница.
        BuildCart(root, V(3.6f, 0, 12.2f), 0.42f);
        BuildWeaponRack(root, V(-3.6f, 0, 12.9f), 0.1f);
        BuildSupplies(root, V(6.4f, 0, 9.4f));
        BuildWoodpile(root, V(12.8f, 0, 7.0f), 0.25f);
        BuildBanner(root, V(-13.0f, 0, 8.4f));
    }

    private void RailZ(Node3D root, StaticBody3D body, float z, float x1, float x2, float yBase)
    {
        if (x2 < x1) (x1, x2) = (x2, x1);
        float len = x2 - x1;
        if (len < 0.15f) return;
        float mid = (x1 + x2) * 0.5f;
        Palette.Box(V(len, 0.1f, 0.13f), Palette.Hex("#7a5c3e"), V(mid, yBase + 1.02f, z), false, root);
        Palette.Box(V(len, 0.08f, 0.09f), Palette.Hex("#6b4f36"), V(mid, yBase + 0.55f, z), false, root);
        int posts = Mathf.Max(1, Mathf.RoundToInt(len / 1.6f));
        for (int i = 0; i <= posts; i++)
        {
            float px = Mathf.Lerp(x1, x2, posts == 0 ? 0.5f : i / (float)posts);
            Palette.Box(V(0.13f, 1.06f, 0.13f), Palette.Hex("#5c4330"), V(px, yBase + 0.53f, z), false, root);
        }
        AddBoxShape(body, V(mid, yBase + 0.53f, z), V(len, 1.06f, 0.2f));
    }

    private void RailX(Node3D root, StaticBody3D body, float x, float z1, float z2, float yBase)
    {
        if (z2 < z1) (z1, z2) = (z2, z1);
        float len = z2 - z1;
        if (len < 0.15f) return;
        float mid = (z1 + z2) * 0.5f;
        Palette.Box(V(0.13f, 0.1f, len), Palette.Hex("#7a5c3e"), V(x, yBase + 1.02f, mid), false, root);
        Palette.Box(V(0.09f, 0.08f, len), Palette.Hex("#6b4f36"), V(x, yBase + 0.55f, mid), false, root);
        int posts = Mathf.Max(1, Mathf.RoundToInt(len / 1.6f));
        for (int i = 0; i <= posts; i++)
        {
            float pz = Mathf.Lerp(z1, z2, posts == 0 ? 0.5f : i / (float)posts);
            Palette.Box(V(0.13f, 1.06f, 0.13f), Palette.Hex("#5c4330"), V(x, yBase + 0.53f, pz), false, root);
        }
        AddBoxShape(body, V(x, yBase + 0.53f, mid), V(0.2f, 1.06f, len));
    }

    private void AddTent(Node3D root, Vector3 localPos, Vector3 size, Color color, Vector3 towardLocal, bool withPennant)
    {
        Vector3 dir = towardLocal - localPos;
        dir.Y = 0;
        float yaw = Mathf.Atan2(dir.X, dir.Z);
        var node = new Node3D { Position = localPos, Rotation = V(0, yaw, 0) };
        root.AddChild(node);
        AddPrism(node, size, color, V(0, size.Y / 2f, 0));
        Palette.Box(V(size.X * 0.34f, size.Y * 0.55f, 0.08f), Palette.Hex("#4f4334"), V(0, size.Y * 0.28f, size.Z * 0.5f + 0.05f), false, node);
        Palette.Cylinder(0.03f, 0.03f, 0.9f, Palette.Hex("#6b5a44"), V(size.X * 0.42f, 0.45f, size.Z * 0.5f + 0.5f), 5, false, node).Rotation = V(0.6f, 0, 0);
        Palette.Cylinder(0.03f, 0.03f, 0.9f, Palette.Hex("#6b5a44"), V(-size.X * 0.42f, 0.45f, size.Z * 0.5f + 0.5f), 5, false, node).Rotation = V(0.6f, 0, 0);
        if (withPennant)
        {
            Palette.Cylinder(0.04f, 0.045f, 1.4f, Palette.Hex("#5a4029"), V(0, size.Y + 0.65f, 0), 5, false, node);
            Palette.Box(V(0.75f, 0.45f, 0.04f), Palette.Hex("#a43c3c"), V(0.4f, size.Y + 1.05f, 0), false, node);
        }
    }

    private void BuildCanopy(Node3D root, Vector3 localPos, float rot)
    {
        var node = new Node3D { Position = localPos, Rotation = V(0, rot, 0) };
        root.AddChild(node);
        foreach (float dx in new[] { -1.8f, 1.8f })
        {
            foreach (float dz in new[] { -1.5f, 1.5f })
                Palette.Cylinder(0.07f, 0.08f, 2.45f, Palette.Hex("#6b4f36"), V(dx, 1.22f, dz), 6, false, node);
        }
        var roof = Palette.Box(V(4.2f, 0.12f, 3.6f), Palette.Hex("#7a5c40"), V(0, 2.52f, 0), false, node);
        roof.Rotation = V(0, 0, 0.04f);
        Palette.Box(V(2.0f, 0.1f, 0.9f), Palette.Hex("#8a6a45"), V(0.2f, 0.86f, 0.25f), false, node);
        Palette.Box(V(0.12f, 0.82f, 0.75f), Palette.Hex("#6b4f36"), V(-0.6f, 0.42f, 0.25f), false, node);
        Palette.Box(V(0.12f, 0.82f, 0.75f), Palette.Hex("#6b4f36"), V(1.0f, 0.42f, 0.25f), false, node);
        Palette.Cylinder(0.25f, 0.21f, 0.32f, Palette.Hex("#3c3f45"), V(0.2f, 1.07f, 0.25f), 10, false, node);
        Palette.Cylinder(0.4f, 0.4f, 0.5f, Palette.Hex("#6a5a44"), V(-1.1f, 0.25f, 0.9f), 9, false, node);
    }

    private void BuildWatchtower(Node3D root, Vector3 localPos)
    {
        var node = new Node3D { Position = localPos };
        root.AddChild(node);
        foreach (float dx in new[] { -1.1f, 1.1f })
        {
            foreach (float dz in new[] { -1.1f, 1.1f })
                Palette.Cylinder(0.1f, 0.14f, 6.2f, Palette.Hex("#6b4f36"), V(dx, 3.1f, dz), 6, false, node);
        }
        // Ярус-балкон на 3.2 м.
        Palette.Box(V(3.4f, 0.2f, 3.4f), Palette.Hex("#8a6a45"), V(0, 3.25f, 0), false, node);
        foreach (float s in new[] { -1.6f, 1.6f })
        {
            Palette.Box(V(3.3f, 0.12f, 0.12f), Palette.Hex("#6b4f36"), V(0, 3.85f, s), false, node);
            Palette.Box(V(0.12f, 0.12f, 3.3f), Palette.Hex("#6b4f36"), V(s, 3.85f, 0), false, node);
        }
        // Верхняя площадка и крыша.
        Palette.Box(V(2.6f, 0.16f, 2.6f), Palette.Hex("#8a6a45"), V(0, 5.55f, 0), false, node);
        AddPrism(node, V(3.8f, 1.3f, 3.8f), Palette.Hex("#6b4f36"), V(0, 6.85f, 0));
        Palette.Cylinder(0.05f, 0.05f, 1.4f, Palette.Hex("#5a4029"), V(0, 7.9f, 0), 5, false, node);
        Palette.Box(V(0.9f, 0.5f, 0.05f), Palette.Hex("#a43c3c"), V(0.45f, 8.4f, 0), false, node);
        // Лестница-брус.
        Palette.Box(V(0.55f, 0.12f, 4.2f), Palette.Hex("#7a5c40"), V(0, 1.9f, 2.4f), false, node).Rotation = V(-1.08f, 0, 0);
    }

    private void BuildCart(Node3D root, Vector3 localPos, float rot)
    {
        var node = new Node3D { Position = localPos, Rotation = V(0, rot, 0) };
        root.AddChild(node);
        Palette.Box(V(2.1f, 0.35f, 1.2f), Palette.Hex("#8a6a45"), V(0, 0.72f, 0), false, node);
        Palette.Box(V(2.1f, 0.32f, 0.08f), Palette.Hex("#9b7a52"), V(0, 0.98f, 0.58f), false, node);
        Palette.Box(V(2.1f, 0.32f, 0.08f), Palette.Hex("#9b7a52"), V(0, 0.98f, -0.58f), false, node);
        foreach (float sx in new[] { -0.58f, 0.58f })
        {
            foreach (float sz in new[] { -0.68f, 0.68f })
            {
                var wheel = Palette.Cylinder(0.46f, 0.46f, 0.13f, Palette.Hex("#5a4029"), V(sx, 0.46f, sz), 12, false, node);
                wheel.Rotation = V(Mathf.Pi / 2f, 0, 0);
            }
        }
        Palette.Box(V(1.5f, 0.08f, 0.08f), Palette.Hex("#6b4f36"), V(1.75f, 0.7f, 0.36f), false, node);
        Palette.Box(V(1.5f, 0.08f, 0.08f), Palette.Hex("#6b4f36"), V(1.75f, 0.7f, -0.36f), false, node);
        Palette.Box(V(1.0f, 0.55f, 0.85f), Palette.Hex("#b7a37e"), V(-0.25f, 1.15f, 0), false, node).Rotation = V(0, 0.2f, 0);
    }

    private void BuildWeaponRack(Node3D root, Vector3 localPos, float rot)
    {
        var node = new Node3D { Position = localPos, Rotation = V(0, rot, 0) };
        root.AddChild(node);
        Palette.Box(V(0.14f, 1.55f, 0.14f), Palette.Hex("#5a4029"), V(-1.0f, 0.77f, 0), false, node);
        Palette.Box(V(0.14f, 1.55f, 0.14f), Palette.Hex("#5a4029"), V(1.0f, 0.77f, 0), false, node);
        Palette.Box(V(2.2f, 0.12f, 0.14f), Palette.Hex("#5a4029"), V(0, 1.46f, 0), false, node);
        foreach (float wx in new[] { -0.6f, 0.0f, 0.6f })
        {
            var weapon = Palette.Box(V(0.07f, 1.9f, 0.07f), Palette.Hex("#cfd6de"), V(wx, 0.95f, 0.12f), false, node);
            weapon.Rotation = V(0.12f, 0, wx * 0.12f);
        }
    }

    private void BuildSupplies(Node3D root, Vector3 localPos)
    {
        var node = new Node3D { Position = localPos };
        root.AddChild(node);
        Palette.Box(V(0.95f, 0.95f, 0.95f), Palette.Hex("#8a6a45"), V(-0.45f, 0.48f, 0), false, node).Rotation = V(0, 0.25f, 0);
        Palette.Box(V(0.8f, 0.8f, 0.8f), Palette.Hex("#9b7a52"), V(0.5f, 0.4f, 0.15f), false, node).Rotation = V(0, -0.2f, 0);
        Palette.Box(V(0.7f, 0.7f, 0.7f), Palette.Hex("#a98960"), V(-0.35f, 1.32f, 0.05f), false, node).Rotation = V(0, 0.5f, 0);
        Palette.Cylinder(0.34f, 0.34f, 0.9f, Palette.Hex("#7a5f42"), V(1.35f, 0.45f, 0.25f), 10, false, node);
        Palette.Cylinder(0.34f, 0.34f, 0.9f, Palette.Hex("#6d553c"), V(-1.25f, 0.45f, 0.35f), 10, false, node);
    }

    private void BuildBanner(Node3D root, Vector3 localPos)
    {
        var node = new Node3D { Position = localPos };
        root.AddChild(node);
        Palette.Cylinder(0.06f, 0.07f, 4.8f, Palette.Hex("#5a4029"), V(0, 2.4f, 0), 6, false, node);
        Palette.Box(V(1.6f, 1.0f, 0.06f), Palette.Hex("#a43c3c"), V(0.8f, 3.95f, 0), false, node);
        Palette.Box(V(0.3f, 0.3f, 0.08f), Palette.Hex("#e0c060"), V(0.8f, 3.95f, 0), false, node);
    }

    private void BuildWoodpile(Node3D root, Vector3 localPos, float rot)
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
                var log = Palette.Cylinder(0.16f, 0.16f, 1.7f, Palette.Hex(row == 2 ? "#7a5c3e" : "#6b4f36"), V(0, ys[row], z), 8, false, node);
                log.Rotation = V(0, 0, Mathf.Pi / 2f);
            }
        }
    }

    private void BuildPalisade(Node3D root, StaticBody3D body)
    {
        const int posts = 36;
        float radius = ForestLayout.PalisadeRadius;
        const float gapAngle = Mathf.Pi * 0.5f; // локальная +Z (ворота)
        for (int i = 0; i < posts; i++)
        {
            float a = i * Mathf.Tau / posts;
            if (Mathf.Abs(Mathf.AngleDifference(a, gapAngle)) < 0.2f) continue;
            float x = Mathf.Cos(a) * radius;
            float z = Mathf.Sin(a) * radius;
            float h = 3.1f + (i % 3) * 0.25f;
            Palette.Cylinder(0.16f, 0.23f, h, Palette.Hex("#6b4f36"), V(x, h / 2f, z), 6, false, root);
            Palette.Cylinder(0f, 0.21f, 0.46f, Palette.Hex("#7c5d41"), V(x, h + 0.23f, z), 6, false, root);
        }
        // Воротные башни-столбы и перекладина.
        foreach (float s in new[] { -1f, 1f })
        {
            float gx = s * 3.35f;
            float gz = 16.55f;
            Palette.Box(V(0.75f, 5.2f, 0.75f), Palette.Hex("#5c4330"), V(gx, 2.6f, gz), false, root);
            Palette.Box(V(1.05f, 0.45f, 1.05f), Palette.Hex("#7c5d41"), V(gx, 5.35f, gz), false, root);
            AddPrism(root, V(1.4f, 0.7f, 1.4f), Palette.Hex("#4f3a29"), V(gx, 5.95f, gz));
            AddBoxShape(body, V(gx, 2.6f, gz), V(0.75f, 5.2f, 0.75f));
        }
        Palette.Box(V(7.6f, 0.55f, 0.6f), Palette.Hex("#6b4f36"), V(0, 5.0f, 16.55f), false, root);
        Palette.Box(V(2.8f, 0.5f, 0.06f), Palette.Hex("#a43c3c"), V(0, 4.4f, 16.22f), false, root);
        Palette.Box(V(0.45f, 0.45f, 0.08f), Palette.Hex("#e0c060"), V(0, 4.4f, 16.18f), false, root);
    }

    // ===== Горы =====

    private void BuildMountains()
    {
        Color[] rocks = { Palette.Hex("#646a73"), Palette.Hex("#596068"), Palette.Hex("#6f757e"), Palette.Hex("#5f656c") };
        Color snow = Palette.Hex("#dfe5ea");
        var rng = new RandomNumberGenerator { Seed = 90210 };

        // Северная гряда.
        for (int i = 0; i < 25; i++)
        {
            float x = -100f + i * 8.3f + rng.RandfRange(-1.5f, 1.5f);
            if (Mathf.Abs(x) < 7.5f) continue;
            float z = ForestLayout.MinZ - 13f - rng.Randf() * 6f;
            AddMountain(x, z, 8.4f + rng.Randf() * 2.6f, 16f + rng.Randf() * 7f, rng, rocks, snow, i);
        }
        AddMountain(0f, ForestLayout.MinZ - 17f, 15f, 28f, rng, rocks, snow, 1);

        // Западная гряда.
        for (int i = 0; i < 16; i++)
        {
            float z = ForestLayout.MinZ - 10f + i * 9.8f + rng.RandfRange(-1.6f, 1.6f);
            float x = ForestLayout.MinX - 11f - rng.Randf() * 4f;
            AddMountain(x, z, 8.0f + rng.Randf() * 2.2f, 14f + rng.Randf() * 6f, rng, rocks, snow, i + 1);
        }
        // Восточная гряда.
        for (int i = 0; i < 16; i++)
        {
            float z = ForestLayout.MinZ - 10f + i * 9.8f + rng.RandfRange(-1.6f, 1.6f);
            float x = ForestLayout.MaxX + 11f + rng.Randf() * 4f;
            AddMountain(x, z, 8.0f + rng.Randf() * 2.2f, 14f + rng.Randf() * 6f, rng, rocks, snow, i + 2);
        }
    }

    private void AddMountain(float x, float z, float baseRadius, float height, RandomNumberGenerator rng, Color[] rocks, Color snow, int colorIndex)
    {
        float rot = rng.Randf() * Mathf.Pi;
        var body = Palette.Cylinder(0f, baseRadius, height, rocks[colorIndex % rocks.Length], V(x, height / 2f - 0.3f, z), 6, false, this);
        body.Rotation = V(0, rot, 0);
        float capH = height * 0.34f;
        var cap = Palette.Cylinder(0f, baseRadius * 0.34f, capH, snow, V(x, height * 0.66f + capH / 2f, z), 6, false, this);
        cap.Rotation = V(0, rot, 0);
    }

    // ===== Деревья, кусты, камни =====

    private void BuildTreesAndRocks()
    {
        var rng = new RandomNumberGenerator { Seed = 1337 };
        var placed = new List<Vector2>();
        int added = 0;
        int attempts = 0;
        while (added < 88 && attempts < 7000)
        {
            attempts++;
            float x = rng.RandfRange(ForestLayout.MinX + 2.5f, ForestLayout.MaxX - 2.5f);
            float z = rng.RandfRange(ForestLayout.MinZ + 2.5f, ForestLayout.MaxZ - 2.5f);
            if (!IsFreeSpot(x, z, 4.4f, placed)) continue;
            AddTree(x, z, 0.82f + rng.Randf() * 0.5f, rng);
            placed.Add(new Vector2(x, z));
            added++;
        }

        for (int i = 0; i < 90; i++)
        {
            float x = rng.RandfRange(ForestLayout.MinX + 2f, ForestLayout.MaxX - 2f);
            float z = rng.RandfRange(ForestLayout.MinZ + 2f, ForestLayout.MaxZ - 2f);
            if (!IsFreeSpot(x, z, 1.9f, placed)) continue;
            var bush = Palette.Sphere(0.55f + rng.Randf() * 0.45f, i % 2 == 0 ? Palette.Hex("#4a6b3c") : Palette.Hex("#547a42"), V(x, Terrain.Height(x, z) + 0.28f, z), false, this);
            bush.Scale = new Vector3(1.25f, 0.7f, 1.25f);
            placed.Add(new Vector2(x, z));
        }

        for (int i = 0; i < 60; i++)
        {
            float x = rng.RandfRange(ForestLayout.MinX + 2f, ForestLayout.MaxX - 2f);
            float z = rng.RandfRange(ForestLayout.MinZ + 2f, ForestLayout.MaxZ - 2f);
            if (!IsFreeSpot(x, z, 1.6f, placed)) continue;
            float s = 0.45f + rng.Randf() * 0.7f;
            var rock = Palette.Sphere(s, Palette.Hex("#7d7f82"), V(x, Terrain.Height(x, z) + s * 0.25f, z), false, this);
            rock.Scale = new Vector3(1.2f, 0.7f, 1.0f);
            rock.Rotation = V(0, rng.Randf() * 3f, 0.2f);
            placed.Add(new Vector2(x, z));
        }
    }

    private bool IsFreeSpot(float x, float z, float margin, List<Vector2> placed)
    {
        if (!ForestLayout.IsInsidePlayable(x, z, 1.8f)) return false;
        if (new Vector2(x, z).DistanceTo(new Vector2(ForestLayout.HubX, ForestLayout.HubZ)) < 6f) return false;
        if (new Vector2(x, z).DistanceTo(new Vector2(ForestLayout.SpawnX, ForestLayout.SpawnZ)) < 10f) return false;
        if (new Vector2(x, z).DistanceTo(new Vector2(ForestLayout.ExitX, ForestLayout.ExitZ)) < 10f) return false;
        float pathDist = DistanceToPath(x, z, out float halfWidth);
        if (pathDist < halfWidth + 2.4f) return false;
        foreach (CampDef camp in ForestLayout.Camps)
        {
            if (new Vector2(x - camp.X, z - camp.Z).Length() < ForestLayout.PalisadeRadius + 2.2f + margin * 0.3f) return false;
        }
        foreach (Vector2 p in placed)
        {
            if (p.DistanceTo(new Vector2(x, z)) < margin + 0.9f) return false;
        }
        return true;
    }

    private void AddTree(float x, float z, float scale, RandomNumberGenerator rng, bool backdrop = false)
    {
        var tree = new Node3D { Position = V(x, Terrain.Height(x, z) - 0.06f, z), Rotation = V(0, rng.Randf() * 6.28f, 0) };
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
