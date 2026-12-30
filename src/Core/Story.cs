using System;
using System.Collections.Generic;
using System.Linq;

namespace Rpg1.Core;

/// <summary>Тип события, продвигающего шаг основной сюжетной цепи.</summary>
public enum StoryTriggerKind
{
    RegionEntered,
    WarlordDefeated,
    PointRead,
}

/// <summary>Тон флейвор-выбора: клык (сила, добыча) или корни (память, старый уклад).</summary>
public enum StoryTone
{
    Fang,
    Root,
}

/// <summary>Шаг основной сюжетной цепи. Шаги проходятся строго по порядку.</summary>
public sealed class StoryStageDef
{
    public string Id { get; init; } = "";
    public string RegionId { get; init; } = "forest";
    public string Chapter { get; init; } = "";
    public string Title { get; init; } = "";
    public string Objective { get; init; } = "";
    /// <summary>Короткая формулировка цели для HUD в лесу.</summary>
    public string ShortObjective { get; init; } = "";
    public string Chronicle { get; init; } = "";
    public StoryTriggerKind Trigger { get; init; }
    public string Target { get; init; } = "";
    /// <summary>Регион, который открывает снятие этой печати (пусто — никакой).</summary>
    public string UnlockRegion { get; init; } = "";
}

public sealed class StoryChoiceOptionDef
{
    public string Id { get; init; } = "";
    public string Label { get; init; } = "";
    public StoryTone Tone { get; init; }
    public string ResultToast { get; init; } = "";
    public string Chronicle { get; init; } = "";
}

/// <summary>Флейвор-выбор у сюжетной точки: два варианта, локальное последствие, без ветвления основной цепи.</summary>
public sealed class StoryChoiceDef
{
    public string Id { get; init; } = "";
    public string RegionId { get; init; } = "forest";
    public string Title { get; init; } = "";
    public string Prompt { get; init; } = "";
    public StoryChoiceOptionDef[] Options { get; init; } = Array.Empty<StoryChoiceOptionDef>();
}

public sealed class StoryObjectiveDef
{
    public string Flag { get; init; } = "";
    public string Text { get; init; } = "";
}

/// <summary>Региональная сюжетная линия (необязательная для основной цепи).</summary>
public sealed class StoryQuestDef
{
    public string Id { get; init; } = "";
    public string RegionId { get; init; } = "forest";
    public string Title { get; init; } = "";
    public string Summary { get; init; } = "";
    public string CompleteNote { get; init; } = "";
    public StoryObjectiveDef[] Objectives { get; init; } = Array.Empty<StoryObjectiveDef>();
}

/// <summary>Сериализуемое состояние сюжета: шаг основной цепи, флаги событий, выборы и летопись.</summary>
public sealed class StoryState
{
    public int Version { get; set; } = 1;
    public int Stage { get; set; }
    public List<string> Flags { get; set; } = new();
    public Dictionary<string, string> Choices { get; set; } = new();
    public List<string> Chronicle { get; set; } = new();
    public List<string> ChoiceNotes { get; set; } = new();
    public List<string> CompletedQuests { get; set; } = new();
    public bool FinaleSeen { get; set; }
    /// <summary>Финальная катсцена «Право клыка» уже показана (не проигрывать повторно).</summary>
    public bool FinaleCutsceneSeen { get; set; }
    public string EpilogueVariant { get; set; } = "";

    public bool HasFlag(string flag)
    {
        return !string.IsNullOrEmpty(flag) && Flags != null && Flags.Contains(flag);
    }

    public bool AddFlag(string flag)
    {
        if (string.IsNullOrEmpty(flag)) return false;
        Flags ??= new List<string>();
        if (Flags.Contains(flag)) return false;
        Flags.Add(flag);
        return true;
    }

    public bool HasChoice(string choiceId)
    {
        return !string.IsNullOrEmpty(choiceId) && Choices != null && Choices.ContainsKey(choiceId);
    }

    public string ChoiceOf(string choiceId)
    {
        if (string.IsNullOrEmpty(choiceId) || Choices == null) return "";
        return Choices.TryGetValue(choiceId, out string value) ? value : "";
    }
}

