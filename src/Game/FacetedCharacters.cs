using System;
using System.Collections.Generic;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>
/// Фасеточные персонажи выбранного стиля «Гранёный камень» (вариант 4): тролль, капитаны, полководцы,
/// обычные враги и силуэты для журнала. Модели собираются из низкополигональных мешей с плоскими нормалями
/// и крепятся к суставам <see cref="CharacterRig"/>, который проигрывает процедурные скелетные анимации.
/// </summary>
public static partial class FacetedCharacters
{
    private static readonly Color HumanSkin = FacetedPalette.C("#b8b184");
    private static readonly Color HumanSkinDark = FacetedPalette.C("#8b8a68");

    // ===== Общие помощники крепления к суставам =====

    private static MeshInstance3D Attach(Node3D parent, Mesh mesh, Vector3 pos, Vector3 scale, Vector3 rot, Color color, bool metal = false, float emission = 0f)
    {
        StandardMaterial3D mat = emission > 0f ? FacetedPalette.Glow(color, emission) : metal ? FacetedPalette.Metal(color) : FacetedPalette.Mat(color);
        var mi = new MeshInstance3D
        {
            Mesh = mesh,
            MaterialOverride = mat,
            Position = pos,
            Scale = scale,
            Rotation = rot,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        parent.AddChild(mi);
        return mi;
    }

    private static MeshInstance3D Ico(Node3D parent, Vector3 pos, Vector3 scale, Color color, int subdiv = 1, bool metal = false, float emission = 0f, Vector3 rot = default)
    {
        return Attach(parent, FacetedMeshes.Ico(subdiv), pos, scale, rot, color, metal, emission);
    }

    private static MeshInstance3D Box(Node3D parent, Vector3 pos, Vector3 size, Color color, bool metal = false, float emission = 0f, Vector3 rot = default)
    {
        return Attach(parent, FacetedMeshes.Box, pos, size, rot, color, metal, emission);
    }

    private static MeshInstance3D Cyl(Node3D parent, Vector3 pos, float radius, float height, Color color, int sides = 6, float topRatio = 1f, bool metal = false, float emission = 0f, Vector3 rot = default)
    {
        return Attach(parent, FacetedMeshes.Cylinder(sides, topRatio), pos, new Vector3(radius, height, radius), rot, color, metal, emission);
    }

    private static MeshInstance3D Cone(Node3D parent, Vector3 pos, float radius, float height, Color color, int sides = 6, bool metal = false, float emission = 0f, Vector3 rot = default)
    {
        return Attach(parent, FacetedMeshes.Cylinder(sides, 0f), pos, new Vector3(radius, height, radius), rot, color, metal, emission);
    }

    private static MeshInstance3D Crystal(Node3D parent, Vector3 pos, float radius, float halfHeight, Color color, float emission = 1.8f, Vector3 rot = default)
    {
        return Attach(parent, FacetedMeshes.Crystal(), pos, new Vector3(radius, halfHeight, radius), rot, color, !(emission > 0f), emission);
    }

    /// <summary>Публичное крепление фасетки к произвольному узлу (используется экипировкой тролля).</summary>
    public static MeshInstance3D Equip(Node3D parent, Mesh mesh, Vector3 pos, Vector3 scale, Color color, bool metal = false, float emission = 0f, Vector3 rot = default)
    {
        return Attach(parent, mesh, pos, scale, rot, color, metal, emission);
    }

    private static MeshInstance3D RingBlade(Node3D parent, Vector3 pos, float radius, float thickness, Color color, bool metal = true, int sides = 10, Vector3 rot = default)
    {
        // Плоское кольцо-диск (щит, медальон, пряжка): ось цилиндра — вдоль Z после поворота X=90°.
        return Cyl(parent, pos, radius, thickness, color, sides, 1f, metal, 0f, rot);
    }

    // ===== ТРОЛЛЬ =====

    public static CharacterRig BuildTroll(Node3D parent)
    {
        CharacterRig rig = CharacterRig.CreateTroll(parent);
        Color skin = FacetedPalette.TrollSkin;
        Color dark = FacetedPalette.TrollDark;
        Color belly = FacetedPalette.TrollBelly;
        Color moss = FacetedPalette.Moss;
        Color leather = FacetedPalette.Leather;
        Color leatherDark = FacetedPalette.LeatherDark;
        Color wood = FacetedPalette.Wood;
        Color woodDark = FacetedPalette.WoodDark;
        Color bone = FacetedPalette.Bone;
        Color gold = FacetedPalette.Gold;

        // Таз и живот.
        Ico(rig.Pelvis, new Vector3(0, 0f, 0f), new Vector3(.40f, .30f, .30f), dark);
        Ico(rig.Spine, new Vector3(0, .10f, -.04f), new Vector3(.46f, .37f, .37f), skin);
        Ico(rig.Spine, new Vector3(0, .02f, -.27f), new Vector3(.32f, .26f, .20f), belly);
        Ico(rig.Spine, new Vector3(0, .20f, -.24f), new Vector3(.26f, .14f, .15f), skin, 0);

        // Грудь, плечевой пояс, горб.
        Ico(rig.Chest, new Vector3(0, .10f, .02f), new Vector3(.55f, .36f, .36f), skin);
        Ico(rig.Chest, new Vector3(-.22f, .07f, -.22f), new Vector3(.23f, .19f, .15f), skin);
        Ico(rig.Chest, new Vector3(.22f, .07f, -.22f), new Vector3(.23f, .19f, .15f), skin);
        Ico(rig.Chest, new Vector3(0, .23f, .20f), new Vector3(.40f, .25f, .26f), dark);
        Ico(rig.Chest, new Vector3(-.29f, .29f, .01f), new Vector3(.25f, .19f, .22f), skin);
        Ico(rig.Chest, new Vector3(.29f, .29f, .01f), new Vector3(.25f, .19f, .22f), skin);
        // Мох и грибы на горбу и плечах.
        Ico(rig.Chest, new Vector3(-.18f, .35f, .28f), new Vector3(.20f, .10f, .16f), moss, 0);
        Ico(rig.Chest, new Vector3(.11f, .38f, .26f), new Vector3(.22f, .09f, .15f), moss, 0);
        Ico(rig.Chest, new Vector3(.34f, .30f, .18f), new Vector3(.14f, .09f, .14f), moss, 0);
        Ico(rig.Chest, new Vector3(-.37f, .11f, .17f), new Vector3(.15f, .10f, .14f), moss, 0);
        for (int i = 0; i < 3; i++)
        {
            Vector3 p = i == 0 ? new Vector3(-.24f, .43f, .30f) : i == 1 ? new Vector3(.19f, .43f, .22f) : new Vector3(-.42f, .20f, .22f);
            Cyl(rig.Chest, p + new Vector3(0, .045f, 0), .022f, .09f, bone, 6, 1f);
            Ico(rig.Chest, p + new Vector3(0, .095f, 0), new Vector3(.085f, .05f, .085f) * (i == 2 ? .8f : 1f), FacetedPalette.DuelistAccent, 1);
        }
        // Ремни через грудь и живот, бляха.
        Box(rig.Spine, new Vector3(-.03f, .11f, -.34f), new Vector3(.12f, .58f, .035f), leatherDark, rot: new Vector3(0, 0, .65f));
        Box(rig.Spine, new Vector3(.02f, .10f, -.345f), new Vector3(.06f, .55f, .03f), leather, rot: new Vector3(0, 0, -.55f));
        Ico(rig.Spine, new Vector3(.0f, .11f, -.375f), new Vector3(.085f, .085f, .035f), gold, 1, true);
        // Ожерелье из клыков.
        for (int i = 0; i < 5; i++)
        {
            float x = (i - 2) * .105f;
            Crystal(rig.Chest, new Vector3(x, .29f - Mathf.Abs(x) * .25f, -.345f), .035f, .085f, bone, 0f, new Vector3(0, 0, -x * .9f));
        }
        Cyl(rig.Chest, new Vector3(0, .345f, -.30f), .30f, .035f, leather, 10, 1f, rot: new Vector3(Mathf.Pi * .42f, 0, 0));
        // Светящиеся руны на горбе и груди.
        Crystal(rig.Chest, new Vector3(.02f, .18f, .48f), .045f, .11f, FacetedPalette.GlowCyan, 2.6f, new Vector3(.25f, 0, .2f));
        Crystal(rig.Chest, new Vector3(.10f, .36f, .36f), .035f, .085f, FacetedPalette.GlowCyan, 2.4f, new Vector3(.3f, 0, -.5f));
        Crystal(rig.Chest, new Vector3(.28f, .13f, -.37f), .035f, .09f, FacetedPalette.GlowCyan, 2.4f, new Vector3(.2f, 0, .45f));

        // Шея: толстая, с видимыми складками.
        Cyl(rig.Neck, new Vector3(0, .01f, 0), .215f, .20f, skin, 8, .88f);
        Ico(rig.Neck, new Vector3(0, .02f, -.01f), new Vector3(.245f, .16f, .225f), skin);
        Cyl(rig.Chest, new Vector3(0, .36f, 0), .24f, .045f, dark, 8, 1f);
        Cyl(rig.Neck, new Vector3(0, .065f, 0), .21f, .035f, dark, 8, 1f);

        // Голова.
        Ico(rig.Head, new Vector3(0, .10f, -.02f), new Vector3(.29f, .255f, .27f), skin);
        Ico(rig.Head, new Vector3(0, .025f, -.14f), new Vector3(.23f, .17f, .19f), belly);
        Ico(rig.Head, new Vector3(0, .085f, -.255f), new Vector3(.17f, .10f, .12f), dark);
        Ico(rig.Head, new Vector3(0, .115f, -.345f), new Vector3(.09f, .07f, .075f), dark);
        Ico(rig.Head, new Vector3(-.04f, .085f, -.40f), new Vector3(.028f, .026f, .022f), FacetedPalette.LeatherDark, 0);
        Ico(rig.Head, new Vector3(.04f, .085f, -.40f), new Vector3(.028f, .026f, .022f), FacetedPalette.LeatherDark, 0);
        for (int i = -1; i <= 1; i += 2)
        {
            float sx = i;
            Ico(rig.Head, new Vector3(sx * .10f, .16f, -.24f), new Vector3(.13f, .062f, .085f), dark, 1, false, 0f, new Vector3(0, 0, sx * .22f));
            Ico(rig.Head, new Vector3(sx * .10f, .12f, -.31f), new Vector3(.06f, .048f, .035f), dark, 1);
            MeshInstance3D eye = Ico(rig.Head, new Vector3(sx * .10f, .124f, -.345f), new Vector3(.047f, .037f, .026f), FacetedPalette.Eye, 1, false, 2.6f);
            rig.EyeMeshes.Add(eye);
            Ico(rig.Head, new Vector3(sx * .10f, .124f, -.368f), new Vector3(.014f, .024f, .010f), FacetedPalette.LeatherDark, 0);
            // Клыки и малые зубы.
            Crystal(rig.Head, new Vector3(sx * .148f, .035f, -.33f), .058f, .15f, bone, 0f, new Vector3(-.08f, 0, -sx * .16f));
            Crystal(rig.Head, new Vector3(sx * .065f, .005f, -.36f), .032f, .062f, bone, 0f, new Vector3(-.06f, 0, -sx * .05f));
            // Уши-лопухи.
            Cone(rig.Head, new Vector3(sx * .35f, .15f, -.02f), .105f, .30f, skin, 5, rot: new Vector3(0, 0, -sx * Mathf.Pi * .5f));
            Cone(rig.Head, new Vector3(sx * .37f, .14f, -.04f), .052f, .20f, dark, 4, rot: new Vector3(0, 0, -sx * Mathf.Pi * .5f));
            Ico(rig.Head, new Vector3(sx * .24f, .03f, -.18f), new Vector3(.045f, .036f, .04f), belly, 0);
            Ico(rig.Head, new Vector3(sx * .205f, .065f, -.21f), new Vector3(.024f, .024f, .025f), dark, 0);
        }
        Ico(rig.Head, new Vector3(-.135f, .10f, -.395f), new Vector3(.022f, .022f, .02f), FacetedPalette.GlowAmber, 0, false, 2.8f);
        Ico(rig.Head, new Vector3(.135f, .10f, -.395f), new Vector3(.022f, .022f, .02f), FacetedPalette.GlowAmber, 0, false, 2.8f);
        // Шишки, бородавки, шрам, кольцо в носу, серьга.
        Ico(rig.Head, new Vector3(.11f, .235f, -.13f), new Vector3(.035f, .028f, .03f), belly, 0);
        Ico(rig.Head, new Vector3(-.05f, .245f, -.12f), new Vector3(.028f, .024f, .025f), belly, 0);
        Box(rig.Head, new Vector3(.16f, .18f, -.245f), new Vector3(.035f, .17f, .025f), dark, rot: new Vector3(.1f, .2f, .35f));
        Cyl(rig.Head, new Vector3(0, .028f, -.405f), .052f, .02f, gold, 10, 1f, true, 0f, new Vector3(Mathf.Pi * .5f, 0, 0));
        Cyl(rig.Head, new Vector3(.40f, .07f, -.07f), .038f, .014f, gold, 8, 1f, true, 0f, new Vector3(Mathf.Pi * .5f, 0, 0));
        // Мох и «хвост» на макушке.
        Ico(rig.Head, new Vector3(-.12f, .294f, .01f), new Vector3(.12f, .08f, .11f), moss, 0);
        Ico(rig.Head, new Vector3(.02f, .31f, .04f), new Vector3(.14f, .085f, .13f), moss, 0);
        Ico(rig.Head, new Vector3(.14f, .29f, .01f), new Vector3(.10f, .075f, .10f), moss, 0);
        Ico(rig.Head, new Vector3(-.03f, .235f, .17f), new Vector3(.13f, .09f, .10f), moss, 0);

        // Руки и кисти.
        for (int i = -1; i <= 1; i += 2)
        {
            bool left = i < 0;
            Node3D arm = left ? rig.ArmL : rig.ArmR;
            Node3D fore = left ? rig.ForeL : rig.ForeR;
            Node3D hand = left ? rig.HandL : rig.HandR;
            Ico(arm, new Vector3(0, .02f, 0), new Vector3(.235f, .22f, .22f), skin);
            Cyl(arm, new Vector3(0, -.21f, 0), .17f, .42f, skin, 8, .82f);
            Cyl(arm, new Vector3(0, -.06f, 0), .18f, .045f, dark, 8, 1f);
            Ico(arm, new Vector3(i * .08f, .11f, -.12f), new Vector3(.06f, .055f, .05f), dark, 0);
            Ico(fore, new Vector3(0, 0f, 0), new Vector3(.15f, .15f, .15f), dark);
            Cyl(fore, new Vector3(0, -.20f, 0), .14f, .40f, dark, 8, .80f);
            Ico(fore, new Vector3(i * .04f, .01f, -.12f), new Vector3(.10f, .085f, .075f), belly, 0);
            // Обмотки предплечья.
            Cyl(fore, new Vector3(0, -.15f, 0), .145f, .05f, leather, 8, 1f);
            Cyl(fore, new Vector3(0, -.22f, 0), .137f, .045f, leatherDark, 8, 1f);
            Cyl(fore, new Vector3(0, -.29f, 0), .128f, .04f, leather, 8, 1f);
            Cyl(fore, new Vector3(0, -.36f, 0), .117f, .035f, leatherDark, 8, 1f);
            // Светящиеся руны на плече.
            Crystal(arm, new Vector3(i * .12f, -.12f, -.145f), .032f, .085f, FacetedPalette.GlowCyan, 2.4f, new Vector3(.1f, 0, i * .35f));
            Crystal(arm, new Vector3(i * .145f, -.22f, -.12f), .028f, .065f, FacetedPalette.GlowCyan, 2.4f, new Vector3(.1f, 0, -i * .25f));
            // Кисть, пальцы и когти.
            Ico(hand, new Vector3(0, -.09f, 0), new Vector3(.135f, .125f, .145f), skin);
            for (int f = 0; f < 4; f++)
            {
                float ox = (f - 1.5f) * .055f;
                Box(hand, new Vector3(ox, -.20f, -.045f), new Vector3(.048f, .095f, .058f), skin);
                Crystal(hand, new Vector3(ox, -.27f, -.06f), .028f, .055f, bone, 0f, new Vector3(Mathf.Pi * .95f, 0, 0));
            }
            Box(hand, new Vector3(-i * .11f, -.11f, -.08f), new Vector3(.065f, .07f, .065f), skin, rot: new Vector3(0, 0, -i * .5f));
            Ico(hand, new Vector3(-i * .15f, -.11f, -.105f), new Vector3(.032f, .05f, .045f), skin, 0);
        }
        // Браслет на левом плече.
        Cyl(rig.ArmL, new Vector3(0, -.10f, 0), .18f, .05f, gold, 8, 1f, true);

        // Ноги, наколенники, обмотки, ступни.
        for (int i = -1; i <= 1; i += 2)
        {
            bool left = i < 0;
            Node3D thigh = left ? rig.ThighL : rig.ThighR;
            Node3D shin = left ? rig.ShinL : rig.ShinR;
            Node3D foot = left ? rig.FootL : rig.FootR;
            Ico(thigh, new Vector3(0, 0f, 0), new Vector3(.205f, .21f, .205f), skin);
            Cyl(thigh, new Vector3(0, -.25f, 0), .20f, .50f, skin, 8, .82f);
            Cyl(thigh, new Vector3(0, -.29f, 0), .178f, .055f, leather, 8, 1f);
            Ico(shin, new Vector3(0, 0f, 0), new Vector3(.16f, .16f, .16f), dark);
            Ico(shin, new Vector3(0, -.02f, -.105f), new Vector3(.13f, .13f, .09f), belly);
            Cyl(shin, new Vector3(0, -.23f, 0), .145f, .46f, dark, 8, .80f);
            Cyl(shin, new Vector3(0, -.19f, 0), .16f, .052f, leather, 8, 1f);
            Cyl(shin, new Vector3(0, -.27f, 0), .152f, .045f, leatherDark, 8, 1f);
            Cyl(shin, new Vector3(0, -.35f, 0), .142f, .04f, leather, 8, 1f);
            Cyl(shin, new Vector3(0, -.42f, 0), .136f, .038f, leatherDark, 8, 1f);
            Ico(foot, new Vector3(0, -.02f, -.08f), new Vector3(.17f, .10f, .27f), dark);
            Box(foot, new Vector3(0, -.07f, -.08f), new Vector3(.32f, .035f, .50f), leatherDark);
            for (int t = -1; t <= 1; t++)
            {
                Ico(foot, new Vector3(t * .105f, -.055f, -.31f), new Vector3(.068f, .062f, .10f), skin, 0);
                Crystal(foot, new Vector3(t * .105f, -.055f, -.41f), .045f, .075f, bone, 0f, new Vector3(Mathf.Pi * .42f, 0, 0));
            }
        }

        // Пояс, набедренная повязка, сумка и трофеи.
        Cyl(rig.Pelvis, new Vector3(0, .055f, 0), .415f, .09f, leatherDark, 10, 1f);
        Cyl(rig.Pelvis, new Vector3(0, .095f, 0), .40f, .035f, leather, 10, 1f);
        Ico(rig.Pelvis, new Vector3(0, .055f, -.345f), new Vector3(.105f, .09f, .05f), gold, 1, true);
        Box(rig.Pelvis, new Vector3(0, -.24f, -.30f), new Vector3(.46f, .50f, .065f), leather);
        Box(rig.Pelvis, new Vector3(0, -.22f, -.335f), new Vector3(.075f, .44f, .03f), leatherDark);
        Box(rig.Pelvis, new Vector3(.15f, -.25f, -.35f), new Vector3(.15f, .25f, .03f), leatherDark);
        Box(rig.Pelvis, new Vector3(0, -.22f, .28f), new Vector3(.43f, .46f, .055f), leather);
        Box(rig.Pelvis, new Vector3(0, -.47f, -.30f), new Vector3(.48f, .08f, .085f), moss);
        Ico(rig.Pelvis, new Vector3(.34f, -.05f, -.20f), new Vector3(.13f, .15f, .085f), leather);
        Ico(rig.Pelvis, new Vector3(.34f, .035f, -.23f), new Vector3(.135f, .065f, .055f), leatherDark);
        Ico(rig.Pelvis, new Vector3(.34f, -.045f, -.275f), new Vector3(.03f, .03f, .025f), gold, 0, true);
        Crystal(rig.Pelvis, new Vector3(-.35f, -.10f, -.25f), .04f, .11f, bone, 0f, new Vector3(.25f, 0, .2f));
        Crystal(rig.Pelvis, new Vector3(-.28f, -.12f, -.26f), .032f, .08f, bone, 0f, new Vector3(.2f, 0, -.1f));

        // Дубина в правой руке: длинная рукоять, массивная каменная голова с шипами и рунами.
        rig.WeaponShaft = Cyl(rig.WeaponR, new Vector3(0, .33f, 0), .062f, 1.48f, wood, 6, .9f);
        Cyl(rig.WeaponR, new Vector3(0, 0f, 0), .075f, .34f, leatherDark, 6, 1f);
        for (int i = 0; i < 4; i++)
        {
            Cyl(rig.WeaponR, new Vector3(0, -.13f + i * .075f, 0), .080f, .036f, i % 2 == 0 ? leather : leatherDark, 6, 1f);
        }
        rig.WeaponHead = Ico(rig.WeaponR, new Vector3(0, .92f, -.015f), new Vector3(.21f, .33f, .20f), woodDark);
        Ico(rig.WeaponR, new Vector3(-.06f, 1.02f, .05f), new Vector3(.14f, .13f, .13f), moss, 0);
        Crystal(rig.WeaponR, new Vector3(-.21f, .97f, 0), .06f, .11f, bone, 0f, new Vector3(0, 0, 1.1f));
        Crystal(rig.WeaponR, new Vector3(.21f, .92f, 0), .06f, .11f, bone, 0f, new Vector3(0, 0, -1.1f));
        Crystal(rig.WeaponR, new Vector3(0, 1.23f, 0), .06f, .11f, bone, 0f);
        Crystal(rig.WeaponR, new Vector3(0, 1.0f, -.20f), .06f, .11f, bone, 0f, new Vector3(1.2f, 0, 0));
        Crystal(rig.WeaponR, new Vector3(0, .92f, .20f), .055f, .10f, bone, 0f, new Vector3(-1.2f, 0, 0));
        Cyl(rig.WeaponR, new Vector3(0, .66f, 0), .095f, .075f, gold, 6, 1f, true);
        Crystal(rig.WeaponR, new Vector3(.0f, .93f, -.215f), .042f, .115f, FacetedPalette.GlowAmber, 2.4f);
        Crystal(rig.WeaponR, new Vector3(.13f, .42f, -.035f), .036f, .085f, bone, 0f, new Vector3(.3f, 0, -.2f));
        Cyl(rig.WeaponR, new Vector3(.09f, .47f, -.02f), .037f, .018f, gold, 8, 1f, true, 0f, new Vector3(Mathf.Pi * .5f, 0, 0));
        BakeRig(rig);
        return rig;
    }

    // ===== СПЕКАНИЕ ФАСЕТОК (оптимизация: один-три меша на сустав вместо десятков) =====

    private sealed class RawMeshData
    {
        public readonly List<Vector3> Verts = new();
        public readonly List<Vector3> Normals = new();
        public readonly List<int[]> Triangles = new();
    }

    private static readonly Dictionary<Mesh, RawMeshData> RawMeshCache = new();
    private static readonly StandardMaterial3D[] BakedMaterials = new StandardMaterial3D[3];

    private static StandardMaterial3D BakedMaterial(int kind)
    {
        if (BakedMaterials[kind] != null) return BakedMaterials[kind];
        var mat = new StandardMaterial3D
        {
            CullMode = BaseMaterial3D.CullModeEnum.Disabled,
            VertexColorUseAsAlbedo = true,
            Roughness = 0.58f,
            MetallicSpecular = 0.55f,
            Metallic = 0f,
        };
        if (kind == 1)
        {
            mat.Metallic = 0.56f;
            mat.Roughness = 0.40f;
        }
        else if (kind == 2)
        {
            mat.ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded;
        }
        BakedMaterials[kind] = mat;
        return mat;
    }

    private static RawMeshData GetRawMesh(Mesh mesh)
    {
        if (RawMeshCache.TryGetValue(mesh, out RawMeshData cached)) return cached;
        var data = new RawMeshData();
        int surfaces = mesh.GetSurfaceCount();
        for (int s = 0; s < surfaces; s++)
        {
            Godot.Collections.Array arrays = mesh.SurfaceGetArrays(s);
            Vector3[] verts = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            Vector3[] normals = arrays[(int)Mesh.ArrayType.Normal].AsVector3Array();
            int baseIndex = data.Verts.Count;
            for (int i = 0; i < verts.Length; i++)
            {
                data.Verts.Add(verts[i]);
                data.Normals.Add(i < normals.Length ? normals[i] : Vector3.Up);
            }
            Variant idxVar = arrays[(int)Mesh.ArrayType.Index];
            if (idxVar.VariantType != Variant.Type.Nil)
            {
                int[] idx = idxVar.AsInt32Array();
                for (int i = 0; i + 2 < idx.Length; i += 3)
                {
                    data.Triangles.Add(new[] { baseIndex + idx[i], baseIndex + idx[i + 1], baseIndex + idx[i + 2] });
                }
            }
            else
            {
                for (int i = 0; i + 2 < verts.Length; i += 3)
                {
                    data.Triangles.Add(new[] { baseIndex + i, baseIndex + i + 1, baseIndex + i + 2 });
                }
            }
        }
        RawMeshCache[mesh] = data;
        return data;
    }

    private static void BakeNode(Node3D node, CharacterRig rig, HashSet<Node> skip)
    {
        BakeMeshesOf(node, skip);
        var children = new List<Node3D>();
        foreach (Node child in node.GetChildren())
        {
            if (child is MeshInstance3D) continue;
            if (child is Node3D n3 && !skip.Contains(n3)) children.Add(n3);
        }
        foreach (Node3D child in children) BakeNode(child, rig, skip);
    }

    private static void BakeMeshesOf(Node3D joint, HashSet<Node> skip)
    {
        var parts = new List<MeshInstance3D>();
        foreach (Node child in joint.GetChildren())
        {
            if (child is MeshInstance3D mi && mi.Mesh != null && !skip.Contains(mi)) parts.Add(mi);
        }
        if (parts.Count < 2) return;

        var groupVerts = new List<Vector3>[3];
        var groupNormals = new List<Vector3>[3];
        var groupColors = new List<Color>[3];
        for (int g = 0; g < 3; g++)
        {
            groupVerts[g] = new List<Vector3>();
            groupNormals[g] = new List<Vector3>();
            groupColors[g] = new List<Color>();
        }

        foreach (MeshInstance3D part in parts)
        {
            RawMeshData raw = GetRawMesh(part.Mesh);
            Transform3D xform = part.Transform;
            Basis basis = xform.Basis;
            Basis normalBasis = basis.Inverse().Transposed();
            StandardMaterial3D mat = part.MaterialOverride as StandardMaterial3D;
            int kind = 0;
            Color color = Colors.White;
            if (mat != null)
            {
                color = mat.AlbedoColor;
                if (mat.EmissionEnabled && mat.EmissionEnergyMultiplier > 0.01f)
                {
                    kind = 2;
                    color = color.Lightened(0.10f);
                }
                else if (mat.Metallic > 0.05f)
                {
                    kind = 1;
                }
            }
            List<Vector3> gv = groupVerts[kind];
            List<Vector3> gn = groupNormals[kind];
            List<Color> gc = groupColors[kind];
            foreach (int[] tri in raw.Triangles)
            {
                for (int k = 0; k < 3; k++)
                {
                    int vi = tri[k];
                    gv.Add(xform * raw.Verts[vi]);
                    Vector3 n = normalBasis * raw.Normals[vi];
                    gn.Add(n.LengthSquared() > 1e-8f ? n.Normalized() : Vector3.Up);
                    gc.Add(color);
                }
            }
        }

        for (int g = 0; g < 3; g++)
        {
            if (groupVerts[g].Count == 0) continue;
            var arrays = new Godot.Collections.Array();
            arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex] = groupVerts[g].ToArray();
            arrays[(int)Mesh.ArrayType.Normal] = groupNormals[g].ToArray();
            arrays[(int)Mesh.ArrayType.Color] = groupColors[g].ToArray();
            var merged = new ArrayMesh();
            merged.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
            var instance = new MeshInstance3D
            {
                Name = "Baked" + g,
                Mesh = merged,
                MaterialOverride = BakedMaterial(g),
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            };
            joint.AddChild(instance);
        }
        foreach (MeshInstance3D part in parts)
        {
            joint.RemoveChild(part);
            part.QueueFree();
        }
    }

