using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Rpg1.Core;

/// <summary>Вид вторичной квестовой точки региона.</summary>
public enum SecondaryKind
{
    Trial,
    Altar,
    Cache,
}

/// <summary>Вторичная (необязательная) точка региона: испытание, алтарь или тайник/дозор.</summary>
public sealed class SecondaryPointDef
{
    public string Id { get; init; }
    public SecondaryKind Kind { get; init; }
    public string NameRu { get; init; }
    public string DescriptionRu { get; init; }
    public float X { get; init; }
    public float Z { get; init; }
    public float Radius { get; init; } = 3.6f;
}

/// <summary>
/// Общая география региона: границы, рельеф, лагеря, цитадель полководца, вторичные точки, спавн/выход.
/// Лес реализован в ForestRegionLayout (делегирует в ForestLayout/Terrain), остальные регионы — здесь же.
/// </summary>
public abstract class RegionLayoutBase
{
    // Единая архитектура лагерей-крепостей для всех регионов (двухуровневый помост + пандусы + площадки).
    public const float PalisadeRadius = 17.4f;
    public const float DeckTopY = 2.6f;
    public const float DeckHalfWidth = 8f;
    public const float DeckMinZ = -10.5f;
    public const float DeckMaxZ = -1.5f;
    public const float RampCenterX = 5.5f;
    public const float RampHalfWidth = 1.4f;
    public const float RampTopZ = -1.5f;
    public const float RampBottomZ = 3.1f;
    public const float SidePlatformInnerX = 11.4f;
    public const float SidePlatformOuterX = 14.8f;
    public const float SidePlatformMinZ = -7.3f;
    public const float SidePlatformMaxZ = -3.9f;
    public const float BridgeCenterZ = -5.6f;
    public const float BridgeHalfWidth = 1.0f;
    public const float TentHalfWidth = 3.2f;
    public const float TentMinZ = -10.2f;
    public const float TentMaxZ = -5.8f;
    public const float FortPadRadius = 20.5f;
    public const float FortBlendRadius = 32f;
    public const float SpawnPadRadius = 11f;
    public const float SpawnBlendRadius = 20f;

    public abstract string RegionId { get; }
    public abstract string NameRu { get; }
    public int Tier => CraftingDefs.TierOfRegion(RegionId);
    public double TierMult => CraftingDefs.TierMult(Tier);
    public double EnemyHealthMult => CraftingDefs.EnemyHealthMult(Tier);
    public double EnemyDamageMult => CraftingDefs.EnemyDamageMult(Tier);
    public virtual float WaterY => -0.32f;
    public virtual bool UsesWater => false;

    public abstract float MinX { get; }
    public abstract float MaxX { get; }
    public abstract float MinZ { get; }
    public abstract float MaxZ { get; }
    public virtual float WorldMinX => -100f;
    public virtual float WorldMaxX => 100f;
    public virtual float WorldMinZ => -100f;
    public virtual float WorldMaxZ => 124f;
    public abstract float SpawnX { get; }
    public abstract float SpawnZ { get; }
    public abstract float SpawnYaw { get; }
    public abstract float ExitX { get; }
    public abstract float ExitZ { get; }
    public abstract float HubX { get; }
    public abstract float HubZ { get; }
    public float ExitInteractRadius => 3.5f;

    public abstract CampDef[] Camps { get; }
    public abstract CampDef Citadel { get; }
    public abstract SecondaryPointDef[] SecondaryPoints { get; }
    public abstract float Height(float x, float z);
    /// <summary>Постоянный бонус алтаря региона (+1 к стату).</summary>
    public abstract StatType AltarStat { get; }

    public IEnumerable<CampDef> Forts
    {
        get
        {
            foreach (CampDef c in Camps) yield return c;
            if (Citadel != null) yield return Citadel;
        }
    }

    public CampDef GetCamp(string id)
    {
        foreach (CampDef c in Camps)
        {
            if (c.Id == id) return c;
        }
        if (Citadel != null && Citadel.Id == id) return Citadel;
        return null;
    }

    public float GroundY(CampDef camp) => Height(camp.X, camp.Z);

