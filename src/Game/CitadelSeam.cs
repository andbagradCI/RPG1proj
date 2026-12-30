using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>
/// «Шов» на входе в цитадель: светящаяся гранёная завеса между воротными башнями.
/// Печать (полководец жив, штурм не начат) — тонкий мерцающий шов и коллизия, вход закрыт.
/// Штурм — завеса разворачивается в полную стену, запирая арену (доступ к остальной локации закрыт).
/// Победа — шов разрывается, проход открыт.
/// </summary>
public partial class CitadelSeam : Node3D
{
    public const float InteractRadius = 5.4f;

    public Vector3 GateWorld { get; private set; }
    public bool Sealed { get; private set; } = true;
    public bool AssaultActive { get; private set; }

    private StaticBody3D _body;
    private CollisionShape3D _shape;
    private MeshInstance3D _curtain;
    private MeshInstance3D _core;
    private ShaderMaterial _mat;
    private OmniLight3D _light;
    private Node3D _frame;
    private AudioStreamPlayer3D _hum;
    private MeshInstance3D[] _crystals = System.Array.Empty<MeshInstance3D>();

    public void Place(CampDef citadel, float groundY, Color color)
    {
        Vector3 local = new Vector3(0f, 0f, RegionLayoutBase.CitadelGateZ);
        Position = RegionLayouts.Current.CampLocalToWorld(citadel, local);
        Position = new Vector3(Position.X, groundY, Position.Z);
        Rotation = new Vector3(0f, citadel.Yaw, 0f);
        GateWorld = Position;
        Build(color);
        SetState(sealedNow: true, assault: false);
    }

    private static Vector3 V(float x, float y, float z) => new(x, y, z);