/// <summary>Результат обработки сюжетного события: что завершилось и открылось.</summary>
public sealed class StoryUpdate
{
    public bool Changed { get; set; }
    public bool FinaleNow { get; set; }
    public List<StoryStageDef> CompletedStages { get; } = new();
    public List<StoryQuestDef> CompletedQuests { get; } = new();
    public List<string> UnlockedRegions { get; } = new();
}

public sealed class StoryChoiceResult
{
    public bool Ok { get; init; }
    public StoryChoiceDef Choice { get; init; }
    public StoryChoiceOptionDef Option { get; init; }
    public StoryUpdate Update { get; init; } = new();
}

/// <summary>Каталог сюжетного контента (тексты и структура — в StoryTexts.cs).</summary>
public static class StoryDefs
{
    public static IReadOnlyList<StoryStageDef> MainStages => StoryContent.MainStages;
    public static IReadOnlyList<StoryQuestDef> Quests => StoryContent.Quests;
    public static IReadOnlyList<StoryChoiceDef> Choices => StoryContent.Choices;
    public static int StageCount => StoryContent.MainStages.Length;

    public static StoryStageDef Stage(string id)
    {
        return StoryContent.MainStages.FirstOrDefault(s => s.Id == id);
    }

    public static StoryStageDef CurrentStage(StoryState state)
    {
        if (state == null) return StoryContent.MainStages[0];
        if (state.Stage < 0 || state.Stage >= StoryContent.MainStages.Length) return null;
        return StoryContent.MainStages[state.Stage];
    }

    public static StoryStageDef NextStage(StoryState state)
    {
        if (state == null) return StoryContent.MainStages.Length > 1 ? StoryContent.MainStages[1] : null;
        int index = state.Stage + 1;
        if (index < 0 || index >= StoryContent.MainStages.Length) return null;
        return StoryContent.MainStages[index];
    }

    public static string CurrentObjective(StoryState state)
    {
        StoryStageDef stage = CurrentStage(state);
        if (stage != null) return stage.Objective;
        return state != null && state.FinaleSeen ? "Эпилог: поход окончен." : "Летопись завершена.";
    }

    public static string CurrentShortObjective(StoryState state)
    {
        StoryStageDef stage = CurrentStage(state);
        if (stage != null) return stage.ShortObjective.Length > 0 ? stage.ShortObjective : stage.Title;
        return state != null && state.FinaleSeen ? "Эпилог" : "Летопись завершена";
    }

    public static StoryChoiceDef Choice(string choiceId)
    {
        if (string.IsNullOrEmpty(choiceId)) return null;
        return StoryContent.Choices.FirstOrDefault(c => c.Id == choiceId);
    }

    public static StoryChoiceDef ChoiceForPoint(string pointId)
    {
        StoryPointDef point = Point(pointId);
        if (point == null || string.IsNullOrEmpty(point.ChoiceId)) return null;
        return Choice(point.ChoiceId);
    }

    /// <summary>Ищет сюжетную точку по id во всех регионах.</summary>
    public static StoryPointDef Point(string pointId)
    {
        if (string.IsNullOrEmpty(pointId)) return null;
        foreach (RegionLayoutBase layout in RegionLayouts.All)
        {
            foreach (StoryPointDef point in layout.StoryPoints)
            {
                if (point.Id == pointId) return point;
            }
        }
        return null;
    }

    public static StoryQuestDef Quest(string questId)
    {
        if (string.IsNullOrEmpty(questId)) return null;
        return StoryContent.Quests.FirstOrDefault(q => q.Id == questId);
    }

    public static StoryQuestDef QuestForRegion(string regionId)
    {
        return StoryContent.Quests.FirstOrDefault(q => q.RegionId == regionId);
    }

    public static StoryChoiceOptionDef Option(StoryChoiceDef choice, string optionId)
    {
        if (choice == null || choice.Options == null) return null;
        return choice.Options.FirstOrDefault(o => o.Id == optionId);
    }

    public static string ToneName(StoryTone tone) => tone == StoryTone.Fang ? "Клык" : "Корни";

    public static string ToneColorHex(StoryTone tone) => tone == StoryTone.Fang ? "#e88a6a" : "#8fd8a8";

