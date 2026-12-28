using System.Collections.Generic;
using System.Linq;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game.UI;

/// <summary>Журнал капитанов Nemesis (открывается в пещере по N): карточки известных капитанов и архив павших.</summary>
public partial class JournalScreen : Control
{
    private const float CardW = 572f;
    private const float CardH = 216f;
    private const float Gap = 14f;
    private const float Left = 50f;
    private const float Top = 104f;

    private GameRoot _game;
    private float _scroll;
    private float _maxScroll;
    private Vector2 _mouse;
    private bool _showAll;
    private string _selectedId = "";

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
        _scroll = 0f;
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

    public override void _Input(InputEvent @event)
    {
        if (!Visible || _game == null) return;
        if (@event is InputEventMouseMotion mm)
        {
            _mouse = mm.Position;
        }
        else if (@event is InputEventMouseButton mb && mb.Pressed)
        {
            _mouse = mb.Position;
            if (mb.ButtonIndex == MouseButton.WheelDown) _scroll = Mathf.Min(_maxScroll, _scroll + 96f);
            else if (mb.ButtonIndex == MouseButton.WheelUp) _scroll = Mathf.Max(0f, _scroll - 96f);
            else if (mb.ButtonIndex == MouseButton.Left)
            {
                CaptainState hit = CardAt(mb.Position);
                if (hit != null)
                {
                    _selectedId = _selectedId == hit.Id.ToString() ? "" : hit.Id.ToString();
                }
            }
        }
        else if (@event is InputEventKey key && key.Pressed && !key.Echo)
        {
            if (key.Keycode == Key.Down) _scroll = Mathf.Min(_maxScroll, _scroll + 120f);
            else if (key.Keycode == Key.Up) _scroll = Mathf.Max(0f, _scroll - 120f);
            else if (key.Keycode == Key.F) _showAll = !_showAll;
        }
    }

    private List<(CaptainState cap, bool known)> BuildList()
    {
        var list = new List<(CaptainState, bool)>();
        if (_game.Nemesis == null) return list;
        foreach (CaptainState c in _game.Nemesis.Captains.Values.OrderBy(c => c.Status == CaptainStatus.Dead ? 2 : c.Status == CaptainStatus.Holder ? 0 : 1).ThenByDescending(c => c.Rank).ThenBy(c => c.Id))
        {
            bool known = c.Known || c.Status == CaptainStatus.Holder;
            if (known || _showAll) list.Add((c, known));
        }
        return list;
    }

    private List<Rect2> CardRects(int count)
    {
        var rects = new List<Rect2>();
        for (int i = 0; i < count; i++)
        {
            int col = i % 2;
            int row = i / 2;
            rects.Add(new Rect2(Left + col * (CardW + Gap), Top + row * (CardH + Gap) - _scroll, CardW, CardH));
        }
        return rects;
    }

    private CaptainState CardAt(Vector2 pos)
    {
        List<(CaptainState cap, bool known)> list = BuildList();
        List<Rect2> rects = CardRects(list.Count);
        for (int i = 0; i < list.Count; i++)
        {
            if (rects[i].HasPoint(pos)) return list[i].cap;
        }
        return null;
    }

    private void Txt(Font font, Vector2 pos, string text, int size, Color color, HorizontalAlignment align = HorizontalAlignment.Left, float width = -1f)
    {
        DrawString(font, pos + new Vector2(1.2f, 1.2f), text, align, width, size, new Color(0, 0, 0, 0.8f * color.A));
        DrawString(font, pos, text, align, width, size, color);
    }

    private string Fit(Font font, string text, float width, int size)
    {
        if (string.IsNullOrEmpty(text)) return "";
        if (font.GetStringSize(text, HorizontalAlignment.Left, -1, size).X <= width) return text;
        for (int len = text.Length - 1; len > 4; len--)
        {
            string cand = text[..len].TrimEnd() + "…";
            if (font.GetStringSize(cand, HorizontalAlignment.Left, -1, size).X <= width) return cand;
        }
        return "…";
    }

