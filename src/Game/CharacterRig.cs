using System;
using System.Collections.Generic;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>Роль персонажа для фасеточной модели и набора процедурных анимаций.</summary>
public enum RigRole
{
    Troll,
    Knight,
    Duelist,
    Ranger,
    Mage,
    Priest,
    Woodcutter,
    Shieldman,
    Spearman,
    Archer,
    Netter,
    Acolyte,
    Fanatic,
}

/// <summary>Палитра и кэш материалов выбранного стиля «Гранёный камень» (вариант 4).</summary>
public static class FacetedPalette
{
    public static readonly Color TrollSkin = C("#6d9160");
    public static readonly Color TrollDark = C("#415e46");
    public static readonly Color TrollBelly = C("#9bb37c");
    public static readonly Color Moss = C("#4f7d42");
    public static readonly Color Leather = C("#5c3f2b");
    public static readonly Color LeatherDark = C("#30231b");
    public static readonly Color Wood = C("#6f4e2f");
    public static readonly Color WoodDark = C("#3f2c1c");
    public static readonly Color Bone = C("#eadfc2");
    public static readonly Color Steel = C("#829ab9");
    public static readonly Color SteelDark = C("#3f4f66");
    public static readonly Color Gold = C("#dfaa44");
    public static readonly Color KnightCloth = C("#3560a8");
    public static readonly Color KnightClothDark = C("#223e70");
    public static readonly Color Duelist = C("#963b31");
    public static readonly Color DuelistDark = C("#59221e");
    public static readonly Color DuelistAccent = C("#efb64a");
    public static readonly Color Ranger = C("#3e7249");
    public static readonly Color RangerDark = C("#244732");
    public static readonly Color RangerAccent = C("#cddc6e");
    public static readonly Color Mage = C("#5d3fa4");
    public static readonly Color MageDark = C("#342263");
    public static readonly Color MageAccent = C("#b989ff");
    public static readonly Color Priest = C("#e6d9bb");
    public static readonly Color PriestDark = C("#b6a786");
    public static readonly Color PriestAccent = C("#e3b455");
    public static readonly Color Ember = C("#ff9c45");
    public static readonly Color Eye = C("#ffd45e");
    public static readonly Color GlowCyan = C("#63f2e2");
    public static readonly Color GlowViolet = C("#b681ff");
    public static readonly Color GlowAmber = C("#ffb34a");
    public static readonly Color GlowHoly = C("#ffe28c");
    public static readonly Color Shadow = C("#111722");
    public static readonly Color ShadowDark = C("#080b12");

    private static readonly Dictionary<string, StandardMaterial3D> Cache = new();

    public static Color C(string hex) => Palette.Hex(hex);

    public static Color Shade(Color c, float factor)
    {
        return factor >= 1f ? c.Lightened(factor - 1f) : c.Darkened(1f - factor);
    }

    public static Color Mix(Color a, Color b, float t) => a.Lerp(b, Mathf.Clamp(t, 0f, 1f));

    /// <summary>Фасеточный материал: плоские нормали приходят из меша, здесь — цвет, металл и свечение.</summary>
    public static StandardMaterial3D Mat(Color color, float metallic = 0f, float roughness = 0.58f, float emission = 0f)
    {
        string key = $"{color.R:0.000},{color.G:0.000},{color.B:0.000}|{metallic:0.00}|{roughness:0.00}|{emission:0.00}";
        if (Cache.TryGetValue(key, out StandardMaterial3D cached)) return cached;
        var mat = new StandardMaterial3D
        {
            AlbedoColor = color,
            Roughness = Mathf.Clamp(roughness, 0.05f, 1f),
            Metallic = Mathf.Clamp(metallic, 0f, 1f),
            MetallicSpecular = 0.55f,
            CullMode = BaseMaterial3D.CullModeEnum.Disabled,
            ShadingMode = BaseMaterial3D.ShadingModeEnum.PerPixel,
            EmissionEnabled = emission > 0f,
            Emission = color,
            EmissionEnergyMultiplier = Mathf.Max(0.01f, emission),
        };
        Cache[key] = mat;
        return mat;
    }

    public static StandardMaterial3D Metal(Color color, float roughness = 0.38f) => Mat(color, 0.58f, roughness, 0f);

    public static StandardMaterial3D Glow(Color color, float energy = 2.2f) => Mat(color, 0f, 0.35f, energy);
}

/// <summary>Кэш низкополигональных фасеточных мешей с плоскими нормалями.</summary>
public static class FacetedMeshes
{
    private static readonly Dictionary<string, ArrayMesh> Cache = new();
    private static BoxMesh _box;

    public static BoxMesh Box => _box ??= new BoxMesh { Size = Vector3.One };

    public static ArrayMesh Ico(int subdiv = 1)
    {
        string key = "ico" + subdiv;
        if (Cache.TryGetValue(key, out ArrayMesh cached)) return cached;
        float t = (1f + Mathf.Sqrt(5f)) * 0.5f;
        var v = new List<Vector3>
        {
            new(-1, t, 0), new(1, t, 0), new(-1, -t, 0), new(1, -t, 0),
            new(0, -1, t), new(0, 1, t), new(0, -1, -t), new(0, 1, -t),
            new(t, 0, -1), new(t, 0, 1), new(-t, 0, -1), new(-t, 0, 1),
        };
        for (int i = 0; i < v.Count; i++) v[i] = v[i].Normalized();
        var faces = new List<int[]>
        {
            new[] { 0, 11, 5 }, new[] { 0, 5, 1 }, new[] { 0, 1, 7 }, new[] { 0, 7, 10 }, new[] { 0, 10, 11 },
            new[] { 1, 5, 9 }, new[] { 5, 11, 4 }, new[] { 11, 10, 2 }, new[] { 10, 7, 6 }, new[] { 7, 1, 8 },
            new[] { 3, 9, 4 }, new[] { 3, 4, 2 }, new[] { 3, 2, 6 }, new[] { 3, 6, 8 }, new[] { 3, 8, 9 },
            new[] { 4, 9, 5 }, new[] { 2, 4, 11 }, new[] { 6, 2, 10 }, new[] { 8, 6, 7 }, new[] { 9, 8, 1 },
        };
        var midCache = new Dictionary<long, int>();
        for (int s = 0; s < subdiv; s++)
        {
            var next = new List<int[]>();
            int Mid(int a, int b)
            {
                long ka = Math.Min(a, b), kb = Math.Max(a, b);
                long keyMid = ka * 100000L + kb;
                if (midCache.TryGetValue(keyMid, out int idx)) return idx;
                v.Add(((v[a] + v[b]) * 0.5f).Normalized());
                idx = v.Count - 1;
                midCache[keyMid] = idx;
                return idx;
            }
            foreach (int[] f in faces)
            {
                int a = Mid(f[0], f[1]);
                int b = Mid(f[1], f[2]);
                int c = Mid(f[2], f[0]);
                next.Add(new[] { f[0], a, c });
                next.Add(new[] { f[1], b, a });
                next.Add(new[] { f[2], c, b });
                next.Add(new[] { a, b, c });
            }
            faces = next;
            midCache.Clear();
        }
        ArrayMesh mesh = BuildFlat(v, faces);
        Cache[key] = mesh;
        return mesh;
    }

