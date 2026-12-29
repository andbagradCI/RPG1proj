using System;
using System.Collections.Generic;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game.UI;

/// <summary>
/// Летопись похода (L в пещере): текущая глава или эпилог, хроника, региональные линии и выборы.
/// Отдельный экран, не ломающий журнал капитанов (N) и кузню (K).
/// </summary>
public partial class StoryScreen : Control
{
    private const float LeftX = 48f;
    private const float LeftW = 570f;
    private const float RightX = 660f;
    private const float RightW = 572f;
    private const float Top = 96f;

    private GameRoot _game;
    private Vector2 _mouse;

    public void Setup(GameRoot game)
    {
        _game = game;
    }

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        Visible = false;
    }

    public void Open()
    {
        Visible = true;
        _mouse = Vector2.Zero;
        QueueRedraw();
    }

    public void Close()
    {
        Visible = false;
    }

    public override void _Process(double delta)
    {
        if (Visible) QueueRedraw();
    }

    private static int Fs(float size) => Mathf.Max(6, (int)Mathf.Round(size));

    private void Txt(Font font, Vector2 pos, string text, float size, Color color, HorizontalAlignment align = HorizontalAlignment.Left, float width = -1f)
    {
        int fs = Fs(size);
        DrawString(font, pos + new Vector2(1.2f, 1.2f), text, align, width, fs, new Color(0, 0, 0, 0.8f * color.A));
        DrawString(font, pos, text, align, width, fs, color);
    }

    private string Fit(Font font, string text, float width, float size)
    {
        if (string.IsNullOrEmpty(text)) return "";
        int fs = Fs(size);
        if (font.GetStringSize(text, HorizontalAlignment.Left, -1, fs).X <= width) return text;
        for (int len = text.Length - 1; len > 3; len--)
        {
            string cand = text[..len].TrimEnd() + "…";
            if (font.GetStringSize(cand, HorizontalAlignment.Left, -1, fs).X <= width) return cand;
        }
        return "…";
    }

    private float WrapHeight(Font font, string text, float width, float size, float lineH)
    {
        if (string.IsNullOrEmpty(text)) return lineH;
        int fs = Fs(size);
        string[] words = text.Split(' ');
        string line = "";
        int lines = 1;
        foreach (string word in words)
        {
            string cand = line.Length == 0 ? word : line + " " + word;
            if (font.GetStringSize(cand, HorizontalAlignment.Left, -1, fs).X > width && line.Length > 0)
            {
                lines++;
                line = word;
            }
            else line = cand;
        }
        return lines * lineH;
    }

    private float Wrap(Font font, string text, float x, float y, float width, float size, Color color, float lineH)
    {
        if (string.IsNullOrEmpty(text)) return y;
        int fs = Fs(size);
        string[] words = text.Split(' ');
        string line = "";
        float cy = y;
        foreach (string word in words)
        {
            string cand = line.Length == 0 ? word : line + " " + word;
            if (font.GetStringSize(cand, HorizontalAlignment.Left, -1, fs).X > width && line.Length > 0)
            {
                DrawString(font, new Vector2(x + 1.1f, cy + 1.1f), line, HorizontalAlignment.Left, -1, fs, new Color(0, 0, 0, 0.65f));
                DrawString(font, new Vector2(x, cy), line, HorizontalAlignment.Left, -1, fs, color);
                cy += lineH;
                line = word;
            }
            else line = cand;
        }
        if (line.Length > 0)
        {
            DrawString(font, new Vector2(x + 1.1f, cy + 1.1f), line, HorizontalAlignment.Left, -1, fs, new Color(0, 0, 0, 0.65f));
            DrawString(font, new Vector2(x, cy), line, HorizontalAlignment.Left, -1, fs, color);
            cy += lineH;
        }
        return cy;
    }

    public override void _Draw()
    {
        if (_game == null) return;
        StoryState st = _game.Story;
        if (st == null) return;
        Font font = ThemeDB.FallbackFont;
        Vector2 view = GetViewportRect().Size;
        DrawRect(new Rect2(0, 0, view.X, view.Y), new Color(0.035f, 0.045f, 0.055f, 0.97f));

        StoryStageDef current = StoryDefs.CurrentStage(st);
        int stageNo = Math.Min(st.Stage + 1, StoryDefs.StageCount);
        int choicesMade = st.Choices != null ? st.Choices.Count : 0;
        int questsDone = st.CompletedQuests != null ? st.CompletedQuests.Count : 0;

        Txt(font, new Vector2(LeftX, 46f), "ЛЕТОПИСЬ ПОХОДА", 25, Palette.Hex("#e9dfc8"));
        DrawLine(new Vector2(LeftX, 58f), new Vector2(LeftX + 260f, 58f), new Color(0.6f, 0.52f, 0.36f, 0.55f), 1.5f);
        Txt(font, new Vector2(LeftX + 300f, 42f), "ПРАВО КЛЫКА", 12, Palette.Hex("#d9b655"));
        string summary = st.FinaleSeen
            ? $"Поход завершён · выборов {choicesMade}/{StoryDefs.Choices.Count} · линий {questsDone}/4"
            : $"Глава {stageNo} из {StoryDefs.StageCount} · выборов {choicesMade}/{StoryDefs.Choices.Count} · линий {questsDone}/4";
        Txt(font, new Vector2(RightX, 42f), summary, 12, Palette.Hex("#a7b0c2"), HorizontalAlignment.Right, RightW);

        float leftBottom = DrawCurrentBlock(font, st, current, LeftX, Top, LeftW);
        DrawChronicle(font, st, LeftX, Mathf.Max(Top + 176f, leftBottom + 16f), LeftW, view.Y - 44f);
        DrawQuests(font, st, RightX, Top, RightW);
        DrawChoices(font, st, RightX, Top + 424f, RightW);

        Txt(font, new Vector2(LeftX, view.Y - 16f), "L / Esc — закрыть летопись", 11, Palette.Hex("#6f7a8d"));
        Txt(font, new Vector2(RightX, view.Y - 16f), "Цели регионов необязательны · выборы задают тон эпилога", 11, Palette.Hex("#6f7a8d"), HorizontalAlignment.Right, RightW);
    }

    private float DrawCurrentBlock(Font font, StoryState st, StoryStageDef current, float x, float y, float w)
    {
        if (st.FinaleSeen)
        {
            string variant = st.EpilogueVariant.Length > 0 ? st.EpilogueVariant : StoryRules.EpilogueVariant(st);
            Txt(font, new Vector2(x, y + 14f), StoryDefs.EpilogueTitle(st), 12, Palette.Hex("#ffd98a"));
            float ey = y + 32f;
            foreach (string line in StoryTexts.EpilogueLines(variant))
            {
                ey = Wrap(font, line, x, ey + 15f, w - 16f, 13, Palette.Hex("#e9e2d2"), 17f);
                ey += 5f;
            }
            ey += 2f;
            foreach (string line in StoryTexts.RegionEpilogueLines(st))
            {
                ey = Wrap(font, "• " + line, x, ey + 13f, w - 16f, 11.5f, Palette.Hex("#b8c4d2"), 14.5f);
                ey += 3f;
            }
            return ey + 4f;
        }

        string chapter = current != null ? current.Chapter : "Лес людей";
        string title = current != null ? current.Title : "Летопись завершена";
        string objective = StoryDefs.CurrentObjective(st);
        Txt(font, new Vector2(x, y + 14f), $"ТЕКУЩАЯ ГЛАВА · {chapter.ToUpperInvariant()}", 12, Palette.Hex("#ffd98a"));
        Txt(font, new Vector2(x, y + 44f), title, 21, Palette.Hex("#f5edd8"));
        float cy = Wrap(font, objective, x, y + 68f, w - 16f, 14, Palette.Hex("#dfe5ee"), 18f);
        float barY = Mathf.Max(cy + 8f, y + 116f);
        float k = StoryDefs.StageCount > 0 ? Mathf.Clamp((float)st.Stage / StoryDefs.StageCount, 0f, 1f) : 0f;
        DrawRect(new Rect2(x, barY, w, 6f), Palette.Hex("#25251f"));
        DrawRect(new Rect2(x, barY, w * k, 6f), Palette.Hex("#d9b655"));
        Txt(font, new Vector2(x + w - 150f, barY + 20f), $"{st.Stage} / {StoryDefs.StageCount} шагов · печатей {StoryDefs.DefeatedSeals(st)}/4", 10.5f, Palette.Hex("#9aa6bb"), HorizontalAlignment.Right, 150f);
        return barY + 28f;
    }

    private void DrawChronicle(Font font, StoryState st, float x, float y, float w, float maxBottom)
    {
        Txt(font, new Vector2(x, y + 14f), "ХРОНИКА", 12, Palette.Hex("#d9b655"));
        float cy = y + 30f;
        List<string> entries = st.Chronicle ?? new List<string>();
        if (entries.Count == 0)
        {
            Txt(font, new Vector2(x, cy + 14f), "Летопись пока пуста: первый шаг ещё впереди.", 12, Palette.Hex("#7f8a9f"));
            return;
        }
        // Берём самые свежие записи, которые помещаются до низа экрана.
        var take = new List<string>();
        float used = 0f;
        for (int i = entries.Count - 1; i >= 0; i--)
        {
            string text = "• " + entries[i];
            float h = WrapHeight(font, text, w - 8f, 11.5f, 15f) + 5f;
            if (cy + used + h > maxBottom) break;
            take.Add(entries[i]);
            used += h;
        }
        take.Reverse();
        foreach (string entry in take)
        {
            cy = Wrap(font, "• " + entry, x, cy + 13f, w - 8f, 11.5f, Palette.Hex("#cfd6e2"), 15f);
            cy += 5f;
        }
    }

    private void DrawQuests(Font font, StoryState st, float x, float y, float w)
    {
        Txt(font, new Vector2(x, y + 14f), "ЛИНИИ РЕГИОНОВ", 12, Palette.Hex("#d9b655"));
        float cy = y + 28f;
        const float cardH = 86f;
        const float gap = 8f;
        foreach (StoryQuestDef quest in StoryDefs.Quests)
        {
            bool done = StoryRules.IsQuestDone(st, quest);
            Rect2 r = new(x, cy, w, cardH);
            DrawRect(r, new Color(0.055f, 0.068f, 0.09f, 0.92f));
            DrawRect(r, done ? new Color(0.45f, 0.72f, 0.52f, 0.55f) : new Color(0.35f, 0.4f, 0.5f, 0.4f), false, 1f);
            if (done) DrawRect(new Rect2(r.Position.X, r.Position.Y, 3f, r.Size.Y), Palette.Hex("#8fd88f"));
            Txt(font, new Vector2(x + 14f, cy + 14f), quest.Title, 14, done ? Palette.Hex("#a8e0a8") : Palette.Hex("#f0e4c4"));
            if (done) Txt(font, new Vector2(x + w - 110f, r.Position.Y + 18f), "завершено", 10.5f, Palette.Hex("#8fd88f"), HorizontalAlignment.Right, 96f);
            Txt(font, new Vector2(x + 14f, r.Position.Y + 34f), Fit(font, quest.Summary, w - 28f, 10.5f), 10.5f, Palette.Hex("#8d97aa"));
            float colW = (w - 28f) / 2f;
            for (int i = 0; i < quest.Objectives.Length && i < 4; i++)
            {
                StoryObjectiveDef obj = quest.Objectives[i];
                bool objDone = st.HasFlag(obj.Flag);
                float ox = x + 14f + (i % 2) * colW;
                float oy = r.Position.Y + 49f + (i / 2) * 15.5f;
                Color col = objDone ? Palette.Hex("#a8d8b0") : Palette.Hex("#77839a");
                string mark = objDone ? "✓ " : "· ";
                Txt(font, new Vector2(ox, oy + 10f), Fit(font, mark + obj.Text, colW - 10f, 10.5f), 10.5f, col);
            }
            cy += cardH + gap;
        }
    }

    private void DrawChoices(Font font, StoryState st, float x, float y, float w)
    {
        Txt(font, new Vector2(x, y + 14f), "ВЫБОРЫ И ПАМЯТЬ", 12, Palette.Hex("#d9b655"));
        float colW = (w - 18f) / 2f;
        int made = 0;
        for (int i = 0; i < StoryDefs.Choices.Count && i < 8; i++)
        {
            StoryChoiceDef choice = StoryDefs.Choices[i];
            StoryChoiceOptionDef opt = StoryDefs.Option(choice, st.ChoiceOf(choice.Id));
            if (opt != null) made++;
            float cx = x + (i % 2) * (colW + 18f);
            float cy = y + 34f + (i / 2) * 20f;
            Color dot = opt == null ? Palette.Hex("#4f5a6b") : Palette.Hex(StoryDefs.ToneColorHex(opt.Tone));
            DrawCircle(new Vector2(cx + 4f, cy - 4f), 3.5f, dot);
            string text = opt != null ? $"{choice.Title}: {opt.Label}" : $"{choice.Title}: не решено";
            Color col = opt != null ? Palette.Hex("#dfe5ee") : Palette.Hex("#667085");
            Txt(font, new Vector2(cx + 14f, cy), Fit(font, text, colW - 16f, 10.5f), 10.5f, col);
        }
        if (made == 0)
        {
            Txt(font, new Vector2(x, y + 34f + 4 * 20f + 10f), "Выборы у сюжетных точек определяют тон эпилога: клык или корни.", 10.5f, Palette.Hex("#77839a"));
        }
    }
}
