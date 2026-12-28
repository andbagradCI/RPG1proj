using System;
using System.Collections.Generic;
using System.Linq;

namespace Rpg1.Core;

public sealed class EnemyArchetypeDef
{
    public string Id { get; init; }
    public string Name { get; init; }
    public string ShortName { get; init; }
    public string Description { get; init; }
    public double MaxHealth { get; init; }
    public double MoveSpeed { get; init; }
    public double Damage { get; init; }
    public double AttackRange { get; init; }
    public double Windup { get; init; }
    public double AttackCooldown { get; init; }
    public double BlockChance { get; init; }
    public double BlockCycle { get; init; } = 1.0;
    public bool IsRanged { get; init; }
    public bool ThrowsNet { get; init; }
    public double NetRange { get; init; }
    public double NetMinRange { get; init; }
    public double NetCooldown { get; init; }
    public double NetWindup { get; init; }
    public double ProjectileSpeed { get; init; }
    public double PreferredMinRange { get; init; }
    public double PreferredMaxRange { get; init; }
    public double RetreatRange { get; init; }
    public double AggroRange { get; init; } = 13;
    public double DisengageRange { get; init; } = 24;
    public double MagicResist { get; init; }
    public int XpReward { get; init; }
    public AttackDirection[] Directions { get; init; } = AttackDirectionInfo.All;
    public string ColorHex { get; init; } = "#bbbbbb";
    public string TacticHint { get; init; } = "";
    /// <summary>Вид снаряда для дальнобойных врагов: arrow | enemy_magic | holy_bolt.</summary>
    public string ProjectileKind { get; init; } = "arrow";
}

public sealed class BossArchetypeDef
{
    public string Id { get; init; }
    public string Name { get; init; }
    public string ShortName { get; init; }
    public string Description { get; init; }
}

/// <summary>Пять обычных людских архетипов и пять архетипов суббоссов (Nemesis, позже).</summary>
public static class EnemyArchetypes
{
    public static readonly EnemyArchetypeDef Woodcutter = new()
    {
        Id = "woodcutter", Name = "Ополченец-дровосек", ShortName = "Дровосек",
        Description = "Лесоруб с топором. Обычные удары сбоку и сверху, блокирует редко.",
        MaxHealth = 55, MoveSpeed = 3.3, Damage = 10, AttackRange = 2.2, Windup = 0.65, AttackCooldown = 1.4,
        BlockChance = 0.10, BlockCycle = 0.9, XpReward = 30, ColorHex = "#a9744f",
        Directions = new[] { AttackDirection.Left, AttackDirection.Right, AttackDirection.Overhead },
        TacticHint = "Блокирует редко. Хорошая цель для «Пожирания».",
    };

    public static readonly EnemyArchetypeDef Shieldman = new()
    {
        Id = "shieldman", Name = "Латник", ShortName = "Латник",
        Description = "Тяжёлый пехотинец с мечом и щитом. Часто держит блок и меняет его направление.",
        MaxHealth = 95, MoveSpeed = 2.6, Damage = 12, AttackRange = 2.2, Windup = 0.75, AttackCooldown = 1.6,
        BlockChance = 0.65, BlockCycle = 1.0, XpReward = 40, MagicResist = 0.20, ColorHex = "#6f87a8",
        Directions = new[] { AttackDirection.Left, AttackDirection.Right, AttackDirection.Overhead },
        TacticHint = "Часто блокирует. Бейте с направления, куда не смотрит щит, или ломайте защиту.",
    };

    public static readonly EnemyArchetypeDef Spearman = new()
    {
        Id = "spearman", Name = "Копейщик", ShortName = "Копейщик",
        Description = "Держит дистанцию и колет «Уколом» с трёх метров.",
        MaxHealth = 65, MoveSpeed = 3.0, Damage = 13, AttackRange = 3.2, Windup = 0.7, AttackCooldown = 1.5,
        BlockChance = 0.15, BlockCycle = 0.9, XpReward = 35, ColorHex = "#b58b3a",
        PreferredMinRange = 2.4, PreferredMaxRange = 3.0,
        Directions = new[] { AttackDirection.Thrust },
        TacticHint = "Достаёт уколом с 3 м. Уязвим после промаха.",
    };

    public static readonly EnemyArchetypeDef Archer = new()
    {
        Id = "archer", Name = "Лучник", ShortName = "Лучник",
        Description = "Стреляет издалека. Отступает, если тролль подходит слишком близко.",
        MaxHealth = 45, MoveSpeed = 3.0, Damage = 11, AttackRange = 14, Windup = 1.0, AttackCooldown = 2.0,
        IsRanged = true, ProjectileSpeed = 16, PreferredMinRange = 8, PreferredMaxRange = 11, RetreatRange = 4.5,
        BlockChance = 0, XpReward = 32, ColorHex = "#6a9a5b",
        Directions = new[] { AttackDirection.Thrust },
        TacticHint = "Стрела летит «Уколом». С нодой «Отражение» её можно отразить блоком.",
    };

    public static readonly EnemyArchetypeDef Netter = new()
    {
        Id = "netter", Name = "Сеточник", ShortName = "Сеточник",
        Description = "Бросает сети с 4–9 м: обездвиживают на 2.2 с. В ближнем бою слаб.",
        MaxHealth = 55, MoveSpeed = 3.1, Damage = 7, AttackRange = 1.9, Windup = 0.8, AttackCooldown = 1.5,
        ThrowsNet = true, NetRange = 9, NetMinRange = 4, NetCooldown = 3.2, NetWindup = 0.8,
        IsRanged = false, ProjectileSpeed = 11, PreferredMinRange = 5, PreferredMaxRange = 8, RetreatRange = 3.0,
        BlockChance = 0, XpReward = 32, ColorHex = "#8a6aa0",
        Directions = new[] { AttackDirection.Left, AttackDirection.Right, AttackDirection.Thrust },
        TacticHint = "Сеть летит «Уколом» и обездвиживает. Рывок с неуязвимостью спасает от сети.",
    };