    /// <summary>Единичный цилиндр/конус: высота 1 (Y от -0.5 до 0.5), нижний радиус 1, верхний — topRatio.</summary>
    public static ArrayMesh Cylinder(int sides = 6, float topRatio = 1f)
    {
        int ratioBucket = Mathf.RoundToInt(Mathf.Clamp(topRatio, 0f, 1f) * 20f);
        string key = "cyl" + sides + "_" + ratioBucket;
        if (Cache.TryGetValue(key, out ArrayMesh cached)) return cached;
        float tr = ratioBucket / 20f;
        sides = Mathf.Max(3, sides);
        var v = new List<Vector3>();
        var faces = new List<int[]>();
        if (tr <= 0.001f)
        {
            v.Add(new Vector3(0f, 0.5f, 0f));
            for (int i = 0; i < sides; i++)
            {
                float a = i * Mathf.Tau / sides;
                v.Add(new Vector3(Mathf.Cos(a), -0.5f, Mathf.Sin(a)));
            }
            int bottomCenter = v.Count;
            v.Add(new Vector3(0f, -0.5f, 0f));
            for (int i = 0; i < sides; i++)
            {
                int n = (i + 1) % sides;
                faces.Add(new[] { 0, 1 + n, 1 + i });
                faces.Add(new[] { bottomCenter, 1 + i, 1 + n });
            }
        }
        else
        {
            for (int i = 0; i < sides; i++)
            {
                float a = i * Mathf.Tau / sides;
                v.Add(new Vector3(Mathf.Cos(a), -0.5f, Mathf.Sin(a)));
            }
            for (int i = 0; i < sides; i++)
            {
                float a = i * Mathf.Tau / sides;
                v.Add(new Vector3(Mathf.Cos(a) * tr, 0.5f, Mathf.Sin(a) * tr));
            }
            int bc = v.Count;
            v.Add(new Vector3(0f, -0.5f, 0f));
            int tc = v.Count;
            v.Add(new Vector3(0f, 0.5f, 0f));
            for (int i = 0; i < sides; i++)
            {
                int n = (i + 1) % sides;
                int b0 = i, b1 = n, t0 = sides + i, t1 = sides + n;
                faces.Add(new[] { b0, b1, t1 });
                faces.Add(new[] { b0, t1, t0 });
                faces.Add(new[] { bc, b1, b0 });
                faces.Add(new[] { tc, t0, t1 });
            }
        }
        ArrayMesh mesh = BuildFlat(v, faces);
        Cache[key] = mesh;
        return mesh;
    }

    /// <summary>Октаэдр-кристалл: единичная высота 2 (Y от -1 до 1), радиус 1.</summary>
    public static ArrayMesh Crystal()
    {
        const string key = "crystal";
        if (Cache.TryGetValue(key, out ArrayMesh cached)) return cached;
        var v = new List<Vector3>
        {
            new(0, 1, 0), new(0, -1, 0), new(1, 0, 0), new(0, 0, 1), new(-1, 0, 0), new(0, 0, -1),
        };
        var faces = new List<int[]>
        {
            new[] { 0, 2, 3 }, new[] { 0, 3, 4 }, new[] { 0, 4, 5 }, new[] { 0, 5, 2 },
            new[] { 1, 3, 2 }, new[] { 1, 4, 3 }, new[] { 1, 5, 4 }, new[] { 1, 2, 5 },
        };
        ArrayMesh mesh = BuildFlat(v, faces);
        Cache[key] = mesh;
        return mesh;
    }

    private static ArrayMesh BuildFlat(List<Vector3> verts, List<int[]> faces)
    {
        var outVerts = new List<Vector3>(faces.Count * 3);
        var outNormals = new List<Vector3>(faces.Count * 3);
        foreach (int[] f in faces)
        {
            Vector3 a = verts[f[0]], b = verts[f[1]], c = verts[f[2]];
            Vector3 n = (b - a).Cross(c - a);
            if (n.LengthSquared() < 1e-10f) continue;
            n = n.Normalized();
            if (n.Dot(a + b + c) < 0f) n = -n;
            outVerts.Add(a); outVerts.Add(b); outVerts.Add(c);
            outNormals.Add(n); outNormals.Add(n); outNormals.Add(n);
        }
        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = outVerts.ToArray();
        arrays[(int)Mesh.ArrayType.Normal] = outNormals.ToArray();
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        return mesh;
    }
}

/// <summary>Поза скелета: углы суставов в радианах. Используется для плавного смешивания анимаций.</summary>
public struct RigPose
{
    public Vector3 ClavL, ClavR, ArmL, ForeL, HandL, WeaponL, ArmR, ForeR, HandR, WeaponR;
    public Vector3 Spine, Chest, Neck, Head, ThighL, ThighR, ShinL, ShinR, FootL, FootR;
    public float PelvisDY;

    public static RigPose Lerp(RigPose a, RigPose b, float t)
    {
        t = Mathf.Clamp(t, 0f, 1f);
        return new RigPose
        {
            ClavL = a.ClavL.Lerp(b.ClavL, t), ClavR = a.ClavR.Lerp(b.ClavR, t),
            ArmL = a.ArmL.Lerp(b.ArmL, t), ForeL = a.ForeL.Lerp(b.ForeL, t), HandL = a.HandL.Lerp(b.HandL, t), WeaponL = a.WeaponL.Lerp(b.WeaponL, t),
            ArmR = a.ArmR.Lerp(b.ArmR, t), ForeR = a.ForeR.Lerp(b.ForeR, t), HandR = a.HandR.Lerp(b.HandR, t), WeaponR = a.WeaponR.Lerp(b.WeaponR, t),
            Spine = a.Spine.Lerp(b.Spine, t), Chest = a.Chest.Lerp(b.Chest, t), Neck = a.Neck.Lerp(b.Neck, t), Head = a.Head.Lerp(b.Head, t),
            ThighL = a.ThighL.Lerp(b.ThighL, t), ThighR = a.ThighR.Lerp(b.ThighR, t),
            ShinL = a.ShinL.Lerp(b.ShinL, t), ShinR = a.ShinR.Lerp(b.ShinR, t),
            FootL = a.FootL.Lerp(b.FootL, t), FootR = a.FootR.Lerp(b.FootR, t),
            PelvisDY = Mathf.Lerp(a.PelvisDY, b.PelvisDY, t),
        };
    }
}

/// <summary>
/// Скелет персонажа из 20 суставов (таз, позвоночник, грудь, шея, голова, ключицы, плечи, предплечья, кисти,
/// оружие, бёдра, голени, стопы) с процедурными анимациями: покой, шаг/бег, атака, блок, рывок, прыжок,
/// серия ударов, оглушение, смерть, выпад/выстрел/каст/кадило для врагов и капитанов.
/// </summary>
public sealed class CharacterRig
{
    public Node3D Root;
    public Node3D Pelvis, Spine, Chest, Neck, Head;
    public Node3D ClavL, ClavR, ArmL, ArmR, ForeL, ForeR, HandL, HandR, WeaponL, WeaponR;
    public Node3D ThighL, ThighR, ShinL, ShinR, FootL, FootR;
    /// <summary>Точка подвеса кадила (у жреца) / маятник для вторичных анимаций.</summary>
    public Node3D CenserPivot;
    public MeshInstance3D WeaponShaft;
    public MeshInstance3D WeaponHead;
    public readonly List<MeshInstance3D> EyeMeshes = new();
    public RigRole Role;
    public bool IsTroll;
    public float Height = 1.95f;

    private float _pelvisBaseY = 0.94f;
    private float _time;
    private float _movePhase;
    private float _blockPhase;

    public bool HasShield => Role == RigRole.Knight || Role == RigRole.Shieldman;

    private static Node3D Joint(Node3D parent, string name, Vector3 pos)
    {
        var node = new Node3D { Name = name, Position = pos };
        parent.AddChild(node);
        return node;
    }

