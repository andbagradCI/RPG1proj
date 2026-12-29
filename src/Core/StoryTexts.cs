using System;
using System.Collections.Generic;

namespace Rpg1.Core;

/// <summary>
/// Тексты сюжетного пакета M7 «Право клыка»: основная цепь, региональные линии, флейвор-выборы,
/// сцены сюжетных точек и варианты эпилога. Тролль по-прежнему немой: его реплики — внутренний монолог.
/// </summary>
public static class StoryContent
{
    private static StoryObjectiveDef Obj(string flag, string text) => new() { Flag = flag, Text = text };

    public static readonly StoryStageDef[] MainStages =
    {
        new()
        {
            Id = "forest_leave", RegionId = "forest", Chapter = "Лес людей", Title = "Из логова",
            ShortObjective = "Выйти в Лес людей",
            Objective = "Выйти из логова в Лес людей.",
            Chronicle = "Тролль вышел из логова. Лес встретил его тишиной — той, что бывает, когда хозяев давно нет.",
            Trigger = StoryTriggerKind.RegionEntered, Target = "forest",
        },
        new()
        {
            Id = "forest_waystone", RegionId = "forest", Chapter = "Лес людей", Title = "Родовой камень",
            ShortObjective = "Найти родовой камень у развилки",
            Objective = "Найти родовой камень у развилки лесных троп.",
            Chronicle = "Родовой камень ещё помнит клыки. На нём — свежие царапины человеческих сапог.",
            Trigger = StoryTriggerKind.PointRead, Target = "forest_waystone",
        },
        new()
        {
            Id = "forest_warlord", RegionId = "forest", Chapter = "Лес людей", Title = "Лесной воевода",
            ShortObjective = "Победить воеводу Гарена",
            Objective = "Сорвать лесную печать: победить воеводу Гарена в его цитадели.",
            Chronicle = "Гарен, лесной воевода, пал. Его солдаты всё ещё пишут в отчётах, что «обстановка под контролем».",
            Trigger = StoryTriggerKind.WarlordDefeated, Target = "forest",
        },
        new()
        {
            Id = "forest_charter", RegionId = "forest", Chapter = "Лес людей", Title = "Грамота на лес",
            ShortObjective = "Прочесть грамоту у цитадели",
            Objective = "Прочесть грамоту Гарена у стен его цитадели.",
            Chronicle = "Тролль сорвал с грамоты печать. В бумаге сказано: «земля пожалована в вечное владение». Вечность оказалась короче клыков.",
            Trigger = StoryTriggerKind.PointRead, Target = "forest_charter", UnlockRegion = "swamp",
        },
        new()
        {
            Id = "swamp_enter", RegionId = "swamp", Chapter = "Гнилые болота", Title = "Гнилые болота",
            ShortObjective = "Спуститься в Гнилые болота",
            Objective = "Спуститься в Гнилые болота.",
            Chronicle = "Болото приняло тролля по колено в тине. Люди называют это «освоением территорий».",
            Trigger = StoryTriggerKind.RegionEntered, Target = "swamp",
        },
        new()
        {
            Id = "swamp_charter", RegionId = "swamp", Chapter = "Гнилые болота", Title = "Затопленная канцелярия",
            ShortObjective = "Найти затопленную канцелярию",
            Objective = "Отыскать затопленную канцелярию на пути от северного тракта.",
            Chronicle = "В канцелярии тонули приказы, окладные книги и чьи-то надежды на выслугу. Тролль выловил главное: все печати ведут в Глубокие штольни.",
            Trigger = StoryTriggerKind.PointRead, Target = "swamp_charter",
        },
        new()
        {
            Id = "swamp_warlord", RegionId = "swamp", Chapter = "Гнилые болота", Title = "Топяной пастырь",
            ShortObjective = "Победить полководца Корвина",
            Objective = "Сорвать топяную печать: победить полководца Корвина в затонувшей цитадели.",
            Chronicle = "Корвин, топяной пастырь, ушёл на дно быстрее, чем его проповедь. Топь не стала спорить, чья она.",
            Trigger = StoryTriggerKind.WarlordDefeated, Target = "swamp", UnlockRegion = "highlands",
        },
        new()
        {
            Id = "high_enter", RegionId = "highlands", Chapter = "Крутые нагорья", Title = "Крутые нагорья",
            ShortObjective = "Подняться в Крутые нагорья",
            Objective = "Подняться в Крутые нагорья.",
            Chronicle = "Ветер в горах дует с той же стороны, что и приказы: сверху вниз.",
            Trigger = StoryTriggerKind.RegionEntered, Target = "highlands",
        },
        new()
        {
            Id = "high_charter", RegionId = "highlands", Chapter = "Крутые нагорья", Title = "Приказ на перевале",
            ShortObjective = "Найти приказ на перевале",
            Objective = "Найти приказ, прибитый к камню у перевала.",
            Chronicle = "Приказ на перевале гласил: «Усилить гарнизоны, стереть упоминания о прежних хозяевах, экономить дрова». Последний пункт троллю понравился.",
            Trigger = StoryTriggerKind.PointRead, Target = "high_charter",
        },
        new()
        {
            Id = "high_warlord", RegionId = "highlands", Chapter = "Крутые нагорья", Title = "Горный воевода",
            ShortObjective = "Победить воеводу Асгера",
            Objective = "Сорвать горную печать: победить воеводу Асгера в горной цитадели.",
            Chronicle = "Асгер, горный воевода, оказался смертным. Горы это переживут; отчёты — вряд ли.",
            Trigger = StoryTriggerKind.WarlordDefeated, Target = "highlands", UnlockRegion = "underground",
        },
        new()
        {
            Id = "under_enter", RegionId = "underground", Chapter = "Глубокие штольни", Title = "Глубокие штольни",
            ShortObjective = "Спуститься в Глубокие штольни",
            Objective = "Спуститься в Глубокие штольни.",
            Chronicle = "Под землёй пахло сыростью, рудой и казённой бумагой. Последнее — хуже.",
            Trigger = StoryTriggerKind.RegionEntered, Target = "underground",
        },
        new()
        {
            Id = "under_charter", RegionId = "underground", Chapter = "Глубокие штольни", Title = "Реестр Верховного",
            ShortObjective = "Найти реестр в среднем ярусе",
            Objective = "Найти реестр Верховного полководца в среднем ярусе штолен.",
            Chronicle = "В реестре значились все четыре земли, все рудники и все недоимки. Тролль не значился. Это показалось ему обидно.",
            Trigger = StoryTriggerKind.PointRead, Target = "under_charter",
        },
        new()
        {
            Id = "under_warlord", RegionId = "underground", Chapter = "Глубокие штольни", Title = "Верховный полководец",
            ShortObjective = "Победить Морвена в Древнем зале",
            Objective = "Сорвать последнюю печать: победить Верховного полководца Морвена в Древнем зале.",
            Chronicle = "Морвен, Верховный полководец, пал в Древнем зале. Канцелярия лишилась головы; остальные части канцелярии ещё не знают.",
            Trigger = StoryTriggerKind.WarlordDefeated, Target = "underground",
        },
        new()
        {
            Id = "under_throne", RegionId = "underground", Chapter = "Глубокие штольни", Title = "Последняя печать",
            ShortObjective = "Дойти до последней печати",
            Objective = "Дойти до последней печати у Древнего зала и решить, чем закончится право клыка.",
            Chronicle = "Последняя печать сорвана. Земля снова пахнет землёй, а не жалованной грамотой.",
            Trigger = StoryTriggerKind.PointRead, Target = "under_throne",
        },
    };

