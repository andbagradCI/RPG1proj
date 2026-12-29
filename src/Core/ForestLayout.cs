using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Rpg1.Core;

public sealed class CampSpawn
{
    public string ArchetypeId { get; init; }
    /// <summary>Локальные координаты относительно центра лагеря (X — вбок, Z — к воротам, Y — высота над землёй).</summary>
    public float OffsetX { get; init; }
    public float OffsetY { get; init; }
    public float OffsetZ { get; init; }
}

public sealed class CampDef
{
    public string Id { get; init; }
    public string Name { get; init; }
    public float X { get; init; }
    public float Z { get; init; }
    /// <summary>Поворот лагеря вокруг Y: локальная ось +Z смотрит в сторону ворот (к развилке троп).</summary>
    public float Yaw { get; internal set; }
    public CampSpawn[] Spawns { get; init; }
    public int XpReward => Spawns.Sum(s => EnemyArchetypes.Get(s.ArchetypeId).XpReward);
}

public readonly struct CampRamp
{
    public Vector3 Top { get; }
    public Vector3 Bottom { get; }
    public CampRamp(Vector3 top, Vector3 bottom)
    {
        Top = top;
        Bottom = bottom;
    }
}

/// <summary>
/// География леса: большая зона (примерно втрое больше по площади), горы с севера, запада и востока
/// (в северной — логово тролля), река с юга (непроходима), за рекой — недостижимый лес.
/// 5 укреплённых лагерей людей с двухуровневой архитектурой (земля + помост/мостки/площадки на высоте 2.6 м).
/// Ось X — восток (+), ось Z — юг (+); север — это -Z.
/// </summary>
public static class ForestLayout
{
    // Игровая зона леса (прямоугольник, ограниченный горами и берегом реки).
    public const float MinX = -82f;
    public const float MaxX = 82f;
    public const float MinZ = -72f;
    public const float MaxZ = 73f;

    // Развилка троп, к которой обращены ворота лагерей.
    public const float HubX = -4f;
    public const float HubZ = -42f;

    // Логово тролля в северной горе; старт — перед входом, лицом на юг (в лес).
    public const float CaveMouthX = 0f;
    public const float CaveMouthZ = -76.5f;
    public const float SpawnX = 0f;
    public const float SpawnZ = -66.5f;
    public const float ExitX = 0f;
    public const float ExitZ = -68.5f;
    public const float ExitInteractRadius = 3.5f;
    public const float SpawnYaw = MathF.PI;

    // Река на юге: непроходимая полоса, за ней — недостижимый лес.
    public const float RiverCenterZ = 78.5f;
    public const float RiverHalfWidth = 4.5f; // вода: Z от 74.0 до 83.0
    public const float RiverNorthBankZ = RiverCenterZ - RiverHalfWidth;
    public const float RiverSouthBankZ = RiverCenterZ + RiverHalfWidth;
    public const float BackdropForestMinZ = 87f;
    public const float BackdropForestMaxZ = 118f;

    // Внешние границы мира (для снарядов и фона).
    public const float WorldMinX = -100f;
    public const float WorldMaxX = 100f;

    // ===== Архитектура лагерей (локальные координаты, +Z — к воротам, -Z — в глубину, к помосту) =====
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
    // Большой командный шатёр на помосте (коллизия).
    public const float TentHalfWidth = 3.2f;
    public const float TentMinZ = -10.2f;
    public const float TentMaxZ = -5.8f;

    // Все координаты лагерей — локальные; разносятся так, чтобы крепости не налезали друг на друга.
    // В каждом лагере 2.5× больше обычных врагов (10/8/10/10/15 = 53 на регион), XP за обычного врага снижен в 2.5 раза.
    private static CampSpawn Spawn(string id, float x, float z, float y = 0f) => new() { ArchetypeId = id, OffsetX = x, OffsetY = y, OffsetZ = z };