    public static CharacterRig CreateHuman(Node3D parent, RigRole role)
    {
        var rig = new CharacterRig { Role = role, IsTroll = false, Height = 1.98f, _pelvisBaseY = 0.94f };
        rig.Root = new Node3D { Name = "Rig" };
        parent.AddChild(rig.Root);
        rig.Pelvis = Joint(rig.Root, "Pelvis", new Vector3(0, 0.94f, 0));
        rig.Spine = Joint(rig.Pelvis, "Spine", new Vector3(0, 0.10f, 0));
        rig.Chest = Joint(rig.Spine, "Chest", new Vector3(0, 0.17f, 0));
        rig.Neck = Joint(rig.Chest, "Neck", new Vector3(0, 0.37f, 0));
        rig.Head = Joint(rig.Neck, "Head", new Vector3(0, 0.10f, 0));
        rig.ClavL = Joint(rig.Chest, "ClavicleL", new Vector3(-0.06f, 0.31f, 0));
        rig.ArmL = Joint(rig.ClavL, "UpperArmL", new Vector3(-0.18f, 0f, 0));
        rig.ForeL = Joint(rig.ArmL, "ForearmL", new Vector3(0, -0.29f, 0));
        rig.HandL = Joint(rig.ForeL, "HandL", new Vector3(0, -0.27f, 0));
        rig.WeaponL = Joint(rig.HandL, "WeaponL", new Vector3(0, -0.04f, -0.02f));
        rig.ClavR = Joint(rig.Chest, "ClavicleR", new Vector3(0.06f, 0.31f, 0));
        rig.ArmR = Joint(rig.ClavR, "UpperArmR", new Vector3(0.18f, 0f, 0));
        rig.ForeR = Joint(rig.ArmR, "ForearmR", new Vector3(0, -0.29f, 0));
        rig.HandR = Joint(rig.ForeR, "HandR", new Vector3(0, -0.27f, 0));
        rig.WeaponR = Joint(rig.HandR, "WeaponR", new Vector3(0, -0.04f, -0.02f));
        rig.ThighL = Joint(rig.Pelvis, "ThighL", new Vector3(-0.115f, -0.03f, 0));
        rig.ShinL = Joint(rig.ThighL, "ShinL", new Vector3(0, -0.43f, 0));
        rig.FootL = Joint(rig.ShinL, "FootL", new Vector3(0, -0.41f, 0));
        rig.ThighR = Joint(rig.Pelvis, "ThighR", new Vector3(0.115f, -0.03f, 0));
        rig.ShinR = Joint(rig.ThighR, "ShinR", new Vector3(0, -0.43f, 0));
        rig.FootR = Joint(rig.ShinR, "FootR", new Vector3(0, -0.41f, 0));
        return rig;
    }

    public static CharacterRig CreateTroll(Node3D parent)
    {
        var rig = new CharacterRig { Role = RigRole.Troll, IsTroll = true, Height = 2.3f, _pelvisBaseY = 1.04f };
        rig.Root = new Node3D { Name = "Rig" };
        parent.AddChild(rig.Root);
        rig.Pelvis = Joint(rig.Root, "Pelvis", new Vector3(0, 1.04f, 0));
        rig.Spine = Joint(rig.Pelvis, "Spine", new Vector3(0, 0.12f, 0));
        rig.Chest = Joint(rig.Spine, "Chest", new Vector3(0, 0.22f, 0));
        rig.Neck = Joint(rig.Chest, "Neck", new Vector3(0, 0.34f, 0));
        rig.Head = Joint(rig.Neck, "Head", new Vector3(0, 0.12f, 0));
        rig.ClavL = Joint(rig.Chest, "ClavicleL", new Vector3(-0.12f, 0.28f, 0));
        rig.ArmL = Joint(rig.ClavL, "UpperArmL", new Vector3(-0.36f, 0.02f, 0));
        rig.ForeL = Joint(rig.ArmL, "ForearmL", new Vector3(0, -0.42f, 0));
        rig.HandL = Joint(rig.ForeL, "HandL", new Vector3(0, -0.40f, 0));
        rig.WeaponL = Joint(rig.HandL, "WeaponL", new Vector3(0, -0.04f, -0.02f));
        rig.ClavR = Joint(rig.Chest, "ClavicleR", new Vector3(0.12f, 0.28f, 0));
        rig.ArmR = Joint(rig.ClavR, "UpperArmR", new Vector3(0.36f, 0.02f, 0));
        rig.ForeR = Joint(rig.ArmR, "ForearmR", new Vector3(0, -0.42f, 0));
        rig.HandR = Joint(rig.ForeR, "HandR", new Vector3(0, -0.40f, 0));
        rig.WeaponR = Joint(rig.HandR, "WeaponR", new Vector3(0, -0.04f, -0.02f));
        rig.ThighL = Joint(rig.Pelvis, "ThighL", new Vector3(-0.21f, -0.04f, 0));
        rig.ShinL = Joint(rig.ThighL, "ShinL", new Vector3(0, -0.50f, 0));
        rig.FootL = Joint(rig.ShinL, "FootL", new Vector3(0, -0.46f, 0));
        rig.ThighR = Joint(rig.Pelvis, "ThighR", new Vector3(0.21f, -0.04f, 0));
        rig.ShinR = Joint(rig.ThighR, "ShinR", new Vector3(0, -0.50f, 0));
        rig.FootR = Joint(rig.ShinR, "FootR", new Vector3(0, -0.46f, 0));
        return rig;
    }

    public void SetEyes(Color color)
    {
        StandardMaterial3D mat = FacetedPalette.Glow(color, 2.6f);
        foreach (MeshInstance3D eye in EyeMeshes)
        {
            if (eye != null && GodotObject.IsInstanceValid(eye)) eye.MaterialOverride = mat;
        }
    }

    private void ResetPose()
    {
        Pelvis.Position = new Vector3(0, _pelvisBaseY, 0);
        Pelvis.Rotation = Vector3.Zero;
        Spine.Rotation = Vector3.Zero;
        Chest.Rotation = Vector3.Zero;
        Neck.Rotation = Vector3.Zero;
        Head.Rotation = Vector3.Zero;
        ClavL.Rotation = Vector3.Zero; ClavR.Rotation = Vector3.Zero;
        ArmL.Rotation = Vector3.Zero; ArmR.Rotation = Vector3.Zero;
        ForeL.Rotation = Vector3.Zero; ForeR.Rotation = Vector3.Zero;
        HandL.Rotation = Vector3.Zero; HandR.Rotation = Vector3.Zero;
        WeaponL.Rotation = Vector3.Zero; WeaponR.Rotation = Vector3.Zero;
        ThighL.Rotation = Vector3.Zero; ThighR.Rotation = Vector3.Zero;
        ShinL.Rotation = Vector3.Zero; ShinR.Rotation = Vector3.Zero;
        FootL.Rotation = Vector3.Zero; FootR.Rotation = Vector3.Zero;
        if (CenserPivot != null) CenserPivot.Rotation = Vector3.Zero;
    }

    private void ApplyPose(RigPose p)
    {
        ResetPose();
        ClavL.Rotation = p.ClavL; ClavR.Rotation = p.ClavR;
        ArmL.Rotation = p.ArmL; ForeL.Rotation = p.ForeL; HandL.Rotation = p.HandL;
        ArmR.Rotation = p.ArmR; ForeR.Rotation = p.ForeR; HandR.Rotation = p.HandR;
        Spine.Rotation = p.Spine; Chest.Rotation = p.Chest; Neck.Rotation = p.Neck; Head.Rotation = p.Head;
        ThighL.Rotation = p.ThighL; ThighR.Rotation = p.ThighR;
        ShinL.Rotation = p.ShinL; ShinR.Rotation = p.ShinR;
        FootL.Rotation = p.FootL; FootR.Rotation = p.FootR;
        Pelvis.Position = new Vector3(0, _pelvisBaseY + p.PelvisDY, 0);
        // WeaponR/L.X — желаемый наклон оружия относительно вертикали персонажа:
        // 0 — вверх, отрицательные значения — вперёд/вниз, положительные — назад.
        // Ориентация задаётся в мировых осях персонажа и пересчитывается в локальную для сустава оружия,
        // чтобы наклон руки/предплечья не уводил клинок/дубину в сторону.
        WeaponR.Rotation = LocalWeaponRotation(Spine, Chest, ClavR, ArmR, ForeR, HandR, p.WeaponR).GetEuler();
        WeaponL.Rotation = LocalWeaponRotation(Spine, Chest, ClavL, ArmL, ForeL, HandL, p.WeaponL).GetEuler();
    }

