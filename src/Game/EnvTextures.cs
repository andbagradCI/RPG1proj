using System;
using System.Collections.Generic;
using Godot;

namespace Rpg1.Game;

/// <summary>Тип процедурной текстуры окружения (умножается на цвет материала).</summary>
public enum EnvTexKind
{
    Grain,
    Wood,
    Stone,
    Thatch,
    Cloth,
    Metal,
    Foliage,
    Water,
}

/// <summary>
/// Процедурные текстуры окружения: генерируются один раз в рантайме (без внешних ассетов),
/// кэшируются и используются материалом Palette.Mat (трипланарно в мировых координатах),
/// а также шейдерами рельефа и воды.
/// </summary>
public static class EnvTextures
{
    private const int Size = 64;
    private const int DetailSize = 128;
    private static readonly Dictionary<EnvTexKind, ImageTexture> Cache = new();
    private static ImageTexture _detail;
    private static Texture2D _caveGlow;
    private static Texture2D _softDot;

    // ===== Детерминированный шум =====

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

    private static float Noise2(float x, float y, int period, int seed)
    {
        int xi = Mathf.FloorToInt(x), yi = Mathf.FloorToInt(y);
        float fx = x - xi, fy = y - yi;
        fx = fx * fx * (3f - 2f * fx);
        fy = fy * fy * (3f - 2f * fy);
        int x0 = ((xi % period) + period) % period, x1 = (x0 + 1) % period;
        int y0 = ((yi % period) + period) % period, y1 = (y0 + 1) % period;
        float a = Hash(x0, y0, seed), b = Hash(x1, y0, seed), c = Hash(x0, y1, seed), d = Hash(x1, y1, seed);
        return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
    }

    private static float Fbm(float u, float v, int basePeriod, int octaves, int seed)
    {
        float sum = 0f, amp = 0.5f, norm = 0f;
        int period = basePeriod;
        for (int o = 0; o < octaves; o++)
        {
            sum += Noise2(u * period, v * period, period, seed + o * 31) * amp;
            norm += amp;
            amp *= 0.5f;
            period *= 2;
        }
        return sum / norm;
    }

    private static Color Gray(float v, float alpha = 1f)
    {
        v = Mathf.Clamp(v, 0f, 1f);
        return new Color(v, v, v, alpha);
    }

