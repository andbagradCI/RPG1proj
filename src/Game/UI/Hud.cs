using System.Collections.Generic;
using System.Linq;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game.UI;

/// <summary>Минималистичный игровой HUD.</summary>
public partial class Hud : Control
{
    private sealed class Toast
    {
        public string Text;
        public Color Color;
        public float Time;
        public float MaxTime;
    }

    private GameRoot _game;
    private readonly List<Toast> _messages = new();

    public void Setup(GameRoot game)
    {
        _game = game;
    }

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
    }

    public void ClearMessages()
    {
        _messages.Clear();
    }

    public void PushMessage(string text, Color color, float duration = 1.2f)
    {
        foreach (Toast t in _messages)
        {
            if (t.Text == text && t.Time > 0.25f)
            {
                t.Time = Mathf.Max(t.Time, duration);
                t.MaxTime = Mathf.Max(t.MaxTime, duration);
                return;
            }
        }
        _messages.Add(new Toast { Text = text, Color = color, Time = duration, MaxTime = duration });
        while (_messages.Count > 4) _messages.RemoveAt(0);
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        for (int i = _messages.Count - 1; i >= 0; i--)
        {
            _messages[i].Time -= dt;
            if (_messages[i].Time <= 0) _messages.RemoveAt(i);
        }
        if (_game != null && _game.IsForestPlaying) QueueRedraw();
    }

    private void Text(Font font, Vector2 pos, string text, int size, Color color, HorizontalAlignment align = HorizontalAlignment.Left, float width = -1f)
    {
        DrawString(font, pos + new Vector2(1.2f, 1.2f), text, align, width, size, new Color(0, 0, 0, 0.7f * color.A));
        DrawString(font, pos, text, align, width, size, color);
    }

    private static bool TryProject(Camera3D cam, Vector3 world, out Vector2 screen)
    {
        screen = default;
        if (cam == null || cam.IsPositionBehind(world)) return false;
        screen = cam.UnprojectPosition(world);
        return true;
    }

    public override void _Draw()
    {
        if (_game == null) return;
        if (!_game.IsForestPlaying || _game.Player == null || _game.IsMapOpen) return;
        Font font = ThemeDB.FallbackFont;
        Vector2 size = GetViewportRect().Size;
        PlayerController player = _game.Player;
        Camera3D cam = _game.ActiveCamera;

        if (cam != null)
        {
            DrawEnemyWorldIndicators(font, cam, player);
            DrawTargetPanel(font, size, player);
        }
        DrawPlayerBars(player);
        DrawWarlordBossBar(font, size);
        if (_game.IsDialogueOpen)
        {
            DrawDialogue(font, size);
            return;
        }
        DrawCrosshair(size, player);
        DrawHotbar(font, size, player);
        DrawMessages(font, size);
        DrawContextHint(font, size, player);
        DrawForestStatus(font, size);
    }

    /// <summary>Строка дня/трофеев и известные активные события в лесу (левый нижний угол).</summary>
    private void DrawForestStatus(Font font, Vector2 size)
    {
        NemesisWorld world = _game.Nemesis;
        if (world == null) return;
        float x = 24f;
        float y = size.Y - 22f;
        Text(font, new Vector2(x, y), $"День {world.Day}", 11, new Color(0.82f, 0.85f, 0.9f, 0.75f));
        var known = world.GetKnownActiveEvents().ToList();
        float ry = y - 18f;
        int shown = 0;
        foreach (NemesisEventState ev in known)
        {
            if (shown >= 3) break;
            string where = ev.CampId.Length > 0 ? "«" + NemesisDefs.CampName(ev.CampId) + "»" : "«" + world.EventPlaceName(ev) + "»";
            string line = $"◆ {ev.TypeRu} {where} — {ev.DaysLeft(world.Day)} дн.";
            Text(font, new Vector2(x, ry), line, 11, Palette.Hex("#f0c070"));
            ry -= 16f;
            shown++;
        }
        // Одна короткая строка текущей цели летописи (не перегружает HUD).
        string objective = StoryDefs.CurrentShortObjective(_game.Story);
        if (!string.IsNullOrEmpty(objective))
        {
            Text(font, new Vector2(x, ry), FitText(font, "Цель: " + objective, 420f, 11), 11, Palette.Hex("#e6d6a8"));
        }
    }

    // ===== Индикаторы врагов =====

    private void DrawEnemyWorldIndicators(Font font, Camera3D cam, PlayerController player)
    {
        bool foresight = player.Derived.Mods.UnlockTelegraph;
        Vector2 view = GetViewportRect().Size;
        foreach (Enemy e in _game.Enemies)
        {
            if (e == null || !e.IsAlive) continue;
            float dist = e.GlobalPosition.DistanceTo(player.GlobalPosition);
            if (dist > 24f) continue;
            Vector3 head = e.GlobalPosition + new Vector3(0, 2.55f, 0);
            if (!TryProject(cam, head, out Vector2 p)) continue;
            if (p.Y < 34f || p.Y > view.Y - 100f || p.X < 24f || p.X > view.X - 24f) continue;
            float alpha = dist > 18f ? 0.45f : 1f;

            bool locked = player.LockTarget == e;
            bool isCaptain = e.IsCaptain;
            float barW = isCaptain ? 76f : 54f;
            if (isCaptain)
            {
                CaptainState cap = e.Captain;
                Color nameCol = locked ? Palette.Hex("#ffe6a8") : Palette.Hex("#f0c070");
                string title = $"{cap.Name} · {cap.RankRu}";
                if (e.IsRetreating) title = "ОТСТУПАЕТ — " + cap.Name;
                Text(font, new Vector2(p.X - 120, p.Y - 26), FitText(font, title, 240f, 11), 11, e.IsRetreating ? Palette.Hex("#ff8a5c") : nameCol, HorizontalAlignment.Center, 240f);
                // Ромбик-метка капитана.
                DrawColoredPolygon(new[] { new Vector2(p.X, p.Y - 30), new Vector2(p.X + 5, p.Y - 35), new Vector2(p.X, p.Y - 40), new Vector2(p.X - 5, p.Y - 35) }, e.IsRetreating ? Palette.Hex("#ff8a5c") : Palette.Hex("#ffd98a"));
            }
            else if (locked)
            {
                string name = string.IsNullOrEmpty(e.Def.ShortName) ? e.Def.Name : e.Def.ShortName;
                Text(font, new Vector2(p.X - 70, p.Y - 24), name, 11, Palette.Hex("#ffd98a"), HorizontalAlignment.Center, 140f);
            }

            // Здоровье.
            float bx = p.X - barW / 2f;
            float bxShift = isCaptain ? 0f : 0f;
            float by = p.Y - 17f;
            DrawRect(new Rect2(bx + bxShift - 1, by - 1, barW + 2, isCaptain ? 8 : 6), new Color(0.03f, 0.04f, 0.06f, 0.8f * alpha));
            float hpK = (float)Mathf.Clamp(e.Health / e.MaxHealth, 0.0, 1.0);
            Color hpCol = e.IsMarked ? Palette.Hex("#d79bff") : (e.IsBurning ? Palette.Hex("#ff8a3d") : (isCaptain ? Palette.Hex("#e2554a") : Palette.Hex("#d9483f")));
            hpCol.A = alpha;
            DrawRect(new Rect2(bx + bxShift, by, barW * hpK, isCaptain ? 6 : 4), hpCol);
            if (isCaptain)
            {
                // Ранг: золотые засечки под полосой.
                for (int r = 0; r < e.Captain.Rank; r++)
                {
                    DrawRect(new Rect2(bx + r * 7f, by + 8f, 5f, 3f), Palette.Hex("#d9b655"));
                }
                if (e.Captain.Adaptations.Count > 0)
                {
                    DrawCircle(new Vector2(bx + barW - 4f, by + 9f), 3.5f, Palette.Hex("#b070ff"));
                }
            }

            // Блок: маленькая бирюзовая стрелка направления.
            if (e.IsBlocking)
            {
                DrawDirArrow(new Vector2(p.X + barW / 2f + 9f, by + 2f), e.BlockDirection, 5.5f, Palette.Hex("#7fd6e8"), true);
            }

            // Телеграф замаха.
            if (e.IsWindingUp)
            {
                float prog = e.WindupProgress;
                Vector2 icon = new(p.X + 68, p.Y - 34);
                Color arrowCol = foresight ? Palette.Hex("#ff4d3d") : Palette.Hex("#ffe0a0");
                arrowCol.A = foresight ? 1f : 0.8f;
                DrawDirArrow(icon, e.WindupDirection, foresight ? 13f : 11f, arrowCol, true);
                if (foresight)
                {
                    DrawArc(icon, 19f, -Mathf.Pi / 2f, -Mathf.Pi / 2f + Mathf.Tau * prog, 28, Palette.Hex("#ffe08a"), 3f, true);
                    DrawArc(icon, 19f, 0, Mathf.Tau, 28, new Color(1, 1, 1, 0.16f), 2f, true);
                }
                else
                {
                    DrawRect(new Rect2(icon.X - 16, icon.Y + 15, 32, 3), new Color(0, 0, 0, 0.55f));
                    DrawRect(new Rect2(icon.X - 16, icon.Y + 15, 32 * prog, 3), arrowCol);
                }
            }

            if (locked)
            {
                DrawLockReticle(new Vector2(p.X, p.Y + 26f));
            }
        }
    }

    private void DrawLockReticle(Vector2 c)
    {
        Color col = Palette.Hex("#ffd98a");
        float r = 16f;
        float len = 6f;
        Vector2[] corners = { new(-1, -1), new(1, -1), new(1, 1), new(-1, 1) };
        foreach (Vector2 corner in corners)
        {
            Vector2 p = c + corner * r;
            DrawLine(p, p + new Vector2(-corner.X * len, 0), col, 2f, true);
            DrawLine(p, p + new Vector2(0, -corner.Y * len), col, 2f, true);
        }
    }

    private void DrawDirArrow(Vector2 center, AttackDirection dir, float size, Color color, bool filled)
    {
        Vector2 d = dir switch
        {
            AttackDirection.Left => new Vector2(-1, 0),
            AttackDirection.Right => new Vector2(1, 0),
            AttackDirection.Overhead => new Vector2(0, -1),
            _ => new Vector2(0, 1),
        };
        Vector2 perp = new(-d.Y, d.X);
        Vector2 tip = center + d * size;
        Vector2 baseL = center - d * size * 0.35f + perp * size * 0.8f;
        Vector2 baseR = center - d * size * 0.35f - perp * size * 0.8f;
        Vector2 notch = center - d * size * 0.05f;
        Vector2[] poly = { tip, baseL, notch, baseR };
        if (filled)
        {
            DrawColoredPolygon(poly, color);
        }
        else
        {
            DrawPolyline(new[] { tip, baseL, notch, baseR, tip }, color, 1.6f, true);
        }
    }

    // ===== Прицел и стрелки направлений =====

    private void DrawCrosshair(Vector2 size, PlayerController player)
    {
        Vector2 c = size / 2f;
        AttackDirection active = player.ActiveDirection;
        AttackDirection potential = player.PotentialDirection;
        bool blocking = player.State == PlayerState.Block;
        bool attacking = player.State == PlayerState.Attack || player.State == PlayerState.Flurry;

        const float ring = 44f;
        foreach (AttackDirection dir in AttackDirectionInfo.All)
        {
            Vector2 offset = dir switch
            {
                AttackDirection.Left => new Vector2(-ring, 0),
                AttackDirection.Right => new Vector2(ring, 0),
                AttackDirection.Overhead => new Vector2(0, -ring),
                _ => new Vector2(0, ring),
            };
            bool isActive = dir == active;
            bool isPotential = dir == potential && !isActive;
            if (isActive)
            {
                Color col = blocking ? Palette.Hex("#6fe3d0") : (attacking ? Palette.Hex("#ffb347") : Palette.Hex("#ffd98a"));
                DrawDirArrow(c + offset, dir, 15f, col, true);
            }
            else if (isPotential)
            {
                DrawDirArrow(c + offset, dir, 13f, new Color(0.93f, 0.9f, 0.8f, 0.7f), true);
            }
            else
            {
                DrawDirArrow(c + offset, dir, 11f, new Color(1, 1, 1, 0.18f), false);
            }
        }
        DrawArc(c, 6f, 0, Mathf.Tau, 20, new Color(1, 1, 1, 0.5f), 1.5f, true);
        DrawCircle(c, 2f, new Color(1, 1, 1, 0.85f));
    }

    // ===== Полосы игрока =====

    private void DrawPlayerBars(PlayerController player)
    {
        float x = 24f;
        float y = 22f;
        DrawBar(x, y, 280f, 16f, (float)(player.Health / player.MaxHealth), Palette.Hex("#d9483f"), Palette.Hex("#6e231d"));
        DrawBar(x, y + 24f, 230f, 9f, (float)(player.Stamina / player.MaxStamina), Palette.Hex("#e0c04a"), Palette.Hex("#5e5120"));
        DrawBar(x, y + 39f, 230f, 9f, (float)(player.Focus / player.MaxFocus), Palette.Hex("#5aa7e6"), Palette.Hex("#214463"));
        // Рывок: тонкая полоса готовности.
        float dodgeK = player.DodgeCooldownMax > 0 ? 1f - Mathf.Clamp(player.DodgeCooldownRemaining / player.DodgeCooldownMax, 0f, 1f) : 1f;
        DrawBar(x, y + 54f, 230f, 4f, dodgeK, player.DodgeCooldownRemaining <= 0.001f ? Palette.Hex("#8fd88f") : Palette.Hex("#6d8fb5"), Palette.Hex("#2a3644"));
    }

    /// <summary>Крупная полоса HP полководца наверху экрана во время боя/штурма цитадели.</summary>
    private void DrawWarlordBossBar(Font font, Vector2 size)
    {
        Enemy boss = _game.ActiveWarlordBoss;
        if (boss == null || boss.Captain == null) return;
        WarlordDef def = WarlordDefs.ForRegion(_game.CurrentRegionId);
        Color accent = Palette.Hex(def.ColorHex);
        float w = Mathf.Min(780f, size.X * 0.62f);
        float x = (size.X - w) * 0.5f;
        // Ниже верхней полосы уровня и подсказки об очках прокачки, чтобы не перекрывать их.
        float y = 106f;
        const float h = 22f;
        float px = x - 22f, py = y - 30f, pw = w + 44f, ph = 78f;
        DrawRect(new Rect2(px, py, pw, ph), new Color(0.03f, 0.04f, 0.06f, 0.86f));
        DrawRect(new Rect2(px, py, pw, ph), accent.Lerp(Colors.White, 0.25f), false, 1.8f);
        DrawRect(new Rect2(px, py, 5f, ph), accent);
        DrawRect(new Rect2(px + pw - 5f, py, 5f, ph), accent);
        string bossName = boss.Captain.Name ?? "";
        string epithetRu = $"«{def.Epithet}»";
        if (!bossName.Contains(epithetRu)) bossName = string.IsNullOrEmpty(bossName) ? epithetRu : $"{bossName} {epithetRu}";
        Text(font, new Vector2(x, y - 9f), bossName, 17, Palette.Hex("#ffe9b0"));
        Text(font, new Vector2(x + w, y - 9f), $"{def.TitleRu} · {Mathf.CeilToInt((float)boss.Health)} / {(int)boss.MaxHealth}", 12, Palette.Hex("#dfe5ee"), HorizontalAlignment.Right, w * 0.55f);
        float k = (float)Mathf.Clamp(boss.Health / boss.MaxHealth, 0.0, 1.0);
        DrawRect(new Rect2(x - 2f, y - 2f, w + 4f, h + 4f), new Color(0.02f, 0.02f, 0.03f, 0.9f));
        DrawRect(new Rect2(x, y, w, h), Palette.Hex("#3a1512"));
        Color fill = k > 0.55f ? Palette.Hex("#d9483f").Lerp(accent, 0.35f) : k > 0.25f ? Palette.Hex("#d95a3a") : Palette.Hex("#c23a34");
        DrawRect(new Rect2(x, y, w * k, h), fill);
        DrawRect(new Rect2(x, y, w * k, h * 0.45f), new Color(1f, 1f, 1f, 0.13f));
        // Деления на 10% и метки способностей.
        for (int i = 1; i < 10; i++) DrawRect(new Rect2(x + w * i / 10f - 1f, y, 2f, h), new Color(0f, 0f, 0f, 0.28f));
        if (boss.Captain.IsWarlord && def.Abilities.Length > 0)
        {
            float dotX = x + 4f;
            foreach (WarlordAbilityDef ab in def.Abilities)
            {
                DrawRect(new Rect2(dotX, y + h - 4f, 14f, 3f), accent.Lerp(Colors.White, 0.35f));
                dotX += 19f;
            }
        }
        string status = _game.IsAssaultActive ? "ШТУРМ ЦИТАДЕЛИ" : "ПОЛКОВОДЕЦ";
        Text(font, new Vector2(x, y + h + 18f), $"{status} · {boss.CurrentActionRu}", 11, Palette.Hex("#ffcf8a"));
        Text(font, new Vector2(x + w, y + h + 18f), $"особых способностей: {def.Abilities.Length}", 11, Palette.Hex("#c8d2e0"), HorizontalAlignment.Right, w * 0.5f);
    }

    private void DrawBar(float x, float y, float w, float h, float k, Color fill, Color back)
    {
        k = Mathf.Clamp(k, 0f, 1f);
        DrawRect(new Rect2(x - 1, y - 1, w + 2, h + 2), new Color(0.02f, 0.02f, 0.03f, 0.78f));
        DrawRect(new Rect2(x, y, w, h), back);
        DrawRect(new Rect2(x, y, w * k, h), fill);
        DrawRect(new Rect2(x, y, w * k, h * 0.42f), new Color(1, 1, 1, 0.12f));
    }

    // ===== Уровень и хотбар =====

    private void DrawHotbar(Font font, Vector2 size, PlayerController player)
    {
        PlayerProgress progress = _game.Progress;
        float cx = size.X / 2f;
        float xpWidth = 250f;
        int xpInto = progress.XpIntoLevel;
        int xpNext = progress.IsMaxLevel ? 0 : progress.XpForNext;
        float k = progress.IsMaxLevel ? 1f : (xpNext > 0 ? Mathf.Clamp((float)xpInto / xpNext, 0f, 1f) : 0f);
        DrawString(font, new Vector2(cx - xpWidth / 2f + 1.2f, 28.2f), $"УРОВЕНЬ {progress.Level}", HorizontalAlignment.Left, -1, 12, new Color(0, 0, 0, 0.7f));
        DrawString(font, new Vector2(cx - xpWidth / 2f, 27), $"УРОВЕНЬ {progress.Level}", HorizontalAlignment.Left, -1, 12, Palette.Hex("#f0e6c8"));
        if (!progress.IsMaxLevel)
        {
            DrawString(font, new Vector2(cx - xpWidth / 2f, 27), $"{xpInto} / {xpNext}", HorizontalAlignment.Right, xpWidth, 11, new Color(0.8f, 0.84f, 0.9f, 0.85f));
        }
        DrawRect(new Rect2(cx - xpWidth / 2f - 1, 33, xpWidth + 2, 6), new Color(0.02f, 0.02f, 0.03f, 0.7f));
        DrawRect(new Rect2(cx - xpWidth / 2f, 34, xpWidth, 4), Palette.Hex("#332d22"));
        DrawRect(new Rect2(cx - xpWidth / 2f, 34, xpWidth * k, 4), Palette.Hex("#d9b655"));

        int unspent = _game.Tree.Available;
        if (unspent > 0)
        {
            string pt = $"Очки прокачки: {unspent}  (в пещере)";
            DrawString(font, new Vector2(cx - 160 + 1.2f, 56.2f), pt, HorizontalAlignment.Center, 320, 11, new Color(0, 0, 0, 0.7f));
            DrawString(font, new Vector2(cx - 160, 55), pt, HorizontalAlignment.Center, 320, 11, Palette.Hex("#ffd98a"));
        }

        string finalId = player.GetFinalAbilityId();
        (string key, AbilityDef def, bool unlocked)[] slots =
        {
            ("Q", AbilityDefs.FireBolt, player.IsAbilityUnlocked("fire_bolt")),
            ("E", AbilityDefs.SpiritBolt, player.IsAbilityUnlocked("spirit_bolt")),
            ("R", finalId != null ? AbilityDefs.Get(finalId) : null, finalId != null),
        };
        const float slotW = 104f;
        const float slotH = 46f;
        const float gap = 8f;
        float totalW = slotW * 3 + gap * 2;
        float sx = cx - totalW / 2f;
        float sy = size.Y - 62f;
        for (int i = 0; i < slots.Length; i++)
        {
            float x = sx + i * (slotW + gap);
            bool unlocked = slots[i].unlocked;
            AbilityDef def = slots[i].def;
            Color border = unlocked ? Palette.Hex("#c8b680") : Palette.Hex("#353c49");
            DrawRect(new Rect2(x, sy, slotW, slotH), new Color(0.05f, 0.06f, 0.085f, 0.74f));
            DrawRect(new Rect2(x, sy, slotW, slotH), border, false, 1.2f);
            DrawRect(new Rect2(x + 6, sy + 6, 20, 20), unlocked ? Palette.Hex("#3a3424") : Palette.Hex("#1a1e27"));
            DrawRect(new Rect2(x + 6, sy + 6, 20, 20), unlocked ? Palette.Hex("#e9dfc8") : Palette.Hex("#5a6373"), false, 1f);
            DrawString(font, new Vector2(x + 6, sy + 21), slots[i].key, HorizontalAlignment.Center, 20, 12, unlocked ? Palette.Hex("#ffe6a8") : Palette.Hex("#5a6373"));
            if (unlocked && def != null)
            {
                DrawWrappedSmall(font, def.Name, x + 31, sy + 18, slotW - 36, 10, Palette.Hex("#f0ead9"), 12f, 2);
                float cd = player.GetCooldown(def.Id);
                float cdMax = player.GetCooldownMax(def.Id);
                if (cd > 0.01f)
                {
                    float kc = cdMax > 0 ? cd / cdMax : 0f;
                    DrawRect(new Rect2(x, sy, slotW, slotH), new Color(0.02f, 0.03f, 0.05f, 0.45f + 0.3f * kc));
                    DrawString(font, new Vector2(x, sy + 29), $"{cd:0.0}", HorizontalAlignment.Center, slotW, 17, Palette.Hex("#ffffff"));
                }
            }
            else
            {
                DrawString(font, new Vector2(x + 31, sy + 26), "—", HorizontalAlignment.Left, -1, 12, Palette.Hex("#5f6a7c"));
            }
        }
    }

    private void DrawWrappedSmall(Font font, string text, float x, float y, float width, int fontSize, Color color, float lineHeight, int maxLines)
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
        if (line.Length > 0)
        {
            DrawString(font, new Vector2(x, cy), line, HorizontalAlignment.Left, -1, fontSize, color);
        }
    }

    // ===== Сообщения и контекстная подсказка =====

    private void DrawMessages(Font font, Vector2 size)
    {
        float cx = size.X / 2f;
        float y = size.Y * 0.25f;
        for (int i = _messages.Count - 1; i >= 0; i--)
        {
            Toast t = _messages[i];
            float alpha = Mathf.Clamp(t.Time / 0.35f, 0f, 1f) * Mathf.Clamp((t.MaxTime - t.Time) / 0.12f + 0.3f, 0f, 1f);
            Color col = t.Color;
            col.A = Mathf.Clamp(alpha, 0f, 1f);
            int fontSize = t.Text.Length > 26 ? 15 : 18;
            Text(font, new Vector2(cx - 350, y), t.Text, fontSize, col, HorizontalAlignment.Center, 700f);
            y += 25f;
        }
    }

    private void DrawContextHint(Font font, Vector2 size, PlayerController player)
    {
        string hint = _game != null ? _game.CurrentInteractHint() : "";
        if (!string.IsNullOrEmpty(hint))
        {
            int fs = hint.Length > 56 ? 14 : 15;
            string fitted = FitText(font, hint, 760f, fs);
            Text(font, new Vector2(size.X / 2f - 380f, size.Y - 110), fitted, fs, Palette.Hex("#8fe0c8"), HorizontalAlignment.Center, 760f);
        }
    }

    private string FitText(Font font, string text, float width, int size)
    {
        if (string.IsNullOrEmpty(text)) return "";
        if (font.GetStringSize(text, HorizontalAlignment.Left, -1, size).X <= width) return text;
        for (int len = text.Length - 1; len > 3; len--)
        {
            string cand = text[..len].TrimEnd() + "…";
            if (font.GetStringSize(cand, HorizontalAlignment.Left, -1, size).X <= width) return cand;
        }
        return "…";
    }

    private float WrappedHeight(Font font, string text, float width, float size, float lineH)
    {
        if (string.IsNullOrEmpty(text)) return 0f;
        int fs = Mathf.Max(6, (int)Mathf.Round(size));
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

    private float DrawWrapped(Font font, string text, float x, float y, float width, float size, Color color, float lineH)
    {
        int fs = Mathf.Max(6, (int)Mathf.Round(size));
        string[] words = text.Split(' ');
        string line = "";
        float cy = y;
        foreach (string word in words)
        {
            string cand = line.Length == 0 ? word : line + " " + word;
            if (font.GetStringSize(cand, HorizontalAlignment.Left, -1, fs).X > width && line.Length > 0)
            {
                DrawString(font, new Vector2(x, cy), line, HorizontalAlignment.Left, -1, fs, color);
                cy += lineH;
                line = word;
            }
            else line = cand;
        }
        if (line.Length > 0)
        {
            DrawString(font, new Vector2(x, cy), line, HorizontalAlignment.Left, -1, fs, color);
            cy += lineH;
        }
        return cy;
    }

    // ===== Инфо-панель цели (Интеллект) =====

    private void DrawTargetPanel(Font font, Vector2 size, PlayerController player)
    {
        Enemy target = player.LockTarget;
        if (target == null || !target.IsAlive) return;
        Modifiers mods = player.Derived.Mods;
        if (!mods.UnlockAnalysis) return;
        if (target.IsCaptain)
        {
            DrawCaptainPanel(font, size, target, mods);
            return;
        }

        float w = 300f;
        float x = size.X - w - 22f;
        float y = 28f;
        float h = mods.FullAnalysis ? 178f : 154f;
        DrawRect(new Rect2(x, y, w, h), new Color(0.045f, 0.055f, 0.08f, 0.82f));
        DrawRect(new Rect2(x, y, w, h), new Color(0.5f, 0.56f, 0.68f, 0.4f), false, 1f);
        DrawString(font, new Vector2(x + 14, y + 25), target.Def.Name, HorizontalAlignment.Left, -1, 15, Palette.Hex("#ffe6a8"));

        float bx = x + 14, bw = w - 28;
        DrawRect(new Rect2(bx, y + 36, bw, 8), Palette.Hex("#431c19"));
        DrawRect(new Rect2(bx, y + 36, bw * (float)Mathf.Clamp(target.Health / target.MaxHealth, 0.0, 1.0), 8), Palette.Hex("#d9483f"));
        DrawString(font, new Vector2(bx, y + 58), $"{Mathf.CeilToInt((float)target.Health)} / {(int)target.MaxHealth}", HorizontalAlignment.Right, bw, 11, Palette.Hex("#cfd6e2"));

        float nextY = y + 76;
        if (mods.FullAnalysis)
        {
            DrawString(font, new Vector2(bx, nextY), "Выносливость", HorizontalAlignment.Left, -1, 11, Palette.Hex("#9aa6bb"));
            DrawRect(new Rect2(bx + 96, nextY - 6, bw - 96, 6), Palette.Hex("#423b1d"));
            DrawRect(new Rect2(bx + 96, nextY - 6, (bw - 96) * (float)Mathf.Clamp(target.Stamina / target.MaxStamina, 0.0, 1.0), 6), Palette.Hex("#e0c04a"));
            nextY += 18;
        }
        DrawString(font, new Vector2(bx, nextY), target.CurrentActionRu, HorizontalAlignment.Left, -1, 11, Palette.Hex("#9fd89a"));
        nextY += 16;
        string res = target.Def.MagicResist > 0 ? $"Сопротивление магии: {target.Def.MagicResist * 100:0}%" : "Сопротивление магии: нет";
        DrawString(font, new Vector2(bx, nextY), res, HorizontalAlignment.Left, -1, 11, Palette.Hex("#7fb6ff"));
        DrawWrappedSmall(font, target.Def.TacticHint, bx, nextY + 17, bw, 11, Palette.Hex("#cfd6e2"), 14f, 2);
    }

    /// <summary>Расширенная панель «Анализа» для капитана Nemesis: ранг, черты, адаптации с контр-игрой, память.</summary>
    private void DrawCaptainPanel(Font font, Vector2 size, Enemy target, Modifiers mods)
    {
        CaptainState cap = target.Captain;
        float w = 344f;
        float x = size.X - w - 20f;
        float y = 22f;
        float bw = w - 28f;

        // Высота панели повторяет точную последовательность отрисовки ниже (чтобы текст не вылезал за рамку).
        string traitsLine = "Черты: " + string.Join(", ", cap.Traits.Select(t => NemesisDefs.Trait(t).NameRu));
        string memoryLine = BuildMemoryHint(cap);
        float lhTraits = WrappedHeight(font, traitsLine, bw, 11, 14f);
        float adaptBlock = 14f;
        if (cap.Adaptations.Count > 0)
        {
            adaptBlock = 18f;
            foreach (AdaptationType a in cap.Adaptations)
            {
                AdaptationDef ad = NemesisDefs.Adaptation(a);
                adaptBlock += 15f + 10f + WrappedHeight(font, ad.Description, bw - 8f, 11, 13.5f)
                    + 10f + WrappedHeight(font, "Контр-игра: " + ad.CounterPlay, bw - 8f, 10.5f, 13f) + 3f;
            }
        }
        WarlordDef wd = cap.IsWarlord ? WarlordDefs.ForRegion(_game.CurrentRegionId) : null;
        float abilBlock = 0f;
        if (wd != null && wd.Abilities.Length > 0)
        {
            abilBlock = 18f;
            foreach (WarlordAbilityDef ab in wd.Abilities)
            {
                abilBlock += 14f + WrappedHeight(font, ab.DescRu, bw - 10f, 10.5f, 13f) + 2f;
            }
            abilBlock += 4f;
        }
        float memBlock = mods.FullAnalysis ? 4f + 10f + WrappedHeight(font, memoryLine, bw, 10.5f, 13f) : 0f;
        float h = 92f + (mods.FullAnalysis ? 17f : 0f) + lhTraits + 4f + abilBlock + adaptBlock + memBlock + 6f;

        DrawRect(new Rect2(x, y, w, h), new Color(0.045f, 0.055f, 0.08f, 0.9f));
        DrawRect(new Rect2(x, y, w, h), Palette.Hex("#c8a34a"), false, 1.2f);
        DrawRect(new Rect2(x, y, 4f, h), Palette.Hex("#c8a34a"));

        float bx = x + 16f;
        DrawString(font, new Vector2(bx, y + 24), FitText(font, cap.Name, bw - 60f, 16), HorizontalAlignment.Left, -1, 16, Palette.Hex("#ffe6a8"));
        DrawString(font, new Vector2(bx, y + 24), $"ранг {cap.Rank}", HorizontalAlignment.Right, bw, 11, Palette.Hex("#d9b655"));
        DrawString(font, new Vector2(bx, y + 41), $"{cap.ArchetypeNameRu} · {cap.RankRu}" + (target.IsRetreating ? " · ОТСТУПАЕТ" : ""), HorizontalAlignment.Left, -1, 11, target.IsRetreating ? Palette.Hex("#ff8a5c") : Palette.Hex("#a7b0c2"));

        // HP.
        DrawRect(new Rect2(bx, y + 50, bw, 9), Palette.Hex("#431c19"));
        DrawRect(new Rect2(bx, y + 50, bw * (float)Mathf.Clamp(target.Health / target.MaxHealth, 0.0, 1.0), 9), Palette.Hex("#d9483f"));
        DrawString(font, new Vector2(bx, y + 74), $"{Mathf.CeilToInt((float)target.Health)} / {(int)target.MaxHealth}", HorizontalAlignment.Right, bw, 11, Palette.Hex("#cfd6e2"));
        DrawString(font, new Vector2(bx, y + 74), target.CurrentActionRu, HorizontalAlignment.Left, -1, 11, Palette.Hex("#9fd89a"));

        float cy = y + 92f;
        if (mods.FullAnalysis)
        {
            DrawString(font, new Vector2(bx, cy), "Выносливость", HorizontalAlignment.Left, -1, 11, Palette.Hex("#9aa6bb"));
            DrawRect(new Rect2(bx + 100, cy - 6, bw - 100, 5), Palette.Hex("#423b1d"));
            DrawRect(new Rect2(bx + 100, cy - 6, (bw - 100) * (float)Mathf.Clamp(target.Stamina / target.MaxStamina, 0.0, 1.0), 5), Palette.Hex("#e0c04a"));
            cy += 17f;
        }
        cy = DrawWrapped(font, traitsLine, bx, cy, bw, 11, Palette.Hex("#dfe5ee"), 14f);
        cy += 4f;

        if (wd != null && wd.Abilities.Length > 0)
        {
            DrawString(font, new Vector2(bx, cy + 10f), "Особые способности полководца:", HorizontalAlignment.Left, -1, 11, Palette.Hex("#ffd98a"));
            cy += 18f;
            foreach (WarlordAbilityDef ab in wd.Abilities)
            {
                DrawString(font, new Vector2(bx, cy + 10f), $"✦ {ab.NameRu}", HorizontalAlignment.Left, -1, 11, Palette.Hex("#ffe6a8"));
                cy += 14f;
                cy = DrawWrapped(font, ab.DescRu, bx + 10f, cy + 10f, bw - 10f, 10.5f, Palette.Hex("#cfd6e2"), 13f);
                cy += 2f;
            }
            cy += 4f;
        }

        if (cap.Adaptations.Count == 0)
        {
            DrawString(font, new Vector2(bx, cy + 10f), "Адаптаций пока нет.", HorizontalAlignment.Left, -1, 11, Palette.Hex("#7f8a9f"));
            cy += 14f;
        }
        else
        {
            DrawString(font, new Vector2(bx, cy + 10f), "Адаптации:", HorizontalAlignment.Left, -1, 11, Palette.Hex("#c9a6ff"));
            cy += 18f;
            foreach (AdaptationType a in cap.Adaptations)
            {
                AdaptationDef ad = NemesisDefs.Adaptation(a);
                DrawString(font, new Vector2(bx, cy + 10f), $"• {ad.NameRu} [{ad.KindRu}]", HorizontalAlignment.Left, -1, 11, Palette.Hex("#e6d9ff"));
                cy += 15f;
                cy = DrawWrapped(font, ad.Description, bx + 8f, cy + 10f, bw - 8f, 11, Palette.Hex("#cfd6e2"), 13.5f);
                cy = DrawWrapped(font, "Контр-игра: " + ad.CounterPlay, bx + 8f, cy + 10f, bw - 8f, 10.5f, Palette.Hex("#9fd89a"), 13f);
                cy += 3f;
            }
        }
        if (mods.FullAnalysis)
        {
            cy += 4f;
            DrawWrapped(font, memoryLine, bx, cy + 10f, bw, 10.5f, Palette.Hex("#9aa6bb"), 13f);
        }
    }

    private static string BuildMemoryHint(CaptainState cap)
    {
        string rel = "";
        if (cap.HasMemory("defeated_by_player")) rel += "Помнит, чем тролль его одолел. ";
        if (cap.HasMemory("defeated_player")) rel += "Уже побеждал тролля. ";
        if (cap.HasMemory("troll_retreated")) rel += "Помнит бегство тролля. ";
        if (cap.HasMemory("troll_left")) rel += "Тролль уходил от боя. ";
        if (cap.HasMemory("rival_dead")) rel += "Соперник погиб. ";
        return "Память: " + (rel.Length > 0 ? rel.Trim() : "чистый лист.");
    }

    // ===== Диалог Nemesis =====

    private void DrawDialogue(Font font, Vector2 size)
    {
        DialogueScene scene = _game.ActiveDialogue;
        if (scene == null) return;
        float w = Mathf.Min(980f, size.X - 80f);
        float x = (size.X - w) * 0.5f;

        // Затемнение сцены.
        DrawRect(new Rect2(0, 0, size.X, size.Y), new Color(0.02f, 0.025f, 0.035f, 0.45f));

        var lineRects = new List<Rect2>();
        float textW = w - 64f;
        float h = 58f;
        foreach (DialogueLine line in scene.Lines)
        {
            float lh = WrappedHeight(font, line.Text, textW, line.Inner ? 14 : 15, 20f);
            lineRects.Add(new Rect2(x + 32f, h, textW, lh));
            h += lh + (line.Inner ? 8f : 12f);
        }
        float optionsH = scene.Options.Count > 0 ? 52f : 0f;
        h += optionsH + 16f;
        float y = size.Y - h - 26f;
        if (y < 20f) y = 20f;

        DrawRect(new Rect2(x, y, w, h), new Color(0.035f, 0.045f, 0.062f, 0.94f));
        DrawRect(new Rect2(x, y, w, h), new Color(0.78f, 0.68f, 0.45f, 0.7f), false, 1.4f);
        DrawString(font, new Vector2(x + 32f, y + 28f), scene.Title, HorizontalAlignment.Left, -1, 17, Palette.Hex("#ffe6a8"));
        float ty = y + 50f;
        string prevSpeaker = "";
        foreach (DialogueLine line in scene.Lines)
        {
            if (line.Inner)
            {
                float lh = WrappedHeight(font, line.Text, textW, 14, 20f);
                DrawWrapped(font, line.Text, x + 32f, ty + 14f, textW, 14, Palette.Hex("#8fe0c8"), 20f);
                ty += lh + 8f;
                prevSpeaker = "";
            }
            else
            {
                if (line.Speaker != prevSpeaker)
                {
                    DrawString(font, new Vector2(x + 32f, ty + 12f), line.Speaker, HorizontalAlignment.Left, -1, 12, Palette.Hex("#d9b655"));
                    prevSpeaker = line.Speaker;
                }
                float lh = WrappedHeight(font, line.Text, textW, 15, 20f);
                DrawWrapped(font, line.Text, x + 32f, ty + 32f, textW, 15, Palette.Hex("#f2ede0"), 20f);
                ty += lh + 12f;
            }
        }

        // Варианты действий тролля (немого): выбор клавишами 1–3.
        if (scene.Options.Count > 0)
        {
            float oy = y + h - optionsH + 6f;
            float gap = 12f;
            float ow = (textW - gap * (scene.Options.Count - 1)) / scene.Options.Count;
            for (int i = 0; i < scene.Options.Count; i++)
            {
                DialogueOption o = scene.Options[i];
                Rect2 r = new(x + 32f + i * (ow + gap), oy, ow, 36f);
                bool hover = r.HasPoint(GetViewport().GetMousePosition());
                Color fill = o.Action == DialogueAction.Devour ? Palette.Hex("#3a1f1c")
                    : o.Action == DialogueAction.Leave ? Palette.Hex("#1c222c")
                    : o.Action == DialogueAction.StoryChoice ? Palette.Hex("#20303a")
                    : Palette.Hex("#33281a");
                Color hoverFill = o.Action == DialogueAction.Devour ? Palette.Hex("#5a2a24")
                    : o.Action == DialogueAction.Leave ? Palette.Hex("#2a3340")
                    : o.Action == DialogueAction.StoryChoice ? Palette.Hex("#2d4654")
                    : Palette.Hex("#4d3a22");
                Color border = o.Action == DialogueAction.Devour ? Palette.Hex("#e07a6a")
                    : o.Action == DialogueAction.StoryChoice ? Palette.Hex("#8fc8d8")
                    : Palette.Hex("#c8b680");
                DrawRect(r, hover ? hoverFill : fill);
                DrawRect(r, border, false, hover ? 2f : 1.2f);
                DrawString(font, new Vector2(r.Position.X, r.Position.Y + 23f), $"[{o.Key}]  {o.Label}", HorizontalAlignment.Center, ow, 14, Palette.Hex("#f5edd8"));
            }
        }
    }
}
