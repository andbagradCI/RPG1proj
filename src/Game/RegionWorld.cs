using System.Collections.Generic;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>
/// Мир региона (болото, нагорье, подземелье): рельеф по layout.Height, биомный декор, тропы,
/// арка выхода, лагеря-крепости через CampBuilder и вторичные точки. Лес по-прежнему строит ForestWorld.
/// </summary>
public partial class RegionWorld : Node3D
{
    private readonly List<(Vector3 a, Vector3 b, float width)> _paths = new();
    private RegionLayoutBase _layout;
    private CampStyleKind _styleKind;

    public RegionLayoutBase Layout => _layout;

    public RegionWorld() : this(RegionLayouts.Current)
    {
    }

    public RegionWorld(RegionLayoutBase layout)
    {
        _layout = layout ?? RegionLayouts.Current;
        _styleKind = StyleOf(_layout.RegionId);
    }

    private static CampStyleKind StyleOf(string regionId) => regionId switch
    {
        "swamp" => CampStyleKind.Swamp,
        "highlands" => CampStyleKind.Highlands,
        "underground" => CampStyleKind.Underground,
        _ => CampStyleKind.Forest,
    };

    private static Vector3 V(float x, float y, float z) => new(x, y, z);

    public override void _Ready()
    {
        _layout ??= RegionLayouts.Current;
        _styleKind = StyleOf(_layout.RegionId);
        BuildEnvironment();
        BuildTerrain();
        BuildPaths();
        BuildExitArch();
        BuildCamps();
        SecondaryPointBuilder.BuildAll(this, _layout, _styleKind);
        BuildHazards();
        BuildBackdrop();
        BuildDecor();
    }

    // ===== Окружение =====

    private void BuildEnvironment()
    {
        Godot.Environment env;
        DirectionalLight3D sun;
        switch (_styleKind)
        {
            case CampStyleKind.Swamp:
                env = new Godot.Environment
                {
                    BackgroundMode = Godot.Environment.BGMode.Color,
                    BackgroundColor = Palette.Hex("#6f7d74"),
                    AmbientLightSource = Godot.Environment.AmbientSource.Color,
                    AmbientLightColor = Palette.Hex("#b9c6b8"),
                    AmbientLightEnergy = 0.66f,
                    FogEnabled = true,
                    FogLightColor = Palette.Hex("#8fa396"),
                    FogDensity = 0.0045f,
                };
                sun = new DirectionalLight3D
                {
                    RotationDegrees = new Vector3(-54f, -32f, 0f),
                    LightColor = Palette.Hex("#dbe4d0"),
                    LightEnergy = 0.62f,
                    ShadowEnabled = false,
                };
                break;
            case CampStyleKind.Highlands:
                env = new Godot.Environment
                {
                    BackgroundMode = Godot.Environment.BGMode.Color,
                    BackgroundColor = Palette.Hex("#a8c8e8"),
                    AmbientLightSource = Godot.Environment.AmbientSource.Color,
                    AmbientLightColor = Palette.Hex("#d8e4f2"),
                    AmbientLightEnergy = 0.80f,
                    FogEnabled = true,
                    FogLightColor = Palette.Hex("#c4d6e8"),
                    FogDensity = 0.0022f,
                };
                sun = new DirectionalLight3D
                {
                    RotationDegrees = new Vector3(-46f, -42f, 0f),
                    LightColor = Palette.Hex("#fff4e0"),
                    LightEnergy = 1.25f,
                    ShadowEnabled = false,
                };
                break;
            case CampStyleKind.Underground:
                env = new Godot.Environment
                {
                    BackgroundMode = Godot.Environment.BGMode.Color,
                    BackgroundColor = Palette.Hex("#05070a"),
                    AmbientLightSource = Godot.Environment.AmbientSource.Color,
                    AmbientLightColor = Palette.Hex("#6f7c96"),
                    AmbientLightEnergy = 0.70f,
                    FogEnabled = true,
                    FogLightColor = Palette.Hex("#10151f"),
                    FogDensity = 0.006f,
                };
                sun = new DirectionalLight3D
                {
                    RotationDegrees = new Vector3(-58f, -24f, 0f),
                    LightColor = Palette.Hex("#a8bcd8"),
                    LightEnergy = 0.30f,
                    ShadowEnabled = false,
                };
                break;
            default:
                env = new Godot.Environment
                {
                    BackgroundMode = Godot.Environment.BGMode.Color,
                    BackgroundColor = Palette.Hex("#a9c1d4"),
                    AmbientLightSource = Godot.Environment.AmbientSource.Color,
                    AmbientLightColor = Palette.Hex("#d5e0ea"),
                    AmbientLightEnergy = 0.72f,
                };
                sun = new DirectionalLight3D
                {
                    RotationDegrees = new Vector3(-48f, -38f, 0f),
                    LightColor = Palette.Hex("#fff2dd"),
                    LightEnergy = 1.15f,
                    ShadowEnabled = false,
                };
                break;
        }
        AddChild(new WorldEnvironment { Environment = env });
        AddChild(sun);
    }

    // ===== Рельеф, вода/пещера =====

    private void BuildTerrain()
    {
        BuildTerrainMesh();
        if (_styleKind == CampStyleKind.Swamp) BuildSwampWater();
        else if (_styleKind == CampStyleKind.Underground) BuildCaveShell();
    }

    /// <summary>Сетка рельефа по layout.Height с нормалями, цветами по биому и триангулированной коллизией.</summary>
    private void BuildTerrainMesh()
    {
        const float step = 1.25f;
        const float xMin = -100f, xMax = 100f, zMin = -100f, zMax = 125f;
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
                float h = _layout.Height(x, z);
                float dhdx = (_layout.Height(x + eps, z) - _layout.Height(x - eps, z)) / (2f * eps);
                float dhdz = (_layout.Height(x, z + eps) - _layout.Height(x, z - eps)) / (2f * eps);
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

        var faces = new Vector3[indices.Count];
        for (int i = 0; i < indices.Count; i++) faces[i] = verts[indices[i]];
        var shape = new ConcavePolygonShape3D { BackfaceCollision = false };
        shape.SetFaces(faces);
        var body = new StaticBody3D { Name = "TerrainCollider" };
        body.AddChild(new CollisionShape3D { Shape = shape });
        AddChild(body);
    }

