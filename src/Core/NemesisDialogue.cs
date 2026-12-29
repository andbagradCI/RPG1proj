using System;
using System.Collections.Generic;
using System.Linq;

namespace Rpg1.Core;

public enum DialogueAction
{
    Fight,
    Devour,
    Leave,
    Continue,
    StoryChoice,
}

public sealed class DialogueLine
{
    public string Speaker { get; init; } = "";
    public string Text { get; init; } = "";
    public bool Inner { get; init; }
}

public sealed class DialogueOption
{
    public string Key { get; init; } = "1";
    public string Label { get; init; } = "";
    public DialogueAction Action { get; init; }
    /// <summary>Для Action=StoryChoice: id флейвор-выбора и выбранного варианта.</summary>
    public string StoryChoiceId { get; init; } = "";
    public string StoryOptionId { get; init; } = "";
}

public sealed class DialogueScene
{
    public string Title { get; init; } = "";
    public int CaptainId { get; init; } = -1;
    public List<DialogueLine> Lines { get; init; } = new();
    public List<DialogueOption> Options { get; init; } = new();
    public bool PausesGame { get; init; } = true;
    public float AutoCloseSeconds { get; init; }
    public bool HasStoryChoice
    {
        get
        {
            if (Options == null) return false;
            foreach (DialogueOption option in Options)
            {
                if (option.Action == DialogueAction.StoryChoice) return true;
            }
            return false;
        }
    }

    public DialogueScene WithTitle(string title) => new()
    {
        Title = title, CaptainId = CaptainId, Lines = Lines, Options = Options, PausesGame = PausesGame, AutoCloseSeconds = AutoCloseSeconds,
    };
}

/// <summary>
/// Тексты Nemesis: тролль немой, его реплики — действия и внутренний монолог; капитаны говорят вслух.
/// 5 сцен на капитана (встреча, возвращение, бой, отступление, победа/поражение), 6–10 строк, варианты по чертам и памяти.
/// </summary>
public static class NemesisDialogue
{
    public const string TrollSpeaker = "Тролль (мысли)";

    private static readonly string[] InnerLines =
    {
        "(Тролль молчит. Только клыки обнажаются.)",
        "(Слова чужака — пустой шум. Но запах страха тролль чует.)",
        "(Хочется рыкнуть. Или просто раздавить.)",
        "(Тролль не умеет говорить. Ему и не нужно.)",
        "(В голове одна мысль: этот пришёл сам.)",
        "(Тролль принюхивается: железо, пот, уверенность.)",
        "(Много слов. У тролля есть клыки — они короче.)",
        "(Чужак думает, что говорит с равным.)",
    };

    private static readonly string[][] IntroByArchetype =
    {
        // 0 Рыцарь
        new[]
        {
            "Стой, тварь. Эта земля — земля людей, и я не отдам её такой дряни.|Ты уже отведал моих дровосеков. Отведаешь и стали.",
            "Именем короны и клятвы: ни шагу дальше, порождение чащи.|Мой щит крепче твоей шкуры, а меч длиннее твоих клыков.",
            "Я видел, что ты сделал с лагерем. Что ж — меньше свидетелей позора.|Теперь свидетелей не будет вовсе: ни тебя, ни твоих когтей.",
            "Зверь пришёл сам? Удобно. Не придётся искать тебя по оврагам.|Выходи на честный бой, если в тебе осталось хоть что-то от воина.",
        },
        // 1 Дуэлянт
        new[]
        {
            "Эй, зверюга! Ты слишком неповоротлив для настоящего боя.|Один на один. Никаких сетей и стрел — только сталь.",
            "Я слышал, ты ломаешь латников пополам. Забавно.|Посмотрим, как ты справишься с тем, кто не подпускает к себе.",
            "Не убегай, тролль. Это моя земля, и я решаю, где тебе умирать.|И сегодня я решил: здесь.",
            "Ты пахнешь болотом и кровью. От крови — приятно.|Посмотрим, чья кровь сегодня прольётся.",
        },
        // 2 Егерь
        new[]
        {
            "Тише... Он ещё не знает, что уже в сетке.|Шаг, ещё шаг. Вот так.",
            "Следы глубокие — тяжёлый. Дыхание шумное — злой.|Хорошо. Злой зверь делает ошибки.",
            "Я не воюю с тобой в поле, тролль. Я жду там, где ты не ждёшь.|А жду я везде.",
            "Ветер донёс твой запах за триста шагов.|Значит, триста шагов — это всё, что тебе осталось пройти.",
        },
        // 3 Магистр
        new[]
        {
            "Какое грубое, но любопытное создание. Сколько в тебе силы...|Я разберу тебя на части, чтобы узнать, где она хранится.",
            "Ты — задача с известными переменными.|Я уже решил её в уме. Осталось записать ответ.",
            "Мои руны помнят тех, кто их недооценивал.|Скоро вспомнишь и ты.",
            "Не приближайся, зверь. Магия не любит, когда её трогают руками.|Впрочем, трогай. Мне нужен материал для опытов.",
        },
        // 4 Жрец-экзорцист
        new[]
        {
            "Прочь, порождение чащи! Я очищу эту землю от твоей скверны.|Огонь, соль и молитва — вот что тебя ждёт.",
            "Молись своим духам, тролль.|Мои молитвы уже услышаны.",
            "Ты не проклятие этого края. Ты его болезнь.|А я — лекарство. Горькое.",
            "Сколько душ ты сожрал, нечистый?|Столько же, сколько я вымолю обратно.",
        },
    };

