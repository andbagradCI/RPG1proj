using System;
using System.Linq;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>
/// РћР±С‰Р°СЏ Р±РѕРµРІР°СЏ Р»РѕРіРёРєР° РІСЂР°РіРѕРІ: РІС‹Р±РѕСЂ РґРёСЃС‚Р°РЅС†РёРё Рё СЃС‚СЂРµР№С„, СЃРµСЂРёРё Рё СЃРїРµС†РёР°Р»СЊРЅС‹Рµ РїСЂРёС‘РјС‹,
/// СЂРµР°РєС‚РёРІРЅС‹Р№ Р±Р»РѕРє СЃ Р·Р°РґРµСЂР¶РєРѕР№/РѕС€РёР±РєРѕР№ РЅР°РїСЂР°РІР»РµРЅРёСЏ Рё СЂРёРїРѕСЃС‚РѕРј, РґР°РІР»РµРЅРёРµ РІ СЃС‚С‹С‡РєР°С… РІСЂР°Рі-РїСЂРѕС‚РёРІ-РІСЂР°РіР°.
/// </summary>
public partial class Enemy
{
    /// <summary>Р¦РµР»СЊ Р±РѕСЏ: РёРіСЂРѕРє РёР»Рё РґСЂСѓРіРѕР№ РІСЂР°Рі (РІ СЃРѕР±С‹С‚РёР№РЅРѕР№ СЃС…РІР°С‚РєРµ).</summary>
    private sealed class CombatTarget
    {
        public PlayerController Player;
        public Enemy Foe;
        public bool IsPlayer => Player != null;
        public bool Valid => IsPlayer
            ? Player != null && Player.State != PlayerState.Dead
            : Foe != null && GodotObject.IsInstanceValid(Foe) && Foe.IsAlive && !Foe.Dormant;
        public Vector3 Pos => IsPlayer
            ? Player.GlobalPosition
            : (Foe != null && GodotObject.IsInstanceValid(Foe) ? Foe.GlobalPosition : Vector3.Zero);
        public Vector3 Vel => IsPlayer
            ? Player.Velocity
            : (Foe != null && GodotObject.IsInstanceValid(Foe) ? Foe.Velocity : Vector3.Zero);
        public bool IsAttackingMelee => IsPlayer
            ? Player.State == PlayerState.Attack
            : Foe != null && GodotObject.IsInstanceValid(Foe) && Foe.IsAlive && Foe.IsWindingUp && !Foe._windupIsRanged && !Foe._windupIsNet;

        public bool TryGetMeleeThreat(out AttackDirection dir)
        {
            if (IsPlayer)
            {
                if (Player.State == PlayerState.Attack)
                {
                    dir = Player.ActiveDirection;
                    return true;
                }
            }
            else if (Foe != null && GodotObject.IsInstanceValid(Foe) && Foe.IsAlive && Foe.IsWindingUp && !Foe._windupIsRanged && !Foe._windupIsNet)
            {
                dir = Foe.WindupDirection;
                return true;
            }
            dir = AttackDirection.Thrust;
            return false;
        }
    }

    // ===== Р”РѕРїРѕР»РЅРёС‚РµР»СЊРЅС‹Рµ Р±РѕРµРІС‹Рµ С‚Р°Р№РјРµСЂС‹ Рё СЃРѕСЃС‚РѕСЏРЅРёРµ =====
    private float _specialCd1;
    private float _specialCd2;
    private float _specialCd3;
    private float _dashCd;
    private float _blinkCd;
    private float _blockReactCd;
    private bool _reactArmed;
    private float _reactTimer;
    private AttackDirection _reactDir = AttackDirection.Left;
    private bool _reactTargetIsPlayer = true;
    private bool _blockFromReaction;
    private bool _blockTargetIsPlayer = true;
    private float _evadeTimer;
    private Vector3 _evadeDir;
    private bool _evadeCounterArmed;
    private float _withdrawTimer;
    private Vector3 _withdrawDir;
    private float _spacingTimer;
    private float _spacingBack = 0.5f;
    private float _spacingSide = 1f;
    private float _staminaIdleTimer = 10f;
    private float _pressureTimer;
    private float _strafeSwitchTimer;
    private float _combatSeed;
    private float _strafePhase;

    // РџР°СЂР°РјРµС‚СЂС‹ С‚РµРєСѓС‰РµРіРѕ Р·Р°РјР°С…Р° (РѕР±С‹С‡РЅС‹Рµ РІСЂР°РіРё Рё РєР°РїРёС‚Р°РЅС‹).
    private double _windupDmgMult = 1.0;
    private double _windupStaggerMult = 1.0;
    private double _windupGuardBreakMult = 1.0;
    private float _windupRangeBonus;
    private float _windupLunge;
    private float _windupKnockback;
    private float _windupExtraStagger;
    private float _windupRecover = 0.38f;
    private float _windupBurstExtra;
    private float _comboWindup2 = 0.35f;
    private double _comboDmg2 = 0.85;
    private string _attackActionRu = "";
    private bool _windupTargetsFoe;
    private Enemy _windupFoeTarget;
    private bool _combatTargetIsFoe;
    private Enemy _combatTargetFoe;
    private Enemy _incomingAttackerEnemy;
    private bool _recoverWasAttack;
    private bool _recoverMissed;
    private bool _recoverWasRanged;

    // РЎРµСЂРёСЏ РІС‹СЃС‚СЂРµР»РѕРІ (РґРІРѕР№РЅРѕР№ РІС‹СЃС‚СЂРµР» Р»СѓС‡РЅРёРєР°) Рё СЃР»СѓР¶РµР±РЅС‹Рµ РїРѕР»СЏ.
    private int _burstLeft;
    private float _burstTimer;
    private bool _burstIsFoe;
    private Enemy _burstFoe;
    private double _burstDamage;
    private string _burstKind = "arrow";
    private float _burstSpeed = 16f;
    private float _burstLead = 0.6f;

    private void InitCombatState()
    {
        _specialCd1 = 0.8f + _rng.Randf() * 1.5f;
        _specialCd2 = 1.4f + _rng.Randf() * 1.6f;
        _specialCd3 = 1.2f + _rng.Randf() * 1.5f;
        _dashCd = 1.2f + _rng.Randf() * 1.4f;
        _blinkCd = 2.0f + _rng.Randf() * 2.0f;
        _strafeSwitchTimer = 1.4f + _rng.Randf() * 1.6f;
        _staminaIdleTimer = 10f;
        _combatSeed = _rng.Randf();
        _strafePhase = _rng.Randf() * Mathf.Tau;
        _spacingSide = _strafeDir;
        ResetCombatTransients();
    }

    private void ResetCombatTransients()
    {
        _reactArmed = false;
        _reactTimer = 0f;
        _blockReactCd = 0f;
        _blockFromReaction = false;
        _blockTargetIsPlayer = true;
        _evadeTimer = 0f;
        _evadeDir = Vector3.Zero;
        _evadeCounterArmed = false;
        _withdrawTimer = 0f;
        _withdrawDir = Vector3.Zero;
        _spacingTimer = 0f;
        _spacingBack = 0.5f;
        _spacingSide = _strafeDir;
        _burstLeft = 0;
        _burstTimer = 0f;
        _burstFoe = null;
        _pressureTimer = 0f;
        _recoverWasAttack = false;
        _recoverMissed = false;
        _recoverWasRanged = false;
        _windupTargetsFoe = false;
        _windupFoeTarget = null;
        _combatTargetIsFoe = false;
        _combatTargetFoe = null;
        _incomingAttackerEnemy = null;
        _combosReset();
    }

    private void _combosReset()
    {
        _comboLeft = 0;
        _windupDmgMult = 1.0;
        _windupStaggerMult = 1.0;
        _windupGuardBreakMult = 1.0;
        _windupRangeBonus = 0f;
        _windupLunge = 0f;
        _windupKnockback = 0f;
        _windupExtraStagger = 0f;
        _windupRecover = 0.38f;
        _windupBurstExtra = 0f;
        _attackActionRu = "";
    }

    private void TickCombatTimers(float dt)
    {
        _specialCd1 = Mathf.Max(0f, _specialCd1 - dt);
        _specialCd2 = Mathf.Max(0f, _specialCd2 - dt);
        _specialCd3 = Mathf.Max(0f, _specialCd3 - dt);
        _dashCd = Mathf.Max(0f, _dashCd - dt);
        _blinkCd = Mathf.Max(0f, _blinkCd - dt);
        _blockReactCd = Mathf.Max(0f, _blockReactCd - dt);
        if (!_retreating)
        {
            _staminaIdleTimer += dt;
            if (_state != EnemyState.Blocking && _state != EnemyState.Windup && _staminaIdleTimer > 0.8f && Stamina < MaxStamina)
            {
                Stamina = Math.Min(MaxStamina, Stamina + 14.0 * dt);
            }
        }
        TickBurst(dt);
    }

