using System;
using System.Collections.Generic;
using System.Linq;

namespace Rpg1.Core;

public enum TreeNodeKind
{
    Center,
    Small,
    Medium,
    Final,
    IntersectionSmall,
    IntersectionMedium,
}

public sealed class TreeNodeDef
{
    public string Id { get; init; }
    public string Name { get; init; }
    public string Description { get; init; }
    public TreeNodeKind Kind { get; init; }
    public StatType Branch { get; init; }
    public StatType? SecondaryBranch { get; init; }
    public int RayIndex { get; init; } = -1;
    public int IntersectionIndex { get; init; } = -1;
    public int Position { get; init; }
    public string PrereqId { get; init; }
    public string EffectId { get; init; }
    public string AbilityId { get; init; }
    public float Angle { get; init; }
    public float Radius { get; init; }
    public int Cost => 1;
}

/// <summary>Описание дерева пассивок: центр, 6 лучей по 12 нод и 6 подветок-пересечений по 3 ноды.</summary>
public static class PassiveTreeDefinition
{
    public const string CenterId = "center";
    public const int RayNodes = 12;
    public const int IntersectionNodes = 3;
    public const int IntersectionGatePoints = 4;
    public const int MaxPoints = 19;

    private sealed record MediumInfo(string Name, string Description, string EffectId);
    private sealed record FinalInfo(string Name, string Description, string AbilityId, string EffectId);

    private static readonly Dictionary<StatType, MediumInfo[]> Mediums = new()
    {
        [StatType.Endurance] = new[]
        {
            new MediumInfo("Толстая шкура", "Получаемый урон −10%.", "end_thick_hide"),
            new MediumInfo("Второе дыхание", "Регенерация выносливости +30%.", "end_second_wind"),
            new MediumInfo("Обжора", "Всё лечение +30%.", "end_glutton"),
        },
        [StatType.Strength] = new[]
        {
            new MediumInfo("Тяжёлая лапа", "Оглушение от ваших ударов +30%.", "str_heavy_paw"),
            new MediumInfo("Сокрушитель", "+30% урона по блокирующим врагам при пробое блока.", "str_crusher"),
            new MediumInfo("Ярость", "+25% урона при здоровье ниже 40%.", "str_rage"),
        },
        [StatType.Agility] = new[]
        {
            new MediumInfo("Быстрый шаг", "+10% скорости перемещения.", "agi_quick_step"),
            new MediumInfo("Увёртливость", "−25% кулдауна рывка.", "agi_evasion"),
            new MediumInfo("Инерция", "+30% урона в течение 2 с после рывка или прыжка.", "agi_inertia"),
        },
        [StatType.Dexterity] = new[]
        {
            new MediumInfo("Крепкая хватка", "−30% затрат выносливости на блок.", "dex_firm_grip"),
            new MediumInfo("Точность", "Открывает идеальное парирование; окно парирования +0.08 с.", "dex_precision"),
            new MediumInfo("Отражение", "Открывает блок снарядов (стрелы, сети).", "dex_deflect"),
        },
        [StatType.Intellect] = new[]
        {
            new MediumInfo("Анализ", "Открывает инфо-панель врага при захвате цели.", "int_analysis"),
            new MediumInfo("Рунная мощь", "Открывает способность Q «Огненный снаряд»; +20% урона магии.", "int_rune_power"),
            new MediumInfo("Магический барьер", "+20 макс. Фокуса; +10% сопротивления магии.", "int_barrier"),
        },
        [StatType.Wisdom] = new[]
        {
            new MediumInfo("Предчувствие", "Открывает яркие индикаторы направления и тайминга атак врагов.", "wis_foresight"),
            new MediumInfo("Духовный резерв", "Открывает способность E «Дух-стрела»; +30% макс. Фокуса.", "wis_spirit_reserve"),
            new MediumInfo("Стойкость духа", "+25% сопротивления магии.", "wis_fortitude"),
        },
    };