    /// <summary>Объединяет фасетки каждого сустава в 1–3 меша (обычные/металл/свечение) для производительности.</summary>
    public static void BakeRig(CharacterRig rig)
    {
        if (rig?.Root == null) return;
        var skip = new HashSet<Node>();
        if (rig.WeaponL != null) skip.Add(rig.WeaponL);
        if (rig.WeaponShaft != null) skip.Add(rig.WeaponShaft);
        if (rig.WeaponHead != null) skip.Add(rig.WeaponHead);
        foreach (MeshInstance3D eye in rig.EyeMeshes)
        {
            if (eye != null) skip.Add(eye);
        }
        BakeNode(rig.Root, rig, skip);
    }

    // ===== КАПИТАНЫ, ВРАГИ, ТЕНИ =====

    private static Color EyeColorFor(CaptainState captain)
    {
        if (captain.HasAdaptation(AdaptationType.FireWard)) return FacetedPalette.C("#ff7a2f");
        if (captain.HasAdaptation(AdaptationType.SpiritWard)) return FacetedPalette.C("#8fe0c8");
        if (captain.HasAdaptation(AdaptationType.StoneThroat)) return FacetedPalette.C("#b8b8b0");
        if (captain.HasAdaptation(AdaptationType.PhantomStep)) return FacetedPalette.C("#c9a6ff");
        if (captain.HasAdaptation(AdaptationType.ConsecratedBlood)) return FacetedPalette.C("#fff2b0");
        if (captain.HasAdaptation(AdaptationType.RuneDeaf)) return FacetedPalette.C("#9fa8b8");
        return FacetedPalette.C("#ffcf4a");
    }

