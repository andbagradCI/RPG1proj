using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>Расширяющееся кольцо-вспышка для AoE-эффектов и ударов.</summary>
public partial class FxRing : Node3D
{
    private MeshInstance3D _mesh;
    private StandardMaterial3D _mat;
    private float _t;
    private float _duration = 0.4f;
    private float _radius = 3f;
    private Color _color;

    public static FxRing Spawn(Node parent, Vector3 pos, float radius, Color color, float duration = 0.4f)
    {
        var ring = new FxRing { Position = pos + new Vector3(0, 0.06f, 0), _duration = duration, _radius = radius, _color = color };
        parent.AddChild(ring);
        return ring;
    }

    public override void _Ready()
    {
        _mat = Palette.Unshaded(_color, 0.75f);
        _mesh = new MeshInstance3D
        {
            Mesh = new CylinderMesh { TopRadius = 1f, BottomRadius = 1f, Height = 0.02f, RadialSegments = 36, Rings = 1 },
            MaterialOverride = _mat,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            Scale = new Vector3(0.1f, 1, 0.1f) * _radius,
        };
        AddChild(_mesh);
    }

    public override void _Process(double delta)
    {
        _t += (float)delta;
        float k = Mathf.Clamp(_t / _duration, 0f, 1f);
        float s = Mathf.Lerp(0.25f, 1f, 1f - Mathf.Pow(1f - k, 2f)) * _radius;
        _mesh.Scale = new Vector3(s, 1, s);
        _mat.AlbedoColor = new Color(_color.R, _color.G, _color.B, 0.75f * (1f - k));
        if (k >= 1f) QueueFree();
    }
}

/// <summary>Дуга взмаха оружием: светящийся серп, расширяется и тает за доли секунды — даёт «импульс» атаке.</summary>
public partial class FxSlash : Node3D
{
    private MeshInstance3D _mesh;
    private StandardMaterial3D _mat;
    private float _t;
    private float _duration = 0.22f;
    private Color _color;
    private float _scaleStart = 0.72f;
    private float _scaleEnd = 1.16f;

    public static FxSlash Spawn(Node parent, Vector3 pos, float yaw, AttackDirection dir, Color color, float size = 2.4f, float duration = 0.22f)
    {
        var fx = new FxSlash
        {
            Position = pos + new Vector3(0f, 1.15f, 0f),
            Rotation = new Vector3(0f, yaw, 0f),
            _duration = duration,
            _color = color,
        };
        fx.BuildArc(dir, size);
        parent.AddChild(fx);
        return fx;
    }