    public Vector3 CampLocalToWorld(CampDef camp, Vector3 local)
    {
        float cos = MathF.Cos(camp.Yaw);
        float sin = MathF.Sin(camp.Yaw);
        return new Vector3(
            camp.X + cos * local.X + sin * local.Z,
            GroundY(camp) + local.Y,
            camp.Z - sin * local.X + cos * local.Z);
    }

    public Vector3 WorldToCampLocal(CampDef camp, Vector3 world)
    {
        float cos = MathF.Cos(camp.Yaw);
        float sin = MathF.Sin(camp.Yaw);
        float dx = world.X - camp.X;
        float dz = world.Z - camp.Z;
        return new Vector3(cos * dx - sin * dz, world.Y - GroundY(camp), sin * dx + cos * dz);
    }

    public CampRamp[] GetCampRamps(CampDef camp)
    {
        var ramps = new CampRamp[2];
        float[] xs = { -RampCenterX, RampCenterX };
        for (int i = 0; i < 2; i++)
        {
            Vector3 top = CampLocalToWorld(camp, new Vector3(xs[i], DeckTopY, RampTopZ));
            Vector3 bottom = CampLocalToWorld(camp, new Vector3(xs[i], 0f, RampBottomZ));
            ramps[i] = new CampRamp(top, bottom);
        }
        return ramps;
    }

    public IEnumerable<(string campId, float x, float y, float z, CampSpawn spawn)> EnumerateSpawns3D()
    {
        foreach (CampDef camp in Camps)
        {
            foreach (CampSpawn spawn in camp.Spawns)
            {
                Vector3 w = CampLocalToWorld(camp, new Vector3(spawn.OffsetX, spawn.OffsetY, spawn.OffsetZ));
                yield return (camp.Id, w.X, w.Y, w.Z, spawn);
            }
        }
    }

    public (float x, float z) ClampPlayable(float x, float z, float margin = 0f)
    {
        return (Math.Clamp(x, MinX + margin, MaxX - margin), Math.Clamp(z, MinZ + margin, MaxZ - margin));
    }

    public bool IsInsidePlayable(float x, float z, float margin = 0f)
    {
        return x >= MinX + margin && x <= MaxX - margin && z >= MinZ + margin && z <= MaxZ - margin;
    }

    protected static void AssignYaw(CampDef[] camps, CampDef citadel, float hubX, float hubZ)
    {
        foreach (CampDef c in camps) c.Yaw = MathF.Atan2(hubX - c.X, hubZ - c.Z);
        if (citadel != null) citadel.Yaw = MathF.Atan2(hubX - citadel.X, hubZ - citadel.Z);
    }

    protected static CampDef MakeCamp(string id, string name, float x, float z, CampSpawn[] spawns)
    {
        return new CampDef { Id = id, Name = name, X = x, Z = z, Spawns = spawns ?? Array.Empty<CampSpawn>() };
    }

    protected float PadKeep(float x, float z, float cx, float cz, float padR, float blendR)
    {
        float dx = x - cx;
        float dz = z - cz;
        float d = MathF.Sqrt(dx * dx + dz * dz);
        return Terrain.SmoothStep(padR, blendR, d);
    }
}

/// <summary>Лес: обёртка над ForestLayout/Terrain (текущая реализация M1–M5 без изменений геометрии).</summary>
public sealed class ForestRegionLayout : RegionLayoutBase
{
    public static readonly ForestRegionLayout Instance = new();

    public override string RegionId => "forest";
    public override string NameRu => "Лес людей";
    public override bool UsesWater => true;
    public override float WaterY => Terrain.WaterY;
    public override float MinX => ForestLayout.MinX;
    public override float MaxX => ForestLayout.MaxX;
    public override float MinZ => ForestLayout.MinZ;
    public override float MaxZ => ForestLayout.MaxZ;
    public override float SpawnX => ForestLayout.SpawnX;
    public override float SpawnZ => ForestLayout.SpawnZ;
    public override float SpawnYaw => ForestLayout.SpawnYaw;
    public override float ExitX => ForestLayout.ExitX;
    public override float ExitZ => ForestLayout.ExitZ;
    public override float HubX => ForestLayout.HubX;
    public override float HubZ => ForestLayout.HubZ;
    public override CampDef[] Camps => ForestLayout.Camps;
    public override CampDef Citadel => ForestLayout.Citadel;
    public override SecondaryPointDef[] SecondaryPoints => ForestLayout.SecondaryPoints;
    public override float Height(float x, float z) => Terrain.Height(x, z);
    public override StatType AltarStat => StatType.Endurance;
}