    private static Vector3 FlatPerp(Vector3 dir) => new Vector3(-dir.Z, 0f, dir.X);

    /// <summary>Во время штурма цитадели враги не привязаны к 27-метровому поводку и не теряют цель.</summary>
    private float AssaultLeash(float normal) => InAssault ? 90f : normal;

    /// <summary>Удерживает участника штурма внутри арены цитадели (за «швом»).</summary>
    private void ClampToAssaultArena()
    {
        if (_game == null || !_game.IsAssaultActive || !InAssault) return;
        Vector3 p = GlobalPosition;
        var (x, z) = _game.ClampAssaultArena(p, 1.1f);
        if (x != p.X || z != p.Z)
        {
            p.X = x;
            p.Z = z;
            GlobalPosition = p;
        }
    }

    private void GetTargetMetrics(CombatTarget t, out float dist, out Vector3 dir, out float dy, out bool sameLevel)
    {
        Vector3 pos = t.Pos;
        Vector3 to = pos - GlobalPosition;
        to.Y = 0f;
        dist = to.Length();
        dir = dist > 0.001f ? to / dist : Vector3.Zero;
        dy = pos.Y - GlobalPosition.Y;
        bool selfUpper = InFort(GlobalPosition) && GlobalPosition.Y > UpperDeckY;
        bool targetUpper = InFort(pos) && pos.Y > UpperDeckY;
        sameLevel = selfUpper == targetUpper;
    }

    private void SetTargetContext(CombatTarget t)
    {
        _combatTargetIsFoe = t != null && !t.IsPlayer;
        _combatTargetFoe = t != null && !t.IsPlayer ? t.Foe : null;
    }

    private CombatTarget ResolveWindupTarget()
    {
        if (_windupTargetsFoe)
        {
            Enemy f = _windupFoeTarget;
            if (f != null && IsInstanceValid(f) && f.IsAlive && !f.Dormant) return new CombatTarget { Foe = f };
            return new CombatTarget();
        }
        PlayerController p = _game.Player;
        if (p != null && p.State != PlayerState.Dead) return new CombatTarget { Player = p };
        return new CombatTarget();
    }

    private float PressureBonus => Mathf.Clamp((_pressureTimer - 3.0f) / 5.0f, 0f, 1f);
    private bool PressureAggro => _pressureTimer > 3.2f;

    private void NotifyBattleDamage()
    {
        if (EventId < 0 || _game == null) return;
        foreach (Enemy e in _game.Enemies)
        {
            if (e != null && e.EventId == EventId) e._pressureTimer = 0f;
        }
    }

    private double GetAttackDamage(double mult)
    {
        double dmg = Def.Damage * mult * RegionDamageMult;
        if (_damageBuffTimer > 0f) dmg *= 1.2;
        if (_windupTargetsFoe) dmg *= 1.1 * (1.0 + 0.25 * PressureBonus);
        return dmg;
    }

    /// <summary>Магический урон по площади от врага-капитана другому врагу (не от игрока).</summary>
    private void ApplyFoeAbilityDamage(double amount, float stagger, bool magic, string source)
    {
        if (_state == EnemyState.Dead || Dormant) return;
        double applied = ApplyIncomingDamage(amount, magic, string.IsNullOrEmpty(source) ? "enemy_magic" : source, false);
        if (_state == EnemyState.Dead || _retreating) return;
        if (applied > 0 && stagger > 0f) ApplyStaggerHit(stagger, source);
    }

    // ===== Р РµР°РєС‚РёРІРЅС‹Р№ Р±Р»РѕРє, СѓРєР»РѕРЅРµРЅРёРµ Рё СЂРёРїРѕСЃС‚ =====

    private float BlockReactDelay()
    {
        if (_captain != null)
        {
            return _captain.Archetype switch
            {
                CaptainArchetype.Knight => 0.15f,
                CaptainArchetype.Duelist => 0.20f,
                _ => 0.28f,
            };
        }
        return Def.Id switch
        {
            "shieldman" => 0.12f,
            "woodcutter" => 0.27f,
            "spearman" => 0.24f,
            "fanatic" => 0.28f,
            "netter" => 0.28f,
            "archer" => 0.30f,
            "acolyte" => 0.30f,
            _ => 0.25f,
        };
    }

    private float BlockReactChance()
    {
        float chance;
        if (_captain != null)
        {
            chance = _captain.Archetype switch
            {
                CaptainArchetype.Knight => 0.70f,
                CaptainArchetype.Duelist => 0.35f,
                CaptainArchetype.Ranger => 0.10f,
                CaptainArchetype.Mage => 0.10f,
                CaptainArchetype.Priest => 0.12f,
                _ => 0.15f,
            };
            chance += (float)CaptainRules.BlockChanceBonus(_captain);
            if (_captain.Archetype == CaptainArchetype.Knight && _captainMaxHealth > 0 && Health / _captainMaxHealth < 0.40) chance += 0.35f;
        }
        else
        {
            chance = Def.Id switch
            {
                "shieldman" => 0.75f,
                "woodcutter" => 0.20f,
                "spearman" => 0.25f,
                "fanatic" => 0.15f,
                "netter" => 0.15f,
                "archer" => 0.08f,
                "acolyte" => 0.08f,
                _ => 0.15f,
            };
        }
        if (Stamina < 15) chance *= 0.5f;
        return Mathf.Clamp(chance, 0f, 0.95f);
    }

    private float BlockEvadeChance()
    {
        if (_captain != null)
        {
            return _captain.Archetype switch
            {
                CaptainArchetype.Duelist => 0.28f,
                CaptainArchetype.Knight => 0.08f,
                CaptainArchetype.Ranger => 0.22f,
                CaptainArchetype.Mage => 0.22f,
                CaptainArchetype.Priest => 0.22f,
                _ => 0.10f,
            };
        }
        return Def.Id switch
        {
            "shieldman" => 0.08f,
            "woodcutter" => 0.22f,
            "spearman" => 0.28f,
            "fanatic" => 0.30f,
            "netter" => 0.25f,
            "archer" => 0.35f,
            "acolyte" => 0.35f,
            _ => 0.20f,
        };
    }

    private float BlockMisreadChance()
    {
        if (_captain != null)
        {
            return _captain.Archetype is CaptainArchetype.Knight or CaptainArchetype.Duelist ? 0.20f : 0.28f;
        }
        return Def.Id switch
        {
            "shieldman" => 0.22f,
            "fanatic" => 0.35f,
            "woodcutter" => 0.30f,
            "spearman" => 0.25f,
            _ => 0.30f,
        };
    }

    private float RiposteChance()
    {
        if (_captain != null)
        {
            return _captain.Archetype switch
            {
                CaptainArchetype.Duelist => 0.60f,
                CaptainArchetype.Knight => 0.50f,
                CaptainArchetype.Ranger => 0.20f,
                CaptainArchetype.Mage => 0.15f,
                CaptainArchetype.Priest => 0.20f,
                _ => 0.30f,
            };
        }
        return Def.Id switch
        {
            "shieldman" => 0.45f,
            "woodcutter" => 0.25f,
            "spearman" => 0.40f,
            "fanatic" => 0.30f,
            "netter" => 0.20f,
            "archer" => 0.15f,
            "acolyte" => 0.15f,
            _ => 0.25f,
        };
    }

    private bool TryReactiveDefense(CombatTarget t, bool foeMode, float dt, float dist, Vector3 dir, bool allowEvade)
    {
        bool seen = false;
        AttackDirection threatDir = AttackDirection.Thrust;
        if (t.Valid && dist <= 3.8f && t.TryGetMeleeThreat(out threatDir))
        {
            float facing = Forward().Dot(dir);
            if (facing >= Mathf.Cos(Mathf.DegToRad(82f))) seen = true;
        }
        if (!seen)
        {
            _reactArmed = false;
            _reactTimer = 0f;
            return false;
        }

        if (!_reactArmed || _reactTargetIsPlayer != t.IsPlayer)
        {
            _reactArmed = true;
            _reactTimer = 0f;
            _reactTargetIsPlayer = t.IsPlayer;
        }
        _reactDir = threatDir;
        _reactTimer += dt;
        if (_reactTimer < BlockReactDelay()) return false;

        _reactArmed = false;
        _reactTimer = 0f;
        bool enraged = foeMode && PressureAggro;
        float chance = BlockReactChance() * (enraged ? 0.55f : 1f);
        if (_blockReactCd <= 0f && _rng.Randf() < chance)
        {
            EnterReactiveBlock(_reactDir, t.IsPlayer);
            return true;
        }

        _blockReactCd = 0.45f + _rng.Randf() * 0.35f;
        if (allowEvade && !enraged && _rng.Randf() < BlockEvadeChance())
        {
            BeginEvade(t, dir);
        }
        return false;
    }

    private AttackDirection PickWrongDirection(AttackDirection correct)
    {
        AttackDirection[] others = AttackDirectionInfo.All.Where(d => d != correct).ToArray();
        if (others.Length == 0) return correct;
        return others[_rng.RandiRange(0, others.Length - 1)];
    }

