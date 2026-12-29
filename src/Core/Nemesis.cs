using System;
using System.Collections.Generic;
using System.Linq;

namespace Rpg1.Core;

public enum CaptainArchetype
{
    Knight = 0,
    Duelist = 1,
    Ranger = 2,
    Mage = 3,
    Priest = 4,
}

public enum CaptainStatus
{
    Holder,
    InShadow,
    Dead,
}

public enum TraitType
{
    Proud,
    Cowardly,
    Vengeful,
    Fanatic,
    Greedy,
    ColdBlooded,
}

public enum AdaptationType
{
    StoneThroat,
    IronStance,
    RuneDeaf,
    FireWard,
    SpiritWard,
    SpellWard,
    BonePlates,
    PhantomStep,
    LastStand,
    ConsecratedBlood,
}

public enum RelationKind
{
    Neutral,
    Rival,
    Ally,
    Enemy,
    Debtor,
}

public enum AgendaType
{
    ContestCamp,
    AmbushTroll,
    ChallengeHolder,
    Feud,
    WarPrep,
    Ritual,
    Recruit,
}

public enum NemesisEventType
{
    ContestCamp,
    ChallengeHolder,
    Ambush,
    Feud,
    WarPrep,
    Ritual,
    Recruit,
}

/// <summary>Детерминированный ГПСЧ (xorshift64) — одинаковые последовательности на всех платформах. Состояние сохраняется в сейв.</summary>
public sealed class DetRandom
{
    public ulong State { get; set; }

    public DetRandom(ulong seed)
    {
        State = seed == 0 ? 0x9E3779B97F4A7C15UL : seed;
        NextULong();
    }

    private DetRandom() { }

    public static DetRandom FromState(ulong state)
    {
        return new DetRandom { State = state == 0 ? 0x9E3779B97F4A7C15UL : state };
    }

    public ulong NextULong()
    {
        ulong x = State;
        x ^= x << 13;
        x ^= x >> 7;
        x ^= x << 17;
        State = x;
        return x;
    }

    public int Next(int maxExclusive)
    {
        if (maxExclusive <= 1) return 0;
        return (int)(NextULong() % (ulong)maxExclusive);
    }

    public int Range(int minInclusive, int maxExclusive)
    {
        if (maxExclusive <= minInclusive) return minInclusive;
        return minInclusive + Next(maxExclusive - minInclusive);
    }

    public double NextDouble() => (NextULong() >> 11) * (1.0 / 9007199254740992.0);

    public bool Chance(double probability) => NextDouble() < probability;

    public T Pick<T>(IList<T> list) => list[Next(list.Count)];

    public void Shuffle<T>(IList<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}

// ===== Определения =====

public sealed class CaptainArchetypeDef
{
    public CaptainArchetype Archetype { get; init; }
    public string Id { get; init; }
    public string NameRu { get; init; }
    public string ShortNameRu { get; init; }
    public string Description { get; init; }
    public string RetinueArchetypeId { get; init; }
    public string RetinueNameRu { get; init; }
    public double BaseHealth { get; init; }
    public double BaseDamage { get; init; }
    public double MoveSpeed { get; init; }
    public double AttackRange { get; init; }
    public double Windup { get; init; }
    public double AttackCooldown { get; init; }
    public bool IsRanged { get; init; }
    public double MagicResist { get; init; }
    public AgendaType PreferredAgenda { get; init; }
    public AdaptationType[] AdaptationPool { get; init; }
    public string ColorHex { get; init; }
    public string TacticsHint { get; init; }
}

public sealed class TraitDef
{
    public TraitType Trait { get; init; }
    public string NameRu { get; init; }
    public string Description { get; init; }
}

public sealed class AdaptationDef
{
    public AdaptationType Adaptation { get; init; }
    public string NameRu { get; init; }
    public string KindRu { get; init; }
    public string Description { get; init; }
    public string CounterPlay { get; init; }
}

public sealed class AgendaDef
{
    public AgendaType Agenda { get; init; }
    public string NameRu { get; init; }
    public string Description { get; init; }
}

/// <summary>Точка интереса региона (поляна, овраг, холм), где происходят события капитанов.</summary>
public sealed class NemesisPoiDef
{
    public int Index { get; init; }
    public string Name { get; init; }
    public float X { get; init; }
    public float Z { get; init; }
}

/// <summary>Слот лагеря региона (для ростера капитанов).</summary>
public sealed class NemesisCampSlot
{
    public string Id { get; init; }
    public string NameRu { get; init; }
    public float X { get; init; }
    public float Z { get; init; }
}

/// <summary>
/// Регион для системы Nemesis. Лес реализован в M4; болота, нагорья и подземелья —
/// заготовки-регионы (свои лагеря, точки интереса, 15 слотов ростера), подключаемые в следующих пакетах.
/// </summary>
public sealed class NemesisRegionDef
{
    public string Id { get; init; }
    public string NameRu { get; init; }
    public string Description { get; init; }
    public bool IsImplemented { get; init; }
    /// <summary>Уровень, на котором регион открывается в пещере (пока что гейт по уровню).</summary>
    public int UnlockLevel { get; init; } = 1;
    public NemesisCampSlot[] Camps { get; init; }
    /// <summary>Ближние точки интереса (для лагерей/будущих механик).</summary>
    public NemesisPoiDef[] Pois { get; init; }
    /// <summary>Удалённые от лагерей места: там разыгрываются события, не привязанные к лагерям (засады, распри, обряды).</summary>
    public NemesisPoiDef[] RemoteSpawns { get; init; } = Array.Empty<NemesisPoiDef>();
    /// <summary>Обычные ресурсы лагерей региона (длина 5, индекс = слот лагеря).</summary>
    public ResourceDef[] CampResources { get; init; } = Array.Empty<ResourceDef>();
    /// <summary>Редкие ресурсы архетипов региона (длина 5, индекс = (int)CaptainArchetype).</summary>
    public RareResourceDef[] RareResources { get; init; } = Array.Empty<RareResourceDef>();
}

/// <summary>Все определения Nemesis: регионы, архетипы, черты, адаптации, агенды, имена.</summary>
public static class NemesisDefs
{
    public const int AdaptationCap = 3;
    public const int TraitCount = 2;

    public static readonly NemesisPoiDef[] ForestPois =
    {
        new() { Index = 0, Name = "Волчья грива", X = -22f, Z = -58f },
        new() { Index = 1, Name = "Ветряной холм", X = 24f, Z = -10f },
        new() { Index = 2, Name = "Сухой овраг", X = -26f, Z = -4f },
        new() { Index = 3, Name = "Брод у ручья", X = 34f, Z = 54f },
        new() { Index = 4, Name = "Южный холм", X = 2f, Z = 44f },
    };

    /// <summary>Удалённые урочища леса (не ближе ~30 м к любому лагерю) — места событий вне лагерей.</summary>
    public static readonly NemesisPoiDef[] ForestRemoteSpawns =
    {
        new() { Index = 0, Name = "Мшистый угол", X = -74f, Z = -60f },
        new() { Index = 1, Name = "Воронье урочище", X = 74f, Z = -60f },
        new() { Index = 2, Name = "Западный бурелом", X = -76f, Z = -10f },
        new() { Index = 3, Name = "Гнилой лог", X = -76f, Z = 28f },
        new() { Index = 4, Name = "Ивовый берег", X = -72f, Z = 62f },
        new() { Index = 5, Name = "Камышовая отмель", X = 8f, Z = 64f },
        new() { Index = 6, Name = "Речной обрыв", X = -8f, Z = 62f },
        new() { Index = 7, Name = "Сосновый бор", X = 78f, Z = -14f },
    };

