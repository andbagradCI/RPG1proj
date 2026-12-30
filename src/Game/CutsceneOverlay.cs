using System.Collections.Generic;
using Godot;

namespace Rpg1.Game;

/// <summary>
/// Оверлей катсцены на движке: кинематографические чёрные плашки, титры в верхней плашке,
/// субтитры с подложкой, полоса прогресса и подсказка о пропуске. Рисуется поверх всего UI.
/// </summary>
public partial class CutsceneOverlay : Control
{
    public bool Active { get; set; }
    public float Time { get; set; }
    public float Duration { get; set; } = 1f;
    public Color Accent { get; set; } = Palette.Hex("#ffd98a");
    public string Overline { get; set; } = "";
    public string Title { get; set; } = "";
    public string Subtitle { get; set; } = "";
    public float SubtitleAlpha { get; set; }
    public float TitleAlpha { get; set; }
    public float BarEase { get; set; }
    public float FadeBlack { get; set; }
    public float Progress { get; set; }
    public float HintAlpha { get; set; }
    public int ShotIndex { get; set; }
    public int ShotCount { get; set; }

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        Visible = false;
    }

    public override void _Draw()
    {
        if (!Active) return;
        Vector2 size = Size;
        if (size.X < 2f || size.Y < 2f) return;
        Font font = ThemeDB.FallbackFont;

        // Затемнение на входе/выходе.
        if (FadeBlack > 0.002f)
        {
            DrawRect(new Rect2(0f, 0f, size.X, size.Y), new Color(0f, 0f, 0f, Mathf.Clamp(FadeBlack, 0f, 0.92f)));
        }

        // Кинематографические плашки.
        float barH = Mathf.Round(size.Y * 0.108f * Mathf.Clamp(BarEase, 0f, 1f));
        DrawRect(new Rect2(0f, 0f, size.X, barH), Colors.Black);
        DrawRect(new Rect2(0f, size.Y - barH, size.X, barH), Colors.Black);
        if (barH > 2f)
        {
            Color hair = new(Accent.R, Accent.G, Accent.B, 0.55f * BarEase);
            DrawRect(new Rect2(0f, barH - 1.5f, size.X, 1.5f), hair);
            DrawRect(new Rect2(0f, size.Y - barH, size.X, 1.5f), new Color(hair.R, hair.G, hair.B, hair.A * 0.8f));
        }

        // Титры в верхней плашке.
        if (TitleAlpha > 0.01f && barH > 30f)
        {
            float oy = barH * 0.44f;
            string over = (Overline ?? "").ToUpperInvariant();
            if (over.Length > 0)
            {
                int os = 11;
                float oa = TitleAlpha * 0.95f;
                DrawString(font, new Vector2(0f, oy + 1.2f), over, HorizontalAlignment.Center, size.X, os, new Color(0f, 0f, 0f, 0.6f * oa));
                DrawString(font, new Vector2(0f, oy), over, HorizontalAlignment.Center, size.X, os, new Color(Accent.R, Accent.G, Accent.B, oa));
            }
            float ty = barH * 0.82f;
            int ts = size.Y >= 760f ? 28 : 24;
            string title = Title ?? "";
            DrawString(font, new Vector2(0f, ty + 2f), title, HorizontalAlignment.Center, size.X, ts, new Color(0f, 0f, 0f, 0.7f * TitleAlpha));
            DrawString(font, new Vector2(0f, ty), title, HorizontalAlignment.Center, size.X, ts, new Color(0.96f, 0.9f, 0.76f, TitleAlpha));
        }

        // Субтитры с тёмной подложкой и акцентной чертой слева.
        if (SubtitleAlpha > 0.01f && !string.IsNullOrEmpty(Subtitle))
        {
            int fs = size.Y >= 760f ? 19 : 17;
            float maxW = Mathf.Min(940f, size.X - 150f);
            List<string> lines = Wrap(font, Subtitle, maxW, fs);
            float lineH = fs * 1.42f;
            float blockH = lines.Count * lineH;
            float bottomLimit = size.Y - barH - 26f;
            float topY = bottomLimit - blockH;
            float maxLineW = 0f;
            foreach (string line in lines)
            {
                maxLineW = Mathf.Max(maxLineW, font.GetStringSize(line, HorizontalAlignment.Left, -1, fs).X);
            }
            const float padX = 28f, padY = 14f;
            float panelW = maxLineW + padX * 2f;
            var panel = new Rect2(size.X * 0.5f - panelW * 0.5f, topY - padY, panelW, blockH + padY * 2f - (lineH - fs) * 0.35f);
            float sa = Mathf.Clamp(SubtitleAlpha, 0f, 1f);
            DrawRect(panel, new Color(0.025f, 0.032f, 0.05f, 0.64f * sa));
            DrawRect(new Rect2(panel.Position.X, panel.Position.Y, 3f, panel.Size.Y), new Color(Accent.R, Accent.G, Accent.B, 0.9f * sa));
            float tx = size.X * 0.5f - maxLineW * 0.5f;
            for (int i = 0; i < lines.Count; i++)
            {
                float ly = topY + i * lineH + fs;
                DrawString(font, new Vector2(tx + 1.3f, ly + 1.5f), lines[i], HorizontalAlignment.Center, maxLineW, fs, new Color(0f, 0f, 0f, 0.65f * sa));
                DrawString(font, new Vector2(tx, ly), lines[i], HorizontalAlignment.Center, maxLineW, fs, new Color(0.95f, 0.92f, 0.84f, sa));
            }
        }

        // Нижняя плашка: номер сцены, прогресс и подсказка о пропуске.
        if (barH > 34f && BarEase > 0.55f)
        {
            float a = Mathf.Clamp((BarEase - 0.55f) / 0.45f, 0f, 1f);
            float baseY = size.Y - barH * 0.4f;
            string counter = ShotCount > 0 ? $"КАТСЦЕНА · {Mathf.Clamp(ShotIndex + 1, 1, ShotCount)} / {ShotCount}" : "КАТСЦЕНА";
            DrawString(font, new Vector2(46f, baseY), counter, HorizontalAlignment.Left, -1, 11, new Color(0.68f, 0.72f, 0.8f, 0.75f * a));
            // Полоса прогресса.
            float pw = Mathf.Min(220f, size.X * 0.22f);
            float px = size.X * 0.5f - pw * 0.5f;
            float py = size.Y - barH * 0.5f;
            DrawRect(new Rect2(px, py, pw, 3f), new Color(0.3f, 0.34f, 0.4f, 0.55f * a));
            DrawRect(new Rect2(px, py, pw * Mathf.Clamp(Progress, 0f, 1f), 3f), new Color(Accent.R, Accent.G, Accent.B, 0.9f * a));
            // Подсказка о пропуске.
            float ha = a * Mathf.Clamp(HintAlpha, 0f, 1f);
            if (ha > 0.01f)
            {
                const string hint = "ПРОБЕЛ / ESC — ПРОПУСТИТЬ";
                DrawString(font, new Vector2(size.X - 46f - 300f, baseY), hint, HorizontalAlignment.Right, 300f, 11, new Color(0.72f, 0.76f, 0.84f, 0.82f * ha));
            }
        }
    }

    private static List<string> Wrap(Font font, string text, float maxWidth, int size)
    {
        var lines = new List<string>();
        if (string.IsNullOrEmpty(text)) return lines;
        foreach (string para in text.Split('\n'))
        {
            string line = "";
            foreach (string word in para.Split(' '))
            {
                string cand = line.Length == 0 ? word : line + " " + word;
                if (line.Length > 0 && font.GetStringSize(cand, HorizontalAlignment.Left, -1, size).X > maxWidth)
                {
                    lines.Add(line);
                    line = word;
                }
                else
                {
                    line = cand;
                }
            }
            if (line.Length > 0) lines.Add(line);
        }
        return lines;
    }
}
