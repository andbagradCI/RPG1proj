using System;
using System.Collections.Generic;
using Godot;

namespace Rpg1.Game;

/// <summary>Тип поверхности запечённого персонажа: выбирает процедурную текстуру в шейдере.</summary>
public enum CharTexKind
{
    Auto = -1,
    SkinHuman = 0,
    SkinTroll = 1,
    Cloth = 2,
    Leather = 3,
    Metal = 4,
    Wood = 5,
    Bone = 6,
    Moss = 7,
    Hair = 8,
}

/// <summary>
/// Процедурные текстуры персонажей (без внешних ассетов) и общий шейдер запечённых мешей.
/// Текстуры тайловые, 128×128, генерируются лениво и кэшируются. В шейдере применяется
/// объектная трипланарная выборка; тип поверхности каждого фрагмента лежит в альфе вершинного
/// цвета (9 слотов), поэтому одна пара материалов покрывает все части всех персонажей.
/// </summary>
public static class CharacterTextures
{
    public const int KindCount = 9;
    private const int Size = 128;
    private const float DefaultTriScale = 3.4f;
    private const float DefaultBoost = 1.12f;
    private const float DefaultRim = 0.14f;

    private static readonly Dictionary<CharTexKind, ImageTexture> Cache = new();
    private static Shader _shader;
    private static ShaderMaterial _matNormal;
    private static ShaderMaterial _matMetal;

    // ===== Классификация цвета (для частей без явного типа) =====

    public static CharTexKind Resolve(Color c, bool metal, CharTexKind explicitKind)
    {
        if (explicitKind != CharTexKind.Auto) return explicitKind;
        if (metal) return CharTexKind.Metal;
        return Classify(c);
    }

    /// <summary>Эвристика по цвету: тёплые коричневые — кожа/дерево, тёмные серые — волосы, остальное — ткань.</summary>
    public static CharTexKind Classify(Color c)
    {
        float max = Mathf.Max(c.R, Mathf.Max(c.G, c.B));
        float min = Mathf.Min(c.R, Mathf.Min(c.G, c.B));
        float sat = max > 0.001f ? (max - min) / max : 0f;
        float hue = c.H;
        // Светлая тёплая кожа (тролль задаётся явно): бежево-песочные оттенки с умеренной насыщенностью.
        if (hue >= 0.02f && hue <= 0.145f && max >= 0.62f && max <= 0.88f && sat >= 0.22f && sat <= 0.56f) return CharTexKind.SkinHuman;
        if (hue >= 0.07f && hue <= 0.16f && sat >= 0.5f && max >= 0.7f) return CharTexKind.Metal;
        if (hue >= 0.02f && hue <= 0.145f && sat > 0.16f) return CharTexKind.Leather;
        if (sat < 0.30f && max < 0.42f) return CharTexKind.Hair;
        return CharTexKind.Cloth;
    }

    // ===== Текстуры =====

    private static float Clamp01(float v) => Mathf.Clamp(v, 0f, 1f);