    // Служители Магистра и Жреца: встречаются в свитах капитанов и на событиях Nemesis.
    public static readonly EnemyArchetypeDef Acolyte = new()
    {
        Id = "acolyte", Name = "Послушник", ShortName = "Послушник",
        Description = "Слабый боевой маг: обстреливает магическими снарядами с 12 м и отходит от тролля.",
        MaxHealth = 40, MoveSpeed = 2.9, Damage = 9, AttackRange = 12, Windup = 1.1, AttackCooldown = 2.2,
        IsRanged = true, ProjectileKind = "enemy_magic", ProjectileSpeed = 12, PreferredMinRange = 7, PreferredMaxRange = 11, RetreatRange = 4.5,
        BlockChance = 0, XpReward = 28, MagicResist = 0.25, ColorHex = "#7b63c9",
        Directions = new[] { AttackDirection.Thrust },
        TacticHint = "Магический снаряд медленный, но больно бьёт. Сбивайте послушников первыми.",
    };

    public static readonly EnemyArchetypeDef Fanatic = new()
    {
        Id = "fanatic", Name = "Фанатик", ShortName = "Фанатик",
        Description = "Одержимый сектант с освящённым клинком: быстрые удары во все стороны, не отступает.",
        MaxHealth = 60, MoveSpeed = 3.4, Damage = 11, AttackRange = 2.2, Windup = 0.55, AttackCooldown = 1.25,
        BlockChance = 0.1, BlockCycle = 0.9, XpReward = 34, MagicResist = 0.15, ColorHex = "#c8a34a",
        Directions = AttackDirectionInfo.All,
        TacticHint = "Быстрый и злой. Хорош для парирования, но не для «Пожирания» в лоб.",
    };

    public static readonly EnemyArchetypeDef[] Regular =
    {
        Woodcutter, Shieldman, Spearman, Archer, Netter,
    };

    public static readonly EnemyArchetypeDef[] Extra =
    {
        Acolyte, Fanatic,
    };

    private static readonly Dictionary<string, EnemyArchetypeDef> ById = Regular.Concat(Extra).ToDictionary(a => a.Id);
    private static readonly Dictionary<CaptainArchetype, EnemyArchetypeDef> CaptainCache = new();

    public static EnemyArchetypeDef Get(string id) => ById[id];

    public static bool Exists(string id) => ById.ContainsKey(id);

    /// <summary>Боевой профиль капитана Nemesis (архетипы суббоссов M4).</summary>
    public static EnemyArchetypeDef CaptainDef(CaptainArchetype arch)
    {
        if (CaptainCache.TryGetValue(arch, out EnemyArchetypeDef def)) return def;
        CaptainArchetypeDef c = NemesisDefs.Captain(arch);
        def = new EnemyArchetypeDef
        {
            Id = "captain_" + c.Id,
            Name = c.NameRu,
            ShortName = c.ShortNameRu,
            Description = c.Description,
            MaxHealth = c.BaseHealth,
            MoveSpeed = c.MoveSpeed,
            Damage = c.BaseDamage,
            AttackRange = c.AttackRange,
            Windup = c.Windup,
            AttackCooldown = c.AttackCooldown,
            BlockChance = arch == CaptainArchetype.Knight ? 0.6 : arch == CaptainArchetype.Duelist ? 0.25 : 0.1,
            BlockCycle = 0.9,
            IsRanged = c.IsRanged,
            ProjectileKind = arch == CaptainArchetype.Mage ? "enemy_magic" : arch == CaptainArchetype.Priest ? "holy_bolt" : "arrow",
            ProjectileSpeed = 15,
            PreferredMinRange = arch == CaptainArchetype.Knight || arch == CaptainArchetype.Duelist ? 0 : 8,
            PreferredMaxRange = arch == CaptainArchetype.Knight ? 2.2 : arch == CaptainArchetype.Duelist ? 3.0 : 12,
            RetreatRange = 4.5,
            AggroRange = 16,
            DisengageRange = 34,
            MagicResist = 0,
            XpReward = 0,
            ColorHex = c.ColorHex,
            TacticHint = c.TacticsHint,
            Directions = AttackDirectionInfo.All,
        };
        CaptainCache[arch] = def;
        return def;
    }

    /// <summary>Архетипы суббоссов Nemesis (M4).</summary>
    public static readonly BossArchetypeDef[] Bosses =
    {
        new() { Id = "knight", Name = "Рыцарь", Description = "Меч и щит. Стойкий, гордый, любит честный поединок." },
        new() { Id = "duelist", Name = "Дуэлянт", Description = "Копьё или рапира. Подвижный, хладнокровный, играет на дистанции." },
        new() { Id = "ranger", Name = "Егерь", Description = "Лук и ловушки. Осторожный, мстительный, избегает прямого боя." },
        new() { Id = "mage", Name = "Магистр", Description = "Боевая магия. Высокомерный, любопытный, ищет слабости тролля." },
        new() { Id = "priest", Name = "Жрец-экзорцист", Description = "Защита и поддержка. Фанатичный, упрямый, ненавидит «нечисть»." },
    };
}
