using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>
/// Автоматический прогон для скриншотов интерфейса (запускается с --screenshots).
/// В боевых кадрах игрок и враги заморожены и расставлены по сцене, чтобы кадры были воспроизводимыми;
/// отрисовка, HUD, физика снарядов и логика способностей — настоящие.
/// </summary>
public partial class ScreenshotDirector : Node
{
    private const float StageYaw = 1.724f;
    private static readonly Vector3 StageOrigin = new(-13.2f, 0.15f, -18.0f);

    private GameRoot _game;
    private string _dir;

    public void Setup(GameRoot game)
    {
        _game = game;
    }

    public override void _Ready()
    {
        _dir = ProjectSettings.GlobalizePath("res://docs/screenshots");
        DirAccess.MakeDirRecursiveAbsolute(_dir);
        Run();
    }

    private async Task Frames(int count)
    {
        for (int i = 0; i < count; i++)
        {
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        }
    }

    private async Task Wait(float seconds)
    {
        float t = 0f;
        while (t < seconds)
        {
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            t += (float)GetProcessDeltaTime();
        }
    }

    private async Task Shot(string fileName)
    {
        await Frames(1);
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        Image img = GetViewport().GetTexture().GetImage();
        if (img == null)
        {
            GD.PrintErr("ScreenshotDirector: no image for " + fileName);
            return;
        }
        string path = System.IO.Path.Combine(_dir, fileName);
        img.SavePng(path);
        GD.Print("[screenshot] " + path);
    }

    private static IEnumerable<string> Branch(string stat)
    {
        string s = stat.ToLowerInvariant();
        string[] suffixes = { "s0", "sA1", "sA2", "sA3", "mA", "sB1", "sB2", "mB", "sC1", "sC2", "mC", "final" };
        return suffixes.Select(x => s + "_" + x);
    }

    /// <summary>Первые points нод ветки в порядке обхода (s0, sA1, sA2, sA3, ...).</summary>
    private static IEnumerable<string> BranchPartial(string stat, int points)
    {
        return Branch(stat).Take(points);
    }

    private static IEnumerable<string> Inter(int index) => Enumerable.Range(1, 3).Select(i => $"inter_{index}_{i}");

    private void SetBuild(int level, int xp, params string[] nodes)
    {
        _game.Progress.Restore(level, xp);
        _game.Tree.Respec();
        _game.Tree.SetTotalPoints(_game.Progress.TotalPoints);
        foreach (string id in nodes)
        {
            if (!_game.Tree.Allocate(id))
            {
                GD.PrintErr($"ScreenshotDirector: cannot allocate {id} (reason: {_game.Tree.GetBlockReason(id)})");
            }
        }
        _game.RecomputeBuild();
    }

    private static Vector3 StagePos(Vector3 origin, float forward, float right)
    {
        Vector3 f = new Vector3(-Mathf.Sin(StageYaw), 0f, -Mathf.Cos(StageYaw));
        Vector3 r = new Vector3(Mathf.Cos(StageYaw), 0f, -Mathf.Sin(StageYaw));
        Vector3 p = origin + f * forward + r * right;
        p.Y = 0.1f;
        return p;
    }