    private void EnterReactiveBlock(AttackDirection threatDir, bool targetIsPlayer)
    {
        AttackDirection chosen = threatDir;
        if (_rng.Randf() < BlockMisreadChance()) chosen = PickWrongDirection(threatDir);
        _state = EnemyState.Blocking;
        _blockDir = chosen;
        _blockTimer = 0.45f + _rng.Randf() * 0.45f;
        _blockSwitchTimer = 0.35f + _rng.Randf() * 0.15f;
        _blockFromReaction = true;
        _blockTargetIsPlayer = targetIsPlayer;
        _evadeTimer = 0f;
        _blockCycleTimer = Mathf.Max(_blockCycleTimer, 0.8f);
    }

    private void BeginEvade(CombatTarget t, Vector3 dir)
    {
        _evadeTimer = 0.30f + _rng.Randf() * 0.12f;
        Vector3 side = FlatPerp(dir) * _strafeDir;
        Vector3 back = -dir;
        _evadeDir = (back * 0.55f + side).Normalized();
        _evadeCounterArmed = _captain != null && _captain.Archetype == CaptainArchetype.Duelist;
    }

    private void TickEvadeMove(CombatTarget t, bool foeMode, float speed, float dt)
    {
        _evadeTimer -= dt;
        Vector3 dir = _evadeDir;
        if (dir.LengthSquared() < 0.0001f) dir = -Forward();
        Vector3 mv = dir * speed * 1.35f;
        if (!foeMode) mv = ClampMoveToHome(mv, AssaultLeash(27f));
        if (InFort(GlobalPosition) && GlobalPosition.Y > UpperDeckY && _camp != null) mv = RestrictUpperDeckMove(mv);
        mv = AddSeparation(mv);
        FaceDirection(dir, dt, 9f);
        GravityAndSlide(mv, dt, true);
        if (_evadeTimer <= 0f)
        {
            _evadeTimer = 0f;
            if (_evadeCounterArmed && _captain != null && _captain.Archetype == CaptainArchetype.Duelist && t.Valid)
            {
                GetTargetMetrics(t, out float dist, out Vector3 to, out _, out _);
                if (dist <= (float)Def.AttackRange + 0.85f)
                {
                    SetTargetContext(t);
                    _evadeDir = Vector3.Zero;
                    _tacticCd3 = Mathf.Max(_tacticCd3, 1.0f);
                    _comboLeft = 0;
                    BeginCaptainAction(TacticDuelistThrust, AttackDirection.Thrust, 0.26f, false, false, "РљРѕРЅС‚СЂР°С‚Р°РєР°");
                }
            }
            _evadeCounterArmed = false;
        }
    }

    private void TickBlockCore(CombatTarget t, float dt)
    {
        GetTargetMetrics(t, out float dist, out Vector3 dir, out _, out _);
        FaceDirection(dir, dt, 4f);
        _blockTimer -= dt;
        _blockSwitchTimer -= dt;
        if (_blockSwitchTimer <= 0f)
        {
            _blockSwitchTimer = 0.35f + _rng.Randf() * 0.15f;
            AttackDirection nd = AttackDirection.Thrust;
            bool hasThreat = t.Valid && dist <= 4.4f && t.IsPlayer == _blockTargetIsPlayer && t.TryGetMeleeThreat(out nd);
            if (_blockFromReaction)
            {
                // РџРµСЂРµС‡РёС‚С‹РІР°РµРј РЅР°РїСЂР°РІР»РµРЅРёРµ Р·Р°РјР°С…Р°, РїРѕРєР° С†РµР»СЊ РїСЂРѕРґРѕР»Р¶Р°РµС‚ Р·Р°РјР°С….
                if (hasThreat) _blockDir = nd;
            }
            else if (hasThreat)
            {
                _blockDir = nd;
            }
            else
            {
                _blockDir = PickDirection();
            }
        }
        GravityAndSlide(Vector3.Zero, dt, true);
        if (_blockTimer <= 0f)
        {
            _state = EnemyState.Chase;
            _blockCycleTimer = 0.7f;
            _blockReactCd = Mathf.Max(_blockReactCd, 0.4f + _rng.Randf() * 0.4f);
            _blockFromReaction = false;
        }
    }

    private Enemy FindRiposteFoe()
    {
        if (_game == null) return null;
        Enemy best = null;
        float bestD = float.MaxValue;
        foreach (Enemy e in _game.Enemies)
        {
            if (e == null || ReferenceEquals(e, this) || !e.IsAlive || e.Dormant) continue;
            if (e.Faction == 0 || e.Faction == Faction) continue;
            if (!e.IsWindingUp) continue;
            Vector3 d = e.GlobalPosition - GlobalPosition;
            d.Y = 0f;
            float dist = d.Length();
            if (dist > (float)Def.AttackRange + 1.2f) continue;
            if (dist < bestD) { bestD = dist; best = e; }
        }
        return best;
    }

    private void TryRiposteAfterBlock(bool fromPlayer, AttackDirection attackDir)
    {
        if (_state != EnemyState.Blocking || _captainFightOver) return;
        if (_rng.Randf() >= RiposteChance()) return;
        Enemy attackerFoe = null;
        Vector3 targetPos;
        if (fromPlayer)
        {
            PlayerController p = _game.Player;
            if (p == null || p.State == PlayerState.Dead) return;
            targetPos = p.GlobalPosition;
        }
        else
        {
            attackerFoe = _incomingAttackerEnemy;
            if (attackerFoe == null || !IsInstanceValid(attackerFoe) || !attackerFoe.IsAlive || attackerFoe.Dormant) attackerFoe = FindRiposteFoe();
            if (attackerFoe == null) return;
            targetPos = attackerFoe.GlobalPosition;
        }
        Vector3 to = targetPos - GlobalPosition;
        to.Y = 0f;
        float dist = to.Length();
        if (dist > (float)Def.AttackRange + 1.1f) return;
        if (Mathf.Abs(targetPos.Y - GlobalPosition.Y) > 1.9f) return;
        Vector3 dir = dist > 0.001f ? to / dist : Forward();
        FaceDirection(dir, 1f, 20f);
        _evadeTimer = 0f;
        _reactArmed = false;
        _spacingTimer = 0f;
        _blockTimer = 0f;
        _blockFromReaction = false;
        _combatTargetIsFoe = !fromPlayer;
        _combatTargetFoe = attackerFoe;
        _combosReset();
        if (_captain != null)
        {
            int tactic = _captain.Archetype == CaptainArchetype.Duelist ? TacticDuelistThrust : TacticMelee;
            AttackDirection rdir = _captain.Archetype == CaptainArchetype.Duelist ? AttackDirection.Thrust : PickRiposteDir(attackDir);
            BeginCaptainAction(tactic, rdir, 0.28f, false, false, "Р РёРїРѕСЃС‚");
        }
        else
        {
            StartAttack(PickRiposteDir(attackDir), 0.30f, false, false, 1.05, 1.1, 1.1, 0.45f, 0f, 0f, 0.08f, "Р РёРїРѕСЃС‚", 0, 0f, 0f);
        }
    }

    private AttackDirection PickRiposteDir(AttackDirection incoming)
    {
        if (_captain != null && _captain.Archetype == CaptainArchetype.Knight)
        {
            return incoming == AttackDirection.Overhead ? AttackDirection.Left : AttackDirection.Overhead;
        }
        return PickDirection();
    }

    // ===== РЎС‚Р°СЂС‚ Р·Р°РјР°С…Р° СЃ РїР°СЂР°РјРµС‚СЂР°РјРё РїСЂРёС‘РјР° =====

    private void StartAttack(AttackDirection dir, float windup, bool ranged, bool net,
        double dmgMult = 1.0, double staggerMult = 1.0, double guardBreakMult = 1.0,
        float rangeBonus = 0f, float lunge = 0f, float knockback = 0f, float extraStagger = 0f,
        string actionRu = "", int combo = 0, float comboWindup2 = 0.35f, double comboDmg2 = 0.85)
    {
        _pendingDir = dir;
        _windup = Mathf.Max(0.15f, windup);
        _windupTimer = 0f;
        _windupIsRanged = ranged;
        _windupIsNet = net;
        _windupDmgMult = dmgMult;
        _windupStaggerMult = staggerMult;
        _windupGuardBreakMult = guardBreakMult;
        _windupRangeBonus = rangeBonus;
        _windupLunge = lunge;
        _windupKnockback = knockback;
        _windupExtraStagger = extraStagger;
        _windupRecover = 0.38f;
        _windupBurstExtra = 0f;
        _attackActionRu = actionRu ?? "";
        _comboLeft = Mathf.Max(0, combo);
        _comboWindup2 = comboWindup2;
        _comboDmg2 = comboDmg2;
        _windupTargetsFoe = _combatTargetIsFoe;
        _windupFoeTarget = _combatTargetFoe;
        _state = EnemyState.Windup;
    }

