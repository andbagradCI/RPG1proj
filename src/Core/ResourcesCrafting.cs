using System;
using System.Collections.Generic;
using System.Linq;

namespace Rpg1.Core;

// ===== Слоты экипировки =====

public enum EquipmentSlot
{
    Weapon = 0,
    Helmet = 1,
    Chest = 2,
    Bracers = 3,
    Greaves = 4,
    Cloak = 5,
}

public static class EquipmentSlots
{
    public const int Count = 6;

    public static readonly EquipmentSlot[] All =
    {
        EquipmentSlot.Weapon,
        EquipmentSlot.Helmet,
        EquipmentSlot.Chest,
        EquipmentSlot.Bracers,
        EquipmentSlot.Greaves,
        EquipmentSlot.Cloak,
    };

    /// <summary>Название слота для интерфейса («Оружие», «Шлем», ...).</summary>
    public static string NameRu(EquipmentSlot slot) => slot switch
    {
        EquipmentSlot.Weapon => "Оружие",
        EquipmentSlot.Helmet => "Шлем",
        EquipmentSlot.Chest => "Нагрудник",
        EquipmentSlot.Bracers => "Наручи",
        EquipmentSlot.Greaves => "Поножи",
        EquipmentSlot.Cloak => "Плащ",
        _ => slot.ToString(),
    };

    /// <summary>Существительное для названия предмета («Тесак», «Шлем», ...).</summary>
    public static string NounRu(EquipmentSlot slot) => slot switch
    {
        EquipmentSlot.Weapon => "Тесак",
        EquipmentSlot.Helmet => "Шлем",
        EquipmentSlot.Chest => "Нагрудник",
        EquipmentSlot.Bracers => "Наручи",
        EquipmentSlot.Greaves => "Поножи",
        EquipmentSlot.Cloak => "Плащ",
        _ => slot.ToString(),
    };

    /// <summary>Множественное число (для согласования прилагательного-префикса).</summary>
    public static bool IsPlural(EquipmentSlot slot)
    {
        return slot is EquipmentSlot.Bracers or EquipmentSlot.Greaves;
    }
}

// ===== Определения ресурсов и предметов =====

/// <summary>Обычный ресурс лагеря региона.</summary>
public sealed class ResourceDef
{
    public string Id { get; init; }
    public string NameRu { get; init; }
    public string ColorHex { get; init; }
    /// <summary>Id лагеря (ForestLayout camp id / слот лагеря региона), к которому привязан ресурс.</summary>
    public string CampId { get; init; }
    public string CampNameRu { get; init; }
    /// <summary>Индекс 0..4 в CampResources (совпадает с порядком лагерей региона).</summary>
    public int CampSlotIndex { get; init; }
}

/// <summary>Редкий ресурс архетипа капитана: из него куются вещи этого архетипа.</summary>
public sealed class RareResourceDef
{
    public string Id { get; init; }
    public CaptainArchetype Archetype { get; init; }
    public string NameRu { get; init; }
    public string ColorHex { get; init; }
    public string PrefixM { get; init; }
    public string PrefixPl { get; init; }
    public StatType ChestStat { get; init; }
    public string ChestStatRu => StatInfo.RuName(ChestStat);
    /// <summary>Длина 6, индекс = (int)EquipmentSlot.</summary>
    public EquipmentEffect[] Effects { get; init; }
}

/// <summary>Эффект редкой вещи для конкретного слота.</summary>
public sealed class EquipmentEffect
{
    public EquipmentSlot Slot { get; init; }
    public string TextRu { get; init; }
    public string NameRu { get; init; }
}

/// <summary>Рецепт крафта вещи слота.</summary>
public sealed class RecipeDef
{
    public EquipmentSlot Slot { get; init; }
    /// <summary>Длина 5: количество CampResources[i].</summary>
    public int[] Cost { get; init; }
    public string BaseBonusRu { get; init; }
}

// ===== Данные крафта =====

public static class CraftingDefs
{
    public const int RareCount = 5;

    // EffectTable[slot][arch] — эффект редкой вещи для слота и архетипа.
    private static readonly EquipmentEffect[][] EffectTable = BuildEffectTable();

    public static readonly RecipeDef[] Recipes = BuildRecipes();

    // --- Лес: обычные ресурсы лагерей (порядок = ForestLayout.Camps) ---
    public static readonly ResourceDef[] ForestCampResources =
    {
        new() { Id = "forest_wood", NameRu = "Дерево", ColorHex = "#a9744f", CampId = "lumberjacks", CampNameRu = "Лагерь дровосеков", CampSlotIndex = 0 },
        new() { Id = "forest_hides", NameRu = "Шкуры", ColorHex = "#b08968", CampId = "shield_picket", CampNameRu = "Пикет латников", CampSlotIndex = 1 },
        new() { Id = "forest_meat", NameRu = "Мясо", ColorHex = "#b5533f", CampId = "archer_post", CampNameRu = "Лучный пост", CampSlotIndex = 2 },
        new() { Id = "forest_fish", NameRu = "Рыба", ColorHex = "#6f9fc9", CampId = "net_ambush", CampNameRu = "Сеточная засада", CampSlotIndex = 3 },
        new() { Id = "forest_resin", NameRu = "Смола", ColorHex = "#d9a441", CampId = "palisade", CampNameRu = "Частокол", CampSlotIndex = 4 },
    };

    // --- Лес: редкие ресурсы (индекс = архетип) ---
    public static readonly RareResourceDef[] ForestRareResources =
    {
        MakeRare("forest_steel", CaptainArchetype.Knight, "Рыцарская сталь", "#8fa2bf", "Стальной", "Стальные", StatType.Strength),
        MakeRare("forest_blade", CaptainArchetype.Duelist, "Осколок клинка", "#e3b341", "Клинковый", "Клинковые", StatType.Agility),
        MakeRare("forest_fang", CaptainArchetype.Ranger, "Клык хищника", "#7fae5f", "Клыкастый", "Клыкастые", StatType.Dexterity),
        MakeRare("forest_rune", CaptainArchetype.Mage, "Осколок руны", "#9a7ad9", "Рунный", "Рунные", StatType.Intellect),
        MakeRare("forest_seal", CaptainArchetype.Priest, "Святая печать", "#f0e0a8", "Освящённый", "Освящённые", StatType.Wisdom),
    };