    private static NemesisRegionDef[] BuildRegions()
    {
        var forest = new NemesisRegionDef
        {
            Id = "forest",
            NameRu = "Лес людей",
            Description = "Хвойный лес у гор, изрезанный оврагами, с пятью лагерями-крепостями людей и цитаделью лесного воеводы.",
            IsImplemented = true,
            UnlockLevel = RegionUnlock.Forest,
            Camps = ForestLayout.Camps.Select(c => new NemesisCampSlot { Id = c.Id, NameRu = c.Name, X = c.X, Z = c.Z }).ToArray(),
            Pois = ForestPois,
            RemoteSpawns = ForestRemoteSpawns,
            CampResources = CraftingDefs.ForestCampResources,
            RareResources = CraftingDefs.ForestRareResources,
        };
        var swamp = new NemesisRegionDef
        {
            Id = "swamp",
            NameRu = "Гнилые болота",
            Description = "Топь с гатями, затопленными деревнями и часовней; 5 лагерей и затонувшая цитадель топяного полководца.",
            IsImplemented = true,
            UnlockLevel = RegionUnlock.Swamp,
            Camps = new[]
            {
                new NemesisCampSlot { Id = "swamp_stilts", NameRu = "Деревня на сваях", X = -52f, Z = -32f },
                new NemesisCampSlot { Id = "swamp_dam", NameRu = "Дамба", X = 48f, Z = -42f },
                new NemesisCampSlot { Id = "swamp_chapel", NameRu = "Затонувшая часовня", X = 52f, Z = 22f },
                new NemesisCampSlot { Id = "swamp_camp", NameRu = "Лагерь собирателей", X = -30f, Z = 38f },
                new NemesisCampSlot { Id = "swamp_crossing", NameRu = "Переправа", X = 6f, Z = -6f },
            },
            Pois = new[]
            {
                new NemesisPoiDef { Index = 0, Name = "Омут", X = -18f, Z = -34f },
                new NemesisPoiDef { Index = 1, Name = "Кочки", X = 22f, Z = -40f },
                new NemesisPoiDef { Index = 2, Name = "Затонувший сруб", X = -14f, Z = 2f },
                new NemesisPoiDef { Index = 3, Name = "Затонувшая лодка", X = 36f, Z = 6f },
                new NemesisPoiDef { Index = 4, Name = "Топяной колодец", X = -46f, Z = 58f },
            },
            RemoteSpawns = new[]
            {
                new NemesisPoiDef { Index = 0, Name = "Гиблая топь", X = -78f, Z = -54f },
                new NemesisPoiDef { Index = 1, Name = "Кривая ива", X = 74f, Z = -66f },
                new NemesisPoiDef { Index = 2, Name = "Зыбкая заводь", X = -72f, Z = 24f },
                new NemesisPoiDef { Index = 3, Name = "Затонувшая гать", X = -76f, Z = 58f },
                new NemesisPoiDef { Index = 4, Name = "Тихий плёс", X = 22f, Z = 68f },
                new NemesisPoiDef { Index = 5, Name = "Камышовая топь", X = 44f, Z = 68f },
                new NemesisPoiDef { Index = 6, Name = "Гнилой коряжник", X = -6f, Z = 68f },
                new NemesisPoiDef { Index = 7, Name = "Ольховый остров", X = 76f, Z = 0f },
            },
            CampResources = CraftingDefs.SwampCampResources,
            RareResources = CraftingDefs.SwampRareResources,
        };
        var highlands = new NemesisRegionDef
        {
            Id = "highlands",
            NameRu = "Крутые нагорья",
            Description = "Скалы, ветробойные сосны и горные форты на террасах; 5 лагерей и горная цитадель.",
            IsImplemented = true,
            UnlockLevel = RegionUnlock.Highlands,
            Camps = new[]
            {
                new NemesisCampSlot { Id = "high_watch", NameRu = "Верхний дозор", X = -46f, Z = -38f },
                new NemesisCampSlot { Id = "high_gate", NameRu = "Горные ворота", X = 54f, Z = 20f },
                new NemesisCampSlot { Id = "high_mine", NameRu = "Рудник", X = -2f, Z = 44f },
                new NemesisCampSlot { Id = "high_monastery", NameRu = "Скит", X = -52f, Z = 14f },
                new NemesisCampSlot { Id = "high_pass", NameRu = "Перевал", X = 46f, Z = -34f },
            },
            Pois = new[]
            {
                new NemesisPoiDef { Index = 0, Name = "Орлиный утёс", X = -16f, Z = -58f },
                new NemesisPoiDef { Index = 1, Name = "Каменная осыпь", X = 28f, Z = -16f },
                new NemesisPoiDef { Index = 2, Name = "Сухое русло", X = -28f, Z = 30f },
                new NemesisPoiDef { Index = 3, Name = "Сосновая гряда", X = 30f, Z = 52f },
                new NemesisPoiDef { Index = 4, Name = "Ледниковая чаша", X = -72f, Z = -56f },
            },
            RemoteSpawns = new[]
            {
                new NemesisPoiDef { Index = 0, Name = "Северный ветробой", X = -76f, Z = -68f },
                new NemesisPoiDef { Index = 1, Name = "Козья тропа", X = -22f, Z = -64f },
                new NemesisPoiDef { Index = 2, Name = "Каменный хаос", X = -78f, Z = 34f },
                new NemesisPoiDef { Index = 3, Name = "Серпантин", X = -80f, Z = 64f },
                new NemesisPoiDef { Index = 4, Name = "Осыпь", X = -48f, Z = 64f },
                new NemesisPoiDef { Index = 5, Name = "Орлиное гнездо", X = 76f, Z = -44f },
                new NemesisPoiDef { Index = 6, Name = "Ветреная седловина", X = 40f, Z = 68f },
                new NemesisPoiDef { Index = 7, Name = "Снежный карниз", X = 78f, Z = 64f },
            },
            CampResources = CraftingDefs.HighlandsCampResources,
            RareResources = CraftingDefs.HighlandsRareResources,
        };
        var underground = new NemesisRegionDef
        {
            Id = "underground",
            NameRu = "Глубокие штольни",
            Description = "Подземелья под корнями леса: рудники, крипты, подземные реки; 5 лагерей и Древний зал верховного полководца.",
            IsImplemented = true,
            UnlockLevel = RegionUnlock.Underground,
            Camps = new[]
            {
                new NemesisCampSlot { Id = "under_adit", NameRu = "Старая штольня", X = -46f, Z = -24f },
                new NemesisCampSlot { Id = "under_barracks", NameRu = "Казармы", X = 40f, Z = -34f },
                new NemesisCampSlot { Id = "under_forge", NameRu = "Кузня", X = 46f, Z = 38f },
                new NemesisCampSlot { Id = "under_crypt", NameRu = "Крипта", X = -44f, Z = 40f },
                new NemesisCampSlot { Id = "under_bridge", NameRu = "Подземный мост", X = 6f, Z = 14f },
            },
            Pois = new[]
            {
                new NemesisPoiDef { Index = 0, Name = "Обвал", X = -17f, Z = -19f },
                new NemesisPoiDef { Index = 1, Name = "Подземное озеро", X = 26f, Z = -45f },
                new NemesisPoiDef { Index = 2, Name = "Забытый алтарь", X = 16f, Z = 20f },
                new NemesisPoiDef { Index = 3, Name = "Затопленный штрек", X = 61f, Z = 55f },
                new NemesisPoiDef { Index = 4, Name = "Кристальный грот", X = -54f, Z = 19f },
            },
            RemoteSpawns = new[]
            {
                new NemesisPoiDef { Index = 0, Name = "Дальний штрек", X = -74f, Z = -64f },
                new NemesisPoiDef { Index = 1, Name = "Затопленный ход", X = 74f, Z = -58f },
                new NemesisPoiDef { Index = 2, Name = "Костяная галерея", X = -76f, Z = 14f },
                new NemesisPoiDef { Index = 3, Name = "Рудная жила", X = -78f, Z = 36f },
                new NemesisPoiDef { Index = 4, Name = "Гулкий колодец", X = -70f, Z = 68f },
                new NemesisPoiDef { Index = 5, Name = "Бездонный колодец", X = 76f, Z = 68f },
                new NemesisPoiDef { Index = 6, Name = "Тёмный тупик", X = 12f, Z = 64f },
                new NemesisPoiDef { Index = 7, Name = "Кристальная жила", X = 74f, Z = 12f },
            },
            CampResources = CraftingDefs.UndergroundCampResources,
            RareResources = CraftingDefs.UndergroundRareResources,
        };
        return new[] { forest, swamp, highlands, underground };
    }

    public static readonly NemesisRegionDef[] Regions = BuildRegions();

    public static NemesisRegionDef Region(string id)
    {
        return Regions.FirstOrDefault(r => r.Id == id) ?? Regions[0];
    }

    public static readonly CaptainArchetypeDef[] Archetypes =
    {
        new()
        {
            Archetype = CaptainArchetype.Knight, Id = "knight", NameRu = "Рыцарь", ShortNameRu = "Рыцарь",
            Description = "Тяжёлый латник с щитом: надёжный блок, таран щитом, стойкость.",
            RetinueArchetypeId = "shieldman", RetinueNameRu = "Латник",
            BaseHealth = 260, BaseDamage = 16, MoveSpeed = 2.6, AttackRange = 2.3, Windup = 0.75, AttackCooldown = 1.5,
            IsRanged = false, MagicResist = 0.15, PreferredAgenda = AgendaType.WarPrep,
            AdaptationPool = new[] { AdaptationType.IronStance, AdaptationType.BonePlates, AdaptationType.LastStand },
            ColorHex = "#6f87a8",
            TacticsHint = "Блокирует щитом, бьёт тараном и серией ударов; на низком HP — стойка насмерть.",
        },
        new()
        {
            Archetype = CaptainArchetype.Duelist, Id = "duelist", NameRu = "Дуэлянт", ShortNameRu = "Дуэлянт",
            Description = "Подвижный копейщик: серии уколов, выпады, внезапные контратаки.",
            RetinueArchetypeId = "spearman", RetinueNameRu = "Копейщик",
            BaseHealth = 190, BaseDamage = 14, MoveSpeed = 3.4, AttackRange = 3.0, Windup = 0.5, AttackCooldown = 1.0,
            IsRanged = false, MagicResist = 0.05, PreferredAgenda = AgendaType.Feud,
            AdaptationPool = new[] { AdaptationType.PhantomStep, AdaptationType.IronStance, AdaptationType.RuneDeaf },
            ColorHex = "#b58b3a",
            TacticsHint = "Двойные уколы, длинный выпад и контратака; на низком HP — танец клинков.",
        },
        new()
        {
            Archetype = CaptainArchetype.Ranger, Id = "ranger", NameRu = "Егерь", ShortNameRu = "Егерь",
            Description = "Лучник и ловчий: залпы, сети, отскоки; предпочитает засады.",
            RetinueArchetypeId = "archer", RetinueNameRu = "Лучник",
            BaseHealth = 160, BaseDamage = 13, MoveSpeed = 3.2, AttackRange = 15.0, Windup = 0.9, AttackCooldown = 1.6,
            IsRanged = true, MagicResist = 0.05, PreferredAgenda = AgendaType.AmbushTroll,
            AdaptationPool = new[] { AdaptationType.PhantomStep, AdaptationType.SpiritWard, AdaptationType.LastStand },
            ColorHex = "#6a9a5b",
            TacticsHint = "Тройной залп, сеть-ловушка и отскок; на низком HP — загонщик.",
        },
        new()
        {
            Archetype = CaptainArchetype.Mage, Id = "mage", NameRu = "Магистр", ShortNameRu = "Магистр",
            Description = "Боевой маг: тяжёлые снаряды, рунный круг, щит и телепорт-рывок.",
            RetinueArchetypeId = "acolyte", RetinueNameRu = "Послушник",
            BaseHealth = 150, BaseDamage = 15, MoveSpeed = 2.8, AttackRange = 14.0, Windup = 1.0, AttackCooldown = 1.7,
            IsRanged = true, MagicResist = 0.35, PreferredAgenda = AgendaType.Ritual,
            AdaptationPool = new[] { AdaptationType.SpellWard, AdaptationType.FireWard, AdaptationType.SpiritWard },
            ColorHex = "#7b63c9",
            TacticsHint = "Тяжёлый снаряд, рунный круг, зеркальный щит и телепорт; на низком HP — отчаяние.",
        },
        new()
        {
            Archetype = CaptainArchetype.Priest, Id = "priest", NameRu = "Жрец-экзорцист", ShortNameRu = "Жрец",
            Description = "Служитель культа: исцеление, благословение, карающая магия.",
            RetinueArchetypeId = "fanatic", RetinueNameRu = "Фанатик",
            BaseHealth = 180, BaseDamage = 13, MoveSpeed = 2.9, AttackRange = 12.0, Windup = 0.9, AttackCooldown = 1.8,
            IsRanged = true, MagicResist = 0.25, PreferredAgenda = AgendaType.Recruit,
            AdaptationPool = new[] { AdaptationType.ConsecratedBlood, AdaptationType.SpellWard, AdaptationType.LastStand },
            ColorHex = "#c8a34a",
            TacticsHint = "Кара, исцеление свиты, благословение и экзорцизм; на низком HP — мученик.",
        },
    };

    public static CaptainArchetypeDef Captain(CaptainArchetype a) => Archetypes[(int)a];

