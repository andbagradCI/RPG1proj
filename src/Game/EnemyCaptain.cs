using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>
/// Часть Enemy, отвечающая за капитанов Nemesis: 3–4 уникальные тактики на архетип, смена тактики на низком HP,
/// адаптации, память о способностях тролля, отступление с возможностью добить.
/// </summary>
public partial class Enemy
{
    private const int TacticMelee = 0;
    private const int TacticBash = 1;
    private const int TacticKnightCombo = 2;
    private const int TacticDuelistThrust = 3;
    private const int TacticLunge = 4;
    private const int TacticRangerShot = 5;
    private const int TacticVolley = 6;
    private const int TacticNet = 7;
    private const int TacticRangerJump = 8;
    private const int TacticMageBolt = 9;
    private const int TacticRuneCircle = 10;
    private const int TacticBlink = 11;
    private const int TacticMageShield = 12;
    private const int TacticSmite = 13;
    private const int TacticHeal = 14;
    private const int TacticBless = 15;
    private const int TacticExorcism = 16;
    private const int TacticWarlordBase = 32; // 32..37 — особые способности полководца

    private sealed class DelayedAoe
    {
        public Vector3 Pos;
        public float Radius;
        public float Timer;
        public double Damage;
        public Color Color;
        public string Label = "";
        public bool HitsPlayer = true;
        public int Faction;
        public float Root;
        public float Slow;
        public float SlowMult = 0.55f;
    }

    private CaptainState _captain;
    private double _captainMaxHealth;
    private float _captainFightTime;
    private float _lastHitTime = -10f;
    private readonly Dictionary<string, double> _fightDamage = new();
    private bool _retreating;
    private Vector3 _retreatTarget;
    private float _retreatTimer;
    private float _retreatDuration = 10f;
    private bool _captainFightOver;
    private string _captainDeathCause = "убит";
    private string _captainDeathAbility = "";
    private Enemy _leader;
    private float _hasteTimer;
    private float _damageBuffTimer;
    private bool _lastStandUsed;
    private bool _lowHpShifted;
    private string _captainActionRu = "";

    private int _pendingTactic;
    private int _comboLeft;
    private float _tacticCd1;
    private float _tacticCd2;
    private float _tacticCd3;
    private float _runeCd;
    private float _shieldHp;
    private float _shieldTimer;
    private float _shieldMsgCd;
    private Enemy _foeTarget;
    private readonly List<DelayedAoe> _aoes = new();
    // Особые способности полководца (5–6 на регион): перезарядки, очередь и счётчики.
    private float[] _warlordCds = Array.Empty<float>();
    private float _warlordGlobalCd;
    private int _warlordNextPick;
    private int _warlordSummons;
    private float _warlordUnyielding;

    public void SetupCaptain(GameRoot game, CaptainState state, string campId, Vector3 home, int seed)
    {
        CaptainArchetypeDef arch = NemesisDefs.Captain(state.Archetype);
        EnemyArchetypeDef def = EnemyArchetypes.CaptainDef(state.Archetype);
        Setup(game, def, campId ?? "", home, seed);
        _captain = state;
        float depthMult = RegionLayouts.Current.EnemyDepthMultAt(home.Y);
        RegionHealthMult = RegionLayouts.Current.EnemyHealthMult * depthMult * (state.IsWarlord ? 2.2 : 1.0);
        RegionDamageMult = RegionLayouts.Current.EnemyDamageMult * depthMult * (state.IsWarlord ? 1.35 : 1.0);
        _captainMaxHealth = Math.Round(arch.BaseHealth * CaptainRules.HealthMult(state) * RegionHealthMult);
        if (state.IsWarlord) _captainMaxHealth = Math.Round(_captainMaxHealth * 1.25);
        Health = _captainMaxHealth;
        Stamina = 100;
        _tacticCd1 = 1.2f + _rng.Randf() * 0.8f;
        _tacticCd2 = 2.2f + _rng.Randf() * 1.4f;
        _tacticCd3 = 3.0f + _rng.Randf() * 1.6f;
        _runeCd = 2.5f + _rng.Randf() * 1.5f;
        _attackCd = 0.9f + _rng.Randf() * 0.6f;
        _blockCycleTimer = _rng.Randf() * 0.6f;
        ResetWarlordCombat();
        Position = home;
    }

    /// <summary>Сброс боевого состояния особых способностей полководца (старт/возврат из штурма).</summary>
    private void ResetWarlordCombat()
    {
        WarlordDef def = _captain != null && _captain.IsWarlord ? WarlordDefs.ForRegion(_captain.CampId.Length > 0 ? RegionOfCitadel(_captain.CampId) : "forest") : null;
        if (def != null && def.Abilities.Length > 0)
        {
            _warlordCds = new float[def.Abilities.Length];
            for (int i = 0; i < _warlordCds.Length; i++) _warlordCds[i] = 1.6f + i * 0.75f;
        }
        else
        {
            _warlordCds = Array.Empty<float>();
        }
        _warlordGlobalCd = 1.8f;
        _warlordNextPick = 0;
        _warlordSummons = 0;
        _warlordUnyielding = 0f;
    }

    private static string RegionOfCitadel(string campId)
    {
        foreach (RegionLayoutBase layout in RegionLayouts.All)
        {
            if (layout.Citadel != null && layout.Citadel.Id == campId) return layout.RegionId;
        }
        return "forest";
    }

    private WarlordDef WarlordDef => _captain != null && _captain.IsWarlord ? WarlordDefs.ForRegion(RegionOfCitadel(_captain.CampId)) : null;

    /// <summary>Сделать этого врага телохранителем капитана (для свиты и подкреплений).</summary>
    public void SetLeader(Enemy leader)
    {
        _leader = leader;
    }

    /// <summary>Капитан заметил тролля: агрессия + тревога для свиты и гарнизона.</summary>
    public void AlertCaptain()
    {
        if (_captain == null || _state == EnemyState.Dead || _captainFightOver) return;
        _aggro = true;
        _playerHostileTimer = 8f;
        if (Dormant)
        {
            Dormant = false;
            if (EventId >= 0 && _game != null) _game.ActivateEventBattle(EventId);
        }
        if (!_retreating) _state = EnemyState.Chase;
        AlertGroup();
    }

    /// <summary>Поднять тревогу (капитан заметил тролля — гарнизон и свита сбегаются).</summary>
    public void Alert()
    {
        if (_state == EnemyState.Dead || _captain != null) return;
        if (_leader != null && !_leader.IsAlive) return;
        _aggro = true;
        _playerHostileTimer = 8f;
        if (Dormant)
        {
            Dormant = false;
            if (EventId >= 0 && _game != null) _game.ActivateEventBattle(EventId);
        }
        if (_state == EnemyState.Idle) _state = EnemyState.Chase;
    }

    public List<string> TopDamageSources()
    {
        return _fightDamage.OrderByDescending(kv => kv.Value).Where(kv => kv.Value > 0).Select(kv => kv.Key).ToList();
    }

    private void RecordCaptainDamage(string source, double dmg)
    {
        if (string.IsNullOrEmpty(source)) source = "unblockable";
        if (dmg <= 0) return;
        _fightDamage[source] = (_fightDamage.TryGetValue(source, out double v) ? v : 0) + dmg;
    }

    // ===== Модель капитана =====

    private void BuildCaptainModel()
    {
        CaptainModels.Parts parts = CaptainModels.Build(_model, _captain);
        _rig = parts.Rig;
        _weaponPivot = parts.WeaponPivot;
        _shieldMesh = parts.ShieldMesh;
    }

    // ===== Основной тик капитана =====

    private void TickCaptain(float dt)
    {
        if (_captain == null || _captainFightOver) return;
        _captainFightTime += dt;
        PlayerController player = _game.Player;
        if (player == null) return;

        TickDelayedAoes(dt, player);
        if (_shieldTimer > 0f)
        {
            _shieldTimer -= dt;
            if (_shieldTimer <= 0f) _shieldHp = 0f;
        }
        if (_shieldMsgCd > 0f) _shieldMsgCd -= dt;
        if (_runeCd > 0f) _runeCd -= dt;
        _tacticCd1 = Mathf.Max(0f, _tacticCd1 - dt);
        _tacticCd2 = Mathf.Max(0f, _tacticCd2 - dt);
        _tacticCd3 = Mathf.Max(0f, _tacticCd3 - dt);
        if (_warlordCds.Length > 0)
        {
            for (int i = 0; i < _warlordCds.Length; i++) _warlordCds[i] = Mathf.Max(0f, _warlordCds[i] - dt);
        }
        _warlordGlobalCd = Mathf.Max(0f, _warlordGlobalCd - dt);
        _warlordUnyielding = Mathf.Max(0f, _warlordUnyielding - dt);
        if (CaptainRules.HasRegen(_captain) && _captainFightTime - _lastHitTime > 3f)
        {
            Health = Math.Min(_captainMaxHealth, Health + 2.0 * dt);
        }

        if (!_lowHpShifted && !_retreating && Health / _captainMaxHealth < 0.40)
        {
            _lowHpShifted = true;
            OnLowHpShift();
        }

        if (_retreating)
        {
            TickRetreat(player, dt);
            return;
        }
        if (player.State == PlayerState.Dead)
        {
            _state = EnemyState.Idle;
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }

        // Активная битва события: пока игрок не втянут, капитан дерётся с противоположной стороной.
        if (TryTickCaptainFoeBattle(player, dt)) return;

        Vector3 toPlayer = player.GlobalPosition - GlobalPosition;
        toPlayer.Y = 0;
        float dist = toPlayer.Length();
        Vector3 dirToPlayer = dist > 0.001f ? toPlayer / dist : Vector3.Zero;

        if (!_aggro)
        {
            if (dist <= (float)Def.AggroRange * RegionLayouts.Current.EnemyAggroMult + 2f)
            {
                _aggro = true;
                _state = EnemyState.Chase;
                AlertGroup();
            }
            else
            {
                GravityAndSlide(Vector3.Zero, dt, true);
                return;
            }
        }
        if (dist > (float)Def.DisengageRange)
        {
            _aggro = false;
            _state = EnemyState.Idle;
            return;
        }

        TickCaptainEngage(new CombatTarget { Player = player }, false, dt);
    }