    private Color TerrainVertexColor(float x, float z, float h, float slope)
    {
        switch (_styleKind)
        {
            case CampStyleKind.Swamp:
            {
                Color low = Palette.Hex("#33422f");
                Color mid = Palette.Hex("#44503a");
                Color high = Palette.Hex("#56553a");
                Color c = h < 0.24f
                    ? low.Lerp(mid, Mathf.Clamp(h / 0.24f, 0f, 1f))
                    : mid.Lerp(high, Mathf.Clamp((h - 0.24f) / 0.4f, 0f, 1f));
                float variation = 0.92f + 0.08f * Mathf.Sin(x * 0.21f + 0.4f) * Mathf.Cos(z * 0.17f - 0.8f)
                    + 0.04f * Mathf.Sin((x + z) * 0.37f);
                c = new Color(c.R * variation, c.G * variation, c.B * variation);
                if (h < _layout.WaterY + 0.16f)
                {
                    float k = Mathf.Clamp((_layout.WaterY + 0.16f - h) / 0.32f, 0f, 1f);
                    c = c.Lerp(Palette.Hex("#2b3a33"), k);
                }
                if (slope > 0.08f)
                {
                    float k = Mathf.Clamp((slope - 0.08f) / 0.24f, 0f, 0.7f);
                    c = c.Lerp(Palette.Hex("#3c4a42"), k);
                }
                return c;
            }
            case CampStyleKind.Highlands:
            {
                Color grassLow = Palette.Hex("#46623f");
                Color grassHigh = Palette.Hex("#6b7c4e");
                Color rockLow = Palette.Hex("#6e747c");
                Color rockHigh = Palette.Hex("#9298a0");
                Color snow = Palette.Hex("#e8eef4");
                Color c;
                if (h < 2.2f) c = grassLow.Lerp(grassHigh, Mathf.Clamp(h / 2.2f, 0f, 1f));
                else if (h < 4.5f) c = rockLow.Lerp(rockHigh, Mathf.Clamp((h - 2.2f) / 2.3f, 0f, 1f));
                else c = rockHigh.Lerp(snow, Mathf.Clamp((h - 4.5f) / 0.8f, 0f, 1f));
                float variation = 0.94f + 0.06f * Mathf.Sin(x * 0.19f + 0.3f) * Mathf.Cos(z * 0.15f - 0.5f);
                c = new Color(c.R * variation, c.G * variation, c.B * variation);
                if (slope > 0.12f)
                {
                    float k = Mathf.Clamp((slope - 0.12f) / 0.3f, 0f, 0.75f);
                    c = c.Lerp(rockLow, k);
                }
                return c;
            }
            case CampStyleKind.Underground:
            {
                UndergroundRegionLayout ug = UndergroundRegionLayout.Instance;
                if (ug.TryGetTunnelFloor(x, z, out float fy))
                {
                    // Пол тоннеля: цвет по горизонту (верх / средний / нижний), на пандусах — плавный переход.
                    Color level0 = Palette.Hex("#5d5a52");
                    Color level1 = Palette.Hex("#4a5563");
                    Color level2 = Palette.Hex("#3b3a55");
                    float depth = Mathf.Clamp(-fy / 3.2f, 0f, 2f);
                    Color c = depth <= 1f ? level0.Lerp(level1, depth) : level1.Lerp(level2, depth - 1f);
                    // Лёгкая вариация и затемнение у стен (граница с породой).
                    float variation = 0.94f + 0.06f * Mathf.Sin(x * 0.27f + 0.8f) * Mathf.Cos(z * 0.23f - 0.4f);
                    c = new Color(c.R * variation, c.G * variation, c.B * variation);
                    bool nearRock = !ug.IsTunnelFloor(x + 1.25f, z) || !ug.IsTunnelFloor(x - 1.25f, z)
                        || !ug.IsTunnelFloor(x, z + 1.25f) || !ug.IsTunnelFloor(x, z - 1.25f);
                    if (nearRock) c = c.Darkened(0.16f);
                    return c;
                }
                // Монолитная порода вне сети тоннелей.
                Color rockA = Palette.Hex("#232730");
                Color rockB = Palette.Hex("#2b303b");
                float mix = 0.5f + 0.5f * Mathf.Sin(x * 0.13f + z * 0.11f + 0.7f) * Mathf.Cos(z * 0.09f - x * 0.07f);
                Color r = rockA.Lerp(rockB, Mathf.Clamp(mix, 0f, 1f));
                float rv = 0.90f + 0.10f * Mathf.Sin(x * 0.41f + 0.3f) * Mathf.Cos(z * 0.37f - 0.5f);
                return new Color(r.R * rv, r.G * rv, r.B * rv);
            }
            default:
                return Palette.Hex("#556b4a");
        }
    }

    private void BuildSwampWater()
    {
        float waterY = _layout.WaterY;
        Palette.Box(V(210f, 0.12f, 230f), Palette.Hex("#2f4f48"), V(0, waterY - 0.04f, 12.5f), false, this);
        var rng = new RandomNumberGenerator { Seed = 7711 };
        for (int i = 0; i < 30; i++)
        {
            float x = rng.RandfRange(-98f, 98f);
            float z = rng.RandfRange(-96f, 120f);
            if (_layout.Height(x, z) > _layout.WaterY + 0.02f) continue;
            float w = rng.RandfRange(3f, 9f);
            Color glint = i % 2 == 0 ? Palette.Hex("#4f8073") : Palette.Hex("#3d6b60");
            Palette.Box(V(w, 0.02f, rng.RandfRange(0.12f, 0.26f)), glint, V(x, _layout.WaterY + 0.045f, z), true, this);
        }
    }

    private void BuildCaveShell()
    {
        float ceil = UndergroundRegionLayout.CeilingY;
        // Потолок пещеры.
        Palette.Box(V(220f, 1f, 230f), Palette.Hex("#15181f"), V(0, ceil + 0.5f, 12.5f), false, this);
        Color wallA = Palette.Hex("#1d212a");
        Color wallB = Palette.Hex("#252a35");
        Color wallC = Palette.Hex("#2c323f");
        var rng = new RandomNumberGenerator { Seed = 9341 };

        // Западная и восточная стены-массивы (чуть за границами игровой зоны).
        for (int i = 0; i < 17; i++)
        {
            float z = -86f + i * 10.7f + rng.RandfRange(-1.4f, 1.4f);
            foreach (float side in new[] { -1f, 1f })
            {
                float x = side * (_layout.MaxX + 6.8f + rng.RandfRange(0f, 2.4f));
                float h = 12.6f + rng.RandfRange(0f, 2.2f);
                float w = 8.2f + rng.RandfRange(0f, 3f);
                float d = 8.6f + rng.RandfRange(0f, 2.6f);
                var block = Palette.Box(V(w, h, d), i % 2 == 0 ? wallA : wallB, V(x, h * 0.5f - 1.0f, z), false, this);
                block.Rotation = V(0, rng.RandfRange(-0.08f, 0.08f), 0);
            }
        }
        // Северная стена с проёмом под арку выхода.
        for (int i = 0; i < 11; i++)
        {
            float x = -95f + i * 19f + rng.RandfRange(-1.2f, 1.2f);
            if (Mathf.Abs(x - _layout.SpawnX) < 7f) continue;
            float h = 12.6f + rng.RandfRange(0f, 2f);
            Palette.Box(V(10.5f, h, 8.5f), i % 2 == 0 ? wallA : wallB, V(x, h * 0.5f - 1.0f, _layout.MinZ - 8.2f), false, this);
        }
        // Перемычка над проёмом северной стены.
        Palette.Box(V(15f, 6.2f, 8.5f), wallB, V(_layout.SpawnX, _layout.MinZ - 4.8f, _layout.MinZ - 8.2f), false, this);

        // Южная стена.
        for (int i = 0; i < 11; i++)
        {
            float x = -95f + i * 19f + rng.RandfRange(-1.2f, 1.2f);
            float h = 12.6f + rng.RandfRange(0f, 2f);
            Palette.Box(V(10.5f, h, 8.5f), i % 2 == 0 ? wallB : wallC, V(x, h * 0.5f - 1.0f, _layout.MaxZ + 8.5f), false, this);
        }
    }

    // ===== Тропы =====