    private static float Hash(int x, int y, int seed)
    {
        unchecked
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1442695041);
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            return (h & 0xFFFF) / 65535f;
        }
    }

    /// <summary>Периодический (тайловый) шум с раздельными периодами по осям.</summary>
    private static float NoiseGrid(float x, float y, int px, int py, int seed)
    {
        int xi = Mathf.FloorToInt(x), yi = Mathf.FloorToInt(y);
        float fx = x - xi, fy = y - yi;
        fx = fx * fx * (3f - 2f * fx);
        fy = fy * fy * (3f - 2f * fy);
        int x0 = ((xi % px) + px) % px, x1 = (x0 + 1) % px;
        int y0 = ((yi % py) + py) % py, y1 = (y0 + 1) % py;
        float a = Hash(x0, y0, seed), b = Hash(x1, y0, seed), c = Hash(x0, y1, seed), d = Hash(x1, y1, seed);
        return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
    }

    private static float Fbm(float u, float v, int basePeriod, int octaves, int seed)
    {
        float sum = 0f, amp = 0.5f, norm = 0f;
        int period = basePeriod;
        for (int o = 0; o < octaves; o++)
        {
            sum += NoiseGrid(u * period, v * period, period, period, seed + o * 31) * amp;
            norm += amp;
            amp *= 0.5f;
            period *= 2;
        }
        return sum / norm;
    }

    private static Color Mul(float v, float r = 1f, float g = 1f, float b = 1f)
    {
        return new Color(Clamp01(v * r), Clamp01(v * g), Clamp01(v * b));
    }

    private static ImageTexture MakeTexture(Func<int, int, Color> pixel)
    {
        var img = Image.CreateEmpty(Size, Size, false, Image.Format.Rgba8);
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                img.SetPixel(x, y, pixel(x, y));
            }
        }
        img.GenerateMipmaps();
        return ImageTexture.CreateFromImage(img);
    }

    public static ImageTexture Get(CharTexKind kind)
    {
        if (Cache.TryGetValue(kind, out ImageTexture tex)) return tex;
        tex = MakeTexture(kind switch
        {
            CharTexKind.SkinHuman => SkinHumanPixel,
            CharTexKind.SkinTroll => SkinTrollPixel,
            CharTexKind.Leather => LeatherPixel,
            CharTexKind.Metal => MetalPixel,
            CharTexKind.Wood => WoodPixel,
            CharTexKind.Bone => BonePixel,
            CharTexKind.Moss => MossPixel,
            CharTexKind.Hair => HairPixel,
            _ => ClothPixel,
        });
        Cache[kind] = tex;
        return tex;
    }

    private static Color SkinHumanPixel(int x, int y)
    {
        float u = x / (float)Size, v = y / (float)Size;
        float mott = Fbm(u, v, 4, 4, 11);
        float fine = NoiseGrid(u * 48, v * 48, 48, 48, 23);
        float blotch = Mathf.Max(0f, Fbm(u, v, 7, 3, 37) - 0.6f);
        float v0 = 0.87f + (mott - 0.5f) * 0.13f + (fine - 0.5f) * 0.05f - blotch * 0.22f;
        return Mul(v0, 1.01f, 0.985f, 0.955f);
    }

    private static Color SkinTrollPixel(int x, int y)
    {
        float u = x / (float)Size, v = y / (float)Size;
        float n1 = Fbm(u, v, 5, 4, 7);
        float n2 = Fbm(u, v, 10, 3, 19);
        float ridge = 1f - MathF.Abs(2f * n1 - 1f);
        float cell = NoiseGrid(u * 22, v * 22, 22, 22, 41);
        float wart = cell > 0.8f ? -(cell - 0.8f) * 1.6f : 0f;
        float v0 = 0.79f + ridge * 0.16f + (n2 - 0.5f) * 0.1f + wart;
        return Mul(v0, 0.94f, 1.02f, 0.86f);
    }

    private static Color ClothPixel(int x, int y)
    {
        float u = x / (float)Size, v = y / (float)Size;
        const int threads = 14;
        float warp = 0.5f + 0.5f * MathF.Sin(u * Mathf.Tau * threads);
        float weft = 0.5f + 0.5f * MathF.Sin(v * Mathf.Tau * threads);
        float weave = warp * weft;
        float slub = Fbm(u, v, 12, 2, 71);
        float blotch = Fbm(u, v, 3, 3, 5);
        float v0 = 0.82f + weave * 0.08f + (slub - 0.5f) * 0.1f + (blotch - 0.5f) * 0.08f;
        return Mul(v0, 1.01f, 0.99f, 0.96f);
    }

    private static Color LeatherPixel(int x, int y)
    {
        float u = x / (float)Size, v = y / (float)Size;
        float n = Fbm(u, v, 10, 4, 17);
        float pores = NoiseGrid(u * 40, v * 40, 40, 40, 29);
        float crease = 1f - MathF.Abs(2f * Fbm(u, v, 5, 3, 53) - 1f);
        float pore = pores > 0.82f ? (pores - 0.82f) * 1.1f : 0f;
        float v0 = 0.82f + (n - 0.5f) * 0.2f - pore + crease * 0.05f;
        return Mul(v0, 1.02f, 0.97f, 0.9f);
    }

    private static Color MetalPixel(int x, int y)
    {
        float u = x / (float)Size, v = y / (float)Size;
        float brush = NoiseGrid(u * 3, v * 42, 3, 42, 17);
        float brush2 = NoiseGrid(u * 5, v * 28, 5, 28, 43);
        float n = Fbm(u, v, 4, 3, 31);
        float patina = Fbm(u, v, 3, 4, 91);
        float v0 = 0.87f + (brush - 0.5f) * 0.1f + (brush2 - 0.5f) * 0.06f + (n - 0.5f) * 0.06f;
        Color c = Mul(v0);
        if (patina > 0.63f)
        {
            float t = Mathf.Clamp((patina - 0.63f) / 0.37f, 0f, 1f) * 0.45f;
            c = c.Lerp(Mul(v0, 0.92f, 0.76f, 0.56f), t);
        }
        return c;
    }

    private static Color WoodPixel(int x, int y)
    {
        float u = x / (float)Size, v = y / (float)Size;
        float wobble = Fbm(u, v, 3, 3, 29);
        float rings = 0.5f + 0.5f * MathF.Sin((u * 6f + wobble * 1.2f) * Mathf.Tau);
        float fine = NoiseGrid(u * 36, v * 4, 36, 4, 13);
        float knot = Mathf.Max(0f, Fbm(u, v, 2, 3, 47) - 0.66f) * 2.6f;
        float v0 = 0.82f + rings * 0.075f + (fine - 0.5f) * 0.1f - knot * 0.2f;
        return Mul(v0, 1.03f, 0.95f, 0.85f);
    }

    private static Color BonePixel(int x, int y)
    {
        float u = x / (float)Size, v = y / (float)Size;
        float mott = Fbm(u, v, 6, 4, 23);
        float crack = MathF.Abs(Fbm(u, v, 4, 3, 61) - 0.5f);
        float cr = Clamp01(1f - crack * 16f);
        float pore = NoiseGrid(u * 36, v * 36, 36, 36, 7);
        float v0 = 0.89f + (mott - 0.5f) * 0.11f - cr * 0.15f + (pore - 0.5f) * 0.05f;
        return Mul(v0, 1.02f, 1.0f, 0.92f);
    }

    private static Color MossPixel(int x, int y)
    {
        float u = x / (float)Size, v = y / (float)Size;
        float clump = Fbm(u, v, 8, 4, 13);
        float clump2 = Fbm(u, v, 16, 2, 31);
        float speck = NoiseGrid(u * 32, v * 32, 32, 32, 57);
        float dot = speck > 0.8f ? (speck - 0.8f) * 1.3f : 0f;
        float v0 = 0.77f + clump * 0.2f + (clump2 - 0.5f) * 0.14f - dot;
        return Mul(v0, 0.9f, 1.04f, 0.78f);
    }

    private static Color HairPixel(int x, int y)
    {
        float u = x / (float)Size, v = y / (float)Size;
        float strand = NoiseGrid(u * 40, v * 3, 40, 3, 17);
        float strand2 = NoiseGrid(u * 20, v * 2, 20, 2, 41);
        float v0 = 0.76f + strand * 0.18f + (strand2 - 0.5f) * 0.12f;
        return Mul(v0, 1.01f, 0.97f, 0.92f);
    }

    // ===== Шейдер и материалы =====

    private const string ShaderCode = @"
