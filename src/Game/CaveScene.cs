using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>Пещера-хаб: статичная сцена-меню. Камера смотрит на логово тролля.</summary>
public partial class CaveScene : Node3D
{
    public Camera3D Camera { get; private set; }

    public override void _Ready()
    {
        BuildEnvironment();
        BuildCave();
        BuildTroll();
        BuildProps();

        Camera = new Camera3D { Fov = 58f, Near = 0.1f, Far = 100f, Current = true };
        AddChild(Camera);
        Camera.LookAtFromPosition(new Vector3(4.9f, 3.25f, 8.6f), new Vector3(0.3f, 1.45f, -0.4f), Vector3.Up);
    }

    private void BuildEnvironment()
    {
        var env = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Color,
            BackgroundColor = Palette.Hex("#090a0e"),
            AmbientLightSource = Godot.Environment.AmbientSource.Color,
            AmbientLightColor = Palette.Hex("#5d6278"),
            AmbientLightEnergy = 0.55f,
        };
        AddChild(new WorldEnvironment { Environment = env });
    }

    private static Vector3 V(float x, float y, float z) => new(x, y, z);

    private void BuildCave()
    {
        Color rock = Palette.Hex("#3d3835");
        Color rockDark = Palette.Hex("#2b2724");
        Color rockLight = Palette.Hex("#4b4641");

        // Пол и стены
        Palette.Box(V(18, 0.5f, 14), Palette.Hex("#342f2b"), V(0, -0.25f, 0), false, this);
        Palette.Box(V(18, 8, 0.8f), rockDark, V(0, 3.6f, -6.2f), false, this);
        Palette.Box(V(0.8f, 8, 14), rockDark, V(-8.4f, 3.6f, 0), false, this);
        Palette.Box(V(0.8f, 8, 14), rockDark, V(8.4f, 3.6f, 0), false, this);
        Palette.Box(V(18, 0.6f, 14), Palette.Hex("#1e1c1b"), V(0, 7.3f, 0), false, this);

        // Неровности стен
        var rng = new RandomNumberGenerator { Seed = 4242 };
        for (int i = 0; i < 14; i++)
        {
            float x = -7.5f + i * 1.15f;
            float h = 2.2f + rng.Randf() * 3.2f;
            Palette.Box(V(1.3f, h, 0.5f), i % 2 == 0 ? rock : rockLight, V(x, h / 2f, -5.75f + rng.Randf() * 0.2f), false, this);
        }
        for (int i = 0; i < 6; i++)
        {
            float z = -5f + i * 1.6f;
            float w = 1.4f + rng.Randf() * 1.2f;
            Palette.Box(V(0.7f, 5.5f, w), i % 2 == 0 ? rock : rockLight, V(-8.0f, 2.6f, z), false, this);
        }

        // Сталактиты и сталагмиты
        for (int i = 0; i < 12; i++)
        {
            float x = -7f + rng.Randf() * 14f;
            float z = -5.5f + rng.Randf() * 7f;
            float h = 0.9f + rng.Randf() * 1.8f;
            Palette.Cylinder(0f, 0.34f + rng.Randf() * 0.35f, h, rock, V(x, 7.0f - h / 2f, z), 7, false, this);
        }
        for (int i = 0; i < 8; i++)
        {
            float x = (i % 2 == 0 ? -1f : 1f) * (4.6f + rng.Randf() * 2.6f);
            float z = -4.5f + rng.Randf() * 8.5f;
            float h = 0.7f + rng.Randf() * 1.7f;
            Palette.Cylinder(0.12f + rng.Randf() * 0.25f, 0.5f + rng.Randf() * 0.4f, h, rockLight, V(x, h / 2f, z), 7, false, this);
        }

        // Корни на полу и у стен
        Palette.Cylinder(0.12f, 0.22f, 5.5f, Palette.Hex("#4a3a2e"), V(-5.2f, 0.15f, 1.2f), 6, false, this).Rotation = V(Mathf.Pi / 2f, 0.5f, 0);
        Palette.Cylinder(0.1f, 0.18f, 4.2f, Palette.Hex("#4a3a2e"), V(-4.4f, 0.12f, -2.4f), 6, false, this).Rotation = V(Mathf.Pi / 2f, -0.4f, 0);
    }

    private void BuildTroll()
    {
        var troll = new Node3D { Position = V(-0.9f, 0f, 0.1f), Rotation = V(0, Mathf.Pi, 0) };
        AddChild(troll);
        trolBody(troll);
    }

    private void trolBody(Node3D p)
    {
        Color skin = Palette.Hex("#57734b");
        Color skinDark = Palette.Hex("#43593a");
        // Ноги
        Palette.Capsule(0.33f, 1.15f, skinDark, V(-0.42f, 0.55f, 0), p);
        Palette.Capsule(0.33f, 1.15f, skinDark, V(0.42f, 0.55f, 0), p);
        // Туловище (слегка наклонено к зрителю)
        Palette.Capsule(0.78f, 1.85f, skin, V(0, 1.75f, 0), p);
        Palette.Sphere(0.62f, Palette.Hex("#4c6442"), V(0, 1.45f, -0.2f), false, p);
        // Голова
        Palette.Sphere(0.46f, skin, V(0.05f, 2.95f, -0.12f), false, p);
        Palette.Sphere(0.075f, Palette.Hex("#ffcf4a"), V(-0.12f, 3.04f, -0.5f), true, p);
        Palette.Sphere(0.075f, Palette.Hex("#ffcf4a"), V(0.2f, 3.04f, -0.5f), true, p);
        // Клыки
        Palette.Cylinder(0f, 0.06f, 0.22f, Palette.Hex("#e8dcc0"), V(-0.11f, 2.83f, -0.5f), 6, false, p);
        Palette.Cylinder(0f, 0.06f, 0.22f, Palette.Hex("#e8dcc0"), V(0.2f, 2.83f, -0.5f), 6, false, p);
        // Уши-рожки
        Palette.Cylinder(0f, 0.09f, 0.35f, skinDark, V(-0.38f, 3.24f, -0.05f), 6, false, p).Rotation = V(0, 0, 0.5f);
        Palette.Cylinder(0f, 0.09f, 0.35f, skinDark, V(0.48f, 3.24f, -0.05f), 6, false, p).Rotation = V(0, 0, -0.5f);
        // Левая рука на бедре
        Palette.Capsule(0.22f, 1.0f, skinDark, V(-0.85f, 1.65f, -0.05f), p).Rotation = V(0, 0, -0.45f);
        // Правая рука с дубиной, опирающейся на землю
        var arm = new Node3D { Position = V(0.86f, 1.95f, -0.1f) };
        p.AddChild(arm);
        Palette.Capsule(0.22f, 1.05f, skinDark, V(0, -0.35f, -0.1f), arm).Rotation = V(-0.3f, 0, 0.3f);
        var club = Palette.Cylinder(0.13f, 0.3f, 2.6f, Palette.Hex("#6d4e34"), V(0.32f, -1.1f, -0.42f), 10, false, arm);
        club.Rotation = V(0.12f, 0, 0.12f);
        Palette.Sphere(0.2f, Palette.Hex("#7d5e42"), V(0.18f, -2.36f, -0.58f), false, arm);
        // Набедренная повязка
        Palette.Cylinder(0.82f, 0.86f, 0.45f, Palette.Hex("#6b5a44"), V(0, 1.12f, 0), 12, false, p);
        // Мох на плечах
        Palette.Sphere(0.3f, Palette.Hex("#6f8f4a"), V(-0.55f, 2.42f, -0.1f), false, p);
        Palette.Sphere(0.24f, Palette.Hex("#6f8f4a"), V(0.5f, 2.5f, -0.05f), false, p);
    }

    private void BuildProps()
    {
        // Кострище
        Vector3 fire = V(-2.6f, 0, 1.6f);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.Pi * 2f / 8f;
            Palette.Sphere(0.17f, Palette.Hex("#6a6560"), fire + V(Mathf.Cos(a) * 0.62f, 0.1f, Mathf.Sin(a) * 0.62f), false, this);
        }
        foreach (float rot in new[] { 0.4f, 1.7f, 2.8f })
        {
            Palette.Cylinder(0.1f, 0.11f, 1.1f, Palette.Hex("#5a4029"), fire + V(0, 0.16f, 0), 6, false, this).Rotation = V(Mathf.Pi / 2f, rot, 0);
        }
        Palette.Cylinder(0f, 0.34f, 0.95f, Palette.Hex("#ff8a2f"), fire + V(0, 0.55f, 0), 8, true, this);
        Palette.Cylinder(0f, 0.2f, 0.7f, Palette.Hex("#ffd35a"), fire + V(0.03f, 0.5f, 0.02f), 8, true, this);
        var light = new OmniLight3D
        {
            Position = fire + V(0, 1.1f, 0),
            LightColor = Palette.Hex("#ff9a4a"),
            LightEnergy = 2.6f,
            OmniRange = 11f,
            OmniAttenuation = 1.2f,
        };
        AddChild(light);

        // Факел на стене
        Palette.Cylinder(0.05f, 0.06f, 0.6f, Palette.Hex("#5a4029"), V(2.2f, 3.0f, -5.6f), 6, false, this).Rotation = V(0.5f, 0, 0);
        Palette.Sphere(0.14f, Palette.Hex("#ffb347"), V(2.2f, 3.3f, -5.45f), true, this);
        AddChild(new OmniLight3D
        {
            Position = V(2.2f, 3.3f, -5.2f),
            LightColor = Palette.Hex("#ffa04a"),
            LightEnergy = 1.8f,
            OmniRange = 8f,
        });

        // Сокровища-кристаллы
        Vector3 hoard = V(-3.9f, 0, -1.6f);
        Color crystal = Palette.Hex("#8fe0d0");
        for (int i = 0; i < 6; i++)
        {
            float x = hoard.X + (i % 3) * 0.42f - 0.4f;
            float z = hoard.Z + (i / 3) * 0.35f;
            float h = 0.35f + (i % 2) * 0.25f;
            var c = Palette.Cylinder(0f, 0.14f, h, crystal, V(x, h / 2f, z), 5, true, this);
            c.Rotation = V((i % 2 == 0 ? 0.25f : -0.25f), i * 0.7f, 0);
        }
        AddChild(new OmniLight3D { Position = hoard + V(0, 0.6f, 0.4f), LightColor = crystal, LightEnergy = 1.2f, OmniRange = 5f });

        // Кости и черепа у стены
        for (int i = 0; i < 3; i++)
        {
            Vector3 p = V(-5.6f + i * 1.1f, 0.16f, -4.6f + (i % 2) * 0.5f);
            Palette.Sphere(0.17f, Palette.Hex("#d9d2c0"), p, false, this);
            Palette.Box(V(0.16f, 0.1f, 0.2f), Palette.Hex("#cfc7b4"), p + V(0, -0.05f, 0.14f), false, this);
        }
        Palette.Cylinder(0.06f, 0.06f, 1.1f, Palette.Hex("#d9d2c0"), V(-4.5f, 0.1f, 2.6f), 6, false, this).Rotation = V(Mathf.Pi / 2f, 0.7f, 0);

        // Шкура-подстилка слева
        Palette.Box(V(2.1f, 0.07f, 1.5f), Palette.Hex("#6d5a48"), V(-4.4f, 0.04f, 2.8f), false, this).Rotation = V(0, 0.3f, 0);
        // Пень-столб у входа
        Palette.Cylinder(0.3f, 0.38f, 2.3f, Palette.Hex("#4f4034"), V(3.3f, 1.15f, 2.4f), 9, false, this);
    }
}
