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
    GrandFinal,
    IntersectionFinal,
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
/// Дерево пассивок: центр, 6 веток-фигур (по 25 нод: 1 вход, 3 ответвления с малыми нодами
/// и средней нодой в конце каждого, финал в центре ветки, два крыла мастерства по 6 нод
/// и великий финал) и 6 подветок-пересечений по 6 нод.
/// </summary>
public static class PassiveTreeDefinition
{
    public const string CenterId = "center";
    public const int RayNodes = 25;
    public const int IntersectionNodes = 6;
    public const int IntersectionGatePoints = 4;
    public const int MaxPoints = 19;

    /// <summary>Масштаб раскладки дерева: увеличивает расстояния между нодами, не меняя их форму и связи.</summary>
    private const float LayoutScale = 1.15f;

    private sealed record MediumInfo(string Name, string Description, string EffectId);
    private sealed record FinalInfo(string Name, string Description, string AbilityId, string EffectId);
    private sealed record WingInfo(MediumInfo[] Left, MediumInfo[] Right, string GrandName, string GrandDescription, string GrandEffectId);
    private sealed record IntersectionExtensionInfo(string MediumName, string MediumDescription, string MediumEffectId, string FinalName, string FinalDescription, string FinalEffectId);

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

    private static readonly Dictionary<StatType, WingInfo> Wings = new()
    {
        [StatType.Endurance] = new WingInfo(
            new[]
            {
                new MediumInfo("Живучесть", "Макс. здоровье +10%.", "end_w1m1"),
                new MediumInfo("Регенерация", "Регенерация здоровья +1.5/с.", "end_w1m2"),
            },
            new[]
            {
                new MediumInfo("Запас сил", "Макс. выносливость +20%.", "end_w2m1"),
                new MediumInfo("Толстокожесть", "Получаемый урон −10%.", "end_w2m2"),
            },
            "Вечный голод",
            "Усиливает „Пожирание живьём“: добивает цель при HP ниже 50%, лечит 50 HP; обычный укус — 60 урона и +15 HP; КД 10 с.",
            "grand_end"),

        [StatType.Strength] = new WingInfo(
            new[]
            {
                new MediumInfo("Тяжёлый замах", "Урон ближнего боя +12%.", "str_w1m1"),
                new MediumInfo("Кровопийца", "8% урона ближнего боя возвращается здоровьем.", "str_w1m2"),
            },
            new[]
            {
                new MediumInfo("Костолом", "Оглушение от ваших ударов +30%.", "str_w2m1"),
                new MediumInfo("Упоение боем", "Убийство врага лечит 12 HP.", "str_w2m2"),
            },
            "Сотрясение земли",
            "Усиливает „Удар с шоквейвом“: радиус 6 м, 2.0× урона, КД 8 с.",
            "grand_str"),

        [StatType.Agility] = new WingInfo(
            new[]
            {
                new MediumInfo("Быстроногость", "Скорость перемещения +8%.", "agi_w1m1"),
                new MediumInfo("Скольжение", "Кулдаун рывка −20%.", "agi_w1m2"),
            },
            new[]
            {
                new MediumInfo("Лёгкая поступь", "Стоимость рывка −40%.", "agi_w2m1"),
                new MediumInfo("Ветер в спину", "Скорость атаки +8%.", "agi_w2m2"),
            },
            "Полёт хищника",
            "Усиливает „Звериный прыжок“: дальность 11 м, радиус 4 м, 1.6× урона; убийство при приземлении сбрасывает кулдаун.",
            "grand_agi"),

        [StatType.Dexterity] = new WingInfo(
            new[]
            {
                new MediumInfo("Мастерство клинка", "Скорость атаки +10%.", "dex_w1m1"),
                new MediumInfo("Экономия сил", "Атаки стоят на 25% меньше выносливости.", "dex_w1m2"),
            },
            new[]
            {
                new MediumInfo("Хлёсткие удары", "Урон ближнего боя +10%.", "dex_w2m1"),
                new MediumInfo("Жажда крови", "Убийство врага восстанавливает 15 выносливости.", "dex_w2m2"),
            },
            "Буря клинков",
            "Усиливает „Вихрь ударов“: 8 тиков по 0.5× урона, радиус 3.8 м, КД 10 с.",
            "grand_dex"),

        [StatType.Intellect] = new WingInfo(
            new[]
            {
                new MediumInfo("Пронзающий разум", "Урон магии +15%.", "int_w1m1"),
                new MediumInfo("Поток маны", "Регенерация Фокуса +30%.", "int_w1m2"),
            },
            new[]
            {
                new MediumInfo("Быстрые чары", "Кулдауны способностей −12%.", "int_w2m1"),
                new MediumInfo("Магический резерв", "Макс. Фокус +15%.", "int_w2m2"),
            },
            "Пекло",
            "Усиливает „Огненную руну“: радиус 6 м, 65× силу магии, горение 10 урона/с (4 с), КД 12 с.",
            "grand_int"),

        [StatType.Wisdom] = new WingInfo(
            new[]
            {
                new MediumInfo("Внутренний источник", "Регенерация Фокуса +25%.", "wis_w1m1"),
                new MediumInfo("Стойкость", "Сопротивление магии +8%.", "wis_w1m2"),
            },
            new[]
            {
                new MediumInfo("Предвидение", "Макс. Фокус +15%.", "wis_w2m1"),
                new MediumInfo("Связь с духами", "Урон и сила духа-хранителя +30%.", "wis_w2m2"),
            },
            "Совет духов",
            "Усиливает „Дух-хранителя“: 2 духа-волка, 16 урона, длительность 25 с, КД 16 с.",
            "grand_wis"),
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

    private static readonly IntersectionExtensionInfo[] IntersectionExtensions =
    {
        new("Несгибаемый", "Получаемый урон −8%.", "inter0_m2",
            "Живая скала", "Макс. здоровье +15%, оглушение от ваших ударов +20%.", "inter0_f2"),
        new("Натиск", "Скорость перемещения +6%.", "inter1_m2",
            "Вихрь стали", "Урон ближнего боя +15%, скорость атаки +6%.", "inter1_f2"),
        new("Реакция", "Кулдаун рывка −15%.", "inter2_m2",
            "Неуловимость", "Кулдауны способностей −10%, стоимость рывка −30%.", "inter2_f2"),
        new("Рунная ковка", "Урон магии +10%.", "inter3_m2",
            "Клинок и руна", "Урон ближнего боя +10%, урон магии +15%.", "inter3_f2"),
        new("Глубокий резерв", "Макс. Фокус +15%.", "inter4_m2",
            "Единство духа", "Урон магии +20%, регенерация Фокуса +25%.", "inter4_f2"),
        new("Живой корень", "Регенерация здоровья +1.5/с.", "inter5_m2",
            "Древо жизни", "Макс. здоровье +12%, всё лечение +25%.", "inter5_f2"),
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
    private static readonly float[] InterRadii =
    {
        0.90f * LayoutScale, 1.02f * LayoutScale, 1.14f * LayoutScale,
        1.28f * LayoutScale, 1.42f * LayoutScale, 1.60f * LayoutScale,
    };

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
                float x = (MathF.Cos(angle) * pos.u - MathF.Sin(angle) * pos.v) * LayoutScale;
                float y = (MathF.Sin(angle) * pos.u + MathF.Cos(angle) * pos.v) * LayoutScale;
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
            var finalNode = Make("final", final.Name, final.Description, TreeNodeKind.Final, shape.Final, new[] { mA.Id, mB.Id, mC.Id }, final.EffectId, final.AbilityId);

            // Крылья мастерства: по 6 нод слева и справа от финала.
            WingInfo wing = Wings[stat];
            (float du, float dv)[] leftOffsets =
            {
                (0.14f, -0.13f), (0.25f, -0.22f), (0.36f, -0.28f),
                (0.47f, -0.32f), (0.59f, -0.33f), (0.70f, -0.29f),
            };
            (float du, float dv)[] rightOffsets =
            {
                (0.14f, 0.13f), (0.25f, 0.22f), (0.36f, 0.28f),
                (0.47f, 0.32f), (0.59f, 0.33f), (0.70f, 0.29f),
            };
            var finalPos = shape.Final;
            string leftM2Id = null;
            string rightM2Id = null;
            for (int side = 0; side < 2; side++)
            {
                string letter = side == 0 ? "L" : "R";
                var offsets = side == 0 ? leftOffsets : rightOffsets;
                var infos = side == 0 ? wing.Left : wing.Right;
                string wingPrev = finalNode.Id;

                (float u, float v) WingPos(int idx) => (finalPos.u + offsets[idx].du, finalPos.v + offsets[idx].dv);

                for (int k = 1; k <= 3; k++)
                {
                    var node = Make($"w{letter}{k}", smallName, smallDesc, TreeNodeKind.Small, WingPos(k - 1), new[] { wingPrev });
                    wingPrev = node.Id;
                }
                var wm1 = Make($"w{letter}m1", infos[0].Name, infos[0].Description, TreeNodeKind.Medium, WingPos(3), new[] { wingPrev }, infos[0].EffectId);
                wingPrev = wm1.Id;
                var w4 = Make($"w{letter}4", smallName, smallDesc, TreeNodeKind.Small, WingPos(4), new[] { wingPrev });
                wingPrev = w4.Id;
                var wm2 = Make($"w{letter}m2", infos[1].Name, infos[1].Description, TreeNodeKind.Medium, WingPos(5), new[] { wingPrev }, infos[1].EffectId);
                if (side == 0) leftM2Id = wm2.Id;
                else rightM2Id = wm2.Id;
            }

            // Великий финал: требует обе средние ноды крыльев.
            Make("grand", wing.GrandName, wing.GrandDescription, TreeNodeKind.GrandFinal,
                (finalPos.u + 0.74f, finalPos.v), new[] { leftM2Id, rightM2Id }, wing.GrandEffectId);
        }

        for (int i = 0; i < order.Length; i++)
        {
            StatType a = order[i];
            StatType b = order[(i + 1) % order.Length];
            float angle = InterAngles[i];
            string prev = null;
            IntersectionExtensionInfo ext = IntersectionExtensions[i];
            string smallName = $"+1 {StatInfo.RuName(a)} / {StatInfo.RuName(b)}";
            string smallDesc = $"+1 к «{StatInfo.RuName(a)}» и +1 к «{StatInfo.RuName(b)}».";

            for (int pos = 1; pos <= IntersectionNodes; pos++)
            {
                string id = $"inter_{i}_{pos}";
                TreeNodeKind kind;
                string name;
                string desc;
                string effectId = null;
                switch (pos)
                {
                    case 1:
                    case 2:
                    case 4:
                        kind = TreeNodeKind.IntersectionSmall;
                        name = smallName;
                        desc = smallDesc;
                        break;
                    case 3:
                        kind = TreeNodeKind.IntersectionMedium;
                        name = Intersections[i].Name;
                        desc = Intersections[i].Description;
                        effectId = Intersections[i].EffectId;
                        break;
                    case 5:
                        kind = TreeNodeKind.IntersectionMedium;
                        name = ext.MediumName;
                        desc = ext.MediumDescription;
                        effectId = ext.MediumEffectId;
                        break;
                    default:
                        kind = TreeNodeKind.IntersectionFinal;
                        name = ext.FinalName;
                        desc = ext.FinalDescription;
                        effectId = ext.FinalEffectId;
                        break;
                }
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
                    EffectId = effectId,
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

    /// <summary>Все 25 нод ветки в порядке определения.</summary>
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
                case TreeNodeKind.GrandFinal:
                case TreeNodeKind.IntersectionFinal:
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

            // Крылья мастерства: Выносливость.
            case "end_w1m1": mods.MaxHealthMult *= 1.10; break;
            case "end_w1m2": mods.HealthRegen += 1.5; break;
            case "end_w2m1": mods.MaxStaminaMult *= 1.20; break;
            case "end_w2m2": mods.DamageTakenMult *= 0.9; break;

            // Крылья мастерства: Сила.
            case "str_w1m1": mods.MeleeDamageMult *= 1.12; break;
            case "str_w1m2": mods.LifeStealMelee += 0.08; break;
            case "str_w2m1": mods.StaggerPowerMult *= 1.3; break;
            case "str_w2m2": mods.KillHeal += 12; break;

            // Крылья мастерства: Ловкость.
            case "agi_w1m1": mods.MoveSpeedMult *= 1.08; break;
            case "agi_w1m2": mods.DodgeCooldownMult *= 0.8; break;
            case "agi_w2m1": mods.DodgeStaminaMult *= 0.6; break;
            case "agi_w2m2": mods.AttackSpeedMult *= 1.08; break;

            // Крылья мастерства: Сноровка.
            case "dex_w1m1": mods.AttackSpeedMult *= 1.1; break;
            case "dex_w1m2": mods.AttackStaminaMult *= 0.75; break;
            case "dex_w2m1": mods.MeleeDamageMult *= 1.1; break;
            case "dex_w2m2": mods.KillStamina += 15; break;

            // Крылья мастерства: Интеллект.
            case "int_w1m1": mods.SpellDamageMult *= 1.15; break;
            case "int_w1m2": mods.FocusRegenMult *= 1.3; break;
            case "int_w2m1": mods.CooldownMult *= 0.88; break;
            case "int_w2m2": mods.FocusMaxMult *= 1.15; break;

            // Крылья мастерства: Мудрость.
            case "wis_w1m1": mods.FocusRegenMult *= 1.25; break;
            case "wis_w1m2": mods.MagicResistFlat += 0.08; break;
            case "wis_w2m1": mods.FocusMaxMult *= 1.15; break;
            case "wis_w2m2": mods.PetDamageMult *= 1.3; break;

            // Великие финалы веток.
            case "grand_end": mods.DevourUpgrade = true; break;
            case "grand_str": mods.ShockwaveUpgrade = true; break;
            case "grand_agi": mods.FeralLeapUpgrade = true; break;
            case "grand_dex": mods.FlurryUpgrade = true; break;
            case "grand_int": mods.FireRuneUpgrade = true; break;
            case "grand_wis": mods.SpiritGuardianUpgrade = true; break;

            // Расширения пересечений.
            case "inter0_m2": mods.DamageTakenMult *= 0.92; break;
            case "inter0_f2":
                mods.MaxHealthMult *= 1.15;
                mods.StaggerPowerMult *= 1.2;
                break;
            case "inter1_m2": mods.MoveSpeedMult *= 1.06; break;
            case "inter1_f2":
                mods.MeleeDamageMult *= 1.15;
                mods.AttackSpeedMult *= 1.06;
                break;
            case "inter2_m2": mods.DodgeCooldownMult *= 0.85; break;
            case "inter2_f2":
                mods.CooldownMult *= 0.9;
                mods.DodgeStaminaMult *= 0.7;
                break;
            case "inter3_m2": mods.SpellDamageMult *= 1.1; break;
            case "inter3_f2":
                mods.MeleeDamageMult *= 1.1;
                mods.SpellDamageMult *= 1.15;
                break;
            case "inter4_m2": mods.FocusMaxMult *= 1.15; break;
            case "inter4_f2":
                mods.SpellDamageMult *= 1.2;
                mods.FocusRegenMult *= 1.25;
                break;
            case "inter5_m2": mods.HealthRegen += 1.5; break;
            case "inter5_f2":
                mods.MaxHealthMult *= 1.12;
                mods.HealingMult *= 1.25;
                break;
        }
    }
}
