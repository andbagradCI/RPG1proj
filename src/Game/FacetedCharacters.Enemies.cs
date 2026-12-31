using System;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

public static partial class FacetedCharacters
{
    private static Color Shade(Color c, float f) => FacetedPalette.Shade(c, f);

    private static void AddBlade(Node3D parent, Vector3 pos, float length, float width, Color steel, Color edge, float rotZ = 0f)
    {
        Box(parent, pos, new Vector3(width, length, width * 0.42f), steel, true, rot: new Vector3(0, 0, rotZ));
        Box(parent, pos + new Vector3(0, 0, -width * 0.24f), new Vector3(width * 0.28f, length * 0.84f, width * 0.2f), edge, true, rot: new Vector3(0, 0, rotZ));
        Crystal(parent, pos + new Vector3(-Mathf.Sin(rotZ) * length * 0.5f, Mathf.Cos(rotZ) * length * 0.5f, 0), width * 0.5f, width * 0.85f, steel, 0f, new Vector3(0, 0, rotZ));
    }

    private static void AddSpear(Node3D hand, Color wood, Color steel, Color pennant, float length = 2.35f, float yOffset = 0f)
    {
        Cyl(hand, new Vector3(0, length * 0.5f - 0.9f + yOffset, 0), .034f, length, wood, 6, .94f);
        for (int i = 0; i < 4; i++) Cyl(hand, new Vector3(0, length * 0.5f - 0.98f + yOffset + i * .10f, 0), .040f, .028f, i % 2 == 0 ? FacetedPalette.Leather : FacetedPalette.LeatherDark, 6, 1f);
        Ico(hand, new Vector3(0, length * 0.5f + yOffset - .92f, 0), new Vector3(.05f, .05f, .05f), FacetedPalette.Gold, 1, true);
        Crystal(hand, new Vector3(0, length * 0.5f + yOffset + .10f, 0), .072f, .22f, steel, 0f);
        Crystal(hand, new Vector3(0, length * 0.5f + yOffset - .13f, 0), .06f, .07f, steel, 0f, new Vector3(Mathf.Pi, 0, 0));
        Box(hand, new Vector3(0, length * 0.5f + yOffset - .12f, 0), new Vector3(.13f, .03f, .04f), FacetedPalette.Gold, true);
        // Правый/малый крюк и вымпел.
        Crystal(hand, new Vector3(.075f, length * 0.5f + yOffset - .06f, 0), .03f, .10f, steel, 0f, new Vector3(0, 0, .65f));
        Box(hand, new Vector3(.11f, length * 0.5f + yOffset - .31f + yOffset, 0), new Vector3(.020f, .30f, .14f), pennant, rot: new Vector3(0, 0, .06f));
        Box(hand, new Vector3(.113f, length * 0.5f + yOffset - .33f + yOffset, 0), new Vector3(.022f, .06f, .16f), FacetedPalette.Gold, true, rot: new Vector3(0, 0, .06f));
    }

    // ===== ЛЕСОРУБ =====

    private static CharacterRig BuildWoodcutter(Node3D parent, Color accent)
    {
        var rig = CharacterRig.CreateHuman(parent, RigRole.Woodcutter);
        Color leather = FacetedPalette.Leather;
        Color leatherDark = FacetedPalette.LeatherDark;
        Color cloth = Shade(accent, .78f);
        Color clothDark = Shade(accent, .52f);
        Color steel = FacetedPalette.Steel;
        Color wood = FacetedPalette.Wood;
        Color skin = FacetedPalette.C("#c69a72");
        Color fur = FacetedPalette.C("#8a7a62");
        float bulk = 1.08f;

        AddTorsoBase(rig, cloth, clothDark, leather, false, bulk);
        AddNeck(rig, skin, clothDark, leatherDark);
        AddHumanLegs(rig, clothDark, clothDark, leatherDark, leather, FacetedPalette.C("#b58b3a"), leather, false, bulk);
        AddHumanHead(rig, skin, FacetedPalette.Eye, FacetedPalette.C("#4b3524"), true);

        // Кожаный фартук, ремни, заклёпки, передник.
        Box(rig.Chest, new Vector3(0, .085f, -.158f) * bulk, new Vector3(.30f, .42f, .05f), leather);
        Box(rig.Chest, new Vector3(0, .14f, -.195f) * bulk, new Vector3(.055f, .36f, .028f), leatherDark, rot: new Vector3(0, 0, .02f));
        Box(rig.Spine, new Vector3(0, .06f, -.125f) * bulk, new Vector3(.28f, .24f, .045f), leather);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(rig.Chest, new Vector3(sx * .12f, .25f, -.165f) * bulk, new Vector3(.055f, .32f, .035f), leatherDark, rot: new Vector3(0, 0, sx * -.22f));
            Ico(rig.Chest, new Vector3(sx * .105f, .31f, -.19f) * bulk, new Vector3(.036f, .036f, .022f), FacetedPalette.Gold, 0, true);
            Ico(rig.Chest, new Vector3(sx * .115f, .11f, -.188f) * bulk, new Vector3(.032f, .032f, .02f), FacetedPalette.Gold, 0, true);
        }
        // Меховая опушка на плечах и воротнике.
        for (int i = 0; i < 7; i++)
        {
            float a = Mathf.Pi * (i / 6f);
            Ico(rig.Chest, new Vector3(Mathf.Cos(a) * .30f * bulk, .335f + Mathf.Sin(a) * .02f, .01f), new Vector3(.115f, .09f, .13f), fur, 0);
            Ico(rig.Chest, new Vector3(Mathf.Cos(a) * .24f * bulk, .36f, -.075f - Mathf.Sin(a) * .02f), new Vector3(.10f, .075f, .10f), fur, 0);
        }
        // Пояс, подсумок, топор за поясом.
        Cyl(rig.Pelvis, new Vector3(0, .06f, 0), .226f * bulk, .075f, leatherDark, 8, 1f);
        Ico(rig.Pelvis, new Vector3(0, .06f, -.175f), new Vector3(.066f, .06f, .034f), FacetedPalette.Gold, 1, true);
        Ico(rig.Pelvis, new Vector3(.195f, -.02f, -.06f), new Vector3(.075f, .09f, .075f), leather);
        Ico(rig.Pelvis, new Vector3(.195f, .045f, -.085f), new Vector3(.08f, .035f, .045f), leatherDark);
        Box(rig.Pelvis, new Vector3(.205f, -.17f, -.075f), new Vector3(.04f, .22f, .05f), FacetedPalette.LeatherDark, rot: new Vector3(.1f, 0, .12f));
        // Фартук-юбка с карманами и бахромой.
        Box(rig.Pelvis, new Vector3(0, -.17f, -.14f), new Vector3(.30f, .42f, .04f), leather);
        Box(rig.Pelvis, new Vector3(0, -.36f, -.155f), new Vector3(.31f, .06f, .045f), leatherDark);
        Box(rig.Pelvis, new Vector3(-.085f, -.06f, -.165f), new Vector3(.10f, .08f, .03f), leatherDark);
        Box(rig.Pelvis, new Vector3(.09f, -.16f, -.165f), new Vector3(.095f, .10f, .03f), leatherDark);
        Ico(rig.Pelvis, new Vector3(-.085f, -.035f, -.183f), new Vector3(.02f, .02f, .015f), FacetedPalette.Gold, 0, true);

