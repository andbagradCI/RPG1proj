using System.Collections.Generic;

namespace Rpg1.Core;

/// <summary>Сериализуемое состояние одного региона: Nemesis-мир, флаги прогресса и вторичных точек.</summary>
public sealed class RegionSaveEntry
{
    public string RegionId { get; set; } = "forest";
    public bool Visited { get; set; }
    public bool CommanderDefeated { get; set; }
    public bool TrialDone { get; set; }
    public bool AltarDone { get; set; }
    public bool CacheDone { get; set; }
    public int SpawnDay { get; set; }
    public List<int> DeadSpawnKeys { get; set; } = new();
    public List<int> TalkedCaptains { get; set; } = new();
    public NemesisSnapshot Nemesis { get; set; }
}

/// <summary>Все регионы в сохранении (time freeze: у каждого мира свой день и своё состояние).</summary>
public sealed class RegionWorldsSnapshot
{
    public string CurrentRegionId { get; set; } = "forest";
    public List<RegionSaveEntry> Regions { get; set; } = new();
}

/// <summary>Уровни открытия регионов (пока что по уровню; позже — сюжетные квесты/полководцы).</summary>
public static class RegionUnlock
{
    public const int Forest = 1;
    public const int Swamp = 20;
    public const int Highlands = 30;
    public const int Underground = 40;

    public static int RequiredLevel(string regionId) => regionId switch
    {
        "swamp" => Swamp,
        "highlands" => Highlands,
        "underground" => Underground,
        _ => Forest,
    };
}
