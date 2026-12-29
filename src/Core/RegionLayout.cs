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

/// <summary>Вид сюжетной точки региона: древний камень, грамота/печать или подношение.</summary>
public enum StoryPointKind
{
    Waystone,
    Charter,
    Offering,
}

/// <summary>Сюжетная точка на карте региона: обелиск, грамота или подношение с выбором.</summary>
public sealed class StoryPointDef
{
    public string Id { get; init; }
    public StoryPointKind Kind { get; init; }
    public string NameRu { get; init; }
    public string DescriptionRu { get; init; }
    /// <summary>Идентификатор сюжетного выбора для этой точки (пусто — только осмотр).</summary>
    public string ChoiceId { get; init; } = "";
    public float X { get; init; }
    public float Z { get; init; }
    public float Radius { get; init; } = 3.2f;
}

/// <summary>Вид природной/подземной опасности региона.</summary>
public enum RegionHazardKind
{
    PoisonBog,
    Rockfall,
}

/// <summary>Опасная зона региона: ядовитая топь (болото) или зона обвала (тоннели).</summary>
public sealed class RegionHazardDef
{
    public string Id { get; init; }
    public RegionHazardKind Kind { get; init; }
    public string NameRu { get; init; }
    public float X { get; init; }
    public float Z { get; init; }
    public float Radius { get; init; } = 4.5f;
}

/// <summary>Комната/камера подземной сети тоннелей (лагерь, узел, точка, тупик).</summary>
public sealed class TunnelRoomDef
{
    public string Id { get; init; }
    public float X { get; init; }
    public float Z { get; init; }
    public float Y { get; init; }
    public float Radius { get; init; }
}

/// <summary>Звено наземной топологии троп: соединяет именованные точки региона.</summary>
public sealed class TrailLinkDef
{
    public string A { get; init; }
    public string B { get; init; }
    public float Width { get; init; } = 2.8f;
}

/// <summary>Коридор подземной сети: соединяет две комнаты (плоский или наклонный пандус).</summary>
public sealed class TunnelCorridorDef
{
    public string Id { get; init; }
    public string AId { get; init; }
    public string BId { get; init; }
    public float Ax { get; init; }
    public float Az { get; init; }
    public float Ay { get; init; }
    public float Bx { get; init; }
    public float Bz { get; init; }
    public float By { get; init; }
    public float HalfWidth { get; init; }
    public bool IsRamp => MathF.Abs(Ay - By) > 0.01f;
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
    // Цитадель полководца: обширная арена (диаметр ~53 м) со «швом» на входе.
    public const float CitadelRadius = 26.5f;
    public const float CitadelPadRadius = 29.5f;
    public const float CitadelBlendRadius = 42f;
    public const float CitadelArenaClamp = 25.0f;
    public const float CitadelGateZ = 26.5f;
    public const float CitadelGateHalfWidth = 3.6f;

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
    /// <summary>Сюжетные точки региона (1–3 на регион).</summary>
    public virtual StoryPointDef[] StoryPoints => Array.Empty<StoryPointDef>();
    public abstract float Height(float x, float z);
    /// <summary>Постоянный бонус алтаря региона (+1 к стату).</summary>
    public abstract StatType AltarStat { get; }

