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

    private bool _prevLmb, _prevRmb, _prevSpace, _prevTab, _prevQ, _prevE, _prevR;

    private readonly Dictionary<string, float> _cooldowns = new();
    private readonly Dictionary<string, float> _cooldownMax = new();
    private readonly HashSet<string> _unlockedFinals = new();

    public IReadOnlyCollection<string> UnlockedFinals => _unlockedFinals;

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
        _yaw = ForestLayout.SpawnYaw;
        _bodyYaw = ForestLayout.SpawnYaw;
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

        _rig = new Node3D();
        _game.WorldRoot.AddChild(_rig);
        Camera = new Camera3D { Fov = 70f, Position = new Vector3(0.95f, 0.55f, 4.7f), Current = true, Near = 0.1f, Far = 200f };
        _rig.AddChild(Camera);
        _yaw = ForestLayout.SpawnYaw;
        _bodyYaw = ForestLayout.SpawnYaw;
        UpdateCamera();
        UpdateModelPose();
    }

    private void BuildModel()
    {
        Color skin = Palette.Hex("#57734b");
        Color skinDark = Palette.Hex("#43593a");

        // Ноги
        Palette.Capsule(0.24f, 0.95f, skinDark, new Vector3(-0.28f, 0.48f, 0), _model);
        Palette.Capsule(0.24f, 0.95f, skinDark, new Vector3(0.28f, 0.48f, 0), _model);
        // Туловище
        Palette.Capsule(0.58f, 1.35f, skin, new Vector3(0, 1.25f, 0), _model);
        Palette.Sphere(0.5f, Palette.Hex("#4c6442"), new Vector3(0, 1.05f, -0.12f), false, _model);
        // Голова
        Palette.Sphere(0.34f, skin, new Vector3(0, 2.05f, -0.05f), false, _model);
        // Глаза
        Palette.Sphere(0.055f, Palette.Hex("#ffcf4a"), new Vector3(-0.13f, 2.11f, -0.35f), true, _model);
        Palette.Sphere(0.055f, Palette.Hex("#ffcf4a"), new Vector3(0.13f, 2.11f, -0.35f), true, _model);
        // Клыки
        Palette.Cylinder(0f, 0.045f, 0.16f, Palette.Hex("#e8dcc0"), new Vector3(-0.11f, 1.96f, -0.35f), 6, false, _model);
        Palette.Cylinder(0f, 0.045f, 0.16f, Palette.Hex("#e8dcc0"), new Vector3(0.11f, 1.96f, -0.35f), 6, false, _model);

        // Рука с дубиной
        _armPivot = new Node3D { Position = new Vector3(0.72f, 1.55f, -0.05f) };
        _model.AddChild(_armPivot);
        Palette.Capsule(0.17f, 0.75f, skinDark, new Vector3(0, -0.2f, 0), _armPivot);
        _club = Palette.Box(new Vector3(0.28f, 0.28f, 1.45f), Palette.Hex("#7c5a3c"), new Vector3(0, -0.35f, -0.72f), false, _armPivot);
        Palette.Sphere(0.22f, Palette.Hex("#6d4e34"), new Vector3(0, -0.35f, -1.42f), false, _armPivot);
        Palette.Box(new Vector3(0.36f, 0.1f, 0.3f), Palette.Hex("#9b7550"), new Vector3(0, -0.35f, -1.1f), false, _armPivot);
        // Вторая рука
        Palette.Capsule(0.16f, 0.7f, skinDark, new Vector3(-0.62f, 1.35f, -0.05f), _model);
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mm && Input.MouseMode == Input.MouseModeEnum.Captured && _state != PlayerState.Dead)
        {
            _mouseFrame += mm.Relative;
            _flickBuffer += mm.Relative;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        if (_game == null || !_game.IsForestPlaying) return;
        if (_game.IsMapOpen)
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
        if (_slowTimer > 0f) speedMult *= 0.75f;
        ApplyGravityAndMove(dt, speedMult);

        if (_state == PlayerState.Idle && Velocity.LengthSquared() > 0.2f)
        {
            _bodyYaw = SmoothAngle(_bodyYaw, Mathf.Atan2(-Velocity.X, -Velocity.Z), 12f * dt);
        }

        UpdateCamera();
        UpdateModelPose();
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
        float speed = (float)Derived.MoveSpeed * speedMult;
        velocity.X = moveDir.X * speed;
        velocity.Z = moveDir.Z * speed;
        Velocity = velocity;
        MoveAndSlide();

        ClampToZone();
    }

    private void ClampToZone()
    {
        Vector3 p = GlobalPosition;
        var (cx, cz) = ForestLayout.ClampPlayable(p.X, p.Z, 0.6f);
        if (cx != p.X || cz != p.Z)
        {
            p.X = cx;
            p.Z = cz;
            GlobalPosition = p;
        }
    }

    private void StartAttack()
    {
        if (Stamina < Balance.AttackStaminaCost)
        {
            _game.Hud.PushMessage("Не хватает выносливости", Palette.Hex("#ffcf4a"), 0.8f);
            return;
        }
        SpendStamina((float)Balance.AttackStaminaCost);
        double asm = Math.Max(0.3, Derived.AttackSpeedMult);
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
        double dmg = Derived.MeleeDamage;
        double ratio = MaxHealth > 0 ? Health / MaxHealth : 1.0;
        if (ratio < Balance.LowHpThreshold) dmg *= 1.0 + Derived.Mods.LowHpDamageBonus;
        if (ratio < Balance.IntersectionLowHpThreshold) dmg *= 1.0 + Derived.Mods.IntersectionLowHpDamageBonus;
        if (_postDodgeTimer > 0f) dmg *= 1.0 + Derived.Mods.PostDodgeDamageBonus;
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
        double damage = ComputeMeleeDamage();
        double staggerMult = Derived.Mods.StaggerPowerMult;
        double guardBreakMult = 1.0 + Derived.Mods.GuardBreakBonus;
        bool any = false;
        foreach (Enemy e in _game.Enemies)
        {
            if (e == null || !e.IsAlive) continue;
            if (Mathf.Abs(e.GlobalPosition.Y - GlobalPosition.Y) > 1.8f) continue;
            Vector3 to = e.GlobalPosition - GlobalPosition;
            to.Y = 0;
            float dist = to.Length();
            if (dist > Balance.PlayerMeleeRange + 0.45f) continue;
            if (dist > 1.3f)
            {
                float angle = Mathf.RadToDeg(Mathf.Acos(Mathf.Clamp(forward.Dot(to.Normalized()), -1f, 1f)));
                if (angle > Balance.PlayerMeleeHalfAngleDeg) continue;
            }
            MeleeResolution res = e.ReceiveMeleeAttack(_attackDir, damage, staggerMult, guardBreakMult);
            any = true;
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
        if (any && _leapTimer <= 0f)
        {
            FxRing.Spawn(_game.WorldRoot, GlobalPosition + forward * 1.4f + new Vector3(0, 0.02f, 0), 0.9f, new Color(1, 1, 1, 0.35f), 0.18f);
        }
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

        SpendStamina((float)Balance.DodgeStaminaCost);
        _dodgeCooldown = (float)(Balance.DodgeCooldown * Derived.Mods.DodgeCooldownMult);
        _dodgeDir = dir;
        _dodgeTimer = 0f;
        _invulnTimer = (float)Balance.DodgeIFrames;
        _blockTime = 0f;
        _state = PlayerState.Dodge;
    }

    private void TickDodge(float dt)
    {
        _dodgeTimer += dt;
        float remaining = (float)Balance.DodgeDuration - _dodgeTimer;
        Vector3 v = _dodgeDir * (float)Balance.DodgeSpeed;
        Velocity = v;
        MoveAndSlide();
        ClampToZone();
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
        StartCooldown(id, (float)def.Cooldown);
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
                _game.SpawnSpiritWolf(this);
                _game.Hud.PushMessage("Дух-хранитель призван!", Palette.Hex("#8fe0c8"), 1.0f);
                break;
        }
        return true;
    }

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
        double healing;
        bool execute = target.IsStaggered || target.Health / target.Def.MaxHealth < 0.30;
        if (execute)
        {
            target.ReceiveUnblockableDamage(9999, 0, false, null);
            healing = 30;
            _game.Hud.PushMessage("ПОЖИРАНИЕ!", Palette.Hex("#e05a4f"), 1.2f);
        }
        else
        {
            target.ReceiveUnblockableDamage(35, 0.4f, false, null);
            healing = 10;
            _game.Hud.PushMessage("Укус!", Palette.Hex("#e05a4f"), 0.9f);
        }
        Heal(healing);
        FxRing.Spawn(_game.WorldRoot, target.GlobalPosition, 1.8f, Palette.Hex("#e05a4f"), 0.35f);
    }

    private void CastShockwave()
    {
        Vector3 forward = AimDirectionFlat();
        Vector3 center = GlobalPosition + forward * 2.0f;
        double dmg = 1.5 * ComputeMeleeDamage();
        FxRing.Spawn(_game.WorldRoot, center, 4.5f, Palette.Hex("#ffb347"), 0.45f);
        foreach (Enemy e in _game.Enemies)
        {
            if (e == null || !e.IsAlive) continue;
            if (Mathf.Abs(e.GlobalPosition.Y - GlobalPosition.Y) > 2.4f) continue;
            Vector3 d = e.GlobalPosition - center;
            d.Y = 0;
            if (d.Length() <= 4.5f + 0.3f)
            {
                e.ReceiveUnblockableDamage(dmg, (float)(1.5 * Derived.Mods.StaggerPowerMult), false, null);
                if (Derived.Mods.UnlockSpellMark) e.ApplyMark((float)Balance.MarkDuration);
            }
        }
        _game.Hud.PushMessage("Удар с шоквейвом!", Palette.Hex("#ffb347"), 1.0f);
    }

    private void CastFeralLeap()
    {
        Vector3 forward = AimDirectionFlat();
        Vector3 target = GlobalPosition + forward * 8f;
        if (LockTarget != null && LockTarget.IsAlive)
        {
            Vector3 d = LockTarget.GlobalPosition - GlobalPosition;
            float dy = d.Y;
            d.Y = 0;
            float dist = d.Length();
            if (dist > 0.1f) target = GlobalPosition + d / dist * Mathf.Min(8f, dist);
            target.Y = GlobalPosition.Y + dy;
        }
        ClampPointToZone(ref target);
        _leapStart = GlobalPosition;
        _leapTarget = target;
        _leapTimer = 0f;
        _state = PlayerState.Leap;
        _invulnTimer = 0.2f;
        _game.Hud.PushMessage("Звериный прыжок!", Palette.Hex("#7fb844"), 1.0f);
    }

    private static void ClampPointToZone(ref Vector3 p)
    {
        var (cx, cz) = ForestLayout.ClampPlayable(p.X, p.Z, 1.2f);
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
            double dmg = 1.2 * ComputeMeleeDamage();
            FxRing.Spawn(_game.WorldRoot, _leapTarget, 3.0f, Palette.Hex("#7fb844"), 0.4f);
            foreach (Enemy e in _game.Enemies)
            {
                if (e == null || !e.IsAlive) continue;
                if (Mathf.Abs(e.GlobalPosition.Y - _leapTarget.Y) > 2.4f) continue;
                Vector3 d = e.GlobalPosition - _leapTarget;
                d.Y = 0;
                if (d.Length() <= 3.0f + 0.3f)
                {
                    e.ReceiveUnblockableDamage(dmg, (float)(1.2 * Derived.Mods.StaggerPowerMult), false, null);
                    if (Derived.Mods.UnlockSpellMark) e.ApplyMark((float)Balance.MarkDuration);
                }
            }
        }
    }

    private void TickFlurry(float dt)
    {
        _flurryTimer += dt;
        _flurryTickTimer += dt;
        while (_flurryTickTimer >= 0.2f && _flurryTimer <= 1.2f + 0.001f)
        {
            _flurryTickTimer -= 0.2f;
            double dmg = 0.45 * ComputeMeleeDamage();
            foreach (Enemy e in _game.Enemies)
            {
                if (e == null || !e.IsAlive) continue;
                if (Mathf.Abs(e.GlobalPosition.Y - GlobalPosition.Y) > 2.4f) continue;
                Vector3 d = e.GlobalPosition - GlobalPosition;
                d.Y = 0;
                if (d.Length() <= 3.0f + 0.3f)
                {
                    e.ReceiveUnblockableDamage(dmg, 0.12f, false, null);
                    if (Derived.Mods.UnlockSpellMark) e.ApplyMark((float)Balance.MarkDuration);
                }
            }
            FxRing.Spawn(_game.WorldRoot, GlobalPosition, 3.0f, new Color(1f, 1f, 1f, 0.25f), 0.16f);
        }
        if (_flurryTimer >= 1.2f)
        {
            _state = PlayerState.Idle;
        }
    }

    private void CastFireRune()
    {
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
        double dmg = ComputeSpellDamage(45);
        var spec = ProjectileSpec.Player("fire_rune", origin, (target - origin), dmg, AttackDirection.Thrust);
        spec.HasTargetPoint = true;
        spec.TargetPoint = target + new Vector3(0, 0.15f, 0);
        spec.TravelTime = 0.5f;
        spec.ExplosionRadius = 4.5f;
        _game.SpawnProjectile(spec);
        _game.Hud.PushMessage("Огненная руна!", Palette.Hex("#ff7a2f"), 1.0f);
    }

    // ===== Получение урона =====

    public MeleeResolution ReceiveMeleeAttack(AttackDirection dir, double rawDamage, Enemy attacker)
    {
        var miss = new MeleeResolution { Outcome = MeleeOutcome.Hit, Damage = 0 };
        if (_state == PlayerState.Dead) return miss;
        if (GameRoot.ScreenshotInvulnerable) return miss;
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
                _game.Hud.PushMessage("Блок", Palette.Hex("#b9c4cf"), 0.5f);
                break;
            case MeleeOutcome.Parried:
                Stamina = Math.Min(MaxStamina, Stamina + res.DefenderStaminaDelta);
                if (Derived.Mods.ParryDodgeCdRefund > 0)
                {
                    _dodgeCooldown = Math.Max(0f, _dodgeCooldown - (float)(Balance.DodgeCooldown * Derived.Mods.DodgeCooldownMult * Derived.Mods.ParryDodgeCdRefund));
                }
                FxRing.Spawn(_game.WorldRoot, GlobalPosition, 1.6f, Palette.Hex("#6fe3d0"), 0.3f);
                _game.Hud.PushMessage("ПАРИРОВАНО!", Palette.Hex("#6fe3d0"), 1.0f);
                break;
            case MeleeOutcome.GuardBroken:
                ApplyDamage(res.Damage);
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
            _game.Hud.PushMessage(kind == "net" ? "Сеть отражена!" : "Стрела отражена!", Palette.Hex("#6fe3d0"), 0.9f);
            FxRing.Spawn(_game.WorldRoot, GlobalPosition, 1.4f, Palette.Hex("#6fe3d0"), 0.25f);
            return ProjectileHitResult.Blocked;
        }

        ApplyDamage(res.Damage);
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
        }
        return ProjectileHitResult.Hit;
    }

    public void ApplyDamage(double amount)
    {
        if (amount <= 0) return;
        double dmg = amount * Derived.Mods.DamageTakenMult;
        Health = Math.Max(0, Health - dmg);
        if (Health <= 0 && _state != PlayerState.Dead)
        {
            _state = PlayerState.Dead;
            Velocity = Vector3.Zero;
            LockTarget = null;
            _game.Hud.PushMessage("Тролль пал...", Palette.Hex("#ff5b4a"), 2.0f);
            _game.OnPlayerDied();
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
        if (_model == null) return;
        Rotation = new Vector3(0f, _bodyYaw, 0f);

        // Наклон в рывке
        _model.Rotation = new Vector3(_state == PlayerState.Dodge ? -0.5f : 0f, 0f, 0f);
        if (_state == PlayerState.Dead)
        {
            _model.Rotation = new Vector3(0f, 0f, 1.35f);
            _armPivot.Rotation = new Vector3(-0.3f, 0f, -0.5f);
            return;
        }

        if (_state == PlayerState.Attack)
        {
            float total = _attackWindup + _attackActive + _attackRecovery;
            float t = Mathf.Clamp(_attackTimer / total, 0f, 1f);
            float hitPoint = _attackWindup / total;
            Vector3 raised = _attackVisualDir switch
            {
                AttackDirection.Left => new Vector3(-0.9f, -1.5f, 0.5f),
                AttackDirection.Right => new Vector3(-0.9f, 1.5f, -0.5f),
                AttackDirection.Overhead => new Vector3(1.1f, 0f, 0f),
                _ => new Vector3(0.25f, 0f, 0f),
            };
            Vector3 struck = _attackVisualDir switch
            {
                AttackDirection.Left => new Vector3(-1.25f, 1.35f, -0.35f),
                AttackDirection.Right => new Vector3(-1.25f, -1.35f, 0.35f),
                AttackDirection.Overhead => new Vector3(-1.15f, 0f, 0f),
                _ => new Vector3(-1.55f, 0f, 0f),
            };
            Vector3 idle = new(-0.35f, 0.25f, -0.55f);
            if (t < hitPoint)
            {
                float k = Mathf.SmoothStep(0f, 1f, t / Mathf.Max(0.001f, hitPoint));
                _armPivot.Rotation = idle.Lerp(raised, k);
            }
            else
            {
                float k = Mathf.Clamp((t - hitPoint) / Mathf.Max(0.001f, 1f - hitPoint), 0f, 1f);
                float swing = Mathf.Clamp(k * 2.2f, 0f, 1f);
                float back = Mathf.Clamp((k - 0.55f) / 0.45f, 0f, 1f);
                _armPivot.Rotation = raised.Lerp(struck, Mathf.SmoothStep(0f, 1f, swing)).Lerp(idle, back);
            }
            return;
        }

        if (_state == PlayerState.Block)
        {
            _armPivot.Rotation = _blockDir switch
            {
                AttackDirection.Left => new Vector3(-1.05f, -0.35f, -0.45f),
                AttackDirection.Right => new Vector3(-1.05f, 0.35f, 0.45f),
                AttackDirection.Overhead => new Vector3(-0.35f, 0.1f, 1.15f),
                _ => new Vector3(-1.35f, 0.05f, 0.1f),
            };
            return;
        }

        if (_state == PlayerState.Flurry)
        {
            float spin = _flurryTimer * 22f;
            _armPivot.Rotation = new Vector3(-1.1f, spin % (Mathf.Pi * 2f), 0f);
            _bodyYaw += 0.18f;
            return;
        }

        if (_state == PlayerState.Leap)
        {
            _armPivot.Rotation = new Vector3(0.8f, 0f, 0f);
            return;
        }

        float idleSway = Mathf.Sin(Time.GetTicksMsec() * 0.002f) * 0.04f;
        _armPivot.Rotation = new Vector3(-0.35f + idleSway, 0.25f, -0.55f);
    }
}