    // --- Болота: обычные ресурсы ---
    public static readonly ResourceDef[] SwampCampResources =
    {
        new() { Id = "swamp_moss", NameRu = "Мох", ColorHex = "#6f8f5a", CampId = "swamp_stilts", CampNameRu = "Деревня на сваях", CampSlotIndex = 0 },
        new() { Id = "swamp_peat", NameRu = "Торф", ColorHex = "#5a4636", CampId = "swamp_dam", CampNameRu = "Дамба", CampSlotIndex = 1 },
        new() { Id = "swamp_leech", NameRu = "Пиявки", ColorHex = "#7a3f4a", CampId = "swamp_chapel", CampNameRu = "Затонувшая часовня", CampSlotIndex = 2 },
        new() { Id = "swamp_herb", NameRu = "Болотные травы", ColorHex = "#8fbf6f", CampId = "swamp_camp", CampNameRu = "Лагерь собирателей", CampSlotIndex = 3 },
        new() { Id = "swamp_amber", NameRu = "Болотный янтарь", ColorHex = "#c98f3a", CampId = "swamp_crossing", CampNameRu = "Переправа", CampSlotIndex = 4 },
    };

    // --- Болота: редкие ресурсы ---
    public static readonly RareResourceDef[] SwampRareResources =
    {
        MakeRare("swamp_iron", CaptainArchetype.Knight, "Болотное железо", "#7b6a58", "Топяной", "Топяные", StatType.Endurance),
        MakeRare("swamp_sting", CaptainArchetype.Duelist, "Жало болотника", "#a8c24f", "Жалящий", "Жалящие", StatType.Agility),
        MakeRare("swamp_scale", CaptainArchetype.Ranger, "Чешуя гада", "#4f7f6f", "Чешуйчатый", "Чешуйчатые", StatType.Dexterity),
        MakeRare("swamp_lotus", CaptainArchetype.Mage, "Болотный лотос", "#c26fc9", "Лотосный", "Лотосные", StatType.Intellect),
        MakeRare("swamp_wick", CaptainArchetype.Priest, "Блуждающий огонёк", "#e6e08a", "Блуждающий", "Блуждающие", StatType.Wisdom),
    };

    // --- Нагорья: обычные ресурсы ---
    public static readonly ResourceDef[] HighlandsCampResources =
    {
        new() { Id = "high_pine", NameRu = "Горная сосна", ColorHex = "#5f8f6a", CampId = "high_watch", CampNameRu = "Верхний дозор", CampSlotIndex = 0 },
        new() { Id = "high_stone", NameRu = "Камень", ColorHex = "#9a9da3", CampId = "high_gate", CampNameRu = "Горные ворота", CampSlotIndex = 1 },
        new() { Id = "high_ore", NameRu = "Руда", ColorHex = "#b07a4f", CampId = "high_mine", CampNameRu = "Рудник", CampSlotIndex = 2 },
        new() { Id = "high_wool", NameRu = "Горная шерсть", ColorHex = "#d8cfc0", CampId = "high_monastery", CampNameRu = "Скит", CampSlotIndex = 3 },
        new() { Id = "high_crystal", NameRu = "Горный хрусталь", ColorHex = "#9fd0e0", CampId = "high_pass", CampNameRu = "Перевал", CampSlotIndex = 4 },
    };

    // --- Нагорья: редкие ресурсы ---
    public static readonly RareResourceDef[] HighlandsRareResources =
    {
        MakeRare("high_granite", CaptainArchetype.Knight, "Гранитная броня", "#8d949c", "Гранитный", "Гранитные", StatType.Endurance),
        MakeRare("high_feather", CaptainArchetype.Duelist, "Перо ястреба", "#d6b46a", "Ястребиный", "Ястребиные", StatType.Agility),
        MakeRare("high_horn", CaptainArchetype.Ranger, "Рог козерога", "#b59c7a", "Рогатый", "Рогатые", StatType.Dexterity),
        MakeRare("high_storm", CaptainArchetype.Mage, "Осколок бури", "#7f9fe0", "Грозовой", "Грозовые", StatType.Intellect),
        MakeRare("high_relic", CaptainArchetype.Priest, "Реликварий скита", "#e8d9a0", "Скитский", "Скитские", StatType.Wisdom),
    };

    // --- Подземелья: обычные ресурсы ---
    public static readonly ResourceDef[] UndergroundCampResources =
    {
        new() { Id = "under_timber", NameRu = "Крепёжный лес", ColorHex = "#7a5a3a", CampId = "under_adit", CampNameRu = "Старая штольня", CampSlotIndex = 0 },
        new() { Id = "under_coal", NameRu = "Уголь", ColorHex = "#3f3f46", CampId = "under_barracks", CampNameRu = "Казармы", CampSlotIndex = 1 },
        new() { Id = "under_slag", NameRu = "Шлак", ColorHex = "#7a5f6a", CampId = "under_forge", CampNameRu = "Кузня", CampSlotIndex = 2 },
        new() { Id = "under_bone", NameRu = "Кости", ColorHex = "#c8bfa8", CampId = "under_crypt", CampNameRu = "Крипта", CampSlotIndex = 3 },
        new() { Id = "under_gloom", NameRu = "Мрак", ColorHex = "#4a4f7a", CampId = "under_bridge", CampNameRu = "Подземный мост", CampSlotIndex = 4 },
    };

    // --- Подземелья: редкие ресурсы ---
    public static readonly RareResourceDef[] UndergroundRareResources =
    {
        MakeRare("under_basalt", CaptainArchetype.Knight, "Подземный базальт", "#5d6470", "Базальтовый", "Базальтовые", StatType.Endurance),
        MakeRare("under_edge", CaptainArchetype.Duelist, "Тёмная кромка", "#8f6fd9", "Тёмный", "Тёмные", StatType.Agility),
        MakeRare("under_eye", CaptainArchetype.Ranger, "Глаз глубин", "#5fbf9f", "Глубинный", "Глубинные", StatType.Dexterity),
        MakeRare("under_spark", CaptainArchetype.Mage, "Искра бездны", "#d96f4a", "Бездонный", "Бездонные", StatType.Intellect),
        MakeRare("under_ash", CaptainArchetype.Priest, "Прах святых", "#c9c0b0", "Погребальный", "Погребальные", StatType.Wisdom),
    };

    public static RecipeDef Recipe(EquipmentSlot slot)
    {
        int idx = (int)slot;
        if (idx < 0 || idx >= Recipes.Length) return null;
        return Recipes[idx];
    }

    public static readonly int[] SetBonusThresholds = { 2, 4, 6 };