    public static readonly StoryQuestDef[] Quests =
    {
        new()
        {
            Id = "forest_line", RegionId = "forest", Title = "Хозяева леса",
            Summary = "Вернуть лесу его старые приметы.",
            CompleteNote = "Лес снова знает, кто в нём хозяин. По крайней мере, до следующего указа.",
            Objectives = new[]
            {
                Obj("point:forest_waystone", "Осмотреть родовой камень"),
                Obj("secondary:forest:trial", "Пройти Круг испытаний"),
                Obj("warlord:forest", "Победить воеводу Гарена"),
                Obj("choice:forest_offering", "Решить судьбу старого идола"),
            },
        },
        new()
        {
            Id = "swamp_line", RegionId = "swamp", Title = "Топяные бумаги",
            Summary = "Разобраться, кто и зачем осушает чужую топь.",
            CompleteNote = "Болото отомстило за себя: утопило недоимки вместе с канцелярией.",
            Objectives = new[]
            {
                Obj("point:swamp_charter", "Найти затопленную канцелярию"),
                Obj("secondary:swamp:trial", "Пройти Капище испытаний"),
                Obj("secondary:swamp:altar", "Потревожить Алтарь трясины"),
                Obj("warlord:swamp", "Победить полководца Корвина"),
            },
        },
        new()
        {
            Id = "high_line", RegionId = "highlands", Title = "Ветер и печати",
            Summary = "Снять с гор чужие приказы.",
            CompleteNote = "Горные ветры разнесли приказы по ущельям. Теперь их читает только эхо.",
            Objectives = new[]
            {
                Obj("point:high_charter", "Найти приказ на перевале"),
                Obj("secondary:highlands:trial", "Пройти Орлиный круг"),
                Obj("secondary:highlands:cache", "Опустошить Тайник рудокопа"),
                Obj("warlord:highlands", "Победить воеводу Асгера"),
            },
        },
        new()
        {
            Id = "under_line", RegionId = "underground", Title = "Реестр глубин",
            Summary = "Закрыть последнюю канцелярию.",
            CompleteNote = "Реестр глубин закрыт. Нижняя строка подведена когтем.",
            Objectives = new[]
            {
                Obj("point:under_charter", "Найти реестр Верховного"),
                Obj("secondary:underground:trial", "Пройти Яму глубин"),
                Obj("secondary:underground:altar", "Потревожить Алтарь бездны"),
                Obj("warlord:underground", "Победить Морвена"),
            },
        },
    };

