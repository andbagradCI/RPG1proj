using System;
using System.Collections.Generic;

namespace Rpg1.Core;

/// <summary>
/// Аналитический рельеф леса: пологие волны, холмы, два оврага (в восточном — ручей), долина реки на юге.
/// Площадки лагерей-крепостей и логово выровнены в ноль (y = 0), чтобы архитектура стояла на ровном месте.
/// </summary>
public static class Terrain
{
    public const float WaterY = -0.32f;      // уровень воды в реке и ручье
    public const float RiverBedY = -1.15f;
    public const float CampPadRadius = 20.5f;
    public const float CampBlendRadius = 32f;
    public const float SpawnPadRadius = 11f;
    public const float SpawnBlendRadius = 20f;
    public const float SpawnPadZ = -68.5f;

    public static readonly (float x, float z)[] RavineEast =
    {
        (18f, 38f), (24f, 48f), (22f, 60f), (16f, 70f), (12f, 84f),
    };

    public static readonly (float x, float z)[] RavineWest =
    {
        (-66f, 6f), (-50f, 0f), (-34f, -6f), (-22f, -12f), (-14f, -18f),
    };

    public const float RavineEastDepth = 2.6f;
    public const float RavineEastHalfWidth = 3.6f;
    public const float RavineWestDepth = 2.2f;
    public const float RavineWestHalfWidth = 3.2f;

    public static float Height(float x, float z)
    {
        // 1. Пологие волны рельефа.
        float h = 0.55f
            + 0.62f * MathF.Sin(x * 0.060f + 0.7f) * MathF.Cos(z * 0.055f - 0.3f)
            + 0.42f * MathF.Sin((x + z) * 0.045f + 1.9f)
            + 0.30f * MathF.Sin((x - z) * 0.080f + 0.4f) * MathF.Cos(z * 0.050f + 1.1f);

        // 2. Холмы.
        h += Hill(x, z, -24f, -58f, 2.8f, 10.5f);
        h += Hill(x, z, 26f, -56f, 3.1f, 11.5f);
        h += Hill(x, z, 30f, -8f, 2.3f, 9.0f);
        h += Hill(x, z, -28f, 8f, 1.9f, 8.0f);
        h += Hill(x, z, 2f, 42f, 2.5f, 12.0f);
        h += Hill(x, z, -58f, -58f, 1.6f, 9.5f);

        // 3. Овраги.
        h -= Ravine(x, z, RavineEast, RavineEastDepth, RavineEastHalfWidth);
        h -= Ravine(x, z, RavineWest, RavineWestDepth, RavineWestHalfWidth);

        // 4. Выравнивание площадок лагерей и логова (y = 0).
        float keep = 1f;
        foreach (CampDef camp in ForestLayout.Camps)
        {
            float dx = x - camp.X;
            float dz = z - camp.Z;
            float d = MathF.Sqrt(dx * dx + dz * dz);
            keep = MathF.Min(keep, SmoothStep(CampPadRadius, CampBlendRadius, d));
        }
        // Обширная площадка цитадели полководца.
        {
            float dx = x - ForestLayout.Citadel.X;
            float dz = z - ForestLayout.Citadel.Z;
            float d = MathF.Sqrt(dx * dx + dz * dz);
            keep = MathF.Min(keep, SmoothStep(RegionLayoutBase.CitadelPadRadius, RegionLayoutBase.CitadelBlendRadius, d));
        }
        float dSpawn = MathF.Sqrt(x * x + (z - SpawnPadZ) * (z - SpawnPadZ));
        keep = MathF.Min(keep, SmoothStep(SpawnPadRadius, SpawnBlendRadius, dSpawn));
        h *= keep;

        // 5. Долина реки на юге: русло ниже уровня воды, берега плавно поднимаются.
        float distRiver = MathF.Abs(z - ForestLayout.RiverCenterZ);
        float bankInner = ForestLayout.RiverHalfWidth - 0.6f;
        float bankOuter = ForestLayout.RiverHalfWidth + 8f;
        if (distRiver < bankOuter)
        {
            float k = SmoothStep(bankInner, bankOuter, distRiver);
            h = Lerp(RiverBedY, h, k);
        }
        else if (z > ForestLayout.RiverSouthBankZ)
        {
            // 6. Недостижимый лес за рекой слегка поднимается.
            h += 1.2f * SmoothStep(ForestLayout.RiverSouthBankZ + 3f, ForestLayout.RiverSouthBankZ + 16f, z);
        }
        return h;
    }