    private static readonly Dictionary<StatType, FinalInfo> Finals = new()
    {
        [StatType.Endurance] = new FinalInfo(
            "Пожирание живьём",
            "Активная способность (R). Укус-захват цели в радиусе 2.5 м: добивает оглушённых или раненых (ниже 30% HP) врагов и лечит 30 HP; иначе наносит 35 урона и лечит 10 HP. 15 Фокуса, КД 14 с.",
            "devour", "final_end"),
        [StatType.Strength] = new FinalInfo(
            "Удар с шоквейвом",
            "Активная способность (R). Удар по земле: 1.5× урона ближнего боя по площади 4.5 м перед собой, оглушение 1.5 с. 20 Фокуса, КД 10 с.",
            "shockwave", "final_str"),
        [StatType.Agility] = new FinalInfo(
            "Звериный прыжок",
            "Активная способность (R). Прыжок до 8 м к цели или вперёд; при приземлении 1.2× урона по радиусу 3 м и оглушение 1.2 с. 15 Фокуса, КД 10 с. Не делит кулдаун с рывком.",
            "feral_leap", "final_agi"),
        [StatType.Dexterity] = new FinalInfo(
            "Вихрь ударов",
            "Активная способность (R). 6 быстрых ударов за 1.2 с по всем врагам в радиусе 3 м (по 0.45× урона за удар). 20 Фокуса, КД 12 с.",
            "flurry", "final_dex"),
        [StatType.Intellect] = new FinalInfo(
            "Огненная руна",
            "Активная способность (R). Метательная руна: взрыв 45× силу магии по радиусу 4.5 м + горение 5 урона/с на 4 с. 30 Фокуса, КД 14 с.",
            "fire_rune", "final_int"),
        [StatType.Wisdom] = new FinalInfo(
            "Дух-хранитель",
            "Активная способность (R). Призывает духа-волка на 15 с: атакует ближайшего врага (10 урона раз в 1.2 с). 30 Фокуса, КД 20 с.",
            "spirit_guardian", "final_wis"),
    };

    private sealed record IntersectionInfo(string Name, string Description, string EffectId);
    private static readonly IntersectionInfo[] Intersections =
    {
        new("Ярость раненого зверя", "+30% урона при здоровье ниже 50%.", "inter_0"),
        new("Наскок", "+30% урона в течение 2 с после рывка или прыжка.", "inter_1"),
        new("Танец", "Успешное парирование сокращает кулдаун рывка на 50%.", "inter_2"),
        new("Рунный росчерк", "Удары ближнего боя метят цель на 5 с; магия по помеченной цели +20% урона.", "inter_3"),
        new("Шаманское зрение", "Полная информация о враге (выносливость, кулдауны) +10% урона магии.", "inter_4"),
        new("Корни леса", "15% урона магии возвращается здоровьем; реген 1.5 HP/с в бою.", "inter_5"),
    };

    public static IReadOnlyList<TreeNodeDef> All { get; }
    public static IReadOnlyList<string> RayIds { get; }
    public static IReadOnlyList<string> IntersectionIds { get; }
    private static readonly Dictionary<string, TreeNodeDef> ById;
    private static readonly int[] MediumPositions = { 4, 8, 11 };