    /// <summary>Опасные зоны региона (ядовитые топи болота, обвалы тоннелей).</summary>
    public virtual RegionHazardDef[] Hazards => Array.Empty<RegionHazardDef>();
    /// <summary>Множитель дальности обнаружения врагов (густой туман болота).</summary>
    public virtual float EnemyAggroMult => 1f;
    /// <summary>Бонус урона ближнего боя при атаке с возвышенности (нагорья).</summary>
    public virtual float HighGroundDamageBonus => 0f;
    /// <summary>Периодические порывы ветра (нагорья).</summary>
    public virtual bool HasWindGusts => false;
    public virtual float WindPeriod => 11f;
    public virtual float WindDuration => 2.6f;
    public virtual float WindStrength => 1.8f;
    public virtual bool WindActiveAt(float time) => HasWindGusts && ((time + 5f) % WindPeriod) < WindDuration;
    /// <summary>Вектор ветрового сноса в точке (в лагерях ветра нет).</summary>
    public virtual Vector3 WindVectorAt(Vector3 pos, float time)
    {
        if (!HasWindGusts || !WindActiveAt(time)) return Vector3.Zero;
        if (NearFort(pos, 6f)) return Vector3.Zero;
        return new Vector3(0.94f, 0f, 0.34f).Normalized() * WindStrength;
    }
    /// <summary>Доп. множитель врагов по глубине погружения (тоннели: чем ниже, тем сильнее).</summary>
    public virtual float EnemyDepthMultAt(float y) => 1f;
    /// <summary>Направление движения ИИ с учётом сети тоннелей (по умолчанию — прямо к цели).</summary>
    public virtual Vector3 GuideDirection(Vector3 from, Vector3 to, Vector3 directDir) => directDir;

    /// <summary>Явная топология наземных троп региона (для миров, карты и тестов). В тоннелях пусто — там сеть коридоров.</summary>
    public virtual TrailLinkDef[] TrailLinks => Array.Empty<TrailLinkDef>();

    /// <summary>Мировая точка по имени узла топологии: spawn, hub, citadel, id лагеря или id вторичной точки.</summary>
    public Vector3 TrailPoint(string key)
    {
        if (key == "spawn") return new Vector3(SpawnX, 0f, SpawnZ);
        if (key == "hub") return new Vector3(HubX, 0f, HubZ);
        if (key == "citadel" && Citadel != null) return new Vector3(Citadel.X, 0f, Citadel.Z);
        CampDef camp = GetCamp(key);
        if (camp != null) return new Vector3(camp.X, 0f, camp.Z);
        foreach (SecondaryPointDef sp in SecondaryPoints)
        {
            if (sp.Id == key) return new Vector3(sp.X, 0f, sp.Z);
        }
        foreach (StoryPointDef sp in StoryPoints)
        {
            if (sp.Id == key) return new Vector3(sp.X, 0f, sp.Z);
        }
        return new Vector3(SpawnX, 0f, SpawnZ);
    }

    public List<(Vector3 a, Vector3 b, float width)> GetTrails()
    {
        var list = new List<(Vector3 a, Vector3 b, float width)>();
        foreach (TrailLinkDef link in TrailLinks)
        {
            if (link == null || string.IsNullOrEmpty(link.A) || string.IsNullOrEmpty(link.B)) continue;
            list.Add((TrailPoint(link.A), TrailPoint(link.B), link.Width));
        }
        return list;
    }

    protected static TrailLinkDef LinkTrail(string a, string b, float width = 2.8f) => new() { A = a, B = b, Width = width };

    /// <summary>Радиус ровной площадки крепости: у цитадели она заметно больше, чем у лагерей.</summary>
    public float PadRadiusOf(CampDef camp) => camp != null && Citadel != null && camp.Id == Citadel.Id ? CitadelPadRadius : FortPadRadius;

    public bool IsCitadelCamp(CampDef camp) => camp != null && Citadel != null && camp.Id == Citadel.Id;

    protected bool NearFort(Vector3 pos, float extra)
    {
        foreach (CampDef c in Forts)
        {
            float r = PadRadiusOf(c) + extra;
            float dx = pos.X - c.X, dz = pos.Z - c.Z;
            if (dx * dx + dz * dz <= r * r) return true;
        }
        return false;
    }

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
    public override StoryPointDef[] StoryPoints => ForestLayout.StoryPoints;
    public override float Height(float x, float z) => Terrain.Height(x, z);
    public override StatType AltarStat => StatType.Endurance;
    public override TrailLinkDef[] TrailLinks => ForestLayout.TrailLinks;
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
    public override float SpawnX => -64f;
    public override float SpawnZ => -64f;
    public override float SpawnYaw => MathF.PI;
    public override float ExitX => -64f;
    public override float ExitZ => -66f;
    public override float HubX => -56f;
    public override float HubZ => -50f;