    private static readonly SetBonusDef[] SetBonusDefs =
    {
        // Рыцарь (Рыцарская сталь) — стойкость, ответ, таран.
        new() { Archetype = CaptainArchetype.Knight, Pieces = 2, NameRu = "Ответный удар", DescriptionRu = "Успешный блок или парирование усиливает следующую атаку ближнего боя в течение 3 с: +60% урона." },
        new() { Archetype = CaptainArchetype.Knight, Pieces = 4, NameRu = "Несокрушимый", DescriptionRu = "Раз в 45 с смертельный удар оставляет тролля с 25% здоровья и даёт 2 с неуязвимости." },
        new() { Archetype = CaptainArchetype.Knight, Pieces = 6, NameRu = "Живой таран", DescriptionRu = "Рывок сквозь врагов наносит им урон (100% урона ближнего боя) и оглушает на 0.8 с." },
        // Дуэлянт (Осколок клинка) — серии, рипост, вихрь.
        new() { Archetype = CaptainArchetype.Duelist, Pieces = 2, NameRu = "Серия", DescriptionRu = "Каждый третий подряд успешный удар ближнего боя наносит +60% урона и возвращает 8 выносливости." },
        new() { Archetype = CaptainArchetype.Duelist, Pieces = 4, NameRu = "Рипост", DescriptionRu = "После идеального парирования следующая атака в течение 3 с наносит двойной урон и не тратит выносливость." },
        new() { Archetype = CaptainArchetype.Duelist, Pieces = 6, NameRu = "Вихрь", DescriptionRu = "После рывка следующая атака бьёт по кругу (радиус 3 м, все направления)." },
        // Егерь (Клык хищника) — кровь, азарт, свора.
        new() { Archetype = CaptainArchetype.Ranger, Pieces = 2, NameRu = "Кровопускание", DescriptionRu = "Удары ближнего боя вызывают кровотечение: 6 урона/с в течение 4 с." },
        new() { Archetype = CaptainArchetype.Ranger, Pieces = 4, NameRu = "Азарт охоты", DescriptionRu = "Убийство врага на 4 с даёт +25% скорости перемещения и +20% скорости атаки." },
        new() { Archetype = CaptainArchetype.Ranger, Pieces = 6, NameRu = "Свора", DescriptionRu = "С троллём постоянно охотится дух-волк (10 урона, сам находит врагов рядом)." },
        // Магистр (Осколок руны) — заряд, эхо, щит.
        new() { Archetype = CaptainArchetype.Mage, Pieces = 2, NameRu = "Рунный заряд", DescriptionRu = "После применения способности следующая атака ближнего боя в течение 4 с наносит дополнительный магический урон (60% урона атаки) врагам в радиусе 2.5 м." },
        new() { Archetype = CaptainArchetype.Mage, Pieces = 4, NameRu = "Эхо рун", DescriptionRu = "Каждая вторая способность не уходит на кулдаун." },
        new() { Archetype = CaptainArchetype.Mage, Pieces = 6, NameRu = "Рунный щит", DescriptionRu = "50% получаемого урона списывается из Фокуса, пока он есть (1 Фокус за 1 урон)." },
        // Жрец (Святая печать) — надежда, кара, святая земля.
        new() { Archetype = CaptainArchetype.Priest, Pieces = 2, NameRu = "Свет надежды", DescriptionRu = "При падении здоровья ниже 40% раз в 25 с тролль исцеляется на 20% макс. здоровья." },
        new() { Archetype = CaptainArchetype.Priest, Pieces = 4, NameRu = "Кара", DescriptionRu = "Убийство врага лечит на 15 HP и вызывает вспышку света: 25× сила магии урона врагам в радиусе 4 м." },
        new() { Archetype = CaptainArchetype.Priest, Pieces = 6, NameRu = "Святая земля", DescriptionRu = "Если тролль стоит на месте 1.5 с, вокруг него светится святая земля: +2% макс. HP/с и −10% получаемого урона." },
    };

    public static IReadOnlyList<SetBonusDef> SetBonuses => SetBonusDefs;

    public static SetBonusDef SetBonus(CaptainArchetype arch, int pieces) => SetBonusDefs.FirstOrDefault(b => b.Archetype == arch && b.Pieces == pieces);

    public static EquipmentEffect Effect(EquipmentSlot slot, CaptainArchetype arch)
    {
        int s = (int)slot;
        int a = (int)arch;
        if (s < 0 || s >= EffectTable.Length) return null;
        EquipmentEffect[] row = EffectTable[s];
        if (a < 0 || a >= row.Length) return null;
        return row[a];
    }

    /// <summary>Название предмета: «Стальной тесак», «Рунные наручи» (мн. число для наручей и поножей).</summary>
    public static string ItemName(CaptainArchetype arch, EquipmentSlot slot, NemesisRegionDef region)
    {
        RareResourceDef rare = RareForArchetype(region, arch);
        string prefix;
        if (rare == null) prefix = "Редкий";
        else prefix = EquipmentSlots.IsPlural(slot) ? rare.PrefixPl : rare.PrefixM;
        string noun = EquipmentSlots.NounRu(slot);
        if (noun.Length > 0) noun = char.ToLowerInvariant(noun[0]) + noun.Substring(1);
        return prefix + " " + noun;
    }

    /// <summary>Редкий ресурс архетипа в регионе; безопасно к null/неверному индексу (вернёт первый доступный или null).</summary>
    public static RareResourceDef RareForArchetype(NemesisRegionDef region, CaptainArchetype arch)
    {
        if (region == null || region.RareResources == null || region.RareResources.Length == 0) return null;
        int idx = (int)arch;
        if (idx >= 0 && idx < region.RareResources.Length && region.RareResources[idx] != null)
            return region.RareResources[idx];
        return region.RareResources.FirstOrDefault(r => r != null);
    }

    /// <summary>Обычный ресурс слота лагеря региона; null при неверном индексе/регионе.</summary>
    public static ResourceDef CampResourceFor(NemesisRegionDef region, int campSlotIndex)
    {
        if (region == null || region.CampResources == null) return null;
        if (campSlotIndex < 0 || campSlotIndex >= region.CampResources.Length) return null;
        return region.CampResources[campSlotIndex];
    }

    // ===== Построение таблиц =====

    private static RareResourceDef MakeRare(string id, CaptainArchetype arch, string nameRu, string colorHex,
        string prefixM, string prefixPl, StatType chestStat)
    {
        var effects = new EquipmentEffect[EquipmentSlots.Count];
        for (int s = 0; s < EquipmentSlots.Count; s++)
            effects[s] = EffectTable[s][(int)arch];
        return new RareResourceDef
        {
            Id = id,
            Archetype = arch,
            NameRu = nameRu,
            ColorHex = colorHex,
            PrefixM = prefixM,
            PrefixPl = prefixPl,
            ChestStat = chestStat,
            Effects = effects,
        };
    }

