using System.Collections.Generic;
using System.Linq;

namespace Rpg1.Core;

/// <summary>Вид особой способности полководца (используется в бою и в подсказках «Анализа»).</summary>
public enum WarlordAbilityKind
{
    // Рыцарь (лес).
    ShieldWall,
    RamCharge,
    EarthSlam,
    BannerRally,
    SpearRain,
    Unyielding,
    // Жрец (болото).
    HealingLight,
    Consecration,
    ChainsOfFaith,
    PurifyingVolley,
    Martyrdom,
    ExorcismWave,
    // Егерь (нагорье).
    ArrowVolley,
    HunterTraps,
    HunterLeap,
    HawkShot,
    BeastCall,
    WindStep,
    // Магистр (тоннели).
    ArcaneBarrage,
    RuneCircles,
    MirrorShield,
    AbyssBlink,
    AbyssWell,
    SummonAcolytes,
}

/// <summary>Особая способность полководца: имя, описание, вид и перезарядка.</summary>
public sealed class WarlordAbilityDef
{
    public string Id { get; init; }
    public string NameRu { get; init; }
    public string DescRu { get; init; }
    public WarlordAbilityKind Kind { get; init; }
    public float Cooldown { get; init; } = 10f;
}

/// <summary>Полководец (надкапитан) региона: командует капитанами, сидит в цитадели, не бежит и всегда погибает.</summary>
public sealed class WarlordDef
{
    public string RegionId { get; init; }
    public string TitleRu { get; init; }
    public string FirstName { get; init; }
    public string Epithet { get; init; }
    public CaptainArchetype Archetype { get; init; }
    public TraitType[] Traits { get; init; } = new[] { TraitType.ColdBlooded, TraitType.Proud };
    public int XpReward { get; init; } = 300;
    public int RareDrop { get; init; } = 2;
    public string ColorHex { get; init; } = "#ffd98a";
    /// <summary>5–6 особых способностей сверх обычных атак (порядок = порядок в «Анализе» и в бою).</summary>
    public WarlordAbilityDef[] Abilities { get; init; } = System.Array.Empty<WarlordAbilityDef>();
    /// <summary>Разношёрстная мелочь штурма: 30 обычных врагов разных типов (архетипы из EnemyArchetypes).</summary>
    public string[] Horde { get; init; } = System.Array.Empty<string>();
    /// <summary>Кто идёт в свиту полководца кроме капитанов лагерей (для подсказки/тестов).</summary>
    public int HordeSize => Horde.Length;
}

public static class WarlordDefs
{
    private static WarlordAbilityDef Ability(string id, string name, string desc, WarlordAbilityKind kind, float cooldown) =>
        new() { Id = id, NameRu = name, DescRu = desc, Kind = kind, Cooldown = cooldown };

    private static string[] Mix(params (string id, int count)[] parts)
    {
        var list = new List<string>();
        foreach (var (id, count) in parts)
        {
            for (int i = 0; i < count; i++) list.Add(id);
        }
        return list.ToArray();
    }