    public static string RegionName(string regionId)
    {
        foreach (NemesisRegionDef def in NemesisDefs.Regions)
        {
            if (def.Id == regionId) return def.NameRu;
        }
        return regionId;
    }

    public static int DefeatedSeals(StoryState state)
    {
        if (state == null) return 0;
        int n = 0;
        foreach (string region in new[] { "forest", "swamp", "highlands", "underground" })
        {
            if (state.HasFlag(StoryRules.WarlordFlag(region))) n++;
        }
        return n;
    }

    public static string StageToast(StoryStageDef stage)
    {
        if (stage == null) return "";
        return $"Летопись: {stage.Title}.";
    }

    public static string QuestToast(StoryQuestDef quest)
    {
        if (quest == null) return "";
        return $"Линия региона завершена: «{quest.Title}».";
    }

    public static string UnlockToast(string regionId, int level)
    {
        string name = RegionName(regionId);
        int need = RegionUnlock.RequiredLevel(regionId);
        if (level >= need) return $"Путь открыт: {name} (вкладка в пещере, с {need} уровня).";
        return $"Печать снята, но силы пока малы: {name} — с {need} уровня.";
    }

    public static string EpilogueWord(string variant)
    {
        return variant switch
        {
            "fang" => "КЛЫК",
            "root" => "КОРНИ",
            _ => "РАВНОВЕСИЕ",
        };
    }

    public static string EpilogueTitle(StoryState state)
    {
        if (state == null) return "ЭПИЛОГ";
        string variant = state.EpilogueVariant.Length > 0 ? state.EpilogueVariant : StoryRules.EpilogueVariant(state);
        return "ЭПИЛОГ · " + EpilogueWord(variant);
    }
}

/// <summary>
/// Чистые правила сюжета: события → флаги → шаги → квесты, выборы, тон эпилога.
/// Не зависят от Godot и от UI, поэтому полностью проверяются headless-тестами.
/// </summary>
public static class StoryRules
{
    public const int CurrentVersion = 1;

    public static string RegionFlag(string regionId) => "region:" + regionId;
    public static string WarlordFlag(string regionId) => "warlord:" + regionId;
    public static string PointFlag(string pointId) => "point:" + pointId;
    public static string ChoiceFlag(string choiceId) => "choice:" + choiceId;
    public static string UnlockFlag(string regionId) => "unlock:" + regionId;

    public static string SecondaryKindKey(SecondaryKind kind) => kind switch
    {
        SecondaryKind.Trial => "trial",
        SecondaryKind.Altar => "altar",
        _ => "cache",
    };

    public static string SecondaryFlag(string regionId, SecondaryKind kind) => "secondary:" + regionId + ":" + SecondaryKindKey(kind);

    public static string SecondaryFlag(string regionId, string kindKey) => "secondary:" + regionId + ":" + kindKey;

    /// <summary>Добавляет флаг события, продвигает основную цепь и пересчитывает региональные линии.</summary>
    public static StoryUpdate ApplyEvent(StoryState state, string flag)
    {
        var update = new StoryUpdate();
        if (state == null) return update;
        EnsureCollections(state);
        if (state.AddFlag(flag)) update.Changed = true;
        Advance(state, update);
        EvaluateQuests(state, update);
        if (state.Stage >= StoryDefs.StageCount && !state.FinaleSeen)
        {
            MarkFinale(state);
            update.Changed = true;
        }
        return update;
    }

    /// <summary>Регистрирует флейвор-выбор. Повторный или неизвестный выбор отклоняется.</summary>
    public static StoryChoiceResult Choose(StoryState state, string choiceId, string optionId)
    {
        var result = new StoryChoiceResult();
        if (state == null) return result;
        EnsureCollections(state);
        StoryChoiceDef def = StoryDefs.Choice(choiceId);
        if (def == null) return result;
        if (state.Choices.ContainsKey(choiceId)) return result;
        StoryChoiceOptionDef option = StoryDefs.Option(def, optionId);
        if (option == null) return result;

        state.Choices[choiceId] = option.Id;
        string flag = ChoiceFlag(choiceId);
        state.AddFlag(flag);
        if (!string.IsNullOrEmpty(option.Chronicle)) state.ChoiceNotes.Add(option.Chronicle);

        var update = new StoryUpdate { Changed = true };
        Advance(state, update);
        EvaluateQuests(state, update);
        if (state.Stage >= StoryDefs.StageCount && !state.FinaleSeen)
        {
            MarkFinale(state);
            update.Changed = true;
        }
        return new StoryChoiceResult { Ok = true, Choice = def, Option = option, Update = update };
    }