    private static Basis LocalWeaponRotation(Node3D spine, Node3D chest, Node3D clav, Node3D arm, Node3D fore, Node3D hand, Vector3 desired)
    {
        Basis parent = Basis.FromEuler(spine.Rotation) * Basis.FromEuler(chest.Rotation) * Basis.FromEuler(clav.Rotation)
            * Basis.FromEuler(arm.Rotation) * Basis.FromEuler(fore.Rotation) * Basis.FromEuler(hand.Rotation);
        Basis world = new Basis(Vector3.Up, desired.Y) * new Basis(Vector3.Right, desired.X) * new Basis(Vector3.Back, desired.Z);
        return parent.Inverse() * world;
    }

    private float Step(float dt) => Mathf.Clamp(dt, 0f, 0.05f);

    private RigPose BaseStandPose()
    {
        var p = new RigPose();
        float width = IsTroll ? 0.17f : 0.10f;
        p.ArmL = new Vector3(0.08f, 0f, -width);
        p.ArmR = new Vector3(0.08f, 0f, width);
        p.ForeL = new Vector3(0.16f, 0f, 0f);
        p.ForeR = new Vector3(0.16f, 0f, 0f);
        p.WeaponL = new Vector3(0f, 0f, 0f);
        p.WeaponR = new Vector3(0f, 0f, 0f);
        if (IsTroll)
        {
            p.Spine = new Vector3(0.12f, 0f, 0f);
            p.Chest = new Vector3(0.10f, 0f, 0f);
            p.Head = new Vector3(-0.10f, 0f, 0f);
            // Дубина лежит на правом плече: локоть отведён, предплечье согнуто, рукоять смотрит вверх-назад.
            p.ArmR = new Vector3(0.16f, -0.12f, 0.42f);
            p.ForeR = new Vector3(1.35f, 0f, 0f);
            p.WeaponR = new Vector3(0.38f, 0f, 0f);
            p.ArmL = new Vector3(0.10f, 0f, -width);
            p.ForeL = new Vector3(0.22f, 0f, 0f);
        }
        switch (Role)
        {
            case RigRole.Knight:
            case RigRole.Shieldman:
                p.ArmL = new Vector3(0.22f, 0f, -0.26f);
                p.ForeL = new Vector3(0.75f, 0f, 0f);
                p.ArmR = new Vector3(0.10f, 0f, 0.18f);
                break;
            case RigRole.Ranger:
            case RigRole.Archer:
                p.ArmL = new Vector3(0.10f, 0f, -0.20f);
                p.ForeL = new Vector3(0.38f, 0f, 0f);
                p.ArmR = new Vector3(0.20f, -0.10f, 0.18f);
                p.ForeR = new Vector3(0.35f, 0f, 0f);
                break;
            case RigRole.Duelist:
                p.ArmL = new Vector3(0.35f, 0f, -0.30f);
                p.ForeL = new Vector3(0.55f, 0f, 0f);
                p.ArmR = new Vector3(0.18f, 0f, 0.25f);
                p.ForeR = new Vector3(0.38f, 0f, 0f);
                p.WeaponR = new Vector3(0.06f, 0f, 0f);
                break;
            case RigRole.Mage:
            case RigRole.Acolyte:
                p.ArmL = new Vector3(0.35f, 0f, -0.28f);
                p.ForeL = new Vector3(0.60f, 0f, 0f);
                p.ArmR = new Vector3(0.15f, 0f, 0.14f);
                p.ForeR = new Vector3(0.35f, 0f, 0f);
                break;
            case RigRole.Priest:
                p.ArmL = new Vector3(0.20f, 0f, -0.25f);
                p.ForeL = new Vector3(0.55f, 0f, 0f);
                p.ArmR = new Vector3(0.12f, 0f, 0.16f);
                p.ForeR = new Vector3(0.32f, 0f, 0f);
                break;
            case RigRole.Fanatic:
                p.ArmL = new Vector3(0.25f, 0f, -0.25f);
                p.ForeL = new Vector3(0.60f, 0f, 0f);
                p.WeaponR = new Vector3(0.10f, 0f, 0f);
                break;
        }
        return p;
    }

    private RigPose CombatStancePose()
    {
        RigPose p = BaseStandPose();
        p.ThighL = new Vector3(0.20f, 0f, -0.05f);
        p.ThighR = new Vector3(-0.12f, 0f, 0.05f);
        p.ShinL = new Vector3(-0.25f, 0f, 0f);
        p.ShinR = new Vector3(-0.14f, 0f, 0f);
        p.PelvisDY = -0.035f;
        p.Spine = new Vector3(0.10f, 0.08f, 0f);
        p.Chest = new Vector3(0.06f, 0.05f, 0f);
        p.Head = new Vector3(-0.04f, -0.10f, 0f);
        p.ArmL = new Vector3(0.55f, 0.05f, -0.25f);
        p.ForeL = new Vector3(0.95f, 0f, 0f);
        p.ArmR = new Vector3(0.50f, -0.10f, 0.25f);
        p.ForeR = new Vector3(0.85f, 0f, 0f);
        p.WeaponR = new Vector3(-0.25f, 0f, 0f);
        if (IsTroll)
        {
            p.ThighL = new Vector3(0.16f, 0f, -0.05f);
            p.ThighR = new Vector3(-0.10f, 0f, 0.05f);
            p.PelvisDY = -0.03f;
            p.Spine = new Vector3(0.16f, 0.05f, 0f);
            p.Chest = new Vector3(0.10f, 0.04f, 0f);
            p.ArmL = new Vector3(0.45f, 0.10f, -0.35f);
            p.ForeL = new Vector3(0.85f, 0f, 0f);
            p.ArmR = new Vector3(0.18f, -0.10f, 0.45f);
            p.ForeR = new Vector3(1.40f, 0f, 0f);
            p.WeaponR = new Vector3(0.30f, 0f, 0f);
        }
        else if (HasShield)
        {
            // Щит поднят перед корпусом и смотрит вперёд: предплечье развёрнуто почти вертикально.
            p.ArmL = new Vector3(1.10f, 0.18f, 0.02f);
            p.ForeL = new Vector3(-0.72f, 0f, 0f);
        }
        if (Role == RigRole.Duelist) p.WeaponR = new Vector3(-1.05f, 0f, 0f);
        else if (Role == RigRole.Ranger || Role == RigRole.Archer) p.WeaponR = new Vector3(-0.45f, 0f, 0f);
        else if (Role == RigRole.Mage || Role == RigRole.Acolyte) p.WeaponR = new Vector3(-0.08f, 0f, 0f);
        else if (Role == RigRole.Priest) p.WeaponR = new Vector3(-0.12f, 0f, 0f);
        return p;
    }

