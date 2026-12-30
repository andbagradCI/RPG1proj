using System.Collections.Generic;

namespace Rpg1.Core;

/// <summary>Описание катсцены: идентификатор, вид, регион, титры и акцентный цвет.</summary>
public sealed class CutsceneDef
{
    public string Id { get; init; } = "";
    /// <summary>Вид: region (первый выход в локацию), assault (штурм цитадели), story (сюжетная).</summary>
    public string Kind { get; init; } = "";
    public string RegionId { get; init; } = "";
    /// <summary>Надзаголовок (мелкая строка в верхней плашке).</summary>
    public string Overline { get; init; } = "";
    public string Title { get; init; } = "";
    /// <summary>Краткое описание для документации/тестов.</summary>
    public string Summary { get; init; } = "";
    public string AccentHex { get; init; } = "#ffd98a";
}

/// <summary>
/// Каталог катсен на движке: по одной на первый выход в каждую из 4 локаций, по одной на штурм каждой
/// из 4 цитаделей и сюжетные — пролог при новой игре и финал после последней печати.
/// </summary>
public static class CutsceneDefs
{
    public const string KindRegion = "region";
    public const string KindAssault = "assault";
    public const string KindStory = "story";

    public const string PrologueId = "story_prologue";
    public const string FinaleId = "story_finale";

    /// <summary>Версия сохранения катсен (флаги в RegionSaveEntry/StoryState).</summary>
    public const int SaveVersion = 1;

    public static readonly string[] RegionIds = { "forest", "swamp", "highlands", "underground" };

    private static readonly Dictionary<string, string> RegionAccent = new()
    {
        { "forest", "#ffd98a" },
        { "swamp", "#b6e0a0" },
        { "highlands", "#a9d8ff" },
        { "underground", "#c0a8ff" },
    };

    private static readonly Dictionary<string, string> RegionOverline = new()
    {
        { "forest", "ПЕРВЫЙ ВЫХОД · ЛЕС" },
        { "swamp", "ПЕРВЫЙ ВЫХОД · БОЛОТО" },
        { "highlands", "ПЕРВЫЙ ВЫХОД · НАГОРЬЕ" },
        { "underground", "ПЕРВЫЙ ВЫХОД · ТОННЕЛИ" },
    };

    private static readonly Dictionary<string, string> AssaultOverline = new()
    {
        { "forest", "ШТУРМ ЦИТАДЕЛИ · ЛЕС" },
        { "swamp", "ШТУРМ ЦИТАДЕЛИ · БОЛОТО" },
        { "highlands", "ШТУРМ ЦИТАДЕЛИ · НАГОРЬЕ" },
        { "underground", "ШТУРМ ЦИТАДЕЛИ · ТОННЕЛИ" },
    };

    private static readonly CutsceneDef[] Defs = Build();

    public static IReadOnlyList<CutsceneDef> All => Defs;

    public static string RegionIntroId(string regionId) => KindRegion + "_" + regionId;
    public static string AssaultId(string regionId) => KindAssault + "_" + regionId;

    public static CutsceneDef Find(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        foreach (CutsceneDef def in Defs)
        {
            if (def.Id == id) return def;
        }
        return null;
    }

    public static CutsceneDef RegionIntro(string regionId) => Find(RegionIntroId(regionId));
    public static CutsceneDef Assault(string regionId) => Find(AssaultId(regionId));
    public static CutsceneDef Prologue => Find(PrologueId);
    public static CutsceneDef Finale => Find(FinaleId);

    public static bool IsRegionIntro(string id) => id != null && id.StartsWith(KindRegion + "_");
    public static bool IsAssault(string id) => id != null && id.StartsWith(KindAssault + "_");

    private static CutsceneDef[] Build()
    {
        var list = new List<CutsceneDef>();
        string[] regionTitles =
        {
            "Лес людей", "Гнилые болота", "Крутые нагорья", "Глубокие штольни",
        };
        string[] regionSummaries =
        {
            "Первый выход в Лес людей: тролль выходит из логова и видит чужие лагеря.",
            "Первый выход в Гнилые болота: туман, сваи и затонувшие часовни.",
            "Первый выход в Крутые нагорья: перевалы, террасы и снежные пики.",
            "Первый выход в Глубокие штольни: подземные штреки, руда и Древний зал.",
        };
        for (int i = 0; i < RegionIds.Length; i++)
        {
            string rid = RegionIds[i];
            list.Add(new CutsceneDef
            {
                Id = RegionIntroId(rid),
                Kind = KindRegion,
                RegionId = rid,
                Overline = RegionOverline[rid],
                Title = regionTitles[i],
                Summary = regionSummaries[i],
                AccentHex = RegionAccent[rid],
            });
        }
        foreach (string rid in RegionIds)
        {
            WarlordDef wd = WarlordDefs.ForRegion(rid);
            string title = wd != null ? $"{wd.FirstName} «{wd.Epithet}»" : RegionAccent[rid];
            list.Add(new CutsceneDef
            {
                Id = AssaultId(rid),
                Kind = KindAssault,
                RegionId = rid,
                Overline = AssaultOverline[rid],
                Title = title,
                Summary = $"Штурм цитадели региона «{rid}»: шов запечатывает арену, капитаны и орда встают рядом с полководцем.",
                AccentHex = RegionAccent[rid],
            });
        }
        list.Add(new CutsceneDef
        {
            Id = PrologueId,
            Kind = KindStory,
            RegionId = "forest",
            Overline = "ПРОЛОГ",
            Title = "Логово тролля",
            Summary = "Сюжетный пролог при новой игре: тролль просыпается в логове, люди уже в лесу.",
            AccentHex = "#ffd98a",
        });
        list.Add(new CutsceneDef
        {
            Id = FinaleId,
            Kind = KindStory,
            RegionId = "underground",
            Overline = "ФИНАЛ",
            Title = "Право клыка",
            Summary = "Сюжетный финал после последней печати: Древний зал пуст, лес снова принадлежит троллю.",
            AccentHex = "#ffd98a",
        });
        return list.ToArray();
    }
}