/// <summary>Болото: низина с водой по краям, острова/кочки, деревянные гати; 5 лагерей + цитадель + 3 точки.</summary>
public sealed class SwampRegionLayout : RegionLayoutBase
{
    public static readonly SwampRegionLayout Instance = new();
    public override string RegionId => "swamp";
    public override string NameRu => "Гнилые болота";
    public override bool UsesWater => true;
    public override float WaterY => -0.26f;
    public override float MinX => -82f;
    public override float MaxX => 82f;
    public override float MinZ => -72f;
    public override float MaxZ => 73f;
    public override float SpawnX => 0f;
    public override float SpawnZ => -66.5f;
    public override float SpawnYaw => MathF.PI;
    public override float ExitX => 0f;
    public override float ExitZ => -68.5f;
    public override float HubX => 0f;
    public override float HubZ => -38f;

    private static readonly CampDef[] _camps =
    {
        MakeCamp("swamp_stilts", "Деревня на сваях", -40f, -30f, ForestLayout.Camps[0].Spawns),
        MakeCamp("swamp_dam", "Дамба", 36f, -26f, ForestLayout.Camps[1].Spawns),
        MakeCamp("swamp_chapel", "Затонувшая часовня", 40f, 34f, ForestLayout.Camps[2].Spawns),
        MakeCamp("swamp_camp", "Лагерь собирателей", -42f, 36f, ForestLayout.Camps[3].Spawns),
        MakeCamp("swamp_crossing", "Переправа", 0f, 6f, ForestLayout.Camps[4].Spawns),
    };
    private static readonly CampDef _citadel = MakeCamp("swamp_citadel", "Затонувшая цитадель", 64f, -4f, null);
    public override CampDef[] Camps => _camps;
    public override CampDef Citadel => _citadel;
    public override StatType AltarStat => StatType.Wisdom;

    public override SecondaryPointDef[] SecondaryPoints { get; } =
    {
        new() { Id = "swamp_trial", Kind = SecondaryKind.Trial, NameRu = "Капище испытаний", DescriptionRu = "Древнее капище на кочке: пробуждение стражей трясины.", X = -62f, Z = 10f },
        new() { Id = "swamp_altar", Kind = SecondaryKind.Altar, NameRu = "Алтарь трясины", DescriptionRu = "Каменный алтарь, дарующий постоянную стойкость духа (+1 Мудрость).", X = 62f, Z = 58f },
        new() { Id = "swamp_cache", Kind = SecondaryKind.Cache, NameRu = "Тайник контрабандистов", DescriptionRu = "Заброшенный схрон на краю топи.", X = -4f, Z = 60f },
    };

    static SwampRegionLayout()
    {
        AssignYaw(_camps, _citadel, 0f, -38f);
    }

    public override float Height(float x, float z)
    {
        float h = 0.30f
            + 0.14f * MathF.Sin(x * 0.050f + 0.4f) * MathF.Cos(z * 0.045f - 0.7f)
            + 0.09f * MathF.Sin((x + z) * 0.060f + 1.1f)
            + 0.05f * MathF.Sin((x - z) * 0.085f + 0.2f);
        float keep = 1f;
        foreach (CampDef c in _camps) keep = MathF.Min(keep, PadKeep(x, z, c.X, c.Z, FortPadRadius, FortBlendRadius));
        keep = MathF.Min(keep, PadKeep(x, z, _citadel.X, _citadel.Z, FortPadRadius, FortBlendRadius));
        keep = MathF.Min(keep, PadKeep(x, z, SpawnX, SpawnZ, SpawnPadRadius, SpawnBlendRadius));
        h *= keep;
        // За пределами игровой зоны рельеф уходит под воду.
        float dx = MathF.Max(MathF.Max(MinX - x, 0f), x - MaxX);
        float dz = MathF.Max(MathF.Max(MinZ - z, 0f), z - MaxZ);
        float outside = MathF.Sqrt(dx * dx + dz * dz);
        h -= 1.35f * Terrain.SmoothStep(0f, 7f, outside);
        return h;
    }
}