    private RigPose RaisedPose(AttackDirection dir)
    {
        RigPose p = CombatStancePose();
        switch (dir)
        {
            case AttackDirection.Overhead:
                p.ArmR = new Vector3(-2.10f, 0.12f, 0.20f);
                p.ForeR = new Vector3(0.95f, 0f, 0f);
                p.WeaponR = new Vector3(0.50f, 0f, 0f);
                p.Spine = new Vector3(-0.12f, -0.12f, 0f);
                p.Chest = new Vector3(-0.08f, -0.18f, 0f);
                p.Head = new Vector3(-0.10f, 0.15f, 0f);
                p.ArmL = new Vector3(0.80f, 0.15f, -0.42f);
                p.ForeL = new Vector3(1.05f, 0f, 0f);
                p.ThighL = new Vector3(0.15f, 0f, -0.05f);
                p.ThighR = new Vector3(-0.05f, 0f, 0.05f);
                if (HasShield) { p.ArmL = new Vector3(0.88f, 0.20f, -0.05f); p.ForeL = new Vector3(-0.55f, 0f, 0f); }
                break;
            case AttackDirection.Left:
                p.ArmR = new Vector3(1.55f, -0.35f, 0.95f);
                p.ForeR = new Vector3(0.75f, 0f, 0f);
                p.WeaponR = new Vector3(-0.35f, 0f, 0f);
                p.Spine = new Vector3(0.05f, -0.35f, 0f);
                p.Chest = new Vector3(0.04f, -0.55f, 0f);
                p.Head = new Vector3(-0.04f, 0.35f, 0f);
                p.ArmL = new Vector3(0.65f, -0.15f, -0.25f);
                p.ForeL = new Vector3(0.95f, 0f, 0f);
                if (HasShield) { p.ArmL = new Vector3(1.05f, 0.30f, 0.10f); p.ForeL = new Vector3(-0.68f, 0f, 0f); }
                break;
            case AttackDirection.Right:
                p.ArmR = new Vector3(1.45f, 0.65f, -0.55f);
                p.ForeR = new Vector3(0.85f, 0f, 0f);
                p.WeaponR = new Vector3(-0.35f, 0f, 0f);
                p.Spine = new Vector3(0.04f, 0.35f, 0f);
                p.Chest = new Vector3(0.04f, 0.55f, 0f);
                p.Head = new Vector3(-0.04f, -0.35f, 0f);
                p.ArmL = new Vector3(0.85f, 0.25f, -0.45f);
                p.ForeL = new Vector3(0.85f, 0f, 0f);
                if (HasShield) { p.ArmL = new Vector3(1.15f, 0.05f, -0.18f); p.ForeL = new Vector3(-0.72f, 0f, 0f); }
                break;
            default:
                p.ArmR = new Vector3(0.20f, -0.30f, 0.25f);
                p.ForeR = new Vector3(1.35f, 0f, 0f);
                p.WeaponR = new Vector3(-1.30f, 0f, 0f);
                p.Spine = new Vector3(0.04f, -0.20f, 0f);
                p.Chest = new Vector3(0.0f, -0.35f, 0f);
                p.Head = new Vector3(-0.02f, 0.25f, 0f);
                p.ArmL = new Vector3(0.85f, 0.20f, -0.35f);
                p.ForeL = new Vector3(1.05f, 0f, 0f);
                p.ThighL = new Vector3(0.05f, 0f, -0.05f);
                p.ThighR = new Vector3(-0.28f, 0f, 0.05f);
                p.ShinR = new Vector3(-0.30f, 0f, 0f);
                p.PelvisDY = -0.055f;
                if (HasShield) { p.ArmL = new Vector3(1.00f, 0.20f, -0.05f); p.ForeL = new Vector3(-0.66f, 0f, 0f); }
                break;
        }
        return p;
    }

    private RigPose StruckPose(AttackDirection dir)
    {
        RigPose p = CombatStancePose();
        switch (dir)
        {
            case AttackDirection.Overhead:
                p.ArmR = new Vector3(1.25f, -0.12f, 0.08f);
                p.ForeR = new Vector3(0.22f, 0f, 0f);
                p.WeaponR = new Vector3(-2.10f, 0f, 0f);
                p.Spine = new Vector3(0.35f, 0.10f, 0f);
                p.Chest = new Vector3(0.22f, 0.15f, 0f);
                p.Head = new Vector3(-0.15f, -0.05f, 0f);
                p.ArmL = new Vector3(0.45f, 0.25f, -0.50f);
                p.ForeL = new Vector3(0.55f, 0f, 0f);
                p.ThighL = new Vector3(0.32f, 0f, -0.05f);
                p.ThighR = new Vector3(-0.18f, 0f, 0.05f);
                p.ShinL = new Vector3(-0.30f, 0f, 0f);
                p.PelvisDY = -0.07f;
                if (HasShield) { p.ArmL = new Vector3(1.12f, 0.22f, -0.05f); p.ForeL = new Vector3(-0.66f, 0f, 0f); }
                break;
            case AttackDirection.Left:
                p.ArmR = new Vector3(1.30f, 0.45f, -0.55f);
                p.ForeR = new Vector3(0.15f, 0f, 0f);
                p.WeaponR = new Vector3(-1.95f, 0f, 0f);
                p.Spine = new Vector3(0.10f, 0.40f, 0f);
                p.Chest = new Vector3(0.15f, 0.60f, 0f);
                p.Head = new Vector3(-0.08f, -0.35f, 0f);
                p.ArmL = new Vector3(0.35f, 0.45f, -0.50f);
                p.ForeL = new Vector3(0.70f, 0f, 0f);
                p.ThighL = new Vector3(0.30f, 0f, -0.05f);
                p.PelvisDY = -0.06f;
                if (HasShield) { p.ArmL = new Vector3(1.12f, 0.15f, -0.18f); p.ForeL = new Vector3(-0.68f, 0f, 0f); }
                break;
            case AttackDirection.Right:
                p.ArmR = new Vector3(1.25f, -0.45f, 0.85f);
                p.ForeR = new Vector3(0.10f, 0f, 0f);
                p.WeaponR = new Vector3(-1.95f, 0f, 0f);
                p.Spine = new Vector3(0.10f, -0.40f, 0f);
                p.Chest = new Vector3(0.15f, -0.60f, 0f);
                p.Head = new Vector3(-0.08f, 0.35f, 0f);
                p.ArmL = new Vector3(0.75f, -0.35f, -0.25f);
                p.ForeL = new Vector3(0.95f, 0f, 0f);
                p.ThighR = new Vector3(0.30f, 0f, 0.05f);
                p.PelvisDY = -0.06f;
                if (HasShield) { p.ArmL = new Vector3(1.10f, 0.30f, 0.10f); p.ForeL = new Vector3(-0.66f, 0f, 0f); }
                break;
            default:
                p.ArmR = new Vector3(1.50f, 0.12f, 0.05f);
                p.ForeR = new Vector3(0.10f, 0f, 0f);
                p.WeaponR = new Vector3(-1.55f, 0f, 0f);
                p.Spine = new Vector3(0.15f, 0.10f, 0f);
                p.Chest = new Vector3(0.22f, 0.15f, 0f);
                p.Head = new Vector3(-0.10f, -0.12f, 0f);
                p.ArmL = new Vector3(0.25f, 0.35f, -0.35f);
                p.ForeL = new Vector3(0.75f, 0f, 0f);
                p.ThighL = new Vector3(0.55f, 0f, -0.05f);
                p.ShinL = new Vector3(-0.35f, 0f, 0f);
                p.ThighR = new Vector3(-0.25f, 0f, 0.05f);
                p.ShinR = new Vector3(-0.15f, 0f, 0f);
                p.PelvisDY = -0.06f;
                if (HasShield) { p.ArmL = new Vector3(1.05f, 0.20f, -0.05f); p.ForeL = new Vector3(-0.66f, 0f, 0f); }
                break;
        }
        return p;
    }

