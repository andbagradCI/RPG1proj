using System.Collections.Generic;
using System.Linq;

namespace Rpg1.Core;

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
}

public static class WarlordDefs
{
    public static readonly WarlordDef[] All =
    {
        new()
        {
            RegionId = "forest", TitleRu = "Лесной воевода", FirstName = "Гарен", Epithet = "Лесной воевода",
            Archetype = CaptainArchetype.Knight, Traits = new[] { TraitType.ColdBlooded, TraitType.Proud },
            XpReward = 300, RareDrop = 2, ColorHex = "#8fa2bf",
        },
        new()
        {
            RegionId = "swamp", TitleRu = "Топяной полководец", FirstName = "Корвин", Epithet = "Топяной пастырь",
            Archetype = CaptainArchetype.Priest, Traits = new[] { TraitType.Fanatic, TraitType.ColdBlooded },
            XpReward = 360, RareDrop = 2, ColorHex = "#c9a86a",
        },
        new()
        {
            RegionId = "highlands", TitleRu = "Горный полководец", FirstName = "Асгер", Epithet = "Горный воевода",
            Archetype = CaptainArchetype.Ranger, Traits = new[] { TraitType.ColdBlooded, TraitType.Vengeful },
            XpReward = 420, RareDrop = 3, ColorHex = "#8fb7d9",
        },
        new()
        {
            RegionId = "underground", TitleRu = "Верховный полководец", FirstName = "Морвен", Epithet = "Верховный полководец",
            Archetype = CaptainArchetype.Mage, Traits = new[] { TraitType.ColdBlooded, TraitType.Proud },
            XpReward = 500, RareDrop = 3, ColorHex = "#b08fe0",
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
