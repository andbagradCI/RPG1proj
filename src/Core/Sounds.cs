using System.Collections.Generic;

namespace Rpg1.Core;

public enum SoundCategory
{
    Player,
    Combat,
    Enemy,
    Ability,
    World,
    Ui,
    Ambient,
}

/// <summary>Описание звука: категория, число вариантов, громкость, дистанция и параметры воспроизведения.</summary>
public sealed class SoundDef
{
    public string Id { get; init; } = "";
    public SoundCategory Category { get; init; }
    public string Description { get; init; } = "";
    /// <summary>Сколько процедурных вариаций синтезировать (выбираются случайно при каждом проигрывании).</summary>
    public int Variants { get; init; } = 1;
    /// <summary>Базовая громкость в дБ (для 3D — опорная громкость у источника).</summary>
    public float VolumeDb { get; init; } = -6f;
    /// <summary>Для 3D-звуков: слышимость на расстоянии (unit size) и максимум.</summary>
    public float UnitSize { get; init; } = 4f;
    public float MaxDistance { get; init; } = 32f;
    /// <summary>Случайное отклонение высоты тона ±PitchJitter (доля).</summary>
    public float PitchJitter { get; init; } = 0.05f;
    /// <summary>Минимальный интервал между повторными запусками одного id (сек), чтобы звуки не наслаивались пачкой.</summary>
    public float MinInterval { get; init; } = 0.03f;
    public bool Looped { get; init; }
    public bool Stereo { get; init; }
    /// <summary>Непозиционный (2D) звук: UI, стингеры, фоновые подложки.</summary>
    public bool TwoD { get; init; }
}

/// <summary>
/// Каталог звуков игры. Все звуки процедурные (синтезируются в AudioSynth без внешних ассетов),
/// с упором на «фоли»-характер: удары с телом и модальными резонансами, шорохи ткани, скрипы,
/// потрескивание огня, ветер, птицы, капли и т.п.
/// </summary>
public static class SoundDefs
{
    private static readonly Dictionary<string, SoundDef> Map = new();
    private static readonly SoundDef[] Defs = Build();

    public static IReadOnlyList<SoundDef> All => Defs;

    public static SoundDef Get(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        return Map.TryGetValue(id, out SoundDef def) ? def : null;
    }

    public static bool Exists(string id) => Get(id) != null;

    private static SoundDef D(
        string id, SoundCategory cat, string desc,
        float volumeDb = -6f, int variants = 1,
        bool twoD = false, bool looped = false, bool stereo = false,
        float maxDist = 32f, float unitSize = 4f,
        float pitchJitter = 0.05f, float minInterval = 0.03f)
    {
        return new SoundDef
        {
            Id = id,
            Category = cat,
            Description = desc,
            VolumeDb = volumeDb,
            Variants = variants,
            TwoD = twoD,
            Looped = looped,
            Stereo = stereo,
            MaxDistance = maxDist,
            UnitSize = unitSize,
            PitchJitter = pitchJitter,
            MinInterval = minInterval,
        };
    }