    /// <summary>Поза блока: щит/оружие подняты в сторону направления блока.</summary>
    private RigPose BlockPose(AttackDirection dir)
    {
        RigPose p = CombatStancePose();
        float over = dir == AttackDirection.Overhead ? 1f : 0.2f;
        float left = dir == AttackDirection.Left ? 1f : 0f;
        float right = dir == AttackDirection.Right ? 1f : 0f;
        p.PelvisDY = -0.06f;
        p.ThighL = new Vector3(0.24f, 0f, -0.06f);
        p.ThighR = new Vector3(-0.16f, 0f, 0.06f);
        p.ShinL = new Vector3(-0.34f, 0f, 0f);
        p.ShinR = new Vector3(-0.24f, 0f, 0f);
        p.Spine = new Vector3(0.12f, left * 0.15f - right * 0.15f, -left * 0.10f + right * 0.10f);
        p.Chest = new Vector3(0.08f, left * 0.18f - right * 0.18f, 0f);
        p.Head = new Vector3(-0.05f - over * 0.08f, -left * 0.15f + right * 0.15f, 0f);
        if (HasShield)
        {
            // Щит развёрнут лицом к противнику и смещается в сторону блока.
            p.ArmL = new Vector3(1.22f + over * 0.30f, 0.16f + (left - right) * 0.20f, -left * 0.26f + right * 0.20f);
            p.ForeL = new Vector3(-0.72f - over * 0.58f, 0f, 0f);
            p.ArmR = new Vector3(0.85f + over * 0.25f, -0.10f, -0.30f + right * 0.22f - left * 0.20f);
            p.ForeR = new Vector3(0.78f + over * 0.18f, 0f, 0f);
            p.WeaponR = new Vector3(-0.55f - over * 0.20f, 0f, 0f);
        }
        else
        {
            // Без щита: корпус прикрыт скрещёнными руками и оружием.
            p.ArmL = new Vector3(1.15f + over * 0.25f, 0.35f, 0.22f - left * 0.28f + right * 0.22f);
            p.ForeL = new Vector3(0.85f + over * 0.20f, 0f, 0f);
            p.ArmR = new Vector3(1.05f + over * 0.38f, -0.15f + left * 0.20f - right * 0.20f, -0.32f - left * 0.20f + right * 0.22f);
            p.ForeR = new Vector3(0.90f + over * 0.25f, 0f, 0f);
            p.WeaponR = new Vector3(-0.70f - over * 0.35f, 0f, 0f);
        }
        return p;
    }

    private RigPose BowRaisedPose()
    {
        RigPose p = CombatStancePose();
        p.ArmL = new Vector3(1.40f, 0.12f, -0.05f);
        p.ForeL = new Vector3(0.10f, 0f, 0f);
        p.WeaponL = new Vector3(-0.10f, 0f, 0f);
        p.ArmR = new Vector3(0.95f, -0.55f, 0.30f);
        p.ForeR = new Vector3(1.55f, 0f, 0f);
        p.WeaponR = new Vector3(-1.50f, 0f, 0f);
        p.Spine = new Vector3(0.02f, -0.18f, 0f);
        p.Chest = new Vector3(0.02f, -0.35f, 0f);
        p.Head = new Vector3(-0.02f, 0.25f, 0f);
        return p;
    }

    private RigPose BowStruckPose()
    {
        RigPose p = BowRaisedPose();
        p.ArmR = new Vector3(0.55f, 0.35f, -0.55f);
        p.ForeR = new Vector3(0.55f, 0f, 0f);
        p.WeaponR = new Vector3(-1.40f, 0f, 0f);
        p.Chest = new Vector3(0.05f, 0.05f, 0f);
        p.Spine = new Vector3(0.04f, 0.02f, 0f);
        p.WeaponL = new Vector3(-0.16f, 0f, 0.10f);
        return p;
    }

    private RigPose CastRaisedPose()
    {
        RigPose p = CombatStancePose();
        p.ArmR = new Vector3(1.05f, 0.0f, 0.22f);
        p.ForeR = new Vector3(0.55f, 0f, 0f);
        p.WeaponR = new Vector3(-0.10f, 0f, 0f);
        p.ArmL = new Vector3(1.10f, 0.25f, -0.20f);
        p.ForeL = new Vector3(0.45f, 0f, 0f);
        p.WeaponL = new Vector3(-0.75f, 0f, 0f);
        p.Spine = new Vector3(0.0f, 0f, 0f);
        p.Chest = new Vector3(-0.05f, 0.15f, 0f);
        p.Head = new Vector3(-0.08f, -0.10f, 0f);
        return p;
    }

    private RigPose CastStruckPose()
    {
        RigPose p = CastRaisedPose();
        p.ArmR = new Vector3(1.35f, 0f, 0.12f);
        p.ForeR = new Vector3(0.15f, 0f, 0f);
        p.WeaponR = new Vector3(-0.42f, 0f, 0f);
        p.Spine = new Vector3(0.12f, 0f, 0f);
        p.Chest = new Vector3(0.18f, -0.12f, 0f);
        p.ArmL = new Vector3(1.30f, 0.15f, -0.15f);
        p.ForeL = new Vector3(0.20f, 0f, 0f);
        p.WeaponL = new Vector3(-1.20f, 0f, 0f);
        return p;
    }

    private RigPose CenserRaisedPose()
    {
        RigPose p = CombatStancePose();
        p.ArmL = new Vector3(1.50f, 0f, -0.25f);
        p.ForeL = new Vector3(0.35f, 0f, 0f);
        p.WeaponL = new Vector3(0.35f, 0f, 0f);
        p.ArmR = new Vector3(0.75f, 0.25f, 0.20f);
        p.ForeR = new Vector3(0.95f, 0f, 0f);
        p.WeaponR = new Vector3(-0.10f, 0f, 0f);
        p.Spine = new Vector3(0.02f, 0.15f, 0f);
        p.Chest = new Vector3(0.02f, 0.25f, 0f);
        p.Head = new Vector3(-0.05f, -0.20f, 0f);
        p.PelvisDY = -0.03f;
        return p;
    }

    private RigPose CenserStruckPose()
    {
        RigPose p = CenserRaisedPose();
        p.ArmL = new Vector3(0.85f, 0.25f, -0.20f);
        p.ForeL = new Vector3(0.25f, 0f, 0f);
        p.WeaponL = new Vector3(-0.55f, 0f, 0f);
        p.Spine = new Vector3(0.14f, -0.05f, 0f);
        p.Chest = new Vector3(0.20f, -0.10f, 0f);
        p.ArmR = new Vector3(1.05f, 0.15f, 0.15f);
        p.ForeR = new Vector3(0.55f, 0f, 0f);
        p.WeaponR = new Vector3(-0.30f, 0f, 0f);
        return p;
    }

    private RigPose ShieldRaisedPose()
    {
        RigPose p = RaisedPose(AttackDirection.Overhead);
        p.ArmL = new Vector3(0.82f, 0.22f, -0.28f);
        p.ForeL = new Vector3(-0.55f, 0f, 0f);
        return p;
    }

    private RigPose ShieldStruckPose()
    {
        RigPose p = StruckPose(AttackDirection.Overhead);
        p.ArmL = new Vector3(1.42f, 0.26f, 0.14f);
        p.ForeL = new Vector3(-0.78f, 0f, 0f);
        return p;
    }

    // ===== Публичные анимации =====

    /// <summary>Покой: дыхание, лёгкое покачивание корпуса и головы, маятник кадила.</summary>
    public void AnimateIdle(float dt)
    {
        float step = Step(dt);
        _time += step;
        RigPose p = BaseStandPose();
        ApplyPose(p);
        float s = Mathf.Sin(_time * 1.7f);
        float s2 = Mathf.Sin(_time * 0.55f + 0.8f);
        Spine.Rotation = p.Spine + new Vector3(0.015f * s, 0.02f * s2, 0f);
        Chest.Rotation = p.Chest + new Vector3(0.015f * Mathf.Sin(_time * 1.7f + 0.5f), 0.03f * s2, 0f);
        Head.Rotation = p.Head + new Vector3(0.015f * Mathf.Sin(_time * 1.3f), 0.07f * Mathf.Sin(_time * 0.5f + 0.3f), 0f);
        Pelvis.Position = new Vector3(0, _pelvisBaseY + 0.008f * s, 0);
        ArmL.Rotation = p.ArmL + new Vector3(0.025f * s, 0f, 0.02f * s2);
        ArmR.Rotation = p.ArmR + new Vector3(-0.025f * s, 0f, -0.02f * s2);
        ForeL.Rotation = p.ForeL + new Vector3(0.02f * Mathf.Sin(_time * 1.5f + 0.4f), 0f, 0f);
        ForeR.Rotation = p.ForeR + new Vector3(-0.02f * Mathf.Sin(_time * 1.5f + 0.2f), 0f, 0f);
        if (CenserPivot != null)
        {
            CenserPivot.Rotation = new Vector3(0.10f * Mathf.Sin(_time * 1.1f), 0f, 0.08f * Mathf.Sin(_time * 0.8f + 0.6f));
        }
    }

