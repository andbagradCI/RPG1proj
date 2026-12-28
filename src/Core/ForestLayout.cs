using System;
using System.Collections.Generic;
using System.Linq;

namespace Rpg1.Core;

public sealed class CampSpawn
{
    public string ArchetypeId { get; init; }
    public float OffsetX { get; init; }
    public float OffsetZ { get; init; }
}

public sealed class CampDef
{
    public string Id { get; init; }
    public string Name { get; init; }
    public float X { get; init; }
    public float Z { get; init; }
    public CampSpawn[] Spawns { get; init; }
    public int XpReward => Spawns.Sum(s => EnemyArchetypes.Get(s.ArchetypeId).XpReward);
}

/// <summary>
/// География леса: большая зона, горы с севера, запада и востока (в северной — логово тролля),
/// река с юга (непроходима), за рекой — недостижимый лес. 5 лагерей людей.
/// Ось X — восток (+), ось Z — юг (+); север — это -Z.
/// </summary>
public static class ForestLayout
{
    // Игровая зона леса (прямоугольник, ограниченный горами и берегом реки).
    public const float MinX = -48f;
    public const float MaxX = 48f;
    public const float MinZ = -42f;
    public const float MaxZ = 43f;

    // Логово тролля в северной горе; старт — перед входом, лицом на юг (в лес).
    public const float CaveMouthX = 0f;
    public const float CaveMouthZ = -45.5f;
    public const float SpawnX = 0f;
    public const float SpawnZ = -38.5f;
    public const float ExitX = 0f;
    public const float ExitZ = -40.5f;
    public const float ExitInteractRadius = 3.5f;
    public const float SpawnYaw = MathF.PI;

    // Река на юге: непроходимая полоса, за ней — недостижимый лес.
    public const float RiverCenterZ = 48f;
    public const float RiverHalfWidth = 4.5f; // вода: Z от 43.5 до 52.5
    public const float RiverNorthBankZ = RiverCenterZ - RiverHalfWidth;
    public const float RiverSouthBankZ = RiverCenterZ + RiverHalfWidth;
    public const float BackdropForestMinZ = 56f;
    public const float BackdropForestMaxZ = 84f;

    // Внешние границы мира (для снарядов и фона).
    public const float WorldMinX = -68f;
    public const float WorldMaxX = 68f;

    public static readonly CampDef[] Camps =
    {
        new()
        {
            Id = "lumberjacks", Name = "Лагерь дровосеков", X = -26f, Z = -16f,
            Spawns = new[]
            {
                new CampSpawn { ArchetypeId = "woodcutter", OffsetX = -2.4f, OffsetZ = 0.6f },
                new CampSpawn { ArchetypeId = "woodcutter", OffsetX = 1.4f, OffsetZ = -1.6f },
                new CampSpawn { ArchetypeId = "woodcutter", OffsetX = 0.2f, OffsetZ = 2.6f },
                new CampSpawn { ArchetypeId = "archer", OffsetX = 2.6f, OffsetZ = 0.0f },
            },
        },
        new()
        {
            Id = "shield_picket", Name = "Пикет латников", X = 25f, Z = -13f,
            Spawns = new[]
            {
                new CampSpawn { ArchetypeId = "shieldman", OffsetX = -2.2f, OffsetZ = 0.4f },
                new CampSpawn { ArchetypeId = "shieldman", OffsetX = 1.8f, OffsetZ = -1.4f },
                new CampSpawn { ArchetypeId = "spearman", OffsetX = 0.4f, OffsetZ = 2.6f },
            },
        },
        new()
        {
            Id = "archer_post", Name = "Лучный пост", X = 30f, Z = 17f,
            Spawns = new[]
            {
                new CampSpawn { ArchetypeId = "archer", OffsetX = -2.6f, OffsetZ = 1.2f },
                new CampSpawn { ArchetypeId = "archer", OffsetX = 2.4f, OffsetZ = 0.4f },
                new CampSpawn { ArchetypeId = "netter", OffsetX = 0.0f, OffsetZ = -2.6f },
                new CampSpawn { ArchetypeId = "woodcutter", OffsetX = 0.6f, OffsetZ = 2.4f },
            },
        },
        new()
        {
            Id = "net_ambush", Name = "Сеточная засада", X = -28f, Z = 19f,
            Spawns = new[]
            {
                new CampSpawn { ArchetypeId = "netter", OffsetX = -2.2f, OffsetZ = 0.6f },
                new CampSpawn { ArchetypeId = "netter", OffsetX = 1.9f, OffsetZ = -0.8f },
                new CampSpawn { ArchetypeId = "woodcutter", OffsetX = -0.6f, OffsetZ = -2.4f },
                new CampSpawn { ArchetypeId = "woodcutter", OffsetX = 0.6f, OffsetZ = 2.6f },
            },
        },
        new()
        {
            Id = "palisade", Name = "Частокол", X = 0f, Z = 6f,
            Spawns = new[]
            {
                new CampSpawn { ArchetypeId = "shieldman", OffsetX = -2.0f, OffsetZ = 1.4f },
                new CampSpawn { ArchetypeId = "spearman", OffsetX = 2.1f, OffsetZ = 1.3f },
                new CampSpawn { ArchetypeId = "archer", OffsetX = -1.6f, OffsetZ = -2.2f },
                new CampSpawn { ArchetypeId = "archer", OffsetX = 1.7f, OffsetZ = -2.4f },
                new CampSpawn { ArchetypeId = "netter", OffsetX = 3.0f, OffsetZ = 0.4f },
                new CampSpawn { ArchetypeId = "woodcutter", OffsetX = -0.6f, OffsetZ = 2.8f },
            },
        },
    };

    public static int TotalEnemies => Camps.Sum(c => c.Spawns.Length);

    public static int TotalXp => Camps.Sum(c => c.XpReward);

    public static IEnumerable<(string campId, float x, float z, CampSpawn spawn)> EnumerateSpawns()
    {
        foreach (var camp in Camps)
        {
            foreach (var spawn in camp.Spawns)
                yield return (camp.Id, camp.X + spawn.OffsetX, camp.Z + spawn.OffsetZ, spawn);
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