    public static readonly TraitDef[] Traits =
    {
        new() { Trait = TraitType.Proud, NameRu = "Гордый", Description = "Реже отступает (−25% к шансу выживания), наносит +10% урона." },
        new() { Trait = TraitType.Cowardly, NameRu = "Трусливый", Description = "Чаще отступает (+30% к шансу выживания), быстрее бежит (+20% скорости отступления)." },
        new() { Trait = TraitType.Vengeful, NameRu = "Мстительный", Description = "После поражения от тролля наносит ему +15% урона и первым идёт в засаду." },
        new() { Trait = TraitType.Fanatic, NameRu = "Фанатичный", Description = "+20% сопротивления духу, −15% к шансу отступления." },
        new() { Trait = TraitType.Greedy, NameRu = "Жадный", Description = "+15% к шансу отступления; при убийстве троллём даёт +1 редкий ресурс своего архетипа." },
        new() { Trait = TraitType.ColdBlooded, NameRu = "Хладнокровный", Description = "Чаще блокирует (+15%) и атакует быстрее (+10%)." },
    };

    public static TraitDef Trait(TraitType t) => Traits[(int)t];

    public static readonly AdaptationDef[] Adaptations =
    {
        new() { Adaptation = AdaptationType.StoneThroat, NameRu = "Каменное горло", KindRu = "Иммунитет", Description = "«Пожирание живьём» не действует: укус не добивает и не лечит сильнее обычного.", CounterPlay = "Другие способности и оружие." },
        new() { Adaptation = AdaptationType.IronStance, NameRu = "Железная стойка", KindRu = "Контр-поведение", Description = "Не оглушается и не сбивается от шоквейва, прыжка и вихря (урон проходит).", CounterPlay = "Изматывайте уроном." },
        new() { Adaptation = AdaptationType.RuneDeaf, NameRu = "Глухота к рунам", KindRu = "Иммунитет", Description = "Метка «Рунного росчерка» не накладывается.", CounterPlay = "Обычный бой." },
        new() { Adaptation = AdaptationType.FireWard, NameRu = "Обугленная кожа", KindRu = "Сопротивление", Description = "Урон огня −60%, горение не действует.", CounterPlay = "Ближний бой." },
        new() { Adaptation = AdaptationType.SpiritWard, NameRu = "Заклятый", KindRu = "Сопротивление", Description = "Урон духа −60%, замедление не действует.", CounterPlay = "Ближний бой и огонь." },
        new() { Adaptation = AdaptationType.SpellWard, NameRu = "Антимагический оберег", KindRu = "Сопротивление", Description = "Весь магический урон −40%.", CounterPlay = "Ближний бой." },
        new() { Adaptation = AdaptationType.BonePlates, NameRu = "Костяные пластины", KindRu = "Сопротивление", Description = "Физический урон −25%.", CounterPlay = "Магия." },
        new() { Adaptation = AdaptationType.PhantomStep, NameRu = "Призрачный шаг", KindRu = "Контр-поведение", Description = "Урон «Вихря ударов» −70%, его тики не оглушают.", CounterPlay = "Обычные атаки и магия." },
        new() { Adaptation = AdaptationType.LastStand, NameRu = "Последний рубеж", KindRu = "Особое", Description = "Один раз за бой переживает смертельный удар с 25% HP (кроме «Пожирания»).", CounterPlay = "Добить второй раз или съесть." },
        new() { Adaptation = AdaptationType.ConsecratedBlood, NameRu = "Освящённая кровь", KindRu = "Особое", Description = "Восстанавливает 2 HP/с, если его не били 3 с.", CounterPlay = "Не давайте передышки." },
    };

    public static AdaptationDef Adaptation(AdaptationType a) => Adaptations[(int)a];

    public static readonly AgendaDef[] Agendas =
    {
        new() { Agenda = AgendaType.ContestCamp, NameRu = "Схватка за лагерь", Description = "Два капитана без лагеря борются за опустевшую или чужую крепость." },
        new() { Agenda = AgendaType.AmbushTroll, NameRu = "Засада на тролля", Description = "Капитан готовит засаду в глухой точке края и после её завершения становится сильнее." },
        new() { Agenda = AgendaType.ChallengeHolder, NameRu = "Вызов держателю", Description = "Капитан из тени идёт отбивать лагерь у одного из держателей." },
        new() { Agenda = AgendaType.Feud, NameRu = "Распря", Description = "Капитан сводит счёты с другим капитаном из тени." },
        new() { Agenda = AgendaType.WarPrep, NameRu = "Военные приготовления", Description = "Капитан укрепляет лагерь и доспехи (+8% защиты за завершение)." },
        new() { Agenda = AgendaType.Ritual, NameRu = "Ритуал", Description = "Капитан проводит обряд и получает новую адаптацию." },
        new() { Agenda = AgendaType.Recruit, NameRu = "Рекрутинг", Description = "Капитан набирает новых бойцов в свиту (+1 телохранитель)." },
    };

    public static AgendaDef Agenda(AgendaType a) => Agendas[(int)a];

    public static string CampName(string campId)
    {
        return ForestLayout.Camps.FirstOrDefault(c => c.Id == campId)?.Name ?? campId;
    }

    public static int CaptainXpForKill(CaptainState c) => 120 + 60 * (Math.Clamp(c.Rank, 1, 3) - 1);
}

// ===== Состояние =====

public sealed class RelationEntry
{
    public int OtherId { get; set; }
    public RelationKind Kind { get; set; } = RelationKind.Neutral;
    public int Score { get; set; }

    public string LabelRu => RelationLabel(Kind);

    public static string RelationLabel(RelationKind kind) => kind switch
    {
        RelationKind.Rival => "Соперник",
        RelationKind.Ally => "Союзник",
        RelationKind.Enemy => "Враг",
        RelationKind.Debtor => "Должник",
        _ => "Нейтрально",
    };
}

public sealed class MemoryEntry
{
    /// <summary>defeated_by_player | defeated_player | troll_retreated | rival_dead | troll_left | saved_by_player</summary>
    public string Type { get; set; } = "";
    public int Day { get; set; }
    public int OtherId { get; set; } = -1;
    public string Detail { get; set; } = "";
}

public sealed class CaptainState
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string Surname { get; set; } = "";
    public string Epithet { get; set; } = "";
    public CaptainArchetype Archetype { get; set; }
    public CaptainStatus Status { get; set; }
    public string CampId { get; set; } = "";
    public int Rank { get; set; } = 1;
    public List<TraitType> Traits { get; set; } = new();
    public List<AdaptationType> Adaptations { get; set; } = new();
    public Dictionary<int, RelationEntry> Relations { get; set; } = new();
    public List<MemoryEntry> Memory { get; set; } = new();
    public AgendaType Agenda { get; set; }
    public int AgendaDaysLeft { get; set; } = 3;
    public int EventId { get; set; } = -1;
    public int DefeatsSurvived { get; set; }
    public int BonusArmor { get; set; }
    public int ExtraRetinue { get; set; }
    public int ScarLevel { get; set; }
    public bool Known { get; set; }
    /// <summary>Полководец региона (надкапитан): не бежит, погибает от любого летального удара со 100% шансом.</summary>
    public bool IsWarlord { get; set; }
    public int DeathDay { get; set; }
    public string DeathCause { get; set; } = "";
    public string KilledByAbility { get; set; } = "";
    public int SpawnDay { get; set; } = 1;

    public bool IsAlive => Status != CaptainStatus.Dead;
    public bool IsHolder => Status == CaptainStatus.Holder;
    public bool IsShadow => Status == CaptainStatus.InShadow;

    /// <summary>Полное имя без эпитета («Гарен Лис»).</summary>
    public string BaseName => $"{FirstName} {Surname}";
    /// <summary>Отображаемое имя: эпитет заменяет фамилию после изменений («Гарен Пепельный»).</summary>
    public string Name => string.IsNullOrEmpty(Epithet) ? BaseName : $"{FirstName} «{Epithet}»";
    public string ArchetypeNameRu => NemesisDefs.Captain(Archetype).NameRu;
    public string RankRu => IsWarlord ? "Полководец" : Rank switch { 1 => "Младший", 2 => "Старший", _ => "Командор" };

    public bool HasTrait(TraitType t) => Traits.Contains(t);
    public bool HasAdaptation(AdaptationType a) => Adaptations.Contains(a);
    public bool HasMemory(string type) => Memory.Any(m => m.Type == type);
    public int DefeatedPlayerCount => Memory.Count(m => m.Type == "defeated_player");

    public string StatusRu
    {
        get
        {
            if (Status == CaptainStatus.Dead) return "Погиб";
            if (IsWarlord) return "Полководец региона";
            if (Status == CaptainStatus.Holder)
            {
                string camp = NemesisDefs.CampName(CampId);
                return string.IsNullOrEmpty(camp) ? "Держит лагерь" : $"Держит лагерь «{camp}»";
            }
            return "В тени";
        }
    }

    public string CampShortRu => IsWarlord ? "Цитадель" : (Status == CaptainStatus.Holder ? NemesisDefs.CampName(CampId) : "");
}

public sealed class NemesisEventState
{
    public int Id { get; set; }
    public NemesisEventType Type { get; set; }
    public int DayCreated { get; set; }
    public int ExpiresDay { get; set; }
    public string CampId { get; set; } = "";
    public int PoiIndex { get; set; } = -1;
    /// <summary>Индекс удалённого места события (для событий вне лагерей); -1 — не используется.</summary>
    public int RemoteIndex { get; set; } = -1;
    public List<int> Participants { get; set; } = new();
    public bool IsPublic { get; set; }
    public bool Discovered { get; set; }
    public bool Resolved { get; set; }
    public int ResolvedDay { get; set; }
    public string Outcome { get; set; } = "";

    public int DaysLeft(int currentDay) => Math.Max(0, ExpiresDay - currentDay + 1);

    public string TypeRu => Type switch
    {
        NemesisEventType.ContestCamp => "Схватка за лагерь",
        NemesisEventType.ChallengeHolder => "Вызов держателю лагеря",
        NemesisEventType.Ambush => "Засада на тролля",
        NemesisEventType.Feud => "Распря капитанов",
        NemesisEventType.WarPrep => "Военные приготовления",
        NemesisEventType.Ritual => "Ритуал",
        NemesisEventType.Recruit => "Рекрутинг",
        _ => Type.ToString(),
    };

    /// <summary>Короткое название для карты/журнала/подсказок.</summary>
    public string ShortRu => Type switch
    {
        NemesisEventType.ContestCamp => "Схватка за лагерь",
        NemesisEventType.ChallengeHolder => "Вызов держателю",
        NemesisEventType.Ambush => "Засада",
        NemesisEventType.Feud => "Распря",
        NemesisEventType.WarPrep => "Приготовления",
        NemesisEventType.Ritual => "Ритуал",
        NemesisEventType.Recruit => "Рекрутинг",
        _ => Type.ToString(),
    };
}

