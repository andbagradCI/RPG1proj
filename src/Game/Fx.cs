using Godot;

namespace Rpg1.Game;

/// <summary>Расширяющееся кольцо-вспышка для AoE-эффектов серого бокса.</summary>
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
