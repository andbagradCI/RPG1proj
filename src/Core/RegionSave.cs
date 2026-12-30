using System.Collections.Generic;

namespace Rpg1.Core;

/// <summary>Сериализуемое состояние одного региона: Nemesis-мир, флаги прогресса, штурма и вторичных точек.</summary>
public sealed class RegionSaveEntry
{
    public string RegionId { get; set; } = "forest";
    public bool Visited { get; set; }
    public bool CommanderDefeated { get; set; }
    /// <summary>План штурма цитадели активирован в пещере (нужен, чтобы «шов» открыл вход в цитадель).</summary>
    public bool AssaultArmed { get; set; }
    public bool TrialDone { get; set; }
    public bool AltarDone { get; set; }
    public bool CacheDone { get; set; }
    /// <summary>Вступительная катсцена первого выхода в регион показана.</summary>
    public bool IntroCutsceneSeen { get; set; }
    /// <summary>Катсцена штурма цитадели региона показана.</summary>
    public bool AssaultCutsceneSeen { get; set; }
    public int SpawnDay { get; set; }
    public List<int> DeadSpawnKeys { get; set; } = new();
    public List<int> TalkedCaptains { get; set; } = new();
    public NemesisSnapshot Nemesis { get; set; }
}

/// <summary>Все регионы в сохранении (time freeze: у каждого мира свой день и своё состояние).</summary>
public sealed class RegionWorldsSnapshot
{
    public string CurrentRegionId { get; set; } = "forest";
    /// <summary>Версия полей катсцен: 0 — старый сейв без флагов (мигрируется по Visited/CommanderDefeated).</summary>
    public int CutsceneVersion { get; set; }
    public List<RegionSaveEntry> Regions { get; set; } = new();
}

/// <summary>
/// Условия открытия регионов: сюжетная печать предыдущего региона + уровень.
/// Старые уровни M6 (20/30/40) сохранены только для миграции старых сохранений.
/// </summary>
public static class RegionUnlock
{
    public const int Forest = 1;
    public const int Swamp = 16;
    public const int Highlands = 26;
    public const int Underground = 36;

    public const int LegacySwamp = 20;
    public const int LegacyHighlands = 30;
    public const int LegacyUnderground = 40;

    public static int RequiredLevel(string regionId) => regionId switch
    {
        "swamp" => Swamp,
        "highlands" => Highlands,
        "underground" => Underground,
        _ => Forest,
    };

    /// <summary>Старый порог открытия по уровню (для миграции сейвов M6).</summary>
    public static int LegacyLevel(string regionId) => regionId switch
    {
        "swamp" => LegacySwamp,
        "highlands" => LegacyHighlands,
        "underground" => LegacyUnderground,
        _ => Forest,
    };

    /// <summary>Открыт ли регион: лес всегда, остальные — уровень + снятая сюжетная печать.</summary>
    public static bool IsUnlocked(string regionId, int level, StoryState story)
    {
        if (regionId == "forest") return true;
        if (regionId != "swamp" && regionId != "highlands" && regionId != "underground") return false;
        if (level < RequiredLevel(regionId)) return false;
        return story != null && story.HasFlag(StoryRules.UnlockFlag(regionId));
    }

    /// <summary>Короткая причина, почему регион ещё закрыт (для меню пещеры).</summary>
    public static string GateHint(string regionId, int level, StoryState story)
    {
        if (regionId == "forest" || IsUnlocked(regionId, level, story)) return "";
        string name = RegionName(regionId);
        int need = RequiredLevel(regionId);
        if (level < need)
        {
            return $"«{name}» откроется на {need} уровне (сейчас {level}).";
        }
        return regionId switch
        {
            "swamp" => $"«{name}» за лесной печатью: победите воеводу Гарена и прочтите его грамоту у цитадели.",
            "highlands" => $"«{name}» за топяной печатью: победите полководца Корвина в затонувшей цитадели.",
            "underground" => $"«{name}» за горной печатью: победите воеводу Асгера в горной цитадели.",
            _ => $"«{name}» ещё закрыт.",
        };
    }

    private static string RegionName(string regionId)
    {
        foreach (NemesisRegionDef def in NemesisDefs.Regions)
        {
            if (def.Id == regionId) return def.NameRu;
        }
        return regionId;
    }
}