    private static readonly string[] TraitLineProud =
    {
        "Я не стану прятаться в засадах, как трус. Выходи на честный бой.",
    };

    private static readonly string[] TraitLineCowardly =
    {
        "Я... я не боюсь тебя! Слышишь? Я вовсе не боюсь!",
        "Мои люди будут рядом. Много людей. Очень много!",
    };

    private static readonly string[] TraitLineVengeful =
    {
        "Ты оставил мне шрам. Я верну его сторицей — с процентами.",
        "Я помню каждый твой удар, зверь. Каждый.",
    };

    private static readonly string[] TraitLineFanatic =
    {
        "Нечисть не имеет права ступать по этой земле. Ни одна тварь!",
        "Твои духи бессильны против истинной веры!",
    };

    private static readonly string[] TraitLineGreedy =
    {
        "За твою голову казна заплатит звонкой монетой. А я люблю монеты.",
        "Ничего личного, зверь. Просто за тебя хорошо платят.",
    };

    private static readonly string[] TraitLineColdBlooded =
    {
        "Ни ярости, ни слов. Только расчёт и клинок.",
        "Не трать время на рычание. Это ничего не изменит.",
    };

    private static readonly string[][] RematchByArchetype =
    {
        new[]
        {
            "Ты думал, я не вернусь? Я вернулся — и я стал сильнее.|Мой шрам — не позор, а память о том, что тебя можно ранить.",
            "Прошлый бой многому меня научил, зверь.|Теперь я знаю, как ты бьёшь. И знаю, чего ты не ждёшь.",
        },
        new[]
        {
            "Ты думал, я не вернусь? Дуэль не окончена, пока один из нас дышит.|Я вернулся, чтобы закончить.",
            "Ты оставил меня в живых. Это была твоя последняя ошибка.|Я учился. Каждое утро. Каждую ночь.",
        },
        new[]
        {
            "Я больше не подставлюсь под твой удар, тролль.|Ловушка уже расставлена. Просто подойди.",
            "Ты ушёл из моей западни живым. Больше не уйдёшь.|Я переставил сети. И себя — ближе.",
        },
        new[]
        {
            "Я изучил твои способности, зверь. Все до единой.|Теперь ты — открытая книга. И я перепишу конец.",
            "Ты удивил меня в прошлый раз. Я не люблю удивляться.|Больше не удивлюсь.",
        },
        new[]
        {
            "Я выжил не по воле случая, а по воле небес.|И небеса велели мне вернуться.",
            "Ты думал, что сразил экзорциста? Я лишь очистился страданием.|Теперь я готов.",
        },
    };

    private static readonly string[] PartingLines =
    {
        "Ещё... не всё... Мы ещё встретимся, зверь!",
        "Я запомню это. Клянусь, запомню!",
        "Смейся, пока можешь. В следующий раз я приду готовым.",
        "Ты не убил меня — ты только разозлил!",
        "Ухожу... но эта земля — мой дом. Я вернусь.",
    };