    private void BuildPaths()
    {
        _paths.Clear();
        if (_layout is UndergroundRegionLayout ug)
        {
            // В тоннелях тропы-рельсы идут строго по коридорам сети (по полу, включая наклонные пандусы).
            foreach (TunnelCorridorDef c in ug.Corridors)
            {
                float width = Mathf.Clamp(c.HalfWidth * 0.9f, 2.6f, 3.8f);
                _paths.Add((V(c.Ax, 0, c.Az), V(c.Bx, 0, c.Bz), width));
            }
            BuildTrailRibbons();
            return;
        }
        Vector3 mouth = V(_layout.SpawnX, 0, _layout.SpawnZ - 2.0f);
        Vector3 hub = V(_layout.HubX, 0, _layout.HubZ);
        CampDef[] camps = _layout.Camps;
        _paths.Add((mouth, hub, 4.4f));
        for (int i = 0; i < camps.Length; i++)
        {
            _paths.Add((hub, V(camps[i].X, 0, camps[i].Z), 3.0f));
        }
        if (camps.Length >= 5)
        {
            _paths.Add((V(camps[4].X, 0, camps[4].Z), V(camps[3].X, 0, camps[3].Z), 2.8f));
            _paths.Add((V(camps[4].X, 0, camps[4].Z), V(camps[2].X, 0, camps[2].Z), 2.8f));
            _paths.Add((V(camps[1].X, 0, camps[1].Z), V(camps[2].X, 0, camps[2].Z), 2.6f));
            _paths.Add((V(camps[0].X, 0, camps[0].Z), V(camps[3].X, 0, camps[3].Z), 2.6f));
        }
        if (_layout.Citadel != null)
        {
            _paths.Add((hub, V(_layout.Citadel.X, 0, _layout.Citadel.Z), 3.0f));
        }
        foreach (SecondaryPointDef sp in _layout.SecondaryPoints)
        {
            _paths.Add((hub, V(sp.X, 0, sp.Z), 2.4f));
        }
        BuildTrailRibbons();
    }

    private void BuildTrailRibbons()
    {
        Color color;
        Color railColor = default;
        float rough;
        bool rails = false;
        switch (_styleKind)
        {
            case CampStyleKind.Swamp:
                color = Palette.Hex("#4a3b2a");
                rough = 0.9f;
                break;
            case CampStyleKind.Highlands:
                color = Palette.Hex("#8b8a80");
                rough = 0.96f;
                break;
            case CampStyleKind.Underground:
                color = Palette.Hex("#2e3440");
                railColor = Palette.Hex("#6b7588");
                rough = 0.85f;
                rails = true;
                break;
            default:
                color = Palette.Hex("#8e7a56");
                rough = 0.95f;
                break;
        }
        bool requireFloor = _styleKind == CampStyleKind.Underground;
        var trails = new List<(List<Vector2> pts, float halfWidth)>();
        foreach (var (a, b, width) in _paths)
        {
            CollectStrips(trails, new Vector2(a.X, a.Z), new Vector2(b.X, b.Z), width * 0.5f, requireFloor);
        }
        AddRibbonMesh(trails, 0.055f, color, rough);

        if (rails)
        {
            // Две узкие рельсовые нити поверх каменной колеи.
            var railStrips = new List<(List<Vector2> pts, float halfWidth)>();
            foreach (var (a, b, _) in _paths)
            {
                Vector2 pa = new(a.X, a.Z);
                Vector2 pb = new(b.X, b.Z);
                Vector2 dir = pb - pa;
                if (dir.LengthSquared() < 1e-6f) continue;
                dir = dir.Normalized();
                Vector2 perp = new(-dir.Y, dir.X);
                foreach (float side in new[] { -0.42f, 0.42f })
                {
                    CollectStrips(railStrips, pa + perp * side, pb + perp * side, 0.09f, requireFloor);
                }
            }
            AddRibbonMesh(railStrips, 0.075f, railColor, 0.35f);
        }
    }

    /// <summary>Разбивает отрезок на полосы ленты, отбрасывая участки вне пола тоннеля (чтобы ленты не летали над породой).</summary>
    private void CollectStrips(List<(List<Vector2> pts, float halfWidth)> dest, Vector2 a, Vector2 b, float halfWidth, bool requireFloor)
    {
        float len = a.DistanceTo(b);
        int n = Mathf.Max(1, Mathf.CeilToInt(len / 2.5f));
        List<Vector2> run = null;
        for (int i = 0; i <= n; i++)
        {
            float t = i / (float)n;
            Vector2 p = a + (b - a) * t;
            bool ok = !requireFloor || UndergroundRegionLayout.Instance.IsTunnelFloor(p.X, p.Y);
            if (ok)
            {
                run ??= new List<Vector2>();
                run.Add(p);
            }
            else if (run != null)
            {
                if (run.Count >= 2) dest.Add((run, halfWidth));
                run = null;
            }
        }
        if (run != null && run.Count >= 2) dest.Add((run, halfWidth));
    }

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
                verts.Add(new Vector3(l.X, _layout.Height(l.X, l.Y) + yOffset, l.Y));
                verts.Add(new Vector3(r.X, _layout.Height(r.X, r.Y) + yOffset, r.Y));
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
            float len2 = ab.LengthSquared();
            float t = len2 > 1e-6f ? Mathf.Clamp((p - pa).Dot(ab) / len2, 0f, 1f) : 0f;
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

    // ===== Арка выхода / логово =====

    private Color ExitGlow() => _styleKind switch
    {
        CampStyleKind.Swamp => Palette.Hex("#9fd89a"),
        CampStyleKind.Highlands => Palette.Hex("#9fc8ff"),
        CampStyleKind.Underground => Palette.Hex("#8fb7ff"),
        _ => Palette.Hex("#8fe0c8"),
    };

    private void BuildExitArch()
    {
        Color glow = ExitGlow();
        Color stone, stoneDark, stoneDeep;
        switch (_styleKind)
        {
            case CampStyleKind.Swamp:
                stone = Palette.Hex("#6a7566");
                stoneDark = Palette.Hex("#566152");
                stoneDeep = Palette.Hex("#3f4a40");
                break;
            case CampStyleKind.Highlands:
                stone = Palette.Hex("#7d8690");
                stoneDark = Palette.Hex("#636b76");
                stoneDeep = Palette.Hex("#4c535e");
                break;
            case CampStyleKind.Underground:
                stone = Palette.Hex("#485062");
                stoneDark = Palette.Hex("#363d4c");
                stoneDeep = Palette.Hex("#272c38");
                break;
            default:
                stone = Palette.Hex("#7c828a");
                stoneDark = Palette.Hex("#666c75");
                stoneDeep = Palette.Hex("#565b64");
                break;
        }
        float ax = _layout.SpawnX;
        float archZ = _layout.SpawnZ - 4.5f;
        float baseY = _layout.Height(_layout.SpawnX, _layout.SpawnZ);

        // Стена-скала за аркой (за пределами игровой зоны) и боковые уступы.
        Palette.Box(V(17f, 10.6f, 3.0f), stoneDeep, V(ax, baseY + 5.2f, archZ - 2.9f), false, this);
        Palette.Box(V(5.8f, 7.6f, 2.8f), stone, V(ax - 7.4f, baseY + 3.7f, archZ - 0.8f), false, this).Rotation = V(0, 0.25f, 0.08f);
        Palette.Box(V(5.8f, 7.6f, 2.8f), stoneDark, V(ax + 7.4f, baseY + 3.7f, archZ - 0.8f), false, this).Rotation = V(0, -0.25f, -0.08f);

        // Тёмный проём.
        Palette.Box(V(4.2f, 4.7f, 0.25f), Palette.Hex("#050608"), V(ax, baseY + 2.3f, archZ + 0.32f), true, this);

        // Столбы, перекладина и замковый камень.
        Palette.Box(V(1.05f, 5.2f, 1.15f), stone, V(ax - 2.7f, baseY + 2.6f, archZ + 0.85f), false, this);
        Palette.Box(V(1.05f, 5.2f, 1.15f), stone, V(ax + 2.7f, baseY + 2.6f, archZ + 0.85f), false, this);
        Palette.Box(V(7.0f, 1.05f, 1.3f), stoneDark, V(ax, baseY + 5.3f, archZ + 0.85f), false, this);
        Palette.Box(V(2.8f, 0.55f, 1.25f), stone, V(ax, baseY + 6.1f, archZ + 0.85f), false, this);

        // Светящийся камень и огонь входа.
        var gem = Palette.Sphere(0.28f, glow, V(ax, baseY + 4.55f, archZ + 1.5f), false, this);
        gem.MaterialOverride = Palette.Emissive(glow, 1f);
        AddChild(new OmniLight3D
        {
            Position = V(ax, baseY + 3.8f, archZ + 2.5f),
            LightColor = glow,
            LightEnergy = 1.5f,
            OmniRange = 9f,
        });

        // Светящееся кольцо выхода.
        float exitY = _layout.Height(_layout.ExitX, _layout.ExitZ);
        var ring = Palette.Cylinder(2.0f, 2.0f, 0.04f, glow, V(_layout.ExitX, exitY + 0.06f, _layout.ExitZ + 0.2f), 26, true, this);
        ring.MaterialOverride = Palette.Unshaded(glow, 0.32f);
        ring.Scale = new Vector3(1f, 1f, 0.6f);
    }