        // Руки: закатанные рукава, кожаные наручи, перчатки без пальцев.
        AddHumanArms(rig, cloth, skin, skin, clothDark, leather, false, leather, false, false, bulk);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            bool left = sx < 0;
            Node3D arm = left ? rig.ArmL : rig.ArmR;
            Node3D fore = left ? rig.ForeL : rig.ForeR;
            Cyl(arm, new Vector3(0, -.23f, 0), .10f * bulk, .06f, leatherDark, 8, 1f);
            Cyl(fore, new Vector3(0, -.14f, 0), .088f * bulk, .17f, leather, 8, .92f);
            Cyl(fore, new Vector3(0, -.075f, 0), .091f * bulk, .03f, leatherDark, 8, 1f);
            Cyl(fore, new Vector3(0, -.205f, 0), .08f * bulk, .03f, leatherDark, 8, 1f);
            Box(fore, new Vector3(0, -.14f, -.085f * bulk), new Vector3(.05f, .14f, .025f), FacetedPalette.C("#b58b3a"), rot: new Vector3(0, 0, sx * .1f));
            Ico(fore, new Vector3(sx * .07f, -.13f, -.01f), new Vector3(.028f, .028f, .028f), FacetedPalette.Gold, 0, true);
        }
        // Кепка/повязка, щетина, шрам.
        Cyl(rig.Head, new Vector3(0, .225f, .0f), .148f, .09f, cloth, 6, .9f);
        Ico(rig.Head, new Vector3(0, .235f, .01f), new Vector3(.15f, .07f, .15f), clothDark);
        Cyl(rig.Head, new Vector3(0, .195f, -.01f), .154f, .028f, leatherDark, 8, 1f);
        Ico(rig.Head, new Vector3(0, .03f, -.10f), new Vector3(.10f, .065f, .07f), FacetedPalette.C("#5d4530"), 0);
        for (int sx = -1; sx <= 1; sx += 2) Ico(rig.Head, new Vector3(sx * .075f, .045f, -.115f), new Vector3(.05f, .04f, .04f), FacetedPalette.C("#6b4f35"), 0);
        Box(rig.Head, new Vector3(-.05f, .13f, -.152f), new Vector3(.02f, .095f, .02f), FacetedPalette.C("#7a2626"), rot: new Vector3(0, 0, -.45f));
        Box(rig.Head, new Vector3(.075f, .21f, -.11f), new Vector3(.035f, .07f, .025f), leatherDark, rot: new Vector3(0, 0, .35f));

        // Густая борода, усы, бронзовая серьга, ремень через плечо и заклёпки.
        Crystal(rig.Head, new Vector3(0, -.03f, -.10f), .075f, .10f, FacetedPalette.C("#5d4530"), 0f, new Vector3(.15f, 0, 0), CharTexKind.Hair);
        Crystal(rig.Head, new Vector3(.07f, -.01f, -.10f), .05f, .075f, FacetedPalette.C("#6b4f35"), 0f, new Vector3(.12f, 0, .22f), CharTexKind.Hair);
        Crystal(rig.Head, new Vector3(-.07f, -.01f, -.10f), .05f, .075f, FacetedPalette.C("#6b4f35"), 0f, new Vector3(.12f, 0, -.22f), CharTexKind.Hair);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(rig.Head, new Vector3(sx * .05f, .045f, -.152f), new Vector3(.075f, .022f, .028f), FacetedPalette.C("#5d4530"), rot: new Vector3(0, 0, sx * -.22f), kind: CharTexKind.Hair);
            Crystal(rig.Head, new Vector3(sx * .10f, -.055f, -.085f), .022f, .07f, FacetedPalette.C("#5d4530"), 0f, new Vector3(.1f, 0, -sx * .15f), CharTexKind.Hair);
        }
        Cyl(rig.Head, new Vector3(.142f, .02f, -.01f), .026f, .013f, FacetedPalette.Gold, 8, 1f, true, 0f, new Vector3(Mathf.Pi * .5f, 0, 0));
        Box(rig.Chest, new Vector3(-.02f, .12f, -.185f) * bulk, new Vector3(.07f, .46f, .03f), leatherDark, rot: new Vector3(0, 0, .62f));
        Ico(rig.Chest, new Vector3(.10f, .27f, -.19f) * bulk, new Vector3(.045f, .045f, .028f), FacetedPalette.Gold, 1, true);

        // Топор: длинная рукоять, большое полотно, обух, обмотка.
        Cyl(rig.WeaponR, new Vector3(0, .30f, 0), .04f, 1.15f, wood, 6, .92f);
        for (int i = 0; i < 4; i++) Cyl(rig.WeaponR, new Vector3(0, -.16f + i * .065f, 0), .045f, .032f, i % 2 == 0 ? leather : leatherDark, 6, 1f);
        Ico(rig.WeaponR, new Vector3(0, -.23f, 0), new Vector3(.052f, .06f, .052f), FacetedPalette.Gold, 1, true);
        Ico(rig.WeaponR, new Vector3(0, .84f, 0), new Vector3(.085f, .10f, .075f), FacetedPalette.LeatherDark);
        Box(rig.WeaponR, new Vector3(.20f, .86f, 0), new Vector3(.30f, .26f, .055f), steel, true);
        Box(rig.WeaponR, new Vector3(.355f, .88f, 0), new Vector3(.085f, .34f, .035f), FacetedPalette.C("#d7dde6"), true);
        Crystal(rig.WeaponR, new Vector3(.20f, 1.005f, 0), .05f, .07f, steel, 0f);
        Box(rig.WeaponR, new Vector3(.20f, .86f, 0), new Vector3(.08f, .30f, .07f), steel, true);
        Box(rig.WeaponR, new Vector3(-.13f, .86f, 0), new Vector3(.12f, .17f, .085f), FacetedPalette.C("#3a2c20"), true, rot: new Vector3(0, 0, -.25f));
        Ico(rig.WeaponR, new Vector3(0, .86f, 0), new Vector3(.055f, .07f, .065f), FacetedPalette.Gold, 1, true);
        Box(rig.WeaponR, new Vector3(.31f, .88f, .032f), new Vector3(.035f, .20f, .012f), FacetedPalette.C("#c1c9d4"), true);
        rig.WeaponShaft = Cyl(rig.WeaponR, Vector3.Zero, .001f, .001f, wood);
        return rig;
    }

    // ===== МЕЧНИК СО ЩИТОМ =====

    private static CharacterRig BuildShieldman(Node3D parent, Color accent)
    {
        var rig = CharacterRig.CreateHuman(parent, RigRole.Shieldman);
        Color cloth = accent;
        Color clothDark = Shade(accent, .62f);
        Color steel = FacetedPalette.Steel;
        Color steelDark = FacetedPalette.SteelDark;
        Color gold = FacetedPalette.Gold;
        float bulk = 1.02f;

        AddTorsoBase(rig, cloth, clothDark, steel, true, bulk);
        AddNeck(rig, HumanSkin, steelDark, gold, true);
        AddHumanLegs(rig, clothDark, clothDark, FacetedPalette.LeatherDark, cloth, gold, steel, false, bulk);
        AddHumanHead(rig, HumanSkin, gold, FacetedPalette.LeatherDark, false);

        // Кольчужный подшлемник, горжет, нагрудник с гербом.
        Ico(rig.Neck, new Vector3(0, .03f, 0), new Vector3(.12f, .075f, .11f), steel, 1, true);
        Ico(rig.Chest, new Vector3(0, .17f, -.17f) * bulk, new Vector3(.10f, .11f, .035f), gold, 1, true);
        Ico(rig.Chest, new Vector3(0, .17f, -.196f) * bulk, new Vector3(.052f, .06f, .025f), clothDark, 1);
        for (int i = 0; i < 3; i++) Box(rig.Chest, new Vector3(0, .25f - i * .075f, -.225f) * bulk, new Vector3(.065f, .024f, .02f), gold, true);
        // Сюрко-табард с разрезом и бахромой.
        Box(rig.Pelvis, new Vector3(0, -.16f, -.15f), new Vector3(.27f, .42f, .04f), cloth);
        Box(rig.Pelvis, new Vector3(0, -.16f, -.174f), new Vector3(.05f, .39f, .024f), gold);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(rig.Pelvis, new Vector3(sx * .12f, -.10f, -.165f), new Vector3(.11f, .30f, .03f), cloth, rot: new Vector3(.04f, 0, sx * .08f));
            Box(rig.Pelvis, new Vector3(sx * .172f, -.09f, -.178f), new Vector3(.028f, .28f, .026f), gold, rot: new Vector3(.04f, 0, sx * .08f));
            Ico(rig.Pelvis, new Vector3(sx * .13f, .02f, -.185f), new Vector3(.026f, .026f, .02f), gold, 0, true);
            Box(rig.Pelvis, new Vector3(sx * .245f, -.10f, 0), new Vector3(.045f, .26f, .20f), steelDark, true);
        }
        // Пояс, сумка, фляга.
        Cyl(rig.Pelvis, new Vector3(0, .06f, 0), .215f * bulk, .065f, FacetedPalette.LeatherDark, 8, 1f);
        Ico(rig.Pelvis, new Vector3(0, .06f, -.17f), new Vector3(.065f, .062f, .034f), gold, 1, true);
        Ico(rig.Pelvis, new Vector3(-.19f, -.02f, -.05f), new Vector3(.075f, .095f, .075f), FacetedPalette.Leather);
        Ico(rig.Pelvis, new Vector3(-.19f, .045f, -.085f), new Vector3(.08f, .035f, .045f), FacetedPalette.LeatherDark);
        // Наплечники и руки.
        Node3D hand = rig.HandR;
        AddHumanArms(rig, steel, steelDark, steelDark, steelDark, gold, true, steel, false, false, bulk);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            bool left = sx < 0;
            Node3D arm = left ? rig.ArmL : rig.ArmR;
            Node3D fore = left ? rig.ForeL : rig.ForeR;
            Ico(arm, new Vector3(sx * .06f, .005f, 0), new Vector3(.15f, .09f, .145f), steelDark, 1, true);
            Ico(arm, new Vector3(sx * .03f, .065f, 0), new Vector3(.165f, .10f, .155f), steel, 1, true);
            Box(arm, new Vector3(sx * .02f, .165f, 0), new Vector3(.042f, .16f, .16f), steel, true, rot: new Vector3(0, 0, -sx * .22f));
            Ico(arm, new Vector3(sx * .18f, .07f, -.02f), new Vector3(.05f, .05f, .05f), gold, 1, true);
            Ico(arm, new Vector3(sx * .055f, -.03f, -.125f), new Vector3(.025f, .025f, .02f), gold, 0, true);
            Ico(fore, new Vector3(sx * .06f, .035f, .015f), new Vector3(.072f, .086f, .072f), steel, 1, true);
            Ico(fore, new Vector3(sx * .068f, .028f, -.02f), new Vector3(.028f, .028f, .028f), gold, 0, true);
            Box(fore, new Vector3(0, -.06f, -.086f), new Vector3(.048f, .20f, .034f), steel, true);
            Ico(hand, new Vector3(0, -.075f, 0), new Vector3(.06f, .075f, .058f), steel, 1, true);
            for (int i = 0; i < 3; i++) Ico(hand, new Vector3((i - 1) * .032f, -.06f, .045f), new Vector3(.013f, .013f, .012f), gold, 0, true);
        }

        // Капелюх: купол, широкие поля, гребень, заклёпки, наносник.
        Cyl(rig.Head, new Vector3(0, .185f, -.01f), .195f, .035f, steelDark, 10, 1f, true);
        Cyl(rig.Head, new Vector3(0, .19f, -.01f), .20f, .026f, steel, 10, 1f, true);
        Ico(rig.Head, new Vector3(0, .245f, 0), new Vector3(.158f, .115f, .17f), steel, 1, true);
        Cyl(rig.Head, new Vector3(0, .215f, 0), .162f, .045f, steelDark, 8, 1f, true);
        Cyl(rig.Head, new Vector3(0, .22f, 0), .166f, .026f, gold, 8, 1f, true);
        Box(rig.Head, new Vector3(0, .13f, -.17f), new Vector3(.04f, .15f, .028f), gold, true);
        Box(rig.Head, new Vector3(0, .305f, 0), new Vector3(.035f, .065f, .26f), steelDark, true);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Ico(rig.Head, new Vector3(sx * .155f, .205f, -.02f), new Vector3(.025f, .025f, .025f), gold, 0, true);
        }
        // Лицо под полями: глаза, усы, подбородок.
        for (int sx = -1; sx <= 1; sx += 2)
        {
            MeshInstance3D eye = Ico(rig.Head, new Vector3(sx * .05f, .108f, -.158f), new Vector3(.024f, .018f, .018f), gold, 0, false, 2.2f);
            rig.EyeMeshes.Add(eye);
            Ico(rig.Head, new Vector3(sx * .05f, .108f, -.173f), new Vector3(.009f, .01f, .008f), FacetedPalette.LeatherDark, 0);
            Box(rig.Head, new Vector3(sx * .05f, .048f, -.152f), new Vector3(.065f, .022f, .03f), FacetedPalette.LeatherDark, rot: new Vector3(0, 0, sx * -.35f));
        }
        Ico(rig.Head, new Vector3(0, .022f, -.13f), new Vector3(.06f, .042f, .04f), FacetedPalette.LeatherDark, 0);

        // Кольчужная юбка из полос под табардом, кольчужный ворот и перья на шляпе.
        for (int i = 0; i < 6; i++)
        {
            float sx = i % 2 == 0 ? 1f : -1f;
            int row = i / 2;
            Box(rig.Pelvis, new Vector3(sx * (.08f + row * .065f), -.30f, .07f + row * .03f), new Vector3(.075f, .17f, .045f), steelDark, true, rot: new Vector3(.05f, sx * -.25f, sx * .10f));
        }
        Cyl(rig.Neck, new Vector3(0, .015f, 0), .128f, .05f, steelDark, 8, 1f, true);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Crystal(rig.Head, new Vector3(sx * .17f, .30f, .08f), .036f, .13f, sx < 0 ? cloth : FacetedPalette.Bone, 0f, new Vector3(-.55f, 0, -sx * .45f), sx < 0 ? CharTexKind.Cloth : CharTexKind.Bone);
        }
        Ico(rig.Head, new Vector3(0, .30f, -.09f), new Vector3(.05f, .045f, .035f), gold, 1, true);

        // Круглый щит с умбоном, ободом, спицами и кожаным ремнём.
        AddShield(rig, steelDark, cloth, gold, true);
        // Прямой меч.
        Cyl(rig.WeaponR, new Vector3(0, -.02f, 0), .032f, .18f, FacetedPalette.LeatherDark, 6, 1f);
        for (int i = 0; i < 4; i++) Cyl(rig.WeaponR, new Vector3(0, -.075f + i * .036f, 0), .036f, .016f, FacetedPalette.Leather, 6, 1f);
        Ico(rig.WeaponR, new Vector3(0, -.125f, 0), new Vector3(.052f, .052f, .052f), gold, 1, true);
        Box(rig.WeaponR, new Vector3(0, .085f, 0), new Vector3(.24f, .045f, .06f), gold, true);
        for (int sx = -1; sx <= 1; sx += 2) Ico(rig.WeaponR, new Vector3(sx * .128f, .085f, 0), new Vector3(.04f, .04f, .044f), gold, 1, true);
        AddBlade(rig.WeaponR, new Vector3(0, .51f, 0), .80f, .075f, steel, FacetedPalette.C("#d7dde6"));
        Ico(rig.WeaponR, new Vector3(0, .085f, -.036f), new Vector3(.028f, .028f, .02f), cloth, 0);
        rig.WeaponShaft = Cyl(rig.WeaponR, Vector3.Zero, .001f, .001f, steel);
        return rig;
    }

    // ===== КОПЕЙЩИК =====

    private static CharacterRig BuildSpearman(Node3D parent, Color accent)
    {
        var rig = CharacterRig.CreateHuman(parent, RigRole.Spearman);
        Color cloth = Shade(accent, .82f);
        Color clothDark = Shade(accent, .55f);
        Color leather = FacetedPalette.Leather;
        Color leatherDark = FacetedPalette.LeatherDark;
        Color steel = FacetedPalette.Steel;
        Color steelDark = FacetedPalette.SteelDark;
        Color gold = FacetedPalette.Gold;
        float bulk = .99f;

        AddTorsoBase(rig, cloth, clothDark, leather, false, bulk);
        AddNeck(rig, HumanSkin, leatherDark, gold);
        AddHumanLegs(rig, clothDark, leather, leatherDark, leather, cloth, leather, false, bulk);
        AddHumanHead(rig, HumanSkin, FacetedPalette.Eye, FacetedPalette.LeatherDark, true);

        // Стёганый жилет с вертикальными валиками, латунные пуговицы, шарф.
        Box(rig.Chest, new Vector3(0, .11f, -.148f) * bulk, new Vector3(.24f, .34f, .05f), cloth);
        for (int i = 0; i < 4; i++) Box(rig.Chest, new Vector3((i - 1.5f) * .058f, .11f, -.176f) * bulk, new Vector3(.02f, .32f, .026f), clothDark);
        for (int i = 0; i < 3; i++) Ico(rig.Chest, new Vector3(0, .23f - i * .075f, -.19f) * bulk, new Vector3(.022f, .022f, .018f), gold, 0, true);
        Cyl(rig.Neck, new Vector3(0, .005f, -.01f), .09f, .055f, clothDark, 8, 1f);
        Box(rig.Neck, new Vector3(-.05f, -.06f, -.10f), new Vector3(.07f, .19f, .035f), clothDark, rot: new Vector3(.1f, 0, -.25f));
        // Кожаные ремни через грудь, пряжка, наплечный ремень.
        Box(rig.Chest, new Vector3(0, .13f, -.19f) * bulk, new Vector3(.06f, .40f, .03f), leatherDark, rot: new Vector3(0, 0, -.58f));
        for (int i = 0; i < 3; i++) Ico(rig.Chest, new Vector3(-.09f + i * .09f, .05f + i * .08f, -.20f) * bulk, new Vector3(.038f, .038f, .022f), i == 1 ? cloth : gold, 0);
        // Юбка-подол, ремень, сумка, фляга.
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(rig.Pelvis, new Vector3(sx * .085f, -.20f, -.135f), new Vector3(.14f, .36f, .04f), cloth, rot: new Vector3(.04f, 0, sx * .06f));
            Box(rig.Pelvis, new Vector3(sx * .155f, -.19f, -.155f), new Vector3(.028f, .34f, .028f), clothDark, rot: new Vector3(.04f, 0, sx * .06f));
            Box(rig.Pelvis, new Vector3(sx * .045f, -.21f, -.16f), new Vector3(.022f, .34f, .026f), leatherDark, rot: new Vector3(.04f, 0, sx * .02f));
        }
        Box(rig.Pelvis, new Vector3(0, -.22f, .145f), new Vector3(.33f, .42f, .045f), clothDark);
        Cyl(rig.Pelvis, new Vector3(0, .065f, 0), .20f * bulk, .07f, leatherDark, 8, 1f);
        Cyl(rig.Pelvis, new Vector3(0, .035f, 0), .206f * bulk, .03f, gold, 8, 1f, true);
        Ico(rig.Pelvis, new Vector3(0, .065f, -.155f), new Vector3(.065f, .06f, .034f), gold, 1, true);
        Ico(rig.Pelvis, new Vector3(.19f, -.02f, -.06f), new Vector3(.075f, .095f, .075f), leather);
        Ico(rig.Pelvis, new Vector3(.19f, .04f, -.085f), new Vector3(.08f, .035f, .045f), leatherDark);
        Ico(rig.Pelvis, new Vector3(.19f, .015f, -.13f), new Vector3(.023f, .023f, .018f), gold, 0, true);
        Ico(rig.Pelvis, new Vector3(-.195f, -.02f, .02f), new Vector3(.05f, .07f, .055f), steel, 1, true);
        Cyl(rig.Pelvis, new Vector3(-.195f, .06f, .02f), .024f, .05f, steelDark, 6, 1f, true);

        // Руки: кожаные наручи, перчатки, наплечник на левом плече.
        AddHumanArms(rig, cloth, leather, leatherDark, leather, gold, false, leather, false, false, bulk);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            bool left = sx < 0;
            Node3D arm = left ? rig.ArmL : rig.ArmR;
            Node3D fore = left ? rig.ForeL : rig.ForeR;
            Cyl(arm, new Vector3(0, -.235f, 0), .09f, .045f, clothDark, 8, 1f);
            Ico(fore, new Vector3(0, .025f, 0), new Vector3(.078f, .072f, .076f), leather, 1);
            Cyl(fore, new Vector3(0, -.10f, 0), .085f, .035f, gold, 8, 1f, true);
            Cyl(fore, new Vector3(0, -.16f, 0), .084f, .035f, leatherDark, 8, 1f);
            Cyl(fore, new Vector3(0, -.22f, 0), .075f, .03f, gold, 8, 1f, true);
            Ico(fore, new Vector3(sx * .065f, -.15f, -.025f), new Vector3(.026f, .03f, .028f), gold, 0, true);
            Box(fore, new Vector3(0, -.15f, -.08f), new Vector3(.03f, .12f, .024f), gold, true);
        }
        Ico(rig.ArmL, new Vector3(-.05f, .07f, 0), new Vector3(.145f, .085f, .14f), leather, 0);
        Box(rig.ArmL, new Vector3(-.055f, .10f, 0), new Vector3(.03f, .13f, .15f), gold, true, rot: new Vector3(0, 0, .2f));
        // Капелюх с полями и пером.
        Cyl(rig.Head, new Vector3(0, .19f, -.01f), .195f, .032f, steelDark, 10, 1f, true);
        Cyl(rig.Head, new Vector3(0, .195f, -.01f), .20f, .024f, steel, 10, 1f, true);
        Ico(rig.Head, new Vector3(0, .242f, 0), new Vector3(.155f, .115f, .165f), steel, 1, true);
        Cyl(rig.Head, new Vector3(0, .215f, 0), .16f, .04f, clothDark, 8, 1f);
        Cyl(rig.Head, new Vector3(0, .22f, 0), .163f, .024f, gold, 8, 1f, true);
        Box(rig.Head, new Vector3(0, .305f, 0), new Vector3(.032f, .06f, .25f), leatherDark);
        Crystal(rig.Head, new Vector3(.16f, .32f, .03f), .042f, .13f, cloth, 0f, new Vector3(-.15f, 0, -.5f));
        Crystal(rig.Head, new Vector3(.19f, .26f, .05f), .03f, .09f, FacetedPalette.Bone, 0f, new Vector3(-.15f, 0, -.85f));
        Ico(rig.Head, new Vector3(.135f, .225f, .02f), new Vector3(.034f, .034f, .03f), gold, 0, true);
        // Усы и шрам.
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(rig.Head, new Vector3(sx * .045f, .05f, -.152f), new Vector3(.07f, .02f, .028f), FacetedPalette.LeatherDark, rot: new Vector3(0, 0, sx * -.3f));
            Ico(rig.Head, new Vector3(sx * .052f, .112f, -.138f), new Vector3(.04f, .028f, .028f), FacetedPalette.LeatherDark, 0);
            MeshInstance3D eye = Ico(rig.Head, new Vector3(sx * .052f, .112f, -.151f), new Vector3(.022f, .017f, .017f), FacetedPalette.Eye, 0, false, 2.0f);
            rig.EyeMeshes.Add(eye);
        }
        Box(rig.Head, new Vector3(-.07f, .13f, -.15f), new Vector3(.018f, .085f, .02f), FacetedPalette.C("#7a2626"), rot: new Vector3(0, 0, .4f));

        // Кольчужный ворот, щёчные пластины, плюмаж и второй вымпел на поясе.
        Cyl(rig.Neck, new Vector3(0, -.01f, 0), .105f, .05f, steelDark, 8, 1f, true);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Ico(rig.Head, new Vector3(sx * .13f, .065f, -.085f), new Vector3(.05f, .085f, .065f), FacetedPalette.Leather, 0, kind: CharTexKind.Leather);
            Ico(rig.ArmR, new Vector3(sx * .05f, .13f, .02f), new Vector3(.03f, .03f, .03f), gold, 0, true);
        }
        Crystal(rig.Head, new Vector3(0, .36f, .07f), .045f, .12f, cloth, 0f, new Vector3(-.45f, 0, 0), CharTexKind.Cloth);
        Box(rig.Pelvis, new Vector3(-.16f, -.26f, -.155f), new Vector3(.07f, .16f, .03f), cloth, rot: new Vector3(.04f, 0, -.12f), kind: CharTexKind.Cloth);

        // Длинное копьё с вымпелом.
        AddSpear(rig.WeaponR, FacetedPalette.Wood, steel, cloth);
        rig.WeaponShaft = Cyl(rig.WeaponR, Vector3.Zero, .001f, .001f, FacetedPalette.Wood);
        return rig;
    }

    // ===== ЛУЧНИК =====

    private static CharacterRig BuildArcher(Node3D parent, Color accent)
    {
        var rig = CharacterRig.CreateHuman(parent, RigRole.Archer);
        Color hood = Shade(accent, .72f);
        Color hoodDark = Shade(accent, .46f);
        Color leather = FacetedPalette.Leather;
        Color leatherDark = FacetedPalette.LeatherDark;
        Color bone = FacetedPalette.Bone;
        Color wood = FacetedPalette.Wood;
        Color steel = FacetedPalette.Steel;
        Color gold = FacetedPalette.Gold;
        float bulk = .97f;

        AddTorsoBase(rig, hood, hoodDark, leather, false, bulk);
        Ico(rig.Chest, new Vector3(0, .10f, -.045f), new Vector3(.23f, .19f, .15f), leather);
        Ico(rig.Spine, new Vector3(0, .06f, -.065f), new Vector3(.17f, .16f, .12f), leather);
        AddNeck(rig, HumanSkin, hoodDark, leather);
        AddHumanLegs(rig, hoodDark, leather, leatherDark, hood, FacetedPalette.C("#b58b3a"), leather, false, bulk);
        AddHumanHead(rig, HumanSkin, FacetedPalette.Eye, leatherDark, true);

        // Перевязь, подсумки, застёжки, пояс, нож, верёвка.
        Box(rig.Chest, new Vector3(0, .15f, -.158f), new Vector3(.072f, .48f, .035f), leatherDark, rot: new Vector3(0, 0, -.62f));
        for (int i = 0; i < 3; i++)
        {
            Vector3 p = new Vector3(.13f - i * .12f, .08f + i * .085f, -.185f);
            Ico(rig.Chest, p, new Vector3(.052f, .058f, .034f), i == 1 ? leather : hood, 0);
            Ico(rig.Chest, p + new Vector3(0, .028f, -.016f), new Vector3(.055f, .02f, .02f), leatherDark, 0);
        }
        Ico(rig.Chest, new Vector3(0, .19f, -.192f), new Vector3(.042f, .042f, .026f), gold, 1, true);
        Cyl(rig.Pelvis, new Vector3(0, .065f, 0), .19f * bulk, .068f, leatherDark, 8, 1f);
        Cyl(rig.Pelvis, new Vector3(0, .035f, 0), .197f * bulk, .032f, leather, 8, 1f, false, 0, new Vector3(.04f, .03f, 0));
        Ico(rig.Pelvis, new Vector3(-.02f, .062f, -.148f), new Vector3(.06f, .058f, .034f), gold, 1, true);
        Ico(rig.Pelvis, new Vector3(-.02f, .062f, -.17f), new Vector3(.026f, .028f, .02f), hood, 0);
        Ico(rig.Pelvis, new Vector3(-.185f, -.02f, -.07f), new Vector3(.075f, .095f, .078f), leather);
        Ico(rig.Pelvis, new Vector3(-.185f, .045f, -.10f), new Vector3(.08f, .038f, .048f), leatherDark);
        Ico(rig.Pelvis, new Vector3(-.185f, .02f, -.142f), new Vector3(.022f, .022f, .018f), gold, 0, true);
        // Короткий плащ-накидка с рваным краем, застёжка, капюшон.
        AddCape(rig, hood, hoodDark, .335f, -.42f, .52f, .18f);
        for (int i = 0; i < 4; i++)
        {
            float ox = (i - 1.5f) * .13f;
            Box(rig.Chest, new Vector3(ox, -.50f - (i % 2) * .035f, .225f), new Vector3(.075f, .13f, .035f), i % 2 == 0 ? hoodDark : hood, rot: new Vector3(-.06f, 0, ox * .1f));
        }
        // Колчан с стрелами.
        var quiver = new Node3D { Name = "Quiver", Position = new Vector3(-.17f, .22f, .225f), Rotation = new Vector3(.14f, -.28f, -.22f) };
        rig.Chest.AddChild(quiver);
        Cyl(quiver, new Vector3(0, -.16f, 0), .09f, .56f, leather, 6, .95f);
        Cyl(quiver, new Vector3(0, .085f, 0), .094f, .034f, hood, 8, 1f);
        Cyl(quiver, new Vector3(0, -.39f, 0), .092f, .034f, leatherDark, 8, 1f);
        for (int i = 0; i < 4; i++)
        {
            float ox = (i - 1.5f) * .042f;
            Box(quiver, new Vector3(ox, .22f, 0), new Vector3(.017f, .38f, .017f), wood);
            Ico(quiver, new Vector3(ox, .435f, 0), new Vector3(.024f, .028f, .024f), leatherDark, 0);
            Box(quiver, new Vector3(ox, .35f, .004f), new Vector3(.055f, .10f, .028f), i % 2 == 0 ? hood : bone, rot: new Vector3(0, 0, i * .28f));
            Crystal(quiver, new Vector3(ox, .05f, 0), .017f, .042f, hood, 0f);
        }
        // Капюшон, маска-бандана, раскраска, перо.
        Ico(rig.Head, new Vector3(0, .15f, .045f), new Vector3(.19f, .21f, .235f), hood);
        Ico(rig.Head, new Vector3(.148f, .10f, .02f), new Vector3(.068f, .155f, .175f), hood);
        Ico(rig.Head, new Vector3(-.148f, .10f, .02f), new Vector3(.068f, .155f, .175f), hood);
        Cone(rig.Head, new Vector3(0, .345f, .185f), .13f, .32f, hood, 6, false, 0f, new Vector3(-.85f, 0, 0));
        Cone(rig.Head, new Vector3(.03f, .32f, .155f), .085f, .22f, hoodDark, 5, false, 0f, new Vector3(-.95f, .22f, 0));
        Ico(rig.Head, new Vector3(0, .095f, -.115f), new Vector3(.125f, .10f, .08f), hoodDark);
        Box(rig.Head, new Vector3(0, .07f, -.178f), new Vector3(.155f, .03f, .028f), hood);
        Box(rig.Head, new Vector3(.10f, .06f, -.168f), new Vector3(.05f, .045f, .03f), hood, rot: new Vector3(0, 0, .25f));
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(rig.Head, new Vector3(sx * .08f, .065f, -.134f), new Vector3(.02f, .06f, .018f), hood, rot: new Vector3(0, 0, sx * .25f));
            Box(rig.Head, new Vector3(sx * .062f, .16f, -.148f), new Vector3(.04f, .012f, .018f), hood, rot: new Vector3(0, 0, -sx * .2f));
        }
        Ico(rig.Head, new Vector3(.06f, .21f, -.10f), new Vector3(.06f, .048f, .052f), leatherDark);
        Crystal(rig.Head, new Vector3(.19f, .28f, .03f), .044f, .13f, hood, 0f, new Vector3(-.2f, 0, -.55f));
        Crystal(rig.Head, new Vector3(.22f, .24f, .05f), .034f, .10f, bone, 0f, new Vector3(-.2f, 0, -.95f));
        Ico(rig.Head, new Vector3(.14f, .24f, -.075f), new Vector3(.034f, .034f, .03f), gold, 0, true);

        // Руки с кожаными рукавами, наручами и перчатками лучника.
        AddHumanArms(rig, hood, leather, leatherDark, leather, hood, false, leather, false, false, bulk);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            bool left = sx < 0;
            Node3D arm = left ? rig.ArmL : rig.ArmR;
            Node3D fore = left ? rig.ForeL : rig.ForeR;
            Cyl(arm, new Vector3(0, -.235f, 0), .09f * bulk, .05f, hoodDark, 8, 1f);
            Ico(fore, new Vector3(0, .02f, 0), new Vector3(.078f, .072f, .076f), leather, 1);
            Cyl(fore, new Vector3(0, -.10f, 0), .085f, .03f, FacetedPalette.C("#b58b3a"), 8, 1f);
            Cyl(fore, new Vector3(0, -.155f, 0), .083f, .03f, leatherDark, 8, 1f);
            Cyl(fore, new Vector3(0, -.21f, 0), .077f, .028f, FacetedPalette.C("#b58b3a"), 8, 1f);
            Box(fore, new Vector3(0, -.155f, -.08f), new Vector3(.04f, .15f, .026f), leatherDark, rot: new Vector3(0, 0, sx * .1f));
            Ico(fore, new Vector3(sx * .06f, -.11f, -.03f), new Vector3(.025f, .028f, .028f), gold, 0, true);
        }
        // Завязки капюшона, кожаный подсумок-колчан на бедре и заклёпки-обереги.
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(rig.Head, new Vector3(sx * .105f, .26f, -.02f), new Vector3(.03f, .12f, .03f), leather, rot: new Vector3(0, 0, sx * .18f), kind: CharTexKind.Leather);
            Ico(rig.Head, new Vector3(sx * .155f, .09f, -.075f), new Vector3(.024f, .024f, .02f), gold, 0, true);
            Box(rig.Chest, new Vector3(sx * .18f, .10f, .12f), new Vector3(.05f, .24f, .035f), hoodDark, rot: new Vector3(0, sx * -.25f, 0), kind: CharTexKind.Cloth);
        }
        Box(rig.Pelvis, new Vector3(.16f, -.15f, -.155f), new Vector3(.08f, .26f, .045f), leather, rot: new Vector3(.05f, 0, -.12f), kind: CharTexKind.Leather);
        Ico(rig.Pelvis, new Vector3(.18f, -.02f, -.17f), new Vector3(.045f, .045f, .03f), gold, 1, true);

        // Лук в левой руке.
        Cyl(rig.WeaponL, Vector3.Zero, .045f, .17f, leatherDark, 6, 1f);
        Box(rig.WeaponL, new Vector3(0, .255f, .025f), new Vector3(.052f, .40f, .058f), wood, rot: new Vector3(.26f, 0, 0));
        Box(rig.WeaponL, new Vector3(0, -.255f, .025f), new Vector3(.052f, .40f, .058f), wood, rot: new Vector3(-.26f, 0, 0));
        Crystal(rig.WeaponL, new Vector3(0, .465f, .095f), .036f, .072f, hood, 0f, new Vector3(.55f, 0, 0));
        Crystal(rig.WeaponL, new Vector3(0, -.465f, .095f), .036f, .072f, hood, 0f, new Vector3(-.55f, 0, 0));
        Box(rig.WeaponL, new Vector3(0, 0, .15f), new Vector3(.011f, .94f, .011f), bone);
        for (int i = 0; i < 3; i++) Cyl(rig.WeaponL, new Vector3(0, -.06f + i * .06f, 0), .05f, .02f, i == 1 ? hood : leather, 6, 1f);
        Box(rig.WeaponL, new Vector3(-.04f, .07f, -.03f), new Vector3(.07f, .026f, .042f), gold, true);
        // Стрела в правой руке.
        Cyl(rig.WeaponR, new Vector3(0, .10f, -.04f), .011f, .68f, wood, 6, 1f);
        Crystal(rig.WeaponR, new Vector3(0, .47f, -.04f), .026f, .07f, steel, 0f);
        Box(rig.WeaponR, new Vector3(0, -.17f, -.04f), new Vector3(.05f, .09f, .014f), hood);
        Box(rig.WeaponR, new Vector3(0, -.17f, -.04f), new Vector3(.014f, .09f, .05f), hoodDark);
        rig.WeaponShaft = Cyl(rig.WeaponL, Vector3.Zero, .001f, .001f, wood);
        return rig;
    }

    // ===== СЕТЕВИК =====

    private static CharacterRig BuildNetter(Node3D parent, Color accent)
    {
        var rig = CharacterRig.CreateHuman(parent, RigRole.Netter);
        Color cloth = accent;
        Color clothDark = Shade(accent, .55f);
        Color leather = FacetedPalette.Leather;
        Color leatherDark = FacetedPalette.LeatherDark;
        Color steel = FacetedPalette.Steel;
        Color steelDark = FacetedPalette.SteelDark;
        Color rope = FacetedPalette.C("#c8b98f");
        Color gold = FacetedPalette.Gold;
        float bulk = 1.0f;

        AddTorsoBase(rig, cloth, clothDark, leather, false, bulk);
        AddNeck(rig, HumanSkin, leatherDark, rope);
        AddHumanLegs(rig, clothDark, leather, leatherDark, cloth, rope, steelDark, false, bulk);
        AddHumanHead(rig, HumanSkin, FacetedPalette.Eye, FacetedPalette.LeatherDark, true);

        // Безрукавка, кожаный жилет с заклёпками, шарф через лицо, верёвочные обмотки.
        Ico(rig.Chest, new Vector3(0, .10f, -.05f), new Vector3(.235f, .19f, .155f), leather);
        Ico(rig.Spine, new Vector3(0, .06f, -.065f), new Vector3(.18f, .16f, .125f), leather);
        for (int i = 0; i < 4; i++)
        {
            Ico(rig.Chest, new Vector3(-.08f + i * .052f, .30f - Mathf.Abs(i - 1.5f) * .035f, -.16f), new Vector3(.025f, .026f, .02f), steel, 0, true);
            Ico(rig.Chest, new Vector3(-.08f + i * .052f, .16f - Mathf.Abs(i - 1.5f) * .03f, -.19f), new Vector3(.025f, .026f, .02f), steel, 0, true);
        }
        Box(rig.Chest, new Vector3(0, .13f, -.19f), new Vector3(.055f, .42f, .03f), leatherDark, rot: new Vector3(0, 0, .58f));
        for (int i = 0; i < 3; i++) Ico(rig.Chest, new Vector3(-.09f + i * .09f, .04f + i * .085f, -.20f), new Vector3(.036f, .036f, .022f), i == 1 ? rope : gold, 0);
        // Пояс с намоткой верёвки, крюки, мешочек с сетью.
        Cyl(rig.Pelvis, new Vector3(0, .06f, 0), .198f * bulk, .07f, leatherDark, 8, 1f);
        for (int i = 0; i < 3; i++) Cyl(rig.Pelvis, new Vector3(0, .035f - i * .032f, 0), .205f * bulk, .026f, i % 2 == 0 ? rope : FacetedPalette.C("#9c8a62"), 8, 1f, false, 0, new Vector3(.03f * i, .1f * i, .03f));
        Ico(rig.Pelvis, new Vector3(0, .06f, -.15f), new Vector3(.062f, .058f, .034f), steel, 1, true);
        Ico(rig.Pelvis, new Vector3(.19f, -.03f, -.06f), new Vector3(.085f, .11f, .085f), rope, 1);
        for (int i = 0; i < 3; i++) Cyl(rig.Pelvis, new Vector3(.19f, .0f - i * .035f, -.06f), .088f, .018f, i % 2 == 0 ? clothDark : leather, 8, 1f);
        Ico(rig.Pelvis, new Vector3(.19f, .04f, -.11f), new Vector3(.045f, .045f, .03f), gold, 0, true);
        // Юбка из ремней и сетчатая накидка.
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(rig.Pelvis, new Vector3(sx * .09f, -.19f, -.135f), new Vector3(.15f, .32f, .042f), cloth, rot: new Vector3(.04f, 0, sx * .07f));
            Box(rig.Pelvis, new Vector3(sx * .165f, -.18f, -.155f), new Vector3(.028f, .30f, .028f), clothDark, rot: new Vector3(.04f, 0, sx * .07f));
            Box(rig.Pelvis, new Vector3(sx * .245f, -.10f, 0), new Vector3(.042f, .24f, .19f), leather, rot: new Vector3(0, sx * -.08f, sx * .08f));
            Ico(rig.Pelvis, new Vector3(sx * .18f, -.02f, -.175f), new Vector3(.024f, .024f, .02f), steel, 0, true);
        }
        Box(rig.Pelvis, new Vector3(0, -.21f, .14f), new Vector3(.32f, .38f, .045f), clothDark);
        // Сетчатый плащ-сеть за спиной (ромбовидные ячейки).
        for (int r = 0; r < 4; r++)
        {
            for (int c = 0; c < 4; c++)
            {
                float ox = (c - 1.5f) * .13f + (r % 2 == 0 ? 0f : .065f);
                Box(rig.Chest, new Vector3(ox, .22f - r * .155f, .215f + r * .02f), new Vector3(.022f, .22f, .024f), rope, rot: new Vector3(-.1f, 0, .6f));
                Box(rig.Chest, new Vector3(ox, .22f - r * .155f, .22f + r * .02f), new Vector3(.022f, .22f, .024f), rope, rot: new Vector3(-.1f, 0, -.6f));
            }
        }
        Box(rig.Chest, new Vector3(0, .30f, .19f), new Vector3(.56f, .05f, .055f), leatherDark);
        for (int sx = -1; sx <= 1; sx += 2) Ico(rig.Chest, new Vector3(sx * .2f, .31f, -.15f), new Vector3(.05f, .05f, .034f), steel, 1, true);

        // Капюшон, маска с прорезями, шарф, гребень-плавник.
        Ico(rig.Head, new Vector3(0, .15f, .04f), new Vector3(.195f, .215f, .24f), cloth);
        Ico(rig.Head, new Vector3(.15f, .10f, .02f), new Vector3(.07f, .16f, .18f), cloth);
        Ico(rig.Head, new Vector3(-.15f, .10f, .02f), new Vector3(.07f, .16f, .18f), cloth);
        Cone(rig.Head, new Vector3(0, .37f, .14f), .14f, .36f, cloth, 6, false, 0f, new Vector3(-.55f, 0, 0));
        for (int i = 0; i < 3; i++) Crystal(rig.Head, new Vector3(0, .30f + i * .07f, .04f + i * .055f), .045f - i * .009f, .085f, clothDark, 0f, new Vector3(-.45f, 0, 0));
        Ico(rig.Head, new Vector3(0, .095f, -.115f), new Vector3(.13f, .12f, .08f), clothDark);
        Box(rig.Head, new Vector3(0, .11f, -.172f), new Vector3(.24f, .05f, .028f), steelDark, true);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            MeshInstance3D eye = Ico(rig.Head, new Vector3(sx * .055f, .11f, -.19f), new Vector3(.034f, .016f, .012f), FacetedPalette.Eye, 0, false, 2.2f);
            rig.EyeMeshes.Add(eye);
            Ico(rig.Head, new Vector3(sx * .055f, .11f, -.201f), new Vector3(.012f, .012f, .008f), clothDark, 0);
            Ico(rig.Head, new Vector3(sx * .09f, .06f, -.165f), new Vector3(.03f, .03f, .026f), steel, 1, true);
            Crystal(rig.Head, new Vector3(sx * .19f, .22f, .01f), .028f, .10f, rope, 0f, new Vector3(0, 0, -sx * .8f));
        }
        Box(rig.Head, new Vector3(0, .04f, -.168f), new Vector3(.14f, .028f, .028f), cloth);
        for (int i = 0; i < 3; i++) Ico(rig.Head, new Vector3((i - 1) * .036f, .06f, -.16f), new Vector3(.012f, .014f, .012f), steel, 0, true);

        // Руки с наручами, сетью на левой руке.
        AddHumanArms(rig, cloth, leather, leatherDark, clothDark, rope, false, leather, false, false, bulk);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            bool left = sx < 0;
            Node3D arm = left ? rig.ArmL : rig.ArmR;
            Node3D fore = left ? rig.ForeL : rig.ForeR;
            Ico(arm, new Vector3(sx * .03f, .07f, 0), new Vector3(.13f, .075f, .13f), leather);
            Cyl(arm, new Vector3(0, -.235f, 0), .092f, .045f, leatherDark, 8, 1f);
            Cyl(fore, new Vector3(0, -.10f, 0), .086f, .032f, rope, 8, 1f);
            Cyl(fore, new Vector3(0, -.16f, 0), .082f, .03f, leatherDark, 8, 1f);
            Cyl(fore, new Vector3(0, -.22f, 0), .074f, .028f, rope, 8, 1f);
            Box(fore, new Vector3(0, -.15f, -.08f), new Vector3(.034f, .14f, .028f), steel, true);
        }
        // Сеть-свёрток в левой руке: утяжелители и бухта верёвки.
        for (int i = 0; i < 3; i++)
        {
            Cyl(rig.WeaponL, new Vector3(0, -.04f - i * .045f, -.01f), .062f, .032f, i % 2 == 0 ? rope : FacetedPalette.C("#9c8a62"), 8, 1f, false, 0, new Vector3(.15f * i, .2f * i, 0));
        }
        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.Tau / 5f;
            Box(rig.WeaponL, new Vector3(Mathf.Cos(a) * .045f, -.17f, Mathf.Sin(a) * .045f), new Vector3(.018f, .28f, .018f), rope, rot: new Vector3(Mathf.Sin(a) * .18f, 0, Mathf.Cos(a) * .18f));
            Ico(rig.WeaponL, new Vector3(Mathf.Cos(a) * .075f, -.31f, Mathf.Sin(a) * .075f), new Vector3(.032f, .032f, .032f), steelDark, 1, true);
        }
        // Верёвочная бухта через плечо, костяные крючки на поясе и узел шарфа.
        for (int i = 0; i < 3; i++)
        {
            RingBlade(rig.Chest, new Vector3(-.16f, .14f, .16f), .105f + i * .012f, .03f, rope, false, 8, new Vector3(.4f, .25f, .8f), CharTexKind.Cloth);
        }
        for (int i = 0; i < 3; i++)
        {
            float ox = -.12f + i * .12f;
            Crystal(rig.Pelvis, new Vector3(ox, -.10f, -.19f), .026f, .085f, FacetedPalette.Bone, 0f, new Vector3(.1f, 0, (i - 1) * .35f), CharTexKind.Bone);
        }
        Ico(rig.Head, new Vector3(0, .02f, -.12f), new Vector3(.10f, .07f, .06f), clothDark, 0, kind: CharTexKind.Cloth);

        // Трезубец-гарпун в правой руке.
        Cyl(rig.WeaponR, new Vector3(0, .42f, 0), .034f, 2.18f, leatherDark, 6, .92f);
        for (int i = 0; i < 4; i++) Cyl(rig.WeaponR, new Vector3(0, -.25f + i * .09f, 0), .04f, .03f, i % 2 == 0 ? rope : leather, 6, 1f);
        Ico(rig.WeaponR, new Vector3(0, 1.54f, 0), new Vector3(.06f, .065f, .06f), steel, 1, true);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(rig.WeaponR, new Vector3(sx * .085f, 1.68f, 0), new Vector3(.026f, .30f, .034f), steel, true, rot: new Vector3(0, 0, -sx * .22f));
            Crystal(rig.WeaponR, new Vector3(sx * .14f, 1.86f, 0), .036f, .11f, steel, 0f, new Vector3(0, 0, -sx * .22f));
            Box(rig.WeaponR, new Vector3(sx * .05f, 1.56f, 0), new Vector3(.10f, .026f, .04f), gold, true);
        }
        Crystal(rig.WeaponR, new Vector3(0, 1.92f, 0), .046f, .15f, steel, 0f);
        Crystal(rig.WeaponR, new Vector3(0, 1.72f, 0), .035f, .07f, steel, 0f, new Vector3(Mathf.Pi, 0, 0));
        rig.WeaponShaft = Cyl(rig.WeaponR, Vector3.Zero, .001f, .001f, leatherDark);
        return rig;
    }

    // ===== ПОСЛУШНИК =====

    private static CharacterRig BuildAcolyte(Node3D parent, Color accent)
    {
        var rig = CharacterRig.CreateHuman(parent, RigRole.Acolyte);
        Color robe = accent;
        Color robeDark = Shade(accent, .55f);
        Color trim = FacetedPalette.MageAccent;
        Color gold = FacetedPalette.Gold;
        Color bone = FacetedPalette.Bone;
        Color violet = FacetedPalette.GlowViolet;
        Color wood = FacetedPalette.WoodDark;
        float bulk = .97f;

        AddTorsoBase(rig, robe, robeDark, robeDark, false, bulk);
        AddNeck(rig, FacetedPalette.LeatherDark, robeDark, trim);
        // Ряса: длинная, с подолом, разрезом и рунами.
        Cyl(rig.Pelvis, new Vector3(0, -.42f, .005f), .37f, .86f, robeDark, 8, .58f);
        Cyl(rig.Pelvis, new Vector3(0, -.80f, .005f), .378f, .06f, trim, 8, 1f);
        Cyl(rig.Pelvis, new Vector3(0, -.735f, .005f), .366f, .042f, robe, 8, 1f);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(rig.Pelvis, new Vector3(sx * .12f, -.40f, -.14f), new Vector3(.19f, .68f, .045f), robe, rot: new Vector3(.06f, 0, sx * .05f));
            Box(rig.Pelvis, new Vector3(sx * .04f, -.40f, -.163f), new Vector3(.034f, .66f, .028f), trim, rot: new Vector3(.06f, 0, sx * .05f));
            Box(rig.Pelvis, new Vector3(sx * .215f, -.38f, -.07f), new Vector3(.055f, .66f, .035f), robeDark, rot: new Vector3(.04f, 0, sx * .1f));
            for (int i = 0; i < 3; i++)
                Ico(rig.Pelvis, new Vector3(sx * .09f, -.20f - i * .14f, -.18f), new Vector3(.028f, .036f, .016f), i % 2 == 0 ? trim : robeDark, 0, false, i % 2 == 0 ? 1.6f : 0f);
        }
        Box(rig.Pelvis, new Vector3(0, -.42f, .215f), new Vector3(.44f, .68f, .05f), robeDark, rot: new Vector3(-.07f, 0, 0));
        Box(rig.Pelvis, new Vector3(0, -.77f, .215f), new Vector3(.42f, .05f, .06f), trim);
        // Накидка-пелерина, застёжки, руны на груди.
        Cyl(rig.Chest, new Vector3(0, .175f, .005f), .385f * bulk, .19f, robeDark, 8, .45f);
        Cyl(rig.Chest, new Vector3(0, .245f, .005f), .30f * bulk, .13f, robe, 8, .55f);
        Cyl(rig.Chest, new Vector3(0, .125f, .005f), .38f * bulk, .035f, trim, 8, 1f);
        Box(rig.Chest, new Vector3(0, .14f, -.16f), new Vector3(.085f, .34f, .035f), robeDark);
        Box(rig.Chest, new Vector3(0, .14f, -.183f), new Vector3(.032f, .32f, .024f), trim);
        for (int i = 0; i < 3; i++) Ico(rig.Chest, new Vector3(0, .26f - i * .09f, -.205f), new Vector3(.025f, .032f, .018f), i % 2 == 0 ? trim : violet, 0, false, 1.8f);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Ico(rig.Chest, new Vector3(sx * .17f, .30f, -.13f), new Vector3(.045f, .045f, .032f), gold, 1, true);
            Ico(rig.Chest, new Vector3(sx * .17f, .30f, -.157f), new Vector3(.022f, .022f, .018f), trim, 0, false, 1.8f);
            Box(rig.Chest, new Vector3(sx * .07f, .10f, -.155f) * bulk, new Vector3(.07f, .38f, .03f), trim, rot: new Vector3(0, 0, sx * .05f));
            Box(rig.Chest, new Vector3(sx * .07f, .11f, -.178f) * bulk, new Vector3(.032f, .34f, .022f), robeDark, rot: new Vector3(0, 0, sx * .05f));
        }
        // Пояс-верёвка, склянка, свиток, мешочек.
        Cyl(rig.Pelvis, new Vector3(0, .07f, 0), .185f * bulk, .055f, FacetedPalette.Leather, 8, 1f);
        Cyl(rig.Pelvis, new Vector3(0, .055f, 0), .18f * bulk, .025f, trim, 8, 1f);
        Ico(rig.Pelvis, new Vector3(-.055f, .06f, -.148f), new Vector3(.055f, .055f, .034f), gold, 1, true);
        Ico(rig.Pelvis, new Vector3(-.055f, .06f, -.172f), new Vector3(.024f, .026f, .02f), violet, 0, false, 2.0f);
        Ico(rig.Pelvis, new Vector3(-.19f, -.02f, -.06f), new Vector3(.07f, .09f, .075f), robeDark);
        Ico(rig.Pelvis, new Vector3(-.19f, .04f, -.09f), new Vector3(.074f, .034f, .045f), FacetedPalette.Leather);
        Cyl(rig.Pelvis, new Vector3(.185f, -.03f, -.03f), .036f, .25f, FacetedPalette.Leather, 6, 1f, false, 0, new Vector3(.15f, .2f, .25f));
        Ico(rig.Pelvis, new Vector3(.19f, .04f, -.03f), new Vector3(.04f, .03f, .04f), trim, 0);
        Cyl(rig.Pelvis, new Vector3(.14f, -.10f, -.145f), .032f, .14f, bone, 6, 1f, rot: new Vector3(.1f, 0, -.2f));
        Ico(rig.Pelvis, new Vector3(.14f, -.18f, -.155f), new Vector3(.04f, .04f, .036f), violet, 0, false, 2.0f);
        Cyl(rig.Pelvis, new Vector3(.14f, -.01f, -.14f), .02f, .04f, FacetedPalette.LeatherDark, 6, 1f);

        // Руки: широкие рукава, манжеты, светящиеся руны.
        AddHumanArms(rig, robe, robe, FacetedPalette.LeatherDark, robeDark, trim, false, robe, true, true, bulk);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            bool left = sx < 0;
            Node3D arm = left ? rig.ArmL : rig.ArmR;
            Node3D fore = left ? rig.ForeL : rig.ForeR;
            Ico(arm, new Vector3(0, .02f, 0), new Vector3(.11f, .095f, .10f) * bulk, robeDark);
            Cyl(arm, new Vector3(0, -.235f, 0), .092f * bulk, .04f, trim, 8, 1f);
            Cyl(fore, new Vector3(0, -.185f, 0), .132f * bulk, .045f, robeDark, 8, 1f);
            Cyl(fore, new Vector3(0, -.245f, 0), .14f * bulk, .03f, trim, 8, 1f);
            Ico(fore, new Vector3(sx * .06f, -.20f, -.105f), new Vector3(.03f, .045f, .022f), violet, 0, false, 2.0f);
            Ico(fore, new Vector3(sx * .04f, -.15f, -.11f), new Vector3(.024f, .026f, .022f), gold, 0, true);
        }
        // Голова в глубоком капюшоне: тьма, глаза, руны, оскал.
        Ico(rig.Head, new Vector3(0, .145f, .045f), new Vector3(.195f, .215f, .24f), robe);
        Ico(rig.Head, new Vector3(.155f, .105f, .015f), new Vector3(.072f, .165f, .185f), robe);
        Ico(rig.Head, new Vector3(-.155f, .105f, .015f), new Vector3(.072f, .165f, .185f), robe);
        Cone(rig.Head, new Vector3(0, .36f, .14f), .155f, .34f, robe, 6, false, 0f, new Vector3(-.45f, 0, 0));
        Cone(rig.Head, new Vector3(0, .33f, .21f), .10f, .24f, robeDark, 5, false, 0f, new Vector3(-.7f, .25f, .1f));
        Ico(rig.Head, new Vector3(0, .105f, -.055f), new Vector3(.115f, .15f, .11f), FacetedPalette.LeatherDark);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            MeshInstance3D eye = Ico(rig.Head, new Vector3(sx * .046f, .12f, -.16f), new Vector3(.028f, .02f, .018f), violet, 0, false, 2.6f);
            rig.EyeMeshes.Add(eye);
            Ico(rig.Head, new Vector3(sx * .052f, .165f, -.158f), new Vector3(.06f, .016f, .022f), trim, rot: new Vector3(0, 0, sx * .22f));
            Ico(rig.Head, new Vector3(sx * .05f, .075f, -.148f), new Vector3(.036f, .034f, .028f), robeDark, 0);
            Crystal(rig.Head, new Vector3(sx * .075f, .045f, -.152f), .018f, .045f, bone, 0f, new Vector3(.1f, 0, -sx * .2f));
            Ico(rig.Head, new Vector3(sx * .14f, .22f, -.02f), new Vector3(.032f, .04f, .028f), trim, 0, false, 1.6f);
        }
        Box(rig.Head, new Vector3(0, .04f, -.152f), new Vector3(.08f, .026f, .024f), FacetedPalette.LeatherDark);
        for (int i = 0; i < 3; i++) Ico(rig.Head, new Vector3((i - 1) * .026f, .04f, -.166f), new Vector3(.011f, .016f, .012f), bone, 0);
        // Полумесяц на лбу капюшона.
        RingBlade(rig.Head, new Vector3(0, .255f, -.158f), .052f, .024f, gold, true, 8, new Vector3(Mathf.Pi * .5f, 0, .4f));
        Ico(rig.Head, new Vector3(0, .255f, -.178f), new Vector3(.024f, .024f, .018f), violet, 0, false, 2.2f);

        // Парящие свечи-огни у плеч и печать-полумесяц на посохе.
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Cyl(rig.Chest, new Vector3(sx * .32f, .22f, -.12f), .022f, .09f, FacetedPalette.Priest, 6, 1f, kind: CharTexKind.Cloth);
            Ico(rig.Chest, new Vector3(sx * .32f, .275f, -.12f), new Vector3(.032f, .045f, .032f), violet, 0, false, 2.2f);
            Crystal(rig.Chest, new Vector3(sx * .32f, .165f, -.12f), .014f, .04f, FacetedPalette.PriestDark, 0f, new Vector3(Mathf.Pi, 0, 0), CharTexKind.Bone);
        }
        Box(rig.Chest, new Vector3(0, .13f, -.21f), new Vector3(.032f, .30f, .026f), trim, rot: new Vector3(0, 0, .78f), kind: CharTexKind.Cloth);
        Box(rig.Chest, new Vector3(0, .13f, -.21f), new Vector3(.032f, .30f, .026f), gold, true, rot: new Vector3(0, 0, -.78f));

        // Посох с черепом и осколками кристалла.
        Cyl(rig.WeaponR, new Vector3(0, .48f, 0), .042f, 1.95f, wood, 6, .9f);
        for (int i = 0; i < 6; i++) Cyl(rig.WeaponR, new Vector3(0, .12f + i * .22f, 0), .048f, .028f, i % 2 == 0 ? FacetedPalette.Wood : trim, 6, 1f);
        Cyl(rig.WeaponR, new Vector3(0, -.355f, 0), .048f, .05f, FacetedPalette.LeatherDark, 6, 1f);
        Cone(rig.WeaponR, new Vector3(0, -.455f, 0), .042f, .09f, FacetedPalette.Steel, 6, true, 0f, new Vector3(Mathf.Pi, 0, 0));
        Ico(rig.WeaponR, new Vector3(0, 1.46f, 0), new Vector3(.13f, .125f, .12f), bone, 1);
        Ico(rig.WeaponR, new Vector3(0, 1.38f, -.035f), new Vector3(.085f, .06f, .075f), bone, 0);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Ico(rig.WeaponR, new Vector3(sx * .045f, 1.47f, -.103f), new Vector3(.034f, .032f, .026f), FacetedPalette.LeatherDark, 0);
            Ico(rig.WeaponR, new Vector3(sx * .045f, 1.47f, -.118f), new Vector3(.017f, .017f, .012f), violet, 0, false, 2.4f);
            Crystal(rig.WeaponR, new Vector3(sx * .13f, 1.56f, .0f), .032f, .10f, trim, 0f, new Vector3(0, 0, -sx * .55f));
        }
        Box(rig.WeaponR, new Vector3(0, 1.37f, -.095f), new Vector3(.045f, .03f, .022f), FacetedPalette.LeatherDark);
        Crystal(rig.WeaponR, new Vector3(0, 1.67f, 0f), .07f, .17f, violet, 2.6f);
        Crystal(rig.WeaponR, new Vector3(.085f, 1.62f, .0f), .036f, .10f, trim, 2.2f, new Vector3(0, 0, -.45f));
        Crystal(rig.WeaponR, new Vector3(-.085f, 1.62f, .0f), .036f, .10f, trim, 2.2f, new Vector3(0, 0, .45f));
        Cyl(rig.WeaponR, new Vector3(0, 1.57f, 0), .056f, .03f, gold, 8, 1f, true, 0f, new Vector3(Mathf.Pi * .5f, 0, 0));
        Box(rig.WeaponR, new Vector3(0, 1.17f, -.03f), new Vector3(.075f, .22f, .028f), trim, rot: new Vector3(.08f, 0, .06f));
        Box(rig.WeaponR, new Vector3(0, 1.05f, -.034f), new Vector3(.06f, .07f, .026f), robeDark, rot: new Vector3(.08f, 0, .06f));
        // Маленький светящийся кристалл над левой рукой.
        Ico(rig.WeaponL, new Vector3(0, .105f, -.05f), new Vector3(.055f, .055f, .055f), violet, 1, false, 2.4f);
        Cyl(rig.WeaponL, new Vector3(0, .105f, -.05f), .082f, .02f, gold, 8, 1f, true, 0f, new Vector3(.75f, .3f, .4f));
        rig.WeaponShaft = Cyl(rig.WeaponR, Vector3.Zero, .001f, .001f, wood);
        return rig;
    }

    // ===== ФАНАТИК =====

    private static CharacterRig BuildFanatic(Node3D parent, Color accent)
    {
        var rig = CharacterRig.CreateHuman(parent, RigRole.Fanatic);
        Color cloth = accent;
        Color clothDark = Shade(accent, .58f);
        Color ivory = FacetedPalette.Priest;
        Color ivoryDark = FacetedPalette.PriestDark;
        Color gold = FacetedPalette.Gold;
        Color bone = FacetedPalette.Bone;
        Color steel = FacetedPalette.Steel;
        Color steelDark = FacetedPalette.SteelDark;
        Color crimson = FacetedPalette.C("#8f2b2b");
        float bulk = 1.02f;

        AddTorsoBase(rig, cloth, clothDark, FacetedPalette.Leather, false, bulk);
        AddNeck(rig, HumanSkin, clothDark, crimson);
        // Ботинки и обмотки.
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Node3D foot = sx < 0 ? rig.FootL : rig.FootR;
            Ico(foot, new Vector3(0, -.025f, -.075f), new Vector3(.09f, .065f, .16f) * bulk, FacetedPalette.LeatherDark);
            Box(foot, new Vector3(0, -.06f, -.07f), new Vector3(.16f, .03f, .30f) * bulk, FacetedPalette.LeatherDark);
            Ico(foot, new Vector3(0, -.015f, -.19f), new Vector3(.077f, .058f, .075f) * bulk, steelDark, 1, true);
            Box(foot, new Vector3(0, -.012f, -.20f), new Vector3(.065f, .035f, .04f), gold, true);
        }
        // Рваная ряса фанатика, подпоясанная верёвкой.
        Cyl(rig.Pelvis, new Vector3(0, -.42f, .005f), .39f, .84f, clothDark, 8, .58f);
        Cyl(rig.Pelvis, new Vector3(0, -.79f, .005f), .398f, .06f, crimson, 8, 1f);
        Cyl(rig.Pelvis, new Vector3(0, -.72f, .005f), .386f, .04f, cloth, 8, 1f);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(rig.Pelvis, new Vector3(sx * .12f, -.39f, -.15f), new Vector3(.20f, .66f, .045f), cloth, rot: new Vector3(.05f, 0, sx * .05f));
            Box(rig.Pelvis, new Vector3(sx * .04f, -.40f, -.173f), new Vector3(.034f, .64f, .028f), crimson, rot: new Vector3(.05f, 0, sx * .05f));
            Box(rig.Pelvis, new Vector3(sx * .225f, -.37f, -.07f), new Vector3(.06f, .63f, .035f), clothDark, rot: new Vector3(.04f, 0, sx * .1f));
            for (int i = 0; i < 4; i++)
            {
                float ox = sx * (.15f + i * .022f);
                Crystal(rig.Pelvis, new Vector3(ox, -.74f - (i % 2) * .03f, -.14f + i * .055f), .034f, .085f, i % 2 == 0 ? clothDark : cloth, 0f, new Vector3(.06f, 0, sx * .1f));
            }
        }
        Box(rig.Pelvis, new Vector3(0, -.43f, .24f), new Vector3(.47f, .68f, .05f), clothDark, rot: new Vector3(-.07f, 0, 0));
        for (int i = 0; i < 4; i++)
        {
            float ox = (i - 1.5f) * .115f;
            Box(rig.Pelvis, new Vector3(ox, -.42f, .27f), new Vector3(.06f, .64f, .03f), i % 2 == 0 ? cloth : clothDark, rot: new Vector3(-.07f, 0, ox * .12f));
        }
        Box(rig.Pelvis, new Vector3(0, -.775f, .24f), new Vector3(.46f, .05f, .06f), crimson);
        for (int i = 0; i < 5; i++)
        {
            float ox = (i - 2) * .095f;
            Crystal(rig.Pelvis, new Vector3(ox, -.86f - (i % 2) * .03f, .17f), .036f, .075f, i % 2 == 0 ? cloth : crimson, 0f, new Vector3(-.12f, 0, ox * .3f));
        }
        // Пелерина-капюшон с капюшоном и бахромой.
        Cyl(rig.Chest, new Vector3(0, .175f, .005f), .40f * bulk, .20f, clothDark, 8, .45f);
        Cyl(rig.Chest, new Vector3(0, .25f, .005f), .31f * bulk, .135f, cloth, 8, .55f);
        Cyl(rig.Chest, new Vector3(0, .125f, .005f), .395f * bulk, .035f, gold, 8, 1f, true);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Ico(rig.Chest, new Vector3(sx * .2f, .31f, -.13f), new Vector3(.05f, .05f, .036f), gold, 1, true);
            Ico(rig.Chest, new Vector3(sx * .2f, .31f, -.158f), new Vector3(.024f, .024f, .018f), crimson, 0);
        }
        // Верёвочный пояс с узлами, цепь, ключи, нож, книга в петле.
        Cyl(rig.Pelvis, new Vector3(0, .07f, 0), .20f * bulk, .065f, FacetedPalette.LeatherDark, 8, 1f);
        for (int i = 0; i < 3; i++) Cyl(rig.Pelvis, new Vector3(0, .075f - i * .018f, 0), .205f * bulk, .014f, FacetedPalette.C("#c8b98f"), 8, 1f, false, 0, new Vector3(.04f * i, 0, .03f));
        Ico(rig.Pelvis, new Vector3(0, .055f, -.155f), new Vector3(.066f, .062f, .034f), gold, 1, true);
        Ico(rig.Pelvis, new Vector3(0, .055f, -.18f), new Vector3(.03f, .03f, .02f), crimson, 0);
        for (int i = 0; i < 7; i++)
        {
            float a = i * .42f;
            Ico(rig.Pelvis, new Vector3(.15f + Mathf.Sin(a) * .045f, -.04f - i * .038f, -.17f), new Vector3(.022f, .022f, .022f), i % 3 == 0 ? gold : steel, 0, true);
        }
        Box(rig.Pelvis, new Vector3(.15f, -.33f, -.17f), new Vector3(.02f, .085f, .02f), gold, true);
        Box(rig.Pelvis, new Vector3(.15f, -.31f, -.17f), new Vector3(.065f, .02f, .02f), gold, true);
        Ico(rig.Pelvis, new Vector3(-.2f, -.02f, -.06f), new Vector3(.08f, .095f, .08f), FacetedPalette.Leather);
        Ico(rig.Pelvis, new Vector3(-.2f, .045f, -.09f), new Vector3(.085f, .035f, .048f), FacetedPalette.LeatherDark);
        Box(rig.Pelvis, new Vector3(.21f, -.12f, -.09f), new Vector3(.065f, .24f, .06f), crimson, rot: new Vector3(.1f, 0, -.08f));
        Box(rig.Pelvis, new Vector3(.215f, -.12f, -.125f), new Vector3(.04f, .20f, .022f), gold, true, rot: new Vector3(.1f, 0, -.08f));
        // Цепи на предплечьях и руках, широкие рукава.
        AddHumanArms(rig, cloth, FacetedPalette.Leather, HumanSkin, clothDark, crimson, false, FacetedPalette.Leather, true, false, bulk);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            bool left = sx < 0;
            Node3D arm = left ? rig.ArmL : rig.ArmR;
            Node3D fore = left ? rig.ForeL : rig.ForeR;
            Ico(arm, new Vector3(sx * .02f, .065f, 0), new Vector3(.115f, .075f, .115f) * bulk, clothDark);
            Cyl(arm, new Vector3(0, -.24f, 0), .096f * bulk, .045f, crimson, 8, 1f);
            Cyl(fore, new Vector3(0, -.08f, 0), .09f * bulk, .035f, gold, 8, 1f, true);
            Cyl(fore, new Vector3(0, -.14f, 0), .13f * bulk, .21f, FacetedPalette.Leather, 8, .55f);
            Cyl(fore, new Vector3(0, -.25f, 0), .138f * bulk, .032f, gold, 8, 1f, true);
            for (int i = 0; i < 4; i++)
            {
                Cyl(fore, new Vector3(0, -.09f - i * .035f, 0), .096f * bulk, .02f, i % 2 == 0 ? steel : steelDark, 8, 1f, true, 0f, new Vector3(.08f * i, 0, .1f * i));
            }
            Box(fore, new Vector3(0, -.13f, -.105f * bulk), new Vector3(.055f, .18f, .028f), crimson);
            Box(fore, new Vector3(0, -.14f, -.125f * bulk), new Vector3(.022f, .13f, .02f), gold, true);
        }
        // Голова: измождённое лицо, седые космы, окровавленная повязка, ошейник.
        AddHumanHead(rig, FacetedPalette.C("#c2b294"), FacetedPalette.Eye, FacetedPalette.LeatherDark, true);
        Ico(rig.Head, new Vector3(0, .16f, .005f), new Vector3(.155f, .17f, .16f), clothDark);
        Ico(rig.Head, new Vector3(.14f, .10f, .01f), new Vector3(.06f, .15f, .16f), clothDark);
        Ico(rig.Head, new Vector3(-.14f, .10f, .01f), new Vector3(.06f, .15f, .16f), clothDark);
        Cone(rig.Head, new Vector3(0, .33f, .13f), .11f, .28f, cloth, 6, false, 0f, new Vector3(-.65f, 0, 0));
        Cyl(rig.Head, new Vector3(0, .215f, -.005f), .155f, .06f, FacetedPalette.C("#d8d2c4"), 8, .9f);
        Cyl(rig.Head, new Vector3(0, .21f, -.005f), .158f, .03f, crimson, 8, 1f);
        Ico(rig.Head, new Vector3(.11f, .185f, -.11f), new Vector3(.05f, .04f, .04f), FacetedPalette.C("#7a2626"), 0);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            MeshInstance3D eye = Ico(rig.Head, new Vector3(sx * .052f, .112f, -.158f), new Vector3(.024f, .018f, .018f), FacetedPalette.Eye, 0, false, 2.4f);
            rig.EyeMeshes.Add(eye);
            Ico(rig.Head, new Vector3(sx * .052f, .112f, -.173f), new Vector3(.011f, .012f, .008f), FacetedPalette.LeatherDark, 0);
            Ico(rig.Head, new Vector3(sx * .06f, .07f, -.13f), new Vector3(.036f, .035f, .03f), FacetedPalette.C("#9c9278"), 0);
            Crystal(rig.Head, new Vector3(sx * .135f, .03f, -.02f), .045f, .16f, FacetedPalette.C("#d8d2c4"), 0f, new Vector3(0, 0, -sx * .12f));
            Box(rig.Head, new Vector3(sx * .115f, .10f, -.04f), new Vector3(.025f, .12f, .05f), FacetedPalette.C("#d8d2c4"), rot: new Vector3(0, 0, -sx * .1f));
            Box(rig.Head, new Vector3(sx * .055f, .16f, -.15f), new Vector3(.06f, .016f, .022f), FacetedPalette.LeatherDark, rot: new Vector3(0, 0, sx * .28f));
        }
        Crystal(rig.Head, new Vector3(0, -.11f, -.12f), .075f, .19f, FacetedPalette.C("#d8d2c4"), 0f, new Vector3(.12f, 0, 0));
        Crystal(rig.Head, new Vector3(.052f, -.085f, -.11f), .046f, .13f, FacetedPalette.C("#b8b2a4"), 0f, new Vector3(.1f, 0, .2f));
        Crystal(rig.Head, new Vector3(-.052f, -.085f, -.11f), .046f, .13f, FacetedPalette.C("#b8b2a4"), 0f, new Vector3(.1f, 0, -.2f));
        Box(rig.Head, new Vector3(0, .035f, -.152f), new Vector3(.07f, .018f, .024f), FacetedPalette.C("#5a2a2a"));
        // Ошейник с шипами и обрывком цепи.
        Cyl(rig.Neck, new Vector3(0, -.005f, 0), .088f, .04f, steelDark, 8, 1f, true);
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.Tau / 6f;
            Crystal(rig.Neck, new Vector3(Mathf.Cos(a) * .09f, -.005f, Mathf.Sin(a) * .09f), .02f, .045f, steel, 0f, new Vector3(Mathf.Sin(a) * 1.5f, 0, -Mathf.Cos(a) * 1.5f));
        }
        for (int i = 0; i < 4; i++) Ico(rig.Neck, new Vector3(.085f + i * .02f, -.04f - i * .035f, -.04f - (i % 2) * .02f), new Vector3(.024f, .026f, .024f), i % 2 == 0 ? steel : steelDark, 0, true);

        // Костяные шипы на плечах, клеймо на лбу и обрывок цепи на поясе.
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Ico(rig.Chest, new Vector3(sx * .24f, .38f, -.02f), new Vector3(.085f, .06f, .085f), bone, 0, kind: CharTexKind.Bone);
            Crystal(rig.Chest, new Vector3(sx * .26f, .44f, -.02f), .032f, .09f, bone, 0f, new Vector3(0, 0, -sx * .55f), CharTexKind.Bone);
            Crystal(rig.Chest, new Vector3(sx * .21f, .42f, .02f), .026f, .07f, bone, 0f, new Vector3(0, 0, -sx * .25f), CharTexKind.Bone);
            Ico(rig.ArmL, new Vector3(sx * .11f, .05f, .06f), new Vector3(.03f, .035f, .025f), steel, 0, true);
        }
        Crystal(rig.Head, new Vector3(0, .155f, -.158f), .028f, .045f, FacetedPalette.GlowAmber, 2.4f, new Vector3(0, 0, .78f));
        Box(rig.Pelvis, new Vector3(.185f, -.25f, -.16f), new Vector3(.028f, .16f, .022f), steelDark, rot: new Vector3(0, 0, -.2f), kind: CharTexKind.Metal);

        // Молот-молотило с шипами (двуручный, в правой руке).
        Cyl(rig.WeaponR, new Vector3(0, .36f, 0), .042f, 1.72f, FacetedPalette.WoodDark, 6, .92f);
        for (int i = 0; i < 5; i++) Cyl(rig.WeaponR, new Vector3(0, -.18f + i * .085f, 0), .048f, .034f, i % 2 == 0 ? crimson : FacetedPalette.Leather, 6, 1f);
        Ico(rig.WeaponR, new Vector3(0, -.33f, 0), new Vector3(.056f, .065f, .056f), gold, 1, true);
        Ico(rig.WeaponR, new Vector3(0, -.40f, 0), new Vector3(.055f, .04f, .055f), steelDark, 1, true);
        Ico(rig.WeaponR, new Vector3(0, 1.24f, 0), new Vector3(.17f, .15f, .15f), steel, 1, true);
        Cyl(rig.WeaponR, new Vector3(0, 1.24f, 0), .19f, .07f, steelDark, 8, 1f, true, 0f, new Vector3(Mathf.Pi * .5f, 0, 0));
        Cyl(rig.WeaponR, new Vector3(0, 1.24f, 0), .17f, .085f, gold, 8, 1f, true, 0f, new Vector3(0, 0, 0));
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.Tau / 6f;
            float y = (i % 2 == 0) ? 1.24f : 1.24f;
            Vector3 dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            Crystal(rig.WeaponR, dir * .21f + new Vector3(0, y, 0), .04f, .10f, steel, 0f, new Vector3(Mathf.Sin(a) * 1.3f, 0, -Mathf.Cos(a) * 1.3f));
        }
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Pi * .5f + .4f;
            Vector3 dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            Ico(rig.WeaponR, dir * .15f + new Vector3(0, 1.24f, 0), new Vector3(.04f, .04f, .04f), gold, 0, true);
        }
        Crystal(rig.WeaponR, new Vector3(0, 1.43f, 0), .045f, .10f, FacetedPalette.GlowHoly, 2.0f);
        Box(rig.WeaponR, new Vector3(0, 1.05f, -.03f), new Vector3(.095f, .22f, .028f), crimson, rot: new Vector3(.06f, 0, .05f));
        Box(rig.WeaponR, new Vector3(0, .93f, -.035f), new Vector3(.075f, .07f, .026f), cloth, rot: new Vector3(.06f, 0, .05f));
        rig.WeaponShaft = Cyl(rig.WeaponR, Vector3.Zero, .001f, .001f, FacetedPalette.WoodDark);
        return rig;
    }
}