    public static readonly CampDef[] Camps =
    {
        new()
        {
            Id = "lumberjacks", Name = "Лагерь дровосеков", X = -48f, Z = -26f,
            Spawns = new[]
            {
                Spawn("woodcutter", -2.6f, 3.6f), Spawn("woodcutter", 2.2f, 2.0f), Spawn("woodcutter", 1.0f, 6.4f),
                Spawn("woodcutter", -2.8f, 2.4f), Spawn("woodcutter", 1.6f, 5.6f), Spawn("woodcutter", -4.2f, 5.2f),
                Spawn("archer", -4.6f, -3.6f, 2.7f), Spawn("archer", 0.0f, -3.6f, 2.7f), Spawn("archer", 4.2f, -3.4f, 2.7f),
                Spawn("netter", -1.0f, 6.4f),
            },
        },
        new()
        {
            Id = "shield_picket", Name = "Пикет латников", X = 44f, Z = -24f,
            Spawns = new[]
            {
                Spawn("shieldman", -2.6f, 3.6f), Spawn("shieldman", 2.2f, 2.0f), Spawn("shieldman", 2.4f, 2.6f),
                Spawn("spearman", 1.0f, 6.4f), Spawn("spearman", 0.6f, 6.8f), Spawn("spearman", -2.8f, 2.4f), Spawn("spearman", 1.6f, 5.6f),
                Spawn("fanatic", -4.6f, 7.8f),
            },
        },
        new()
        {
            Id = "archer_post", Name = "Лучный пост", X = 62f, Z = 42f,
            Spawns = new[]
            {
                Spawn("archer", -13.1f, -5.6f, 2.7f), Spawn("archer", 13.1f, -5.6f, 2.7f), Spawn("archer", 0.0f, -3.5f, 2.7f), Spawn("archer", -4.8f, -3.6f, 2.7f),
                Spawn("netter", -2.6f, 3.6f), Spawn("netter", 2.2f, 2.0f),
                Spawn("woodcutter", 1.0f, 6.4f), Spawn("woodcutter", 1.6f, 5.6f), Spawn("woodcutter", -4.2f, 5.2f),
                Spawn("acolyte", 4.8f, -3.4f, 2.7f),
            },
        },
        new()
        {
            Id = "net_ambush", Name = "Сеточная засада", X = -44f, Z = 44f,
            Spawns = new[]
            {
                Spawn("netter", -2.6f, 3.6f), Spawn("netter", 2.2f, 2.0f), Spawn("netter", -2.8f, 2.4f), Spawn("netter", 2.4f, 2.6f),
                Spawn("woodcutter", 1.0f, 6.4f), Spawn("woodcutter", 0.6f, 6.8f), Spawn("woodcutter", 1.6f, 5.6f), Spawn("woodcutter", -1.0f, 6.4f),
                Spawn("spearman", 0.8f, 7.0f),
                Spawn("fanatic", -4.6f, 7.8f),
            },
        },
        new()
        {
            Id = "palisade", Name = "Частокол", X = 0f, Z = 4f,
            Spawns = new[]
            {
                Spawn("shieldman", -2.6f, 3.6f), Spawn("shieldman", 2.2f, 2.0f), Spawn("shieldman", -4.2f, 5.2f),
                Spawn("spearman", 1.0f, 6.4f), Spawn("spearman", 1.6f, 5.6f),
                Spawn("archer", -4.6f, -3.6f, 2.7f), Spawn("archer", 0.0f, -3.4f, 2.7f), Spawn("archer", 13.1f, -5.6f, 2.7f), Spawn("archer", -13.1f, -5.6f, 2.7f),
                Spawn("netter", -2.8f, 2.4f), Spawn("netter", 2.4f, 2.6f),
                Spawn("woodcutter", 0.6f, 6.8f), Spawn("woodcutter", -1.0f, 6.4f),
                Spawn("fanatic", -4.6f, 7.8f),
                Spawn("acolyte", 4.6f, -3.5f, 2.7f),
            },
        },
    };

    /// <summary>Цитадель полководца: обширная арена со «швом» на входе (отдельная от 5 лагерей крепость).</summary>
    public static readonly CampDef Citadel = new()
    {
        Id = "forest_citadel", Name = "Цитадель лесного воеводы", X = 48f, Z = 10f,
        Spawns = Array.Empty<CampSpawn>(),
    };

    /// <summary>Вторичные квестовые точки леса: испытание, алтарь и тайник.</summary>
    public static readonly SecondaryPointDef[] SecondaryPoints =
    {
        new() { Id = "forest_trial", Kind = SecondaryKind.Trial, NameRu = "Круг испытаний", DescriptionRu = "Древний круг камней: пробуждение лесных стражей.", X = -64f, Z = 8f },
        new() { Id = "forest_altar", Kind = SecondaryKind.Altar, NameRu = "Алтарь духов леса", DescriptionRu = "Алтарь у восточной горы, дарующий постоянную стойкость (+1 Выносливость).", X = 0f, Z = 56f },
        new() { Id = "forest_cache", Kind = SecondaryKind.Cache, NameRu = "Тайник скитальца", DescriptionRu = "Заброшенный схрон у южной тропы.", X = 52f, Z = 66f },
    };