    private static EquipmentEffect[][] BuildEffectTable()
    {
        var table = new EquipmentEffect[EquipmentSlots.Count][];
        for (int s = 0; s < table.Length; s++) table[s] = new EquipmentEffect[RareCount];

        void Add(EquipmentSlot slot, CaptainArchetype arch, string name, string text)
        {
            table[(int)slot][(int)arch] = new EquipmentEffect { Slot = slot, NameRu = name, TextRu = text };
        }

        // Оружие.
        Add(EquipmentSlot.Weapon, CaptainArchetype.Knight, "Тяжёлый удар", "+20% силы оглушения");
        Add(EquipmentSlot.Weapon, CaptainArchetype.Duelist, "Экономный замах", "−20% стоимости атак");
        Add(EquipmentSlot.Weapon, CaptainArchetype.Ranger, "Кровожадность", "6% вампиризма в ближнем бою");
        Add(EquipmentSlot.Weapon, CaptainArchetype.Mage, "Рунная кромка", "+15% урона магии");
        Add(EquipmentSlot.Weapon, CaptainArchetype.Priest, "Упоение", "Убийство лечит +10 HP");

        // Шлем.
        Add(EquipmentSlot.Helmet, CaptainArchetype.Knight, "Стойкость", "−6% получаемого урона");
        Add(EquipmentSlot.Helmet, CaptainArchetype.Duelist, "Реакция", "−12% КД рывка");
        Add(EquipmentSlot.Helmet, CaptainArchetype.Ranger, "Чутьё хищника", "+15% урона врагам с HP < 40%");
        Add(EquipmentSlot.Helmet, CaptainArchetype.Mage, "Ясность", "+20% регенерации Фокуса");
        Add(EquipmentSlot.Helmet, CaptainArchetype.Priest, "Благодать", "+0.8 HP/с");

        // Нагрудник.
        Add(EquipmentSlot.Chest, CaptainArchetype.Knight, "Мощь", "+1 Сила");
        Add(EquipmentSlot.Chest, CaptainArchetype.Duelist, "Проворство", "+1 Ловкость");
        Add(EquipmentSlot.Chest, CaptainArchetype.Ranger, "Меткость", "+1 Сноровка");
        Add(EquipmentSlot.Chest, CaptainArchetype.Mage, "Прозрение", "+1 Интеллект");
        Add(EquipmentSlot.Chest, CaptainArchetype.Priest, "Созерцание", "+1 Мудрость");

        // Наручи.
        Add(EquipmentSlot.Bracers, CaptainArchetype.Knight, "Железный блок", "−25% стоимости блока");
        Add(EquipmentSlot.Bracers, CaptainArchetype.Duelist, "Точный парир", "+0.08 с к окну парирования");
        Add(EquipmentSlot.Bracers, CaptainArchetype.Ranger, "Выпад", "+15% урона после рывка");
        Add(EquipmentSlot.Bracers, CaptainArchetype.Mage, "Рунный вампиризм", "8% магического вампиризма");
        Add(EquipmentSlot.Bracers, CaptainArchetype.Priest, "Милосердие", "+10% всего лечения");

        // Поножи.
        Add(EquipmentSlot.Greaves, CaptainArchetype.Knight, "Выносливость", "+10% макс. выносливости");
        Add(EquipmentSlot.Greaves, CaptainArchetype.Duelist, "Лёгкий шаг", "−15% стоимости рывка");
        Add(EquipmentSlot.Greaves, CaptainArchetype.Ranger, "Бегун", "+6% скорости перемещения");
        Add(EquipmentSlot.Greaves, CaptainArchetype.Mage, "Ускорение чар", "−8% КД способностей");
        Add(EquipmentSlot.Greaves, CaptainArchetype.Priest, "Второе дыхание", "+15% регенерации выносливости");

        // Плащ.
        Add(EquipmentSlot.Cloak, CaptainArchetype.Knight, "Несгибаемый", "+0.5 HP/с в бою");
        Add(EquipmentSlot.Cloak, CaptainArchetype.Duelist, "Стремительность", "+6% скорости атаки");
        Add(EquipmentSlot.Cloak, CaptainArchetype.Ranger, "Ярость загнанного", "+10% урона при HP < 40%");
        Add(EquipmentSlot.Cloak, CaptainArchetype.Mage, "Связь с духом", "+15% урона духа-хранителя");
        Add(EquipmentSlot.Cloak, CaptainArchetype.Priest, "Святая защита", "+5% сопротивления магии");

        return table;
    }

    private static RecipeDef[] BuildRecipes()
    {
        var recipes = new RecipeDef[EquipmentSlots.Count];
        recipes[(int)EquipmentSlot.Weapon] = new RecipeDef
        {
            Slot = EquipmentSlot.Weapon,
            Cost = new[] { 4, 0, 1, 0, 2 },
            BaseBonusRu = "Урон ближнего боя +15%",
        };
        recipes[(int)EquipmentSlot.Helmet] = new RecipeDef
        {
            Slot = EquipmentSlot.Helmet,
            Cost = new[] { 3, 1, 0, 0, 2 },
            BaseBonusRu = "Макс. Фокус +10",
        };
        recipes[(int)EquipmentSlot.Chest] = new RecipeDef
        {
            Slot = EquipmentSlot.Chest,
            Cost = new[] { 2, 4, 0, 0, 1 },
            BaseBonusRu = "Макс. здоровье +10%",
        };
        recipes[(int)EquipmentSlot.Bracers] = new RecipeDef
        {
            Slot = EquipmentSlot.Bracers,
            Cost = new[] { 2, 2, 1, 0, 0 },
            BaseBonusRu = "Макс. выносливость +10%",
        };
        recipes[(int)EquipmentSlot.Greaves] = new RecipeDef
        {
            Slot = EquipmentSlot.Greaves,
            Cost = new[] { 0, 3, 1, 2, 0 },
            BaseBonusRu = "Скорость перемещения +4%",
        };
        recipes[(int)EquipmentSlot.Cloak] = new RecipeDef
        {
            Slot = EquipmentSlot.Cloak,
            Cost = new[] { 0, 2, 1, 3, 0 },
            BaseBonusRu = "Сопротивление магии +4%",
        };
        return recipes;
    }
}

// ===== Кошелёк ресурсов =====

public sealed class ResourceWallet
{
    private readonly Dictionary<string, int> _counts = new();

    public Dictionary<string, int> Counts => _counts;

    public int Get(string id)
    {
        if (string.IsNullOrEmpty(id)) return 0;
        return _counts.TryGetValue(id, out int value) ? value : 0;
    }

    /// <summary>Добавить ресурс; неположительные значения и пустые id игнорируются.</summary>
    public void Add(string id, int amount)
    {
        if (string.IsNullOrEmpty(id) || amount <= 0) return;
        _counts[id] = Get(id) + amount;
    }

    /// <summary>Списать ресурс, если его хватает. При нехватке ничего не меняется.</summary>
    public bool Spend(string id, int amount)
    {
        if (string.IsNullOrEmpty(id) || amount <= 0) return false;
        int have = Get(id);
        if (have < amount) return false;
        int left = have - amount;
        if (left <= 0) _counts.Remove(id);
        else _counts[id] = left;
        return true;
    }

    public void Clear() => _counts.Clear();

    public ResourceWallet Clone()
    {
        var copy = new ResourceWallet();
        foreach (KeyValuePair<string, int> kv in _counts)
        {
            if (!string.IsNullOrEmpty(kv.Key) && kv.Value > 0) copy._counts[kv.Key] = kv.Value;
        }
        return copy;
    }