public sealed class DayReport
{
    public int Day { get; init; }
    public List<string> News { get; init; } = new();
}

// ===== Правила =====

/// <summary>Правила адаптаций, черт и выживания капитанов (чистые функции).</summary>
public static class CaptainRules
{
    public static double RetreatChanceModifier(TraitType trait) => trait switch
    {
        TraitType.Proud => -0.25,
        TraitType.Cowardly => 0.30,
        TraitType.Fanatic => -0.15,
        TraitType.Greedy => 0.15,
        _ => 0.0,
    };

    /// <summary>Шанс, что побеждённый (но не съеденный) капитан успеет сбежать и выжить.</summary>
    public static double SurvivalChance(CaptainState c, string cause)
    {
        if (cause == "devour") return 0.0;
        double p = 0.56;
        foreach (TraitType t in c.Traits) p += RetreatChanceModifier(t);
        p += 0.06 * (Math.Clamp(c.Rank, 1, 3) - 1);
        p -= 0.12 * c.DefeatsSurvived;
        return Math.Clamp(p, 0.05, 0.95);
    }

    public static double DamageMult(CaptainState c)
    {
        double m = 1.0 + 0.15 * (Math.Clamp(c.Rank, 1, 3) - 1);
        if (c.HasTrait(TraitType.Proud)) m *= 1.10;
        if (c.HasTrait(TraitType.Vengeful) && c.HasMemory("defeated_by_player")) m *= 1.15;
        return m;
    }

    public static double AttackSpeedMult(CaptainState c)
    {
        double m = 1.0 + 0.06 * (Math.Clamp(c.Rank, 1, 3) - 1);
        if (c.HasTrait(TraitType.ColdBlooded)) m *= 1.10;
        return m;
    }

    public static double RetreatSpeedMult(CaptainState c) => c.HasTrait(TraitType.Cowardly) ? 1.2 : 1.0;

    public static double BlockChanceBonus(CaptainState c) => c.HasTrait(TraitType.ColdBlooded) ? 0.15 : 0.0;

    public static double HealthMult(CaptainState c) => 1.0 + 0.3 * (Math.Clamp(c.Rank, 1, 3) - 1);

    public static double IncomingDamageMult(CaptainState c) => Math.Pow(0.92, Math.Min(3, c.BonusArmor));

    public static int RetinueCount(CaptainState c) => Math.Min(4, 2 + c.ExtraRetinue);

    /// <summary>Сколько редкого ресурса своего архетипа выпадает с капитана при убийстве игроком.</summary>
    public static int RareDropFor(CaptainState c) => c.HasTrait(TraitType.Greedy) ? 2 : 1;

    /// <summary>Награда ресурсом лагеря за победу над держателем (по рангу: 3/4/5).</summary>
    public static int CampRewardFor(int rank) => Math.Clamp(rank, 1, 3) + 2;

    public static bool IsFireSource(string source) => source is "fire_bolt" or "fire_rune" or "burn";
    public static bool IsSpiritSource(string source) => source is "spirit_bolt" or "spirit_wolf" or "spirit_guardian";

    /// <summary>Смягчение урона адаптациями и чертами. magic — магический/духовный урон; source — id способности.</summary>
    public static double MitigateDamage(CaptainState c, double amount, bool magic, string source)
    {
        double m = IncomingDamageMult(c);
        if (magic)
        {
            m *= 1.0 - NemesisDefs.Captain(c.Archetype).MagicResist;
            if (c.HasAdaptation(AdaptationType.FireWard) && IsFireSource(source)) m *= 0.4;
            if (c.HasAdaptation(AdaptationType.SpiritWard) && IsSpiritSource(source)) m *= 0.4;
            if (c.HasAdaptation(AdaptationType.SpellWard)) m *= 0.6;
            if (c.HasTrait(TraitType.Fanatic) && IsSpiritSource(source)) m *= 0.8;
        }
        else
        {
            if (c.HasAdaptation(AdaptationType.BonePlates)) m *= 0.75;
        }
        if (c.HasAdaptation(AdaptationType.PhantomStep) && source == "flurry") m *= 0.3;
        return Math.Max(0, amount * m);
    }

    public static float MitigateStagger(CaptainState c, float stagger, string source)
    {
        if (stagger <= 0f) return 0f;
        if (c.HasAdaptation(AdaptationType.IronStance) && (source is "shockwave" or "feral_leap" or "flurry")) return 0f;
        if (c.HasAdaptation(AdaptationType.PhantomStep) && source == "flurry") return 0f;
        return stagger;
    }

    public static bool PreventsDeath(CaptainState c, string source)
    {
        return c.HasAdaptation(AdaptationType.LastStand) && source != "devour";
    }

    public static bool BlocksDevour(CaptainState c) => c.HasAdaptation(AdaptationType.StoneThroat);
    public static bool IgnoresBurn(CaptainState c) => c.HasAdaptation(AdaptationType.FireWard);
    public static bool IgnoresSlow(CaptainState c) => c.HasAdaptation(AdaptationType.SpiritWard);
    public static bool IgnoresMark(CaptainState c) => c.HasAdaptation(AdaptationType.RuneDeaf);
    public static bool HasRegen(CaptainState c) => c.HasAdaptation(AdaptationType.ConsecratedBlood);

    /// <summary>Какую адаптацию даёт способность игрока, сыгравшая ключевую роль.</summary>
    public static bool TryMapSourceToAdaptation(string source, out AdaptationType adaptation)
    {
        switch (source)
        {
            case "devour": adaptation = AdaptationType.StoneThroat; return true;
            case "shockwave":
            case "feral_leap": adaptation = AdaptationType.IronStance; return true;
            case "flurry": adaptation = AdaptationType.PhantomStep; return true;
            case "fire_bolt":
            case "fire_rune":
            case "burn": adaptation = AdaptationType.FireWard; return true;
            case "spirit_bolt":
            case "spirit_wolf":
            case "spirit_guardian": adaptation = AdaptationType.SpiritWard; return true;
            case "melee": adaptation = AdaptationType.BonePlates; return true;
            default: adaptation = AdaptationType.LastStand; return false;
        }
    }

    public static string EpithetFor(AdaptationType adaptation) => adaptation switch
    {
        AdaptationType.FireWard => "Пепельный",
        AdaptationType.SpiritWard => "Пустой",
        AdaptationType.SpellWard => "Отмеченный",
        AdaptationType.BonePlates => "Костяной",
        AdaptationType.StoneThroat => "Каменный",
        AdaptationType.IronStance => "Непреклонный",
        AdaptationType.PhantomStep => "Призрачный",
        AdaptationType.LastStand => "Дважды убитый",
        AdaptationType.ConsecratedBlood => "Благословенный",
        AdaptationType.RuneDeaf => "Глухой",
        _ => "Израненный",
    };

    public static string SourceRu(string source) => source switch
    {
        "devour" => "Пожирание",
        "shockwave" => "Удар с шоквейвом",
        "feral_leap" => "Звериный прыжок",
        "flurry" => "Вихрь ударов",
        "fire_rune" => "Огненная руна",
        "fire_bolt" => "Огненный снаряд",
        "spirit_bolt" => "Дух-стрела",
        "spirit_wolf" => "Дух-хранитель",
        "melee" => "Ближний бой",
        "burn" => "Горение",
        _ => source,
    };
}

public static class NemesisNames
{
    public static readonly string[] FirstNames =
    {
        "Гарен", "Родерик", "Альбрехт", "Каспар", "Вальтер", "Годвин", "Эдмунд", "Конрад",
        "Лотарь", "Освальд", "Рейнхард", "Сигурд", "Торвальд", "Ульрих", "Фридрих", "Хельмут",
        "Эгберт", "Бертран", "Гарет", "Дитрих", "Лансель", "Мартин", "Отто", "Руперт",
        "Стефан", "Теодор", "Филипп", "Эрик", "Юлиан", "Якоб",
    };

    public static readonly string[] Surnames =
    {
        "Лис", "Молот", "Ворон", "Дуб", "Волк", "Сокол", "Терн", "Камень",
        "Клинок", "Стрела", "Свеча", "Колокол", "Медведь", "Ручей", "Кремень", "Щит",
    };
}

// ===== Мир Nemesis =====

/// <summary>Мир Nemesis: ростер капитанов (15 слотов), дни, события, память, адаптации. Вся логика детерминирована сидом.</summary>
public sealed class NemesisWorld
{
    public const int MaxRoster = 15;
    public const int InitialRoster = 10;
    public const int EventDurationDays = 3;
    public const int MaxAdaptations = NemesisDefs.AdaptationCap;

    public string RegionId { get; private set; } = "forest";
    public int Seed { get; private set; }
    public DetRandom Rng { get; private set; } = new(1);
    public int Day { get; private set; } = 1;
    public Dictionary<int, CaptainState> Captains { get; private set; } = new();
    public List<NemesisEventState> Events { get; private set; } = new();
    public List<string> LastNews { get; private set; } = new();
    public int LastRestDay { get; private set; } = 1;
    private int _nextCaptainId = 1;
    private int _nextEventId = 1;

    private NemesisWorld() { }

    public static NemesisRegionDef RegionDef(string regionId) => NemesisDefs.Region(regionId);

    public static NemesisWorld CreateNew(int seed, string regionId = "forest")
    {
        var world = new NemesisWorld { Seed = seed, RegionId = regionId };
        ulong s = (ulong)(uint)seed * 0x9E3779B97F4A7C15UL + 0x123456789ABCDEFUL;
        world.Rng = new DetRandom(s);
        world.Day = 1;
        world.LastRestDay = 1;
        world.GenerateInitialRoster();
        return world;
    }

    public NemesisRegionDef Region => NemesisDefs.Region(RegionId);

    public int AliveCount => Captains.Values.Count(c => c.IsAlive);
    public int ShadowCount => Captains.Values.Count(c => c.IsAlive && c.Status == CaptainStatus.InShadow);
    public int HolderCount => Captains.Values.Count(c => c.IsAlive && c.Status == CaptainStatus.Holder);
    public int DeadCount => Captains.Values.Count(c => !c.IsAlive);
    public int CountKnownAlive() => Captains.Values.Count(c => c.IsAlive && (c.Known || c.IsHolder));

    public CaptainState HolderOf(string campId)
    {
        return Captains.Values.FirstOrDefault(c => c.IsAlive && c.Status == CaptainStatus.Holder && c.CampId == campId);
    }

    public IEnumerable<NemesisEventState> GetActiveEvents()
    {
        return Events.Where(e => !e.Resolved && Day >= e.DayCreated && Day <= e.ExpiresDay);
    }

