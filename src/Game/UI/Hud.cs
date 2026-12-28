using System.Collections.Generic;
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
        DrawCrosshair(size, player);
        DrawHotbar(font, size, player);
        DrawMessages(font, size);
        DrawContextHint(font, size, player);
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
            if (locked)
            {
                string name = string.IsNullOrEmpty(e.Def.ShortName) ? e.Def.Name : e.Def.ShortName;
                Text(font, new Vector2(p.X - 70, p.Y - 24), name, 11, Palette.Hex("#ffd98a"), HorizontalAlignment.Center, 140f);
            }

            // Здоровье.
            const float barW = 54f;
            float bx = p.X - barW / 2f;
            float by = p.Y - 17f;
            DrawRect(new Rect2(bx - 1, by - 1, barW + 2, 6), new Color(0.03f, 0.04f, 0.06f, 0.8f * alpha));
            float hpK = (float)Mathf.Clamp(e.Health / e.MaxHealth, 0.0, 1.0);
            Color hpCol = e.IsMarked ? Palette.Hex("#d79bff") : (e.IsBurning ? Palette.Hex("#ff8a3d") : Palette.Hex("#d9483f"));
            hpCol.A = alpha;
            DrawRect(new Rect2(bx, by, barW * hpK, 4), hpCol);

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
        float exitDist = new Vector2(player.GlobalPosition.X - ForestLayout.ExitX, player.GlobalPosition.Z - ForestLayout.ExitZ).Length();
        if (exitDist <= ForestLayout.ExitInteractRadius + 1.5f)
        {
            Text(font, new Vector2(size.X / 2f - 200, size.Y - 110), "F — вернуться в пещеру", 15, Palette.Hex("#8fe0c8"), HorizontalAlignment.Center, 400f);
        }
    }

    // ===== Инфо-панель цели (Интеллект) =====

    private void DrawTargetPanel(Font font, Vector2 size, PlayerController player)
    {
        Enemy target = player.LockTarget;
        if (target == null || !target.IsAlive) return;
        Modifiers mods = player.Derived.Mods;
        if (!mods.UnlockAnalysis) return;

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
}