    /// <summary>Продвигает шаги, условия которых уже выполнены (в том числе флаги, полученные до текущего шага).</summary>
    public static void Advance(StoryState state, StoryUpdate update)
    {
        if (state == null) return;
        EnsureCollections(state);
        IReadOnlyList<StoryStageDef> stages = StoryDefs.MainStages;
        if (state.Stage < 0) state.Stage = 0;
        while (state.Stage < stages.Count)
        {
            StoryStageDef stage = stages[state.Stage];
            if (!IsSatisfied(stage, state)) break;
            state.Stage++;
            if (!string.IsNullOrEmpty(stage.Chronicle)) state.Chronicle.Add(stage.Chronicle);
            if (!string.IsNullOrEmpty(stage.UnlockRegion))
            {
                if (state.AddFlag(UnlockFlag(stage.UnlockRegion)) && update != null)
                {
                    update.UnlockedRegions.Add(stage.UnlockRegion);
                }
            }
            if (update != null)
            {
                update.CompletedStages.Add(stage);
                update.Changed = true;
                if (state.Stage >= stages.Count) update.FinaleNow = true;
            }
        }
    }

    public static bool IsSatisfied(StoryStageDef stage, StoryState state)
    {
        if (stage == null || state == null) return false;
        return stage.Trigger switch
        {
            StoryTriggerKind.RegionEntered => state.HasFlag(RegionFlag(stage.Target)),
            StoryTriggerKind.WarlordDefeated => state.HasFlag(WarlordFlag(stage.Target)),
            StoryTriggerKind.PointRead => state.HasFlag(PointFlag(stage.Target)),
            _ => false,
        };
    }

    public static void EvaluateQuests(StoryState state, StoryUpdate update)
    {
        if (state == null) return;
        EnsureCollections(state);
        foreach (StoryQuestDef quest in StoryDefs.Quests)
        {
            if (state.CompletedQuests.Contains(quest.Id)) continue;
            bool done = true;
            foreach (StoryObjectiveDef objective in quest.Objectives)
            {
                if (!state.HasFlag(objective.Flag)) { done = false; break; }
            }
            if (!done) continue;
            state.CompletedQuests.Add(quest.Id);
            if (update != null)
            {
                update.CompletedQuests.Add(quest);
                update.Changed = true;
            }
        }
    }

    public static int QuestProgress(StoryState state, StoryQuestDef quest)
    {
        if (state == null || quest == null) return 0;
        int n = 0;
        foreach (StoryObjectiveDef objective in quest.Objectives)
        {
            if (state.HasFlag(objective.Flag)) n++;
        }
        return n;
    }

    public static bool IsQuestDone(StoryState state, StoryQuestDef quest)
    {
        if (state == null || quest == null) return false;
        return quest.Objectives.Length > 0 && QuestProgress(state, quest) >= quest.Objectives.Length;
    }

    public static void ToneCounts(StoryState state, out int fang, out int root)
    {
        fang = 0;
        root = 0;
        if (state == null || state.Choices == null) return;
        foreach (StoryChoiceDef choice in StoryDefs.Choices)
        {
            if (!state.Choices.TryGetValue(choice.Id, out string optionId)) continue;
            StoryChoiceOptionDef option = StoryDefs.Option(choice, optionId);
            if (option == null) continue;
            if (option.Tone == StoryTone.Fang) fang++;
            else root++;
        }
    }

    /// <summary>Вариант эпилога по большинству выборов: "fang", "root" или "balance" при равенстве.</summary>
    public static string EpilogueVariant(StoryState state)
    {
        ToneCounts(state, out int fang, out int root);
        if (fang > root) return "fang";
        if (root > fang) return "root";
        return "balance";
    }

