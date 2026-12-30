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
    /// <summary>Сюжетное состояние похода: шаг основной цепи, флаги, выборы, летопись.</summary>
    public StoryState Story { get; private set; } = new();
    public PassiveTreeState Tree { get; private set; } = new();
    public TreeBuild Build { get; private set; }
    public List<Enemy> Enemies { get; private set; } = new();
    /// <summary>Ресурсы лагерей и редкие ресурсы капитанов.</summary>
    public ResourceWallet Wallet { get; private set; } = new();
    /// <summary>Гардероб и надетая экипировка (максимум 1 вещь на пару слот+архетип).</summary>
    public EquipmentState Equipment { get; private set; } = EquipmentState.Empty();

    public PlayerController Player { get; private set; }
    public Node3D WorldRoot { get; private set; }
    public Camera3D ActiveCamera { get; private set; }
    public Hud Hud { get; private set; }
    public TreeScreen TreeScreen { get; private set; }
    public JournalScreen JournalScreen { get; private set; }
    public StoryScreen StoryScreen { get; private set; }
    public CraftScreen CraftScreen { get; private set; }
    public CaveMenu CaveMenu { get; private set; }
    public MapScreen MapScreen { get; private set; }
    public GameScreen Screen { get; private set; } = GameScreen.Cave;

    public bool IsCave => Screen == GameScreen.Cave;
    public bool IsForest => Screen == GameScreen.Forest;
    public bool IsForestPlaying => Screen == GameScreen.Forest && Player != null;
    public bool IsTreeOpen => TreeScreen != null && TreeScreen.Visible;
    public bool IsJournalOpen => JournalScreen != null && JournalScreen.Visible;
    public bool IsStoryOpen => StoryScreen != null && StoryScreen.Visible;
    public bool IsCraftOpen => CraftScreen != null && CraftScreen.Visible;
    public bool IsMapOpen => MapScreen != null && MapScreen.Visible;
    /// <summary>Активный регион (выбирается в пещере; у каждого региона свой замороженный Nemesis-мир).</summary>
    public string CurrentRegionId => _regionId;
    public NemesisWorld Nemesis => _regions.TryGetValue(_regionId, out RegionRuntime rt) ? rt.World : null;
    public RegionLayoutBase Layout => RegionLayouts.Current;
    private sealed class RegionRuntime
    {
        public string RegionId = "forest";
        public NemesisWorld World;
        public readonly HashSet<int> DeadSpawnKeys = new();
        public readonly HashSet<int> TalkedCaptains = new();
        public int SpawnDay;
        public bool Visited;
        public bool CommanderDefeated;
        /// <summary>План штурма цитадели активирован в пещере (сохраняется).</summary>
        public bool AssaultArmed;
        public bool TrialDone;
        public bool AltarDone;
        public bool CacheDone;
        /// <summary>Вступительная катсцена первого выхода в регион уже показана.</summary>
        public bool IntroCutsceneSeen;
        /// <summary>Катсцена штурма цитадели региона уже показана.</summary>
        public bool AssaultCutsceneSeen;
    }
    private string _regionId = "forest";
    private readonly Dictionary<string, RegionRuntime> _regions = new();
    private readonly List<Enemy> _trialEnemies = new();
    // Штурм цитадели: активный бой, полководец, приведённые капитаны и разношёрстная мелочь.
    private bool _assaultActive;
    private string _assaultRegionId = "";
    private Enemy _assaultWarlord;
    private readonly List<Enemy> _assaultHorde = new();
    private readonly List<Enemy> _assaultCaptains = new();
    private CitadelSeam _seam;
    // Короткая «стоп-пауза» на попадании (импульс удара).
    private bool _hitStopActive;
    private ulong _hitStopUntilMs;
    private float _hitStopRestoreScale = 1f;

    public static bool ScreenshotModeActive { get; private set; }
    public bool AssaultArmed => CurrentRuntime.AssaultArmed;
    public bool IsAssaultActive => _assaultActive;
    public Enemy AssaultWarlord => _assaultWarlord;
    public CitadelSeam Seam => _seam;
    public RegionLayoutBase CurrentLayout => RegionLayouts.Current;
    public WarlordDef CurrentWarlordDef => WarlordDefs.ForRegion(_regionId);
    public bool IsCitadelSealed => !CurrentRuntime.CommanderDefeated;
    /// <summary>Полководец для крупной полосы HP наверху экрана (штурм или бой с ним вблизи).</summary>
    public Enemy ActiveWarlordBoss
    {
        get
        {
            Enemy w = _assaultWarlord != null && IsInstanceValid(_assaultWarlord) && _assaultWarlord.IsAlive
                ? _assaultWarlord
                : Enemies.FirstOrDefault(e => e != null && e.IsAlive && e.IsWarlord);
            if (w == null) return null;
            if (_assaultActive) return w;
            if (Player == null) return null;
            float d = w.GlobalPosition.DistanceTo(Player.GlobalPosition);
            return (w.IsAggro || d <= 26f) ? w : null;
        }
    }

    /// <summary>Определения текущего региона (ресурсы, рецепты, редкие материалы).</summary>
    public NemesisRegionDef CurrentRegion => NemesisDefs.Region(_regionId);
    public bool IsDialogueOpen => _dialogueScene != null;
    public DialogueScene ActiveDialogue => _dialogueScene;
    public int DialogueHover { get; set; } = -1;
    public float DeltaF { get; private set; }
    /// <summary>Время игры в секундах (для ветра/опасностей регионов).</summary>
    public float PlayTime { get; private set; }
    public bool ScreenshotMode { get; private set; }
    public bool SuppressSave { get; set; }

    private bool _smokeForest;
    private bool _smokeNemesis;
    private bool _nemesisSmokeDone;
    private bool _nemesisSmokeOk = true;
    private string _nemesisSmokeFail = "";
    private bool _smokeCraft;
    private bool _craftSmokeDone;
    private bool _craftSmokeOk = true;
    private string _craftSmokeFail = "";
    private bool _smokeRegions;
    private bool _regionsSmokeDone;
    private bool _regionsSmokeOk = true;
    private string _regionsSmokeFail = "";
    private bool _smokeStory;
    private bool _storySmokeDone;
    private bool _storySmokeOk = true;
    private string _storySmokeFail = "";
    private bool _smokeCutscenes;
    private bool _cutscenesSmokeDone;
    private bool _cutscenesSmokeOk = true;
    private string _cutscenesSmokeFail = "";
    private bool _smokeAudio;
    private bool _audioSmokeDone;
    private bool _audioSmokeOk = true;
    private string _audioSmokeFail = "";
    private float _smokeTimer;
    private int _smokeStage;
    private bool _smokeTerrainChecked;
    private float _smokeTerrainY;
    private int _smokeExpectedAlive;
    private CanvasLayer _uiLayer;
    private CaveScene _caveScene;
    private Node3D _regionWorld;
    private bool _prevEsc, _prevF, _prevM, _prevK;
    private float _deathTimer = -1f;
    private int _nextEnemySeed = 1;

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
            if (a == "--smoke-craft") _smokeCraft = true;
            if (a == "--smoke-regions") _smokeRegions = true;
            if (a == "--smoke-story") _smokeStory = true;
            if (a == "--smoke-cutscenes") _smokeCutscenes = true;
            if (a == "--smoke-audio") _smokeAudio = true;
        }
        ScreenshotModeActive = ScreenshotMode;
        if (_smokeForest || _smokeNemesis || _smokeCraft || _smokeRegions || _smokeStory || _smokeCutscenes || _smokeAudio) SuppressSave = true;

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

        StoryScreen = new StoryScreen();
        StoryScreen.Setup(this);
        _uiLayer.AddChild(StoryScreen);

        CraftScreen = new CraftScreen();
        CraftScreen.Setup(this);
        _uiLayer.AddChild(CraftScreen);

        CutsceneOverlay = new CutsceneOverlay();
        _uiLayer.AddChild(CutsceneOverlay);
        Cutscene = new CutsceneController(this, CutsceneOverlay);

        AddChild(new AudioDirector { Name = "Audio" });

        InitializeRegions(FixedSeed);
        RecomputeBuild();
        bool isSmoke = _smokeForest || _smokeNemesis || _smokeCraft || _smokeRegions || _smokeStory || _smokeCutscenes || _smokeAudio;
        bool hadSave = FileAccess.FileExists(SavePath);
        if (!ScreenshotMode && !isSmoke) LoadProgress();
        RecomputeBuild();
        EnterCave("", true);
        if (!ScreenshotMode && !isSmoke && !hadSave && AutoCutscenesEnabled)
        {
            // Первый запуск без сохранения: короткий пролог в пещере.
            StartCutscene(CutsceneDefs.Prologue);
        }

        if (ScreenshotMode)
        {
            SuppressSave = true;
            var director = new ScreenshotDirector();
            director.Setup(this);
            AddChild(director);
        }
        if (_smokeForest)
        {
            InitializeRegions(FixedSeed);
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
        if (_smokeCraft)
        {
            CallDeferred(nameof(RunCraftSmoke));
        }
        if (_smokeRegions)
        {
            CallDeferred(nameof(RunRegionsSmoke));
        }
        if (_smokeStory)
        {
            CallDeferred(nameof(RunStorySmoke));
        }
        if (_smokeCutscenes)
        {
            CallDeferred(nameof(RunCutscenesSmoke));
        }
        if (_smokeAudio)
        {
            CallDeferred(nameof(RunAudioSmoke));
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
            Check(CaptainRules.CampRewardFor(1) == 3 && CaptainRules.CampRewardFor(2) == 4 && CaptainRules.CampRewardFor(3) == 5, "camp reward by rank");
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
            Check(w3.Day == w2.Day && w3.Captains.Count == w2.Captains.Count, "snapshot roundtrip");
            w3.AdvanceDay();
            w2.AdvanceDay();
            Check(w3.Day == w2.Day && w3.Rng.State == w2.Rng.State, "deterministic after roundtrip");

            // 2d. Диалоги и регионы.
            DialogueScene scene = NemesisDialogue.FirstMeeting(victim, rematch: true, atCamp: false);
            Check(scene.Lines.Count >= 5 && scene.Options.Count == 3, "dialogue scene");
            Check(NemesisDefs.Regions.Length >= 4 && NemesisDefs.Region("swamp").IsImplemented && NemesisDefs.Region("highlands").IsImplemented
                && NemesisDefs.Region("underground").IsImplemented, "region framework");
            Check(RegionUnlock.RequiredLevel("swamp") == 16 && RegionUnlock.RequiredLevel("highlands") == 26 && RegionUnlock.RequiredLevel("underground") == 36, "region unlock levels (story + level)");

            // 3. Живой прогон в одном лесу: мир доводится до дня с активной битвой события (распря/схватка/вызов),
            //    затем один EnterForest: спящие участники, убийство Пожиранием, побег, активная битва по приближении.
            InitializeRegions(FixedSeed);
            for (int guard = 0; guard < 16 && !Nemesis.GetActiveEvents().Any(e => Nemesis.IsBattleEvent(e.Type) && e.Participants.Count >= 2); guard++)
            {
                Nemesis.AdvanceDay();
            }
            NemesisEventState battle = Nemesis.GetActiveEvents().FirstOrDefault(e => Nemesis.IsBattleEvent(e.Type) && e.Participants.Count >= 2);
            Check(battle != null, "battle event exists in showcase day");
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
            Enemy capEnemy = captains.FirstOrDefault(e => e.IsAlive && !e.IsWarlord && e.Captain.IsHolder && !InBattle(e, battle));
            Check(capEnemy != null, "free holder enemy exists");
            if (capEnemy != null)
            {
                int id = capEnemy.Captain.Id;
                int xpBefore = Progress.Xp;
                RareResourceDef rare = CraftingDefs.RareForArchetype(CurrentRegion, capEnemy.Captain.Archetype);
                ResourceDef campRes = CurrentRegion.CampResources.FirstOrDefault(r => r.CampId == capEnemy.Captain.CampId);
                int rareBefore = rare != null ? Wallet.Get(rare.Id) : 0;
                int campBefore = campRes != null ? Wallet.Get(campRes.Id) : 0;
                int expectedCamp = CaptainRules.CampRewardFor(capEnemy.Captain.Rank);
                capEnemy.ReceiveUnblockableDamage(999999, 0f, false, "devour");
                Check(Nemesis.Captains[id].Status == CaptainStatus.Dead, "captain died in combat");
                Check(Progress.Xp > xpBefore, "xp granted for captain");
                Check(rare == null || Wallet.Get(rare.Id) == rareBefore + 1 || capEnemy.Captain.HasTrait(TraitType.Greedy), "rare resource after kill");
                Check(campRes != null && Wallet.Get(campRes.Id) == campBefore + expectedCamp, "camp resource after holder kill");
            }

            // 3c. Побег капитана: летальный удар → отступление → побег → изменения → сцена прощания.
            Enemy fleeEnemy = Enemies.FirstOrDefault(e => e != null && e.IsAlive && e.IsCaptain && !e.IsWarlord && e.Captain.IsHolder && !InBattle(e, battle));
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
                GD.Print($"[smoke] battle: {battle.TypeRu} ({Nemesis.EventPlaceName(battle)}) -> {battle.Outcome}; fight={fightTime:0.0}s game, player xp={Progress.Xp}, wallet={Wallet.Counts.Values.Sum()}");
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

    // ===== Smoke-прогон ресурсов и крафта (headless, без сохранения) =====

    private void RunCraftSmoke()
    {
        bool ok = true;
        string fail = "";
        void Check(bool cond, string what)
        {
            if (!cond) { ok = false; fail += what + "; "; }
        }
        try
        {
            NemesisRegionDef region = CurrentRegion;
            Check(region.CampResources.Length == 5 && region.RareResources.Length == 5, "forest resource defs");

            // Чистый старт.
            Wallet.Clear();
            Equipment.Clear();
            RecomputeBuild();
            int baseInt = Build.Stats[StatType.Intellect];
            int baseStr = Build.Stats[StatType.Strength];
            int baseHp = Build.Derived.MaxHealth;
            double baseSpeed = Build.Mods.MoveSpeedMult;

            // Без ресурсов сковать нельзя.
            Check(!TryCraftItem(EquipmentSlot.Chest, CaptainArchetype.Mage), "cannot craft without resources");
            Check(Equipment.WardrobeCount == 0, "wardrobe stays empty");

            // Ресурсы и нагрудник с осколком руны (+1 Интеллект, +10% HP).
            foreach (ResourceDef res in region.CampResources) Wallet.Add(res.Id, 100);
            foreach (RareResourceDef rareRes in region.RareResources) Wallet.Add(rareRes.Id, 10);
            int hidesBefore = Wallet.Get(region.CampResources[1].Id);
            int runeBefore = Wallet.Get(region.RareResources[(int)CaptainArchetype.Mage].Id);
            Check(TryCraftItem(EquipmentSlot.Chest, CaptainArchetype.Mage), "craft chest+rune");
            Check(Equipment.Owns(EquipmentSlot.Chest, CaptainArchetype.Mage) && Equipment.IsEquipped(EquipmentSlot.Chest, CaptainArchetype.Mage), "chest equipped");
            Check(Wallet.Get(region.CampResources[1].Id) == hidesBefore - 4, "hides spent");
            Check(Wallet.Get(region.RareResources[(int)CaptainArchetype.Mage].Id) == runeBefore - 1, "rare spent");
            Check(Build.Stats[StatType.Intellect] == baseInt + 1, "chest+rune adds +1 Intellect");
            Check(Build.Derived.MaxHealth > baseHp, "max hp grows from chest");
            Check(!TryCraftItem(EquipmentSlot.Chest, CaptainArchetype.Mage), "duplicate wardrobe item blocked");

            // Оружие со сталью: +15% ближнего урона (база) и +20% силы оглушения.
            Check(TryCraftItem(EquipmentSlot.Weapon, CaptainArchetype.Knight), "craft weapon+steel");
            Check(Math.Abs(Build.Mods.MeleeDamageMult - 1.15) < 1e-6, "weapon base melee mult");
            Check(Math.Abs(Build.Mods.StaggerPowerMult - 1.2) < 1e-6, "weapon steel stagger mult");
            Check(Math.Abs(Build.Mods.MoveSpeedMult - baseSpeed) < 1e-9, "no move speed without greaves");

            // Поножи с клыком: база +4% и +6% скорости перемещения.
            Check(TryCraftItem(EquipmentSlot.Greaves, CaptainArchetype.Ranger), "craft greaves+fang");
            Check(Math.Abs(Build.Mods.MoveSpeedMult - baseSpeed * 1.04 * 1.06) < 1e-6, "greaves move speed mults");

            // Гардероб: все 30 вещей (по 1 на пару слот+архетип), 31-я невозможна.
            foreach (EquipmentSlot slot in EquipmentSlots.All)
            {
                foreach (CaptainArchetype arch in Enum.GetValues<CaptainArchetype>())
                {
                    if (!Equipment.Owns(slot, arch)) Check(TryCraftItem(slot, arch), $"craft {slot}/{arch}");
                }
            }
            Check(Equipment.WardrobeCount == 30, "wardrobe holds 30 items");
            Check(!TryCraftItem(EquipmentSlot.Weapon, CaptainArchetype.Knight), "no 31st item");

            // Смена надетого нагрудника меняет стат: Руна → Сталь (Интеллект −1, Сила +1), снятие убирает стат.
            Check(TryEquipItem(EquipmentSlot.Chest, CaptainArchetype.Knight), "equip chest+steel");
            Check(Build.Stats[StatType.Intellect] == baseInt && Build.Stats[StatType.Strength] == baseStr + 1, "chest stat switches to Strength");
            Check(TryUnequipItem(EquipmentSlot.Chest), "unequip chest");
            Check(Build.Stats[StatType.Strength] == baseStr && Build.Stats[StatType.Intellect] == baseInt, "unequip removes stat");

            // Снапшот кошелька и гардероба.
            string walletJson = JsonSerializer.Serialize(Wallet.ToSnapshot());
            ResourceWallet walletCopy = ResourceWallet.FromSnapshot(JsonSerializer.Deserialize<ResourceWalletSnapshot>(walletJson));
            Check(walletCopy.Counts.Count == Wallet.Counts.Count && walletCopy.Get(region.RareResources[0].Id) == Wallet.Get(region.RareResources[0].Id), "wallet snapshot");
            string eqJson = JsonSerializer.Serialize(Equipment.ToSnapshot());
            EquipmentState eqCopy = EquipmentState.FromSnapshot(JsonSerializer.Deserialize<EquipmentSnapshot>(eqJson));
            Check(eqCopy.WardrobeCount == Equipment.WardrobeCount && eqCopy.Owns(EquipmentSlot.Chest, CaptainArchetype.Knight) && !eqCopy.IsEquipped(EquipmentSlot.Chest, CaptainArchetype.Knight), "equipment snapshot");

            // Сетовые бонусы: 6 вещей Рыцаря → активны все три порога; снятие одной вещи оставляет 2 и 4.
            foreach (ResourceDef res in region.CampResources) Wallet.Add(res.Id, 50);
            foreach (RareResourceDef rareRes in region.RareResources) Wallet.Add(rareRes.Id, 10);
            Equipment.Clear();
            foreach (EquipmentSlot slot in EquipmentSlots.All)
            {
                Check(TryCraftItem(slot, CaptainArchetype.Knight), $"craft knight set {slot}");
            }
            Check(Build.Mods.SetKnight2 && Build.Mods.SetKnight4 && Build.Mods.SetKnight6, "knight 6-set active");
            Check(!Build.Mods.SetDuelist2 && !Build.Mods.SetRanger2 && !Build.Mods.SetMage2 && !Build.Mods.SetPriest2, "other sets inactive");
            Check(CraftingRules.ActiveSetBonuses(Equipment).Count == 3, "three knight set bonuses active");
            Check(TryUnequipItem(EquipmentSlot.Cloak), "unequip knight cloak");
            Check(Build.Mods.SetKnight2 && Build.Mods.SetKnight4 && !Build.Mods.SetKnight6, "knight 5 pieces: 2 and 4 only");
            Check(Build.Stats[StatType.Strength] == baseStr + 1, "knight chest +1 Strength only (sets add no stats)");

            // Живой лес: убийство держателя игроком даёт редкий ресурс и ресурс лагеря; чужая победа — нет.
            Wallet.Clear();
            Equipment.Clear();
            RecomputeBuild();
            InitializeRegions(FixedSeed);
            EnterForest();
            Enemy holderEnemy = Enemies.FirstOrDefault(e => e != null && e.IsCaptain && !e.IsWarlord && e.Captain.IsHolder && !e.Dormant);
            Check(holderEnemy != null, "holder spawned");
            if (holderEnemy != null)
            {
                CaptainState hc = holderEnemy.Captain;
                RareResourceDef rare = CraftingDefs.RareForArchetype(region, hc.Archetype);
                ResourceDef campRes = region.CampResources.FirstOrDefault(r => r.CampId == hc.CampId);
                int expectedRare = CaptainRules.RareDropFor(hc);
                int expectedCamp = CaptainRules.CampRewardFor(hc.Rank);
                int rareBefore = rare != null ? Wallet.Get(rare.Id) : 0;
                int campBefore = campRes != null ? Wallet.Get(campRes.Id) : 0;
                holderEnemy.ReceiveUnblockableDamage(999999, 0f, false, "devour");
                Check(rare != null && Wallet.Get(rare.Id) == rareBefore + expectedRare, "rare drop on player kill");
                Check(campRes != null && Wallet.Get(campRes.Id) == campBefore + expectedCamp, "camp resource for holder kill");
                Check(campRes != null && Wallet.Get(campRes.Id) == 3, "rank-1 holder gives 3 camp resource");
                Check(RareDropName(rare), "rare resource has name");
            }
            Enemy rivalEnemy = Enemies.FirstOrDefault(e => e != null && e.IsAlive && e.IsCaptain && !e.IsWarlord && e.Captain.IsHolder && !e.Dormant);
            Check(rivalEnemy != null, "second holder spawned");
            if (rivalEnemy != null)
            {
                int totalBefore = Wallet.Counts.Values.Sum();
                rivalEnemy.ReceiveFoeProjectile(999999, "melee");
                Check(!rivalEnemy.IsAlive || !rivalEnemy.KilledByPlayer, "rival kill is not by player");
                Check(Wallet.Counts.Values.Sum() == totalBefore, "no rewards for rival kill");
            }
            CloseDialogue();
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        catch (Exception ex)
        {
            ok = false;
            fail += "exception: " + ex.Message + " @ " + ex.StackTrace?.Split('\n').FirstOrDefault();
        }
        _craftSmokeOk = ok;
        _craftSmokeFail = fail;
        _craftSmokeDone = true;
    }

    private static bool RareDropName(RareResourceDef rare) => rare != null && !string.IsNullOrEmpty(rare.NameRu);

    // ===== Smoke-прогон регионов, полководцев и вторичных точек =====

    private void RunRegionsSmoke()
    {
        bool ok = true;
        string fail = "";
        void Check(bool cond, string what)
        {
            if (!cond) { ok = false; fail += what + "; "; }
        }
        try
        {
            Progress.Restore(1, 0);
            Wallet.Clear();
            Equipment.Clear();
            InitializeRegions(FixedSeed);
            Check(NemesisDefs.Regions.Length == 4, "4 regions");
            Check(RegionLayouts.All.Length == 4, "4 layouts");
            Check(SwampRegionLayout.Instance.Hazards.Length == 5 && SwampRegionLayout.Instance.EnemyAggroMult < 0.8f, "swamp hazards + fog");
            Check(HighlandsRegionLayout.Instance.HighGroundDamageBonus > 0.1f && HighlandsRegionLayout.Instance.HasWindGusts, "highlands height bonus + wind");
            Check(UndergroundRegionLayout.Instance.Rooms.Count >= 20 && UndergroundRegionLayout.Instance.Corridors.Any(c => c.IsRamp)
                && UndergroundRegionLayout.Instance.Hazards.Length == 3, "underground tunnel network + rockfalls");
            Check(!IsRegionUnlocked("swamp") && !IsRegionUnlocked("highlands") && !IsRegionUnlocked("underground"), "locked at level 1");
            Check(!TravelFromCave("swamp"), "cannot travel to locked swamp");
            Check(CurrentRegionId == "forest", "stays in forest when locked");

            Progress.Restore(16, Progression.TotalXpForLevel(16));
            Check(!IsRegionUnlocked("swamp"), "swamp at 16 still needs forest seal");
            Story.AddFlag(StoryRules.UnlockFlag("swamp"));
            Check(IsRegionUnlocked("swamp") && !IsRegionUnlocked("highlands"), "swamp unlocked at 16 + seal, highlands locked");
            Progress.Restore(26, Progression.TotalXpForLevel(26));
            Check(!IsRegionUnlocked("highlands"), "highlands at 26 still needs swamp seal");
            Story.AddFlag(StoryRules.UnlockFlag("highlands"));
            Check(IsRegionUnlocked("highlands") && !IsRegionUnlocked("underground"), "highlands unlocked at 26 + seal");
            Progress.Restore(36, Progression.TotalXpForLevel(36));
            Check(!IsRegionUnlocked("underground"), "underground at 36 still needs highlands seal");
            Story.AddFlag(StoryRules.UnlockFlag("underground"));
            Check(IsRegionUnlocked("underground"), "underground unlocked at 36 + seal");
            Progress.Restore(50, Progression.TotalXpForLevel(50));
            Check(IsRegionUnlocked("underground"), "underground stays unlocked at 50");
            Check(Progress.Level == 50 && Progress.TotalPoints == 49, "level 50 gives 49 points");

            // Время: у каждого региона свой день; переход = отдых в целевом регионе; старый регион заморожен.
            int forestDay0 = _regions["forest"].World.Day;
            Check(_regions["swamp"].World.Day == 1 && _regions["highlands"].World.Day == 1 && _regions["underground"].World.Day == 1, "fresh regions day 1");
            Check(TravelFromCave("swamp"), "travel to swamp");
            Check(CurrentRegionId == "swamp" && RegionLayouts.Current.RegionId == "swamp", "current region swamp");
            Check(_regions["swamp"].World.Day == 2, "travel rests destination (day 2)");
            Check(_regions["forest"].World.Day == forestDay0, "left region frozen (forest unchanged)");
            Check(_regions["highlands"].World.Day == 1, "untouched region frozen");
            Check(TravelFromCave("highlands"), "travel to highlands");
            Check(_regions["highlands"].World.Day == 2 && _regions["swamp"].World.Day == 2, "only destination advances");
            Check(TravelFromCave("underground"), "travel to underground");
            Check(_regions["underground"].World.Day == 2 && _regions["highlands"].World.Day == 2, "only destination advances 2");

            // Вход в регион: враги, цитадель, полководец, масштаб врагов.
            Check(TravelFromCave("highlands"), "back to highlands");
            int highDay = _regions["highlands"].World.Day;
            EnterRegion("highlands");
            Check(Screen == GameScreen.Forest && Player != null, "entered highlands world");
            Check(RegionLayouts.Current.RegionId == "highlands", "current layout highlands");
            Enemy warlord = Enemies.FirstOrDefault(e => e != null && e.IsWarlord);
            Check(warlord != null && warlord.Captain != null && warlord.Captain.IsWarlord, "warlord spawned in citadel");
            Check(Enemies.Count(e => e != null && e.IsCaptain && e.IsWarlord) == 1, "single warlord");
            Check(Enemies.Count(e => e != null && !e.IsCaptain && e.SpawnKey >= 0 && e.SpawnKey < 100) == 53, "53 camp enemies spawned (2.5x)");
            Check(Enemies.Any(e => e != null && !e.IsCaptain && e.SpawnKey == 100) && Enemies.Any(e => e != null && !e.IsCaptain && e.SpawnKey == 101), "citadel guards spawned");
            Enemy reg = Enemies.FirstOrDefault(e => e != null && !e.IsCaptain && e.SpawnKey >= 0 && e.SpawnKey < 100);
            Check(reg != null && Math.Abs(reg.MaxHealth - reg.Def.MaxHealth * CraftingDefs.EnemyHealthMult(2)) < 0.01, "highlands enemy HP scaled (T3 x1.75)");
            Check(reg != null && Math.Abs(reg.RegionDamageMult - CraftingDefs.EnemyDamageMult(2)) < 0.001, "highlands enemy damage scaled (T3 x1.5)");

            // Штурм цитадели: отдельный квест, печать «шва», капитаны лагерей и орда, затем победа.
            Check(!CurrentRuntime.AssaultArmed && !StartCitadelAssault(), "assault cannot start without plan");
            Check(ToggleAssaultPlan() && CurrentRuntime.AssaultArmed, "assault plan armed in cave");
            WarlordDef highDef = WarlordDefs.ForRegion("highlands");
            Check(highDef.Abilities.Length >= 5 && highDef.Abilities.Length <= 6 && highDef.Abilities.Select(a => a.Id).Distinct().Count() == highDef.Abilities.Length, "warlord has 5-6 unique abilities");
            Check(highDef.Horde.Length == 30 && highDef.Horde.All(id => EnemyArchetypes.Exists(id)) && highDef.Horde.Distinct().Count() >= 6, "warlord horde varied");
            Check(StartCitadelAssault(), "assault started");
            Check(IsAssaultActive && Seam != null && Seam.Sealed && Seam.AssaultActive, "seam sealed for assault");
            Check(warlord != null && warlord.InAssault, "warlord leads assault");
            int hordeNow = Enemies.Count(e => e != null && !e.IsCaptain && e.InAssault && e.CampId == CurrentLayout.Citadel.Id);
            int capsNow = Enemies.Count(e => e != null && e.IsCaptain && !e.IsWarlord && e.InAssault);
            Check(hordeNow >= 31 && capsNow >= 1, $"assault horde and camp captains present ({hordeNow}/{capsNow})");
            var (clx, clz) = ClampAssaultArena(new Vector3(CurrentLayout.Citadel.X + 200f, 0f, CurrentLayout.Citadel.Z), 1f);
            Check(Math.Abs(clx - CurrentLayout.Citadel.X) <= RegionLayoutBase.CitadelArenaClamp + 0.01f, "assault arena clamps player");
            Check(Player != null && Seam != null && Player.GlobalPosition.DistanceTo(Seam.GateWorld) < RegionLayoutBase.CitadelRadius, "player teleported inside sealed citadel");
            Check(CurrentInteractHint().Contains("полководца") || IsAssaultActive, "assault active objective hint");

            // Полководец: не бежит и погибает со 100% шансом; награда и флаг; шов открывается, капитаны возвращаются.
            if (warlord != null)
            {
                int xpBefore = Progress.Xp;
                int walletBefore = Wallet.Counts.Values.Sum();
                warlord.DebugSetHealth(1);
                warlord.ReceiveUnblockableDamage(999999, 0f, false, "melee");
                Check(!IsInstanceValid(warlord) || !warlord.IsAlive, "warlord died");
                Check(!warlord.IsRetreating, "warlord never retreats");
                Check(CurrentRuntime.CommanderDefeated, "commander defeated flag set");
                Check(DefeatedCommanderCount == 1, "one commander defeated");
                Check(Progress.Xp > xpBefore, "warlord grants xp");
                Check(Wallet.Counts.Values.Sum() > walletBefore, "warlord grants rare resources");
                Check(!IsAssaultActive && !CurrentRuntime.AssaultArmed, "assault ended after victory");
                Check(Seam != null && !Seam.Sealed && !Seam.AssaultActive, "seam opened after victory");
                Check(Enemies.Count(e => e != null && !e.IsCaptain && e.InAssault) == 0, "assault horde dispersed");
                Check(Enemies.Count(e => e != null && e.IsCaptain && !e.IsWarlord && e.InAssault) == 0, "camp captains returned from assault");
            }

            // Вторичные точки: испытание, алтарь (+1 к стату навсегда), тайник (+ресурсы).
            RegionRuntime rt = CurrentRuntime;
            SecondaryPointDef trial = RegionLayouts.Current.SecondaryPoints.First(p => p.Kind == SecondaryKind.Trial);
            SecondaryPointDef altar = RegionLayouts.Current.SecondaryPoints.First(p => p.Kind == SecondaryKind.Altar);
            SecondaryPointDef cache = RegionLayouts.Current.SecondaryPoints.First(p => p.Kind == SecondaryKind.Cache);
            int strBefore = Build.Stats[StatType.Strength];
            RareResourceDef highRare = CurrentRegion.RareResources[(int)WarlordDefs.ForRegion("highlands").Archetype];
            int trialRareBefore = highRare != null ? Wallet.Get(highRare.Id) : 0;
            InteractSecondaryPoint(trial);
            Check(_trialEnemies.Count == 8, "trial spawns 8 enemies (2.5x)");
            Check(_trialEnemies.Select(e => e.Def.Id).Distinct().Count() >= 5, "trial enemies are varied");
            foreach (Enemy te in _trialEnemies.ToList()) te.ReceiveUnblockableDamage(999999, 0f, false, "melee");
            Check(rt.TrialDone, "trial done after clearing");
            Check(highRare != null && Wallet.Get(highRare.Id) >= trialRareBefore + 2, "trial rare reward");
            InteractSecondaryPoint(altar);
            Check(rt.AltarDone, "altar done");
            Check(Build.Stats[StatType.Strength] == strBefore + 1, "altar grants permanent +1 Strength in highlands");
            int walletBeforeCache = Wallet.Counts.Values.Sum();
            InteractSecondaryPoint(cache);
            Check(rt.CacheDone && Wallet.Counts.Values.Sum() >= walletBeforeCache + 8, "cache gives resources");
            int afterCache = Wallet.Counts.Values.Sum();
            InteractSecondaryPoint(cache);
            Check(Wallet.Counts.Values.Sum() == afterCache, "cache is one-time");

            // Возврат в лес: день леса сдвигается только при переходе, хайлендс заморожен.
            EnterCave("smoke");
            Check(TravelFromCave("forest"), "back to forest");
            Check(_regions["forest"].World.Day == forestDay0 + 1, "return travel rests forest");
            Check(_regions["highlands"].World.Day == highDay, "left highlands frozen");
            EnterRegion("forest");
            Check(Screen == GameScreen.Forest && RegionLayouts.Current.RegionId == "forest", "entered forest");
            Check(Enemies.Any(e => e != null && e.IsWarlord), "forest citadel warlord exists");
            Check(Enemies.Any(e => e != null && !e.IsCaptain && e.SpawnKey >= 100 && e.SpawnKey < 110), "forest citadel guards exist");

            // Тоннели: сеть на трёх горизонтах, полководец на среднем, глубинный масштаб врагов.
            EnterCave("smoke");
            Check(TravelFromCave("underground"), "travel to underground");
            EnterRegion("underground");
            Check(Screen == GameScreen.Forest && RegionLayouts.Current.RegionId == "underground", "entered underground tunnel network");
            Check(Enemies.Any(e => e != null && e.IsWarlord && Math.Abs(e.GlobalPosition.Y - (-3.2f + 0.08f)) < 0.5f), "underground warlord on middle level");
            Enemy deepEnemy = Enemies.FirstOrDefault(e => e != null && !e.IsCaptain && e.CampId == "under_crypt" && e.GlobalPosition.Y < -5f);
            Check(deepEnemy != null && deepEnemy.RegionHealthMult > CraftingDefs.EnemyHealthMult(3) * 1.25f, "underground deep enemy scaled ×1.3");
            Check(RegionLayouts.Current.Height(0f, -44f) > RegionLayouts.Current.Height(-40f, 36f) + 5f, "tunnel depth levels differ");
            GD.Print($"[smoke] regions: days forest={_regions["forest"].World.Day} swamp={_regions["swamp"].World.Day} highlands={_regions["highlands"].World.Day} underground={_regions["underground"].World.Day}, commanders={DefeatedCommanderCount}/4");
            CloseDialogue();
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        catch (Exception ex)
        {
            ok = false;
            fail += "exception: " + ex.Message + " @ " + ex.StackTrace?.Split('\n').FirstOrDefault();
        }
        _regionsSmokeOk = ok;
        _regionsSmokeFail = fail;
        _regionsSmokeDone = true;
    }

    // ===== Smoke-прогон сюжета «Право клыка» (headless, без сохранения) =====

    private void RunStorySmoke()
    {
        bool ok = true;
        string fail = "";
        void Check(bool cond, string what)
        {
            if (!cond) { ok = false; fail += what + "; "; }
        }
        void TeleportNear(float x, float z)
        {
            if (Player == null) return;
            RegionLayoutBase layout = RegionLayouts.Current;
            float pz = z + 1.2f;
            Player.DebugTeleport(new Vector3(x, layout.Height(x, pz) + 0.3f, pz), Mathf.Pi, 0f);
        }
        bool PlayPoint(string pointId, string optionId)
        {
            StoryPointDef point = null;
            foreach (StoryPointDef sp in RegionLayouts.Current.StoryPoints)
            {
                if (sp.Id == pointId) { point = sp; break; }
            }
            Check(point != null, "point exists " + pointId);
            if (point == null) return false;
            TeleportNear(point.X, point.Z);
            string hint = CurrentInteractHint();
            Check(hint.StartsWith("F —"), "story hint " + pointId + " (" + hint + ")");
            Check(DebugInteractStoryPoint(pointId), "interact " + pointId);
            Check(IsDialogueOpen, "scene opened " + pointId);
            if (!IsDialogueOpen) return false;
            DialogueScene scene = ActiveDialogue;
            if (!string.IsNullOrEmpty(optionId))
            {
                Check(scene.HasStoryChoice && scene.Options.Count == 2, "choice scene " + pointId);
                DialogueOption opt = scene.Options.FirstOrDefault(o => o.StoryOptionId == optionId);
                Check(opt != null, "choice option " + pointId + "/" + optionId);
                if (opt == null) { CloseDialogue(); return false; }
                ChooseDialogueOption(opt);
                Check(!IsDialogueOpen && Story.HasChoice(pointId), "choice recorded " + pointId);
            }
            else
            {
                Check(scene.Options.Count >= 1, "continue option " + pointId);
                if (scene.Options.Count > 0) ChooseDialogueOption(scene.Options[0]);
                Check(!IsDialogueOpen, "scene closed " + pointId);
            }
            return true;
        }
        void KillWarlord()
        {
            // Штурм цитадели: отдельный квест — активируем план и начинаем бой через «шов».
            CurrentRuntime.AssaultArmed = true;
            Check(StartCitadelAssault(), "assault started in " + _regionId);
            Enemy w = Enemies.FirstOrDefault(e => e != null && e.IsAlive && e.IsWarlord);
            Check(w != null, "warlord present in " + _regionId);
            if (w != null) w.ReceiveUnblockableDamage(999999, 0f, false, "melee");
            Check(!IsAssaultActive && Enemies.Count(e => e != null && e.IsCaptain && !e.IsWarlord && e.InAssault) == 0, "assault ended and captains returned in " + _regionId);
        }
        void DoTrial()
        {
            SecondaryPointDef trial = RegionLayouts.Current.SecondaryPoints.First(p => p.Kind == SecondaryKind.Trial);
            TeleportNear(trial.X, trial.Z);
            InteractSecondaryPoint(trial);
            Check(_trialEnemies.Count == 8, "trial guards " + _regionId);
            foreach (Enemy te in _trialEnemies.ToList()) te.ReceiveUnblockableDamage(999999, 0f, false, "melee");
            Check(CurrentRuntime.TrialDone, "trial done " + _regionId);
        }
        void DoSecondary(SecondaryKind kind)
        {
            SecondaryPointDef pt = RegionLayouts.Current.SecondaryPoints.First(p => p.Kind == kind);
            TeleportNear(pt.X, pt.Z);
            InteractSecondaryPoint(pt);
        }
        try
        {
            Progress.Restore(1, 0);
            InitializeRegions(FixedSeed);
            Wallet.Clear();
            Equipment.Clear();
            Check(Story.Stage == 0, "story starts at 0");
            Check(StoryDefs.StageCount == 14 && StoryDefs.Quests.Count == 4 && StoryDefs.Choices.Count == 8, "story content counts");
            Check(!IsRegionUnlocked("swamp"), "swamp locked at level 1");

            // ===== Лес =====
            EnterRegion("forest");
            Check(Screen == GameScreen.Forest, "entered forest");
            Check(Story.Stage == 1, "forest entered advances stage: " + Story.Stage);
            PlayPoint("forest_waystone", "take");
            Check(Story.Stage == 2, "waystone advances to warlord stage: " + Story.Stage);
            PlayPoint("forest_offering", "mend");
            Check(Story.HasChoice("forest_offering"), "offering choice recorded");
            DoTrial();
            Check(Story.HasFlag(StoryRules.SecondaryFlag("forest", SecondaryKind.Trial)), "forest trial flag");
            KillWarlord();
            Check(CurrentRuntime.CommanderDefeated, "forest warlord defeated");
            Check(Story.Stage == 3, "forest warlord advances stage: " + Story.Stage);
            Check(Story.CompletedQuests.Contains("forest_line"), "forest regional line completed");
            PlayPoint("forest_charter", "");
            Check(Story.Stage == 4, "forest charter advances stage: " + Story.Stage);
            Check(Story.HasFlag(StoryRules.UnlockFlag("swamp")), "swamp seal opened");
            Progress.Restore(15, Progression.TotalXpForLevel(15));
            RecomputeBuild();
            Check(!IsRegionUnlocked("swamp"), "swamp still needs level 16");
            Check(!TravelFromCave("swamp"), "cannot travel to swamp at level 15");
            Progress.Restore(16, Progression.TotalXpForLevel(16));
            RecomputeBuild();
            Check(IsRegionUnlocked("swamp"), "swamp unlocked at 16 with story seal");

            // ===== Болото =====
            EnterCave("smoke");
            Check(TravelFromCave("swamp"), "travel to swamp");
            EnterRegion("swamp");
            Check(Story.Stage == 5, "swamp entered advances stage: " + Story.Stage);
            PlayPoint("swamp_charter", "take");
            Check(Story.Stage == 6, "swamp charter advances stage: " + Story.Stage);
            PlayPoint("swamp_offering", "leave");
            DoTrial();
            DoSecondary(SecondaryKind.Altar);
            Check(CurrentRuntime.AltarDone && Story.HasFlag(StoryRules.SecondaryFlag("swamp", SecondaryKind.Altar)), "swamp altar flag");
            KillWarlord();
            Check(Story.Stage == 7, "swamp warlord advances stage: " + Story.Stage);
            Check(Story.HasFlag(StoryRules.UnlockFlag("highlands")), "highlands seal opened");
            Check(Story.CompletedQuests.Contains("swamp_line"), "swamp regional line completed");
            Progress.Restore(25, Progression.TotalXpForLevel(25));
            RecomputeBuild();
            Check(!IsRegionUnlocked("highlands"), "highlands still needs level 26");
            Progress.Restore(26, Progression.TotalXpForLevel(26));
            RecomputeBuild();
            Check(IsRegionUnlocked("highlands"), "highlands unlocked at 26 with story seal");

            // ===== Нагорье =====
            EnterCave("smoke");
            Check(TravelFromCave("highlands"), "travel to highlands");
            EnterRegion("highlands");
            Check(Story.Stage == 8, "highlands entered advances stage: " + Story.Stage);
            PlayPoint("high_charter", "tear");
            Check(Story.Stage == 9, "highlands charter advances stage: " + Story.Stage);
            PlayPoint("high_offering", "take");
            DoTrial();
            DoSecondary(SecondaryKind.Cache);
            Check(CurrentRuntime.CacheDone && Story.HasFlag(StoryRules.SecondaryFlag("highlands", SecondaryKind.Cache)), "highlands cache flag");
            KillWarlord();
            Check(Story.Stage == 10, "highlands warlord advances stage: " + Story.Stage);
            Check(Story.HasFlag(StoryRules.UnlockFlag("underground")), "underground seal opened");
            Check(Story.CompletedQuests.Contains("high_line"), "highlands regional line completed");
            Progress.Restore(35, Progression.TotalXpForLevel(35));
            RecomputeBuild();
            Check(!IsRegionUnlocked("underground"), "underground still needs level 36");
            Progress.Restore(36, Progression.TotalXpForLevel(36));
            RecomputeBuild();
            Check(IsRegionUnlocked("underground"), "underground unlocked at 36 with story seal");

            // ===== Тоннели =====
            EnterCave("smoke");
            Check(TravelFromCave("underground"), "travel to underground");
            EnterRegion("underground");
            Check(Story.Stage == 11, "underground entered advances stage: " + Story.Stage);
            PlayPoint("under_charter", "tear");
            Check(Story.Stage == 12, "underground charter advances stage: " + Story.Stage);
            PlayPoint("under_offering", "leave");
            DoTrial();
            DoSecondary(SecondaryKind.Altar);
            Check(CurrentRuntime.AltarDone && Story.HasFlag(StoryRules.SecondaryFlag("underground", SecondaryKind.Altar)), "underground altar flag");
            KillWarlord();
            Check(Story.Stage == 13, "final warlord advances stage: " + Story.Stage);
            Check(Story.CompletedQuests.Contains("under_line"), "underground regional line completed");
            Check(!Story.FinaleSeen, "finale not seen before last seal");
            PlayPoint("under_throne", "");
            Check(Story.Stage == 14, "last seal completes main chain: " + Story.Stage);
            Check(Story.FinaleSeen, "finale marked");
            Check(Story.EpilogueVariant == "fang", "epilogue variant fang: " + Story.EpilogueVariant);
            StoryRules.ToneCounts(Story, out int fang, out int root);
            Check(fang == 5 && root == 3, $"tone counts 5/3 ({fang}/{root})");
            Check(Story.Chronicle.Count == 14, "chronicle has 14 entries: " + Story.Chronicle.Count);
            Check(Story.ChoiceNotes.Count == 8, "choice notes 8: " + Story.ChoiceNotes.Count);
            Check(StoryTexts.RegionEpilogueLines(Story).Length == 4, "region epilogues 4");
            Check(StoryRules.QuestProgress(Story, StoryDefs.Quests[0]) == 4, "forest quest 4/4");

            // Летопись в пещере.
            EnterCave("smoke");
            OpenStory();
            Check(IsStoryOpen && !CaveMenu.Visible, "story screen opens in cave");
            CloseStory();
            Check(!IsStoryOpen && CaveMenu.Visible, "story screen closes back to cave menu");

            // Снапшот и миграция по старым уровням.
            string json = JsonSerializer.Serialize(Story);
            StoryState back = JsonSerializer.Deserialize<StoryState>(json);
            StoryRules.Normalize(back);
            Check(back != null && back.Stage == 14 && back.Choices.Count == 8 && back.FinaleSeen && back.EpilogueVariant == "fang", "story snapshot roundtrip");
            StoryState legacy = new StoryState();
            StoryRules.ApplyLegacyUnlocks(legacy, 20);
            StoryRules.Normalize(legacy);
            Check(IsLegacyUnlocked(legacy, "swamp", 20) && !IsLegacyUnlocked(legacy, "highlands", 20), "legacy level 20 unlocks swamp only");
            StoryRules.ApplyLegacyUnlocks(legacy, 30);
            StoryRules.Normalize(legacy);
            Check(IsLegacyUnlocked(legacy, "highlands", 30), "legacy level 30 unlocks highlands");
            StoryRules.ApplyLegacyUnlocks(legacy, 40);
            StoryRules.Normalize(legacy);
            Check(IsLegacyUnlocked(legacy, "underground", 40), "legacy level 40 unlocks underground");
            GD.Print($"[smoke] story: stages={Story.Stage}/{StoryDefs.StageCount}, choices={Story.Choices.Count}, variant={Story.EpilogueVariant}, quests={Story.CompletedQuests.Count}/4");
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        catch (Exception ex)
        {
            ok = false;
            fail += "exception: " + ex.Message + " @ " + (ex.StackTrace != null ? ex.StackTrace.Split('\n').FirstOrDefault() : "");
        }
        _storySmokeOk = ok;
        _storySmokeFail = fail;
        _storySmokeDone = true;
    }

    private static bool IsLegacyUnlocked(StoryState state, string regionId, int level)
    {
        return RegionUnlock.IsUnlocked(regionId, level, state);
    }

    public override void _Process(double delta)
    {
        DeltaF = (float)delta;
        PlayTime += (float)delta;
        TickHitStop();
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
        if (_smokeCraft)
        {
            if (_craftSmokeDone)
            {
                _craftSmokeDone = false;
                GD.Print($"[smoke] craft ok={_craftSmokeOk}{(_craftSmokeOk ? "" : " fail=" + _craftSmokeFail)}");
                GetTree().Quit(_craftSmokeOk ? 0 : 1);
            }
            return;
        }
        if (_smokeRegions)
        {
            if (_regionsSmokeDone)
            {
                _regionsSmokeDone = false;
                GD.Print($"[smoke] regions ok={_regionsSmokeOk}{(_regionsSmokeOk ? "" : " fail=" + _regionsSmokeFail)}");
                GetTree().Quit(_regionsSmokeOk ? 0 : 1);
            }
            return;
        }
        if (_smokeStory)
        {
            if (_storySmokeDone)
            {
                _storySmokeDone = false;
                GD.Print($"[smoke] story ok={_storySmokeOk}{(_storySmokeOk ? "" : " fail=" + _storySmokeFail)}");
                GetTree().Quit(_storySmokeOk ? 0 : 1);
            }
            return;
        }
        if (_smokeCutscenes)
        {
            if (_cutscenesSmokeDone)
            {
                _cutscenesSmokeDone = false;
                GD.Print($"[smoke] cutscenes ok={_cutscenesSmokeOk}{(_cutscenesSmokeOk ? "" : " fail=" + _cutscenesSmokeFail)}");
                GetTree().Quit(_cutscenesSmokeOk ? 0 : 1);
            }
            return;
        }
        if (_smokeAudio)
        {
            if (_audioSmokeDone)
            {
                _audioSmokeDone = false;
                GD.Print($"[smoke] audio ok={_audioSmokeOk}{(_audioSmokeOk ? "" : " fail=" + _audioSmokeFail)}");
                GetTree().Quit(_audioSmokeOk ? 0 : 1);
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

        if (IsCutsceneActive)
        {
            bool skipHeld = Input.IsKeyPressed(Key.Space) || Input.IsKeyPressed(Key.Enter) || Input.IsKeyPressed(Key.Escape);
            bool skip = skipHeld && !_prevCutsceneSkipHeld;
            _prevCutsceneSkipHeld = skipHeld;
            // Сглаживаем края клавиш, чтобы после катсцены не сработало удержание (Esc/F/M/...).
            _prevEsc = Input.IsKeyPressed(Key.Escape);
            _prevF = Input.IsKeyPressed(Key.F);
            _prevM = Input.IsKeyPressed(Key.M);
            _prevK = Input.IsKeyPressed(Key.K);
            _prevN = Input.IsKeyPressed(Key.N);
            _prevL = Input.IsKeyPressed(Key.L);
            Cutscene.Tick(DeltaF, skip);
            return;
        }
        _prevCutsceneSkipHeld = false;

        bool esc = Input.IsKeyPressed(Key.Escape);
        bool f = Input.IsKeyPressed(Key.F);
        bool m = Input.IsKeyPressed(Key.M);
        bool n = Input.IsKeyPressed(Key.N);
        bool k = Input.IsKeyPressed(Key.K);
        bool l = Input.IsKeyPressed(Key.L);
        bool escPressed = esc && !_prevEsc;
        bool fPressed = f && !_prevF;
        bool mPressed = m && !_prevM;
        bool nPressed = n && !_prevN;
        bool kPressed = k && !_prevK;
        bool lPressed = l && !_prevL;
        bool tPressed = Input.IsKeyPressed(Key.T);
        _prevEsc = esc;
        _prevF = f;
        _prevM = m;
        _prevN = n;
        _prevK = k;
        _prevL = l;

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
                // Авто-отдых после гибели тролля: день сменяется в текущем регионе, враги возрождаются.
                NemesisWorld world = Nemesis;
                DayReport report = world.AdvanceDay();
                ResetCurrentRegionAfterRest();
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
            if (!IsDialogueOpen && Player.State != PlayerState.Dead && !ScreenshotMode && !ScreenshotInvulnerable)
            {
                UpdateRegionHazards(DeltaF);
            }
            if (fPressed && Player.State != PlayerState.Dead)
            {
                RegionLayoutBase layout = RegionLayouts.Current;
                float d = new Vector2(Player.GlobalPosition.X - layout.ExitX, Player.GlobalPosition.Z - layout.ExitZ).Length();
                if (d <= layout.ExitInteractRadius + 1.5f)
                {
                    RetreatFromForest($"Вы вернулись в логово из «{layout.NameRu}».");
                    return;
                }
                if (!_assaultActive && NearCitadelSeam())
                {
                    if (CurrentRuntime.AssaultArmed) StartCitadelAssault();
                    else Hud.PushMessage("Цитадель запечатана. Активируйте «Штурм цитадели» в пещере.", Palette.Hex("#ffb37a"), 2.4f);
                    return;
                }
                StoryPointDef storyNear = FindNearbyStoryPoint();
                if (storyNear != null)
                {
                    InteractStoryPoint(storyNear);
                    return;
                }
                SecondaryPointDef near = FindNearbySecondaryPoint();
                if (near != null)
                {
                    InteractSecondaryPoint(near);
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
        else if (IsStoryOpen)
        {
            if (escPressed || lPressed) CloseStory();
        }
        else if (IsCraftOpen)
        {
            if (escPressed || kPressed) CloseCraft();
        }
    }

    private string _pendingDeathNote = "";
    private bool _prevN;
    private bool _prevL;
    private float[] _hazardTimers = Array.Empty<float>();
    private bool[] _hazardWarned = Array.Empty<bool>();
    private bool[] _hazardHit = Array.Empty<bool>();
    private float _hazardDamageAccum;
    private float _bogMsgCd;
    private bool _wasWindActive;

    // ===== Nemesis: регионы, отдых, новая игра =====

    private RegionRuntime CurrentRuntime => _regions[_regionId];

    private static int SeedForRegion(int baseSeed, int tier) => baseSeed + tier * 1009;

    /// <summary>Создаёт независимые Nemesis-миры всех четырёх регионов (у каждого свой день и события).</summary>
    public void InitializeRegions(int baseSeed)
    {
        _regions.Clear();
        for (int i = 0; i < NemesisDefs.Regions.Length; i++)
        {
            NemesisRegionDef def = NemesisDefs.Regions[i];
            var rt = new RegionRuntime
            {
                RegionId = def.Id,
                World = NemesisWorld.CreateNew(SeedForRegion(baseSeed, i), def.Id),
                SpawnDay = 0,
            };
            _regions[def.Id] = rt;
        }
        _regionId = "forest";
        RegionLayouts.SetRegion(_regionId);
        _trialEnemies.Clear();
        Story = new StoryState();
    }

    public bool IsRegionUnlocked(string regionId) => RegionUnlock.IsUnlocked(regionId, Progress.Level, Story);

    public int DefeatedCommanderCount
    {
        get
        {
            int n = 0;
            foreach (RegionRuntime rt in _regions.Values) if (rt.CommanderDefeated) n++;
            return n;
        }
    }

    /// <summary>Переход в другой регион из пещеры: время старого региона замораживается, в новом начинается отдых (новый день).</summary>
    public bool TravelFromCave(string regionId)
    {
        if (!_regions.ContainsKey(regionId)) return false;
        NemesisRegionDef def = NemesisDefs.Region(regionId);
        if (!IsRegionUnlocked(regionId))
        {
            CaveMenu.Note = RegionUnlock.GateHint(regionId, Progress.Level, Story);
            CaveMenu.QueueRedraw();
            return false;
        }
        if (regionId == _regionId)
        {
            return true;
        }
        _regionId = regionId;
        RegionLayouts.SetRegion(regionId);
        RegionRuntime rt = _regions[regionId];
        rt.Visited = true;
        DayReport report = rt.World.AdvanceDay();
        ResetCurrentRegionAfterRest();
        RecomputeBuild();
        CaveMenu.Note = $"Переход: «{def.NameRu}». День {rt.World.Day} — тролль отдохнул у костра.";
        Hud.PushMessage($"Новый край: {def.NameRu}. День {rt.World.Day}.", Palette.Hex("#ffd98a"), 2.6f);
        SaveProgress();
        CaveMenu.QueueRedraw();
        return true;
    }

    private void ResetCurrentRegionAfterRest()
    {
        RegionRuntime rt = CurrentRuntime;
        rt.DeadSpawnKeys.Clear();
        rt.TalkedCaptains.Clear();
        rt.SpawnDay = Nemesis.Day;
    }

    /// <summary>Начисление опыта с уведомлениями об уровнях и открытии новых регионов по уровню.</summary>
    private int GrantXp(int xp)
    {
        int oldLevel = Progress.Level;
        int gained = Progress.AddXp(xp);
        if (gained > 0)
        {
            Tree.SetTotalPoints(Progress.TotalPoints);
            Hud.PushMessage($"Уровень {Progress.Level}! Очки прокачки — в пещере.", Palette.Hex("#ffd98a"), 2.6f);
            if (Player != null) Player.AddFocus(10 * gained);
            foreach (NemesisRegionDef def in NemesisDefs.Regions)
            {
                if (def.Id == "forest") continue;
                if (oldLevel < def.UnlockLevel && Progress.Level >= def.UnlockLevel && IsRegionUnlocked(def.Id))
                {
                    Hud.PushMessage(StoryDefs.UnlockToast(def.Id, Progress.Level), Palette.Hex("#8fd88f"), 4.0f);
                }
            }
        }
        return gained;
    }

    /// <summary>Отдых в пещере: день сменяется в текущем регионе, капитаны действуют, враги возрождаются.</summary>
    public DayReport RestInCave()
    {
        DayReport report = Nemesis.AdvanceDay();
        ResetCurrentRegionAfterRest();
        CaveMenu.Note = $"День {Nemesis.Day}. Тролль отдохнул у костра ({CurrentRegion.NameRu}).";
        SaveProgress();
        CaveMenu.QueueRedraw();
        Hud.PushMessage($"Наступил день {Nemesis.Day}", Palette.Hex("#c8b680"), 1.2f);
        return report;
    }

    public void StartNewGame()
    {
        Progress.Reset();
        Tree.Respec();
        Wallet.Clear();
        Equipment.Clear();
        InitializeRegions(NextSeed());
        RecomputeBuild();
        SaveProgress();
        EnterCave("Новая игра. Лес людей снова ждёт своего хозяина.");
        if (AutoCutscenesEnabled) StartCutscene(CutsceneDefs.Prologue);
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
            if (e == null || !e.IsAlive || !e.IsCaptain || e.IsWarlord) continue;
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
        Sfx.Play2D("ui_open", -2f);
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
        Sfx.Play2D("ui_close", -3f);
        DialogueClosed?.Invoke();
        Hud.QueueRedraw();
        TryStartPendingFinaleCutscene();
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
            // Сюжетный выбор нельзя сделать случайно по Esc: сцену можно закрыть и вернуться позже.
            if (scene.HasStoryChoice) CloseDialogue();
            else if (scene.Options.Count > 0) ChooseDialogueOption(scene.Options[^1]);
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
        Sfx.Play2D("ui_click", -2f);
        Enemy speaker = _dialogueSpeaker;
        DialogueAction action = option.Action;
        CaptainState cap = speaker != null ? speaker.Captain : null;
        CloseDialogue();
        if (action == DialogueAction.StoryChoice)
        {
            StoryChoiceResult result = StoryRules.Choose(Story, option.StoryChoiceId, option.StoryOptionId);
            if (result.Ok)
            {
                HandleStoryUpdate(result.Update, true);
                if (result.Option != null && !string.IsNullOrEmpty(result.Option.ResultToast))
                {
                    Hud.PushMessage(result.Option.ResultToast, Palette.Hex(StoryDefs.ToneColorHex(result.Option.Tone)), 3.4f);
                }
                SaveProgress();
            }
            return;
        }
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
        RegionRuntime rt = CurrentRuntime;
        foreach (Enemy e in Enemies)
        {
            if (e == null || !e.IsAlive || !e.IsCaptain || e.IsRetreating || e.IsWarlord) continue;
            CaptainState cap = e.Captain;
            if (rt.TalkedCaptains.Contains(cap.Id)) continue;
            Vector3 d = e.GlobalPosition - Player.GlobalPosition;
            float dy = Mathf.Abs(d.Y);
            d.Y = 0;
            if (d.Length() > 8.5f || dy > 3.0f) continue;
            rt.TalkedCaptains.Add(cap.Id);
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
        TreeBuild treeBuild = PassiveTreeRules.Build(Tree);
        TreeBuild equipped = CraftingRules.ApplyToBuild(treeBuild, Equipment, CurrentRegion);
        int extraEnd = 0, extraStr = 0, extraInt = 0, extraWis = 0;
        foreach (RegionRuntime rt in _regions.Values)
        {
            if (!rt.AltarDone) continue;
            StatType st = RegionLayouts.Get(rt.RegionId).AltarStat;
            switch (st)
            {
                case StatType.Endurance: extraEnd++; break;
                case StatType.Strength: extraStr++; break;
                case StatType.Intellect: extraInt++; break;
                case StatType.Wisdom: extraWis++; break;
            }
        }
        if (extraEnd + extraStr + extraInt + extraWis == 0)
        {
            Build = equipped;
            return;
        }
        StatBlock stats = equipped.Stats.Clone();
        stats[StatType.Endurance] += extraEnd;
        stats[StatType.Strength] += extraStr;
        stats[StatType.Intellect] += extraInt;
        stats[StatType.Wisdom] += extraWis;
        Build = new TreeBuild
        {
            Stats = stats,
            Mods = equipped.Mods,
            Effects = equipped.Effects,
            Abilities = equipped.Abilities,
            Derived = DerivedStats.Compute(stats, equipped.Mods),
        };
    }

    // ===== Кузня и экипировка =====

    /// <summary>Крафт в текущем регионе (совместимость).</summary>
    public bool TryCraftItem(EquipmentSlot slot, CaptainArchetype arch) => TryCraftItem(CraftingDefs.TierOfRegion(_regionId), slot, arch);

    /// <summary>Крафт вещи по тиру региона (вкладки регионов в кузне).</summary>
    public bool TryCraftItem(int tier, EquipmentSlot slot, CaptainArchetype arch)
    {
        NemesisRegionDef region = NemesisDefs.Region(CraftingDefs.RegionIdOfTier(tier));
        if (!CraftingRules.Craft(Wallet, Equipment, region, slot, arch))
        {
            if (CraftScreen != null && CraftScreen.Visible) Sfx.Play2D("ui_deny", -2f);
            return false;
        }
        RecomputeBuild();
        SaveProgress();
        if (CraftScreen != null && CraftScreen.Visible)
        {
            Sfx.Play2D("ui_craft");
            CraftScreen.QueueRedraw();
        }
        return true;
    }

    /// <summary>Надеть вещь: ищет владение по всем тирам (старший тир приоритетнее) — совместимость.</summary>
    public bool TryEquipItem(EquipmentSlot slot, CaptainArchetype arch)
    {
        for (int t = CraftingDefs.RegionCount - 1; t >= 0; t--)
        {
            if (Equipment.IsEquipped(t, slot, arch)) return true;
        }
        for (int t = CraftingDefs.RegionCount - 1; t >= 0; t--)
        {
            if (Equipment.Owns(t, slot, arch)) return TryEquipItem(t, slot, arch);
        }
        return false;
    }

    public bool TryEquipItem(int tier, EquipmentSlot slot, CaptainArchetype arch)
    {
        if (!Equipment.Equip(tier, slot, arch)) return false;
        RecomputeBuild();
        SaveProgress();
        if (CraftScreen != null && CraftScreen.Visible) CraftScreen.QueueRedraw();
        return true;
    }

    public bool TryUnequipItem(EquipmentSlot slot)
    {
        if (!Equipment.Unequip(slot)) return false;
        RecomputeBuild();
        SaveProgress();
        if (CraftScreen != null && CraftScreen.Visible) CraftScreen.QueueRedraw();
        return true;
    }

    /// <summary>Начисляет ресурс лагеря за победу над его держателем (n = 3/4/5 по рангу держателя).</summary>
    private void AwardCampResource(string campId, int rank)
    {
        if (string.IsNullOrEmpty(campId)) return;
        NemesisRegionDef region = CurrentRegion;
        ResourceDef res = region.CampResources.FirstOrDefault(r => r.CampId == campId);
        if (res == null) return;
        int amount = CaptainRules.CampRewardFor(rank);
        Wallet.Add(res.Id, amount);
        Hud.PushMessage($"+{amount} {res.NameRu} ({res.CampNameRu})", Palette.Hex(res.ColorHex), 2.8f);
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
            var regionsSnap = new RegionWorldsSnapshot { CurrentRegionId = _regionId, CutsceneVersion = CutsceneDefs.SaveVersion };
            foreach (RegionRuntime rt in _regions.Values)
            {
                regionsSnap.Regions.Add(new RegionSaveEntry
                {
                    RegionId = rt.RegionId,
                    Visited = rt.Visited,
                    CommanderDefeated = rt.CommanderDefeated,
                    AssaultArmed = rt.AssaultArmed,
                    TrialDone = rt.TrialDone,
                    AltarDone = rt.AltarDone,
                    CacheDone = rt.CacheDone,
                    IntroCutsceneSeen = rt.IntroCutsceneSeen,
                    AssaultCutsceneSeen = rt.AssaultCutsceneSeen,
                    SpawnDay = rt.SpawnDay,
                    DeadSpawnKeys = rt.DeadSpawnKeys.ToList(),
                    TalkedCaptains = rt.TalkedCaptains.ToList(),
                    Nemesis = rt.World != null ? rt.World.ToSnapshot() : null,
                });
            }
            cfg.SetValue("regions", "json", JsonSerializer.Serialize(regionsSnap));
            cfg.SetValue("resources", "json", JsonSerializer.Serialize(Wallet.ToSnapshot()));
            cfg.SetValue("equipment", "json", JsonSerializer.Serialize(Equipment.ToSnapshot()));
            cfg.SetValue("story", "json", JsonSerializer.Serialize(Story));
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
            // Регионы: новый формат (regions/json) или старый сейв M5 с одним лесом (nemesis/json).
            string regionsJson = (string)cfg.GetValue("regions", "json", "");
            InitializeRegions(FixedSeed);
            if (!string.IsNullOrEmpty(regionsJson))
            {
                RegionWorldsSnapshot regionsSnap = JsonSerializer.Deserialize<RegionWorldsSnapshot>(regionsJson);
                if (regionsSnap != null)
                {
                    if (!string.IsNullOrEmpty(regionsSnap.CurrentRegionId) && _regions.ContainsKey(regionsSnap.CurrentRegionId))
                    {
                        _regionId = regionsSnap.CurrentRegionId;
                    }
                    // Старые сейвы без CutsceneVersion не должны заново проигрывать вступления уже посещённых регионов
                    // и штурмы уже взятых цитаделей.
                    bool legacyCutsceneSave = regionsSnap.CutsceneVersion < CutsceneDefs.SaveVersion;
                    foreach (RegionSaveEntry entry in regionsSnap.Regions ?? new List<RegionSaveEntry>())
                    {
                        if (entry == null || string.IsNullOrEmpty(entry.RegionId) || !_regions.TryGetValue(entry.RegionId, out RegionRuntime rt)) continue;
                        rt.Visited = entry.Visited;
                        rt.CommanderDefeated = entry.CommanderDefeated;
                        rt.AssaultArmed = entry.AssaultArmed && !entry.CommanderDefeated;
                        rt.TrialDone = entry.TrialDone;
                        rt.AltarDone = entry.AltarDone;
                        rt.CacheDone = entry.CacheDone;
                        rt.IntroCutsceneSeen = legacyCutsceneSave ? entry.Visited : entry.IntroCutsceneSeen;
                        rt.AssaultCutsceneSeen = legacyCutsceneSave ? entry.CommanderDefeated : entry.AssaultCutsceneSeen;
                        rt.SpawnDay = entry.SpawnDay;
                        rt.DeadSpawnKeys.Clear();
                        if (entry.DeadSpawnKeys != null) foreach (int k in entry.DeadSpawnKeys) rt.DeadSpawnKeys.Add(k);
                        rt.TalkedCaptains.Clear();
                        if (entry.TalkedCaptains != null) foreach (int k in entry.TalkedCaptains) rt.TalkedCaptains.Add(k);
                        if (entry.Nemesis != null)
                        {
                            NemesisWorld restored = NemesisWorld.FromSnapshot(entry.Nemesis);
                            if (restored != null) rt.World = restored;
                        }
                    }
                }
            }
            else
            {
                string json = (string)cfg.GetValue("nemesis", "json", "");
                if (!string.IsNullOrEmpty(json))
                {
                    NemesisSnapshot snap = JsonSerializer.Deserialize<NemesisSnapshot>(json);
                    if (snap != null) _regions["forest"].World = NemesisWorld.FromSnapshot(snap);
                }
            }
            // Сюжет: новый формат story/json; старые сейвы без него мигрируют по уровню и флагам регионов.
            string storyJson = (string)cfg.GetValue("story", "json", "");
            bool legacyStory = string.IsNullOrEmpty(storyJson);
            Story = new StoryState();
            if (!legacyStory)
            {
                StoryState loadedStory = JsonSerializer.Deserialize<StoryState>(storyJson);
                if (loadedStory != null) Story = loadedStory;
            }
            StoryRules.Normalize(Story);
            foreach (RegionRuntime rt in _regions.Values)
            {
                if (rt.Visited) StoryRules.ApplyEvent(Story, StoryRules.RegionFlag(rt.RegionId));
                if (rt.CommanderDefeated) StoryRules.ApplyEvent(Story, StoryRules.WarlordFlag(rt.RegionId));
                if (rt.TrialDone) StoryRules.ApplyEvent(Story, StoryRules.SecondaryFlag(rt.RegionId, SecondaryKind.Trial));
                if (rt.AltarDone) StoryRules.ApplyEvent(Story, StoryRules.SecondaryFlag(rt.RegionId, SecondaryKind.Altar));
                if (rt.CacheDone) StoryRules.ApplyEvent(Story, StoryRules.SecondaryFlag(rt.RegionId, SecondaryKind.Cache));
            }
            if (legacyStory)
            {
                StoryRules.ApplyLegacyUnlocks(Story, Progress.Level);
            }
            StoryRules.Normalize(Story);

            if (!_regions.ContainsKey(_regionId) || !IsRegionUnlocked(_regionId))
            {
                _regionId = "forest";
            }
            RegionLayouts.SetRegion(_regionId);
            string resJson = (string)cfg.GetValue("resources", "json", "");
            if (!string.IsNullOrEmpty(resJson))
            {
                ResourceWalletSnapshot resSnap = JsonSerializer.Deserialize<ResourceWalletSnapshot>(resJson);
                Wallet = ResourceWallet.FromSnapshot(resSnap);
            }
            else
            {
                Wallet.Clear();
            }
            string eqJson = (string)cfg.GetValue("equipment", "json", "");
            if (!string.IsNullOrEmpty(eqJson))
            {
                EquipmentSnapshot eqSnap = JsonSerializer.Deserialize<EquipmentSnapshot>(eqJson);
                Equipment = EquipmentState.FromSnapshot(eqSnap);
            }
            else
            {
                Equipment.Clear();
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

    // ===== Импульс удара: короткая стоп-пауза =====

    /// <summary>Короткая стоп-пауза на попадании (не более 85 мс), чтобы удар ощущался весомым.</summary>
    public void RequestHitStop(float seconds)
    {
        if (ScreenshotMode || Engine.TimeScale < 0.85f) return;
        float s = Mathf.Clamp(seconds, 0f, 0.085f);
        if (s <= 0f) return;
        if (!_hitStopActive)
        {
            _hitStopRestoreScale = (float)Engine.TimeScale;
            _hitStopActive = true;
        }
        _hitStopUntilMs = Math.Max(_hitStopUntilMs, Time.GetTicksMsec() + (ulong)(s * 1000f));
        Engine.TimeScale = 0.06f;
    }

    private void TickHitStop()
    {
        if (!_hitStopActive) return;
        if (Time.GetTicksMsec() >= _hitStopUntilMs)
        {
            Engine.TimeScale = _hitStopRestoreScale > 0.06f ? _hitStopRestoreScale : 1f;
            _hitStopActive = false;
        }
    }

    private void CancelHitStop()
    {
        if (!_hitStopActive) return;
        Engine.TimeScale = _hitStopRestoreScale > 0.06f ? _hitStopRestoreScale : 1f;
        _hitStopActive = false;
    }

    // ===== Штурм цитадели =====

    private static Color SeamColorFor(string regionId) => regionId switch
    {
        "swamp" => Palette.Hex("#b6f0a0"),
        "highlands" => Palette.Hex("#a9d8ff"),
        "underground" => Palette.Hex("#c09cff"),
        _ => Palette.Hex("#8fe0e0"),
    };

    /// <summary>Активирует/отменяет подготовку штурма цитадели в пещере (отдельный квест региона).</summary>
    public bool ToggleAssaultPlan()
    {
        RegionRuntime rt = CurrentRuntime;
        if (rt.CommanderDefeated)
        {
            CaveMenu.Note = "Цитадель уже взята — штурм не нужен.";
            return false;
        }
        rt.AssaultArmed = !rt.AssaultArmed;
        Sfx.Play2D("ui_confirm", -2f);
        WarlordDef def = WarlordDefs.ForRegion(_regionId);
        CaveMenu.Note = rt.AssaultArmed
            ? $"План штурма готов: идите к цитадели ({def.FirstName} «{def.Epithet}»), коснитесь «шва» у ворот и начните штурм (F)."
            : "Подготовка штурма отменена.";
        SaveProgress();
        return true;
    }

    public bool NearCitadelSeam()
    {
        if (Player == null || _seam == null || CurrentRuntime.CommanderDefeated) return false;
        float dx = Player.GlobalPosition.X - _seam.GateWorld.X;
        float dz = Player.GlobalPosition.Z - _seam.GateWorld.Z;
        return dx * dx + dz * dz <= CitadelSeam.InteractRadius * CitadelSeam.InteractRadius;
    }

    /// <summary>(x,z) в пределах круглой арены цитадели; используется игроком и врагами во время штурма.</summary>
    public (float x, float z) ClampAssaultArena(Vector3 pos, float margin = 1.0f)
    {
        CampDef citadel = RegionLayouts.Current.Citadel;
        if (citadel == null) return (pos.X, pos.Z);
        float r = Mathf.Max(4f, RegionLayoutBase.CitadelArenaClamp - margin);
        float dx = pos.X - citadel.X, dz = pos.Z - citadel.Z;
        float d = Mathf.Sqrt(dx * dx + dz * dz);
        if (d <= r || d < 0.001f) return (pos.X, pos.Z);
        return (citadel.X + dx / d * r, citadel.Z + dz / d * r);
    }

    /// <summary>Запуск штурма: игрок входит через «шов», арена запирается, поднимаются капитаны и орда.</summary>
    public bool StartCitadelAssault()
    {
        RegionRuntime rt = CurrentRuntime;
        if (_assaultActive || rt.CommanderDefeated || Screen != GameScreen.Forest || Player == null) return false;
        if (!rt.AssaultArmed)
        {
            Hud.PushMessage("Цитадель запечатана. Активируйте «Штурм цитадели» в пещере.", Palette.Hex("#ffb37a"), 2.8f);
            return false;
        }
        RegionLayoutBase layout = RegionLayouts.Current;
        CampDef citadel = layout.Citadel;
        if (citadel == null) return false;
        Enemy warlord = Enemies.FirstOrDefault(e => e != null && e.IsAlive && e.IsWarlord);
        if (warlord == null) return false;

        rt.AssaultArmed = false;
        _assaultActive = true;
        _assaultRegionId = _regionId;
        _assaultWarlord = warlord;
        string citadelId = citadel.Id;
        float gy = layout.GroundY(citadel);
        WarlordDef def = WarlordDefs.ForRegion(_regionId);

        // Шов разворачивается в стену; игрок внутри арены у ворот.
        _seam?.SetState(sealedNow: true, assault: true);
        Vector3 entry = layout.CampLocalToWorld(citadel, new Vector3(0f, 0f, RegionLayoutBase.CitadelRadius - 4.2f));
        entry.Y = gy + 0.25f;
        Player.DebugTeleport(entry, citadel.Yaw, -0.12f);
        Player.AddCameraShake(0.5f);

        // Полководец у ставки.
        Vector3 wpos = layout.CampLocalToWorld(citadel, new Vector3(0f, 0f, -15.2f));
        wpos.Y = gy + 0.08f;
        warlord.EnterAssault(null, citadelId, wpos, citadel.Yaw + Mathf.Pi, remember: false);
        warlord.RestoreFullHealth();

        // Стражи цитадели входят в орду.
        foreach (Enemy g in new List<Enemy>(Enemies))
        {
            if (g == null || !g.IsAlive || g.IsCaptain || g.CampId != citadelId) continue;
            g.MarkAssaultMinion(warlord, citadelId);
            g.Alert();
            if (!_assaultHorde.Contains(g)) _assaultHorde.Add(g);
        }

        // Капитаны лагерей становятся свитой полководца.
        (float x, float z)[] captainSlots = { (-10.5f, -9.2f), (-5.2f, -11.6f), (0f, -8.6f), (5.2f, -11.6f), (10.5f, -9.2f) };
        int slot = 0;
        foreach (Enemy cap in new List<Enemy>(Enemies))
        {
            if (cap == null || !cap.IsAlive || !cap.IsCaptain || cap.IsWarlord || cap.Captain == null || cap.Captain.IsWarlord) continue;
            if (cap.Captain.Status != CaptainStatus.Holder) continue;
            if (cap.InEventBattle) cap.ClearBattleState();
            cap.Dormant = false;
            var cs = captainSlots[slot % captainSlots.Length];
            slot++;
            Vector3 cp = layout.CampLocalToWorld(citadel, new Vector3(cs.x, 0f, cs.z));
            cp.Y = gy + 0.08f;
            cap.EnterAssault(warlord, citadelId, cp, citadel.Yaw + Mathf.Pi, remember: true);
            cap.RestoreFullHealth();
            _assaultCaptains.Add(cap);
        }

        // Разношёрстная мелочь: 30 обычных врагов тремя кольцами по арене.
        string[] horde = def.Horde;
        for (int i = 0; i < horde.Length; i++)
        {
            float ring = i / 10f;
            float r = 6.4f + ring * 5.0f;
            float ang = (i % 10) * Mathf.Tau / 10f + ring * 0.37f + 0.55f;
            float lx = Mathf.Cos(ang) * r;
            float lz = Mathf.Sin(ang) * r;
            if (lz > 16.2f) lz = 16.2f - (i % 4) * 0.85f;
            if (lz < -8.2f && Mathf.Abs(lx) < 13.5f) lz = -8.2f + (i % 5) * 0.95f;
            Vector3 hp = layout.CampLocalToWorld(citadel, new Vector3(lx, 0f, lz));
            hp.Y = gy + 0.08f;
            Enemy minion = AddEnemy(citadelId, EnemyArchetypes.Exists(horde[i]) ? horde[i] : "woodcutter", hp);
            minion.SetSpawnKey(200 + i);
            minion.MarkAssaultMinion(warlord, citadelId);
            _assaultHorde.Add(minion);
        }

        FxRing.Spawn(WorldRoot, _seam != null ? _seam.GateWorld : entry, 5.5f, SeamColorFor(_regionId), 0.6f);
        Hud.ClearMessages();
        Hud.PushMessage($"ШТУРМ ЦИТАДЕЛИ! {warlord.Captain.Name} и свита ждут.", Palette.Hex("#ffd98a"), 4.0f);
        Hud.PushMessage($"Капитанов в свите: {_assaultCaptains.Count} · Орда: {_assaultHorde.Count} · Выход из арены запечатан «швом».", Palette.Hex("#c8d2e0"), 4.0f);
        SaveProgress();
        // Катсцена штурма — один раз на цитадель региона (при повторных попытках не мешает бою).
        if (AutoCutscenesEnabled && !CurrentRuntime.AssaultCutsceneSeen && !IsCutsceneActive)
        {
            StartCutscene(CutsceneDefs.Assault(_regionId));
        }
        return true;
    }

    /// <summary>Подкрепление полководца во время штурма (призыв послушников/фанатиков/своры).</summary>
    public Enemy SpawnWarlordReinforcement(Enemy warlord, string archetypeId, int index)
    {
        if (warlord == null || !warlord.IsAlive || !EnemyArchetypes.Exists(archetypeId)) return null;
        RegionLayoutBase layout = RegionLayouts.Current;
        float ang = index * 1.7f + 0.9f;
        Vector3 pos = warlord.GlobalPosition + new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) * 2.4f;
        if (_assaultActive)
        {
            var (cx, cz) = ClampAssaultArena(pos, 2.0f);
            pos.X = cx; pos.Z = cz;
        }
        float gy = layout.Height(pos.X, pos.Z);
        pos.Y = gy + 0.08f;
        Enemy e = AddEnemy(warlord.CampId ?? "", archetypeId, pos);
        e.MarkAssaultMinion(warlord, warlord.CampId ?? "");
        e.Alert();
        if (_assaultActive) _assaultHorde.Add(e);
        return e;
    }

    /// <summary>Завершение штурма: победа открывает шов и разгоняет остатки орды; капитаны возвращаются в лагеря.</summary>
    private void EndAssault(bool victory)
    {
        if (!_assaultActive) return;
        _assaultActive = false;
        // Не удаляем элементы Enemies синхронно: EndAssault может вызываться изнутри обхода списка (смерть полководца).
        foreach (Enemy e in _assaultHorde)
        {
            if (e == null || !IsInstanceValid(e)) continue;
            e.DespawnNow();
        }
        _assaultHorde.Clear();
        foreach (Enemy e in Enemies)
        {
            if (e == null || !e.IsAlive || e.IsCaptain || !e.InAssault) continue;
            e.DespawnNow();
        }
        foreach (Enemy cap in _assaultCaptains)
        {
            if (cap == null || !IsInstanceValid(cap) || !cap.IsAlive) continue;
            if (cap.Captain != null && cap.Captain.Status == CaptainStatus.Dead) continue;
            cap.ReturnFromAssault();
            FxRing.Spawn(WorldRoot, cap.GlobalPosition, 1.4f, Palette.Hex("#ffd98a"), 0.35f);
        }
        _assaultCaptains.Clear();
        _assaultWarlord = null;
        if (!string.IsNullOrEmpty(_assaultRegionId) && _regions.TryGetValue(_assaultRegionId, out RegionRuntime art))
        {
            art.AssaultArmed = false;
        }
        bool open = victory || CurrentRuntime.CommanderDefeated;
        _seam?.SetState(sealedNow: !open, assault: false);
        if (_seam != null)
        {
            FxRing.Spawn(WorldRoot, _seam.GateWorld, 5f, SeamColorFor(_regionId), 0.6f);
            FxBurst.Spawn(WorldRoot, _seam.GateWorld + new Vector3(0f, 2.4f, 0f), Vector3.Up, SeamColorFor(_regionId), 24, 9f);
        }
        if (victory && Hud != null) Hud.PushMessage("Шов цитадели пал! Остатки орды рассеялись, капитаны бегут в свои лагеря.", Palette.Hex("#ffd98a"), 4.0f);
    }

    private void AbortAssaultIfAny()
    {
        if (!_assaultActive) return;
        _assaultActive = false;
        _assaultHorde.Clear();
        _assaultCaptains.Clear();
        _assaultWarlord = null;
        if (!string.IsNullOrEmpty(_assaultRegionId) && _regions.TryGetValue(_assaultRegionId, out RegionRuntime rt)) rt.AssaultArmed = false;
    }

    // ===== Переходы между экранами =====

    private void ClearWorld()
    {
        AbortAssaultIfAny();
        CancelHitStop();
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
        _regionWorld = null;
        _seam = null;
        _activeBattles.Clear();
        _trialEnemies.Clear();
        _pendingFinaleCutscene = false;
        AbortCutsceneOnWorldClear();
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
        StoryScreen.Close();
        CraftScreen.Close();
        MapScreen.Close();
        CaveMenu.Visible = true;
        CaveMenu.Note = note;
        CaveMenu.QueueRedraw();
        Input.MouseMode = Input.MouseModeEnum.Visible;

        RecomputeBuild();
        Sfx.SetCutscene(false);
        Sfx.StopOneShots();
        Sfx.SetAmbience("amb_cave");
        SaveProgress();
    }

    /// <summary>Выход в текущий выбранный регион (совместимость для F/Enter и smoke-прогонов).</summary>
    public void EnterForest() => EnterRegion(_regionId);

    private static string AmbienceForRegion(string regionId) => regionId switch
    {
        "swamp" => "amb_swamp",
        "highlands" => "amb_highlands",
        "underground" => "amb_underground",
        _ => "amb_forest",
    };

    public void EnterRegion(string regionId)
    {
        if (Screen == GameScreen.Forest) return;
        if (!_regions.ContainsKey(regionId) || !IsRegionUnlocked(regionId)) return;
        _regionId = regionId;
        RegionLayouts.SetRegion(regionId);
        CurrentRuntime.Visited = true;
        ClearWorld();
        Screen = GameScreen.Forest;
        RecomputeBuild();
        RegionLayoutBase layout = RegionLayouts.Current;

        _regionWorld = regionId == "forest" ? (Node3D)new ForestWorld() : new RegionWorld(layout);
        WorldRoot.AddChild(_regionWorld);
        _assaultRegionId = regionId;
        if (layout.Citadel != null)
        {
            _seam = new CitadelSeam { Name = "CitadelSeam" };
            WorldRoot.AddChild(_seam);
            _seam.Place(layout.Citadel, layout.GroundY(layout.Citadel), SeamColorFor(regionId));
            _seam.SetState(sealedNow: !CurrentRuntime.CommanderDefeated, assault: false);
        }

        Player = new PlayerController();
        float spawnY = layout.Height(layout.SpawnX, layout.SpawnZ) + 0.15f;
        Player.Setup(this, Build.Derived, Build.Abilities, new Vector3(layout.SpawnX, spawnY, layout.SpawnZ));
        WorldRoot.AddChild(Player);
        Player.ApplyEquipmentVisuals(Equipment, CurrentRegion);
        ActiveCamera = Player.Camera;
        // Егерь 6 «Свора»: постоянный дух-волк сопровождает тролля.
        if (Build.Mods.SetRanger6)
        {
            SpawnSpiritWolf(Player, 2, 10.0 * Build.Mods.SetRangerScale, 99999f);
        }

        ResetRegionHazards();
        SpawnRegionEnemies();
        SpawnCitadelGuards();
        SpawnNemesisInForest();

        Hud.Visible = true;
        CaveMenu.Visible = false;
        TreeScreen.Close();
        JournalScreen.Close();
        StoryScreen.Close();
        CraftScreen.Close();
        MapScreen.Close();
        Input.MouseMode = Input.MouseModeEnum.Captured;
        Hud.PushMessage(RegionIntro(regionId), Palette.Hex("#ffd98a"), 3.0f);
        Sfx.SetCutscene(false);
        Sfx.StopOneShots();
        Sfx.SetAmbience(AmbienceForRegion(regionId));
        NotifyStory(StoryRules.RegionFlag(regionId));
        SaveProgress();
        // Первый выход в локацию: вступительная катсцена (один раз на регион).
        if (AutoCutscenesEnabled && !CurrentRuntime.IntroCutsceneSeen && !IsCutsceneActive)
        {
            StartCutscene(CutsceneDefs.RegionIntro(regionId));
        }
    }

    private static string RegionIntro(string regionId) => regionId switch
    {
        "swamp" => "Гнилые болота. Топь кишит людьми — изгоните их!",
        "highlands" => "Крутые нагорья. Горные форты ждут своего часа!",
        "underground" => "Глубокие штольни. Под корнями леса — последний рубеж!",
        _ => "Лес людей. Изгоните их!",
    };

    private void SpawnRegionEnemies()
    {
        _nextEnemySeed = 1;
        RegionRuntime rt = CurrentRuntime;
        int index = 0;
        foreach (var (campId, x, y, z, spawn) in RegionLayouts.Current.EnumerateSpawns3D())
        {
            if (!rt.DeadSpawnKeys.Contains(index))
            {
                Enemy e = AddEnemy(campId, spawn.ArchetypeId, new Vector3(x, y + 0.05f, z));
                e.SetSpawnKey(index);
            }
            index++;
        }
    }

    /// <summary>Стражи и полководец в цитадели региона (полководец не бежит и всегда погибает).</summary>
    private void SpawnCitadelGuards()
    {
        RegionRuntime rt = CurrentRuntime;
        if (rt.CommanderDefeated) return;
        RegionLayoutBase layout = RegionLayouts.Current;
        CampDef citadel = layout.Citadel;
        if (citadel == null) return;
        WarlordDef def = WarlordDefs.ForRegion(layout.RegionId);
        int seed = 7000 + layout.Tier * 131 + (rt.World != null ? rt.World.Day * 17 : 0);
        float gy = layout.GroundY(citadel);
        Vector3 wpos = layout.CampLocalToWorld(citadel, new Vector3(0f, 0f, -15.2f));
        wpos.Y = gy + 0.08f;
        CaptainState state = WarlordDefs.CreateState(layout.RegionId, rt.World != null ? rt.World.Day : 1);
        var warlord = new Enemy();
        warlord.SetupCaptain(this, state, citadel.Id, wpos, seed);
        WorldRoot.AddChild(warlord);
        Enemies.Add(warlord);

        string retinueId = NemesisDefs.Captain(def.Archetype).RetinueArchetypeId;
        int[] guardKeys = { 100, 101 };
        Vector3[] offsets =
        {
            new Vector3(-4.8f, 0f, -9.6f),
            new Vector3(4.8f, 0f, -9.6f),
        };
        for (int i = 0; i < guardKeys.Length; i++)
        {
            if (rt.DeadSpawnKeys.Contains(guardKeys[i])) continue;
            Vector3 pos = layout.CampLocalToWorld(citadel, offsets[i]);
            pos.Y = gy + 0.08f;
            Enemy guard = AddEnemy(citadel.Id, retinueId, pos);
            guard.SetSpawnKey(guardKeys[i]);
            guard.SetLeader(warlord);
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
            float groundAtSrc = RegionLayouts.Current.Height(position.X, position.Z);
            pos = SnapEnemyToGround(pos, position.Y - groundAtSrc > 1.3f ? position.Y : float.NaN);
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
        RegionLayoutBase layout = RegionLayouts.Current;
        var (cx, cz) = layout.ClampPlayable(pos.X, pos.Z, 1.0f);
        float y = float.IsNaN(fixedY) ? layout.Height(cx, cz) + 0.08f : fixedY;
        // Внутри лагеря на земле с фиксированной высотой помоста оставляем помост только если точка в пятне помоста/площадок.
        bool onDeckRegion = Mathf.Abs(cx - pos.X) < 0.01f && Mathf.Abs(cz - pos.Z) < 0.01f && !float.IsNaN(fixedY);
        if (onDeckRegion)
        {
            foreach (CampDef camp in layout.Forts)
            {
                if (layout.GroundY(camp) + 1.3f > fixedY) continue;
                Vector3 l = layout.WorldToCampLocal(camp, new Vector3(cx, y, cz));
                bool deck = Mathf.Abs(l.X) <= ForestLayout.DeckHalfWidth + 0.6f && l.Z >= ForestLayout.DeckMinZ - 0.4f && l.Z <= ForestLayout.DeckMaxZ + 0.6f;
                bool side = ((l.X >= ForestLayout.SidePlatformInnerX - 0.5f && l.X <= ForestLayout.SidePlatformOuterX + 0.5f) || (l.X <= -ForestLayout.SidePlatformInnerX + 0.5f && l.X >= -ForestLayout.SidePlatformOuterX - 0.5f))
                            && l.Z >= ForestLayout.SidePlatformMinZ - 0.5f && l.Z <= ForestLayout.SidePlatformMaxZ + 0.5f;
                if (!deck && !side)
                {
                    y = layout.Height(cx, cz) + 0.08f;
                    break;
                }
            }
        }
        return new Vector3(cx, y, cz);
    }

    private void SpawnNemesisInForest()
    {
        if (Nemesis == null) return;
        RegionRuntime rt = CurrentRuntime;
        if (rt.SpawnDay != Nemesis.Day)
        {
            rt.SpawnDay = Nemesis.Day;
            rt.DeadSpawnKeys.Clear();
        }
        RegionLayoutBase layout = RegionLayouts.Current;
        int seed = 5000 + Nemesis.Day * 37 + layout.Tier * 97;
        _activeBattles.Clear();
        var spawned = new Dictionary<int, Enemy>();

        // 1. Держатели лагерей — на помостах своих крепостей.
        foreach (CampDef camp in layout.Camps)
        {
            CaptainState holder = Nemesis.HolderOf(camp.Id);
            if (holder == null) continue;
            Vector3 pos = layout.CampLocalToWorld(camp, new Vector3(0.6f, 2.68f, -4.1f));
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
                CampDef camp = layout.GetCamp(ev.CampId);
                if (camp == null) continue;
                campId = camp.Id;
                basePos = layout.CampLocalToWorld(camp, new Vector3(0f, 0.1f, 8.6f));
            }
            else if (Nemesis.TryEventPoint(ev, out float ex, out float ez))
            {
                basePos = new Vector3(ex, layout.Height(ex, ez) + 0.12f, ez);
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
        if (captain.InAssault)
        {
            RegionLayoutBase layout = RegionLayouts.Current;
            var (ax, az) = ClampAssaultArena(pos, 2.0f);
            pos.X = ax; pos.Z = az;
            pos.Y = layout.Height(pos.X, pos.Z) + 0.08f;
            Enemy minion = AddEnemy(captain.CampId ?? "", archetypeId, pos);
            minion.MarkAssaultMinion(captain.Leader ?? captain, captain.CampId ?? "");
            minion.Alert();
            if (_assaultActive) _assaultHorde.Add(minion);
            return minion;
        }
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
        Sfx.Play2D("ui_open");
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    public void CloseTree()
    {
        TreeScreen.Close();
        Sfx.Play2D("ui_close");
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
        Sfx.Play2D("ui_open");
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    public void CloseJournal()
    {
        JournalScreen.Close();
        Sfx.Play2D("ui_close");
        if (Screen == GameScreen.Cave)
        {
            CaveMenu.Visible = true;
            CaveMenu.QueueRedraw();
        }
    }

    public void OpenStory()
    {
        if (Screen != GameScreen.Cave) return;
        CaveMenu.Visible = false;
        StoryScreen.Open();
        Sfx.Play2D("ui_open");
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    public void CloseStory()
    {
        StoryScreen.Close();
        Sfx.Play2D("ui_close");
        if (Screen == GameScreen.Cave)
        {
            CaveMenu.Visible = true;
            CaveMenu.QueueRedraw();
        }
    }

    /// <summary>Для скриншотов и смоук-прогонов: подменить сюжетное состояние и нормализовать его.</summary>
    public void DebugSetStory(StoryState state)
    {
        Story = state ?? new StoryState();
        StoryRules.Normalize(Story);
    }

    /// <summary>Для скриншотов и тестовых прогонов: снять сюжетные печати всех регионов (без изменения шага летописи).</summary>
    public void DebugUnlockAllRegions()
    {
        foreach (string regionId in new[] { "swamp", "highlands", "underground" })
        {
            Story.AddFlag(StoryRules.UnlockFlag(regionId));
        }
    }

    /// <summary>Для смоук-прогона: взаимодействовать с сюжетной точкой текущего региона по id.</summary>
    public bool DebugInteractStoryPoint(string pointId)
    {
        foreach (StoryPointDef point in RegionLayouts.Current.StoryPoints)
        {
            if (point.Id == pointId)
            {
                InteractStoryPoint(point);
                return true;
            }
        }
        return false;
    }

    public void OpenCraft()
    {
        if (Screen != GameScreen.Cave) return;
        CaveMenu.Visible = false;
        CraftScreen.Open();
        Sfx.Play2D("ui_open");
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    public void CloseCraft()
    {
        CraftScreen.Close();
        Sfx.Play2D("ui_close");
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
        Sfx.Play2D("ui_open", -2f);
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    public void CloseMap()
    {
        MapScreen.Close();
        Sfx.Play2D("ui_close", -2f);
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    // ===== Природные опасности регионов (M6+) =====

    private void ResetRegionHazards()
    {
        RegionLayoutBase layout = RegionLayouts.Current;
        int n = layout.Hazards != null ? layout.Hazards.Length : 0;
        _hazardTimers = new float[n];
        _hazardWarned = new bool[n];
        _hazardHit = new bool[n];
        _hazardDamageAccum = 0f;
        _bogMsgCd = 0f;
        _wasWindActive = false;
        if (Player != null) Player.SetBogSlow(false);
    }

    /// <summary>Тик опасностей региона: ядовитые топи болота, обвалы тоннелей, порывы ветра нагорий.</summary>
    private void UpdateRegionHazards(float dt)
    {
        if (Player == null || Player.State == PlayerState.Dead) return;
        RegionLayoutBase layout = RegionLayouts.Current;
        if (layout.HasWindGusts)
        {
            bool active = layout.WindActiveAt(PlayTime);
            if (active && !_wasWindActive) Hud.PushMessage("Порыв горного ветра!", Palette.Hex("#cfe0f5"), 1.8f);
            _wasWindActive = active;
        }
        RegionHazardDef[] hazards = layout.Hazards;
        if (hazards == null || hazards.Length == 0)
        {
            Player.SetBogSlow(false);
            return;
        }
        if (_hazardTimers == null || _hazardTimers.Length != hazards.Length) ResetRegionHazards();
        Vector3 pp = Player.GlobalPosition;
        bool hasBog = false, hasRockfall = false;
        foreach (RegionHazardDef h in hazards)
        {
            if (h.Kind == RegionHazardKind.PoisonBog) hasBog = true;
            else if (h.Kind == RegionHazardKind.Rockfall) hasRockfall = true;
        }

        bool inBog = false;
        if (hasBog)
        {
            foreach (RegionHazardDef h in hazards)
            {
                if (h.Kind != RegionHazardKind.PoisonBog) continue;
                float dx = pp.X - h.X, dz = pp.Z - h.Z;
                if (dx * dx + dz * dz <= h.Radius * h.Radius)
                {
                    inBog = true;
                    break;
                }
            }
            Player.SetBogSlow(inBog);
            _bogMsgCd = Mathf.Max(0f, _bogMsgCd - dt);
            if (inBog && _bogMsgCd <= 0f)
            {
                _bogMsgCd = 3.5f;
                Hud.PushMessage("Ядовитая топь! Трога замедлен и отравлен.", Palette.Hex("#8fbf6f"), 1.3f);
            }
            _hazardDamageAccum += dt;
            if (_hazardDamageAccum >= 0.25f)
            {
                float tickDt = _hazardDamageAccum;
                _hazardDamageAccum = 0f;
                double dps = 2.5;
                if (inBog) Player.ApplyDamage(dps * tickDt);
                foreach (Enemy e in new List<Enemy>(Enemies))
                {
                    if (e == null || !e.IsAlive || e.Dormant) continue;
                    Vector3 ep = e.GlobalPosition;
                    bool eBog = false;
                    foreach (RegionHazardDef h in hazards)
                    {
                        if (h.Kind != RegionHazardKind.PoisonBog) continue;
                        float dx = ep.X - h.X, dz = ep.Z - h.Z;
                        if (dx * dx + dz * dz <= h.Radius * h.Radius) { eBog = true; break; }
                    }
                    if (eBog)
                    {
                        e.ApplySlow(0.7f, 0.45f);
                        e.ReceiveHazardDamage(dps * tickDt, 0f, "poison_bog");
                    }
                }
            }
        }
        else
        {
            Player.SetBogSlow(false);
            _hazardDamageAccum = 0f;
        }

        if (hasRockfall)
        {
            for (int i = 0; i < hazards.Length; i++)
            {
                RegionHazardDef h = hazards[i];
                if (h.Kind != RegionHazardKind.Rockfall) continue;
                _hazardTimers[i] += dt;
                float gy = layout.Height(h.X, h.Z);
                Vector3 center = new(h.X, gy + 0.08f, h.Z);
                if (!_hazardWarned[i] && _hazardTimers[i] >= 4.4f)
                {
                    _hazardWarned[i] = true;
                    FxRing.Spawn(WorldRoot, center, h.Radius, Palette.Hex("#ffb347"), 1.15f);
                    float pd = new Vector2(pp.X - h.X, pp.Z - h.Z).Length();
                    if (pd <= h.Radius + 7f) Hud.PushMessage($"Обвал: {h.NameRu}!", Palette.Hex("#ffb347"), 1.3f);
                }
                if (!_hazardHit[i] && _hazardTimers[i] >= 5.5f)
                {
                    _hazardHit[i] = true;
                    FxRing.Spawn(WorldRoot, new Vector3(h.X, gy + 0.12f, h.Z), h.Radius, Palette.Hex("#ff7a3d"), 0.35f);
                    float pd = new Vector2(pp.X - h.X, pp.Z - h.Z).Length();
                    if (pd <= h.Radius + 0.4f && Mathf.Abs(pp.Y - gy) < 3.2f)
                    {
                        Player.ReceiveHazardDamage(24.0, 1.0f);
                    }
                    foreach (Enemy e in new List<Enemy>(Enemies))
                    {
                        if (e == null || !e.IsAlive || e.Dormant) continue;
                        Vector3 ep = e.GlobalPosition;
                        float ed = new Vector2(ep.X - h.X, ep.Z - h.Z).Length();
                        if (ed <= h.Radius + 0.4f && Mathf.Abs(ep.Y - gy) < 3.2f)
                        {
                            double dmg = 30.0 * layout.EnemyDepthMultAt(ep.Y);
                            e.ReceiveHazardDamage(dmg, 1.1f, "rockfall");
                        }
                    }
                }
                if (_hazardTimers[i] >= 8.5f)
                {
                    _hazardTimers[i] = 0f;
                    _hazardWarned[i] = false;
                    _hazardHit[i] = false;
                }
            }
        }
    }

    // ===== Вторичные точки регионов =====

    /// <summary>Подсказка взаимодействия рядом с игроком (для HUD).</summary>
    public string CurrentInteractHint()
    {
        if (Screen != GameScreen.Forest || Player == null) return "";
        RegionLayoutBase layout = RegionLayouts.Current;
        float dExit = new Vector2(Player.GlobalPosition.X - layout.ExitX, Player.GlobalPosition.Z - layout.ExitZ).Length();
        if (dExit <= layout.ExitInteractRadius + 1.5f) return "F — вернуться в пещеру";
        if (!_assaultActive && NearCitadelSeam())
        {
            return CurrentRuntime.AssaultArmed ? "F — начать штурм цитадели" : "Цитадель запечатана: активируйте «Штурм цитадели» в пещере";
        }
        if (_assaultActive) return "Штурм цитадели: одолейте полководца — «шов» не выпустит из арены";
        StoryPointDef sp = FindNearbyStoryPoint();
        if (sp != null)
        {
            bool read = Story.HasFlag(StoryRules.PointFlag(sp.Id));
            StoryChoiceDef choice = StoryDefs.Choice(sp.ChoiceId);
            bool chosen = choice != null && Story.HasChoice(choice.Id);
            if (read && (choice == null || chosen)) return $"{sp.NameRu} — уже осмотрено";
            if (read) return $"F — решить: {sp.NameRu}";
            return $"F — осмотреть: {sp.NameRu}";
        }
        SecondaryPointDef p = FindNearbySecondaryPoint();
        if (p != null)
        {
            RegionRuntime rt = CurrentRuntime;
            bool done = p.Kind switch
            {
                SecondaryKind.Trial => rt.TrialDone,
                SecondaryKind.Altar => rt.AltarDone,
                _ => rt.CacheDone,
            };
            if (done) return $"{p.NameRu} — уже пройдено";
            if (p.Kind == SecondaryKind.Trial && _trialEnemies.Count > 0) return "Стражи испытания ещё живы";
            return p.Kind switch
            {
                SecondaryKind.Trial => $"F — испытание: {p.NameRu}",
                SecondaryKind.Altar => $"F — алтарь: {p.NameRu}",
                _ => $"F — обыскать: {p.NameRu}",
            };
        }
        return "";
    }

    private SecondaryPointDef FindNearbySecondaryPoint()
    {
        if (Player == null) return null;
        foreach (SecondaryPointDef p in RegionLayouts.Current.SecondaryPoints)
        {
            float d = new Vector2(Player.GlobalPosition.X - p.X, Player.GlobalPosition.Z - p.Z).Length();
            if (d <= p.Radius + 1.8f) return p;
        }
        return null;
    }

    private StoryPointDef FindNearbyStoryPoint()
    {
        if (Player == null) return null;
        foreach (StoryPointDef sp in RegionLayouts.Current.StoryPoints)
        {
            float d = new Vector2(Player.GlobalPosition.X - sp.X, Player.GlobalPosition.Z - sp.Z).Length();
            if (d <= sp.Radius + 1.8f) return sp;
        }
        return null;
    }

    /// <summary>Взаимодействие с сюжетной точкой: сцена-сказание, флейвор-выбор и запись шага в летопись.</summary>
    private void InteractStoryPoint(StoryPointDef point)
    {
        if (point == null || Story == null) return;
        bool read = Story.HasFlag(StoryRules.PointFlag(point.Id));
        StoryChoiceDef choice = StoryDefs.Choice(point.ChoiceId);
        bool chosen = choice != null && Story.HasChoice(choice.Id);
        if (read && (choice == null || chosen))
        {
            Hud.PushMessage(StoryTexts.PointAlreadySeen(point), Palette.Hex("#9aa6bb"), 1.8f);
            return;
        }
        DialogueScene scene = StoryTexts.PointScene(point, Story);
        OpenDialogue(scene, null);
        if (!read)
        {
            NotifyStory(StoryRules.PointFlag(point.Id));
            SaveProgress();
        }
    }

    /// <summary>Обрабатывает сюжетное событие и показывает короткие уведомления о шагах, печатях и линиях.</summary>
    private void NotifyStory(string flag)
    {
        StoryUpdate update = StoryRules.ApplyEvent(Story, flag);
        HandleStoryUpdate(update, true);
    }

    private void HandleStoryUpdate(StoryUpdate update, bool toasts)
    {
        if (update == null) return;
        if (update.FinaleNow && Story != null)
        {
            StoryRules.MarkFinale(Story);
            if (!Story.FinaleCutsceneSeen && AutoCutscenesEnabled && !IsCutsceneActive)
            {
                _pendingFinaleCutscene = true;
                if (_dialogueScene == null) TryStartPendingFinaleCutscene();
            }
        }
        if (!toasts || Hud == null) return;
        foreach (StoryStageDef stage in update.CompletedStages)
        {
            Hud.PushMessage(StoryDefs.StageToast(stage), Palette.Hex("#e6d6a8"), 2.4f);
        }
        if (update.UnlockedRegions.Count > 0) Sfx.Play2D("seal_break", -2f);
        foreach (string regionId in update.UnlockedRegions)
        {
            bool hasLevel = Progress.Level >= RegionUnlock.RequiredLevel(regionId);
            Hud.PushMessage(StoryDefs.UnlockToast(regionId, Progress.Level), Palette.Hex(hasLevel ? "#8fd88f" : "#e6d6a8"), 4.0f);
        }
        foreach (StoryQuestDef quest in update.CompletedQuests)
        {
            Hud.PushMessage(StoryDefs.QuestToast(quest), Palette.Hex("#d9c48a"), 3.4f);
        }
    }

    private void InteractSecondaryPoint(SecondaryPointDef p)
    {
        RegionRuntime rt = CurrentRuntime;
        switch (p.Kind)
        {
            case SecondaryKind.Trial:
                if (rt.TrialDone)
                {
                    Hud.PushMessage($"{p.NameRu}: испытание уже пройдено.", Palette.Hex("#9aa6bb"), 1.8f);
                    return;
                }
                if (_trialEnemies.Count > 0)
                {
                    Hud.PushMessage("Стражи испытания ещё живы!", Palette.Hex("#ff9a5c"), 1.8f);
                    return;
                }
                TriggerTrial(p);
                break;
            case SecondaryKind.Altar:
                if (rt.AltarDone)
                {
                    Hud.PushMessage($"{p.NameRu}: алтарь уже молчит.", Palette.Hex("#9aa6bb"), 1.8f);
                    return;
                }
                rt.AltarDone = true;
                RecomputeBuild();
                if (Player != null) Player.RefreshDerived(Build.Derived);
                Sfx.PlayAt("altar_activate", new Vector3(p.X, RegionLayouts.Current.Height(p.X, p.Z) + 1.2f, p.Z), 0f, 0.95f);
                {
                    StatType st = RegionLayouts.Current.AltarStat;
                    Hud.PushMessage($"{p.NameRu}: +1 {StatInfo.RuName(st)} навсегда!", Palette.Hex("#f0e0a8"), 3.0f);
                }
                NotifyStory(StoryRules.SecondaryFlag(_regionId, SecondaryKind.Altar));
                SaveProgress();
                break;
            case SecondaryKind.Cache:
                if (rt.CacheDone)
                {
                    Hud.PushMessage($"{p.NameRu}: тайник уже пуст.", Palette.Hex("#9aa6bb"), 1.8f);
                    return;
                }
                rt.CacheDone = true;
                Sfx.PlayAt("altar_activate", new Vector3(p.X, RegionLayouts.Current.Height(p.X, p.Z) + 0.9f, p.Z), -3f, 1.25f);
                Sfx.Play2D("ui_open", -4f);
                {
                    NemesisRegionDef region = CurrentRegion;
                    for (int i = 0; i < 2 && i < region.CampResources.Length; i++)
                    {
                        ResourceDef res = region.CampResources[i];
                        if (res == null) continue;
                        Wallet.Add(res.Id, 4);
                        Hud.PushMessage($"+4 {res.NameRu} ({p.NameRu})", Palette.Hex(res.ColorHex), 2.8f);
                    }
                }
                NotifyStory(StoryRules.SecondaryFlag(_regionId, SecondaryKind.Cache));
                SaveProgress();
                break;
        }
    }

    private void TriggerTrial(SecondaryPointDef p)
    {
        _trialEnemies.Clear();
        RegionLayoutBase layout = RegionLayouts.Current;
        // Квестовые стражи: 8 разношёрстных врагов (в 2.5 раза больше прежних трёх, XP за каждого снижен).
        string[] ids = { "shieldman", "spearman", "archer", "woodcutter", "netter", "acolyte", "fanatic", "shieldman" };
        Vector3 center = new Vector3(p.X, layout.Height(p.X, p.Z), p.Z);
        for (int i = 0; i < ids.Length; i++)
        {
            float ang = i * Mathf.Tau / ids.Length + 0.4f;
            float x = center.X + Mathf.Cos(ang) * 4.6f;
            float z = center.Z + Mathf.Sin(ang) * 4.6f;
            var (cx, cz) = layout.ClampPlayable(x, z, 1.5f);
            Vector3 pos = new Vector3(cx, layout.Height(cx, cz) + 0.08f, cz);
            Enemy e = AddEnemy(p.Id, ids[i], pos);
            e.Alert();
            _trialEnemies.Add(e);
        }
        Sfx.PlayAt("summon_call", center + new Vector3(0f, 1.2f, 0f), -2f, 1.05f);
        Sfx.PlayAt("seal_break", center + new Vector3(0f, 1.0f, 0f), -4f, 1.1f);
        Hud.PushMessage($"{p.NameRu}: стражи пробудились! ({ids.Length})", Palette.Hex("#ff9a5c"), 2.4f);
    }

    private void CompleteTrial()
    {
        RegionRuntime rt = CurrentRuntime;
        if (rt.TrialDone) return;
        rt.TrialDone = true;
        WarlordDef def = WarlordDefs.ForRegion(_regionId);
        RareResourceDef rare = CraftingDefs.RareForArchetype(CurrentRegion, def.Archetype);
        if (rare != null)
        {
            Wallet.Add(rare.Id, 2);
            Hud.PushMessage($"+2 {rare.NameRu} (испытание пройдено!)", Palette.Hex(rare.ColorHex), 3.2f);
        }
        GrantXp(150);
        NotifyStory(StoryRules.SecondaryFlag(_regionId, SecondaryKind.Trial));
        SaveProgress();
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
        bool wasTrialEnemy = _trialEnemies.Contains(enemy);
        if (enemy.SpawnKey >= 0) CurrentRuntime.DeadSpawnKeys.Add(enemy.SpawnKey);
        GrantXp(enemy.Def.XpReward);
        if (Player != null) Player.OnEnemyKilledByPlayer();
        if (wasTrialEnemy)
        {
            _trialEnemies.Remove(enemy);
            if (_trialEnemies.Count == 0) CompleteTrial();
        }

        bool campHasAlive = Enemies.Any(e => e != null && e.IsAlive && e.CampId == enemy.CampId);
        if (!campHasAlive && !string.IsNullOrEmpty(enemy.CampId))
        {
            CampDef camp = RegionLayouts.Current.Camps.FirstOrDefault(c => c.Id == enemy.CampId);
            if (camp != null)
            {
                Hud.PushMessage($"Лагерь зачищен: {camp.Name}!", Palette.Hex("#8fd88f"), 2.6f);
            }
        }
        bool anyAlive = Enemies.Any(e => e != null && e.IsAlive);
        if (!anyAlive)
        {
            Hud.PushMessage($"{RegionLayouts.Current.NameRu}: всё зачищено! Возвращайтесь в пещеру через арку (F).", Palette.Hex("#ffd98a"), 4.0f);
        }
        SaveProgress();
    }

    /// <summary>Победа над полководцем региона: не бежит, погибает всегда; награда и флаг для будущего сюжета.</summary>
    private void HandleWarlordKilled(Enemy enemy)
    {
        CaptainState cap = enemy.Captain;
        if (cap == null) return;
        RegionRuntime rt = CurrentRuntime;
        bool byPlayer = enemy.KilledByPlayer;
        rt.CommanderDefeated = true;
        WarlordDef def = WarlordDefs.ForRegion(_regionId);
        if (byPlayer)
        {
            RareResourceDef rare = CraftingDefs.RareForArchetype(CurrentRegion, cap.Archetype);
            if (rare != null)
            {
                Wallet.Add(rare.Id, def.RareDrop);
                Hud.PushMessage($"+{def.RareDrop} {rare.NameRu}", Palette.Hex(rare.ColorHex), 2.6f);
            }
            GrantXp(def.XpReward);
            if (Player != null) Player.OnEnemyKilledByPlayer();
            Hud.PushMessage($"Полководец повержен: {cap.Name} ({def.TitleRu})! +{def.XpReward} опыта.", Palette.Hex(def.ColorHex), 4.0f);
        }
        else
        {
            Hud.PushMessage($"Полководец пал: {cap.Name} ({def.TitleRu}).", Palette.Hex("#ff9a5c"), 2.8f);
        }
        NotifyStory(StoryRules.WarlordFlag(_regionId));
        if (_assaultActive) EndAssault(true);
        else _seam?.SetState(sealedNow: false, assault: false);
        SaveProgress();
    }

    private void HandleCaptainKilled(Enemy enemy)
    {
        CaptainState cap = enemy.Captain;
        if (cap == null) return;
        if (enemy.IsWarlord)
        {
            HandleWarlordKilled(enemy);
            return;
        }
        bool byPlayer = enemy.KilledByPlayer;
        int eventId = enemy.EventId;
        // Фиксируем титул держателя лагеря до того, как мир обработает смерть.
        bool wasHolder = cap.Status == CaptainStatus.Holder;
        string holderCamp = wasHolder ? cap.CampId : "";
        int holderRank = cap.Rank;
        int xp = 120 + 60 * (Math.Clamp(cap.Rank, 1, 3) - 1);
        var news = Nemesis.OnCaptainKilled(cap.Id, enemy.CaptainDeathCause, enemy.CaptainDeathAbility, enemy.TopDamageSources(), byPlayer);
        if (byPlayer)
        {
            // Редкий ресурс архетипа (обычно 1; «Жадный» даёт 2).
            RareResourceDef rare = CraftingDefs.RareForArchetype(CurrentRegion, cap.Archetype);
            if (rare != null)
            {
                int drop = CaptainRules.RareDropFor(cap);
                Wallet.Add(rare.Id, drop);
                Hud.PushMessage($"+{drop} {rare.NameRu}", Palette.Hex(rare.ColorHex), 2.6f);
            }
            // Ресурс лагеря за победу над его держателем (n = 3/4/5 по рангу держателя).
            if (wasHolder) AwardCampResource(holderCamp, holderRank);
            GrantXp(xp);
            if (Player != null) Player.OnEnemyKilledByPlayer();
            Hud.PushMessage($"Капитан повержен: {cap.Name} ({cap.ArchetypeNameRu}). +{xp} опыта.", Palette.Hex("#ffd98a"), 3.2f);
            foreach (string line in NemesisDialogue.VictoryLines(cap))
            {
                Hud.PushMessage(line, Palette.Hex("#c8d2e0"), 3.4f);
            }
        }
        else
        {
            // Капитан пал в схватке с другим капитаном — тролль не получает ни опыта, ни ресурсов.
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
        if (enemy == null || enemy.Captain == null || enemy.IsWarlord) return;
        CaptainState cap = enemy.Captain;
        int eventId = enemy.EventId;
        bool byPlayer = enemy.EscapedByPlayer;
        bool wasHolder = cap.Status == CaptainStatus.Holder;
        string oldCamp = wasHolder ? cap.CampId : "";
        int holderRank = cap.Rank;
        string lostCampName = wasHolder ? NemesisDefs.CampName(oldCamp) : "";
        var news = Nemesis.OnCaptainEscaped(cap.Id, enemy.TopDamageSources());
        // Не удаляем врага из Enemies синхронно: он уже QueueFree и не IsAlive; удаление сломало бы идущий перебор списка.
        if (byPlayer && wasHolder) AwardCampResource(oldCamp, holderRank);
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

    public void SpawnSpiritWolf(PlayerController owner, int index = 0, double damageOverride = 0, float lifetimeOverride = 0)
    {
        var wolf = new SpiritWolf();
        Vector3 offset = index == 1 ? new Vector3(-1.4f, 0, 1.0f) : index == 2 ? new Vector3(0f, 0, 1.9f) : new Vector3(1.4f, 0, 1.0f);
        Vector3 pos = owner.GlobalPosition + offset;
        pos.Y = owner.GlobalPosition.Y + 0.1f;
        bool upg = owner.Derived.Mods.SpiritGuardianUpgrade;
        double dmg = (damageOverride > 0 ? damageOverride : (upg ? 16.0 : AbilityDefs.SpiritGuardian.BaseDamage)) * owner.Derived.Mods.PetDamageMult;
        float life = lifetimeOverride > 0 ? lifetimeOverride : (upg ? 25f : 15f);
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