    static PassiveTreeDefinition()
    {
        var all = new List<TreeNodeDef>();
        var byId = new Dictionary<string, TreeNodeDef>();
        var rayIds = new List<string>();
        var interIds = new List<string>();

        var center = new TreeNodeDef
        {
            Id = CenterId,
            Name = "Древо",
            Description = "Исток силы тролля. Открыто всегда и не тратит очки.",
            Kind = TreeNodeKind.Center,
            Branch = StatType.Endurance,
            Position = 0,
            Radius = 0f,
        };
        all.Add(center);
        byId[center.Id] = center;

        var order = StatInfo.Order;
        for (int i = 0; i < order.Length; i++)
        {
            StatType stat = order[i];
            float angle = -MathF.PI / 2f + i * MathF.PI / 3f;
            string prev = CenterId;

            for (int pos = 1; pos <= RayNodes; pos++)
            {
                string id = $"{stat.ToString().ToLowerInvariant()}_{pos}";
                string name;
                string desc;
                TreeNodeKind kind;
                string effectId = null;
                string abilityId = null;

                if (pos == RayNodes)
                {
                    kind = TreeNodeKind.Final;
                    var f = Finals[stat];
                    name = f.Name;
                    desc = f.Description;
                    effectId = f.EffectId;
                    abilityId = f.AbilityId;
                }
                else if (Array.IndexOf(MediumPositions, pos) is int mi && mi >= 0)
                {
                    kind = TreeNodeKind.Medium;
                    var m = Mediums[stat][mi];
                    name = m.Name;
                    desc = m.Description;
                    effectId = m.EffectId;
                }
                else
                {
                    kind = TreeNodeKind.Small;
                    name = $"+1 {StatInfo.RuName(stat)}";
                    desc = $"+1 к стату «{StatInfo.RuName(stat)}».";
                }

                float radius = 0.17f + (pos - 1) * (0.92f - 0.17f) / (RayNodes - 1);
                var def = new TreeNodeDef
                {
                    Id = id,
                    Name = name,
                    Description = desc,
                    Kind = kind,
                    Branch = stat,
                    RayIndex = i,
                    Position = pos,
                    PrereqId = prev,
                    EffectId = effectId,
                    AbilityId = abilityId,
                    Angle = angle,
                    Radius = radius,
                };
                all.Add(def);
                byId[id] = def;
                rayIds.Add(id);
                prev = id;
            }
        }

        for (int i = 0; i < order.Length; i++)
        {
            StatType a = order[i];
            StatType b = order[(i + 1) % order.Length];
            float angle = -MathF.PI / 2f + i * MathF.PI / 3f + MathF.PI / 6f;
            string prev = null;

            for (int pos = 1; pos <= IntersectionNodes; pos++)
            {
                string id = $"inter_{i}_{pos}";
                TreeNodeKind kind = pos == IntersectionNodes ? TreeNodeKind.IntersectionMedium : TreeNodeKind.IntersectionSmall;
                string name = pos == IntersectionNodes
                    ? Intersections[i].Name
                    : $"+1 {StatInfo.RuName(a)} / {StatInfo.RuName(b)}";
                string desc = pos == IntersectionNodes
                    ? Intersections[i].Description
                    : $"+1 к «{StatInfo.RuName(a)}» и +1 к «{StatInfo.RuName(b)}».";
                float radius = 0.40f + (pos - 1) * 0.16f;

                var def = new TreeNodeDef
                {
                    Id = id,
                    Name = name,
                    Description = desc,
                    Kind = kind,
                    Branch = a,
                    SecondaryBranch = b,
                    RayIndex = -1,
                    IntersectionIndex = i,
                    Position = pos,
                    PrereqId = prev,
                    EffectId = pos == IntersectionNodes ? Intersections[i].EffectId : null,
                    Angle = angle,
                    Radius = radius,
                };
                all.Add(def);
                byId[id] = def;
                interIds.Add(id);
                prev = id;
            }
        }

        All = all;
        ById = byId;
        RayIds = rayIds;
        IntersectionIds = interIds;
    }

    public static bool Exists(string id) => id != null && ById.ContainsKey(id);
    public static TreeNodeDef Get(string id) => ById[id];
    public static StatType? IntersectionStat(int intersectionIndex) =>
        intersectionIndex >= 0 && intersectionIndex < 6 ? StatInfo.Order[intersectionIndex] : null;
    public static StatType? IntersectionSecondaryStat(int intersectionIndex) =>
        intersectionIndex >= 0 && intersectionIndex < 6 ? StatInfo.Order[(intersectionIndex + 1) % 6] : null;
    public static string StatOfRay(int rayIndex) => StatInfo.RuName(StatInfo.Order[rayIndex]);
}

/// <summary>Состояние вложенных очков и правила доступа.</summary>
public sealed class PassiveTreeState
{
    private readonly HashSet<string> _allocated = new();

    public int TotalPoints { get; private set; }
    public IReadOnlyCollection<string> Allocated => _allocated;
    public int Spent => _allocated.Count;
    public int Available => TotalPoints - Spent;

    public void SetTotalPoints(int total) => TotalPoints = Math.Max(0, total);

