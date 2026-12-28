using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Rpg1.Core;
using Rpg1.Game.UI;

namespace Rpg1.Game;

public enum GameScreen
{
    Cave,
    Forest,
}

/// <summary>Корень игры: состояние экранов, прогресс, сохранение, спавн мира и сущностей.</summary>
public partial class GameRoot : Node
{
    public const string SavePath = "user://save.cfg";

    public static GameRoot Instance { get; private set; }
    public static bool ScreenshotFreezePlayer;
    public static bool ScreenshotFreezeEnemies;
    public static bool ScreenshotInvulnerable;

    public PlayerProgress Progress { get; private set; } = new();
    public PassiveTreeState Tree { get; private set; } = new();
    public TreeBuild Build { get; private set; }
    public List<Enemy> Enemies { get; private set; } = new();

    public PlayerController Player { get; private set; }
    public Node3D WorldRoot { get; private set; }
    public Camera3D ActiveCamera { get; private set; }
    public Hud Hud { get; private set; }
    public TreeScreen TreeScreen { get; private set; }
    public CaveMenu CaveMenu { get; private set; }
    public MapScreen MapScreen { get; private set; }
    public GameScreen Screen { get; private set; } = GameScreen.Cave;

    public bool IsCave => Screen == GameScreen.Cave;
    public bool IsForest => Screen == GameScreen.Forest;
    public bool IsForestPlaying => Screen == GameScreen.Forest && Player != null;
    public bool IsTreeOpen => TreeScreen != null && TreeScreen.Visible;
    public bool IsMapOpen => MapScreen != null && MapScreen.Visible;
    public float DeltaF { get; private set; }
    public bool ScreenshotMode { get; private set; }
    public bool SuppressSave { get; set; }

    private bool _smokeForest;
    private float _smokeTimer;
    private bool _smokeTerrainChecked;
    private float _smokeTerrainY;
    private CanvasLayer _uiLayer;
    private CaveScene _caveScene;
    private ForestWorld _forestWorld;
    private bool _prevEsc, _prevF, _prevM;
    private float _deathTimer = -1f;
    private int _nextEnemySeed = 1;
    private string _pendingNote = "";

    public override void _Ready()
    {
        Instance = this;
        string[] args = OS.GetCmdlineUserArgs();
        foreach (string a in args)
        {
            if (a == "--screenshots") ScreenshotMode = true;
            if (a == "--smoke-forest") _smokeForest = true;
        }
        if (_smokeForest) SuppressSave = true;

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
            EnterForest();
            if (Player != null)
            {
                // Сначала проверяем, что тролль стоит на холме (коллизия рельефа), затем переносим на помост.
                Player.DebugTeleport(new Vector3(26f, Terrain.Height(26f, -56f) + 0.7f, -56f), 0f, -0.2f);
            }
        }
    }

    public override void _Process(double delta)
    {
        DeltaF = (float)delta;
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
                int alive = 0, elevated = 0, initialElevated = 0;
                foreach (Enemy e in Enemies)
                {
                    if (e == null || !e.IsAlive) continue;
                    alive++;
                    if (e.GlobalPosition.Y > 1.3f) elevated++;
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
                bool ok = terrainOk && alive == ForestLayout.TotalEnemies && elevated > initialElevated && py > 2.0f && hp > 0f;
                GD.Print($"[smoke] forest ok={ok}: terrain stand y={_smokeTerrainY:0.00} (hill={expectedHill:0.00}), enemies alive={alive}, on upper level={elevated} (climbed by AI: {elevated - initialElevated}), player hp={hp:0}, player y={py:0.00}");
                GetTree().Quit(ok ? 0 : 1);
            }
            return;
        }
        if (ScreenshotMode) return;

        if (_deathTimer >= 0f)
        {
            _deathTimer -= (float)delta;
            if (_deathTimer < 0f)
            {
                EnterCave("Тролль отступил в пещеру. Лес снова полон людей — но силы при вас.");
            }
            return;
        }

        bool esc = Input.IsKeyPressed(Key.Escape);
        bool f = Input.IsKeyPressed(Key.F);
        bool m = Input.IsKeyPressed(Key.M);
        bool escPressed = esc && !_prevEsc;
        bool fPressed = f && !_prevF;
        bool mPressed = m && !_prevM;
        bool tPressed = Input.IsKeyPressed(Key.T);
        _prevEsc = esc;
        _prevF = f;
        _prevM = m;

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
                    EnterCave("Вы вернулись в логово.");
                }
            }
            else if (escPressed)
            {
                EnterCave("Тролль отступил в пещеру.");
            }
        }
        else if (IsTreeOpen)
        {
            if (escPressed || tPressed) CloseTree();
        }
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
            cfg.Save(SavePath);
        }
        catch (System.Exception ex)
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
        }
        catch (System.Exception ex)
        {
            GD.PrintErr("LoadProgress failed: " + ex.Message);
        }
    }

    public bool ResetSaveAndProgress()
    {
        Progress.Reset();
        Tree.Respec();
        RecomputeBuild();
        SaveProgress();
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
        MapScreen.Close();
        CaveMenu.Visible = true;
        CaveMenu.Note = note;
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

        Hud.Visible = true;
        CaveMenu.Visible = false;
        TreeScreen.Close();
        MapScreen.Close();
        Input.MouseMode = Input.MouseModeEnum.Captured;
        Hud.PushMessage("Лес людей. Изгоните их!", Palette.Hex("#ffd98a"), 3.0f);
        Hud.PushMessage("У арки (F) можно вернуться в пещеру", Palette.Hex("#a7b0c2"), 3.0f);
        SaveProgress();
    }

    private void SpawnForestEnemies()
    {
        _nextEnemySeed = 1;
        foreach (var (campId, x, y, z, spawn) in ForestLayout.EnumerateSpawns3D())
        {
            AddEnemy(campId, spawn.ArchetypeId, new Vector3(x, y + 0.05f, z));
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
        int xp = enemy.Def.XpReward;
        int levelsGained = Progress.AddXp(xp);
        Tree.SetTotalPoints(Progress.TotalPoints);

        if (levelsGained > 0)
        {
            Hud.PushMessage($"Уровень {Progress.Level}! Очки прокачки — в пещере.", Palette.Hex("#ffd98a"), 2.6f);
            if (Player != null)
            {
                Player.AddFocus(10 * levelsGained);
            }
        }

        bool campHasAlive = Enemies.Any(e => e != null && e.IsAlive && e.CampId == enemy.CampId);
        if (!campHasAlive)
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

    public void OnPlayerDied()
    {
        _deathTimer = 2.0f;
    }

    public void SpawnProjectile(ProjectileSpec spec)
    {
        var p = new Projectile();
        p.Setup(this, spec);
        WorldRoot.AddChild(p);
    }

    public void SpawnSpiritWolf(PlayerController owner)
    {
        var wolf = new SpiritWolf();
        Vector3 pos = owner.GlobalPosition + new Vector3(1.4f, 0, 1.0f);
        pos.Y = 0.1f;
        wolf.Setup(this, owner, pos);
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