    public ResourceWalletSnapshot ToSnapshot()
    {
        var snap = new ResourceWalletSnapshot();
        foreach (KeyValuePair<string, int> kv in _counts)
        {
            if (!string.IsNullOrEmpty(kv.Key) && kv.Value > 0) snap.Counts[kv.Key] = kv.Value;
        }
        return snap;
    }

    public static ResourceWallet FromSnapshot(ResourceWalletSnapshot snapshot)
    {
        var wallet = new ResourceWallet();
        if (snapshot == null || snapshot.Counts == null) return wallet;
        foreach (KeyValuePair<string, int> kv in snapshot.Counts)
        {
            if (string.IsNullOrEmpty(kv.Key) || kv.Value <= 0) continue;
            wallet.Add(kv.Key, kv.Value);
        }
        return wallet;
    }
}

public sealed class ResourceWalletSnapshot
{
    public Dictionary<string, int> Counts { get; set; } = new();
}

// ===== Гардероб и экипировка =====

public sealed class EquipmentState
{
    private readonly int[] _ownedMask = new int[EquipmentSlots.Count];
    private readonly int[] _equipped = new int[EquipmentSlots.Count];

    public EquipmentState()
    {
        for (int i = 0; i < _equipped.Length; i++) _equipped[i] = -1;
    }

    /// <summary>Длина 6: битовая маска (1 &lt;&lt; (int)arch) — что есть в гардеробе слота.</summary>
    public int[] OwnedMask => _ownedMask;
    /// <summary>Длина 6: -1 или (int)архетип надетой вещи.</summary>
    public int[] Equipped => _equipped;

    public static EquipmentState Empty() => new();

    private static bool ValidSlot(int slot) => slot >= 0 && slot < EquipmentSlots.Count;
    private static bool ValidArch(int arch) => arch >= 0 && arch < CraftingDefs.RareCount;

    public bool Owns(EquipmentSlot slot, CaptainArchetype arch)
    {
        int s = (int)slot;
        int a = (int)arch;
        if (!ValidSlot(s) || !ValidArch(a)) return false;
        return (_ownedMask[s] & (1 << a)) != 0;
    }

    public bool IsEquipped(EquipmentSlot slot, CaptainArchetype arch)
    {
        int s = (int)slot;
        int a = (int)arch;
        if (!ValidSlot(s) || !ValidArch(a)) return false;
        return _equipped[s] == a && (_ownedMask[s] & (1 << a)) != 0;
    }

    public int WardrobeCount
    {
        get
        {
            int total = 0;
            for (int s = 0; s < EquipmentSlots.Count; s++) total += PopCount(_ownedMask[s]);
            return total;
        }
    }

    public int WardrobeCountForSlot(EquipmentSlot slot)
    {
        int s = (int)slot;
        if (!ValidSlot(s)) return 0;
        return PopCount(_ownedMask[s]);
    }

    public void AddToWardrobe(EquipmentSlot slot, CaptainArchetype arch, bool equip = true)
    {
        int s = (int)slot;
        int a = (int)arch;
        if (!ValidSlot(s) || !ValidArch(a)) return;
        _ownedMask[s] |= 1 << a;
        if (equip) _equipped[s] = a;
    }

    public bool Equip(EquipmentSlot slot, CaptainArchetype arch)
    {
        if (!Owns(slot, arch)) return false;
        _equipped[(int)slot] = (int)arch;
        return true;
    }

    public bool Unequip(EquipmentSlot slot)
    {
        int s = (int)slot;
        if (!ValidSlot(s)) return false;
        bool had = _equipped[s] >= 0;
        _equipped[s] = -1;
        return had;
    }

    public void Clear()
    {
        for (int s = 0; s < EquipmentSlots.Count; s++)
        {
            _ownedMask[s] = 0;
            _equipped[s] = -1;
        }
    }

    public EquipmentState Clone()
    {
        var copy = new EquipmentState();
        Array.Copy(_ownedMask, copy._ownedMask, EquipmentSlots.Count);
        Array.Copy(_equipped, copy._equipped, EquipmentSlots.Count);
        return copy;
    }

    public EquipmentSnapshot ToSnapshot()
    {
        return new EquipmentSnapshot
        {
            OwnedMask = (int[])_ownedMask.Clone(),
            Equipped = (int[])_equipped.Clone(),
        };
    }

    /// <summary>Загрузка сейва: терпимо к null, неверной длине и мусорным значениям.</summary>
    public static EquipmentState FromSnapshot(EquipmentSnapshot snapshot)
    {
        var state = new EquipmentState();
        if (snapshot == null) return state;
        const int validBits = (1 << CraftingDefs.RareCount) - 1;
        for (int s = 0; s < EquipmentSlots.Count; s++)
        {
            int mask = 0;
            if (snapshot.OwnedMask != null && s < snapshot.OwnedMask.Length)
                mask = snapshot.OwnedMask[s] & validBits;
            state._ownedMask[s] = mask;
            int eq = -1;
            if (snapshot.Equipped != null && s < snapshot.Equipped.Length)
            {
                int candidate = snapshot.Equipped[s];
                if (candidate >= 0 && candidate < CraftingDefs.RareCount && (mask & (1 << candidate)) != 0)
                    eq = candidate;
            }
            state._equipped[s] = eq;
        }
        return state;
    }

    private static int PopCount(int mask)
    {
        int count = 0;
        uint bits = (uint)mask;
        while (bits != 0)
        {
            count += (int)(bits & 1u);
            bits >>= 1;
        }
        return count;
    }
}

public sealed class EquipmentSnapshot
{
    public int[] OwnedMask { get; set; } = new int[EquipmentSlots.Count];
    public int[] Equipped { get; set; } = new int[EquipmentSlots.Count];
}

// ===== Бонусы экипировки =====

public sealed class EquipmentBonuses
{
    /// <summary>Аддитивные бонусы статов (только нагрудник).</summary>
    public StatBlock StatBonus { get; } = new StatBlock();

    // Множители (по умолчанию 1.0).
    public double MaxHealthMult = 1.0;
    public double MaxStaminaMult = 1.0;
    public double FocusRegenMult = 1.0;
    public double AttackSpeedMult = 1.0;
    public double MeleeDamageMult = 1.0;
    public double SpellDamageMult = 1.0;
    public double MoveSpeedMult = 1.0;
    public double DamageTakenMult = 1.0;
    public double DodgeCooldownMult = 1.0;
    public double StaggerPowerMult = 1.0;
    public double AttackStaminaMult = 1.0;
    public double DodgeStaminaMult = 1.0;
    public double BlockStaminaMult = 1.0;
    public double HealingMult = 1.0;
    public double CooldownMult = 1.0;
    public double StaminaRegenMult = 1.0;
    public double PetDamageMult = 1.0;

