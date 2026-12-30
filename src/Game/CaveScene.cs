using System.Collections.Generic;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>
/// Пещера-хаб: статичная сцена-меню. Фасеточное логово тролля в стиле «Гранёный камень»:
/// каменные глыбы, сталактиты, корни, костёр с искрами, светящиеся кристаллы, факелы и сам тролль (CharacterRig).
/// </summary>
public partial class CaveScene : Node3D
{
    public Camera3D Camera { get; private set; }

    private readonly List<(OmniLight3D light, float energy, float phase, float speed)> _flickers = new();
    private readonly List<(Node3D node, float baseScale, float phase)> _flames = new();
    private readonly List<(MeshInstance3D glow, Color color, float phase, float amp)> _glows = new();
    private CharacterRig _trollRig;
    private float _time;

    public override void _Ready()
    {
        BuildEnvironment();
        BuildCave();
        BuildTroll();
        BuildProps();

        Camera = new Camera3D { Fov = 58f, Near = 0.1f, Far = 90f, Current = true };
        AddChild(Camera);
        // Камера внутри пещеры, в проёме переднего сектора кольца стен; смотрит чуть правее тролля,
        // чтобы он и костёр оказались в левой (свободной от меню) части кадра.
        Camera.LookAtFromPosition(new Vector3(3.6f, 2.55f, 5.2f), new Vector3(0.6f, 1.25f, -1.2f), Vector3.Up);
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        _time += dt;
        foreach (var f in _flickers)
        {
            if (f.light == null) continue;
            float k = 0.84f + 0.12f * Mathf.Sin(_time * f.speed + f.phase) + 0.06f * Mathf.Sin(_time * f.speed * 2.3f + f.phase * 1.7f);
            f.light.LightEnergy = f.energy * k;
        }
        foreach (var f in _flames)
        {
            if (f.node == null) continue;
            float k = 0.9f + 0.12f * Mathf.Sin(_time * 9f + f.phase) + 0.06f * Mathf.Sin(_time * 17f + f.phase * 2.1f);
            f.node.Scale = new Vector3(1f + 0.08f * Mathf.Sin(_time * 13f + f.phase), f.baseScale * k, 1f + 0.08f * Mathf.Cos(_time * 11f + f.phase));
            f.node.Rotation = new Vector3(0.06f * Mathf.Sin(_time * 7f + f.phase), _time * 0.35f, 0.06f * Mathf.Cos(_time * 6f + f.phase));
        }
        foreach (var g in _glows)
        {
            if (g.glow == null) continue;
            float k = 0.86f + g.amp * Mathf.Sin(_time * 2.2f + g.phase);
            if (g.glow.MaterialOverride is StandardMaterial3D mat)
            {
                mat.AlbedoColor = new Color(g.color.R, g.color.G, g.color.B, mat.AlbedoColor.A);
            }
            g.glow.Scale = Vector3.One * k;
        }
        if (_trollRig != null)
        {
            // Лёгкое «дыхание» тролля и покачивание дубины.
            _trollRig.AnimateIdle(dt);
        }
    }

    private void BuildEnvironment()
    {
        var env = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Color,
            BackgroundColor = Palette.Hex("#05070b"),
            AmbientLightSource = Godot.Environment.AmbientSource.Color,
            AmbientLightColor = Palette.Hex("#67758f"),
            AmbientLightEnergy = 0.86f,
            FogEnabled = true,
            FogLightColor = Palette.Hex("#101827"),
            FogDensity = 0.008f,
        };
        AddChild(new WorldEnvironment { Environment = env });

