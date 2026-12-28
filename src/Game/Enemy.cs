using System;
using System.Linq;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

public enum EnemyState
{
    Idle,
    Chase,
    Windup,
    Recover,
    Blocking,
    Stagger,
    Dead,
}

public partial class Enemy : CharacterBody3D
{
    public EnemyArchetypeDef Def { get; private set; }
    public string CampId { get; private set; }
    public double Health { get; private set; }
    public double MaxHealth => _captainMaxHealth > 0 ? _captainMaxHealth : Def.MaxHealth;
    /// <summary>Ключ обычного спавна (для возрождения по дням); -1 у капитанов и свиты.</summary>
    public int SpawnKey { get; private set; } = -1;
    /// <summary>Капитан Nemesis, если этот враг — капитан (иначе null).</summary>
    public CaptainState Captain => _captain;
    public bool IsCaptain => _captain != null;
    public bool IsRetreating => _retreating;
    public bool IsBodyguard => _leader != null;
    public Enemy Leader => _leader;
    /// <summary>Сторона в событийной битве (0 — обычный враг/гарнизон; 1 и 2 — враждующие группы события).</summary>
    public int Faction { get; private set; }
    /// <summary>Событие Nemesis, к которому привязан этот враг (-1 — нет).</summary>
    public int EventId { get; private set; } = -1;
    /// <summary>Спящий участник события: не тратит ресурсы на ИИ, пока игрок не подойдёт к месту события.</summary>
    public bool Dormant { get; set; }
    /// <summary>Участвует ли в активной битве события (дерётся с противоположной стороной, пока игрок не втянут).</summary>
    public bool InEventBattle { get; private set; }
    /// <summary>Последний смертельный удар нанёс игрок (для наград и памяти).</summary>
    public bool KilledByPlayer { get; private set; }
    /// <summary>Капитан пустился в бегство после удара игрока (награды за держателя лагеря).</summary>
    public bool EscapedByPlayer { get; private set; }
    private float _playerHostileTimer;
    private float _foeScanTimer;
    public bool IsHostileToPlayer => _playerHostileTimer > 0f;
    public bool IsBattleActive => InEventBattle && Faction != 0;
    public string DisplayName => _captain != null ? _captain.Name : (string.IsNullOrEmpty(Def.ShortName) ? Def.Name : Def.ShortName);
    public double Stamina { get; private set; } = 100;
    public double MaxStamina => 100;
    public EnemyState State => _state;
    public bool IsAlive => _state != EnemyState.Dead;
    public bool IsStaggered => _state == EnemyState.Stagger;
    public bool IsWindingUp => _state == EnemyState.Windup;
    public float WindupProgress => _windup > 0.01f ? Mathf.Clamp(_windupTimer / _windup, 0f, 1f) : 0f;
    public AttackDirection WindupDirection => _pendingDir;
    public bool IsBlocking => _state == EnemyState.Blocking;
    public AttackDirection BlockDirection => _blockDir;
    public bool IsMarked => _markTimer > 0f;
    public bool IsBurning => _burnTimer > 0f;
    public bool IsSlowed => _slowTimer > 0f;
    public bool IsAggro => _aggro;
    public string CurrentActionRu => _retreating ? "Отступает" : (_captain != null && _captainActionRu.Length > 0 ? _captainActionRu : _state switch
    {
        EnemyState.Windup => _windupIsNet ? "Готовит сеть" : (_windupIsRanged ? "Натягивает лук" : "Замах"),
        EnemyState.Recover => "Открыт",
        EnemyState.Blocking => "Блокирует",
        EnemyState.Stagger => "Оглушён",
        EnemyState.Chase => "Преследует",
        EnemyState.Idle => "Спокоен",
        _ => "Мёртв",
    });

    private GameRoot _game;
    private CampDef _camp;
    private CampRamp[] _ramps = Array.Empty<CampRamp>();
    private EnemyState _state = EnemyState.Idle;
    private Vector3 _home;
    private bool _aggro;
    private float _yaw;
    private float _attackCd;
    private float _netCd;
    private float _windupTimer;
    private float _windup;
    private bool _windupIsRanged;
    private bool _windupIsNet;
    private AttackDirection _pendingDir = AttackDirection.Left;
    private float _recoverTimer;
    private float _blockTimer;
    private float _blockCycleTimer;
    private float _blockSwitchTimer;
    private AttackDirection _blockDir = AttackDirection.Left;
    private float _staggerTimer;
    private float _markTimer;
    private float _burnTimer;
    private double _burnDps;
    private float _slowTimer;
    private float _slowMult = 1f;
    private float _deadTimer;
    private float _strafeDir = 1f;
    private float _strafeTimer;
    private float _animRaise;
    private float _animTime;
    private RandomNumberGenerator _rng = new();

    private Node3D _model;
    private Node3D _weaponPivot;
    private CollisionShape3D _collider;
    private MeshInstance3D _shieldMesh;

    public void Setup(GameRoot game, EnemyArchetypeDef def, string campId, Vector3 home, int seed)
    {
        _game = game;
        Def = def;
        CampId = campId ?? "";
        _camp = string.IsNullOrEmpty(CampId) || !ForestLayout.Camps.Any(c => c.Id == CampId) ? null : ForestLayout.GetCamp(CampId);
        _ramps = _camp != null ? ForestLayout.GetCampRamps(_camp) : Array.Empty<CampRamp>();
        _home = home;
        Health = def.MaxHealth;
        Stamina = 100;
        _rng.Seed = (ulong)(seed * 7919 + 17);
        _strafeDir = _rng.Randf() > 0.5f ? 1f : -1f;
        _blockCycleTimer = _rng.Randf() * 0.8f;
        _attackCd = 0.4f + _rng.Randf() * 0.6f;
        _netCd = 1.0f + _rng.Randf() * 1.0f;
        Position = home;
    }