    /// <summary>Шаг/бег: перекрёстные махи ног и рук, скрутка корпуса, подпрыгивание таза.</summary>
    public void AnimateMove(float dt, float speed)
    {
        float step = Step(dt);
        float sp = Mathf.Clamp(speed, 0.3f, 6.5f);
        float rate = IsTroll ? 3.0f + sp * 0.55f : 3.6f + sp * 0.72f;
        _movePhase += step * rate;
        float p = _movePhase;
        RigPose b = BaseStandPose();
        ApplyPose(b);
        float amp = Mathf.Clamp(sp / 4.0f, 0.35f, 1.0f) * (IsTroll ? 0.56f : 0.66f);
        float swing = Mathf.Sin(p) * amp;
        ThighL.Rotation = new Vector3(swing, 0f, -0.04f);
        ThighR.Rotation = new Vector3(-swing, 0f, 0.04f);
        float kneeL = Mathf.Max(0f, -Mathf.Sin(p + 0.35f)) * amp * 1.25f;
        float kneeR = Mathf.Max(0f, -Mathf.Sin(p + Mathf.Pi + 0.35f)) * amp * 1.25f;
        ShinL.Rotation = new Vector3(-kneeL, 0f, 0f);
        ShinR.Rotation = new Vector3(-kneeR, 0f, 0f);
        FootL.Rotation = new Vector3((swing * 0.25f + kneeL * 0.35f), 0f, 0f);
        FootR.Rotation = new Vector3((-swing * 0.25f + kneeR * 0.35f), 0f, 0f);
        Pelvis.Position = new Vector3(0, _pelvisBaseY + Mathf.Abs(Mathf.Cos(p)) * 0.03f * amp, 0);
        Pelvis.Rotation = new Vector3(0f, Mathf.Sin(p) * 0.07f * amp, 0f);
        Spine.Rotation = b.Spine + new Vector3(0.10f * amp, -Mathf.Sin(p) * 0.09f * amp, 0f);
        Chest.Rotation = b.Chest + new Vector3(0.05f * amp, -Mathf.Sin(p) * 0.12f * amp, 0f);
        Head.Rotation = b.Head + new Vector3(-0.05f * amp, Mathf.Sin(p) * 0.06f * amp, 0f);
        float leftArmSwing = IsTroll ? 0.55f : 0.72f;
        float rightArmSwing = IsTroll ? 0.32f : 0.55f;
        if (Role == RigRole.Mage || Role == RigRole.Acolyte || Role == RigRole.Priest) rightArmSwing = 0.22f;
        if (Role == RigRole.Archer || Role == RigRole.Ranger) leftArmSwing = 0.22f;
        float armL = -swing * leftArmSwing * 1.7f;
        float armR = swing * rightArmSwing * 1.7f;
        ArmL.Rotation = b.ArmL + new Vector3(armL, 0f, 0f);
        ArmR.Rotation = b.ArmR + new Vector3(armR, 0f, 0f);
        ForeL.Rotation = b.ForeL + new Vector3(Mathf.Max(0f, armL) * 0.35f, 0f, 0f);
        ForeR.Rotation = b.ForeR + new Vector3(Mathf.Max(0f, armR) * 0.35f, 0f, 0f);
        if (CenserPivot != null)
        {
            CenserPivot.Rotation = new Vector3(0.22f * Mathf.Sin(p + 0.6f) * amp, 0f, 0.12f * Mathf.Sin(p * 0.5f) * amp);
        }
    }

    /// <summary>Атака игрока (тролль): замах → удар → возврат в стойку, с направлением.</summary>
    public void AnimatePlayerAttack(AttackDirection dir, float t, float hitPoint, float dt)
    {
        float step = Step(dt);
        _time += step;
        RigPose stance = CombatStancePose();
        RigPose raised = RaisedPose(dir);
        RigPose struck = StruckPose(dir);
        float tt = Mathf.Clamp(t, 0f, 1f);
        float hp = Mathf.Clamp(hitPoint, 0.05f, 0.95f);
        RigPose pose;
        if (tt < hp)
        {
            float k = Mathf.SmoothStep(0f, 1f, tt / hp);
            pose = RigPose.Lerp(stance, raised, k);
        }
        else
        {
            float k = Mathf.Clamp((tt - hp) / (1f - hp), 0f, 1f);
            float swing = Mathf.Clamp(k * 2.2f, 0f, 1f);
            float back = Mathf.Clamp((k - 0.55f) / 0.45f, 0f, 1f);
            pose = RigPose.Lerp(RigPose.Lerp(raised, struck, Mathf.SmoothStep(0f, 1f, swing)), stance, Mathf.SmoothStep(0f, 1f, back));
        }
        ApplyPose(pose);
        float shake = Mathf.Clamp(tt / hp, 0f, 1f) * (tt < hp ? 1f : 0f);
        ArmR.Rotation += new Vector3(0.02f * Mathf.Sin(_time * 30f) * shake, 0f, 0f);
    }

    public void AnimateBlock(AttackDirection dir, float dt)
    {
        float step = Step(dt);
        _blockPhase += step;
        RigPose pose = BlockPose(dir);
        ApplyPose(pose);
        float shake = Mathf.Sin(_blockPhase * 18f) * 0.012f;
        ArmL.Rotation += new Vector3(shake, 0f, 0f);
        ArmR.Rotation += new Vector3(-shake, 0f, 0f);
        Pelvis.Position += new Vector3(0f, Mathf.Abs(shake) * 0.3f, 0f);
    }

    public void AnimatePlayerDodge(float dt)
    {
        _time += Step(dt);
        RigPose p = CombatStancePose();
        p.PelvisDY = -0.18f;
        p.ThighL = new Vector3(0.65f, 0f, -0.10f);
        p.ThighR = new Vector3(0.35f, 0f, 0.10f);
        p.ShinL = new Vector3(-1.05f, 0f, 0f);
        p.ShinR = new Vector3(-0.85f, 0f, 0f);
        p.Spine = new Vector3(0.45f, 0.12f, 0f);
        p.Chest = new Vector3(0.30f, 0.10f, 0f);
        p.Head = new Vector3(-0.25f, -0.10f, 0f);
        p.ArmL = new Vector3(-0.55f, 0f, -0.40f);
        p.ForeL = new Vector3(0.45f, 0f, 0f);
        p.ArmR = new Vector3(-0.45f, 0f, 0.45f);
        p.ForeR = new Vector3(0.55f, 0f, 0f);
        p.WeaponR = new Vector3(-0.35f, 0f, 0f);
        ApplyPose(p);
        if (CenserPivot != null) CenserPivot.Rotation = new Vector3(-0.45f, 0f, 0f);
    }

    public void AnimatePlayerLeap(float dt)
    {
        _time += Step(dt);
        RigPose p = CombatStancePose();
        p.PelvisDY = 0.04f;
        p.ThighL = new Vector3(0.62f, 0f, -0.08f);
        p.ThighR = new Vector3(0.22f, 0f, 0.08f);
        p.ShinL = new Vector3(-0.95f, 0f, 0f);
        p.ShinR = new Vector3(-0.55f, 0f, 0f);
        p.Spine = new Vector3(0.28f, 0f, 0f);
        p.Chest = new Vector3(0.12f, 0f, 0f);
        p.Head = new Vector3(-0.18f, 0f, 0f);
        p.ArmL = new Vector3(1.25f, 0.10f, -0.35f);
        p.ForeL = new Vector3(0.45f, 0f, 0f);
        p.ArmR = new Vector3(2.15f, 0.10f, 0.25f);
        p.ForeR = new Vector3(-0.25f, 0f, 0f);
        p.WeaponR = new Vector3(0.10f, 0f, 0f);
        ApplyPose(p);
    }