    private async void Run()
    {
        try
        {
            await Frames(8);

            // 01. Пещера-хаб с меню и открытым финалом Силы.
            string[] strengthBuild = Branch("strength").Concat(BranchPartial("agility", 1)).ToArray();
            SetBuild(15, Progression.TotalXpForLevel(15) + 22, strengthBuild);
            _game.CaveMenu.Note = "Вы вернулись в логово. Свободное очко ждёт в древе.";
            await Frames(8);
            await Shot("01_cave_hub.png");

            // 02. Древо: сборка Силы с финалом (все три средние ноды) и пересечением Сила+Ловкость.
            string[] strBuild = Branch("strength").Concat(BranchPartial("agility", 4)).Concat(Inter(1)).ToArray();
            SetBuild(20, 688, strBuild);
            _game.OpenTree();
            _game.TreeScreen.DebugHover("inter_1_3");
            await Frames(8);
            await Shot("02_tree_strength.png");
            _game.CloseTree();
            await Frames(3);

            // 03. Древо: сборка Интеллекта с финалом и пересечением Инт+Мудр.
            string[] intBuild = Branch("intellect").Concat(BranchPartial("wisdom", 4)).Concat(Inter(4)).ToArray();
            SetBuild(20, 688, intBuild);
            _game.OpenTree();
            _game.TreeScreen.DebugHover("intellect_mB");
            await Frames(8);
            await Shot("03_tree_intellect.png");
            _game.CloseTree();
            await Frames(3);

            // 04. Лес: вид от логова в сторону чащи.
            _game.EnterForest();
            await Frames(4);
            GameRoot.ScreenshotFreezePlayer = true;
            GameRoot.ScreenshotFreezeEnemies = true;
            GameRoot.ScreenshotInvulnerable = true;
            Engine.TimeScale = 0.4;
            PlayerController p = _game.Player;
            _game.Hud.ClearMessages();
            p.DebugTeleport(new Vector3(ForestLayout.SpawnX, 0.15f, ForestLayout.SpawnZ), ForestLayout.SpawnYaw, -0.14f);
            p.DebugSetState(PlayerState.Idle, AttackDirection.Overhead);
            await Frames(6);
            await Shot("04_forest_explore.png");

            // Берём врагов первого лагеря для постановочных боевых кадров.
            List<Enemy> camp1 = _game.Enemies.Where(e => e != null && e.CampId == "lumberjacks").ToList();
            Enemy w1 = camp1[0];
            Enemy w2 = camp1[1];
            Enemy w3 = camp1[2];
            Enemy archer = camp1[3];

            // 05. Подход к лагерю: цель захвачена, работает «Анализ», лучник готовит выстрел.
            Vector3 stage = StageOrigin;
            p.DebugTeleport(stage, StageYaw, -0.17f);
            w1.DebugPlace(StagePos(stage, 4.8f, -0.9f), StageYaw);
            w1.DebugForceChase();
            w2.DebugPlace(StagePos(stage, 6.4f, 1.5f), StageYaw + 0.15f);
            w2.DebugForceChase();
            w3.DebugPlace(StagePos(stage, 8.6f, -1.4f), StageYaw - 0.15f);
            w3.DebugForceChase();
            archer.DebugPlace(StagePos(stage, 9.8f, 1.2f), StageYaw + 0.1f);
            archer.DebugForceWindup(AttackDirection.Thrust, 0.5f, ranged: true);
            p.DebugSetLock(w1);
            p.DebugRefill();
            p.DebugSetState(PlayerState.Idle, AttackDirection.Right);
            p.DebugSnapCameraToLock();
            await Frames(3);
            p.DebugSetState(PlayerState.Idle, AttackDirection.Right);
            await Shot("05_forest_combat.png");

            // 06. Блок: дровосек замахивается сверху, игрок держит блок «Сверху», потенциальное — «Справа».
            w1.DebugPlace(StagePos(stage, 3.9f, 0.3f), StageYaw);
            w1.DebugForceWindup(AttackDirection.Overhead, 0.55f);
            w2.DebugPlace(StagePos(stage, 5.8f, 1.4f), StageYaw + 0.1f);
            w2.DebugForceWindup(AttackDirection.Right, 0.4f);
            w3.DebugPlace(StagePos(stage, 8.0f, -1.3f), StageYaw - 0.15f);
            w3.DebugForceChase();
            archer.DebugPlace(StagePos(stage, 9.8f, 1.2f), StageYaw + 0.1f);
            archer.DebugForceWindup(AttackDirection.Thrust, 0.3f, ranged: true);
            p.DebugSetLock(w1);
            p.DebugRefill();
            p.DebugSetState(PlayerState.Block, AttackDirection.Right, AttackDirection.Overhead, 0.12f);
            p.DebugSnapCameraToLock();
            await Frames(3);
            p.DebugRefill();
            p.DebugSetState(PlayerState.Block, AttackDirection.Right, AttackDirection.Overhead, 0.12f);
            await Shot("06_combat_block.png");

            // 07. Огненный снаряд (Q) в полёте к лучнику.
            archer.DebugPlace(StagePos(stage, 8.6f, 0.35f), StageYaw);
            archer.DebugForceWindup(AttackDirection.Thrust, 0.35f, ranged: true);
            w1.DebugPlace(StagePos(stage, 5.6f, -1.2f), StageYaw);
            w1.DebugForceChase();
            w2.DebugPlace(StagePos(stage, 7.2f, 1.5f), StageYaw);
            w2.DebugForceChase();
            w3.DebugPlace(StagePos(stage, 9.8f, -1.1f), StageYaw);
            w3.DebugForceChase();
            p.DebugSetLock(archer);
            p.DebugRefill();
            p.DebugSetState(PlayerState.Idle, AttackDirection.Thrust);
            p.DebugSnapCameraToLock();
            await Frames(3);
            p.DebugRefill();
            p.DebugSetState(PlayerState.Idle, AttackDirection.Thrust);
            p.TryUseAbility("fire_bolt", true);
            await Frames(2);
            await Shot("07_spell_firebolt.png");

            // 08. Огненная руна (R): взрыв по скоплению врагов.
            w1.DebugPlace(StagePos(stage, 7.0f, -1.1f), StageYaw);
            w1.DebugForceChase();
            w2.DebugPlace(StagePos(stage, 8.0f, 1.3f), StageYaw);
            w2.DebugForceChase();
            w3.DebugPlace(StagePos(stage, 9.4f, -0.9f), StageYaw);
            w3.DebugForceChase();
            archer.DebugPlace(StagePos(stage, 8.2f, 0.5f), StageYaw);
            archer.DebugForceChase();
            p.DebugSetLock(archer);
            p.DebugRefill();
            p.DebugSetState(PlayerState.Idle, AttackDirection.Overhead);
            p.DebugSnapCameraToLock();
            await Frames(3);
            p.DebugRefill();
            p.DebugSetState(PlayerState.Idle, AttackDirection.Overhead);
            p.TryUseAbility("fire_rune", true);
            await Wait(0.64f);
            p.DebugSetState(PlayerState.Idle, AttackDirection.Overhead);
            await Shot("08_fire_rune.png");

            // 09. Карта леса.
            await Frames(6);
            _game.OpenMap();
            await Frames(4);
            await Shot("09_map.png");
            _game.CloseMap();

            await Frames(3);
            GD.Print("ScreenshotDirector: done");
        }
        catch (Exception ex)
        {
            GD.PrintErr("ScreenshotDirector failed: " + ex);
        }
        GetTree().Quit(0);
    }
}