    private void ArmSpacingAfterAttack(bool missed, bool ranged)
    {
        float dur = 0.55f + _rng.Randf() * 0.35f;
        if (missed) dur += 0.35f;
        _spacingTimer = Mathf.Max(_spacingTimer, dur);
        _spacingBack = ranged ? 0.25f : (missed ? 0.9f : 0.6f);
        _spacingSide = _rng.Randf() > 0.5f ? 1f : -1f;
    }

    // ===== РћР±С‰РёРµ РїРѕРјРѕС‰РЅРёРєРё РїРѕР·РёС†РёРѕРЅРёСЂРѕРІР°РЅРёСЏ =====

    private bool AreAlliesForSpacing(Enemy e)
    {
        if (Faction != 0 && e.Faction != 0) return Faction == e.Faction;
        if (Faction == 0 && e.Faction != 0) return e.IsBodyguard && e.Leader == this;
        if (Faction != 0 && e.Faction == 0) return false;
        if (e.Leader == this || Leader == e) return true;
        return !string.IsNullOrEmpty(CampId) && e.CampId == CampId;
    }

    private Vector3 AddSeparation(Vector3 move)
    {
        if (_game == null) return move;
        Vector3 push = Vector3.Zero;
        foreach (Enemy e in _game.Enemies)
        {
            if (e == null || ReferenceEquals(e, this) || !e.IsAlive || e.Dormant) continue;
            if (!AreAlliesForSpacing(e)) continue;
            Vector3 d = GlobalPosition - e.GlobalPosition;
            d.Y = 0f;
            float dist = d.Length();
            if (dist >= 1.2f) continue;
            if (dist < 0.05f)
            {
                d = new Vector3(_strafeDir, 0f, _strafePhase * 0.1f);
                dist = Mathf.Max(0.05f, d.Length());
            }
            push += d / dist * (1.2f - dist);
        }
        if (push.LengthSquared() < 0.0001f) return move;
        float sp = move.Length();
        if (sp < 0.01f) return push.Normalized() * Mathf.Min(1.4f, push.Length() * 2.2f);
        Vector3 combined = move + push * (sp * 0.75f);
        return combined.LengthSquared() > 0.0001f ? combined.Normalized() * sp : move;
    }

    private Vector3 ClampMoveToHome(Vector3 move, float leash)
    {
        if (move.LengthSquared() < 0.0001f) return move;
        float distNow = FlatDist(GlobalPosition, _home);
        if (distNow < leash - 0.3f) return move;
        Vector3 toHome = _home - GlobalPosition;
        toHome.Y = 0f;
        if (toHome.LengthSquared() < 0.0001f) return move;
        Vector3 outward = -toHome.Normalized();
        float outComp = move.Dot(outward);
        if (outComp <= 0f) return move;
        Vector3 tangent = move - outward * outComp;
        if (tangent.LengthSquared() < 0.01f)
        {
            Vector3 side = new Vector3(-toHome.Z, 0f, toHome.X).Normalized() * _strafeDir;
            return side * move.Length();
        }
        return tangent.Normalized() * move.Length();
    }

    private Vector3 LeashAnchor(CombatTarget t, bool foeMode, out float radius)
    {
        if (foeMode)
        {
            radius = 15f;
            if (t != null && t.Foe != null && IsInstanceValid(t.Foe)) return t.Foe.GlobalPosition;
            return _home;
        }
        radius = InAssault ? 90f : (_camp != null ? 17f : 18f);
        return _home;
    }

    private Vector3 ClampMoveToAnchor(Vector3 move, Vector3 anchor, float leash)
    {
        if (move.LengthSquared() < 0.0001f) return move;
        float distNow = FlatDist(GlobalPosition, anchor);
        if (distNow < leash - 0.3f) return move;
        Vector3 toAnchor = anchor - GlobalPosition;
        toAnchor.Y = 0f;
        if (toAnchor.LengthSquared() < 0.0001f) return move;
        Vector3 outward = -toAnchor.Normalized();
        float outComp = move.Dot(outward);
        if (outComp <= 0f) return move;
        Vector3 tangent = move - outward * outComp;
        if (tangent.LengthSquared() < 0.01f)
        {
            Vector3 side = new Vector3(-toAnchor.Z, 0f, toAnchor.X).Normalized() * _strafeDir;
            return side * move.Length();
        }
        return tangent.Normalized() * move.Length();
    }

    private bool OnUpperDeckPoint(Vector3 world, bool avoidTent = false)
    {
        if (_camp == null) return true;
        Vector3 l = RegionLayouts.Current.WorldToCampLocal(_camp, world);
        const float m = 0.35f;
        bool deck = Mathf.Abs(l.X) <= ForestLayout.DeckHalfWidth - m && l.Z >= ForestLayout.DeckMinZ + m && l.Z <= ForestLayout.DeckMaxZ - m;
        bool side = ((l.X >= ForestLayout.SidePlatformInnerX - m && l.X <= ForestLayout.SidePlatformOuterX + m)
                     || (l.X <= -ForestLayout.SidePlatformInnerX + m && l.X >= -ForestLayout.SidePlatformOuterX - m))
                    && l.Z >= ForestLayout.SidePlatformMinZ - m && l.Z <= ForestLayout.SidePlatformMaxZ + m;
        bool ramp = Mathf.Abs(Mathf.Abs(l.X) - ForestLayout.RampCenterX) <= ForestLayout.RampHalfWidth - m
                    && l.Z >= ForestLayout.RampTopZ - 0.2f && l.Z <= ForestLayout.RampBottomZ;
        bool bridge = Mathf.Abs(l.Z - ForestLayout.BridgeCenterZ) <= ForestLayout.BridgeHalfWidth - 0.15f
                      && Mathf.Abs(l.X) <= ForestLayout.SidePlatformOuterX;
        bool ok = deck || side || ramp || bridge;
        if (ok && avoidTent)
        {
            bool tent = Mathf.Abs(l.X) <= ForestLayout.TentHalfWidth + 0.5f
                        && l.Z >= ForestLayout.TentMinZ - 0.5f && l.Z <= ForestLayout.TentMaxZ + 0.5f;
            if (tent) ok = false;
        }
        return ok;
    }

    private Vector3 RestrictUpperDeckMove(Vector3 move)
    {
        if (move.LengthSquared() < 0.0001f) return move;
        Vector3 n = move.Normalized();
        Vector3 probe = GlobalPosition + n * 0.6f;
        if (OnUpperDeckPoint(probe)) return move;
        Vector3 side1 = new Vector3(-n.Z, 0f, n.X);
        if (OnUpperDeckPoint(GlobalPosition + side1 * 0.6f)) return side1.Normalized() * move.Length();
        Vector3 side2 = -side1;
        if (OnUpperDeckPoint(GlobalPosition + side2 * 0.6f)) return side2.Normalized() * move.Length();
        return Vector3.Zero;
    }

    private Vector3 AvoidArenaEdge(Vector3 move, Vector3 dir, float speed)
    {
        if (move.LengthSquared() < 0.0001f) return move;
        Vector3 n = move.Normalized();
        Vector3 probe = GlobalPosition + n * 0.8f;
        const float margin = 2.2f;
        if (probe.X > RegionLayouts.Current.MinX + margin && probe.X < RegionLayouts.Current.MaxX - margin
            && probe.Z > RegionLayouts.Current.MinZ + margin && probe.Z < RegionLayouts.Current.MaxZ - margin)
        {
            return move;
        }
        Vector3 tangent = FlatPerp(dir) * _strafeDir;
        if (tangent.LengthSquared() < 0.0001f) tangent = new Vector3(1f, 0f, 0f);
        return tangent.Normalized() * speed * 0.7f;
    }