    public IEnumerable<NemesisEventState> GetKnownActiveEvents()
    {
        return GetActiveEvents().Where(e => e.IsPublic || e.Discovered);
    }

    public NemesisEventState GetEvent(int id) => Events.FirstOrDefault(e => e.Id == id);

    /// <summary>Есть ли незавершённое (включая запланированные) событие в этом лагере. Максимум 1 событие на лагерь.</summary>
    public bool HasEventAtCamp(string campId) => !string.IsNullOrEmpty(campId) && Events.Any(e => !e.Resolved && e.CampId == campId);

    /// <summary>Занято ли удалённое место события (максимум 1 событие на место).</summary>
    public bool HasEventAtRemote(int remoteIndex) => remoteIndex >= 0 && Events.Any(e => !e.Resolved && e.RemoteIndex == remoteIndex);

    public bool IsBattleEvent(NemesisEventType type) => type is NemesisEventType.ContestCamp or NemesisEventType.Feud or NemesisEventType.ChallengeHolder;

    /// <summary>Точка мира, где происходит событие (лагерь или удалённое место).</summary>
    public bool TryEventPoint(NemesisEventState ev, out float x, out float z)
    {
        x = 0f;
        z = 0f;
        if (ev == null) return false;
        if (!string.IsNullOrEmpty(ev.CampId))
        {
            foreach (CampDef camp in ForestLayout.Camps)
            {
                if (camp.Id == ev.CampId) { x = camp.X; z = camp.Z; return true; }
            }
            return false;
        }
        if (ev.RemoteIndex >= 0 && ev.RemoteIndex < Region.RemoteSpawns.Length)
        {
            NemesisPoiDef p = Region.RemoteSpawns[ev.RemoteIndex];
            x = p.X;
            z = p.Z;
            return true;
        }
        if (ev.PoiIndex >= 0 && ev.PoiIndex < Region.Pois.Length)
        {
            NemesisPoiDef p = Region.Pois[ev.PoiIndex];
            x = p.X;
            z = p.Z;
            return true;
        }
        return false;
    }

    /// <summary>Короткое название места события (без кавычек).</summary>
    public string EventPlaceName(NemesisEventState ev)
    {
        if (ev == null) return "";
        if (!string.IsNullOrEmpty(ev.CampId)) return NemesisDefs.CampName(ev.CampId);
        if (ev.RemoteIndex >= 0 && ev.RemoteIndex < Region.RemoteSpawns.Length) return Region.RemoteSpawns[ev.RemoteIndex].Name;
        if (ev.PoiIndex >= 0 && ev.PoiIndex < Region.Pois.Length) return Region.Pois[ev.PoiIndex].Name;
        return Region.NameRu;
    }

    public NemesisEventState GetActiveEventForCaptain(int captainId)
    {
        return Events.FirstOrDefault(e => !e.Resolved && Day >= e.DayCreated && Day <= e.ExpiresDay && e.Participants.Contains(captainId));
    }

    public NemesisEventState GetPendingEventForCaptain(int captainId)
    {
        return Events.FirstOrDefault(e => !e.Resolved && e.DayCreated <= Day && e.Participants.Contains(captainId));
    }

    /// <summary>Событие, в котором капитан участвует (включая запланированные на будущие дни).</summary>
    public bool HasAnyEvent(int captainId)
    {
        return Events.Any(e => !e.Resolved && e.Participants.Contains(captainId));
    }

    // ===== Генерация =====

    private void GenerateInitialRoster()
    {
        NemesisCampSlot[] camps = Region.Camps;
        var order = new List<CaptainArchetype>
        {
            CaptainArchetype.Knight, CaptainArchetype.Duelist, CaptainArchetype.Ranger, CaptainArchetype.Mage, CaptainArchetype.Priest,
        };
        Rng.Shuffle(order);
        for (int i = 0; i < camps.Length && i < order.Count; i++)
        {
            CaptainState c = CreateCaptain(order[i], CaptainStatus.Holder, camps[i].Id, 1, true);
            Captains[c.Id] = c;
        }
        // В тени — по одному капитану каждого архетипа (в случайном порядке), остальные прибывают со днями.
        var shadowArchetypes = new List<CaptainArchetype>(order);
        Rng.Shuffle(shadowArchetypes);
        int shadowCount = Math.Min(InitialRoster - camps.Length, shadowArchetypes.Count);
        for (int i = 0; i < shadowCount; i++)
        {
            CaptainState c = CreateCaptain(shadowArchetypes[i], CaptainStatus.InShadow, "", 1, false);
            Captains[c.Id] = c;
        }
        GenerateRelations();
        foreach (CaptainState c in Captains.Values) AssignNewAgenda(c);
    }

    private CaptainState CreateCaptain(CaptainArchetype archetype, CaptainStatus status, string campId, int rank, bool known)
    {
        var used = new HashSet<string>(Captains.Values.Select(c => c.BaseName));
        string first, surname, name;
        int guard = 0;
        do
        {
            first = NemesisNames.FirstNames[Rng.Next(NemesisNames.FirstNames.Length)];
            surname = NemesisNames.Surnames[Rng.Next(NemesisNames.Surnames.Length)];
            name = first + " " + surname;
        } while (used.Contains(name) && ++guard < 200);

        var traits = new List<TraitType>();
        int t1 = Rng.Next(6);
        int t2 = (t1 + 1 + Rng.Next(5)) % 6;
        traits.Add((TraitType)t1);
        traits.Add((TraitType)t2);

        return new CaptainState
        {
            Id = _nextCaptainId++,
            FirstName = first,
            Surname = surname,
            Archetype = archetype,
            Status = status,
            CampId = campId,
            Rank = rank,
            Traits = traits,
            Known = known,
            SpawnDay = Day,
        };
    }

    private void GenerateRelations()
    {
        var ids = Captains.Keys.OrderBy(x => x).ToList();
        for (int i = 0; i < ids.Count; i++)
        {
            for (int j = i + 1; j < ids.Count; j++)
            {
                if (!Rng.Chance(0.62)) continue;
                double roll = Rng.NextDouble();
                RelationKind kind;
                if (roll < 0.34) kind = RelationKind.Rival;
                else if (roll < 0.54) kind = RelationKind.Ally;
                else if (roll < 0.68) kind = RelationKind.Enemy;
                else if (roll < 0.80) kind = RelationKind.Debtor;
                else kind = RelationKind.Neutral;
                int score = kind switch
                {
                    RelationKind.Rival => -Rng.Range(10, 55),
                    RelationKind.Enemy => -Rng.Range(40, 90),
                    RelationKind.Ally => Rng.Range(20, 70),
                    RelationKind.Debtor => Rng.Range(-10, 25),
                    _ => Rng.Range(-15, 16),
                };
                SetRelation(ids[i], ids[j], kind, score);
            }
        }
    }

    private void SetRelation(int a, int b, RelationKind kind, int score)
    {
        if (a == b || !Captains.ContainsKey(a) || !Captains.ContainsKey(b)) return;
        Captains[a].Relations[b] = new RelationEntry { OtherId = b, Kind = kind, Score = score };
        Captains[b].Relations[a] = new RelationEntry { OtherId = a, Kind = kind, Score = score };
    }

    private void AdjustRelation(int a, int b, int delta)
    {
        if (a == b || !Captains.ContainsKey(a) || !Captains.ContainsKey(b)) return;
        if (!Captains[a].Relations.TryGetValue(b, out RelationEntry ra))
        {
            SetRelation(a, b, RelationKind.Neutral, 0);
            ra = Captains[a].Relations[b];
        }
        RelationEntry rb = Captains[b].Relations[a];
        ra.Score = Math.Clamp(ra.Score + delta, -100, 100);
        rb.Score = ra.Score;
        RelationKind kind = ra.Score <= -60 ? RelationKind.Enemy : ra.Score <= -20 ? RelationKind.Rival : ra.Score >= 40 ? RelationKind.Ally : RelationKind.Neutral;
        if ((ra.Kind == RelationKind.Debtor || rb.Kind == RelationKind.Debtor) && ra.Score >= -20 && ra.Score < 40) kind = RelationKind.Debtor;
        ra.Kind = kind;
        rb.Kind = kind;
    }

    private void AssignNewAgenda(CaptainState c)
    {
        var options = new List<AgendaType>();
        CaptainArchetypeDef def = NemesisDefs.Captain(c.Archetype);
        if (c.Status == CaptainStatus.Holder)
        {
            options.Add(AgendaType.WarPrep);
            options.Add(AgendaType.Ritual);
            options.Add(AgendaType.Recruit);
            if (def.PreferredAgenda == AgendaType.WarPrep || def.PreferredAgenda == AgendaType.Ritual || def.PreferredAgenda == AgendaType.Recruit)
            {
                if (Rng.Chance(0.45)) { c.Agenda = def.PreferredAgenda; c.AgendaDaysLeft = Rng.Range(2, 5); return; }
            }
        }
        else
        {
            options.Add(AgendaType.AmbushTroll);
            if (Captains.Values.Any(o => o.IsAlive && o.Status == CaptainStatus.Holder && !HasAnyEvent(o.Id))) options.Add(AgendaType.ChallengeHolder);
            if (Captains.Values.Any(o => o.Id != c.Id && o.IsAlive && o.Status == CaptainStatus.InShadow && !HasAnyEvent(o.Id))) options.Add(AgendaType.Feud);
            options.Add(AgendaType.Ritual);
            options.Add(AgendaType.Recruit);
            if (options.Contains(def.PreferredAgenda) && Rng.Chance(0.45))
            {
                c.Agenda = def.PreferredAgenda;
                c.AgendaDaysLeft = Rng.Range(2, 5);
                return;
            }
        }
        c.Agenda = Rng.Pick(options);
        c.AgendaDaysLeft = Rng.Range(2, 5);
    }

    private int LeastRepresentedArchetype()
    {
        int[] counts = new int[5];
        foreach (CaptainState c in Captains.Values)
        {
            if (c.IsAlive) counts[(int)c.Archetype]++;
        }
        int min = counts.Min();
        var candidates = new List<int>();
        for (int i = 0; i < 5; i++) if (counts[i] == min) candidates.Add(i);
        return Rng.Pick(candidates);
    }