    private static readonly CampDef[] _camps =
    {
        MakeCamp("swamp_stilts", "Деревня на сваях", -52f, -32f, ForestLayout.Camps[0].Spawns),
        MakeCamp("swamp_dam", "Дамба", 48f, -42f, ForestLayout.Camps[1].Spawns),
        MakeCamp("swamp_chapel", "Затонувшая часовня", 52f, 22f, ForestLayout.Camps[2].Spawns),
        MakeCamp("swamp_camp", "Лагерь собирателей", -30f, 38f, ForestLayout.Camps[3].Spawns),
        MakeCamp("swamp_crossing", "Переправа", 6f, -6f, ForestLayout.Camps[4].Spawns),
    };
    private static readonly CampDef _citadel = MakeCamp("swamp_citadel", "Затонувшая цитадель", 0f, -52f, null);
    public override CampDef[] Camps => _camps;
    public override CampDef Citadel => _citadel;
    public override StatType AltarStat => StatType.Wisdom;
    public override float EnemyAggroMult => 0.75f;
    public override RegionHazardDef[] Hazards { get; } =
    {
        new() { Id = "swamp_bog_1", Kind = RegionHazardKind.PoisonBog, NameRu = "Омут", X = -22f, Z = -60f, Radius = 5.0f },
        new() { Id = "swamp_bog_2", Kind = RegionHazardKind.PoisonBog, NameRu = "Гиблая лужа", X = 26f, Z = -22f, Radius = 4.5f },
        new() { Id = "swamp_bog_3", Kind = RegionHazardKind.PoisonBog, NameRu = "Трясина", X = -44f, Z = 2f, Radius = 4.5f },
        new() { Id = "swamp_bog_4", Kind = RegionHazardKind.PoisonBog, NameRu = "Пиявья заводь", X = 30f, Z = 16f, Radius = 4.5f },
        new() { Id = "swamp_bog_5", Kind = RegionHazardKind.PoisonBog, NameRu = "Топкий плёс", X = 0f, Z = 26f, Radius = 5.0f },
    };

    public override SecondaryPointDef[] SecondaryPoints { get; } =
    {
        new() { Id = "swamp_trial", Kind = SecondaryKind.Trial, NameRu = "Капище испытаний", DescriptionRu = "Древнее капище на кочке: пробуждение стражей трясины.", X = -72f, Z = -8f },
        new() { Id = "swamp_altar", Kind = SecondaryKind.Altar, NameRu = "Алтарь трясины", DescriptionRu = "Каменный алтарь, дарующий постоянную стойкость духа (+1 Мудрость).", X = 72f, Z = 52f },
        new() { Id = "swamp_cache", Kind = SecondaryKind.Cache, NameRu = "Тайник контрабандистов", DescriptionRu = "Заброшенный схрон на краю топи.", X = 34f, Z = 48f },
    };

    public override StoryPointDef[] StoryPoints { get; } =
    {
        new() { Id = "swamp_charter", Kind = StoryPointKind.Charter, NameRu = "Затопленная канцелярия", DescriptionRu = "Стол с бумагами, который топь так и не смогла утопить до конца.", ChoiceId = "swamp_charter", X = -61f, Z = -55f },
        new() { Id = "swamp_offering", Kind = StoryPointKind.Offering, NameRu = "Кочка с подношением", DescriptionRu = "Связка сушёной рыбы и глиняная чашка на кочке.", ChoiceId = "swamp_offering", X = 38f, Z = -4f },
    };