/// <summary>Нагорье: каменные террасы и плато (разная высота лагерей), серпантин, снежные вершины.</summary>
public sealed class HighlandsRegionLayout : RegionLayoutBase
{
    public static readonly HighlandsRegionLayout Instance = new();
    public override string RegionId => "highlands";
    public override string NameRu => "Крутые нагорья";
    public override bool UsesWater => false;
    public override float WaterY => -50f;
    public override float MinX => -82f;
    public override float MaxX => 82f;
    public override float MinZ => -72f;
    public override float MaxZ => 73f;
    public override float SpawnX => 0f;
    public override float SpawnZ => -66.5f;
    public override float SpawnYaw => MathF.PI;
    public override float ExitX => 0f;
    public override float ExitZ => -68.5f;
    public override float HubX => 0f;
    public override float HubZ => -38f;

    // Высоты площадок лагерей (0..4): дозор, ворота, рудник, скит, перевал.
    public static readonly float[] CampPadY = { 2.0f, 4.1f, 1.2f, 3.2f, 2.7f };
    public const float CitadelPadY = 4.7f;

    private static readonly CampDef[] _camps =
    {
        MakeCamp("high_watch", "Верхний дозор", -40f, -30f, ForestLayout.Camps[0].Spawns),
        MakeCamp("high_gate", "Горные ворота", 38f, -28f, ForestLayout.Camps[1].Spawns),
        MakeCamp("high_mine", "Рудник", 40f, 34f, ForestLayout.Camps[2].Spawns),
        MakeCamp("high_monastery", "Скит", -40f, 36f, ForestLayout.Camps[3].Spawns),
        MakeCamp("high_pass", "Перевал", 0f, 6f, ForestLayout.Camps[4].Spawns),
    };
    private static readonly CampDef _citadel = MakeCamp("high_citadel", "Горная цитадель", 64f, -4f, null);
    public override CampDef[] Camps => _camps;
    public override CampDef Citadel => _citadel;
    public override StatType AltarStat => StatType.Strength;

    public override SecondaryPointDef[] SecondaryPoints { get; } =
    {
        new() { Id = "high_trial", Kind = SecondaryKind.Trial, NameRu = "Орлиный круг", DescriptionRu = "Каменный круг на утёсе: испытание горных стражей.", X = -62f, Z = 10f },
        new() { Id = "high_altar", Kind = SecondaryKind.Altar, NameRu = "Горный алтарь", DescriptionRu = "Алтарь на ветру, дарующий постоянную мощь (+1 Сила).", X = 62f, Z = 58f },
        new() { Id = "high_cache", Kind = SecondaryKind.Cache, NameRu = "Тайник рудокопа", DescriptionRu = "Схрон старателей у старой выработки.", X = -4f, Z = 60f },
    };

    static HighlandsRegionLayout()
    {
        AssignYaw(_camps, _citadel, 0f, -38f);
    }

    public override float Height(float x, float z)
    {
        float h = 0.35f
            + 0.22f * MathF.Sin(x * 0.045f + 0.6f) * MathF.Cos(z * 0.040f - 0.3f)
            + 0.12f * MathF.Sin((x + z) * 0.035f + 1.2f);
        // Крупные плато под лагеря и цитадель.
        for (int i = 0; i < _camps.Length; i++)
        {
            float dx = x - _camps[i].X, dz = z - _camps[i].Z;
            h += (CampPadY[i] + 0.25f) * MathF.Exp(-(dx * dx + dz * dz) / (2f * 27f * 27f));
        }
        {
            float dx = x - _citadel.X, dz = z - _citadel.Z;
            h += (CitadelPadY + 0.25f) * MathF.Exp(-(dx * dx + dz * dz) / (2f * 25f * 25f));
        }
        // Выравнивание площадок лагерей/цитадели/спавна.
        for (int i = 0; i < _camps.Length; i++)
        {
            float k = PadKeep(x, z, _camps[i].X, _camps[i].Z, FortPadRadius, FortBlendRadius);
            h = Terrain.Lerp(CampPadY[i], h, k);
        }
        h = Terrain.Lerp(CitadelPadY, h, PadKeep(x, z, _citadel.X, _citadel.Z, FortPadRadius, FortBlendRadius));
        h = Terrain.Lerp(0f, h, PadKeep(x, z, SpawnX, SpawnZ, SpawnPadRadius, SpawnBlendRadius));
        return h;
    }
}