    private void Build(Color color)
    {
        // Коллизия поперёк ворот (между створками-пилонами).
        _body = new StaticBody3D { Name = "SeamBlocker" };
        AddChild(_body);
        _shape = new CollisionShape3D
        {
            Shape = new BoxShape3D { Size = new Vector3(7.4f, 6.0f, 0.9f) },
            Position = V(0, 3.0f, 0f),
        };
        _body.AddChild(_shape);

        // Гранёные кристаллы-печати на створках и перекладине.
        _frame = new Node3D { Name = "SeamFrame" };
        AddChild(_frame);
        var crystalMat = FacetedPalette.Glow(color, 1.6f);
        var darkMat = FacetedPalette.Metal(color.Darkened(0.45f));
        var crystals = new System.Collections.Generic.List<MeshInstance3D>();
        foreach (float sx in new[] { -1f, 1f })
        {
            AddCrystalMesh(_frame, V(sx * 3.45f, 1.05f, 0.34f), new Vector3(0.26f, 0.95f, 0.26f), crystalMat, crystals);
            AddCrystalMesh(_frame, V(sx * 3.45f, 2.85f, 0.34f), new Vector3(0.2f, 0.42f, 0.2f), crystalMat, crystals);
            AddCrystalMesh(_frame, V(sx * 3.45f, 4.65f, 0.34f), new Vector3(0.2f, 0.5f, 0.2f), crystalMat, crystals);
            AddFacet(_frame, FacetedMeshes.Cylinder(6, 0.7f), V(sx * 3.45f, 5.35f, 0.3f), new Vector3(0.58f, 0.42f, 0.58f), darkMat);
        }
        AddCrystalMesh(_frame, V(0f, 6.05f, 0.34f), new Vector3(0.34f, 0.52f, 0.26f), crystalMat, crystals);
        _crystals = crystals.ToArray();

        // Завеса-шов: плоский гранёный занавес с шейдером.
        _mat = new ShaderMaterial { Shader = BuildShader() };
        _mat.SetShaderParameter("seam_color", color);
        _curtain = new MeshInstance3D
        {
            Name = "SeamCurtain",
            Mesh = new QuadMesh { Size = new Vector2(7.0f, 5.9f) },
            MaterialOverride = _mat,
            Position = V(0f, 2.95f, 0f),
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        AddChild(_curtain);

        // Яркая нить шва по центру.
        _core = new MeshInstance3D
        {
            Name = "SeamCore",
            Mesh = new QuadMesh { Size = new Vector2(0.32f, 5.8f) },
            MaterialOverride = new StandardMaterial3D
            {
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                AlbedoColor = color.Lightened(0.35f),
                BillboardMode = BaseMaterial3D.BillboardModeEnum.Disabled,
                CullMode = BaseMaterial3D.CullModeEnum.Disabled,
            },
            Position = V(0f, 2.95f, 0.06f),
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        AddChild(_core);

        _light = new OmniLight3D
        {
            Position = V(0f, 3.2f, 1.2f),
            LightColor = color,
            LightEnergy = 1.2f,
            OmniRange = 9f,
        };
        AddChild(_light);
        _hum = Sfx.AttachLoop3D(this, "seam_hum", V(0f, 2.6f, 0f), 0f, 1f);
    }

    private static void AddFacet(Node3D parent, Mesh mesh, Vector3 pos, Vector3 scale, Material mat)
    {
        parent.AddChild(new MeshInstance3D
        {
            Mesh = mesh,
            MaterialOverride = mat,
            Position = pos,
            Scale = scale,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        });
    }

    private static void AddCrystalMesh(Node3D parent, Vector3 pos, Vector3 scale, Material mat, System.Collections.Generic.List<MeshInstance3D> list)
    {
        var mi = new MeshInstance3D
        {
            Mesh = FacetedMeshes.Crystal(),
            MaterialOverride = mat,
            Position = pos,
            Scale = scale,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        parent.AddChild(mi);
        list.Add(mi);
    }

    private static Shader _shader;

    private static Shader BuildShader()
    {
        if (_shader != null) return _shader;
        _shader = new Shader
        {
            Code = @"
shader_type spatial;
render_mode unshaded, cull_disabled, blend_add, depth_draw_never;
uniform vec4 seam_color : source_color;
uniform float intensity = 1.0;
uniform float seal_mix = 0.12;
uniform float flow = 1.0;

void fragment() {
    vec2 p = UV * 2.0 - 1.0;
    float t = TIME * flow;
    float wobble = sin(UV.y * 9.0 + t * 2.1) * 0.045 + sin(UV.y * 23.0 - t * 3.4) * 0.018;
    float px = p.x + wobble;
    // Вертикальные грани-полосы.
    float facet = abs(fract(px * 4.5 + UV.y * 0.6) - 0.5) * 2.0;
    float facetEdge = smoothstep(0.72, 1.0, facet);
    // Пульсирующая рябь.
    float ripple = 0.5 + 0.5 * sin(UV.y * 14.0 - t * 2.8 + px * 4.0);
    float vertical = smoothstep(1.0, 0.86, abs(p.y));
    float edge = smoothstep(1.0, 0.82, abs(p.x));
    // Центральный шов-щель.
    float core = smoothstep(0.085, 0.015, abs(px)) * (0.55 + 0.45 * sin(UV.y * 12.0 + t * 5.0));
    float coreHalo = smoothstep(0.25, 0.02, abs(px)) * 0.28;
    // Полотно стены (при штурме) из полупрозрачных гранёных панелей.
    float panels = seal_mix * (0.07 + 0.20 * (1.0 - facet) + 0.22 * facetEdge) * (0.65 + 0.35 * ripple);
    float grid = seal_mix * step(0.93, fract(UV.y * 8.0 - t * 0.35)) * 0.11;
    float alpha = (core * 1.15 + coreHalo + (panels + grid) * edge * vertical) * intensity;
    vec3 col = seam_color.rgb * (0.85 + 0.75 * core + 0.35 * ripple);
    ALBEDO = col * (0.9 + intensity * 0.45);
    ALPHA = clamp(alpha, 0.0, 0.95);
}
",
        };
        return _shader;
    }

    /// <summary>Режим завесы: печать (вход закрыт), активный штурм (арена заперта) или открытый проход.</summary>
    public void SetState(bool sealedNow, bool assault)
    {
        Sealed = sealedNow;
        AssaultActive = assault && sealedNow;
        if (_shape != null) _shape.SetDeferred(CollisionShape3D.PropertyName.Disabled, !sealedNow);
        bool open = !sealedNow;
        Visible = !open;
        if (_hum != null && IsInstanceValid(_hum))
        {
            if (open)
            {
                _hum.Stop();
            }
            else
            {
                _hum.VolumeDb = AssaultActive ? -14f : -17f;
                _hum.PitchScale = AssaultActive ? 1.14f : 1f;
                if (!_hum.Playing) _hum.Play();
            }
        }
        if (open) return;
        _mat?.SetShaderParameter("intensity", AssaultActive ? 1.9f : 0.95f);
        _mat?.SetShaderParameter("seal_mix", AssaultActive ? 1.0f : 0.12f);
        _mat?.SetShaderParameter("flow", AssaultActive ? 1.35f : 0.9f);
        if (_light != null)
        {
            _light.LightEnergy = AssaultActive ? 2.4f : 1.1f;
            _light.OmniRange = AssaultActive ? 13f : 9f;
        }
        if (_core != null) _core.Scale = new Vector3(AssaultActive ? 1.6f : 1f, 1f, 1f);
    }

    public void SetColor(Color color)
    {
        _mat?.SetShaderParameter("seam_color", color);
        if (_light != null) _light.LightColor = color;
    }
}
