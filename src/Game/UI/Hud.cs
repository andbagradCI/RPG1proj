using System.Collections.Generic;
using System.Globalization;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game.UI;

/// <summary>Игровой HUD: полосы, хотбар, прицел со стрелками направлений, индикаторы врагов и инфо-панель.</summary>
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
        while (_messages.Count > 5) _messages.RemoveAt(0);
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
        DrawString(font, pos + new Vector2(1.2f, 1.2f), text, align, width, size, new Color(0, 0, 0, 0.75f * color.A));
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
        Font font = ThemeDB.FallbackFont;
        if (!_game.IsForestPlaying || _game.Player == null) return;
        Vector2 size = GetViewportRect().Size;
        PlayerController player = _game.Player;
        Camera3D cam = _game.ActiveCamera;

        if (cam != null)
        {
            DrawEnemyWorldIndicators(font, cam, player);
            DrawTargetPanel(font, size, player);
        }
        DrawPlayerBars(font, player);
        DrawCrosshair(font, size, player);
        DrawHotbar(font, size, player);
        DrawMessages(font, size);
        DrawHints(font, size, player);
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
            if (p.Y < 34f || p.Y > view.Y - 122f || p.X < 24f || p.X > view.X - 24f) continue;
            float alpha = dist > 18f ? 0.45f : 1f;

            bool locked = player.LockTarget == e;
            if (locked || e.IsAggro || dist < 11f || e.IsWindingUp)
            {
                string name = string.IsNullOrEmpty(e.Def.ShortName) ? e.Def.Name : e.Def.ShortName;
                Color nameCol = locked ? Palette.Hex("#ffd98a") : (e.IsAggro ? Palette.Hex("#f0eee8") : Palette.Hex("#c5cbd6"));
                nameCol.A = alpha;
                Text(font, new Vector2(p.X - 80, p.Y - 24), name, 12, nameCol, HorizontalAlignment.Center, 160f);
            }

            // Полоса здоровья
            const float barW = 62f;
            float bx = p.X - barW / 2f;
            float by = p.Y - 17f;
            DrawRect(new Rect2(bx - 1, by - 1, barW + 2, 7), new Color(0.03f, 0.04f, 0.06f, 0.85f * alpha));
            float hpK = (float)Mathf.Clamp(e.Health / e.MaxHealth, 0.0, 1.0);
            Color hpCol = e.IsMarked ? Palette.Hex("#d79bff") : (e.IsBurning ? Palette.Hex("#ff8a3d") : Palette.Hex("#d9483f"));
            hpCol.A = alpha;
            DrawRect(new Rect2(bx, by, barW * hpK, 5), hpCol);

            // Статусы под полосой
            string status = "";
            Color statusCol = Palette.Hex("#c9d2e0");
            if (e.IsStaggered) { status = "Оглушён"; statusCol = Palette.Hex("#ffd35a"); }
            else if (e.IsBlocking) { status = "Блок: " + AttackDirectionInfo.RuName(e.BlockDirection); statusCol = Palette.Hex("#7fd6e8"); }
            else if (e.IsSlowed) { status = "Замедлен"; statusCol = Palette.Hex("#8fe0d0"); }
            if (status.Length > 0)
            {
                statusCol.A = alpha;
                Text(font, new Vector2(p.X - 80, p.Y + 22), status, 11, statusCol, HorizontalAlignment.Center, 160f);
            }

            // Телеграф замаха
            if (e.IsWindingUp)
            {
                float prog = e.WindupProgress;
                Vector2 icon = new(p.X + 76, p.Y - 30);
                Color arrowCol = foresight ? Palette.Hex("#ff4d3d") : Palette.Hex("#ffe0a0");
                float a = foresight ? 1f : 0.8f;
                arrowCol.A = a;
                DrawDirArrow(icon, e.WindupDirection, foresight ? 13f : 11f, arrowCol, true);
                if (foresight)
                {
                    DrawArc(icon, 19f, -Mathf.Pi / 2f, -Mathf.Pi / 2f + Mathf.Tau * prog, 28, Palette.Hex("#ffe08a"), 3f, true);
                    DrawArc(icon, 19f, 0, Mathf.Tau, 28, new Color(1, 1, 1, 0.18f), 2f, true);
                }
                else
                {
                    DrawRect(new Rect2(icon.X - 16, icon.Y + 15, 32, 4), new Color(0, 0, 0, 0.6f));
                    DrawRect(new Rect2(icon.X - 16, icon.Y + 15, 32 * prog, 4), arrowCol);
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
        float r = 17f;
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
            Color outline = color;
            outline.A = color.A * 0.9f;
            DrawPolyline(new[] { tip, baseL, notch, baseR, tip }, outline, 1.6f, true);
        }
    }

    // ===== Прицел и стрелки направлений =====

    private void DrawCrosshair(Font font, Vector2 size, PlayerController player)
    {
        Vector2 c = size / 2f;
        AttackDirection active = player.ActiveDirection;
        AttackDirection potential = player.PotentialDirection;
        bool blocking = player.State == PlayerState.Block;
        bool attacking = player.State == PlayerState.Attack || player.State == PlayerState.Flurry;

        const float ring = 46f;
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
                DrawDirArrow(c + offset, dir, 13f, new Color(0.93f, 0.9f, 0.8f, 0.72f), true);
            }
            else
            {
                DrawDirArrow(c + offset, dir, 11f, new Color(1, 1, 1, 0.2f), false);
            }
        }

        // Центральная метка
        DrawArc(c, 7f, 0, Mathf.Tau, 20, new Color(1, 1, 1, 0.55f), 1.8f, true);
        DrawCircle(c, 2.2f, new Color(1, 1, 1, 0.85f));

        // Активное направление в момент замаха/блока
        if (blocking || attacking)
        {
            Color col = blocking ? Palette.Hex("#6fe3d0") : Palette.Hex("#ffb347");
            string label = (blocking ? "БЛОК · " : "АТАКА · ") + AttackDirectionInfo.RuName(active);
            Text(font, new Vector2(c.X - 100, c.Y + 82), label, 13, col, HorizontalAlignment.Center, 200f);
        }
        else
        {
            Text(font, new Vector2(c.X - 100, c.Y + 82), "НАПРАВЛЕНИЕ · " + AttackDirectionInfo.RuName(potential), 12, new Color(0.9f, 0.9f, 0.86f, 0.75f), HorizontalAlignment.Center, 200f);
        }

        if (player.IsRooted)
        {
            Text(font, new Vector2(c.X - 120, c.Y + 120), "В СЕТИ!", 20, Palette.Hex("#d9b8ff"), HorizontalAlignment.Center, 240f);
        }
        else if (player.State == PlayerState.Stagger)
        {
            Text(font, new Vector2(c.X - 120, c.Y + 120), "ОГЛУШЁН", 18, Palette.Hex("#ffd35a"), HorizontalAlignment.Center, 240f);
        }
    }

    // ===== Полосы игрока =====

    private void DrawPlayerBars(Font font, PlayerController player)
    {
        float x = 24f;
        float y = 22f;
        DrawRect(new Rect2(x - 8, y - 8, 318, 108), new Color(0.04f, 0.05f, 0.08f, 0.55f));
        DrawRect(new Rect2(x - 8, y - 8, 318, 108), new Color(0.5f, 0.55f, 0.65f, 0.25f), false, 1f);

        DrawBar(font, x, y, 290f, 18f, (float)(player.Health / player.MaxHealth), Palette.Hex("#d9483f"), Palette.Hex("#7a2620"), $"ЗДОРОВЬЕ  {Mathf.CeilToInt((float)player.Health)} / {(int)player.MaxHealth}");
        DrawBar(font, x, y + 30f, 250f, 12f, (float)(player.Stamina / player.MaxStamina), Palette.Hex("#e0c04a"), Palette.Hex("#6f5f20"), $"ВЫНОСЛИВОСТЬ  {Mathf.CeilToInt((float)player.Stamina)} / {(int)player.MaxStamina}");
        DrawBar(font, x, y + 50f, 250f, 12f, (float)(player.Focus / player.MaxFocus), Palette.Hex("#5aa7e6"), Palette.Hex("#244a6f"), $"ФОКУС  {Mathf.CeilToInt((float)player.Focus)} / {player.MaxFocus:0}");
        DrawBar(font, x, y + 72f, 250f, 7f, 1f, Palette.Hex("#b8944a"), Palette.Hex("#3d3320"), "", 0);
        // Полоса рывка
        float dodgeK = player.DodgeCooldownMax > 0 ? 1f - Mathf.Clamp(player.DodgeCooldownRemaining / player.DodgeCooldownMax, 0f, 1f) : 1f;
        DrawBar(font, x, y + 84f, 250f, 7f, dodgeK, player.DodgeCooldownRemaining <= 0.001f ? Palette.Hex("#8fd88f") : Palette.Hex("#6d8fb5"), Palette.Hex("#263547"), "", 0);
        string dodgeText = player.DodgeCooldownRemaining <= 0.001f ? "Рывок готов" : $"Рывок: {player.DodgeCooldownRemaining:0.0} с";
        Text(font, new Vector2(x + 252, y + 91f), dodgeText, 10, player.DodgeCooldownRemaining <= 0.001f ? Palette.Hex("#9fd89a") : Palette.Hex("#9ab4d0"));
    }

    private void DrawBar(Font font, float x, float y, float w, float h, float k, Color fill, Color back, string label, int labelSize = 11)
    {
        k = Mathf.Clamp(k, 0f, 1f);
        DrawRect(new Rect2(x - 1, y - 1, w + 2, h + 2), new Color(0.02f, 0.02f, 0.03f, 0.85f));
        DrawRect(new Rect2(x, y, w, h), back);
        DrawRect(new Rect2(x, y, w * k, h), fill);
        DrawRect(new Rect2(x, y, w * k, h * 0.42f), new Color(1, 1, 1, 0.12f));
        if (!string.IsNullOrEmpty(label) && labelSize > 0)
        {
            Vector2 tp = new(x + 6, y + h - 4);
            DrawString(font, tp + new Vector2(1, 1), label, HorizontalAlignment.Left, -1, labelSize, new Color(0, 0, 0, 0.8f));
            DrawString(font, tp, label, HorizontalAlignment.Left, -1, labelSize, Palette.Hex("#f5f0e4"));
        }
    }

    // ===== Уровень и хотбар =====

    private void DrawHotbar(Font font, Vector2 size, PlayerController player)
    {
        PlayerProgress progress = _game.Progress;
        // Уровень и опыт сверху по центру
        float cx = size.X / 2f;
        float xpWidth = 280f;
        int xpInto = progress.XpIntoLevel;
        int xpNext = progress.IsMaxLevel ? 0 : progress.XpForNext;
        float k = progress.IsMaxLevel ? 1f : (xpNext > 0 ? Mathf.Clamp((float)xpInto / xpNext, 0f, 1f) : 0f);
        DrawString(font, new Vector2(cx - xpWidth / 2f, 30), $"УРОВЕНЬ {progress.Level}", HorizontalAlignment.Left, -1, 14, Palette.Hex("#f0e6c8"));
        string xpText = progress.IsMaxLevel ? "МАКСИМУМ" : $"{xpInto} / {xpNext} XP";
        DrawString(font, new Vector2(cx - xpWidth / 2f, 30), xpText, HorizontalAlignment.Right, xpWidth, 12, Palette.Hex("#cfd6e2"));
        DrawRect(new Rect2(cx - xpWidth / 2f - 1, 37, xpWidth + 2, 8), new Color(0.02f, 0.02f, 0.03f, 0.8f));
        DrawRect(new Rect2(cx - xpWidth / 2f, 38, xpWidth, 6), Palette.Hex("#3d3320"));
        DrawRect(new Rect2(cx - xpWidth / 2f, 38, xpWidth * k, 6), Palette.Hex("#d9b655"));
        int unspent = _game.Tree.Available;
        if (unspent > 0)
        {
            string pt = $"Не распределено очков: {unspent}  (прокачка — в пещере)";
            DrawString(font, new Vector2(cx - 200 + 1.2f, 63.2f), pt, HorizontalAlignment.Center, 400, 12, new Color(0, 0, 0, 0.8f));
            DrawString(font, new Vector2(cx - 200, 62), pt, HorizontalAlignment.Center, 400, 12, Palette.Hex("#ffd98a"));
        }

        // Слоты способностей
        string finalId = player.GetFinalAbilityId();
        (string key, AbilityDef def, bool unlocked)[] slots =
        {
            ("Q", AbilityDefs.FireBolt, player.IsAbilityUnlocked("fire_bolt")),
            ("E", AbilityDefs.SpiritBolt, player.IsAbilityUnlocked("spirit_bolt")),
            ("R", finalId != null ? AbilityDefs.Get(finalId) : null, finalId != null),
        };
        float slotW = 124f;
        float slotH = 56f;
        float gap = 10f;
        float totalW = slotW * 3 + gap * 2;
        float sx = cx - totalW / 2f;
        float sy = size.Y - 86f;
        for (int i = 0; i < slots.Length; i++)
        {
            float x = sx + i * (slotW + gap);
            bool unlocked = slots[i].unlocked;
            AbilityDef def = slots[i].def;
            Color border = unlocked ? Palette.Hex("#c8b680") : Palette.Hex("#3c4352");
            DrawRect(new Rect2(x, sy, slotW, slotH), new Color(0.05f, 0.06f, 0.085f, 0.82f));
            DrawRect(new Rect2(x, sy, slotW, slotH), border, false, 1.5f);
            DrawRect(new Rect2(x + 6, sy + 6, 22, 22), unlocked ? Palette.Hex("#3a3424") : Palette.Hex("#1a1e27"));
            DrawRect(new Rect2(x + 6, sy + 6, 22, 22), unlocked ? Palette.Hex("#e9dfc8") : Palette.Hex("#5a6373"), false, 1.2f);
            DrawString(font, new Vector2(x + 6, sy + 22), slots[i].key, HorizontalAlignment.Center, 22, 14, unlocked ? Palette.Hex("#ffe6a8") : Palette.Hex("#5a6373"));

            if (unlocked && def != null)
            {
                float cd = player.GetCooldown(def.Id);
                float cdMax = player.GetCooldownMax(def.Id);
                DrawWrappedSmall(font, def.Name, x + 33, sy + 20, slotW - 38, 11, Palette.Hex("#f0ead9"), 13f, 2);
                DrawString(font, new Vector2(x + 8, sy + slotH - 8), $"{def.FocusCost:0} Ф", HorizontalAlignment.Left, -1, 10, Palette.Hex("#7fb6ff"));
                if (cd > 0.01f)
                {
                    float kc = cdMax > 0 ? cd / cdMax : 0f;
                    DrawRect(new Rect2(x, sy, slotW, slotH), new Color(0.02f, 0.03f, 0.05f, 0.62f * kc + 0.15f));
                    DrawString(font, new Vector2(x, sy + 35), $"{cd:0.0}", HorizontalAlignment.Center, slotW, 20, Palette.Hex("#ffffff"));
                }
            }
            else
            {
                DrawString(font, new Vector2(x + 33, sy + 24), "не открыто", HorizontalAlignment.Left, -1, 11, Palette.Hex("#5f6a7c"));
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

    // ===== Сообщения и подсказки =====

    private void DrawMessages(Font font, Vector2 size)
    {
        float cx = size.X / 2f;
        float y = size.Y * 0.28f;
        for (int i = _messages.Count - 1; i >= 0; i--)
        {
            Toast t = _messages[i];
            float alpha = Mathf.Clamp(t.Time / 0.35f, 0f, 1f) * Mathf.Clamp((t.MaxTime - t.Time) / 0.12f + 0.3f, 0f, 1f);
            Color col = t.Color;
            col.A = Mathf.Clamp(alpha, 0f, 1f);
            int fontSize = t.Text.Length > 26 ? 18 : 22;
            Text(font, new Vector2(cx - 350, y), t.Text, fontSize, col, HorizontalAlignment.Center, 700f);
            y += 30f;
        }
    }

    private void DrawHints(Font font, Vector2 size, PlayerController player)
    {
        DrawString(font, new Vector2(24, size.Y - 20), "ЛКМ — атака · ПКМ — блок · Пробел — рывок · Tab — цель · Q / E / R — способности", HorizontalAlignment.Left, -1, 10, new Color(0.85f, 0.88f, 0.93f, 0.72f));
        DrawString(font, new Vector2(24, size.Y - 36), "WASD — движение · мышь — камера и направление · Esc — в пещеру", HorizontalAlignment.Left, -1, 10, new Color(0.85f, 0.88f, 0.93f, 0.55f));

        float exitDist = new Vector2(player.GlobalPosition.X - ForestLayout.ExitX, player.GlobalPosition.Z - ForestLayout.ExitZ).Length();
        if (exitDist <= ForestLayout.ExitInteractRadius + 1.5f)
        {
            Text(font, new Vector2(size.X / 2f - 220, size.Y - 150), "F — вернуться в пещеру", 18, Palette.Hex("#8fe0c8"), HorizontalAlignment.Center, 440f);
        }

        // Мини-справка по активному статусу
        string state = "";
        Color stateCol = Palette.Hex("#cfd6e2");
        if (player.IsRooted) { state = "Опутан сетью"; stateCol = Palette.Hex("#d9b8ff"); }
        else if (player.IsSlowed) { state = "Замедление"; stateCol = Palette.Hex("#8fe0d0"); }
        else if (player.InCombat) { state = "В бою"; stateCol = Palette.Hex("#ff9a7a"); }
        else { state = "Вне боя"; stateCol = Palette.Hex("#9fd89a"); }
        DrawString(font, new Vector2(24, 152), state, HorizontalAlignment.Left, -1, 12, stateCol);
    }

    // ===== Инфо-панель цели (Интеллект) =====

    private void DrawTargetPanel(Font font, Vector2 size, PlayerController player)
    {
        Enemy target = player.LockTarget;
        if (target == null || !target.IsAlive) return;
        Modifiers mods = player.Derived.Mods;
        if (!mods.UnlockAnalysis) return;

        float w = 320f;
        float x = size.X - w - 22f;
        float y = 96f;
        float h = mods.FullAnalysis ? 196f : 172f;
        DrawRect(new Rect2(x, y, w, h), new Color(0.045f, 0.055f, 0.08f, 0.9f));
        DrawRect(new Rect2(x, y, w, h), new Color(0.5f, 0.56f, 0.68f, 0.6f), false, 1.5f);
        DrawString(font, new Vector2(x + 14, y + 26), target.Def.Name, HorizontalAlignment.Left, -1, 17, Palette.Hex("#ffe6a8"));
        DrawString(font, new Vector2(x + 14, y + 42), "Цель захвачена", HorizontalAlignment.Left, -1, 10, Palette.Hex("#8d97aa"));

        // HP
        float bx = x + 14, bw = w - 28;
        DrawString(font, new Vector2(bx, y + 62), "Здоровье", HorizontalAlignment.Left, -1, 11, Palette.Hex("#c5cbd6"));
        DrawRect(new Rect2(bx, y + 67, bw, 9), Palette.Hex("#4a1f1c"));
        DrawRect(new Rect2(bx, y + 67, bw * (float)Mathf.Clamp(target.Health / target.MaxHealth, 0.0, 1.0), 9), Palette.Hex("#d9483f"));
        DrawString(font, new Vector2(bx, y + 90), $"{Mathf.CeilToInt((float)target.Health)} / {(int)target.MaxHealth}", HorizontalAlignment.Right, bw, 11, Palette.Hex("#f0f2f6"));

        // Выносливость (только с «Шаманским зрением»)
        float nextY = y + 106;
        if (mods.FullAnalysis)
        {
            DrawString(font, new Vector2(bx, nextY), "Выносливость (блок)", HorizontalAlignment.Left, -1, 11, Palette.Hex("#c5cbd6"));
            DrawRect(new Rect2(bx, nextY + 5, bw, 7), Palette.Hex("#4a4220"));
            DrawRect(new Rect2(bx, nextY + 5, bw * (float)Mathf.Clamp(target.Stamina / target.MaxStamina, 0.0, 1.0), 7), Palette.Hex("#e0c04a"));
            DrawString(font, new Vector2(bx, nextY + 26), $"Действие: {target.CurrentActionRu}", HorizontalAlignment.Left, -1, 11, Palette.Hex("#9fd89a"));
            nextY += 36;
        }
        else
        {
            DrawString(font, new Vector2(bx, nextY), $"Действие: {target.CurrentActionRu}", HorizontalAlignment.Left, -1, 11, Palette.Hex("#9fd89a"));
            nextY += 18;
        }

        string res = target.Def.MagicResist > 0 ? $"Сопротивление магии: {target.Def.MagicResist * 100:0}%" : "Сопротивление магии: нет";
        DrawString(font, new Vector2(bx, nextY + 2), res, HorizontalAlignment.Left, -1, 11, Palette.Hex("#7fb6ff"));
        DrawWrappedSmall(font, target.Def.TacticHint, bx, nextY + 19, bw, 11, Palette.Hex("#cfd6e2"), 14f, 2);
    }
}