    // Аддитивные бонусы (по умолчанию 0).
    public double FocusMaxFlat = 0.0;
    public double MagicResistFlat = 0.0;
    public double GuardBreakBonus = 0.0;
    public double ParryWindowBonus = 0.0;
    public double PostDodgeDamageBonus = 0.0;
    public double LowHpDamageBonus = 0.0;
    public double SpellLifesteal = 0.0;
    public double LifeStealMelee = 0.0;
    public double KillHeal = 0.0;
    public double HealthRegen = 0.0;
    public double InCombatRegen = 0.0;

    // Сетовые бонусы: 2/4/6 надетых вещей одного архетипа-редкости.
    public bool SetKnight2, SetKnight4, SetKnight6;
    public bool SetDuelist2, SetDuelist4, SetDuelist6;
    public bool SetRanger2, SetRanger4, SetRanger6;
    public bool SetMage2, SetMage4, SetMage6;
    public bool SetPriest2, SetPriest4, SetPriest6;
}

/// <summary>Описание сетового бонуса: архетип (редкость), порог частей (2/4/6), название и эффект.</summary>
public sealed class SetBonusDef
{
    public CaptainArchetype Archetype { get; init; }
    public int Pieces { get; init; }
    public string NameRu { get; init; }
    public string DescriptionRu { get; init; }
}

// ===== Правила крафта и применения бонусов =====

public static class CraftingRules
{
    /// <summary>Сколько надетых вещей сделано из редкого ресурса этого архетипа.</summary>
    public static int EquippedCountOfArchetype(EquipmentState equipment, CaptainArchetype arch)
    {
        if (equipment == null || equipment.Equipped == null) return 0;
        int count = 0;
        for (int s = 0; s < EquipmentSlots.Count && s < equipment.Equipped.Length; s++)
        {
            if (equipment.Equipped[s] != (int)arch) continue;
            if (equipment.Owns((EquipmentSlot)s, arch)) count++;
        }
        return count;
    }

    /// <summary>Достигнут ли порог сета (2/4/6 частей) для архетипа.</summary>
    public static bool HasSetBonus(EquipmentState equipment, CaptainArchetype arch, int pieces)
    {
        return EquippedCountOfArchetype(equipment, arch) >= pieces;
    }

    /// <summary>Все активные сетовые бонусы (в порядке архетипов и порогов 2→4→6).</summary>
    public static List<SetBonusDef> ActiveSetBonuses(EquipmentState equipment)
    {
        var list = new List<SetBonusDef>();
        if (equipment == null) return list;
        for (int a = 0; a < CraftingDefs.RareCount; a++)
        {
            CaptainArchetype arch = (CaptainArchetype)a;
            int count = EquippedCountOfArchetype(equipment, arch);
            for (int t = 0; t < CraftingDefs.SetBonusThresholds.Length; t++)
            {
                int pieces = CraftingDefs.SetBonusThresholds[t];
                if (count >= pieces) list.Add(CraftingDefs.SetBonus(arch, pieces));
            }
        }
        return list;
    }

    /// <summary>Собирает бонусы надетых вещей (база слота + редкий эффект архетипа + сетовые бонусы 2/4/6).</summary>
    public static EquipmentBonuses ComputeBonuses(EquipmentState equipment, NemesisRegionDef region)
    {
        var bonuses = new EquipmentBonuses();
        if (equipment == null) return bonuses;
        for (int s = 0; s < EquipmentSlots.Count; s++)
        {
            int archIdx = equipment.Equipped != null && s < equipment.Equipped.Length ? equipment.Equipped[s] : -1;
            if (archIdx < 0 || archIdx >= CraftingDefs.RareCount) continue;
            var slot = (EquipmentSlot)s;
            var arch = (CaptainArchetype)archIdx;
            if (!equipment.Owns(slot, arch)) continue;
            ApplyBaseBonus(bonuses, slot);
            ApplyRareEffect(bonuses, slot, arch);
        }
        for (int a = 0; a < CraftingDefs.RareCount; a++)
        {
            CaptainArchetype arch = (CaptainArchetype)a;
            int count = EquippedCountOfArchetype(equipment, arch);
            bool two = count >= 2;
            bool four = count >= 4;
            bool six = count >= 6;
            switch (arch)
            {
                case CaptainArchetype.Knight: bonuses.SetKnight2 = two; bonuses.SetKnight4 = four; bonuses.SetKnight6 = six; break;
                case CaptainArchetype.Duelist: bonuses.SetDuelist2 = two; bonuses.SetDuelist4 = four; bonuses.SetDuelist6 = six; break;
                case CaptainArchetype.Ranger: bonuses.SetRanger2 = two; bonuses.SetRanger4 = four; bonuses.SetRanger6 = six; break;
                case CaptainArchetype.Mage: bonuses.SetMage2 = two; bonuses.SetMage4 = four; bonuses.SetMage6 = six; break;
                case CaptainArchetype.Priest: bonuses.SetPriest2 = two; bonuses.SetPriest4 = four; bonuses.SetPriest6 = six; break;
            }
        }
        return bonuses;
    }

    /// <summary>Применяет бонусы экипировки к модификаторам и статам персонажа.</summary>
    public static void ApplyBonuses(EquipmentBonuses b, Modifiers mods, StatBlock stats)
    {
        if (b == null) return;
        if (stats != null)
        {
            foreach (StatType stat in StatInfo.Order)
                stats[stat] += b.StatBonus[stat];
        }
        if (mods == null) return;

        mods.MaxHealthMult *= b.MaxHealthMult;
        mods.MaxStaminaMult *= b.MaxStaminaMult;
        mods.FocusRegenMult *= b.FocusRegenMult;
        mods.AttackSpeedMult *= b.AttackSpeedMult;
        mods.MeleeDamageMult *= b.MeleeDamageMult;
        mods.SpellDamageMult *= b.SpellDamageMult;
        mods.MoveSpeedMult *= b.MoveSpeedMult;
        mods.DamageTakenMult *= b.DamageTakenMult;
        mods.DodgeCooldownMult *= b.DodgeCooldownMult;
        mods.StaggerPowerMult *= b.StaggerPowerMult;
        mods.AttackStaminaMult *= b.AttackStaminaMult;
        mods.DodgeStaminaMult *= b.DodgeStaminaMult;
        mods.BlockStaminaMult *= b.BlockStaminaMult;
        mods.HealingMult *= b.HealingMult;
        mods.CooldownMult *= b.CooldownMult;
        mods.StaminaRegenMult *= b.StaminaRegenMult;
        mods.PetDamageMult *= b.PetDamageMult;

        mods.FocusMaxFlat += b.FocusMaxFlat;
        mods.MagicResistFlat += b.MagicResistFlat;
        mods.GuardBreakBonus += b.GuardBreakBonus;
        mods.ParryWindowBonus += b.ParryWindowBonus;
        mods.PostDodgeDamageBonus += b.PostDodgeDamageBonus;
        mods.LowHpDamageBonus += b.LowHpDamageBonus;
        mods.SpellLifesteal += b.SpellLifesteal;
        mods.LifeStealMelee += b.LifeStealMelee;
        mods.KillHeal += b.KillHeal;
        mods.HealthRegen += b.HealthRegen;
        mods.InCombatRegen += b.InCombatRegen;

        // Сетовые бонусы (2/4/6 частей одного архетипа).
        mods.SetKnight2 = b.SetKnight2;
        mods.SetKnight4 = b.SetKnight4;
        mods.SetKnight6 = b.SetKnight6;
        mods.SetDuelist2 = b.SetDuelist2;
        mods.SetDuelist4 = b.SetDuelist4;
        mods.SetDuelist6 = b.SetDuelist6;
        mods.SetRanger2 = b.SetRanger2;
        mods.SetRanger4 = b.SetRanger4;
        mods.SetRanger6 = b.SetRanger6;
        mods.SetMage2 = b.SetMage2;
        mods.SetMage4 = b.SetMage4;
        mods.SetMage6 = b.SetMage6;
        mods.SetPriest2 = b.SetPriest2;
        mods.SetPriest4 = b.SetPriest4;
        mods.SetPriest6 = b.SetPriest6;
    }