    public static CharacterRig BuildCaptain(Node3D parent, CaptainState captain)
    {
        parent.Scale = Vector3.One * (captain.IsWarlord ? 1.2f : 1.14f);
        CharacterRig rig;
        switch (captain.Archetype)
        {
            case CaptainArchetype.Knight: rig = BuildKnight(parent, captain.IsWarlord); break;
            case CaptainArchetype.Duelist: rig = BuildDuelist(parent); break;
            case CaptainArchetype.Ranger: rig = BuildRanger(parent); break;
            case CaptainArchetype.Mage: rig = BuildMage(parent); break;
            default: rig = BuildPriest(parent); break;
        }
        Color eye = EyeColorFor(captain);
        rig.SetEyes(eye);
        AddCaptainExtras(rig, captain, eye);
        rig.SetPortraitPose();
        BakeRig(rig);
        return rig;
    }

    private static void AddCaptainExtras(CharacterRig rig, CaptainState captain, Color eye)
    {
        if (captain.Rank >= 2)
        {
            Crystal(rig.Head, new Vector3(0, .40f, .03f), .055f, .10f, FacetedPalette.Gold, 0f);
            if (captain.Rank >= 3)
            {
                Crystal(rig.Head, new Vector3(.075f, .37f, .03f), .035f, .075f, FacetedPalette.Gold, 0f, new Vector3(0, 0, -.35f));
                Crystal(rig.Head, new Vector3(-.075f, .37f, .03f), .035f, .075f, FacetedPalette.Gold, 0f, new Vector3(0, 0, .35f));
                Ico(rig.Chest, new Vector3(.27f, .38f, 0f), new Vector3(.085f, .08f, .085f), FacetedPalette.Gold, 1, true);
                Ico(rig.Chest, new Vector3(-.27f, .38f, 0f), new Vector3(.085f, .08f, .085f), FacetedPalette.Gold, 1, true);
            }
        }
        if (captain.ScarLevel > 0)
        {
            Box(rig.Head, new Vector3(.045f, .11f, -.168f), new Vector3(.028f, .12f, .022f), FacetedPalette.C("#7a2626"), rot: new Vector3(0, 0, .55f));
        }
        if (captain.Adaptations.Count > 0)
        {
            Cyl(rig.Root, new Vector3(0, .035f, 0), .64f, .025f, eye, 16, 1f, false, 1.6f);
        }
        if (captain.IsWarlord)
        {
            // Корона Верховного/полководца: золотой обруч и зубцы.
            Cyl(rig.Head, new Vector3(0, .31f, .02f), .17f, .065f, FacetedPalette.Gold, 8, 1f);
            for (int i = 0; i < 5; i++)
            {
                float a = i * Mathf.Tau / 5f;
                Crystal(rig.Head, new Vector3(Mathf.Cos(a) * .145f, .39f, .02f + Mathf.Sin(a) * .12f), .035f, .085f, FacetedPalette.Gold, 0f, new Vector3(0, 0, -Mathf.Cos(a) * .25f));
            }
            Crystal(rig.Head, new Vector3(0, .345f, -.155f), .045f, .06f, eye, 2.3f);
            Box(rig.Chest, new Vector3(0, .04f, .27f), new Vector3(.62f, .92f, .055f), FacetedPalette.C("#2c3340"));
            Box(rig.Chest, new Vector3(0, .035f, .30f), new Vector3(.10f, .90f, .035f), FacetedPalette.Gold);
        }
    }