    /// <summary>Фиксирует финальный вариант эпилога (после финала выборы больше не меняют его).</summary>
    public static void MarkFinale(StoryState state)
    {
        if (state == null) return;
        if (string.IsNullOrEmpty(state.EpilogueVariant)) state.EpilogueVariant = EpilogueVariant(state);
        state.FinaleSeen = true;
    }

    /// <summary>Добавляет флаги открытия регионов по старым порогам M6 (только для миграции старых сейвов).</summary>
    public static StoryUpdate ApplyLegacyUnlocks(StoryState state, int level)
    {
        var update = new StoryUpdate();
        if (state == null) return update;
        EnsureCollections(state);
        foreach (string regionId in new[] { "swamp", "highlands", "underground" })
        {
            if (level < RegionUnlock.LegacyLevel(regionId)) continue;
            if (state.AddFlag(UnlockFlag(regionId)))
            {
                update.Changed = true;
                update.UnlockedRegions.Add(regionId);
            }
        }
        if (state.Stage >= StoryDefs.StageCount && !state.FinaleSeen)
        {
            MarkFinale(state);
            update.Changed = true;
        }
        return update;
    }

    /// <summary>Приводит загруженное состояние в согласованный вид: коллекции, границы шага, летопись, флаги печатей.</summary>
    public static void Normalize(StoryState state)
    {
        if (state == null) return;
        EnsureCollections(state);
        state.Flags = state.Flags.Where(f => !string.IsNullOrEmpty(f)).Distinct().ToList();
        state.Chronicle = state.Chronicle.Where(c => !string.IsNullOrEmpty(c)).ToList();
        state.ChoiceNotes = state.ChoiceNotes.Where(c => !string.IsNullOrEmpty(c)).ToList();
        state.CompletedQuests = state.CompletedQuests.Where(q => StoryDefs.Quest(q) != null).Distinct().ToList();

        // Убираем неизвестные выборы и восстанавливаем их флаги.
        var cleanChoices = new Dictionary<string, string>();
        foreach (StoryChoiceDef choice in StoryDefs.Choices)
        {
            if (!state.Choices.TryGetValue(choice.Id, out string optionId)) continue;
            StoryChoiceOptionDef option = StoryDefs.Option(choice, optionId);
            if (option == null) continue;
            cleanChoices[choice.Id] = option.Id;
            state.AddFlag(ChoiceFlag(choice.Id));
        }
        state.Choices = cleanChoices;
        // Флаги выборов без соответствующего валидного выбора тоже удаляем.
        const string choicePrefix = "choice:";
        state.Flags = state.Flags
            .Where(f => !f.StartsWith(choicePrefix) || cleanChoices.ContainsKey(f.Substring(choicePrefix.Length)))
            .ToList();

        IReadOnlyList<StoryStageDef> stages = StoryDefs.MainStages;
        state.Stage = Math.Clamp(state.Stage, 0, stages.Count);
        for (int i = 0; i < state.Stage; i++)
        {
            StoryStageDef done = stages[i];
            if (!string.IsNullOrEmpty(done.UnlockRegion)) state.AddFlag(UnlockFlag(done.UnlockRegion));
        }
        // Летопись производна от числа пройденных шагов; восстанавливаем/подрезаем при расхождении.
        var expected = new List<string>();
        for (int i = 0; i < state.Stage; i++)
        {
            if (!string.IsNullOrEmpty(stages[i].Chronicle)) expected.Add(stages[i].Chronicle);
        }
        if (state.Chronicle.Count != expected.Count)
        {
            state.Chronicle = expected;
        }

        var silent = new StoryUpdate();
        Advance(state, silent);
        EvaluateQuests(state, silent);
        if (state.Stage >= stages.Count && !state.FinaleSeen)
        {
            MarkFinale(state);
        }
    }

    private static void EnsureCollections(StoryState state)
    {
        state.Flags ??= new List<string>();
        state.Choices ??= new Dictionary<string, string>();
        state.Chronicle ??= new List<string>();
        state.ChoiceNotes ??= new List<string>();
        state.CompletedQuests ??= new List<string>();
        state.EpilogueVariant ??= "";
    }
}
