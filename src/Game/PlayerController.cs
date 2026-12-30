using System;
using System.Collections.Generic;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

public enum PlayerState
{
    Idle,
    Attack,
    Block,
    Dodge,
    Stagger,
    Leap,
    Flurry,
    Dead,
}

public partial class PlayerController : CharacterBody3D
{
    private GameRoot _game;
    public DerivedStats Derived { get; private set; } = DerivedStats.Compute(StatBlock.Base(), new Modifiers());

    public double Health { get; private set; }
    public double Stamina { get; private set; }
    public double Focus { get; private set; }
    public double MaxHealth => Derived.MaxHealth;
    public double MaxStamina => Derived.MaxStamina;
    public double MaxFocus => Derived.MaxFocus;

    public PlayerState State => _state;
    public Enemy LockTarget { get; private set; }
    public AttackDirection PotentialDirection => _potentialDir;
    public AttackDirection ActiveDirection
    {
        get
        {
            if (_debugActiveOverride.HasValue) return _debugActiveOverride.Value;
            if (_state == PlayerState.Block) return _blockDir;
            if (_state == PlayerState.Attack || _state == PlayerState.Flurry) return _attackDir;
            return _potentialDir;
        }
    }

    public float DodgeCooldownRemaining => _dodgeCooldown;
    public float DodgeCooldownMax => (float)(Balance.DodgeCooldown * Derived.Mods.DodgeCooldownMult);
    public bool IsRooted => _rootTimer > 0f;
    public bool IsSlowed => _slowTimer > 0f;
    public bool InCombat
    {
        get
        {
            if (_game == null) return false;
            foreach (Enemy e in _game.Enemies)
            {
                if (e != null && e.IsAlive && e.GlobalPosition.DistanceTo(GlobalPosition) < 13f) return true;
            }
            return false;
        }
    }

    public float Yaw => _yaw;

    public Camera3D Camera { get; private set; }
    private Node3D _rig;
    private Node3D _model;
    private Node3D _armPivot;
    private MeshInstance3D _club;
    private MeshInstance3D _clubHead;
    private Node3D _equipRoot;
    private Node3D _weaponEquipRoot;
    private CharacterRig _charRig;
    private Node3D _eqHelmet, _eqChest, _eqBracerL, _eqBracerR, _eqShinL, _eqShinR, _eqCloak;
    private const string DefaultClubHex = "#7c5a3c";
    private const string DefaultClubHeadHex = "#6d4e34";

    private float _yaw;
    private float _pitch = -0.22f;
    private float _bodyYaw;
    private Vector2 _mouseFrame;
    private Vector2 _flickBuffer;

    private AttackDirection _potentialDir = AttackDirection.Thrust;
    private AttackDirection _attackDir = AttackDirection.Thrust;
    private AttackDirection _blockDir = AttackDirection.Thrust;
    private AttackDirection? _debugActiveOverride;

    private PlayerState _state = PlayerState.Idle;
    private float _attackTimer;
    private float _attackWindup;
    private float _attackActive;
    private float _attackRecovery;
    private bool _attackHitDone;
    private AttackDirection _attackVisualDir;

    private float _blockTime;
    private float _dodgeTimer;
    private Vector3 _dodgeDir;
    private float _dodgeCooldown;
    private float _postDodgeTimer;
    private float _invulnTimer;
    private float _staggerTimer;
    private float _staminaIdle = 10f;
    private float _rootTimer;
    private float _slowTimer;
    private float _leapTimer;
    private float _leapDuration = 0.45f;
    private Vector3 _leapStart;
    private Vector3 _leapTarget;
    private float _flurryTimer;
    private float _flurryTickTimer;
    private bool _bogSlow;
    private float _highGroundMsgCd;
    // Отдача и импульс: тряска камеры, шаг-выпад при атаке.
    private float _camShake;
    private float _lungeTimer;
    private Vector3 _lungeDir;

    /// <summary>Тролль в ядовитой топи (болото): замедление и урон по времени.</summary>
    public void SetBogSlow(bool inBog) => _bogSlow = inBog;
    public bool IsInBog => _bogSlow;

    /// <summary>Урон от опасности региона (обвал): не блокируется, может оглушить.</summary>
    public void ReceiveHazardDamage(double amount, float stagger)
    {
        if (_state == PlayerState.Dead || GameRoot.ScreenshotInvulnerable) return;
        ApplyDamage(amount);
        if (_state != PlayerState.Dead && stagger > 0f) ReceiveStagger(stagger, false);
    }

    // Сетовые бонусы экипировки (2/4/6 частей одного архетипа-редкости).
    private float _blockCounterTimer;     // Рыцарь 2 «Ответный удар»
    private float _cheatDeathCooldown;    // Рыцарь 4 «Несокрушимый»
    private float _cheatDeathInvuln;      // Рыцарь 4: окно неуязвимости
    private readonly HashSet<Enemy> _dodgeChargeHits = new(); // Рыцарь 6 «Живой таран»
    private int _meleeComboCount;         // Дуэлянт 2 «Серия»
    private float _riposteTimer;          // Дуэлянт 4 «Рипост»
    private float _huntBuffTimer;         // Егерь 4 «Азарт охоты»
    private float _spellChargeTimer;      // Магистр 2 «Рунный заряд»
    private int _spellEchoCounter;        // Магистр 4 «Эхо рун»
    private float _hopeHealCooldown;      // Жрец 2 «Свет надежды»
    private float _stationaryTimer;       // Жрец 6 «Святая земля»
    private float _stationaryFxTimer;
    private int _holyKillDepth;           // Жрец 4 «Кара»: защита от рекурсии

    private bool _prevLmb, _prevRmb, _prevSpace, _prevTab, _prevQ, _prevE, _prevR;

    private readonly Dictionary<string, float> _cooldowns = new();
    private readonly Dictionary<string, float> _cooldownMax = new();
    private readonly HashSet<string> _unlockedFinals = new();

    public IReadOnlyCollection<string> UnlockedFinals => _unlockedFinals;

    /// <summary>Обновить производные характеристики на лету (например, после алтаря в регионе).</summary>
    public void RefreshDerived(DerivedStats derived)
    {
        if (derived == null) return;
        Derived = derived;
        Health = Math.Min(Health, MaxHealth);
        Stamina = Math.Min(Stamina, MaxStamina);
        Focus = Math.Min(Focus, MaxFocus);
    }

    public void Setup(GameRoot game, DerivedStats derived, List<string> finals, Vector3 spawn)
    {
        _game = game;
        Derived = derived;
        Health = MaxHealth;
        Stamina = MaxStamina;
        Focus = MaxFocus;
        _unlockedFinals.Clear();
        if (finals != null)
        {
            foreach (string id in finals) _unlockedFinals.Add(id);
        }
        Position = spawn;
        _yaw = RegionLayouts.Current.SpawnYaw;
        _bodyYaw = RegionLayouts.Current.SpawnYaw;
    }

    public override void _Ready()
    {
        var shape = new CollisionShape3D
        {
            Shape = new CapsuleShape3D { Radius = 0.5f, Height = 2.0f },
            Position = new Vector3(0, 1.0f, 0),
        };
        AddChild(shape);
        FloorSnapLength = 0.45f;
        FloorMaxAngle = Mathf.DegToRad(47f);

        _model = new Node3D();
        AddChild(_model);
        BuildModel();
        _equipRoot = new Node3D { Name = "Equipment" };
        _model.AddChild(_equipRoot);
        _weaponEquipRoot = new Node3D { Name = "WeaponEquipment" };
        _armPivot.AddChild(_weaponEquipRoot);
        // Якоря экипировки на суставах скелета: детали следуют за анимацией.
        _eqHelmet = EquipAnchor(_charRig.Head, "EqHelmet");
        _eqChest = EquipAnchor(_charRig.Chest, "EqChest");
        _eqBracerL = EquipAnchor(_charRig.ForeL, "EqBracerL");
        _eqBracerR = EquipAnchor(_charRig.ForeR, "EqBracerR");
        _eqShinL = EquipAnchor(_charRig.ShinL, "EqShinL");
        _eqShinR = EquipAnchor(_charRig.ShinR, "EqShinR");
        _eqCloak = EquipAnchor(_charRig.Chest, "EqCloak");

        _rig = new Node3D();
        _game.WorldRoot.AddChild(_rig);
        Camera = new Camera3D { Fov = 70f, Position = new Vector3(0.95f, 0.55f, 4.7f), Current = true, Near = 0.1f, Far = 200f };
        _rig.AddChild(Camera);
        _yaw = RegionLayouts.Current.SpawnYaw;
        _bodyYaw = RegionLayouts.Current.SpawnYaw;
        UpdateCamera();
        UpdateModelPose();
    }

    private void BuildModel()
    {
        // Стиль «Гранёный камень»: фасеточный тролль на скелете CharacterRig с процедурными анимациями.
        _charRig = FacetedCharacters.BuildTroll(_model);
        _armPivot = _charRig.WeaponR;
        _club = _charRig.WeaponShaft;
        _clubHead = _charRig.WeaponHead;
    }

    private static Node3D EquipAnchor(Node3D joint, string name)
    {
        var anchor = new Node3D { Name = name };
        joint.AddChild(anchor);
        return anchor;
    }

    private static MeshInstance3D EquipIco(Node3D parent, Vector3 pos, Vector3 scale, Color color, bool metal = false, float emission = 0f, Vector3 rot = default, int subdiv = 1)
    {
        return FacetedCharacters.Equip(parent, FacetedMeshes.Ico(subdiv), pos, scale, color, metal, emission, rot);
    }

    private static MeshInstance3D EquipBox(Node3D parent, Vector3 pos, Vector3 size, Color color, bool metal = false, float emission = 0f, Vector3 rot = default)
    {
        return FacetedCharacters.Equip(parent, FacetedMeshes.Box, pos, size, color, metal, emission, rot);
    }

    private static MeshInstance3D EquipCyl(Node3D parent, Vector3 pos, float radius, float height, Color color, int sides = 8, bool metal = false, float topRatio = 1f, float emission = 0f, Vector3 rot = default)
    {
        return FacetedCharacters.Equip(parent, FacetedMeshes.Cylinder(sides, topRatio), pos, new Vector3(radius, height, radius), color, metal, emission, rot);
    }

    private static MeshInstance3D EquipCrystal(Node3D parent, Vector3 pos, float radius, float halfHeight, Color color, float emission = 0f, Vector3 rot = default)
    {
        return FacetedCharacters.Equip(parent, FacetedMeshes.Crystal(), pos, new Vector3(radius, halfHeight, radius), color, emission <= 0f, emission, rot);
    }

