using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>
/// Кровотечение (сет Егеря 2 «Кровопускание»). Отдельный DoT, не зависящий от огня и адаптаций.
/// </summary>
public partial class Enemy
{
    private float _bleedTimer;
    private double _bleedDps;

    public void ApplyBleed(float seconds, float dps)
    {
        if (_state == EnemyState.Dead || Dormant) return;
        _bleedTimer = Mathf.Max(_bleedTimer, seconds);
        _bleedDps = Mathf.Max(_bleedDps, dps);
    }

    public bool IsBleeding => _bleedTimer > 0f;

    /// <summary>Тик кровотечения (вызывается из _PhysicsProcess).</summary>
    private void TickBleed(float dt)
    {
        if (_bleedTimer <= 0f) return;
        _bleedTimer -= dt;
        double dmg = _bleedDps * dt;
        if (dmg <= 0) return;
        if (_captain != null)
        {
            Health -= dmg;
            RecordCaptainDamage("bleed", dmg);
            if (Health <= 0)
            {
                KilledByPlayer = true;
                CaptainOnLethal("melee", "bleed");
            }
        }
        else
        {
            Health -= dmg;
            if (Health <= 0)
            {
                KilledByPlayer = true;
                Die();
            }
        }
        if (_bleedTimer <= 0f) _bleedDps = 0;
    }
}