    private CaptainState ReplenishOne()
    {
        CaptainArchetype arch = (CaptainArchetype)LeastRepresentedArchetype();
        CaptainState c = CreateCaptain(arch, CaptainStatus.InShadow, "", 1, false);
        Captains[c.Id] = c;
        var others = Captains.Values.Where(o => o.Id != c.Id && o.IsAlive).ToList();
        if (others.Count > 0)
        {
            for (int k = 0; k < Math.Min(2, others.Count); k++)
            {
                CaptainState other = Rng.Pick(others);
                if (other.Id == c.Id || c.Relations.ContainsKey(other.Id)) continue;
                RelationKind kind = Rng.Chance(0.5) ? RelationKind.Rival : RelationKind.Neutral;
                SetRelation(c.Id, other.Id, kind, kind == RelationKind.Rival ? -Rng.Range(10, 45) : Rng.Range(-10, 20));
            }
        }
        AssignNewAgenda(c);
        return c;
    }

    // ===== День =====

    public DayReport AdvanceDay()
    {
        Day++;
        var news = new List<string>();
        LastNews = news;
        LastRestDay = Day;

        // 1. Просроченные события разрешаются симуляцией (игрок не вмешался).
        foreach (NemesisEventState ev in Events.Where(e => !e.Resolved && Day > e.ExpiresDay).OrderBy(e => e.Id).ToList())
        {
            SimulateExpiredEvent(ev, news);
        }

        // 2. Пополнение ростера: по одному новому капитану из тени за отдых, пока слотов меньше 15.
        if (AliveCount < MaxRoster)
        {
            CaptainState newbie = ReplenishOne();
            news.Add($"{Region.NameRu}: в тени объявился новый капитан — {newbie.ArchetypeNameRu} ({newbie.RankRu}).");
        }

        // 3. Схватки за опустевшие лагеря.
        EnsureVacantCampContests(news);

        // 4. Агенды капитанов, не занятых в событиях.
        foreach (CaptainState c in Captains.Values.Where(c => c.IsAlive && !HasAnyEvent(c.Id)).OrderBy(c => c.Id).ToList())
        {
            if (!c.IsAlive || HasAnyEvent(c.Id)) continue;
            c.AgendaDaysLeft--;
            if (c.AgendaDaysLeft <= 0)
            {
                if (!TryStartAgendaEvent(c, news))
                {
                    AssignNewAgenda(c);
                    c.AgendaDaysLeft = 2;
                }
            }
        }

        // 5. Чистка старых разрешённых событий.
        var resolved = Events.Where(e => e.Resolved).OrderByDescending(e => e.Id).ToList();
        if (resolved.Count > 40)
        {
            var drop = resolved.Skip(40).Select(e => e.Id).ToHashSet();
            Events.RemoveAll(e => drop.Contains(e.Id));
        }
        return new DayReport { Day = Day, News = news };
    }

    private void EnsureVacantCampContests(List<string> news)
    {
        foreach (NemesisCampSlot camp in Region.Camps)
        {
            if (HolderOf(camp.Id) != null) continue;
            bool already = Events.Any(e => !e.Resolved && e.CampId == camp.Id && (e.Type == NemesisEventType.ContestCamp || e.Type == NemesisEventType.ChallengeHolder));
            if (already) continue;
            TryScheduleContestEvent(camp.Id, Day, EventDurationDays, -1, news);
        }
    }

    private NemesisEventState TryScheduleContestEvent(string campId, int dayCreated, int durationDays, int preferCaptainId, List<string> news)
    {
        // Максимум одно событие на лагерь (включая уже запланированные на будущие дни).
        if (HasEventAtCamp(campId)) return null;
        var candidates = Captains.Values
            .Where(c => c.IsAlive && c.Status == CaptainStatus.InShadow && !HasAnyEvent(c.Id))
            .OrderBy(c => c.Id).ToList();
        if (candidates.Count < 2) return null;
        CaptainState a;
        if (preferCaptainId >= 0 && candidates.Any(c => c.Id == preferCaptainId)) a = candidates.First(c => c.Id == preferCaptainId);
        else a = Rng.Pick(candidates);
        var others = candidates.Where(c => c.Id != a.Id).ToList();
        // Предпочитаем соперника/врага.
        CaptainState b = others.OrderBy(o => a.Relations.TryGetValue(o.Id, out RelationEntry r) ? r.Score : 0).First();
        if (Rng.Chance(0.35)) b = Rng.Pick(others);

        var ev = new NemesisEventState
        {
            Id = _nextEventId++,
            Type = NemesisEventType.ContestCamp,
            DayCreated = dayCreated,
            ExpiresDay = dayCreated + durationDays - 1,
            CampId = campId,
            PoiIndex = -1,
            RemoteIndex = -1,
            Participants = new List<int> { a.Id, b.Id },
            IsPublic = true,
            Discovered = true,
        };
        Events.Add(ev);
        a.EventId = ev.Id;
        b.EventId = ev.Id;
        a.Known = true;
        b.Known = true;
        news?.Add($"Схватка за лагерь «{NemesisDefs.CampName(campId)}»: {a.Name} против {b.Name}.");
        return ev;
    }

    /// <summary>Свободное удалённое место для события вне лагеря (не занятое другим активным событием); -1 — свободных нет.</summary>
    private int PickFreeRemoteSpawn()
    {
        NemesisPoiDef[] spots = Region.RemoteSpawns;
        if (spots == null || spots.Length == 0) return -1;
        var free = new List<int>();
        for (int i = 0; i < spots.Length; i++)
        {
            if (!HasEventAtRemote(i)) free.Add(i);
        }
        return free.Count == 0 ? -1 : Rng.Pick(free);
    }

    private bool TryStartAgendaEvent(CaptainState c, List<string> news)
    {
        if (HasAnyEvent(c.Id)) return false;
        CaptainArchetypeDef def = NemesisDefs.Captain(c.Archetype);

        if (c.Status == CaptainStatus.Holder)
        {
            // Максимум 1 событие на лагерь.
            if (HasEventAtCamp(c.CampId)) return false;
            AgendaType agenda = c.Agenda;
            if (agenda != AgendaType.WarPrep && agenda != AgendaType.Ritual && agenda != AgendaType.Recruit) agenda = AgendaType.WarPrep;
            NemesisEventType type = agenda switch
            {
                AgendaType.Ritual => NemesisEventType.Ritual,
                AgendaType.Recruit => NemesisEventType.Recruit,
                _ => NemesisEventType.WarPrep,
            };
            AddEvent(new NemesisEventState
            {
                Type = type,
                DayCreated = Day,
                ExpiresDay = Day + EventDurationDays - 1,
                CampId = c.CampId,
                RemoteIndex = -1,
                Participants = new List<int> { c.Id },
                IsPublic = true,
                Discovered = true,
            });
            c.Known = true;
            news?.Add($"{c.Name} ({def.NameRu}) в лагере «{NemesisDefs.CampName(c.CampId)}»: {NemesisDefs.Agenda(agenda).NameRu.ToLowerInvariant()}.");
            return true;
        }

        // События вне лагерей разыгрываются только в удалённых урочищах (по одному событию на место).
        switch (c.Agenda)
        {
            case AgendaType.AmbushTroll:
            {
                int remote = PickFreeRemoteSpawn();
                if (remote < 0) return false;
                string place = Region.RemoteSpawns[remote].Name;
                AddEvent(new NemesisEventState
                {
                    Type = NemesisEventType.Ambush, DayCreated = Day, ExpiresDay = Day + EventDurationDays - 1,
                    CampId = "", RemoteIndex = remote, Participants = new List<int> { c.Id }, IsPublic = false, Discovered = false,
                });
                news?.Add($"Слухи: в урочище «{place}» видели вооружённых людей.");
                return true;
            }
            case AgendaType.ChallengeHolder:
            {
                var holders = Captains.Values.Where(h => h.IsAlive && h.Status == CaptainStatus.Holder && !HasAnyEvent(h.Id) && !HasEventAtCamp(h.CampId)).ToList();
                if (holders.Count == 0) return false;
                CaptainState holder = holders.OrderBy(h => c.Relations.TryGetValue(h.Id, out RelationEntry r) ? r.Score : 0).First();
                if (holders.Count > 1 && Rng.Chance(0.3)) holder = Rng.Pick(holders);
                AddEvent(new NemesisEventState
                {
                    Type = NemesisEventType.ChallengeHolder, DayCreated = Day, ExpiresDay = Day + EventDurationDays - 1,
                    CampId = holder.CampId, RemoteIndex = -1, Participants = new List<int> { c.Id, holder.Id }, IsPublic = true, Discovered = true,
                });
                c.Known = true;
                holder.Known = true;
                news?.Add($"{c.Name} бросает вызов: {holder.Name} в лагере «{NemesisDefs.CampName(holder.CampId)}».");
                return true;
            }
            case AgendaType.Feud:
            {
                var others = Captains.Values.Where(o => o.IsAlive && o.Id != c.Id && o.Status == CaptainStatus.InShadow && !HasAnyEvent(o.Id)).ToList();
                if (others.Count == 0) return false;
                int remote = PickFreeRemoteSpawn();
                if (remote < 0) return false;
                string place = Region.RemoteSpawns[remote].Name;
                CaptainState other = others.OrderBy(o => c.Relations.TryGetValue(o.Id, out RelationEntry r) ? r.Score : 0).First();
                AddEvent(new NemesisEventState
                {
                    Type = NemesisEventType.Feud, DayCreated = Day, ExpiresDay = Day + EventDurationDays - 1,
                    CampId = "", RemoteIndex = remote, Participants = new List<int> { c.Id, other.Id }, IsPublic = false, Discovered = false,
                });
                news?.Add($"Слухи: в урочище «{place}» сходятся в схватке двое неизвестных.");
                return true;
            }
            case AgendaType.Ritual:
            case AgendaType.Recruit:
            {
                int remote = PickFreeRemoteSpawn();
                if (remote < 0) return false;
                string place = Region.RemoteSpawns[remote].Name;
                NemesisEventType type = c.Agenda == AgendaType.Ritual ? NemesisEventType.Ritual : NemesisEventType.Recruit;
                AddEvent(new NemesisEventState
                {
                    Type = type, DayCreated = Day, ExpiresDay = Day + EventDurationDays - 1,
                    CampId = "", RemoteIndex = remote, Participants = new List<int> { c.Id }, IsPublic = false, Discovered = false,
                });
                news?.Add(c.Agenda == AgendaType.Ritual
                    ? $"Слухи: в урочище «{place}» кто-то проводит обряд."
                    : $"Слухи: в урочище «{place}» вербуют людей в отряд.");
                return true;
            }
        }
        return false;
    }

    private void AddEvent(NemesisEventState ev)
    {
        ev.Id = _nextEventId++;
        Events.Add(ev);
        foreach (int pid in ev.Participants)
        {
            if (Captains.TryGetValue(pid, out CaptainState c) && c.IsAlive) c.EventId = ev.Id;
        }
    }