/// <summary>Подземные тоннели: единый пол пещеры, лагери-залы, цитадель; стены и потолок строит мир.</summary>
public sealed class UndergroundRegionLayout : RegionLayoutBase
{
    public static readonly UndergroundRegionLayout Instance = new();
    public override string RegionId => "underground";
    public override string NameRu => "Глубокие штольни";
    public override bool UsesWater => false;
    public override float WaterY => -50f;
    public override float MinX => -82f;
    public override float MaxX => 82f;
    public override float MinZ => -72f;
    public override float MaxZ => 73f;
    public override float SpawnX => 0f;
    public override float SpawnZ => -66.5f;
    public override float SpawnYaw => MathF.PI;
    public override float ExitX => 0f;
    public override float ExitZ => -68.5f;
    public override float HubX => 0f;
    public override float HubZ => -38f;
    public const float CeilingY = 11.5f;

    private static readonly CampDef[] _camps =
    {
        MakeCamp("under_adit", "Старая штольня", -40f, -30f, ForestLayout.Camps[0].Spawns),
        MakeCamp("under_barracks", "Казармы", 38f, -28f, ForestLayout.Camps[1].Spawns),
        MakeCamp("under_forge", "Кузня", 40f, 34f, ForestLayout.Camps[2].Spawns),
        MakeCamp("under_crypt", "Крипта", -40f, 36f, ForestLayout.Camps[3].Spawns),
        MakeCamp("under_bridge", "Подземный мост", 0f, 6f, ForestLayout.Camps[4].Spawns),
    };
    private static readonly CampDef _citadel = MakeCamp("under_citadel", "Древний зал", 64f, -4f, null);
    public override CampDef[] Camps => _camps;
    public override CampDef Citadel => _citadel;
    public override StatType AltarStat => StatType.Intellect;

    public override SecondaryPointDef[] SecondaryPoints { get; } =
    {
        new() { Id = "under_trial", Kind = SecondaryKind.Trial, NameRu = "Яма глубин", DescriptionRu = "Обвал-арена в дальней выработке: испытание глубинных стражей.", X = -62f, Z = 10f },
        new() { Id = "under_altar", Kind = SecondaryKind.Altar, NameRu = "Алтарь бездны", DescriptionRu = "Тёмный алтарь, дарующий постоянное знание (+1 Интеллект).", X = 62f, Z = 58f },
        new() { Id = "under_cache", Kind = SecondaryKind.Cache, NameRu = "Забытый склад", DescriptionRu = "Захламлённый рудничный склад у старого штрека.", X = -4f, Z = 60f },
    };

    static UndergroundRegionLayout()
    {
        AssignYaw(_camps, _citadel, 0f, -38f);
    }

    public override float Height(float x, float z)
    {
        float h = 0.22f
            + 0.12f * MathF.Sin(x * 0.070f + 0.9f) * MathF.Cos(z * 0.060f - 0.5f)
            + 0.07f * MathF.Sin((x - z) * 0.090f + 0.3f);
        float keep = 1f;
        foreach (CampDef c in _camps) keep = MathF.Min(keep, PadKeep(x, z, c.X, c.Z, FortPadRadius, FortBlendRadius));
        keep = MathF.Min(keep, PadKeep(x, z, _citadel.X, _citadel.Z, FortPadRadius, FortBlendRadius));
        keep = MathF.Min(keep, PadKeep(x, z, SpawnX, SpawnZ, SpawnPadRadius, SpawnBlendRadius));
        h *= keep;
        return h;
    }
}

/// <summary>Текущий регион для игровых систем (ИИ, игрок, снаряды, HUD, карта).</summary>
public static class RegionLayouts
{
    public static readonly RegionLayoutBase[] All =
    {
        ForestRegionLayout.Instance,
        SwampRegionLayout.Instance,
        HighlandsRegionLayout.Instance,
        UndergroundRegionLayout.Instance,
    };

    public static RegionLayoutBase Current { get; private set; } = ForestRegionLayout.Instance;

    public static RegionLayoutBase Get(string regionId)
    {
        foreach (RegionLayoutBase l in All)
        {
            if (l.RegionId == regionId) return l;
        }
        return All[0];
    }

    public static void SetRegion(string regionId)
    {
        Current = Get(regionId);
    }
}