    private void Wrapped(Font font, string text, float x, float y, float width, float lineH, int maxLines, int size, Color color)
    {
        string[] words = text.Split(' ');
        string line = "";
        float cy = y;
        int lines = 0;
        foreach (string word in words)
        {
            string cand = line.Length == 0 ? word : line + " " + word;
            if (font.GetStringSize(cand, HorizontalAlignment.Left, -1, size).X > width && line.Length > 0)
            {
                DrawString(font, new Vector2(x, cy), line, HorizontalAlignment.Left, -1, size, color);
                cy += lineH;
                lines++;
                if (lines >= maxLines) return;
                line = word;
            }
            else line = cand;
        }
        if (line.Length > 0) DrawString(font, new Vector2(x, cy), line, HorizontalAlignment.Left, -1, size, color);
    }

    public override void _Draw()
    {
        if (_game == null) return;
        Font font = ThemeDB.FallbackFont;
        Vector2 view = GetViewportRect().Size;
        DrawRect(new Rect2(0, 0, view.X, view.Y), new Color(0.035f, 0.045f, 0.055f, 0.965f));

        NemesisWorld world = _game.Nemesis;
        if (world == null) return;
        List<(CaptainState cap, bool known)> list = BuildList();
        List<Rect2> rects = CardRects(list.Count);
        float contentH = ((list.Count + 1) / 2) * (CardH + Gap);
        float viewH = view.Y - Top - 44f;
        _maxScroll = Mathf.Max(0f, contentH - viewH);
        _scroll = Mathf.Clamp(_scroll, 0f, _maxScroll);

        // Заголовок и сводка.
        Txt(font, new Vector2(Left, 46f), "ЖУРНАЛ КАПИТАНОВ", 25, Palette.Hex("#e9dfc8"));
        DrawLine(new Vector2(Left, 58f), new Vector2(Left + 240f, 58f), new Color(0.6f, 0.52f, 0.36f, 0.55f), 1.5f);
        int hidden = world.Captains.Values.Count(c => c.IsAlive && !c.Known && !c.IsHolder);
        string summary = $"День {world.Day}   ·   Трофеи: {world.Trophies}   ·   Живых капитанов: {world.AliveCount} / {NemesisWorld.MaxRoster}   ·   Держат лагерей: {world.HolderCount}   ·   В тени (неизвестно): {hidden}";
        Txt(font, new Vector2(Left + 300f, 44f), summary, 12, Palette.Hex("#a7b0c2"));

        // Подсказка внизу.
        Txt(font, new Vector2(Left, view.Y - 18f), "N / Esc — закрыть   ·   колесо мыши / PgUp PgDn — прокрутка   ·   F — показать всех (включая неизвестных)   ·   клик — закрепить карточку", 11, Palette.Hex("#7f8a9f"));
        if (_showAll)
        {
            Txt(font, new Vector2(view.X - 190f, 46f), "ПОКАЗАНЫ ВСЕ 15 СЛОТОВ", 11, Palette.Hex("#c8b680"), HorizontalAlignment.Right, 170f);
        }

        // Шапка панели и карточки в области между шапкой и нижней подсказкой (частично выходящие карточки пропускаем).
        float listBottom = view.Y - 44f;
        for (int i = 0; i < list.Count; i++)
        {
            Rect2 r = rects[i];
            if (r.Position.Y < Top - 2f || r.Position.Y + r.Size.Y > listBottom) continue;
            DrawCard(font, r, world, list[i].cap, list[i].known, i);
        }

        if (list.Count == 0)
        {
            Txt(font, new Vector2(Left, Top + 30f), "В лесу пока никто не известен. Выйдите в лес или отдохните у костра.", 14, Palette.Hex("#a7b0c2"));
        }
        if (hidden > 0 && !_showAll)
        {
            Txt(font, new Vector2(Left, view.Y - 38f), $"В тени леса скрываются ещё {hidden} неизвестных капитанов. Нажмите F, чтобы увидеть слоты.", 12, Palette.Hex("#8d97aa"));
        }

        // Полоса прокрутки.
        if (_maxScroll > 1f)
        {
            float trackX = view.X - 30f;
            float trackH = viewH;
            DrawRect(new Rect2(trackX, Top, 4f, trackH), Palette.Hex("#1c2430"));
            float thumbH = Mathf.Max(30f, trackH * viewH / contentH);
            float thumbY = Top + (trackH - thumbH) * (_scroll / _maxScroll);
            DrawRect(new Rect2(trackX, thumbY, 4f, thumbH), Palette.Hex("#7d8ba1"));
        }
    }

