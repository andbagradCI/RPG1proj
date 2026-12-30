using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

public enum ProjectileHitResult
{
    Hit,
    Blocked,
    Evaded,
    Ignored,
}

public sealed class ProjectileSpec
{
    public string Kind = "arrow";
    public bool FromPlayer;
    public Vector3 Position;
    public Vector3 Velocity;
    public double Damage;
    public AttackDirection Direction = AttackDirection.Thrust;
    public bool HasTargetPoint;
    public Vector3 TargetPoint;
    public float TravelTime = 0.5f;
    public float ExplosionRadius = 4.5f;
    public float Radius = 0.55f;
    public float Lifetime = 4f;
    /// <summary>Сторона-владелец снаряда в событийной битве (0 — обычный враг/игрок; 1/2 — враждующие группы события).</summary>
    public int Faction = 0;
    /// <summary>Урон горения в секунду для огненной руны (5 обычная / 10 «Пекло»).</summary>
    public double BurnDps = 5.0;

    public static ProjectileSpec Player(string kind, Vector3 origin, Vector3 velocity, double damage, AttackDirection dir)
    {
        return new ProjectileSpec
        {
            Kind = kind, FromPlayer = true, Position = origin, Velocity = velocity, Damage = damage, Direction = dir,
        };
    }

    public static ProjectileSpec Enemy(string kind, Vector3 origin, Vector3 velocity, double damage, AttackDirection dir, float radius)
    {
        return new ProjectileSpec
        {
            Kind = kind, FromPlayer = false, Position = origin, Velocity = velocity, Damage = damage, Direction = dir,
            Radius = radius, Lifetime = 5f,
        };
    }
}

/// <summary>Снаряд или руна. Ручная проверка попаданий по плоскостям — дёшево и предсказуемо для серого бокса.</summary>
public partial class Projectile : Node3D
{
    private ProjectileSpec _spec;
    private GameRoot _game;
    private float _life;
    private Vector3 _startPos;
    private float _travel;
    private Vector3 _velocity;
    private bool _exploded;

    public void Setup(GameRoot game, ProjectileSpec spec)
    {
        _game = game;
        _spec = spec;
        _startPos = spec.Position;
        _velocity = spec.Velocity;
        _life = spec.Lifetime;
        Position = spec.Position;
    }

