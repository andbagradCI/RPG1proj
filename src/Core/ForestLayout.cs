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

/// <summary>Разметка леса: лагеря, точки интереса, выход. Чистые данные.</summary>
public static class ForestLayout
{
    public const float ZoneRadius = 33f;
    public const float SpawnX = 0f;
    public const float SpawnZ = 24f;
    public const float ExitX = 0f;
    public const float ExitZ = 29.5f;
    public const float ExitInteractRadius = 3f;

    public static readonly CampDef[] Camps =
    {
        new()
        {
            Id = "lumberjacks", Name = "Лагерь дровосеков", X = -14f, Z = 10f,
            Spawns = new[]
            {
                new CampSpawn { ArchetypeId = "woodcutter", OffsetX = -1.6f, OffsetZ = 0.6f },
                new CampSpawn { ArchetypeId = "woodcutter", OffsetX = 1.2f, OffsetZ = -1.0f },
                new CampSpawn { ArchetypeId = "woodcutter", OffsetX = 0.2f, OffsetZ = 1.9f },
                new CampSpawn { ArchetypeId = "archer", OffsetX = 2.9f, OffsetZ = 1.2f },
            },
        },
        new()
        {
            Id = "shield_picket", Name = "Пикет латников", X = 15f, Z = 11f,
            Spawns = new[]
            {
                new CampSpawn { ArchetypeId = "shieldman", OffsetX = -1.3f, OffsetZ = 0.3f },
                new CampSpawn { ArchetypeId = "shieldman", OffsetX = 1.4f, OffsetZ = -0.6f },
                new CampSpawn { ArchetypeId = "spearman", OffsetX = 0.1f, OffsetZ = 2.0f },
            },
        },
        new()
        {
            Id = "archer_post", Name = "Лучный пост", X = 20f, Z = -9f,
            Spawns = new[]
            {
                new CampSpawn { ArchetypeId = "archer", OffsetX = -2.1f, OffsetZ = 0.9f },
                new CampSpawn { ArchetypeId = "archer", OffsetX = 2.3f, OffsetZ = 0.3f },
                new CampSpawn { ArchetypeId = "netter", OffsetX = 0.2f, OffsetZ = -1.9f },
                new CampSpawn { ArchetypeId = "woodcutter", OffsetX = 0f, OffsetZ = 1.7f },
            },
        },
        new()
        {
            Id = "net_ambush", Name = "Сеточная засада", X = -19f, Z = -9f,
            Spawns = new[]
            {
                new CampSpawn { ArchetypeId = "netter", OffsetX = -1.6f, OffsetZ = 0.4f },
                new CampSpawn { ArchetypeId = "netter", OffsetX = 1.7f, OffsetZ = -0.5f },
                new CampSpawn { ArchetypeId = "woodcutter", OffsetX = -0.4f, OffsetZ = -1.9f },
                new CampSpawn { ArchetypeId = "woodcutter", OffsetX = 0.5f, OffsetZ = 2.0f },
            },
        },
        new()
        {
            Id = "palisade", Name = "Частокол", X = 0f, Z = -23f,
            Spawns = new[]
            {
                new CampSpawn { ArchetypeId = "shieldman", OffsetX = -3.0f, OffsetZ = 1.5f },
                new CampSpawn { ArchetypeId = "spearman", OffsetX = 3.0f, OffsetZ = 1.5f },
                new CampSpawn { ArchetypeId = "archer", OffsetX = -2.2f, OffsetZ = -1.7f },
                new CampSpawn { ArchetypeId = "archer", OffsetX = 2.3f, OffsetZ = -1.8f },
                new CampSpawn { ArchetypeId = "netter", OffsetX = -0.3f, OffsetZ = -2.5f },
                new CampSpawn { ArchetypeId = "woodcutter", OffsetX = 0.5f, OffsetZ = 1.9f },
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
}