    public override TrailLinkDef[] TrailLinks { get; } =
    {
        LinkTrail("spawn", "hub", 4.4f),
        LinkTrail("hub", "swamp_stilts", 3.2f),
        LinkTrail("hub", "swamp_camp", 3.0f),
        LinkTrail("swamp_camp", "swamp_stilts", 2.8f),
        LinkTrail("swamp_camp", "swamp_crossing", 3.0f),
        LinkTrail("swamp_crossing", "swamp_chapel", 3.2f),
        LinkTrail("swamp_chapel", "swamp_dam", 3.2f),
        LinkTrail("swamp_dam", "citadel", 3.0f),
        LinkTrail("citadel", "swamp_stilts", 3.0f),
        LinkTrail("hub", "swamp_trial", 2.4f),
        LinkTrail("swamp_chapel", "swamp_altar", 2.4f),
        LinkTrail("swamp_chapel", "swamp_cache", 2.4f),
    };

    static SwampRegionLayout()
    {
        AssignYaw(_camps, _citadel, -56f, -50f);
    }

    public override float Height(float x, float z)
    {
        float h = 0.30f
            + 0.14f * MathF.Sin(x * 0.050f + 0.4f) * MathF.Cos(z * 0.045f - 0.7f)
            + 0.09f * MathF.Sin((x + z) * 0.060f + 1.1f)
            + 0.05f * MathF.Sin((x - z) * 0.085f + 0.2f);
        float keep = 1f;
        foreach (CampDef c in _camps) keep = MathF.Min(keep, PadKeep(x, z, c.X, c.Z, FortPadRadius, FortBlendRadius));
        keep = MathF.Min(keep, PadKeep(x, z, _citadel.X, _citadel.Z, CitadelPadRadius, CitadelBlendRadius));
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
    public override float SpawnX => 60f;
    public override float SpawnZ => -64f;
    public override float SpawnYaw => MathF.PI;
    public override float ExitX => 60f;
    public override float ExitZ => -66f;
    public override float HubX => 34f;
    public override float HubZ => -50f;

    // Высоты площадок лагерей: дозор, ворота, рудник, скит, перевал.
    public static readonly float[] CampPadY = { 1.8f, 4.4f, 0.8f, 3.6f, 2.8f };
    public const float CitadelPadY = 5.4f;

    private static readonly CampDef[] _camps =
    {
        MakeCamp("high_watch", "Верхний дозор", -46f, -38f, ForestLayout.Camps[0].Spawns),
        MakeCamp("high_gate", "Горные ворота", 54f, 20f, ForestLayout.Camps[1].Spawns),
        MakeCamp("high_mine", "Рудник", -2f, 44f, ForestLayout.Camps[2].Spawns),
        MakeCamp("high_monastery", "Скит", -52f, 14f, ForestLayout.Camps[3].Spawns),
        MakeCamp("high_pass", "Перевал", 46f, -34f, ForestLayout.Camps[4].Spawns),
    };
    private static readonly CampDef _citadel = MakeCamp("high_citadel", "Горная цитадель", 2f, 2f, null);
    public override CampDef[] Camps => _camps;
    public override CampDef Citadel => _citadel;
    public override StatType AltarStat => StatType.Strength;
    public override float HighGroundDamageBonus => 0.20f;
    public override bool HasWindGusts => true;

    public override SecondaryPointDef[] SecondaryPoints { get; } =
    {
        new() { Id = "high_trial", Kind = SecondaryKind.Trial, NameRu = "Орлиный круг", DescriptionRu = "Каменный круг на утёсе: испытание горных стражей.", X = -72f, Z = -12f },
        new() { Id = "high_altar", Kind = SecondaryKind.Altar, NameRu = "Горный алтарь", DescriptionRu = "Алтарь на ветру, дарующий постоянную мощь (+1 Сила).", X = 24f, Z = 64f },
        new() { Id = "high_cache", Kind = SecondaryKind.Cache, NameRu = "Тайник рудокопа", DescriptionRu = "Схрон старателей у старой выработки.", X = -24f, Z = -20f },
    };

    public override StoryPointDef[] StoryPoints { get; } =
    {
        new() { Id = "high_charter", Kind = StoryPointKind.Charter, NameRu = "Приказ на перевале", DescriptionRu = "Приказ, прибитый к камню у перевала; печать цела даже под дождём.", ChoiceId = "high_charter", X = 28f, Z = -50f },
        new() { Id = "high_offering", Kind = StoryPointKind.Offering, NameRu = "Шест с колокольчиком", DescriptionRu = "Обереги и бронзовый колокольчик, который звенит даже в затишье.", ChoiceId = "high_offering", X = -12f, Z = -26f },
    };

    public override TrailLinkDef[] TrailLinks { get; } =
    {
        LinkTrail("spawn", "hub", 4.4f),
        LinkTrail("hub", "high_pass", 3.2f),
        LinkTrail("high_pass", "high_gate", 3.2f),
        LinkTrail("high_pass", "high_watch", 3.0f),
        LinkTrail("high_gate", "high_mine", 3.2f),
        LinkTrail("high_mine", "high_monastery", 3.0f),
        LinkTrail("high_monastery", "high_watch", 3.0f),
        LinkTrail("high_gate", "citadel", 2.8f),
        LinkTrail("high_mine", "citadel", 2.8f),
        LinkTrail("high_watch", "high_trial", 2.4f),
        LinkTrail("high_mine", "high_altar", 2.4f),
        LinkTrail("high_watch", "high_cache", 2.4f),
    };

    static HighlandsRegionLayout()
    {
        AssignYaw(_camps, _citadel, 34f, -50f);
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
        h = Terrain.Lerp(CitadelPadY, h, PadKeep(x, z, _citadel.X, _citadel.Z, CitadelPadRadius, CitadelBlendRadius));
        h = Terrain.Lerp(0f, h, PadKeep(x, z, SpawnX, SpawnZ, SpawnPadRadius, SpawnBlendRadius));
        return h;
    }
}

/// <summary>Подземные тоннели: единый пол пещеры, лагери-залы, цитадель; стены и потолок строит мир.</summary>
/// <summary>
/// Глубокие штольни: сеть туннелей-камер и коридоров на трёх горизонтах погружения
/// (верхний 0 м, средний −3.2 м, нижний −6.4 м). Вне сети — монолитная порода (RockY).
/// Глубже — враги сильнее (×1.15 на среднем, ×1.30 на нижнем горизонте) и случаются обвалы.
/// </summary>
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
    public override float SpawnX => -56f;
    public override float SpawnZ => -64f;
    public override float SpawnYaw => MathF.PI;
    public override float ExitX => -56f;
    public override float ExitZ => -66f;
    public override float HubX => 0f;
    public override float HubZ => -38f;
    public const float CeilingY = 11.5f;
    public const float RockY = 3.2f;
    public const float Level0Y = 0f;
    public const float Level1Y = -3.2f;
    public const float Level2Y = -6.4f;

