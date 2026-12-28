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

    private sealed class DelayedAoe
    {
        public Vector3 Pos;
        public float Radius;
        public float Timer;
        public double Damage;
        public Color Color;
        public string Label = "";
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
    private bool _foeRanged;
    private readonly List<DelayedAoe> _aoes = new();

    public void SetupCaptain(GameRoot game, CaptainState state, string campId, Vector3 home, int seed)
    {
        CaptainArchetypeDef arch = NemesisDefs.Captain(state.Archetype);
        EnemyArchetypeDef def = EnemyArchetypes.CaptainDef(state.Archetype);
        Setup(game, def, campId ?? "", home, seed);
        _captain = state;
        _captainMaxHealth = Math.Round(arch.BaseHealth * CaptainRules.HealthMult(state));
        Health = _captainMaxHealth;
        Stamina = 100;
        _tacticCd1 = 1.2f + _rng.Randf() * 0.8f;
        _tacticCd2 = 2.2f + _rng.Randf() * 1.4f;
        _tacticCd3 = 3.0f + _rng.Randf() * 1.6f;
        _runeCd = 2.5f + _rng.Randf() * 1.5f;
        _attackCd = 0.9f + _rng.Randf() * 0.6f;
        _blockCycleTimer = _rng.Randf() * 0.6f;
        Position = home;
    }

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
            if (dist <= (float)Def.AggroRange + 2f)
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

        _tacticCd1 = Mathf.Max(0f, _tacticCd1 - dt);
        _tacticCd2 = Mathf.Max(0f, _tacticCd2 - dt);
        _tacticCd3 = Mathf.Max(0f, _tacticCd3 - dt);
        _attackCd = Mathf.Max(0f, _attackCd - dt);

        if (_state == EnemyState.Stagger)
        {
            _staggerTimer -= dt;
            if (_staggerTimer <= 0f) _state = EnemyState.Chase;
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_state == EnemyState.Windup)
        {
            TickCaptainWindup(player, dist, dirToPlayer, dt);
            return;
        }
        if (_state == EnemyState.Recover)
        {
            FaceDirection(dirToPlayer, dt, 4f);
            _recoverTimer -= dt;
            GravityAndSlide(Vector3.Zero, dt, true);
            if (_recoverTimer <= 0f) _state = EnemyState.Chase;
            return;
        }
        if (_state == EnemyState.Blocking)
        {
            FaceDirection(dirToPlayer, dt, 4f);
            _blockTimer -= dt;
            _blockSwitchTimer -= dt;
            if (_blockSwitchTimer <= 0f)
            {
                _blockSwitchTimer = 0.42f + _rng.Randf() * 0.3f;
                _blockDir = PickDirection();
            }
            GravityAndSlide(Vector3.Zero, dt, true);
            if (_blockTimer <= 0f)
            {
                _state = EnemyState.Chase;
                _blockCycleTimer = 0.55f;
            }
            return;
        }

        FaceDirection(dirToPlayer, dt, 7f);
        _state = EnemyState.Chase;
        _captainActionRu = "";
        bool lowHp = Health / _captainMaxHealth < 0.40;
        float speed = (float)Def.MoveSpeed * (_hasteTimer > 0f ? 1.25f : 1f) * (_slowTimer > 0f ? _slowMult : 1f);
        if (lowHp && (_captain.Archetype == CaptainArchetype.Duelist || _captain.Archetype == CaptainArchetype.Ranger)) speed *= 1.18f;
        float cdScale = (_hasteTimer > 0f ? 0.85f : 1f) * (lowHp && _captain.Archetype != CaptainArchetype.Knight ? 0.82f : 1f);

        switch (_captain.Archetype)
        {
            case CaptainArchetype.Knight: NeutralKnight(player, dist, dirToPlayer, dt, speed, lowHp, cdScale); break;
            case CaptainArchetype.Duelist: NeutralDuelist(player, dist, dirToPlayer, dt, speed, lowHp, cdScale); break;
            case CaptainArchetype.Ranger: NeutralRanger(player, dist, dirToPlayer, dt, speed, lowHp, cdScale); break;
            case CaptainArchetype.Mage: NeutralMage(player, dist, dirToPlayer, dt, speed, lowHp, cdScale); break;
            case CaptainArchetype.Priest: NeutralPriest(player, dist, dirToPlayer, dt, speed, lowHp, cdScale); break;
        }
    }

    private bool TryEnterBlock(PlayerController player, float dist, float chance, float dt)
    {
        if (dist > 4.2f) return false;
        _blockCycleTimer -= dt;
        if (_blockCycleTimer > 0f) return false;
        _blockCycleTimer = 1.2f + _rng.Randf() * 0.5f;
        if (_attackCd > 0.15f && _rng.Randf() < chance)
        {
            _state = EnemyState.Blocking;
            _blockTimer = 0.9f + _rng.Randf() * 0.3f;
            _blockSwitchTimer = 0.4f + _rng.Randf() * 0.25f;
            _blockDir = PickDirection();
            return true;
        }
        return false;
    }

    private void NeutralKnight(PlayerController player, float dist, Vector3 dir, float dt, float speed, bool lowHp, float cdScale)
    {
        float blockChance = 0.55f + (float)CaptainRules.BlockChanceBonus(_captain) + (lowHp ? 0.35f : 0f);
        if (TryEnterBlock(player, dist, blockChance, dt)) return;
        if (_tacticCd1 <= 0f && dist <= 3.4f)
        {
            _tacticCd1 = (lowHp ? 4.2f : 6.4f) * cdScale;
            BeginCaptainAction(TacticBash, AttackDirection.Overhead, 0.55f, false, false, "Таран щитом");
            return;
        }
        if (_tacticCd2 <= 0f && dist <= 3.0f)
        {
            _tacticCd2 = (lowHp ? 4.6f : 7.2f) * cdScale;
            _comboLeft = lowHp ? 2 : 1;
            BeginCaptainAction(TacticKnightCombo, AttackDirection.Left, 0.62f, false, false, "Серия ударов");
            return;
        }
        if (_attackCd <= 0f && dist <= (float)Def.AttackRange * 0.95f)
        {
            _attackCd = (float)Def.AttackCooldown * cdScale;
            BeginCaptainAction(TacticMelee, PickDirection(), (float)Def.Windup, false, false, "Замах");
            return;
        }
        Vector3 move = dist > (float)Def.AttackRange * 0.8f ? dir * speed : Vector3.Zero;
        GravityAndSlide(move, dt, move.LengthSquared() > 0.01f);
    }

    private void NeutralDuelist(PlayerController player, float dist, Vector3 dir, float dt, float speed, bool lowHp, float cdScale)
    {
        if (_tacticCd3 <= 0f && dist <= 3.9f && player.State == PlayerState.Attack)
        {
            _tacticCd3 = (lowHp ? 2.2f : 3.4f) * cdScale;
            _comboLeft = lowHp ? 2 : 0;
            BeginCaptainAction(TacticDuelistThrust, AttackDirection.Thrust, 0.26f, false, false, "Контратака");
            return;
        }
        if (_tacticCd2 <= 0f && dist > 3.2f && dist <= 6.2f)
        {
            _tacticCd2 = (lowHp ? 4.0f : 6.0f) * cdScale;
            BeginCaptainAction(TacticLunge, AttackDirection.Thrust, 0.42f, false, false, "Выпад");
            return;
        }
        if (_tacticCd1 <= 0f && dist <= 3.5f)
        {
            _tacticCd1 = (lowHp ? 2.8f : 4.4f) * cdScale;
            _comboLeft = lowHp ? 2 : 1;
            BeginCaptainAction(TacticDuelistThrust, AttackDirection.Thrust, 0.38f, false, false, "Двойной укол");
            return;
        }
        if (_attackCd <= 0f && dist <= (float)Def.AttackRange * 0.95f)
        {
            _attackCd = (float)Def.AttackCooldown * cdScale;
            BeginCaptainAction(TacticMelee, AttackDirection.Thrust, (float)Def.Windup, false, false, "Укол");
            return;
        }
        Vector3 move;
        if (dist > 3.0f) move = dir * speed;
        else if (dist < 2.0f) move = -dir * speed * 0.9f;
        else move = new Vector3(-dir.Z, 0, dir.X) * _strafeDir * speed * 0.55f;
        GravityAndSlide(move, dt, true);
    }

    private void NeutralRanger(PlayerController player, float dist, Vector3 dir, float dt, float speed, bool lowHp, float cdScale)
    {
        if (_tacticCd3 <= 0f && dist < 4.8f)
        {
            _tacticCd3 = (lowHp ? 3.8f : 5.2f) * cdScale;
            BeginCaptainAction(TacticRangerJump, PickDirection(), 0.24f, false, false, "Отскок");
            return;
        }
        if (_tacticCd2 <= 0f && dist >= 4f && dist <= 11f)
        {
            _tacticCd2 = (lowHp ? 6.0f : 8.6f) * cdScale;
            BeginCaptainAction(TacticNet, AttackDirection.Thrust, 0.6f, false, true, "Сеть-ловушка");
            return;
        }
        if (_tacticCd1 <= 0f && dist >= 3.5f && dist <= 17f)
        {
            _tacticCd1 = (lowHp ? 4.0f : 6.0f) * cdScale;
            BeginCaptainAction(TacticVolley, AttackDirection.Thrust, 0.7f, true, false, "Тройной залп");
            return;
        }
        if (_attackCd <= 0f && dist <= (float)Def.AttackRange && dist >= 2.5f)
        {
            _attackCd = (float)Def.AttackCooldown * cdScale;
            BeginCaptainAction(TacticRangerShot, AttackDirection.Thrust, (float)Def.Windup, true, false, "Выстрел");
            return;
        }
        Vector3 move;
        if (dist < 5.5f) move = -dir * speed * 1.05f;
        else if (dist > 12f) move = dir * speed;
        else move = new Vector3(-dir.Z, 0, dir.X) * _strafeDir * speed * 0.5f;
        GravityAndSlide(move, dt, true);
    }

    private void NeutralMage(PlayerController player, float dist, Vector3 dir, float dt, float speed, bool lowHp, float cdScale)
    {
        if (dist < 4.8f && _tacticCd3 <= 0f)
        {
            _tacticCd3 = 6.2f * cdScale;
            BeginCaptainAction(TacticBlink, AttackDirection.Thrust, 0.2f, false, false, "Прыжок сквозь пространство");
            return;
        }
        if (_tacticCd2 <= 0f && Health < _captainMaxHealth * 0.75 && _shieldHp <= 0f)
        {
            _tacticCd2 = (lowHp ? 9f : 12f) * cdScale;
            BeginCaptainAction(TacticMageShield, AttackDirection.Thrust, 0.35f, false, false, "Зеркальный щит");
            return;
        }
        if (_runeCd <= 0f && dist >= 2.5f && dist <= 12f)
        {
            _runeCd = (lowHp ? 6.5f : 9.0f) * cdScale;
            BeginCaptainAction(TacticRuneCircle, AttackDirection.Thrust, 0.9f, false, false, "Рунный круг");
            return;
        }
        if (_tacticCd1 <= 0f && dist <= 15f && dist >= 2.5f)
        {
            _tacticCd1 = (lowHp ? 4.2f : 5.6f) * cdScale;
            BeginCaptainAction(TacticMageBolt, AttackDirection.Thrust, 0.8f, true, false, "Тяжёлый снаряд");
            return;
        }
        if (_attackCd <= 0f && dist <= 14f && dist >= 2.5f)
        {
            _attackCd = 2.2f * cdScale;
            BeginCaptainAction(TacticMageBolt, AttackDirection.Thrust, (float)Def.Windup, true, false, "Тяжёлый снаряд");
            return;
        }
        Vector3 move;
        if (dist < 7f) move = -dir * speed;
        else if (dist > 12f) move = dir * speed;
        else move = new Vector3(-dir.Z, 0, dir.X) * _strafeDir * speed * 0.45f;
        GravityAndSlide(move, dt, true);
    }

    private void NeutralPriest(PlayerController player, float dist, Vector3 dir, float dt, float speed, bool lowHp, float cdScale)
    {
        if (_tacticCd3 <= 0f && dist < 4.4f)
        {
            _tacticCd3 = 7.2f * cdScale;
            BeginCaptainAction(TacticExorcism, AttackDirection.Thrust, 0.5f, false, false, "Экзорцизм");
            return;
        }
        if (_tacticCd1 <= 0f && NeedsHeal())
        {
            _tacticCd1 = (lowHp ? 6.0f : 9.0f) * cdScale;
            BeginCaptainAction(TacticHeal, AttackDirection.Thrust, 0.8f, false, false, "Исцеление");
            return;
        }
        if (_tacticCd2 <= 0f && dist <= 13f && !AnyAllyBuffed())
        {
            _tacticCd2 = (lowHp ? 8.5f : 12.5f) * cdScale;
            BeginCaptainAction(TacticBless, AttackDirection.Thrust, 0.7f, false, false, "Благословение");
            return;
        }
        if (_attackCd <= 0f && dist <= 13f && dist >= 2.5f)
        {
            _attackCd = 2.0f * cdScale;
            BeginCaptainAction(TacticSmite, AttackDirection.Thrust, (float)Def.Windup, true, false, "Карающая магия");
            return;
        }
        Vector3 move;
        if (dist < 7f) move = -dir * speed;
        else if (dist > 12f) move = dir * speed;
        else move = new Vector3(-dir.Z, 0, dir.X) * _strafeDir * speed * 0.4f;
        GravityAndSlide(move, dt, true);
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
        return (float)Def.Damage * baseDmg * mult;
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
        CleanseNegative();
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

    private void TickCaptainWindup(PlayerController player, float dist, Vector3 dirToPlayer, float dt)
    {
        _windupTimer += dt;
        if (_windupTimer < _windup * 0.55f) FaceDirection(dirToPlayer, dt, 4f);
        GravityAndSlide(Vector3.Zero, dt, true);
        if (_windupTimer < _windup) return;

        int tactic = _pendingTactic;
        switch (tactic)
        {
            case TacticMelee: DoCaptainMelee(player, dist, dirToPlayer, 1.0, 0f, 0f); break;
            case TacticBash: DoCaptainBash(player, dist, dirToPlayer); break;
            case TacticKnightCombo: DoCaptainMelee(player, dist, dirToPlayer, 1.12, 0.2f, 0.1f); break;
            case TacticDuelistThrust: DoCaptainMelee(player, dist, dirToPlayer, 0.85, 0.1f, 0.5f); break;
            case TacticLunge: DoLunge(player, dist, dirToPlayer); break;
            case TacticRangerShot: DoRangerShot(player, 1.0, 0f); break;
            case TacticVolley: DoRangerVolley(player); break;
            case TacticNet: DoCaptainNet(player, dirToPlayer); break;
            case TacticRangerJump: DoRangerJump(player, dirToPlayer); break;
            case TacticMageBolt: DoMageBolt(player, dirToPlayer, 1.4); break;
            case TacticRuneCircle: DoRuneCircle(player); break;
            case TacticBlink: DoBlink(player, dirToPlayer); break;
            case TacticMageShield: DoMageShield(); break;
            case TacticSmite: DoSmite(player, dirToPlayer); break;
            case TacticHeal: DoHeal(); break;
            case TacticBless: DoBless(); break;
            case TacticExorcism: DoExorcism(player); break;
        }
        if (_state == EnemyState.Dead || _retreating || _captainFightOver || _state == EnemyState.Stagger) return;

        if (_comboLeft > 0 && player.State != PlayerState.Dead)
        {
            _comboLeft--;
            int nextTactic = tactic is TacticKnightCombo or TacticDuelistThrust or TacticMelee ? tactic : TacticMelee;
            AttackDirection nextDir = nextTactic == TacticDuelistThrust
                ? AttackDirection.Thrust
                : (_pendingDir == AttackDirection.Left ? AttackDirection.Right : AttackDirection.Left);
            float nextWindup = nextTactic == TacticDuelistThrust ? 0.30f : 0.5f;
            if (nextTactic == TacticKnightCombo && _comboLeft == 1) nextDir = AttackDirection.Overhead;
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
            _ => 0.42f,
        };
        _state = EnemyState.Recover;
    }

    private bool InMeleeReach(PlayerController player, float dist, float extraRange)
    {
        if (player.State == PlayerState.Dead) return false;
        if (dist > (float)Def.AttackRange + 0.8f + extraRange) return false;
        if (Mathf.Abs(player.GlobalPosition.Y - GlobalPosition.Y) > 1.9f) return false;
        return true;
    }

    private void DoCaptainMelee(PlayerController player, float dist, Vector3 dirToPlayer, double dmgMult, float extraStagger, float rangeBonus)
    {
        if (!InMeleeReach(player, dist, rangeBonus)) return;
        Vector3 fwd = Forward();
        if (fwd.Dot(dirToPlayer) < 0.15f) return;
        double dmg = CaptainDamage(dmgMult);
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

    private void DoCaptainBash(PlayerController player, float dist, Vector3 dirToPlayer)
    {
        if (!InMeleeReach(player, dist, 0.5f)) return;
        double dmg = CaptainDamage(1.55);
        MeleeResolution res = player.ReceiveMeleeAttack(AttackDirection.Overhead, dmg, this);
        _game.Hud.PushMessage($"{_captain.Name}: таран щитом!", Palette.Hex("#9fb6d8"), 1.2f);
        Vector3 center = GlobalPosition + dirToPlayer * 1.3f;
        FxRing.Spawn(_game.WorldRoot, center, 2.2f, Palette.Hex("#9fb6d8"), 0.3f);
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

    private void DoLunge(PlayerController player, float dist, Vector3 dirToPlayer)
    {
        if (dist > 0.4f)
        {
            float step = Mathf.Min(Mathf.Max(0f, dist - 1.7f), 3.8f);
            Vector3 from = GlobalPosition;
            SafeTeleportToCardinal(GlobalPosition + dirToPlayer * step);
            FxRing.Spawn(_game.WorldRoot, from, 0.9f, Palette.Hex("#d8c07a"), 0.2f);
        }
        DoCaptainMelee(player, Mathf.Max(0f, dist - 3.0f), dirToPlayer, 1.5, 0.35f, 1.6f);
    }

    private void DoRangerShot(PlayerController player, double dmgMult, float spreadDeg)
    {
        if (player.State == PlayerState.Dead) return;
        Vector3 origin = GlobalPosition + new Vector3(0, 1.5f, 0) + Forward() * 0.6f;
        Vector3 target = player.GlobalPosition + new Vector3(0, 1.15f, 0);
        Vector3 dir = (target - origin).Normalized();
        if (Mathf.Abs(spreadDeg) > 0.01f) dir = dir.Rotated(Vector3.Up, Mathf.DegToRad(spreadDeg));
        var spec = ProjectileSpec.Enemy("arrow", origin, dir * 17f, CaptainDamage(dmgMult), AttackDirection.Thrust, 0.55f);
        _game.SpawnProjectile(spec);
    }

    private void DoRangerVolley(PlayerController player)
    {
        _game.Hud.PushMessage($"{_captain.Name}: тройной залп!", Palette.Hex("#b7d98a"), 1.1f);
        DoRangerShot(player, 0.8, -13f);
        DoRangerShot(player, 0.8, 0f);
        DoRangerShot(player, 0.8, 13f);
    }

    private void DoCaptainNet(PlayerController player, Vector3 dirToPlayer)
    {
        if (player.State == PlayerState.Dead) return;
        Vector3 origin = GlobalPosition + new Vector3(0, 1.4f, 0) + dirToPlayer * 0.6f;
        Vector3 target = player.GlobalPosition + new Vector3(0, 1.1f, 0);
        Vector3 dir = (target - origin).Normalized();
        var spec = ProjectileSpec.Enemy("net", origin, dir * 13f, 0, AttackDirection.Thrust, 0.8f);
        _game.SpawnProjectile(spec);
    }

    private void DoRangerJump(PlayerController player, Vector3 dirToPlayer)
    {
        Vector3 away = -dirToPlayer;
        if (away.LengthSquared() < 0.01f) away = Forward();
        Vector3 from = GlobalPosition;
        SafeTeleportGround(GlobalPosition + away * 5.5f);
        FxRing.Spawn(_game.WorldRoot, from, 0.9f, Palette.Hex("#b7d98a"), 0.25f);
        FxRing.Spawn(_game.WorldRoot, GlobalPosition, 0.9f, Palette.Hex("#b7d98a"), 0.25f);
    }

    private void DoMageBolt(PlayerController player, Vector3 dirToPlayer, double dmgMult)
    {
        if (player.State == PlayerState.Dead) return;
        Vector3 origin = GlobalPosition + new Vector3(0, 1.6f, 0) + dirToPlayer * 0.6f;
        Vector3 target = player.GlobalPosition + new Vector3(0, 1.15f, 0);
        Vector3 dir = (target - origin).Normalized();
        var spec = ProjectileSpec.Enemy("enemy_magic", origin, dir * 13f, CaptainDamage(dmgMult), AttackDirection.Thrust, 0.7f);
        _game.SpawnProjectile(spec);
        FxRing.Spawn(_game.WorldRoot, origin, 0.6f, Palette.Hex("#b070ff"), 0.2f);
    }

    private void DoRuneCircle(PlayerController player)
    {
        if (player.State == PlayerState.Dead) return;
        Vector3 pos = player.GlobalPosition;
        var (cx, cz) = ForestLayout.ClampPlayable(pos.X, pos.Z, 1f);
        pos.X = cx;
        pos.Z = cz;
        pos.Y = player.GlobalPosition.Y;
        _aoes.Add(new DelayedAoe
        {
            Pos = pos, Radius = 3.2f, Timer = 0.95f, Damage = CaptainDamage(1.5), Color = Palette.Hex("#b070ff"), Label = "Рунный круг",
        });
        FxRing.Spawn(_game.WorldRoot, pos, 3.2f, Palette.Hex("#7b63c9"), 0.55f);
        _game.Hud.PushMessage($"{_captain.Name}: рунный круг под ногами!", Palette.Hex("#b070ff"), 1.4f);
    }

    private void DoBlink(PlayerController player, Vector3 dirToPlayer)
    {
        Vector3 away = -dirToPlayer;
        if (away.LengthSquared() < 0.01f) away = Forward();
        float angle = (_rng.Randf() > 0.5f ? 1f : -1f) * Mathf.DegToRad(28f);
        away = away.Rotated(Vector3.Up, angle);
        Vector3 from = GlobalPosition;
        SafeTeleportGround(GlobalPosition + away * 7.5f);
        FxRing.Spawn(_game.WorldRoot, from, 1.2f, Palette.Hex("#b070ff"), 0.3f);
        FxRing.Spawn(_game.WorldRoot, GlobalPosition, 1.2f, Palette.Hex("#b070ff"), 0.3f);
    }

    private void DoMageShield()
    {
        _shieldHp = (float)(_captainMaxHealth * 0.28);
        _shieldTimer = 8f;
        FxRing.Spawn(_game.WorldRoot, GlobalPosition, 2.0f, Palette.Hex("#9a8cff"), 0.4f);
        _game.Hud.PushMessage($"{_captain.Name}: зеркальный щит!", Palette.Hex("#9a8cff"), 1.4f);
    }

    private void DoSmite(PlayerController player, Vector3 dirToPlayer)
    {
        if (player.State == PlayerState.Dead) return;
        Vector3 origin = GlobalPosition + new Vector3(0, 1.6f, 0) + dirToPlayer * 0.6f;
        Vector3 target = player.GlobalPosition + new Vector3(0, 1.15f, 0);
        Vector3 dir = (target - origin).Normalized();
        var spec = ProjectileSpec.Enemy("holy_bolt", origin, dir * 15f, CaptainDamage(1.25), AttackDirection.Thrust, 0.65f);
        _game.SpawnProjectile(spec);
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

    private void DoExorcism(PlayerController player)
    {
        FxRing.Spawn(_game.WorldRoot, GlobalPosition, 4.2f, Palette.Hex("#ffe08a"), 0.4f);
        if (player.State != PlayerState.Dead && GlobalPosition.DistanceTo(player.GlobalPosition) <= 4.4f && Mathf.Abs(player.GlobalPosition.Y - GlobalPosition.Y) < 2.2f)
        {
            player.ReceiveMagicDamage(CaptainDamage(1.3), 0.6f, "exorcism");
        }
        _game.Hud.PushMessage($"{_captain.Name}: экзорцизм!", Palette.Hex("#ffe08a"), 1.2f);
        Vector3 away = GlobalPosition - player.GlobalPosition;
        away.Y = 0;
        if (away.LengthSquared() > 0.01f) SafeTeleportGround(GlobalPosition + away.Normalized() * 2.2f);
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
            if (player.State != PlayerState.Dead)
            {
                Vector3 d = player.GlobalPosition - aoe.Pos;
                float dy = Mathf.Abs(d.Y);
                d.Y = 0;
                if (d.Length() <= aoe.Radius + 0.25f && dy < 2.4f)
                {
                    player.ReceiveMagicDamage(aoe.Damage, 0.35f, "rune_circle");
                    _game.Hud.PushMessage($"{aoe.Label} взрывается!", aoe.Color, 1.0f);
                }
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
        var (cx, cz) = ForestLayout.ClampPlayable(target.X, target.Z, 1.6f);
        if (Terrain.Height(cx, cz) < Terrain.WaterY + 0.25f)
        {
            // Пробуем сместиться к исходной точке, чтобы не приземлиться в воду.
            for (int k = 1; k <= 4; k++)
            {
                float t = k / 5f;
                float mx = Mathf.Lerp(cx, GlobalPosition.X, t);
                float mz = Mathf.Lerp(cz, GlobalPosition.Z, t);
                if (Terrain.Height(mx, mz) >= Terrain.WaterY + 0.25f) { cx = mx; cz = mz; break; }
            }
        }
        float y = Terrain.Height(cx, cz) + 0.08f;
        // Внутри лагеря на земле под помостом оставляем высоту рельефа (помост — коллизия над головой не мешает).
        GlobalPosition = new Vector3(cx, y, cz);
        Velocity = Vector3.Zero;
    }

    // ===== Поражение, отступление, побег =====

    private void CaptainOnLethal(string source, string ability)
    {
        if (_captain == null || _captainFightOver) return;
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
            _retreatTarget = ForestLayout.CampLocalToWorld(_camp, new Vector3(0f, 0f, ForestLayout.PalisadeRadius + 4f));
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
            var (cx, cz) = ForestLayout.ClampPlayable(target.X, target.Z, 1.5f);
            if (Terrain.Height(cx, cz) < Terrain.WaterY + 0.2f) { cx = GlobalPosition.X; cz = GlobalPosition.Z; }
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
        Vector3 to = foe.GlobalPosition - GlobalPosition;
        to.Y = 0;
        float dist = to.Length();
        Vector3 dir = dist > 0.001f ? to / dist : Vector3.Zero;
        if (_state == EnemyState.Stagger)
        {
            _staggerTimer -= dt;
            if (_staggerTimer <= 0f) _state = EnemyState.Chase;
            GravityAndSlide(Vector3.Zero, dt, true);
            return;
        }
        if (_state == EnemyState.Windup)
        {
            TickFoeWindup(foe, dir, dist, dt);
            return;
        }
        if (_state == EnemyState.Recover)
        {
            FaceDirection(dir, dt, 6f);
            _recoverTimer -= dt;
            GravityAndSlide(Vector3.Zero, dt, true);
            if (_recoverTimer <= 0f) _state = EnemyState.Chase;
            return;
        }
        FaceDirection(dir, dt, 7f);
        if (_state != EnemyState.Chase) _state = EnemyState.Chase;
        float speed = (float)Def.MoveSpeed * (_slowTimer > 0f ? _slowMult : 1f) * (_hasteTimer > 0f ? 1.25f : 1f);
        bool ranged = Def.IsRanged && !Def.ThrowsNet;
        if (ranged)
        {
            Vector3 move;
            if (dist < (float)Def.RetreatRange) move = -dir * speed;
            else if (dist > (float)Def.PreferredMaxRange) move = dir * speed;
            else move = new Vector3(-dir.Z, 0, dir.X) * _strafeDir * speed * 0.4f;
            GravityAndSlide(move, dt, true);
            if (_attackCd <= 0f && dist <= (float)Def.AttackRange && dist >= 2.2f && Mathf.Abs(foe.GlobalPosition.Y - GlobalPosition.Y) < 4.5f)
            {
                _attackCd = (float)Def.AttackCooldown;
                StartWindup(AttackDirection.Thrust, (float)Def.Windup, true, false);
            }
        }
        else
        {
            if (dist > (float)Def.AttackRange * 0.85f) GravityAndSlide(NavigateDirection(foe.GlobalPosition, dir) * speed, dt, true);
            else GravityAndSlide(Vector3.Zero, dt, true);
            if (_attackCd <= 0f && dist <= (float)Def.AttackRange * 0.95f + 0.35f && Mathf.Abs(foe.GlobalPosition.Y - GlobalPosition.Y) < 1.9f)
            {
                _attackCd = (float)Def.AttackCooldown;
                StartWindup(PickDirection(), (float)Def.Windup, false, false);
            }
        }
    }

    private void TickFoeWindup(Enemy foe, Vector3 dir, float dist, float dt)
    {
        _windupTimer += dt;
        if (_windupTimer < _windup * 0.55f) FaceDirection(dir, dt, 4f);
        GravityAndSlide(Vector3.Zero, dt, true);
        if (_windupTimer < _windup) return;
        if (foe != null && IsInstanceValid(foe) && foe.IsAlive && !foe.Dormant)
        {
            double dmgMult = _damageBuffTimer > 0f ? 1.2 : 1.0;
            if (_windupIsRanged)
            {
                float flight = dist / 16f;
                Vector3 origin = GlobalPosition + new Vector3(0, 1.4f, 0) + dir * 0.6f;
                Vector3 tp = foe.GlobalPosition + foe.Velocity * flight * 0.75f + new Vector3(0, 1.1f, 0);
                Vector3 d = (tp - origin).Normalized();
                string kind = string.IsNullOrEmpty(Def.ProjectileKind) ? "arrow" : Def.ProjectileKind;
                var spec = ProjectileSpec.Enemy(kind, origin, d * 16f, Def.Damage * 1.15 * dmgMult, AttackDirection.Thrust, 0.55f);
                spec.Faction = Faction;
                _game.SpawnProjectile(spec);
            }
            else if (dist <= (float)Def.AttackRange + 1.1f && Mathf.Abs(foe.GlobalPosition.Y - GlobalPosition.Y) < 1.9f)
            {
                foe.ReceiveMeleeAttack(_pendingDir, Def.Damage * 1.15 * dmgMult, 1.0, 1.0, "melee", false);
            }
        }
        _recoverTimer = 0.3f;
        _state = EnemyState.Recover;
    }

    // --- Капитаны ---

    private bool TryTickCaptainFoeBattle(PlayerController player, float dt)
    {
        if (!InEventBattle || Faction == 0 || _playerHostileTimer > 0f) return false;
        Enemy foe = PickFoe(dt);
        if (foe == null) return false;
        Vector3 to = foe.GlobalPosition - GlobalPosition;
        to.Y = 0;
        float dist = to.Length();
        Vector3 dir = dist > 0.001f ? to / dist : Vector3.Zero;
        _attackCd = Mathf.Max(0f, _attackCd - dt);
        if (_state == EnemyState.Stagger)
        {
            _staggerTimer -= dt;
            if (_staggerTimer <= 0f) _state = EnemyState.Chase;
            GravityAndSlide(Vector3.Zero, dt, true);
            return true;
        }
        if (_state == EnemyState.Windup)
        {
            _windupTimer += dt;
            if (_windupTimer < _windup * 0.55f) FaceDirection(dir, dt, 4f);
            GravityAndSlide(Vector3.Zero, dt, true);
            if (_windupTimer >= _windup)
            {
                ExecuteFoeStrike(foe, dist);
                _recoverTimer = 0.45f;
                _state = EnemyState.Recover;
                _captainActionRu = "";
            }
            return true;
        }
        if (_state == EnemyState.Recover)
        {
            FaceDirection(dir, dt, 4f);
            _recoverTimer -= dt;
            GravityAndSlide(Vector3.Zero, dt, true);
            if (_recoverTimer <= 0f) _state = EnemyState.Chase;
            return true;
        }
        FaceDirection(dir, dt, 7f);
        _state = EnemyState.Chase;
        float speed = (float)Def.MoveSpeed * (_slowTimer > 0f ? _slowMult : 1f) * (_hasteTimer > 0f ? 1.25f : 1f);
        bool ranged = _captain.Archetype is CaptainArchetype.Ranger or CaptainArchetype.Mage or CaptainArchetype.Priest;
        if (ranged)
        {
            _captainActionRu = "Бьёт чужака";
            Vector3 move;
            if (dist < 6f) move = -dir * speed;
            else if (dist > 11f) move = dir * speed;
            else move = new Vector3(-dir.Z, 0, dir.X) * _strafeDir * speed * 0.4f;
            GravityAndSlide(move, dt, true);
            if (_attackCd <= 0f && dist <= 14f && dist >= 2.5f && Mathf.Abs(foe.GlobalPosition.Y - GlobalPosition.Y) < 4.5f)
            {
                _attackCd = (float)Def.AttackCooldown * 0.85f;
                _foeRanged = true;
                StartWindup(AttackDirection.Thrust, (float)Def.Windup, true, false);
            }
        }
        else
        {
            _captainActionRu = "Атакует чужака";
            if (dist > (float)Def.AttackRange * 0.85f) GravityAndSlide(NavigateDirection(foe.GlobalPosition, dir) * speed, dt, true);
            else GravityAndSlide(Vector3.Zero, dt, true);
            if (_attackCd <= 0f && dist <= (float)Def.AttackRange * 0.95f + 0.35f && Mathf.Abs(foe.GlobalPosition.Y - GlobalPosition.Y) < 1.9f)
            {
                _attackCd = (float)Def.AttackCooldown * 0.9f;
                _foeRanged = false;
                StartWindup(PickDirection(), (float)Def.Windup, false, false);
            }
        }
        return true;
    }

    private void ExecuteFoeStrike(Enemy foe, float dist)
    {
        if (foe == null || !foe.IsAlive) return;
        if (_foeRanged)
        {
            float flight = dist / 15f;
            Vector3 origin = GlobalPosition + new Vector3(0, 1.5f, 0) + Forward() * 0.6f;
            Vector3 target = foe.GlobalPosition + foe.Velocity * flight * 0.75f + new Vector3(0, 1.1f, 0);
            Vector3 d = (target - origin).Normalized();
            string kind = string.IsNullOrEmpty(Def.ProjectileKind) ? "arrow" : Def.ProjectileKind;
            var spec = ProjectileSpec.Enemy(kind, origin, d * 15f, CaptainDamage(1.1), AttackDirection.Thrust, 0.65f);
            spec.Faction = Faction;
            _game.SpawnProjectile(spec);
        }
        else
        {
            if (dist > (float)Def.AttackRange + 1.9f) return;
            if (Mathf.Abs(foe.GlobalPosition.Y - GlobalPosition.Y) > 2.0f) return;
            foe.ReceiveMeleeAttack(_pendingDir, CaptainDamage(1.25), 1.0, 1.0, "melee", false);
        }
    }
}