    private void TickCaptainEngage(CombatTarget t, bool foeMode, float dt)
    {
        if (!t.Valid)
        {
            _state = EnemyState.Chase;
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        SetTargetContext(t);
        GetTargetMetrics(t, out float dist, out Vector3 dir, out float dy, out bool sameLevel);

        if (_state == EnemyState.Stagger)
        {
            _staggerTimer -= dt;
            if (_staggerTimer <= 0f) _state = EnemyState.Chase;
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_state == EnemyState.Windup)
        {
            TickCaptainWindup(t, dist, dir, dt);
            return;
        }
        if (_state == EnemyState.Recover)
        {
            FaceDirection(dir, dt, 4f);
            _recoverTimer -= dt;
            GravityAndSlide(Vector3.Zero, dt, true);
            if (_recoverTimer <= 0f)
            {
                _state = EnemyState.Chase;
                if (_recoverWasAttack)
                {
                    ArmSpacingAfterAttack(_recoverMissed, _recoverWasRanged);
                    _recoverWasAttack = false;
                    _recoverMissed = false;
                    _recoverWasRanged = false;
                }
            }
            return;
        }
        if (_state == EnemyState.Blocking)
        {
            TickBlockCore(t, dt);
            return;
        }

        FaceDirection(dir, dt, 7f);
        _state = EnemyState.Chase;
        _captainActionRu = "";
        bool lowHp = _captainMaxHealth > 0 && Health / _captainMaxHealth < 0.40;
        float speed = (float)Def.MoveSpeed * (_hasteTimer > 0f ? 1.25f : 1f) * (_slowTimer > 0f ? _slowMult : 1f);
        if (lowHp && (_captain.Archetype == CaptainArchetype.Duelist || _captain.Archetype == CaptainArchetype.Ranger)) speed *= 1.18f;
        bool enraged = foeMode && PressureAggro;
        if (enraged) speed *= 1.12f;
        float cdScale = (_hasteTimer > 0f ? 0.85f : 1f)
                        * (lowHp && _captain.Archetype != CaptainArchetype.Knight ? 0.82f : 1f)
                        * (enraged ? 0.70f : 1f);

        if (_evadeTimer > 0f)
        {
            TickEvadeMove(t, foeMode, speed, dt);
            return;
        }
        if (TryReactiveDefense(t, foeMode, dt, dist, dir, allowEvade: !enraged))
        {
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_evadeTimer > 0f)
        {
            TickEvadeMove(t, foeMode, speed, dt);
            return;
        }
        if (_captain.IsWarlord && TryBeginWarlordAbility(t, dist, dir, dy, sameLevel, lowHp))
        {
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_spacingTimer > 0f && !enraged)
        {
            _spacingTimer -= dt;
            Vector3 mv = (-dir * _spacingBack + FlatPerp(dir) * _strafeDir * _spacingSide);
            if (mv.LengthSquared() < 0.0001f) mv = -dir;
            mv = mv.Normalized() * speed * 0.9f;
            if (!foeMode) mv = ClampMoveToHome(mv, AssaultLeash(27f));
            if (sameLevel && InFort(GlobalPosition) && GlobalPosition.Y > UpperDeckY && _camp != null) mv = RestrictUpperDeckMove(mv);
            mv = AddSeparation(mv);
            GravityAndSlide(mv, dt, true);
            return;
        }

        switch (_captain.Archetype)
        {
            case CaptainArchetype.Knight: NeutralKnight(t, dist, dir, dy, sameLevel, speed, lowHp, cdScale, foeMode, enraged, dt); break;
            case CaptainArchetype.Duelist: NeutralDuelist(t, dist, dir, dy, sameLevel, speed, lowHp, cdScale, foeMode, enraged, dt); break;
            case CaptainArchetype.Ranger: NeutralRanger(t, dist, dir, dy, sameLevel, speed, lowHp, cdScale, foeMode, enraged, dt); break;
            case CaptainArchetype.Mage: NeutralMage(t, dist, dir, dy, sameLevel, speed, lowHp, cdScale, foeMode, enraged, dt); break;
            case CaptainArchetype.Priest: NeutralPriest(t, dist, dir, dy, sameLevel, speed, lowHp, cdScale, foeMode, enraged, dt); break;
        }
    }

    private bool TryEnterBlock(CombatTarget t, float dist, float chance, bool enraged, float dt)
    {
        if (!t.Valid || dist > 4.2f || enraged) return false;
        _blockCycleTimer -= dt;
        if (_blockCycleTimer > 0f) return false;
        _blockCycleTimer = 1.2f + _rng.Randf() * 0.5f;
        if (_attackCd <= 0.15f || Stamina <= 12) return false;
        if (_rng.Randf() >= chance) return false;
        _state = EnemyState.Blocking;
        _blockTimer = 0.75f + _rng.Randf() * 0.35f;
        _blockSwitchTimer = 0.4f + _rng.Randf() * 0.25f;
        _blockDir = PickDirection();
        _blockFromReaction = false;
        _blockTargetIsPlayer = t.IsPlayer;
        return true;
    }

    private void NeutralKnight(CombatTarget t, float dist, Vector3 dir, float dy, bool sameLevel, float speed, bool lowHp, float cdScale, bool foeMode, bool enraged, float dt)
    {
        float blockChance = 0.55f + (float)CaptainRules.BlockChanceBonus(_captain) + (lowHp ? 0.35f : 0f);
        if (TryEnterBlock(t, dist, blockChance, enraged, dt))
        {
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        bool canReach = sameLevel && Mathf.Abs(dy) < 1.9f;
        if (_tacticCd1 <= 0f && canReach && dist <= 3.4f)
        {
            _tacticCd1 = (lowHp ? 4.2f : 6.4f) * cdScale;
            BeginCaptainAction(TacticBash, AttackDirection.Overhead, 0.55f, false, false, "Таран щитом");
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_tacticCd2 <= 0f && canReach && dist <= 3.0f)
        {
            _tacticCd2 = (lowHp ? 4.6f : 7.2f) * cdScale;
            _comboLeft = lowHp || enraged ? 2 : 1;
            BeginCaptainAction(TacticKnightCombo, AttackDirection.Left, 0.62f, false, false, "Серия ударов");
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_attackCd <= 0f && canReach && dist <= (float)Def.AttackRange * 0.95f)
        {
            _attackCd = (float)Def.AttackCooldown * cdScale;
            BeginCaptainAction(TacticMelee, PickDirection(), (float)Def.Windup, false, false, "Замах");
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        Vector3 move = MoveMeleeToward(t, dist, dir, sameLevel, (float)Def.AttackRange * 0.82f, speed, dt, foeMode, enraged, true, 0.45f, 1.2f);
        if (!foeMode) move = ClampMoveToHome(move, AssaultLeash(27f));
        move = AddSeparation(move);
        GravityAndSlide(move, dt, move.LengthSquared() > 0.01f);
    }

    private void NeutralDuelist(CombatTarget t, float dist, Vector3 dir, float dy, bool sameLevel, float speed, bool lowHp, float cdScale, bool foeMode, bool enraged, float dt)
    {
        bool canReach = sameLevel && Mathf.Abs(dy) < 1.9f;
        if (_tacticCd3 <= 0f && canReach && dist <= 3.9f && t.IsAttackingMelee)
        {
            _tacticCd3 = (lowHp ? 2.2f : 3.4f) * cdScale;
            _comboLeft = lowHp || enraged ? 2 : 0;
            BeginCaptainAction(TacticDuelistThrust, AttackDirection.Thrust, 0.26f, false, false, "Контратака");
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_tacticCd2 <= 0f && sameLevel && dist > 3.2f && dist <= 6.2f)
        {
            _tacticCd2 = (lowHp ? 4.0f : 6.0f) * cdScale;
            BeginCaptainAction(TacticLunge, AttackDirection.Thrust, 0.42f, false, false, "Выпад");
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_tacticCd1 <= 0f && canReach && dist <= 3.5f)
        {
            _tacticCd1 = (lowHp ? 2.8f : 4.4f) * cdScale;
            _comboLeft = lowHp ? 2 : 1;
            BeginCaptainAction(TacticDuelistThrust, AttackDirection.Thrust, 0.38f, false, false, "Двойной укол");
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_attackCd <= 0f && canReach && dist <= (float)Def.AttackRange * 0.95f)
        {
            _attackCd = (float)Def.AttackCooldown * cdScale;
            BeginCaptainAction(TacticMelee, AttackDirection.Thrust, (float)Def.Windup, false, false, "Укол");
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        Vector3 move = MoveMeleeToward(t, dist, dir, sameLevel, 2.5f, speed, dt, foeMode, enraged, true, 0.85f, 1.9f);
        if (!foeMode) move = ClampMoveToHome(move, AssaultLeash(27f));
        move = AddSeparation(move);
        GravityAndSlide(move, dt, move.LengthSquared() > 0.01f);
    }

    private void NeutralRanger(CombatTarget t, float dist, Vector3 dir, float dy, bool sameLevel, float speed, bool lowHp, float cdScale, bool foeMode, bool enraged, float dt)
    {
        bool rangedOk = sameLevel || Mathf.Abs(dy) < 4.5f;
        if (!enraged && sameLevel && _tacticCd3 <= 0f && dist < 4.8f)
        {
            _tacticCd3 = (lowHp ? 3.8f : 5.2f) * cdScale;
            BeginCaptainAction(TacticRangerJump, PickDirection(), 0.24f, false, false, "Отскок");
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_tacticCd2 <= 0f && rangedOk && dist >= 4f && dist <= 11f)
        {
            _tacticCd2 = (lowHp ? 6.0f : 8.6f) * cdScale;
            BeginCaptainAction(TacticNet, AttackDirection.Thrust, 0.6f, false, true, "Сеть-ловушка");
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_tacticCd1 <= 0f && rangedOk && dist >= 3.5f && dist <= 17f)
        {
            _tacticCd1 = (lowHp ? 4.0f : 6.0f) * cdScale;
            BeginCaptainAction(TacticVolley, AttackDirection.Thrust, 0.7f, true, false, "Тройной залп");
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_attackCd <= 0f && rangedOk && dist <= (float)Def.AttackRange && dist >= 2.5f)
        {
            _attackCd = (float)Def.AttackCooldown * cdScale;
            BeginCaptainAction(TacticRangerShot, AttackDirection.Thrust, (float)Def.Windup, true, false, "Выстрел");
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        Vector3 move = ComputeRangedMove(t, foeMode, 8f, 13f, 4.5f, speed, dt, enraged, sameLevel, dir, dist);
        if (!foeMode) move = ClampMoveToHome(move, AssaultLeash(27f));
        move = AddSeparation(move);
        GravityAndSlide(move, dt, move.LengthSquared() > 0.01f);
    }

    private void NeutralMage(CombatTarget t, float dist, Vector3 dir, float dy, bool sameLevel, float speed, bool lowHp, float cdScale, bool foeMode, bool enraged, float dt)
    {
        bool rangedOk = sameLevel || Mathf.Abs(dy) < 4.5f;
        if (!enraged && sameLevel && dist < 4.8f && _tacticCd3 <= 0f)
        {
            _tacticCd3 = 6.2f * cdScale;
            BeginCaptainAction(TacticBlink, AttackDirection.Thrust, 0.2f, false, false, "Прыжок сквозь пространство");
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_tacticCd2 <= 0f && Health < _captainMaxHealth * 0.75 && _shieldHp <= 0f)
        {
            _tacticCd2 = (lowHp ? 9f : 12f) * cdScale;
            BeginCaptainAction(TacticMageShield, AttackDirection.Thrust, 0.35f, false, false, "Зеркальный щит");
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_runeCd <= 0f && rangedOk && dist >= 2.5f && dist <= 12f)
        {
            _runeCd = (lowHp ? 6.5f : 9.0f) * cdScale;
            BeginCaptainAction(TacticRuneCircle, AttackDirection.Thrust, 0.9f, false, false, "Рунный круг");
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_tacticCd1 <= 0f && rangedOk && dist <= 15f && dist >= 2.5f)
        {
            _tacticCd1 = (lowHp ? 4.2f : 5.6f) * cdScale;
            BeginCaptainAction(TacticMageBolt, AttackDirection.Thrust, 0.8f, true, false, "Тяжёлый снаряд");
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_attackCd <= 0f && rangedOk && dist <= 14f && dist >= 2.5f)
        {
            _attackCd = 2.2f * cdScale;
            BeginCaptainAction(TacticMageBolt, AttackDirection.Thrust, (float)Def.Windup, true, false, "Тяжёлый снаряд");
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        Vector3 move = ComputeRangedMove(t, foeMode, 8f, 12f, 4.5f, speed, dt, enraged, sameLevel, dir, dist);
        if (!foeMode) move = ClampMoveToHome(move, AssaultLeash(27f));
        move = AddSeparation(move);
        GravityAndSlide(move, dt, move.LengthSquared() > 0.01f);
    }

    private void NeutralPriest(CombatTarget t, float dist, Vector3 dir, float dy, bool sameLevel, float speed, bool lowHp, float cdScale, bool foeMode, bool enraged, float dt)
    {
        bool rangedOk = sameLevel || Mathf.Abs(dy) < 4.5f;
        if (_tacticCd3 <= 0f && sameLevel && dist < 4.4f)
        {
            _tacticCd3 = 7.2f * cdScale;
            BeginCaptainAction(TacticExorcism, AttackDirection.Thrust, 0.5f, false, false, "Экзорцизм");
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_tacticCd1 <= 0f && NeedsHeal())
        {
            _tacticCd1 = (lowHp ? 6.0f : 9.0f) * cdScale;
            BeginCaptainAction(TacticHeal, AttackDirection.Thrust, 0.8f, false, false, "Исцеление");
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_tacticCd2 <= 0f && rangedOk && dist <= 13f && !AnyAllyBuffed())
        {
            _tacticCd2 = (lowHp ? 8.5f : 12.5f) * cdScale;
            BeginCaptainAction(TacticBless, AttackDirection.Thrust, 0.7f, false, false, "Благословение");
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_attackCd <= 0f && rangedOk && dist <= 13f && dist >= 2.5f)
        {
            _attackCd = 2.0f * cdScale;
            BeginCaptainAction(TacticSmite, AttackDirection.Thrust, (float)Def.Windup, true, false, "Карающая магия");
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        Vector3 move = ComputeRangedMove(t, foeMode, 8f, 12f, 4.5f, speed, dt, enraged, sameLevel, dir, dist);
        if (!foeMode) move = ClampMoveToHome(move, AssaultLeash(27f));
        move = AddSeparation(move);
        GravityAndSlide(move, dt, move.LengthSquared() > 0.01f);
    }

    private void BeginCaptainAction(int tactic, AttackDirection dir, float windup, bool ranged, bool net, string actionRu)
    {
        _pendingTactic = tactic;
        _captainActionRu = actionRu;
        StartWindup(dir, windup, ranged, net);
    }

    private double CaptainDamage(double mult)
    {
        double baseDmg = CaptainRules.DamageMult(_captain);
        if (_damageBuffTimer > 0f) baseDmg *= 1.2;
        double dmg = (float)Def.Damage * baseDmg * mult * RegionDamageMult;
        if (_windupTargetsFoe) dmg *= 1.1 * (1.0 + 0.25 * PressureBonus);
        return dmg;
    }

    private bool NeedsHeal()
    {
        if (Health < _captainMaxHealth * 0.72) return true;
        foreach (Enemy e in _game.Enemies)
        {
            if (e == null || e == this || !e.IsAlive) continue;
            if (!IsAlly(e)) continue;
            if (e.GlobalPosition.DistanceTo(GlobalPosition) > 10f) continue;
            if (e.Health < e.MaxHealth * 0.70) return true;
        }
        return false;
    }

    private bool AnyAllyBuffed()
    {
        if (_hasteTimer > 1.0f) return true;
        foreach (Enemy e in _game.Enemies)
        {
            if (e == null || e == this || !e.IsAlive) continue;
            if (!IsAlly(e)) continue;
            if (e.GlobalPosition.DistanceTo(GlobalPosition) > 10f) continue;
            if (e.IsBuffed) return true;
        }
        return false;
    }

    private bool IsAlly(Enemy other)
    {
        if (other == this) return false;
        if ((InEventBattle || other.InEventBattle) && Faction != 0 && other.Faction != 0 && Faction != other.Faction) return false;
        if (other.Leader == this || other.IsBodyguard && other.Leader == this) return true;
        if (_leader != null && other == _leader) return true;
        if (_captain != null && other.IsBodyguard) return false;
        if (!string.IsNullOrEmpty(CampId) && other.CampId == CampId) return true;
        return false;
    }

    private void AlertGroup()
    {
        foreach (Enemy e in _game.Enemies)
        {
            if (e == null || e == this || !e.IsAlive) continue;
            if (e.GlobalPosition.DistanceTo(GlobalPosition) > 24f) continue;
            if (IsAlly(e)) e.Alert();
        }
    }

    private void OnLowHpShift()
    {
        string line = NemesisDialogue.InFightLine(_captain, "low_hp");
        _game.Hud.PushMessage($"{_captain.Name}: «{line}»", Palette.Hex("#ffd98a"), 2.2f);
        FxRing.Spawn(_game.WorldRoot, GlobalPosition, 2.0f, Palette.Hex("#ff8a5c"), 0.35f);
        Sfx.PlayAt("boss_enrage", GlobalPosition + new Vector3(0f, 1.2f, 0f), _captain.IsWarlord ? 0f : -3f, 1f);
        CleanseNegative();
        if (_captain.IsWarlord)
        {
            // Ярость полководца: мгновенно готовит защитную/призывную способность и свиту.
            _warlordGlobalCd = 0.35f;
            WarlordDef wd = WarlordDef;
            if (wd != null)
            {
                for (int i = 0; i < wd.Abilities.Length && i < _warlordCds.Length; i++)
                {
                    WarlordAbilityKind k = wd.Abilities[i].Kind;
                    if (k is WarlordAbilityKind.ShieldWall or WarlordAbilityKind.MirrorShield or WarlordAbilityKind.Unyielding or WarlordAbilityKind.Martyrdom
                        or WarlordAbilityKind.BeastCall or WarlordAbilityKind.SummonAcolytes or WarlordAbilityKind.HealingLight or WarlordAbilityKind.BannerRally)
                        _warlordCds[i] = 0f;
                }
            }
            _game.Hud.PushMessage($"{_captain.Name}: ярость полководца!", Palette.Hex("#ff8a5c"), 2.0f);
        }
        if (_captain.Archetype == CaptainArchetype.Knight) _game.SpawnCaptainReinforcement(this, "shieldman");
        else if (_captain.Archetype == CaptainArchetype.Mage) _game.SpawnCaptainReinforcement(this, "acolyte");
        else if (_captain.Archetype == CaptainArchetype.Priest) _game.SpawnCaptainReinforcement(this, "fanatic");
        else if (_captain.Archetype == CaptainArchetype.Ranger) _game.SpawnCaptainReinforcement(this, "archer");
    }

    private void CleanseNegative()
    {
        _markTimer = 0f;
        _slowTimer = 0f;
        _slowMult = 1f;
        _burnTimer = 0f;
        _staggerTimer = 0f;
        if (_state == EnemyState.Stagger) _state = EnemyState.Chase;
    }

    // ===== Исполнение тактик =====

    private void TickCaptainWindup(CombatTarget tFallback, float distFallback, Vector3 dirFallback, float dt)
    {
        _windupTimer += dt;
        if (_windupTimer < _windup * 0.55f) FaceDirection(dirFallback, dt, 4f);
        GravityAndSlide(Vector3.Zero, dt, true);
        if (_windupTimer < _windup) return;

        CombatTarget t = ResolveWindupTarget();
        if (!t.Valid)
        {
            _comboLeft = 0;
            _recoverTimer = 0.25f;
            _recoverWasAttack = false;
            _recoverMissed = false;
            _recoverWasRanged = false;
            _state = EnemyState.Recover;
            return;
        }
        GetTargetMetrics(t, out float dist, out Vector3 dir, out float dy, out _);
        int tactic = _pendingTactic;
        if (tactic >= TacticWarlordBase)
        {
            ExecuteWarlordAbility(tactic - TacticWarlordBase, t, dist, dir, dy);
        }
        else switch (tactic)
        {
            case TacticMelee: DoCaptainMelee(t, dist, dir, dy, 1.0, 0f, 0f, 1.0); break;
            case TacticBash: DoCaptainBash(t, dist, dir, dy); break;
            case TacticKnightCombo: DoCaptainMelee(t, dist, dir, dy, 1.12, 0.2f, 0.1f, 1.15); break;
            case TacticDuelistThrust: DoCaptainMelee(t, dist, dir, dy, 0.85, 0.1f, 0.5f, 1.1); break;
            case TacticLunge: DoLunge(t, dist, dir, dy); break;
            case TacticRangerShot: DoRangerShot(t, 1.0, 0f); break;
            case TacticVolley: DoRangerVolley(t); break;
            case TacticNet: DoCaptainNet(t, dir); break;
            case TacticRangerJump: DoRangerJump(t, dir); break;
            case TacticMageBolt: DoMageBolt(t, dir, 1.4); break;
            case TacticRuneCircle: DoRuneCircle(t); Sfx.PlayAt("ward_shimmer", GlobalPosition + new Vector3(0f, 1.2f, 0f), -3f, 1.15f); break;
            case TacticBlink: DoBlink(t, dir); break;
            case TacticMageShield: DoMageShield(); Sfx.PlayAt("ward_shimmer", GlobalPosition + new Vector3(0f, 1.2f, 0f), -2f, 1.05f); break;
            case TacticSmite: DoSmite(t, dir); break;
            case TacticHeal: DoHeal(); Sfx.PlayAt("heal_swell", GlobalPosition + new Vector3(0f, 1.2f, 0f), -2f, 1f); break;
            case TacticBless: DoBless(); Sfx.PlayAt("heal_swell", GlobalPosition + new Vector3(0f, 1.2f, 0f), -4f, 0.88f); break;
            case TacticExorcism: DoExorcism(t); Sfx.PlayAt("aoe_burst", GlobalPosition + new Vector3(0f, 0.8f, 0f), -2f, 1.1f); break;
        }
        if (_state == EnemyState.Dead || _retreating || _captainFightOver || _state == EnemyState.Stagger) return;

        if (_comboLeft > 0 && t.Valid)
        {
            _comboLeft--;
            int nextTactic = tactic is TacticKnightCombo or TacticDuelistThrust or TacticMelee ? tactic : TacticMelee;
            AttackDirection nextDir = nextTactic == TacticDuelistThrust
                ? AttackDirection.Thrust
                : (_pendingDir == AttackDirection.Left ? AttackDirection.Right : AttackDirection.Left);
            float nextWindup = nextTactic == TacticDuelistThrust ? 0.30f : 0.5f;
            if (nextTactic == TacticKnightCombo && _comboLeft == 1) nextDir = AttackDirection.Overhead;
            SetTargetContext(t);
            BeginCaptainAction(nextTactic, nextDir, nextWindup, false, false, nextTactic == TacticDuelistThrust ? "Серия уколов" : "Серия ударов");
            return;
        }
        _comboLeft = 0;
        _recoverTimer = tactic switch
        {
            TacticBash => 0.7f,
            TacticLunge => 0.65f,
            TacticDuelistThrust => 0.3f,
            TacticKnightCombo => 0.35f,
            TacticVolley => 0.55f,
            TacticRuneCircle => 0.5f,
            TacticHeal => 0.6f,
            TacticBless => 0.5f,
            TacticExorcism => 0.55f,
            TacticBlink => 0.3f,
            TacticMageShield => 0.3f,
            TacticRangerJump => 0.3f,
            TacticNet => 0.45f,
            _ => tactic >= TacticWarlordBase ? 0.62f : 0.42f,
        };
        _recoverWasAttack = true;
        _recoverMissed = false;
        _recoverWasRanged = tactic is TacticRangerShot or TacticVolley or TacticNet or TacticMageBolt or TacticSmite || tactic >= TacticWarlordBase;
        _state = EnemyState.Recover;
    }

    private bool InMeleeReach(CombatTarget t, float dist, float dy, float extraRange)
    {
        if (!t.Valid) return false;
        if (dist > (float)Def.AttackRange + 0.8f + extraRange) return false;
        if (Mathf.Abs(dy) > 1.9f) return false;
        return true;
    }

    private void DoCaptainMelee(CombatTarget t, float dist, Vector3 dirToTarget, float dy, double dmgMult, float extraStagger, float rangeBonus, double guardBreak)
    {
        if (!InMeleeReach(t, dist, dy, rangeBonus)) return;
        Vector3 fwd = Forward();
        if (fwd.Dot(dirToTarget) < 0.15f) return;
        if (_game != null && _game.WorldRoot != null)
        {
            FxSlash.Spawn(_game.WorldRoot, GlobalPosition, ForwardYaw(), _pendingDir, Palette.Hex("#ffcf8a"), 2.6f, 0.22f);
        }
        Sfx.PlayAt("swing_heavy", GlobalPosition + new Vector3(0f, 1.3f, 0f), -1f, 1f);
        double dmg = CaptainDamage(dmgMult);
        if (t.IsPlayer)
        {
            PlayerController player = t.Player;
            MeleeResolution res = player.ReceiveMeleeAttack(_pendingDir, dmg, this);
            if (res.Outcome == MeleeOutcome.Parried)
            {
                ApplyStaggerHit((float)Balance.ParryStagger, "parry");
                return;
            }
            if (extraStagger > 0f && player.State != PlayerState.Dead && player.State != PlayerState.Dodge && player.State != PlayerState.Leap)
            {
                float half = res.Outcome == MeleeOutcome.Blocked || res.Outcome == MeleeOutcome.Parried ? extraStagger * 0.4f : extraStagger;
                if (half > 0f) player.ReceiveStagger(half);
            }
        }
        else
        {
            Enemy foe = t.Foe;
            foe._incomingAttackerEnemy = this;
            foe.ReceiveMeleeAttack(_pendingDir, dmg, 1.0 + extraStagger * 0.8, guardBreak, "melee", false);
            foe._incomingAttackerEnemy = null;
        }
    }

    private void DoCaptainBash(CombatTarget t, float dist, Vector3 dirToTarget, float dy)
    {
        if (!InMeleeReach(t, dist, dy, 0.5f)) return;
        double dmg = CaptainDamage(1.55);
        _game.Hud.PushMessage($"{_captain.Name}: таран щитом!", Palette.Hex("#9fb6d8"), 1.2f);
        Vector3 center = GlobalPosition + dirToTarget * 1.3f;
        FxRing.Spawn(_game.WorldRoot, center, 2.2f, Palette.Hex("#9fb6d8"), 0.3f);
        Sfx.PlayAt("captain_bash", center + new Vector3(0f, 0.9f, 0f), 0f, 1f);
        if (t.IsPlayer)
        {
            PlayerController player = t.Player;
            MeleeResolution res = player.ReceiveMeleeAttack(AttackDirection.Overhead, dmg, this);
            if (res.Outcome == MeleeOutcome.Parried)
            {
                ApplyStaggerHit((float)Balance.ParryStagger, "parry");
                return;
            }
            if (player.State != PlayerState.Dead && player.State != PlayerState.Dodge && player.State != PlayerState.Leap)
            {
                player.ReceiveStagger(res.Outcome == MeleeOutcome.Blocked ? 0.5f : 0.95f);
            }
        }
        else
        {
            Enemy foe = t.Foe;
            foe._incomingAttackerEnemy = this;
            MeleeResolution res = foe.ReceiveMeleeAttack(AttackDirection.Overhead, dmg, 1.6, 1.45, "melee", false);
            foe._incomingAttackerEnemy = null;
            if (IsInstanceValid(foe) && foe.IsAlive && res.Outcome != MeleeOutcome.Parried) foe.PushBack(dirToTarget, 0.9f);
        }
    }

    private void DoLunge(CombatTarget t, float dist, Vector3 dirToTarget, float dy)
    {
        if (!t.Valid) return;
        float step = Mathf.Clamp(dist - (float)Def.AttackRange * 0.55f, 0f, 3.8f);
        if (step > 0.05f)
        {
            Vector3 from = GlobalPosition;
            DashShift(dirToTarget, step);
            FxRing.Spawn(_game.WorldRoot, from, 0.9f, Palette.Hex("#d8c07a"), 0.2f);
            Sfx.PlayAt("swing_enemy", GlobalPosition + new Vector3(0f, 1.1f, 0f), 0f, 0.9f);
        }
        GetTargetMetrics(t, out float nd, out Vector3 ndir, out float ndy, out _);
        DoCaptainMelee(t, nd, ndir, ndy, 1.5, 0.35f, 1.6f, 1.2);
    }

    private void DoRangerShot(CombatTarget t, double dmgMult, float spreadDeg)
    {
        if (!t.Valid) return;
        FireEnemyProjectile(t, "arrow", CaptainDamage(dmgMult), 17f, LeadForKind("arrow", t.IsPlayer), spreadDeg, 1.5f, 0.6f);
    }

    private void DoRangerVolley(CombatTarget t)
    {
        if (!t.Valid) return;
        _game.Hud.PushMessage($"{_captain.Name}: тройной залп!", Palette.Hex("#b7d98a"), 1.1f);
        DoRangerShot(t, 0.8, -13f);
        DoRangerShot(t, 0.8, 0f);
        DoRangerShot(t, 0.8, 13f);
    }

    private void DoCaptainNet(CombatTarget t, Vector3 dirToTarget)
    {
        if (!t.Valid) return;
        FireEnemyProjectile(t, "net", 0, 13f, LeadForKind("net", t.IsPlayer), 0f, 1.4f, 0.6f);
    }

    private void DoRangerJump(CombatTarget t, Vector3 dirToTarget)
    {
        if (!t.Valid) return;
        BlinkAwayFrom(t.Pos, 5.5f, 25f, t, _windupTargetsFoe, Palette.Hex("#b7d98a"), 0.9f);
    }

    private void DoMageBolt(CombatTarget t, Vector3 dirToTarget, double dmgMult)
    {
        if (!t.Valid) return;
        Vector3 origin = GlobalPosition + new Vector3(0, 1.6f, 0) + dirToTarget * 0.6f;
        FireEnemyProjectile(t, "enemy_magic", CaptainDamage(dmgMult), 13f, LeadForKind("enemy_magic", t.IsPlayer), 0f, 1.6f, 0.6f);
        FxRing.Spawn(_game.WorldRoot, origin, 0.6f, Palette.Hex("#b070ff"), 0.2f);
    }

    private void DoRuneCircle(CombatTarget t)
    {
        if (!t.Valid) return;
        Vector3 pos = t.Pos;
        var (cx, cz) = RegionLayouts.Current.ClampPlayable(pos.X, pos.Z, 1f);
        pos.X = cx;
        pos.Z = cz;
        pos.Y = t.Pos.Y;
        _aoes.Add(new DelayedAoe
        {
            Pos = pos, Radius = 3.2f, Timer = 0.95f, Damage = CaptainDamage(1.5), Color = Palette.Hex("#b070ff"), Label = "Рунный круг",
            HitsPlayer = t.IsPlayer, Faction = t.IsPlayer ? 0 : Faction,
        });
        FxRing.Spawn(_game.WorldRoot, pos, 3.2f, Palette.Hex("#7b63c9"), 0.55f);
        _game.Hud.PushMessage(t.IsPlayer ? $"{_captain.Name}: рунный круг под ногами!" : $"{_captain.Name}: рунный круг!", Palette.Hex("#b070ff"), 1.4f);
    }

    private void DoBlink(CombatTarget t, Vector3 dirToTarget)
    {
        if (!t.Valid) return;
        float angle = (_rng.Randf() > 0.5f ? 1f : -1f) * 28f;
        BlinkAwayFrom(t.Pos, 7.5f, angle, t, _windupTargetsFoe, Palette.Hex("#b070ff"), 1.2f);
    }

    private void DoMageShield()
    {
        _shieldHp = (float)(_captainMaxHealth * 0.28);
        _shieldTimer = 8f;
        FxRing.Spawn(_game.WorldRoot, GlobalPosition, 2.0f, Palette.Hex("#9a8cff"), 0.4f);
        _game.Hud.PushMessage($"{_captain.Name}: зеркальный щит!", Palette.Hex("#9a8cff"), 1.4f);
    }

    private void DoSmite(CombatTarget t, Vector3 dirToTarget)
    {
        if (!t.Valid) return;
        Vector3 origin = GlobalPosition + new Vector3(0, 1.6f, 0) + dirToTarget * 0.6f;
        FireEnemyProjectile(t, "holy_bolt", CaptainDamage(1.25), 15f, LeadForKind("holy_bolt", t.IsPlayer), 0f, 1.6f, 0.6f);
        FxRing.Spawn(_game.WorldRoot, origin, 0.6f, Palette.Hex("#ffe08a"), 0.2f);
    }

    private void DoHeal()
    {
        double selfHeal = _captainMaxHealth * 0.18;
        Health = Math.Min(_captainMaxHealth, Health + selfHeal);
        int healedAllies = 0;
        foreach (Enemy e in _game.Enemies)
        {
            if (e == null || e == this || !e.IsAlive) continue;
            if (!IsAlly(e)) continue;
            if (e.GlobalPosition.DistanceTo(GlobalPosition) > 10f) continue;
            e.HealFraction(0.25);
            healedAllies++;
            FxRing.Spawn(_game.WorldRoot, e.GlobalPosition, 1.0f, Palette.Hex("#9fe6a0"), 0.3f);
        }
        FxRing.Spawn(_game.WorldRoot, GlobalPosition, 2.2f, Palette.Hex("#9fe6a0"), 0.4f);
        _game.Hud.PushMessage(healedAllies > 0 ? $"{_captain.Name}: исцеление себя и свиты!" : $"{_captain.Name}: исцеление!", Palette.Hex("#9fe6a0"), 1.4f);
        Speak("heal");
    }

    private void DoBless()
    {
        _hasteTimer = 6f;
        _damageBuffTimer = 6f;
        foreach (Enemy e in _game.Enemies)
        {
            if (e == null || e == this || !e.IsAlive) continue;
            if (!IsAlly(e)) continue;
            if (e.GlobalPosition.DistanceTo(GlobalPosition) > 10f) continue;
            e.ApplyBlessing(6f);
        }
        FxRing.Spawn(_game.WorldRoot, GlobalPosition, 2.4f, Palette.Hex("#ffe08a"), 0.45f);
        _game.Hud.PushMessage($"{_captain.Name}: благословение (+скорость и урон свите)!", Palette.Hex("#ffe08a"), 1.4f);
        Speak("bless");
    }

    private void DoExorcism(CombatTarget t)
    {
        if (!t.Valid) return;
        FxRing.Spawn(_game.WorldRoot, GlobalPosition, 4.2f, Palette.Hex("#ffe08a"), 0.4f);
        double dmg = CaptainDamage(1.3);
        if (t.IsPlayer)
        {
            PlayerController player = t.Player;
            if (player.State != PlayerState.Dead && GlobalPosition.DistanceTo(player.GlobalPosition) <= 4.4f && Mathf.Abs(player.GlobalPosition.Y - GlobalPosition.Y) < 2.2f)
            {
                player.ReceiveMagicDamage(dmg, 0.6f, "exorcism");
            }
        }
        else
        {
            foreach (Enemy e in _game.Enemies)
            {
                if (e == null || ReferenceEquals(e, this) || !e.IsAlive || e.Dormant) continue;
                if (e.Faction == 0 || e.Faction == Faction) continue;
                if (e.GlobalPosition.DistanceTo(GlobalPosition) > 4.4f) continue;
                if (Mathf.Abs(e.GlobalPosition.Y - GlobalPosition.Y) >= 2.2f) continue;
                e.ApplyFoeAbilityDamage(dmg, 0.6f, true, "exorcism");
            }
        }
        _game.Hud.PushMessage($"{_captain.Name}: экзорцизм!", Palette.Hex("#ffe08a"), 1.2f);
        Vector3 away = GlobalPosition - t.Pos;
        away.Y = 0;
        if (away.LengthSquared() > 0.01f) DashShift(away.Normalized(), 2.2f);
    }

    // ===== Особые способности полководцев (5–6 на регион) =====

    private bool TryBeginWarlordAbility(CombatTarget t, float dist, Vector3 dir, float dy, bool sameLevel, bool lowHp)
    {
        WarlordDef def = WarlordDef;
        if (def == null || def.Abilities.Length == 0 || _warlordGlobalCd > 0f || _state != EnemyState.Chase) return false;
        if (_warlordCds.Length != def.Abilities.Length) ResetWarlordCombat();
        bool rangedOk = sameLevel || Mathf.Abs(dy) < 4.5f;
        int n = def.Abilities.Length;
        for (int off = 0; off < n; off++)
        {
            int idx = (_warlordNextPick + off) % n;
            if (_warlordCds[idx] > 0f) continue;
            WarlordAbilityDef ab = def.Abilities[idx];
            if (!WarlordAbilityReady(ab.Kind, dist, sameLevel, rangedOk, lowHp)) continue;
            float windup = WarlordAbilityWindup(ab.Kind);
            bool ranged = ab.Kind is WarlordAbilityKind.ArrowVolley or WarlordAbilityKind.PurifyingVolley or WarlordAbilityKind.ArcaneBarrage or WarlordAbilityKind.HawkShot;
            AttackDirection adir = ab.Kind switch
            {
                WarlordAbilityKind.RamCharge or WarlordAbilityKind.EarthSlam or WarlordAbilityKind.ExorcismWave => AttackDirection.Overhead,
                _ => AttackDirection.Thrust,
            };
            _warlordNextPick = (idx + 1) % n;
            _warlordCds[idx] = ab.Cooldown * (lowHp ? 0.82f : 1f);
            _warlordGlobalCd = lowHp ? 1.15f : 1.55f;
            BeginCaptainAction(TacticWarlordBase + idx, adir, windup, ranged, false, ab.NameRu);
            Color col = WarlordAbilityColor(ab.Kind);
            _game.Hud.PushMessage($"{_captain.Name}: {ab.NameRu}!", col, 1.6f);
            return true;
        }
        return false;
    }

    private bool WarlordAbilityReady(WarlordAbilityKind kind, float dist, bool sameLevel, bool rangedOk, bool lowHp)
    {
        int nearAllies = 0;
        if (_game != null)
        {
            foreach (Enemy e in _game.Enemies)
            {
                if (e == null || ReferenceEquals(e, this) || !e.IsAlive) continue;
                if (IsAlly(e) && e.GlobalPosition.DistanceTo(GlobalPosition) <= 16f) nearAllies++;
            }
        }
        return kind switch
        {
            WarlordAbilityKind.ShieldWall or WarlordAbilityKind.MirrorShield => _shieldHp <= 0f && _captainFightTime > 1.0f,
            WarlordAbilityKind.Unyielding => _warlordUnyielding <= 0f && (lowHp || Health < _captainMaxHealth * 0.62f),
            WarlordAbilityKind.Martyrdom => Health < _captainMaxHealth * 0.72f && _warlordSummons < 6,
            WarlordAbilityKind.RamCharge => sameLevel && Mathf.Abs(dist - 7.5f) <= 5.5f,
            WarlordAbilityKind.EarthSlam or WarlordAbilityKind.ExorcismWave => sameLevel && dist <= 5.0f && dist >= 0.8f,
            WarlordAbilityKind.BannerRally or WarlordAbilityKind.HealingLight => NeedsHeal() || nearAllies >= 3,
            WarlordAbilityKind.BeastCall or WarlordAbilityKind.SummonAcolytes => _captainFightTime > 1.5f && _warlordSummons < 6,
            WarlordAbilityKind.HunterLeap or WarlordAbilityKind.WindStep or WarlordAbilityKind.AbyssBlink => _captainFightTime > 1.0f && dist < 11f,
            WarlordAbilityKind.HawkShot => rangedOk && dist >= 3f && dist <= 20f,
            WarlordAbilityKind.PurifyingVolley or WarlordAbilityKind.ArrowVolley or WarlordAbilityKind.ArcaneBarrage => rangedOk && dist >= 2.5f && dist <= 20f,
            WarlordAbilityKind.ChainsOfFaith or WarlordAbilityKind.Consecration or WarlordAbilityKind.RuneCircles
                or WarlordAbilityKind.HunterTraps or WarlordAbilityKind.SpearRain or WarlordAbilityKind.AbyssWell => rangedOk && dist >= 2f && dist <= 20f,
            _ => rangedOk,
        };
    }

    private static float WarlordAbilityWindup(WarlordAbilityKind kind) => kind switch
    {
        WarlordAbilityKind.RamCharge => 0.5f,
        WarlordAbilityKind.EarthSlam => 0.62f,
        WarlordAbilityKind.ExorcismWave => 0.58f,
        WarlordAbilityKind.BannerRally => 0.45f,
        WarlordAbilityKind.HealingLight => 0.6f,
        WarlordAbilityKind.PurifyingVolley => 0.72f,
        WarlordAbilityKind.ArrowVolley => 0.62f,
        WarlordAbilityKind.ArcaneBarrage => 0.68f,
        WarlordAbilityKind.HawkShot => 0.78f,
        WarlordAbilityKind.AbyssBlink or WarlordAbilityKind.HunterLeap or WarlordAbilityKind.WindStep => 0.26f,
        WarlordAbilityKind.RuneCircles or WarlordAbilityKind.Consecration or WarlordAbilityKind.AbyssWell => 0.8f,
        WarlordAbilityKind.ChainsOfFaith or WarlordAbilityKind.HunterTraps or WarlordAbilityKind.SpearRain => 0.58f,
        _ => 0.42f,
    };

    private static Color WarlordAbilityColor(WarlordAbilityKind kind) => kind switch
    {
        WarlordAbilityKind.ShieldWall or WarlordAbilityKind.RamCharge or WarlordAbilityKind.EarthSlam or WarlordAbilityKind.BannerRally or WarlordAbilityKind.SpearRain or WarlordAbilityKind.Unyielding => Palette.Hex("#e8c56a"),
        WarlordAbilityKind.HealingLight or WarlordAbilityKind.Consecration or WarlordAbilityKind.ChainsOfFaith or WarlordAbilityKind.PurifyingVolley or WarlordAbilityKind.Martyrdom or WarlordAbilityKind.ExorcismWave => Palette.Hex("#cfe6a8"),
        WarlordAbilityKind.ArrowVolley or WarlordAbilityKind.HunterTraps or WarlordAbilityKind.HunterLeap or WarlordAbilityKind.HawkShot or WarlordAbilityKind.BeastCall or WarlordAbilityKind.WindStep => Palette.Hex("#a9d88f"),
        _ => Palette.Hex("#b681ff"),
    };

    private void ExecuteWarlordAbility(int index, CombatTarget t, float dist, Vector3 dir, float dy)
    {
        WarlordDef def = WarlordDef;
        if (def == null || index < 0 || index >= def.Abilities.Length) return;
        WarlordAbilityKind kind = def.Abilities[index].Kind;
        Color col = WarlordAbilityColor(kind);
        bool playerMode = t.IsPlayer;
        switch (kind)
        {
            case WarlordAbilityKind.ShieldWall:
                _shieldHp = (float)(_captainMaxHealth * 0.24);
                _shieldTimer = 8f;
                _hasteTimer = 4f;
                FxRing.Spawn(_game.WorldRoot, GlobalPosition, 2.2f, col, 0.4f);
                Sfx.PlayAt("ward_shimmer", GlobalPosition + new Vector3(0f, 1.3f, 0f), 0f, 1f);
                break;
            case WarlordAbilityKind.MirrorShield:
                _shieldHp = (float)(_captainMaxHealth * 0.26);
                _shieldTimer = 9f;
                FxRing.Spawn(_game.WorldRoot, GlobalPosition, 2.2f, col, 0.4f);
                Sfx.PlayAt("ward_shimmer", GlobalPosition + new Vector3(0f, 1.3f, 0f), 0f, 1.06f);
                break;
            case WarlordAbilityKind.Unyielding:
                _shieldHp = Mathf.Max(_shieldHp, (float)(_captainMaxHealth * 0.18));
                _shieldTimer = Mathf.Max(_shieldTimer, 10f);
                _warlordUnyielding = 8f;
                _hasteTimer = 5f;
                FxRing.Spawn(_game.WorldRoot, GlobalPosition, 2.6f, col, 0.45f);
                Sfx.PlayAt("ward_shimmer", GlobalPosition + new Vector3(0f, 1.3f, 0f), 0f, 0.94f);
                _game.Hud.PushMessage($"{_captain.Name}: не сбить с ног!", col, 1.6f);
                break;
            case WarlordAbilityKind.RamCharge:
                if (!t.Valid) break;
                {
                    Vector3 from = GlobalPosition;
                    float step = Mathf.Clamp(dist - 1.4f, 0.5f, 11.5f);
                    DashShift(dir, step);
                    FxSlash.Spawn(_game.WorldRoot, from, Mathf.Atan2(-dir.X, -dir.Z), AttackDirection.Thrust, col, 3.0f, 0.24f);
                    FxRing.Spawn(_game.WorldRoot, from, 1.3f, col, 0.22f);
                    FxRing.Spawn(_game.WorldRoot, GlobalPosition, 1.5f, col, 0.28f);
                    Sfx.PlayAt("captain_bash", from + new Vector3(0f, 1.0f, 0f), 0f, 1.06f);
                    Sfx.PlayAt("swing_heavy", GlobalPosition + new Vector3(0f, 1.3f, 0f), 0f, 1f);
                    if (_game.Player != null) _game.Player.AddCameraShake(0.55f);
                    GetTargetMetrics(t, out float nd, out Vector3 ndir, out float ndy, out _);
                    DoCaptainMelee(t, nd, ndir, ndy, 1.65, 0.7f, 1.3f, 1.25);
                }
                break;
            case WarlordAbilityKind.EarthSlam:
                RadialWarlordSlam(t, playerMode, 4.7f, 1.5, 0.8f, 1.1f, col, AttackDirection.Overhead, "Дробящий удар");
                break;
            case WarlordAbilityKind.ExorcismWave:
                RadialWarlordSlam(t, playerMode, 5.6f, 1.4, 0.85f, 1.3f, col, AttackDirection.Overhead, "Великий экзорцизм");
                HealSelfFraction(0.05);
                break;
            case WarlordAbilityKind.BannerRally:
                _hasteTimer = 6f;
                _damageBuffTimer = 6f;
                HealSelfFraction(0.08);
                foreach (Enemy ally in new List<Enemy>(_game.Enemies))
                {
                    if (ally == null || ReferenceEquals(ally, this) || !ally.IsAlive || !IsAlly(ally)) continue;
                    if (ally.GlobalPosition.DistanceTo(GlobalPosition) > 18f) continue;
                    ally.ApplyBlessing(7f);
                    ally.HealFraction(0.16);
                }
                FxRing.Spawn(_game.WorldRoot, GlobalPosition, 2.8f, col, 0.5f);
                Sfx.PlayAt("war_horn", GlobalPosition + new Vector3(0f, 1.4f, 0f), 0f, 1f);
                _game.Hud.PushMessage($"{_captain.Name}: свита воспрянула духом!", col, 1.5f);
                break;
            case WarlordAbilityKind.HealingLight:
                HealSelfFraction(0.12);
                foreach (Enemy ally in new List<Enemy>(_game.Enemies))
                {
                    if (ally == null || ReferenceEquals(ally, this) || !ally.IsAlive || !IsAlly(ally)) continue;
                    if (ally.GlobalPosition.DistanceTo(GlobalPosition) > 16f) continue;
                    ally.HealFraction(0.22);
                    FxRing.Spawn(_game.WorldRoot, ally.GlobalPosition, 1.0f, col, 0.3f);
                }
                FxRing.Spawn(_game.WorldRoot, GlobalPosition, 2.4f, col, 0.45f);
                Sfx.PlayAt("heal_swell", GlobalPosition + new Vector3(0f, 1.3f, 0f), 0f, 1f);
                break;
            case WarlordAbilityKind.ChainsOfFaith:
                SpawnWarlordAoe(t.Pos, 2.9f, 0.85f, 0.5, col, "Цепи веры", root: 1.7f);
                break;
            case WarlordAbilityKind.Consecration:
                SpawnWarlordAoe(t.Pos, 3.0f, 1.0f, 1.05, col, "Освящение топи");
                SpawnWarlordAoe(t.Pos + FlatPerp(dir) * 3.7f, 2.6f, 1.15f, 1.0, col, "Освящение топи");
                SpawnWarlordAoe(t.Pos - FlatPerp(dir) * 3.7f, 2.6f, 1.15f, 1.0, col, "Освящение топи");
                break;
            case WarlordAbilityKind.PurifyingVolley:
                WarlordVolley(t, "holy_bolt", 5, 24f, 0.72, 14f, col);
                break;
            case WarlordAbilityKind.Martyrdom:
                _shieldHp = Mathf.Max(_shieldHp, (float)(_captainMaxHealth * 0.16));
                _shieldTimer = Mathf.Max(_shieldTimer, 9f);
                _damageBuffTimer = 8f;
                FxRing.Spawn(_game.WorldRoot, GlobalPosition, 2.4f, col, 0.45f);
                Sfx.PlayAt("boss_enrage", GlobalPosition + new Vector3(0f, 1.3f, 0f), -2f, 1.06f);
                SpawnWarlordMinions(new[] { "fanatic", "fanatic", "fanatic" }, col);
                break;
            case WarlordAbilityKind.ArrowVolley:
                WarlordVolley(t, "arrow", 5, 20f, 0.7, 18f, col);
                break;
            case WarlordAbilityKind.HunterTraps:
                SpawnWarlordAoe(t.Pos, 2.3f, 0.9f, 0.7, col, "Капкан", root: 1.15f);
                SpawnWarlordAoe(t.Pos + FlatPerp(dir) * 2.8f, 2.0f, 1.02f, 0.65, col, "Капкан", root: 1.0f);
                SpawnWarlordAoe(t.Pos - FlatPerp(dir) * 2.8f, 2.0f, 1.02f, 0.65, col, "Капкан", root: 1.0f);
                break;
            case WarlordAbilityKind.HunterLeap:
                if (!t.Valid) break;
                BlinkAwayFrom(t.Pos, 8.5f, 35f, t, false, col, 1.0f);
                FireWarlordShot(t, "arrow", 0.8, 18f, -4f);
                FireWarlordShot(t, "arrow", 0.8, 18f, 4f);
                break;
            case WarlordAbilityKind.HawkShot:
                FireWarlordShot(t, "arrow", 1.95, 24f, 0f);
                FxSlash.Spawn(_game.WorldRoot, GlobalPosition, Mathf.Atan2(-dir.X, -dir.Z), AttackDirection.Thrust, col, 2.0f, 0.2f);
                break;
            case WarlordAbilityKind.BeastCall:
                SpawnWarlordMinions(new[] { "archer", "archer", "netter" }, col);
                break;
            case WarlordAbilityKind.WindStep:
                if (!t.Valid) break;
                _hasteTimer = 7f;
                {
                    Vector3 oldPos = GlobalPosition;
                    if (BlinkAwayFrom(t.Pos, 6.5f, 30f, t, false, col, 1.0f))
                    {
                        SpawnWarlordAoe(oldPos, 2.6f, 0.62f, 0.8, col, "Ветряная ловушка");
                    }
                }
                break;
            case WarlordAbilityKind.ArcaneBarrage:
                WarlordVolley(t, "enemy_magic", 3, 14f, 0.9, 14f, col);
                break;
            case WarlordAbilityKind.RuneCircles:
                SpawnWarlordAoe(t.Pos, 3.1f, 1.0f, 1.25, col, "Рунный круг");
                SpawnWarlordAoe(t.Pos + FlatPerp(dir) * 3.3f, 2.8f, 1.12f, 1.15, col, "Рунный круг");
                SpawnWarlordAoe(t.Pos - FlatPerp(dir) * 3.3f, 2.8f, 1.12f, 1.15, col, "Рунный круг");
                break;
            case WarlordAbilityKind.AbyssBlink:
                if (!t.Valid) break;
                BlinkAwayFrom(t.Pos, 9.0f, 30f, t, false, col, 1.2f);
                break;
            case WarlordAbilityKind.AbyssWell:
                SpawnWarlordAoe(t.Pos, 4.3f, 1.15f, 1.15, col, "Воронка бездны", slow: 2.4f);
                break;
            case WarlordAbilityKind.SummonAcolytes:
                SpawnWarlordMinions(new[] { "acolyte", "acolyte", "acolyte" }, col);
                break;
        }
    }

    private void HealSelfFraction(double fraction)
    {
        if (fraction <= 0) return;
        Health = Math.Min(_captainMaxHealth, Health + _captainMaxHealth * fraction);
    }

    private void RadialWarlordSlam(CombatTarget t, bool playerMode, float radius, double dmgMult, float stagger, float push, Color col, AttackDirection dir, string label)
    {
        Sfx.PlayAt(label != null && label.Contains("экзорцизм") ? "aoe_burst" : "ground_slam", GlobalPosition + new Vector3(0f, 0.5f, 0f), 0f, 1f);
        FxRing.Spawn(_game.WorldRoot, GlobalPosition, radius, col, 0.4f);
        FxSlash.Spawn(_game.WorldRoot, GlobalPosition, ForwardYaw(), AttackDirection.Overhead, col, radius * 1.25f, 0.28f);
        if (_game.Player != null) _game.Player.AddCameraShake(0.6f);
        if (!playerMode || !t.Valid) return;
        PlayerController player = t.Player;
        if (player.State == PlayerState.Dead) return;
        Vector3 d = player.GlobalPosition - GlobalPosition;
        if (Mathf.Abs(d.Y) > 2.4f) return;
        d.Y = 0f;
        if (d.Length() > radius + 0.3f) return;
        MeleeResolution res = player.ReceiveMeleeAttack(dir, CaptainDamage(dmgMult), this);
        if (res.Outcome == MeleeOutcome.Parried) return;
        if (player.State != PlayerState.Dead && player.State != PlayerState.Dodge && player.State != PlayerState.Leap)
        {
            player.ReceiveStagger(res.Outcome == MeleeOutcome.Blocked ? stagger * 0.5f : stagger);
            if (push > 0f && d.LengthSquared() > 0.01f) player.ApplyForcedMove(d.Normalized() * push);
        }
        _game.Hud.PushMessage($"{_captain.Name}: {label}!", col, 1.3f);
    }

    private float ForwardYaw()
    {
        Vector3 f = Forward();
        return Mathf.Atan2(-f.X, -f.Z);
    }

    private void WarlordVolley(CombatTarget t, string kind, int count, float spreadTotalDeg, double dmgMult, float speed, Color col)
    {
        if (!t.Valid) return;
        Vector3 origin = GlobalPosition + new Vector3(0f, 1.6f, 0f) + dirSafe(t) * 0.6f;
        FxRing.Spawn(_game.WorldRoot, origin, 0.8f, col, 0.22f);
        for (int i = 0; i < count; i++)
        {
            float ang = count <= 1 ? 0f : Mathf.Lerp(-spreadTotalDeg * 0.5f, spreadTotalDeg * 0.5f, i / (float)(count - 1));
            FireEnemyProjectile(t, kind, CaptainDamage(dmgMult), speed, LeadForKind(kind, t.IsPlayer), ang, 1.6f, 0.6f);
        }
    }

    private Vector3 dirSafe(CombatTarget t)
    {
        if (t == null || !t.Valid) return Forward();
        Vector3 d = t.Pos - GlobalPosition;
        d.Y = 0f;
        return d.LengthSquared() > 0.01f ? d.Normalized() : Forward();
    }

    private void FireWarlordShot(CombatTarget t, string kind, double dmgMult, float speed, float spreadDeg)
    {
        if (!t.Valid) return;
        FireEnemyProjectile(t, kind, CaptainDamage(dmgMult), speed, LeadForKind(kind, t.IsPlayer), spreadDeg, 1.65f, 0.6f);
    }

    private Vector3 WarlordArenaClamp(Vector3 p)
    {
        if (_game != null && _game.IsAssaultActive)
        {
            var (x, z) = _game.ClampAssaultArena(p, 2.2f);
            p.X = x;
            p.Z = z;
        }
        return p;
    }

    private void SpawnWarlordAoe(Vector3 pos, float radius, float delay, double dmgMult, Color col, string label, float root = 0f, float slow = 0f)
    {
        pos = WarlordArenaClamp(pos);
        _aoes.Add(new DelayedAoe
        {
            Pos = pos, Radius = radius, Timer = delay, Damage = CaptainDamage(dmgMult), Color = col, Label = label,
            HitsPlayer = true, Faction = 0, Root = root, Slow = slow,
        });
        FxRing.Spawn(_game.WorldRoot, pos, radius, col, delay + 0.12f);
    }

    private void SpawnWarlordMinions(string[] ids, Color col)
    {
        int spawned = 0;
        for (int i = 0; i < ids.Length && _warlordSummons < 6; i++)
        {
            Enemy minion = _game.SpawnWarlordReinforcement(this, ids[i], _warlordSummons);
            if (minion == null) continue;
            _warlordSummons++;
            spawned++;
            FxRing.Spawn(_game.WorldRoot, minion.GlobalPosition, 0.9f, col, 0.32f);
        }
        if (spawned > 0)
        {
            Sfx.PlayAt("summon_call", GlobalPosition + new Vector3(0f, 1.2f, 0f), 0f, 1f);
            _game.Hud.PushMessage($"{_captain.Name}: подкрепление ({spawned})!", col, 1.3f);
        }
    }

    private void Speak(string trigger)
    {
        string line = NemesisDialogue.InFightLine(_captain, trigger);
        if (line.Length > 0) _game.Hud.PushMessage($"{_captain.Name}: «{line}»", Palette.Hex("#ffd98a"), 1.8f);
    }

    private void TickDelayedAoes(float dt, PlayerController player)
    {
        for (int i = _aoes.Count - 1; i >= 0; i--)
        {
            DelayedAoe aoe = _aoes[i];
            aoe.Timer -= dt;
            if (aoe.Timer > 0f) continue;
            _aoes.RemoveAt(i);
            FxRing.Spawn(_game.WorldRoot, aoe.Pos, aoe.Radius, aoe.Color, 0.4f);
            Sfx.PlayAt("aoe_burst", aoe.Pos + new Vector3(0f, 0.5f, 0f), 0f, 1f);
            if (aoe.HitsPlayer)
            {
                if (player != null && player.State != PlayerState.Dead)
                {
                    Vector3 d = player.GlobalPosition - aoe.Pos;
                    float dy = Mathf.Abs(d.Y);
                    d.Y = 0;
                    if (d.Length() <= aoe.Radius + 0.25f && dy < 2.4f)
                    {
                        if (aoe.Damage > 0) player.ReceiveMagicDamage(aoe.Damage, 0.35f, "rune_circle");
                        if (aoe.Root > 0f) player.ApplyRoot(aoe.Root);
                        if (aoe.Slow > 0f) player.ApplySlow(aoe.Slow, aoe.SlowMult);
                        _game.Hud.PushMessage($"{aoe.Label} взрывается!", aoe.Color, 1.0f);
                    }
                }
            }
            else
            {
                bool any = false;
                foreach (Enemy e in _game.Enemies)
                {
                    if (e == null || !e.IsAlive || e.Dormant) continue;
                    if (e.Faction == 0 || e.Faction == aoe.Faction) continue;
                    Vector3 d = e.GlobalPosition - aoe.Pos;
                    float dy = Mathf.Abs(d.Y);
                    d.Y = 0;
                    if (d.Length() <= aoe.Radius + 0.25f && dy < 2.4f)
                    {
                        e.ApplyFoeAbilityDamage(aoe.Damage, 0.35f, true, "rune_circle");
                        any = true;
                    }
                }
                if (any) _game.Hud.PushMessage($"{aoe.Label} взрывается!", aoe.Color, 1.0f);
            }
        }
    }

    private void SafeTeleportToCardinal(Vector3 target)
    {
        Vector3 old = GlobalPosition;
        SafeTeleportGround(target);
        if (GlobalPosition.DistanceTo(old) > 12f) GlobalPosition = old;
    }

    /// <summary>Телепорт на землю (высота рельефа) в безопасную точку: не в воду, не за пределы леса.</summary>
    private void SafeTeleportGround(Vector3 target)
    {
        var (cx, cz) = RegionLayouts.Current.ClampPlayable(target.X, target.Z, 1.6f);
        if (RegionLayouts.Current.Height(cx, cz) < RegionLayouts.Current.WaterY + 0.25f)
        {
            // Пробуем сместиться к исходной точке, чтобы не приземлиться в воду.
            for (int k = 1; k <= 4; k++)
            {
                float t = k / 5f;
                float mx = Mathf.Lerp(cx, GlobalPosition.X, t);
                float mz = Mathf.Lerp(cz, GlobalPosition.Z, t);
                if (RegionLayouts.Current.Height(mx, mz) >= RegionLayouts.Current.WaterY + 0.25f) { cx = mx; cz = mz; break; }
            }
        }
        float y = RegionLayouts.Current.Height(cx, cz) + 0.08f;
        // Внутри лагеря на земле под помостом оставляем высоту рельефа (помост — коллизия над головой не мешает).
        GlobalPosition = new Vector3(cx, y, cz);
        Velocity = Vector3.Zero;
    }

    // ===== Поражение, отступление, побег =====

    private void CaptainOnLethal(string source, string ability)
    {
        if (_captain == null || _captainFightOver) return;
        // Полководец региона: не бежит, не выживает после летального удара — погибает со 100% шансом.
        if (_captain.IsWarlord)
        {
            if (_retreating) CaptainDie("добит при отступлении", ability);
            else if (source == "devour") CaptainDie("съеден живьём", "devour");
            else CaptainDie(KilledByPlayer ? (source == "melee" ? "убит в бою" : "убит способностью") : "пал в свалке", ability);
            return;
        }
        if (_retreating)
        {
            CaptainDie("добит при отступлении", ability);
            return;
        }
        if (source == "devour")
        {
            CaptainDie("съеден живьём", "devour");
            return;
        }
        if (CaptainRules.PreventsDeath(_captain, source) && !_lastStandUsed)
        {
            _lastStandUsed = true;
            Health = Math.Max(1, _captainMaxHealth * 0.25);
            _game.Hud.PushMessage($"{_captain.Name}: «Последний рубеж»! Он не падает!", Palette.Hex("#ffd98a"), 2.0f);
            FxRing.Spawn(_game.WorldRoot, GlobalPosition, 2.4f, Palette.Hex("#ffd98a"), 0.4f);
            return;
        }
        if (_game.Nemesis != null && _game.Nemesis.RollSurvival(_captain.Id, source))
        {
            StartRetreat();
            return;
        }
        CaptainDie(KilledByPlayer ? (source == "melee" ? "убит в бою" : "убит способностью") : "пал в схватке", ability);
    }

    private void StartRetreat()
    {
        EscapedByPlayer = KilledByPlayer;
        _retreating = true;
        _state = EnemyState.Chase;
        _aggro = false;
        _comboLeft = 0;
        _shieldHp = 0f;
        _shieldTimer = 0f;
        Health = Math.Max(Health, _captainMaxHealth * 0.18);
        _retreatTimer = 0f;
        _retreatDuration = 10f;
        PlayerController player = _game.Player;
        if (_camp != null)
        {
            _retreatTarget = RegionLayouts.Current.CampLocalToWorld(_camp, new Vector3(0f, 0f, ForestLayout.PalisadeRadius + 4f));
        }
        else
        {
            Vector3 away = _foeTarget != null && IsInstanceValid(_foeTarget) && _foeTarget.IsAlive
                ? GlobalPosition - _foeTarget.GlobalPosition
                : (player != null ? GlobalPosition - player.GlobalPosition : Forward());
            away.Y = 0;
            if (away.LengthSquared() < 0.01f) away = new Vector3(0f, 0f, 1f);
            away = away.Normalized();
            Vector3 target = GlobalPosition + away * 38f;
            var (cx, cz) = RegionLayouts.Current.ClampPlayable(target.X, target.Z, 1.5f);
            if (RegionLayouts.Current.Height(cx, cz) < RegionLayouts.Current.WaterY + 0.2f) { cx = GlobalPosition.X; cz = GlobalPosition.Z; }
            _retreatTarget = new Vector3(cx, 0f, cz);
        }
        _game.Hud.PushMessage($"{_captain.Name} отступает!", Palette.Hex("#ff8a5c"), 2.2f);
        Speak("retreat");
        FxRing.Spawn(_game.WorldRoot, GlobalPosition, 1.8f, Palette.Hex("#ff8a5c"), 0.35f);
    }

    private void TickRetreat(PlayerController player, float dt)
    {
        _retreatTimer += dt;
        Vector3 to = _retreatTarget - GlobalPosition;
        to.Y = 0;
        float flat = to.Length();
        if (flat <= 2.4f || _retreatTimer >= _retreatDuration)
        {
            CaptainEscape();
            return;
        }
        Vector3 dir = flat > 0.01f ? to / flat : Forward();
        FaceDirection(dir, dt, 8f);
        float speed = (float)Def.MoveSpeed * (float)CaptainRules.RetreatSpeedMult(_captain) * (_slowTimer > 0f ? _slowMult : 1f) * 1.18f;
        Vector3 moveDir = _camp != null ? NavigateDirection(_retreatTarget, dir) : dir;
        GravityAndSlide(moveDir * speed, dt, true);
    }

    private void CaptainEscape()
    {
        if (_captainFightOver) return;
        _captainFightOver = true;
        _retreating = false;
        _aggro = false;
        _state = EnemyState.Dead;
        Velocity = Vector3.Zero;
        if (_collider != null) _collider.SetDeferred(CollisionShape3D.PropertyName.Disabled, true);
        _game.OnCaptainEscaped(this);
        QueueFree();
    }

    private void CaptainDie(string cause, string ability)
    {
        if (_captainFightOver) return;
        _captainFightOver = true;
        _captainDeathCause = cause;
        _captainDeathAbility = ability;
        _retreating = false;
        _comboLeft = 0;
        Die();
    }

    public string CaptainDeathCause => _captainDeathCause;
    public string CaptainDeathAbility => _captainDeathAbility;

    /// <summary>Лечение телохранителя/союзника (доля от максимума).</summary>
    public void HealFraction(double fraction)
    {
        if (!IsAlive) return;
        Health = Math.Min(MaxHealth, Health + MaxHealth * fraction);
    }

    public bool IsBuffed => _hasteTimer > 0.5f || _damageBuffTimer > 0.5f;

    /// <summary>Отладочная установка HP капитана (для тестов/скриншотов).</summary>
    public void DebugSetHealth(double hp) => Health = Math.Max(1, Math.Min(MaxHealth, hp));

    // ===== Активные битвы между участниками событий (схватки за лагерь, распри, вызовы держателям) =====

    /// <summary>Выбор противника из противоположной стороны события (капитаны — приоритетная цель).</summary>
    private Enemy PickFoe(float dt)
    {
        if (_foeTarget != null)
        {
            if (!IsInstanceValid(_foeTarget) || !_foeTarget.IsAlive || _foeTarget.Dormant || !_foeTarget.InEventBattle || _foeTarget.Faction == 0 || _foeTarget.Faction == Faction)
            {
                _foeTarget = null;
            }
        }
        if (_foeTarget != null && _foeTarget.GlobalPosition.DistanceTo(GlobalPosition) < 46f) return _foeTarget;
        _foeScanTimer -= dt;
        if (_foeTarget != null && _foeScanTimer > 0f) return _foeTarget;
        _foeScanTimer = 0.35f;
        Enemy best = null;
        float bestD = float.MaxValue;
        foreach (Enemy e in _game.Enemies)
        {
            if (e == null || ReferenceEquals(e, this) || !e.IsAlive || e.Dormant || !e.InEventBattle) continue;
            if (e.Faction == 0 || e.Faction == Faction) continue;
            float d = Mathf.Abs(e.GlobalPosition.X - GlobalPosition.X) + Mathf.Abs(e.GlobalPosition.Z - GlobalPosition.Z);
            if (e.IsCaptain) d -= 3f;
            if (d < bestD)
            {
                bestD = d;
                best = e;
            }
        }
        _foeTarget = best;
        return _foeTarget;
    }

    // --- Рядовые телохранители ---

    private void TickFoeBattle(Enemy foe, float dt)
    {
        if (foe == null || !IsInstanceValid(foe) || !foe.IsAlive || foe.Dormant)
        {
            _foeTarget = null;
            _state = EnemyState.Chase;
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        _pressureTimer += dt;
        var t = new CombatTarget { Foe = foe };
        if (_state == EnemyState.Stagger)
        {
            _staggerTimer -= dt;
            if (_staggerTimer <= 0f) _state = EnemyState.Chase;
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_state == EnemyState.Windup)
        {
            TickRegularWindup(t, true, dt);
            return;
        }
        if (_state == EnemyState.Recover)
        {
            TickRegularRecover(t, true, dt);
            return;
        }
        if (_state == EnemyState.Blocking)
        {
            TickRegularBlocking(t, true, dt);
            return;
        }
        _state = EnemyState.Chase;
        TickRegularNeutral(t, true, dt);
    }

    // --- Капитаны ---

    private bool TryTickCaptainFoeBattle(PlayerController player, float dt)
    {
        if (!InEventBattle || Faction == 0 || _playerHostileTimer > 0f) return false;
        Enemy foe = PickFoe(dt);
        if (foe == null) return false;
        _pressureTimer += dt;
        var t = new CombatTarget { Foe = foe };
        TickCaptainEngage(t, true, dt);
        return true;
    }
}