    private Vector3 ComputeRangedMove(CombatTarget t, bool foeMode, float minR, float maxR, float retreatRange, float speed, float dt, bool enraged, bool sameLevel, Vector3 dir, float dist)
    {
        if (!sameLevel)
        {
            if (!foeMode)
            {
                if (Def.IsRanged) return Vector3.Zero;
                if (Def.ThrowsNet) return dist > maxR ? NavigateDirection(t.Pos, dir) * speed : Vector3.Zero;
                return Vector3.Zero;
            }
            if (dist > maxR + 0.5f) return NavigateDirection(t.Pos, dir) * speed;
            return Vector3.Zero;
        }

        float effMin = enraged ? Mathf.Min(minR, 5f) : minR;
        float effMax = enraged ? Mathf.Min(maxR, 7f) : maxR;
        Vector3 move;
        if (dist < effMin)
        {
            float urgency = Mathf.Clamp((effMin - dist) / Mathf.Max(1f, effMin), 0f, 1f);
            Vector3 side = FlatPerp(dir) * _strafeDir;
            Vector3 back = -dir;
            move = (back * (0.65f + 0.35f * urgency) + side * 0.35f).Normalized() * speed * Mathf.Lerp(0.65f, 1f, urgency);
        }
        else if (dist > effMax)
        {
            Vector3 side = FlatPerp(dir) * _strafeDir;
            move = (dir * 0.85f + side * 0.25f).Normalized() * speed;
        }
        else
        {
            _strafeSwitchTimer -= dt;
            if (_strafeSwitchTimer <= 0f)
            {
                _strafeSwitchTimer = 1.6f + _rng.Randf() * 1.8f;
                _strafeDir = -_strafeDir;
            }
            Vector3 side = FlatPerp(dir) * _strafeDir;
            float mid = (effMin + effMax) * 0.5f;
            float halfSpan = Mathf.Max(1f, (effMax - effMin) * 0.5f);
            float radial = Mathf.Clamp((dist - mid) / halfSpan, -1f, 1f) * 0.35f;
            Vector3 comb = side + dir * radial;
            move = (comb.LengthSquared() > 0.0001f ? comb.Normalized() : side) * speed * 0.55f;
        }
        move = AvoidArenaEdge(move, dir, speed);
        Vector3 anchor = LeashAnchor(t, foeMode, out float leash);
        move = ClampMoveToAnchor(move, anchor, leash);
        if (InFort(GlobalPosition) && GlobalPosition.Y > UpperDeckY && _camp != null) move = RestrictUpperDeckMove(move);
        return move;
    }

    private Vector3 MoveMeleeToward(CombatTarget t, float dist, Vector3 dir, bool sameLevel, float desired, float speed, float dt, bool foeMode, bool enraged, bool allowStrafe, float strafeAmount, float backBelow)
    {
        Vector3 move;
        if (!sameLevel)
        {
            move = NavigateDirection(t.Pos, dir) * speed;
            return move;
        }
        if (dist > desired + 0.15f)
        {
            Vector3 side = FlatPerp(dir) * _strafeDir;
            float arc = allowStrafe ? Mathf.Clamp((dist - desired) / 3.2f, 0f, 1f) * strafeAmount * (0.8f + 0.4f * _combatSeed) : 0f;
            // РЎС‚Р°Р±РёР»СЊРЅР°СЏ С„Р°Р·Р° РґСѓРіРё, С‡С‚РѕР±С‹ СЃРѕСЋР·РЅРёРєРё РЅРµ С€Р»Рё РІ РѕРґРЅСѓ С‚РѕС‡РєСѓ.
            arc += allowStrafe ? Mathf.Sin(_strafePhase) * 0.05f : 0f;
            Vector3 combined = dir + side * arc;
            if (combined.LengthSquared() < 0.0001f) combined = dir;
            move = combined.Normalized() * speed;
            if (enraged) move = dir * speed;
        }
        else if (dist < Mathf.Max(0.1f, desired - 0.45f) && backBelow > 0.1f && dist < backBelow)
        {
            Vector3 side = FlatPerp(dir) * _strafeDir;
            move = (-dir * 0.8f + side * 0.4f).Normalized() * speed * 0.85f;
        }
        else
        {
            if (allowStrafe && !enraged)
            {
                _strafeSwitchTimer -= dt;
                if (_strafeSwitchTimer <= 0f)
                {
                    _strafeSwitchTimer = 1.4f + _rng.Randf() * 1.6f;
                    _strafeDir = -_strafeDir;
                }
                move = FlatPerp(dir) * _strafeDir * speed * 0.3f;
            }
            else
            {
                move = Vector3.Zero;
            }
        }
        return move;
    }

    private void DashShift(Vector3 dir, float distance)
    {
        if (distance <= 0.001f) return;
        dir.Y = 0f;
        if (dir.LengthSquared() < 0.0001f) return;
        dir = dir.Normalized();
        Vector3 old = GlobalPosition;
        if (IsInsideTree()) MoveAndCollide(dir * distance);
        var (cx, cz) = RegionLayouts.Current.ClampPlayable(GlobalPosition.X, GlobalPosition.Z, 0.8f);
        Vector3 p = GlobalPosition;
        p.X = cx;
        p.Z = cz;
        GlobalPosition = p;
        if (InFort(old) && old.Y > UpperDeckY && _camp != null && !OnUpperDeckPoint(GlobalPosition)) GlobalPosition = old;
        ClampToAssaultArena();
    }

    private void PushBack(Vector3 dir, float distance)
    {
        if (_state == EnemyState.Dead || _retreating || distance <= 0.01f) return;
        dir.Y = 0f;
        if (dir.LengthSquared() < 0.0001f) return;
        dir = dir.Normalized();
        Vector3 old = GlobalPosition;
        if (IsInsideTree()) MoveAndCollide(dir * distance);
        var (cx, cz) = RegionLayouts.Current.ClampPlayable(GlobalPosition.X, GlobalPosition.Z, 0.8f);
        Vector3 p = GlobalPosition;
        p.X = cx;
        p.Z = cz;
        GlobalPosition = p;
        if (InFort(old) && old.Y > UpperDeckY && _camp != null && !OnUpperDeckPoint(GlobalPosition))
        {
            var (ox, oz) = RegionLayouts.Current.ClampPlayable(old.X, old.Z, 0.8f);
            GlobalPosition = new Vector3(ox, old.Y, oz);
        }
        ClampToAssaultArena();
    }

    private bool BlinkAwayFrom(Vector3 threatPos, float dist, float angleDeg, CombatTarget t, bool foeMode, Color color, float radius = 0.7f)
    {
        Vector3 from = GlobalPosition;
        Vector3 away = GlobalPosition - threatPos;
        away.Y = 0f;
        if (away.LengthSquared() < 0.01f) away = -Forward();
        away = away.Normalized();
        Vector3 anchor = LeashAnchor(t, foeMode, out float leash);
        bool upper = InFort(GlobalPosition) && GlobalPosition.Y > UpperDeckY && _camp != null;
        float a0 = Mathf.Max(1f, Mathf.Abs(angleDeg));
        float[] angles = { 0f, a0, -a0, a0 * 1.4f, -a0 * 1.4f, 60f, -60f };
        Vector3 best = from;
        bool found = false;
        foreach (float a in angles)
        {
            Vector3 d = Mathf.Abs(a) < 0.01f ? away : away.Rotated(Vector3.Up, Mathf.DegToRad(a));
            Vector3 cand = GlobalPosition + d * dist;
            Vector3 off = cand - anchor;
            off.Y = 0f;
            float od = off.Length();
            float maxLeash = Mathf.Max(1.5f, leash - 0.4f);
            if (od > maxLeash && od > 0.01f) cand = anchor + off / od * maxLeash;
            if (upper)
            {
                Vector3 candUpper = new Vector3(cand.X, GlobalPosition.Y, cand.Z);
                if (!OnUpperDeckPoint(candUpper, avoidTent: true)) continue;
                if (candUpper.DistanceTo(from) < 0.8f) continue;
                best = candUpper;
                found = true;
                break;
            }
            var (cx, cz) = RegionLayouts.Current.ClampPlayable(cand.X, cand.Z, 1.8f);
            if (_game != null && _game.IsAssaultActive && InAssault)
            {
                var (ax, az) = _game.ClampAssaultArena(new Vector3(cx, 0f, cz), 1.4f);
                cx = ax; cz = az;
            }
            if (RegionLayouts.Current.Height(cx, cz) < RegionLayouts.Current.WaterY + 0.3f) continue;
            Vector3 candGround = new Vector3(cx, RegionLayouts.Current.Height(cx, cz) + 0.08f, cz);
            if (candGround.DistanceTo(from) < 0.8f) continue;
            best = candGround;
            found = true;
            break;
        }
        if (!found)
        {
            Vector3 fallback = GlobalPosition + away * Mathf.Min(dist, 1.5f);
            var (cx, cz) = RegionLayouts.Current.ClampPlayable(fallback.X, fallback.Z, 1.5f);
            if (upper)
            {
                Vector3 candUpper = new Vector3(cx, GlobalPosition.Y, cz);
                if (!OnUpperDeckPoint(candUpper, avoidTent: true)) return false;
                best = candUpper;
            }
            else
            {
                if (RegionLayouts.Current.Height(cx, cz) < RegionLayouts.Current.WaterY + 0.3f) return false;
                best = new Vector3(cx, RegionLayouts.Current.Height(cx, cz) + 0.08f, cz);
            }
            if (best.DistanceTo(from) < 0.2f) return false;
        }
        GlobalPosition = best;
        Velocity = Vector3.Zero;
        ClampToAssaultArena();
        if (_game != null && _game.WorldRoot != null)
        {
            FxRing.Spawn(_game.WorldRoot, from, radius, color, 0.25f);
            FxRing.Spawn(_game.WorldRoot, GlobalPosition, radius, color, 0.25f);
        }
        Sfx.PlayAt("blink_whoosh", from + new Vector3(0f, 1.0f, 0f), 0f, 1f);
        return true;
    }

