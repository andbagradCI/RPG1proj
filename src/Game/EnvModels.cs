using System.Collections.Generic;
using Godot;

namespace Rpg1.Game;

/// <summary>
/// Процедурные фасеточные модели окружения в стиле «Гранёный камень»: хвойные и лиственные деревья,
/// ивы, сухостои, кусты, кочки, валуны и скальные горы. Геометрия собирается в ArrayMesh с плоскими
/// нормалями и цветом граней (vertex color), материалы — трипланарные текстуры EnvTextures;
/// меши деревьев, кустов и валунов кэшируются по вариантам.
/// </summary>
public static class EnvModels
{
    private const GeometryInstance3D.ShadowCastingSetting NoShadow = GeometryInstance3D.ShadowCastingSetting.Off;

    // ===== Построитель плоскогранных мешей =====

    public sealed class FacetMeshBuilder
    {
        private readonly List<Vector3> _verts = new();
        private readonly List<Vector3> _normals = new();
        private readonly List<Color> _colors = new();

        public int TriangleCount => _verts.Count / 3;

        public void Tri(Vector3 a, Vector3 b, Vector3 c, Color color, Vector3 outwardHint)
        {
            Vector3 n = (b - a).Cross(c - a);
            if (n.LengthSquared() < 1e-12f) return;
            n = n.Normalized();
            if (n.Dot(outwardHint) < 0f)
            {
                (b, c) = (c, b);
                n = -n;
            }
            // В Godot лицевая сторона треугольника — по часовой стрелке, если смотреть снаружи.
            _verts.Add(a);
            _verts.Add(c);
            _verts.Add(b);
            _normals.Add(n);
            _normals.Add(n);
            _normals.Add(n);
            _colors.Add(color);
            _colors.Add(color);
            _colors.Add(color);
        }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color color, Vector3 outwardHint)
        {
            Tri(a, b, c, color, outwardHint);
            Tri(a, c, d, color, outwardHint);
        }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color c1, Color c2, Vector3 outwardHint)
        {
            Tri(a, b, c, c1, outwardHint);
            Tri(a, c, d, c2, outwardHint);
        }

        public ArrayMesh Commit()
        {
            var mesh = new ArrayMesh();
            if (_verts.Count == 0) return mesh;
            var arrays = new Godot.Collections.Array();
            arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex] = _verts.ToArray();
            arrays[(int)Mesh.ArrayType.Normal] = _normals.ToArray();
            arrays[(int)Mesh.ArrayType.Color] = _colors.ToArray();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
            return mesh;
        }
    }

    // ===== Материалы с цветом вершин и трипланарной текстурой =====

    private static readonly Dictionary<string, StandardMaterial3D> VertexMatCache = new();

    public static StandardMaterial3D VertexMaterial(EnvTexKind kind, float rough = 0.95f)
    {
        string key = $"{(int)kind}|{rough:0.00}";
        if (VertexMatCache.TryGetValue(key, out StandardMaterial3D cached)) return cached;
        var mat = new StandardMaterial3D
        {
            AlbedoColor = Colors.White,
            Roughness = rough,
            Metallic = 0f,
            VertexColorUseAsAlbedo = true,
            CullMode = BaseMaterial3D.CullModeEnum.Disabled,
            AlbedoTexture = EnvTextures.Get(kind),
            Uv1Triplanar = true,
            Uv1WorldTriplanar = true,
            TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmaps,
        };
        float s = EnvTextures.ScaleFor(kind);
        mat.Uv1Scale = new Vector3(s, s, s);
        VertexMatCache[key] = mat;
        return mat;
    }

    private static StandardMaterial3D WoodMat => VertexMaterial(EnvTexKind.Wood);
    private static StandardMaterial3D FoliageMat => VertexMaterial(EnvTexKind.Foliage);
    private static StandardMaterial3D StoneMat => VertexMaterial(EnvTexKind.Stone);
    private static StandardMaterial3D SnowMat => VertexMaterial(EnvTexKind.Grain, 0.9f);

    public static Material ClothVertexMaterial => VertexMaterial(EnvTexKind.Cloth);
    public static Material MetalVertexMaterial => VertexMaterial(EnvTexKind.Metal, 0.45f);
    public static Material ThatchVertexMaterial => VertexMaterial(EnvTexKind.Thatch);
    public static Material WoodVertexMaterial => VertexMaterial(EnvTexKind.Wood);
    public static Material StoneVertexMaterial => VertexMaterial(EnvTexKind.Stone);
    public static Material FoliageVertexMaterial => VertexMaterial(EnvTexKind.Foliage);

    // ===== Вспомогательные функции =====

    private static Color Shade(Color c, float k)
    {
        return new Color(Mathf.Clamp(c.R * k, 0f, 1f), Mathf.Clamp(c.G * k, 0f, 1f), Mathf.Clamp(c.B * k, 0f, 1f), 1f);
    }

    private static Color Mix(Color a, Color b, float t)
    {
        return a.Lerp(b, Mathf.Clamp(t, 0f, 1f));
    }

    private static MeshInstance3D AddMesh(Node3D parent, ArrayMesh mesh, Material mat, string name)
    {
        var mi = new MeshInstance3D
        {
            Name = name,
            Mesh = mesh,
            MaterialOverride = mat,
            CastShadow = NoShadow,
        };
        parent.AddChild(mi);
        return mi;
    }

    /// <summary>Фасетный сужающийся «брусок» между точками p0 и p1 (ветви, стволы, жерди).</summary>
    private static void AddTaperedPrism(FacetMeshBuilder b, Vector3 p0, Vector3 p1, float r0, float r1, int sides, Color[] palette, RandomNumberGenerator rng, float twist = 0f)
    {
        Vector3 axis = p1 - p0;
        if (axis.LengthSquared() < 1e-8f) return;
        Vector3 dir = axis.Normalized();
        Vector3 u = dir.Cross(Mathf.Abs(dir.Y) > 0.92f ? Vector3.Right : Vector3.Up);
        if (u.LengthSquared() < 1e-6f) u = dir.Cross(Vector3.Forward);
        u = u.Normalized();
        Vector3 v = dir.Cross(u).Normalized();
        var a = new Vector3[sides];
        var c = new Vector3[sides];
        for (int j = 0; j < sides; j++)
        {
            float ang = twist + j * Mathf.Tau / sides;
            Vector3 radial = u * Mathf.Cos(ang) + v * Mathf.Sin(ang);
            a[j] = p0 + radial * r0 * rng.RandfRange(0.88f, 1.1f);
            c[j] = p1 + radial * r1 * rng.RandfRange(0.88f, 1.1f);
        }
        Vector3 midAxis = (p0 + p1) * 0.5f;
        for (int j = 0; j < sides; j++)
        {
            int j2 = (j + 1) % sides;
            Vector3 hint = (a[j] + a[j2] + c[j] + c[j2]) * 0.25f - midAxis;
            Color col = palette[(j + (int)(twist * 10f)) % palette.Length];
            b.Quad(a[j], a[j2], c[j2], c[j], col, Shade(col, 0.86f), hint);
        }
    }

    /// <summary>Корневые «лапы» у основания ствола.</summary>
    private static void AddRootFins(FacetMeshBuilder b, Color[] palette, RandomNumberGenerator rng, float baseR, float topR, float topY, int count)
    {
        for (int i = 0; i < count; i++)
        {
            float a = i * Mathf.Tau / count + rng.RandfRange(-0.22f, 0.22f);
            Vector3 dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            Vector3 side = new Vector3(-dir.Z, 0f, dir.X);
            float len = baseR * rng.RandfRange(1.45f, 1.9f);
            float halfW = baseR * rng.RandfRange(0.4f, 0.58f);
            Vector3 outer = dir * len + Vector3.Down * 0.16f;
            Vector3 left = dir * (baseR * 0.72f) + side * halfW + Vector3.Down * 0.12f;
            Vector3 right = dir * (baseR * 0.72f) - side * halfW + Vector3.Down * 0.12f;
            Vector3 top = dir * (topR + baseR * 0.12f) + Vector3.Up * topY;
            Vector3 topLeft = dir * topR + side * (topR * 0.95f) + Vector3.Up * topY * 0.82f;
            Vector3 topRight = dir * topR - side * (topR * 0.95f) + Vector3.Up * topY * 0.82f;
            Color col = palette[i % palette.Length];
            Color dark = Shade(col, 0.86f);
            b.Tri(outer, left, top, col, dir + Vector3.Up * 0.35f + side * 0.6f);
            b.Tri(outer, top, right, dark, dir + Vector3.Up * 0.35f - side * 0.6f);
            b.Tri(left, topLeft, top, col, side * 0.7f + Vector3.Up * 0.35f - dir * 0.5f);
            b.Tri(right, top, topRight, dark, -side * 0.7f + Vector3.Up * 0.35f - dir * 0.5f);
        }
    }

    /// <summary>Фасетный «ствол» из колец со слегка смещёнными центрами.</summary>
    private static void AddTrunkColumns(FacetMeshBuilder b, Vector3[] centers, float[] radii, int sides, Color[] palette, RandomNumberGenerator rng)
    {
        for (int k = 0; k < centers.Length - 1; k++)
        {
            float twist0 = k * 0.31f + rng.Randf() * 0.25f;
            float twist1 = (k + 1) * 0.31f + rng.Randf() * 0.25f;
            var ring0 = new Vector3[sides];
            var ring1 = new Vector3[sides];
            for (int j = 0; j < sides; j++)
            {
                float a0 = twist0 + j * Mathf.Tau / sides;
                float a1 = twist1 + j * Mathf.Tau / sides;
                ring0[j] = centers[k] + new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0)) * radii[k] * rng.RandfRange(0.88f, 1.12f);
                ring1[j] = centers[k + 1] + new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1)) * radii[k + 1] * rng.RandfRange(0.88f, 1.12f);
            }
            Vector3 midAxis = (centers[k] + centers[k + 1]) * 0.5f;
            for (int j = 0; j < sides; j++)
            {
                int j2 = (j + 1) % sides;
                Vector3 hint = (ring0[j] + ring0[j2] + ring1[j] + ring1[j2]) * 0.25f - midAxis;
                Color col = palette[(j + k * 2) % palette.Length];
                b.Quad(ring0[j], ring0[j2], ring1[j2], ring1[j], col, Shade(col, 0.87f), hint);
            }
        }
    }

    // ===== Хвойные деревья (ели/сосны) =====

    private static readonly Dictionary<string, (ArrayMesh Trunk, ArrayMesh Crown)> ConiferCache = new();

    private static (ArrayMesh Trunk, ArrayMesh Crown) GetConifer(int variant, int palette)
    {
        string key = $"c{palette}_{variant}";
        if (ConiferCache.TryGetValue(key, out (ArrayMesh, ArrayMesh) cached)) return cached;
        var rng = new RandomNumberGenerator { Seed = (ulong)(9100 + palette * 131 + variant * 17) };
        Color[] wood = palette switch
        {
            1 => new[] { Palette.Hex("#4c4034"), Palette.Hex("#40352b"), Palette.Hex("#57493b") },
            2 => new[] { Palette.Hex("#4a3f33"), Palette.Hex("#3c332a"), Palette.Hex("#564a3b") },
            _ => new[] { Palette.Hex("#5c4631"), Palette.Hex("#4b3827"), Palette.Hex("#6a5138") },
        };
        Color[] greens = palette switch
        {
            1 => new[] { Palette.Hex("#34513a"), Palette.Hex("#3b5a3e"), Palette.Hex("#2f4a35"), Palette.Hex("#406247") },
            2 => new[] { Palette.Hex("#2f4a3a"), Palette.Hex("#3a5844"), Palette.Hex("#27402f"), Palette.Hex("#446651") },
            _ => new[] { Palette.Hex("#3c5e35"), Palette.Hex("#44693b"), Palette.Hex("#36562f"), Palette.Hex("#4e7440") },
        };
        bool snowy = palette == 2;
        Color snowLight = Palette.Hex("#f2f6fa");
        Color snowShade = Palette.Hex("#c6d5e5");

        var trunk = new FacetMeshBuilder();
        Vector3[] tc =
        {
            new(0f, -0.28f, 0f),
            new(rng.RandfRange(-0.03f, 0.03f), 0.55f, rng.RandfRange(-0.03f, 0.03f)),
            new(rng.RandfRange(-0.05f, 0.05f), 1.45f, rng.RandfRange(-0.05f, 0.05f)),
            new(rng.RandfRange(-0.04f, 0.04f), 2.3f, rng.RandfRange(-0.04f, 0.04f)),
            new(rng.RandfRange(-0.03f, 0.03f), 3.0f, rng.RandfRange(-0.03f, 0.03f)),
        };
        float[] tr = { 0.36f, 0.27f, 0.2f, 0.135f, 0.075f };
        AddTrunkColumns(trunk, tc, tr, 6, wood, rng);
        AddRootFins(trunk, wood, rng, 0.34f, 0.26f, 0.55f, 5);

        var crown = new FacetMeshBuilder();
        float[] baseY = { 2.1f, 2.95f, 3.8f, 4.6f, 5.35f };
        float[] radii = { 1.78f, 1.5f, 1.22f, 0.94f, 0.66f };
        float[] tierH = { 1.62f, 1.5f, 1.42f, 1.32f, 1.28f };
        int n = 8 + (variant % 2);
        for (int t = 0; t < baseY.Length; t++)
        {
            float ox = rng.RandfRange(-0.1f, 0.1f) * (t + 1) * 0.3f;
            float oz = rng.RandfRange(-0.1f, 0.1f) * (t + 1) * 0.3f;
            float rot = t * 0.55f + variant * 0.8f;
            Vector3 apex = new(ox + rng.RandfRange(-0.07f, 0.07f), baseY[t] + tierH[t], oz + rng.RandfRange(-0.07f, 0.07f));
            var ring = new Vector3[n];
            for (int i = 0; i < n; i++)
            {
                float ang = rot + i * Mathf.Tau / n;
                bool longTip = (i % 2) == 0;
                float rr = radii[t] * (longTip ? rng.RandfRange(0.94f, 1.08f) : rng.RandfRange(0.54f, 0.67f));
                float yy = baseY[t] + (longTip ? -rng.RandfRange(0.18f, 0.32f) : rng.RandfRange(0.02f, 0.12f));
                ring[i] = new Vector3(ox + Mathf.Cos(ang) * rr, yy, oz + Mathf.Sin(ang) * rr);
            }
            Vector3 under = new(ox, baseY[t] - 0.18f, oz);
            for (int i = 0; i < n; i++)
            {
                int i2 = (i + 1) % n;
                Vector3 mid = (ring[i] + ring[i2]) * 0.5f;
                Vector3 hint = new(mid.X - ox, 0.55f, mid.Z - oz);
                bool longTip = (i % 2) == 0;
                Color baseCol = greens[(t + (longTip ? 0 : 2) + i / 2) % greens.Length];
                float tone = (longTip ? 1.06f : 0.92f) * rng.RandfRange(0.92f, 1.08f);
                Color col = Shade(baseCol, tone);
                bool snow = false;
                if (snowy && t >= 1)
                {
                    float chance = t switch { 1 => 0.16f, 2 => 0.44f, 3 => 0.74f, _ => 0.94f };
                    snow = rng.Randf() < chance * (longTip ? 1.1f : 0.8f);
                }
                if (snow)
                {
                    col = Mix(snowLight, snowShade, longTip ? rng.RandfRange(0f, 0.3f) : rng.RandfRange(0.35f, 0.75f));
                }
                crown.Tri(ring[i], ring[i2], apex, col, hint);
                Color underCol = Shade(greens[(i + t) % greens.Length], snowy ? 0.5f : 0.55f);
                crown.Tri(ring[i2], ring[i], under, underCol, Vector3.Down);
            }
        }
        var set = (trunk.Commit(), crown.Commit());
        ConiferCache[key] = set;
        return set;
    }

    public static void AddConifer(Node3D parent, Vector3 pos, float scale, float yaw, int variant, int palette)
    {
        (ArrayMesh trunk, ArrayMesh crown) = GetConifer(Mathf.PosMod(variant, 5), palette);
        var node = new Node3D { Name = "Conifer", Position = pos, Rotation = new Vector3(0f, yaw, 0f), Scale = Vector3.One * scale };
        parent.AddChild(node);
        AddMesh(node, trunk, WoodMat, "Trunk");
        AddMesh(node, crown, FoliageMat, "Crown");
    }

    // ===== Лиственные деревья (дубы/вязы) =====

    private static readonly Dictionary<int, (ArrayMesh Trunk, ArrayMesh Crown)> BroadleafCache = new();

    private static readonly Vector3[] IcoVerts = CreateIcoVerts();

    private static readonly int[,] IcoFaces =
    {
        { 0, 11, 5 }, { 0, 5, 1 }, { 0, 1, 7 }, { 0, 7, 10 }, { 0, 10, 11 },
        { 1, 5, 9 }, { 5, 11, 4 }, { 11, 10, 2 }, { 10, 7, 6 }, { 7, 1, 8 },
        { 3, 9, 4 }, { 3, 4, 2 }, { 3, 2, 6 }, { 3, 6, 8 }, { 3, 8, 9 },
        { 4, 9, 5 }, { 2, 4, 11 }, { 6, 2, 10 }, { 8, 6, 7 }, { 9, 8, 1 },
    };

    private static Vector3[] CreateIcoVerts()
    {
        float t = (1f + Mathf.Sqrt(5f)) * 0.5f;
        var v = new[]
        {
            new Vector3(-1, t, 0), new Vector3(1, t, 0), new Vector3(-1, -t, 0), new Vector3(1, -t, 0),
            new Vector3(0, -1, t), new Vector3(0, 1, t), new Vector3(0, -1, -t), new Vector3(0, 1, -t),
            new Vector3(t, 0, -1), new Vector3(t, 0, 1), new Vector3(-t, 0, -1), new Vector3(-t, 0, 1),
        };
        for (int i = 0; i < v.Length; i++) v[i] = v[i].Normalized();
        return v;
    }

    /// <summary>Фасетный «листовой» или каменный блок на основе икосаэдра с шумом вершин.</summary>
    private static void AddBlob(FacetMeshBuilder b, Vector3 center, Vector3 radii, Color[] palette, RandomNumberGenerator rng, float perturb = 0.18f, float shadeTop = 1.1f, float shadeBottom = 0.72f)
    {
        var pv = new Vector3[IcoVerts.Length];
        for (int i = 0; i < pv.Length; i++)
        {
            float k = 1f + rng.RandfRange(-perturb, perturb);
            Vector3 v = IcoVerts[i];
            pv[i] = center + new Vector3(v.X * radii.X * k, v.Y * radii.Y * k, v.Z * radii.Z * k);
        }
        for (int f = 0; f < IcoFaces.GetLength(0); f++)
        {
            Vector3 a = pv[IcoFaces[f, 0]];
            Vector3 c1 = pv[IcoFaces[f, 1]];
            Vector3 c2 = pv[IcoFaces[f, 2]];
            Vector3 centroid = (a + c1 + c2) / 3f;
            Vector3 n = (c1 - a).Cross(c2 - a);
            if (n.LengthSquared() < 1e-10f) continue;
            n = n.Normalized();
            if (n.Dot(centroid - center) < 0f) n = -n;
            float light = n.Y >= 0f ? Mathf.Lerp(1f, shadeTop, n.Y) : Mathf.Lerp(1f, shadeBottom, -n.Y);
            Color col = palette[(f + rng.RandiRange(0, 2)) % palette.Length];
            col = Shade(col, light * rng.RandfRange(0.93f, 1.08f));
            b.Tri(a, c1, c2, col, centroid - center);
        }
    }

    private static (ArrayMesh Trunk, ArrayMesh Crown) GetBroadleaf(int variant)
    {
        if (BroadleafCache.TryGetValue(variant, out (ArrayMesh, ArrayMesh) cached)) return cached;
        var rng = new RandomNumberGenerator { Seed = (ulong)(7300 + variant * 37) };
        Color[] wood = { Palette.Hex("#5a4632"), Palette.Hex("#6a523a"), Palette.Hex("#4c3a29"), Palette.Hex("#736046") };
        Color[] leaves = { Palette.Hex("#3f6237"), Palette.Hex("#4b713d"), Palette.Hex("#577c43"), Palette.Hex("#638748"), Palette.Hex("#365a31") };

        var trunk = new FacetMeshBuilder();
        Vector3[] tc =
        {
            new(0f, -0.28f, 0f),
            new(0.04f, 0.6f, -0.02f),
            new(-0.03f, 1.35f, 0.03f),
            new(0.1f, 2.0f, -0.03f),
            new(0.05f, 2.55f, 0.04f),
        };
        float[] tr = { 0.44f, 0.35f, 0.29f, 0.23f, 0.17f };
        AddTrunkColumns(trunk, tc, tr, 7, wood, rng);
        AddRootFins(trunk, wood, rng, 0.42f, 0.3f, 0.62f, 6);

        Vector3[] blobs =
        {
            new(0.0f, 4.45f, 0.0f),
            new(1.15f, 3.85f, 0.35f),
            new(-1.15f, 3.9f, -0.25f),
            new(0.35f, 3.8f, -1.1f),
            new(-0.35f, 3.85f, 1.15f),
            new(0.55f, 4.05f, 0.75f),
        };
        var crown = new FacetMeshBuilder();
        for (int i = 0; i < blobs.Length; i++)
        {
            Vector3 start = new(blobs[i].X * 0.1f, 1.75f + i * 0.09f, blobs[i].Z * 0.1f);
            AddTaperedPrism(trunk, start, blobs[i], 0.15f, 0.055f, 4, wood, rng, i * 0.7f);
        }
        for (int i = 0; i < blobs.Length; i++)
        {
            float r = i == 0 ? 1.28f : 1.1f;
            Vector3 c = blobs[i] + new Vector3(rng.RandfRange(-0.12f, 0.12f), rng.RandfRange(-0.1f, 0.12f), rng.RandfRange(-0.12f, 0.12f));
            Vector3 radii = new(r * (1.0f + rng.RandfRange(-0.05f, 0.1f)), r * rng.RandfRange(0.68f, 0.78f), r * (1.0f + rng.RandfRange(-0.05f, 0.1f)));
            AddBlob(crown, c, radii, leaves, rng, 0.18f, 1.13f, 0.7f);
        }
        var set = (trunk.Commit(), crown.Commit());
        BroadleafCache[variant] = set;
        return set;
    }

    public static void AddBroadleaf(Node3D parent, Vector3 pos, float scale, float yaw, int variant)
    {
        (ArrayMesh trunk, ArrayMesh crown) = GetBroadleaf(Mathf.PosMod(variant, 3));
        var node = new Node3D { Name = "Broadleaf", Position = pos, Rotation = new Vector3(0f, yaw, 0f), Scale = Vector3.One * scale };
        parent.AddChild(node);
        AddMesh(node, trunk, WoodMat, "Trunk");
        AddMesh(node, crown, FoliageMat, "Crown");
    }

    /// <summary>Лесное дерево: хвойное (в т.ч. для дальней стены) или лиственное для разнообразия.</summary>
    public static void AddForestTree(Node3D parent, Vector3 pos, float scale, RandomNumberGenerator rng, bool backdrop)
    {
        float yaw = rng.Randf() * Mathf.Tau;
        if (!backdrop && rng.Randf() < 0.3f)
        {
            AddBroadleaf(parent, pos, scale * 0.9f, yaw, rng.RandiRange(0, 2));
            return;
        }
        AddConifer(parent, pos, scale, yaw, rng.RandiRange(0, 4), backdrop ? 1 : 0);
    }

    /// <summary>Сосна нагорья: холодная палитра, часть граней укрыта снегом.</summary>
    public static void AddHighlandsPine(Node3D parent, Vector3 pos, float scale, RandomNumberGenerator rng)
    {
        AddConifer(parent, pos, scale, rng.Randf() * Mathf.Tau, rng.RandiRange(0, 4), 2);
    }

    // ===== Ива =====

    private static readonly Dictionary<int, (ArrayMesh Trunk, ArrayMesh Canopy)> WillowCache = new();

    private static (ArrayMesh Trunk, ArrayMesh Canopy) GetWillow(int variant)
    {
        if (WillowCache.TryGetValue(variant, out (ArrayMesh, ArrayMesh) cached)) return cached;
        var rng = new RandomNumberGenerator { Seed = (ulong)(5200 + variant * 43) };
        Color[] bark = { Palette.Hex("#3a3226"), Palette.Hex("#463b2c"), Palette.Hex("#302a20") };
        Color[] greens = { Palette.Hex("#35492f"), Palette.Hex("#3e5334"), Palette.Hex("#2f422c"), Palette.Hex("#4a5f39") };
        Color[] strands = { Palette.Hex("#3e5535"), Palette.Hex("#4f6740"), Palette.Hex("#5d7548"), Palette.Hex("#45603b") };

        var trunk = new FacetMeshBuilder();
        Vector3[] tc =
        {
            new(0f, -0.28f, 0f),
            new(0.12f, 0.9f, 0.05f),
            new(-0.08f, 1.8f, 0.12f),
            new(0.15f, 2.55f, -0.05f),
            new(0.05f, 3.1f, 0.1f),
        };
        float[] tr = { 0.44f, 0.34f, 0.27f, 0.2f, 0.13f };
        AddTrunkColumns(trunk, tc, tr, 6, bark, rng);
        AddRootFins(trunk, bark, rng, 0.42f, 0.28f, 0.56f, 5);

        Vector3[] blobs =
        {
            new(0.0f, 3.9f, 0.0f),
            new(1.3f, 3.45f, 0.35f),
            new(-1.25f, 3.5f, -0.3f),
            new(0.45f, 3.4f, -1.15f),
            new(-0.5f, 3.45f, 1.1f),
            new(0.1f, 3.25f, 0.2f),
        };
        for (int i = 1; i < blobs.Length; i++)
        {
            Vector3 start = new(blobs[i].X * 0.16f, 2.15f + i * 0.1f, blobs[i].Z * 0.16f);
            AddTaperedPrism(trunk, start, blobs[i], 0.13f, 0.05f, 5, bark, rng, i * 0.9f);
        }

        var canopy = new FacetMeshBuilder();
        for (int i = 0; i < blobs.Length; i++)
        {
            Vector3 c = blobs[i] + new Vector3(rng.RandfRange(-0.1f, 0.1f), rng.RandfRange(-0.08f, 0.1f), rng.RandfRange(-0.1f, 0.1f));
            float rx = (i == 0 ? 1.38f : 1.1f) * rng.RandfRange(0.95f, 1.1f);
            Vector3 radii = new(rx, rx * rng.RandfRange(0.42f, 0.5f), rx * rng.RandfRange(0.9f, 1.05f));
            AddBlob(canopy, c, radii, greens, rng, 0.16f, 1.1f, 0.7f);
        }
        // Свисающие плети мха и листвы.
        int count = 13 + variant * 2;
        for (int i = 0; i < count; i++)
        {
            float a = i * Mathf.Tau / count + rng.RandfRange(-0.2f, 0.2f);
            float dist = rng.RandfRange(1.05f, 1.65f);
            float sx = Mathf.Cos(a) * dist, sz = Mathf.Sin(a) * dist * 0.92f;
            float topY = rng.RandfRange(3.2f, 3.65f);
            float len = rng.RandfRange(1.1f, 1.95f);
            Vector3 p0 = new(sx, topY, sz);
            Vector3 p1 = new(sx * 1.12f, topY - len, sz * 1.12f);
            Color col = strands[i % strands.Length];
            AddTaperedPrism(canopy, p0, p1, 0.075f, 0.018f, 3, new[] { col, Shade(col, 1.08f), Shade(col, 0.86f) }, rng, i * 0.4f);
        }
        var set = (trunk.Commit(), canopy.Commit());
        WillowCache[variant] = set;
        return set;
    }

    public static void AddWillow(Node3D parent, Vector3 pos, float scale, RandomNumberGenerator rng)
    {
        (ArrayMesh trunk, ArrayMesh canopy) = GetWillow(rng.RandiRange(0, 2));
        var node = new Node3D { Name = "Willow", Position = pos, Rotation = new Vector3(0f, rng.Randf() * Mathf.Tau, 0f), Scale = Vector3.One * scale };
        parent.AddChild(node);
        AddMesh(node, trunk, WoodMat, "Trunk");
        AddMesh(node, canopy, FoliageMat, "Canopy");
    }

    // ===== Сухостой =====

    private static readonly Dictionary<int, ArrayMesh> DeadTreeCache = new();

    private static ArrayMesh GetDeadTree(int variant)
    {
        if (DeadTreeCache.TryGetValue(variant, out ArrayMesh cached)) return cached;
        var rng = new RandomNumberGenerator { Seed = (ulong)(4400 + variant * 29) };
        Color[] bark = { Palette.Hex("#3b352b"), Palette.Hex("#463f33"), Palette.Hex("#332e25"), Palette.Hex("#51483a") };
        var b = new FacetMeshBuilder();
        Vector3[] tc =
        {
            new(0f, -0.26f, 0f),
            new(0.1f, 0.7f, 0.06f),
            new(-0.08f, 1.5f, -0.04f),
            new(0.14f, 2.25f, 0.08f),
            new(0.22f, 2.95f, -0.02f),
        };
        float[] tr = { 0.3f, 0.23f, 0.18f, 0.13f, 0.075f };
        AddTrunkColumns(b, tc, tr, 6, bark, rng);
        AddRootFins(b, bark, rng, 0.28f, 0.2f, 0.46f, 5);
        // Кривые ветви в два колена.
        int branches = 4 + variant % 2;
        for (int i = 0; i < branches; i++)
        {
            float a = i * Mathf.Tau / branches + rng.RandfRange(-0.35f, 0.35f);
            float y0 = 1.75f + i * 0.18f + rng.RandfRange(-0.12f, 0.12f);
            float len1 = rng.RandfRange(0.85f, 1.25f);
            Vector3 start = new(tc[2].X * 0.7f, y0, tc[2].Z * 0.7f);
            Vector3 mid = start + new Vector3(Mathf.Cos(a) * len1, rng.RandfRange(0.45f, 0.8f), Mathf.Sin(a) * len1);
            float a2 = a + rng.RandfRange(-0.7f, 0.7f);
            Vector3 end = mid + new Vector3(Mathf.Cos(a2) * len1 * 0.62f, rng.RandfRange(0.3f, 0.65f), Mathf.Sin(a2) * len1 * 0.62f);
            AddTaperedPrism(b, start, mid, 0.085f, 0.055f, 5, bark, rng, i);
            AddTaperedPrism(b, mid, end, 0.055f, 0.022f, 4, bark, rng, i * 1.3f);
            if (i % 2 == 0)
            {
                Vector3 twig = mid + new Vector3(Mathf.Cos(a2 + 1.1f) * len1 * 0.4f, rng.RandfRange(0.05f, 0.28f), Mathf.Sin(a2 + 1.1f) * len1 * 0.4f);
                AddTaperedPrism(b, mid, twig, 0.035f, 0.012f, 3, bark, rng, i * 0.7f);
            }
        }
        // Пара мшистых плетей.
        Color moss = Palette.Hex("#4d5c3a");
        for (int i = 0; i < 2; i++)
        {
            float a = i * Mathf.Pi + rng.RandfRange(-0.5f, 0.5f);
            Vector3 p0 = new(Mathf.Cos(a) * 0.85f, 2.55f + i * 0.15f, Mathf.Sin(a) * 0.85f);
            Vector3 p1 = p0 + new Vector3(Mathf.Cos(a) * 0.15f, -rng.RandfRange(0.7f, 1.1f), Mathf.Sin(a) * 0.15f);
            AddTaperedPrism(b, p0, p1, 0.05f, 0.015f, 3, new[] { moss, Shade(moss, 0.85f) }, rng, i);
        }
        ArrayMesh mesh = b.Commit();
        DeadTreeCache[variant] = mesh;
        return mesh;
    }

    public static void AddDeadTree(Node3D parent, Vector3 pos, float scale, RandomNumberGenerator rng)
    {
        ArrayMesh mesh = GetDeadTree(rng.RandiRange(0, 2));
        var mi = new MeshInstance3D
        {
            Name = "DeadTree",
            Mesh = mesh,
            MaterialOverride = WoodMat,
            Position = pos,
            Rotation = new Vector3(0f, rng.Randf() * Mathf.Tau, 0f),
            Scale = Vector3.One * scale,
            CastShadow = NoShadow,
        };
        parent.AddChild(mi);
    }

    // ===== Кусты и кочки =====

    private static readonly Dictionary<int, ArrayMesh> BushCache = new();

    private static ArrayMesh GetBush(int variant, int palette)
    {
        int key = palette * 10 + variant;
        if (BushCache.TryGetValue(key, out ArrayMesh cached)) return cached;
        var rng = new RandomNumberGenerator { Seed = (ulong)(3300 + key * 19) };
        Color[] greens = palette switch
        {
            1 => new[] { Palette.Hex("#4e6244"), Palette.Hex("#5a6d4a"), Palette.Hex("#445a3d"), Palette.Hex("#667852") },
            2 => new[] { Palette.Hex("#3f5236"), Palette.Hex("#4c5b3a"), Palette.Hex("#35462f"), Palette.Hex("#586846") },
            _ => new[] { Palette.Hex("#4a6b3c"), Palette.Hex("#547a42"), Palette.Hex("#406034"), Palette.Hex("#5f8649") },
        };
        var b = new FacetMeshBuilder();
        int count = 4 + variant % 2;
        for (int i = 0; i < count; i++)
        {
            float a = i * Mathf.Tau / count + rng.RandfRange(-0.3f, 0.3f);
            float r = i == 0 ? 0f : rng.RandfRange(0.28f, 0.55f);
            Vector3 c = new(Mathf.Cos(a) * r, 0.3f + rng.RandfRange(0.02f, 0.22f), Mathf.Sin(a) * r * 0.9f);
            Vector3 radii = new(rng.RandfRange(0.42f, 0.6f), rng.RandfRange(0.3f, 0.44f), rng.RandfRange(0.42f, 0.58f));
            AddBlob(b, c, radii, greens, rng, 0.17f, 1.1f, 0.68f);
        }
        ArrayMesh mesh = b.Commit();
        BushCache[key] = mesh;
        return mesh;
    }

    public static void AddBush(Node3D parent, Vector3 pos, float scale, RandomNumberGenerator rng, int palette = 0)
    {
        ArrayMesh mesh = GetBush(rng.RandiRange(0, 3), palette);
        var mi = new MeshInstance3D
        {
            Name = "Bush",
            Mesh = mesh,
            MaterialOverride = FoliageMat,
            Position = pos,
            Rotation = new Vector3(0f, rng.Randf() * Mathf.Tau, 0f),
            Scale = Vector3.One * scale,
            CastShadow = NoShadow,
        };
        parent.AddChild(mi);
    }

    private static readonly Dictionary<int, ArrayMesh> TussockCache = new();

    private static ArrayMesh GetTussock(int variant)
    {
        if (TussockCache.TryGetValue(variant, out ArrayMesh cached)) return cached;
        var rng = new RandomNumberGenerator { Seed = (ulong)(2600 + variant * 23) };
        Color[] cols = { Palette.Hex("#4a5638"), Palette.Hex("#5d6a42"), Palette.Hex("#69764a"), Palette.Hex("#3f4b31") };
        var b = new FacetMeshBuilder();
        int blades = 11 + variant * 2;
        for (int i = 0; i < blades; i++)
        {
            float a = i * Mathf.Tau / blades + rng.RandfRange(-0.25f, 0.25f);
            Vector3 dir = new(Mathf.Cos(a), 0f, Mathf.Sin(a));
            Vector3 side = new(-dir.Z, 0f, dir.X);
            float baseR = rng.RandfRange(0.08f, 0.3f);
            float h = rng.RandfRange(0.5f, 0.92f);
            float lean = rng.RandfRange(0.12f, 0.4f);
            Vector3 p0 = dir * baseR;
            Vector3 p1 = dir * (baseR + lean) + Vector3.Up * h;
            float w = rng.RandfRange(0.07f, 0.11f);
            Color col = cols[i % cols.Length];
            // Треугольный «лист» из двух граней.
            Vector3 l0 = p0 - side * w;
            Vector3 r0 = p0 + side * w;
            Vector3 l1 = p1 - side * w * 0.35f;
            Vector3 r1 = p1 + side * w * 0.35f;
            b.Quad(l0, r0, r1, l1, col, Shade(col, 0.82f), side + Vector3.Up * 0.2f + dir * 0.4f);
            b.Quad(r0, l0, l1, r1, Shade(col, 0.82f), col, -side + Vector3.Up * 0.2f + dir * 0.4f);
        }
        ArrayMesh mesh = b.Commit();
        TussockCache[variant] = mesh;
        return mesh;
    }

    public static void AddTussock(Node3D parent, Vector3 pos, float scale, RandomNumberGenerator rng)
    {
        ArrayMesh mesh = GetTussock(rng.RandiRange(0, 2));
        var mi = new MeshInstance3D
        {
            Name = "Tussock",
            Mesh = mesh,
            MaterialOverride = FoliageMat,
            Position = pos,
            Rotation = new Vector3(0f, rng.Randf() * Mathf.Tau, 0f),
            Scale = Vector3.One * scale,
            CastShadow = NoShadow,
        };
        parent.AddChild(mi);
    }

    // ===== Валуны =====

    private static readonly Dictionary<string, ArrayMesh> BoulderCache = new();

    private static ArrayMesh GetBoulder(int variant, Color color)
    {
        string key = $"b{variant}_{color.R:0.000}_{color.G:0.000}_{color.B:0.000}";
        if (BoulderCache.TryGetValue(key, out ArrayMesh cached)) return cached;
        var rng = new RandomNumberGenerator { Seed = (ulong)(1800 + variant * 31) };
        Color[] palette =
        {
            color,
            Shade(color, 0.86f),
            Shade(color, 1.08f),
            Shade(color, 0.93f),
        };
        var b = new FacetMeshBuilder();
        AddBlob(b, Vector3.Zero, new Vector3(1f, 0.8f, 0.92f), palette, rng, 0.2f, 1.08f, 0.74f);
        ArrayMesh mesh = b.Commit();
        BoulderCache[key] = mesh;
        return mesh;
    }

    public static MeshInstance3D AddBoulder(Node3D parent, Vector3 pos, Vector3 scale, float yaw, Color color, RandomNumberGenerator rng, int? variantOverride = null)
    {
        int variant = variantOverride ?? rng.RandiRange(0, 5);
        ArrayMesh mesh = GetBoulder(variant, color);
        var mi = new MeshInstance3D
        {
            Name = "Boulder",
            Mesh = mesh,
            MaterialOverride = StoneMat,
            Position = pos,
            Rotation = new Vector3(rng.RandfRange(-0.12f, 0.12f), yaw, rng.RandfRange(-0.12f, 0.12f)),
            Scale = scale,
            CastShadow = NoShadow,
        };
        parent.AddChild(mi);
        return mi;
    }

    // ===== Фасетные горы =====

    /// <summary>
    /// Скальная гора: несколько ярусов-колец с рёбрами, смещённая вершина, боковой отрог и утёс-подножие.
    /// Грани выше снеговой линии (с неровной границей) выносятся в отдельный «снежный» меш.
    /// </summary>
    public static void AddMountain(Node3D parent, float x, float z, float baseRadius, float height, RandomNumberGenerator rng, Color[] rocks, Color snow, int variant)
    {
        var rock = new FacetMeshBuilder();
        var snowB = new FacetMeshBuilder();
        float snowLine = height * Mathf.Lerp(0.58f, 0.67f, (variant % 5) / 4f);
        Color snowLight = Mix(snow, new Color(0.98f, 0.99f, 1f), 0.35f);
        Color snowShade = snow.Lerp(new Color(0.72f, 0.8f, 0.9f), 0.5f);

        // Главная вершина.
        float ax = rng.RandfRange(-0.22f, 0.22f) * baseRadius;
        float az = rng.RandfRange(-0.22f, 0.22f) * baseRadius;
        AddPeak(rock, snowB, Vector3.Zero, baseRadius, height, 11 + variant % 4, 6, ax, az, 0f, snowLine, height, rocks, snowLight, snowShade, rng, variant);

        // Боковой отрог (меньшая вершина) и утёс у подножия.
        float sideAngle = rng.RandfRange(0f, Mathf.Tau);
        float sideDist = baseRadius * rng.RandfRange(0.5f, 0.72f);
        Vector3 sc = new(Mathf.Cos(sideAngle) * sideDist, 0f, Mathf.Sin(sideAngle) * sideDist);
        float sideH = height * rng.RandfRange(0.48f, 0.68f);
        float sideR = baseRadius * rng.RandfRange(0.44f, 0.56f);
        AddPeak(rock, snowB, sc, sideR, sideH, 7 + variant % 2, 4, rng.RandfRange(-0.25f, 0.25f) * sideR, rng.RandfRange(-0.25f, 0.25f) * sideR, 0f, snowLine, height, rocks, snowLight, snowShade, rng, variant + 1);

        float footAngle = sideAngle + Mathf.Pi * rng.RandfRange(0.55f, 0.95f);
        float footDist = baseRadius * rng.RandfRange(0.55f, 0.78f);
        Vector3 fc = new(Mathf.Cos(footAngle) * footDist, 0f, Mathf.Sin(footAngle) * footDist);
        float footH = height * rng.RandfRange(0.22f, 0.34f);
        float footR = baseRadius * rng.RandfRange(0.32f, 0.42f);
        AddPeak(rock, snowB, fc, footR, footH, 6, 3, rng.RandfRange(-0.2f, 0.2f) * footR, rng.RandfRange(-0.2f, 0.2f) * footR, 0f, snowLine, height, rocks, snowLight, snowShade, rng, variant + 2);

        var root = new Node3D { Name = "Mountain", Position = new Vector3(x, 0f, z) };
        parent.AddChild(root);
        AddMesh(root, rock.Commit(), StoneMat, "Rock");
        if (snowB.TriangleCount > 0) AddMesh(root, snowB.Commit(), SnowMat, "Snow");
    }

    private static void AddPeak(
        FacetMeshBuilder rock, FacetMeshBuilder snowB, Vector3 center, float baseRadius, float peakHeight,
        int sides, int levels, float apexOffX, float apexOffZ, float baseY, float snowAbsY, float mainHeight,
        Color[] rocks, Color snowLight, Color snowShade, RandomNumberGenerator rng, int variant)
    {
        var fr = new float[levels + 1];
        for (int k = 0; k <= levels; k++) fr[k] = k / (float)levels * 0.86f;
        var spine = new float[sides];
        for (int j = 0; j < sides; j++) spine[j] = rng.RandfRange(0.84f, 1.16f);
        var rings = new Vector3[levels + 1][];
        for (int k = 0; k <= levels; k++)
        {
            float f = fr[k];
            float ringScale = Mathf.Pow(1f - f, 0.92f);
            float cx = center.X + apexOffX * Mathf.Pow(f, 1.35f);
            float cz = center.Z + apexOffZ * Mathf.Pow(f, 1.35f);
            float y = k == 0 ? -0.7f : center.Y + baseY + peakHeight * f + rng.RandfRange(-0.03f, 0.03f) * peakHeight;
            rings[k] = new Vector3[sides];
            for (int j = 0; j < sides; j++)
            {
                float ang = j * Mathf.Tau / sides + k * 0.12f;
                float ridge = spine[j] + 0.13f * Mathf.Sin(j * 2.2f + f * 4f + variant);
                float rr = baseRadius * ringScale * ridge * rng.RandfRange(0.9f, 1.1f);
                if (k == 0) rr *= 1.06f;
                rings[k][j] = new Vector3(cx + Mathf.Cos(ang) * rr, y, cz + Mathf.Sin(ang) * rr);
            }
        }
        Vector3 apex = new(center.X + apexOffX + rng.RandfRange(-0.05f, 0.05f) * baseRadius, center.Y + baseY + peakHeight, center.Z + apexOffZ + rng.RandfRange(-0.05f, 0.05f) * baseRadius);
        Vector3 axisMid = new(center.X + apexOffX * 0.5f, center.Y + baseY + peakHeight * 0.5f, center.Z + apexOffZ * 0.5f);

        void Face(Vector3 a, Vector3 b, Vector3 c, int seed)
        {
            Vector3 centroid = (a + b + c) / 3f;
            Vector3 n = (b - a).Cross(c - a);
            if (n.LengthSquared() < 1e-10f) return;
            n = n.Normalized();
            Vector3 hint = centroid - axisMid;
            hint.Y *= 0.35f;
            if (n.Dot(hint) < 0f) n = -n;
            // Снег: выше снеговой линии, с неровной границей и реже на крутых стенах.
            float jitter = ((seed * 37 + variant * 11) % 13) / 13f - 0.5f;
            bool isSnow = centroid.Y > snowAbsY + (1f - n.Y) * 2.2f + jitter * 2.6f;
            if (isSnow)
            {
                Color sc = Mix(snowLight, snowShade, Mathf.Clamp((1f - n.Y) * 0.8f + rng.RandfRange(0f, 0.25f), 0f, 1f));
                snowB.Tri(a, b, c, sc, hint);
                return;
            }
            float hFrac = Mathf.Clamp(centroid.Y / Mathf.Max(1f, mainHeight), 0f, 1f);
            Color baseCol = rocks[Mathf.PosMod(seed + variant, rocks.Length)];
            float tone = (0.9f + rng.Randf() * 0.2f) * Mathf.Lerp(0.84f, 1.06f, hFrac);
            if (n.Y < 0f) tone *= 0.88f;
            rock.Tri(a, b, c, Shade(baseCol, tone), hint);
        }

        int faceSeed = 0;
        for (int k = 0; k < levels; k++)
        {
            for (int j = 0; j < sides; j++)
            {
                int j2 = (j + 1) % sides;
                Vector3 a = rings[k][j], b = rings[k][j2], c = rings[k + 1][j2], d = rings[k + 1][j];
                if ((j + k) % 2 == 0)
                {
                    Face(a, b, c, faceSeed++);
                    Face(a, c, d, faceSeed++);
                }
                else
                {
                    Face(a, b, d, faceSeed++);
                    Face(b, c, d, faceSeed++);
                }
            }
        }
        for (int j = 0; j < sides; j++)
        {
            int j2 = (j + 1) % sides;
            Face(rings[levels][j], rings[levels][j2], apex, faceSeed++);
        }
    }
}