    public void SetSpawnKey(int key) => SpawnKey = key;

    /// <summary>Привязать врага к событийной битве: сторона, событие и (опционально) спящий режим до подхода игрока.</summary>
    public void SetupBattle(int eventId, int faction, bool dormant)
    {
        EventId = eventId;
        Faction = faction;
        Dormant = dormant;
        InEventBattle = true;
        _foeTarget = null;
        _playerHostileTimer = 0f;
    }

    public void SetEventId(int eventId)
    {
        EventId = eventId;
    }

    /// <summary>Проснуться/активироваться для битвы события (вызывается при приближении игрока или уроне от игрока).</summary>
    public void ActivateBattle(bool active)
    {
        if (EventId < 0 && !InEventBattle) return;
        Dormant = !active;
        InEventBattle = active;
        _foeTarget = null;
        _foeScanTimer = 0f;
        _state = EnemyState.Idle;
        _blockTimer = 0f;
        _windupTimer = 0f;
        _recoverTimer = 0f;
        _captainActionRu = "";
        if (_captain == null) _aggro = false;
    }

    /// <summary>Завершить участие в битве события: враг возвращается к обычному поведению (или засыпает, если мёртв/выбыл).</summary>
    public void ClearBattleState()
    {
        EventId = -1;
        Faction = 0;
        InEventBattle = false;
        Dormant = false;
        _foeTarget = null;
        _foeScanTimer = 0f;
        _playerHostileTimer = 0f;
        _state = EnemyState.Idle;
        _aggro = false;
        if (_captain != null)
        {
            _captainActionRu = "";
            _pendingTactic = 0;
            _comboLeft = 0;
        }
    }

    /// <summary>Игрок нанёс урон: враг просыпается, втягивается в битву события и на время становится враждебен игроку.</summary>
    private void OnDamagedByPlayer()
    {
        _playerHostileTimer = 8f;
        Dormant = false;
        if (EventId >= 0 && _game != null) _game.ActivateEventBattle(EventId);
        _aggro = true;
        if (_state == EnemyState.Idle) _state = EnemyState.Chase;
    }

    public override void _Ready()
    {
        _collider = new CollisionShape3D
        {
            Shape = new CapsuleShape3D { Radius = 0.42f, Height = 1.8f },
            Position = new Vector3(0, 0.9f, 0),
        };
        AddChild(_collider);
        FloorSnapLength = 0.45f;
        FloorMaxAngle = Mathf.DegToRad(47f);
        _model = new Node3D();
        AddChild(_model);
        BuildModel();
    }