    public void AnimatePlayerFlurry(float dt)
    {
        float step = Step(dt);
        _time += step;
        RigPose p = CombatStancePose();
        p.PelvisDY = -0.07f;
        p.ThighL = new Vector3(0.30f, 0f, -0.12f);
        p.ThighR = new Vector3(-0.18f, 0f, 0.12f);
        p.ShinL = new Vector3(-0.35f, 0f, 0f);
        p.ShinR = new Vector3(-0.22f, 0f, 0f);
        p.Spine = new Vector3(0.12f, _time * 14f, 0f);
        p.Chest = new Vector3(0.06f, _time * 9f, 0f);
        p.Head = new Vector3(-0.05f, -_time * 6f, 0f);
        p.ArmR = new Vector3(1.48f, 0.25f * Mathf.Sin(_time * 16f), 0.35f);
        p.ForeR = new Vector3(0.15f, 0f, 0f);
        p.WeaponR = new Vector3(-0.20f, 0f, 0f);
        p.ArmL = new Vector3(1.10f, -0.15f * Mathf.Sin(_time * 16f), -0.55f);
        p.ForeL = new Vector3(0.45f, 0f, 0f);
        ApplyPose(p);
    }

    public void AnimateStagger(float dt)
    {
        float step = Step(dt);
        _time += step;
        RigPose p = CombatStancePose();
        p.PelvisDY = -0.08f;
        p.ThighL = new Vector3(0.28f, 0f, -0.08f);
        p.ThighR = new Vector3(-0.18f, 0f, 0.08f);
        p.ShinL = new Vector3(-0.42f, 0f, 0f);
        p.ShinR = new Vector3(-0.30f, 0f, 0f);
        p.Spine = new Vector3(-0.42f, 0.10f, 0.08f);
        p.Chest = new Vector3(-0.28f, 0.12f, 0.06f);
        p.Head = new Vector3(-0.22f, -0.12f, 0.10f);
        p.ArmL = new Vector3(0.15f, 0f, -0.65f);
        p.ForeL = new Vector3(0.35f, 0f, 0f);
        p.ArmR = new Vector3(0.20f, 0f, 0.55f);
        p.ForeR = new Vector3(0.45f, 0f, 0f);
        ApplyPose(p);
        Spine.Rotation += new Vector3(0.03f * Mathf.Sin(_time * 26f), 0f, 0.03f * Mathf.Cos(_time * 22f));
        if (CenserPivot != null) CenserPivot.Rotation = new Vector3(0.45f * Mathf.Sin(_time * 8f), 0f, 0f);
    }

    /// <summary>Отдача от попадания: корпус и голова дёргаются назад/в сторону, руки разлетаются, оружие запаздывает.</summary>
    public void AnimateHitReact(AttackDirection dir, float progress)
    {
        float k = Mathf.Sin(Mathf.Clamp(progress, 0f, 1f) * Mathf.Pi);
        RigPose p = CombatStancePose();
        float side = dir == AttackDirection.Left ? -1f : dir == AttackDirection.Right ? 1f : 0f;
        float over = dir == AttackDirection.Overhead ? 1f : 0f;
        float thrust = dir == AttackDirection.Thrust ? 1f : 0f;
        p.PelvisDY = -0.05f * k + (over > 0f ? -0.05f * k : 0f);
        p.Spine = new Vector3(-(0.34f + 0.12f * over) * k, 0.42f * side * k, 0.16f * side * k);
        p.Chest = new Vector3(-(0.24f + 0.10f * over) * k - 0.18f * thrust * k, 0.36f * side * k, 0.10f * side * k);
        p.Head = new Vector3((0.26f + 0.14f * over) * k, -0.30f * side * k, -0.10f * side * k);
        p.ThighL = new Vector3(0.26f + 0.10f * k, 0f, -0.08f);
        p.ThighR = new Vector3(-0.18f - 0.08f * k, 0f, 0.08f);
        p.ShinL = new Vector3(-0.34f - 0.10f * k, 0f, 0f);
        p.ShinR = new Vector3(-0.22f, 0f, 0f);
        p.ArmL = new Vector3(0.35f - 0.35f * k, 0.15f - 0.25f * side * k, -0.55f - 0.35f * k);
        p.ForeL = new Vector3(0.85f - 0.25f * k, 0f, 0f);
        p.ArmR = new Vector3(0.45f - 0.30f * k, -0.10f - 0.30f * side * k, 0.50f + 0.40f * k);
        p.ForeR = new Vector3(0.85f + 0.25f * k, 0f, 0f);
        p.WeaponR = new Vector3(-0.25f + 0.55f * k + 0.25f * over * k, 0f, 0f);
        ApplyPose(p);
    }

    public void AnimateDead()
    {
        RigPose p = new RigPose();
        p.PelvisDY = -0.02f;
        p.Spine = new Vector3(0.10f, 0.10f, 0f);
        p.Chest = new Vector3(0.05f, 0.05f, 0f);
        p.Head = new Vector3(-0.25f, 0.30f, 0.15f);
        p.ArmL = new Vector3(0.20f, 0f, -0.95f);
        p.ForeL = new Vector3(0.30f, 0f, 0f);
        p.ArmR = new Vector3(0.15f, 0f, 0.95f);
        p.ForeR = new Vector3(0.35f, 0f, 0f);
        p.ThighL = new Vector3(0.15f, 0f, -0.25f);
        p.ThighR = new Vector3(-0.10f, 0f, 0.25f);
        p.ShinL = new Vector3(-0.25f, 0f, 0f);
        p.ShinR = new Vector3(-0.15f, 0f, 0f);
        ApplyPose(p);
    }

    /// <summary>Замах/удар врага или капитана: универсальная поза по роли (щит, лук, посох, кадило, копьё, топор).</summary>
    public void AnimateEnemyWindup(float raise, bool recovering, float dt)
    {
        float step = Step(dt);
        _time += step;
        float k = Mathf.Clamp(raise, 0f, 1f);
        RigPose stance = CombatStancePose();
        RigPose target;
        switch (Role)
        {
            case RigRole.Ranger:
            case RigRole.Archer:
                target = recovering ? BowStruckPose() : BowRaisedPose();
                break;
            case RigRole.Mage:
            case RigRole.Acolyte:
                target = recovering ? CastStruckPose() : CastRaisedPose();
                break;
            case RigRole.Priest:
                target = recovering ? CenserStruckPose() : CenserRaisedPose();
                break;
            case RigRole.Duelist:
            case RigRole.Spearman:
                target = recovering ? StruckPose(AttackDirection.Thrust) : RaisedPose(AttackDirection.Thrust);
                break;
            case RigRole.Knight:
            case RigRole.Shieldman:
                target = recovering ? ShieldStruckPose() : ShieldRaisedPose();
                break;
            default:
                target = recovering ? StruckPose(AttackDirection.Overhead) : RaisedPose(AttackDirection.Overhead);
                break;
        }
        RigPose pose = RigPose.Lerp(stance, target, k);
        ApplyPose(pose);
        if (Role == RigRole.Spearman && recovering)
        {
            // копейщик делает выпад корпусом и рукой вперёд
            Pelvis.Position = new Vector3(0, _pelvisBaseY - 0.08f * k, -0.10f * k);
        }
        if (CenserPivot != null)
        {
            CenserPivot.Rotation = new Vector3(recovering ? 0.75f * k : -0.55f * k, 0f, 0f);
        }
        if (Role == RigRole.Priest && !recovering)
        {
            ArmR.Rotation = stance.ArmR + new Vector3(0.35f * k, 0.15f * k, 0f);
            ForeR.Rotation = stance.ForeR + new Vector3(0.30f * k, 0f, 0f);
        }
    }

    /// <summary>Поза ожидания для портретов в журнале (тот же покой, без накопления времени).</summary>
    public void SetPortraitPose()
    {
        _time = 0.6f;
        AnimateIdle(0f);
    }
}
