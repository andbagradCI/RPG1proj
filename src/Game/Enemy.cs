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
    public double RegionHealthMult { get; protected set; } = 1.0;
    public double RegionDamageMult { get; protected set; } = 1.0;
    public bool IsWarlord => _captain != null && _captain.IsWarlord;
    public double MaxHealth => _captainMaxHealth > 0 ? _captainMaxHealth : Def.MaxHealth * RegionHealthMult;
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
    public bool IsAlive => _state != EnemyState.Dead && !Despawned;
    /// <summary>Враг рассеян/убран из мира (орда штурма).</summary>
    public bool Despawned { get; private set; }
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
        EnemyState.Windup => _attackActionRu.Length > 0 ? _attackActionRu : (_windupIsNet ? "Готовит сеть" : (_windupIsRanged ? "Натягивает лук" : "Замах")),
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
    private CharacterRig _rig;
    private float _hitReactTimer;
    private float _hitReactMax = 0.26f;
    private AttackDirection _hitReactDir = AttackDirection.Left;
    private bool _assaultStored;
    private string _assaultSavedCampId;
    private CampDef _assaultSavedCamp;
    private CampRamp[] _assaultSavedRamps = Array.Empty<CampRamp>();
    private Vector3 _assaultSavedHome;
    private Enemy _assaultSavedLeader;
    private float _assaultSavedYaw;
    private bool _assaultSavedAggro;
    /// <summary>Враг участвует в штурме цитадели (не теряет цель и не уходит с арены).</summary>
    public bool InAssault { get; private set; }

    public void Setup(GameRoot game, EnemyArchetypeDef def, string campId, Vector3 home, int seed)
    {
        InAssault = false;
        _assaultStored = false;
        _hitReactTimer = 0f;
        _game = game;
        Def = def;
        CampId = campId ?? "";
        _camp = string.IsNullOrEmpty(CampId) ? null : RegionLayouts.Current.GetCamp(CampId);
        _ramps = _camp != null ? RegionLayouts.Current.GetCampRamps(_camp) : Array.Empty<CampRamp>();
        _home = home;
        float depthMult = RegionLayouts.Current.EnemyDepthMultAt(home.Y);
        RegionHealthMult = RegionLayouts.Current.EnemyHealthMult * depthMult;
        RegionDamageMult = RegionLayouts.Current.EnemyDamageMult * depthMult;
        Health = def.MaxHealth * RegionHealthMult;
        Stamina = 100;
        _rng.Seed = (ulong)(seed * 7919 + 17);
        _strafeDir = _rng.Randf() > 0.5f ? 1f : -1f;
        _blockCycleTimer = _rng.Randf() * 0.8f;
        _attackCd = 0.4f + _rng.Randf() * 0.6f;
        _netCd = 1.0f + _rng.Randf() * 1.0f;
        InitCombatState();
        Position = home;
    }

    public void SetSpawnKey(int key) => SpawnKey = key;

    /// <summary>Переводит врага в режим штурма цитадели; для капитанов лагерей запоминает прежнее место и лидера.</summary>
    public void EnterAssault(Enemy warlord, string citadelCampId, Vector3 arenaPos, float yaw, bool remember = true)
    {
        if (remember && !_assaultStored)
        {
            _assaultSavedCampId = CampId;
            _assaultSavedCamp = _camp;
            _assaultSavedRamps = _ramps;
            _assaultSavedHome = _home;
            _assaultSavedLeader = _leader;
            _assaultSavedYaw = _yaw;
            _assaultSavedAggro = _aggro;
            _assaultStored = true;
        }
        InAssault = true;
        CampId = citadelCampId;
        _camp = null;
        _ramps = Array.Empty<CampRamp>();
        _home = arenaPos;
        _yaw = yaw;
        _aggro = false;
        _leader = warlord != null && !ReferenceEquals(warlord, this) ? warlord : null;
        _retreating = false;
        _captainFightOver = false;
        _state = EnemyState.Idle;
        _windupTimer = 0f;
        _recoverTimer = 0f;
        _blockTimer = 0f;
        _staggerTimer = 0f;
        _evadeTimer = 0f;
        _spacingTimer = 0f;
        _burstLeft = 0;
        _pendingTactic = 0;
        _comboLeft = 0;
        _captainActionRu = "";
        _hasteTimer = 0f;
        _damageBuffTimer = 0f;
        _lowHpShifted = false;
        _lastStandUsed = false;
        _shieldHp = 0f;
        _shieldTimer = 0f;
        _aoes.Clear();
        _hitReactTimer = 0f;
        ResetCombatTransients();
        if (_captain != null) ResetWarlordCombat();
        GlobalPosition = arenaPos;
        Velocity = Vector3.Zero;
    }

    /// <summary>Разношёрстная мелочь и стражи цитадели: участвуют в штурме, но не требуют возврата в лагерь.</summary>
    public void MarkAssaultMinion(Enemy warlord, string citadelCampId)
    {
        InAssault = true;
        CampId = citadelCampId;
        _camp = null;
        _ramps = Array.Empty<CampRamp>();
        _leader = warlord;
        _aggro = false;
        _home = GlobalPosition;
        _state = EnemyState.Idle;
        _hitReactTimer = 0f;
    }

    /// <summary>Возвращает пережившего штурм капитана лагеря на прежнее место (после победы над полководцем).</summary>
    public void ReturnFromAssault()
    {
        if (!_assaultStored) return;
        InAssault = false;
        _assaultStored = false;
        CampId = _assaultSavedCampId;
        _camp = _assaultSavedCamp;
        _ramps = _assaultSavedRamps ?? Array.Empty<CampRamp>();
        _home = _assaultSavedHome;
        _yaw = _assaultSavedYaw;
        _leader = _assaultSavedLeader;
        _aggro = false;
        _retreating = false;
        _captainFightOver = false;
        _state = EnemyState.Idle;
        _windupTimer = 0f;
        _recoverTimer = 0f;
        _blockTimer = 0f;
        _staggerTimer = 0f;
        _evadeTimer = 0f;
        _spacingTimer = 0f;
        _burstLeft = 0;
        _pendingTactic = 0;
        _comboLeft = 0;
        _captainActionRu = "";
        _hasteTimer = 0f;
        _damageBuffTimer = 0f;
        _lowHpShifted = false;
        _lastStandUsed = false;
        _shieldHp = 0f;
        _shieldTimer = 0f;
        _aoes.Clear();
        _hitReactTimer = 0f;
        ResetCombatTransients();
        if (_captain != null)
        {
            Health = _captainMaxHealth;
            ResetWarlordCombat();
        }
        GlobalPosition = _home;
        Velocity = Vector3.Zero;
    }

    /// <summary>Мгновенно убрать врага из мира (рассеявшаяся мелочь штурма).</summary>
    public void DespawnNow()
    {
        InAssault = false;
        Despawned = true;
        QueueFree();
    }

    /// <summary>Восстановить полное здоровье (капитан/полководец перед штурмом или при возврате в лагерь).</summary>
    public void RestoreFullHealth()
    {
        Health = _captainMaxHealth > 0 ? _captainMaxHealth : MaxHealth;
        Stamina = 100;
    }

    public void TriggerHitReact(AttackDirection dir, float duration = 0.26f)
    {
        _hitReactDir = dir;
        _hitReactMax = Mathf.Max(0.08f, duration);
        _hitReactTimer = _hitReactMax;
    }

    /// <summary>Привязать врага к событийной битве: сторона, событие и (опционально) спящий режим до подхода игрока.</summary>
    public void SetupBattle(int eventId, int faction, bool dormant)
    {
        EventId = eventId;
        Faction = faction;
        Dormant = dormant;
        InEventBattle = true;
        _foeTarget = null;
        _playerHostileTimer = 0f;
        ResetCombatTransients();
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
        ResetCombatTransients();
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
        ResetCombatTransients();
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
    private float UpperDeckY => (_camp != null ? RegionLayouts.Current.GroundY(_camp) : 0f) + 1.3f;

    private bool InFort(Vector3 worldPos)
    {
        if (_camp == null) return false;
        Vector3 l = RegionLayouts.Current.WorldToCampLocal(_camp, worldPos);
        float r = ForestLayout.PalisadeRadius + 1.5f;
        return l.X * l.X + l.Z * l.Z < r * r;
    }

    /// <summary>
    /// Направление движения к цели с учётом уровней: если цель выше/ниже более чем на 1.15 м,
    /// ведём через ближайший пандус лагеря (земля ↔ помост/площадки на высоте 2.6 м).
    /// </summary>
    private Vector3 NavigateDirection(Vector3 targetPos, Vector3 directDir)
    {
        RegionLayoutBase layout = RegionLayouts.Current;
        Vector3 netDir = layout.GuideDirection(GlobalPosition, targetPos, directDir);
        if (_camp == null || _ramps.Length == 0) return netDir;
        // «Верх» — только помост/площадки/пандус внутри крепости; холмы и овраги снаружи — обычный рельеф.
        bool targetHigh = InFort(targetPos) && targetPos.Y > UpperDeckY;
        Vector3 local = layout.WorldToCampLocal(_camp, GlobalPosition);
        Vector3 localForward = new Vector3(Mathf.Sin(_camp.Yaw), 0f, Mathf.Cos(_camp.Yaw)); // локальная +Z (вниз с помоста)
        Vector3 localRight = new Vector3(Mathf.Cos(_camp.Yaw), 0f, -Mathf.Sin(_camp.Yaw)); // локальная +X

        // 1. Если враг уже на пандусе — ведём его строго по центру до выхода на помост или землю.
        float rampCenterX = (local.X >= 0f ? 1f : -1f) * ForestLayout.RampCenterX;
        if (Mathf.Abs(local.X - rampCenterX) < ForestLayout.RampHalfWidth + 0.35f
            && local.Z > ForestLayout.RampTopZ - 0.9f && local.Z < ForestLayout.RampBottomZ + 0.9f)
        {
            if (targetHigh && local.Z <= ForestLayout.RampTopZ - 0.45f) return netDir; // уже на помосте
            if (!targetHigh && local.Z >= ForestLayout.RampBottomZ - 0.1f) return netDir; // уже на земле
            float lean = Mathf.Clamp((rampCenterX - local.X) * 1.6f, -0.9f, 0.9f);
            Vector3 along = targetHigh ? -localForward : localForward;
            Vector3 dir = along + localRight * lean;
            if (dir.LengthSquared() > 0.0001f) return dir.Normalized();
        }

        bool selfHigh = InFort(GlobalPosition) && GlobalPosition.Y > UpperDeckY;
        if (selfHigh == targetHigh) return netDir;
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
            Vector3 lb = RegionLayouts.Current.WorldToCampLocal(_camp, best.Bottom);
            bool aligned = Mathf.Abs(local.X - lb.X) < 0.55f;
            if (!aligned)
            {
                // Сначала выходим на линию перед нижним торцом пандуса (не сбоку от наклонной плиты).
                if (local.Z < ForestLayout.RampBottomZ + 0.95f)
                {
                    return new Vector3(Mathf.Sin(_camp.Yaw), 0f, Mathf.Cos(_camp.Yaw));
                }
                // Затем выравниваемся по центру пандуса, оставаясь впереди него.
                Vector3 frontCenter = RegionLayouts.Current.CampLocalToWorld(_camp, new Vector3(lb.X, 0f, ForestLayout.RampBottomZ + 1.9f));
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
        _rig = FacetedCharacters.BuildEnemy(_model, Def);
        _weaponPivot = _rig.WeaponR;
        _shieldMesh = null;
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        if (_game == null || !_game.IsForestPlaying) return;
        if (GameRoot.ScreenshotFreezeEnemies || _game.IsMapOpen || _game.IsDialogueOpen || _game.IsCutsceneActive) return;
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

        TickBleed(dt);
        if (_state == EnemyState.Dead)
        {
            TickDead(dt);
            return;
        }
        TickCombatTimers(dt);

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

        if (!InAssault && _aggro && (dist > (float)Def.DisengageRange || homeDist > 30f))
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
                TickRegularRecover(new CombatTarget { Player = player }, false, dt);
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
            if (dist <= (float)Def.AggroRange * RegionLayouts.Current.EnemyAggroMult && player != null && player.State != PlayerState.Dead)
            {
                _aggro = true;
                _state = EnemyState.Chase;
            }
            return;
        }

        if (dist <= (float)Def.AggroRange * RegionLayouts.Current.EnemyAggroMult && player != null && player.State != PlayerState.Dead)
        {
            _aggro = true;
            _state = EnemyState.Chase;
        }
    }

    private void TickChase(PlayerController player, float dist, Vector3 dirToPlayer, float dt)
    {
        TickRegularNeutral(new CombatTarget { Player = player }, false, dt);
    }

    private void TickBlocking(PlayerController player, float dist, Vector3 dirToPlayer, float dt)
    {
        TickRegularBlocking(new CombatTarget { Player = player }, false, dt);
    }

    private void StartWindup(AttackDirection dir, float windup, bool ranged, bool net)
    {
        // У капитанов комбо-серия уже выставлена до вызова — сохраняем её.
        StartAttack(dir, windup, ranged, net, combo: _comboLeft);
    }

    private void TickWindup(PlayerController player, float dist, Vector3 dirToPlayer, float dt)
    {
        TickRegularWindup(new CombatTarget { Player = player }, false, dt);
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
        Vector3 wind = _game != null ? RegionLayouts.Current.WindVectorAt(GlobalPosition, _game.PlayTime) : Vector3.Zero;
        v.X = flatVelocity.X + wind.X;
        v.Z = flatVelocity.Z + wind.Z;
        Velocity = v;
        MoveAndSlide();

        Vector3 p = GlobalPosition;
        var (cx, cz) = RegionLayouts.Current.ClampPlayable(p.X, p.Z, 0.8f);
        if (InAssault && _game != null && _game.IsAssaultActive)
        {
            var (ax, az) = _game.ClampAssaultArena(new Vector3(cx, p.Y, cz), 1.1f);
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
        if (_captain != null && _captain.IsWarlord && _warlordUnyielding > 0f) return;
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
            NotifyBattleDamage();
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
                string hitSfx = _captain != null ? "hit_armor" : Def.Id switch
                {
                    "shieldman" => "hit_shield",
                    "spearman" => "hit_armor",
                    _ => "hit_flesh",
                };
                Sfx.PlayAt(hitSfx, GlobalPosition + new Vector3(0f, 1.25f, 0f), -1f, 1f);
                double applied = ApplyIncomingDamage(res.Damage, false, source, fromPlayer);
                res.Damage = applied;
                if (_state == EnemyState.Dead || _retreating) break;
                ApplyStaggerHit(res.DefenderStagger, source, staggerMult);
                if (fromPlayer && applied > 0)
                {
                    TriggerHitReact(dir, 0.28f);
                    if (_game != null && _game.Player != null)
                    {
                        Vector3 away = GlobalPosition - _game.Player.GlobalPosition;
                        away.Y = 0f;
                        float push = dir == AttackDirection.Overhead ? 0.34f : 0.24f;
                        PushBack(away.LengthSquared() > 0.01f ? away : new Vector3(0f, 0f, 1f), push + Mathf.Min(0.25f, (float)(applied / 45.0)));
                        FxBurst.Spawn(_game.WorldRoot, GlobalPosition + new Vector3(0f, 1.35f, 0f), away, Palette.Hex("#ffd27a"), 7, 4.4f);
                    }
                }
                break;
            }
            case MeleeOutcome.Blocked:
                Sfx.PlayAt("enemy_block", GlobalPosition + new Vector3(0f, 1.25f, 0f), 0f, 1f);
                Stamina = Math.Max(0, Stamina + res.DefenderStaminaDelta);
                _staminaIdleTimer = 0f;
                if (Stamina <= 0.001)
                {
                    Stamina = 40;
                    ApplyStaggerHit(Balance.EnemyGuardBreakStagger, "guardbreak");
                    Sfx.PlayAt("guard_break", GlobalPosition + new Vector3(0f, 0.8f, 0f), 0f, 1f);
                    _game.Hud.PushMessage("Защита сломана!", Palette.Hex("#ffb347"), 0.8f);
                }
                else if (_state == EnemyState.Blocking)
                {
                    TryRiposteAfterBlock(fromPlayer, dir);
                }
                break;
            case MeleeOutcome.GuardBroken:
            {
                Sfx.PlayAt("guard_break", GlobalPosition + new Vector3(0f, 0.8f, 0f), 0f, 1f);
                Sfx.PlayAt("hit_armor", GlobalPosition + new Vector3(0f, 1.25f, 0f), -2f, 0.95f);
                double applied = ApplyIncomingDamage(res.Damage, false, source, fromPlayer);
                res.Damage = applied;
                Stamina = Math.Max(0, Stamina + res.DefenderStaminaDelta);
                _staminaIdleTimer = 0f;
                if (_state == EnemyState.Dead || _retreating) break;
                ApplyStaggerHit(Balance.PlayerGuardBreakStagger, source, staggerMult);
                if (fromPlayer && applied > 0)
                {
                    TriggerHitReact(dir, 0.34f);
                    if (_game != null && _game.Player != null)
                    {
                        Vector3 away = GlobalPosition - _game.Player.GlobalPosition;
                        away.Y = 0f;
                        PushBack(away.LengthSquared() > 0.01f ? away : new Vector3(0f, 0f, 1f), 0.55f);
                        FxBurst.Spawn(_game.WorldRoot, GlobalPosition + new Vector3(0f, 1.35f, 0f), away, Palette.Hex("#ffb347"), 12, 5.5f);
                    }
                }
                break;
            }
            case MeleeOutcome.Parried:
                Sfx.PlayAt("parry", GlobalPosition + new Vector3(0f, 1.3f, 0f), -3f, 1.06f);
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
        bool isNet = kind == "net";
        bool magic = kind != "arrow" && !isNet;
        if (isNet)
        {
            // Сеть в стычке путает врага: замедляет, не нанося урона.
            ApplySlow(0.45f, 2.2f);
            if (raw <= 0) return;
        }
        Sfx.PlayAt(magic ? "magic_hit_player" : "hit_flesh", GlobalPosition + new Vector3(0f, 1.2f, 0f), -6f, 1.05f);
        ApplyIncomingDamage(raw, magic, string.IsNullOrEmpty(kind) ? "enemy_magic" : kind, false);
    }

    /// <summary>Попадание снаряда/руны игрока (учитывает адаптации, щит и будит участника события).</summary>
    public void ReceivePlayerProjectileHit(double raw, bool magic, string source) => ApplyIncomingDamage(raw, magic, source, true);

    /// <summary>Урон от опасности региона (топь, обвал): не засчитывается игроку как убийство и не даёт наград.</summary>
    public void ReceiveHazardDamage(double amount, float stagger, string source)
    {
        if (_state == EnemyState.Dead || amount <= 0) return;
        ApplyIncomingDamage(amount, false, string.IsNullOrEmpty(source) ? "hazard" : source, false);
        if (stagger > 0f && _state != EnemyState.Dead && !_retreating) EnterStagger(stagger);
    }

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
        _burstLeft = 0;
        _evadeTimer = 0f;
        _reactArmed = false;
        _spacingTimer = 0f;
        _incomingAttackerEnemy = null;
        Velocity = Vector3.Zero;
        string deathSfx = _captain != null ? (_captain.IsWarlord ? "warlord_death" : "captain_death") : "enemy_death";
        Sfx.PlayAt(deathSfx, GlobalPosition + new Vector3(0f, 0.8f, 0f), 0f, 1f);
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
        _evadeTimer = 0f;
        _spacingTimer = 0f;
        _reactArmed = false;
        _blockFromReaction = false;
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
        _captainActionRu = "";
        _combosReset();
        _windupTargetsFoe = false;
        _windupFoeTarget = null;
        _evadeTimer = 0f;
        UpdateVisual(1f);
    }

    private void TickDead(float dt)
    {
        _deadTimer += dt;
        if (_model != null)
        {
            _rig?.AnimateDead();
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

        if (_rig == null) return;
        if (_hitReactTimer > 0f)
        {
            _hitReactTimer = Mathf.Max(0f, _hitReactTimer - dt);
            _rig.AnimateHitReact(_hitReactDir, 1f - _hitReactTimer / Mathf.Max(0.01f, _hitReactMax));
            return;
        }
        float planarSpeed = new Vector2(Velocity.X, Velocity.Z).Length();
        switch (_state)
        {
            case EnemyState.Dead:
                _rig.AnimateDead();
                break;
            case EnemyState.Windup:
                _rig.AnimateEnemyWindup(_animRaise, false, dt);
                break;
            case EnemyState.Recover:
                _rig.AnimateEnemyWindup(_animRaise, true, dt);
                break;
            case EnemyState.Stagger:
                _rig.AnimateStagger(dt);
                break;
            case EnemyState.Blocking:
                _rig.AnimateBlock(_blockDir, dt);
                break;
            case EnemyState.Chase:
                if (planarSpeed > 0.25f) _rig.AnimateMove(dt, planarSpeed);
                else _rig.AnimateIdle(dt);
                break;
            default:
                if (planarSpeed > 0.25f) _rig.AnimateMove(dt, planarSpeed);
                else _rig.AnimateIdle(dt);
                break;
        }
    }
}
