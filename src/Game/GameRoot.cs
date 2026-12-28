using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Godot;
using Rpg1.Core;
using Rpg1.Game.UI;

namespace Rpg1.Game;

public enum GameScreen
{
    Cave,
    Forest,
}

/// <summary>Корень игры: состояние экранов, прогресс, Nemesis-мир, сохранение, спавн мира и сущностей, диалоги.</summary>
public partial class GameRoot : Node
{
    public const string SavePath = "user://save.cfg";
    /// <summary>Фиксированный сид для тестов, скриншотов и smoke-прогонов.</summary>
    public const int FixedSeed = 20260401;

    public static GameRoot Instance { get; private set; }
    public static bool ScreenshotFreezePlayer;
    public static bool ScreenshotFreezeEnemies;
    public static bool ScreenshotInvulnerable;

    public PlayerProgress Progress { get; private set; } = new();
    public PassiveTreeState Tree { get; private set; } = new();
    public TreeBuild Build { get; private set; }
    public NemesisWorld Nemesis { get; private set; }
    public List<Enemy> Enemies { get; private set; } = new();

    public PlayerController Player { get; private set; }
    public Node3D WorldRoot { get; private set; }
    public Camera3D ActiveCamera { get; private set; }
    public Hud Hud { get; private set; }
    public TreeScreen TreeScreen { get; private set; }
    public JournalScreen JournalScreen { get; private set; }
    public CaveMenu CaveMenu { get; private set; }
    public MapScreen MapScreen { get; private set; }
    public GameScreen Screen { get; private set; } = GameScreen.Cave;

    public bool IsCave => Screen == GameScreen.Cave;
    public bool IsForest => Screen == GameScreen.Forest;
    public bool IsForestPlaying => Screen == GameScreen.Forest && Player != null;
    public bool IsTreeOpen => TreeScreen != null && TreeScreen.Visible;
    public bool IsJournalOpen => JournalScreen != null && JournalScreen.Visible;
    public bool IsMapOpen => MapScreen != null && MapScreen.Visible;
    public bool IsDialogueOpen => _dialogueScene != null;
    public DialogueScene ActiveDialogue => _dialogueScene;
    public int DialogueHover { get; set; } = -1;
    public float DeltaF { get; private set; }
    public bool ScreenshotMode { get; private set; }
    public bool SuppressSave { get; set; }

    private bool _smokeForest;
    private bool _smokeNemesis;
    private bool _nemesisSmokeDone;
    private bool _nemesisSmokeOk = true;
    private string _nemesisSmokeFail = "";
    private float _smokeTimer;
    private int _smokeStage;
    private bool _smokeTerrainChecked;
    private float _smokeTerrainY;
    private int _smokeExpectedAlive;
    private CanvasLayer _uiLayer;
    private CaveScene _caveScene;
    private ForestWorld _forestWorld;
    private bool _prevEsc, _prevF, _prevM;
    private float _deathTimer = -1f;
    private int _nextEnemySeed = 1;
    private readonly HashSet<int> _deadSpawnKeys = new();
    private readonly HashSet<int> _talkedCaptains = new();
    private int _spawnDay;

    // Диалог.
    private DialogueScene _dialogueScene;
    private Enemy _dialogueSpeaker;
    private bool _dialoguePostEscape;
    private float _postEscapeAutoTimer;

    public event Action DialogueClosed;

    public override void _Ready()
    {
        Instance = this;
        string[] args = OS.GetCmdlineUserArgs();
        foreach (string a in args)
        {
            if (a == "--screenshots") ScreenshotMode = true;
            if (a == "--smoke-forest") _smokeForest = true;
            if (a == "--smoke-nemesis") _smokeNemesis = true;
        }
        if (_smokeForest || _smokeNemesis) SuppressSave = true;

        _uiLayer = new CanvasLayer { Layer = 10 };
        AddChild(_uiLayer);

        Hud = new Hud();
        Hud.Setup(this);
        _uiLayer.AddChild(Hud);

        CaveMenu = new CaveMenu();
        CaveMenu.Setup(this);
        _uiLayer.AddChild(CaveMenu);

        MapScreen = new MapScreen();
        MapScreen.Setup(this);
        _uiLayer.AddChild(MapScreen);

        TreeScreen = new TreeScreen();
        TreeScreen.Setup(this);
        _uiLayer.AddChild(TreeScreen);

        JournalScreen = new JournalScreen();
        JournalScreen.Setup(this);
        _uiLayer.AddChild(JournalScreen);

        Nemesis = NemesisWorld.CreateNew(FixedSeed);
        RecomputeBuild();
        if (!ScreenshotMode) LoadProgress();
        RecomputeBuild();
        EnterCave("", true);

        if (ScreenshotMode)
        {
            SuppressSave = true;
            var director = new ScreenshotDirector();
            director.Setup(this);
            AddChild(director);
        }
        if (_smokeForest)
        {
            Nemesis = NemesisWorld.CreateNew(FixedSeed);
            GameRoot.ScreenshotInvulnerable = true;
            EnterForest();
            _smokeExpectedAlive = Enemies.Count;
            if (Player != null)
            {
                // Сначала проверяем, что тролль стоит на холме (коллизия рельефа), затем переносим на помост.
                Player.DebugTeleport(new Vector3(26f, Terrain.Height(26f, -56f) + 0.7f, -56f), 0f, -0.2f);
            }
        }
        if (_smokeNemesis)
        {
            CallDeferred(nameof(RunNemesisSmoke));
        }
    }

    // ===== Smoke-прогон Nemesis (headless, без сохранения) =====