    private static StoryChoiceOptionDef Opt(string id, string label, StoryTone tone, string toast, string chronicle) => new()
    {
        Id = id, Label = label, Tone = tone, ResultToast = toast, Chronicle = chronicle,
    };

    public static readonly StoryChoiceDef[] Choices =
    {
        new()
        {
            Id = "forest_waystone", RegionId = "forest", Title = "Родовой камень",
            Prompt = "(На камне лежит старое медное кольцо — подношение тех, кто ещё помнил троллей. Люди его не заметили: блестит тускло.)",
            Options = new[]
            {
                Opt("take", "Забрать кольцо", StoryTone.Fang,
                    "Кольцо предков теперь на клыке. Блестит — значит, живо.",
                    "Тролль забрал медное кольцо с родового камня. Предки не возражали: они давно привыкли, что вещи переживают хозяев."),
                Opt("leave", "Оставить кольцо на камне", StoryTone.Root,
                    "Кольцо осталось на камне. Пусть память лежит там, где её оставили.",
                    "Тролль оставил медное кольцо на родовом камне. Память — не добыча; её не нужно уносить с собой."),
            },
        },
        new()
        {
            Id = "forest_offering", RegionId = "forest", Title = "Старый идол",
            Prompt = "(Старый идол лесного духа, изрубленный топорами. На спине кто-то вырезал: «учтено».)",
            Options = new[]
            {
                Opt("mend", "Стереть человеческие царапины", StoryTone.Root,
                    "Идол снова смотрит в лес, а не в опись.",
                    "Тролль стесал с идола надпись «учтено». Лесной дух снова принадлежит лесу, а не книге учёта."),
                Opt("mark", "Добавить рядом свои царапины", StoryTone.Fang,
                    "Теперь на идоле две описи. Вторая — с когтями.",
                    "Тролль оставил на идоле собственные царапины. Пусть писцы поломают голову, что это значит."),
            },
        },
        new()
        {
            Id = "swamp_charter", RegionId = "swamp", Title = "Затопленная канцелярия",
            Prompt = "(В затопленной канцелярии на столе плавает подробная опись болота. Печать ещё держится.)",
            Options = new[]
            {
                Opt("take", "Сорвать печать и забрать", StoryTone.Fang,
                    "Печать канцелярии теперь у тролля. Бумаги могут тонуть дальше.",
                    "Тролль сорвал печать с топяной описи. Опись намокла, печать — нет."),
                Opt("sink", "Утопить опись вместе с печатью", StoryTone.Root,
                    "Бумаги ушли на дно. Топь — лучший архив.",
                    "Тролль утопил топяную опись вместе с печатью. Топь приняла документы без расписки."),
            },
        },
        new()
        {
            Id = "swamp_offering", RegionId = "swamp", Title = "Кочка с подношением",
            Prompt = "(На кочке — связка сушёной рыбы и глиняная чашка. Кто-то из местных до сих пор задабривает трясину.)",
            Options = new[]
            {
                Opt("take", "Забрать подношение", StoryTone.Fang,
                    "Рыба сухая, зато честно заработанная.",
                    "Тролль забрал подношение с кочки. Трясина не жаловалась — она вообще редко жалуется."),
                Opt("leave", "Оставить подношение трясине", StoryTone.Root,
                    "Пусть трясина ест своё. У тролля ещё есть клыки.",
                    "Тролль оставил подношение на кочке. С трясиной лучше не ссориться: она злопамятнее людей."),
            },
        },
        new()
        {
            Id = "high_charter", RegionId = "highlands", Title = "Приказ на перевале",
            Prompt = "(На камне у перевала прибит приказ. Дождь смыл половину слов, но печать цела.)",
            Options = new[]
            {
                Opt("tear", "Содрать приказ и швырнуть в пропасть", StoryTone.Fang,
                    "Приказ улетел в пропасть. Ветер остался доволен.",
                    "Тролль содрал приказ с перевала и отправил его в пропасть. Ветер донёс до низа только печать."),
                Opt("read", "Оставить приказ — пусть читают", StoryTone.Root,
                    "Приказ остался на камне. Теперь его читают только ветер и тролль.",
                    "Тролль оставил приказ на перевале. Люди, может, и прочтут; только добраться до него теперь труднее."),
            },
        },
        new()
        {
            Id = "high_offering", RegionId = "highlands", Title = "Шест с колокольчиком",
            Prompt = "(На шесте висит связка оберегов и бронзовый колокольчик. Когда ветер стихает, он всё равно звенит — тихо и настойчиво.)",
            Options = new[]
            {
                Opt("take", "Снять колокольчик", StoryTone.Fang,
                    "Колокольчик теперь на поясе. Пусть люди гадают, откуда звон.",
                    "Тролль снял бронзовый колокольчик с шеста. Ветер наверху обиделся и задул сильнее."),
                Opt("leave", "Оставить колокольчик ветру", StoryTone.Root,
                    "Колокольчик остался ветру. У тролля свой звон — клыки.",
                    "Тролль оставил колокольчик ветру. Тот звенит теперь чуть увереннее."),
            },
        },
        new()
        {
            Id = "under_charter", RegionId = "underground", Title = "Реестр Верховного",
            Prompt = "(Реестр Верховного раскрыт на строке «прочие неучтённые земли». Графа пуста.)",
            Options = new[]
            {
                Opt("tear", "Вырвать страницу и разорвать", StoryTone.Fang,
                    "Страница разорвана. «Прочих земель» больше нет.",
                    "Тролль вырвал страницу «прочие неучтённые земли» и разорвал её. Учёт стал короче на одну правду."),
                Opt("claw", "Оставить на странице отпечаток когтя", StoryTone.Root,
                    "Теперь в реестре есть запись. Подпись — четыре когтя.",
                    "Тролль оставил на пустой странице реестра отпечаток когтя. Писцы долго будут спорить, что это означает."),
            },
        },
        new()
        {
            Id = "under_offering", RegionId = "underground", Title = "Ниша духов забоя",
            Prompt = "(В нише — горсть руды, черепки и детская глиняная свистулька. Шахтёры оставляли это духам забоя, чтобы свод не рухнул.)",
            Options = new[]
            {
                Opt("take", "Забрать руду", StoryTone.Fang,
                    "Руда пригодится. Духи забоя перебьются.",
                    "Тролль забрал руду из ниши. Свод не рухнул — по крайней мере, в эту минуту."),
                Opt("leave", "Оставить всё как есть", StoryTone.Root,
                    "Пусть духи забоя держат свод. Троллю и так тесно.",
                    "Тролль не тронул подношения шахтёров. Духи забоя оценили жест и на всякий случай отодвинулись."),
            },
        },
    };