shader_type spatial;
render_mode blend_mix, depth_draw_opaque, cull_disabled, diffuse_burley, specular_schlick_ggx;

uniform float metal_amount = 0.0;
uniform float tri_scale = 3.4;
uniform float tex_boost = 1.12;
uniform float rim_strength = 0.14;
uniform sampler2D tex0 : filter_linear_mipmap, repeat_enable;
uniform sampler2D tex1 : filter_linear_mipmap, repeat_enable;
uniform sampler2D tex2 : filter_linear_mipmap, repeat_enable;
uniform sampler2D tex3 : filter_linear_mipmap, repeat_enable;
uniform sampler2D tex4 : filter_linear_mipmap, repeat_enable;
uniform sampler2D tex5 : filter_linear_mipmap, repeat_enable;
uniform sampler2D tex6 : filter_linear_mipmap, repeat_enable;
uniform sampler2D tex7 : filter_linear_mipmap, repeat_enable;
uniform sampler2D tex8 : filter_linear_mipmap, repeat_enable;

varying vec3 obj_pos;
varying vec3 obj_nrm;

void vertex() {
    obj_pos = VERTEX;
    obj_nrm = NORMAL;
}

void fragment() {
    vec3 n = normalize(obj_nrm);
    vec3 bw = pow(abs(n), vec3(4.0));
    bw /= max(bw.x + bw.y + bw.z, 0.0001);
    vec3 p = obj_pos * tri_scale;
    int k = int(clamp(floor(COLOR.a * 16.0), 0.0, 8.0));
    vec3 t = vec3(1.0);
    if (k == 0) {
        t = texture(tex0, p.zy).rgb * bw.x + texture(tex0, p.xz).rgb * bw.y + texture(tex0, p.xy).rgb * bw.z;
    } else if (k == 1) {
        t = texture(tex1, p.zy).rgb * bw.x + texture(tex1, p.xz).rgb * bw.y + texture(tex1, p.xy).rgb * bw.z;
    } else if (k == 2) {
        t = texture(tex2, p.zy).rgb * bw.x + texture(tex2, p.xz).rgb * bw.y + texture(tex2, p.xy).rgb * bw.z;
    } else if (k == 3) {
        t = texture(tex3, p.zy).rgb * bw.x + texture(tex3, p.xz).rgb * bw.y + texture(tex3, p.xy).rgb * bw.z;
    } else if (k == 4) {
        t = texture(tex4, p.zy).rgb * bw.x + texture(tex4, p.xz).rgb * bw.y + texture(tex4, p.xy).rgb * bw.z;
    } else if (k == 5) {
        t = texture(tex5, p.zy).rgb * bw.x + texture(tex5, p.xz).rgb * bw.y + texture(tex5, p.xy).rgb * bw.z;
    } else if (k == 6) {
        t = texture(tex6, p.zy).rgb * bw.x + texture(tex6, p.xz).rgb * bw.y + texture(tex6, p.xy).rgb * bw.z;
    } else if (k == 7) {
        t = texture(tex7, p.zy).rgb * bw.x + texture(tex7, p.xz).rgb * bw.y + texture(tex7, p.xy).rgb * bw.z;
    } else {
        t = texture(tex8, p.zy).rgb * bw.x + texture(tex8, p.xz).rgb * bw.y + texture(tex8, p.xy).rgb * bw.z;
    }
    float lum = dot(t, vec3(0.299, 0.587, 0.114));
    vec3 tint = COLOR.rgb;
    ALBEDO = min(tint * t * tex_boost, vec3(1.0));
    float rough = 0.82;
    if (k == 0) { rough = 0.62; }
    else if (k == 1) { rough = 0.54; }
    else if (k == 2) { rough = 0.96; }
    else if (k == 3) { rough = 0.72; }
    else if (k == 4) { rough = 0.36; }
    else if (k == 5) { rough = 0.8; }
    else if (k == 6) { rough = 0.62; }
    else if (k == 7) { rough = 0.98; }
    ROUGHNESS = clamp(rough + (0.9 - lum) * 0.4, 0.08, 1.0);
    METALLIC = metal_amount;
    SPECULAR = 0.5;
    float fres = pow(1.0 - clamp(dot(normalize(NORMAL), normalize(VIEW)), 0.0, 1.0), 3.0);
    EMISSION = (tint * 0.55 + vec3(0.45, 0.52, 0.6)) * fres * rim_strength * (0.35 + 0.65 * max(lum, 0.55));
}
";

    public static Shader Shader => _shader ??= new Shader { Code = ShaderCode };

    public static ShaderMaterial BakedMaterial(bool metal)
    {
        if (metal)
        {
            if (_matMetal != null) return _matMetal;
            _matMetal = MakeMaterial(0.56f);
            return _matMetal;
        }
        return _matNormal ??= MakeMaterial(0f);
    }

    private static ShaderMaterial MakeMaterial(float metal)
    {
        var mat = new ShaderMaterial { Shader = Shader };
        mat.SetShaderParameter("metal_amount", metal);
        mat.SetShaderParameter("tri_scale", DefaultTriScale);
        mat.SetShaderParameter("tex_boost", DefaultBoost);
        mat.SetShaderParameter("rim_strength", DefaultRim);
        for (int k = 0; k < KindCount; k++)
        {
            mat.SetShaderParameter("tex" + k, Get((CharTexKind)k));
        }
        return mat;
    }
}