    // ===== РЎС‚СЂРµР»СЊР±Р° Рё СЃРµСЂРёРё РІС‹СЃС‚СЂРµР»РѕРІ =====

    private void FireEnemyProjectile(CombatTarget t, string kind, double dmg, float speed, float leadFactor, float spreadDeg, float originHeight, float dirOffset)
    {
        if (!t.Valid || speed <= 0.01f || _game == null) return;
        GetTargetMetrics(t, out float dist, out _, out _, out _);
        Vector3 origin = GlobalPosition + new Vector3(0f, originHeight, 0f) + Forward() * dirOffset;
        Vector3 targetPos = t.Pos + new Vector3(0f, 1.15f, 0f);
        float flight = Mathf.Max(0.08f, dist / speed);
        targetPos += t.Vel * flight * leadFactor;
        Vector3 d = (targetPos - origin).Normalized();
        if (Mathf.Abs(spreadDeg) > 0.01f) d = d.Rotated(Vector3.Up, Mathf.DegToRad(spreadDeg));
        float radius = kind == "net" ? 0.8f : (kind == "arrow" ? 0.55f : 0.65f);
        var spec = ProjectileSpec.Enemy(kind, origin, d * speed, dmg, AttackDirection.Thrust, radius);
        if (!t.IsPlayer) spec.Faction = Faction;
        _game.SpawnProjectile(spec);
    }

    private float LeadForKind(string kind, bool atPlayer)
    {
        if (kind == "net") return atPlayer ? 0.45f : 0.65f;
        if (kind == "arrow") return atPlayer ? 0.60f : 0.75f;
        return atPlayer ? 0.30f : 0.40f;
    }

    private void TickBurst(float dt)
    {
        if (_burstLeft <= 0) return;
        _burstTimer -= dt;
        if (_burstTimer > 0f) return;
        _burstTimer = 0.25f;
        CombatTarget t;
        if (_burstIsFoe)
        {
            t = _burstFoe != null && IsInstanceValid(_burstFoe) && _burstFoe.IsAlive && !_burstFoe.Dormant
                ? new CombatTarget { Foe = _burstFoe }
                : new CombatTarget();
        }
        else
        {
            PlayerController p = _game != null ? _game.Player : null;
            t = p != null && p.State != PlayerState.Dead ? new CombatTarget { Player = p } : new CombatTarget();
        }
        _burstLeft--;
        if (!t.Valid)
        {
            _burstLeft = 0;
            return;
        }
        FireEnemyProjectile(t, _burstKind, _burstDamage, _burstSpeed, _burstLead, 0f, 1.4f, 0.6f);
    }

    // ===== Р СЏРґРѕРІС‹Рµ РІСЂР°РіРё: РЅРµР№С‚СЂР°Р»СЊРЅР°СЏ С„Р°Р·Р°, Р·Р°РјР°С…, РІРѕСЃСЃС‚Р°РЅРѕРІР»РµРЅРёРµ, Р±Р»РѕРє =====

    private void TickRegularNeutral(CombatTarget t, bool foeMode, float dt)
    {
        if (!t.Valid) return;
        SetTargetContext(t);
        GetTargetMetrics(t, out float dist, out Vector3 dir, out float dy, out bool sameLevel);
        FaceDirection(dir, dt, 7f);
        float speed = (float)Def.MoveSpeed * (_slowTimer > 0f ? _slowMult : 1f) * (_hasteTimer > 0f ? 1.25f : 1f);
        bool enraged = foeMode && PressureAggro;
        if (enraged) speed *= 1.12f;
        _state = EnemyState.Chase;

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

        bool isRanged = Def.IsRanged && !Def.ThrowsNet;
        if (isRanged)
        {
            TickRegularRangedNeutral(t, foeMode, dist, dir, dy, sameLevel, speed, dt, enraged);
            return;
        }
        if (Def.ThrowsNet)
        {
            TickRegularNetterNeutral(t, foeMode, dist, dir, dy, sameLevel, speed, dt, enraged);
            return;
        }
        TickRegularMeleeNeutral(t, foeMode, dist, dir, dy, sameLevel, speed, dt, enraged);
    }

    private bool TryProactiveBlock(CombatTarget t, float dist, bool sameLevel, float dt)
    {
        if (!sameLevel || dist > 4.2f) return false;
        _blockCycleTimer -= dt;
        if (_blockCycleTimer > 0f) return false;
        _blockCycleTimer = 1.3f + _rng.Randf() * 0.5f;
        if (_blockReactCd > 0f) return false;
        if (_attackCd <= 0.15f || Stamina <= 12) return false;
        if (t.TryGetMeleeThreat(out _)) return false;
        if (_rng.Randf() >= (float)Def.BlockChance) return false;
        _state = EnemyState.Blocking;
        _blockTimer = Mathf.Clamp((float)Def.BlockCycle, 0.45f, 1.0f);
        _blockSwitchTimer = 0.45f + _rng.Randf() * 0.35f;
        _blockDir = PickDirection();
        _blockFromReaction = false;
        _blockTargetIsPlayer = t.IsPlayer;
        return true;
    }