    public static CharacterRig BuildEnemy(Node3D parent, EnemyArchetypeDef def)
    {
        parent.Scale = Vector3.One * 1.03f;
        Color accent = Palette.Hex(def.ColorHex);
        CharacterRig rig;
        switch (def.Id)
        {
            case "shieldman": rig = BuildShieldman(parent, accent); break;
            case "spearman": rig = BuildSpearman(parent, accent); break;
            case "archer": rig = BuildArcher(parent, accent); break;
            case "netter": rig = BuildNetter(parent, accent); break;
            case "acolyte": rig = BuildAcolyte(parent, accent); break;
            case "fanatic": rig = BuildFanatic(parent, accent); break;
            default: rig = BuildWoodcutter(parent, accent); break;
        }
        rig.SetPortraitPose();
        BakeRig(rig);
        return rig;
    }

    public static CharacterRig BuildShadow(Node3D parent)
    {
        parent.Scale = Vector3.One * 1.14f;
        CharacterRig rig = CharacterRig.CreateHuman(parent, RigRole.Duelist);
        AddTorsoBase(rig, FacetedPalette.Shadow, FacetedPalette.ShadowDark, FacetedPalette.Shadow, false, 1.0f);
        AddHumanLegs(rig, FacetedPalette.Shadow, FacetedPalette.Shadow, FacetedPalette.ShadowDark, FacetedPalette.ShadowDark, FacetedPalette.Shadow, FacetedPalette.Shadow, false, 1.0f);
        AddHumanArms(rig, FacetedPalette.Shadow, FacetedPalette.Shadow, FacetedPalette.ShadowDark, FacetedPalette.Shadow, FacetedPalette.ShadowDark, false, FacetedPalette.ShadowDark, false, false, 1.0f);
        Box(rig.Chest, new Vector3(0, .05f, .18f), new Vector3(.62f, 1.0f, .06f), FacetedPalette.ShadowDark);
        Ico(rig.Head, new Vector3(0, .14f, .03f), new Vector3(.19f, .21f, .22f), FacetedPalette.ShadowDark);
        Ico(rig.Head, new Vector3(0, .10f, -.03f), new Vector3(.125f, .15f, .13f), FacetedPalette.Shadow);
        Ico(rig.Head, new Vector3(0, .34f, .03f), new Vector3(.15f, .10f, .15f), FacetedPalette.ShadowDark);
        Ico(rig.Head, new Vector3(-.045f, .12f, -.155f), new Vector3(.022f, .014f, .012f), FacetedPalette.C("#2a3446"), 1, false, 1.2f);
        Ico(rig.Head, new Vector3(.045f, .12f, -.155f), new Vector3(.022f, .014f, .012f), FacetedPalette.C("#2a3446"), 1, false, 1.2f);
        rig.SetPortraitPose();
        BakeRig(rig);
        return rig;
    }
}
