using System;
using System.Collections.Generic;

namespace Rpg1.Core;

/// <summary>Вид пиктограммы для средней или большой ноды дерева пассивок.</summary>
public enum TreeIconKind
{
    None,
    Heart,
    Boot,
    Focus,
    Sword,
    Flame,
    Shield,
    Wing,
    Drop,
    Burst,
    Wolf,
    Jaw,
    Wave,
    Leap,
    Vortex,
    Rune,
    Cross,
    Eye,
    Sigil,
    Fang,
}

/// <summary>
/// Соответствие нод дерева пиктограммам. Не зависит от Godot: только данные.
/// Для маленьких нод и центра иконка не рисуется, для средних и больших подбирается по смыслу.
/// </summary>
public static class TreeIcons
{
    private static readonly Dictionary<string, TreeIconKind> MediumByEffect = new()
    {
        // Базовые средние ноды веток (18).
        ["end_thick_hide"] = TreeIconKind.Shield,
        ["end_second_wind"] = TreeIconKind.Boot,
        ["end_glutton"] = TreeIconKind.Cross,
        ["str_heavy_paw"] = TreeIconKind.Burst,
        ["str_crusher"] = TreeIconKind.Sword,
        ["str_rage"] = TreeIconKind.Flame,
        ["agi_quick_step"] = TreeIconKind.Boot,
        ["agi_evasion"] = TreeIconKind.Wing,
        ["agi_inertia"] = TreeIconKind.Leap,
        ["dex_firm_grip"] = TreeIconKind.Shield,
        ["dex_precision"] = TreeIconKind.Sword,
        ["dex_deflect"] = TreeIconKind.Shield,
        ["int_analysis"] = TreeIconKind.Eye,
        ["int_rune_power"] = TreeIconKind.Flame,
        ["int_barrier"] = TreeIconKind.Focus,
        ["wis_foresight"] = TreeIconKind.Eye,
        ["wis_spirit_reserve"] = TreeIconKind.Wolf,
        ["wis_fortitude"] = TreeIconKind.Shield,

        // Средние ноды крыльев мастерства (24).
        ["end_w1m1"] = TreeIconKind.Heart,
        ["end_w1m2"] = TreeIconKind.Cross,
        ["end_w2m1"] = TreeIconKind.Boot,
        ["end_w2m2"] = TreeIconKind.Shield,
        ["str_w1m1"] = TreeIconKind.Sword,
        ["str_w1m2"] = TreeIconKind.Fang,
        ["str_w2m1"] = TreeIconKind.Burst,
        ["str_w2m2"] = TreeIconKind.Heart,
        ["agi_w1m1"] = TreeIconKind.Boot,
        ["agi_w1m2"] = TreeIconKind.Wing,
        ["agi_w2m1"] = TreeIconKind.Wing,
        ["agi_w2m2"] = TreeIconKind.Wing,
        ["dex_w1m1"] = TreeIconKind.Sword,
        ["dex_w1m2"] = TreeIconKind.Boot,
        ["dex_w2m1"] = TreeIconKind.Sword,
        ["dex_w2m2"] = TreeIconKind.Drop,
        ["int_w1m1"] = TreeIconKind.Flame,
        ["int_w1m2"] = TreeIconKind.Focus,
        ["int_w2m1"] = TreeIconKind.Rune,
        ["int_w2m2"] = TreeIconKind.Focus,
        ["wis_w1m1"] = TreeIconKind.Focus,
        ["wis_w1m2"] = TreeIconKind.Shield,
        ["wis_w2m1"] = TreeIconKind.Focus,
        ["wis_w2m2"] = TreeIconKind.Wolf,

        // Средние ноды пересечений (6 + 6).
        ["inter_0"] = TreeIconKind.Fang,
        ["inter_1"] = TreeIconKind.Leap,
        ["inter_2"] = TreeIconKind.Wing,
        ["inter_3"] = TreeIconKind.Rune,
        ["inter_4"] = TreeIconKind.Eye,
        ["inter_5"] = TreeIconKind.Drop,
        ["inter0_m2"] = TreeIconKind.Shield,
        ["inter1_m2"] = TreeIconKind.Boot,
        ["inter2_m2"] = TreeIconKind.Wing,
        ["inter3_m2"] = TreeIconKind.Rune,
        ["inter4_m2"] = TreeIconKind.Focus,
        ["inter5_m2"] = TreeIconKind.Heart,

        // Финалы пересечений (6).
        ["inter0_f2"] = TreeIconKind.Shield,
        ["inter1_f2"] = TreeIconKind.Vortex,
        ["inter2_f2"] = TreeIconKind.Wing,
        ["inter3_f2"] = TreeIconKind.Sigil,
        ["inter4_f2"] = TreeIconKind.Focus,
        ["inter5_f2"] = TreeIconKind.Heart,
    };

    private static readonly Dictionary<string, TreeIconKind> FinalByAbility = new()
    {
        ["devour"] = TreeIconKind.Jaw,
        ["shockwave"] = TreeIconKind.Wave,
        ["feral_leap"] = TreeIconKind.Leap,
        ["flurry"] = TreeIconKind.Vortex,
        ["fire_rune"] = TreeIconKind.Flame,
        ["spirit_guardian"] = TreeIconKind.Wolf,
    };