    public static readonly string[] EpilogueFang =
    {
        "(Тролль сорвал последнюю печать и раздавил её в кулаке. Бумаги больше нет — есть земля.)",
        "(Лес, топи, горы и глубины снова пахнут собой. Люди назовут это бедствием. Тролль назовёт это ужином.)",
        "(Клык не спорит с грамотой. Клык просто ставит свою подпись.)",
    };

    public static readonly string[] EpilogueRoot =
    {
        "(Тролль сорвал последнюю печать, но не раздавил. Он положил её на пустой реестр — как камень на могилу.)",
        "(Земля снова принадлежит тем, кто в ней живёт. Тролль не станет писать об этом указ.)",
        "(Корни не спорят с грамотой. Корни просто растут сквозь неё.)",
    };

    public static readonly string[] EpilogueBalance =
    {
        "(Тролль сорвал последнюю печать. Одну половину съел, другую закопал — пусть писцы ищут.)",
        "(Земля снова пахнет землёй. В лесу, в топях, в горах и в глубинах ещё долго будут находить обрывки чужих приказов.)",
        "(Клык и корень — одно дерево. Тролль не стал выбирать.)",
    };
}

/// <summary>Сборка сцен сюжетных точек и текстов эпилога для UI.</summary>
public static class StoryTexts
{
    private const string TrollSpeaker = NemesisDialogue.TrollSpeaker;