    private static SoundDef[] Build()
    {
        var list = new List<SoundDef>
        {
            // ===== Игрок / тролль =====
            D("step_soft", SoundCategory.Player, "Тяжёлый шаг тролля по земле и траве", -9f, 4, maxDist: 24f, unitSize: 4.5f, pitchJitter: 0.08f, minInterval: 0.08f),
            D("step_hard", SoundCategory.Player, "Шаг по дереву/камню (помост, тоннели)", -8f, 4, maxDist: 24f, unitSize: 4.5f, pitchJitter: 0.08f, minInterval: 0.08f),
            D("dodge_whoosh", SoundCategory.Player, "Рывок-перекат: тяжёлый шорох тела и скрежет земли", -3f, 2, maxDist: 24f, unitSize: 5f, pitchJitter: 0.06f, minInterval: 0.12f),
            D("leap_takeoff", SoundCategory.Player, "Прыжок: толчок, скрежет земли и свист воздуха", 0f, 2, maxDist: 38f, unitSize: 6f, pitchJitter: 0.04f, minInterval: 0.15f),
            D("leap_land", SoundCategory.Player, "Приземление тролля: низкий удар, осыпь, гул", 2f, 2, maxDist: 48f, unitSize: 8f, pitchJitter: 0.04f, minInterval: 0.1f),
            D("player_hurt", SoundCategory.Player, "Тяжёлый удар по телу тролля", -1f, 3, maxDist: 30f, unitSize: 5f, pitchJitter: 0.05f, minInterval: 0.08f),
            D("player_death", SoundCategory.Player, "Падение тролля: глухой удар, шорох, гул", 1f, 1, maxDist: 40f, unitSize: 7f, pitchJitter: 0.02f),

            // ===== Ближний бой =====
            D("swing_light", SoundCategory.Combat, "Быстрый взмах дубиной", -7f, 4, maxDist: 22f, unitSize: 4f, pitchJitter: 0.08f, minInterval: 0.05f),
            D("swing_heavy", SoundCategory.Combat, "Тяжёлый замах дубиной", -4f, 3, maxDist: 26f, unitSize: 5f, pitchJitter: 0.06f, minInterval: 0.06f),
            D("swing_enemy", SoundCategory.Combat, "Взмах оружием обычного врага", -9f, 3, maxDist: 18f, unitSize: 3.5f, pitchJitter: 0.1f, minInterval: 0.06f),
            D("hit_flesh", SoundCategory.Combat, "Удар по телу: низкий толчок и сырой шлепок", -2f, 4, maxDist: 28f, unitSize: 4.5f, pitchJitter: 0.07f, minInterval: 0.035f),
            D("hit_armor", SoundCategory.Combat, "Удар по доспеху: толчок, бряцание, короткий лязг", -2f, 3, maxDist: 28f, unitSize: 4.5f, pitchJitter: 0.06f, minInterval: 0.035f),
            D("hit_shield", SoundCategory.Combat, "Удар по щиту: дерево и металл", -1f, 3, maxDist: 28f, unitSize: 4.5f, pitchJitter: 0.06f, minInterval: 0.035f),
            D("enemy_block", SoundCategory.Combat, "Враг заблокировал удар: лязг оружия", -2f, 3, maxDist: 28f, unitSize: 4.5f, pitchJitter: 0.06f, minInterval: 0.04f),
            D("guard_break", SoundCategory.Combat, "Пробитие защиты: треск и тяжёлый лязг", 0f, 2, maxDist: 32f, unitSize: 5f, pitchJitter: 0.05f, minInterval: 0.05f),
            D("parry", SoundCategory.Combat, "Идеальное парирование: звонкий металлический клац с хвостом", 0f, 3, maxDist: 32f, unitSize: 5.5f, pitchJitter: 0.05f, minInterval: 0.05f),
            D("block_player", SoundCategory.Combat, "Тролль принял удар на блок: глухой удар и скрип", -1f, 3, maxDist: 28f, unitSize: 4.5f, pitchJitter: 0.05f, minInterval: 0.05f),
            D("block_projectile", SoundCategory.Combat, "Отбитый снаряд: короткий стук/клац", -2f, 2, maxDist: 26f, unitSize: 4f, pitchJitter: 0.06f, minInterval: 0.05f),
            D("enemy_death", SoundCategory.Enemy, "Падение обычного врага: удар тела, шорох одежды", -2f, 4, maxDist: 30f, unitSize: 4.5f, pitchJitter: 0.07f, minInterval: 0.05f),
            D("captain_death", SoundCategory.Enemy, "Падение капитана: тяжёлый удар и бряцание доспеха", 0f, 2, maxDist: 38f, unitSize: 6f, pitchJitter: 0.05f, minInterval: 0.08f),
            D("warlord_death", SoundCategory.Enemy, "Падение полководца: мощный удар, доспех, гул", 1f, 1, maxDist: 52f, unitSize: 8f, pitchJitter: 0.03f, minInterval: 0.1f),
            D("devour_bite", SoundCategory.Combat, "Укус/пожирание: хруст, чавканье, глухой толчок", 0f, 2, maxDist: 28f, unitSize: 4.5f, pitchJitter: 0.05f, minInterval: 0.08f),
            D("shockwave", SoundCategory.Ability, "Ударная волна: низкий взрыв и осыпь", 0f, 2, maxDist: 42f, unitSize: 7f, pitchJitter: 0.05f, minInterval: 0.08f),
            D("captain_bash", SoundCategory.Combat, "Таран щитом: тяжёлый толчок и лязг", -1f, 2, maxDist: 34f, unitSize: 5.5f, pitchJitter: 0.05f, minInterval: 0.06f),

            // ===== Снаряды и магия =====
            D("arrow_shot", SoundCategory.Ability, "Выстрел из лука: тетива, хлест и свист", -5f, 3, maxDist: 32f, unitSize: 5f, pitchJitter: 0.08f, minInterval: 0.06f),
            D("net_throw", SoundCategory.Ability, "Бросок сети: свист веревок и ткани", -5f, 2, maxDist: 28f, unitSize: 4.5f, pitchJitter: 0.06f, minInterval: 0.08f),
            D("enemy_magic_cast", SoundCategory.Ability, "Тёмный магический снаряд: воздушный свист и низкий резонанс", -5f, 2, maxDist: 30f, unitSize: 4.5f, pitchJitter: 0.06f, minInterval: 0.08f),
            D("holy_cast", SoundCategory.Ability, "Святой снаряд: тёплый воздушный всплеск", -5f, 2, maxDist: 30f, unitSize: 4.5f, pitchJitter: 0.06f, minInterval: 0.08f),
            D("fire_bolt_cast", SoundCategory.Ability, "Огненный снаряд: вспышка пламени и свист", -3f, 2, maxDist: 32f, unitSize: 5f, pitchJitter: 0.05f, minInterval: 0.08f),
            D("spirit_bolt_cast", SoundCategory.Ability, "Духовный снаряд: выдох воздуха и шёпот", -4f, 2, maxDist: 32f, unitSize: 5f, pitchJitter: 0.05f, minInterval: 0.08f),
            D("fire_bolt_impact", SoundCategory.Ability, "Попадание огненного снаряда: хлопок, шипение, угли", -1f, 2, maxDist: 32f, unitSize: 5f, pitchJitter: 0.05f, minInterval: 0.05f),
            D("spirit_bolt_impact", SoundCategory.Ability, "Попадание духовного снаряда: мягкий воздушный толчок", -2f, 2, maxDist: 32f, unitSize: 5f, pitchJitter: 0.06f, minInterval: 0.05f),
            D("fire_rune_cast", SoundCategory.Ability, "Закладка огненной руны: нарастающий гул пламени", -2f, 2, maxDist: 36f, unitSize: 6f, pitchJitter: 0.04f, minInterval: 0.1f),
            D("fire_rune_burst", SoundCategory.Ability, "Взрыв огненной руны: низкий бум, пламя, осыпь", 1f, 2, maxDist: 56f, unitSize: 9f, pitchJitter: 0.04f, minInterval: 0.1f),
            D("spirit_summon", SoundCategory.Ability, "Призыв духа-хранителя: низкий выдох и шорох", -3f, 1, maxDist: 36f, unitSize: 6f, pitchJitter: 0.03f),
            D("magic_hit_player", SoundCategory.Ability, "Магический удар по троллю: толчок и резонанс", -1f, 2, maxDist: 30f, unitSize: 5f, pitchJitter: 0.05f, minInterval: 0.06f),
            D("net_entangle", SoundCategory.Ability, "Сеть опутала тролля: стягивание верёвок и ткани", -3f, 2, maxDist: 26f, unitSize: 4.5f, pitchJitter: 0.05f, minInterval: 0.1f),

            // ===== Полководцы =====
            D("ward_shimmer", SoundCategory.Ability, "Защитная стена/зеркальный щит: низкий гул и скрежет камня", -3f, 2, maxDist: 34f, unitSize: 6f, pitchJitter: 0.04f, minInterval: 0.1f),
            D("ground_slam", SoundCategory.Ability, "Дробящий удар по земле: бум, треск, осыпь", 0f, 2, maxDist: 50f, unitSize: 8f, pitchJitter: 0.04f, minInterval: 0.08f),
            D("war_horn", SoundCategory.Ability, "Клич воеводы: низкий боевой рог", -2f, 1, maxDist: 55f, unitSize: 9f, pitchJitter: 0.02f, minInterval: 0.3f),
            D("heal_swell", SoundCategory.Ability, "Исцеляющий свет: тёплый воздушный прилив", -4f, 2, maxDist: 34f, unitSize: 6f, pitchJitter: 0.04f, minInterval: 0.15f),
            D("summon_call", SoundCategory.Ability, "Призыв подкрепления: низкий барабан и поднимающийся гул", -3f, 1, maxDist: 46f, unitSize: 8f, pitchJitter: 0.03f, minInterval: 0.2f),
            D("blink_whoosh", SoundCategory.Ability, "Телепорт/отскок: втягивание и хлопок воздуха", -3f, 2, maxDist: 32f, unitSize: 5f, pitchJitter: 0.07f, minInterval: 0.08f),
            D("aoe_burst", SoundCategory.Ability, "Взрыв рунной зоны/капкана: низкий хлопок и треск", -1f, 2, maxDist: 42f, unitSize: 7f, pitchJitter: 0.05f, minInterval: 0.06f),
            D("boss_enrage", SoundCategory.Ability, "Ярость полководца: низкий рокот и нарастающий гул", -1f, 1, maxDist: 55f, unitSize: 9f, pitchJitter: 0.02f, minInterval: 0.3f),

            // ===== Мир и вторичные точки =====
            D("seal_break", SoundCategory.World, "Сломанная печать: каменный треск, гул, вздох воздуха", -2f, 1, twoD: true, pitchJitter: 0.02f, minInterval: 0.3f),
            D("altar_activate", SoundCategory.World, "Алтарь/тайник: низкий каменный резонанс и шорох", -4f, 2, maxDist: 24f, unitSize: 5f, pitchJitter: 0.04f, minInterval: 0.15f),

            // ===== Циклы и фоновые подложки =====
            D("campfire_loop", SoundCategory.World, "Костёр/жаровня: шипение, потрескивание, редкие щелчки", -12f, 1, looped: true, maxDist: 19f, unitSize: 2.6f, pitchJitter: 0f, minInterval: 0f),
            D("seam_hum", SoundCategory.World, "Гудение «шва» цитадели (тихий низкий резонанс)", -17f, 1, looped: true, maxDist: 16f, unitSize: 3.2f, pitchJitter: 0f, minInterval: 0f),
            D("amb_cave", SoundCategory.Ambient, "Пещера: низкий гул, сквозняк, редкие капли и треск", -9f, 1, twoD: true, looped: true, stereo: true, pitchJitter: 0f, minInterval: 0f),
            D("amb_forest", SoundCategory.Ambient, "Лес: ветер в листве, птицы, редкие скрипы", -9.5f, 1, twoD: true, looped: true, stereo: true, pitchJitter: 0f, minInterval: 0f),
            D("amb_swamp", SoundCategory.Ambient, "Болото: туман, всплески воды, лягушки и насекомые", -8.5f, 1, twoD: true, looped: true, stereo: true, pitchJitter: 0f, minInterval: 0f),
            D("amb_highlands", SoundCategory.Ambient, "Нагорье: сильный порывистый ветер, свист в скалах", -9f, 1, twoD: true, looped: true, stereo: true, pitchJitter: 0f, minInterval: 0f),
            D("amb_underground", SoundCategory.Ambient, "Тоннели: низкий гул, капель с эхом, скрипы породы", -8f, 1, twoD: true, looped: true, stereo: true, pitchJitter: 0f, minInterval: 0f),

            // ===== UI (тихие тактильные звуки) =====
            D("ui_click", SoundCategory.Ui, "Щелчок по дереву/кости", -15f, 2, twoD: true, pitchJitter: 0.08f, minInterval: 0.04f),
            D("ui_confirm", SoundCategory.Ui, "Подтверждение: двойной мягкий стук", -14f, 2, twoD: true, pitchJitter: 0.05f, minInterval: 0.06f),
            D("ui_deny", SoundCategory.Ui, "Отказ: приглушённый глухой стук", -14f, 1, twoD: true, pitchJitter: 0.04f, minInterval: 0.08f),
            D("ui_open", SoundCategory.Ui, "Открытие экрана: шелест кожи/пергамента", -17f, 1, twoD: true, pitchJitter: 0.06f, minInterval: 0.06f),
            D("ui_close", SoundCategory.Ui, "Закрытие экрана: мягкий шелест", -18f, 1, twoD: true, pitchJitter: 0.06f, minInterval: 0.06f),
            D("ui_craft", SoundCategory.Ui, "Ковка: удар молота по металлу и шипение горна", -9f, 2, twoD: true, pitchJitter: 0.05f, minInterval: 0.08f),
        };
        foreach (SoundDef def in list) Map[def.Id] = def;
        return list.ToArray();
    }
}