    private static readonly CampDef[] _camps =
    {
        MakeCamp("under_adit", "Старая штольня", -46f, -24f, ForestLayout.Camps[0].Spawns),
        MakeCamp("under_barracks", "Казармы", 40f, -34f, ForestLayout.Camps[1].Spawns),
        MakeCamp("under_forge", "Кузня", 36f, 45f, ForestLayout.Camps[2].Spawns),
        MakeCamp("under_crypt", "Крипта", -44f, 40f, ForestLayout.Camps[3].Spawns),
        MakeCamp("under_bridge", "Подземный мост", 6f, 14f, ForestLayout.Camps[4].Spawns),
    };
    private static readonly CampDef _citadel = MakeCamp("under_citadel", "Древний зал", 58f, -2f, null);
    public override CampDef[] Camps => _camps;
    public override CampDef Citadel => _citadel;
    public override StatType AltarStat => StatType.Intellect;

    public override RegionHazardDef[] Hazards { get; } =
    {
        new() { Id = "under_rockfall_1", Kind = RegionHazardKind.Rockfall, NameRu = "Зыбкий свод", X = -20f, Z = -24f, Radius = 4.2f },
        new() { Id = "under_rockfall_2", Kind = RegionHazardKind.Rockfall, NameRu = "Опасный забой", X = 21f, Z = 30f, Radius = 4.2f },
        new() { Id = "under_rockfall_3", Kind = RegionHazardKind.Rockfall, NameRu = "Трещина", X = -44f, Z = 9f, Radius = 4.2f },
    };