    /// <summary>Визуал надетой экипировки: фасеточные детали на суставах тролля, тонированные цветом редкого ресурса.</summary>
    public void ApplyEquipmentVisuals(EquipmentState equipment, NemesisRegionDef region)
    {
        if (_equipRoot == null || _weaponEquipRoot == null || _charRig == null) return;
        Node3D[] anchors = { _equipRoot, _weaponEquipRoot, _eqHelmet, _eqChest, _eqBracerL, _eqBracerR, _eqShinL, _eqShinR, _eqCloak };
        foreach (Node3D anchor in anchors)
        {
            if (anchor == null) continue;
            foreach (Node n in anchor.GetChildren()) n.QueueFree();
        }
        if (_club != null) _club.MaterialOverride = FacetedPalette.Mat(FacetedPalette.Wood, 0f, 0.62f);
        if (_clubHead != null) _clubHead.MaterialOverride = FacetedPalette.Mat(FacetedPalette.WoodDark, 0f, 0.62f);
        if (equipment == null || region == null) return;

        for (int s = 0; s < EquipmentSlots.Count; s++)
        {
            EquipmentSlot slot = (EquipmentSlot)s;
            int tier = equipment.EquippedTierOf(slot);
            int a = equipment.EquippedArchOf(slot);
            if (tier < 0 || tier >= CraftingDefs.RegionCount || a < 0 || a >= CraftingDefs.RareCount) continue;
            CaptainArchetype arch = (CaptainArchetype)a;
            if (!equipment.Owns(tier, slot, arch)) continue;
            NemesisRegionDef itemRegion = NemesisDefs.Region(CraftingDefs.RegionIdOfTier(tier));
            RareResourceDef rare = CraftingDefs.RareForArchetype(itemRegion, arch);
            if (rare == null) continue;
            Color col = FacetedPalette.C(rare.ColorHex);
            Color accent = col.Lightened(0.10f);
            Color dark = col.Darkened(0.32f);
            switch (slot)
            {
                case EquipmentSlot.Weapon:
                    if (_club != null) _club.MaterialOverride = FacetedPalette.Mat(dark, 0.08f, 0.55f);
                    if (_clubHead != null) _clubHead.MaterialOverride = FacetedPalette.Mat(col, 0.15f, 0.48f);
                    EquipCyl(_weaponEquipRoot, new Vector3(0, .56f, 0), .116f, .085f, accent, 8, true);
                    EquipCyl(_weaponEquipRoot, new Vector3(0, .50f, 0), .108f, .032f, dark, 8, true);
                    EquipIco(_weaponEquipRoot, new Vector3(0, .56f, -.12f), new Vector3(.07f, .07f, .038f), accent, true);
                    EquipIco(_weaponEquipRoot, new Vector3(0, .56f, -.145f), new Vector3(.034f, .034f, .024f), col, false, 0.55f);
                    for (int i = 0; i < 4; i++) EquipCrystal(_weaponEquipRoot, new Vector3(0, .08f + i * .10f, -.092f), .032f, .075f, col, 0.75f, new Vector3(.1f, 0, i % 2 == 0 ? -.3f : .35f));
                    EquipCrystal(_weaponEquipRoot, new Vector3(.27f, .95f, 0), .058f, .14f, accent, 0f, new Vector3(0, 0, -1.1f));
                    EquipCrystal(_weaponEquipRoot, new Vector3(-.27f, .95f, 0), .058f, .14f, accent, 0f, new Vector3(0, 0, 1.1f));
                    EquipCrystal(_weaponEquipRoot, new Vector3(0, 1.215f, 0), .055f, .125f, accent, 0f);
                    EquipCrystal(_weaponEquipRoot, new Vector3(0, .95f, -.25f), .05f, .11f, col, 0.8f, new Vector3(1.15f, 0, 0));
                    EquipIco(_weaponEquipRoot, new Vector3(0, -.16f, 0), new Vector3(.09f, .08f, .09f), accent, true);
                    break;
                case EquipmentSlot.Helmet:
                    EquipCyl(_eqHelmet, new Vector3(0, .25f, -.01f), .325f, .075f, dark, 10, true);
                    EquipIco(_eqHelmet, new Vector3(0, .355f, -.005f), new Vector3(.31f, .215f, .30f), col);
                    EquipIco(_eqHelmet, new Vector3(0, .35f, -.03f), new Vector3(.27f, .195f, .285f), accent, true);
                    EquipCyl(_eqHelmet, new Vector3(0, .265f, -.01f), .332f, .04f, accent, 10, true);
                    EquipBox(_eqHelmet, new Vector3(0, .41f, 0), new Vector3(.06f, .15f, .46f), accent, true);
                    EquipBox(_eqHelmet, new Vector3(0, .20f, -.30f), new Vector3(.075f, .22f, .05f), accent, true);
                    EquipIco(_eqHelmet, new Vector3(0, .31f, -.305f), new Vector3(.085f, .085f, .05f), accent, true);
                    EquipIco(_eqHelmet, new Vector3(0, .31f, -.335f), new Vector3(.045f, .045f, .028f), col, false, 0.65f);
                    EquipCrystal(_eqHelmet, new Vector3(.345f, .385f, -.005f), .058f, .16f, accent, 0f, new Vector3(0, 0, -.85f));
                    EquipCrystal(_eqHelmet, new Vector3(-.345f, .385f, -.005f), .058f, .16f, accent, 0f, new Vector3(0, 0, .85f));
                    EquipIco(_eqHelmet, new Vector3(.305f, .30f, -.02f), new Vector3(.062f, .062f, .07f), col, true);
                    EquipIco(_eqHelmet, new Vector3(-.305f, .30f, -.02f), new Vector3(.062f, .062f, .07f), col, true);
                    break;
                case EquipmentSlot.Chest:
                    EquipIco(_eqChest, new Vector3(0, .07f, -.18f), new Vector3(.46f, .28f, .24f), col);
                    EquipIco(_eqChest, new Vector3(0, .09f, -.33f), new Vector3(.28f, .20f, .12f), accent, true);
                    EquipIco(_eqChest, new Vector3(0, .10f, -.42f), new Vector3(.10f, .12f, .04f), accent, true);
                    EquipIco(_eqChest, new Vector3(0, .10f, -.447f), new Vector3(.05f, .06f, .025f), col, false, 0.65f);
                    EquipCyl(_eqChest, new Vector3(0, .40f, 0), .30f, .095f, dark, 8, true);
                    EquipCyl(_eqChest, new Vector3(0, .45f, 0), .285f, .04f, accent, 8, true);
                    EquipCyl(_eqChest, new Vector3(0, -.01f, 0), .49f, .085f, accent, 8, true);
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        EquipIco(_eqChest, new Vector3(sx * .36f, .34f, 0), new Vector3(.26f, .18f, .26f), col);
                        EquipIco(_eqChest, new Vector3(sx * .39f, .41f, 0), new Vector3(.20f, .11f, .22f), accent, true);
                        EquipIco(_eqChest, new Vector3(sx * .40f, .33f, 0), new Vector3(.075f, .075f, .075f), col, true);
                        EquipCrystal(_eqChest, new Vector3(sx * .565f, .46f, 0f), .055f, .13f, accent, 0f, new Vector3(0, 0, -sx * .9f));
                        EquipIco(_eqChest, new Vector3(sx * .33f, .35f, -.10f), new Vector3(.055f, .055f, .05f), col, true);
                        EquipCrystal(_eqChest, new Vector3(sx * .19f, -.015f, -.44f), .028f, .06f, col, 0.7f, new Vector3(0, 0, -sx * .25f));
                    }
                    EquipBox(_eqChest, new Vector3(0, -.03f, -.485f), new Vector3(.13f, .12f, .045f), accent, true);
                    EquipIco(_eqChest, new Vector3(0, -.03f, -.515f), new Vector3(.05f, .05f, .028f), col, false, 0.65f);
                    break;
                case EquipmentSlot.Bracers:
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        Node3D anchor = sx < 0 ? _eqBracerL : _eqBracerR;
                        EquipCyl(anchor, new Vector3(0, -.17f, 0), .175f, .26f, col, 8, true, .92f);
                        EquipCyl(anchor, new Vector3(0, -.05f, 0), .185f, .045f, accent, 8, true);
                        EquipCyl(anchor, new Vector3(0, -.29f, 0), .162f, .045f, accent, 8, true);
                        EquipIco(anchor, new Vector3(0, -.17f, -.15f), new Vector3(.125f, .20f, .06f), accent, true);
                        EquipIco(anchor, new Vector3(sx * .16f, -.17f, 0), new Vector3(.065f, .11f, .10f), accent, true);
                        EquipCrystal(anchor, new Vector3(sx * .205f, -.17f, 0), .04f, .085f, accent, 2.1f, new Vector3(0, 0, -sx * .25f));
                    }
                    break;
                case EquipmentSlot.Greaves:
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        Node3D anchor = sx < 0 ? _eqShinL : _eqShinR;
                        EquipIco(anchor, new Vector3(0, -.025f, -.11f), new Vector3(.165f, .155f, .11f), col);
                        EquipIco(anchor, new Vector3(0, -.025f, -.17f), new Vector3(.115f, .115f, .06f), accent, true);
                        EquipCrystal(anchor, new Vector3(0, -.025f, -.235f), .046f, .10f, accent, 0f, new Vector3(1.05f, 0, 0));
                        EquipCyl(anchor, new Vector3(0, -.25f, 0), .176f, .32f, col, 8, true, .86f);
                        EquipCyl(anchor, new Vector3(0, -.105f, 0), .186f, .045f, accent, 8, true);
                        EquipCyl(anchor, new Vector3(0, -.40f, 0), .168f, .045f, accent, 8, true);
                        EquipIco(anchor, new Vector3(0, -.25f, -.145f), new Vector3(.095f, .21f, .045f), accent, true);
                        EquipIco(anchor, new Vector3(sx * .16f, -.24f, 0), new Vector3(.06f, .10f, .09f), accent, true);
                        EquipCrystal(anchor, new Vector3(sx * .205f, -.24f, 0), .036f, .08f, accent, 2.1f, new Vector3(0, 0, -sx * .22f));
                    }
                    break;
                case EquipmentSlot.Cloak:
                    EquipBox(_eqCloak, new Vector3(0, -.15f, .50f), new Vector3(.96f, 1.02f, .055f), col, rot: new Vector3(-.08f, 0, 0));
                    EquipBox(_eqCloak, new Vector3(0, -.15f, .535f), new Vector3(.38f, 0.97f, .045f), dark, rot: new Vector3(-.08f, 0, 0));
                    EquipBox(_eqCloak, new Vector3(0, -.16f, .562f), new Vector3(.12f, .92f, .032f), accent, rot: new Vector3(-.08f, 0, 0));
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        EquipBox(_eqCloak, new Vector3(sx * .34f, -.15f, .455f), new Vector3(.20f, 1.0f, .05f), col.Darkened(.12f), rot: new Vector3(-.08f, sx * -.08f, sx * .10f));
                        EquipBox(_eqCloak, new Vector3(sx * .445f, -.15f, .45f), new Vector3(.045f, .96f, .045f), accent, rot: new Vector3(-.08f, sx * -.08f, sx * .10f));
                        EquipIco(_eqCloak, new Vector3(sx * .36f, .34f, -.19f), new Vector3(.085f, .08f, .06f), accent, true);
                        EquipIco(_eqCloak, new Vector3(sx * .36f, .34f, -.23f), new Vector3(.04f, .04f, .03f), accent, false, 2.0f);
                    }
                    EquipBox(_eqCloak, new Vector3(0, .40f, .18f), new Vector3(.78f, .13f, .32f), col.Darkened(.2f), rot: new Vector3(-.15f, 0, 0));
                    EquipBox(_eqCloak, new Vector3(0, .44f, .17f), new Vector3(.80f, .045f, .34f), accent, rot: new Vector3(-.15f, 0, 0));
                    for (int i = 0; i < 4; i++)
                    {
                        float ox = (i - 1.5f) * .24f;
                        EquipCrystal(_eqCloak, new Vector3(ox, -.70f - (i % 2) * .035f, .575f), .045f, .095f, i % 2 == 0 ? accent : dark, 0f, new Vector3(-.08f, 0, ox * .3f));
                    }
                    break;
            }
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (_game != null && _game.IsCutsceneActive) return;
        if (@event is InputEventMouseMotion mm && Input.MouseMode == Input.MouseModeEnum.Captured && _state != PlayerState.Dead)
        {
            _mouseFrame += mm.Relative;
            _flickBuffer += mm.Relative;
        }
    }

    /// <summary>После катсцены сбрасывает накопленный обзор и «удержания» клавиш, чтобы не сработал случайный рывок/атака.</summary>
    public void ClearInputAfterCutscene()
    {
        _mouseFrame = Vector2.Zero;
        _flickBuffer = Vector2.Zero;
        _prevLmb = Input.IsMouseButtonPressed(MouseButton.Left);
        _prevRmb = Input.IsMouseButtonPressed(MouseButton.Right);
        _prevSpace = Input.IsKeyPressed(Key.Space);
        _prevTab = Input.IsKeyPressed(Key.Tab);
        _prevQ = Input.IsKeyPressed(Key.Q);
        _prevE = Input.IsKeyPressed(Key.E);
        _prevR = Input.IsKeyPressed(Key.R);
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        if (_game == null || !_game.IsForestPlaying) return;
        if (_game.IsCutsceneActive)
        {
            // Катсцена ведёт отдельная кинокамера; тролль замирает и не крутит камеру.
            Velocity = Vector3.Zero;
            UpdateModelPose();
            return;
        }
        if (_game.IsMapOpen || _game.IsDialogueOpen)
        {
            Velocity = Vector3.Zero;
            UpdateCamera();
            return;
        }
        if (GameRoot.ScreenshotFreezePlayer)
        {
            UpdateCamera();
            UpdateModelPose();
            return;
        }

        TickTimers(dt);
        HandleDirectionInput(dt);

        if (_state == PlayerState.Dead)
        {
            Velocity = Vector3.Zero;
            UpdateCamera();
            UpdateModelPose();
            return;
        }

        HandleStaggerAndDodgeState(dt);
        if (_state == PlayerState.Stagger)
        {
            ApplyGravityAndMove(dt, 0f);
            UpdateCamera();
            UpdateModelPose();
            return;
        }

        if (_state == PlayerState.Leap)
        {
            TickLeap(dt);
            UpdateCamera();
            UpdateModelPose();
            return;
        }
        if (_state == PlayerState.Dodge)
        {
            TickDodge(dt);
            UpdateCamera();
            UpdateModelPose();
            return;
        }

        bool lmb = Input.IsMouseButtonPressed(MouseButton.Left);
        bool rmb = Input.IsMouseButtonPressed(MouseButton.Right);
        bool lmbPressed = lmb && !_prevLmb;
        bool rmbPressed = rmb && !_prevRmb;
        bool spacePressed = Input.IsKeyPressed(Key.Space) && !_prevSpace;
        bool tabPressed = Input.IsKeyPressed(Key.Tab) && !_prevTab;
        bool qPressed = Input.IsKeyPressed(Key.Q) && !_prevQ;
        bool ePressed = Input.IsKeyPressed(Key.E) && !_prevE;
        bool rPressed = Input.IsKeyPressed(Key.R) && !_prevR;
        _prevLmb = lmb; _prevRmb = rmb; _prevSpace = Input.IsKeyPressed(Key.Space); _prevTab = Input.IsKeyPressed(Key.Tab);
        _prevQ = Input.IsKeyPressed(Key.Q); _prevE = Input.IsKeyPressed(Key.E); _prevR = Input.IsKeyPressed(Key.R);

        if (tabPressed) ToggleLock();
        UpdateLockTarget();

        if (qPressed) TryUseAbility("fire_bolt");
        if (ePressed) TryUseAbility("spirit_bolt");
        if (rPressed)
        {
            foreach (string id in _unlockedFinals)
            {
                if (TryUseAbility(id)) break;
            }
        }

        if (spacePressed) TryDodge();

        // Атака / блок
        if (_state == PlayerState.Block)
        {
            _blockDir = _potentialDir;
            _blockTime += dt;
            if (lmbPressed)
            {
                StartAttack();
            }
            else if (!rmb)
            {
                _state = PlayerState.Idle;
                _blockTime = 0f;
            }
        }
        else if (_state == PlayerState.Attack)
        {
            _attackTimer += dt;
            if (_attackTimer < _attackWindup)
            {
                if (rmbPressed)
                {
                    // Отмена замаха в блок.
                    _state = PlayerState.Block;
                    _blockDir = _potentialDir;
                    _blockTime = 0f;
                }
            }
            else
            {
                if (!_attackHitDone)
                {
                    _attackHitDone = true;
                    PerformMeleeHit();
                }
                if (_attackTimer >= _attackWindup + _attackActive + _attackRecovery)
                {
                    _state = PlayerState.Idle;
                }
            }
        }
        else if (_state == PlayerState.Flurry)
        {
            TickFlurry(dt);
        }
        else if (_state == PlayerState.Idle)
        {
            if (lmbPressed) StartAttack();
            else if (rmb)
            {
                _state = PlayerState.Block;
                _blockDir = _potentialDir;
                _blockTime = 0f;
            }
        }

        // Движение
        float speedMult = 1f;
        if (_state == PlayerState.Attack) speedMult = 0.35f;
        else if (_state == PlayerState.Flurry) speedMult = 0f;
        else if (_state == PlayerState.Block) speedMult = (float)Balance.MoveSpeedBlockMult;
        if (_rootTimer > 0f) speedMult = 0f;
        if (_slowTimer > 0f) speedMult *= _slowMoveMult;
        ApplyGravityAndMove(dt, speedMult);
        UpdateFootsteps(dt);

        if (_state == PlayerState.Idle && Velocity.LengthSquared() > 0.2f)
        {
            _bodyYaw = SmoothAngle(_bodyYaw, Mathf.Atan2(-Velocity.X, -Velocity.Z), 12f * dt);
        }

        UpdateCamera();
        UpdateModelPose();
    }

    private float _stepAccum;
    private bool _stepHardNext;

    /// <summary>Шаги тяжёлого тролля: по земле/траве — мягкий удар, по помосту и камню тоннелей — жёсткий.</summary>
    private void UpdateFootsteps(float dt)
    {
        if (_state == PlayerState.Dead || _state == PlayerState.Leap || _state == PlayerState.Dodge || !IsOnFloor())
        {
            return;
        }
        float speed = new Vector2(Velocity.X, Velocity.Z).Length();
        if (speed < 1.2f)
        {
            _stepAccum = Mathf.Min(_stepAccum, 1.6f);
            return;
        }
        _stepAccum += speed * dt;
        float stride = 2.15f + Mathf.Clamp((speed - 6f) * 0.08f, 0f, 0.5f);
        if (_stepAccum < stride) return;
        _stepAccum = 0f;
        string region = RegionLayouts.Current.RegionId;
        bool hard = GlobalPosition.Y > 2.2f || region == "underground" || (region == "highlands" && _stepHardNext);
        _stepHardNext = !_stepHardNext;
        string id = hard ? "step_hard" : "step_soft";
        Sfx.PlayAt(id, GlobalPosition + new Vector3(0f, 0.12f, 0f), 0f, 1f);
    }

    private void TickTimers(float dt)
    {
        List<string> keys = new List<string>(_cooldowns.Keys);
        foreach (string k in keys) _cooldowns[k] = Mathf.Max(0f, _cooldowns[k] - dt);
        _dodgeCooldown = Mathf.Max(0f, _dodgeCooldown - dt);
        _postDodgeTimer = Mathf.Max(0f, _postDodgeTimer - dt);
        _invulnTimer = Mathf.Max(0f, _invulnTimer - dt);
        _rootTimer = Mathf.Max(0f, _rootTimer - dt);
        _slowTimer = Mathf.Max(0f, _slowTimer - dt);
        _blockCounterTimer = Mathf.Max(0f, _blockCounterTimer - dt);
        _riposteTimer = Mathf.Max(0f, _riposteTimer - dt);
        _cheatDeathCooldown = Mathf.Max(0f, _cheatDeathCooldown - dt);
        _cheatDeathInvuln = Mathf.Max(0f, _cheatDeathInvuln - dt);
        _highGroundMsgCd = Mathf.Max(0f, _highGroundMsgCd - dt);
        _huntBuffTimer = Mathf.Max(0f, _huntBuffTimer - dt);
        _spellChargeTimer = Mathf.Max(0f, _spellChargeTimer - dt);
        _hopeHealCooldown = Mathf.Max(0f, _hopeHealCooldown - dt);
        _camShake = Mathf.Max(0f, _camShake - dt * 2.6f);
        _lungeTimer = Mathf.Max(0f, _lungeTimer - dt);
        bool standing = Velocity.LengthSquared() < 0.02f && (_state == PlayerState.Idle || _state == PlayerState.Block);
        if (standing) _stationaryTimer += dt; else _stationaryTimer = 0f;
        _staminaIdle += dt;

        if (_staminaIdle > Balance.StaminaRegenDelay && _state != PlayerState.Block && _state != PlayerState.Attack)
        {
            Stamina = Math.Min(MaxStamina, Stamina + Balance.StaminaRegenPerSec * Derived.Mods.StaminaRegenMult * dt);
        }

        bool inCombat = InCombat;
        Focus = Math.Min(MaxFocus, Focus + Derived.FocusRegen * dt);
        if (inCombat && Derived.Mods.InCombatRegen > 0)
        {
            Health = Math.Min(MaxHealth, Health + Derived.Mods.InCombatRegen * dt);
        }
        if (Derived.Mods.HealthRegen > 0)
        {
            Health = Math.Min(MaxHealth, Health + Derived.Mods.HealthRegen * dt);
        }
        // Жрец 6 «Святая земля»: стоя на месте, тролль исцеляется и светится.
        if (Derived.Mods.SetPriest6 && _stationaryTimer >= 1.5f)
        {
            double p6Regen = Math.Min(0.05, 0.02 * Derived.Mods.SetPriestScale);
            Health = Math.Min(MaxHealth, Health + MaxHealth * p6Regen * dt);
            _stationaryFxTimer -= dt;
            if (_stationaryFxTimer <= 0f)
            {
                _stationaryFxTimer = 0.75f;
                FxRing.Spawn(_game.WorldRoot, GlobalPosition, 2.6f, Palette.Hex("#f0e0a8"), 0.55f);
            }
        }
    }

    private void HandleDirectionInput(float dt)
    {
        if (_mouseFrame.LengthSquared() > 0.0001f)
        {
            if (LockTarget == null)
            {
                _yaw -= _mouseFrame.X * 0.0023f;
                _pitch = Mathf.Clamp(_pitch - _mouseFrame.Y * 0.0021f, -0.78f, 0.18f);
            }
            _mouseFrame = Vector2.Zero;
        }

        if (_flickBuffer.LengthSquared() >= DirectionResolver.MinFlickPixels * DirectionResolver.MinFlickPixels)
        {
            if (DirectionResolver.TryResolve(_flickBuffer.X, _flickBuffer.Y, out AttackDirection dir))
            {
                SetPotentialDirection(dir);
            }
            _flickBuffer = Vector2.Zero;
        }
    }

    public void SetPotentialDirection(AttackDirection dir) => _potentialDir = dir;

    private Vector3 CameraForwardFlat()
    {
        return new Vector3(-Mathf.Sin(_yaw), 0f, -Mathf.Cos(_yaw)).Normalized();
    }

    private Vector3 CameraRightFlat()
    {
        return new Vector3(Mathf.Cos(_yaw), 0f, -Mathf.Sin(_yaw)).Normalized();
    }

    private void ApplyGravityAndMove(float dt, float speedMult)
    {
        Vector3 velocity = Velocity;
        if (!IsOnFloor()) velocity.Y -= 22f * dt;
        else velocity.Y = -0.5f;

        Vector2 input = Vector2.Zero;
        if (speedMult > 0f)
        {
            if (Input.IsKeyPressed(Key.W)) input.Y -= 1f;
            if (Input.IsKeyPressed(Key.S)) input.Y += 1f;
            if (Input.IsKeyPressed(Key.A)) input.X -= 1f;
            if (Input.IsKeyPressed(Key.D)) input.X += 1f;
            if (input.LengthSquared() > 0.01f) input = input.Normalized();
        }

        Vector3 moveDir = CameraForwardFlat() * (-input.Y) + CameraRightFlat() * input.X;
        float speed = (float)Derived.MoveSpeed * speedMult * (_huntBuffTimer > 0f ? (float)(1.0 + 0.25 * Derived.Mods.SetRangerScale) : 1f);
        if (_bogSlow) speed *= 0.6f;
        Vector3 wind = _game != null ? RegionLayouts.Current.WindVectorAt(GlobalPosition, _game.PlayTime) : Vector3.Zero;
        velocity.X = moveDir.X * speed + wind.X;
        velocity.Z = moveDir.Z * speed + wind.Z;
        if (_lungeTimer > 0f && _state == PlayerState.Attack)
        {
            float lk = _lungeTimer / 0.22f;
            float lungeSpeed = (float)Derived.MoveSpeed * 0.62f * lk;
            velocity.X += _lungeDir.X * lungeSpeed;
            velocity.Z += _lungeDir.Z * lungeSpeed;
        }
        Velocity = velocity;
        MoveAndSlide();

        ClampToZone();
    }

    private void ClampToZone()
    {
        Vector3 p = GlobalPosition;
        var (cx, cz) = RegionLayouts.Current.ClampPlayable(p.X, p.Z, 0.6f);
        if (_game != null && _game.IsAssaultActive)
        {
            var (ax, az) = _game.ClampAssaultArena(new Vector3(cx, p.Y, cz), 0.8f);
            cx = ax;
            cz = az;
        }
        if (cx != p.X || cz != p.Z)
        {
            p.X = cx;
            p.Z = cz;
            GlobalPosition = p;
        }
    }

    /// <summary>Тряска камеры при ударах, блоке и мощных способностях (затухает сама).</summary>
    public void AddCameraShake(float strength)
    {
        if (GameRoot.ScreenshotModeActive) return;
        _camShake = Mathf.Clamp(Mathf.Max(_camShake, strength), 0f, 1.2f);
    }

    /// <summary>Обездвижить тролля (цепи/капканы полководца).</summary>
    public void ApplyRoot(float seconds)
    {
        if (_state == PlayerState.Dead || GameRoot.ScreenshotInvulnerable) return;
        _rootTimer = Mathf.Max(_rootTimer, seconds);
    }

    /// <summary>Замедлить тролля (воронка бездны).</summary>
    public void ApplySlow(float seconds, float moveMult = 0.55f)
    {
        if (_state == PlayerState.Dead || GameRoot.ScreenshotInvulnerable) return;
        _slowTimer = Mathf.Max(_slowTimer, seconds);
        _slowMoveMult = Mathf.Clamp(moveMult, 0.2f, 1f);
    }

    private float _slowMoveMult = 0.75f;

    /// <summary>Принудительное смещение (отбрасывание ударной волной) с учётом границ арены.</summary>
    public void ApplyForcedMove(Vector3 delta)
    {
        if (_state == PlayerState.Dead || GameRoot.ScreenshotInvulnerable) return;
        Vector3 p = GlobalPosition + delta;
        ClampToZoneAt(ref p);
        GlobalPosition = p;
    }

    private void ClampToZoneAt(ref Vector3 p)
    {
        var (cx, cz) = RegionLayouts.Current.ClampPlayable(p.X, p.Z, 1.2f);
        if (_game != null && _game.IsAssaultActive)
        {
            var (ax, az) = _game.ClampAssaultArena(new Vector3(cx, p.Y, cz), 1.0f);
            cx = ax;
            cz = az;
        }
        p.X = cx;
        p.Z = cz;
    }

    private void StartAttack()
    {
        bool freeRiposte = Derived.Mods.SetDuelist4 && _riposteTimer > 0f;
        float staminaCost = (float)(Balance.AttackStaminaCost * Derived.Mods.AttackStaminaMult);
        if (!freeRiposte && Stamina < staminaCost)
        {
            _game.Hud.PushMessage("Не хватает выносливости", Palette.Hex("#ffcf4a"), 0.8f);
            return;
        }
        if (!freeRiposte) SpendStamina(staminaCost);
        double asm = Math.Max(0.3, Derived.AttackSpeedMult) * (_huntBuffTimer > 0f ? 1.0 + 0.20 * Derived.Mods.SetRangerScale : 1.0);
        _attackWindup = (float)(Balance.AttackWindup / asm);
        _attackActive = (float)(Balance.AttackActive / asm);
        _attackRecovery = (float)(Balance.AttackRecovery / asm);
        _attackTimer = 0f;
        _attackHitDone = false;
        _attackDir = _potentialDir;
        _attackVisualDir = _attackDir;
        _state = PlayerState.Attack;
        _blockTime = 0f;
        FaceCameraOrTarget();
        _lungeDir = AttackForward();
        _lungeTimer = 0.22f;
        AddCameraShake(0.1f);
        Sfx.PlayAt(_attackDir == AttackDirection.Overhead ? "swing_heavy" : "swing_light", GlobalPosition + new Vector3(0f, 1.2f, 0f), -1f, 1f);
    }

    private void FaceCameraOrTarget()
    {
        if (LockTarget != null && LockTarget.IsAlive)
        {
            Vector3 d = LockTarget.GlobalPosition - GlobalPosition;
            _bodyYaw = Mathf.Atan2(-d.X, -d.Z);
        }
        else
        {
            _bodyYaw = _yaw;
        }
    }

    private Vector3 AttackForward()
    {
        if (LockTarget != null && LockTarget.IsAlive)
        {
            Vector3 d = LockTarget.GlobalPosition - GlobalPosition;
            d.Y = 0;
            if (d.LengthSquared() > 0.01f) return d.Normalized();
        }
        return new Vector3(-Mathf.Sin(_bodyYaw), 0f, -Mathf.Cos(_bodyYaw)).Normalized();
    }

    private double ComputeMeleeDamage()
    {
        double dmg = Derived.MeleeDamage * Derived.Mods.MeleeDamageMult;
        double ratio = MaxHealth > 0 ? Health / MaxHealth : 1.0;
        if (ratio < Balance.LowHpThreshold) dmg *= 1.0 + Derived.Mods.LowHpDamageBonus;
        if (ratio < Balance.IntersectionLowHpThreshold) dmg *= 1.0 + Derived.Mods.IntersectionLowHpDamageBonus;
        if (_postDodgeTimer > 0f) dmg *= 1.0 + Derived.Mods.PostDodgeDamageBonus;
        if (Derived.Mods.SetKnight2 && _blockCounterTimer > 0f) dmg *= 1.0 + 0.60 * Derived.Mods.SetKnightScale;   // «Ответный удар»
        if (Derived.Mods.SetDuelist4 && _riposteTimer > 0f) dmg *= 1.0 + 1.0 * Derived.Mods.SetDuelistScale;       // «Рипост»
        return dmg;
    }

    private double ComputeSpellDamage(double baseAmount)
    {
        double dmg = baseAmount * Derived.SpellPower * Derived.Mods.SpellDamageMult * (1.0 + Derived.Mods.SpellDamageBonusAll);
        if (_postDodgeTimer > 0f) dmg *= 1.0 + Derived.Mods.PostDodgeDamageBonus;
        return dmg;
    }

    private void PerformMeleeHit()
    {
        Vector3 forward = AttackForward();
        Color slashCol = _attackDir switch
        {
            AttackDirection.Overhead => Palette.Hex("#ffe2a0"),
            AttackDirection.Left => Palette.Hex("#d9e8ff"),
            AttackDirection.Right => Palette.Hex("#ffd9b0"),
            _ => Palette.Hex("#fff0c8"),
        };
        FxSlash.Spawn(_game.WorldRoot, GlobalPosition, _bodyYaw, _attackDir, slashCol, _attackDir == AttackDirection.Overhead ? 3.0f : 2.7f, 0.24f);
        double damage = ComputeMeleeDamage();
        double staggerMult = Derived.Mods.StaggerPowerMult;
        double guardBreakMult = 1.0 + Derived.Mods.GuardBreakBonus;
        float highGroundBonus = RegionLayouts.Current.HighGroundDamageBonus;
        bool highGroundHit = false;
        bool any = false;
        bool landedAny = false;
        // Дуэлянт 6 «Вихрь»: после рывка атака бьёт по кругу.
        bool whirl = Derived.Mods.SetDuelist6 && _postDodgeTimer > 0f;
        float whirlRadius = (float)(3.0 + 0.8 * (Derived.Mods.SetDuelistScale - 1.0));
        float reach = whirl ? whirlRadius + 0.45f : (float)Balance.PlayerMeleeRange + 0.45f;
        // Дуэлянт 2 «Серия»: каждый третий подряд удар усилен.
        bool comboHit = false;
        if (Derived.Mods.SetDuelist2)
        {
            _meleeComboCount++;
            if (_meleeComboCount >= 3)
            {
                comboHit = true;
                damage *= 1.0 + 0.60 * Derived.Mods.SetDuelistScale;
            }
        }
        foreach (Enemy e in _game.Enemies)
        {
            if (e == null || !e.IsAlive) continue;
            if (Mathf.Abs(e.GlobalPosition.Y - GlobalPosition.Y) > 1.8f) continue;
            Vector3 to = e.GlobalPosition - GlobalPosition;
            to.Y = 0;
            float dist = to.Length();
            if (dist > reach) continue;
            if (!whirl && dist > 1.3f)
            {
                float angle = Mathf.RadToDeg(Mathf.Acos(Mathf.Clamp(forward.Dot(to.Normalized()), -1f, 1f)));
                if (angle > Balance.PlayerMeleeHalfAngleDeg) continue;
            }
            double hitDamage = damage;
            if (highGroundBonus > 0f && GlobalPosition.Y > e.GlobalPosition.Y + 1.2f)
            {
                hitDamage *= 1.0 + highGroundBonus;
                highGroundHit = true;
            }
            MeleeResolution res = e.ReceiveMeleeAttack(_attackDir, hitDamage, staggerMult, guardBreakMult);
            any = true;
            bool landed = (res.Outcome == MeleeOutcome.Hit || res.Outcome == MeleeOutcome.GuardBroken) && res.Damage > 0;
            if (landed) landedAny = true;
            if (landed && Derived.Mods.LifeStealMelee > 0)
            {
                Heal(res.Damage * Derived.Mods.LifeStealMelee);
            }
            if (landed && Derived.Mods.SetRanger2)
            {
                e.ApplyBleed(4f, (float)(6.0 * Derived.Mods.SetRangerScale)); // «Кровопускание»
            }
            if ((res.Outcome == MeleeOutcome.Hit || res.Outcome == MeleeOutcome.GuardBroken) && Derived.Mods.UnlockSpellMark)
            {
                e.ApplyMark((float)Balance.MarkDuration);
            }
            if (res.Outcome == MeleeOutcome.GuardBroken)
            {
                _game.Hud.PushMessage(res.DefenderGuardBroken ? "ПРОБИТИЕ!" : "ПРОБИТИЕ!", Palette.Hex("#ffb347"), 0.8f);
            }
            else if (res.Outcome == MeleeOutcome.Blocked)
            {
                _game.Hud.PushMessage("Блок", Palette.Hex("#b9c4cf"), 0.6f);
            }
        }
        if (Derived.Mods.SetDuelist2)
        {
            if (comboHit)
            {
                _meleeComboCount = 0;
                if (landedAny)
                {
                    Stamina = Math.Min(MaxStamina, Stamina + Math.Round(8 * Derived.Mods.SetDuelistScale));
                    _game.Hud.PushMessage("Серия!", Palette.Hex("#e3b341"), 0.9f);
                }
            }
            else if (!landedAny && _meleeComboCount > 0)
            {
                _meleeComboCount--; // промах/блок не продвигает серию
            }
        }
        // Магистр 2 «Рунный заряд»: после способности удар выпускает волну магии.
        if (Derived.Mods.SetMage2 && _spellChargeTimer > 0f && any)
        {
            _spellChargeTimer = 0f;
            float chargeRadius = (float)(2.5 + 0.5 * (Derived.Mods.SetMageScale - 1.0));
            Vector3 center = GlobalPosition + forward * 1.6f;
            FxRing.Spawn(_game.WorldRoot, center, chargeRadius, Palette.Hex("#9a7ad9"), 0.35f);
            _game.Hud.PushMessage("Рунный заряд!", Palette.Hex("#9a7ad9"), 0.9f);
            foreach (Enemy e in new List<Enemy>(_game.Enemies))
            {
                if (e == null || !e.IsAlive) continue;
                if (Mathf.Abs(e.GlobalPosition.Y - GlobalPosition.Y) > 2.4f) continue;
                Vector3 d = e.GlobalPosition - center;
                d.Y = 0;
                if (d.Length() <= chargeRadius + 0.3f) _game.DealSpellDamage(e, damage * 0.6 * Derived.Mods.SetMageScale, false, 0.15f, "rune_charge");
            }
        }
        if (any && _leapTimer <= 0f)
        {
            FxRing.Spawn(_game.WorldRoot, GlobalPosition + forward * 1.4f + new Vector3(0, 0.02f, 0), whirl ? 2.4f : 0.9f, new Color(1, 1, 1, 0.35f), 0.18f);
            AddCameraShake(landedAny ? 0.42f : 0.2f);
            _game.RequestHitStop(landedAny ? 0.055f : 0.022f);
        }
        if (highGroundHit && landedAny && _highGroundMsgCd <= 0f)
        {
            _highGroundMsgCd = 2.5f;
            _game.Hud.PushMessage("Удар с возвышенности! +20% урона", Palette.Hex("#ffd98a"), 0.9f);
        }
        // «Ответный удар» / «Рипост» / «Вихрь» расходуются этой атакой.
        _blockCounterTimer = 0f;
        _riposteTimer = 0f;
        if (whirl) _postDodgeTimer = 0f;
    }

    private void SpendStamina(float amount)
    {
        Stamina = Math.Max(0, Stamina - amount);
        _staminaIdle = 0f;
    }

    private void TryDodge()
    {
        if (_state != PlayerState.Idle && _state != PlayerState.Block && _state != PlayerState.Attack) return;
        if (_dodgeCooldown > 0f) return;
        if (Stamina < Balance.DodgeStaminaCost)
        {
            _game.Hud.PushMessage("Не хватает выносливости для рывка", Palette.Hex("#ffcf4a"), 0.8f);
            return;
        }

        Vector3 dir = Vector3.Zero;
        if (Input.IsKeyPressed(Key.W)) dir -= CameraForwardFlat();
        if (Input.IsKeyPressed(Key.S)) dir += CameraForwardFlat();
        if (Input.IsKeyPressed(Key.A)) dir -= CameraRightFlat();
        if (Input.IsKeyPressed(Key.D)) dir += CameraRightFlat();
        if (dir.LengthSquared() < 0.01f) dir = -CameraForwardFlat();
        dir = dir.Normalized();

        SpendStamina((float)(Balance.DodgeStaminaCost * Derived.Mods.DodgeStaminaMult));
        _dodgeCooldown = (float)(Balance.DodgeCooldown * Derived.Mods.DodgeCooldownMult);
        _dodgeDir = dir;
        _dodgeTimer = 0f;
        _invulnTimer = (float)Balance.DodgeIFrames;
        _blockTime = 0f;
        _dodgeChargeHits.Clear();
        _state = PlayerState.Dodge;
        FxRing.Spawn(_game.WorldRoot, GlobalPosition, 0.95f, new Color(0.78f, 0.78f, 0.72f, 0.42f), 0.18f);
        AddCameraShake(0.1f);
        Sfx.PlayAt("dodge_whoosh", GlobalPosition + new Vector3(0f, 0.6f, 0f), 0f, 1f);
    }

    private void TickDodge(float dt)
    {
        _dodgeTimer += dt;
        float remaining = (float)Balance.DodgeDuration - _dodgeTimer;
        Vector3 v = _dodgeDir * (float)Balance.DodgeSpeed;
        Velocity = v;
        MoveAndSlide();
        ClampToZone();
        // Рыцарь 6 «Живой таран»: рывок сквозь врагов наносит урон и оглушает.
        if (Derived.Mods.SetKnight6)
        {
            foreach (Enemy e in _game.Enemies)
            {
                if (e == null || !e.IsAlive || _dodgeChargeHits.Contains(e)) continue;
                if (Mathf.Abs(e.GlobalPosition.Y - GlobalPosition.Y) > 2.2f) continue;
                Vector3 d = e.GlobalPosition - GlobalPosition;
                d.Y = 0;
                if (d.Length() > 2.1f) continue;
                _dodgeChargeHits.Add(e);
                double dmg = ComputeMeleeDamage() * Derived.Mods.SetKnightScale;
                FxRing.Spawn(_game.WorldRoot, e.GlobalPosition, 1.3f, Palette.Hex("#8fa2bf"), 0.25f);
                e.ReceiveUnblockableDamage(dmg, 0.8f, false, "dodge_charge");
            }
        }
        if (remaining <= 0f)
        {
            _state = PlayerState.Idle;
            _postDodgeTimer = (float)Balance.PostDodgeWindow;
            Velocity = Vector3.Zero;
        }
    }

    private void HandleStaggerAndDodgeState(float dt)
    {
        if (_state == PlayerState.Stagger)
        {
            _staggerTimer -= dt;
            if (_staggerTimer <= 0f)
            {
                _state = PlayerState.Idle;
            }
        }
    }

    private void ToggleLock()
    {
        if (LockTarget != null)
        {
            LockTarget = null;
            return;
        }
        Enemy best = null;
        float bestScore = float.MaxValue;
        Vector3 forward = CameraForwardFlat();
        foreach (Enemy e in _game.Enemies)
        {
            if (e == null || !e.IsAlive) continue;
            Vector3 to = e.GlobalPosition - GlobalPosition;
            to.Y = 0;
            float dist = to.Length();
            if (dist > 18f) continue;
            float dot = dist > 0.01f ? forward.Dot(to / dist) : 1f;
            float score = dist * (1.6f - dot);
            if (score < bestScore)
            {
                bestScore = score;
                best = e;
            }
        }
        if (best != null) LockTarget = best;
    }

    private void UpdateLockTarget()
    {
        if (LockTarget == null) return;
        if (!LockTarget.IsAlive || LockTarget.GlobalPosition.DistanceTo(GlobalPosition) > 22f)
        {
            LockTarget = null;
        }
    }

    private void UpdateCamera()
    {
        if (_rig == null || _game == null || !_game.IsForestPlaying) return;
        if (LockTarget != null && LockTarget.IsAlive) UpdateCameraForLockTarget();
        else
        {
            // плавный возврат к управляемой камере не нужен — мышь уже меняет _yaw/_pitch
        }
        _rig.GlobalPosition = GlobalPosition + new Vector3(0, 1.55f, 0);
        _rig.Rotation = new Vector3(_pitch, _yaw, 0f);
        if (_camShake > 0.001f)
        {
            float t = Time.GetTicksMsec() * 0.001f;
            float amp = _camShake * _camShake;
            _rig.GlobalPosition += new Vector3(Mathf.Sin(t * 73f), Mathf.Sin(t * 91f + 1.3f), 0f) * (amp * 0.14f);
            _rig.Rotation += new Vector3(Mathf.Sin(t * 67f + 0.5f), Mathf.Sin(t * 59f), Mathf.Sin(t * 83f + 2.1f)) * (amp * 0.022f);
        }
    }

    private void UpdateCameraForLockTarget()
    {
        if (_rig == null) return;
        Vector3 pivot = GlobalPosition + new Vector3(0, 1.55f, 0);
        // Камера вынесена за правое плечо — целимся из её фактического положения по горизонтали.
        Vector3 camOrigin = pivot + new Vector3(Mathf.Cos(_yaw), 0f, -Mathf.Sin(_yaw)) * 0.95f;
        Vector3 to = LockTarget.GlobalPosition + new Vector3(0, 1.3f, 0) - camOrigin;
        if (to.LengthSquared() < 0.01f) return;
        float desiredYaw = Mathf.Atan2(-to.X, -to.Z);
        float desiredPitch = -Mathf.Atan2(to.Y, new Vector2(to.X, to.Z).Length()) - 0.12f;
        float k = Mathf.Clamp(_game.DeltaF * 9f, 0f, 1f);
        _yaw = LerpAngle(_yaw, desiredYaw, k);
        _pitch = Mathf.Lerp(_pitch, Mathf.Clamp(desiredPitch, -0.7f, 0.15f), k);
    }

    public static float LerpAngle(float from, float to, float weight)
    {
        float diff = Mathf.Wrap(to - from, -Mathf.Pi, Mathf.Pi);
        return from + diff * weight;
    }

    private static float SmoothAngle(float current, float target, float weight)
    {
        return LerpAngle(current, target, Mathf.Clamp(weight, 0f, 1f));
    }

    // ===== Способности =====

    public bool IsAbilityUnlocked(string id)
    {
        return id switch
        {
            "fire_bolt" => Derived.Mods.UnlockFireBolt,
            "spirit_bolt" => Derived.Mods.UnlockSpiritBolt,
            _ => _unlockedFinals.Contains(id),
        };
    }

    public string GetFinalAbilityId()
    {
        foreach (string id in _unlockedFinals) return id;
        return null;
    }

    public float GetCooldown(string id) => _cooldowns.TryGetValue(id, out float v) ? v : 0f;
    public float GetCooldownMax(string id) => _cooldownMax.TryGetValue(id, out float v) ? v : 0f;

    private void StartCooldown(string id, float cooldown)
    {
        _cooldowns[id] = cooldown;
        _cooldownMax[id] = cooldown;
    }

    public bool TryUseAbility(string id, bool silent = false)
    {
        if (!IsAbilityUnlocked(id))
        {
            if (!silent) _game.Hud.PushMessage("Способность не открыта", Palette.Hex("#b9c4cf"), 0.7f);
            return false;
        }
        if (_state != PlayerState.Idle && _state != PlayerState.Block)
        {
            return false;
        }
        if (GetCooldown(id) > 0f) return false;
        AbilityDef def = AbilityDefs.Get(id);
        if (Focus < def.FocusCost)
        {
            if (!silent) _game.Hud.PushMessage("Не хватает Фокуса", Palette.Hex("#7fb6ff"), 0.7f);
            return false;
        }
        if (id == "devour" && FindDevourTarget() == null)
        {
            if (!silent) _game.Hud.PushMessage("Нет цели в радиусе 2.5 м", Palette.Hex("#ffcf4a"), 0.8f);
            return false;
        }

        Focus -= def.FocusCost;
        double cd = def.Cooldown;
        if (IsFinalUpgraded(id))
        {
            cd = id switch
            {
                "devour" => 10,
                "shockwave" => 8,
                "feral_leap" => 10,
                "flurry" => 10,
                "fire_rune" => 12,
                "spirit_guardian" => 16,
                _ => cd,
            };
        }
        StartCooldown(id, (float)(cd * Derived.Mods.CooldownMult));
        _blockTime = 0f;
        _state = PlayerState.Idle;
        FaceCameraOrTarget();

        switch (id)
        {
            case "fire_bolt":
            case "spirit_bolt":
                CastProjectile(id, def);
                break;
            case "devour":
                CastDevour();
                break;
            case "shockwave":
                CastShockwave();
                break;
            case "feral_leap":
                CastFeralLeap();
                break;
            case "flurry":
                _state = PlayerState.Flurry;
                _flurryTimer = 0f;
                _flurryTickTimer = 0f;
                break;
            case "fire_rune":
                CastFireRune();
                break;
            case "spirit_guardian":
                _game.SpawnSpiritWolf(this, 0);
                if (Derived.Mods.SpiritGuardianUpgrade) _game.SpawnSpiritWolf(this, 1);
                Sfx.PlayAt("spirit_summon", GlobalPosition + new Vector3(0f, 1.0f, 0f), 0f, 1f);
                _game.Hud.PushMessage("Дух-хранитель призван!", Palette.Hex("#8fe0c8"), 1.0f);
                break;
        }
        // Магистр 2 «Рунный заряд»: следующая атака ближнего боя получит магическую волну.
        if (Derived.Mods.SetMage2)
        {
            _spellChargeTimer = 4f;
        }
        // Магистр 4 «Эхо рун»: каждая вторая способность не уходит на кулдаун.
        if (Derived.Mods.SetMage4)
        {
            _spellEchoCounter++;
            if (_spellEchoCounter % 2 == 0)
            {
                _cooldowns[id] = 0f;
                _cooldownMax[id] = 0f;
                _game.Hud.PushMessage("Эхо рун!", Palette.Hex("#9a7ad9"), 0.9f);
            }
        }
        return true;
    }

    /// <summary>Усилен ли финал-способность великим финалом соответствующей ветки.</summary>
    public bool IsFinalUpgraded(string id) => id switch
    {
        "devour" => Derived.Mods.DevourUpgrade,
        "shockwave" => Derived.Mods.ShockwaveUpgrade,
        "feral_leap" => Derived.Mods.FeralLeapUpgrade,
        "flurry" => Derived.Mods.FlurryUpgrade,
        "fire_rune" => Derived.Mods.FireRuneUpgrade,
        "spirit_guardian" => Derived.Mods.SpiritGuardianUpgrade,
        _ => false,
    };

    private Vector3 AimDirectionFlat()
    {
        if (LockTarget != null && LockTarget.IsAlive)
        {
            Vector3 d = LockTarget.GlobalPosition - GlobalPosition;
            d.Y = 0;
            if (d.LengthSquared() > 0.01f) return d.Normalized();
        }
        return CameraForwardFlat();
    }

    private void CastProjectile(string id, AbilityDef def)
    {
        Vector3 dir = AimDirectionFlat();
        Vector3 origin = GlobalPosition + new Vector3(0, 1.35f, 0) + dir * 0.8f;
        // Если цель захвачена — целимся в неё объёмно (в т.ч. на помост или с помоста вниз).
        Vector3 aim = LockTarget != null && LockTarget.IsAlive
            ? LockTarget.GlobalPosition + new Vector3(0, 1.1f, 0)
            : origin + dir * 5f;
        Vector3 velocity = (aim - origin).Normalized() * (float)def.ProjectileSpeed;
        double dmg = ComputeSpellDamage(def.BaseDamage);
        string kind = id == "fire_bolt" ? "fire_bolt" : "spirit_bolt";
        _game.SpawnProjectile(ProjectileSpec.Player(kind, origin, velocity, dmg, AttackDirection.Thrust));
        Sfx.PlayAt(kind == "fire_bolt" ? "fire_bolt_cast" : "spirit_bolt_cast", origin, 0f, 1f);
        _game.Hud.PushMessage(def.Name + "!", Palette.Hex(def.ColorHex), 0.8f);
    }

    private Enemy FindDevourTarget()
    {
        Vector3 fwd = AimDirectionFlat();
        Enemy best = null;
        float bestDist = 2.6f;
        foreach (Enemy e in _game.Enemies)
        {
            if (e == null || !e.IsAlive) continue;
            if (Mathf.Abs(e.GlobalPosition.Y - GlobalPosition.Y) > 1.8f) continue;
            Vector3 to = e.GlobalPosition - GlobalPosition;
            to.Y = 0;
            float dist = to.Length();
            if (dist > bestDist) continue;
            if (dist > 1.0f && fwd.Dot(to.Normalized()) < 0.2f) continue;
            best = e;
            bestDist = dist;
        }
        return best;
    }

    private void CastDevour()
    {
        Enemy target = FindDevourTarget();
        if (target == null) return;
        Sfx.PlayAt("devour_bite", target.GlobalPosition + new Vector3(0f, 1.1f, 0f), 0f, 1f);
        bool upg = Derived.Mods.DevourUpgrade;
        bool blockedByThroat = target.IsCaptain && CaptainRules.BlocksDevour(target.Captain);
        bool execute = (target.IsStaggered || target.Health / target.MaxHealth < (upg ? 0.50 : 0.30)) && !blockedByThroat;
        double healing;
        if (execute)
        {
            target.ReceiveUnblockableDamage(9999, 0, false, "devour");
            healing = upg ? 50 : 30;
            _game.Hud.PushMessage("ПОЖИРАНИЕ!", Palette.Hex("#e05a4f"), 1.2f);
        }
        else
        {
            target.ReceiveUnblockableDamage(upg ? 60 : 35, 0.4f, false, "devour");
            healing = upg ? 15 : 10;
            _game.Hud.PushMessage(blockedByThroat ? "Каменное горло: не съесть!" : "Укус!", Palette.Hex("#e05a4f"), 0.9f);
        }
        Heal(healing);
        FxRing.Spawn(_game.WorldRoot, target.GlobalPosition, 1.8f, Palette.Hex("#e05a4f"), 0.35f);
    }

    private void CastShockwave()
    {
        bool upg = Derived.Mods.ShockwaveUpgrade;
        Vector3 forward = AimDirectionFlat();
        Vector3 center = GlobalPosition + forward * 2.0f;
        double dmg = (upg ? 2.0 : 1.5) * ComputeMeleeDamage();
        float radius = upg ? 6.0f : 4.5f;
        double stagger = (upg ? 1.8 : 1.5) * Derived.Mods.StaggerPowerMult;
        FxRing.Spawn(_game.WorldRoot, center, radius, Palette.Hex("#ffb347"), 0.45f);
        Sfx.PlayAt("shockwave", center + new Vector3(0f, 0.4f, 0f), 0f, 1f);
        foreach (Enemy e in _game.Enemies)
        {
            if (e == null || !e.IsAlive) continue;
            if (Mathf.Abs(e.GlobalPosition.Y - GlobalPosition.Y) > 2.4f) continue;
            Vector3 d = e.GlobalPosition - center;
            d.Y = 0;
            if (d.Length() <= radius + 0.3f)
            {
                e.ReceiveUnblockableDamage(dmg, (float)stagger, false, "shockwave");
                if (Derived.Mods.UnlockSpellMark) e.ApplyMark((float)Balance.MarkDuration);
            }
        }
        _game.Hud.PushMessage(upg ? "Сотрясение земли!" : "Удар с шоквейвом!", Palette.Hex("#ffb347"), 1.0f);
    }

    private void CastFeralLeap()
    {
        bool upg = Derived.Mods.FeralLeapUpgrade;
        float maxRange = upg ? 11f : 8f;
        Vector3 forward = AimDirectionFlat();
        Vector3 target = GlobalPosition + forward * maxRange;
        if (LockTarget != null && LockTarget.IsAlive)
        {
            Vector3 d = LockTarget.GlobalPosition - GlobalPosition;
            float dy = d.Y;
            d.Y = 0;
            float dist = d.Length();
            if (dist > 0.1f) target = GlobalPosition + d / dist * Mathf.Min(maxRange, dist);
            target.Y = GlobalPosition.Y + dy;
        }
        ClampPointToZone(ref target);
        _leapStart = GlobalPosition;
        _leapTarget = target;
        _leapTimer = 0f;
        _state = PlayerState.Leap;
        _invulnTimer = 0.2f;
        Sfx.PlayAt("leap_takeoff", GlobalPosition + new Vector3(0f, 0.6f, 0f), 0f, 1f);
        _game.Hud.PushMessage(upg ? "Полёт хищника!" : "Звериный прыжок!", Palette.Hex("#7fb844"), 1.0f);
    }

    private void ClampPointToZone(ref Vector3 p)
    {
        var (cx, cz) = RegionLayouts.Current.ClampPlayable(p.X, p.Z, 1.2f);
        if (_game != null && _game.IsAssaultActive)
        {
            var (ax, az) = _game.ClampAssaultArena(new Vector3(cx, p.Y, cz), 1.0f);
            cx = ax;
            cz = az;
        }
        p.X = cx;
        p.Z = cz;
    }

    private void TickLeap(float dt)
    {
        _leapTimer += dt;
        float k = Mathf.Clamp(_leapTimer / _leapDuration, 0f, 1f);
        float ease = k * k * (3f - 2f * k);
        Vector3 flat = _leapStart.Lerp(_leapTarget, ease);
        flat.Y = _leapStart.Y * (1f - ease) + _leapTarget.Y * ease + Mathf.Sin(k * Mathf.Pi) * 2.0f;
        GlobalPosition = flat;
        if (k > 0.15f && k < 0.9f) _postDodgeTimer = (float)Balance.PostDodgeWindow;
        if (k >= 1f)
        {
            GlobalPosition = _leapTarget;
            _postDodgeTimer = (float)Balance.PostDodgeWindow;
            _state = PlayerState.Idle;
            Velocity = Vector3.Zero;
            bool leapUpg = Derived.Mods.FeralLeapUpgrade;
            double dmg = (leapUpg ? 1.6 : 1.2) * ComputeMeleeDamage();
            float leapRadius = leapUpg ? 4.0f : 3.0f;
            FxRing.Spawn(_game.WorldRoot, _leapTarget, leapRadius, Palette.Hex("#7fb844"), 0.4f);
            FxBurst.Spawn(_game.WorldRoot, _leapTarget, Vector3.Up, Palette.Hex("#c8d88a"), 14, 6.5f);
            Sfx.PlayAt("leap_land", _leapTarget + new Vector3(0f, 0.2f, 0f), 0f, 1f);
            AddCameraShake(0.62f);
            _game.RequestHitStop(0.05f);
            bool gotKill = false;
            foreach (Enemy e in _game.Enemies)
            {
                if (e == null || !e.IsAlive) continue;
                if (Mathf.Abs(e.GlobalPosition.Y - _leapTarget.Y) > 2.4f) continue;
                Vector3 d = e.GlobalPosition - _leapTarget;
                d.Y = 0;
                if (d.Length() <= leapRadius + 0.3f)
                {
                    e.ReceiveUnblockableDamage(dmg, (float)(1.2 * Derived.Mods.StaggerPowerMult), false, "feral_leap");
                    if (!e.IsAlive) gotKill = true;
                    if (Derived.Mods.UnlockSpellMark) e.ApplyMark((float)Balance.MarkDuration);
                }
            }
            if (gotKill && leapUpg)
            {
                _cooldowns["feral_leap"] = 0f;
                _game.Hud.PushMessage("Полёт хищника: кулдаун сброшен!", Palette.Hex("#7fb844"), 1.1f);
            }
        }
    }

    private void TickFlurry(float dt)
    {
        bool upg = Derived.Mods.FlurryUpgrade;
        int ticks = upg ? 8 : 6;
        double mult = upg ? 0.5 : 0.45;
        float radius = upg ? 3.8f : 3.0f;
        float duration = ticks * 0.2f;
        _flurryTimer += dt;
        _flurryTickTimer += dt;
        while (_flurryTickTimer >= 0.2f && _flurryTimer <= duration + 0.001f)
        {
            _flurryTickTimer -= 0.2f;
            double dmg = mult * ComputeMeleeDamage();
            foreach (Enemy e in _game.Enemies)
            {
                if (e == null || !e.IsAlive) continue;
                if (Mathf.Abs(e.GlobalPosition.Y - GlobalPosition.Y) > 2.4f) continue;
                Vector3 d = e.GlobalPosition - GlobalPosition;
                d.Y = 0;
                if (d.Length() <= radius + 0.3f)
                {
                    e.ReceiveUnblockableDamage(dmg, 0.12f, false, "flurry");
                    if (Derived.Mods.UnlockSpellMark) e.ApplyMark((float)Balance.MarkDuration);
                }
            }
            FxRing.Spawn(_game.WorldRoot, GlobalPosition, radius, new Color(1f, 1f, 1f, 0.25f), 0.16f);
            Sfx.PlayAt("swing_light", GlobalPosition + new Vector3(0f, 1.2f, 0f), -4f, 1.08f);
        }
        if (_flurryTimer >= duration)
        {
            _state = PlayerState.Idle;
        }
    }

    private void CastFireRune()
    {
        bool upg = Derived.Mods.FireRuneUpgrade;
        Vector3 forward = AimDirectionFlat();
        Vector3 target = GlobalPosition + forward * 10f;
        if (LockTarget != null && LockTarget.IsAlive)
        {
            Vector3 d = LockTarget.GlobalPosition - GlobalPosition;
            d.Y = 0;
            if (d.Length() <= 14f) target = LockTarget.GlobalPosition;
        }
        ClampPointToZone(ref target);
        Vector3 origin = GlobalPosition + new Vector3(0, 1.6f, 0) + forward * 0.6f;
        double dmg = ComputeSpellDamage(upg ? 65 : 45);
        var spec = ProjectileSpec.Player("fire_rune", origin, (target - origin), dmg, AttackDirection.Thrust);
        spec.HasTargetPoint = true;
        spec.TargetPoint = target + new Vector3(0, 0.15f, 0);
        spec.TravelTime = 0.5f;
        spec.ExplosionRadius = upg ? 6.0f : 4.5f;
        spec.BurnDps = upg ? 10.0 : 5.0;
        _game.SpawnProjectile(spec);
        Sfx.PlayAt("fire_rune_cast", origin, 0f, 1f);
        _game.Hud.PushMessage(upg ? "Пекло!" : "Огненная руна!", Palette.Hex("#ff7a2f"), 1.0f);
    }

    // ===== Получение урона =====

    public MeleeResolution ReceiveMeleeAttack(AttackDirection dir, double rawDamage, Enemy attacker)
    {
        var miss = new MeleeResolution { Outcome = MeleeOutcome.Hit, Damage = 0 };
        if (_state == PlayerState.Dead) return miss;
        if (GameRoot.ScreenshotInvulnerable) return miss;
        if (_cheatDeathInvuln > 0f) return miss;
        if ((_state == PlayerState.Dodge || _state == PlayerState.Leap) && _invulnTimer > 0f) return miss;

        var def = new DefenderState
        {
            IsBlocking = _state == PlayerState.Block,
            BlockDirection = _blockDir,
            ParryUnlocked = Derived.Mods.UnlockParry,
            TimeBlocking = _blockTime,
            ParryWindow = Balance.ParryWindowBase + Derived.Mods.ParryWindowBonus,
            Stamina = Stamina,
            BlockStaminaMult = Derived.Mods.BlockStaminaMult,
            ProjectileBlockUnlocked = Derived.Mods.UnlockProjectileBlock,
        };
        MeleeResolution res = CombatResolver.ResolveMelee(dir, rawDamage, def);

        switch (res.Outcome)
        {
            case MeleeOutcome.Hit:
                ApplyDamage(res.Damage);
                AddCameraShake(0.58f);
                _game.RequestHitStop(0.05f);
                FxBurst.Spawn(_game.WorldRoot, GlobalPosition + new Vector3(0f, 1.35f, 0f), Vector3.Up, Palette.Hex("#ff7a5c"), 9, 4.6f);
                Sfx.PlayAt("player_hurt", GlobalPosition + new Vector3(0f, 1.2f, 0f), 0f, 1f);
                if (_state != PlayerState.Dead)
                {
                    _state = PlayerState.Stagger;
                    _staggerTimer = Mathf.Max(_staggerTimer, (float)res.DefenderStagger);
                    _blockTime = 0f;
                }
                break;
            case MeleeOutcome.Blocked:
                Stamina = Math.Max(0, Stamina + res.DefenderStaminaDelta);
                _staminaIdle = 0f;
                if (Derived.Mods.SetKnight2) _blockCounterTimer = 3f; // «Ответный удар»
                _game.Hud.PushMessage("Блок", Palette.Hex("#b9c4cf"), 0.5f);
                AddCameraShake(0.26f);
                _game.RequestHitStop(0.03f);
                FxRing.Spawn(_game.WorldRoot, GlobalPosition + new Vector3(0f, 1.2f, 0f), 0.85f, Palette.Hex("#b9c4cf"), 0.16f);
                Sfx.PlayAt("block_player", GlobalPosition + new Vector3(0f, 1.2f, 0f), 0f, 1f);
                break;
            case MeleeOutcome.Parried:
                AddCameraShake(0.34f);
                _game.RequestHitStop(0.075f);
                FxBurst.Spawn(_game.WorldRoot, GlobalPosition + new Vector3(0f, 1.4f, 0f), Vector3.Up, Palette.Hex("#6fe3d0"), 12, 6.5f);
                Stamina = Math.Min(MaxStamina, Stamina + res.DefenderStaminaDelta);
                if (Derived.Mods.ParryDodgeCdRefund > 0)
                {
                    _dodgeCooldown = Math.Max(0f, _dodgeCooldown - (float)(Balance.DodgeCooldown * Derived.Mods.DodgeCooldownMult * Derived.Mods.ParryDodgeCdRefund));
                }
                if (Derived.Mods.SetKnight2) _blockCounterTimer = 3f; // «Ответный удар»
                if (Derived.Mods.SetDuelist4) _riposteTimer = 3f;     // «Рипост»
                FxRing.Spawn(_game.WorldRoot, GlobalPosition, 1.6f, Palette.Hex("#6fe3d0"), 0.3f);
                Sfx.PlayAt("parry", GlobalPosition + new Vector3(0f, 1.35f, 0f), 0f, 1f);
                _game.Hud.PushMessage("ПАРИРОВАНО!", Palette.Hex("#6fe3d0"), 1.0f);
                break;
            case MeleeOutcome.GuardBroken:
                ApplyDamage(res.Damage);
                AddCameraShake(0.68f);
                _game.RequestHitStop(0.065f);
                FxBurst.Spawn(_game.WorldRoot, GlobalPosition + new Vector3(0f, 1.35f, 0f), Vector3.Up, Palette.Hex("#ffb347"), 12, 5.6f);
                Sfx.PlayAt("guard_break", GlobalPosition + new Vector3(0f, 0.6f, 0f), 0f, 1f);
                Sfx.PlayAt("player_hurt", GlobalPosition + new Vector3(0f, 1.2f, 0f), -1f, 0.95f);
                Stamina = Math.Max(0, Stamina + res.DefenderStaminaDelta);
                _staminaIdle = 0f;
                if (_state != PlayerState.Dead)
                {
                    _state = PlayerState.Stagger;
                    _staggerTimer = Mathf.Max(_staggerTimer, (float)res.DefenderStagger);
                    _blockTime = 0f;
                    _game.Hud.PushMessage("ПРОБИТИЕ!", Palette.Hex("#ff5b4a"), 0.9f);
                }
                break;
        }
        return res;
    }

    public ProjectileHitResult ReceiveProjectile(string kind, AttackDirection dir, double rawDamage)
    {
        if (_state == PlayerState.Dead) return ProjectileHitResult.Ignored;
        if (GameRoot.ScreenshotInvulnerable) return ProjectileHitResult.Evaded;
        if (_cheatDeathInvuln > 0f) return ProjectileHitResult.Evaded;
        if ((_state == PlayerState.Dodge || _state == PlayerState.Leap) && _invulnTimer > 0f) return ProjectileHitResult.Evaded;

        var def = new DefenderState
        {
            IsBlocking = _state == PlayerState.Block,
            BlockDirection = _blockDir,
            Stamina = Stamina,
            BlockStaminaMult = Derived.Mods.BlockStaminaMult,
            ProjectileBlockUnlocked = Derived.Mods.UnlockProjectileBlock,
        };
        MeleeResolution res = CombatResolver.ResolveProjectile(dir, rawDamage, def);
        if (res.Outcome == MeleeOutcome.Blocked)
        {
            Stamina = Math.Max(0, Stamina + res.DefenderStaminaDelta);
            _staminaIdle = 0f;
            if (Derived.Mods.SetKnight2) _blockCounterTimer = 3f; // «Ответный удар»
            _game.Hud.PushMessage(kind == "net" ? "Сеть отражена!" : "Стрела отражена!", Palette.Hex("#6fe3d0"), 0.9f);
            FxRing.Spawn(_game.WorldRoot, GlobalPosition, 1.4f, Palette.Hex("#6fe3d0"), 0.25f);
            AddCameraShake(0.24f);
            _game.RequestHitStop(0.025f);
            Sfx.PlayAt("block_projectile", GlobalPosition + new Vector3(0f, 1.2f, 0f), 0f, 1f);
            return ProjectileHitResult.Blocked;
        }

        double dmg = res.Damage;
        bool magic = kind == "enemy_magic" || kind == "holy_bolt";
        if (magic) dmg *= Math.Max(0.1, 1.0 - Derived.MagicResist);
        if (magic) Sfx.PlayAt("magic_hit_player", GlobalPosition + new Vector3(0f, 1.2f, 0f), 0f, 1f);
        else if (kind == "net") Sfx.PlayAt("net_entangle", GlobalPosition + new Vector3(0f, 1.0f, 0f), 0f, 1f);
        else Sfx.PlayAt("player_hurt", GlobalPosition + new Vector3(0f, 1.2f, 0f), -1f, 1.08f);
        ApplyDamage(dmg);
        AddCameraShake(magic ? 0.4f : 0.46f);
        _game.RequestHitStop(0.035f);
        if (_state != PlayerState.Dead)
        {
            if (kind == "net")
            {
                _rootTimer = 2.2f;
                _game.Hud.PushMessage("Сеть опутала тролля! 2.2 с", Palette.Hex("#d0b0ff"), 1.0f);
            }
            else if (kind == "spirit_bolt")
            {
                _slowTimer = 2.0f;
            }
            else if (kind == "enemy_magic")
            {
                _game.Hud.PushMessage("Магический снаряд!", Palette.Hex("#b070ff"), 0.8f);
            }
            else if (kind == "holy_bolt")
            {
                _game.Hud.PushMessage("Карающая магия!", Palette.Hex("#ffe08a"), 0.8f);
            }
        }
        return ProjectileHitResult.Hit;
    }

    /// <summary>Магический урон по площади (рунный круг, экзорцизм): учитывает сопротивление магии.</summary>
    public void ReceiveMagicDamage(double raw, float stagger, string source)
    {
        if (_state == PlayerState.Dead) return;
        if (GameRoot.ScreenshotInvulnerable) return;
        if (_cheatDeathInvuln > 0f) return;
        if ((_state == PlayerState.Dodge || _state == PlayerState.Leap) && _invulnTimer > 0f) return;
        Sfx.PlayAt("magic_hit_player", GlobalPosition + new Vector3(0f, 1.2f, 0f), 0f, 1f);
        double dmg = raw * Math.Max(0.1, 1.0 - Derived.MagicResist);
        ApplyDamage(dmg);
        AddCameraShake(0.36f);
        _game.RequestHitStop(0.03f);
        FxRing.Spawn(_game.WorldRoot, GlobalPosition, 1.1f, Palette.Hex("#b681ff"), 0.2f);
        if (_state != PlayerState.Dead && stagger > 0f) ReceiveStagger(stagger, false);
    }

    /// <summary>Оглушение без урона (таран, серия ударов, экзорцизм). shiftBlocked=false — пробивает блок.</summary>
    public void ReceiveStagger(float seconds, bool allowBlockResist = true)
    {
        if (_state == PlayerState.Dead || seconds <= 0f) return;
        if (GameRoot.ScreenshotInvulnerable) return;
        if (_state == PlayerState.Dodge || _state == PlayerState.Leap) return;
        float st = seconds;
        if (allowBlockResist && _state == PlayerState.Block) st *= 0.5f;
        _state = PlayerState.Stagger;
        _staggerTimer = Mathf.Max(_staggerTimer, st);
        _blockTime = 0f;
    }

    /// <summary>Награда за убийство врага (модификаторы «Упоение боем», «Жажда крови» и сетовые бонусы Егеря/Жреца).</summary>
    public void OnEnemyKilledByPlayer()
    {
        if (Derived.Mods.KillHeal > 0) Heal(Derived.Mods.KillHeal);
        if (Derived.Mods.KillStamina > 0) Stamina = Math.Min(MaxStamina, Stamina + Derived.Mods.KillStamina);
        // Егерь 4 «Азарт охоты»: после убийства — ускорение и разгон атак на 4 с.
        if (Derived.Mods.SetRanger4)
        {
            _huntBuffTimer = 4f;
            _game.Hud.PushMessage("Азарт охоты!", Palette.Hex("#7fae5f"), 0.9f);
        }
        // Жрец 4 «Кара»: лечение и вспышка света по врагам рядом (с защитой от рекурсии).
        if (Derived.Mods.SetPriest4 && _holyKillDepth < 3)
        {
            _holyKillDepth++;
            double priestScale = Derived.Mods.SetPriestScale;
            Heal(15.0 * priestScale);
            Vector3 center = GlobalPosition;
            float flashRadius = (float)(4.0 + 0.5 * (priestScale - 1.0));
            FxRing.Spawn(_game.WorldRoot, center, flashRadius, Palette.Hex("#f0e0a8"), 0.4f);
            double flashDmg = 25.0 * Derived.SpellPower * Derived.Mods.SpellDamageMult * (1.0 + Derived.Mods.SpellDamageBonusAll) * priestScale;
            foreach (Enemy e in new List<Enemy>(_game.Enemies))
            {
                if (e == null || !e.IsAlive) continue;
                if (Mathf.Abs(e.GlobalPosition.Y - center.Y) > 2.4f) continue;
                Vector3 d = e.GlobalPosition - center;
                d.Y = 0;
                if (d.Length() <= flashRadius + 0.3f)
                {
                    _game.DealSpellDamage(e, flashDmg, false, 0.2f, "holy_flash");
                }
            }
            _holyKillDepth--;
        }
    }

    public void ApplyDamage(double amount)
    {
        if (amount <= 0) return;
        if (_cheatDeathInvuln > 0f) return;
        double dmg = amount * Derived.Mods.DamageTakenMult;
        // Жрец 6 «Святая земля»: стоя на месте, тролль получает на 10% меньше урона.
        if (Derived.Mods.SetPriest6 && _stationaryTimer >= 1.5f) dmg *= 1.0 - Math.Min(0.20, 0.10 * Derived.Mods.SetPriestScale);
        // Магистр 6 «Рунный щит»: часть урона списывается из Фокуса (1 Фокус за 1 урон).
        if (Derived.Mods.SetMage6 && Focus > 0 && dmg > 0)
        {
            double absorb = Math.Min(dmg * Math.Min(0.75, 0.5 * Derived.Mods.SetMageScale), Focus);
            Focus -= absorb;
            dmg -= absorb;
        }
        Health = Math.Max(0, Health - dmg);
        // Рыцарь 4 «Несокрушимый»: раз в 45 с смертельный удар оставляет 25% HP и 2 с неуязвимости.
        if (Health <= 0 && Derived.Mods.SetKnight4 && _cheatDeathCooldown <= 0f && _state != PlayerState.Dead)
        {
            _cheatDeathCooldown = 45f;
            _cheatDeathInvuln = 2f;
            Health = Math.Max(1, MaxHealth * Math.Min(0.60, 0.25 * Derived.Mods.SetKnightScale));
            _state = PlayerState.Idle;
            _staggerTimer = 0f;
            FxRing.Spawn(_game.WorldRoot, GlobalPosition, 2.4f, Palette.Hex("#8fa2bf"), 0.45f);
            _game.Hud.PushMessage("Несокрушимый!", Palette.Hex("#8fa2bf"), 1.4f);
            return;
        }
        if (Health <= 0 && _state != PlayerState.Dead)
        {
            _state = PlayerState.Dead;
            Velocity = Vector3.Zero;
            LockTarget = null;
            Sfx.PlayAt("player_death", GlobalPosition + new Vector3(0f, 0.8f, 0f), 0f, 1f);
            _game.Hud.PushMessage("Тролль пал...", Palette.Hex("#ff5b4a"), 2.0f);
            _game.OnPlayerDied();
            return;
        }
        // Жрец 2 «Свет надежды»: при HP < 40% раз в 25 с лечит 20% макс. здоровья.
        if (_state != PlayerState.Dead && Health > 0 && Derived.Mods.SetPriest2 && _hopeHealCooldown <= 0f && Health < MaxHealth * 0.40)
        {
            _hopeHealCooldown = 25f;
            Heal(MaxHealth * Math.Min(0.50, 0.20 * Derived.Mods.SetPriestScale));
            FxRing.Spawn(_game.WorldRoot, GlobalPosition, 1.8f, Palette.Hex("#f0e0a8"), 0.4f);
            _game.Hud.PushMessage("Свет надежды!", Palette.Hex("#f0e0a8"), 1.2f);
        }
    }

    public void Heal(double amount)
    {
        Health = Math.Min(MaxHealth, Health + amount * Derived.Mods.HealingMult);
    }

    public void AddFocus(double amount)
    {
        Focus = Math.Min(MaxFocus, Focus + amount);
    }

    public void DebugSetState(PlayerState state, AttackDirection potential, AttackDirection? active = null, float blockTime = 0f)
    {
        _state = state;
        _potentialDir = potential;
        _debugActiveOverride = active;
        if (active.HasValue)
        {
            _attackDir = active.Value;
            _blockDir = active.Value;
            _attackVisualDir = active.Value;
        }
        if (state == PlayerState.Block) _blockTime = blockTime;
    }

    public void DebugClearOverride()
    {
        _debugActiveOverride = null;
    }

    public void DebugTeleport(Vector3 pos, float yaw, float pitch = -0.22f)
    {
        GlobalPosition = pos;
        _yaw = yaw;
        _bodyYaw = yaw;
        _pitch = pitch;
        Velocity = Vector3.Zero;
        UpdateCamera();
        UpdateModelPose();
    }

    public void DebugLockNearest(float maxDist = 14f)
    {
        Enemy best = null;
        float bestDist = maxDist;
        foreach (Enemy e in _game.Enemies)
        {
            if (e == null || !e.IsAlive) continue;
            Vector3 d = e.GlobalPosition - GlobalPosition;
            d.Y = 0;
            float dist = d.Length();
            if (dist < bestDist)
            {
                bestDist = dist;
                best = e;
            }
        }
        LockTarget = best;
    }

    public void DebugSetLock(Enemy enemy) => LockTarget = enemy;

    public void DebugSnapCameraToLock()
    {
        if (LockTarget == null || _rig == null) return;
        Vector3 pivot = GlobalPosition + new Vector3(0, 1.55f, 0);
        for (int i = 0; i < 4; i++)
        {
            Vector3 camOrigin = pivot + new Vector3(Mathf.Cos(_yaw), 0f, -Mathf.Sin(_yaw)) * 0.95f;
            Vector3 to = LockTarget.GlobalPosition + new Vector3(0, 1.3f, 0) - camOrigin;
            if (to.LengthSquared() < 0.001f) break;
            _yaw = Mathf.Atan2(-to.X, -to.Z);
            _pitch = Mathf.Clamp(-Mathf.Atan2(to.Y, new Vector2(to.X, to.Z).Length()) - 0.12f, -0.7f, 0.15f);
        }
        _bodyYaw = _yaw;
        UpdateCamera();
        UpdateModelPose();
    }

    public void DebugRefill()
    {
        Health = MaxHealth;
        Stamina = MaxStamina;
        Focus = MaxFocus;
    }

    public void DebugSetDamage(double hp, double stamina, double focus)
    {
        Health = hp;
        Stamina = stamina;
        Focus = focus;
    }

    // ===== Визуал =====

    private void UpdateModelPose()
    {
        if (_model == null || _charRig == null) return;
        Rotation = new Vector3(0f, _bodyYaw, 0f);
        float dt = (float)GetPhysicsProcessDeltaTime();
        _model.Rotation = Vector3.Zero;

        if (_state == PlayerState.Dead)
        {
            _charRig.AnimateDead();
            _model.Rotation = new Vector3(0f, 0f, 1.35f);
            return;
        }

        switch (_state)
        {
            case PlayerState.Attack:
            {
                float total = _attackWindup + _attackActive + _attackRecovery;
                float t = Mathf.Clamp(_attackTimer / total, 0f, 1f);
                float hitPoint = _attackWindup / total;
                _charRig.AnimatePlayerAttack(_attackVisualDir, t, hitPoint, dt);
                break;
            }
            case PlayerState.Block:
                _charRig.AnimateBlock(_blockDir, dt);
                break;
            case PlayerState.Flurry:
                _charRig.AnimatePlayerFlurry(dt);
                _bodyYaw += 0.18f;
                break;
            case PlayerState.Leap:
                _charRig.AnimatePlayerLeap(dt);
                break;
            case PlayerState.Dodge:
                _charRig.AnimatePlayerDodge(dt);
                break;
            case PlayerState.Stagger:
                _charRig.AnimateStagger(dt);
                break;
            default:
            {
                float speed = new Vector2(Velocity.X, Velocity.Z).Length();
                if (speed > 0.35f) _charRig.AnimateMove(dt, speed);
                else _charRig.AnimateIdle(dt);
                break;
            }
        }
    }
}
