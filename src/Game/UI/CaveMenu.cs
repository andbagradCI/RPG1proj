using System.Globalization;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game.UI;

/// <summary>Минималистичное меню пещеры-хаба поверх статичной сцены логова: прогресс, отдых, журнал капитанов, новости леса.</summary>
public partial class CaveMenu : Control
{
    private GameRoot _game;
    private Rect2 _forestRect;
    private readonly Rect2[] _landRects = new Rect2[CraftingDefs.RegionCount];
    private Rect2 _treeRect;
    private Rect2 _journalRect;
    private Rect2 _storyRect;
    private Rect2 _craftRect;
    private Rect2 _restRect;
    private Rect2 _newGameRect;
    private Rect2 _assaultRect;
    private Vector2 _mouse;
    private bool _confirmNew;
    public string Note { get; set; } = "";

    public void Setup(GameRoot game)
    {
        _game = game;
    }

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
    }

    public override void _Process(double delta)
    {
        if (Visible) QueueRedraw();
    }

    public override void _Input(InputEvent @event)
    {
        if (!Visible || _game == null || _game.IsTreeOpen || _game.IsJournalOpen || _game.IsStoryOpen || _game.IsCraftOpen || !_game.IsCave) return;
        if (@event is InputEventMouseMotion mm)
        {
            _mouse = mm.Position;
        }
        else if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left && mb.Pressed)
        {
            _mouse = mb.Position;
            Sfx.Play2D("ui_click", -2f);
            if (_forestRect.HasPoint(mb.Position))
            {
                _confirmNew = false;
                _game.EnterForest();
            }
            else if (_treeRect.HasPoint(mb.Position))
            {
                _confirmNew = false;
                _game.OpenTree();
            }
            else if (_journalRect.HasPoint(mb.Position))
            {
                _confirmNew = false;
                _game.OpenJournal();
            }
            else if (_storyRect.HasPoint(mb.Position))
            {
                _confirmNew = false;
                _game.OpenStory();
            }
            else if (_craftRect.HasPoint(mb.Position))
            {
                _confirmNew = false;
                _game.OpenCraft();
            }
            else if (_restRect.HasPoint(mb.Position))
            {
                _confirmNew = false;
                _game.RestInCave();
            }
            else if (_assaultRect.HasPoint(mb.Position))
            {
                _confirmNew = false;
                _game.ToggleAssaultPlan();
            }
            else if (_newGameRect.HasPoint(mb.Position))
            {
                if (!_confirmNew)
                {
                    _confirmNew = true;
                }
                else
                {
                    _confirmNew = false;
                    _game.StartNewGame();
                }
            }
            else
            {
                bool hitLand = false;
                for (int i = 0; i < _landRects.Length; i++)
                {
                    if (_landRects[i].HasPoint(mb.Position))
                    {
                        _confirmNew = false;
                        _game.TravelFromCave(CraftingDefs.RegionIdOfTier(i));
                        hitLand = true;
                        break;
                    }
                }
                if (!hitLand) _confirmNew = false;
            }
        }
        else if (@event is InputEventKey key && key.Pressed && !key.Echo)
        {
            if (key.Keycode == Key.Enter || key.Keycode == Key.F)
            {
                _confirmNew = false;
                _game.EnterForest();
            }
            else if (key.Keycode == Key.T || key.Keycode == Key.G)
            {
                _confirmNew = false;
                _game.OpenTree();
            }
            else if (key.Keycode == Key.N)
            {
                _confirmNew = false;
                _game.OpenJournal();
            }
            else if (key.Keycode == Key.L)
            {
                _confirmNew = false;
                _game.OpenStory();
            }
            else if (key.Keycode == Key.K)
            {
                _confirmNew = false;
                _game.OpenCraft();
            }
            else if (key.Keycode == Key.R)
            {
                _confirmNew = false;
                _game.RestInCave();
            }
            else if (key.Keycode == Key.Escape && _confirmNew)
            {
                _confirmNew = false;
            }
        }
    }

    private void Txt(Font font, Vector2 pos, string text, int size, Color color, HorizontalAlignment align = HorizontalAlignment.Left, float width = -1f)
    {
        DrawString(font, pos + new Vector2(1.2f, 1.2f), text, align, width, size, new Color(0, 0, 0, 0.75f * color.A));
        DrawString(font, pos, text, align, width, size, color);
    }

    private void Button(Font font, Rect2 rect, string label, Color fill, Color hover, Color border, Color text, int fontSize = 17)
    {
        bool hov = rect.HasPoint(_mouse);
        DrawRect(rect, hov ? hover : fill);
        DrawRect(rect, border, false, 1.5f);
        Txt(font, new Vector2(rect.Position.X, rect.Position.Y + rect.Size.Y * 0.5f + fontSize * 0.36f), label, fontSize, text, HorizontalAlignment.Center, rect.Size.X);
    }

    private void DrawNews(Font font, Vector2 size)
    {
        NemesisWorld world = _game.Nemesis;
        if (world == null) return;
        const float px = 36f, py = 84f, pw = 408f;
        float lineY = py + 30f;
        var lines = new System.Collections.Generic.List<(string text, Color col)>();
        string[] news = world.LastNews != null && world.LastNews.Count > 0 ? world.LastNews.ToArray() : new[] { $"В краю «{_game.CurrentRegion.NameRu}» затишье. Люди не высовываются из лагерей." };
        string summaryLine = $"{world.AliveCount} капитанов в краю · {world.HolderCount} держат лагери · {world.CountKnownAlive()} известно";
        // Оставляем место под карточку летописи внизу слева.
        float maxH = size.Y - 162f - py;
        int start = System.Math.Max(0, news.Length - 9);
        float h = 44f;
        while (true)
        {
            lines.Clear();
            for (int i = start; i < news.Length; i++) lines.Add((news[i], Palette.Hex("#dfe5ee")));
            lines.Add((summaryLine, Palette.Hex("#c8b680")));
            h = 44f;
            foreach (var (text, _) in lines)
            {
                h += WrapHeight(font, text, pw - 32f, 12, 16f) + 6f;
            }
            if (h <= maxH || start >= news.Length - 1) break;
            start++;
        }
        DrawRect(new Rect2(px, py, pw, h), new Color(0.03f, 0.04f, 0.06f, 0.62f));
        DrawRect(new Rect2(px, py, pw, h), new Color(0.45f, 0.5f, 0.6f, 0.28f), false, 1f);
        Txt(font, new Vector2(px + 16f, lineY), $"ЧТО НОВОГО: {_game.CurrentRegion.NameRu.ToUpperInvariant()} · ДЕНЬ {world.Day}", 15, Palette.Hex("#e9dfc8"));
        DrawLine(new Vector2(px + 16f, lineY + 8f), new Vector2(px + 16f + 180f, lineY + 8f), new Color(0.6f, 0.52f, 0.36f, 0.55f), 1.2f);
        lineY += 26f;
        foreach (var (text, col) in lines)
        {
            lineY = Wrap(font, text, px + 16f, lineY, pw - 32f, 12, col, 16f);
            lineY += 6f;
        }
    }

    private float WrapHeight(Font font, string text, float width, int fontSize, float lineHeight)
    {
        string[] words = text.Split(' ');
        string line = "";
        int lines = 1;
        foreach (string word in words)
        {
            string cand = line.Length == 0 ? word : line + " " + word;
            if (font.GetStringSize(cand, HorizontalAlignment.Left, -1, fontSize).X > width && line.Length > 0)
            {
                lines++;
                line = word;
            }
            else line = cand;
        }
        return lines * lineHeight;
    }

    private float Wrap(Font font, string text, float x, float y, float width, int fontSize, Color color, float lineHeight)
    {
        string[] words = text.Split(' ');
        string line = "";
        float cy = y;
        foreach (string word in words)
        {
            string cand = line.Length == 0 ? word : line + " " + word;
            if (font.GetStringSize(cand, HorizontalAlignment.Left, -1, fontSize).X > width && line.Length > 0)
            {
                DrawString(font, new Vector2(x + 1.1f, cy + 1.1f), line, HorizontalAlignment.Left, -1, fontSize, new Color(0, 0, 0, 0.65f));
                DrawString(font, new Vector2(x, cy), line, HorizontalAlignment.Left, -1, fontSize, color);
                cy += lineHeight;
                line = word;
            }
            else line = cand;
        }
        if (line.Length > 0)
        {
            DrawString(font, new Vector2(x + 1.1f, cy + 1.1f), line, HorizontalAlignment.Left, -1, fontSize, new Color(0, 0, 0, 0.65f));
            DrawString(font, new Vector2(x, cy), line, HorizontalAlignment.Left, -1, fontSize, color);
            cy += lineHeight;
        }
        return cy;
    }

    public override void _Draw()
    {
        if (_game == null) return;
        Font font = ThemeDB.FallbackFont;
        Vector2 size = GetViewportRect().Size;

        // Левая панель: новости дня и сводка Nemesis; внизу — карточка текущей главы летописи.
        DrawNews(font, size);
        DrawStoryCard(font, size);

        // Правая панель: логово, прогресс, кнопки.
        const float panelW = 470f;
        float x = size.X - panelW - 40f;
        float y = 84f;

        // Мягкая подложка под панелью, без жёсткой рамки.
        DrawRect(new Rect2(size.X - panelW - 80f, 0, panelW + 80f, size.Y), new Color(0.03f, 0.04f, 0.06f, 0.6f));

        Txt(font, new Vector2(x, y), "ЛОГОВО ТРОЛЛЯ", 30, Palette.Hex("#ead9b0"));
        NemesisWorld world = _game.Nemesis;
        if (world != null)
        {
            string headerInfo = $"День {world.Day} · полководцы {_game.DefeatedCommanderCount}/{CraftingDefs.RegionCount}";
            Txt(font, new Vector2(x + 170f, y), headerInfo, 11, Palette.Hex("#c8b680"), HorizontalAlignment.Right, panelW - 170f);
        }
        DrawLine(new Vector2(x, y + 22), new Vector2(x + 200, y + 22), new Color(0.6f, 0.52f, 0.36f, 0.55f), 1.5f);

        PlayerProgress progress = _game.Progress;
        PassiveTreeState tree = _game.Tree;
        TreeBuild build = _game.Build;

        // Уровень и опыт.
        float cy = y + 58;
        Txt(font, new Vector2(x, cy), $"Уровень {progress.Level}", 20, Palette.Hex("#f5edd8"));
        float barW = panelW;
        float k = progress.IsMaxLevel ? 1f : (progress.XpForNext > 0 ? Mathf.Clamp((float)progress.XpIntoLevel / progress.XpForNext, 0f, 1f) : 0f);
        DrawRect(new Rect2(x, cy + 12, barW, 5), Palette.Hex("#2a261d"));
        DrawRect(new Rect2(x, cy + 12, barW * k, 5), Palette.Hex("#d9b655"));
        if (progress.IsMaxLevel)
            Txt(font, new Vector2(x + 250, cy), "максимальный уровень", 12, Palette.Hex("#c3cbd9"), HorizontalAlignment.Right, panelW - 250);
        else
            Txt(font, new Vector2(x + 250, cy), $"{progress.XpIntoLevel} / {progress.XpForNext}", 12, Palette.Hex("#c3cbd9"), HorizontalAlignment.Right, panelW - 250);

        // Очки.
        cy += 52;
        Txt(font, new Vector2(x, cy), "Свободные очки прокачки", 13, Palette.Hex("#a7b0c2"));
        Txt(font, new Vector2(x + panelW - 60, cy + 4), $"{tree.Available}", 24, tree.Available > 0 ? Palette.Hex("#ffd98a") : Palette.Hex("#6f7a8d"), HorizontalAlignment.Right, 60);

        // Характеристики: две компактные колонки.
        cy += 34;
        for (int i = 0; i < StatInfo.Order.Length; i++)
        {
            StatType stat = StatInfo.Order[i];
            float colX = x + (i % 2) * 236f;
            float rowY = cy + (i / 2) * 24f;
            Color col = Palette.Hex(StatInfo.ColorHex(stat));
            DrawCircle(new Vector2(colX + 5, rowY - 4), 4f, col);
            DrawString(font, new Vector2(colX + 17, rowY), StatInfo.RuName(stat), HorizontalAlignment.Left, -1, 13, Palette.Hex("#dfe5ee"));
            Txt(font, new Vector2(colX + 170, rowY), build.Stats[stat].ToString(CultureInfo.InvariantCulture), 13, col.Lerp(Colors.White, 0.35f), HorizontalAlignment.Right, 44);
        }

        // Короткая сводка.
        cy += 96;
        DerivedStats d = build.Derived;
        string summary = $"Здоровье {d.MaxHealth}   ·   Фокус {d.MaxFocus:0}   ·   Урон {d.MeleeDamage:0.0}   ·   Скорость {d.MoveSpeed:0.00}";
        Txt(font, new Vector2(x, cy), summary, 12, Palette.Hex("#9aa6bb"));

        // Способности: три компактных слота.
        cy += 30;
        string finalId = build.Abilities.Count > 0 ? build.Abilities[0] : null;
        (string key, string name, bool unlocked)[] abilities =
        {
            ("Q", "Огненный снаряд", build.Mods.UnlockFireBolt),
            ("E", "Дух-стрела", build.Mods.UnlockSpiritBolt),
            ("R", finalId != null ? AbilityDefs.Get(finalId).Name : "", finalId != null),
        };
        float slotX = x;
        const float slotW = 148f;
        for (int i = 0; i < abilities.Length; i++)
        {
            Color col = abilities[i].unlocked ? Palette.Hex("#e9dfc8") : Palette.Hex("#4a5262");
            DrawRect(new Rect2(slotX, cy, 20, 20), abilities[i].unlocked ? Palette.Hex("#3a3424") : Palette.Hex("#1a1e27"));
            DrawRect(new Rect2(slotX, cy, 20, 20), col, false, 1f);
            DrawString(font, new Vector2(slotX, cy + 15), abilities[i].key, HorizontalAlignment.Center, 20, 12, col);
            WrapAt(font, abilities[i].unlocked ? abilities[i].name : "не открыто", slotX + 26, cy + 10, slotW - 34, 10, abilities[i].unlocked ? Palette.Hex("#e6ebf3") : Palette.Hex("#667085"), 12f, 2);
            slotX += slotW + 10;
        }

        // Ресурсы: обычные (по лагерям) и редкие (с капитанов).
        DrawResources(font, x, panelW, cy + 34f);

        // Вкладки регионов (переход через пещеру; открытие пока по уровню).
        float by = size.Y - 228f;
        float tabW = (panelW - 3f * 8f) / 4f;
        for (int i = 0; i < CraftingDefs.RegionCount; i++)
        {
            string rid = CraftingDefs.RegionIdOfTier(i);
            NemesisRegionDef rdef = NemesisDefs.Region(rid);
            bool unlocked = _game.IsRegionUnlocked(rid);
            bool active = _game.CurrentRegionId == rid;
            Rect2 r = new(x + i * (tabW + 8f), by - 46f, tabW, 36f);
            _landRects[i] = r;
            bool hov = r.HasPoint(_mouse);
            string label = CraftingDefs.RegionNamesRu[i].ToUpperInvariant();
            if (!unlocked)
            {
                int need = RegionUnlock.RequiredLevel(rid);
                label += _game.Progress.Level < need ? $" · ур.{need}" : " · печать";
            }
            Color fill = active ? Palette.Hex("#3a2f1c") : (unlocked ? (hov ? Palette.Hex("#222b38") : Palette.Hex("#161c26")) : Palette.Hex("#12151b"));
            Color border = active ? Palette.Hex("#e2be7a") : (unlocked ? Palette.Hex("#5b6b82") : Palette.Hex("#2c313b"));
            Color textCol = active ? Palette.Hex("#fff3d6") : (unlocked ? Palette.Hex("#cfd6e2") : Palette.Hex("#566070"));
            DrawRect(r, fill);
            DrawRect(r, border, false, active ? 1.6f : 1f);
            Txt(font, new Vector2(r.Position.X, r.Position.Y + 23f), label, unlocked ? 12 : 10, textCol, HorizontalAlignment.Center, tabW);
        }

        // Кнопки.
        _forestRect = new Rect2(x, by, panelW, 44f);
        string enterLabel = "ВЫЙТИ В " + CraftingDefs.RegionNamesRu[CraftingDefs.TierOfRegion(_game.CurrentRegionId)].ToUpperInvariant();
        Button(font, _forestRect, FitText(font, enterLabel, panelW - 24f, 19), Palette.Hex("#5c431f"), Palette.Hex("#7a5a2a"), Palette.Hex("#e2be7a"), Palette.Hex("#fff3d6"), 19);

        float halfW = (panelW - 10f) * 0.5f;
        float fourthW = (panelW - 3f * 8f) / 4f;
        _treeRect = new Rect2(x, by + 50f, fourthW, 38f);
        Button(font, _treeRect, "ДРЕВО · T", Palette.Hex("#18222e"), Palette.Hex("#26374a"), Palette.Hex("#7fa6c9"), Palette.Hex("#dcecff"), 11);
        _journalRect = new Rect2(x + fourthW + 8f, by + 50f, fourthW, 38f);
        Button(font, _journalRect, "ЖУРНАЛ · N", Palette.Hex("#221c30"), Palette.Hex("#33294a"), Palette.Hex("#a98fd6"), Palette.Hex("#e6d9ff"), 11);
        _storyRect = new Rect2(x + 2f * (fourthW + 8f), by + 50f, fourthW, 38f);
        Button(font, _storyRect, "ЛЕТОПИСЬ · L", Palette.Hex("#2c2418"), Palette.Hex("#40341f"), Palette.Hex("#e2be7a"), Palette.Hex("#fff0cf"), 11);
        _craftRect = new Rect2(x + 3f * (fourthW + 8f), by + 50f, fourthW, 38f);
        Button(font, _craftRect, "КУЗНЯ · K", Palette.Hex("#2e2318"), Palette.Hex("#42301c"), Palette.Hex("#d9a441"), Palette.Hex("#ffe9c4"), 11);

        _restRect = new Rect2(x, by + 94f, halfW, 38f);
        Button(font, _restRect, "ОТДОХНУТЬ · R", Palette.Hex("#2a2a1d"), Palette.Hex("#3d3b24"), Palette.Hex("#c8b680"), Palette.Hex("#f5e9c8"), 13);
        _newGameRect = new Rect2(x + halfW + 10f, by + 94f, halfW, 38f);
        if (_confirmNew)
        {
            Button(font, _newGameRect, "ТОЧНО? СБРОСИТЬ ВСЁ", Palette.Hex("#4a1f1c"), Palette.Hex("#6a2a24"), Palette.Hex("#e07a6a"), Palette.Hex("#ffe0d8"), 12);
        }
        else
        {
            Button(font, _newGameRect, "НОВАЯ ИГРА", Palette.Hex("#1b1f27"), Palette.Hex("#272d39"), Palette.Hex("#5f6a7c"), Palette.Hex("#aab3c2"), 12);
        }

        // Отдельный квест региона: штурм цитадели (активируется здесь, затем «шов» у ворот).
        _assaultRect = new Rect2(x, by + 142f, panelW, 40f);
        bool citadelTaken = !_game.IsCitadelSealed;
        bool assaultArmed = _game.AssaultArmed;
        string assaultLabel = citadelTaken ? "ЦИТАДЕЛЬ ВЗЯТА" : assaultArmed ? "ПЛАН ШТУРМА ГОТОВ · ОТМЕНИТЬ" : "ШТУРМ ЦИТАДЕЛИ";
        if (citadelTaken)
            Button(font, _assaultRect, assaultLabel, Palette.Hex("#1a1e22"), Palette.Hex("#1a1e22"), Palette.Hex("#3b444c"), Palette.Hex("#6f7a84"), 14);
        else if (assaultArmed)
            Button(font, _assaultRect, assaultLabel, Palette.Hex("#5c2a1c"), Palette.Hex("#7a3826"), Palette.Hex("#ffb066"), Palette.Hex("#fff0d8"), 14);
        else
            Button(font, _assaultRect, assaultLabel, Palette.Hex("#3a1c1b"), Palette.Hex("#572825"), Palette.Hex("#d98a62"), Palette.Hex("#ffe2cc"), 14);

        // Заметка.
        if (!string.IsNullOrEmpty(Note))
        {
            Txt(font, new Vector2(x, size.Y - 22f), Note, 12, Palette.Hex("#c8b680"));
        }
    }

    /// <summary>Карточка летописи внизу слева: текущая глава и цель (или строка эпилога после финала).</summary>
    private void DrawStoryCard(Font font, Vector2 size)
    {
        StoryState st = _game.Story;
        if (st == null) return;
        const float cx = 36f, w = 408f, h = 104f;
        float cy = size.Y - 150f;
        DrawRect(new Rect2(cx, cy, w, h), new Color(0.03f, 0.04f, 0.06f, 0.68f));
        DrawRect(new Rect2(cx, cy, w, h), new Color(0.8f, 0.66f, 0.4f, 0.42f), false, 1f);
        StoryStageDef stage = StoryDefs.CurrentStage(st);
        string head = st.FinaleSeen
            ? StoryDefs.EpilogueTitle(st)
            : (stage != null ? $"ЛЕТОПИСЬ · {stage.Chapter.ToUpperInvariant()}" : "ЛЕТОПИСЬ");
        Txt(font, new Vector2(cx + 14f, cy + 20f), head, 11, Palette.Hex("#ffd98a"));
        string body;
        if (st.FinaleSeen)
        {
            string variant = st.EpilogueVariant.Length > 0 ? st.EpilogueVariant : StoryRules.EpilogueVariant(st);
            string[] epi = StoryTexts.EpilogueLines(variant);
            body = epi.Length > 0 ? epi[0] : "Поход окончен.";
        }
        else
        {
            body = StoryDefs.CurrentObjective(st);
        }
        Wrap(font, body, cx + 14f, cy + 42f, w - 28f, 12, Palette.Hex("#e6e1d4"), 15f);
        string footer = st.FinaleSeen
            ? "L — открыть летопись"
            : $"L — открыть летопись · шаг {System.Math.Min(st.Stage + 1, StoryDefs.StageCount)}/{StoryDefs.StageCount}";
        Txt(font, new Vector2(cx + 14f, cy + h - 10f), footer, 10, Palette.Hex("#8d97aa"));
    }

    private void DrawResources(Font font, float x, float panelW, float y)
    {
        NemesisRegionDef region = _game.CurrentRegion;
        ResourceWallet wallet = _game.Wallet;
        if (region == null || region.CampResources.Length < 5 || region.RareResources.Length < 5) return;
        Txt(font, new Vector2(x, y), "РЕСУРСЫ", 11, Palette.Hex("#a7b0c2"));
        // Обычные ресурсы: 5 в ряд с цветными точками.
        float cell = panelW / 5f;
        float y1 = y + 20f;
        for (int i = 0; i < 5; i++)
        {
            ResourceDef res = region.CampResources[i];
            float cx = x + i * cell;
            DrawCircle(new Vector2(cx + 4f, y1 - 4f), 4f, Palette.Hex(res.ColorHex));
            int count = wallet.Get(res.Id);
            Txt(font, new Vector2(cx + 13f, y1), FitText(font, res.NameRu, cell - 32f, 11), 11, Palette.Hex("#dfe5ee"));
            Txt(font, new Vector2(cx + cell - 18f, y1), count.ToString(CultureInfo.InvariantCulture), 11, count > 0 ? Palette.Hex("#f5e9c8") : Palette.Hex("#5f6a7c"), HorizontalAlignment.Right, 18f);
        }
        // Редкие ресурсы: 5 в ряд.
        float y2 = y + 40f;
        for (int i = 0; i < 5; i++)
        {
            RareResourceDef rare = region.RareResources[i];
            float cx = x + i * cell;
            DrawCircle(new Vector2(cx + 4f, y2 - 4f), 4f, Palette.Hex(rare.ColorHex));
            int count = wallet.Get(rare.Id);
            Txt(font, new Vector2(cx + 13f, y2), RareShort(rare.Archetype), 11, Palette.Hex("#dfe5ee"));
            Txt(font, new Vector2(cx + cell - 18f, y2), count.ToString(CultureInfo.InvariantCulture), 11, count > 0 ? Palette.Hex("#f5e9c8") : Palette.Hex("#5f6a7c"), HorizontalAlignment.Right, 18f);
        }
    }

    private static string RareShort(CaptainArchetype arch) => arch switch
    {
        CaptainArchetype.Knight => "Сталь",
        CaptainArchetype.Duelist => "Клинок",
        CaptainArchetype.Ranger => "Клык",
        CaptainArchetype.Mage => "Руна",
        CaptainArchetype.Priest => "Печать",
        _ => arch.ToString(),
    };

    private static string FitText(Font font, string text, float width, int size)
    {
        if (string.IsNullOrEmpty(text)) return "";
        if (font.GetStringSize(text, HorizontalAlignment.Left, -1, size).X <= width) return text;
        for (int len = text.Length - 1; len > 2; len--)
        {
            string cand = text[..len].TrimEnd() + "…";
            if (font.GetStringSize(cand, HorizontalAlignment.Left, -1, size).X <= width) return cand;
        }
        return "…";
    }

    private void WrapAt(Font font, string text, float x, float y, float width, int fontSize, Color color, float lineHeight, int maxLines)
    {
        string[] words = text.Split(' ');
        string line = "";
        float cy = y;
        int lines = 0;
        foreach (string word in words)
        {
            string cand = line.Length == 0 ? word : line + " " + word;
            if (font.GetStringSize(cand, HorizontalAlignment.Left, -1, fontSize).X > width && line.Length > 0)
            {
                DrawString(font, new Vector2(x, cy), line, HorizontalAlignment.Left, -1, fontSize, color);
                cy += lineHeight;
                lines++;
                if (lines >= maxLines) return;
                line = word;
            }
            else line = cand;
        }
        if (line.Length > 0) DrawString(font, new Vector2(x, cy), line, HorizontalAlignment.Left, -1, fontSize, color);
    }
}
