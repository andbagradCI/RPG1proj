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
    private GameRoot _game;
    private string _dir;
    private CampDef _camp;

    public void Setup(GameRoot game)
    {
        _game = game;
        _camp = ForestLayout.GetCamp("lumberjacks");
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

    private static IEnumerable<string> BranchPartial(string stat, int points) => Branch(stat).Take(points);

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

    /// <summary>Мировая позиция в локальных координатах лагеря дровосеков (X вбок, Y высота, Z к воротам).</summary>
    private Vector3 CampPos(float lx, float ly, float lz)
    {
        return ForestLayout.CampLocalToWorld(_camp, new Vector3(lx, ly, lz));
    }

    private static float FaceYaw(Vector3 from, Vector3 to)
    {
        Vector3 d = to - from;
        return Mathf.Atan2(-d.X, -d.Z);
    }

    private void Place(Enemy e, float lx, float ly, float lz, Vector3 lookAt)
    {
        Vector3 pos = CampPos(lx, ly, lz);
        e.DebugPlace(pos, FaceYaw(pos, lookAt));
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

            // 02. Древо: сборка Силы с финалом и пересечением Сила+Ловкость; наведение на капстоун.
            string[] strBuild = Branch("strength").Concat(BranchPartial("agility", 4)).Concat(Inter(1)).ToArray();
            SetBuild(20, 688, strBuild);
            _game.OpenTree();
            _game.TreeScreen.DebugHover("inter_1_3");
            await Frames(8);
            await Shot("02_tree_strength.png");
            _game.CloseTree();
            await Frames(3);

            // 03. Древо: сборка Интеллекта; наведение на среднюю ноду «Рунная мощь».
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

            // 10. Рельеф: вид с холма на холмистый лес (добавочный кадр к 04).
            float hillY = Terrain.Height(26f, -56f);
            p.DebugTeleport(new Vector3(26f, hillY + 0.15f, -56f), 2.755f, -0.13f);
            p.DebugSetState(PlayerState.Idle, AttackDirection.Right);
            await Frames(8);
            p.DebugSetState(PlayerState.Idle, AttackDirection.Right);
            await Shot("10_hills.png");

            // Враги первого лагеря для постановочных боевых кадров (лагерь-крепость с помостом).
            List<Enemy> camp1 = _game.Enemies.Where(e => e != null && e.CampId == "lumberjacks").ToList();
            Enemy w1 = camp1[0];
            Enemy w2 = camp1[1];
            Enemy w3 = camp1[2];
            Enemy archer = camp1[3];
            Vector3 yardStage = CampPos(0f, 0.15f, 12.4f);
            Vector3 deckNear = CampPos(-2.8f, 2.85f, -2.6f);

            // 05. Двор крепости: цель захвачена, «Анализ», лучник на помосте готовит выстрел, третий враг на пандусе.
            p.DebugTeleport(yardStage, _camp.Yaw, -0.16f);
            Place(w1, -1.2f, 0.1f, 7.2f, yardStage);
            w1.DebugForceChase();
            Place(w2, 2.8f, 0.1f, 6.2f, yardStage);
            w2.DebugForceChase();
            Place(w3, -5.5f, 1.5f, 0.9f, yardStage);
            w3.DebugForceChase();
            Place(archer, 0.6f, 2.75f, -3.4f, yardStage);
            archer.DebugForceWindup(AttackDirection.Thrust, 0.5f, ranged: true);
            p.DebugSetLock(w1);
            p.DebugRefill();
            p.DebugSetState(PlayerState.Idle, AttackDirection.Right);
            p.DebugSnapCameraToLock();
            await Frames(3);
            p.DebugSetState(PlayerState.Idle, AttackDirection.Right);
            await Shot("05_forest_combat.png");

            // 06. Блок: дровосек замахивается сверху, игрок держит блок «Сверху», потенциальное — «Справа».
            Place(w1, -0.4f, 0.1f, 8.5f, yardStage);
            w1.DebugForceWindup(AttackDirection.Overhead, 0.55f);
            Place(w2, 2.4f, 0.1f, 6.8f, yardStage);
            w2.DebugForceWindup(AttackDirection.Right, 0.4f);
            Place(w3, -4.8f, 0.1f, 6.0f, yardStage);
            w3.DebugForceChase();
            Place(archer, 0.6f, 2.75f, -3.4f, yardStage);
            archer.DebugForceWindup(AttackDirection.Thrust, 0.3f, ranged: true);
            p.DebugSetLock(w1);
            p.DebugRefill();
            p.DebugSetState(PlayerState.Block, AttackDirection.Right, AttackDirection.Overhead, 0.12f);
            p.DebugSnapCameraToLock();
            await Frames(3);
            p.DebugRefill();
            p.DebugSetState(PlayerState.Block, AttackDirection.Right, AttackDirection.Overhead, 0.12f);
            await Shot("06_combat_block.png");

            // 07. Огненный снаряд (Q) в полёте к лучнику на помосте.
            Place(archer, 0.4f, 2.75f, -3.2f, yardStage);
            archer.DebugForceWindup(AttackDirection.Thrust, 0.35f, ranged: true);
            Place(w1, -1.8f, 0.1f, 7.2f, yardStage);
            w1.DebugForceChase();
            Place(w2, 2.2f, 0.1f, 6.4f, yardStage);
            w2.DebugForceChase();
            Place(w3, -5.5f, 1.5f, 0.9f, yardStage);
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

            // 08. Огненная руна (R): взрыв по скоплению врагов на помосте (игрок тоже на помосте).
            p.DebugTeleport(deckNear, _camp.Yaw + 0.35f, -0.16f);
            Place(archer, 0.8f, 2.75f, -3.9f, deckNear);
            archer.DebugForceChase();
            Place(w1, -0.9f, 2.75f, -4.6f, deckNear);
            w1.DebugForceChase();
            Place(w2, 2.5f, 2.75f, -4.4f, deckNear);
            w2.DebugForceChase();
            Place(w3, 0.7f, 2.75f, -2.9f, deckNear);
            w3.DebugForceChase();
            p.DebugSetLock(archer);
            p.DebugRefill();
            p.DebugSetState(PlayerState.Idle, AttackDirection.Overhead);
            p.DebugSnapCameraToLock();
            await Frames(3);
            p.DebugRefill();
            p.DebugSetState(PlayerState.Idle, AttackDirection.Overhead);
            p.TryUseAbility("fire_rune", true);
            await Wait(0.6f);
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
