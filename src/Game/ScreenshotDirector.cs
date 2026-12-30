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
/// отрисовка, HUD, физика снарядов и логика способностей — настоящие. Мир Nemesis детерминирован (FixedSeed).
/// </summary>
public partial class ScreenshotDirector : Node
{
    private GameRoot _game;
    private string _dir;
    private CampDef _camp;
    private NemesisEventState _battle;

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

    private static IEnumerable<string> Wings(string stat)
    {
        string s = stat.ToLowerInvariant();
        return new[] { "wL1", "wL2", "wL3", "wLm1", "wL4", "wLm2", "wR1", "wR2", "wR3", "wRm1", "wR4", "wRm2", "grand" }
            .Select(x => s + "_" + x);
    }

    private static IEnumerable<string> BranchGrand(string stat) => Branch(stat).Concat(Wings(stat));

    private static IEnumerable<string> Inter(int index) => Enumerable.Range(1, 3).Select(i => $"inter_{index}_{i}");

    private static IEnumerable<string> InterFull(int index) => Enumerable.Range(1, 6).Select(i => $"inter_{index}_{i}");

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

    /// <summary>Подготовка детерминированного мира Nemesis для наглядных кадров: дни, события, «прожитый» капитан.</summary>
    private void PrepareNemesisShowcase()
    {
        NemesisWorld world = _game.Nemesis;
        // Идём вперёд по дням, пока не появится активная битва события (распря/схватка за лагерь/вызов держателю).
        for (int guard = 0; guard < 14 && !world.GetActiveEvents().Any(e => world.IsBattleEvent(e.Type) && e.Participants.Count >= 2); guard++)
        {
            world.AdvanceDay();
        }
        _battle = world.GetActiveEvents().FirstOrDefault(e => world.IsBattleEvent(e.Type) && e.Participants.Count >= 2);
        if (_battle != null) _battle.Discovered = true;
        // Известный капитан в тени с историей поражения, шрамом и адаптациями.
        CaptainState shadow = world.Captains.Values.FirstOrDefault(c => c.IsAlive && c.IsShadow && (_battle == null || !_battle.Participants.Contains(c.Id)));
        if (shadow != null)
        {
            shadow.Known = true;
            shadow.Rank = 2;
            shadow.ScarLevel = 1;
            shadow.DefeatsSurvived = 1;
            shadow.Epithet = "Пепельный";
            shadow.Adaptations = new List<AdaptationType> { AdaptationType.FireWard, AdaptationType.BonePlates };
            shadow.Traits = new List<TraitType> { TraitType.Vengeful, TraitType.ColdBlooded };
            shadow.Memory.Add(new MemoryEntry { Type = "defeated_by_player", Day = 2, Detail = "FireWard:fire_bolt,fire_rune,melee" });
            shadow.Memory.Add(new MemoryEntry { Type = "troll_retreated", Day = 3 });
        }
        // Держатель лагеря дровосеков — «прожитый» ветеран для кадра боя и панели «Анализ».
        CaptainState holder = world.HolderOf("lumberjacks");
        if (holder != null)
        {
            holder.Rank = 2;
            holder.ScarLevel = 1;
            holder.Epithet = "Пепельный";
            holder.Traits = new List<TraitType> { TraitType.Vengeful, TraitType.Proud };
            holder.Adaptations = new List<AdaptationType> { AdaptationType.FireWard, AdaptationType.BonePlates, AdaptationType.LastStand };
            holder.Memory.Add(new MemoryEntry { Type = "defeated_by_player", Day = 1, Detail = "FireWard:fire_bolt,fire_rune,melee" });
            holder.Memory.Add(new MemoryEntry { Type = "defeated_player", Day = 2 });
        }
        // Ещё одна новость для панели «Что нового в лесу».
        world.LastNews.Add("Слухи: у «Сухого оврага» кто-то проводит обряд.");

        // Ресурсы, гардероб и надетый сет для показа кузни и разноцветной экипировки на тролле.
        NemesisRegionDef region = _game.CurrentRegion;
        _game.Wallet.Clear();
        _game.Equipment.Clear();
        foreach (ResourceDef res in region.CampResources) _game.Wallet.Add(res.Id, 60);
        foreach (RareResourceDef rareRes in region.RareResources) _game.Wallet.Add(rareRes.Id, 6);
        (EquipmentSlot slot, CaptainArchetype arch)[] prep =
        {
            (EquipmentSlot.Weapon, CaptainArchetype.Knight), (EquipmentSlot.Weapon, CaptainArchetype.Ranger), (EquipmentSlot.Weapon, CaptainArchetype.Mage),
            (EquipmentSlot.Helmet, CaptainArchetype.Duelist), (EquipmentSlot.Helmet, CaptainArchetype.Mage),
            (EquipmentSlot.Chest, CaptainArchetype.Mage), (EquipmentSlot.Chest, CaptainArchetype.Knight), (EquipmentSlot.Chest, CaptainArchetype.Ranger),
            (EquipmentSlot.Bracers, CaptainArchetype.Ranger), (EquipmentSlot.Bracers, CaptainArchetype.Duelist),
            (EquipmentSlot.Greaves, CaptainArchetype.Priest), (EquipmentSlot.Greaves, CaptainArchetype.Knight),
            (EquipmentSlot.Cloak, CaptainArchetype.Mage), (EquipmentSlot.Cloak, CaptainArchetype.Duelist), (EquipmentSlot.Cloak, CaptainArchetype.Priest),
        };
        foreach (var (slot, arch) in prep) _game.TryCraftItem(slot, arch);
        _game.TryEquipItem(EquipmentSlot.Weapon, CaptainArchetype.Duelist);
        _game.TryEquipItem(EquipmentSlot.Helmet, CaptainArchetype.Duelist);
        _game.TryEquipItem(EquipmentSlot.Chest, CaptainArchetype.Knight);
        _game.TryEquipItem(EquipmentSlot.Bracers, CaptainArchetype.Ranger);
        _game.TryEquipItem(EquipmentSlot.Greaves, CaptainArchetype.Priest);
        _game.TryEquipItem(EquipmentSlot.Cloak, CaptainArchetype.Mage);
    }

