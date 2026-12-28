using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>Дух-хранитель (финал Мудрости): призрачный волк 15 секунд атакует ближайших врагов.</summary>
public partial class SpiritWolf : Node3D
{
    private GameRoot _game;
    private PlayerController _owner;
    private float _life = 15f;
    private float _attackTimer;
    private Enemy _target;
    private float _bob;
    private double _damage = AbilityDefs.SpiritGuardian.BaseDamage;
    // Волк не убегает далеко от хозяина (важно для постоянного спутника — сета Егеря 6 «Свора»).
    private const float OwnerLeash = 9f;
    private const float OwnerRelease = 11.5f;

    public void Setup(GameRoot game, PlayerController owner, Vector3 pos, int index = 0, double damage = 0, float lifetime = 0f)
    {
        _game = game;
        _owner = owner;
        Position = pos;
        if (damage > 0) _damage = damage;
        if (lifetime > 0) _life = lifetime;
        _attackTimer = index * 0.45f;
        if (index == 1)
        {
            // Второй дух («Совет духов») чуть меньше и прозрачнее.
            Scale = new Vector3(0.85f, 0.85f, 0.85f);
        }
    }

    public override void _Ready()
    {
        float a = 0.72f;
        Color body = new Color(0.45f, 0.88f, 0.78f, a);
        Color dark = new Color(0.28f, 0.66f, 0.6f, a);
        Palette.Box(new Vector3(0.42f, 0.42f, 1.05f), body, new Vector3(0, 0.65f, 0), true, this);
        Palette.Box(new Vector3(0.36f, 0.36f, 0.42f), dark, new Vector3(0, 0.86f, -0.62f), true, this);
        Palette.Box(new Vector3(0.12f, 0.22f, 0.12f), dark, new Vector3(-0.12f, 1.1f, -0.58f), true, this);
        Palette.Box(new Vector3(0.12f, 0.22f, 0.12f), dark, new Vector3(0.12f, 1.1f, -0.58f), true, this);
        Palette.Box(new Vector3(0.14f, 0.14f, 0.55f), body, new Vector3(0, 0.82f, 0.72f), true, this);
        foreach (float sx in new[] { -0.16f, 0.16f })
        {
            foreach (float sz in new[] { -0.38f, 0.38f })
                Palette.Box(new Vector3(0.1f, 0.46f, 0.1f), dark, new Vector3(sx, 0.23f, sz), true, this);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        _life -= dt;
        _attackTimer -= dt;
        _bob += dt;
        if (_life <= 0f)
        {
            QueueFree();
            return;
        }

        if (_game == null || _owner == null) return;
        FindTarget();

        if (_target != null)
        {
            Vector3 to = _target.GlobalPosition - GlobalPosition;
            to.Y = 0;
            float dist = to.Length();
            Vector3 dir = dist > 0.01f ? to / dist : Vector3.Zero;
            Vector3 side = new Vector3(-dir.Z, 0, dir.X);
            Vector3 goal = _target.GlobalPosition - dir * 1.45f + side * 0.7f;
            Vector3 move = goal - GlobalPosition;
            move.Y = 0;
            if (move.Length() > 0.15f)
            {
                Vector3 step = move.Normalized() * Mathf.Min(8.5f * dt, move.Length());
                GlobalPosition += step;
            }
            if (dist < 3.2f) LookAt(new Vector3(_target.GlobalPosition.X, GlobalPosition.Y, _target.GlobalPosition.Z), Vector3.Up);
            if (dist <= 2.2f && _attackTimer <= 0f)
            {
                _attackTimer = 1.2f;
                _game.DealSpellDamage(_target, _damage, false, 0.12f, "spirit_wolf");
                FxRing.Spawn(_game.WorldRoot, _target.GlobalPosition, 0.9f, Palette.Hex("#8fe0c8"), 0.2f);
            }
        }
        else
        {
            // Держится рядом с хозяином.
            Vector3 offset = new Vector3(1.4f, 0, 1.2f);
            Vector3 goal = _owner.GlobalPosition + offset;
            Vector3 move = goal - GlobalPosition;
            move.Y = 0;
            if (move.Length() > 0.3f) GlobalPosition += move.Normalized() * Mathf.Min(6f * dt, move.Length());
        }
        Position += new Vector3(0, Mathf.Sin(_bob * 4f) * 0.25f * dt, 0);
    }

    private void FindTarget()
    {
        if (_target != null)
        {
            float fromOwner = FlatDistance(_target.GlobalPosition, _owner.GlobalPosition);
            if (!_target.IsAlive || _target.GlobalPosition.DistanceTo(GlobalPosition) > 18f || fromOwner > OwnerRelease)
            {
                _target = null;
            }
        }
        if (_target != null) return;
        float best = 18f;
        foreach (Enemy e in _game.Enemies)
        {
            if (e == null || !e.IsAlive) continue;
            if (FlatDistance(e.GlobalPosition, _owner.GlobalPosition) > OwnerLeash) continue;
            float d = e.GlobalPosition.DistanceTo(GlobalPosition);
            if (d < best)
            {
                best = d;
                _target = e;
            }
        }
    }

    private static float FlatDistance(Vector3 a, Vector3 b)
    {
        float dx = a.X - b.X;
        float dz = a.Z - b.Z;
        return Mathf.Sqrt(dx * dx + dz * dz);
    }
}