    private static readonly string[] VictoryInner =
    {
        "(Тролль смотрит на поверженного врага. Тот больше не встанет.)",
        "(Ещё один. Их слова осыпаются, как сухая хвоя.)",
        "(Клыки сделали своё дело. Тролль довольно урчит.)",
        "(Можно было бы съесть. Но этот уже ничего не скажет.)",
    };

    private static readonly string[] LowHpLines =
    {
        "Хватит! Я не дамся так просто!",
        "Ты... ты слишком силён! Но я не сдамся!",
        "Всё, что у меня есть, — в последний удар!",
        "Ещё один такой удар — и я в земле. Не бывать этому!",
    };

    private static readonly string[] RetreatLines =
    {
        "Нет! Я не умру здесь!",
        "Прочь! Прочь от меня, чудовище!",
        "Довольно! Бой окончен!",
        "Я вернусь! Слышишь? Я вернусь!",
    };

    private static readonly string[] PlayerDeadLines =
    {
        "Так тебе и надо, тварь.",
        "Земля снова принадлежит людям.",
        "Конец твоему голоду, зверь.",
        "Отдыхай в своей норе. Навсегда.",
    };

    private static string Pick(string[] arr, int id, int salt)
    {
        if (arr == null || arr.Length == 0) return "";
        return arr[Math.Abs(id * 31 + salt) % arr.Length];
    }

    private static string Fill(string text, CaptainState c)
    {
        string adapt = c.Adaptations.Count > 0 ? NemesisDefs.Adaptation(c.Adaptations[^1]).NameRu.ToLowerInvariant() : "новая сила";
        return text
            .Replace("{name}", c.Name)
            .Replace("{first}", c.FirstName)
            .Replace("{arch}", c.ArchetypeNameRu)
            .Replace("{rank}", c.RankRu)
            .Replace("{adapt}", adapt)
            .Replace("{camp}", NemesisDefs.CampName(c.CampId));
    }

    private static DialogueLine Cap(CaptainState c, string text)
    {
        return new DialogueLine { Speaker = c.Name, Text = Fill(text, c), Inner = false };
    }

    private static DialogueLine Troll(string text)
    {
        return new DialogueLine { Speaker = TrollSpeaker, Text = text, Inner = true };
    }

    private static IEnumerable<DialogueLine> SplitCap(CaptainState c, string text)
    {
        foreach (string part in text.Split('|'))
        {
            if (part.Trim().Length > 0) yield return Cap(c, part.Trim());
        }
    }

    /// <summary>Первая встреча с капитаном (в лагере или в засаде). 7–10 строк, 3 варианта действий.</summary>
    public static DialogueScene FirstMeeting(CaptainState c, bool rematch = false, bool atCamp = true)
    {
        var lines = new List<DialogueLine>
        {
            Troll(Pick(InnerLines, c.Id, rematch ? 3 : 1)),
        };
        if (rematch && (c.HasMemory("defeated_by_player") || c.DefeatsSurvived > 0))
        {
            string[] rematchLines = RematchByArchetype[(int)c.Archetype];
            string text = Pick(rematchLines, c.Id, 5);
            if (c.Adaptations.Count > 0)
            {
                text += "|У меня теперь есть " + NemesisDefs.Adaptation(c.Adaptations[^1]).NameRu.ToLowerInvariant() + ". Попробуй пробить.";
            }
            lines.AddRange(SplitCap(c, text));
        }
        else
        {
            string[] intros = IntroByArchetype[(int)c.Archetype];
            lines.AddRange(SplitCap(c, Pick(intros, c.Id, atCamp ? 0 : 2)));
        }
        lines.Add(Troll(Pick(InnerLines, c.Id, 4)));
        // Реплика по черте характера.
        string[] traitLine = c.Traits.Count > 0 ? TraitLines(c.Traits[0], c.Id) : null;
        if (traitLine != null)
        {
            lines.Add(Cap(c, Pick(traitLine, c.Id, 2)));
        }
        // Реплика по памяти.
        if (c.HasMemory("troll_retreated"))
        {
            lines.Add(Cap(c, "Ты уже убегал от меня, тролль. Я запомнил. Сегодня не убежишь."));
        }
        else if (c.HasMemory("defeated_player"))
        {
            lines.Add(Cap(c, "Я уже побеждал тебя, зверь. Ты забыл? А я — нет."));
        }
        else if (c.HasMemory("troll_left"))
        {
            lines.Add(Cap(c, "В прошлый раз ты ушёл, не приняв боя. Сегодня я не дам тебе уйти."));
        }
        if (c.Traits.Count > 1)
        {
            lines.Add(Cap(c, TraitFlavorSecond(c.Traits[1], c)));
        }
        lines.Add(Troll(Pick(InnerLines, c.Id, 6)));

        var options = new List<DialogueOption>
        {
            new() { Key = "1", Label = "Рык — принять бой", Action = DialogueAction.Fight },
            new() { Key = "2", Label = "Съесть", Action = DialogueAction.Devour },
            new() { Key = "3", Label = "Уйти", Action = DialogueAction.Leave },
        };
        string title = rematch ? $"Возвращение: {c.Name}" : $"{c.Name} — {c.ArchetypeNameRu}, {c.RankRu}";
        return new DialogueScene { Title = title, CaptainId = c.Id, Lines = lines, Options = options };
    }

