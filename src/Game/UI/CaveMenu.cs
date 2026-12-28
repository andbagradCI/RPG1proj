using System.Globalization;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game.UI;

/// <summary>Меню пещеры-хаба поверх статичной сцены логова.</summary>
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
        DrawString(font, pos + new Vector2(1.2f, 1.2f), text, align, width, size, new Color(0, 0, 0, 0.78f * color.A));
        DrawString(font, pos, text, align, width, size, color);
    }

    public override void _Draw()
    {
        if (_game == null) return;
        Font font = ThemeDB.FallbackFont;
        Vector2 size = GetViewportRect().Size;

        // Затемнение справа под панель
        DrawRect(new Rect2(0, 0, size.X, 70), new Color(0.02f, 0.025f, 0.04f, 0.55f));
        DrawRect(new Rect2(size.X - 600, 70, 600, size.Y - 70), new Color(0.035f, 0.045f, 0.065f, 0.82f));
        DrawRect(new Rect2(size.X - 600, 70, 2, size.Y - 70), new Color(0.55f, 0.45f, 0.28f, 0.35f));

        float x = size.X - 560f;
        float y = 112f;

        Txt(font, new Vector2(x, y), "ЛОГОВО ТРОЛЛЯ", 34, Palette.Hex("#ead9b0"));
        Txt(font, new Vector2(x, y + 28), "Здесь тролль зализывает раны и выбирает свой путь.", 13, Palette.Hex("#a7b0c2"));
        DrawLine(new Vector2(x, y + 46), new Vector2(size.X - 44, y + 46), new Color(0.6f, 0.52f, 0.36f, 0.45f), 1.5f);

        PlayerProgress progress = _game.Progress;
        PassiveTreeState tree = _game.Tree;
        TreeBuild build = _game.Build;

        // Уровень и опыт
        float cy = y + 78;
        Txt(font, new Vector2(x, cy), $"Уровень {progress.Level}", 22, Palette.Hex("#f5edd8"));
        string xpText = progress.IsMaxLevel ? "максимальный уровень" : $"Опыт: {progress.XpIntoLevel} / {progress.XpForNext}";
        Txt(font, new Vector2(x + 250, cy), xpText, 13, Palette.Hex("#c3cbd9"), HorizontalAlignment.Right, 310f);
        float barW = 516f;
        DrawRect(new Rect2(x, cy + 10, barW, 8), Palette.Hex("#2a261d"));
        float k = progress.IsMaxLevel ? 1f : (progress.XpForNext > 0 ? Mathf.Clamp((float)progress.XpIntoLevel / progress.XpForNext, 0f, 1f) : 0f);
        DrawRect(new Rect2(x, cy + 10, barW * k, 8), Palette.Hex("#d9b655"));

        // Очки
        cy += 52;
        Txt(font, new Vector2(x, cy), "Свободные очки прокачки", 14, Palette.Hex("#a7b0c2"));
        Txt(font, new Vector2(x + 240, cy + 3), $"{tree.Available}", 26, tree.Available > 0 ? Palette.Hex("#ffd98a") : Palette.Hex("#8d97aa"), HorizontalAlignment.Right, 120f);
        Txt(font, new Vector2(x + 372, cy), $"всего {tree.TotalPoints}  ·  вложено {tree.Spent}", 12, Palette.Hex("#8d97aa"));

        // Характеристики
        cy += 34;
        Txt(font, new Vector2(x, cy), "ХАРАКТЕРИСТИКИ", 12, Palette.Hex("#c8b680"));
        cy += 22;
        for (int i = 0; i < StatInfo.Order.Length; i++)
        {
            StatType stat = StatInfo.Order[i];
            float colX = x + (i % 2) * 262f;
            float rowY = cy + (i / 2) * 28f;
            Color col = Palette.Hex(StatInfo.ColorHex(stat));
            DrawCircle(new Vector2(colX + 6, rowY - 4), 5f, col);
            DrawString(font, new Vector2(colX + 20, rowY), StatInfo.RuName(stat), HorizontalAlignment.Left, -1, 14, Palette.Hex("#e6ebf3"));
            Txt(font, new Vector2(colX + 190, rowY), build.Stats[stat].ToString(CultureInfo.InvariantCulture), 15, col.Lerp(Colors.White, 0.4f), HorizontalAlignment.Right, 50f);
        }

        // Сводка
        cy += 66;
        DrawRect(new Rect2(x, cy, barW, 74), new Color(0.03f, 0.04f, 0.06f, 0.75f));
        DrawRect(new Rect2(x, cy, barW, 74), new Color(0.35f, 0.4f, 0.52f, 0.5f), false, 1f);
        DerivedStats d = build.Derived;
        string line1 = $"Здоровье {d.MaxHealth}    ·    Выносливость {d.MaxStamina:0}    ·    Фокус {d.MaxFocus:0}";
        string line2 = $"Урон {d.MeleeDamage:0.0}    ·    Скорость {d.MoveSpeed:0.00}    ·    Магия ×{d.SpellPower:0.00}    ·    Сопр. магии {d.MagicResist * 100:0}%";
        DrawString(font, new Vector2(x + 16, cy + 29), line1, HorizontalAlignment.Left, -1, 13, Palette.Hex("#e6ebf3"));
        DrawString(font, new Vector2(x + 16, cy + 53), line2, HorizontalAlignment.Left, -1, 12, Palette.Hex("#a7b0c2"));

        // Активные способности
        cy += 98;
        Txt(font, new Vector2(x, cy), "АКТИВНЫЕ СПОСОБНОСТИ", 12, Palette.Hex("#c8b680"));
        cy += 22;
        string q = build.Mods.UnlockFireBolt ? "Q · Огненный снаряд" : "Q · закройте «Рунную мощь» (Интеллект)";
        string e = build.Mods.UnlockSpiritBolt ? "E · Дух-стрела" : "E · закройте «Духовный резерв» (Мудрость)";
        string r = build.Abilities.Count > 0 ? "R · " + AbilityDefs.Get(build.Abilities[0]).Name : "R · финал одной из ветвей ещё не открыт";
        DrawString(font, new Vector2(x, cy), q, HorizontalAlignment.Left, -1, 13, build.Mods.UnlockFireBolt ? Palette.Hex("#ffcf9a") : Palette.Hex("#768095"));
        DrawString(font, new Vector2(x, cy + 20), e, HorizontalAlignment.Left, -1, 13, build.Mods.UnlockSpiritBolt ? Palette.Hex("#9fe8da") : Palette.Hex("#768095"));
        DrawString(font, new Vector2(x, cy + 40), r, HorizontalAlignment.Left, -1, 13, build.Abilities.Count > 0 ? Palette.Hex("#f0e2b0") : Palette.Hex("#768095"));

        // Кнопки
        float by = size.Y - 172f;
        _forestRect = new Rect2(x, by, barW, 56f);
        bool hovForest = _forestRect.HasPoint(_mouse);
        DrawRect(_forestRect, hovForest ? Palette.Hex("#7a5a2a") : Palette.Hex("#5c431f"));
        DrawRect(_forestRect, Palette.Hex("#e2be7a"), false, 2f);
        Txt(font, new Vector2(x, by + 36), "ВЫЙТИ В ЛЕС", 22, Palette.Hex("#fff3d6"), HorizontalAlignment.Center, barW);
        DrawString(font, new Vector2(x + 14, by + 23), "Enter / F", HorizontalAlignment.Left, -1, 11, new Color(1, 0.95f, 0.85f, 0.65f));

        _treeRect = new Rect2(x, by + 68f, barW, 50f);
        bool hovTree = _treeRect.HasPoint(_mouse);
        DrawRect(_treeRect, hovTree ? Palette.Hex("#26374a") : Palette.Hex("#18222e"));
        DrawRect(_treeRect, Palette.Hex("#7fa6c9"), false, 2f);
        Txt(font, new Vector2(x, by + 102f), "ДРЕВО ПРОКАЧКИ", 19, Palette.Hex("#dcecff"), HorizontalAlignment.Center, barW);
        DrawString(font, new Vector2(x + 14, by + 91f), "T", HorizontalAlignment.Left, -1, 11, new Color(0.85f, 0.92f, 1f, 0.65f));

        // Заметка/подсказка
        DrawString(font, new Vector2(x, size.Y - 34f), string.IsNullOrEmpty(Note) ? "Тролль нем. Но лес помнит его шаги." : Note, HorizontalAlignment.Left, -1, 12, Palette.Hex("#c8b680"));

        // Заголовок в левом верхнем углу, если панель не перекрывает
        Txt(font, new Vector2(32, 44), "ЛЕСНОЙ ТРОЛЛЬ", 20, Palette.Hex("#ead9b0"));
        DrawString(font, new Vector2(32, 62), "Хроники изгнания людей", HorizontalAlignment.Left, -1, 12, Palette.Hex("#a7b0c2"));
    }
}