    private static readonly Dictionary<string, TreeIconKind> GrandByEffect = new()
    {
        ["grand_end"] = TreeIconKind.Jaw,
        ["grand_str"] = TreeIconKind.Wave,
        ["grand_agi"] = TreeIconKind.Leap,
        ["grand_dex"] = TreeIconKind.Vortex,
        ["grand_int"] = TreeIconKind.Flame,
        ["grand_wis"] = TreeIconKind.Wolf,
    };

    /// <summary>Иконка для ноды. Для Small/IntersectionSmall/Center — None.</summary>
    public static TreeIconKind KindFor(TreeNodeDef def)
    {
        if (def == null) return TreeIconKind.None;
        switch (def.Kind)
        {
            case TreeNodeKind.Small:
            case TreeNodeKind.IntersectionSmall:
            case TreeNodeKind.Center:
                return TreeIconKind.None;
            case TreeNodeKind.Final:
                if (!string.IsNullOrEmpty(def.AbilityId) && FinalByAbility.TryGetValue(def.AbilityId, out TreeIconKind byAbility))
                    return byAbility;
                break;
            case TreeNodeKind.GrandFinal:
                if (!string.IsNullOrEmpty(def.EffectId) && GrandByEffect.TryGetValue(def.EffectId, out TreeIconKind byGrand))
                    return byGrand;
                break;
        }

        if (!string.IsNullOrEmpty(def.EffectId) && MediumByEffect.TryGetValue(def.EffectId, out TreeIconKind byEffect))
            return byEffect;

        return FallbackByText(def.Name, def.Description);
    }

    /// <summary>Короткое русское название иконки для тултипа.</summary>
    public static string TitleRu(TreeIconKind kind) => kind switch
    {
        TreeIconKind.None => "",
        TreeIconKind.Heart => "Сердце",
        TreeIconKind.Boot => "Сапог",
        TreeIconKind.Focus => "Фокус",
        TreeIconKind.Sword => "Клинок",
        TreeIconKind.Flame => "Пламя",
        TreeIconKind.Shield => "Щит",
        TreeIconKind.Wing => "Крыло",
        TreeIconKind.Drop => "Капля",
        TreeIconKind.Burst => "Взрыв",
        TreeIconKind.Wolf => "Волк",
        TreeIconKind.Jaw => "Пасть",
        TreeIconKind.Wave => "Волна",
        TreeIconKind.Leap => "Прыжок",
        TreeIconKind.Vortex => "Вихрь",
        TreeIconKind.Rune => "Руна",
        TreeIconKind.Cross => "Крест",
        TreeIconKind.Eye => "Глаз",
        TreeIconKind.Sigil => "Печать",
        TreeIconKind.Fang => "Клык",
        _ => "",
    };

    private static TreeIconKind FallbackByText(string name, string description)
    {
        string text = ((name ?? "") + " " + (description ?? "")).ToLowerInvariant();
        if (text.Contains("здоров") || text.Contains("жизн")) return TreeIconKind.Heart;
        if (text.Contains("лечен") || text.Contains("лечит")) return TreeIconKind.Cross;
        if (text.Contains("вынослив") || text.Contains("скорост") || text.Contains("рывк") || text.Contains("шаг")) return TreeIconKind.Boot;
        if (text.Contains("фокус") || text.Contains("резерв") || text.Contains("маны")) return TreeIconKind.Focus;
        if (text.Contains("оглуш") || text.Contains("шоквейв") || text.Contains("сотряс")) return TreeIconKind.Burst;
        if (text.Contains("огн") || text.Contains("пекл") || text.Contains("чары") || text.Contains("кулдаун") || text.Contains("магии")) return TreeIconKind.Flame;
        if (text.Contains("волк") || text.Contains("дух") || text.Contains("хранитель")) return TreeIconKind.Wolf;
        if (text.Contains("урон") && text.Contains("ближн")) return TreeIconKind.Sword;
        if (text.Contains("клинк") || text.Contains("удар") || text.Contains("парир")) return TreeIconKind.Sword;
        if (text.Contains("уклон") || text.Contains("рывок") || text.Contains("движен")) return TreeIconKind.Wing;
        if (text.Contains("блок") || text.Contains("защит") || text.Contains("урона по") || text.Contains("сопротивлен")) return TreeIconKind.Shield;
        if (text.Contains("кров") || text.Contains("клык") || text.Contains("охот")) return TreeIconKind.Fang;
        if (text.Contains("метк") || text.Contains("рун") || text.Contains("печат")) return TreeIconKind.Rune;
        if (text.Contains("глаз") || text.Contains("зрен") || text.Contains("анализ") || text.Contains("предвид") || text.Contains("инфо")) return TreeIconKind.Eye;
        if (text.Contains("волн")) return TreeIconKind.Wave;
        if (text.Contains("прыж") || text.Contains("наскок")) return TreeIconKind.Leap;
        if (text.Contains("вихр") || text.Contains("серия") || text.Contains("бур")) return TreeIconKind.Vortex;
        if (text.Contains("капл") || text.Contains("жизнь") || text.Contains("жив")) return TreeIconKind.Drop;
        return TreeIconKind.Sigil;
    }
}