    public override void _Ready()
    {
        if (!_spec.HasTargetPoint && _spec.Velocity.LengthSquared() > 0.001f)
        {
            LookAt(GlobalPosition + _spec.Velocity, Vector3.Up);
        }
        switch (_spec.Kind)
        {
            case "arrow":
                Palette.Box(new Vector3(0.05f, 0.05f, 0.7f), Palette.Hex("#e6dcc3"), Vector3.Zero, true, this);
                Palette.Box(new Vector3(0.07f, 0.07f, 0.14f), Palette.Hex("#bfc7d0"), new Vector3(0, 0, -0.38f), true, this);
                break;
            case "net":
            {
                var mi = Palette.Box(new Vector3(1.0f, 0.04f, 1.0f), new Color(0.85f, 0.87f, 0.92f, 0.45f), Vector3.Zero, true, this);
                mi.MaterialOverride = Palette.Unshaded(new Color(0.85f, 0.87f, 0.92f, 0.45f));
                Palette.Box(new Vector3(0.08f, 0.08f, 1.0f), new Color(0.75f, 0.78f, 0.85f, 0.7f), Vector3.Zero, true, this);
                Palette.Box(new Vector3(1.0f, 0.08f, 0.08f), new Color(0.75f, 0.78f, 0.85f, 0.7f), Vector3.Zero, true, this);
                break;
            }
            case "fire_bolt":
                Palette.Sphere(0.27f, Palette.Hex("#ff8a3d"), Vector3.Zero, true, this);
                Palette.Sphere(0.15f, Palette.Hex("#ffe08a"), Vector3.Zero, true, this);
                break;
            case "spirit_bolt":
                Palette.Sphere(0.25f, Palette.Hex("#6fe3d0"), Vector3.Zero, true, this);
                Palette.Sphere(0.13f, Palette.Hex("#e6fff9"), Vector3.Zero, true, this);
                break;
            case "fire_rune":
                Palette.Sphere(0.32f, Palette.Hex("#ff7a2f"), Vector3.Zero, true, this);
                Palette.Sphere(0.17f, Palette.Hex("#ffe08a"), Vector3.Zero, true, this);
                break;
            case "enemy_magic":
                Palette.Sphere(0.22f, Palette.Hex("#b070ff"), Vector3.Zero, true, this);
                Palette.Sphere(0.11f, Palette.Hex("#e8d2ff"), Vector3.Zero, true, this);
                break;
            case "holy_bolt":
                Palette.Sphere(0.22f, Palette.Hex("#ffe08a"), Vector3.Zero, true, this);
                Palette.Sphere(0.11f, Palette.Hex("#ffffff"), Vector3.Zero, true, this);
                break;
        }
        if (!_spec.FromPlayer)
        {
            string sfx = _spec.Kind switch
            {
                "arrow" => "arrow_shot",
                "net" => "net_throw",
                "holy_bolt" => "holy_cast",
                _ => "enemy_magic_cast",
            };
            Sfx.PlayAt(sfx, _spec.Position + new Vector3(0f, 1.25f, 0f), 0f, 1f);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        if (_spec.HasTargetPoint)
        {
            _travel += dt;
            float k = Mathf.Clamp(_travel / Mathf.Max(0.05f, _spec.TravelTime), 0f, 1f);
            Vector3 p = _startPos.Lerp(_spec.TargetPoint, k);
            p.Y += Mathf.Sin(k * Mathf.Pi) * 2.0f;
            GlobalPosition = p;
            if (k >= 1f && !_exploded)
            {
                _exploded = true;
                Explode();
            }
            return;
        }

        GlobalPosition += _velocity * dt;
        _life -= dt;

        Vector3 p2 = GlobalPosition;
        if (_spec.Kind == "net") RotateY(4f * dt);
        RegionLayoutBase bounds = RegionLayouts.Current;
        if (p2.X < bounds.WorldMinX || p2.X > bounds.WorldMaxX
            || p2.Z < bounds.WorldMinZ || p2.Z > bounds.WorldMaxZ || _life <= 0f)
        {
            QueueFree();
            return;
        }

        if (_spec.FromPlayer)
        {
            foreach (Enemy e in _game.Enemies)
            {
                if (e == null || !e.IsAlive) continue;
                Vector3 center = e.GlobalPosition + new Vector3(0, 1.0f, 0);
                Vector3 d = center - p2;
                Vector2 flat = new(d.X, d.Z);
                if (flat.Length() <= _spec.Radius + 0.55f && Mathf.Abs(d.Y) <= 1.3f)
                {
                    OnHitEnemy(e);
                    return;
                }
            }
        }
        else if (_spec.Faction != 0)
        {
            // Снаряд враждующей группы события: попадает только в живых врагов противоположной стороны.
            foreach (Enemy e in _game.Enemies)
            {
                if (e == null || !e.IsAlive || e.Dormant || e.Faction == 0 || e.Faction == _spec.Faction) continue;
                Vector3 center = e.GlobalPosition + new Vector3(0, 1.0f, 0);
                Vector3 d = center - p2;
                Vector2 flat = new(d.X, d.Z);
                if (flat.Length() <= _spec.Radius + 0.85f && Mathf.Abs(d.Y) <= 1.6f)
                {
                    e.ReceiveFoeProjectile(_spec.Damage, _spec.Kind);
                    FxRing.Spawn(_game.WorldRoot, e.GlobalPosition, 0.8f, _spec.Kind == "arrow" ? Palette.Hex("#ffd98a") : Palette.Hex("#b070ff"), 0.2f);
                    QueueFree();
                    return;
                }
            }
        }
        else
        {
            PlayerController player = _game.Player;
            if (player == null) return;
            Vector3 d = player.GlobalPosition + new Vector3(0, 1.1f, 0) - p2;
            Vector2 flat = new(d.X, d.Z);
            if (flat.Length() <= _spec.Radius + 0.55f && Mathf.Abs(d.Y) < 2.4f)
            {
                ProjectileHitResult r = player.ReceiveProjectile(_spec.Kind, _spec.Direction, _spec.Damage);
                Color fxColor = _spec.Kind == "net" ? Palette.Hex("#d0b0ff") : Palette.Hex("#ff6a5a");
                FxRing.Spawn(_game.WorldRoot, player.GlobalPosition, r == ProjectileHitResult.Blocked ? 1.3f : 0.8f, fxColor, 0.22f);
                QueueFree();
            }
        }
    }

    private void OnHitEnemy(Enemy e)
    {
        if (_spec.Kind == "fire_bolt")
        {
            _game.DealSpellDamage(e, _spec.Damage, true, 0.3f, "fire_bolt");
            FxRing.Spawn(_game.WorldRoot, e.GlobalPosition, 1.3f, Palette.Hex("#ff8a3d"), 0.25f);
            Sfx.PlayAt("fire_bolt_impact", e.GlobalPosition + new Vector3(0f, 1.1f, 0f), 0f, 1f);
        }
        else if (_spec.Kind == "spirit_bolt")
        {
            _game.DealSpellDamage(e, _spec.Damage, true, 0.15f, "spirit_bolt");
            e.ApplySlow(0.75f, 2.0f);
            FxRing.Spawn(_game.WorldRoot, e.GlobalPosition, 1.2f, Palette.Hex("#6fe3d0"), 0.25f);
            Sfx.PlayAt("spirit_bolt_impact", e.GlobalPosition + new Vector3(0f, 1.1f, 0f), 0f, 1f);
        }
        QueueFree();
    }

    private void Explode()
    {
        FxRing.Spawn(_game.WorldRoot, _spec.TargetPoint, _spec.ExplosionRadius, Palette.Hex("#ff7a2f"), 0.5f);
        FxRing.Spawn(_game.WorldRoot, _spec.TargetPoint, _spec.ExplosionRadius * 0.6f, Palette.Hex("#ffe08a"), 0.35f);
        Sfx.PlayAt(_spec.Kind == "fire_rune" ? "fire_rune_burst" : "shockwave", _spec.TargetPoint + new Vector3(0f, 0.5f, 0f), 0f, 1f);
        foreach (Enemy e in _game.Enemies)
        {
            if (e == null || !e.IsAlive) continue;
            if (Mathf.Abs(e.GlobalPosition.Y - _spec.TargetPoint.Y) > 2.4f) continue;
            Vector3 d = e.GlobalPosition - _spec.TargetPoint;
            d.Y = 0;
            if (d.Length() <= _spec.ExplosionRadius + 0.3f)
            {
                _game.DealSpellDamage(e, _spec.Damage, true, 0.6f, "fire_rune");
                e.ApplyBurn(4f, (float)_spec.BurnDps);
            }
        }
        QueueFree();
    }
}