    /// <summary>Загрузка сохранённого набора нод (лишние и некорректные отбрасываются).</summary>
    public void LoadAllocated(IEnumerable<string> ids)
    {
        _allocated.Clear();
        if (ids == null) return;
        var wanted = new List<string>();
        foreach (string id in ids)
        {
            if (id == null || id == PassiveTreeDefinition.CenterId) continue;
            if (!PassiveTreeDefinition.Exists(id) || wanted.Contains(id)) continue;
            wanted.Add(id);
        }

        // Набор мог сохраниться в произвольном порядке (HashSet), поэтому набираем ноды проходами,
        // пока добавляются те, у кого выполнены предпосылки и условия входа в пересечение.
        var candidate = new HashSet<string>();
        bool progressed = true;
        while (progressed && candidate.Count < TotalPoints)
        {
            progressed = false;
            foreach (string id in wanted)
            {
                if (candidate.Contains(id) || candidate.Count >= TotalPoints) continue;
                var def = PassiveTreeDefinition.Get(id);
                if (def.PrereqId != null && def.PrereqId != PassiveTreeDefinition.CenterId && !candidate.Contains(def.PrereqId))
                    continue;
                if (def.Kind == TreeNodeKind.IntersectionSmall && def.Position == 1)
                {
                    int rayA = def.IntersectionIndex;
                    int rayB = (def.IntersectionIndex + 1) % 6;
                    int a = 0, b = 0;
                    foreach (string other in candidate)
                    {
                        int ray = PassiveTreeDefinition.Get(other).RayIndex;
                        if (ray == rayA) a++;
                        else if (ray == rayB) b++;
                    }
                    if (a < PassiveTreeDefinition.IntersectionGatePoints || b < PassiveTreeDefinition.IntersectionGatePoints)
                        continue;
                }
                candidate.Add(id);
                progressed = true;
            }
        }

        if (IsValid(candidate))
        {
            foreach (string id in candidate) _allocated.Add(id);
        }
    }

    public IReadOnlyCollection<string> Snapshot() => new List<string>(_allocated);

    public bool IsAllocated(string id) => id == PassiveTreeDefinition.CenterId || _allocated.Contains(id);

    public int RayPoints(int rayIndex)
    {
        int count = 0;
        foreach (string id in _allocated)
        {
            if (PassiveTreeDefinition.Get(id).RayIndex == rayIndex) count++;
        }
        return count;
    }

    public bool GateSatisfied(int intersectionIndex)
    {
        return RayPoints(intersectionIndex) >= PassiveTreeDefinition.IntersectionGatePoints
            && RayPoints((intersectionIndex + 1) % 6) >= PassiveTreeDefinition.IntersectionGatePoints;
    }

    /// <summary>Причина, по которой ноду нельзя взять (null — можно).</summary>
    public string GetBlockReason(string id)
    {
        if (!PassiveTreeDefinition.Exists(id)) return "Неизвестная нода";
        if (id == PassiveTreeDefinition.CenterId) return "Центр уже открыт";
        if (_allocated.Contains(id)) return "Уже взято";
        if (Available <= 0) return "Нет свободных очков";

        var def = PassiveTreeDefinition.Get(id);
        if (def.PrereqId != null && !IsAllocated(def.PrereqId))
            return "Сначала возьмите предыдущую ноду";
        if (def.Kind == TreeNodeKind.IntersectionSmall && def.Position == 1 && !GateSatisfied(def.IntersectionIndex))
        {
            string a = StatInfo.RuName(StatInfo.Order[def.IntersectionIndex]);
            string b = StatInfo.RuName(StatInfo.Order[(def.IntersectionIndex + 1) % 6]);
            return $"Нужно по {PassiveTreeDefinition.IntersectionGatePoints} очка в ветках «{a}» и «{b}»";
        }
        return null;
    }

    public bool CanAllocate(string id) => GetBlockReason(id) == null;

    public bool Allocate(string id)
    {
        if (!CanAllocate(id)) return false;
        _allocated.Add(id);
        return true;
    }

    public bool CanDeallocate(string id)
    {
        if (id == PassiveTreeDefinition.CenterId || !_allocated.Contains(id)) return false;
        var test = new HashSet<string>(_allocated);
        test.Remove(id);
        return IsValid(test);
    }

    public bool Deallocate(string id)
    {
        if (!CanDeallocate(id)) return false;
        _allocated.Remove(id);
        return true;
    }

    public int Respec()
    {
        int refunded = _allocated.Count;
        _allocated.Clear();
        return refunded;
    }

    private bool IsValid(HashSet<string> set)
    {
        foreach (string id in set)
        {
            var def = PassiveTreeDefinition.Get(id);
            if (def.PrereqId != null && def.PrereqId != PassiveTreeDefinition.CenterId && !set.Contains(def.PrereqId))
                return false;
            if (def.Kind == TreeNodeKind.IntersectionSmall && def.Position == 1)
            {
                int rayA = def.IntersectionIndex;
                int rayB = (def.IntersectionIndex + 1) % 6;
                int a = 0, b = 0;
                foreach (string other in set)
                {
                    int ray = PassiveTreeDefinition.Get(other).RayIndex;
                    if (ray == rayA) a++;
                    else if (ray == rayB) b++;
                }
                if (a < PassiveTreeDefinition.IntersectionGatePoints || b < PassiveTreeDefinition.IntersectionGatePoints)
                    return false;
            }
        }
        return true;
    }
}