        // Холодный контровой свет из глубины пещеры (силуэт тролля и камней).
        AddChild(new DirectionalLight3D
        {
            RotationDegrees = new Vector3(-38f, 152f, 0f),
            LightColor = Palette.Hex("#6f93d6"),
            LightEnergy = 0.42f,
            ShadowEnabled = false,
        });
        AddChild(new DirectionalLight3D
        {
            RotationDegrees = new Vector3(-24f, -140f, 0f),
            LightColor = Palette.Hex("#8a6ad0"),
            LightEnergy = 0.22f,
            ShadowEnabled = false,
        });
    }

    private static Vector3 V(float x, float y, float z) => new(x, y, z);

    private static MeshInstance3D Rock(Node3D parent, Vector3 pos, Vector3 scale, Color color, Vector3 rot, int subdiv = 1)
    {
        var mi = new MeshInstance3D
        {
            Mesh = FacetedMeshes.Ico(subdiv),
            MaterialOverride = Palette.Mat(color, 0.96f),
            Position = pos,
            Scale = scale,
            Rotation = rot,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        parent.AddChild(mi);
        return mi;
    }

    private static MeshInstance3D GlowQuad(Node3D parent, Vector3 pos, float size, Color color, float alpha)
    {
        var mi = new MeshInstance3D
        {
            Mesh = new QuadMesh { Size = new Vector2(size, size) },
            MaterialOverride = new StandardMaterial3D
            {
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                AlbedoTexture = EnvTextures.Glow,
                AlbedoColor = new Color(color.R, color.G, color.B, alpha),
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                BlendMode = BaseMaterial3D.BlendModeEnum.Add,
                BillboardMode = BaseMaterial3D.BillboardModeEnum.Enabled,
                CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                NoDepthTest = false,
            },
            Position = pos,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        parent.AddChild(mi);
        return mi;
    }

    private void BuildCave()
    {
        Color rock = Palette.Hex("#3d3a3a");
        Color rockDark = Palette.Hex("#25232a");
        Color rockLight = Palette.Hex("#54504e");
        Color rockWarm = Palette.Hex("#4a3f3a");
        var rng = new RandomNumberGenerator { Seed = 4242 };

        // Пол: большая каменная плита и утоптанная земля у костра.
        Palette.Cylinder(13.5f, 13.5f, 0.5f, Palette.Hex("#2e2a2b"), V(0, -0.26f, 0), 28, false, this);
        Palette.Cylinder(7.5f, 9.2f, 0.08f, Palette.Hex("#4a3e35"), V(0.2f, 0.03f, 0.8f), 22, false, this);
        Palette.Cylinder(3.4f, 3.8f, 0.04f, Palette.Hex("#5a4a3d"), V(-1.4f, 0.065f, 1.0f), 18, false, this);
        // Каменные плиты пола.
        for (int i = 0; i < 14; i++)
        {
            float a = i * Mathf.Tau / 14f + 0.2f;
            float r = 6.2f + (i % 3) * 1.4f;
            var slab = Palette.Box(V(1.8f + (i % 3) * 0.5f, 0.12f, 1.3f + (i % 2) * 0.4f), i % 2 == 0 ? Palette.Hex("#363335") : Palette.Hex("#403c3d"), V(Mathf.Cos(a) * r, 0.09f, Mathf.Sin(a) * r * 0.75f + 1.2f), false, this);
            slab.Rotation = V(0, rng.Randf() * 3f, (rng.Randf() - 0.5f) * 0.08f);
        }

        // Стены: кольцо из крупных гранёных глыб (радиус 10–12.5), сзади — плотная стена.
        // Спереди (в секторе камеры) оставляем проём, иначе глыбы перекрывают обзор.
        const float camAzimuth = 0.61f;
        for (int i = 0; i < 26; i++)
        {
            float a = i * Mathf.Tau / 26f;
            if (Mathf.Abs(Mathf.AngleDifference(a, camAzimuth)) < 0.74f) continue;
            float r = 10.2f + rng.Randf() * 1.8f;
            float y = 1.6f + rng.Randf() * 2.2f;
            Color c = i % 3 == 0 ? rock : (i % 3 == 1 ? rockDark : rockWarm);
            Rock(this, V(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r), V(2.6f + rng.Randf() * 1.8f, 2.8f + rng.Randf() * 2.4f, 2.2f + rng.Randf() * 1.5f), c, V(rng.Randf() * 3f, rng.Randf() * 3f, rng.Randf() * 3f));
        }
        // Задняя стена (за троллем) — нагромождение валунов и тёмный проём.
        for (int i = 0; i < 9; i++)
        {
            float x = -8.5f + i * 2.1f + rng.RandfRange(-0.4f, 0.4f);
            float y = 1.2f + rng.Randf() * 1.8f;
            Rock(this, V(x, y, -7.6f - rng.Randf() * 1.4f), V(2.6f + rng.Randf() * 1.2f, 3.6f + rng.Randf() * 1.6f, 2.4f + rng.Randf()), i % 2 == 0 ? rock : rockLight, V(rng.Randf() * 2f, rng.Randf() * 3f, rng.Randf() * 2f));
        }
        for (int i = 0; i < 6; i++)
        {
            Rock(this, V(-7.5f + i * 3f, 4.8f + rng.Randf(), -7.2f - rng.Randf()), V(3.0f + rng.Randf() * 1.4f, 2.6f + rng.Randf(), 2.4f), rockDark, V(rng.Randf() * 3f, rng.Randf() * 3f, rng.Randf() * 2f));
        }

        // Потолок со сталактитами.
        for (int i = 0; i < 12; i++)
        {
            float x = -9f + rng.Randf() * 18f;
            float z = -6.5f + rng.Randf() * 12f;
            Rock(this, V(x, 7.6f + rng.Randf() * 1.4f, z), V(3.2f + rng.Randf() * 2.6f, 1.6f + rng.Randf(), 2.8f + rng.Randf() * 2f), i % 2 == 0 ? rockDark : rock, V(rng.Randf() * 3f, rng.Randf() * 3f, rng.Randf() * 3f));
        }
        for (int i = 0; i < 14; i++)
        {
            float x = -8f + rng.Randf() * 15f;
            float z = -6f + rng.Randf() * 8f;
            float h = 0.9f + rng.Randf() * 2.2f;
            var st = Palette.Cylinder(0f, 0.34f + rng.Randf() * 0.32f, h, i % 2 == 0 ? rock : rockLight, V(x, 7.1f - h * 0.5f, z), 5, false, this);
            st.Rotation = V(Mathf.Pi, rng.Randf() * 0.4f, 0f);
        }
        for (int i = 0; i < 9; i++)
        {
            float x = (i % 2 == 0 ? -1f : 1f) * (5.4f + rng.Randf() * 2.6f);
            float z = -5.2f + rng.Randf() * 8.6f;
            if (Mathf.Abs(x) < 3.4f && z > 1f) continue;
            float h = 0.8f + rng.Randf() * 1.9f;
            var st = Palette.Cylinder(0.1f + rng.Randf() * 0.22f, 0.5f + rng.Randf() * 0.4f, h, i % 2 == 0 ? rockLight : rock, V(x, h * 0.5f - 0.05f, z), 5, false, this);
            st.Rotation = V(0, rng.Randf() * 3f, (rng.Randf() - 0.5f) * 0.18f);
        }

        // Корни, пробивающиеся сквозь камень.
        Palette.Cylinder(0.11f, 0.22f, 6.0f, Palette.Hex("#4a3a2e"), V(-5.6f, 0.35f, 1.4f), 6, false, this).Rotation = V(Mathf.Pi * 0.52f, 0.5f, 0.15f);
        Palette.Cylinder(0.09f, 0.18f, 4.6f, Palette.Hex("#3f3228"), V(-4.6f, 0.2f, -2.8f), 6, false, this).Rotation = V(Mathf.Pi * 0.48f, -0.4f, 0.1f);
        Palette.Cylinder(0.08f, 0.2f, 5.2f, Palette.Hex("#4a3a2e"), V(6.4f, 3.2f, -5.2f), 6, false, this).Rotation = V(0.5f, 0.2f, 0.35f);
        Palette.Cylinder(0.06f, 0.14f, 3.4f, Palette.Hex("#3f3228"), V(5.6f, 1.2f, -6.4f), 6, false, this).Rotation = V(0.3f, 0.6f, -0.25f);
    }

    private void BuildTroll()
    {
        var holder = new Node3D { Position = V(-1.05f, 0.06f, 0.25f), Rotation = V(0, 3.68f, 0), Scale = Vector3.One * 1.04f };
        AddChild(holder);
        _trollRig = FacetedCharacters.BuildTroll(holder);
        _trollRig.SetPortraitPose();
    }

    private void BuildProps()
    {
        // Кострище с углями, пламенем, искрами и тёплым светом.
        Vector3 fire = V(-2.7f, 0, 1.9f);
        for (int i = 0; i < 9; i++)
        {
            float a = i * Mathf.Tau / 9f;
            Rock(this, fire + V(Mathf.Cos(a) * 0.68f, 0.08f, Mathf.Sin(a) * 0.68f), V(0.23f, 0.15f, 0.21f), Palette.Hex("#5a5552"), V(i * 0.6f, i * 0.9f, 0));
        }
        for (int i = 0; i < 6; i++)
        {
            float a = i * 0.55f;
            Palette.Cylinder(0.07f, 0.1f, 1.15f, Palette.Hex("#3a281b"), fire + V(Mathf.Cos(a) * 0.12f, 0.22f, Mathf.Sin(a) * 0.12f), 5, false, this).Rotation = V(Mathf.Pi * 0.48f, a, 0.35f * Mathf.Sin(a));
        }
        // Угли.
        for (int i = 0; i < 5; i++)
        {
            float a = i * 1.3f + 0.4f;
            var emberMat = Palette.Emissive(Palette.Hex("#ff7a2a"), 0.85f);
            var ember = new MeshInstance3D { Mesh = FacetedMeshes.Ico(0), MaterialOverride = emberMat, Position = fire + V(Mathf.Cos(a) * 0.3f, 0.12f, Mathf.Sin(a) * 0.3f), Scale = new Vector3(0.13f, 0.09f, 0.12f) };
            AddChild(ember);
        }
        // Пламя: несколько гранёных конусов, анимируются.
        Color flameOuter = Palette.Hex("#ff7a22");
        Color flameMid = Palette.Hex("#ffb43c");
        Color flameCore = Palette.Hex("#ffe37a");
        AddFlame(fire + V(0f, 0.42f, 0f), 0.48f, 1.15f, flameOuter, 0.2f);
        AddFlame(fire + V(0.05f, 0.38f, 0.03f), 0.34f, 0.86f, flameMid, 1.4f);
        AddFlame(fire + V(-0.03f, 0.34f, -0.02f), 0.22f, 0.58f, flameCore, 2.6f);
        var fireLight = new OmniLight3D
        {
            Position = fire + V(0f, 1.45f, 0.25f),
            LightColor = Palette.Hex("#ff9a44"),
            LightEnergy = 4.0f,
            OmniRange = 16f,
            OmniAttenuation = 1.05f,
            ShadowEnabled = true,
        };
        AddChild(fireLight);
        _flickers.Add((fireLight, 4.0f, 0.0f, 9f));
        // Мягкий тёплый заполняющий свет со стороны камеры, чтобы тролль и пол читались в полумраке.
        var keyLight = new OmniLight3D
        {
            Position = V(2.6f, 3.1f, 4.2f),
            LightColor = Palette.Hex("#ffe0b0"),
            LightEnergy = 1.9f,
            OmniRange = 12f,
            OmniAttenuation = 1.1f,
        };
        AddChild(keyLight);
        _flickers.Add((keyLight, 1.9f, 2.0f, 2.1f));
        var fireGlow = GlowQuad(this, fire + V(0f, 0.9f, 0f), 5.2f, Palette.Hex("#ff9a3c"), 0.42f);
        _glows.Add((fireGlow, Palette.Hex("#ff9a3c"), 0.0f, 0.08f));
        Sfx.AttachLoop3D(this, "campfire_loop", fire + V(0f, 0.4f, 0f), 0.5f, 0.95f);

        // Искры над костром.
        var embers = new CpuParticles3D
        {
            Amount = 26,
            Lifetime = 1.9f,
            Preprocess = 0.8f,
            EmissionShape = CpuParticles3D.EmissionShapeEnum.Sphere,
            EmissionSphereRadius = 0.32f,
            Direction = Vector3.Up,
            Spread = 28f,
            Gravity = new Vector3(0.2f, 1.2f, 0f),
            InitialVelocityMin = 0.7f,
            InitialVelocityMax = 1.9f,
            ScaleAmountMin = 0.35f,
            ScaleAmountMax = 1.0f,
            Color = Palette.Hex("#ffb24a"),
            Position = fire + V(0f, 0.55f, 0f),
            Mesh = new QuadMesh { Size = new Vector2(0.055f, 0.055f) },
            MaterialOverride = new StandardMaterial3D
            {
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                AlbedoColor = Palette.Hex("#ffb24a"),
                AlbedoTexture = EnvTextures.SoftDot,
                VertexColorUseAsAlbedo = true,
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                BlendMode = BaseMaterial3D.BlendModeEnum.Add,
                BillboardMode = BaseMaterial3D.BillboardModeEnum.Enabled,
                CullMode = BaseMaterial3D.CullModeEnum.Disabled,
            },
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        AddChild(embers);

        // Сокровищница-кристаллы слева: гранёные кристаллы, свет и ореол.
        Vector3 hoard = V(-4.5f, 0f, -1.5f);
        Color crystal = Palette.Hex("#7fe6dc");
        Color crystalViolet = Palette.Hex("#b681ff");
        CrystalCluster(this, hoard, 1.0f, crystal, 3.1f);
        CrystalCluster(this, hoard + V(0.75f, 0f, 0.35f), 0.66f, crystalViolet, 4.2f);
        CrystalCluster(this, hoard + V(-0.6f, 0f, 0.55f), 0.52f, crystal, 5.3f);
        var crysLight = new OmniLight3D
        {
            Position = hoard + V(0f, 1.0f, 0.5f),
            LightColor = Palette.Hex("#6fe6d8"),
            LightEnergy = 2.4f,
            OmniRange = 10.5f,
            OmniAttenuation = 1.15f,
        };
        AddChild(crysLight);
        _flickers.Add((crysLight, 2.4f, 1.2f, 2.4f));
        var crysGlow = GlowQuad(this, hoard + V(0f, 0.75f, 0f), 4.4f, Palette.Hex("#5fe0d4"), 0.36f);
        _glows.Add((crysGlow, Palette.Hex("#5fe0d4"), 1.7f, 0.12f));

        // Факелы на стенах.
        AddTorch(V(2.6f, 3.15f, -5.9f), 1.9f);
        AddTorch(V(-6.9f, 3.35f, -3.9f), 1.5f);
        AddTorch(V(6.6f, 3.05f, -3.2f), 1.3f);

        // Кости, черепа и шкуры.
        for (int i = 0; i < 4; i++)
        {
            Vector3 p = V(-6.1f + i * 0.85f, 0.14f, -4.7f + (i % 2) * 0.45f);
            Rock(this, p, V(0.17f, 0.15f, 0.2f), Palette.Hex("#d6ceb8"), V(0.2f * i, 0.5f * i, 0));
            Rock(this, p + V(0f, -0.04f, 0.16f), V(0.12f, 0.08f, 0.16f), Palette.Hex("#c9c0aa"), V(0, 0.4f * i, 0));
        }
        Palette.Cylinder(0.055f, 0.06f, 1.2f, Palette.Hex("#d6ceb8"), V(-4.8f, 0.1f, 2.9f), 5, false, this).Rotation = V(Mathf.Pi / 2f, 0.7f, 0f);
        Palette.Cylinder(0.05f, 0.06f, 0.9f, Palette.Hex("#cfc6b0"), V(-4.1f, 0.1f, 3.2f), 5, false, this).Rotation = V(Mathf.Pi / 2f, -0.3f, 0f);
        var hide = Palette.Box(V(2.3f, 0.07f, 1.6f), Palette.Hex("#6d5a48"), V(-4.5f, 0.11f, 2.7f), false, this);
        hide.Rotation = V(0, 0.3f, 0);
        var hide2 = Palette.Box(V(1.5f, 0.07f, 1.1f), Palette.Hex("#7d6752"), V(2.4f, 0.11f, 2.8f), false, this);
        hide2.Rotation = V(0, -0.4f, 0);

        // Правая сторона: запасы, корзины, горшки, бочка, поленница, столб.
        Palette.Cylinder(0.72f, 0.8f, 1.15f, Palette.Hex("#5a4029"), V(5.6f, 0.58f, -1.4f), 10, false, this);
        Palette.Cylinder(0.75f, 0.75f, 0.08f, Palette.Hex("#3f2e1e"), V(5.6f, 0.32f, -1.4f), 10, false, this);
        Palette.Cylinder(0.75f, 0.75f, 0.08f, Palette.Hex("#3f2e1e"), V(5.6f, 0.86f, -1.4f), 10, false, this);
        Palette.Cylinder(0.42f, 0.36f, 0.55f, Palette.Hex("#6a5a44"), V(4.7f, 0.28f, -0.6f), 9, false, this);
        Palette.Cylinder(0.3f, 0.3f, 0.65f, Palette.Hex("#4a4034"), V(6.3f, 0.33f, -0.2f), 8, false, this);
        Palette.Cylinder(0.32f, 0.38f, 0.3f, Palette.Hex("#7a6a50"), V(4.75f, 0.72f, -0.55f), 8, false, this);
        for (int i = 0; i < 3; i++)
        {
            Palette.Cylinder(0.14f, 0.14f, 1.5f, i % 2 == 0 ? Palette.Hex("#5c4330") : Palette.Hex("#6b4f36"), V(6.5f, 0.2f + i * 0.0f, 1.2f + i * 0.3f), 6, false, this).Rotation = V(0, 0.3f * i, Mathf.Pi / 2f);
            Palette.Cylinder(0.14f, 0.14f, 1.5f, i % 2 == 0 ? Palette.Hex("#6b4f36") : Palette.Hex("#5c4330"), V(6.5f, 0.44f, 1.2f + i * 0.3f), 6, false, this).Rotation = V(0, 0.3f * i, Mathf.Pi / 2f);
        }
        // Грибы у стен.
        foreach (var (mx, mz) in new[] { (-7.4f, 4.2f), (-6.9f, 4.8f), (7.6f, -2.6f), (5.2f, -5.7f), (-7.7f, -1.8f) })
        {
            Palette.Cylinder(0.05f, 0.07f, 0.32f, Palette.Hex("#d9ceb8"), V(mx, 0.16f, mz), 5, false, this);
            var cap = Palette.Cylinder(0.24f, 0.3f, 0.12f, Palette.Hex("#d6a23c"), V(mx, 0.34f, mz), 7, false, this);
            cap.Rotation = V(0.1f, mx * 0.4f, 0.08f);
        }
    }

    private void AddFlame(Vector3 pos, float radius, float height, Color color, float phase)
    {
        var mat = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            AlbedoColor = color,
            EmissionEnabled = true,
            Emission = color,
            EmissionEnergyMultiplier = 1.6f,
        };
        var mi = new MeshInstance3D
        {
            Mesh = FacetedMeshes.Cylinder(6, 0f),
            MaterialOverride = mat,
            Position = pos,
            Scale = new Vector3(radius, height, radius),
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        AddChild(mi);
        _flames.Add((mi, height, phase));
    }

    private void AddTorch(Vector3 pos, float energy)
    {
        Palette.Cylinder(0.04f, 0.055f, 0.72f, Palette.Hex("#3f2e1e"), pos, 5, false, this).Rotation = V(0.35f, 0, 0.12f);
        var flame = new MeshInstance3D
        {
            Mesh = FacetedMeshes.Cylinder(5, 0f),
            MaterialOverride = Palette.Emissive(Palette.Hex("#ffb347"), 1.0f),
            Position = pos + V(0f, 0.42f, 0.16f),
            Scale = new Vector3(0.17f, 0.38f, 0.17f),
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        AddChild(flame);
        _flames.Add((flame, 0.38f, pos.X * 1.7f));
        var light = new OmniLight3D
        {
            Position = pos + V(0f, 0.45f, 0.55f),
            LightColor = Palette.Hex("#ffa24a"),
            LightEnergy = energy,
            OmniRange = 8.5f,
            OmniAttenuation = 1.3f,
        };
        AddChild(light);
        _flickers.Add((light, energy, pos.X * 2.1f + pos.Z, 7.5f));
        var glow = GlowQuad(this, pos + V(0f, 0.45f, 0.2f), 1.9f, Palette.Hex("#ffad55"), 0.38f);
        _glows.Add((glow, Palette.Hex("#ffad55"), pos.X, 0.12f));
    }

    private void CrystalCluster(Node3D parent, Vector3 basePos, float scale, Color color, float phase)
    {
        var rng = new RandomNumberGenerator { Seed = (ulong)((int)(phase * 977f) + 31) };
        var mat = new StandardMaterial3D
        {
            AlbedoColor = color,
            Roughness = 0.25f,
            Metallic = 0.15f,
            EmissionEnabled = true,
            Emission = color,
            EmissionEnergyMultiplier = 0.55f,
        };
        for (int i = 0; i < 7; i++)
        {
            float a = i * 2.399f + phase;
            float r = i == 0 ? 0f : 0.18f + rng.Randf() * 0.5f;
            float h = (i == 0 ? 1.25f : 0.55f + rng.Randf() * 0.65f) * 1.15f;
            float rad = (i == 0 ? 0.22f : 0.12f + rng.Randf() * 0.1f) * 1.15f;
            var mi = new MeshInstance3D
            {
                Mesh = FacetedMeshes.Crystal(),
                MaterialOverride = mat,
                Position = basePos + new Vector3(Mathf.Cos(a) * r, h * 0.55f, Mathf.Sin(a) * r),
                Scale = new Vector3(rad, h * 0.62f, rad),
                Rotation = new Vector3(Mathf.Sin(a) * 0.35f, rng.Randf() * 3f, -Mathf.Cos(a) * 0.35f),
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            };
            AddChild(mi);
        }
        // Каменное основание.
        Rock(this, basePos + V(0f, 0.1f, 0f), V(0.75f, 0.3f, 0.7f) * (0.8f + 0.3f * scale), Palette.Hex("#343038"), V(0f, phase, 0f), 0);
    }
}