    public override SecondaryPointDef[] SecondaryPoints { get; } =
    {
        new() { Id = "under_trial", Kind = SecondaryKind.Trial, NameRu = "Яма глубин", DescriptionRu = "Обвал-арена в дальней выработке: испытание глубинных стражей.", X = -64f, Z = -2f },
        new() { Id = "under_altar", Kind = SecondaryKind.Altar, NameRu = "Алтарь бездны", DescriptionRu = "Тёмный алтарь, дарующий постоянное знание (+1 Интеллект).", X = 68f, Z = 64f },
        new() { Id = "under_cache", Kind = SecondaryKind.Cache, NameRu = "Забытый склад", DescriptionRu = "Захламлённый рудничный склад у старого штрека.", X = 12f, Z = -56f },
    };

    public override StoryPointDef[] StoryPoints { get; } =
    {
        new() { Id = "under_charter", Kind = StoryPointKind.Charter, NameRu = "Реестр Верховного", DescriptionRu = "Реестр земель на столе в среднем ярусе: ровные строки, аккуратные поля.", ChoiceId = "under_charter", X = -14f, Z = -4f },
        new() { Id = "under_offering", Kind = StoryPointKind.Offering, NameRu = "Ниша духов забоя", DescriptionRu = "Руда, черепки и глиняная свистулька в нише у старого узла.", ChoiceId = "under_offering", X = -24f, Z = -40f },
        new() { Id = "under_throne", Kind = StoryPointKind.Charter, NameRu = "Последняя печать", DescriptionRu = "Последняя печать канцелярии на пути к Древнему залу.", ChoiceId = "", X = 20f, Z = -4.2f },
    };

    private static readonly List<TunnelRoomDef> _rooms = new();
    private static readonly List<TunnelCorridorDef> _corridors = new();
    private static readonly Dictionary<string, int> _roomIndex = new();
    private static readonly List<int>[] _adj;

    public IReadOnlyList<TunnelRoomDef> Rooms => _rooms;
    public IReadOnlyList<TunnelCorridorDef> Corridors => _corridors;

    static UndergroundRegionLayout()
    {
        AssignYaw(_camps, _citadel, 0f, -38f);
        // Новая топология сети: верхний горизонт — северо-западный вход, штольня и казармы;
        // средний — переправа, кузня и цитадель; нижний — крипта, испытание и алтарь.
        AddRoom("spawn", -56f, -62f, Level0Y, 6f);
        AddRoom("hub0", -30f, -42f, Level0Y, 8f);
        AddRoom("adit", -46f, -24f, Level0Y, 19.5f);
        AddRoom("barracks", 40f, -34f, Level0Y, 19.5f);
        AddRoom("cache", 12f, -56f, Level0Y, 8f);
        AddRoom("hub1", -10f, -6f, Level1Y, 8f);
        AddRoom("bridge", 6f, 14f, Level1Y, 19.5f);
        AddRoom("citadel", 58f, -2f, Level1Y, CitadelPadRadius);
        AddRoom("forge", 36f, 45f, Level1Y, 19.5f);
        AddRoom("hub2", -24f, 20f, Level2Y, 8f);
        AddRoom("crypt", -44f, 40f, Level2Y, 19.5f);
        AddRoom("trial", -64f, -2f, Level2Y, 8f);
        AddRoom("altar", 68f, 64f, Level2Y, 8f);
        AddRoom("remote0", -74f, -64f, Level0Y, 4.5f);
        AddRoom("remote1", 74f, -58f, Level0Y, 4.5f);
        AddRoom("remote2", -76f, 14f, Level2Y, 4.5f);
        AddRoom("remote3", -78f, 36f, Level2Y, 4.5f);
        AddRoom("remote4", -70f, 68f, Level2Y, 4.5f);
        AddRoom("remote5", 76f, 68f, Level2Y, 4.5f);
        AddRoom("remote6", 12f, 64f, Level2Y, 4.5f);
        AddRoom("remote7", 78f, 28f, Level1Y, 4.5f);

        _adj = new List<int>[_rooms.Count];
        for (int i = 0; i < _rooms.Count; i++) _adj[i] = new List<int>();

        // Коридоры: плоские (между комнатами одного горизонта) и наклонные пандусы между горизонтами.
        Link("spawn", "hub0", 8f);
        Link("hub0", "adit", 8f);
        Link("hub0", "cache", 7.5f);
        Link("cache", "barracks", 7.5f);
        Link("hub0", "hub1", 7f);
        Link("hub1", "bridge", 8f);
        Link("hub1", "citadel", 7.5f);
        Link("citadel", "forge", 8f);
        Link("bridge", "forge", 8f);
        Link("hub1", "hub2", 7f);
        Link("hub2", "crypt", 8f);
        Link("hub2", "trial", 7.5f);
        Link("trial", "crypt", 7f);
        Link("forge", "altar", 7f);
        Link("adit", "remote0", 8f);
        Link("barracks", "remote1", 7.5f);
        Link("trial", "remote2", 7f);
        Link("crypt", "remote3", 7f);
        Link("crypt", "remote4", 7f);
        Link("altar", "remote5", 7f);
        Link("crypt", "remote6", 7f);
        Link("citadel", "remote7", 7f);
    }