public sealed class TreeBuild
{
    public StatBlock Stats { get; init; }
    public Modifiers Mods { get; init; }
    public HashSet<string> Effects { get; init; }
    public List<string> Abilities { get; init; }
    public DerivedStats Derived { get; init; }
}

public static class PassiveTreeRules
{
    public static TreeBuild Build(PassiveTreeState state)
    {
        var stats = StatBlock.Base();
        var mods = new Modifiers();
        var effects = new HashSet<string>();
        var abilities = new List<string>();

        foreach (string id in state.Allocated)
        {
            var def = PassiveTreeDefinition.Get(id);
            switch (def.Kind)
            {
                case TreeNodeKind.Small:
                    stats[def.Branch]++;
                    break;
                case TreeNodeKind.IntersectionSmall:
                    stats[def.Branch]++;
                    if (def.SecondaryBranch.HasValue) stats[def.SecondaryBranch.Value]++;
                    break;
                case TreeNodeKind.Medium:
                case TreeNodeKind.IntersectionMedium:
                    effects.Add(def.EffectId);
                    ApplyEffect(def.EffectId, mods);
                    break;
                case TreeNodeKind.Final:
                    effects.Add(def.EffectId);
                    if (!string.IsNullOrEmpty(def.AbilityId)) abilities.Add(def.AbilityId);
                    break;
            }
        }

        var derived = DerivedStats.Compute(stats, mods);
        return new TreeBuild
        {
            Stats = stats,
            Mods = mods,
            Effects = effects,
            Abilities = abilities,
            Derived = derived,
        };
    }

    private static void ApplyEffect(string effectId, Modifiers mods)
    {
        switch (effectId)
        {
            case "end_thick_hide": mods.DamageTakenMult *= 0.9; break;
            case "end_second_wind": mods.StaminaRegenMult *= 1.3; break;
            case "end_glutton": mods.HealingMult *= 1.3; break;
            case "str_heavy_paw": mods.StaggerPowerMult *= 1.3; break;
            case "str_crusher": mods.GuardBreakBonus += 0.3; break;
            case "str_rage": mods.LowHpDamageBonus += 0.25; break;
            case "agi_quick_step": mods.MoveSpeedMult *= 1.1; break;
            case "agi_evasion": mods.DodgeCooldownMult *= 0.75; break;
            case "agi_inertia": mods.PostDodgeDamageBonus += 0.3; break;
            case "dex_firm_grip": mods.BlockStaminaMult *= 0.7; break;
            case "dex_precision":
                mods.UnlockParry = true;
                mods.ParryWindowBonus += 0.08;
                break;
            case "dex_deflect": mods.UnlockProjectileBlock = true; break;
            case "int_analysis": mods.UnlockAnalysis = true; break;
            case "int_rune_power":
                mods.UnlockFireBolt = true;
                mods.SpellDamageMult *= 1.2;
                break;
            case "int_barrier":
                mods.FocusMaxFlat += 20;
                mods.MagicResistFlat += 0.10;
                break;
            case "wis_foresight": mods.UnlockTelegraph = true; break;
            case "wis_spirit_reserve":
                mods.UnlockSpiritBolt = true;
                mods.FocusMaxMult *= 1.3;
                break;
            case "wis_fortitude": mods.MagicResistMult *= 1.25; break;
            case "inter_0": mods.IntersectionLowHpDamageBonus += 0.3; break;
            case "inter_1": mods.PostDodgeDamageBonus += 0.3; break;
            case "inter_2": mods.ParryDodgeCdRefund += 0.5; break;
            case "inter_3":
                mods.UnlockSpellMark = true;
                mods.SpellMarkBonus = 0.2;
                break;
            case "inter_4":
                mods.SpellDamageBonusAll += 0.10;
                mods.FullAnalysis = true;
                break;
            case "inter_5":
                mods.SpellLifesteal += 0.15;
                mods.InCombatRegen += 1.5;
                break;
        }
    }
}
