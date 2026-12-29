using Godot;

namespace Rpg1.Game;

/// <summary>Палитра и фабрика материалов окружения: цвета + процедурные текстуры (дерево, камень, ткань, листва).</summary>
public static class Palette
{
    public static Color Hex(string hex)
    {
        if (string.IsNullOrEmpty(hex)) return new Color(1, 1, 1);
        hex = hex.TrimStart('#');
        if (hex.Length == 8)
        {
            hex = hex.Substring(0, 6);
        }
        float r = 0, g = 0, b = 0;
        if (hex.Length >= 6)
        {
            r = System.Convert.ToInt32(hex.Substring(0, 2), 16) / 255f;
            g = System.Convert.ToInt32(hex.Substring(2, 2), 16) / 255f;
            b = System.Convert.ToInt32(hex.Substring(4, 2), 16) / 255f;
        }
        return new Color(r, g, b);
    }

    public static Color WithAlpha(Color c, float alpha) => new(c.R, c.G, c.B, alpha);

    public static StandardMaterial3D Mat(string hex, float rough = 0.95f) => Mat(Hex(hex), rough);

    private static readonly System.Collections.Generic.Dictionary<string, StandardMaterial3D> MatCache = new();

    /// <summary>
    /// Материал окружения: цвет умножается на процедурную текстуру (дерево/камень/ткань/листва и т. д.),
    /// спроецированную трипланарно в мировых координатах. Материалы кэшируются по цвету и шероховатости.
    /// </summary>
    public static StandardMaterial3D Mat(Color color, float rough = 0.95f)
    {
        string key = $"{color.R:0.000},{color.G:0.000},{color.B:0.000},{color.A:0.000}|{rough:0.00}";
        if (MatCache.TryGetValue(key, out StandardMaterial3D cached)) return cached;
        var mat = new StandardMaterial3D
        {
            Roughness = rough,
            Metallic = 0.0f,
        };
        EnvTextures.Apply(mat, color, EnvTextures.KindFor(color));
        MatCache[key] = mat;
        return mat;
    }

    public static StandardMaterial3D Unshaded(string hex) => Unshaded(Hex(hex), 1f);

    public static StandardMaterial3D Unshaded(Color color, float alpha = 1f)
    {
        return new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            AlbedoColor = new Color(color.R, color.G, color.B, alpha),
            Transparency = alpha < 1f ? BaseMaterial3D.TransparencyEnum.Alpha : BaseMaterial3D.TransparencyEnum.Disabled,
            CullMode = BaseMaterial3D.CullModeEnum.Disabled,
        };
    }

    public static StandardMaterial3D Emissive(Color color, float alpha = 1f)
    {
        return new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            AlbedoColor = new Color(color.R, color.G, color.B, alpha),
            Transparency = alpha < 1f ? BaseMaterial3D.TransparencyEnum.Alpha : BaseMaterial3D.TransparencyEnum.Disabled,
            EmissionEnabled = true,
            Emission = color,
            EmissionEnergyMultiplier = 1.5f,
        };
    }

    public static MeshInstance3D Box(Vector3 size, Color color, Vector3 pos, bool unshaded = false, Node parent = null)
    {
        var mi = new MeshInstance3D
        {
            Mesh = new BoxMesh { Size = size },
            MaterialOverride = unshaded ? Unshaded(color) : Mat(color),
            Position = pos,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        parent?.AddChild(mi);
        return mi;
    }

    public static MeshInstance3D Cylinder(float topRadius, float bottomRadius, float height, Color color, Vector3 pos, int segments = 12, bool unshaded = false, Node parent = null)
    {
        var mi = new MeshInstance3D
        {
            Mesh = new CylinderMesh
            {
                TopRadius = topRadius,
                BottomRadius = bottomRadius,
                Height = height,
                RadialSegments = segments,
                Rings = 1,
            },
            MaterialOverride = unshaded ? Unshaded(color) : Mat(color),
            Position = pos,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        parent?.AddChild(mi);
        return mi;
    }

    public static MeshInstance3D Sphere(float radius, Color color, Vector3 pos, bool unshaded = false, Node parent = null)
    {
        var mi = new MeshInstance3D
        {
            Mesh = new SphereMesh { Radius = radius, Height = radius * 2f, RadialSegments = 12, Rings = 6 },
            MaterialOverride = unshaded ? Unshaded(color) : Mat(color),
            Position = pos,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        parent?.AddChild(mi);
        return mi;
    }

    public static MeshInstance3D Capsule(float radius, float height, Color color, Vector3 pos, Node parent = null)
    {
        var mi = new MeshInstance3D
        {
            Mesh = new CapsuleMesh { Radius = radius, Height = height, RadialSegments = 12, Rings = 4 },
            MaterialOverride = Mat(color),
            Position = pos,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        parent?.AddChild(mi);
        return mi;
    }
}