    private static DialogueLine Inner(string text) => new() { Speaker = TrollSpeaker, Text = text, Inner = true };
    private static DialogueLine Doc(string speaker, string text) => new() { Speaker = speaker, Text = text, Inner = false };

    /// <summary>Сцена сюжетной точки: описание, документ/мысль тролля и (если есть) флейвор-выбор из двух действий.</summary>
    public static DialogueScene PointScene(StoryPointDef point, StoryState state)
    {
        if (point == null) return new DialogueScene { Title = "Сказание", Lines = new List<DialogueLine>() };
        var lines = new List<DialogueLine>();
        switch (point.Id)
        {
            case "forest_waystone":
                lines.Add(Inner("(Камень у развилки старше людей. На нём ещё видны следы когтей — не человеческих.)"));
                lines.Add(Doc("Надпись на камне", "«Здесь было логово. Потом — кадастровая отметка»."));
                lines.Add(Inner("(Люди пришли с топорами, потом с бумагами. Бумага пережила топоры.)"));
                break;
            case "forest_offering":
                lines.Add(Inner("(Старый идол лесного духа. Топоры поработали над ним, но не докончили.)"));
                lines.Add(Doc("Царапины на спине", "«Учтено. Собственность короны. Не подлежит обожествлению»."));
                break;
            case "forest_charter":
                lines.Add(Inner("(Грамота прибита к столбу у цитадели. Печать красная, важная. Люди верят, что красное — значит, правда.)"));
                lines.Add(Doc("Грамота", "«Лес людей пожалован воеводе Гарену в вечное владение за верную службу. Прежние обитатели не значились»."));
                lines.Add(Inner("(Не значились. Зато кусались.)"));
                break;
            case "swamp_charter":
                lines.Add(Inner("(Стол стоит в воде. Бумаги разбухли, чернила расплылись, но печать цела — канцелярия не тонет.)"));
                lines.Add(Doc("Опись болота", "«Гнилые болота: осушено — три десятины. Не осушено — всё остальное. Виновные в неосушении будут взысканы»."));
                break;
            case "swamp_offering":
                lines.Add(Inner("(На кочке — сушёная рыба и глиняная чашка. Подношение старше любых грамот.)"));
                lines.Add(Inner("(Люди молятся в часовне, но трясину до сих пор кормят по старинке. На всякий случай.)"));
                break;
            case "high_charter":
                lines.Add(Inner("(Приказ прибит к камню на перевале. Дождь смыл половину слов, но печать цела. У печатей погода не указ.)"));
                lines.Add(Doc("Приказ", "«...усилить гарнизоны... стереть упоминания о прежних хозяевах... дрова экономить»."));
                lines.Add(Inner("(Про дрова — разумно.)"));
                break;
            case "high_offering":
                lines.Add(Inner("(Шест с оберегами и бронзовым колокольчиком. Ветер стих, а звон остался.)"));
                lines.Add(Doc("Оберег", "«От ведьм, от троллей, от неурожая». На обороте: «От проверок»."));
                break;
            case "under_charter":
                lines.Add(Inner("(Реестр Верховного лежит на столе в среднем ярусе. Страницы ровные, поля аккуратные.)"));
                lines.Add(Doc("Реестр", "«Лес — воеводе Гарену. Топи — пастырю Корвину. Горы — воеводе Асгеру. Глубины — Верховному полководцу Морвену. Прочие земли — не учесть»."));
                lines.Add(Inner("(«Прочие земли». Тролль как раз из прочих.)"));
                break;
            case "under_offering":
                lines.Add(Inner("(В нише — руда, черепки и глиняная свистулька. Шахтёры задабривали духов забоя, чтобы свод не рухнул.)"));
                lines.Add(Inner("(Забавно: в людей сверху они не верят, а снизу — верят.)"));
                break;
            case "under_throne":
                lines.Add(Inner("(Древний зал. За спиной — тишина, впереди — последняя печать.)"));
                string variant = state != null && !string.IsNullOrEmpty(state.EpilogueVariant) ? state.EpilogueVariant : StoryRules.EpilogueVariant(state);
                foreach (string line in EpilogueLines(variant)) lines.Add(Inner(line));
                break;
            default:
                lines.Add(Inner("(" + point.DescriptionRu + ")"));
                break;
        }

        StoryChoiceDef choice = StoryDefs.Choice(point.ChoiceId);
        var options = new List<DialogueOption>();
        if (choice != null && (state == null || !state.HasChoice(choice.Id)))
        {
            lines.Add(Inner(choice.Prompt));
            for (int i = 0; i < choice.Options.Length && i < 4; i++)
            {
                StoryChoiceOptionDef opt = choice.Options[i];
                options.Add(new DialogueOption
                {
                    Key = (i + 1).ToString(),
                    Label = opt.Label,
                    Action = DialogueAction.StoryChoice,
                    StoryChoiceId = choice.Id,
                    StoryOptionId = opt.Id,
                });
            }
        }
        else
        {
            options.Add(new DialogueOption { Key = "1", Label = "Дальше", Action = DialogueAction.Continue });
        }
        return new DialogueScene { Title = point.NameRu, Lines = lines, Options = options };
    }