    public static readonly WarlordDef[] All =
    {
        new()
        {
            RegionId = "forest", TitleRu = "Лесной воевода", FirstName = "Гарен", Epithet = "Лесной воевода",
            Archetype = CaptainArchetype.Knight, Traits = new[] { TraitType.ColdBlooded, TraitType.Proud },
            XpReward = 300, RareDrop = 2, ColorHex = "#8fa2bf",
            Abilities = new[]
            {
                Ability("shield_wall", "Стена щитов", "Окутывает себя щитом, поглощающим урон, и ускоряется.", WarlordAbilityKind.ShieldWall, 14f),
                Ability("ram_charge", "Таранный рывок", "Рывок к троллю с мощным ударом и отбрасыванием.", WarlordAbilityKind.RamCharge, 10f),
                Ability("earth_slam", "Дробящий удар", "Сокрушает землю вокруг себя: урон и оглушение в радиусе 4,6 м.", WarlordAbilityKind.EarthSlam, 9f),
                Ability("banner_rally", "Клич воеводы", "Ускоряет и усиливает свиту, лечит союзников рядом.", WarlordAbilityKind.BannerRally, 16f),
                Ability("spear_rain", "Копья леса", "Обрушивает четыре зоны копий вокруг тролля.", WarlordAbilityKind.SpearRain, 11f),
                Ability("unyielding", "Стойка насмерть", "При низком здоровье: щит и невосприимчивость к оглушению на 8 с.", WarlordAbilityKind.Unyielding, 20f),
            },
            Horde = Mix(("woodcutter", 7), ("shieldman", 5), ("spearman", 5), ("archer", 5), ("netter", 3), ("acolyte", 2), ("fanatic", 3)),
        },
        new()
        {
            RegionId = "swamp", TitleRu = "Топяной полководец", FirstName = "Корвин", Epithet = "Топяной пастырь",
            Archetype = CaptainArchetype.Priest, Traits = new[] { TraitType.Fanatic, TraitType.ColdBlooded },
            XpReward = 360, RareDrop = 2, ColorHex = "#c9a86a",
            Abilities = new[]
            {
                Ability("healing_light", "Свет исцеления", "Лечит себя и союзников в радиусе 16 м.", WarlordAbilityKind.HealingLight, 13f),
                Ability("consecration", "Освящение топи", "Три освящённые зоны вокруг тролля.", WarlordAbilityKind.Consecration, 10f),
                Ability("chains_of_faith", "Цепи веры", "Обездвиживает тролля цепями, если он не уклонится.", WarlordAbilityKind.ChainsOfFaith, 12f),
                Ability("purifying_volley", "Очищающий огонь", "Веер из пяти святых снарядов.", WarlordAbilityKind.PurifyingVolley, 9f),
                Ability("martyrdom", "Мученичество", "Щит, ярость и призыв трёх фанатиков.", WarlordAbilityKind.Martyrdom, 18f),
                Ability("exorcism_wave", "Великий экзорцизм", "Волна света вокруг себя: урон и отбрасывание.", WarlordAbilityKind.ExorcismWave, 11f),
            },
            Horde = Mix(("woodcutter", 5), ("shieldman", 2), ("spearman", 2), ("archer", 4), ("netter", 6), ("acolyte", 5), ("fanatic", 6)),
        },
        new()
        {
            RegionId = "highlands", TitleRu = "Горный полководец", FirstName = "Асгер", Epithet = "Горный воевода",
            Archetype = CaptainArchetype.Ranger, Traits = new[] { TraitType.ColdBlooded, TraitType.Vengeful },
            XpReward = 420, RareDrop = 3, ColorHex = "#8fb7d9",
            Abilities = new[]
            {
                Ability("arrow_volley", "Град стрел", "Пять стрел веером.", WarlordAbilityKind.ArrowVolley, 8f),
                Ability("hunter_traps", "Капканы охотника", "Три капкана у ног тролля; обездвиживают.", WarlordAbilityKind.HunterTraps, 11f),
                Ability("hunter_leap", "Прыжок охотника", "Отскок с парным выстрелом.", WarlordAbilityKind.HunterLeap, 9f),
                Ability("hawk_shot", "Выстрел сокола", "Тяжёлая быстрая стрела.", WarlordAbilityKind.HawkShot, 9f),
                Ability("beast_call", "Зов своры", "Призывает двух лучников и сеточника.", WarlordAbilityKind.BeastCall, 20f),
                Ability("wind_step", "Ветряной шаг", "Ускоряется, отскакивает и оставляет ловушку.", WarlordAbilityKind.WindStep, 12f),
            },
            Horde = Mix(("woodcutter", 4), ("shieldman", 5), ("spearman", 6), ("archer", 7), ("netter", 3), ("acolyte", 2), ("fanatic", 3)),
        },
        new()
        {
            RegionId = "underground", TitleRu = "Верховный полководец", FirstName = "Морвен", Epithet = "Верховный полководец",
            Archetype = CaptainArchetype.Mage, Traits = new[] { TraitType.ColdBlooded, TraitType.Proud },
            XpReward = 500, RareDrop = 3, ColorHex = "#b08fe0",
            Abilities = new[]
            {
                Ability("arcane_barrage", "Тайный залп", "Три магических снаряда веером.", WarlordAbilityKind.ArcaneBarrage, 8f),
                Ability("rune_circles", "Рунный каскад", "Три рунных круга вокруг тролля.", WarlordAbilityKind.RuneCircles, 10f),
                Ability("mirror_shield", "Зеркальный щит", "Щит, поглощающий урон.", WarlordAbilityKind.MirrorShield, 15f),
                Ability("abyss_blink", "Прыжок сквозь пространство", "Телепорт от тролля.", WarlordAbilityKind.AbyssBlink, 8f),
                Ability("abyss_well", "Воронка бездны", "Большая зона с уроном и замедлением.", WarlordAbilityKind.AbyssWell, 12f),
                Ability("summon_acolytes", "Вызов послушников", "Призывает трёх послушников.", WarlordAbilityKind.SummonAcolytes, 22f),
            },
            Horde = Mix(("woodcutter", 2), ("shieldman", 6), ("spearman", 4), ("archer", 4), ("netter", 2), ("acolyte", 6), ("fanatic", 6)),
        },
    };

    public static WarlordDef ForRegion(string regionId) => All.FirstOrDefault(w => w.RegionId == regionId) ?? All[0];

    /// <summary>Создаёт отдельное состояние капитана-полководца (не входит в ростер Nemesis-мира).</summary>
    public static CaptainState CreateState(string regionId, int day)
    {
        WarlordDef def = ForRegion(regionId);
        int tier = System.Math.Max(0, System.Array.FindIndex(NemesisDefs.Regions, r => r.Id == def.RegionId));
        return new CaptainState
        {
            Id = -100 - tier,
            FirstName = def.FirstName,
            Surname = "",
            Epithet = def.Epithet,
            Archetype = def.Archetype,
            Status = CaptainStatus.Holder,
            CampId = RegionLayouts.Get(def.RegionId).Citadel.Id,
            Rank = 3,
            Traits = new List<TraitType>(def.Traits),
            Known = true,
            SpawnDay = day,
            IsWarlord = true,
        };
    }
}