    // ===== Лагеря и точки =====

    private void BuildCamps()
    {
        foreach (CampDef camp in _layout.Camps)
        {
            CampBuilder.Build(this, camp, _styleKind, _layout.GroundY(camp));
        }
        if (_layout.Citadel != null)
        {
            CampBuilder.Build(this, _layout.Citadel, _styleKind, _layout.GroundY(_layout.Citadel), isCitadel: true);
        }
    }

    // ===== Визуал опасных зон (ядовитые топи болота, обвалы тоннелей) =====

    private static int SeedOf(string id)
    {
        int sum = 17;
        if (string.IsNullOrEmpty(id)) return sum;
        unchecked
        {
            foreach (char ch in id) sum = sum * 31 + ch;
        }
        return sum & 0x7fffffff;
    }

    private void BuildHazards()
    {
        RegionHazardDef[] hazards = _layout.Hazards;
        if (hazards == null) return;
        foreach (RegionHazardDef h in hazards)
        {
            if (h == null) continue;
            if (h.Kind == RegionHazardKind.PoisonBog) BuildBogHazard(h);
            else if (h.Kind == RegionHazardKind.Rockfall) BuildRockfallHazard(h);
        }
    }

    /// <summary>Ядовитая топь: маслянистое тёмно-зелёное пятно с лопастями, пузырями, костями и тусклым зелёным светом.</summary>
    private void BuildBogHazard(RegionHazardDef h)
    {
        var rng = new RandomNumberGenerator { Seed = (ulong)(SeedOf(h.Id) + 900) };
        float cy = _layout.Height(h.X, h.Z);
        var root = new Node3D { Name = h.Id, Position = V(h.X, cy, h.Z) };
        AddChild(root);
        Color deep = Palette.Hex("#1c2a20");
        Color mid = Palette.Hex("#243425");
        Color slime = Palette.Hex("#31452c");

        // Основное пятно и лопасти, повторяющие рельеф.
        var main = Palette.Cylinder(h.Radius, h.Radius * 0.96f, 0.05f, deep, V(0, 0.08f, 0), 24, false, root);
        main.Scale = new Vector3(1f, 1f, 0.92f);
        Palette.Cylinder(h.Radius * 0.64f, h.Radius * 0.6f, 0.035f, mid, V(0.2f, 0.105f, -0.15f), 20, false, root).Rotation = V(0, 0.6f, 0);
        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.Tau / 5f + rng.Randf() * 0.5f;
            float d = h.Radius * (0.44f + rng.Randf() * 0.22f);
            float lx = Mathf.Cos(a) * d, lz = Mathf.Sin(a) * d;
            float ly = _layout.Height(h.X + lx, h.Z + lz) - cy;
            float r = h.Radius * (0.32f + rng.Randf() * 0.16f);
            Palette.Cylinder(r, r * 0.92f, 0.04f, i % 2 == 0 ? mid : slime, V(lx, ly + 0.075f, lz), 16, false, root);
        }
        // Маслянистые разводы.
        for (int i = 0; i < 4; i++)
        {
            float a = rng.Randf() * Mathf.Tau;
            float d = h.Radius * rng.RandfRange(0.15f, 0.55f);
            float lx = Mathf.Cos(a) * d, lz = Mathf.Sin(a) * d;
            float ly = _layout.Height(h.X + lx, h.Z + lz) - cy;
            float r = h.Radius * rng.RandfRange(0.12f, 0.22f);
            var slick = Palette.Cylinder(r, r, 0.02f, Palette.Hex("#3d5a3a"), V(lx, ly + 0.105f, lz), 12, true, root);
            slick.Rotation = V(0, rng.Randf() * 3f, 0);
        }
        // Пузыри.
        int bubbles = 6 + rng.RandiRange(0, 3);
        for (int i = 0; i < bubbles; i++)
        {
            float a = rng.Randf() * Mathf.Tau;
            float d = h.Radius * Mathf.Sqrt(rng.Randf()) * 0.68f;
            float lx = Mathf.Cos(a) * d, lz = Mathf.Sin(a) * d;
            float ly = _layout.Height(h.X + lx, h.Z + lz) - cy;
            float r = rng.RandfRange(0.08f, 0.18f);
            var bub = Palette.Sphere(r, i % 3 == 0 ? Palette.Hex("#7fae6a") : Palette.Hex("#4f7a55"), V(lx, ly + 0.13f, lz), i % 3 == 0, root);
            bub.Scale = new Vector3(1f, 0.55f, 1f);
        }
        // Кости по краю топи.
        for (int i = 0; i < 3; i++)
        {
            float a = rng.Randf() * Mathf.Tau;
            float d = h.Radius * rng.RandfRange(0.55f, 0.85f);
            float lx = Mathf.Cos(a) * d, lz = Mathf.Sin(a) * d;
            float gy = _layout.Height(h.X + lx, h.Z + lz);
            var bone = Palette.Cylinder(0.045f, 0.05f, rng.RandfRange(0.34f, 0.55f), Palette.Hex("#cfc9b0"), V(lx, gy - cy + 0.1f, lz), 5, false, root);
            bone.Rotation = V(Mathf.Pi / 2f, rng.Randf() * 3f, 0);
        }
        // Редкий камыш у кромки.
        for (int i = 0; i < 2; i++)
        {
            float a = rng.Randf() * Mathf.Tau;
            float d = h.Radius * 0.92f;
            float wx = h.X + Mathf.Cos(a) * d;
            float wz = h.Z + Mathf.Sin(a) * d;
            if (!_layout.IsInsidePlayable(wx, wz, 1.5f)) continue;
            RegionDecor.AddReedCluster(this, V(wx, _layout.Height(wx, wz), wz), 0.75f + rng.Randf() * 0.4f, rng);
        }
        // Тусклый болотный свет.
        AddChild(new OmniLight3D
        {
            Position = V(h.X, cy + 1.3f, h.Z),
            LightColor = Palette.Hex("#8fd86a"),
            LightEnergy = 0.7f,
            OmniRange = h.Radius + 2f,
        });
    }

    /// <summary>Зона обвала: растрескавшаяся земля, обломки, сломанные крепления и слабый пыльный свет.</summary>
    private void BuildRockfallHazard(RegionHazardDef h)
    {
        var rng = new RandomNumberGenerator { Seed = (ulong)(SeedOf(h.Id) + 1300) };
        float cy = _layout.Height(h.X, h.Z);
        var root = new Node3D { Name = h.Id, Position = V(h.X, cy, h.Z) };
        AddChild(root);
        UndergroundRegionLayout ug = UndergroundRegionLayout.Instance;
        Color dirt = Palette.Hex("#2a2622");
        Color dirtLight = Palette.Hex("#3a332b");
        Color crack = Palette.Hex("#15141a");
        Color[] rockCols = { Palette.Hex("#4a443c"), Palette.Hex("#5b554c"), Palette.Hex("#38342f") };

        // Подложка из плоских пятен, повторяющих пол/пандус.
        (float x, float z, float r, Color c)[] patches =
        {
            (0f, 0f, h.Radius * 0.95f, dirt),
            (0.35f, 0.15f, h.Radius * 0.68f, dirtLight),
            (-0.5f, 0.3f, h.Radius * 0.55f, dirt),
            (0.2f, -0.45f, h.Radius * 0.5f, dirtLight),
            (-0.25f, -0.25f, h.Radius * 0.42f, dirt),
        };
        foreach (var p in patches)
        {
            float lx = p.x * h.Radius, lz = p.z * h.Radius;
            if (!ug.TryGetTunnelFloor(h.X + lx, h.Z + lz, out float fy)) continue;
            var disc = Palette.Cylinder(p.r, p.r * 0.94f, 0.045f, p.c, V(lx, fy - cy + 0.06f, lz), 20, false, root);
            disc.Rotation = V(0, rng.Randf() * 3f, 0);
        }
        // Трещины.
        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.Pi / 5f + rng.RandfRange(-0.2f, 0.2f);
            float d = h.Radius * rng.RandfRange(0.2f, 0.4f);
            float lx = Mathf.Cos(a) * d, lz = Mathf.Sin(a) * d;
            if (!ug.TryGetTunnelFloor(h.X + lx, h.Z + lz, out float fy)) continue;
            float len = h.Radius * rng.RandfRange(0.9f, 1.4f);
            var cr = Palette.Box(V(0.1f, 0.025f, len), crack, V(lx, fy - cy + 0.09f, lz), true, root);
            cr.Rotation = V(0, a + Mathf.Pi / 2f + rng.RandfRange(-0.35f, 0.35f), 0);
        }
        // Обломки камней.
        int stones = 9 + rng.RandiRange(0, 3);
        for (int i = 0; i < stones; i++)
        {
            float a = rng.Randf() * Mathf.Tau;
            float d = h.Radius * Mathf.Sqrt(rng.Randf()) * 0.76f;
            float lx = Mathf.Cos(a) * d, lz = Mathf.Sin(a) * d;
            if (!ug.TryGetTunnelFloor(h.X + lx, h.Z + lz, out float fy)) continue;
            float s = rng.RandfRange(0.28f, 0.62f);
            Color rc = rockCols[i % rockCols.Length];
            var stone = Palette.Box(V(s * 1.15f, s * 0.75f, s), rc, V(lx, fy - cy + s * 0.32f, lz), false, root);
            stone.Rotation = V(rng.RandfRange(-0.35f, 0.35f), rng.Randf() * 3f, rng.RandfRange(-0.35f, 0.35f));
        }
        // Сломанные деревянные крепления.
        (float x, float z, float h, float rx, float rz, float yaw)[] posts =
        {
            (1.75f, 1.15f, 1.9f, 0.22f, 0.35f, 0.5f),
            (-1.65f, -1.3f, 1.5f, -0.28f, -0.3f, 1.4f),
            (-1.9f, 1.2f, 0.9f, 0.5f, 0.1f, 2.2f),
        };
        foreach (var p in posts)
        {
            if (!ug.TryGetTunnelFloor(h.X + p.x, h.Z + p.z, out float fy)) continue;
            var post = Palette.Box(V(0.2f, p.h, 0.2f), Palette.Hex("#4a3a2a"), V(p.x, fy - cy + p.h * 0.42f, p.z), false, root);
            post.Rotation = V(p.rx, p.yaw, p.rz);
        }
        if (ug.TryGetTunnelFloor(h.X + 0.5f, h.Z - 0.9f, out float by))
        {
            var beam = Palette.Box(V(0.24f, 0.2f, 2.4f), Palette.Hex("#3d3024"), V(0.5f, by - cy + 0.2f, -0.9f), false, root);
            beam.Rotation = V(0.05f, 0.8f, 0.12f);
        }
        // Слабый пыльно-оранжевый свет-маркер.
        AddChild(new OmniLight3D
        {
            Position = V(h.X, cy + 1.7f, h.Z),
            LightColor = Palette.Hex("#ffb27a"),
            LightEnergy = 0.6f,
            OmniRange = h.Radius + 1.5f,
        });
    }

    // ===== Фон за границами игровой зоны =====

    private void BuildBackdrop()
    {
        if (_styleKind == CampStyleKind.Highlands) BuildHighlandsMountains();
    }

    private void BuildHighlandsMountains()
    {
        Color[] rocks =
        {
            Palette.Hex("#646c78"), Palette.Hex("#59616c"),
            Palette.Hex("#707885"), Palette.Hex("#5c6570"),
        };
        Color snow = Palette.Hex("#eef2f6");
        var rng = new RandomNumberGenerator { Seed = 8123 };

        // Северная гряда.
        for (int i = 0; i < 25; i++)
        {
            float x = -100f + i * 8.3f + rng.RandfRange(-1.5f, 1.5f);
            if (Mathf.Abs(x - _layout.SpawnX) < 7.5f) continue;
            float z = _layout.MinZ - 13f - rng.Randf() * 6f;
            RegionDecor.AddMountain(this, x, z, 8.8f + rng.Randf() * 2.8f, 18f + rng.Randf() * 8f, rng, rocks, snow, i);
        }
        RegionDecor.AddMountain(this, _layout.SpawnX, _layout.MinZ - 17f, 15f, 27f, rng, rocks, snow, 1);

        // Западная и восточная гряды.
        for (int i = 0; i < 16; i++)
        {
            float z = _layout.MinZ - 10f + i * 9.8f + rng.RandfRange(-1.6f, 1.6f);
            float xw = _layout.MinX - 11f - rng.Randf() * 4f;
            RegionDecor.AddMountain(this, xw, z, 8.6f + rng.Randf() * 2.4f, 16f + rng.Randf() * 7f, rng, rocks, snow, i + 1);
            float xe = _layout.MaxX + 11f + rng.Randf() * 4f;
            RegionDecor.AddMountain(this, xe, z, 8.6f + rng.Randf() * 2.4f, 16f + rng.Randf() * 7f, rng, rocks, snow, i + 2);
        }
        // Южная гряда.
        for (int i = 0; i < 18; i++)
        {
            float x = -96f + i * 11.2f + rng.RandfRange(-1.8f, 1.8f);
            float z = _layout.MaxZ + 12f + rng.Randf() * 6f;
            RegionDecor.AddMountain(this, x, z, 8.4f + rng.Randf() * 2.6f, 15f + rng.Randf() * 7f, rng, rocks, snow, i);
        }
    }

    // ===== Декор по биомам =====

    private void BuildDecor()
    {
        switch (_styleKind)
        {
            case CampStyleKind.Swamp:
                BuildSwampDecor();
                break;
            case CampStyleKind.Highlands:
                BuildHighlandsDecor();
                break;
            case CampStyleKind.Underground:
                BuildUndergroundDecor();
                break;
        }
    }

    private bool IsClearOfStructures(float x, float z, float extra)
    {
        Vector2 p = new(x, z);
        if (p.DistanceTo(new Vector2(_layout.HubX, _layout.HubZ)) < 6f) return false;
        if (p.DistanceTo(new Vector2(_layout.SpawnX, _layout.SpawnZ)) < 9f) return false;
        if (p.DistanceTo(new Vector2(_layout.ExitX, _layout.ExitZ)) < 9f) return false;
        float pathDist = DistanceToPath(x, z, out float halfWidth);
        if (pathDist < halfWidth + extra + 1.0f) return false;
        foreach (CampDef camp in _layout.Forts)
        {
            if (new Vector2(x - camp.X, z - camp.Z).Length() < RegionLayoutBase.PalisadeRadius + 3f) return false;
        }
        foreach (SecondaryPointDef sp in _layout.SecondaryPoints)
        {
            if (new Vector2(x - sp.X, z - sp.Z).Length() < 7f) return false;
        }
        return true;
    }

    private bool IsFreeSpot(float x, float z, float margin, List<Vector2> placed)
    {
        if (!_layout.IsInsidePlayable(x, z, 1.8f)) return false;
        if (!IsClearOfStructures(x, z, 1.4f)) return false;
        Vector2 p = new(x, z);
        foreach (Vector2 q in placed)
        {
            if (q.DistanceTo(p) < margin + 0.9f) return false;
        }
        return true;
    }

    // ----- Болото -----

    private void BuildSwampDecor()
    {
        var rng = new RandomNumberGenerator { Seed = 4201 };
        var placed = new List<Vector2>();

        // Чахлые ивы.
        int added = 0, attempts = 0;
        while (added < 46 && attempts < 6000)
        {
            attempts++;
            float x = rng.RandfRange(_layout.MinX + 4f, _layout.MaxX - 4f);
            float z = rng.RandfRange(_layout.MinZ + 4f, _layout.MaxZ - 4f);
            float h = _layout.Height(x, z);
            if (h < _layout.WaterY + 0.2f) continue;
            if (!IsFreeSpot(x, z, 4.2f, placed)) continue;
            RegionDecor.AddWillow(this, V(x, h - 0.05f, z), 0.85f + rng.Randf() * 0.45f, rng);
            placed.Add(new Vector2(x, z));
            added++;
        }

        // Мёртвые деревья и коряги.
        added = 0; attempts = 0;
        while (added < 18 && attempts < 1600)
        {
            attempts++;
            float x = rng.RandfRange(_layout.MinX + 3f, _layout.MaxX - 3f);
            float z = rng.RandfRange(_layout.MinZ + 3f, _layout.MaxZ - 3f);
            float h = _layout.Height(x, z);
            if (h < _layout.WaterY + 0.16f) continue;
            if (!IsFreeSpot(x, z, 2.4f, placed)) continue;
            RegionDecor.AddDeadTree(this, V(x, h - 0.05f, z), 0.85f + rng.Randf() * 0.5f, rng);
            placed.Add(new Vector2(x, z));
            added++;
        }

        // Кочки и кусты.
        added = 0; attempts = 0;
        while (added < 90 && attempts < 3000)
        {
            attempts++;
            float x = rng.RandfRange(_layout.MinX + 2f, _layout.MaxX - 2f);
            float z = rng.RandfRange(_layout.MinZ + 2f, _layout.MaxZ - 2f);
            float h = _layout.Height(x, z);
            if (h < _layout.WaterY + 0.14f) continue;
            if (!IsFreeSpot(x, z, 1.6f, placed)) continue;
            if (added % 2 == 0)
            {
                var bush = Palette.Sphere(0.5f + rng.Randf() * 0.45f, added % 4 == 0 ? Palette.Hex("#3f5236") : Palette.Hex("#4c5b3a"), V(x, h + 0.2f, z), false, this);
                bush.Scale = new Vector3(1.35f, 0.62f, 1.15f);
            }
            else
            {
                var tussock = Palette.Cylinder(0.32f + rng.Randf() * 0.25f, 0.5f + rng.Randf() * 0.3f, 0.28f, Palette.Hex("#4a5638"), V(x, h + 0.1f, z), 7, false, this);
                tussock.Rotation = V(0, rng.Randf() * 3f, 0);
            }
            placed.Add(new Vector2(x, z));
            added++;
        }

        // Мокрые камни.
        added = 0; attempts = 0;
        while (added < 34 && attempts < 1400)
        {
            attempts++;
            float x = rng.RandfRange(_layout.MinX + 2f, _layout.MaxX - 2f);
            float z = rng.RandfRange(_layout.MinZ + 2f, _layout.MaxZ - 2f);
            if (!IsFreeSpot(x, z, 1.5f, placed)) continue;
            float h = _layout.Height(x, z);
            float s = 0.4f + rng.Randf() * 0.65f;
            var rock = Palette.Sphere(s, added % 3 == 0 ? Palette.Hex("#5a615a") : Palette.Hex("#4c544e"), V(x, h + s * 0.22f, z), false, this);
            rock.Scale = new Vector3(1.25f, 0.62f, 1.05f);
            rock.Rotation = V(0, rng.Randf() * 3f, 0.12f);
            placed.Add(new Vector2(x, z));
            added++;
        }

        // Тростник и камыш по береговой линии (полоса воды у границ зоны).
        added = 0; attempts = 0;
        while (added < 64 && attempts < 9000)
        {
            attempts++;
            float x = rng.RandfRange(_layout.MinX - 10f, _layout.MaxX + 10f);
            float z = rng.RandfRange(_layout.MinZ - 10f, _layout.MaxZ + 10f);
            float h = _layout.Height(x, z);
            if (h < _layout.WaterY + 0.03f || h > _layout.WaterY + 0.35f) continue;
            if (!IsClearOfStructures(x, z, 1.6f)) continue;
            RegionDecor.AddReedCluster(this, V(x, h, z), 0.8f + rng.Randf() * 0.6f, rng);
            added++;
        }

        // Кувшинки и коряги на открытой воде.
        for (int i = 0; i < 110; i++)
        {
            float x = rng.RandfRange(_layout.WorldMinX + 3f, _layout.WorldMaxX - 3f);
            float z = rng.RandfRange(_layout.WorldMinZ + 3f, _layout.WorldMaxZ - 3f);
            float h = _layout.Height(x, z);
            if (h > _layout.WaterY - 0.05f) continue;
            if (i % 4 == 0)
            {
                var log = Palette.Cylinder(0.13f, 0.16f, 2.2f + rng.Randf() * 1.6f, Palette.Hex("#3a3328"), V(x, _layout.WaterY + 0.05f, z), 6, false, this);
                log.Rotation = V(Mathf.Pi / 2f + rng.RandfRange(-0.1f, 0.1f), rng.Randf() * 3f, 0);
            }
            else
            {
                float r = 0.35f + rng.Randf() * 0.45f;
                Palette.Cylinder(r, r, 0.025f, i % 3 == 0 ? Palette.Hex("#4a7a50") : Palette.Hex("#3f6b45"), V(x, _layout.WaterY + 0.035f, z), 9, false, this);
                if (i % 7 == 1)
                {
                    Palette.Sphere(0.08f, Palette.Hex("#e8d6dc"), V(x + 0.1f, _layout.WaterY + 0.065f, z - 0.05f), false, this);
                }
            }
        }
    }

    // ----- Нагорье -----

    private void BuildHighlandsDecor()
    {
        var rng = new RandomNumberGenerator { Seed = 6107 };
        var placed = new List<Vector2>();
        Color[] pineGreens = { Palette.Hex("#2f4a3a"), Palette.Hex("#3a5844"), Palette.Hex("#27402f") };

        // Хвойные сосны.
        int added = 0, attempts = 0;
        while (added < 62 && attempts < 6000)
        {
            attempts++;
            float x = rng.RandfRange(_layout.MinX + 3f, _layout.MaxX - 3f);
            float z = rng.RandfRange(_layout.MinZ + 3f, _layout.MaxZ - 3f);
            if (!IsFreeSpot(x, z, 4.0f, placed)) continue;
            float h = _layout.Height(x, z);
            RegionDecor.AddPine(this, V(x, h - 0.05f, z), 0.8f + rng.Randf() * 0.5f, rng, pineGreens, Palette.Hex("#4a3f33"));
            placed.Add(new Vector2(x, z));
            added++;
        }

        // Кусты.
        added = 0; attempts = 0;
        while (added < 34 && attempts < 1400)
        {
            attempts++;
            float x = rng.RandfRange(_layout.MinX + 2f, _layout.MaxX - 2f);
            float z = rng.RandfRange(_layout.MinZ + 2f, _layout.MaxZ - 2f);
            if (!IsFreeSpot(x, z, 1.7f, placed)) continue;
            float h = _layout.Height(x, z);
            var bush = Palette.Sphere(0.45f + rng.Randf() * 0.35f, added % 2 == 0 ? Palette.Hex("#4e6244") : Palette.Hex("#5a6d4a"), V(x, h + 0.22f, z), false, this);
            bush.Scale = new Vector3(1.25f, 0.65f, 1.2f);
            placed.Add(new Vector2(x, z));
            added++;
        }

        // Валуны.
        added = 0; attempts = 0;
        while (added < 64 && attempts < 2000)
        {
            attempts++;
            float x = rng.RandfRange(_layout.MinX + 2f, _layout.MaxX - 2f);
            float z = rng.RandfRange(_layout.MinZ + 2f, _layout.MaxZ - 2f);
            if (!IsFreeSpot(x, z, 1.7f, placed)) continue;
            float h = _layout.Height(x, z);
            float s = 0.55f + rng.Randf() * 0.95f;
            Color col = added % 3 == 0 ? Palette.Hex("#7b828c") : (added % 3 == 1 ? Palette.Hex("#6c737d") : Palette.Hex("#868c94"));
            var rock = Palette.Sphere(s, col, V(x, h + s * 0.28f, z), false, this);
            rock.Scale = new Vector3(1.2f, 0.78f, 1.0f);
            rock.Rotation = V(rng.RandfRange(-0.2f, 0.2f), rng.Randf() * 3f, rng.RandfRange(-0.2f, 0.2f));
            placed.Add(new Vector2(x, z));
            added++;
        }

        // Скальные выступы.
        added = 0; attempts = 0;
        while (added < 14 && attempts < 800)
        {
            attempts++;
            float x = rng.RandfRange(_layout.MinX + 3f, _layout.MaxX - 3f);
            float z = rng.RandfRange(_layout.MinZ + 3f, _layout.MaxZ - 3f);
            if (!IsFreeSpot(x, z, 3.6f, placed)) continue;
            float h = _layout.Height(x, z);
            float height = 1.8f + rng.Randf() * 2.4f;
            float rad = 0.7f + rng.Randf() * 0.7f;
            var node = new Node3D { Position = V(x, h - 0.15f, z), Rotation = V(0, rng.Randf() * 3f, 0) };
            AddChild(node);
            Palette.Cylinder(rad * 0.55f, rad, height, added % 2 == 0 ? Palette.Hex("#6e757f") : Palette.Hex("#7a818b"), V(0, height * 0.5f, 0), 6, false, node);
            Palette.Cylinder(rad * 0.75f, rad * 0.95f, 0.45f, Palette.Hex("#8d939b"), V(0, height * 0.3f, 0), 6, false, node).Rotation = V(0.1f, 0.3f, 0.08f);
            if (height > 2.8f)
            {
                Palette.Cylinder(0f, rad * 0.7f, 0.5f, Palette.Hex("#e8eef4"), V(0, height + 0.1f, 0), 6, false, node);
            }
            placed.Add(new Vector2(x, z));
            added++;
        }
    }

    // ----- Подземелье -----

    private static bool FindRoom(UndergroundRegionLayout ug, string id, out TunnelRoomDef room)
    {
        foreach (TunnelRoomDef r in ug.Rooms)
        {
            if (r.Id == id)
            {
                room = r;
                return true;
            }
        }
        room = null;
        return false;
    }

    private void BuildUndergroundDecor()
    {
        UndergroundRegionLayout ug = UndergroundRegionLayout.Instance;
        var rng = new RandomNumberGenerator { Seed = 5501 };
        var placed = new List<Vector2>();
        float ceil = UndergroundRegionLayout.CeilingY;
        Color[] rockCols = { Palette.Hex("#2f3540"), Palette.Hex("#38404c"), Palette.Hex("#2a2f39") };
        Color[] crystalCols = { Palette.Hex("#6fa8ff"), Palette.Hex("#8f7bff"), Palette.Hex("#5fd0c8") };

        // Свет в узлах сети: тёплый верх, холодный средний, фиолетовый нижний.
        BuildNodeLamp(ug, "hub0", 2.0f, 2.0f, Palette.Hex("#ffd08a"), 1.35f, 15f, true, 2.6f);
        BuildNodeLamp(ug, "hub1", 2.0f, 2.0f, Palette.Hex("#9fc8ff"), 1.35f, 15f, true, 2.6f);
        BuildNodeLamp(ug, "hub2", 2.0f, 2.0f, Palette.Hex("#b9a0ff"), 1.4f, 15f, true, 2.6f);
        BuildNodeLamp(ug, "e1", 1.8f, 1.8f, Palette.Hex("#ffcf90"), 1.15f, 11f, true, 2.4f);
        // rampw — тесная площадка на пандусе: без столба, только парящий светящийся кристалл.
        if (FindRoom(ug, "rampw", out TunnelRoomDef rampRoom))
        {
            AddTunnelOrb(V(rampRoom.X, rampRoom.Y + 1.5f, rampRoom.Z), Palette.Hex("#ffe0a8"), 1.1f, 10f);
        }

        // Свет и кристаллы в тупиках-урочищах.
        foreach (TunnelRoomDef room in ug.Rooms)
        {
            if (room == null || !room.Id.StartsWith("remote")) continue;
            Color glow = room.Y > -1.6f ? Palette.Hex("#9fc8ff") : (room.Y > -4.8f ? Palette.Hex("#ffcf90") : Palette.Hex("#c0a8ff"));
            RegionDecor.AddCrystalCluster(this, V(room.X, room.Y - 0.04f, room.Z), 0.95f, crystalCols, rng);
            AddChild(new OmniLight3D
            {
                Position = V(room.X, room.Y + 2.0f, room.Z),
                LightColor = glow,
                LightEnergy = 1.0f,
                OmniRange = 9.5f,
            });
        }

        // Свет на входах в лагеря (снаружи частокола, сбоку от ворот).
        foreach (CampDef camp in _layout.Forts)
        {
            Vector3 lp = _layout.CampLocalToWorld(camp, new Vector3(3.0f, 0f, 18.0f));
            if (!ug.TryGetTunnelFloor(lp.X, lp.Z, out float fy)) continue;
            if (!_layout.IsInsidePlayable(lp.X, lp.Z, 0.5f)) continue;
            BuildTunnelLamp(V(lp.X, fy, lp.Z), Palette.Hex("#ffcf90"), 0.95f, 11f, 2.6f);
        }

        // --- Декор только вне проходимой сети (на монолитной породе) и под потолком ---
        // Колонны от породы до потолка.
        int added = 0, attempts = 0;
        while (added < 24 && attempts < 3600)
        {
            attempts++;
            float x = rng.RandfRange(_layout.MinX + 3f, _layout.MaxX - 3f);
            float z = rng.RandfRange(_layout.MinZ + 3f, _layout.MaxZ - 3f);
            if (!IsRockSpot(x, z, 3.2f, placed)) continue;
            float baseY = UndergroundRegionLayout.RockY - 0.25f;
            float height = ceil - baseY;
            RegionDecor.AddColumn(this, V(x, baseY, z), 0.75f + rng.Randf() * 0.6f, height, rockCols[added % rockCols.Length], rng);
            placed.Add(new Vector2(x, z));
            added++;
        }
        // Сталагмиты на породе.
        added = 0; attempts = 0;
        while (added < 54 && attempts < 3600)
        {
            attempts++;
            float x = rng.RandfRange(_layout.MinX + 2f, _layout.MaxX - 2f);
            float z = rng.RandfRange(_layout.MinZ + 2f, _layout.MaxZ - 2f);
            if (!IsRockSpot(x, z, 2.2f, placed)) continue;
            float radius = 0.32f + rng.Randf() * 0.5f;
            float height = 0.9f + rng.Randf() * 2.2f;
            RegionDecor.AddStalagmite(this, V(x, UndergroundRegionLayout.RockY - 0.04f, z), radius, height, rockCols[added % rockCols.Length], rng);
            placed.Add(new Vector2(x, z));
            added++;
        }
        // Сталактиты под потолком (свисают сверху, ходьбе не мешают).
        for (int i = 0; i < 46; i++)
        {
            float x = rng.RandfRange(_layout.MinX + 2f, _layout.MaxX - 2f);
            float z = rng.RandfRange(_layout.MinZ + 2f, _layout.MaxZ - 2f);
            float radius = 0.28f + rng.Randf() * 0.5f;
            float height = 1.0f + rng.Randf() * 2.4f;
            RegionDecor.AddStalactite(this, V(x, ceil, z), radius, height, Palette.Hex("#242a34"), rng);
        }
        // Светящиеся грибы на породе.
        added = 0; attempts = 0;
        while (added < 22 && attempts < 2200)
        {
            attempts++;
            float x = rng.RandfRange(_layout.MinX + 2f, _layout.MaxX - 2f);
            float z = rng.RandfRange(_layout.MinZ + 2f, _layout.MaxZ - 2f);
            if (!IsRockSpot(x, z, 2.2f, placed)) continue;
            RegionDecor.AddMushroomCluster(this, V(x, UndergroundRegionLayout.RockY, z), 0.85f + rng.Randf() * 0.5f, rng);
            placed.Add(new Vector2(x, z));
            added++;
        }
        // Кристаллы на породе.
        added = 0; attempts = 0;
        while (added < 16 && attempts < 2200)
        {
            attempts++;
            float x = rng.RandfRange(_layout.MinX + 3f, _layout.MaxX - 3f);
            float z = rng.RandfRange(_layout.MinZ + 3f, _layout.MaxZ - 3f);
            if (!IsRockSpot(x, z, 2.4f, placed)) continue;
            RegionDecor.AddCrystalCluster(this, V(x, UndergroundRegionLayout.RockY - 0.04f, z), 0.85f + rng.Randf() * 0.5f, crystalCols, rng);
            placed.Add(new Vector2(x, z));
            added++;
        }
        // Каменные глыбы на породе.
        added = 0; attempts = 0;
        while (added < 26 && attempts < 1800)
        {
            attempts++;
            float x = rng.RandfRange(_layout.MinX + 2f, _layout.MaxX - 2f);
            float z = rng.RandfRange(_layout.MinZ + 2f, _layout.MaxZ - 2f);
            if (!IsRockSpot(x, z, 2.2f, placed)) continue;
            float s = 0.45f + rng.Randf() * 0.7f;
            var rock = Palette.Sphere(s, rockCols[added % rockCols.Length], V(x, UndergroundRegionLayout.RockY + s * 0.25f, z), false, this);
            rock.Scale = new Vector3(1.2f, 0.68f, 1.05f);
            rock.Rotation = V(0, rng.Randf() * 3f, 0.1f);
            placed.Add(new Vector2(x, z));
            added++;
        }
    }

    /// <summary>Свободное место на монолитной породе (вне пола тоннелей) с запасом от границ проходимой сети.</summary>
    private bool IsRockSpot(float x, float z, float margin, List<Vector2> placed)
    {
        if (!_layout.IsInsidePlayable(x, z, 1.5f)) return false;
        UndergroundRegionLayout ug = UndergroundRegionLayout.Instance;
        if (ug.IsTunnelFloor(x, z)) return false;
        if (new Vector2(x - _layout.SpawnX, z - (_layout.SpawnZ - 3f)).Length() < 14f) return false;
        if (new Vector2(x - _layout.ExitX, z - _layout.ExitZ).Length() < 12f) return false;
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.Tau / 8f;
            if (ug.IsTunnelFloor(x + Mathf.Cos(a) * margin, z + Mathf.Sin(a) * margin)) return false;
            if (ug.IsTunnelFloor(x + Mathf.Cos(a + 0.4f) * margin * 0.62f, z + Mathf.Sin(a + 0.4f) * margin * 0.62f)) return false;
        }
        foreach (Vector2 q in placed)
        {
            if (q.DistanceTo(new Vector2(x, z)) < margin + 0.8f) return false;
        }
        return true;
    }

    private void BuildNodeLamp(UndergroundRegionLayout ug, string roomId, float ox, float oz, Color glow, float energy, float range, bool withPost, float postHeight)
    {
        if (!FindRoom(ug, roomId, out TunnelRoomDef room)) return;
        float x = room.X + ox, z = room.Z + oz;
        float y = room.Y;
        if (ug.TryGetTunnelFloor(x, z, out float floorY)) y = floorY;
        if (withPost) BuildTunnelLamp(V(x, y, z), glow, energy, range, postHeight);
        else AddTunnelOrb(V(x, y + 1.5f, z), glow, energy, range);
    }

    /// <summary>Фонарный столб с тёплым/холодным светильником (без коллизий).</summary>
    private void BuildTunnelLamp(Vector3 basePos, Color glow, float energy, float range, float postHeight)
    {
        var post = new Node3D { Position = basePos };
        AddChild(post);
        Palette.Cylinder(0.08f, 0.12f, postHeight, Palette.Hex("#2a2d36"), V(0, postHeight * 0.5f, 0), 6, false, post);
        Palette.Box(V(0.44f, 0.08f, 0.44f), Palette.Hex("#3a3e48"), V(0, postHeight + 0.02f, 0), false, post);
        var cage = Palette.Box(V(0.3f, 0.36f, 0.3f), glow, V(0, postHeight + 0.26f, 0), true, post);
        cage.MaterialOverride = Palette.Emissive(glow, 1f);
        Palette.Box(V(0.4f, 0.08f, 0.4f), Palette.Hex("#23262d"), V(0, postHeight + 0.48f, 0), false, post);
        post.AddChild(new OmniLight3D
        {
            Position = V(0, postHeight + 0.35f, 0),
            LightColor = glow,
            LightEnergy = energy,
            OmniRange = range,
        });
    }

    /// <summary>Парящий светящийся кристалл-фонарь для тесных площадок (без столба).</summary>
    private void AddTunnelOrb(Vector3 pos, Color glow, float energy, float range)
    {
        var orb = Palette.Sphere(0.22f, glow, pos, false, this);
        orb.MaterialOverride = Palette.Emissive(glow, 1f);
        Palette.Cylinder(0.28f, 0.28f, 0.06f, Palette.Hex("#3a3e48"), V(pos.X, pos.Y - 0.26f, pos.Z), 10, false, this);
        AddChild(new OmniLight3D
        {
            Position = pos,
            LightColor = glow,
            LightEnergy = energy,
            OmniRange = range,
        });
    }
}