    /// <summary>Короткая строка для повторного взаимодействия с уже изученной точкой/выбором.</summary>
    public static string PointAlreadySeen(StoryPointDef point)
    {
        return point != null ? $"{point.NameRu}: здесь уже всё осмотрено." : "Здесь уже всё осмотрено.";
    }

    public static string[] EpilogueLines(string variant)
    {
        return variant switch
        {
            "fang" => StoryContent.EpilogueFang,
            "root" => StoryContent.EpilogueRoot,
            _ => StoryContent.EpilogueBalance,
        };
    }

    public static string EpilogueChronicle(string variant)
    {
        string[] lines = EpilogueLines(variant);
        return string.Join(" ", lines);
    }

    /// <summary>Короткие эпилоги по регионам — зависят от ключевых выборов игрока.</summary>
    public static string[] RegionEpilogueLines(StoryState state)
    {
        bool forestMend = state != null && state.ChoiceOf("forest_offering") == "mend";
        bool swampSink = state != null && state.ChoiceOf("swamp_charter") == "sink";
        bool highTear = state != null && state.ChoiceOf("high_charter") == "tear";
        bool underClaw = state != null && state.ChoiceOf("under_charter") == "claw";
        return new[]
        {
            forestMend
                ? "Лес: старый идол снова смотрит в чащу — без описи и оценщика."
                : "Лес: на старом идоле теперь две описи — человеческая и когтистая.",
            swampSink
                ? "Топи: опись лежит на дне, печать — на клыке. Трясина довольна обеими."
                : "Топи: печать снята, бумаги тонут дальше. Канцелярия всё ещё ждёт ответа.",
            highTear
                ? "Горы: приказ улетел в пропасть. Ветер носит его обрывки вместо эха."
                : "Горы: приказ остался на перевале. Теперь его читают только ветер и тролль.",
            underClaw
                ? "Глубины: в реестре появилась строка с отпечатком когтя. Писцы в замешательстве."
                : "Глубины: страница «прочих земель» разорвана. Учёт стал короче на одну правду.",
        };
    }
}