    private async void RunNemesisSmoke()
    {
        bool ok = true;
        string fail = "";
        void Check(bool cond, string what)
        {
            if (!cond) { ok = false; fail += what + "; "; }
        }
        try
        {
            // 1. Чистая симуляция мира: ростер, дни, события, пополнение.
            NemesisWorld w = NemesisWorld.CreateNew(FixedSeed);
            Check(w.AliveCount == NemesisWorld.InitialRoster, "initial roster 10");
            Check(w.HolderCount == ForestLayout.Camps.Length, "5 holders");
            Check(w.ShadowCount == 5, "5 in shadow");
            int eventsSeen = 0;
            for (int d = 0; d < 6; d++)
            {
                w.AdvanceDay();
                eventsSeen += w.GetActiveEvents().Count();
            }
            Check(w.Day == 7, "day 7");
            Check(w.AliveCount == NemesisWorld.MaxRoster, "roster reached 15");
            Check(eventsSeen > 0, "events created");
            // 2. Смерть держателя через «Пожирание» и схватка за лагерь.
            CaptainState holder = w.Captains.Values.First(c => c.IsAlive && c.IsHolder);
            string camp = holder.CampId;
            w.OnCaptainKilled(holder.Id, "съеден живьём", "devour", new List<string> { "devour" });
            Check(holder.Status == CaptainStatus.Dead, "holder dead");
            Check(w.Trophies >= 1, "trophies granted");
            w.AdvanceDay();
            Check(w.HolderOf(camp) != null || w.GetActiveEvents().Any(e => e.CampId == camp && e.Type == NemesisEventType.ContestCamp), "camp contested or refilled");
            for (int d = 0; d < 6; d++) w.AdvanceDay();
            Check(w.HolderOf(camp) != null, "camp holder restored");

            // 2b. Побег капитана (чистая логика): отступление и разительные изменения.
            NemesisWorld w2 = NemesisWorld.CreateNew(FixedSeed + 7);
            CaptainState victim = w2.Captains.Values.First(c => c.IsAlive && c.IsHolder);
            var escapeNews = w2.OnCaptainEscaped(victim.Id, new List<string> { "fire_bolt", "melee" });
            Check(victim.IsShadow && victim.CampId == "", "escaped holder -> shadow");
            Check(victim.Adaptations.Contains(AdaptationType.FireWard), "escape adaptation from fire");
            Check(victim.HasTrait(TraitType.Vengeful), "escape trait vengeful");
            Check(victim.Rank == 2 && victim.ScarLevel == 1 && victim.Epithet.Length > 0, "escape rank/scar/epithet");
            Check(escapeNews.Count > 0, "escape news");

            // 2c. Сериализация.
            string json = JsonSerializer.Serialize(w2.ToSnapshot());
            NemesisWorld w3 = NemesisWorld.FromSnapshot(JsonSerializer.Deserialize<NemesisSnapshot>(json));
            Check(w3.Day == w2.Day && w3.Captains.Count == w2.Captains.Count && w3.Trophies == w2.Trophies, "snapshot roundtrip");
            w3.AdvanceDay();
            w2.AdvanceDay();
            Check(w3.Day == w2.Day && w3.Rng.State == w2.Rng.State, "deterministic after roundtrip");

            // 2d. Диалоги и регионы.
            DialogueScene scene = NemesisDialogue.FirstMeeting(victim, rematch: true, atCamp: false);
            Check(scene.Lines.Count >= 5 && scene.Options.Count == 3, "dialogue scene");
            Check(NemesisDefs.Regions.Length >= 4 && NemesisDefs.Region("swamp").IsImplemented == false, "region framework");

            // 3. Живой прогон в одном лесу: мир доводится до дня с активной битвой события (распря/схватка/вызов),
            //    затем один EnterForest: спящие участники, убийство Пожиранием, побег, активная битва по приближении.
            Nemesis = NemesisWorld.CreateNew(FixedSeed);
            for (int guard = 0; guard < 16 && !Nemesis.GetActiveEvents().Any(e => Nemesis.IsBattleEvent(e.Type) && e.Participants.Count >= 2); guard++)
            {
                Nemesis.AdvanceDay();
            }
            NemesisEventState battle = Nemesis.GetActiveEvents().FirstOrDefault(e => Nemesis.IsBattleEvent(e.Type) && e.Participants.Count >= 2);
            Check(battle != null, "battle event exists in showcase day");
            _deadSpawnKeys.Clear();
            _talkedCaptains.Clear();
            _spawnDay = 0;
            ScreenshotInvulnerable = true;
            EnterForest();
            List<Enemy> captains = Enemies.Where(e => e != null && e.IsCaptain).ToList();
            Check(captains.Count >= 5, $"captains spawned ({captains.Count})");
            Check(Enemies.Count(e => e != null && e.IsBodyguard) >= 10, "bodyguards spawned");

            bool InBattle(Enemy e, NemesisEventState ev) => e != null && e.IsAlive && ev != null && e.EventId == ev.Id;
            List<Enemy> battleMates = battle == null ? new List<Enemy>() : Enemies.Where(e => InBattle(e, battle)).ToList();
            Check(battleMates.Count(e => e.IsCaptain) == 2, "two captains in battle event");
            Check(battleMates.Any(e => e.Faction == 1) && battleMates.Any(e => e.Faction == 2), "two factions assigned");
            Check(battleMates.All(e => e.Dormant && e.InEventBattle), "battle participants dormant before player approaches");

            // 3a. Пока игрок далеко (у логова) — участники битвы спят и не получают урон.
            Engine.TimeScale = 5.0;
            await WaitPhysicsSeconds(0.6f);
            Check(battleMates.Where(e => IsInstanceValid(e)).All(e => Math.Abs(e.Health - e.MaxHealth) < 0.01), "dormant battle does not run without player");
            UpdateEventBattles();
            Check(battle != null && !_activeBattles.Contains(battle.Id), "battle not active while player far");

            // 3b. Убийство держателя Пожиранием (не участника битвы).
            Enemy capEnemy = captains.FirstOrDefault(e => e.IsAlive && e.Captain.IsHolder && !InBattle(e, battle));
            Check(capEnemy != null, "free holder enemy exists");
            if (capEnemy != null)
            {
                int id = capEnemy.Captain.Id;
                int xpBefore = Progress.Xp;
                capEnemy.ReceiveUnblockableDamage(999999, 0f, false, "devour");
                Check(Nemesis.Captains[id].Status == CaptainStatus.Dead, "captain died in combat");
                Check(Progress.Xp > xpBefore, "xp granted for captain");
                Check(Nemesis.Trophies >= 1, "trophies after kill");
            }

            // 3c. Побег капитана: летальный удар → отступление → побег → изменения → сцена прощания.
            Enemy fleeEnemy = Enemies.FirstOrDefault(e => e != null && e.IsAlive && e.IsCaptain && e.Captain.IsHolder && !InBattle(e, battle));
            Check(fleeEnemy != null, "second free holder for flee test");
            if (fleeEnemy != null)
            {
                int fleeId = fleeEnemy.Captain.Id;
                string oldCamp = fleeEnemy.Captain.CampId;
                fleeEnemy.Captain.Traits = new List<TraitType> { TraitType.Cowardly, TraitType.Greedy };
                fleeEnemy.DebugSetHealth(5);
                Engine.TimeScale = 12.0;
                fleeEnemy.ReceiveUnblockableDamage(100, 0f, false, "melee");
                bool retreated = IsInstanceValid(fleeEnemy) && fleeEnemy.IsRetreating;
                Check(retreated, "lethal hit starts retreat");
                if (retreated)
                {
                    float waited = 0f;
                    while (waited < 16f && IsInstanceValid(fleeEnemy) && fleeEnemy.IsRetreating)
                    {
                        await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
                        waited += (float)GetPhysicsProcessDeltaTime();
                    }
                    Check(!IsInstanceValid(fleeEnemy) || !fleeEnemy.IsRetreating, "retreat completes");
                }
                Engine.TimeScale = 5.0;
                CaptainState st = Nemesis.Captains[fleeId];
                Check(st.IsAlive && st.Status == CaptainStatus.InShadow && st.CampId == "", "escaped holder went into shadow");
                Check(st.Epithet.Length > 0 && st.ScarLevel >= 1 && st.Rank >= 2 && st.Adaptations.Count >= 1, "escaped captain changed dramatically");
                Check(st.HasTrait(TraitType.Vengeful), "escaped captain became vengeful");
                Check(Nemesis.HasAnyEvent(fleeId), "escaped captain got contest event for his camp");
                Check(Nemesis.GetActiveEventForCaptain(fleeId)?.CampId == oldCamp || Nemesis.Events.Any(e => !e.Resolved && e.CampId == oldCamp && e.Participants.Contains(fleeId)), "contest for lost camp includes survivor");
                Check(IsDialogueOpen, "post-escape scene opened");
                CloseDialogue();
            }

            // 3d. Активная битва события: приближение активирует, уход усыпляет, затем бой доигрывается и событие разрешается.
            if (battle != null)
            {
                Check(Nemesis.TryEventPoint(battle, out float ex, out float ez), "battle point");
                Vector3 center = new Vector3(ex, 0f, ez);
                Vector3 towardCenter = new Vector3(-ex, 0f, -ez);
                if (towardCenter.LengthSquared() < 0.01f) towardCenter = new Vector3(0f, 0f, -1f);
                Vector3 nearPos = center + towardCenter.Normalized() * 20f;
                nearPos.Y = Terrain.Height(nearPos.X, nearPos.Z) + 0.3f;
                Check(nearPos.Y > Terrain.WaterY, "approach point not in water");
                Player.DebugTeleport(nearPos, 0f, -0.2f);
                UpdateEventBattles();
                Check(_activeBattles.Contains(battle.Id) || battle.Resolved, "battle activates when player approaches");
                Check(battleMates.Where(e => IsInstanceValid(e) && e.IsAlive).All(e => !e.Dormant), "battle participants awake");

                float fightTime = 0f;
                float t = 0f;
                bool anyDamage = false;
                while (t < 6f && !battle.Resolved)
                {
                    await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
                    t += (float)GetPhysicsProcessDeltaTime();
                    fightTime += (float)GetPhysicsProcessDeltaTime();
                    if (IsDialogueOpen) CloseDialogue();
                    UpdateEventBattles();
                    foreach (Enemy e in battleMates)
                    {
                        if (IsInstanceValid(e) && e.IsAlive && e.Health < e.MaxHealth - 0.5) anyDamage = true;
                    }
                }
                Check(anyDamage || battle.Resolved, "fighters deal damage to each other");
                if (!battle.Resolved)
                {
                    // Уходим — битва засыпает, урон больше не идёт.
                    Vector3 farPos = new Vector3(0f, Terrain.Height(0f, -60f) + 0.3f, -60f);
                    Player.DebugTeleport(farPos, 0f, -0.2f);
                    UpdateEventBattles();
                    Check(!_activeBattles.Contains(battle.Id), "battle deactivates when player leaves");
                    Check(battleMates.Where(e => IsInstanceValid(e) && e.IsAlive).All(e => e.Dormant), "battle participants dormant again");
                    double hpBefore = battleMates.Where(e => IsInstanceValid(e) && e.IsAlive).Sum(e => e.Health);
                    await WaitPhysicsSeconds(1.2f);
                    double hpAfter = battleMates.Where(e => IsInstanceValid(e) && e.IsAlive).Sum(e => e.Health);
                    Check(Math.Abs(hpAfter - hpBefore) < 0.01, "dormant battle freezes damage");
                    // Возвращаемся — битва продолжается до развязки.
                    Player.DebugTeleport(nearPos, 0f, -0.2f);
                    UpdateEventBattles();
                    t = 0f;
                    while (t < 90f && !battle.Resolved)
                    {
                        await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
                        t += (float)GetPhysicsProcessDeltaTime();
                        fightTime += (float)GetPhysicsProcessDeltaTime();
                        if (IsDialogueOpen) CloseDialogue();
                        UpdateEventBattles();
                        foreach (Enemy e in battleMates)
                        {
                            if (IsInstanceValid(e) && e.IsAlive && e.Health < e.MaxHealth - 0.5) anyDamage = true;
                        }
                    }
                }
                GD.Print($"[smoke] battle: {battle.TypeRu} ({Nemesis.EventPlaceName(battle)}) -> {battle.Outcome}; fight={fightTime:0.0}s game, player xp={Progress.Xp}, trophies={Nemesis.Trophies}");
                Check(anyDamage, "fighters dealt damage to each other");
                Check(battle.ResolvedDay == Nemesis.Day, "resolved by combat, not by expiry");
                Check(battle.Outcome.Contains("побежда") || battle.Outcome.Contains("победил"), "battle outcome has winner: " + battle.Outcome);
                if (battle.CampId.Length > 0) Check(Nemesis.HolderOf(battle.CampId) != null, "camp got holder after battle");
                Check(!Enemies.Any(e => e != null && e.IsAlive && e.EventId == battle.Id), "battle flags cleaned up after resolution");
            }
            Engine.TimeScale = 1.0;
            CloseDialogue();
            // Даём кадру завершить QueueFree и собираем мусор до выхода (на Linux важно для чистого teardown mono).
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        catch (Exception ex)
        {
            Engine.TimeScale = 1.0;
            ok = false;
            fail += "exception: " + ex.Message + " @ " + ex.StackTrace?.Split('\n').FirstOrDefault();
        }
        // Завершаем игру из _Process (как в --smoke-forest): выход из физического кадра на Linux ломает teardown mono.
        _nemesisSmokeOk = ok;
        _nemesisSmokeFail = fail;
        _nemesisSmokeDone = true;
    }

    private async System.Threading.Tasks.Task WaitPhysicsSeconds(float seconds)
    {
        float waited = 0f;
        while (waited < seconds)
        {
            await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
            waited += (float)GetPhysicsProcessDeltaTime();
        }
    }

    public override void _Process(double delta)
    {
        DeltaF = (float)delta;
        if (_smokeNemesis)
        {
            if (_nemesisSmokeDone)
            {
                _nemesisSmokeDone = false;
                GD.Print($"[smoke] nemesis ok={_nemesisSmokeOk}{(_nemesisSmokeOk ? "" : " fail=" + _nemesisSmokeFail)}");
                GetTree().Quit(_nemesisSmokeOk ? 0 : 1);
            }
            return;
        }
        if (_smokeForest)
        {
            _smokeTimer += DeltaF;
            if (!_smokeTerrainChecked && _smokeTimer >= 1.3f)
            {
                _smokeTerrainChecked = true;
                _smokeTerrainY = Player != null ? Player.GlobalPosition.Y : -99f;
                if (Player != null)
                {
                    // Ставим тролля на помост лагеря дровосеков: враги с земли должны подняться по пандусам.
                    CampDef camp = ForestLayout.Camps[0];
                    Vector3 deckPos = ForestLayout.CampLocalToWorld(camp, new Vector3(0.4f, 2.85f, -3.2f));
                    float faceYard = Mathf.Atan2(-Mathf.Sin(camp.Yaw), -Mathf.Cos(camp.Yaw));
                    Player.DebugTeleport(deckPos, faceYard, -0.17f);
                }
            }
            if (_smokeTimer >= 10.3f)
            {
                int alive = 0, elevated = 0, initialElevated = 0, captainsAlive = 0;
                foreach (Enemy e in Enemies)
                {
                    if (e == null || !e.IsAlive) continue;
                    alive++;
                    if (e.GlobalPosition.Y > 1.3f) elevated++;
                    if (e.IsCaptain) captainsAlive++;
                }
                foreach (CampDef camp in ForestLayout.Camps)
                {
                    foreach (CampSpawn spawn in camp.Spawns)
                    {
                        if (spawn.OffsetY > 1f) initialElevated++;
                    }
                }
                float py = Player != null ? Player.GlobalPosition.Y : -1f;
                float hp = Player != null ? (float)Player.Health : -1f;
                float expectedHill = Terrain.Height(26f, -56f);
                bool terrainOk = Mathf.Abs(_smokeTerrainY - expectedHill) < 0.7f;
                // На помосте изначально стоят: враги с OffsetY>1 + держатель лагеря (и часть его свиты).
                int elevatedBaseline = initialElevated + 1;
                bool ok = terrainOk && alive >= _smokeExpectedAlive - 1 && elevated > elevatedBaseline && py > 2.0f && hp > 0f && captainsAlive >= 5;
                GD.Print($"[smoke] forest ok={ok}: terrain stand y={_smokeTerrainY:0.00} (hill={expectedHill:0.00}), enemies alive={alive} (spawned {_smokeExpectedAlive}), on upper level={elevated} (climbed by AI: {elevated - elevatedBaseline}), captains alive={captainsAlive}, player hp={hp:0}, player y={py:0.00}");
                GetTree().Quit(ok ? 0 : 1);
            }
            return;
        }
        if (ScreenshotMode) return;

        bool esc = Input.IsKeyPressed(Key.Escape);
        bool f = Input.IsKeyPressed(Key.F);
        bool m = Input.IsKeyPressed(Key.M);
        bool n = Input.IsKeyPressed(Key.N);
        bool escPressed = esc && !_prevEsc;
        bool fPressed = f && !_prevF;
        bool mPressed = m && !_prevM;
        bool nPressed = n && !_prevN;
        bool tPressed = Input.IsKeyPressed(Key.T);
        _prevEsc = esc;
        _prevF = f;
        _prevM = m;
        _prevN = n;

        // Диалог Nemesis (пауза боя): выбор действием 1/2/3, Esc — уйти/закрыть.
        if (IsDialogueOpen)
        {
            HandleDialogueInput(escPressed);
            return;
        }

        if (_deathTimer >= 0f)
        {
            _deathTimer -= (float)delta;
            if (_deathTimer < 0f)
            {
                // Авто-отдых после гибели тролля: день сменяется, лес меняется.
                NemesisWorld world = Nemesis;
                DayReport report = world.AdvanceDay();
                ResetForestAfterRest();
                string note = _pendingDeathNote.Length > 0 ? _pendingDeathNote : "Тролль отступил в пещеру.";
                _pendingDeathNote = "";
                EnterCave(note);
            }
            return;
        }

        if (Screen == GameScreen.Forest)
        {
            if (Player == null) return;
            if (IsMapOpen)
            {
                if (escPressed || mPressed) CloseMap();
                return;
            }
            if (mPressed && Player.State != PlayerState.Dead)
            {
                OpenMap();
                return;
            }
            if (fPressed && Player.State != PlayerState.Dead)
            {
                float d = new Vector2(Player.GlobalPosition.X - ForestLayout.ExitX, Player.GlobalPosition.Z - ForestLayout.ExitZ).Length();
                if (d <= ForestLayout.ExitInteractRadius + 1.5f)
                {
                    RetreatFromForest("Вы вернулись в логово.");
                    return;
                }
            }
            if (escPressed && Player.State != PlayerState.Dead)
            {
                RetreatFromForest("Тролль отступил в пещеру.");
                return;
            }
            TryTriggerCaptainDialogue();
            UpdateEventBattles();
        }
        else if (IsTreeOpen)
        {
            if (escPressed || tPressed) CloseTree();
        }
        else if (IsJournalOpen)
        {
            if (escPressed || nPressed) CloseJournal();
        }
    }

    private string _pendingDeathNote = "";
    private bool _prevN;

    // ===== Nemesis: отдых, новая игра, лес =====

    /// <summary>Отдых в пещере: день сменяется, капитаны действуют, обычные враги леса возрождаются.</summary>
    public DayReport RestInCave()
    {
        DayReport report = Nemesis.AdvanceDay();
        ResetForestAfterRest();
        CaveMenu.Note = $"День {Nemesis.Day}. Тролль отдохнул у костра.";
        SaveProgress();
        CaveMenu.QueueRedraw();
        Hud.PushMessage($"Наступил день {Nemesis.Day}", Palette.Hex("#c8b680"), 1.2f);
        return report;
    }

    private void ResetForestAfterRest()
    {
        _deadSpawnKeys.Clear();
        _talkedCaptains.Clear();
        _spawnDay = Nemesis.Day;
    }

    public void StartNewGame()
    {
        Progress.Reset();
        Tree.Respec();
        Nemesis = NemesisWorld.CreateNew(NextSeed());
        ResetForestAfterRest();
        RecomputeBuild();
        SaveProgress();
        EnterCave("Новая игра. Лес людей снова ждёт своего хозяина.");
    }

    private int NextSeed()
    {
        if (ScreenshotMode || _smokeForest || _smokeNemesis) return FixedSeed;
        return (int)(GD.Randi() % 1000000u) + 1;
    }

    private List<int> NearCaptainIds(float radius)
    {
        var ids = new List<int>();
        if (Player == null) return ids;
        foreach (Enemy e in Enemies)
        {
            if (e == null || !e.IsAlive || !e.IsCaptain) continue;
            if (e.GlobalPosition.DistanceTo(Player.GlobalPosition) <= radius) ids.Add(e.Captain.Id);
        }
        return ids;
    }

    /// <summary>Уход из леса в пещеру (F у арки или Esc): капитаны рядом запоминают, что тролль ушёл.</summary>
    public void RetreatFromForest(string note)
    {
        if (Nemesis != null && Player != null)
        {
            Nemesis.OnPlayerRetreated(NearCaptainIds(36f));
        }
        SaveProgress();
        EnterCave(note);
    }

    // ===== Диалоги =====

    public void OpenDialogue(DialogueScene scene, Enemy speaker, bool postEscape = false)
    {
        if (scene == null) return;
        _dialogueScene = scene;
        _dialogueSpeaker = speaker;
        _dialoguePostEscape = postEscape;
        DialogueHover = -1;
        _postEscapeAutoTimer = 0f;
        if (speaker != null && speaker.Captain != null && Nemesis != null)
        {
            Nemesis.MarkEncountered(speaker.Captain.Id);
            Nemesis.DiscoverEventForCaptain(speaker.Captain.Id);
        }
        Hud.QueueRedraw();
    }

    public void CloseDialogue()
    {
        if (_dialogueScene == null) return;
        _dialogueScene = null;
        _dialogueSpeaker = null;
        _dialoguePostEscape = false;
        DialogueClosed?.Invoke();
        Hud.QueueRedraw();
    }

    private void HandleDialogueInput(bool escPressed)
    {
        DialogueScene scene = _dialogueScene;
        if (scene == null) return;
        int chosen = -1;
        if (Input.IsKeyPressed(Key.Key1) || Input.IsKeyPressed(Key.Kp1)) chosen = 0;
        else if (Input.IsKeyPressed(Key.Key2) || Input.IsKeyPressed(Key.Kp2)) chosen = 1;
        else if (Input.IsKeyPressed(Key.Key3) || Input.IsKeyPressed(Key.Kp3)) chosen = 2;
        else if (Input.IsKeyPressed(Key.Key4) || Input.IsKeyPressed(Key.Kp4)) chosen = 3;
        if (chosen >= 0)
        {
            // Однократное нажатие: ждём отпускания через простой таймер-кулдаун.
            if (_dialogueKeyCooldown > 0f) return;
            _dialogueKeyCooldown = 0.25f;
            if (chosen < scene.Options.Count) ChooseDialogueOption(scene.Options[chosen]);
            return;
        }
        if (escPressed)
        {
            if (scene.Options.Count > 0) ChooseDialogueOption(scene.Options[^1]);
            else CloseDialogue();
        }
    }

    private float _dialogueKeyCooldown;

    public override void _PhysicsProcess(double delta)
    {
        if (_dialogueKeyCooldown > 0f) _dialogueKeyCooldown = Mathf.Max(0f, _dialogueKeyCooldown - (float)delta);
        if (_dialogueScene != null && _dialoguePostEscape)
        {
            _postEscapeAutoTimer += (float)delta;
            if (_postEscapeAutoTimer > 14f) CloseDialogue();
        }
    }

    public void ChooseDialogueOption(DialogueOption option)
    {
        if (option == null || _dialogueScene == null) return;
        Enemy speaker = _dialogueSpeaker;
        DialogueAction action = option.Action;
        CaptainState cap = speaker != null ? speaker.Captain : null;
        CloseDialogue();
        if (cap == null || speaker == null || !speaker.IsAlive) return;

        if (action == DialogueAction.Leave)
        {
            if (Nemesis != null)
            {
                Nemesis.MarkTrollLeft(cap.Id);
            }
            Hud.PushMessage($"{cap.Name}: «{NemesisDialogue.LeaveLine(cap)}»", Palette.Hex("#cfd6e2"), 2.0f);
            return;
        }
        if (action == DialogueAction.Fight || action == DialogueAction.Devour)
        {
            if (action == DialogueAction.Devour && Player != null && Player.IsAbilityUnlocked("devour"))
            {
                if (CaptainRules.BlocksDevour(cap))
                {
                    Hud.PushMessage($"{cap.Name}: «{NemesisDialogue.InFightLine(cap, "eat_blocked")}»", Palette.Hex("#ffd98a"), 2.0f);
                }
                else
                {
                    // Тролль бросается вперёд и вцепляется клыками — начало боя с укуса.
                    speaker.ReceiveUnblockableDamage(speaker.MaxHealth * 0.10, 0.6f, false, "devour");
                    Hud.PushMessage("Тролль вцепился клыками!", Palette.Hex("#e05a4f"), 1.2f);
                }
            }
            else if (action == DialogueAction.Devour)
            {
                Hud.PushMessage("Тролль щёлкает клыками. Съесть пока некого.", Palette.Hex("#cfd6e2"), 1.6f);
            }
            if (speaker.IsAlive) speaker.AlertCaptain();
            Hud.PushMessage("Бой начался!", Palette.Hex("#ff8a5c"), 1.0f);
        }
    }

    private void TryTriggerCaptainDialogue()
    {
        if (ScreenshotMode || Player == null || Player.State == PlayerState.Dead) return;
        if (IsMapOpen || IsDialogueOpen) return;
        foreach (Enemy e in Enemies)
        {
            if (e == null || !e.IsAlive || !e.IsCaptain || e.IsRetreating) continue;
            CaptainState cap = e.Captain;
            if (_talkedCaptains.Contains(cap.Id)) continue;
            Vector3 d = e.GlobalPosition - Player.GlobalPosition;
            float dy = Mathf.Abs(d.Y);
            d.Y = 0;
            if (d.Length() > 8.5f || dy > 3.0f) continue;
            _talkedCaptains.Add(cap.Id);
            bool rematch = cap.Known && (cap.HasMemory("defeated_by_player") || cap.DefeatsSurvived > 0 || cap.HasMemory("troll_retreated") || cap.HasMemory("troll_left") || cap.DefeatsSurvived > 0);
            DialogueScene scene = NemesisDialogue.FirstMeeting(cap, rematch, atCamp: cap.IsHolder);
            OpenDialogue(scene, e);
            return;
        }
    }

    private void OpenPostEscapeScene(CaptainState cap, string lostCampName)
    {
        string adaptName = cap.Adaptations.Count > 0 ? NemesisDefs.Adaptation(cap.Adaptations[^1]).NameRu : "";
        DialogueScene scene = NemesisDialogue.PostEscapeScene(cap, adaptName, lostCampName);
        OpenDialogue(scene, null, postEscape: true);
    }

    // ===== Сборка и прогресс =====

    public void RecomputeBuild()
    {
        Tree.SetTotalPoints(Progress.TotalPoints);
        Build = PassiveTreeRules.Build(Tree);
    }

    public bool TryAllocateNode(string id)
    {
        if (!Tree.Allocate(id)) return false;
        RecomputeBuild();
        SaveProgress();
        return true;
    }

    public bool TryDeallocateNode(string id)
    {
        if (!Tree.Deallocate(id)) return false;
        RecomputeBuild();
        SaveProgress();
        return true;
    }

    public void RespecTree()
    {
        int refunded = Tree.Respec();
        if (refunded > 0)
        {
            RecomputeBuild();
            SaveProgress();
            Hud.PushMessage($"Очки возвращены: {refunded}", Palette.Hex("#c8b680"), 1.2f);
        }
    }

    public void SaveProgress()
    {
        if (SuppressSave) return;
        try
        {
            var cfg = new ConfigFile();
            cfg.SetValue("progress", "level", Progress.Level);
            cfg.SetValue("progress", "xp", Progress.Xp);
            cfg.SetValue("tree", "allocated", Tree.Snapshot().ToArray());
            if (Nemesis != null)
            {
                cfg.SetValue("nemesis", "json", JsonSerializer.Serialize(Nemesis.ToSnapshot()));
            }
            cfg.Save(SavePath);
        }
        catch (Exception ex)
        {
            GD.PrintErr("SaveProgress failed: " + ex.Message);
        }
    }

    public void LoadProgress()
    {
        try
        {
            var cfg = new ConfigFile();
            if (cfg.Load(SavePath) != Error.Ok) return;
            int level = (int)cfg.GetValue("progress", "level", 1);
            int xp = (int)cfg.GetValue("progress", "xp", 0);
            Progress.Restore(level, xp);
            Tree.SetTotalPoints(Progress.TotalPoints);
            var nodes = cfg.GetValue("tree", "allocated", new string[0]);
            var list = new List<string>();
            if (nodes.VariantType == Variant.Type.PackedStringArray)
            {
                foreach (string s in nodes.AsStringArray()) list.Add(s);
            }
            else if (nodes.VariantType == Variant.Type.Array)
            {
                foreach (Variant v in nodes.AsGodotArray()) list.Add(v.AsString());
            }
            Tree.LoadAllocated(list);
            string json = (string)cfg.GetValue("nemesis", "json", "");
            if (!string.IsNullOrEmpty(json))
            {
                NemesisSnapshot snap = JsonSerializer.Deserialize<NemesisSnapshot>(json);
                if (snap != null) Nemesis = NemesisWorld.FromSnapshot(snap);
            }
        }
        catch (Exception ex)
        {
            GD.PrintErr("LoadProgress failed: " + ex.Message);
        }
    }

    public bool ResetSaveAndProgress()
    {
        StartNewGame();
        return true;
    }

    // ===== Переходы между экранами =====

    private void ClearWorld()
    {
        if (WorldRoot != null)
        {
            WorldRoot.QueueFree();
        }
        WorldRoot = new Node3D { Name = "WorldRoot" };
        AddChild(WorldRoot);
        Player = null;
        ActiveCamera = null;
        Enemies.Clear();
        _caveScene = null;
        _forestWorld = null;
        _activeBattles.Clear();
        CloseDialogue();
    }

    public void EnterCave(string note = "", bool initial = false)
    {
        ClearWorld();
        Screen = GameScreen.Cave;
        _deathTimer = -1f;
        ScreenshotFreezePlayer = false;

        _caveScene = new CaveScene();
        WorldRoot.AddChild(_caveScene);
        ActiveCamera = _caveScene.Camera;

        Hud.Visible = false;
        TreeScreen.Close();
        JournalScreen.Close();
        MapScreen.Close();
        CaveMenu.Visible = true;
        CaveMenu.Note = note;
        CaveMenu.QueueRedraw();
        Input.MouseMode = Input.MouseModeEnum.Visible;

        RecomputeBuild();
        SaveProgress();
    }

    public void EnterForest()
    {
        if (Screen == GameScreen.Forest) return;
        ClearWorld();
        Screen = GameScreen.Forest;
        RecomputeBuild();

        _forestWorld = new ForestWorld();
        WorldRoot.AddChild(_forestWorld);

        Player = new PlayerController();
        Player.Setup(this, Build.Derived, Build.Abilities, new Vector3(ForestLayout.SpawnX, 0.15f, ForestLayout.SpawnZ));
        WorldRoot.AddChild(Player);
        ActiveCamera = Player.Camera;

        SpawnForestEnemies();
        SpawnNemesisInForest();

        Hud.Visible = true;
        CaveMenu.Visible = false;
        TreeScreen.Close();
        JournalScreen.Close();
        MapScreen.Close();
        Input.MouseMode = Input.MouseModeEnum.Captured;
        Hud.PushMessage("Лес людей. Изгоните их!", Palette.Hex("#ffd98a"), 3.0f);
        SaveProgress();
    }

    private void SpawnForestEnemies()
    {
        _nextEnemySeed = 1;
        int index = 0;
        foreach (var (campId, x, y, z, spawn) in ForestLayout.EnumerateSpawns3D())
        {
            if (!_deadSpawnKeys.Contains(index))
            {
                Enemy e = AddEnemy(campId, spawn.ArchetypeId, new Vector3(x, y + 0.05f, z));
                e.SetSpawnKey(index);
            }
            index++;
        }
    }

    public Enemy AddEnemy(string campId, string archetypeId, Vector3 position)
    {
        EnemyArchetypeDef def = EnemyArchetypes.Get(archetypeId);
        var enemy = new Enemy();
        enemy.Setup(this, def, campId, position, _nextEnemySeed++);
        WorldRoot.AddChild(enemy);
        Enemies.Add(enemy);
        return enemy;
    }

    public Enemy SpawnEnemyImmediate(string campId, string archetypeId, Vector3 position, int seed = 999)
    {
        EnemyArchetypeDef def = EnemyArchetypes.Get(archetypeId);
        var enemy = new Enemy();
        enemy.Setup(this, def, campId, position, seed);
        WorldRoot.AddChild(enemy);
        Enemies.Add(enemy);
        return enemy;
    }

    // ===== Спавн капитанов Nemesis =====

    private Enemy SpawnCaptainEnemy(CaptainState cap, string campId, Vector3 position, int captainSeed, int faction = 0, int eventId = -1, bool dormant = false)
    {
        var enemy = new Enemy();
        enemy.SetupCaptain(this, cap, campId, position, captainSeed);
        WorldRoot.AddChild(enemy);
        Enemies.Add(enemy);
        if (eventId >= 0) enemy.SetupBattle(eventId, faction, dormant);
        // Свита: 2–4 телохранителя из архетипа свиты.
        string retinueId = NemesisDefs.Captain(cap.Archetype).RetinueArchetypeId;
        int count = CaptainRules.RetinueCount(cap);
        Vector3 fwd = new Vector3(0, 0, 1);
        Vector3 right = new Vector3(1, 0, 0);
        for (int i = 0; i < count; i++)
        {
            float ang = (i * 2.1f) + cap.Id * 0.7f;
            float offX = Mathf.Cos(ang) * 1.9f;
            float offZ = Mathf.Sin(ang) * 1.9f + 0.6f;
            Vector3 pos = position + right * offX + fwd * offZ;
            pos = SnapEnemyToGround(pos, position.Y > 1.3f || Mathf.Abs(position.Y - Terrain.Height(position.X, position.Z)) > 0.8f ? position.Y : float.NaN);
            var bodyguard = AddEnemy(campId, retinueId, pos);
            bodyguard.SetLeader(enemy);
            if (eventId >= 0) bodyguard.SetupBattle(eventId, faction, dormant);
        }
        return enemy;
    }

    /// <summary>Привязать уже стоящего на карте капитана и его свиту к битве события (например, держателя лагеря при «Вызове держателю»).</summary>
    private void AttachToBattle(Enemy captainEnemy, int eventId, int faction, bool dormant)
    {
        if (captainEnemy == null || !captainEnemy.IsAlive) return;
        captainEnemy.SetupBattle(eventId, faction, dormant);
        foreach (Enemy e in Enemies)
        {
            if (e != null && e.IsBodyguard && e.Leader == captainEnemy) e.SetupBattle(eventId, faction, dormant);
        }
    }

    /// <summary>Ставит врага на поверхность: либо на заданную высоту (помост), либо на рельеф.</summary>
    private Vector3 SnapEnemyToGround(Vector3 pos, float fixedY)
    {
        var (cx, cz) = ForestLayout.ClampPlayable(pos.X, pos.Z, 1.0f);
        float y = float.IsNaN(fixedY) ? Terrain.Height(cx, cz) + 0.08f : fixedY;
        // Внутри лагеря на земле с фиксированной высотой помоста оставляем помост только если точка в пятне помоста/площадок.
        bool onDeckRegion = Mathf.Abs(cx - pos.X) < 0.01f && Mathf.Abs(cz - pos.Z) < 0.01f && !float.IsNaN(fixedY);
        if (onDeckRegion && fixedY > 1.3f)
        {
            foreach (CampDef camp in ForestLayout.Camps)
            {
                Vector3 l = ForestLayout.WorldToCampLocal(camp, new Vector3(cx, y, cz));
                bool deck = Mathf.Abs(l.X) <= ForestLayout.DeckHalfWidth + 0.6f && l.Z >= ForestLayout.DeckMinZ - 0.4f && l.Z <= ForestLayout.DeckMaxZ + 0.6f;
                bool side = ((l.X >= ForestLayout.SidePlatformInnerX - 0.5f && l.X <= ForestLayout.SidePlatformOuterX + 0.5f) || (l.X <= -ForestLayout.SidePlatformInnerX + 0.5f && l.X >= -ForestLayout.SidePlatformOuterX - 0.5f))
                            && l.Z >= ForestLayout.SidePlatformMinZ - 0.5f && l.Z <= ForestLayout.SidePlatformMaxZ + 0.5f;
                if (!deck && !side)
                {
                    y = Terrain.Height(cx, cz) + 0.08f;
                    break;
                }
            }
        }
        return new Vector3(cx, y, cz);
    }

    private void SpawnNemesisInForest()
    {
        if (Nemesis == null) return;
        if (_spawnDay != Nemesis.Day)
        {
            _spawnDay = Nemesis.Day;
            _deadSpawnKeys.Clear();
        }
        int seed = 5000 + Nemesis.Day * 37;
        _activeBattles.Clear();
        var spawned = new Dictionary<int, Enemy>();

        // 1. Держатели лагерей — на помостах своих крепостей.
        foreach (CampDef camp in ForestLayout.Camps)
        {
            CaptainState holder = Nemesis.HolderOf(camp.Id);
            if (holder == null) continue;
            Vector3 pos = ForestLayout.CampLocalToWorld(camp, new Vector3(0.6f, 2.68f, -4.1f));
            Enemy ce = SpawnCaptainEnemy(holder, camp.Id, pos, seed + holder.Id * 13);
            spawned[holder.Id] = ce;
        }

        // 2. Активные события текущего дня.
        foreach (NemesisEventState ev in Nemesis.GetActiveEvents().OrderBy(e => e.Id).ToList())
        {
            bool atCamp = ev.CampId.Length > 0 && (ev.Type == NemesisEventType.ContestCamp || ev.Type == NemesisEventType.ChallengeHolder);
            bool battle = Nemesis.IsBattleEvent(ev.Type) && ev.Participants.Count >= 2;
            Vector3 basePos;
            string campId = "";
            if (atCamp)
            {
                CampDef camp = ForestLayout.GetCamp(ev.CampId);
                campId = camp.Id;
                basePos = ForestLayout.CampLocalToWorld(camp, new Vector3(0f, 0.1f, 8.6f));
            }
            else if (Nemesis.TryEventPoint(ev, out float ex, out float ez))
            {
                basePos = new Vector3(ex, Terrain.Height(ex, ez) + 0.12f, ez);
            }
            else
            {
                continue;
            }
            int slot = 0;
            foreach (int pid in ev.Participants)
            {
                int faction = battle ? (slot == 0 ? 1 : 2) : 0;
                if (!Nemesis.Captains.TryGetValue(pid, out CaptainState cap) || !cap.IsAlive) { slot++; continue; }
                if (spawned.TryGetValue(pid, out Enemy existing) && existing != null)
                {
                    // Уже на карте (держатель лагеря в «Вызове держателю»): его группа примыкает к битве события.
                    if (battle) AttachToBattle(existing, ev.Id, faction, true);
                    slot++;
                    continue;
                }
                Vector3 pos = basePos;
                if (ev.Participants.Count > 1)
                {
                    float side = slot == 0 ? -2.3f : 2.3f;
                    Vector3 offset = atCamp ? new Vector3(side, 0f, Mathf.Abs(side) * 0.3f) : new Vector3(side, 0f, 0f);
                    pos += offset;
                    pos = SnapEnemyToGround(pos, basePos.Y > 1.3f ? basePos.Y : float.NaN);
                }
                Enemy ce = SpawnCaptainEnemy(cap, campId, pos, seed + cap.Id * 17 + ev.Id, faction, battle ? ev.Id : -1, battle);
                spawned[pid] = ce;
                slot++;
            }
            if (battle)
            {
                // До подхода игрока участники просто стоят, развёрнутые друг к другу.
                Vector3 c1 = Vector3.Zero, c2 = Vector3.Zero;
                int n1 = 0, n2 = 0;
                foreach (Enemy e in Enemies)
                {
                    if (e == null || !e.IsAlive || e.EventId != ev.Id) continue;
                    if (e.Faction == 1) { c1 += e.GlobalPosition; n1++; }
                    else if (e.Faction == 2) { c2 += e.GlobalPosition; n2++; }
                }
                if (n1 > 0 && n2 > 0)
                {
                    c1 /= n1;
                    c2 /= n2;
                    foreach (Enemy e in Enemies)
                    {
                        if (e == null || !e.IsAlive || e.EventId != ev.Id) continue;
                        Vector3 look = e.Faction == 1 ? c2 : c1;
                        Vector3 d = look - e.GlobalPosition;
                        d.Y = 0;
                        if (d.LengthSquared() > 0.01f) e.DebugPlace(e.GlobalPosition, Mathf.Atan2(-d.X, -d.Z));
                    }
                }
            }
        }
    }

    // ===== Активные битвы событий =====

    public const float BattleActivateRadius = 27f;
    public const float BattleDeactivateRadius = 45f;
    private readonly HashSet<int> _activeBattles = new();

    /// <summary>Активировать битву события: участники просыпаются и начинают драться между собой (вызывается при подходе игрока или уроне от игрока).</summary>
    public void ActivateEventBattle(int eventId)
    {
        if (eventId < 0 || _activeBattles.Contains(eventId) || Nemesis == null) return;
        NemesisEventState ev = Nemesis.GetEvent(eventId);
        if (ev == null || ev.Resolved || ev.Participants.Count < 2 || !Nemesis.IsBattleEvent(ev.Type)) return;
        bool any = false;
        foreach (Enemy e in Enemies)
        {
            if (e == null || !e.IsAlive || e.EventId != eventId) continue;
            e.ActivateBattle(true);
            any = true;
        }
        if (any)
        {
            _activeBattles.Add(eventId);
            Hud.PushMessage($"Схватка: {ev.TypeRu}!", Palette.Hex("#ff9a5c"), 1.8f);
        }
    }

    private void DeactivateEventBattle(int eventId)
    {
        if (!_activeBattles.Remove(eventId)) return;
        foreach (Enemy e in Enemies)
        {
            if (e == null || !e.IsAlive || e.EventId != eventId) continue;
            e.ActivateBattle(false);
        }
    }

    /// <summary>Событие разрешилось (кто-то выбыл): оставшиеся участники возвращаются к обычному поведению.</summary>
    private void CleanupEventBattle(int eventId)
    {
        _activeBattles.Remove(eventId);
        foreach (Enemy e in Enemies)
        {
            if (e == null || !e.IsAlive || e.EventId != eventId) continue;
            e.ClearBattleState();
        }
    }

    /// <summary>Битвы событий активируются только при приближении игрока к месту события (экономия ресурсов) и засыпают, когда он уходит.</summary>
    public void UpdateEventBattles()
    {
        if (Nemesis == null || Player == null) return;
        Vector3 pp = Player.GlobalPosition;
        foreach (NemesisEventState ev in Nemesis.GetActiveEvents().ToList())
        {
            if (!Nemesis.IsBattleEvent(ev.Type) || ev.Participants.Count < 2) continue;
            if (!Nemesis.TryEventPoint(ev, out float ex, out float ez)) continue;
            float d = new Vector2(pp.X - ex, pp.Z - ez).Length();
            if (!_activeBattles.Contains(ev.Id))
            {
                if (d <= BattleActivateRadius) ActivateEventBattle(ev.Id);
            }
            else if (d > BattleDeactivateRadius)
            {
                DeactivateEventBattle(ev.Id);
            }
        }
        foreach (int id in _activeBattles.ToList())
        {
            NemesisEventState ev = Nemesis.GetEvent(id);
            if (ev == null || ev.Resolved) _activeBattles.Remove(id);
        }
    }

    /// <summary>Подкрепление капитана (низкое HP/призыв свиты): телохранитель из указанного архетипа.</summary>
    public Enemy SpawnCaptainReinforcement(Enemy captain, string archetypeId)
    {
        if (captain == null || !captain.IsAlive || captain.Captain == null) return null;
        int idx = Enemies.Count(e => e != null && e.IsBodyguard && e.Leader == captain);
        float ang = idx * 1.7f + 0.6f;
        Vector3 pos = captain.GlobalPosition + new Vector3(Mathf.Cos(ang) * 2.2f, 0f, Mathf.Sin(ang) * 2.2f);
        float fixedY = captain.GlobalPosition.Y > 1.3f ? captain.GlobalPosition.Y : float.NaN;
        pos = SnapEnemyToGround(pos, fixedY);
        Enemy e = AddEnemy(captain.CampId ?? "", archetypeId, pos);
        e.SetLeader(captain);
        e.Alert();
        return e;
    }

    public void OpenTree()
    {
        if (Screen != GameScreen.Cave) return;
        CaveMenu.Visible = false;
        TreeScreen.Open();
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    public void CloseTree()
    {
        TreeScreen.Close();
        if (Screen == GameScreen.Cave)
        {
            CaveMenu.Visible = true;
            CaveMenu.QueueRedraw();
        }
    }

    public void OpenJournal()
    {
        if (Screen != GameScreen.Cave) return;
        CaveMenu.Visible = false;
        JournalScreen.Open();
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    public void CloseJournal()
    {
        JournalScreen.Close();
        if (Screen == GameScreen.Cave)
        {
            CaveMenu.Visible = true;
            CaveMenu.QueueRedraw();
        }
    }

    public void OpenMap()
    {
        if (Screen != GameScreen.Forest || Player == null || Player.State == PlayerState.Dead) return;
        MapScreen.Open();
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    public void CloseMap()
    {
        MapScreen.Close();
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    // ===== События боя =====

    public void OnEnemyKilled(Enemy enemy)
    {
        if (enemy == null) return;
        if (enemy.IsCaptain)
        {
            HandleCaptainKilled(enemy);
            return;
        }
        if (enemy.SpawnKey >= 0) _deadSpawnKeys.Add(enemy.SpawnKey);
        int xp = enemy.Def.XpReward;
        int levelsGained = Progress.AddXp(xp);
        Tree.SetTotalPoints(Progress.TotalPoints);
        if (Player != null) Player.OnEnemyKilledByPlayer();

        if (levelsGained > 0)
        {
            Hud.PushMessage($"Уровень {Progress.Level}! Очки прокачки — в пещере.", Palette.Hex("#ffd98a"), 2.6f);
            if (Player != null)
            {
                Player.AddFocus(10 * levelsGained);
            }
        }

        bool campHasAlive = Enemies.Any(e => e != null && e.IsAlive && e.CampId == enemy.CampId);
        if (!campHasAlive && !string.IsNullOrEmpty(enemy.CampId))
        {
            CampDef camp = ForestLayout.Camps.FirstOrDefault(c => c.Id == enemy.CampId);
            if (camp != null)
            {
                Hud.PushMessage($"Лагерь зачищен: {camp.Name}!", Palette.Hex("#8fd88f"), 2.6f);
            }
        }
        bool anyAlive = Enemies.Any(e => e != null && e.IsAlive);
        if (!anyAlive)
        {
            Hud.PushMessage("Лес зачищен! Возвращайтесь в пещеру через арку (F).", Palette.Hex("#ffd98a"), 4.0f);
        }
        SaveProgress();
    }

    private void HandleCaptainKilled(Enemy enemy)
    {
        CaptainState cap = enemy.Captain;
        if (cap == null) return;
        bool byPlayer = enemy.KilledByPlayer;
        int eventId = enemy.EventId;
        int xp = 120 + 60 * (Math.Clamp(cap.Rank, 1, 3) - 1);
        int trophiesBefore = Nemesis.Trophies;
        var news = Nemesis.OnCaptainKilled(cap.Id, enemy.CaptainDeathCause, enemy.CaptainDeathAbility, enemy.TopDamageSources(), byPlayer);
        int trophies = Nemesis.Trophies - trophiesBefore;
        if (byPlayer)
        {
            int levelsGained = Progress.AddXp(xp);
            Tree.SetTotalPoints(Progress.TotalPoints);
            if (Player != null) Player.OnEnemyKilledByPlayer();
            Hud.PushMessage($"Капитан повержен: {cap.Name} ({cap.ArchetypeNameRu}). +{xp} опыта, трофеи +{trophies}.", Palette.Hex("#ffd98a"), 3.2f);
            if (levelsGained > 0)
            {
                Hud.PushMessage($"Уровень {Progress.Level}! Очки прокачки — в пещере.", Palette.Hex("#ffd98a"), 2.6f);
                if (Player != null) Player.AddFocus(10 * levelsGained);
            }
            foreach (string line in NemesisDialogue.VictoryLines(cap))
            {
                Hud.PushMessage(line, Palette.Hex("#c8d2e0"), 3.4f);
            }
        }
        else
        {
            // Капитан пал в схватке с другим капитаном — тролль не получает трофеев и опыта.
            Hud.PushMessage($"Капитан пал в схватке: {cap.Name} ({cap.ArchetypeNameRu}).", Palette.Hex("#ff9a5c"), 2.8f);
        }
        if (news.Count > 0)
        {
            Hud.PushMessage(news[^1], Palette.Hex("#a7b0c2"), 3.0f);
        }
        if (eventId >= 0) CleanupEventBattle(eventId);
        SaveProgress();
    }

    /// <summary>Капитан выжил после поражения и сбежал: разительные изменения, потеря лагеря, сцена прощания.</summary>
    public void OnCaptainEscaped(Enemy enemy)
    {
        if (enemy == null || enemy.Captain == null) return;
        CaptainState cap = enemy.Captain;
        int eventId = enemy.EventId;
        bool wasHolder = cap.Status == CaptainStatus.Holder;
        string oldCamp = cap.CampId;
        string lostCampName = wasHolder ? NemesisDefs.CampName(oldCamp) : "";
        var news = Nemesis.OnCaptainEscaped(cap.Id, enemy.TopDamageSources());
        // Не удаляем врага из Enemies синхронно: он уже QueueFree и не IsAlive; удаление сломало бы идущий перебор списка.
        if (eventId >= 0) CleanupEventBattle(eventId);
        Hud.PushMessage($"Капитан сбежал и изменился: {cap.Name} ({cap.RankRu}).", Palette.Hex("#ff8a5c"), 3.0f);
        if (news.Count > 0) Hud.PushMessage(news[^1], Palette.Hex("#a7b0c2"), 3.0f);
        OpenPostEscapeScene(cap, lostCampName);
        SaveProgress();
    }

    public void OnPlayerDied()
    {
        _deathTimer = 2.0f;
        if (Nemesis == null || Player == null) return;
        var near = NearCaptainIds(36f);
        if (near.Count == 0) return;
        Nemesis.OnPlayerDefeated(near);
        var lines = new List<string>();
        foreach (int id in near)
        {
            if (Nemesis.Captains.TryGetValue(id, out CaptainState cap) && cap.IsAlive)
            {
                lines.Add(NemesisDialogue.InFightLine(cap, "player_dead"));
            }
        }
        if (lines.Count > 0)
        {
            _pendingDeathNote = "Тролль отступил в пещеру. Люди смеются: «" + lines[0] + "»";
        }
        else
        {
            _pendingDeathNote = "Тролль отступил в пещеру.";
        }
    }

    public void SpawnProjectile(ProjectileSpec spec)
    {
        var p = new Projectile();
        p.Setup(this, spec);
        WorldRoot.AddChild(p);
    }

    public void SpawnSpiritWolf(PlayerController owner, int index = 0)
    {
        var wolf = new SpiritWolf();
        Vector3 offset = index == 1 ? new Vector3(-1.4f, 0, 1.0f) : new Vector3(1.4f, 0, 1.0f);
        Vector3 pos = owner.GlobalPosition + offset;
        pos.Y = owner.GlobalPosition.Y + 0.1f;
        bool upg = owner.Derived.Mods.SpiritGuardianUpgrade;
        double dmg = (upg ? 16.0 : AbilityDefs.SpiritGuardian.BaseDamage) * owner.Derived.Mods.PetDamageMult;
        float life = upg ? 25f : 15f;
        wolf.Setup(this, owner, pos, index, dmg, life);
        WorldRoot.AddChild(wolf);
        FxRing.Spawn(WorldRoot, pos, 1.6f, Palette.Hex("#8fe0c8"), 0.35f);
    }

    public void DealSpellDamage(Enemy enemy, double baseDamage, bool applyMarkBonus, float stagger, string source)
    {
        if (enemy == null || !enemy.IsAlive) return;
        double dmg = baseDamage;
        Modifiers mods = Player?.Derived?.Mods;
        if (applyMarkBonus && mods != null && mods.UnlockSpellMark && enemy.IsMarked)
        {
            dmg *= 1.0 + mods.SpellMarkBonus;
        }
        enemy.ReceiveSpellDamage(dmg, stagger, source);
        if (mods != null && mods.SpellLifesteal > 0 && Player != null)
        {
            Player.Heal(dmg * mods.SpellLifesteal);
        }
    }
}