    private void SimulateExpiredEvent(NemesisEventState ev, List<string> news)
    {
        if (ev.Resolved) return;
        ev.Resolved = true;
        ev.ResolvedDay = Day;
        foreach (int pid in ev.Participants)
        {
            if (Captains.TryGetValue(pid, out CaptainState p) && p.EventId == ev.Id) p.EventId = -1;
        }

        if (ev.Participants.Count >= 2)
        {
            CaptainState a = Captains.TryGetValue(ev.Participants[0], out CaptainState ca) ? ca : null;
            CaptainState b = Captains.TryGetValue(ev.Participants[1], out CaptainState cb) ? cb : null;
            if (a == null || b == null) { ev.Outcome = "Никто не победил"; return; }
            if (!a.IsAlive || !b.IsAlive)
            {
                CaptainState survivor = a.IsAlive ? a : (b.IsAlive ? b : null);
                if (survivor != null)
                {
                    GrantEventVictory(ev, survivor);
                    ev.Outcome = $"{survivor.Name} побеждает";
                    news.Add(ev.Outcome + ".");
                }
                else ev.Outcome = "Никто не победил";
                return;
            }
            double sa = EventScore(a, ev);
            double sb = EventScore(b, ev);
            bool aWins = Rng.NextDouble() * (sa + sb) < sa;
            CaptainState winner = aWins ? a : b;
            CaptainState loser = aWins ? b : a;

            // Проигравший: шанс выжить и уйти в тень (без вмешательства игрока шанс выше — успевает отступить).
            double surviveChance = 0.5;
            foreach (TraitType t in loser.Traits) surviveChance += CaptainRules.RetreatChanceModifier(t) * 0.6;
            bool loserSurvives = Rng.Chance(Math.Clamp(surviveChance, 0.15, 0.9));
            bool loserWasHolder = loser.Status == CaptainStatus.Holder || (ev.CampId.Length > 0 && loser.CampId == ev.CampId);
            if (loserWasHolder) loser.CampId = "";
            loser.Status = loserSurvives ? CaptainStatus.InShadow : CaptainStatus.Dead;
            if (!loserSurvives)
            {
                loser.DeathDay = Day;
                loser.DeathCause = "схватка капитанов";
                loser.KilledByAbility = "";
                loser.Known = true;
            }
            else
            {
                loser.DefeatsSurvived++;
                loser.ScarLevel++;
                if (loser.Rank < 3) loser.Rank++;
                loser.Epithet = loser.Epithet.Length > 0 ? loser.Epithet : "Отступивший";
                loser.Memory.Add(new MemoryEntry { Type = "lost_fight", Day = Day, OtherId = winner.Id, Detail = ev.TypeRu });
            }
            GrantEventVictory(ev, winner);
            AdjustRelation(a.Id, b.Id, -25);
            ev.Outcome = $"{winner.Name} победил {loser.Name}" + (loserSurvives ? " (тот ушёл в тень)" : " (тот погиб)");
            if (ev.IsPublic || ev.Discovered) news.Add(ev.Outcome + ".");
            if (winner.IsAlive) AssignNewAgenda(winner);
            if (loser.IsAlive) AssignNewAgenda(loser);
            return;
        }

        // Один участник: агенда выполнена (или сорвана, если капитан выбыл).
        CaptainState c = ev.Participants.Count > 0 && Captains.TryGetValue(ev.Participants[0], out CaptainState cc) ? cc : null;
        if (c == null || !c.IsAlive)
        {
            ev.Outcome = "сорвано";
            return;
        }
        string result = ApplyAgendaReward(ev.Type, c);
        ev.Outcome = result;
        if (ev.IsPublic || ev.Discovered) news.Add($"{c.Name}: {result}.");
        AssignNewAgenda(c);
    }

    private double EventScore(CaptainState c, NemesisEventState ev)
    {
        double s = 10 + c.Rank * 12 + c.Adaptations.Count * 6 + c.BonusArmor * 4 + c.ExtraRetinue * 2;
        if (c.HasTrait(TraitType.Proud)) s += 6;
        if (c.HasTrait(TraitType.ColdBlooded)) s += 5;
        if (c.HasTrait(TraitType.Fanatic)) s += 4;
        if (c.HasTrait(TraitType.Vengeful)) s += 3;
        if (c.HasTrait(TraitType.Cowardly)) s -= 5;
        foreach (CaptainState other in Captains.Values)
        {
            if (other.Id == c.Id || !other.IsAlive) continue;
            if (!c.Relations.TryGetValue(other.Id, out RelationEntry r)) continue;
            if (r.Kind == RelationKind.Ally && !ev.Participants.Contains(other.Id)) s += 3;
        }
        return Math.Max(1, s);
    }

    private void GrantEventVictory(NemesisEventState ev, CaptainState winner)
    {
        if (ev.Type == NemesisEventType.ContestCamp || ev.Type == NemesisEventType.ChallengeHolder)
        {
            if (ev.CampId.Length > 0)
            {
                foreach (CaptainState h in Captains.Values.Where(x => x.IsAlive && x.Status == CaptainStatus.Holder && x.CampId == ev.CampId && x.Id != winner.Id))
                {
                    h.Status = CaptainStatus.InShadow;
                    h.CampId = "";
                }
                winner.Status = CaptainStatus.Holder;
                winner.CampId = ev.CampId;
                winner.Known = true;
            }
        }
        if (winner.Rank < 3) winner.Rank++;
        else winner.BonusArmor = Math.Min(3, winner.BonusArmor + 1);
    }

    private string ApplyAgendaReward(NemesisEventType type, CaptainState c)
    {
        switch (type)
        {
            case NemesisEventType.WarPrep:
                c.BonusArmor = Math.Min(3, c.BonusArmor + 1);
                return "укрепляет лагерь (+8% защиты)";
            case NemesisEventType.Ritual:
            {
                CaptainArchetypeDef def = NemesisDefs.Captain(c.Archetype);
                AdaptationType pick = def.AdaptationPool.FirstOrDefault(a => !c.HasAdaptation(a));
                if (!def.AdaptationPool.Any(a => !c.HasAdaptation(a))) pick = def.AdaptationPool[0];
                AddAdaptation(c, pick);
                return $"получает адаптацию «{NemesisDefs.Adaptation(pick).NameRu}»";
            }
            case NemesisEventType.Recruit:
                c.ExtraRetinue = Math.Min(2, c.ExtraRetinue + 1);
                return "набирает новых бойцов в свиту";
            case NemesisEventType.Ambush:
            {
                if (c.Rank < 3) c.Rank++;
                else c.BonusArmor = Math.Min(3, c.BonusArmor + 1);
                return "готовит засаду и набирается опыта";
            }
            case NemesisEventType.Feud:
            {
                if (c.Rank < 3) c.Rank++;
                return "выходит победителем из распри";
            }
            default:
                return "действует";
        }
    }

    public static void AddAdaptation(CaptainState c, AdaptationType adaptation)
    {
        c.Adaptations.Remove(adaptation);
        while (c.Adaptations.Count >= MaxAdaptations) c.Adaptations.RemoveAt(0);
        c.Adaptations.Add(adaptation);
    }

    // ===== Результаты боёв =====

    /// <summary>Проверка выживания побеждённого капитана (детерминированная, использует ГПСЧ мира).</summary>
    public bool RollSurvival(int captainId, string cause)
    {
        if (!Captains.TryGetValue(captainId, out CaptainState c) || !c.IsAlive) return false;
        double chance = CaptainRules.SurvivalChance(c, cause);
        return Rng.Chance(chance);
    }

    /// <summary>Капитан убит (игроком или в схватке). Возвращает список новостей.</summary>
    public List<string> OnCaptainKilled(int captainId, string cause, string killingAbility, List<string> topSources, bool byPlayer = true)
    {
        var news = new List<string>();
        if (!Captains.TryGetValue(captainId, out CaptainState c) || !c.IsAlive) return news;
        bool wasHolder = c.Status == CaptainStatus.Holder;
        string oldCamp = c.CampId;
        string oldName = c.Name;

        c.Status = CaptainStatus.Dead;
        c.DeathDay = Day;
        c.DeathCause = string.IsNullOrEmpty(cause) ? "убит" : cause;
        c.KilledByAbility = killingAbility ?? "";
        c.CampId = "";
        c.EventId = -1;
        c.Known = true;
        if (c.AgendaDaysLeft > 0) c.AgendaDaysLeft = 0;

        if (byPlayer)
            news.Add($"{oldName} ({c.ArchetypeNameRu}, {c.RankRu}) погиб.");
        else
            news.Add($"{oldName} ({c.ArchetypeNameRu}, {c.RankRu}) пал в схватке.");

        // Память соперников.
        foreach (CaptainState other in Captains.Values.Where(o => o.IsAlive && o.Relations.TryGetValue(captainId, out RelationEntry r) && r.Kind == RelationKind.Rival))
        {
            other.Memory.Add(new MemoryEntry { Type = "rival_dead", Day = Day, OtherId = captainId, Detail = oldName });
        }

        bool campHandledByEvent = false;
        NemesisEventState ev = GetPendingEventForCaptain(captainId);
        if (ev != null && !ev.Resolved)
        {
            campHandledByEvent = ResolveAfterParticipantDown(ev, c, news);
        }

        if (wasHolder && oldCamp.Length > 0 && HolderOf(oldCamp) == null && !campHandledByEvent)
        {
            TryScheduleContestEvent(oldCamp, Day + 1, EventDurationDays, -1, news);
        }
        return news;
    }