    private static float FlatDist(Vector3 a, Vector3 b)
    {
        float dx = a.X - b.X;
        float dz = a.Z - b.Z;
        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    /// <summary>Находится ли точка в пределах крепости (частокола) — только там есть верхний уровень 2.6 м.</summary>
    private bool InFort(Vector3 worldPos)
    {
        if (_camp == null) return false;
        Vector3 l = ForestLayout.WorldToCampLocal(_camp, worldPos);
        float r = ForestLayout.PalisadeRadius + 1.5f;
        return l.X * l.X + l.Z * l.Z < r * r;
    }

    /// <summary>
    /// Направление движения к цели с учётом уровней: если цель выше/ниже более чем на 1.15 м,
    /// ведём через ближайший пандус лагеря (земля ↔ помост/площадки на высоте 2.6 м).
    /// </summary>
    private Vector3 NavigateDirection(Vector3 targetPos, Vector3 directDir)
    {
        if (_camp == null || _ramps.Length == 0) return directDir;
        // «Верх» — только помост/площадки/пандус внутри крепости; холмы и овраги снаружи — обычный рельеф.
        bool targetHigh = InFort(targetPos) && targetPos.Y > 1.3f;
        Vector3 local = ForestLayout.WorldToCampLocal(_camp, GlobalPosition);
        Vector3 localForward = new Vector3(Mathf.Sin(_camp.Yaw), 0f, Mathf.Cos(_camp.Yaw)); // локальная +Z (вниз с помоста)
        Vector3 localRight = new Vector3(Mathf.Cos(_camp.Yaw), 0f, -Mathf.Sin(_camp.Yaw)); // локальная +X

        // 1. Если враг уже на пандусе — ведём его строго по центру до выхода на помост или землю.
        float rampCenterX = (local.X >= 0f ? 1f : -1f) * ForestLayout.RampCenterX;
        if (Mathf.Abs(local.X - rampCenterX) < ForestLayout.RampHalfWidth + 0.35f
            && local.Z > ForestLayout.RampTopZ - 0.9f && local.Z < ForestLayout.RampBottomZ + 0.9f)
        {
            if (targetHigh && local.Z <= ForestLayout.RampTopZ - 0.45f) return directDir; // уже на помосте
            if (!targetHigh && local.Z >= ForestLayout.RampBottomZ - 0.1f) return directDir; // уже на земле
            float lean = Mathf.Clamp((rampCenterX - local.X) * 1.6f, -0.9f, 0.9f);
            Vector3 along = targetHigh ? -localForward : localForward;
            Vector3 dir = along + localRight * lean;
            if (dir.LengthSquared() > 0.0001f) return dir.Normalized();
        }

        bool selfHigh = InFort(GlobalPosition) && GlobalPosition.Y > 1.3f;
        if (selfHigh == targetHigh) return directDir;
        bool goingUp = targetHigh;

        // 2. Выбираем ближайший удобный пандус.
        CampRamp best = _ramps[0];
        float bestScore = float.MaxValue;
        foreach (CampRamp r in _ramps)
        {
            Vector3 entry = goingUp ? ApproachPoint(r) : r.Top;
            Vector3 exit = goingUp ? r.Top : r.Bottom;
            float score = FlatDist(GlobalPosition, entry) + FlatDist(exit, targetPos) * 0.25f;
            if (score < bestScore)
            {
                bestScore = score;
                best = r;
            }
        }

        if (goingUp)
        {
            Vector3 lb = ForestLayout.WorldToCampLocal(_camp, best.Bottom);
            bool aligned = Mathf.Abs(local.X - lb.X) < 0.55f;
            if (!aligned)
            {
                // Сначала выходим на линию перед нижним торцом пандуса (не сбоку от наклонной плиты).
                if (local.Z < ForestLayout.RampBottomZ + 0.95f)
                {
                    return new Vector3(Mathf.Sin(_camp.Yaw), 0f, Mathf.Cos(_camp.Yaw));
                }
                // Затем выравниваемся по центру пандуса, оставаясь впереди него.
                Vector3 frontCenter = ForestLayout.CampLocalToWorld(_camp, new Vector3(lb.X, 0f, ForestLayout.RampBottomZ + 1.9f));
                Vector3 toCenter = frontCenter - GlobalPosition;
                toCenter.Y = 0;
                if (toCenter.LengthSquared() > 0.0001f) return toCenter.Normalized();
            }
            // Идём вверх к верхнему торцу пандуса (дальше сработает зона пандуса и поведёт по центру).
            Vector3 toTop = best.Top - GlobalPosition;
            toTop.Y = 0;
            return toTop.LengthSquared() > 0.0001f ? toTop.Normalized() : directDir;
        }

        // Спуск: подходим к верхнему торцу, затем идём вниз по центру.
        if (FlatDist(GlobalPosition, best.Top) < 1.0f)
        {
            Vector3 along = best.Bottom - best.Top;
            along.Y = 0;
            if (along.LengthSquared() > 0.001f) return along.Normalized();
        }
        Vector3 toEntry = best.Top - GlobalPosition;
        toEntry.Y = 0;
        return toEntry.LengthSquared() > 0.0001f ? toEntry.Normalized() : directDir;
    }

    /// <summary>Точка перед нижним торцом пандуса, откуда на него можно зайти по центру.</summary>
    private static Vector3 ApproachPoint(CampRamp r)
    {
        Vector3 away = r.Bottom - r.Top;
        away.Y = 0;
        if (away.LengthSquared() > 0.0001f) away = away.Normalized();
        Vector3 p = r.Bottom + away * 1.9f;
        p.Y = 0f;
        return p;
    }

    private void BuildModel()
    {
        if (_captain != null)
        {
            BuildCaptainModel();
            return;
        }
        Color cloth = Palette.Hex(Def.ColorHex);
        Color skin = Palette.Hex("#d6a982");
        Color dark = Palette.Hex("#3a3a40");

        // Ноги и туловище
        Palette.Capsule(0.17f, 0.85f, dark, new Vector3(-0.18f, 0.42f, 0), _model);
        Palette.Capsule(0.17f, 0.85f, dark, new Vector3(0.18f, 0.42f, 0), _model);
        Palette.Capsule(0.42f, 1.15f, cloth, new Vector3(0, 1.15f, 0), _model);
        Palette.Sphere(0.26f, skin, new Vector3(0, 1.95f, -0.02f), false, _model);

        // Правая рука с оружием
        _weaponPivot = new Node3D { Position = new Vector3(0.52f, 1.55f, -0.05f) };
        _model.AddChild(_weaponPivot);
        Palette.Capsule(0.12f, 0.65f, cloth, new Vector3(0, -0.2f, 0), _weaponPivot);

        switch (Def.Id)
        {
            case "woodcutter":
                Palette.Cylinder(0.3f, 0.34f, 0.12f, Palette.Hex("#7a5c3a"), new Vector3(0, 2.16f, 0), 10, false, _model);
                Palette.Cylinder(0.16f, 0.2f, 0.2f, Palette.Hex("#7a5c3a"), new Vector3(0, 2.27f, 0), 10, false, _model);
                // топор
                Palette.Box(new Vector3(0.07f, 0.07f, 1.15f), Palette.Hex("#6d4e34"), new Vector3(0, -0.35f, -0.55f), false, _weaponPivot);
                Palette.Box(new Vector3(0.42f, 0.08f, 0.34f), Palette.Hex("#b9c2cc"), new Vector3(0.18f, -0.35f, -1.02f), false, _weaponPivot);
                break;
            case "shieldman":
                Palette.Cylinder(0.28f, 0.3f, 0.28f, Palette.Hex("#8e99a6"), new Vector3(0, 2.08f, 0), 10, false, _model);
                Palette.Box(new Vector3(0.06f, 0.06f, 0.2f), Palette.Hex("#8e99a6"), new Vector3(0, 2.2f, -0.06f), false, _model);
                // меч
                Palette.Box(new Vector3(0.09f, 0.09f, 1.1f), Palette.Hex("#d7dde4"), new Vector3(0, -0.35f, -0.62f), false, _weaponPivot);
                Palette.Box(new Vector3(0.34f, 0.1f, 0.08f), Palette.Hex("#c9a64a"), new Vector3(0, -0.35f, -0.08f), false, _weaponPivot);
                // щит слева
                _shieldMesh = Palette.Box(new Vector3(0.12f, 1.05f, 0.8f), Palette.Hex("#4f6a8c"), new Vector3(-0.58f, 1.25f, -0.32f), false, _model);
                Palette.Box(new Vector3(0.14f, 0.3f, 0.3f), Palette.Hex("#d0b155"), new Vector3(-0.64f, 1.32f, -0.36f), false, _model);
                break;
            case "spearman":
                Palette.Sphere(0.28f, Palette.Hex("#8f7a4a"), new Vector3(0, 2.12f, 0), false, _model);
                Palette.Cylinder(0.05f, 0.05f, 3.0f, Palette.Hex("#8a6a45"), new Vector3(0, -0.2f, -1.25f), 6, false, _weaponPivot).Rotation = new Vector3(Mathf.Pi / 2f, 0, 0);
                var tip = Palette.Cylinder(0f, 0.12f, 0.4f, Palette.Hex("#d7dde4"), new Vector3(0, -0.2f, -2.85f), 6, false, _weaponPivot);
                tip.Rotation = new Vector3(-Mathf.Pi / 2f, 0, 0);
                break;
            case "archer":
                Palette.Cylinder(0.3f, 0.36f, 0.3f, Palette.Hex("#40613a"), new Vector3(0, 2.14f, 0.05f), 8, false, _model);
                // лук в левой руке
                var bow = new Node3D { Position = new Vector3(-0.52f, 1.45f, -0.25f) };
                _model.AddChild(bow);
                Palette.Capsule(0.1f, 0.65f, cloth, new Vector3(0, -0.15f, 0), bow);
                var b1 = Palette.Box(new Vector3(0.06f, 0.08f, 1.15f), Palette.Hex("#7c5a3c"), new Vector3(0, 0, -0.45f), false, bow);
                b1.Rotation = new Vector3(0.45f, 0, 0);
                var b2 = Palette.Box(new Vector3(0.06f, 0.08f, 1.15f), Palette.Hex("#7c5a3c"), new Vector3(0, 0, -0.45f), false, bow);
                b2.Rotation = new Vector3(-0.45f, 0, 0);
                Palette.Box(new Vector3(0.02f, 1.0f, 0.02f), Palette.Hex("#e8e2d0"), new Vector3(0, 0, -0.9f), false, bow);
                break;
            case "netter":
                Palette.Cylinder(0.3f, 0.36f, 0.28f, Palette.Hex("#5a4470"), new Vector3(0, 2.14f, 0.04f), 8, false, _model);
                Palette.Box(new Vector3(0.45f, 0.5f, 0.3f), Palette.Hex("#cfd4de"), new Vector3(-0.58f, 1.25f, -0.28f), false, _model);
                Palette.Box(new Vector3(0.25f, 0.25f, 0.35f), Palette.Hex("#8f96a6"), new Vector3(-0.66f, 1.25f, -0.36f), false, _model);
                break;
            case "acolyte":
                Palette.Cylinder(0.3f, 0.36f, 0.42f, Palette.Hex("#4a3d78"), new Vector3(0, 2.18f, 0.02f), 8, false, _model);
                Palette.Cylinder(0.32f, 0.46f, 0.95f, Palette.Hex("#3f3568"), new Vector3(0, 0.55f, 0), 8, false, _model);
                Palette.Box(new Vector3(0.07f, 0.07f, 2.2f), Palette.Hex("#6d5a3a"), new Vector3(0, -0.25f, -0.95f), false, _weaponPivot);
                Palette.Sphere(0.17f, Palette.Hex("#b070ff"), new Vector3(0, -0.25f, -2.08f), true, _weaponPivot);
                break;
            case "fanatic":
                Palette.Cylinder(0.3f, 0.35f, 0.3f, Palette.Hex("#a8852f"), new Vector3(0, 2.15f, 0.02f), 8, false, _model);
                Palette.Cylinder(0.25f, 0.36f, 0.62f, Palette.Hex("#d8c48e"), new Vector3(0, 0.42f, 0), 8, false, _model);
                Palette.Box(new Vector3(0.09f, 0.09f, 1.05f), Palette.Hex("#e6d49a"), new Vector3(0, -0.35f, -0.6f), false, _weaponPivot);
                Palette.Box(new Vector3(0.34f, 0.1f, 0.08f), Palette.Hex("#c9a64a"), new Vector3(0, -0.35f, -0.08f), false, _weaponPivot);
                break;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        if (_game == null || !_game.IsForestPlaying) return;
        if (GameRoot.ScreenshotFreezeEnemies || _game.IsMapOpen || _game.IsDialogueOpen) return;
        if (Dormant) return;

        _attackCd = Mathf.Max(0f, _attackCd - dt);
        _netCd = Mathf.Max(0f, _netCd - dt);
        _markTimer = Mathf.Max(0f, _markTimer - dt);
        _slowTimer = Mathf.Max(0f, _slowTimer - dt);
        if (_hasteTimer > 0f) _hasteTimer = Mathf.Max(0f, _hasteTimer - dt);
        if (_damageBuffTimer > 0f) _damageBuffTimer = Mathf.Max(0f, _damageBuffTimer - dt);
        if (_playerHostileTimer > 0f) _playerHostileTimer = Mathf.Max(0f, _playerHostileTimer - dt);

        if (_state == EnemyState.Dead)
        {
            TickDead(dt);
            return;
        }

        if (_burnTimer > 0f)
        {
            _burnTimer -= dt;
            if (_captain != null)
            {
                if (!CaptainRules.IgnoresBurn(_captain))
                {
                    double burn = _burnDps * dt;
                    Health -= burn;
                    RecordCaptainDamage("burn", burn);
                    OnDamagedByPlayer();
                    if (Health <= 0)
                    {
                        KilledByPlayer = true;
                        CaptainOnLethal("burn", "burn");
                        return;
                    }
                }
                else
                {
                    _burnTimer = 0f;
                }
            }
            else
            {
                Health -= _burnDps * dt;
                if (Health <= 0)
                {
                    KilledByPlayer = true;
                    Die();
                    return;
                }
            }
        }

        GravityAndSlide(Vector3.Zero, dt, false);

        if (_captain != null)
        {
            TickCaptain(dt);
            UpdateVisual(dt);
            return;
        }

        // Рядовой участник событийной битвы: пока игрок не втянут, дерётся с противоположной стороной.
        if (InEventBattle && Faction != 0 && _playerHostileTimer <= 0f)
        {
            Enemy foe = PickFoe(dt);
            if (foe != null)
            {
                TickFoeBattle(foe, dt);
                UpdateVisual(dt);
                return;
            }
        }

        PlayerController player = _game.Player;
        if (player == null || player.State == PlayerState.Dead)
        {
            if (_state != EnemyState.Idle)
            {
                _state = EnemyState.Idle;
            }
            UpdateVisual(dt);
            return;
        }

        Vector3 toPlayer = player.GlobalPosition - GlobalPosition;
        toPlayer.Y = 0;
        float dist = toPlayer.Length();
        Vector3 dirToPlayer = dist > 0.001f ? toPlayer / dist : Vector3.Zero;
        float homeDist = new Vector2(GlobalPosition.X - _home.X, GlobalPosition.Z - _home.Z).Length();

        if (_aggro && (dist > (float)Def.DisengageRange || homeDist > 30f))
        {
            _aggro = false;
            _state = EnemyState.Idle;
            _blockTimer = 0f;
        }

        switch (_state)
        {
            case EnemyState.Idle:
                TickIdle(player, dist, dirToPlayer, homeDist, homeDist > 0.01f, dt);
                break;
            case EnemyState.Chase:
                TickChase(player, dist, dirToPlayer, dt);
                break;
            case EnemyState.Windup:
                TickWindup(player, dist, dirToPlayer, dt);
                break;
            case EnemyState.Recover:
                FaceDirection(dirToPlayer, dt, 6f);
                _recoverTimer -= dt;
                GravityAndSlide(Vector3.Zero, dt, true);
                if (_recoverTimer <= 0f) _state = EnemyState.Chase;
                break;
            case EnemyState.Blocking:
                TickBlocking(player, dist, dirToPlayer, dt);
                break;
            case EnemyState.Stagger:
                _staggerTimer -= dt;
                if (_staggerTimer <= 0f)
                {
                    _state = _aggro ? EnemyState.Chase : EnemyState.Idle;
                }
                break;
        }

        UpdateVisual(dt);
    }

    private void TickIdle(PlayerController player, float dist, Vector3 dirToPlayer, float homeDist, bool awayFromHome, float dt)
    {
        float homeDist2d = new Vector2(GlobalPosition.X - _home.X, GlobalPosition.Z - _home.Z).Length();
        bool sameHomeLevel = Mathf.Abs(GlobalPosition.Y - _home.Y) < 0.9f;
        if (homeDist2d > 0.4f || !sameHomeLevel)
        {
            Vector3 toHome = _home - GlobalPosition;
            toHome.Y = 0;
            Vector3 directHome = toHome.LengthSquared() > 0.0001f ? toHome.Normalized() : Vector3.Zero;
            Vector3 navDir = NavigateDirection(_home, directHome);
            FaceDirection(navDir, dt, 6f);
            GravityAndSlide(navDir * (float)Def.MoveSpeed * 0.9f, dt, true);
            if (homeDist2d < 0.6f && Mathf.Abs(GlobalPosition.Y - _home.Y) < 0.9f)
            {
                Health = MaxHealth;
                Stamina = 100;
            }
            if (dist <= (float)Def.AggroRange && player != null && player.State != PlayerState.Dead)
            {
                _aggro = true;
                _state = EnemyState.Chase;
            }
            return;
        }

        if (dist <= (float)Def.AggroRange && player != null && player.State != PlayerState.Dead)
        {
            _aggro = true;
            _state = EnemyState.Chase;
        }
    }

    private void TickChase(PlayerController player, float dist, Vector3 dirToPlayer, float dt)
    {
        FaceDirection(dirToPlayer, dt, 7f);
        float dyPlayer = player.GlobalPosition.Y - GlobalPosition.Y;
        bool selfUpper = InFort(GlobalPosition) && GlobalPosition.Y > 1.3f;
        bool playerUpper = InFort(player.GlobalPosition) && player.GlobalPosition.Y > 1.3f;
        bool sameLevel = selfUpper == playerUpper;
        Vector3 chaseDir = NavigateDirection(player.GlobalPosition, dirToPlayer);
        float speed = (float)Def.MoveSpeed * (_slowTimer > 0f ? _slowMult : 1f) * (_hasteTimer > 0f ? 1.25f : 1f);
        Vector3 move = Vector3.Zero;

        if (Def.IsRanged)
        {
            // Лучник: держит дистанцию и стреляет. С помоста вниз/с земли на помост не спускается — стреляет с места.
            if (sameLevel)
            {
                if (dist < (float)Def.RetreatRange)
                {
                    move = -dirToPlayer * speed * 1.05f;
                }
                else if (dist > (float)Def.PreferredMaxRange)
                {
                    move = dirToPlayer * speed;
                }
                else
                {
                    Vector3 side = new Vector3(-dirToPlayer.Z, 0, dirToPlayer.X) * _strafeDir;
                    move = side * speed * 0.45f;
                }
            }
            if (_attackCd <= 0f && dist <= (float)Def.AttackRange && dist >= 2.5f && Mathf.Abs(dyPlayer) < 4.5f)
            {
                StartWindup(AttackDirection.Thrust, (float)Def.Windup, ranged: true, net: false);
                return;
            }
        }
        else if (Def.ThrowsNet && dist > 3.2f)
        {
            // Сеточник на средней дистанции.
            if (dist > (float)Def.PreferredMaxRange) move = chaseDir * speed;
            else if (dist < (float)Def.PreferredMinRange) move = -chaseDir * speed;
            else
            {
                Vector3 side = new Vector3(-chaseDir.Z, 0, chaseDir.X) * _strafeDir;
                move = side * speed * 0.4f;
            }
            if (_netCd <= 0f && dist <= (float)Def.NetRange && dist >= (float)Def.NetMinRange && Mathf.Abs(dyPlayer) < 4.5f)
            {
                _netCd = (float)Def.NetCooldown;
                StartWindup(AttackDirection.Thrust, (float)Def.NetWindup, ranged: false, net: true);
                return;
            }
            if (dist <= (float)Def.AttackRange && _attackCd <= 0f && Mathf.Abs(dyPlayer) < 1.8f)
            {
                StartWindup(PickDirection(), (float)Def.Windup, ranged: false, net: false);
                return;
            }
        }
        else
        {
            if (Def.Id == "spearman")
            {
                if (dist > 3.0f) move = chaseDir * speed;
                else if (dist < 2.1f && sameLevel) move = -dirToPlayer * speed;
                else
                {
                    Vector3 side = new Vector3(-chaseDir.Z, 0, chaseDir.X) * _strafeDir * 0.3f;
                    move = side * speed;
                }
            }
            else
            {
                if (dist > (float)Def.AttackRange * 0.82f || !sameLevel) move = chaseDir * speed;
                else move = Vector3.Zero;
            }

            // Реакция блоком, пока атака на кулдауне.
            if (dist <= 4.2f && sameLevel)
            {
                _blockCycleTimer -= dt;
                if (_blockCycleTimer <= 0f)
                {
                    _blockCycleTimer = 1.3f + _rng.Randf() * 0.5f;
                    if (_attackCd > 0.15f && _rng.Randf() < (float)Def.BlockChance)
                    {
                        _state = EnemyState.Blocking;
                        _blockTimer = (float)Def.BlockCycle;
                        _blockSwitchTimer = 0.45f + _rng.Randf() * 0.35f;
                        _blockDir = PickDirection();
                        GravityAndSlide(Vector3.Zero, dt, true);
                        return;
                    }
                }
            }

            if (_attackCd <= 0f && dist <= (float)Def.AttackRange * 0.95f && sameLevel)
            {
                StartWindup(PickDirection(), (float)Def.Windup, ranged: false, net: false);
                return;
            }
        }

        GravityAndSlide(move, dt, move.LengthSquared() > 0.01f);
    }

    private void TickBlocking(PlayerController player, float dist, Vector3 dirToPlayer, float dt)
    {
        FaceDirection(dirToPlayer, dt, 4f);
        _blockTimer -= dt;
        _blockSwitchTimer -= dt;
        if (_blockSwitchTimer <= 0f)
        {
            _blockSwitchTimer = 0.45f + _rng.Randf() * 0.35f;
            _blockDir = PickDirection();
        }
        GravityAndSlide(Vector3.Zero, dt, true);
        if (_blockTimer <= 0f)
        {
            _state = EnemyState.Chase;
            _blockCycleTimer = 0.7f;
        }
    }

    private void StartWindup(AttackDirection dir, float windup, bool ranged, bool net)
    {
        _pendingDir = dir;
        _windup = Mathf.Max(0.15f, windup);
        _windupTimer = 0f;
        _windupIsRanged = ranged;
        _windupIsNet = net;
        _state = EnemyState.Windup;
    }

    private void TickWindup(PlayerController player, float dist, Vector3 dirToPlayer, float dt)
    {
        _windupTimer += dt;
        if (_windupTimer < _windup * 0.55f) FaceDirection(dirToPlayer, dt, 4f);
        GravityAndSlide(Vector3.Zero, dt, true);
        if (_windupTimer < _windup) return;

        if (_windupIsRanged || _windupIsNet)
        {
            Vector3 origin = GlobalPosition + new Vector3(0, 1.4f, 0) + dirToPlayer * 0.6f;
            Vector3 target = player.GlobalPosition + new Vector3(0, 1.15f, 0);
            Vector3 dir = (target - origin).Normalized();
            float speed = (float)Def.ProjectileSpeed;
            if (_windupIsRanged)
            {
                string kind = string.IsNullOrEmpty(Def.ProjectileKind) ? "arrow" : Def.ProjectileKind;
                var spec = ProjectileSpec.Enemy(kind, origin, dir * speed, Def.Damage * (_damageBuffTimer > 0f ? 1.2 : 1.0), AttackDirection.Thrust, kind == "arrow" ? 0.55f : 0.65f);
                _game.SpawnProjectile(spec);
                _attackCd = (float)Def.AttackCooldown;
            }
            else
            {
                var spec = ProjectileSpec.Enemy("net", origin, dir * speed, 0, AttackDirection.Thrust, 0.8f);
                _game.SpawnProjectile(spec);
            }
        }
        else
        {
            if (dist <= (float)Def.AttackRange + 0.7f && Mathf.Abs(player.GlobalPosition.Y - GlobalPosition.Y) < 1.8f)
            {
                Vector3 fwd = Forward();
                float dot = fwd.Dot(dirToPlayer);
                if (dot > 0.25f)
                {
                    MeleeResolution res = player.ReceiveMeleeAttack(_pendingDir, Def.Damage * (_damageBuffTimer > 0f ? 1.2 : 1.0), this);
                    if (res.Outcome == MeleeOutcome.Parried)
                    {
                        EnterStagger((float)Balance.ParryStagger);
                        return;
                    }
                }
            }
            _attackCd = (float)Def.AttackCooldown;
        }

        _recoverTimer = 0.38f;
        _state = EnemyState.Recover;
    }

    private AttackDirection PickDirection()
    {
        AttackDirection[] dirs = Def.Directions;
        if (dirs == null || dirs.Length == 0) return AttackDirection.Left;
        return dirs[_rng.RandiRange(0, dirs.Length - 1)];
    }

    private Vector3 Forward()
    {
        return new Vector3(-Mathf.Sin(_yaw), 0f, -Mathf.Cos(_yaw)).Normalized();
    }

    private void FaceDirection(Vector3 dir, float dt, float speed)
    {
        if (dir.LengthSquared() < 0.0001f) return;
        float target = Mathf.Atan2(-dir.X, -dir.Z);
        _yaw = PlayerController.LerpAngle(_yaw, target, Mathf.Clamp(speed * dt, 0f, 1f));
    }

    private void GravityAndSlide(Vector3 flatVelocity, float dt, bool applyGravity)
    {
        Vector3 v = Velocity;
        if (applyGravity)
        {
            if (!IsOnFloor()) v.Y -= 22f * dt;
            else v.Y = -0.5f;
        }
        v.X = flatVelocity.X;
        v.Z = flatVelocity.Z;
        Velocity = v;
        MoveAndSlide();

        Vector3 p = GlobalPosition;
        var (cx, cz) = ForestLayout.ClampPlayable(p.X, p.Z, 0.8f);
        if (cx != p.X || cz != p.Z)
        {
            p.X = cx;
            p.Z = cz;
            GlobalPosition = p;
        }
    }

    private void EnterStagger(float duration)
    {
        if (_state == EnemyState.Dead) return;
        if (_retreating) return;
        _aggro = true;
        _state = EnemyState.Stagger;
        _staggerTimer = Mathf.Max(_staggerTimer, duration);
    }

    private void ApplyStaggerHit(double amount, string source, double mult = 1.0)
    {
        float st = (float)(amount * mult);
        if (_captain != null)
        {
            // Капитаны крепче обычных людей: короткий флинч от ударов вдвое слабее.
            if (source == "melee") st *= 0.5f;
            st = CaptainRules.MitigateStagger(_captain, st, source);
        }
        if (st > 0f) EnterStagger(st);
    }

    // ===== Получение урона =====

    /// <summary>Наносит урон этому врагу (обычному или капитану) с учётом защиты/адаптаций. Возвращает фактический урон.</summary>
    private double ApplyIncomingDamage(double raw, bool magic, string source, bool fromPlayer = true)
    {
        if (fromPlayer) OnDamagedByPlayer();
        double final;
        if (_captain != null)
        {
            final = CaptainRules.MitigateDamage(_captain, raw, magic, source);
            RecordCaptainDamage(source, final);
        }
        else
        {
            final = magic ? raw * (1.0 - Def.MagicResist) : raw;
        }
        // «Зеркальный щит» Магистра поглощает часть урона.
        if (_captain != null && _shieldHp > 0f && final > 0)
        {
            double absorbed = Math.Min(_shieldHp, final);
            _shieldHp -= (float)absorbed;
            final -= absorbed;
            if (_shieldHp <= 0.01f)
            {
                _shieldHp = 0f;
                if (_shieldMsgCd <= 0f)
                {
                    _shieldMsgCd = 0.6f;
                    _game.Hud.PushMessage("Зеркальный щит разбит!", Palette.Hex("#b070ff"), 0.9f);
                }
            }
        }
        if (final > 0)
        {
            Health -= final;
            if (_captain != null) _lastHitTime = _captainFightTime;
        }
        if (Health <= 0)
        {
            KilledByPlayer = fromPlayer;
            if (_captain != null) CaptainOnLethal(source, source);
            else Die();
        }
        return final;
    }

    public MeleeResolution ReceiveMeleeAttack(AttackDirection dir, double rawDamage, double staggerMult, double guardBreakMult, string source = "melee", bool fromPlayer = true)
    {
        if (_state == EnemyState.Dead) return new MeleeResolution { Outcome = MeleeOutcome.Hit, Damage = 0 };
        if (fromPlayer) _aggro = true;

        var def = new DefenderState
        {
            IsBlocking = _state == EnemyState.Blocking,
            BlockDirection = _blockDir,
            Stamina = Stamina,
            BlockStaminaMult = 1.0,
            ParryUnlocked = false,
            GuardBreakDamageMult = guardBreakMult,
            ProjectileBlockUnlocked = false,
        };
        MeleeResolution res = CombatResolver.ResolveMelee(dir, rawDamage, def);
        switch (res.Outcome)
        {
            case MeleeOutcome.Hit:
            {
                double applied = ApplyIncomingDamage(res.Damage, false, source, fromPlayer);
                res.Damage = applied;
                if (_state == EnemyState.Dead || _retreating) break;
                ApplyStaggerHit(res.DefenderStagger, source, staggerMult);
                break;
            }
            case MeleeOutcome.Blocked:
                Stamina = Math.Max(0, Stamina + res.DefenderStaminaDelta);
                if (Stamina <= 0.001)
                {
                    Stamina = 40;
                    ApplyStaggerHit(Balance.EnemyGuardBreakStagger, "guardbreak");
                    _game.Hud.PushMessage("Защита сломана!", Palette.Hex("#ffb347"), 0.8f);
                }
                break;
            case MeleeOutcome.GuardBroken:
            {
                double applied = ApplyIncomingDamage(res.Damage, false, source, fromPlayer);
                res.Damage = applied;
                Stamina = Math.Max(0, Stamina + res.DefenderStaminaDelta);
                if (_state == EnemyState.Dead || _retreating) break;
                ApplyStaggerHit(Balance.PlayerGuardBreakStagger, source, staggerMult);
                break;
            }
            case MeleeOutcome.Parried:
                break;
        }
        return res;
    }

    public void ReceiveUnblockableDamage(double amount, float stagger, bool magic, string source)
    {
        if (_state == EnemyState.Dead) return;
        _aggro = true;
        double applied = ApplyIncomingDamage(amount, magic, string.IsNullOrEmpty(source) ? "unblockable" : source);
        if (_state == EnemyState.Dead || _retreating) return;
        if (applied > 0 && stagger > 0f) ApplyStaggerHit(stagger, source);
    }

    public void ReceiveSpellDamage(double amount, float stagger, string source)
    {
        ReceiveUnblockableDamage(amount, stagger, true, source);
    }

    /// <summary>Попадание снаряда/магии другого врага в событийной битве (не от игрока).</summary>
    public void ReceiveFoeProjectile(double raw, string kind)
    {
        if (_state == EnemyState.Dead || Dormant) return;
        bool magic = kind != "arrow" && kind != "net";
        ApplyIncomingDamage(raw, magic, string.IsNullOrEmpty(kind) ? "enemy_magic" : kind, false);
    }

    /// <summary>Попадание снаряда/руны игрока (учитывает адаптации, щит и будит участника события).</summary>
    public void ReceivePlayerProjectileHit(double raw, bool magic, string source) => ApplyIncomingDamage(raw, magic, source, true);

    public void ApplyMark(float seconds)
    {
        if (_captain != null && CaptainRules.IgnoresMark(_captain)) return;
        _markTimer = Mathf.Max(_markTimer, seconds);
    }

    public void ApplyBurn(float seconds, float dps)
    {
        if (_captain != null && CaptainRules.IgnoresBurn(_captain)) return;
        _burnTimer = Mathf.Max(_burnTimer, seconds);
        _burnDps = dps;
    }

    public void ApplySlow(float multiplier, float seconds)
    {
        if (_captain != null && CaptainRules.IgnoresSlow(_captain)) return;
        _slowMult = multiplier;
        _slowTimer = Mathf.Max(_slowTimer, seconds);
    }

    /// <summary>Благословение жреца/капитана: ускорение и усиление урона на время.</summary>
    public void ApplyBlessing(float seconds)
    {
        if (_state == EnemyState.Dead) return;
        _hasteTimer = Mathf.Max(_hasteTimer, seconds);
        _damageBuffTimer = Mathf.Max(_damageBuffTimer, seconds);
    }

    public void Die()
    {
        if (_state == EnemyState.Dead) return;
        _state = EnemyState.Dead;
        _deadTimer = 0f;
        _aggro = false;
        _retreating = false;
        Velocity = Vector3.Zero;
        if (_collider != null) _collider.SetDeferred(CollisionShape3D.PropertyName.Disabled, true);
        _game.OnEnemyKilled(this);
    }

    // ===== Отладочная постановка поз для скриншотов =====

    public void DebugPlace(Vector3 pos, float yaw)
    {
        GlobalPosition = pos;
        _yaw = yaw;
        Velocity = Vector3.Zero;
        if (_model != null) _model.Rotation = new Vector3(0f, _yaw, 0f);
        UpdateVisual(0.016f);
    }

    public void DebugForceChase()
    {
        if (!IsAlive) return;
        _aggro = true;
        _state = EnemyState.Chase;
        _staggerTimer = 0f;
        UpdateVisual(1f);
    }

    public void DebugForceWindup(AttackDirection dir, float progress, bool ranged = false, bool net = false)
    {
        if (!IsAlive) return;
        _aggro = true;
        _state = EnemyState.Windup;
        _pendingDir = dir;
        _windup = 1f;
        _windupTimer = Mathf.Clamp(progress, 0.01f, 0.95f);
        _windupIsRanged = ranged;
        _windupIsNet = net;
        UpdateVisual(1f);
    }

    private void TickDead(float dt)
    {
        _deadTimer += dt;
        if (_model != null)
        {
            _model.Rotation = new Vector3(_model.Rotation.X, _yaw, Mathf.Min(1.45f, _deadTimer * 5f));
            if (_deadTimer > 1.2f)
            {
                Position += new Vector3(0, -1.2f * dt, 0);
            }
        }
        if (_deadTimer > 2.2f) QueueFree();
    }

    private void UpdateVisual(float dt)
    {
        if (_model == null) return;
        _model.Rotation = new Vector3(_model.Rotation.X, _yaw, 0f);
        _animTime += dt;
        float targetRaise = 0f;
        if (_state == EnemyState.Windup) targetRaise = WindupProgress;
        else if (_state == EnemyState.Recover) targetRaise = Mathf.Clamp(_recoverTimer / 0.38f, 0f, 1f);
        _animRaise = Mathf.Lerp(_animRaise, targetRaise, Mathf.Clamp(dt * 14f, 0f, 1f));
        if (_weaponPivot != null)
        {
            if (Def.Id == "archer")
                _weaponPivot.Rotation = new Vector3(-0.2f - _animRaise * 0.5f, _animRaise * 0.4f + 0.5f, 0f);
            else if (Def.Id == "netter")
                _weaponPivot.Rotation = new Vector3(-0.3f - _animRaise * 1.7f, 0, 0);
            else if (Def.Id == "spearman")
                _weaponPivot.Rotation = new Vector3(-0.1f - _animRaise * 0.15f, 0, 0);
            else
                _weaponPivot.Rotation = new Vector3(-0.35f - _animRaise * 1.85f, 0, 0);
        }
        if (_state == EnemyState.Blocking && _shieldMesh != null)
        {
            _shieldMesh.Position = new Vector3(-0.3f, 1.35f, -0.5f);
        }
        else if (_shieldMesh != null)
        {
            _shieldMesh.Position = new Vector3(-0.58f, 1.25f, -0.32f);
        }
    }
}
