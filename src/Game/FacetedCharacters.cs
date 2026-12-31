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

    private const string MetaTexKind = "ctk";

    private static MeshInstance3D Attach(Node3D parent, Mesh mesh, Vector3 pos, Vector3 scale, Vector3 rot, Color color, bool metal = false, float emission = 0f, CharTexKind kind = CharTexKind.Auto)
    {
        bool glow = emission > 0f;
        StandardMaterial3D mat = glow ? FacetedPalette.Glow(color, emission) : metal ? FacetedPalette.Metal(color) : FacetedPalette.Mat(color);
        var mi = new MeshInstance3D
        {
            Mesh = mesh,
            MaterialOverride = mat,
            Position = pos,
            Scale = scale,
            Rotation = rot,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        if (!glow) mi.SetMeta(MetaTexKind, (int)CharacterTextures.Resolve(color, metal, kind));
        parent.AddChild(mi);
        return mi;
    }

    private static MeshInstance3D Ico(Node3D parent, Vector3 pos, Vector3 scale, Color color, int subdiv = 1, bool metal = false, float emission = 0f, Vector3 rot = default, CharTexKind kind = CharTexKind.Auto)
    {
        return Attach(parent, FacetedMeshes.Ico(subdiv), pos, scale, rot, color, metal, emission, kind);
    }

    private static MeshInstance3D Box(Node3D parent, Vector3 pos, Vector3 size, Color color, bool metal = false, float emission = 0f, Vector3 rot = default, CharTexKind kind = CharTexKind.Auto)
    {
        return Attach(parent, FacetedMeshes.Box, pos, size, rot, color, metal, emission, kind);
    }

    private static MeshInstance3D Cyl(Node3D parent, Vector3 pos, float radius, float height, Color color, int sides = 6, float topRatio = 1f, bool metal = false, float emission = 0f, Vector3 rot = default, CharTexKind kind = CharTexKind.Auto)
    {
        return Attach(parent, FacetedMeshes.Cylinder(sides, topRatio), pos, new Vector3(radius, height, radius), rot, color, metal, emission, kind);
    }

    private static MeshInstance3D Cone(Node3D parent, Vector3 pos, float radius, float height, Color color, int sides = 6, bool metal = false, float emission = 0f, Vector3 rot = default, CharTexKind kind = CharTexKind.Auto)
    {
        return Attach(parent, FacetedMeshes.Cylinder(sides, 0f), pos, new Vector3(radius, height, radius), rot, color, metal, emission, kind);
    }

    private static MeshInstance3D Crystal(Node3D parent, Vector3 pos, float radius, float halfHeight, Color color, float emission = 1.8f, Vector3 rot = default, CharTexKind kind = CharTexKind.Auto)
    {
        return Attach(parent, FacetedMeshes.Crystal(), pos, new Vector3(radius, halfHeight, radius), rot, color, !(emission > 0f), emission, kind);
    }

    /// <summary>Публичное крепление фасетки к произвольному узлу (используется экипировкой тролля).</summary>
    public static MeshInstance3D Equip(Node3D parent, Mesh mesh, Vector3 pos, Vector3 scale, Color color, bool metal = false, float emission = 0f, Vector3 rot = default, CharTexKind kind = CharTexKind.Auto)
    {
        return Attach(parent, mesh, pos, scale, rot, color, metal, emission, kind);
    }

    private static MeshInstance3D RingBlade(Node3D parent, Vector3 pos, float radius, float thickness, Color color, bool metal = true, int sides = 10, Vector3 rot = default, CharTexKind kind = CharTexKind.Auto)
    {
        // Плоское кольцо-диск (щит, медальон, пряжка): ось цилиндра — вдоль Z после поворота X=90°.
        return Cyl(parent, pos, radius, thickness, color, sides, 1f, metal, 0f, rot, kind);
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

        const CharTexKind tk = CharTexKind.SkinTroll;
        const CharTexKind mk = CharTexKind.Moss;
        const CharTexKind bk = CharTexKind.Bone;
        // Таз и живот.
        Ico(rig.Pelvis, new Vector3(0, 0f, 0f), new Vector3(.40f, .30f, .30f), dark, 1, kind: tk);
        Ico(rig.Spine, new Vector3(0, .10f, -.04f), new Vector3(.46f, .37f, .37f), skin, 1, kind: tk);
        Ico(rig.Spine, new Vector3(0, .02f, -.27f), new Vector3(.32f, .26f, .20f), belly, 1, kind: tk);
        Ico(rig.Spine, new Vector3(0, .20f, -.24f), new Vector3(.26f, .14f, .15f), skin, 0, kind: tk);
        // Складки живота и старые шрамы.
        for (int i = 0; i < 3; i++)
        {
            Box(rig.Spine, new Vector3(0, -.07f - i * .065f, -.335f + i * .022f), new Vector3(.26f - i * .035f, .022f, .035f), dark, rot: new Vector3(-.12f, 0, 0), kind: tk);
        }
        Box(rig.Chest, new Vector3(.17f, .15f, -.215f), new Vector3(.035f, .20f, .03f), dark, rot: new Vector3(0, 0, -.55f), kind: tk);
        Box(rig.Chest, new Vector3(.15f, .10f, -.225f), new Vector3(.028f, .15f, .03f), dark, rot: new Vector3(0, 0, -.45f), kind: tk);

        // Грудь, плечевой пояс, горб.
        Ico(rig.Chest, new Vector3(0, .10f, .02f), new Vector3(.55f, .36f, .36f), skin, 1, kind: tk);
        Ico(rig.Chest, new Vector3(-.22f, .07f, -.22f), new Vector3(.23f, .19f, .15f), skin, 1, kind: tk);
        Ico(rig.Chest, new Vector3(.22f, .07f, -.22f), new Vector3(.23f, .19f, .15f), skin, 1, kind: tk);
        Ico(rig.Chest, new Vector3(0, .23f, .20f), new Vector3(.40f, .25f, .26f), dark, 1, kind: tk);
        Ico(rig.Chest, new Vector3(-.29f, .29f, .01f), new Vector3(.25f, .19f, .22f), skin, 1, kind: tk);
        Ico(rig.Chest, new Vector3(.29f, .29f, .01f), new Vector3(.25f, .19f, .22f), skin, 1, kind: tk);
        // Костяные наросты-шипы на плечах и вдоль хребта.
        for (int i = -1; i <= 1; i += 2)
        {
            float sx = i;
            Crystal(rig.Chest, new Vector3(sx * .27f, .40f, .03f), .08f, .17f, bone, 0f, new Vector3(0, 0, -sx * .42f), bk);
            Crystal(rig.Chest, new Vector3(sx * .40f, .33f, -.02f), .062f, .13f, bone, 0f, new Vector3(.1f, 0, -sx * .95f), bk);
            Crystal(rig.Chest, new Vector3(sx * .36f, .30f, .18f), .055f, .12f, bone, 0f, new Vector3(-.35f, 0, -sx * .75f), bk);
            Ico(rig.Chest, new Vector3(sx * .27f, .39f, .03f), new Vector3(.085f, .06f, .085f), dark, 0, kind: tk);
            // Ремень-портупея через плечо с костяной бляшкой.
            Box(rig.Chest, new Vector3(sx * .22f, .23f, -.15f), new Vector3(.055f, .028f, .20f), leather, rot: new Vector3(0, 0, sx * .10f));
        }
        for (int k = 0; k < 4; k++)
        {
            float t = k / 3f;
            Vector3 p = new Vector3(0, .22f + t * .25f, .17f + Mathf.Sin(t * Mathf.Pi) * .14f);
            Crystal(rig.Chest, p, .06f - t * .012f, .11f, bone, 0f, new Vector3(-.55f, 0, 0), bk);
        }
        // Позвоночные пластины и шрам на боку.
        Box(rig.Chest, new Vector3(-.26f, .04f, -.13f), new Vector3(.026f, .20f, .03f), dark, rot: new Vector3(0, 0, .35f), kind: tk);
        // Мох и грибы на горбу и плечах.
        Ico(rig.Chest, new Vector3(-.18f, .35f, .28f), new Vector3(.20f, .10f, .16f), moss, 0, kind: mk);
        Ico(rig.Chest, new Vector3(.11f, .38f, .26f), new Vector3(.22f, .09f, .15f), moss, 0, kind: mk);
        Ico(rig.Chest, new Vector3(.34f, .30f, .18f), new Vector3(.14f, .09f, .14f), moss, 0, kind: mk);
        Ico(rig.Chest, new Vector3(-.37f, .11f, .17f), new Vector3(.15f, .10f, .14f), moss, 0, kind: mk);
        Ico(rig.Chest, new Vector3(-.30f, .27f, -.10f), new Vector3(.12f, .06f, .10f), moss, 0, kind: mk);
        for (int i = 0; i < 4; i++)
        {
            Vector3 p = i == 0 ? new Vector3(-.24f, .43f, .30f) : i == 1 ? new Vector3(.19f, .43f, .22f) : i == 2 ? new Vector3(-.42f, .20f, .22f) : new Vector3(.35f, .33f, .20f);
            Cyl(rig.Chest, p + new Vector3(0, .045f, 0), .022f, .09f, bone, 6, 1f, kind: bk);
            Ico(rig.Chest, p + new Vector3(0, .095f, 0), new Vector3(.085f, .05f, .085f) * (i == 2 ? .8f : 1f), FacetedPalette.DuelistAccent, 1, kind: CharTexKind.Cloth);
        }
        // Ремни через грудь и живот, бляха.
        Box(rig.Spine, new Vector3(-.03f, .11f, -.34f), new Vector3(.12f, .58f, .035f), leatherDark, rot: new Vector3(0, 0, .65f));
        Box(rig.Spine, new Vector3(.02f, .10f, -.345f), new Vector3(.06f, .55f, .03f), leather, rot: new Vector3(0, 0, -.55f));
        Ico(rig.Spine, new Vector3(.0f, .11f, -.375f), new Vector3(.085f, .085f, .035f), gold, 1, true);
        // Ожерелье из клыков с центральным черепом-трофеем.
        for (int i = 0; i < 5; i++)
        {
            float x = (i - 2) * .105f;
            Crystal(rig.Chest, new Vector3(x, .29f - Mathf.Abs(x) * .25f, -.345f), .035f, .085f, bone, 0f, new Vector3(0, 0, -x * .9f), bk);
        }
        Ico(rig.Chest, new Vector3(0, .245f, -.375f), new Vector3(.062f, .072f, .05f), bone, 0, kind: bk);
        Ico(rig.Chest, new Vector3(-.024f, .255f, -.412f), new Vector3(.017f, .019f, .014f), FacetedPalette.LeatherDark, 0);
        Ico(rig.Chest, new Vector3(.024f, .255f, -.412f), new Vector3(.017f, .019f, .014f), FacetedPalette.LeatherDark, 0);
        Box(rig.Chest, new Vector3(0, .205f, -.39f), new Vector3(.065f, .022f, .03f), bone, kind: bk);
        Cyl(rig.Chest, new Vector3(0, .345f, -.30f), .30f, .035f, leather, 10, 1f, rot: new Vector3(Mathf.Pi * .42f, 0, 0));
        // Светящиеся руны на горбе, груди и плече.
        Crystal(rig.Chest, new Vector3(.02f, .18f, .48f), .045f, .11f, FacetedPalette.GlowCyan, 2.6f, new Vector3(.25f, 0, .2f));
        Crystal(rig.Chest, new Vector3(.10f, .36f, .36f), .035f, .085f, FacetedPalette.GlowCyan, 2.4f, new Vector3(.3f, 0, -.5f));
        Crystal(rig.Chest, new Vector3(.28f, .13f, -.37f), .035f, .09f, FacetedPalette.GlowCyan, 2.4f, new Vector3(.2f, 0, .45f));
        Crystal(rig.Chest, new Vector3(-.31f, .18f, -.285f), .028f, .075f, FacetedPalette.GlowCyan, 2.3f, new Vector3(.15f, 0, -.35f));

        // Шея: толстая, с видимыми складками.
        Cyl(rig.Neck, new Vector3(0, .01f, 0), .215f, .20f, skin, 8, .88f, kind: tk);
        Ico(rig.Neck, new Vector3(0, .02f, -.01f), new Vector3(.245f, .16f, .225f), skin, 1, kind: tk);
        Cyl(rig.Chest, new Vector3(0, .36f, 0), .24f, .045f, dark, 8, 1f, kind: tk);
        Cyl(rig.Neck, new Vector3(0, .065f, 0), .21f, .035f, dark, 8, 1f, kind: tk);

        // Голова.
        Ico(rig.Head, new Vector3(0, .10f, -.02f), new Vector3(.29f, .255f, .27f), skin, 1, kind: tk);
        Ico(rig.Head, new Vector3(0, .025f, -.14f), new Vector3(.23f, .17f, .19f), belly, 1, kind: tk);
        Ico(rig.Head, new Vector3(0, .085f, -.255f), new Vector3(.17f, .10f, .12f), dark, 1, kind: tk);
        Ico(rig.Head, new Vector3(0, .115f, -.345f), new Vector3(.09f, .07f, .075f), dark, 1, kind: tk);
        // Тяжёлая нижняя челюсть и брыла.
        Box(rig.Head, new Vector3(0, -.02f, -.30f), new Vector3(.23f, .055f, .13f), dark, rot: new Vector3(-.08f, 0, 0), kind: tk);
        Ico(rig.Head, new Vector3(-.15f, .025f, -.27f), new Vector3(.07f, .06f, .07f), skin, 0, kind: tk);
        Ico(rig.Head, new Vector3(.15f, .025f, -.27f), new Vector3(.07f, .06f, .07f), skin, 0, kind: tk);
        Ico(rig.Head, new Vector3(-.04f, .085f, -.40f), new Vector3(.028f, .026f, .022f), FacetedPalette.LeatherDark, 0);
        Ico(rig.Head, new Vector3(.04f, .085f, -.40f), new Vector3(.028f, .026f, .022f), FacetedPalette.LeatherDark, 0);
        // Надбровные валики, роговые наросты на лбу и скулах.
        Ico(rig.Head, new Vector3(-.115f, .178f, -.285f), new Vector3(.105f, .052f, .07f), skin, 1, kind: tk);
        Ico(rig.Head, new Vector3(.115f, .178f, -.285f), new Vector3(.105f, .052f, .07f), skin, 1, kind: tk);
        Ico(rig.Head, new Vector3(0, .195f, -.30f), new Vector3(.07f, .045f, .055f), dark, 1, kind: tk);
        Crystal(rig.Head, new Vector3(-.14f, .295f, -.02f), .05f, .11f, bone, 0f, new Vector3(.15f, 0, .55f), bk);
        Crystal(rig.Head, new Vector3(.14f, .295f, -.02f), .05f, .11f, bone, 0f, new Vector3(.15f, 0, -.55f), bk);
        Crystal(rig.Head, new Vector3(0, .335f, .03f), .045f, .095f, bone, 0f, new Vector3(-.2f, 0, 0), bk);
        for (int i = -1; i <= 1; i += 2)
        {
            float sx = i;
            Ico(rig.Head, new Vector3(sx * .10f, .16f, -.24f), new Vector3(.13f, .062f, .085f), dark, 1, false, 0f, new Vector3(0, 0, sx * .22f), tk);
            Ico(rig.Head, new Vector3(sx * .10f, .12f, -.31f), new Vector3(.06f, .048f, .035f), dark, 1, kind: tk);
            MeshInstance3D eye = Ico(rig.Head, new Vector3(sx * .10f, .124f, -.345f), new Vector3(.047f, .037f, .026f), FacetedPalette.Eye, 1, false, 2.6f);
            rig.EyeMeshes.Add(eye);
            Ico(rig.Head, new Vector3(sx * .10f, .124f, -.368f), new Vector3(.014f, .024f, .010f), FacetedPalette.LeatherDark, 0);
            // Клыки и малые зубы.
            Crystal(rig.Head, new Vector3(sx * .148f, .035f, -.33f), .058f, .15f, bone, 0f, new Vector3(-.08f, 0, -sx * .16f), bk);
            Crystal(rig.Head, new Vector3(sx * .065f, .005f, -.36f), .032f, .062f, bone, 0f, new Vector3(-.06f, 0, -sx * .05f), bk);
            Crystal(rig.Head, new Vector3(sx * .112f, -.005f, -.335f), .034f, .085f, bone, 0f, new Vector3(.08f, 0, -sx * .22f), bk);
            // Уши-лопухи.
            Cone(rig.Head, new Vector3(sx * .35f, .15f, -.02f), .105f, .30f, skin, 5, rot: new Vector3(0, 0, -sx * Mathf.Pi * .5f), kind: tk);
            Cone(rig.Head, new Vector3(sx * .37f, .14f, -.04f), .052f, .20f, dark, 4, rot: new Vector3(0, 0, -sx * Mathf.Pi * .5f), kind: tk);
            Ico(rig.Head, new Vector3(sx * .24f, .03f, -.18f), new Vector3(.045f, .036f, .04f), belly, 0, kind: tk);
            Ico(rig.Head, new Vector3(sx * .205f, .065f, -.21f), new Vector3(.024f, .024f, .025f), dark, 0, kind: tk);
            // Костяной шип на скуле и бровный рог.
            Crystal(rig.Head, new Vector3(sx * .20f, .15f, -.16f), .032f, .085f, bone, 0f, new Vector3(-.2f, 0, -sx * .85f), bk);
            // Серьги-кольца (по две на ухе).
            Cyl(rig.Head, new Vector3(sx * .40f, .07f, -.07f), .038f, .014f, gold, 8, 1f, true, 0f, new Vector3(Mathf.Pi * .5f, 0, 0));
            Cyl(rig.Head, new Vector3(sx * .385f, .015f, -.10f), .028f, .011f, gold, 8, 1f, true, 0f, new Vector3(Mathf.Pi * .5f, 0, 0));
        }
        // Зубы нижней челюсти.
        for (int i = -2; i <= 2; i++)
        {
            Crystal(rig.Head, new Vector3(i * .043f, -.015f, -.362f + Mathf.Abs(i) * .012f), .018f, .042f, bone, 0f, new Vector3(.05f, 0, 0), bk);
        }
        Ico(rig.Head, new Vector3(-.135f, .10f, -.395f), new Vector3(.022f, .022f, .02f), FacetedPalette.GlowAmber, 0, false, 2.8f);
        Ico(rig.Head, new Vector3(.135f, .10f, -.395f), new Vector3(.022f, .022f, .02f), FacetedPalette.GlowAmber, 0, false, 2.8f);
        // Шишки, бородавки, шрам, кольцо в носу.
        Ico(rig.Head, new Vector3(.11f, .235f, -.13f), new Vector3(.035f, .028f, .03f), belly, 0, kind: tk);
        Ico(rig.Head, new Vector3(-.05f, .245f, -.12f), new Vector3(.028f, .024f, .025f), belly, 0, kind: tk);
        Box(rig.Head, new Vector3(.16f, .18f, -.245f), new Vector3(.035f, .17f, .025f), dark, rot: new Vector3(.1f, .2f, .35f), kind: tk);
        Box(rig.Head, new Vector3(-.10f, .07f, -.335f), new Vector3(.025f, .11f, .02f), dark, rot: new Vector3(0, 0, -.4f), kind: tk);
        Cyl(rig.Head, new Vector3(0, .028f, -.405f), .052f, .02f, gold, 10, 1f, true, 0f, new Vector3(Mathf.Pi * .5f, 0, 0));
        // Мох и «хвост» на макушке + моховая борода.
        Ico(rig.Head, new Vector3(-.12f, .294f, .01f), new Vector3(.12f, .08f, .11f), moss, 0, kind: mk);
        Ico(rig.Head, new Vector3(.02f, .31f, .04f), new Vector3(.14f, .085f, .13f), moss, 0, kind: mk);
        Ico(rig.Head, new Vector3(.14f, .29f, .01f), new Vector3(.10f, .075f, .10f), moss, 0, kind: mk);
        Ico(rig.Head, new Vector3(-.03f, .235f, .17f), new Vector3(.13f, .09f, .10f), moss, 0, kind: mk);
        Crystal(rig.Head, new Vector3(0, -.13f, -.25f), .075f, .14f, moss, 0f, new Vector3(.18f, 0, 0), mk);
        Crystal(rig.Head, new Vector3(-.09f, -.10f, -.23f), .058f, .12f, moss, 0f, new Vector3(.12f, 0, .16f), mk);
        Crystal(rig.Head, new Vector3(.09f, -.10f, -.23f), .058f, .12f, moss, 0f, new Vector3(.12f, 0, -.16f), mk);
        Crystal(rig.Head, new Vector3(.03f, -.19f, -.24f), .045f, .10f, dark, 0f, new Vector3(.2f, 0, -.1f), mk);
        // Грибок на плече.
        Cyl(rig.Chest, new Vector3(-.25f, .44f, .30f), .02f, .08f, bone, 6, 1f, kind: bk);
        Ico(rig.Chest, new Vector3(-.25f, .49f, .30f), new Vector3(.07f, .04f, .07f), FacetedPalette.C("#c8553d"), 1, kind: CharTexKind.Cloth);

        // Руки и кисти.
        for (int i = -1; i <= 1; i += 2)
        {
            bool left = i < 0;
            Node3D arm = left ? rig.ArmL : rig.ArmR;
            Node3D fore = left ? rig.ForeL : rig.ForeR;
            Node3D hand = left ? rig.HandL : rig.HandR;
            Ico(arm, new Vector3(0, .02f, 0), new Vector3(.235f, .22f, .22f), skin, 1, kind: tk);
            Cyl(arm, new Vector3(0, -.21f, 0), .17f, .42f, skin, 8, .82f, kind: tk);
            Cyl(arm, new Vector3(0, -.06f, 0), .18f, .045f, dark, 8, 1f, kind: tk);
            Ico(arm, new Vector3(i * .08f, .11f, -.12f), new Vector3(.06f, .055f, .05f), dark, 0, kind: tk);
            // Костяной наплечник с шипами.
            Ico(arm, new Vector3(i * .05f, .09f, .05f), new Vector3(.15f, .08f, .13f), bone, 0, kind: bk);
            Crystal(arm, new Vector3(i * .13f, .19f, .03f), .045f, .10f, bone, 0f, new Vector3(0, 0, -i * .55f), bk);
            Crystal(arm, new Vector3(i * .02f, .19f, .03f), .036f, .08f, bone, 0f, new Vector3(0, 0, -i * .2f), bk);
            Ico(arm, new Vector3(i * .10f, .04f, .10f), new Vector3(.09f, .06f, .09f), moss, 0, kind: mk);
            Ico(fore, new Vector3(0, 0f, 0), new Vector3(.15f, .15f, .15f), dark, 1, kind: tk);
            Cyl(fore, new Vector3(0, -.20f, 0), .14f, .40f, dark, 8, .80f, kind: tk);
            Ico(fore, new Vector3(i * .04f, .01f, -.12f), new Vector3(.10f, .085f, .075f), belly, 0, kind: tk);
            // Костяной локоть-шип.
            Crystal(fore, new Vector3(i * .09f, .02f, .12f), .055f, .12f, bone, 0f, new Vector3(-.35f, 0, -i * .4f), bk);
            // Обмотки предплечья.
            Cyl(fore, new Vector3(0, -.15f, 0), .145f, .05f, leather, 8, 1f, kind: CharTexKind.Leather);
            Cyl(fore, new Vector3(0, -.22f, 0), .137f, .045f, leatherDark, 8, 1f, kind: CharTexKind.Leather);
            Cyl(fore, new Vector3(0, -.29f, 0), .128f, .04f, leather, 8, 1f, kind: CharTexKind.Leather);
            Cyl(fore, new Vector3(0, -.36f, 0), .117f, .035f, leatherDark, 8, 1f, kind: CharTexKind.Leather);
            // Светящиеся руны на плече и предплечье.
            Crystal(arm, new Vector3(i * .12f, -.12f, -.145f), .032f, .085f, FacetedPalette.GlowCyan, 2.4f, new Vector3(.1f, 0, i * .35f));
            Crystal(arm, new Vector3(i * .145f, -.22f, -.12f), .028f, .065f, FacetedPalette.GlowCyan, 2.4f, new Vector3(.1f, 0, -i * .25f));
            Crystal(fore, new Vector3(i * .04f, -.12f, -.135f), .026f, .07f, FacetedPalette.GlowCyan, 2.2f, new Vector3(.1f, 0, i * .3f));
            // Кисть, пальцы и когти.
            Ico(hand, new Vector3(0, -.09f, 0), new Vector3(.135f, .125f, .145f), skin, 1, kind: tk);
            Box(hand, new Vector3(0, -.14f, -.012f), new Vector3(.125f, .04f, .10f), leather, kind: CharTexKind.Leather);
            for (int f = 0; f < 4; f++)
            {
                float ox = (f - 1.5f) * .055f;
                Box(hand, new Vector3(ox, -.20f, -.045f), new Vector3(.048f, .095f, .058f), skin, kind: tk);
                Ico(hand, new Vector3(ox, -.17f, -.07f), new Vector3(.024f, .022f, .02f), dark, 0, kind: tk);
                Crystal(hand, new Vector3(ox, -.27f, -.06f), .028f, .055f, bone, 0f, new Vector3(Mathf.Pi * .95f, 0, 0), bk);
            }
            Box(hand, new Vector3(-i * .11f, -.11f, -.08f), new Vector3(.065f, .07f, .065f), skin, rot: new Vector3(0, 0, -i * .5f), kind: tk);
            Ico(hand, new Vector3(-i * .15f, -.11f, -.105f), new Vector3(.032f, .05f, .045f), skin, 0, kind: tk);
            Crystal(hand, new Vector3(-i * .17f, -.15f, -.12f), .022f, .045f, bone, 0f, new Vector3(Mathf.Pi * .9f, 0, .2f), bk);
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
            Ico(thigh, new Vector3(0, 0f, 0), new Vector3(.205f, .21f, .205f), skin, 1, kind: tk);
            Cyl(thigh, new Vector3(0, -.25f, 0), .20f, .50f, skin, 8, .82f, kind: tk);
            Cyl(thigh, new Vector3(0, -.29f, 0), .178f, .055f, leather, 8, 1f, kind: CharTexKind.Leather);
            Ico(thigh, new Vector3(i * .12f, -.07f, -.11f), new Vector3(.10f, .12f, .06f), leather, 0, kind: CharTexKind.Leather);
            Ico(thigh, new Vector3(i * .125f, -.05f, -.135f), new Vector3(.032f, .036f, .024f), gold, 0, true);
            Ico(shin, new Vector3(0, 0f, 0), new Vector3(.16f, .16f, .16f), dark, 1, kind: tk);
            Ico(shin, new Vector3(0, -.02f, -.105f), new Vector3(.13f, .13f, .09f), belly, 0, kind: tk);
            // Костяная наколенниковая бляха с шипом.
            Ico(shin, new Vector3(0, .005f, -.165f), new Vector3(.085f, .085f, .045f), bone, 0, kind: bk);
            Crystal(shin, new Vector3(0, .085f, -.15f), .038f, .085f, bone, 0f, new Vector3(-.35f, 0, 0), bk);
            Cyl(shin, new Vector3(0, -.23f, 0), .145f, .46f, dark, 8, .80f, kind: tk);
            Cyl(shin, new Vector3(0, -.19f, 0), .16f, .052f, leather, 8, 1f, kind: CharTexKind.Leather);
            Cyl(shin, new Vector3(0, -.27f, 0), .152f, .045f, leatherDark, 8, 1f, kind: CharTexKind.Leather);
            Cyl(shin, new Vector3(0, -.35f, 0), .142f, .04f, leather, 8, 1f, kind: CharTexKind.Leather);
            Cyl(shin, new Vector3(0, -.42f, 0), .136f, .038f, leatherDark, 8, 1f, kind: CharTexKind.Leather);
            Ico(foot, new Vector3(0, -.02f, -.08f), new Vector3(.17f, .10f, .27f), dark, 1, kind: tk);
            Box(foot, new Vector3(0, -.07f, -.08f), new Vector3(.32f, .035f, .50f), leatherDark, kind: CharTexKind.Leather);
            // Пяточная шпора.
            Crystal(foot, new Vector3(0, -.03f, .12f), .05f, .12f, bone, 0f, new Vector3(1.15f, 0, 0), bk);
            for (int t = -1; t <= 1; t++)
            {
                Ico(foot, new Vector3(t * .105f, -.055f, -.31f), new Vector3(.068f, .062f, .10f), skin, 0, kind: tk);
                Crystal(foot, new Vector3(t * .105f, -.055f, -.41f), .045f, .075f, bone, 0f, new Vector3(Mathf.Pi * .42f, 0, 0), bk);
            }
            Ico(foot, new Vector3(i * .165f, -.05f, -.20f), new Vector3(.05f, .05f, .085f), skin, 0, kind: tk);
            Crystal(foot, new Vector3(i * .175f, -.055f, -.29f), .035f, .06f, bone, 0f, new Vector3(Mathf.Pi * .42f, 0, -i * .35f), bk);
        }

        // Пояс, набедренная повязка, сумка и трофеи.
        Cyl(rig.Pelvis, new Vector3(0, .055f, 0), .415f, .09f, leatherDark, 10, 1f, kind: CharTexKind.Leather);
        Cyl(rig.Pelvis, new Vector3(0, .095f, 0), .40f, .035f, leather, 10, 1f, kind: CharTexKind.Leather);
        Ico(rig.Pelvis, new Vector3(0, .055f, -.345f), new Vector3(.105f, .09f, .05f), gold, 1, true);
        // Костяные заклёпки на поясе.
        for (int i = -2; i <= 2; i++)
        {
            float a = i * .52f;
            Ico(rig.Pelvis, new Vector3(Mathf.Sin(a) * .40f, .055f, -Mathf.Cos(a) * .40f), new Vector3(.03f, .034f, .026f), bone, 0, kind: bk);
        }
        Box(rig.Pelvis, new Vector3(0, -.24f, -.30f), new Vector3(.46f, .50f, .065f), leather, kind: CharTexKind.Leather);
        Box(rig.Pelvis, new Vector3(0, -.22f, -.335f), new Vector3(.075f, .44f, .03f), leatherDark, kind: CharTexKind.Leather);
        Box(rig.Pelvis, new Vector3(.15f, -.25f, -.35f), new Vector3(.15f, .25f, .03f), leatherDark, kind: CharTexKind.Leather);
        // Рваные полосы повязки и костяные бусины.
        for (int i = 0; i < 4; i++)
        {
            float ox = (i - 1.5f) * .115f;
            float extra = (i % 2 == 0) ? .07f : .015f;
            Crystal(rig.Pelvis, new Vector3(ox, -.50f - extra * .5f, -.33f + (i % 2) * .015f), .05f, .09f + extra, i % 2 == 0 ? leatherDark : leather, 0f, new Vector3(.05f, 0, ox * .35f), CharTexKind.Leather);
        }
        Box(rig.Pelvis, new Vector3(0, -.22f, .28f), new Vector3(.43f, .46f, .055f), leather, kind: CharTexKind.Leather);
        Box(rig.Pelvis, new Vector3(0, -.47f, -.30f), new Vector3(.48f, .08f, .085f), moss, kind: mk);
        Ico(rig.Pelvis, new Vector3(.34f, -.05f, -.20f), new Vector3(.13f, .15f, .085f), leather, 1, kind: CharTexKind.Leather);
        Ico(rig.Pelvis, new Vector3(.34f, .035f, -.23f), new Vector3(.135f, .065f, .055f), leatherDark, 1, kind: CharTexKind.Leather);
        Ico(rig.Pelvis, new Vector3(.34f, -.045f, -.275f), new Vector3(.03f, .03f, .025f), gold, 0, true);
        // Череп-трофей на левом бедре.
        Ico(rig.Pelvis, new Vector3(-.315f, -.10f, -.26f), new Vector3(.085f, .095f, .07f), bone, 0, kind: bk);
        Ico(rig.Pelvis, new Vector3(-.34f, -.085f, -.31f), new Vector3(.024f, .028f, .018f), FacetedPalette.LeatherDark, 0);
        Ico(rig.Pelvis, new Vector3(-.29f, -.085f, -.31f), new Vector3(.024f, .028f, .018f), FacetedPalette.LeatherDark, 0);
        Box(rig.Pelvis, new Vector3(-.315f, -.165f, -.285f), new Vector3(.095f, .035f, .045f), bone, kind: bk);
        Box(rig.Pelvis, new Vector3(-.315f, .005f, -.28f), new Vector3(.035f, .12f, .03f), leatherDark, rot: new Vector3(0, 0, .2f), kind: CharTexKind.Leather);
        Crystal(rig.Pelvis, new Vector3(-.35f, -.10f, -.25f), .04f, .11f, bone, 0f, new Vector3(.25f, 0, .2f), bk);
        Crystal(rig.Pelvis, new Vector3(-.28f, -.12f, -.26f), .032f, .08f, bone, 0f, new Vector3(.2f, 0, -.1f), bk);
        // Мох на поясе сзади.
        Ico(rig.Pelvis, new Vector3(.18f, .10f, .34f), new Vector3(.16f, .08f, .09f), moss, 0, kind: mk);

        // Дубина в правой руке: длинная рукоять, массивная каменная голова с шипами и рунами.
        rig.WeaponShaft = Cyl(rig.WeaponR, new Vector3(0, .33f, 0), .062f, 1.48f, wood, 6, .9f, kind: CharTexKind.Wood);
        Cyl(rig.WeaponR, new Vector3(0, 0f, 0), .075f, .34f, leatherDark, 6, 1f, kind: CharTexKind.Leather);
        for (int i = 0; i < 4; i++)
        {
            Cyl(rig.WeaponR, new Vector3(0, -.13f + i * .075f, 0), .080f, .036f, i % 2 == 0 ? leather : leatherDark, 6, 1f, kind: CharTexKind.Leather);
        }
        rig.WeaponHead = Ico(rig.WeaponR, new Vector3(0, .92f, -.015f), new Vector3(.21f, .33f, .20f), woodDark, 1, kind: CharTexKind.Wood);
        Ico(rig.WeaponR, new Vector3(-.06f, 1.02f, .05f), new Vector3(.14f, .13f, .13f), moss, 0, kind: mk);
        // Зазубрины и костяные шипы по всей голове дубины.
        Crystal(rig.WeaponR, new Vector3(-.21f, .97f, 0), .06f, .11f, bone, 0f, new Vector3(0, 0, 1.1f), bk);
        Crystal(rig.WeaponR, new Vector3(.21f, .92f, 0), .06f, .11f, bone, 0f, new Vector3(0, 0, -1.1f), bk);
        Crystal(rig.WeaponR, new Vector3(0, 1.23f, 0), .06f, .11f, bone, 0f, default, bk);
        Crystal(rig.WeaponR, new Vector3(0, 1.0f, -.20f), .06f, .11f, bone, 0f, new Vector3(1.2f, 0, 0), bk);
        Crystal(rig.WeaponR, new Vector3(0, .92f, .20f), .055f, .10f, bone, 0f, new Vector3(-1.2f, 0, 0), bk);
        Crystal(rig.WeaponR, new Vector3(-.16f, .82f, -.14f), .045f, .085f, bone, 0f, new Vector3(.8f, 0, .8f), bk);
        Crystal(rig.WeaponR, new Vector3(.15f, 1.10f, .12f), .045f, .085f, bone, 0f, new Vector3(-.7f, 0, -.7f), bk);
        Crystal(rig.WeaponR, new Vector3(.19f, .80f, .08f), .038f, .07f, bone, 0f, new Vector3(-.2f, 0, -1.3f), bk);
        Cyl(rig.WeaponR, new Vector3(0, .66f, 0), .095f, .075f, gold, 6, 1f, true);
        Crystal(rig.WeaponR, new Vector3(.0f, .93f, -.215f), .042f, .115f, FacetedPalette.GlowAmber, 2.4f);
        Crystal(rig.WeaponR, new Vector3(-.10f, .85f, .19f), .032f, .085f, FacetedPalette.GlowAmber, 2.2f, new Vector3(-.6f, 0, .3f));
        Crystal(rig.WeaponR, new Vector3(.13f, .42f, -.035f), .036f, .085f, bone, 0f, new Vector3(.3f, 0, -.2f), bk);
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
    private static readonly Material[] BakedMaterials = new Material[3];

    private static Material BakedMaterial(int kind)
    {
        if (BakedMaterials[kind] != null) return BakedMaterials[kind];
        if (kind == 2)
        {
            // Свечение: без текстуры, плоский яркий цвет (как раньше).
            BakedMaterials[2] = new StandardMaterial3D
            {
                CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                VertexColorUseAsAlbedo = true,
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            };
            return BakedMaterials[2];
        }
        // Обычные и металлические поверхности: трипланарные процедурные текстуры + вершинный цвет.
        BakedMaterials[kind] = CharacterTextures.BakedMaterial(kind == 1);
        return BakedMaterials[kind];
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

        int partIndex = 0;
        int faceCounter = 0;
        foreach (MeshInstance3D part in parts)
        {
            partIndex++;
            RawMeshData raw = GetRawMesh(part.Mesh);
            Transform3D xform = part.Transform;
            Basis basis = xform.Basis;
            Basis normalBasis = basis.Inverse().Transposed();
            StandardMaterial3D mat = part.MaterialOverride as StandardMaterial3D;
            int kind = 0;
            Color color = Colors.White;
            int texKind = (int)CharTexKind.Cloth;
            if (mat != null)
            {
                color = mat.AlbedoColor;
                if (mat.EmissionEnabled && mat.EmissionEnergyMultiplier > 0.01f)
                {
                    kind = 2;
                    color = color.Lightened(0.10f);
                }
                else
                {
                    if (mat.Metallic > 0.05f)
                    {
                        kind = 1;
                        texKind = (int)CharTexKind.Metal;
                    }
                    else if (part.HasMeta(MetaTexKind))
                    {
                        texKind = part.GetMeta(MetaTexKind).AsInt32();
                    }
                    else
                    {
                        texKind = (int)CharacterTextures.Classify(color);
                    }
                }
            }
            List<Vector3> gv = groupVerts[kind];
            List<Vector3> gn = groupNormals[kind];
            List<Color> gc = groupColors[kind];
            foreach (int[] tri in raw.Triangles)
            {
                faceCounter++;
                // Лёгкий разброс яркости/теплоты по каждой грани — «гранёный камень» играет даже на однотонных частях.
                float jitter = 1f;
                float warm = 0f;
                if (kind != 2)
                {
                    uint seedBase = (uint)(faceCounter * 73856093) ^ (uint)(partIndex * 19349663) ^ (uint)(kind * 83492791);
                    uint h1 = (seedBase ^ (seedBase >> 13)) * 1274126177u;
                    h1 ^= h1 >> 16;
                    uint h2 = (h1 * 2246822519u + 3266489917u);
                    h2 ^= h2 >> 13;
                    jitter = 0.92f + (h1 & 0xFFFF) / 65535f * 0.16f;
                    warm = ((h2 & 0xFFFF) / 65535f - 0.5f) * 0.05f;
                }
                Color faceColor = new(
                    Mathf.Clamp(color.R * (jitter + warm), 0f, 1f),
                    Mathf.Clamp(color.G * jitter, 0f, 1f),
                    Mathf.Clamp(color.B * (jitter - warm), 0f, 1f),
                    kind == 2 ? color.A : (texKind + 0.5f) / 16f);
                for (int k = 0; k < 3; k++)
                {
                    int vi = tri[k];
                    gv.Add(xform * raw.Verts[vi]);
                    Vector3 n = normalBasis * raw.Normals[vi];
                    gn.Add(n.LengthSquared() > 1e-8f ? n.Normalized() : Vector3.Up);
                    gc.Add(faceColor);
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
        Color gold = FacetedPalette.Gold;
        if (captain.Rank >= 2)
        {
            // Гребень-корона старшего ранга и золотые заклёпки-цепь на груди.
            Crystal(rig.Head, new Vector3(0, .40f, .03f), .055f, .10f, gold, 0f);
            Crystal(rig.Head, new Vector3(.09f, .36f, .02f), .034f, .075f, gold, 0f, new Vector3(0, 0, -.55f));
            Crystal(rig.Head, new Vector3(-.09f, .36f, .02f), .034f, .075f, gold, 0f, new Vector3(0, 0, .55f));
            for (int i = -2; i <= 2; i++)
            {
                float a = i * .30f;
                Ico(rig.Chest, new Vector3(Mathf.Sin(a) * .22f, .33f - Mathf.Abs(i) * .018f, -.155f + Mathf.Abs(i) * .014f), new Vector3(.028f, .028f, .02f), gold, 0, true);
            }
            // Золотые накладки на плечи.
            Ico(rig.Chest, new Vector3(.275f, .395f, .0f), new Vector3(.062f, .055f, .062f), gold, 1, true);
            Ico(rig.Chest, new Vector3(-.275f, .395f, .0f), new Vector3(.062f, .055f, .062f), gold, 1, true);
            if (captain.Rank >= 3)
            {
                // Командор: парадные «крылья» на плечах и навершия.
                Crystal(rig.Chest, new Vector3(.31f, .44f, .02f), .036f, .095f, gold, 0f, new Vector3(0, 0, -.45f));
                Crystal(rig.Chest, new Vector3(-.31f, .44f, .02f), .036f, .095f, gold, 0f, new Vector3(0, 0, .45f));
                Crystal(rig.Chest, new Vector3(.36f, .38f, .05f), .03f, .075f, gold, 0f, new Vector3(0, 0, -.95f));
                Crystal(rig.Chest, new Vector3(-.36f, .38f, .05f), .03f, .075f, gold, 0f, new Vector3(0, 0, .95f));
                Ico(rig.Chest, new Vector3(0f, .25f, -.195f), new Vector3(.055f, .06f, .028f), gold, 1, true);
                Ico(rig.Chest, new Vector3(0f, .25f, -.22f), new Vector3(.026f, .028f, .018f), eye, 0, false, 1.6f);
            }
        }
        if (captain.ScarLevel > 0)
        {
            Box(rig.Head, new Vector3(.045f, .11f, -.168f), new Vector3(.028f, .12f, .022f), FacetedPalette.C("#7a2626"), rot: new Vector3(0, 0, .55f));
            if (captain.ScarLevel >= 2)
            {
                Box(rig.Head, new Vector3(-.055f, .085f, -.165f), new Vector3(.022f, .085f, .02f), FacetedPalette.C("#8a3030"), rot: new Vector3(0, 0, -.4f));
            }
        }
        if (captain.Adaptations.Count > 0)
        {
            // Кольцо-адаптация под ногами и светящийся амулет-метка на груди.
            Cyl(rig.Root, new Vector3(0, .035f, 0), .64f, .025f, eye, 16, 1f, false, 1.6f);
            RingBlade(rig.Chest, new Vector3(0, .265f, -.20f), .052f, .026f, gold, true, 8, new Vector3(Mathf.Pi * .5f, 0, 0));
            Ico(rig.Chest, new Vector3(0, .265f, -.222f), new Vector3(.03f, .03f, .022f), eye, 0, false, 2.2f);
            for (int sx = -1; sx <= 1; sx += 2)
            {
                Crystal(rig.Chest, new Vector3(sx * .18f, .385f, .03f), .024f, .06f, eye, 2.0f, new Vector3(0, 0, -sx * .35f));
            }
        }
        if (captain.IsWarlord)
        {
            // Корона Верховного/полководца: золотой обруч, зубцы и самоцветы.
            Cyl(rig.Head, new Vector3(0, .31f, .02f), .17f, .065f, gold, 8, 1f);
            Cyl(rig.Head, new Vector3(0, .345f, .02f), .176f, .024f, FacetedPalette.LeatherDark, 8, 1f);
            for (int i = 0; i < 5; i++)
            {
                float a = i * Mathf.Tau / 5f;
                Crystal(rig.Head, new Vector3(Mathf.Cos(a) * .145f, .39f, .02f + Mathf.Sin(a) * .12f), .035f, .085f, gold, 0f, new Vector3(0, 0, -Mathf.Cos(a) * .25f));
                Ico(rig.Head, new Vector3(Mathf.Cos(a) * .165f, .315f, .02f + Mathf.Sin(a) * .14f), new Vector3(.022f, .022f, .02f), i % 2 == 0 ? eye : FacetedPalette.C("#c0392b"), 0, false, i % 2 == 0 ? 2.2f : 0f);
            }
            Crystal(rig.Head, new Vector3(0, .345f, -.155f), .045f, .06f, eye, 2.3f);
            // Горжет-пластина и высокий воротник полководца.
            Cyl(rig.Chest, new Vector3(0, .375f, .02f), .15f, .07f, gold, 8, 1f, true);
            Box(rig.Chest, new Vector3(0, .36f, .13f), new Vector3(.26f, .16f, .05f), FacetedPalette.LeatherDark, rot: new Vector3(-.25f, 0, 0));
            // Боевое знамя за спиной: перекладина, навершия, полотнище с гербом и бахромой.
            Box(rig.Chest, new Vector3(0, .04f, .27f), new Vector3(.62f, .92f, .055f), FacetedPalette.C("#2c3340"), kind: CharTexKind.Cloth);
            Box(rig.Chest, new Vector3(0, .035f, .30f), new Vector3(.10f, .90f, .035f), gold, kind: CharTexKind.Cloth);
            Box(rig.Chest, new Vector3(0, .50f, .27f), new Vector3(.74f, .05f, .05f), gold, true);
            for (int sx = -1; sx <= 1; sx += 2)
            {
                Crystal(rig.Chest, new Vector3(sx * .39f, .50f, .27f), .04f, .09f, gold, 0f, new Vector3(0, 0, -sx * 1.1f));
                Box(rig.Chest, new Vector3(sx * .27f, -.38f, .28f), new Vector3(.09f, .16f, .04f), FacetedPalette.C("#2c3340"), rot: new Vector3(-.05f, 0, sx * .12f), kind: CharTexKind.Cloth);
            }
            RingBlade(rig.Chest, new Vector3(0, .19f, .305f), .105f, .028f, gold, true, 10, new Vector3(Mathf.Pi * .5f, 0, 0));
            Ico(rig.Chest, new Vector3(0, .19f, .33f), new Vector3(.05f, .05f, .03f), eye, 0, false, 2.0f);
            for (int i = 0; i < 4; i++)
            {
                float ox = (i - 1.5f) * .11f;
                Box(rig.Chest, new Vector3(ox, -.43f, .275f), new Vector3(.07f, .07f, .03f), gold, kind: CharTexKind.Cloth);
            }
            // Наплечные шипы-короны.
            for (int sx = -1; sx <= 1; sx += 2)
            {
                Ico(rig.Chest, new Vector3(sx * .30f, .41f, 0f), new Vector3(.10f, .075f, .10f), gold, 1, true);
                Crystal(rig.Chest, new Vector3(sx * .30f, .47f, 0f), .035f, .085f, gold, 0f, new Vector3(0, 0, -sx * .35f));
                Crystal(rig.Chest, new Vector3(sx * .36f, .43f, 0f), .03f, .07f, gold, 0f, new Vector3(0, 0, -sx * .8f));
            }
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