    /// <summary>
    /// Возвращает НОВЫЙ TreeBuild с бонусами экипировки. Исходный build не мутируется:
    /// статы и модификаторы копируются, Effects/Abilities переиспользуются, Derived пересчитывается.
    /// </summary>
    public static TreeBuild ApplyToBuild(TreeBuild build, EquipmentState equipment, NemesisRegionDef region)
    {
        if (build == null) return null;
        StatBlock stats = build.Stats != null ? build.Stats.Clone() : StatBlock.Base();
        Modifiers mods = build.Mods != null ? CopyModifiers(build.Mods) : new Modifiers();
        EquipmentBonuses bonuses = ComputeBonuses(equipment, region);
        ApplyBonuses(bonuses, mods, stats);
        return new TreeBuild
        {
            Stats = stats,
            Mods = mods,
            Effects = build.Effects,
            Abilities = build.Abilities,
            Derived = DerivedStats.Compute(stats, mods),
        };
    }

    public static bool CanCraft(ResourceWallet wallet, EquipmentState equipment, NemesisRegionDef region,
        EquipmentSlot slot, CaptainArchetype arch, out string reason)
    {
        reason = "";
        if (wallet == null || equipment == null)
        {
            reason = "Нет данных о ресурсах или гардеробе";
            return false;
        }
        if (region == null || region.CampResources == null || region.CampResources.Length < 5
            || region.RareResources == null || region.RareResources.Length < 5)
        {
            reason = "Регион недоступен для крафта";
            return false;
        }
        int slotIdx = (int)slot;
        int archIdx = (int)arch;
        if (slotIdx < 0 || slotIdx >= EquipmentSlots.Count || archIdx < 0 || archIdx >= CraftingDefs.RareCount)
        {
            reason = "Неизвестный слот или архетип";
            return false;
        }
        if (equipment.Owns(slot, arch))
        {
            reason = "Такая вещь уже есть в гардеробе";
            return false;
        }
        RecipeDef recipe = CraftingDefs.Recipe(slot);
        if (recipe == null || recipe.Cost == null || recipe.Cost.Length < 5)
        {
            reason = "Нет рецепта";
            return false;
        }
        var missing = new List<string>();
        for (int i = 0; i < 5; i++)
        {
            int need = recipe.Cost[i];
            if (need <= 0) continue;
            ResourceDef res = region.CampResources[i];
            string id = res != null ? res.Id : null;
            int have = wallet.Get(id);
            if (have < need)
            {
                string name = res != null ? res.NameRu : "Ресурс";
                missing.Add($"{name} {need - have}");
            }
        }
        if (missing.Count > 0)
        {
            reason = "Не хватает: " + string.Join(", ", missing);
            return false;
        }
        RareResourceDef rare = region.RareResources[archIdx];
        if (rare == null)
        {
            reason = "Нужен редкий ресурс";
            return false;
        }
        if (wallet.Get(rare.Id) < 1)
        {
            reason = $"Нужен редкий ресурс: {rare.NameRu}";
            return false;
        }
        return true;
    }

    /// <summary>Крафт вещи: списывает обычные ресурсы по рецепту и 1 редкий ресурс архетипа, кладёт вещь в гардероб и надевает.</summary>
    public static bool Craft(ResourceWallet wallet, EquipmentState equipment, NemesisRegionDef region,
        EquipmentSlot slot, CaptainArchetype arch)
    {
        if (!CanCraft(wallet, equipment, region, slot, arch, out _)) return false;
        RecipeDef recipe = CraftingDefs.Recipe(slot);
        for (int i = 0; i < 5; i++)
        {
            int need = recipe.Cost[i];
            if (need <= 0) continue;
            ResourceDef res = region.CampResources[i];
            if (res == null) return false;
            wallet.Spend(res.Id, need);
        }
        RareResourceDef rare = region.RareResources[(int)arch];
        wallet.Spend(rare.Id, 1);
        equipment.AddToWardrobe(slot, arch, equip: true);
        return true;
    }

    /// <summary>Стоимость рецепта: «4 Дерево · 1 Мясо · 2 Смола» (только ненулевые позиции).</summary>
    public static string CostText(NemesisRegionDef region, EquipmentSlot slot)
    {
        RecipeDef recipe = CraftingDefs.Recipe(slot);
        if (recipe == null || recipe.Cost == null) return "";
        var parts = new List<string>();
        for (int i = 0; i < recipe.Cost.Length && i < 5; i++)
        {
            int need = recipe.Cost[i];
            if (need <= 0) continue;
            ResourceDef res = CraftingDefs.CampResourceFor(region, i);
            string name = res != null ? res.NameRu : $"Ресурс {i}";
            parts.Add($"{need} {name}");
        }
        return string.Join(" · ", parts);
    }

    /// <summary>Текст требования для подсказки UI (редкий ресурс + стоимость).</summary>
    public static string RequirementText(NemesisRegionDef region, EquipmentSlot slot, CaptainArchetype arch)
    {
        RareResourceDef rare = CraftingDefs.RareForArchetype(region, arch);
        string rarePart = rare != null ? rare.NameRu : "редкий ресурс";
        string cost = CostText(region, slot);
        return cost.Length > 0 ? $"{rarePart} ×1 · {cost}" : $"{rarePart} ×1";
    }

    // ===== Внутреннее =====

