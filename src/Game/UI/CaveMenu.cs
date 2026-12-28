using System.Globalization;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game.UI;

/// <summary>Минималистичное меню пещеры-хаба поверх статичной сцены логова.</summary>
public partial class CaveMenu : Control
{
    private GameRoot _game;
    private Rect2 _forestRect;
    private Rect2 _treeRect;
    private Vector2 _mouse;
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
        if (!Visible || _game == null || _game.IsTreeOpen || !_game.IsCave) return;
        if (@event is InputEventMouseMotion mm)
        {
            _mouse = mm.Position;
        }
        else if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left && mb.Pressed)
        {
            _mouse = mb.Position;
            if (_forestRect.HasPoint(mb.Position)) _game.EnterForest();
            else if (_treeRect.HasPoint(mb.Position)) _game.OpenTree();
        }
        else if (@event is InputEventKey key && key.Pressed && !key.Echo)
        {
            if (key.Keycode == Key.Enter || key.Keycode == Key.F) _game.EnterForest();
            else if (key.Keycode == Key.T || key.Keycode == Key.G) _game.OpenTree();
        }
    }

    private void Txt(Font font, Vector2 pos, string text, int size, Color color, HorizontalAlignment align = HorizontalAlignment.Left, float width = -1f)
    {
        DrawString(font, pos + new Vector2(1.2f, 1.2f), text, align, width, size, new Color(0, 0, 0, 0.75f * color.A));
        DrawString(font, pos, text, align, width, size, color);
    }

    public override void _Draw()
    {
        if (_game == null) return;
        Font font = ThemeDB.FallbackFont;
        Vector2 size = GetViewportRect().Size;

        const float panelW = 470f;
        float x = size.X - panelW - 40f;
        float y = 84f;

        // Мягкая подложка под панелью, без жёсткой рамки.
        DrawRect(new Rect2(size.X - panelW - 80f, 0, panelW + 80f, size.Y), new Color(0.03f, 0.04f, 0.06f, 0.6f));

        Txt(font, new Vector2(x, y), "ЛОГОВО ТРОЛЛЯ", 30, Palette.Hex("#ead9b0"));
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

        // Кнопки.
        float by = size.Y - 190f;
        _forestRect = new Rect2(x, by, panelW, 54f);
        bool hovForest = _forestRect.HasPoint(_mouse);
        DrawRect(_forestRect, hovForest ? Palette.Hex("#7a5a2a") : Palette.Hex("#5c431f"));
        DrawRect(_forestRect, Palette.Hex("#e2be7a"), false, 1.5f);
        Txt(font, new Vector2(x, by + 34f), "ВЫЙТИ В ЛЕС", 20, Palette.Hex("#fff3d6"), HorizontalAlignment.Center, panelW);

        _treeRect = new Rect2(x, by + 66f, panelW, 46f);
        bool hovTree = _treeRect.HasPoint(_mouse);
        DrawRect(_treeRect, hovTree ? Palette.Hex("#26374a") : Palette.Hex("#18222e"));
        DrawRect(_treeRect, Palette.Hex("#7fa6c9"), false, 1.5f);
        Txt(font, new Vector2(x, by + 97f), "ДРЕВО ПРОКАЧКИ", 17, Palette.Hex("#dcecff"), HorizontalAlignment.Center, panelW);

        // Подсказка ввода и заметка.
        Txt(font, new Vector2(x, by + 134f), "Enter / F — в лес   ·   T — древо", 11, Palette.Hex("#7f8a9f"));
        if (!string.IsNullOrEmpty(Note))
        {
            Txt(font, new Vector2(x, size.Y - 36f), Note, 12, Palette.Hex("#c8b680"));
        }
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