    private static string[] TraitLines(TraitType t, int id) => t switch
    {
        TraitType.Proud => TraitLineProud,
        TraitType.Cowardly => TraitLineCowardly,
        TraitType.Vengeful => TraitLineVengeful,
        TraitType.Fanatic => TraitLineFanatic,
        TraitType.Greedy => TraitLineGreedy,
        TraitType.ColdBlooded => TraitLineColdBlooded,
        _ => null,
    };

    private static string TraitFlavorSecond(TraitType t, CaptainState c)
    {
        string[] lines = t switch
        {
            TraitType.Proud => new[] { "Но сначала — слово. Я не бью в спину, даже зверю." },
            TraitType.Cowardly => new[] { "Если станет жарко — я не обязан умирать здесь, так ведь?" },
            TraitType.Vengeful => new[] { "Мои люди уже точат клинки. Для тебя." },
            TraitType.Fanatic => new[] { "Каждая молитва — это гвоздь в твой гроб." },
            TraitType.Greedy => new[] { "Интересно, сколько дадут за клык тролля?" },
            TraitType.ColdBlooded => new[] { "Твоя ярость — ресурс. Я умею ждать, пока он иссякнет." },
            _ => new[] { "" },
        };
        return Pick(lines, c.Id, 8);
    }

    /// <summary>Сцена после побега капитана (5–6 строк).</summary>
    public static DialogueScene PostEscapeScene(CaptainState c, string adaptationName, string lostCampName)
    {
        string parting = Pick(PartingLines, c.Id, 7);
        var lines = new List<DialogueLine>
        {
            Cap(c, parting),
            Troll("(Тролль смотрит вслед. Добыча ушла — но оставила запах.)"),
            Troll(adaptationName.Length > 0 ? $"(Теперь у него есть {adaptationName.ToLowerInvariant()}. В следующий раз будет труднее.)" : "(Он запомнил этот бой. В следующий раз будет труднее.)"),
        };
        if (!string.IsNullOrEmpty(lostCampName))
        {
            lines.Add(Troll($"(Лагерь «{lostCampName}» остался без хозяина. Кто-то придёт на готовое.)"));
        }
        lines.Add(Cap(c, Pick(new[]
        {
            "Я вернусь другим. Лучше. Злее.",
            "Запомни этот день, зверь. Я — запомнил.",
            "Беги, пока можешь. Я найду тебя.",
        }, c.Id, 9)));
        return new DialogueScene
        {
            Title = $"{c.Name} уходит",
            CaptainId = c.Id,
            Lines = lines,
            Options = new List<DialogueOption> { new() { Key = "1", Label = "Дальше", Action = DialogueAction.Continue } },
        };
    }

    /// <summary>Строки после гибели капитана (внутренний монолог, без паузы).</summary>
    public static List<string> VictoryLines(CaptainState c)
    {
        return new List<string>
        {
            Pick(VictoryInner, c.Id, 11),
            $"({c.Name} не вернётся. Край запомнит это по-своему.)",
        };
    }