    private static void ApplyBaseBonus(EquipmentBonuses b, EquipmentSlot slot)
    {
        switch (slot)
        {
            case EquipmentSlot.Weapon: b.MeleeDamageMult *= 1.15; break;
            case EquipmentSlot.Helmet: b.FocusMaxFlat += 10; break;
            case EquipmentSlot.Chest: b.MaxHealthMult *= 1.10; break;
            case EquipmentSlot.Bracers: b.MaxStaminaMult *= 1.10; break;
            case EquipmentSlot.Greaves: b.MoveSpeedMult *= 1.04; break;
            case EquipmentSlot.Cloak: b.MagicResistFlat += 0.04; break;
        }
    }

    private static void ApplyRareEffect(EquipmentBonuses b, EquipmentSlot slot, CaptainArchetype arch)
    {
        switch (slot)
        {
            case EquipmentSlot.Weapon:
                switch (arch)
                {
                    case CaptainArchetype.Knight: b.StaggerPowerMult *= 1.2; break;
                    case CaptainArchetype.Duelist: b.AttackStaminaMult *= 0.8; break;
                    case CaptainArchetype.Ranger: b.LifeStealMelee += 0.06; break;
                    case CaptainArchetype.Mage: b.SpellDamageMult *= 1.15; break;
                    case CaptainArchetype.Priest: b.KillHeal += 10; break;
                }
                break;
            case EquipmentSlot.Helmet:
                switch (arch)
                {
                    case CaptainArchetype.Knight: b.DamageTakenMult *= 0.94; break;
                    case CaptainArchetype.Duelist: b.DodgeCooldownMult *= 0.88; break;
                    case CaptainArchetype.Ranger: b.LowHpDamageBonus += 0.15; break;
                    case CaptainArchetype.Mage: b.FocusRegenMult *= 1.2; break;
                    case CaptainArchetype.Priest: b.HealthRegen += 0.8; break;
                }
                break;
            case EquipmentSlot.Chest:
                switch (arch)
                {
                    case CaptainArchetype.Knight: b.StatBonus[StatType.Strength] += 1; break;
                    case CaptainArchetype.Duelist: b.StatBonus[StatType.Agility] += 1; break;
                    case CaptainArchetype.Ranger: b.StatBonus[StatType.Dexterity] += 1; break;
                    case CaptainArchetype.Mage: b.StatBonus[StatType.Intellect] += 1; break;
                    case CaptainArchetype.Priest: b.StatBonus[StatType.Wisdom] += 1; break;
                }
                break;
            case EquipmentSlot.Bracers:
                switch (arch)
                {
                    case CaptainArchetype.Knight: b.BlockStaminaMult *= 0.75; break;
                    case CaptainArchetype.Duelist: b.ParryWindowBonus += 0.08; break;
                    case CaptainArchetype.Ranger: b.PostDodgeDamageBonus += 0.15; break;
                    case CaptainArchetype.Mage: b.SpellLifesteal += 0.08; break;
                    case CaptainArchetype.Priest: b.HealingMult *= 1.1; break;
                }
                break;
            case EquipmentSlot.Greaves:
                switch (arch)
                {
                    case CaptainArchetype.Knight: b.MaxStaminaMult *= 1.1; break;
                    case CaptainArchetype.Duelist: b.DodgeStaminaMult *= 0.85; break;
                    case CaptainArchetype.Ranger: b.MoveSpeedMult *= 1.06; break;
                    case CaptainArchetype.Mage: b.CooldownMult *= 0.92; break;
                    case CaptainArchetype.Priest: b.StaminaRegenMult *= 1.15; break;
                }
                break;
            case EquipmentSlot.Cloak:
                switch (arch)
                {
                    case CaptainArchetype.Knight: b.InCombatRegen += 0.5; break;
                    case CaptainArchetype.Duelist: b.AttackSpeedMult *= 1.06; break;
                    case CaptainArchetype.Ranger: b.LowHpDamageBonus += 0.10; break;
                    case CaptainArchetype.Mage: b.PetDamageMult *= 1.15; break;
                    case CaptainArchetype.Priest: b.MagicResistFlat += 0.05; break;
                }
                break;
        }
    }

    private static Modifiers CopyModifiers(Modifiers src)
    {
        return new Modifiers
        {
            DamageTakenMult = src.DamageTakenMult,
            StaminaRegenMult = src.StaminaRegenMult,
            HealingMult = src.HealingMult,
            StaggerPowerMult = src.StaggerPowerMult,
            GuardBreakBonus = src.GuardBreakBonus,
            LowHpDamageBonus = src.LowHpDamageBonus,
            IntersectionLowHpDamageBonus = src.IntersectionLowHpDamageBonus,
            MoveSpeedMult = src.MoveSpeedMult,
            DodgeCooldownMult = src.DodgeCooldownMult,
            PostDodgeDamageBonus = src.PostDodgeDamageBonus,
            BlockStaminaMult = src.BlockStaminaMult,
            UnlockParry = src.UnlockParry,
            ParryWindowBonus = src.ParryWindowBonus,
            UnlockProjectileBlock = src.UnlockProjectileBlock,
            UnlockAnalysis = src.UnlockAnalysis,
            SpellDamageMult = src.SpellDamageMult,
            FocusMaxMult = src.FocusMaxMult,
            FocusMaxFlat = src.FocusMaxFlat,
            MagicResistFlat = src.MagicResistFlat,
            MagicResistMult = src.MagicResistMult,
            UnlockTelegraph = src.UnlockTelegraph,
            UnlockFireBolt = src.UnlockFireBolt,
            UnlockSpiritBolt = src.UnlockSpiritBolt,
            UnlockSpellMark = src.UnlockSpellMark,
            SpellMarkBonus = src.SpellMarkBonus,
            SpellLifesteal = src.SpellLifesteal,
            InCombatRegen = src.InCombatRegen,
            ParryDodgeCdRefund = src.ParryDodgeCdRefund,
            SpellDamageBonusAll = src.SpellDamageBonusAll,
            FullAnalysis = src.FullAnalysis,
            MaxHealthMult = src.MaxHealthMult,
            MaxStaminaMult = src.MaxStaminaMult,
            FocusRegenMult = src.FocusRegenMult,
            AttackSpeedMult = src.AttackSpeedMult,
            MeleeDamageMult = src.MeleeDamageMult,
            CooldownMult = src.CooldownMult,
            AttackStaminaMult = src.AttackStaminaMult,
            DodgeStaminaMult = src.DodgeStaminaMult,
            HealthRegen = src.HealthRegen,
            LifeStealMelee = src.LifeStealMelee,
            KillHeal = src.KillHeal,
            KillStamina = src.KillStamina,
            PetDamageMult = src.PetDamageMult,
            DevourUpgrade = src.DevourUpgrade,
            ShockwaveUpgrade = src.ShockwaveUpgrade,
            FeralLeapUpgrade = src.FeralLeapUpgrade,
            FlurryUpgrade = src.FlurryUpgrade,
            FireRuneUpgrade = src.FireRuneUpgrade,
            SpiritGuardianUpgrade = src.SpiritGuardianUpgrade,
        };
    }
}
