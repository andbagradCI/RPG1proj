using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game.UI;

/// <summary>Журнал капитанов Nemesis (открывается в пещере по N): карточки с моделями капитанов, архив павших.</summary>
public partial class JournalScreen : Control
{
    private const float CardW = 572f;
    private const float CardH = 218f;
    private const float Gap = 14f;
    private const float Left = 50f;
    private const float Top = 104f;
    private const float PortraitW = 124f;
    private const float PortraitH = 170f;
    private static readonly Vector2I PortraitSize = new(144, 192);

    private sealed class PortraitEntry
    {
        public ImageTexture Texture;
        public string Signature = "";
    }

    private GameRoot _game;
    private float _scroll;
    private float _maxScroll;
    private Vector2 _mouse;
    private bool _showAll;
    private string _selectedId = "";
    private readonly Dictionary<string, PortraitEntry> _portraits = new();
    private bool _portraitRendering;
    private bool _portraitRebuild;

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
        RenderMissingPortraits();
    }

    public void Close()
    {
        Visible = false;
        _selectedId = "";
    }

    /// <summary>Для скриншотов: показать все 15 слотов (включая неизвестных с силуэтами).</summary>
    public void DebugShowAll(bool value)
    {
        _showAll = value;
    }

    /// <summary>Для скриншотов: прокрутить журнал на указанное число рядов.</summary>
    public void DebugScrollRows(int rows)
    {
        _scroll = Mathf.Max(0f, rows * (CardH + Gap));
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
                if (hit != null) _selectedId = _selectedId == hit.Id.ToString() ? "" : hit.Id.ToString();
            }
        }
        else if (@event is InputEventKey key && key.Pressed && !key.Echo)
        {
            if (key.Keycode == Key.Down) _scroll = Mathf.Min(_maxScroll, _scroll + 120f);
            else if (key.Keycode == Key.Up) _scroll = Mathf.Max(0f, _scroll - 120f);
            else if (key.Keycode == Key.F)
            {
                _showAll = !_showAll;
                RenderMissingPortraits();
            }
        }
    }

    // ===== Портреты капитанов (3D-модели, рендер во временный SubViewport) =====

    private static string Signature(CaptainState c)
    {
        string lastAdapt = c.Adaptations.Count > 0 ? c.Adaptations[^1].ToString() : "-";
        return $"{c.Archetype}|{c.Rank}|{c.ScarLevel}|{c.Adaptations.Count}|{lastAdapt}|{(c.Status == CaptainStatus.Dead ? 0 : 1)}";
    }

    private static string PortraitKey(CaptainState c, bool known) => known ? "c" + c.Id : "shadow";

    private ImageTexture PortraitFor(CaptainState c, bool known)
    {
        if (_portraits.TryGetValue(PortraitKey(c, known), out PortraitEntry entry) && entry.Signature == (known ? Signature(c) : "shadow"))
        {
            return entry.Texture;
        }
        return null;
    }

    private async void RenderMissingPortraits()
    {
        if (_game == null || _game.Nemesis == null) return;
        if (_portraitRendering)
        {
            _portraitRebuild = true;
            return;
        }
        _portraitRendering = true;
        SubViewport vp = null;
        Node3D holder = null;
        try
        {
            var jobs = new List<(string key, string sig, CaptainState cap)>();
            bool needShadow = _game.Nemesis.Captains.Values.Any(c => c.IsAlive && !c.Known && !c.IsHolder);
            if (needShadow && (!_portraits.TryGetValue("shadow", out PortraitEntry sh) || sh.Signature != "shadow"))
            {
                jobs.Add(("shadow", "shadow", null));
            }
            foreach (CaptainState c in _game.Nemesis.Captains.Values)
            {
                bool known = c.Known || c.IsHolder;
                if (!known) continue;
                string key = PortraitKey(c, true);
                string sig = Signature(c);
                if (_portraits.TryGetValue(key, out PortraitEntry have) && have.Signature == sig) continue;
                jobs.Add((key, sig, c));
            }
            if (jobs.Count == 0) return;

            vp = CreatePortraitViewport();
            holder = new Node3D { Name = "PortraitHolder" };
            vp.AddChild(holder);
            foreach (var job in jobs)
            {
                foreach (Node child in holder.GetChildren()) child.QueueFree();
                var model = new Node3D();
                holder.AddChild(model);
                if (job.cap == null) CaptainModels.BuildShadow(model);
                else CaptainModels.Build(model, job.cap);
                // Портрет: камера смотрит на лицо, модель развёрнута вполоборота.
                float rotationY = job.cap == null ? 0.25f : (Mathf.Pi - 0.42f) + (job.cap.Id % 3 - 1) * 0.12f;
                holder.Rotation = new Vector3(0f, rotationY, 0f);
                // Два кадра: один на построение сцены, второй на отрисовку.
                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                if (!IsInstanceValid(vp)) break;
                Image img = vp.GetTexture()?.GetImage();
                if (img != null && img.GetWidth() > 0 && img.GetHeight() > 0)
                {
                    var entry = new PortraitEntry { Texture = ImageTexture.CreateFromImage(img), Signature = job.sig };
                    if (_portraits.TryGetValue(job.key, out PortraitEntry old) && old.Texture != null)
                    {
                        // Старую текстуру не освобождаем вручную — её подберёт GC.
                    }
                    _portraits[job.key] = entry;
                }
            }
            QueueRedraw();
        }
        catch (Exception ex)
        {
            GD.PrintErr("JournalScreen portraits: " + ex.Message);
        }
        finally
        {
            if (vp != null && IsInstanceValid(vp)) vp.QueueFree();
            _portraitRendering = false;
        }
        if (_portraitRebuild && Visible)
        {
            _portraitRebuild = false;
            RenderMissingPortraits();
        }
    }

    private SubViewport CreatePortraitViewport()
    {
        var vp = new SubViewport
        {
            Size = PortraitSize,
            TransparentBg = true,
            OwnWorld3D = true,
            RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
            Disable3D = false,
        };
        _game.AddChild(vp);
        var key = new DirectionalLight3D
        {
            LightEnergy = 1.35f,
            LightColor = new Color(1f, 0.95f, 0.86f),
            Rotation = new Vector3(-0.62f, 0.55f, 0f),
        };
        vp.AddChild(key);
        var fill = new DirectionalLight3D
        {
            LightEnergy = 0.6f,
            LightColor = new Color(0.6f, 0.72f, 0.95f),
            Rotation = new Vector3(-0.25f, -2.3f, 0f),
        };
        vp.AddChild(fill);
        var cam = new Camera3D { Fov = 30f, Current = true, Near = 0.05f, Far = 40f };
        vp.AddChild(cam);
        cam.LookAtFromPosition(new Vector3(0.9f, 1.82f, 5.1f), new Vector3(0f, 1.36f, 0f), Vector3.Up);
        return vp;
    }

    // ===== Список и раскладка =====

    private List<(CaptainState cap, bool known)> BuildList()
    {
        var list = new List<(CaptainState, bool)>();
        if (_game.Nemesis == null) return list;
        foreach (CaptainState c in _game.Nemesis.Captains.Values
                     .OrderBy(c => c.Status == CaptainStatus.Dead ? 2 : c.Status == CaptainStatus.Holder ? 0 : 1)
                     .ThenByDescending(c => c.Rank).ThenBy(c => c.Id))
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

    // ===== Отрисовка =====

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

        Txt(font, new Vector2(Left, 46f), "ЖУРНАЛ КАПИТАНОВ", 25, Palette.Hex("#e9dfc8"));
        DrawLine(new Vector2(Left, 58f), new Vector2(Left + 240f, 58f), new Color(0.6f, 0.52f, 0.36f, 0.55f), 1.5f);
        int hidden = world.Captains.Values.Count(c => c.IsAlive && !c.Known && !c.IsHolder);
        string summary = $"День {world.Day}   ·   Трофеи: {world.Trophies}   ·   Живых: {world.AliveCount}/{NemesisWorld.MaxRoster}   ·   Лагерей занято: {world.HolderCount}   ·   В тени: {hidden}";
        Txt(font, new Vector2(Left + 300f, 44f), summary, 12, Palette.Hex("#a7b0c2"));

        Txt(font, new Vector2(Left, view.Y - 16f), "N / Esc — закрыть   ·   F — все слоты", 11, Palette.Hex("#6f7a8d"));
        if (_showAll)
        {
            Txt(font, new Vector2(view.X - 180f, 44f), "все 15 слотов", 11, Palette.Hex("#c8b680"), HorizontalAlignment.Right, 160f);
        }

        float listBottom = view.Y - 40f;
        for (int i = 0; i < list.Count; i++)
        {
            Rect2 r = rects[i];
            if (r.Position.Y < Top - 2f || r.Position.Y + r.Size.Y > listBottom) continue;
            DrawCard(font, r, world, list[i].cap, list[i].known);
        }

        if (list.Count == 0)
        {
            Txt(font, new Vector2(Left, Top + 30f), "Капитанов пока не видно.", 14, Palette.Hex("#a7b0c2"));
        }
        if (hidden > 0 && !_showAll)
        {
            Txt(font, new Vector2(Left, view.Y - 32f), $"В тени скрываются ещё {hidden} неизвестных капитанов.", 12, Palette.Hex("#8d97aa"));
        }

        if (_maxScroll > 1f)
        {
            float trackX = view.X - 30f;
            DrawRect(new Rect2(trackX, Top, 4f, viewH), Palette.Hex("#1c2430"));
            float thumbH = Mathf.Max(30f, viewH * viewH / contentH);
            float thumbY = Top + (viewH - thumbH) * (_scroll / _maxScroll);
            DrawRect(new Rect2(trackX, thumbY, 4f, thumbH), Palette.Hex("#7d8ba1"));
        }
    }

    private void DrawPortrait(Rect2 r, CaptainState c, bool known)
    {
        Rect2 pr = new(r.Position.X + r.Size.X - PortraitW - 12f, r.Position.Y + 12f, PortraitW, PortraitH);
        ImageTexture tex = PortraitFor(c, known);
        if (tex != null)
        {
            Color tint = c.Status == CaptainStatus.Dead ? new Color(0.62f, 0.64f, 0.72f, 0.7f) : Colors.White;
            DrawTextureRect(tex, pr, false, tint);
        }
        else
        {
            // Пока портрет не готов — мягкая подложка с силуэтом-заглушкой.
            DrawRect(pr, new Color(0.085f, 0.1f, 0.13f, 0.55f));
            if (!known)
            {
                DrawCircle(pr.Position + new Vector2(pr.Size.X * 0.5f, pr.Size.Y * 0.42f), 17f, new Color(0.04f, 0.05f, 0.07f, 0.9f));
                DrawRect(new Rect2(pr.Position.X + pr.Size.X * 0.5f - 30f, pr.Position.Y + pr.Size.Y * 0.55f, 60f, 60f), new Color(0.04f, 0.05f, 0.07f, 0.9f));
            }
        }
    }

    private void DrawCard(Font font, Rect2 r, NemesisWorld world, CaptainState c, bool known)
    {
        bool hovered = r.HasPoint(_mouse) && _mouse.Y >= Top - 2f && _mouse.Y <= GetViewportRect().Size.Y - 40f;
        bool selected = _selectedId == c.Id.ToString();
        Color statusCol = c.Status == CaptainStatus.Dead ? Palette.Hex("#7d8799") : c.Status == CaptainStatus.Holder ? Palette.Hex("#f0c070") : Palette.Hex("#b9a6e8");
        Color border = selected ? Palette.Hex("#ffd98a") : hovered ? statusCol.Lerp(Colors.White, 0.2f) : new Color(statusCol.R, statusCol.G, statusCol.B, 0.35f);
        DrawRect(r, new Color(0.055f, 0.068f, 0.092f, 0.94f));
        DrawRect(r, border, false, selected || hovered ? 1.6f : 1.0f);
        if (c.Status == CaptainStatus.Holder) DrawRect(new Rect2(r.Position.X, r.Position.Y, 4f, r.Size.Y), statusCol);

        DrawPortrait(r, c, known);

        float x = r.Position.X + 16f;
        float w = r.Size.X - 32f - PortraitW - 6f;
        float y = r.Position.Y + 24f;

        if (!known)
        {
            Txt(font, new Vector2(x, y), "???", 19, Palette.Hex("#9aa6bb"));
            Txt(font, new Vector2(x, y + 19f), "В тени", 12, Palette.Hex("#b9a6e8"));
            Txt(font, new Vector2(x, y + 46f), "Неизвестный капитан.", 12, Palette.Hex("#7f8a9f"));
            return;
        }

        // 1. Имя, статус.
        Txt(font, new Vector2(x, y), Fit(font, c.Name, w, 17), 17, c.Status == CaptainStatus.Dead ? Palette.Hex("#b7bfcc") : Palette.Hex("#ffe6a8"));
        y += 18f;
        string statusText = c.Status == CaptainStatus.Dead
            ? $"Погиб в день {c.DeathDay}: {c.DeathCause}" + (c.KilledByAbility.Length > 0 ? $" ({CaptainRules.SourceRu(c.KilledByAbility).ToLowerInvariant()})" : "")
            : c.StatusRu;
        Txt(font, new Vector2(x, y), Fit(font, statusText, w, 12), 12, statusCol);

        // 2. Архетип · ранг · свита · защита.
        y += 17f;
        string line3 = $"{c.ArchetypeNameRu} · {c.RankRu} · свита {CaptainRules.RetinueCount(c)} · защита +{c.BonusArmor * 8}%";
        if (c.ScarLevel > 0) line3 += $" · шрамы {c.ScarLevel}";
        Txt(font, new Vector2(x, y), Fit(font, line3, w, 12), 12, Palette.Hex("#a7b0c2"));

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

        // 4. Затея / адаптации / память.
        y += 20f;
        if (c.Status == CaptainStatus.Dead)
        {
            string ad = c.Adaptations.Count > 0 ? string.Join(", ", c.Adaptations.Select(a => NemesisDefs.Adaptation(a).NameRu)) : "не было";
            Txt(font, new Vector2(x, y), Fit(font, "Адаптации: " + ad, w, 11), 11, Palette.Hex("#cfd6e2"));
            y += 17f;
            List<string> mem = NemesisDialogue.MemoryLines(c);
            foreach (string m in mem.OrderByDescending(s => s.Length).Take(2))
            {
                Txt(font, new Vector2(x, y), Fit(font, "• " + m, w, 11), 11, Palette.Hex("#9aa6bb"));
                y += 15f;
            }
            return;
        }

        NemesisEventState ev = world.GetActiveEventForCaptain(c.Id);
        string agendaText;
        if (ev != null)
        {
            agendaText = $"Затея: {ev.ShortRu} · {world.EventPlaceName(ev)} · {ev.DaysLeft(world.Day)} дн.";
        }
        else
        {
            agendaText = $"Затея: {NemesisDefs.Agenda(c.Agenda).NameRu} · через {Mathf.Max(1, c.AgendaDaysLeft)} дн.";
        }
        Txt(font, new Vector2(x, y), Fit(font, agendaText, w, 12), 12, Palette.Hex("#cfd6e2"));

        y += 18f;
        if (c.Adaptations.Count == 0)
        {
            Txt(font, new Vector2(x, y), "Адаптаций нет.", 11, Palette.Hex("#6f7a8d"));
        }
        else
        {
            foreach (AdaptationType a in c.Adaptations)
            {
                AdaptationDef ad = NemesisDefs.Adaptation(a);
                string item = $"{ad.NameRu} [{ad.KindRu}]: {ad.Description}";
                Txt(font, new Vector2(x, y), Fit(font, "• " + item, w, 11), 11, a == c.Adaptations[^1] ? Palette.Hex("#ffd98a") : Palette.Hex("#cfd6e2"));
                y += 15f;
            }
        }

        // 5. Память и связи (низ карточки).
        y = r.Position.Y + r.Size.Y - 32f;
        List<string> memLines = NemesisDialogue.MemoryLines(c);
        Txt(font, new Vector2(x, y), Fit(font, "Память: " + string.Join("; ", memLines.TakeLast(1)), w, 11), 11, Palette.Hex("#9aa6bb"));
        y += 15f;
        List<string> rel = NemesisDialogue.RelationLines(c, world);
        Txt(font, new Vector2(x, y), Fit(font, "Связи: " + string.Join("; ", rel.Take(2)), w, 11), 11, Palette.Hex("#9aa6bb"));
    }
}