    private void DrawCard(Font font, Rect2 r, NemesisWorld world, CaptainState c, bool known, int index)
    {
        bool hovered = r.HasPoint(_mouse) && _mouse.Y >= Top - 6f && _mouse.Y <= GetViewportRect().Size.Y - 38f;
        bool selected = _selectedId == c.Id.ToString();
        Color statusCol = c.Status == CaptainStatus.Dead ? Palette.Hex("#7d8799") : c.Status == CaptainStatus.Holder ? Palette.Hex("#f0c070") : Palette.Hex("#b9a6e8");
        Color border = selected ? Palette.Hex("#ffd98a") : hovered ? statusCol.Lerp(Colors.White, 0.2f) : new Color(statusCol.R, statusCol.G, statusCol.B, 0.35f);
        DrawRect(r, new Color(0.055f, 0.068f, 0.092f, 0.94f));
        DrawRect(r, border, false, selected || hovered ? 1.6f : 1.0f);
        if (c.Status == CaptainStatus.Holder) DrawRect(new Rect2(r.Position.X, r.Position.Y, 4f, r.Size.Y), statusCol);

        float x = r.Position.X + 16f;
        float w = r.Size.X - 32f;
        float y = r.Position.Y + 26f;

        if (!known)
        {
            Txt(font, new Vector2(x, y), "??? — Неизвестный капитан", 17, Palette.Hex("#8d97aa"));
            Txt(font, new Vector2(x, y + 20f), "В тени", 12, Palette.Hex("#b9a6e8"), HorizontalAlignment.Right, w);
            Txt(font, new Vector2(x, y + 44f), "Никто в лесу не знает его имени. Слухи, засады и чужие лагери — всё, что о нём известно.", 12, Palette.Hex("#7f8a9f"));
            Txt(font, new Vector2(x, y + 66f), "Выйдите в лес, найдите его след или ждите новостей у костра.", 11, Palette.Hex("#667085"));
            return;
        }

        // 1. Имя, статус.
        Txt(font, new Vector2(x, y), Fit(font, c.Name, w - 190f, 17), 17, c.Status == CaptainStatus.Dead ? Palette.Hex("#b7bfcc") : Palette.Hex("#ffe6a8"));
        Txt(font, new Vector2(x, y), c.StatusRu, 12, statusCol, HorizontalAlignment.Right, w);

        // 2. Архетип · ранг · свита.
        y += 20f;
        string line2 = $"{c.ArchetypeNameRu} ({c.RankRu})   ·   Свита: {CaptainRules.RetinueCount(c)}   ·   Защита: +{c.BonusArmor * 8}%";
        if (c.ScarLevel > 0) line2 += $"   ·   Шрамы: {c.ScarLevel}";
        if (c.Status == CaptainStatus.Dead)
        {
            line2 = $"{c.ArchetypeNameRu} ({c.RankRu})   ·   Погиб в день {c.DeathDay}: {c.DeathCause}" + (c.KilledByAbility.Length > 0 ? $" ({CaptainRules.SourceRu(c.KilledByAbility).ToLowerInvariant()})" : "");
        }
        Txt(font, new Vector2(x, y), Fit(font, line2, w, 12), 12, Palette.Hex("#a7b0c2"));

        // 3. Черты.
        y += 20f;
        float cx = x;
        foreach (TraitType t in c.Traits)
        {
            TraitDef td = NemesisDefs.Trait(t);
            float tw = font.GetStringSize(td.NameRu, HorizontalAlignment.Left, -1, 11).X + 12f;
            if (cx + tw > x + w) break;
            DrawRect(new Rect2(cx, y - 12f, tw, 17f), new Color(0.16f, 0.18f, 0.24f, 0.9f));
            DrawString(font, new Vector2(cx + 6f, y), td.NameRu, HorizontalAlignment.Left, -1, 11, Palette.Hex("#dfe5ee"));
            cx += tw + 6f;
        }

        if (c.Status == CaptainStatus.Dead)
        {
            // Архив: показать адаптации и способности, которыми его одолели.
            y += 22f;
            Txt(font, new Vector2(x, y), "Адаптации:", 11, Palette.Hex("#8d97aa"));
            y += 16f;
            string ad = c.Adaptations.Count > 0 ? string.Join(", ", c.Adaptations.Select(a => NemesisDefs.Adaptation(a).NameRu)) : "не было";
            Txt(font, new Vector2(x, y), Fit(font, ad, w, 11), 11, Palette.Hex("#cfd6e2"));
            y += 18f;
            List<string> mem = NemesisDialogue.MemoryLines(c);
            foreach (string m in mem.OrderByDescending(s => s.Length).Take(2))
            {
                Txt(font, new Vector2(x, y), Fit(font, "• " + m, w, 11), 11, Palette.Hex("#9aa6bb"));
                y += 15f;
            }
            return;
        }

        // 4. Затея.
        y += 22f;
        NemesisEventState ev = world.GetActiveEventForCaptain(c.Id);
        string agendaText;
        if (ev != null)
        {
            string place = ev.CampId.Length > 0
                ? "лагерь «" + NemesisDefs.CampName(ev.CampId) + "»"
                : (ev.PoiIndex >= 0 ? "у «" + world.Region.Pois[ev.PoiIndex].Name + "»" : "в лагере");
            agendaText = $"Затея: {ev.TypeRu} — осталось {ev.DaysLeft(world.Day)} дн. ({place})";
        }
        else
        {
            agendaText = $"Затея: {NemesisDefs.Agenda(c.Agenda).NameRu} — через {Mathf.Max(1, c.AgendaDaysLeft)} дн.";
        }
        Txt(font, new Vector2(x, y), Fit(font, agendaText, w, 12), 12, Palette.Hex("#cfd6e2"));

        // 5. Адаптации.
        y += 20f;
        if (c.Adaptations.Count == 0)
        {
            Txt(font, new Vector2(x, y), "Адаптаций нет — тролль ещё не показал, чем его можно ранить.", 11, Palette.Hex("#7f8a9f"));
            y += 18f;
        }
        else
        {
            foreach (AdaptationType a in c.Adaptations)
            {
                AdaptationDef ad = NemesisDefs.Adaptation(a);
                string item = $"{ad.NameRu} [{ad.KindRu}]: {ad.Description}";
                Txt(font, new Vector2(x, y), Fit(font, "• " + item, w, 11), 11, a == c.Adaptations[^1] ? Palette.Hex("#ffd98a") : Palette.Hex("#cfd6e2"));
                y += 16f;
            }
        }

        // 6. Память и связи.
        y = r.Position.Y + r.Size.Y - 34f;
        List<string> memLines = NemesisDialogue.MemoryLines(c);
        Txt(font, new Vector2(x, y), Fit(font, "Память: " + string.Join("; ", memLines.TakeLast(2)), w, 11), 11, Palette.Hex("#9aa6bb"));
        y += 16f;
        List<string> rel = NemesisDialogue.RelationLines(c, world);
        Txt(font, new Vector2(x, y), Fit(font, "Связи: " + string.Join("; ", rel.Take(2)), w, 11), 11, Palette.Hex("#9aa6bb"));
    }
}