    /// <summary>Сюжетные точки леса: родовой камень, старый идол и грамота у цитадели.</summary>
    public static readonly StoryPointDef[] StoryPoints =
    {
        new() { Id = "forest_waystone", Kind = StoryPointKind.Waystone, NameRu = "Родовой камень", DescriptionRu = "Старый камень у развилки: на нём ещё видны следы когтей.", ChoiceId = "forest_waystone", X = -11f, Z = -45f },
        new() { Id = "forest_offering", Kind = StoryPointKind.Offering, NameRu = "Старый идол", DescriptionRu = "Изрубленный идол лесного духа с надписью «учтено».", ChoiceId = "forest_offering", X = 18f, Z = -36f },
        new() { Id = "forest_charter", Kind = StoryPointKind.Charter, NameRu = "Грамота лесного воеводы", DescriptionRu = "Прибитая к столбу грамота с печатью: лес пожалован в вечное владение.", ChoiceId = "", X = 21.5f, Z = -7.3f },
    };

    /// <summary>Топология троп леса: развилка у логова, кольцо лагерей, цитадель на востоке и три тропы к точкам.</summary>
    public static readonly TrailLinkDef[] TrailLinks =
    {
        new() { A = "spawn", B = "hub", Width = 4.4f },
        new() { A = "hub", B = "lumberjacks", Width = 3.2f },
        new() { A = "hub", B = "shield_picket", Width = 3.2f },
        new() { A = "hub", B = "palisade", Width = 3.6f },
        new() { A = "palisade", B = "net_ambush", Width = 3.0f },
        new() { A = "palisade", B = "archer_post", Width = 3.0f },
        new() { A = "lumberjacks", B = "net_ambush", Width = 2.6f },
        new() { A = "shield_picket", B = "archer_post", Width = 2.6f },
        new() { A = "net_ambush", B = "archer_post", Width = 2.8f },
        new() { A = "palisade", B = "citadel", Width = 3.0f },
        new() { A = "lumberjacks", B = "forest_trial", Width = 2.4f },
        new() { A = "palisade", B = "forest_altar", Width = 2.6f },
        new() { A = "archer_post", B = "forest_cache", Width = 2.4f },
    };

    static ForestLayout()
    {
        foreach (CampDef camp in Camps)
        {
            camp.Yaw = MathF.Atan2(HubX - camp.X, HubZ - camp.Z);
        }
        Citadel.Yaw = MathF.Atan2(HubX - Citadel.X, HubZ - Citadel.Z);
    }

    public static int TotalEnemies => Camps.Sum(c => c.Spawns.Length);

    public static int TotalXp => Camps.Sum(c => c.XpReward);

    public static CampDef GetCamp(string id) => Camps.First(c => c.Id == id);

    public static Vector3 CampLocalToWorld(CampDef camp, Vector3 local)
    {
        float cos = MathF.Cos(camp.Yaw);
        float sin = MathF.Sin(camp.Yaw);
        return new Vector3(
            camp.X + cos * local.X + sin * local.Z,
            local.Y,
            camp.Z - sin * local.X + cos * local.Z);
    }

    public static Vector3 CampLocalToWorld(string campId, float lx, float ly, float lz)
    {
        return CampLocalToWorld(GetCamp(campId), new Vector3(lx, ly, lz));
    }

    public static Vector3 WorldToCampLocal(CampDef camp, Vector3 world)
    {
        float cos = MathF.Cos(camp.Yaw);
        float sin = MathF.Sin(camp.Yaw);
        float dx = world.X - camp.X;
        float dz = world.Z - camp.Z;
        return new Vector3(cos * dx - sin * dz, world.Y, sin * dx + cos * dz);
    }

    /// <summary>Два пандуса, соединяющие землю с помостом (в мировых координатах).</summary>
    public static CampRamp[] GetCampRamps(CampDef camp)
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

    /// <summary>Мировые позиции врагов (X, Z) — для карты, проверок и совместимости.</summary>
    public static IEnumerable<(string campId, float x, float z, CampSpawn spawn)> EnumerateSpawns()
    {
        foreach (var entry in EnumerateSpawns3D())
        {
            yield return (entry.campId, entry.x, entry.z, entry.spawn);
        }
    }

    /// <summary>Мировые позиции врагов с высотой (Y = 0 — земля, 2.7 — помост/площадка).</summary>
    public static IEnumerable<(string campId, float x, float y, float z, CampSpawn spawn)> EnumerateSpawns3D()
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

    public static (float x, float z) ClampPlayable(float x, float z, float margin = 0f)
    {
        return (Math.Clamp(x, MinX + margin, MaxX - margin), Math.Clamp(z, MinZ + margin, MaxZ - margin));
    }

    public static bool IsInsidePlayable(float x, float z, float margin = 0f)
    {
        return x >= MinX + margin && x <= MaxX - margin && z >= MinZ + margin && z <= MaxZ - margin;
    }
}