    private void TickRegularMeleeNeutral(CombatTarget t, bool foeMode, float dist, Vector3 dir, float dy, bool sameLevel, float speed, float dt, bool enraged)
    {
        string id = Def.Id;
        // РћС‚С…РѕРґ РїСЂРё РЅРёР·РєРѕР№ РІС‹РЅРѕСЃР»РёРІРѕСЃС‚Рё (РєСЂРѕРјРµ С„Р°РЅР°С‚РёРєР°).
        if (!enraged && id != "fanatic" && id != "spearman" && Stamina < 25 && dist < 5f && _withdrawTimer <= 0f && _specialCd3 <= 0f)
        {
            _withdrawTimer = 1.2f + _rng.Randf() * 0.6f;
            _withdrawDir = (-dir + FlatPerp(dir) * _strafeDir * 0.45f).Normalized();
            _specialCd3 = 3.5f;
        }
        if (!enraged && id != "fanatic" && _withdrawTimer > 0f)
        {
            _withdrawTimer -= dt;
            Vector3 mv = _withdrawDir;
            if (mv.LengthSquared() < 0.0001f) mv = -dir;
            mv = mv.Normalized() * speed * 1.05f;
            if (!foeMode) mv = ClampMoveToHome(mv, AssaultLeash(27f));
            if (InFort(GlobalPosition) && GlobalPosition.Y > UpperDeckY && _camp != null) mv = RestrictUpperDeckMove(mv);
            mv = AddSeparation(mv);
            GravityAndSlide(mv, dt, true);
            return;
        }

        if (id == "spearman")
        {
            if (sameLevel && dist < 1.8f && !enraged && _withdrawTimer <= 0f)
            {
                _withdrawTimer = 0.5f + _rng.Randf() * 0.3f;
                _withdrawDir = (-dir + FlatPerp(dir) * _strafeDir * 0.25f).Normalized();
            }
            if (sameLevel && _withdrawTimer <= 0f && dist > 1.6f && dist <= (float)Def.AttackRange + 0.1f && _attackCd <= 0f)
            {
                if (_specialCd1 <= 0f && dist >= 2.1f && dist <= 4.4f)
                {
                    _specialCd1 = 5f * (enraged ? 0.65f : 1f);
                    float lunge = Mathf.Clamp(dist - 1.3f, 0.8f, 1.2f);
                    StartAttack(AttackDirection.Thrust, 0.6f, false, false, 1.3, 1.1, 1.15, 0.2f, lunge, 0f, 0.15f, "Р’С‹РїР°Рґ", 0);
                    GravityAndSlide(Vector3.Zero, dt, true);
                    return;
                }
                StartAttack(AttackDirection.Thrust, (float)Def.Windup, false, false, 1.0, 1.0, 1.0, 0f, 0f, 0f, 0f, "РЈРєРѕР»", 0);
                GravityAndSlide(Vector3.Zero, dt, true);
                return;
            }
            Vector3 mv;
            if (!sameLevel)
            {
                mv = NavigateDirection(t.Pos, dir) * speed;
            }
            else if (dist > 3.2f)
            {
                mv = (dir + FlatPerp(dir) * _strafeDir * 0.25f).Normalized() * speed;
            }
            else if (dist < 2.1f)
            {
                mv = (-dir * 0.85f + FlatPerp(dir) * _strafeDir * 0.25f).Normalized() * speed * 0.9f;
            }
            else
            {
                mv = FlatPerp(dir) * _strafeDir * speed * 0.3f;
            }
            if (!foeMode) mv = ClampMoveToHome(mv, AssaultLeash(27f));
            if (InFort(GlobalPosition) && GlobalPosition.Y > UpperDeckY && _camp != null) mv = RestrictUpperDeckMove(mv);
            mv = AddSeparation(mv);
            GravityAndSlide(mv, dt, mv.LengthSquared() > 0.01f);
            return;
        }

        if (TryProactiveBlock(t, dist, sameLevel, dt))
        {
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }

        if (sameLevel && _attackCd <= 0f)
        {
            float reach = (float)Def.AttackRange * 0.95f;
            if (id == "shieldman")
            {
                if (_specialCd1 <= 0f && dist <= 2.7f)
                {
                    _specialCd1 = (4.0f + _rng.Randf() * 1.0f) * (enraged ? 0.65f : 1f);
                    StartAttack(PickDirection(), 0.5f, false, false, 1.15, 1.3, 1.45, 0.25f, 0.35f, 0.9f, 0.65f, "РўР°СЂР°РЅ С‰РёС‚РѕРј", 0);
                    GravityAndSlide(Vector3.Zero, dt, true);
                    return;
                }
                if (_specialCd2 <= 0f && dist <= reach)
                {
                    _specialCd2 = (5.5f + _rng.Randf() * 1.5f) * (enraged ? 0.65f : 1f);
                    StartAttack(AttackDirection.Overhead, 0.95f, false, false, 1.4, 1.25, 1.3, 0.1f, 0f, 0.2f, 0.35f, "РўСЏР¶С‘Р»С‹Р№ СЂСѓР±СЏС‰РёР№ СѓРґР°СЂ", 0);
                    GravityAndSlide(Vector3.Zero, dt, true);
                    return;
                }
            }
            else if (id == "woodcutter")
            {
                if (_specialCd1 <= 0f && dist <= reach + 0.2f)
                {
                    _specialCd1 = (4.0f + _rng.Randf() * 2.0f) * (enraged ? 0.65f : 1f);
                    StartAttack(AttackDirection.Overhead, 0.95f, false, false, 1.5, 1.3, 1.25, 0.15f, 0f, 0.35f, 0.4f, "РўСЏР¶С‘Р»С‹Р№ Р·Р°РјР°С…", 0);
                    GravityAndSlide(Vector3.Zero, dt, true);
                    return;
                }
            }
            else if (id == "fanatic")
            {
                if (_specialCd1 <= 0f && dist > 2.2f && dist <= 4.0f)
                {
                    _specialCd1 = (4.0f + _rng.Randf() * 1.8f) * (enraged ? 0.65f : 1f);
                    float lunge = Mathf.Clamp(dist - 1.5f, 0.8f, 1.5f);
                    StartAttack(PickDirection(), 0.5f, false, false, 1.1, 1.0, 1.0, 0f, lunge, 0f, 0f, "Р С‹РІРѕРє", 0);
                    GravityAndSlide(Vector3.Zero, dt, true);
                    return;
                }
            }
            if (dist <= reach)
            {
                bool combo = (id == "woodcutter" || id == "fanatic") && _rng.Randf() < (id == "woodcutter" ? 0.35f : 0.5f);
                float windup = id == "fanatic" ? 0.45f + _rng.Randf() * 0.1f : (float)Def.Windup;
                string action = id == "fanatic" ? "Р‘С‹СЃС‚СЂС‹Р№ СѓРґР°СЂ" : "РЈРґР°СЂ";
                float comboWindup = id == "fanatic" ? 0.45f : 0.35f;
                StartAttack(PickDirection(), windup, false, false, 1.0, 1.0, 1.0, 0f, 0f, 0f, 0f, action, combo ? 1 : 0, comboWindup, 0.85);
                GravityAndSlide(Vector3.Zero, dt, true);
                return;
            }
        }

        float desired = (float)Def.AttackRange * 0.85f;
        float backBelow = id == "woodcutter" || id == "shieldman" ? 1.2f : 0.9f;
        Vector3 move = MoveMeleeToward(t, dist, dir, sameLevel, desired, speed, dt, foeMode, enraged, true, 0.55f, backBelow);
        if (!foeMode) move = ClampMoveToHome(move, AssaultLeash(27f));
        move = AddSeparation(move);
        GravityAndSlide(move, dt, move.LengthSquared() > 0.01f);
    }

    private void TickRegularNetterNeutral(CombatTarget t, bool foeMode, float dist, Vector3 dir, float dy, bool sameLevel, float speed, float dt, bool enraged)
    {
        if (sameLevel && dist < 3.2f && !enraged && _dashCd <= 0f)
        {
            _dashCd = 4f;
            if (BlinkAwayFrom(t.Pos, 3f, 10f, t, foeMode, Palette.Hex("#b9a6e0"), 0.55f))
            {
                GetTargetMetrics(t, out dist, out dir, out dy, out sameLevel);
            }
        }
        bool dyOk = Mathf.Abs(dy) < 4.5f;
        if ((sameLevel || dyOk) && dyOk)
        {
            if (_netCd <= 0f && dist <= (float)Def.NetRange && dist >= (float)Def.NetMinRange)
            {
                _netCd = (float)Def.NetCooldown * (enraged ? 0.7f : 1f);
                StartAttack(AttackDirection.Thrust, (float)Def.NetWindup, false, true, 1.0, 1.0, 1.0, 0f, 0f, 0f, 0f, "Р“РѕС‚РѕРІРёС‚ СЃРµС‚СЊ", 0);
                GravityAndSlide(Vector3.Zero, dt, true);
                return;
            }
            if (sameLevel && dist <= (float)Def.AttackRange && _attackCd <= 0f && Mathf.Abs(dy) < 1.8f)
            {
                _attackCd = (float)Def.AttackCooldown * (foeMode ? 1f - 0.35f * PressureBonus : 1f);
                StartAttack(PickDirection(), (float)Def.Windup, false, false, 1.0, 1.0, 1.0, 0f, 0f, 0f, 0f, "РЈРґР°СЂ", 0);
                GravityAndSlide(Vector3.Zero, dt, true);
                return;
            }
        }
        float minR = Def.PreferredMinRange > 0 ? (float)Def.PreferredMinRange : 5f;
        float maxR = Def.PreferredMaxRange > 0 ? (float)Def.PreferredMaxRange : 8f;
        float retreatR = Def.RetreatRange > 0 ? (float)Def.RetreatRange : 3f;
        Vector3 move = ComputeRangedMove(t, foeMode, minR, maxR, retreatR, speed, dt, enraged, sameLevel, dir, dist);
        move = AddSeparation(move);
        GravityAndSlide(move, dt, move.LengthSquared() > 0.01f);
    }