    /// <summary>Капитан сбежал (выжил после поражения) — разительные изменения: эпитет, шрам, адаптация, черта, ранг; лагерь потерян.</summary>
    public List<string> OnCaptainEscaped(int captainId, List<string> topSources)
    {
        var news = new List<string>();
        if (!Captains.TryGetValue(captainId, out CaptainState c) || !c.IsAlive) return news;
        bool wasHolder = c.Status == CaptainStatus.Holder;
        string oldCamp = c.CampId;
        string oldName = c.Name;

        c.DefeatsSurvived++;
        c.ScarLevel++;
        c.Known = true;
        if (c.Rank < 3) c.Rank++;
        else c.BonusArmor = Math.Min(3, c.BonusArmor + 1);

        // Характер меняется: становится мстительным.
        if (!c.HasTrait(TraitType.Vengeful))
        {
            if (c.Traits.Count >= NemesisDefs.TraitCount)
            {
                int replaceIdx = c.Traits.FindIndex(t => t != TraitType.Vengeful);
                if (replaceIdx < 0) replaceIdx = 0;
                c.Traits[replaceIdx] = TraitType.Vengeful;
            }
            else c.Traits.Add(TraitType.Vengeful);
        }

        // Адаптация от способностей, сыгравших ключевую роль.
        AdaptationType? chosen = null;
        if (topSources != null)
        {
            foreach (string src in topSources)
            {
                if (CaptainRules.TryMapSourceToAdaptation(src, out AdaptationType mapped) && !c.HasAdaptation(mapped)) { chosen = mapped; break; }
            }
            if (chosen == null)
            {
                foreach (string src in topSources)
                {
                    if (CaptainRules.TryMapSourceToAdaptation(src, out AdaptationType mapped)) { chosen = mapped; break; }
                }
            }
        }
        if (chosen == null)
        {
            CaptainArchetypeDef def = NemesisDefs.Captain(c.Archetype);
            chosen = def.AdaptationPool.FirstOrDefault(a => !c.HasAdaptation(a));
            if (!def.AdaptationPool.Any(a => !c.HasAdaptation(a))) chosen = def.AdaptationPool[0];
        }
        AdaptationType adapt = chosen.Value;
        AddAdaptation(c, adapt);
        c.Epithet = CaptainRules.EpithetFor(adapt);
        string used = topSources != null && topSources.Count > 0 ? string.Join(",", topSources.Take(4)) : "";
        c.Memory.Add(new MemoryEntry { Type = "defeated_by_player", Day = Day, Detail = adapt + (used.Length > 0 ? ":" + used : "") });
        if (used.Length > 0)
        {
            c.Memory.Add(new MemoryEntry { Type = "troll_abilities", Day = Day, Detail = used });
        }

        string changedName = c.Name;
        news.Add($"{oldName} выжил и изменился: теперь он {changedName}, {c.ArchetypeNameRu}, {c.RankRu}, адаптация «{NemesisDefs.Adaptation(adapt).NameRu}».");

        if (wasHolder)
        {
            c.Status = CaptainStatus.InShadow;
            c.CampId = "";
        }

        bool campHandledByEvent = false;
        NemesisEventState ev = GetPendingEventForCaptain(captainId);
        if (ev != null && !ev.Resolved)
        {
            campHandledByEvent = ResolveAfterParticipantDown(ev, c, news);
        }
        if (wasHolder && oldCamp.Length > 0 && HolderOf(oldCamp) == null && !campHandledByEvent)
        {
            // Бывший держатель сам участвует в схватке за свой бывший лагерь.
            TryScheduleContestEvent(oldCamp, Day + 1, EventDurationDays, c.Id, news);
        }
        c.EventId = -1;
        AssignNewAgenda(c);
        return news;
    }

    /// <summary>Участник события выбыл (убит или сбежал). Возвращает true, если лагерь был распределён событием.</summary>
    private bool ResolveAfterParticipantDown(NemesisEventState ev, CaptainState down, List<string> news)
    {
        if (ev.Resolved) return false;
        bool campHandled = false;
        if (ev.Participants.Count >= 2)
        {
            int otherId = ev.Participants.FirstOrDefault(pid => pid != down.Id);
            CaptainState other = otherId != 0 && Captains.TryGetValue(otherId, out CaptainState o) ? o : null;
            if (other != null && other.IsAlive)
            {
                other.EventId = -1;
                GrantEventVictory(ev, other);
                ev.Resolved = true;
                ev.ResolvedDay = Day;
                ev.Outcome = $"{other.Name} побеждает ({down.Name} выбыл)";
                if (ev.Type == NemesisEventType.ContestCamp || ev.Type == NemesisEventType.ChallengeHolder) campHandled = true;
                if (ev.IsPublic || ev.Discovered) news.Add(ev.Outcome + ".");
                AssignNewAgenda(other);
            }
            else
            {
                ev.Resolved = true;
                ev.ResolvedDay = Day;
                ev.Outcome = "Оба участника выбыли";
                campHandled = false;
            }
            foreach (int pid in ev.Participants)
            {
                if (Captains.TryGetValue(pid, out CaptainState p) && p.IsAlive && p.EventId == ev.Id) p.EventId = -1;
            }
        }
        else
        {
            ev.Resolved = true;
            ev.ResolvedDay = Day;
            ev.Outcome = $"сорвано ({down.Name} выбыл)";
            if (down.EventId == ev.Id) down.EventId = -1;
            if (ev.IsPublic || ev.Discovered) news.Add($"В лагере «{NemesisDefs.CampName(ev.CampId)}»: {ev.Outcome}.");
        }
        return campHandled;
    }

    /// <summary>Игрок погиб — капитаны, бывшие рядом, запоминают победу над троллем.</summary>
    public List<string> OnPlayerDefeated(IEnumerable<int> captainIds, List<string> news = null)
    {
        var result = news ?? new List<string>();
        if (captainIds == null) return result;
        foreach (int id in captainIds.Distinct())
        {
            if (!Captains.TryGetValue(id, out CaptainState c) || !c.IsAlive) continue;
            c.Memory.Add(new MemoryEntry { Type = "defeated_player", Day = Day });
        }
        return result;
    }

    /// <summary>Игрок отступил в пещеру — капитаны, бывшие рядом, запоминают это.</summary>
    public void OnPlayerRetreated(IEnumerable<int> captainIds)
    {
        if (captainIds == null) return;
        foreach (int id in captainIds.Distinct())
        {
            if (!Captains.TryGetValue(id, out CaptainState c) || !c.IsAlive) continue;
            if (c.Memory.Any(m => m.Type == "troll_retreated" && m.Day == Day)) continue;
            c.Memory.Add(new MemoryEntry { Type = "troll_retreated", Day = Day });
        }
    }

    /// <summary>Тролль отказался от боя и ушёл (выбор «Уйти» в диалоге).</summary>
    public void MarkTrollLeft(int captainId)
    {
        if (!Captains.TryGetValue(captainId, out CaptainState c) || !c.IsAlive) return;
        if (c.Memory.Any(m => m.Type == "troll_left" && m.Day == Day)) return;
        c.Memory.Add(new MemoryEntry { Type = "troll_left", Day = Day });
    }

    public void MarkEncountered(int captainId)
    {
        if (Captains.TryGetValue(captainId, out CaptainState c) && c.IsAlive) c.Known = true;
    }

    public void DiscoverEventForCaptain(int captainId)
    {
        NemesisEventState ev = GetActiveEventForCaptain(captainId);
        if (ev != null) ev.Discovered = true;
        MarkEncountered(captainId);
    }

    public void DiscoverEvent(int eventId)
    {
        NemesisEventState ev = GetEvent(eventId);
        if (ev != null && !ev.Resolved) ev.Discovered = true;
    }

    // ===== Сериализация =====

    public NemesisSnapshot ToSnapshot()
    {
        return new NemesisSnapshot
        {
            RegionId = RegionId,
            Seed = Seed,
            RngState = Rng.State,
            Day = Day,
            LastRestDay = LastRestDay,
            NextCaptainId = _nextCaptainId,
            NextEventId = _nextEventId,
            LastNews = new List<string>(LastNews),
            Captains = Captains.Values.OrderBy(c => c.Id).Select(CloneCaptain).ToList(),
            Events = Events.Select(CloneEvent).ToList(),
        };
    }

    private static CaptainState CloneCaptain(CaptainState c)
    {
        return new CaptainState
        {
            Id = c.Id, FirstName = c.FirstName, Surname = c.Surname, Epithet = c.Epithet,
            Archetype = c.Archetype, Status = c.Status, CampId = c.CampId, Rank = c.Rank,
            Traits = new List<TraitType>(c.Traits), Adaptations = new List<AdaptationType>(c.Adaptations),
            Relations = c.Relations.ToDictionary(kv => kv.Key, kv => new RelationEntry { OtherId = kv.Value.OtherId, Kind = kv.Value.Kind, Score = kv.Value.Score }),
            Memory = c.Memory.Select(m => new MemoryEntry { Type = m.Type, Day = m.Day, OtherId = m.OtherId, Detail = m.Detail }).ToList(),
            Agenda = c.Agenda, AgendaDaysLeft = c.AgendaDaysLeft, EventId = c.EventId,
            DefeatsSurvived = c.DefeatsSurvived, BonusArmor = c.BonusArmor, ExtraRetinue = c.ExtraRetinue,
            ScarLevel = c.ScarLevel, Known = c.Known, DeathDay = c.DeathDay, DeathCause = c.DeathCause, KilledByAbility = c.KilledByAbility,
            SpawnDay = c.SpawnDay,
        };
    }

    private static NemesisEventState CloneEvent(NemesisEventState e)
    {
        return new NemesisEventState
        {
            Id = e.Id, Type = e.Type, DayCreated = e.DayCreated, ExpiresDay = e.ExpiresDay, CampId = e.CampId, PoiIndex = e.PoiIndex, RemoteIndex = e.RemoteIndex,
            Participants = new List<int>(e.Participants), IsPublic = e.IsPublic, Discovered = e.Discovered,
            Resolved = e.Resolved, ResolvedDay = e.ResolvedDay, Outcome = e.Outcome,
        };
    }

    public static NemesisWorld FromSnapshot(NemesisSnapshot s)
    {
        var w = new NemesisWorld
        {
            RegionId = string.IsNullOrEmpty(s.RegionId) ? "forest" : s.RegionId,
            Seed = s.Seed,
            Rng = DetRandom.FromState(s.RngState),
            Day = s.Day,
            LastRestDay = s.LastRestDay,
            _nextCaptainId = s.NextCaptainId,
            _nextEventId = s.NextEventId,
            LastNews = s.LastNews != null ? new List<string>(s.LastNews) : new List<string>(),
        };
        if (s.Captains != null)
        {
            foreach (CaptainState c in s.Captains)
            {
                if (c.Relations == null) c.Relations = new Dictionary<int, RelationEntry>();
                if (c.Memory == null) c.Memory = new List<MemoryEntry>();
                if (c.Traits == null) c.Traits = new List<TraitType>();
                if (c.Adaptations == null) c.Adaptations = new List<AdaptationType>();
                w.Captains[c.Id] = c;
            }
        }
        if (s.Events != null) w.Events = s.Events;
        return w;
    }
}

public sealed class NemesisSnapshot
{
    public string RegionId { get; set; } = "forest";
    public int Seed { get; set; }
    public ulong RngState { get; set; }
    public int Day { get; set; }
    public int LastRestDay { get; set; }
    public int NextCaptainId { get; set; }
    public int NextEventId { get; set; }
    public List<string> LastNews { get; set; } = new();
    public List<CaptainState> Captains { get; set; } = new();
    public List<NemesisEventState> Events { get; set; } = new();
}