    private void BuildArc(AttackDirection dir, float size)
    {
        bool overhead = dir == AttackDirection.Overhead;
        bool reverse = dir == AttackDirection.Right;
        bool thrust = dir == AttackDirection.Thrust;
        var verts = new System.Collections.Generic.List<Vector3>();
        var normals = new System.Collections.Generic.List<Vector3>();
        var colors = new System.Collections.Generic.List<Color>();
        var indices = new System.Collections.Generic.List<int>();
        const int seg = 14;
        float r0 = thrust ? size * 0.18f : size * 0.42f;
        float r1 = thrust ? size * 0.55f : size * 0.95f;
        float sweep = thrust ? 0.42f : 1.55f;
        for (int i = 0; i <= seg; i++)
        {
            float f = i / (float)seg;
            float a = Mathf.Lerp(-sweep, sweep, f);
            if (reverse) a = -a;
            float taper = Mathf.Sin(f * Mathf.Pi);
            float inner = Mathf.Lerp(r0, r1 - 0.18f, taper);
            float outer = Mathf.Lerp(r1 - 0.35f, r1, taper);
            Vector3 pInner, pOuter;
            if (overhead)
            {
                // Вертикальная дуга сверху вниз перед персонажем (плоскость YZ).
                float ang = Mathf.Lerp(-1.25f, 1.05f, f);
                Vector3 d = new Vector3(0f, Mathf.Cos(ang), -Mathf.Sin(ang));
                pInner = d * inner;
                pOuter = d * outer;
                Vector3 n = new Vector3(1f, 0f, 0f);
                normals.Add(n); normals.Add(n);
            }
            else
            {
                // Горизонтальная дуга слева направо (плоскость XZ, вперёд — -Z).
                pInner = new Vector3(Mathf.Sin(a) * inner, 0.15f * Mathf.Sin(f * Mathf.Pi * 2f), -Mathf.Cos(a) * inner);
                pOuter = new Vector3(Mathf.Sin(a) * outer, 0.15f * Mathf.Sin(f * Mathf.Pi * 2f), -Mathf.Cos(a) * outer);
                Vector3 n = Vector3.Up;
                normals.Add(n); normals.Add(n);
            }
            verts.Add(pInner); verts.Add(pOuter);
            Color ci = new Color(1f, 1f, 1f, taper * 0.35f);
            Color co = new Color(1f, 1f, 1f, taper);
            colors.Add(ci); colors.Add(co);
            if (i < seg)
            {
                int b = i * 2;
                indices.Add(b); indices.Add(b + 1); indices.Add(b + 2);
                indices.Add(b + 1); indices.Add(b + 3); indices.Add(b + 2);
            }
        }
        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = verts.ToArray();
        arrays[(int)Mesh.ArrayType.Normal] = normals.ToArray();
        arrays[(int)Mesh.ArrayType.Color] = colors.ToArray();
        arrays[(int)Mesh.ArrayType.Index] = indices.ToArray();
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        _mat = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            VertexColorUseAsAlbedo = true,
            CullMode = BaseMaterial3D.CullModeEnum.Disabled,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            BlendMode = BaseMaterial3D.BlendModeEnum.Add,
            AlbedoColor = _color,
            NoDepthTest = false,
        };
        _mesh = new MeshInstance3D
        {
            Mesh = mesh,
            MaterialOverride = _mat,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            Scale = Vector3.One * _scaleStart,
        };
        AddChild(_mesh);
    }

    public override void _Process(double delta)
    {
        _t += (float)delta;
        float k = Mathf.Clamp(_t / _duration, 0f, 1f);
        float s = Mathf.Lerp(_scaleStart, _scaleEnd, 1f - Mathf.Pow(1f - k, 2f));
        if (_mesh != null) _mesh.Scale = Vector3.One * s;
        float a = Mathf.Pow(1f - k, 1.3f);
        if (_mat != null) _mat.AlbedoColor = new Color(_color.R, _color.G, _color.B, a);
        if (k >= 1f) QueueFree();
    }
}

/// <summary>Вспышка искр в точке удара (одноразовые частицы + короткий свет).</summary>
public partial class FxBurst : Node3D
{
    private float _t;
    private float _life = 0.45f;
    private OmniLight3D _light;
    private float _lightEnergy;

    public static FxBurst Spawn(Node parent, Vector3 pos, Vector3 direction, Color color, int count = 10, float strength = 5f)
    {
        var fx = new FxBurst { Position = pos };
        parent.AddChild(fx);
        var particles = new CpuParticles3D
        {
            Amount = Mathf.Max(4, count),
            Lifetime = 0.32f,
            OneShot = true,
            Explosiveness = 0.95f,
            Direction = direction.LengthSquared() > 0.01f ? direction.Normalized() : Vector3.Up,
            Spread = 55f,
            InitialVelocityMin = strength * 0.45f,
            InitialVelocityMax = strength,
            Gravity = new Vector3(0f, -9f, 0f),
            ScaleAmountMin = 0.5f,
            ScaleAmountMax = 1.2f,
            Mesh = new QuadMesh { Size = new Vector2(0.12f, 0.12f) },
            MaterialOverride = new StandardMaterial3D
            {
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                AlbedoColor = color,
                AlbedoTexture = EnvTextures.SoftDot,
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                BlendMode = BaseMaterial3D.BlendModeEnum.Add,
                CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                BillboardMode = BaseMaterial3D.BillboardModeEnum.Enabled,
                VertexColorUseAsAlbedo = true,
            },
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        fx.AddChild(particles);
        particles.Emitting = true;
        fx._lightEnergy = (color.R + color.G + color.B) > 0.3f ? 1.4f : 1f;
        fx._light = new OmniLight3D
        {
            LightColor = color,
            LightEnergy = fx._lightEnergy,
            OmniRange = 4.5f,
            Position = Vector3.Zero,
        };
        fx.AddChild(fx._light);
        return fx;
    }

    public override void _Process(double delta)
    {
        _t += (float)delta;
        if (_light != null) _light.LightEnergy = _lightEnergy * Mathf.Clamp(1f - _t / _life, 0f, 1f);
        if (_t >= _life) QueueFree();
    }
}