    private void TickRegularRangedNeutral(CombatTarget t, bool foeMode, float dist, Vector3 dir, float dy, bool sameLevel, float speed, float dt, bool enraged)
    {
        bool isAcolyte = Def.Id == "acolyte";
        float retreatR = Def.RetreatRange > 0 ? (float)Def.RetreatRange : 4.5f;
        // РќР° РІРµСЂС…РЅРµРј СѓСЂРѕРІРЅРµ Р»Р°РіРµСЂСЏ Р»СѓС‡РЅРёРєРё/РїРѕСЃР»СѓС€РЅРёРєРё РѕСЃС‚Р°СЋС‚СЃСЏ Рё СЃС‚СЂРµР»СЏСЋС‚, РЅРµ СЃРїСѓСЃРєР°СЏСЃСЊ РІРЅРёР·.
        bool stayUpper = !foeMode && !sameLevel && InFort(GlobalPosition) && GlobalPosition.Y > UpperDeckY;

        if (!stayUpper && sameLevel && dist < retreatR && !enraged)
        {
            if (isAcolyte)
            {
                if (_blinkCd <= 0f)
                {
                    _blinkCd = 5f;
                    if (BlinkAwayFrom(t.Pos, 4.8f, 25f, t, foeMode, Palette.Hex("#b070ff"), 0.65f))
                    {
                        GetTargetMetrics(t, out dist, out dir, out dy, out sameLevel);
                    }
                }
            }
            else if (_dashCd <= 0f)
            {
                _dashCd = 3.5f;
                float dashDist = Mathf.Clamp(dist + 2.5f, 3.5f, 5f);
                if (BlinkAwayFrom(t.Pos, dashDist, 10f, t, foeMode, Palette.Hex("#b8d79a"), 0.45f))
                {
                    GetTargetMetrics(t, out dist, out dir, out dy, out sameLevel);
                }
            }
        }

        bool dyOk = Mathf.Abs(dy) < 4.5f;
        if (dyOk && dist <= (float)Def.AttackRange && dist >= 2.2f)
        {
            if (isAcolyte)
            {
                if (_attackCd <= 0f)
                {
                    if (_specialCd2 <= 0f)
                    {
                        _specialCd2 = (6f + _rng.Randf() * 1.5f) * (enraged ? 0.65f : 1f);
                        StartAttack(AttackDirection.Thrust, 1.3f, true, false, 1.5, 1.0, 1.0, 0f, 0f, 0f, 0f, "РўСЏР¶С‘Р»С‹Р№ СЃРЅР°СЂСЏРґ", 0);
                    }
                    else
                    {
                        StartAttack(AttackDirection.Thrust, (float)Def.Windup, true, false, 1.0, 1.0, 1.0, 0f, 0f, 0f, 0f, "РњР°РіРёС‡РµСЃРєРёР№ СЃРЅР°СЂСЏРґ", 0);
                    }
                    GravityAndSlide(Vector3.Zero, dt, true);
                    return;
                }
            }
            else if (_attackCd <= 0f)
            {
                if (_specialCd1 <= 0f)
                {
                    _specialCd1 = (5.0f + _rng.Randf() * 1.0f) * (enraged ? 0.6f : 1f);
                    StartAttack(AttackDirection.Thrust, (float)Def.Windup * 0.9f, true, false, 0.9, 1.0, 1.0, 0f, 0f, 0f, 0f, "Р”РІРѕР№РЅРѕР№ РІС‹СЃС‚СЂРµР»", 0);
                    _windupBurstExtra = 1f;
                }
                else
                {
                    StartAttack(AttackDirection.Thrust, (float)Def.Windup, true, false, 1.0, 1.0, 1.0, 0f, 0f, 0f, 0f, "РџСЂРёС†РµР»СЊРЅС‹Р№ РІС‹СЃС‚СЂРµР»", 0);
                }
                GravityAndSlide(Vector3.Zero, dt, true);
                return;
            }
        }

        if (stayUpper)
        {
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        float minR = Def.PreferredMinRange > 0 ? (float)Def.PreferredMinRange : 8f;
        float maxR = Def.PreferredMaxRange > 0 ? (float)Def.PreferredMaxRange : 11f;
        Vector3 move = ComputeRangedMove(t, foeMode, minR, maxR, retreatR, speed, dt, enraged, sameLevel, dir, dist);
        move = AddSeparation(move);
        GravityAndSlide(move, dt, move.LengthSquared() > 0.01f);
    }

    private void TickRegularRecover(CombatTarget t, bool foeMode, float dt)
    {
        GetTargetMetrics(t, out _, out Vector3 dir, out _, out _);
        FaceDirection(dir, dt, 6f);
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
    }

    private void TickRegularWindup(CombatTarget fallback, bool foeMode, float dt)
    {
        _windupTimer += dt;
        if (_windupTimer < _windup * 0.55f)
        {
            GetTargetMetrics(fallback, out _, out Vector3 fdir, out _, out _);
            FaceDirection(fdir, dt, 4f);
        }
        GravityAndSlide(Vector3.Zero, dt, true);
        if (_windupTimer < _windup) return;

        if (!_windupIsRanged && !_windupIsNet && _game != null && _game.WorldRoot != null)
        {
            Vector3 f = Forward();
            float yaw = Mathf.Atan2(-f.X, -f.Z);
            Color slashCol = Def.Id == "fanatic" ? Palette.Hex("#ffd36a") : Palette.Hex("#ffb27a");
            FxSlash.Spawn(_game.WorldRoot, GlobalPosition, yaw, _pendingDir, slashCol, Def.Id == "spearman" ? 3.0f : 2.2f, 0.2f);
            bool heavy = Def.Id == "fanatic" || Def.Id == "woodcutter" || Def.Id == "spearman";
            Sfx.PlayAt(heavy ? "swing_heavy" : "swing_enemy", GlobalPosition + new Vector3(0f, 1.25f, 0f), heavy ? -3f : -2f, Def.Id == "spearman" ? 1.07f : 1f);
        }

        CombatTarget t = ResolveWindupTarget();
        GetTargetMetrics(t, out float dist, out Vector3 dir, out float dy, out bool sameLevel);

        if (_windupLunge > 0.01f && t.Valid && sameLevel)
        {
            float step = Mathf.Min(_windupLunge, Mathf.Max(0f, dist - 0.9f));
            if (step > 0.05f)
            {
                DashShift(dir, step);
                GetTargetMetrics(t, out dist, out dir, out dy, out sameLevel);
            }
        }

        if (_windupIsRanged || _windupIsNet)
        {
            if (t.Valid)
            {
                string kind = _windupIsNet ? "net" : (string.IsNullOrEmpty(Def.ProjectileKind) ? "arrow" : Def.ProjectileKind);
                float speed = (float)Def.ProjectileSpeed;
                double dmg = _windupIsNet ? 0.0 : GetAttackDamage(_windupDmgMult);
                float lead = LeadForKind(kind, t.IsPlayer);
                FireEnemyProjectile(t, kind, dmg, speed, lead, 0f, 1.4f, 0.6f);
                if (_windupIsRanged && _windupBurstExtra > 0f)
                {
                    _burstLeft = Mathf.RoundToInt(_windupBurstExtra);
                    _burstTimer = 0.25f;
                    _burstIsFoe = !t.IsPlayer;
                    _burstFoe = t.IsPlayer ? null : t.Foe;
                    _burstDamage = GetAttackDamage(0.9);
                    _burstKind = kind;
                    _burstSpeed = speed;
                    _burstLead = lead;
                }
                if (_windupIsNet && _spacingTimer <= 0f)
                {
                    _spacingTimer = 0.45f;
                    _spacingBack = 0.15f;
                    _spacingSide = _strafeDir;
                }
            }
            if (_windupIsRanged)
            {
                _attackCd = (float)Def.AttackCooldown * (_windupTargetsFoe ? 1f - 0.35f * PressureBonus : 1f);
            }
            _recoverTimer = 0.32f;
            _recoverWasAttack = true;
            _recoverMissed = false;
            _recoverWasRanged = true;
            _state = EnemyState.Recover;
            return;
        }

        bool landed = false;
        if (t.Valid)
        {
            float reach = (float)Def.AttackRange + 0.7f + _windupRangeBonus;
            if (dist <= reach && Mathf.Abs(dy) < 1.9f)
            {
                Vector3 fwd = Forward();
                if (fwd.Dot(dir) > 0.25f)
                {
                    if (t.IsPlayer)
                    {
                        PlayerController p = t.Player;
                        if (p.State != PlayerState.Dodge && p.State != PlayerState.Leap)
                        {
                            double dmg = GetAttackDamage(_windupDmgMult);
                            MeleeResolution res = p.ReceiveMeleeAttack(_pendingDir, dmg, this);
                            landed = true;
                            if (res.Outcome == MeleeOutcome.Parried)
                            {
                                EnterStagger((float)Balance.ParryStagger);
                                return;
                            }
                            if (_windupExtraStagger > 0f && p.State != PlayerState.Dead && p.State != PlayerState.Dodge && p.State != PlayerState.Leap)
                            {
                                p.ReceiveStagger(_windupExtraStagger * (float)_windupStaggerMult);
                            }
                        }
                    }
                    else
                    {
                        Enemy foe = t.Foe;
                        double dmg = GetAttackDamage(_windupDmgMult);
                        foe._incomingAttackerEnemy = this;
                        MeleeResolution res = foe.ReceiveMeleeAttack(_pendingDir, dmg, 1.0 + _windupExtraStagger * 0.8 * _windupStaggerMult, _windupGuardBreakMult, "melee", false);
                        foe._incomingAttackerEnemy = null;
                        landed = true;
                        if (_windupKnockback > 0.01f && IsInstanceValid(foe) && foe.IsAlive && res.Outcome != MeleeOutcome.Parried)
                        {
                            foe.PushBack(dir, _windupKnockback);
                        }
                    }
                }
            }
        }

        if (landed && _comboLeft > 0 && t.Valid)
        {
            _comboLeft--;
            AttackDirection nextDir = _pendingDir == AttackDirection.Left ? AttackDirection.Right : (_pendingDir == AttackDirection.Right ? AttackDirection.Left : PickDirection());
            if (Def.Id == "fanatic" || Def.Id == "woodcutter")
            {
                nextDir = _pendingDir == AttackDirection.Left ? AttackDirection.Right : AttackDirection.Left;
            }
            _combatTargetIsFoe = !t.IsPlayer;
            _combatTargetFoe = t.IsPlayer ? null : t.Foe;
            StartAttack(nextDir, _comboWindup2 > 0f ? _comboWindup2 : 0.35f, false, false, _comboDmg2 > 0 ? _comboDmg2 : 0.85, 1.0, 1.0, 0f, 0f, 0f, 0f, "Р‘С‹СЃС‚СЂС‹Р№ СѓРґР°СЂ", 0);
            return;
        }

        _comboLeft = 0;
        _attackCd = (float)Def.AttackCooldown * (_windupTargetsFoe ? 1f - 0.35f * PressureBonus : 1f);
        _recoverMissed = !landed;
        float rec = _windupRecover > 0f ? _windupRecover : 0.38f;
        if (!landed) rec = Mathf.Max(rec, Def.Id == "spearman" ? 0.72f : 0.56f);
        _recoverTimer = rec;
        _recoverWasAttack = true;
        _recoverWasRanged = false;
        _state = EnemyState.Recover;
    }

    private void TickRegularBlocking(CombatTarget t, bool foeMode, float dt)
    {
        TickBlockCore(t, dt);
    }
}
