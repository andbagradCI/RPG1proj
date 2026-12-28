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
    /// <summary>Все предпосылки (для обычных нод одна, для финала — три средние ноды ветки).</summary>
    public string[] PrereqAll { get; init; } = Array.Empty<string>();
    public string EffectId { get; init; }
    public string AbilityId { get; init; }
    /// <summary>Нормализованная позиция для UI: x вправо, y вниз, 0 — центр древа.</summary>
    public float X { get; init; }
    public float Y { get; init; }
    public int Cost => 1;
    public string PrimaryPrereq => PrereqAll.Length > 0 ? PrereqAll[0] : null;
}

/// <summary>
/// Дерево пассивок: центр, 6 веток-фигур (по 12 нод: 1 вход, 3 ответвления с малыми нодами
/// и средней нодой в конце каждого, финал в центре ветки) и 6 подветок-пересечений по 3 ноды.
/// </summary>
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
            new MediumInfo("Увёртчивость", "−25% кулдауна рывка.", "agi_evasion"),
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

    // ===== Геометрия веток =====
    // Локальные координаты (u — вдоль оси ветки наружу, v — вбок) для трёх ответвлений.
    // В каждой ветке: вход s0 → три ответвления (A: 3 малые + средняя mA, B: 2 малые + mB, C: 2 малые + mC),
    // затем финал в центре ветки, требующий все три средние ноды. Форма у каждой ветки своя.
    private sealed record BranchShape(
        (float u, float v) S0,
        (float u, float v)[] LaneA, (float u, float v) MA,
        (float u, float v)[] LaneB, (float u, float v) MB,
        (float u, float v)[] LaneC, (float u, float v) MC,
        (float u, float v) Final);

    private static readonly Dictionary<StatType, BranchShape> Shapes = new()
    {
        // Выносливость — «Щит»: широкие плечи и внешний зубец.
        [StatType.Endurance] = new BranchShape(
            (0.16f, 0.00f),
            new[] { (0.27f, -0.11f), (0.44f, -0.21f), (0.57f, -0.285f) }, (0.68f, -0.30f),
            new[] { (0.28f, 0.14f), (0.50f, 0.22f) }, (0.68f, 0.30f),
            new[] { (0.36f, 0.08f), (0.82f, 0.14f) }, (0.97f, 0.00f),
            (0.70f, 0.00f)),

        // Сила — «Коготь»: три когтя, вытянутых наружу, финал укрыт у основания.
        [StatType.Strength] = new BranchShape(
            (0.16f, 0.00f),
            new[] { (0.30f, -0.11f), (0.50f, -0.19f), (0.66f, -0.25f) }, (0.92f, -0.28f),
            new[] { (0.35f, 0.06f), (0.75f, 0.12f) }, (0.99f, 0.00f),
            new[] { (0.33f, 0.18f), (0.56f, 0.27f) }, (0.86f, 0.31f),
            (0.66f, -0.06f)),

        // Ловкость — «Крыло»: асимметричный взмах с оперением справа.
        [StatType.Agility] = new BranchShape(
            (0.16f, 0.00f),
            new[] { (0.27f, -0.11f), (0.44f, -0.19f), (0.60f, -0.245f) }, (0.74f, -0.27f),
            new[] { (0.34f, 0.07f), (0.74f, 0.15f) }, (0.99f, 0.10f),
            new[] { (0.33f, 0.18f), (0.56f, 0.27f) }, (0.76f, 0.32f),
            (0.62f, -0.05f)),

        // Сноровка — «Остриё»: центральное древко со средней нодой и две боковые грани.
        [StatType.Dexterity] = new BranchShape(
            (0.16f, 0.00f),
            new[] { (0.27f, -0.10f), (0.50f, -0.18f), (0.72f, -0.24f) }, (0.93f, -0.25f),
            new[] { (0.27f, 0.11f), (0.50f, 0.20f) }, (0.93f, 0.25f),
            new[] { (0.29f, 0.00f), (0.40f, 0.00f) }, (0.53f, 0.00f),
            (0.72f, 0.00f)),

        // Интеллект — «Кристалл»: внутренние плечи и внешняя вершина, финал смещён к вершине.
        [StatType.Intellect] = new BranchShape(
            (0.16f, 0.00f),
            new[] { (0.25f, -0.10f), (0.37f, -0.16f), (0.48f, -0.22f) }, (0.60f, -0.28f),
            new[] { (0.25f, 0.11f), (0.40f, 0.17f) }, (0.60f, 0.28f),
            new[] { (0.33f, 0.01f), (0.80f, 0.16f) }, (0.98f, 0.00f),
            (0.72f, 0.00f)),

        // Мудрость — «Ветвь»: изогнутые побеги вокруг узла-финала.
        [StatType.Wisdom] = new BranchShape(
            (0.16f, 0.00f),
            new[] { (0.28f, -0.10f), (0.44f, -0.18f), (0.60f, -0.25f) }, (0.84f, -0.28f),
            new[] { (0.30f, 0.13f), (0.46f, 0.23f) }, (0.62f, 0.30f),
            new[] { (0.34f, 0.04f), (0.76f, 0.14f) }, (0.97f, 0.06f),
            (0.66f, -0.02f)),
    };

    public static IReadOnlyList<TreeNodeDef> All { get; }
    public static IReadOnlyList<string> RayIds { get; }
    public static IReadOnlyList<string> IntersectionIds { get; }
    private static readonly Dictionary<string, TreeNodeDef> ById;
    private static readonly float[] RayAngles;
    private static readonly float[] InterAngles;
    private static readonly float[] InterRadii = { 0.90f, 1.01f, 1.12f };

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
            X = 0f,
            Y = 0f,
        };
        all.Add(center);
        byId[center.Id] = center;

        var order = StatInfo.Order;
        RayAngles = new float[order.Length];
        InterAngles = new float[order.Length];

        for (int i = 0; i < order.Length; i++)
        {
            StatType stat = order[i];
            float angle = -MathF.PI / 2f + i * MathF.PI / 3f;
            RayAngles[i] = angle;
            InterAngles[i] = angle + MathF.PI / 6f;
            string prefix = stat.ToString().ToLowerInvariant();
            BranchShape shape = Shapes[stat];
            string prev = CenterId;
            int position = 1;

            TreeNodeDef Make(string suffix, string name, string desc, TreeNodeKind kind, (float u, float v) pos, string[] prereq, string effectId = null, string abilityId = null, StatType? secondary = null)
            {
                float x = MathF.Cos(angle) * pos.u - MathF.Sin(angle) * pos.v;
                float y = MathF.Sin(angle) * pos.u + MathF.Cos(angle) * pos.v;
                var def = new TreeNodeDef
                {
                    Id = prefix + "_" + suffix,
                    Name = name,
                    Description = desc,
                    Kind = kind,
                    Branch = stat,
                    SecondaryBranch = secondary,
                    RayIndex = i,
                    Position = position++,
                    PrereqAll = prereq,
                    EffectId = effectId,
                    AbilityId = abilityId,
                    X = x,
                    Y = y,
                };
                all.Add(def);
                byId[def.Id] = def;
                rayIds.Add(def.Id);
                return def;
            }

            string smallName = $"+1 {StatInfo.RuName(stat)}";
            string smallDesc = $"+1 к стату «{StatInfo.RuName(stat)}».";

            // Вход ветки.
            var s0 = Make("s0", smallName, smallDesc, TreeNodeKind.Small, shape.S0, new[] { CenterId });

            // Ответвление A: 3 малые ноды → средняя mA.
            prev = s0.Id;
            for (int k = 0; k < shape.LaneA.Length; k++)
            {
                var node = Make($"sA{k + 1}", smallName, smallDesc, TreeNodeKind.Small, shape.LaneA[k], new[] { prev });
                prev = node.Id;
            }
            var mA = Make("mA", Mediums[stat][0].Name, Mediums[stat][0].Description, TreeNodeKind.Medium, shape.MA, new[] { prev }, Mediums[stat][0].EffectId);

            // Ответвление B: 2 малые ноды → средняя mB.
            prev = s0.Id;
            for (int k = 0; k < shape.LaneB.Length; k++)
            {
                var node = Make($"sB{k + 1}", smallName, smallDesc, TreeNodeKind.Small, shape.LaneB[k], new[] { prev });
                prev = node.Id;
            }
            var mB = Make("mB", Mediums[stat][1].Name, Mediums[stat][1].Description, TreeNodeKind.Medium, shape.MB, new[] { prev }, Mediums[stat][1].EffectId);

            // Ответвление C: 2 малые ноды → средняя mC.
            prev = s0.Id;
            for (int k = 0; k < shape.LaneC.Length; k++)
            {
                var node = Make($"sC{k + 1}", smallName, smallDesc, TreeNodeKind.Small, shape.LaneC[k], new[] { prev });
                prev = node.Id;
            }
            var mC = Make("mC", Mediums[stat][2].Name, Mediums[stat][2].Description, TreeNodeKind.Medium, shape.MC, new[] { prev }, Mediums[stat][2].EffectId);

            // Финал в центре ветки: требует все три средние ноды.
            var final = Finals[stat];
            Make("final", final.Name, final.Description, TreeNodeKind.Final, shape.Final, new[] { mA.Id, mB.Id, mC.Id }, final.EffectId, final.AbilityId);
        }

        for (int i = 0; i < order.Length; i++)
        {
            StatType a = order[i];
            StatType b = order[(i + 1) % order.Length];
            float angle = InterAngles[i];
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
                float r = InterRadii[pos - 1];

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
                    PrereqAll = prev == null ? Array.Empty<string>() : new[] { prev },
                    EffectId = pos == IntersectionNodes ? Intersections[i].EffectId : null,
                    X = MathF.Cos(angle) * r,
                    Y = MathF.Sin(angle) * r,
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

    public static float RayAngle(int rayIndex) => RayAngles[rayIndex];
    public static float IntersectionAngle(int intersectionIndex) => InterAngles[intersectionIndex];

    /// <summary>Все 12 нод ветки в порядке определения.</summary>
    public static IEnumerable<TreeNodeDef> BranchNodes(StatType stat)
    {
        int ray = Array.IndexOf(StatInfo.Order, stat);
        return All.Where(n => n.RayIndex == ray);
    }

    /// <summary>Нода-якорь для пунктирной линии от пересечения: третий малый узел длинного ответвления (глубина 4 очка).</summary>
    public static string GateAnchorId(int rayIndex) => $"{StatInfo.Order[rayIndex].ToString().ToLowerInvariant()}_sA3";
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

    /// <summary>Загрузка сохранённого набора нод (порядок не важен; лишние и некорректные отбрасываются).</summary>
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

        var candidate = new HashSet<string>();
        bool progressed = true;
        while (progressed && candidate.Count < TotalPoints)
        {
            progressed = false;
            foreach (string id in wanted)
            {
                if (candidate.Contains(id) || candidate.Count >= TotalPoints) continue;
                var def = PassiveTreeDefinition.Get(id);
                if (!PrereqsSatisfied(def, candidate, includeNotAllocatedCenter: true)) continue;
                if (def.Kind == TreeNodeKind.IntersectionSmall && def.Position == 1 && !GateSatisfied(def.IntersectionIndex, candidate))
                    continue;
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
        return GateSatisfied(intersectionIndex, _allocated);
    }

    private static bool GateSatisfied(int intersectionIndex, HashSet<string> set)
    {
        int a = 0, b = 0;
        int rayA = intersectionIndex;
        int rayB = (intersectionIndex + 1) % 6;
        foreach (string id in set)
        {
            int ray = PassiveTreeDefinition.Get(id).RayIndex;
            if (ray == rayA) a++;
            else if (ray == rayB) b++;
        }
        return a >= PassiveTreeDefinition.IntersectionGatePoints && b >= PassiveTreeDefinition.IntersectionGatePoints;
    }

    private static bool PrereqsSatisfied(TreeNodeDef def, HashSet<string> set, bool includeNotAllocatedCenter)
    {
        foreach (string pre in def.PrereqAll)
        {
            if (pre == PassiveTreeDefinition.CenterId && includeNotAllocatedCenter) continue;
            if (!set.Contains(pre)) return false;
        }
        return true;
    }

    /// <summary>Причина, по которой ноду нельзя взять (null — можно).</summary>
    public string GetBlockReason(string id)
    {
        if (!PassiveTreeDefinition.Exists(id)) return "Неизвестная нода";
        if (id == PassiveTreeDefinition.CenterId) return "Центр уже открыт";
        if (_allocated.Contains(id)) return "Уже взято";
        if (Available <= 0) return "Нет свободных очков";

        var def = PassiveTreeDefinition.Get(id);
        if (def.Kind == TreeNodeKind.IntersectionSmall && def.Position == 1 && !GateSatisfied(def.IntersectionIndex))
        {
            string a = StatInfo.RuName(StatInfo.Order[def.IntersectionIndex]);
            string b = StatInfo.RuName(StatInfo.Order[(def.IntersectionIndex + 1) % 6]);
            return $"Нужно по {PassiveTreeDefinition.IntersectionGatePoints} очка в ветках «{a}» и «{b}»";
        }
        if (def.Kind == TreeNodeKind.Final)
        {
            int missing = def.PrereqAll.Count(p => !_allocated.Contains(p));
            if (missing > 0) return $"Нужны все средние ноды ветки (осталось {missing})";
            return null;
        }
        if (!PrereqsSatisfied(def, _allocated, includeNotAllocatedCenter: true))
            return "Сначала возьмите предыдущую ноду";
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

    private static bool IsValid(HashSet<string> set)
    {
        if (set.Count > 0 && set.Count > PassiveTreeDefinition.MaxPoints * 4) return false; // защита от абсурдных наборов
        foreach (string id in set)
        {
            if (!PassiveTreeDefinition.Exists(id) || id == PassiveTreeDefinition.CenterId) return false;
            var def = PassiveTreeDefinition.Get(id);
            if (!PrereqsSatisfied(def, set, includeNotAllocatedCenter: true)) return false;
            if (def.Kind == TreeNodeKind.IntersectionSmall && def.Position == 1 && !GateSatisfied(def.IntersectionIndex, set))
                return false;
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