    private static void AddRoom(string id, float x, float z, float y, float radius)
    {
        _roomIndex[id] = _rooms.Count;
        _rooms.Add(new TunnelRoomDef { Id = id, X = x, Z = z, Y = y, Radius = radius });
    }

    private static void Link(string aId, string bId, float width)
    {
        TunnelRoomDef a = _rooms[_roomIndex[aId]];
        TunnelRoomDef b = _rooms[_roomIndex[bId]];
        float dx = b.X - a.X, dz = b.Z - a.Z;
        float dist = MathF.Sqrt(dx * dx + dz * dz);
        float ax, az, ay, bx, bz, by;
        if (MathF.Abs(a.Y - b.Y) < 0.01f)
        {
            // Плоский коридор: от центра до центра (комнаты одного уровня, перекрытия безопасны).
            ax = a.X; az = a.Z; ay = a.Y;
            bx = b.X; bz = b.Z; by = b.Y;
        }
        else
        {
            // Наклонный пандус: строго между границами комнат, без перекрытия разных уровней.
            float ux = dist > 0.001f ? dx / dist : 1f;
            float uz = dist > 0.001f ? dz / dist : 0f;
            ax = a.X + ux * a.Radius; az = a.Z + uz * a.Radius; ay = a.Y;
            bx = b.X - ux * b.Radius; bz = b.Z - uz * b.Radius; by = b.Y;
        }
        _corridors.Add(new TunnelCorridorDef
        {
            Id = aId + "_" + bId, AId = aId, BId = bId,
            Ax = ax, Az = az, Ay = ay, Bx = bx, Bz = bz, By = by,
            HalfWidth = width * 0.5f,
        });
        int ia = _roomIndex[aId], ib = _roomIndex[bId];
        _adj[ia].Add(ib);
        _adj[ib].Add(ia);
    }

    /// <summary>Попадает ли точка в проходимую часть сети тоннелей (комната или коридор).</summary>
    public bool TryGetTunnelFloor(float x, float z, out float y)
    {
        for (int i = 0; i < _rooms.Count; i++)
        {
            TunnelRoomDef r = _rooms[i];
            float dx = x - r.X, dz = z - r.Z;
            if (dx * dx + dz * dz <= r.Radius * r.Radius)
            {
                y = r.Y;
                return true;
            }
        }
        for (int i = 0; i < _corridors.Count; i++)
        {
            TunnelCorridorDef c = _corridors[i];
            float vx = c.Bx - c.Ax, vz = c.Bz - c.Az;
            float len2 = vx * vx + vz * vz;
            float t = len2 > 1e-6f ? Math.Clamp(((x - c.Ax) * vx + (z - c.Az) * vz) / len2, 0f, 1f) : 0f;
            float px = c.Ax + vx * t, pz = c.Az + vz * t;
            float dx = x - px, dz = z - pz;
            if (dx * dx + dz * dz <= c.HalfWidth * c.HalfWidth)
            {
                y = c.Ay + (c.By - c.Ay) * t;
                return true;
            }
        }
        y = RockY;
        return false;
    }