    /// <summary>Короткая реплика в бою: low_hp | retreat | player_dead | taunt | block | heal.</summary>
    public static string InFightLine(CaptainState c, string trigger)
    {
        return trigger switch
        {
            "low_hp" => Pick(LowHpLines, c.Id, 12),
            "retreat" => Pick(RetreatLines, c.Id, 13),
            "player_dead" => Pick(PlayerDeadLines, c.Id, 14),
            "taunt" => c.HasTrait(TraitType.Vengeful)
                ? "Ты ещё здесь, зверь? Я думал, ты уже сбежал."
                : "Ну давай, покажи, на что ты способен.",
            "eat_blocked" => "Меня не съесть, зверь. Подавишься.",
            "eat" => "Что ты делаешь?! Отпусти—",
            "heal" => "Свет не оставит верных без помощи!",
            "bless" => "Да пребудет благословение с нами!",
            "call" => "Ко мне, люди! Тварь перед нами!",
            _ => "",
        };
    }

    /// <summary>Короткая фраза капитана на случай, если тролль выбрал «Уйти».</summary>
    public static string LeaveLine(CaptainState c)
    {
        return c.HasTrait(TraitType.Cowardly)
            ? "Вот и правильно... Уходи, пока можешь!"
            : c.HasTrait(TraitType.Proud)
                ? "Бежишь, зверь? Я так и знал."
                : "Уходи. Я не стану бегать за тобой по этому краю.";
    }

    /// <summary>Строки сцены «капитан победил тролля» (показываются в пещере после смерти).</summary>
    public static List<string> PlayerDeathLines(IEnumerable<CaptainState> captains)
    {
        var lines = new List<string>();
        foreach (CaptainState c in captains)
        {
            lines.Add($"{c.Name}: «{Pick(PlayerDeadLines, c.Id, 15)}»");
        }
        return lines;
    }

    /// <summary>Человекочитаемая память капитана для журнала.</summary>
    public static List<string> MemoryLines(CaptainState c)
    {
        var lines = new List<string>();
        foreach (MemoryEntry m in c.Memory)
        {
            switch (m.Type)
            {
                case "defeated_by_player":
                {
                    string extra = "";
                    int idx = m.Detail.IndexOf(':');
                    if (idx >= 0)
                    {
                        string[] srcs = m.Detail[(idx + 1)..].Split(',', StringSplitOptions.RemoveEmptyEntries);
                        extra = " Способности: " + string.Join(", ", srcs.Select(s => CaptainRules.SourceRu(s).ToLowerInvariant())) + ".";
                    }
                    lines.Add($"День {m.Day}: разбит троллем, но выжил.{extra}");
                    break;
                }
                case "defeated_player":
                    lines.Add($"День {m.Day}: побеждал тролля.");
                    break;
                case "troll_retreated":
                    lines.Add($"День {m.Day}: тролль ушёл от боя.");
                    break;
                case "lost_fight":
                    lines.Add($"День {m.Day}: проиграл схватку ({m.Detail}).");
                    break;
                case "rival_dead":
                    lines.Add($"День {m.Day}: его соперник {m.Detail} погиб.");
                    break;
                case "troll_left":
                    lines.Add($"День {m.Day}: тролль отказался от боя.");
                    break;
            }
        }
        if (lines.Count == 0) lines.Add("Пока не пересекался с троллём.");
        return lines;
    }

    /// <summary>Отношения капитана с другими живыми капитанами (для журнала).</summary>
    public static List<string> RelationLines(CaptainState c, NemesisWorld world)
    {
        var lines = new List<string>();
        foreach (RelationEntry r in c.Relations.Values.OrderBy(x => x.Score))
        {
            if (!world.Captains.TryGetValue(r.OtherId, out CaptainState o) || !o.IsAlive) continue;
            if (r.Kind == RelationKind.Neutral && Math.Abs(r.Score) < 15) continue;
            string note = r.Kind switch
            {
                RelationKind.Ally => "союзник",
                RelationKind.Rival => "соперник",
                RelationKind.Enemy => "враг",
                RelationKind.Debtor => "должник",
                _ => "нейтрально",
            };
            lines.Add($"{o.Name} ({o.ArchetypeNameRu}) — {note}");
        }
        if (lines.Count == 0) lines.Add("Заметных связей нет.");
        return lines;
    }
}