    public static float Hill(float x, float z, float cx, float cz, float amplitude, float sigma)
    {
        float dx = x - cx;
        float dz = z - cz;
        return amplitude * MathF.Exp(-(dx * dx + dz * dz) / (2f * sigma * sigma));
    }

    public static float Ravine(float x, float z, (float x, float z)[] polyline, float depth, float halfWidth)
    {
        float d = DistanceToPolyline(x, z, polyline, out float progress);
        float w = 1f - SmoothStep(halfWidth * 0.35f, halfWidth * 1.9f, d);
        // Плавное начало и затухание оврага у концов ломаной.
        float taper = SmoothStep(0f, 0.12f, progress) * SmoothStep(1f, 0.86f, progress);
        return depth * w * taper;
    }

    public static float DistanceToPolyline(float x, float z, (float x, float z)[] pts)
    {
        return DistanceToPolyline(x, z, pts, out _);
    }

    public static float DistanceToPolyline(float x, float z, (float x, float z)[] pts, out float progress)
    {
        float total = 0f;
        for (int i = 0; i < pts.Length - 1; i++)
        {
            total += MathF.Sqrt((pts[i + 1].x - pts[i].x) * (pts[i + 1].x - pts[i].x) + (pts[i + 1].z - pts[i].z) * (pts[i + 1].z - pts[i].z));
        }
        if (total < 1e-5f) { progress = 0f; return float.MaxValue; }
        float best = float.MaxValue;
        float bestDistAlong = 0f;
        float acc = 0f;
        for (int i = 0; i < pts.Length - 1; i++)
        {
            float ax = pts[i].x, az = pts[i].z;
            float bx = pts[i + 1].x, bz = pts[i + 1].z;
            float abx = bx - ax, abz = bz - az;
            float len2 = abx * abx + abz * abz;
            float t = len2 > 1e-6f ? Math.Clamp(((x - ax) * abx + (z - az) * abz) / len2, 0f, 1f) : 0f;
            float cx = ax + abx * t, cz = az + abz * t;
            float d = MathF.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz));
            if (d < best)
            {
                best = d;
                bestDistAlong = acc + MathF.Sqrt(len2) * t;
            }
            acc += MathF.Sqrt(len2);
        }
        progress = Math.Clamp(bestDistAlong / total, 0f, 1f);
        return best;
    }

    public static float SmoothStep(float edge0, float edge1, float x)
    {
        if (MathF.Abs(edge1 - edge0) < 1e-6f) return x < edge0 ? 0f : 1f;
        float t = Math.Clamp((x - edge0) / (edge1 - edge0), 0f, 1f);
        return t * t * (3f - 2f * t);
    }

    public static float Lerp(float a, float b, float t) => a + (b - a) * t;

    /// <summary>Точка на ломаной по параметру progress ∈ [0,1] (по длине дуги).</summary>
    public static (float x, float z) SamplePolyline((float x, float z)[] pts, float progress)
    {
        float total = 0f;
        for (int i = 0; i < pts.Length - 1; i++)
        {
            total += MathF.Sqrt((pts[i + 1].x - pts[i].x) * (pts[i + 1].x - pts[i].x) + (pts[i + 1].z - pts[i].z) * (pts[i + 1].z - pts[i].z));
        }
        float target = Math.Clamp(progress, 0f, 1f) * total;
        float acc = 0f;
        for (int i = 0; i < pts.Length - 1; i++)
        {
            float seg = MathF.Sqrt((pts[i + 1].x - pts[i].x) * (pts[i + 1].x - pts[i].x) + (pts[i + 1].z - pts[i].z) * (pts[i + 1].z - pts[i].z));
            if (acc + seg >= target || i == pts.Length - 2)
            {
                float t = seg > 1e-5f ? Math.Clamp((target - acc) / seg, 0f, 1f) : 0f;
                return (pts[i].x + (pts[i + 1].x - pts[i].x) * t, pts[i].z + (pts[i + 1].z - pts[i].z) * t);
            }
            acc += seg;
        }
        return pts[pts.Length - 1];
    }
}