    private async void Run()
    {
        try
        {
            await Frames(8);
            PrepareNemesisShowcase();

            // 01. Пещера-хаб: меню, новости леса, сводка Nemesis, открытый финал Силы.
            string[] strengthBuild = Branch("strength").Concat(BranchPartial("agility", 1)).ToArray();
            SetBuild(15, Progression.TotalXpForLevel(15) + 22, strengthBuild);
            _game.CaveMenu.Note = "Вы вернулись в логово. Свободное очко ждёт в древе.";
            await Frames(8);
            await Shot("01_cave_hub.png");

            // 30. Катсцена-пролог в пещере (предпросмотр на 1.6 с): плашки, титры, субтитр.
            _game.DebugStartCutscenePreview(CutsceneDefs.PrologueId, 1.6f);
            await Frames(4);
            await Shot("30_cutscene_prologue.png");
            _game.DebugStopCutscenePreview();
            await Frames(2);

            // 02. Древо (187 нод): полная ветка Силы с крыльями и великим финалом + расширенное пересечение Сила+Ловкость.
            string[] strBuild = BranchGrand("strength").Concat(BranchPartial("agility", 4)).Concat(InterFull(1)).ToArray();
            SetBuild(40, Progression.TotalXpForLevel(40), strBuild);
            _game.OpenTree();
            _game.TreeScreen.DebugHover("strength_grand");
            await Frames(8);
            await Shot("02_tree_strength.png");
            _game.CloseTree();
            await Frames(3);

            // 03. Древо: полная ветка Интеллекта (великий финал «Пекло») и пересечение Интеллект+Мудрость.
            string[] intBuild = BranchGrand("intellect").Concat(BranchPartial("wisdom", 4)).Concat(InterFull(4)).ToArray();
            SetBuild(40, Progression.TotalXpForLevel(40), intBuild);
            _game.OpenTree();
            _game.TreeScreen.DebugHover("intellect_wLm2");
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

            // 28. Катсцена первого выхода в лес (предпросмотр на 1.7 с): кинокамера, плашки, титул «Лес людей».
            _game.DebugStartCutscenePreview(CutsceneDefs.RegionIntro("forest").Id, 1.7f);
            await Frames(4);
            await Shot("28_cutscene_forest.png");
            _game.DebugStopCutscenePreview();
            await Frames(2);

            // 10. Рельеф: вид с холма на холмистый лес (добавочный кадр к 04).
            float hillY = Terrain.Height(26f, -56f);
            p.DebugTeleport(new Vector3(26f, hillY + 0.15f, -56f), 2.755f, -0.13f);
            p.DebugSetState(PlayerState.Idle, AttackDirection.Right);
            await Frames(8);
            p.DebugSetState(PlayerState.Idle, AttackDirection.Right);
            await Shot("10_hills.png");

            // Враги первого лагеря для постановочных боевых кадров (лагерь-крепость с помостом).
            List<Enemy> camp1 = _game.Enemies.Where(e => e != null && e.CampId == "lumberjacks" && !e.IsCaptain && !e.IsBodyguard).ToList();
            Enemy w1 = camp1[0];
            Enemy w2 = camp1[1];
            Enemy w3 = camp1[2];
            Enemy archer = camp1.FirstOrDefault(e => e.Def.Id == "archer") ?? camp1[3];
            Vector3 yardStage = CampPos(0f, 0.15f, 12.4f);
            Vector3 deckNear = CampPos(-2.8f, 2.85f, -2.6f);

            // Капитан лагеря и его свита — для кадра 11. На время кадров 05–08 уводим их в сторону, чтобы не мешали постановке.
            Enemy capEnemy = _game.Enemies.FirstOrDefault(e => e != null && e.IsCaptain && e.Captain.IsHolder && e.Captain.CampId == "lumberjacks");
            List<Enemy> capGuard = _game.Enemies.Where(e => e != null && e.IsBodyguard && e.Leader == capEnemy).ToList();
            if (capEnemy != null) capEnemy.DebugPlace(CampPos(40f, 0.1f, 40f), 0f);
            foreach (Enemy g in capGuard) g.DebugPlace(CampPos(42f + capGuard.IndexOf(g), 0.1f, 42f), 0f);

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

            // 11. Бой с капитаном: «Пепельный» ранг Старший, телохранители, расширенный «Анализ» с адаптациями.
            if (capEnemy != null)
            {
                Vector3 capStage = CampPos(0f, 0.15f, 12.4f);
                p.DebugTeleport(capStage, _camp.Yaw, -0.14f);
                Vector3 capPos = CampPos(0.5f, 0.1f, 8.4f);
                capEnemy.DebugPlace(capPos, FaceYaw(capPos, capStage));
                capEnemy.DebugForceChase();
                capEnemy.DebugForceWindup(AttackDirection.Overhead, 0.55f);
                for (int g = 0; g < capGuard.Count && g < 2; g++)
                {
                    Vector3 gp = CampPos(g == 0 ? 2.7f : -2.2f, 0.1f, g == 0 ? 9.2f : 9.8f);
                    capGuard[g].DebugPlace(gp, FaceYaw(gp, capStage));
                    capGuard[g].DebugForceChase();
                }
                // Остальных врагов убираем из кадра.
                Place(w1, 30f, 0.25f, 30f, capStage);
                Place(w2, 32f, 0.25f, 30f, capStage);
                Place(w3, 34f, 0.25f, 30f, capStage);
                Place(archer, 36f, 0.25f, 30f, capStage);
                p.DebugSetLock(capEnemy);
                GameRoot.ScreenshotInvulnerable = true;
                _game.Hud.ClearMessages();
                p.DebugRefill();
                p.DebugSetDamage(p.MaxHealth * 0.58, p.MaxStamina, p.MaxFocus);
                p.DebugSetState(PlayerState.Idle, AttackDirection.Overhead);
                p.DebugSnapCameraToLock();
                await Frames(3);
                p.DebugSetDamage(p.MaxHealth * 0.58, p.MaxStamina, p.MaxFocus);
                p.DebugSetState(PlayerState.Idle, AttackDirection.Overhead);
                await Shot("11_captain_fight.png");
                p.DebugRefill();
                p.DebugSetLock(null);

                // 12. Диалог с выжившим капитаном (тролль немой: ответы-действия и внутренний монолог).
                p.DebugTeleport(capStage, _camp.Yaw, -0.14f);
                capEnemy.DebugPlace(capPos, FaceYaw(capPos, capStage));
                _game.Hud.ClearMessages();
                DialogueScene scene = NemesisDialogue.FirstMeeting(capEnemy.Captain, rematch: true, atCamp: true);
                _game.OpenDialogue(scene, null);
                await Frames(4);
                await Shot("12_dialogue.png");
                _game.CloseDialogue();
                await Frames(2);
                _game.Hud.ClearMessages();
            }

            // 14. Активная битва события: две группы капитанов сошлись в бою на удалённом урочище/у лагеря.
            if (_battle != null && _game.Nemesis.TryEventPoint(_battle, out float bx, out float bz))
            {
                Vector3 center = new Vector3(bx, 0f, bz);
                Vector3 toward = new Vector3(-bx, 0f, -bz);
                if (toward.LengthSquared() < 0.01f) toward = new Vector3(0, 0, -1);
                Vector3 viewPos = center + toward.Normalized() * 7.6f;
                viewPos.Y = Terrain.Height(viewPos.X, viewPos.Z) + 0.25f;
                float faceYaw = Mathf.Atan2(-(center.X - viewPos.X), -(center.Z - viewPos.Z));
                p.DebugTeleport(viewPos, faceYaw, -0.1f);
                p.DebugRefill();
                p.DebugSetLock(null);
                p.DebugSetState(PlayerState.Idle, AttackDirection.Overhead);
                _game.ActivateEventBattle(_battle.Id);
                _game.Hud.ClearMessages();
                GameRoot.ScreenshotFreezeEnemies = false;
                Engine.TimeScale = 0.5;
                await Wait(2.7f);
                if (_game.IsDialogueOpen) _game.CloseDialogue();
                p.DebugSetState(PlayerState.Idle, AttackDirection.Overhead);
                await Shot("14_event_battle.png");
                GameRoot.ScreenshotFreezeEnemies = true;
                Engine.TimeScale = 0.4;
            }

            // 09. Карта леса: метки капитанов и событий; наводим курсор на метку держателя, чтобы показать подсказку.
            await Frames(6);
            _game.OpenMap();
            await Frames(4);
            // Метка держателя «Лагеря дровосеков»: мир (-48,-26) → карта (486, 243) + смещение метки (6,-17).
            Input.WarpMouse(new Vector2(492f, 226f));
            await Frames(4);
            await Shot("09_map.png");
            _game.CloseMap();

            // 15. Кузня в пещере: слот «Шлем», выбран несозданный вариант (Стальной шлем), виден гардероб и ресурсы.
            await Frames(3);
            _game.EnterCave("Тролль вернулся в логово.");
            await Frames(4);
            _game.OpenCraft();
            _game.CraftScreen.DebugSelect(EquipmentSlot.Helmet, CaptainArchetype.Knight);
            await Frames(6);
            Input.WarpMouse(new Vector2(1050f, 520f));
            await Frames(4);
            await Shot("15_craft.png");
            _game.CloseCraft();
            await Frames(3);

            // 13. Журнал капитанов в пещере: модели известных капитанов и тени неизвестных.
            _game.OpenJournal();
            _game.JournalScreen.DebugShowAll(true);
            _game.JournalScreen.DebugScrollRows(2);
            await Wait(2.6f);
            Input.WarpMouse(new Vector2(300f, 200f));
            await Frames(6);
            await Shot("13_journal.png");
            _game.CloseJournal();
            await Frames(3);

            // ===== M6: новые регионы, цитадель полководца и вторичные точки =====
            GameRoot.ScreenshotInvulnerable = true;
            GameRoot.ScreenshotFreezePlayer = true;
            GameRoot.ScreenshotFreezeEnemies = true;
            Engine.TimeScale = 0.4;
            // Для обзорных кадров M6/M7 снимаем сюжетные печати регионов (уровень 40 уже достаточен).
            _game.DebugUnlockAllRegions();

            // 16. Цитадель лесного воеводы и сам полководец.
            _game.EnterCave("Тролль вернулся в логово.");
            await Frames(4);
            _game.EnterRegion("forest");
            await Frames(10);
            {
                RegionLayoutBase layout = RegionLayouts.Get("forest");
                PlayerController p2 = _game.Player;
                CampDef citadel = layout.GetCamp("forest_citadel");
                Vector3 look = layout.CampLocalToWorld(citadel, new Vector3(0f, 1.9f, -13f));
                Vector3 pos = layout.CampLocalToWorld(citadel, new Vector3(0f, 0.2f, 7.5f));
                pos.Y = layout.Height(pos.X, pos.Z) + 0.15f;
                p2.DebugTeleport(pos, FaceYaw(pos, look), -0.14f);
                p2.DebugSetState(PlayerState.Idle, AttackDirection.Overhead);
                Enemy warlord = _game.Enemies.FirstOrDefault(e => e != null && e.IsWarlord);
                _game.Hud.ClearMessages();
                await Frames(8);
                await Shot("16_citadel_forest.png");

                // 27. Штурм цитадели: «шов» запечатан, полководец, капитаны лагерей и разношёрстная орда, крупный HP-бар наверху.
                _game.ToggleAssaultPlan();
                _game.StartCitadelAssault();
                Vector3 sLook = layout.CampLocalToWorld(citadel, new Vector3(0f, 2.2f, -12.5f));
                Vector3 sPos = layout.CampLocalToWorld(citadel, new Vector3(0f, 0.2f, 10.2f));
                sPos.Y = layout.Height(sPos.X, sPos.Z) + 0.15f;
                p2.DebugTeleport(sPos, FaceYaw(sPos, sLook), -0.13f);
                p2.DebugSetState(PlayerState.Idle, AttackDirection.Overhead);
                if (warlord != null && IsInstanceValid(warlord) && warlord.IsAlive)
                {
                    p2.DebugSetLock(warlord);
                    p2.DebugSnapCameraToLock();
                }
                _game.Hud.ClearMessages();
                await Frames(8);
                await Shot("27_warlord_assault.png");
                // 29. Катсцена штурма (предпросмотр на 6.2 с): крупный план полководца и его реплика.
                _game.DebugStartCutscenePreview(CutsceneDefs.Assault("forest").Id, 6.2f);
                await Frames(4);
                await Shot("29_cutscene_assault.png");
                _game.DebugStopCutscenePreview();
                await Frames(2);
                p2.DebugSetLock(null);
                await Frames(2);
            }

            // 17-20. Болото, нагорье, тоннели и алтарь болот.
            (string id, string file, string campId, string extra)[] regionShots =
            {
                ("swamp", "17_swamp.png", "swamp_crossing", "altar"),
                ("highlands", "18_highlands.png", "high_pass", ""),
                ("underground", "19_tunnels.png", "under_bridge", ""),
            };
            foreach (var (rid, file, campId, extra) in regionShots)
            {
                _game.EnterCave("Тролль вернулся в логово.");
                await Frames(3);
                _game.TravelFromCave(rid);
                _game.EnterRegion(rid);
                await Frames(10);
                RegionLayoutBase layout = RegionLayouts.Get(rid);
                PlayerController p2 = _game.Player;
                CampDef camp = layout.GetCamp(campId);
                Vector3 look = layout.CampLocalToWorld(camp, new Vector3(0f, 1.8f, 0f));
                Vector3 pos = layout.CampLocalToWorld(camp, new Vector3(0f, 0.15f, 24f));
                pos.Y = layout.Height(pos.X, pos.Z) + 0.15f;
                p2.DebugTeleport(pos, FaceYaw(pos, look), -0.14f);
                p2.DebugSetState(PlayerState.Idle, AttackDirection.Overhead);
                p2.DebugRefill();
                _game.Hud.ClearMessages();
                await Frames(8);
                await Shot(file);

                if (extra == "altar")
                {
                    SecondaryPointDef altar = layout.SecondaryPoints.FirstOrDefault(s => s.Kind == SecondaryKind.Altar);
                    if (altar != null)
                    {
                        Vector3 aLook = new(altar.X, layout.Height(altar.X, altar.Z) + 1.2f, altar.Z);
                        Vector3 aPos = new(altar.X, 0f, altar.Z + 8.5f);
                        aPos.Y = layout.Height(aPos.X, aPos.Z) + 0.15f;
                        p2.DebugTeleport(aPos, FaceYaw(aPos, aLook), -0.14f);
                        p2.DebugSetState(PlayerState.Idle, AttackDirection.Overhead);
                        _game.Hud.ClearMessages();
                        await Frames(8);
                        await Shot("20_swamp_altar.png");
                    }
                }
            }

            // 21-23. Карты новых регионов (карта леса — 09_map.png).
            (string id, string file)[] mapShots =
            {
                ("swamp", "21_map_swamp.png"),
                ("highlands", "22_map_highlands.png"),
                ("underground", "23_map_tunnels.png"),
            };
            foreach (var (rid, file) in mapShots)
            {
                _game.EnterCave("Тролль вернулся в логово.");
                await Frames(3);
                _game.TravelFromCave(rid);
                _game.EnterRegion(rid);
                await Frames(8);
                _game.OpenMap();
                await Frames(6);
                Input.WarpMouse(new Vector2(1095f, 90f));
                await Frames(3);
                await Shot(file);
                _game.CloseMap();
                await Frames(2);
            }

            // ===== M7: сюжет — сцена выбора, летопись похода и маркер цели на карте =====
            GameRoot.ScreenshotInvulnerable = true;
            GameRoot.ScreenshotFreezePlayer = true;
            GameRoot.ScreenshotFreezeEnemies = true;
            Engine.TimeScale = 0.4;

            // 25. Летопись похода в пещере: глава, хроника, линии регионов и выборы (после лесной главы, в начале болотной).
            _game.EnterCave("Тролль вернулся в логово.");
            await Frames(4);
            _game.Progress.Restore(24, Progression.TotalXpForLevel(24));
            _game.RecomputeBuild();
            _game.DebugSetStory(BuildStoryShowcase());
            _game.DebugUnlockAllRegions();
            _game.OpenStory();
            await Frames(6);
            Input.WarpMouse(new Vector2(1230f, 700f));
            await Frames(3);
            await Shot("25_story_journal.png");
            _game.CloseStory();
            await Frames(3);

            // 24. Сюжетная сцена у родового камня в лесу: две реплики-выбора (клык или корни).
            _game.EnterCave("Тролль вернулся в логово.");
            await Frames(3);
            _game.Progress.Restore(18, Progression.TotalXpForLevel(18));
            _game.RecomputeBuild();
            _game.DebugSetStory(new StoryState());
            _game.EnterRegion("forest");
            await Frames(10);
            {
                RegionLayoutBase layout = RegionLayouts.Get("forest");
                PlayerController p2 = _game.Player;
                StoryPointDef waystone = StoryDefs.Point("forest_waystone");
                Vector3 look = new(waystone.X, layout.Height(waystone.X, waystone.Z) + 1.8f, waystone.Z);
                Vector3 pos = new(waystone.X, layout.Height(waystone.X, waystone.Z + 6.6f) + 0.15f, waystone.Z + 6.6f);
                p2.DebugTeleport(pos, FaceYaw(pos, look), -0.12f);
                p2.DebugSetState(PlayerState.Idle, AttackDirection.Overhead);
                _game.Hud.ClearMessages();
                await Frames(7);
                _game.DebugInteractStoryPoint("forest_waystone");
                await Frames(5);
                await Shot("24_story_scene.png");
                if (_game.IsDialogueOpen) _game.CloseDialogue();
                await Frames(3);
            }

            // 26. Карта леса: маркер текущей цели летописи (родовой камень) и подсказка.
            {
                var mapStory = new StoryState();
                StoryRules.ApplyEvent(mapStory, StoryRules.RegionFlag("forest"));
                _game.DebugSetStory(mapStory);
                _game.Hud.ClearMessages();
                await Frames(4);
                _game.OpenMap();
                await Frames(6);
                // Мир (-11,-45) → карта (604.8, 192.0).
                Input.WarpMouse(new Vector2(604.8f, 192f));
                await Frames(4);
                await Shot("26_story_map.png");
                _game.CloseMap();
                await Frames(2);
            }

            await Frames(3);
            GD.Print("ScreenshotDirector: done");
        }
        catch (Exception ex)
        {
            GD.PrintErr("ScreenshotDirector failed: " + ex);
        }
        GetTree().Quit(0);
    }

    /// <summary>Демонстрационное состояние летописи для скриншота: лесная глава пройдена, начало болотной.</summary>
    private static StoryState BuildStoryShowcase()
    {
        var st = new StoryState();
        StoryRules.ApplyEvent(st, StoryRules.RegionFlag("forest"));
        StoryRules.ApplyEvent(st, StoryRules.PointFlag("forest_waystone"));
        StoryRules.Choose(st, "forest_waystone", "take");
        StoryRules.Choose(st, "forest_offering", "mend");
        StoryRules.ApplyEvent(st, StoryRules.SecondaryFlag("forest", SecondaryKind.Trial));
        StoryRules.ApplyEvent(st, StoryRules.WarlordFlag("forest"));
        StoryRules.ApplyEvent(st, StoryRules.PointFlag("forest_charter"));
        StoryRules.ApplyEvent(st, StoryRules.RegionFlag("swamp"));
        StoryRules.Choose(st, "swamp_charter", "sink");
        StoryRules.Normalize(st);
        return st;
    }
}