    public bool IsTunnelFloor(float x, float z) => TryGetTunnelFloor(x, z, out _);

    public override float Height(float x, float z)
    {
        TryGetTunnelFloor(x, z, out float y);
        return y;
    }

    public override float EnemyDepthMultAt(float y)
    {
        if (y < -5.0f) return 1.30f;
        if (y < -1.5f) return 1.15f;
        return 1.0f;
    }

    private static int NearestRoomIndex(Vector3 pos)
    {
        int best = 0;
        float bestD = float.MaxValue;
        for (int i = 0; i < _rooms.Count; i++)
        {
            TunnelRoomDef r = _rooms[i];
            float dx = pos.X - r.X, dz = pos.Z - r.Z;
            float d = MathF.Sqrt(dx * dx + dz * dz) - r.Radius;
            if (d < bestD)
            {
                bestD = d;
                best = i;
            }
        }
        return best;
    }

    private static bool DirectLineWalkable(Vector3 from, Vector3 to)
    {
        float dx = to.X - from.X, dz = to.Z - from.Z;
        float dist = MathF.Sqrt(dx * dx + dz * dz);
        int steps = Math.Max(1, (int)MathF.Ceiling(dist / 1.0f));
        for (int i = 0; i <= steps; i++)
        {
            float t = i / (float)steps;
            if (!Instance.TryGetTunnelFloor(from.X + dx * t, from.Z + dz * t, out _)) return false;
        }
        return true;
    }

    public override Vector3 GuideDirection(Vector3 from, Vector3 to, Vector3 directDir)
    {
        if (DirectLineWalkable(from, to)) return directDir;
        int start = NearestRoomIndex(from);
        int goal = NearestRoomIndex(to);
        if (start == goal) return directDir;
        int n = _rooms.Count;
        var dist = new float[n];
        var prev = new int[n];
        var used = new bool[n];
        for (int i = 0; i < n; i++) { dist[i] = float.MaxValue; prev[i] = -1; }
        dist[start] = 0f;
        for (int iter = 0; iter < n; iter++)
        {
            int u = -1;
            float best = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                if (!used[i] && dist[i] < best) { best = dist[i]; u = i; }
            }
            if (u < 0) break;
            if (u == goal) break;
            used[u] = true;
            TunnelRoomDef ru = _rooms[u];
            foreach (int v in _adj[u])
            {
                TunnelRoomDef rv = _rooms[v];
                float ddx = rv.X - ru.X, ddz = rv.Z - ru.Z;
                float nd = dist[u] + MathF.Sqrt(ddx * ddx + ddz * ddz) + MathF.Abs(rv.Y - ru.Y) * 8f;
                if (nd < dist[v]) { dist[v] = nd; prev[v] = u; }
            }
        }
        if (prev[goal] < 0) return directDir;
        // Восстанавливаем путь start → ... → goal и берём первую комнату после стартовой.
        var path = new List<int>();
        for (int cur = goal; cur >= 0; cur = prev[cur])
        {
            path.Add(cur);
            if (cur == start) break;
        }
        path.Reverse();
        if (path.Count < 2) return directDir;
        int next = path[1];
        TunnelRoomDef target = _rooms[next];
        Vector3 dir = new Vector3(target.X - from.X, 0f, target.Z - from.Z);
        if (dir.LengthSquared() < 0.0001f)
        {
            dir = new Vector3(to.X - from.X, 0f, to.Z - from.Z);
        }
        return dir.LengthSquared() > 0.0001f ? dir.Normalized() : directDir;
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