    private static ImageTexture MakeTexture(Func<int, int, Color> pixel, int size = Size)
    {
        var img = Image.CreateEmpty(size, size, false, Image.Format.Rgba8);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                img.SetPixel(x, y, pixel(x, y));
            }
        }
        img.GenerateMipmaps();
        return ImageTexture.CreateFromImage(img);
    }

    public static ImageTexture Get(EnvTexKind kind)
    {
        if (Cache.TryGetValue(kind, out ImageTexture tex)) return tex;
        tex = kind switch
        {
            EnvTexKind.Wood => MakeTexture(WoodPixel),
            EnvTexKind.Stone => MakeTexture(StonePixel),
            EnvTexKind.Thatch => MakeTexture(ThatchPixel),
            EnvTexKind.Cloth => MakeTexture(ClothPixel),
            EnvTexKind.Metal => MakeTexture(MetalPixel),
            EnvTexKind.Foliage => MakeTexture(FoliagePixel),
            EnvTexKind.Water => MakeTexture(WaterPixel),
            _ => MakeTexture(GrainPixel),
        };
        Cache[kind] = tex;
        return tex;
    }

    // ===== Пиксельные генераторы (значения 0.68..1.0 — умножаются на цвет) =====

    private static Color GrainPixel(int x, int y)
    {
        float u = x / (float)Size, v = y / (float)Size;
        float n = Fbm(u, v, 8, 3, 11);
        float speck = Hash(x, y, 57) > 0.85f ? 0.06f : 0f;
        return Gray(0.80f + n * 0.18f + speck);
    }

    private static Color WoodPixel(int x, int y)
    {
        // Вертикальные доски: 4 доски по 16 px, тёмные швы, волокна и сучки.
        const int plankW = 16;
        int plank = x / plankW;
        int localX = x % plankW;
        int localY = (y + plank * 11) % Size;
        float u = x / (float)Size, v = y / (float)Size;
        float grain = Fbm(localX * 0.5f / Size + plank * 0.37f, localY / (float)Size, 6, 3, 21 + plank * 7);
        float streak = Noise2(localX * 0.55f / Size, localY * 2.2f / Size, 6, 77 + plank);
        float value = 0.84f + grain * 0.12f + (streak - 0.5f) * 0.08f;
        float tone = 0.94f + ((plank * 37) % 11) * 0.009f;
        value *= tone;
        if (localX <= 1 || localX >= plankW - 1) value *= 0.62f; // шов
        // Сучок.
        if (plank == 2 && localX >= 6 && localX <= 10 && localY >= 20 && localY <= 28)
        {
            float d = Mathf.Sqrt((localX - 8f) * (localX - 8f) + (localY - 24f) * (localY - 24f));
            value *= Mathf.Clamp(0.55f + d * 0.06f, 0.55f, 1f);
        }
        return Gray(value);
    }

    private static Color StonePixel(int x, int y)
    {
        // Каменная/скальная фактура: ячеистые грани (Voronoi) с тёмными швами и крошкой.
        float u = x / (float)Size, v = y / (float)Size;
        const int cells = 4;
        float px = u * cells, py = v * cells;
        int cx = Mathf.FloorToInt(px), cy = Mathf.FloorToInt(py);
        float d1 = 9f, d2 = 9f;
        int nearestX = 0, nearestY = 0;
        for (int oy = -1; oy <= 1; oy++)
        {
            for (int ox = -1; ox <= 1; ox++)
            {
                int gx = cx + ox, gy = cy + oy;
                int wx = ((gx % cells) + cells) % cells, wy = ((gy % cells) + cells) % cells;
                float jx = gx + 0.25f + Hash(wx, wy, 101) * 0.5f;
                float jy = gy + 0.25f + Hash(wx, wy, 202) * 0.5f;
                float d = Mathf.Sqrt((px - jx) * (px - jx) + (py - jy) * (py - jy));
                if (d < d1)
                {
                    d2 = d1; d1 = d;
                    nearestX = gx; nearestY = gy;
                }
                else if (d < d2) d2 = d;
            }
        }
        int tx = ((nearestX % cells) + cells) % cells, ty = ((nearestY % cells) + cells) % cells;
        float cellTone = 0.84f + Hash(tx, ty, 303) * 0.14f;
        float edge = Mathf.Clamp((d2 - d1) * 3.2f, 0f, 1f);
        float n = Fbm(u, v, 10, 3, 41);
        float crack = edge < 0.18f ? 0.62f : Mathf.Lerp(0.9f, 1f, edge);
        float value = cellTone * crack * (0.86f + n * 0.16f);
        // редкие светлые крупинки.
        if (Hash(x, y, 17) > 0.94f) value += 0.05f;
        return Gray(value);
    }

    private static Color ThatchPixel(int x, int y)
    {
        float u = x / (float)Size, v = y / (float)Size;
        float strand = Noise2(x * 0.12f, y * 0.02f, Size, 211);
        float n = Fbm(u, v, 8, 2, 51);
        float value = 0.78f + strand * 0.2f * 0.65f + n * 0.12f;
        if ((x + (int)(Hash(x / 6, y / 16, 9) * 6)) % 9 == 0) value *= 0.84f;
        return Gray(value);
    }

    private static Color ClothPixel(int x, int y)
    {
        float weave = ((x % 4 < 2) ^ (y % 4 < 2)) ? 0.955f : 0.875f;
        float n = Fbm(x / (float)Size, y / (float)Size, 8, 2, 61);
        return Gray(weave * (0.9f + n * 0.12f));
    }

    private static Color MetalPixel(int x, int y)
    {
        float n = Fbm(x * 0.02f, y / (float)Size * 4f, 8, 2, 71);
        float streak = Noise2(0.13f, y / (float)Size * 24f, 24, 81);
        float value = 0.84f + n * 0.10f + (streak - 0.5f) * 0.14f;
        if (Hash(x, y, 33) > 0.97f) value += 0.06f;
        return Gray(value);
    }

    private static Color FoliagePixel(int x, int y)
    {
        float u = x / (float)Size, v = y / (float)Size;
        float n = Fbm(u, v, 7, 3, 91);
        float n2 = Fbm(u + 0.31f, v + 0.17f, 13, 2, 97);
        float value = 0.74f + n * 0.20f + (n2 - 0.5f) * 0.10f;
        if (Hash(x, y, 29) > 0.92f) value += 0.05f;
        return Gray(value);
    }

    private static Color WaterPixel(int x, int y)
    {
        float u = x / (float)Size, v = y / (float)Size;
        float wave = Mathf.Sin(v * Mathf.Tau * 5f + Mathf.Sin(u * Mathf.Tau * 2f) * 1.8f) * 0.5f + 0.5f;
        float n = Fbm(u, v, 6, 2, 131);
        return Gray(0.84f + (wave - 0.5f) * 0.12f + (n - 0.5f) * 0.14f);
    }

    // ===== Детальная текстура рельефа: R — мелкий шум, G — крупные пятна, B — вариация оттенка =====

    public static ImageTexture Detail => _detail ??= MakeTexture((x, y) =>
    {
        float u = x / (float)DetailSize, v = y / (float)DetailSize;
        float fine = Fbm(u, v, 16, 3, 301);
        float macro = Fbm(u, v, 4, 3, 311);
        float patch = Fbm(u, v, 7, 2, 317);
        return new Color(fine, macro, patch, 1f);
    }, DetailSize);

    /// <summary>Радиальный градиент для аддитивных «свечений» (костёр, кристаллы, портал).</summary>
    public static Texture2D Glow => _caveGlow ??= MakeRadialTexture(64, 2.4f, (1f, 1f, 1f));

    /// <summary>Мягкая точка (пыль, искры).</summary>
    public static Texture2D SoftDot => _softDot ??= MakeRadialTexture(32, 3.2f, (1f, 1f, 1f));

    private static ImageTexture MakeRadialTexture(int size, float falloff, (float r, float g, float b) tint)
    {
        var img = Image.CreateEmpty(size, size, false, Image.Format.Rgba8);
        float c = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - c) / c, dy = (y - c) / c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp(1f - d, 0f, 1f);
                a = Mathf.Pow(a, falloff);
                img.SetPixel(x, y, new Color(tint.r, tint.g, tint.b, a));
            }
        }
        return ImageTexture.CreateFromImage(img);
    }

    // ===== Классификация цвета и материалы =====

    public static EnvTexKind KindFor(Color c)
    {
        float max = Mathf.Max(c.R, Mathf.Max(c.G, c.B));
        float min = Mathf.Min(c.R, Mathf.Min(c.G, c.B));
        float sat = max > 0.001f ? (max - min) / max : 0f;
        float val = max;
        float hue = c.H; // 0..1
        // Серый / камень / скалы.
        if (sat < 0.11f) return val > 0.8f ? EnvTexKind.Grain : EnvTexKind.Stone;
        // Зелень: трава, мох, хвоя.
        if (hue >= 0.17f && hue <= 0.47f) return EnvTexKind.Foliage;
        // Дерево и тёплые коричневые тона.
        if (hue >= 0.03f && hue <= 0.16f)
        {
            // Светлые тканевые/палаточные оттенки (бежевый, песочный) — ткань.
            if (val > 0.62f && sat < 0.36f) return EnvTexKind.Cloth;
            // Солома/тростник и золотистые акценты.
            if (val > 0.72f && sat >= 0.36f) return EnvTexKind.Thatch;
            return EnvTexKind.Wood;
        }
        // Холодные и яркие цвета: ткань/краска; очень светлые — металл.
        if (val > 0.78f && sat < 0.3f) return EnvTexKind.Metal;
        if (sat > 0.22f) return EnvTexKind.Cloth;
        return EnvTexKind.Grain;
    }

    public static float ScaleFor(EnvTexKind kind) => kind switch
    {
        EnvTexKind.Wood => 0.22f,
        EnvTexKind.Stone => 0.18f,
        EnvTexKind.Thatch => 0.42f,
        EnvTexKind.Cloth => 0.55f,
        EnvTexKind.Metal => 0.65f,
        EnvTexKind.Foliage => 0.24f,
        EnvTexKind.Water => 0.16f,
        _ => 0.32f,
    };

    /// <summary>Настройка StandardMaterial3D на трипланарную текстуру в мировых координатах.</summary>
    public static void Apply(StandardMaterial3D mat, Color color, EnvTexKind kind)
    {
        float boost = 1.07f;
        mat.AlbedoColor = new Color(Mathf.Min(1f, color.R * boost), Mathf.Min(1f, color.G * boost), Mathf.Min(1f, color.B * boost), color.A);
        mat.AlbedoTexture = Get(kind);
        mat.Uv1Triplanar = true;
        mat.Uv1WorldTriplanar = true;
        float s = ScaleFor(kind);
        mat.Uv1Scale = new Vector3(s, s, s);
        mat.TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmaps;
    }

    // ===== Шейдеры рельефа и воды =====

    private static Shader _terrainShader;
    private static Shader _waterShader;

    public static ShaderMaterial MakeTerrainMaterial(float detailScale = 0.55f, float macroScale = 0.055f, float detailStrength = 0.22f, float macroStrength = 0.16f)
    {
        _terrainShader ??= new Shader
        {
            Code = @"
shader_type spatial;
uniform sampler2D noise_tex : source_color, filter_linear_mipmap, repeat_enable;
uniform float detail_scale = 0.55;
uniform float macro_scale = 0.055;
uniform float detail_strength = 0.22;
uniform float macro_strength = 0.16;
varying vec3 world_pos;
void vertex() {
    world_pos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}
void fragment() {
    vec3 base = COLOR.rgb;
    vec3 d = texture(noise_tex, world_pos.xz * detail_scale).rgb;
    vec3 m = texture(noise_tex, world_pos.xz * macro_scale + vec2(0.37, 0.19)).rgb;
    float lum = 1.0 + (d.r - 0.5) * detail_strength * 2.0 + (m.g - 0.5) * macro_strength * 2.0;
    vec3 tint = vec3(1.0 + (m.b - 0.5) * 0.10, 1.0 + (d.g - 0.5) * 0.08, 1.0 - (m.b - 0.5) * 0.08);
    ALBEDO = clamp(base * lum * tint, vec3(0.0), vec3(1.6));
    ROUGHNESS = 0.95;
}
",
        };
        var mat = new ShaderMaterial { Shader = _terrainShader };
        mat.SetShaderParameter("noise_tex", Detail);
        mat.SetShaderParameter("detail_scale", detailScale);
        mat.SetShaderParameter("macro_scale", macroScale);
        mat.SetShaderParameter("detail_strength", detailStrength);
        mat.SetShaderParameter("macro_strength", macroStrength);
        return mat;
    }

    public static ShaderMaterial MakeWaterMaterial(Color deep, Color shallow, float uvScale = 0.075f, float speed = 0.035f, float ripple = 0.55f)
    {
        _waterShader ??= new Shader
        {
            Code = @"
shader_type spatial;
uniform sampler2D noise_tex : source_color, filter_linear_mipmap, repeat_enable;
uniform vec4 deep_color : source_color = vec4(0.15, 0.3, 0.45, 1.0);
uniform vec4 shallow_color : source_color = vec4(0.35, 0.6, 0.75, 1.0);
uniform float uv_scale = 0.075;
uniform float flow_speed = 0.035;
uniform float ripple_strength = 0.55;
varying vec3 world_pos;
void vertex() {
    world_pos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}
void fragment() {
    vec2 uv = world_pos.xz * uv_scale;
    float t = TIME * flow_speed;
    float n1 = texture(noise_tex, uv + vec2(t, t * 0.6)).r;
    float n2 = texture(noise_tex, uv * 1.9 - vec2(t * 0.8, -t * 0.5)).g;
    float w = smoothstep(0.30, 0.72, n1 * 0.6 + n2 * 0.5);
    vec3 c = mix(deep_color.rgb, shallow_color.rgb, w);
    float glint = smoothstep(0.62, 0.80, n1 * 0.5 + n2 * 0.55);
    c += vec3(0.55, 0.65, 0.68) * glint * ripple_strength * 0.55;
    ALBEDO = c;
    ROUGHNESS = 0.26;
    SPECULAR = 0.5;
    METALLIC = 0.0;
}
",
        };
        var mat = new ShaderMaterial { Shader = _waterShader };
        mat.SetShaderParameter("noise_tex", Detail);
        mat.SetShaderParameter("deep_color", deep);
        mat.SetShaderParameter("shallow_color", shallow);
        mat.SetShaderParameter("uv_scale", uvScale);
        mat.SetShaderParameter("flow_speed", speed);
        mat.SetShaderParameter("ripple_strength", ripple);
        return mat;
    }
}
