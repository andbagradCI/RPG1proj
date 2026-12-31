using System;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

public static partial class FacetedCharacters
{
    // ===== Общие части гуманоидов =====

    private static void AddTorsoBase(CharacterRig rig, Color cloth, Color clothDark, Color armor, bool plate, float bulk = 1f)
    {
        Ico(rig.Pelvis, new Vector3(0, 0f, 0), new Vector3(.20f, .15f, .145f) * bulk, clothDark, 1, kind: CharTexKind.Cloth);
        Ico(rig.Spine, new Vector3(0, .08f, 0), new Vector3(.175f, .20f, .13f) * bulk, cloth, 1, kind: CharTexKind.Cloth);
        Ico(rig.Chest, new Vector3(0, .10f, 0), new Vector3(.245f, .21f, .155f) * bulk, cloth, 1, kind: CharTexKind.Cloth);
        Ico(rig.Chest, new Vector3(0, .29f, 0), new Vector3(.19f, .09f, .12f) * bulk, clothDark, 1, kind: CharTexKind.Cloth);
        // Складки/оборка на талии и воротниковый валик.
        Box(rig.Spine, new Vector3(0, .005f, -.115f) * bulk, new Vector3(.26f, .045f, .035f) * bulk, clothDark, kind: CharTexKind.Cloth);
        Box(rig.Chest, new Vector3(0, .235f, .125f) * bulk, new Vector3(.24f, .05f, .035f) * bulk, clothDark, kind: CharTexKind.Cloth);
        if (plate)
        {
            Ico(rig.Chest, new Vector3(0, .10f, -.035f), new Vector3(.258f, .205f, .17f) * bulk, armor, 1, true);
            Ico(rig.Chest, new Vector3(0, .22f, -.13f), new Vector3(.155f, .10f, .065f) * bulk, armor, 1, true);
            Box(rig.Chest, new Vector3(0, .13f, -.202f) * bulk, new Vector3(.038f, .25f, .03f) * bulk, armor, true);
            // Кромка нагрудника и заклёпки по краю.
            for (int sx = -1; sx <= 1; sx += 2)
            {
                Box(rig.Chest, new Vector3(sx * .115f, .17f, -.175f) * bulk, new Vector3(.026f, .17f, .024f) * bulk, armor, true, rot: new Vector3(0, sx * .18f, sx * .28f));
                Ico(rig.Chest, new Vector3(sx * .155f, .10f, -.145f) * bulk, new Vector3(.028f, .028f, .022f) * bulk, armor, 1, true);
            }
            // Задняя пластина кирасы.
            Box(rig.Chest, new Vector3(0, .12f, .118f) * bulk, new Vector3(.26f, .22f, .035f) * bulk, armor, true);
        }
        else
        {
            // Мягкие складки-заломы на груди.
            Box(rig.Chest, new Vector3(0, .17f, -.125f) * bulk, new Vector3(.13f, .025f, .025f) * bulk, clothDark, rot: new Vector3(0, 0, .12f), kind: CharTexKind.Cloth);
        }
    }

    private static void AddNeck(CharacterRig rig, Color skin, Color collar, Color accent, bool gorget = false)
    {
        Cyl(rig.Neck, new Vector3(0, .04f, 0), .064f, .15f, skin, 8, .92f, kind: CharTexKind.SkinHuman);
        Ico(rig.Neck, new Vector3(0, .04f, 0), new Vector3(.07f, .075f, .065f), skin, 1, kind: CharTexKind.SkinHuman);
        if (gorget)
        {
            Cyl(rig.Chest, new Vector3(0, .365f, 0), .102f, .06f, collar, 8, 1f, true);
            Cyl(rig.Chest, new Vector3(0, .405f, 0), .091f, .045f, accent, 8, 1f, true);
            Cyl(rig.Neck, new Vector3(0, .01f, 0), .083f, .045f, collar, 8, 1f, true);
            Ico(rig.Chest, new Vector3(0, .36f, -.088f), new Vector3(.042f, .038f, .028f), accent, 1, true);
        }
        else
        {
            Cyl(rig.Chest, new Vector3(0, .36f, 0), .098f, .055f, collar, 8, 1f, kind: CharTexKind.Cloth);
            Cyl(rig.Chest, new Vector3(0, .395f, 0), .086f, .035f, accent, 8, 1f, kind: CharTexKind.Cloth);
            // Шарф/оборка узлом спереди.
            Ico(rig.Chest, new Vector3(.04f, .35f, -.10f), new Vector3(.045f, .04f, .03f), accent, 0, kind: CharTexKind.Cloth);
            Box(rig.Chest, new Vector3(.05f, .30f, -.11f), new Vector3(.045f, .11f, .025f), accent, rot: new Vector3(0, 0, -.25f), kind: CharTexKind.Cloth);
        }
    }

    private static void AddHumanHead(CharacterRig rig, Color skin, Color eyeColor, Color hair, bool addEyes = true)
    {
        Color dark = FacetedPalette.LeatherDark;
        // Череп, скулы, челюсть, подбородок.
        Ico(rig.Head, new Vector3(0, .10f, -.005f), new Vector3(.135f, .16f, .15f), skin, 1, kind: CharTexKind.SkinHuman);
        Ico(rig.Head, new Vector3(0, .015f, -.04f), new Vector3(.098f, .075f, .095f), skin, 1, kind: CharTexKind.SkinHuman);
        Ico(rig.Head, new Vector3(0, -.018f, -.088f), new Vector3(.072f, .045f, .062f), skin, 0, kind: CharTexKind.SkinHuman);
        // Надбровная дуга, переносица, нос, скулы, углы челюсти.
        Box(rig.Head, new Vector3(0, .148f, -.128f), new Vector3(.20f, .026f, .05f), skin, rot: new Vector3(-.18f, 0, 0), kind: CharTexKind.SkinHuman);
        Box(rig.Head, new Vector3(0, .118f, -.152f), new Vector3(.032f, .062f, .034f), skin, kind: CharTexKind.SkinHuman);
        Ico(rig.Head, new Vector3(0, .095f, -.158f), new Vector3(.036f, .042f, .045f), skin, 0, kind: CharTexKind.SkinHuman);
        Ico(rig.Head, new Vector3(0, .072f, -.175f), new Vector3(.041f, .033f, .032f), skin, 0, kind: CharTexKind.SkinHuman);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Ico(rig.Head, new Vector3(sx * .137f, .095f, 0f), new Vector3(.025f, .046f, .036f), skin, 0, kind: CharTexKind.SkinHuman);
            Ico(rig.Head, new Vector3(sx * .052f, .115f, -.138f), new Vector3(.043f, .032f, .03f), dark, 0, kind: CharTexKind.Leather);
            if (addEyes)
            {
                MeshInstance3D eye = Ico(rig.Head, new Vector3(sx * .052f, .116f, -.149f), new Vector3(.024f, .02f, .018f), eyeColor, 0, false, 2.4f);
                rig.EyeMeshes.Add(eye);
                Ico(rig.Head, new Vector3(sx * .052f, .116f, -.164f), new Vector3(.009f, .011f, .008f), dark, 0, kind: CharTexKind.Hair);
            }
            Box(rig.Head, new Vector3(sx * .052f, .158f, -.148f), new Vector3(.066f, .017f, .024f), hair, rot: new Vector3(0, 0, sx * .14f), kind: CharTexKind.Hair);
            Ico(rig.Head, new Vector3(sx * .078f, .068f, -.112f), new Vector3(.045f, .04f, .038f), skin, 0, kind: CharTexKind.SkinHuman);
            Ico(rig.Head, new Vector3(sx * .088f, .022f, -.062f), new Vector3(.03f, .042f, .042f), skin, 0, kind: CharTexKind.SkinHuman);
        }
        // Рот, губы, складка подбородка.
        Box(rig.Head, new Vector3(0, .03f, -.147f), new Vector3(.058f, .011f, .02f), dark, kind: CharTexKind.Leather);
        Box(rig.Head, new Vector3(0, .04f, -.158f), new Vector3(.046f, .01f, .016f), skin.Lightened(.06f), kind: CharTexKind.SkinHuman);
        Ico(rig.Head, new Vector3(0, .008f, -.108f), new Vector3(.045f, .03f, .035f), skin, 0, kind: CharTexKind.SkinHuman);
    }

    private static void AddHumanHands(CharacterRig rig, Color palm, Color fingers, float bulk = 1f)
    {
        CharTexKind palmKind = CharacterTextures.Resolve(palm, false, CharTexKind.Auto);
        CharTexKind fingerKind = CharacterTextures.Resolve(fingers, false, CharTexKind.Auto);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            bool left = sx < 0;
            Node3D hand = left ? rig.HandL : rig.HandR;
            Ico(hand, new Vector3(0, -.065f, -.008f), new Vector3(.06f, .078f, .055f) * bulk, palm, 1, kind: palmKind);
            Ico(hand, new Vector3(0, -.105f, -.02f), new Vector3(.06f, .03f, .04f) * bulk, fingers, 0, kind: fingerKind);
            // Костяшки и фаланги.
            for (int f = 0; f < 4; f++)
            {
                float ox = (f - 1.5f) * .032f * bulk;
                Box(hand, new Vector3(ox, -.145f, -.025f), new Vector3(.023f, .075f, .034f) * bulk, fingers, rot: new Vector3(.18f, 0, 0), kind: fingerKind);
                Ico(hand, new Vector3(ox, -.125f, -.043f * bulk), new Vector3(.016f, .014f, .014f) * bulk, fingers, 0, kind: fingerKind);
                Ico(hand, new Vector3(ox, -.184f, -.038f), new Vector3(.014f, .018f, .018f) * bulk, fingers, 0, kind: fingerKind);
            }
            // Большой палец — с внутренней стороны кисти (к телу).
            int inner = left ? 1 : -1;
            Box(hand, new Vector3(inner * .056f * bulk, -.07f, -.035f), new Vector3(.034f, .07f, .036f) * bulk, fingers, rot: new Vector3(.15f, 0, -inner * .55f), kind: fingerKind);
            Ico(hand, new Vector3(inner * .075f * bulk, -.108f, -.055f), new Vector3(.02f, .025f, .022f) * bulk, fingers, 0, kind: fingerKind);
            // Тыльная пластина кисти.
            Box(hand, new Vector3(0, -.055f, .028f * bulk), new Vector3(.086f, .07f, .02f) * bulk, palm, kind: palmKind);
        }
    }

    private static void AddHumanLegs(CharacterRig rig, Color thigh, Color shin, Color boot, Color cuff, Color trim, Color armor, bool plate, float bulk = 1f)
    {
        for (int sx = -1; sx <= 1; sx += 2)
        {
            bool left = sx < 0;
            Node3D thighJ = left ? rig.ThighL : rig.ThighR;
            Node3D shinJ = left ? rig.ShinL : rig.ShinR;
            Node3D footJ = left ? rig.FootL : rig.FootR;
            Ico(thighJ, Vector3.Zero, new Vector3(.115f, .12f, .11f) * bulk, thigh);
            Cyl(thighJ, new Vector3(0, -.215f, 0), .103f * bulk, .43f, thigh, 6, .86f, plate);
            if (plate)
            {
                Cyl(thighJ, new Vector3(0, -.19f, 0), .112f * bulk, .30f, armor, 6, .86f, true);
                Cyl(thighJ, new Vector3(0, -.06f, 0), .115f * bulk, .045f, trim, 8, 1f, true);
                Cyl(thighJ, new Vector3(0, -.335f, 0), .102f * bulk, .04f, armor, 8, 1f, true);
            }
            else
            {
                Cyl(thighJ, new Vector3(0, -.275f, 0), .108f * bulk, .06f, trim, 8, 1f);
                Box(thighJ, new Vector3(sx * .098f * bulk, -.22f, -.02f), new Vector3(.02f, .30f, .035f) * bulk, trim, rot: new Vector3(0, 0, sx * .03f));
            }
            Ico(shinJ, Vector3.Zero, new Vector3(.09f, .095f, .09f) * bulk, plate ? armor : FacetedPalette.LeatherDark, 1, plate);
            if (plate)
            {
                Ico(shinJ, new Vector3(0, -.02f, -.078f) * bulk, new Vector3(.092f, .105f, .068f) * bulk, armor, 1, true);
                Box(shinJ, new Vector3(0, -.02f, -.128f) * bulk, new Vector3(.034f, .12f, .03f) * bulk, trim, true);
                Box(shinJ, new Vector3(sx * .09f * bulk, -.005f, -.005f), new Vector3(.06f, .075f, .06f) * bulk, armor, true, rot: new Vector3(0, 0, sx * .3f));
            }
            else
            {
                Ico(shinJ, new Vector3(0, -.015f, -.07f) * bulk, new Vector3(.088f, .085f, .065f) * bulk, FacetedPalette.Leather, 1);
                Ico(shinJ, new Vector3(0, -.06f, -.105f) * bulk, new Vector3(.026f, .03f, .022f) * bulk, trim, 0);
            }
            Cyl(shinJ, new Vector3(0, -.20f, 0), .085f * bulk, .40f, shin, 6, .85f, plate);
            Cyl(shinJ, new Vector3(0, -.275f, 0), .093f * bulk, .25f, boot, 8, .86f, plate);
            Cyl(shinJ, new Vector3(0, -.155f, 0), .099f * bulk, .055f, cuff, 8, 1f, plate);
            Cyl(shinJ, new Vector3(0, -.285f, 0), .095f * bulk, .03f, trim, 8, 1f);
            Cyl(shinJ, new Vector3(0, -.355f, 0), .089f * bulk, .028f, trim, 8, 1f);
            Box(shinJ, new Vector3(0, -.285f, -.088f * bulk), new Vector3(.036f, .032f, .024f) * bulk, trim, metal: true);
            Ico(footJ, new Vector3(0, -.025f, -.075f), new Vector3(.09f, .067f, .17f) * bulk, boot);
            Box(footJ, new Vector3(0, -.062f, -.07f), new Vector3(.16f, .032f, .33f) * bulk, FacetedPalette.LeatherDark);
            Ico(footJ, new Vector3(0, -.018f, -.205f), new Vector3(.077f, .058f, .078f) * bulk, plate ? armor : FacetedPalette.Leather, 1, plate);
            Box(footJ, new Vector3(0, -.022f, -.118f), new Vector3(.13f, .04f, .06f) * bulk, trim, metal: true);
            // Каблук и носочно-пяточные накладки.
            Box(footJ, new Vector3(0, -.072f, .035f), new Vector3(.115f, .04f, .075f) * bulk, FacetedPalette.LeatherDark, kind: CharTexKind.Leather);
            Box(footJ, new Vector3(0, -.048f, -.225f), new Vector3(.14f, .03f, .05f) * bulk, plate ? armor : FacetedPalette.Leather, metal: plate);
            // Наколенник (у не-латных — кожаный со вставкой).
            if (!plate)
            {
                Ico(shinJ, new Vector3(0, -.015f, -.078f) * bulk, new Vector3(.072f, .078f, .052f) * bulk, trim, 0);
                Ico(shinJ, new Vector3(0, -.02f, -.108f) * bulk, new Vector3(.034f, .036f, .024f) * bulk, FacetedPalette.LeatherDark, 0);
            }
            else
            {
                // Гребень на голени.
                Box(shinJ, new Vector3(0, -.2f, -.085f * bulk), new Vector3(.03f, .3f, .026f) * bulk, armor, true);
            }
        }
    }

    private static void AddHumanArms(CharacterRig rig, Color upper, Color foreCol, Color handCol, Color shoulder, Color accent, bool plate, Color bracer, bool puffed, bool wideCuff, float bulk = 1f)
    {
        for (int sx = -1; sx <= 1; sx += 2)
        {
            bool left = sx < 0;
            Node3D arm = left ? rig.ArmL : rig.ArmR;
            Node3D fore = left ? rig.ForeL : rig.ForeR;
            Ico(arm, new Vector3(0, .01f, 0), new Vector3(.11f, .105f, .105f) * bulk, shoulder, 1, plate);
            Cyl(arm, new Vector3(0, -.145f, 0), .085f * bulk, .29f, upper, 6, .94f, plate);
            if (puffed)
            {
                Ico(arm, new Vector3(0, -.145f, 0), new Vector3(.108f, .145f, .108f) * bulk, upper);
                Cyl(arm, new Vector3(0, -.245f, 0), .090f * bulk, .035f, accent, 8, 1f, plate);
            }
            else
            {
                Cyl(arm, new Vector3(0, -.06f, 0), .092f * bulk, .04f, accent, 8, 1f, plate);
                Cyl(arm, new Vector3(0, -.19f, 0), .082f * bulk, .035f, accent, 8, 1f, plate);
            }
            Ico(fore, Vector3.Zero, new Vector3(.076f, .078f, .076f) * bulk, accent, 1, plate);
            Cyl(fore, new Vector3(0, -.135f, 0), .072f * bulk, .27f, foreCol, 6, .82f, plate);
            if (wideCuff)
            {
                Cyl(fore, new Vector3(0, -.18f, 0), .155f * bulk, .22f, foreCol, 8, .52f);
                Cyl(fore, new Vector3(0, -.285f, 0), .162f * bulk, .04f, accent, 8, 1f, plate);
                Cyl(fore, new Vector3(0, -.085f, 0), .10f * bulk, .035f, FacetedPalette.Gold, 8, 1f, true);
            }
            else
            {
                Cyl(fore, new Vector3(0, -.155f, 0), .082f * bulk, .16f, bracer, 8, .9f, plate);
                Cyl(fore, new Vector3(0, -.09f, 0), .085f * bulk, .035f, accent, 8, 1f, plate);
                Cyl(fore, new Vector3(0, -.225f, 0), .073f * bulk, .035f, accent, 8, 1f, plate);
                if (plate)
                {
                    Box(fore, new Vector3(0, -.155f, -.084f * bulk), new Vector3(.032f, .14f, .03f) * bulk, accent, true);
                    Ico(fore, new Vector3(0, .0f, -.06f) * bulk, new Vector3(.062f, .06f, .06f) * bulk, accent, 1, true);
                }
            }
            Cyl(fore, new Vector3(0, -.255f, 0), .064f * bulk, .035f, accent, 8, 1f, plate);
        }
        AddHumanHands(rig, handCol, handCol, bulk);
    }

    private static void AddShield(CharacterRig rig, Color baseCol, Color face, Color accent, bool round = true)
    {
        Node3D fore = rig.ForeL;
        RingBlade(fore, new Vector3(-.115f, -.015f, -.15f), .275f, .055f, baseCol, true, round ? 8 : 10, new Vector3(Mathf.Pi * .5f, 0, 0));
        RingBlade(fore, new Vector3(-.115f, -.015f, -.185f), .225f, .035f, face, false, round ? 8 : 10, new Vector3(Mathf.Pi * .5f, 0, 0), kind: CharTexKind.Cloth);
        RingBlade(fore, new Vector3(-.115f, -.015f, -.175f), .252f, .03f, accent, true, 10, new Vector3(Mathf.Pi * .5f, 0, 0));
        // Доски/сектора на лице щита.
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Pi * .25f;
            Box(fore, new Vector3(-.115f, -.015f, -.206f), new Vector3(.30f, .018f, .016f), face.Darkened(.22f), rot: new Vector3(0, 0, a), kind: CharTexKind.Wood);
        }
        Ico(fore, new Vector3(-.115f, -.015f, -.225f), new Vector3(.078f, .078f, .05f), accent, 1, true);
        Box(fore, new Vector3(-.175f, -.015f, -.215f), new Vector3(.042f, .26f, .028f), accent, true, rot: new Vector3(0, 0, -.45f));
        Box(fore, new Vector3(-.055f, -.015f, -.215f), new Vector3(.042f, .26f, .028f), accent, true, rot: new Vector3(0, 0, .45f));
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.Pi * .25f + Mathf.Pi * .125f;
            Ico(fore, new Vector3(-.115f + Mathf.Cos(a) * .185f, -.015f + Mathf.Sin(a) * .185f, -.212f), new Vector3(.024f, .024f, .02f), accent, 0, true);
        }
        // Кромка умбона и кожаный ремень хвата.
        RingBlade(fore, new Vector3(-.115f, -.015f, -.213f), .092f, .022f, baseCol, true, 8, new Vector3(Mathf.Pi * .5f, 0, 0));
        Box(fore, new Vector3(-.115f, -.015f, -.12f), new Vector3(.05f, .3f, .03f), FacetedPalette.LeatherDark, kind: CharTexKind.Leather);
    }

    private static void AddCape(CharacterRig rig, Color main, Color trim, float topY, float bottomY, float width, float z = .19f)
    {
        float centerY = (topY + bottomY) * .5f;
        float height = Mathf.Abs(topY - bottomY);
        Color mainDark = main.Darkened(.18f);
        Color mainLight = main.Lightened(.06f);
        // Верхняя пелерина на плечах.
        Box(rig.Chest, new Vector3(0, topY - .025f, z - .015f), new Vector3(width * 1.12f, .10f, .06f), mainDark, rot: new Vector3(-.12f, 0, 0), kind: CharTexKind.Cloth);
        // Центральное полотнище и две боковые складки, расходящиеся книзу.
        Box(rig.Chest, new Vector3(0, centerY, z + .01f), new Vector3(width * .56f, height, .05f), main, rot: new Vector3(-.07f, 0, 0), kind: CharTexKind.Cloth);
        Box(rig.Chest, new Vector3(-width * .27f, centerY - .01f, z - .005f), new Vector3(width * .24f, height * .98f, .05f), mainDark, rot: new Vector3(-.07f, .18f, .035f), kind: CharTexKind.Cloth);
        Box(rig.Chest, new Vector3(width * .27f, centerY - .01f, z - .005f), new Vector3(width * .24f, height * .98f, .05f), mainDark, rot: new Vector3(-.07f, -.18f, -.035f), kind: CharTexKind.Cloth);
        // Вертикальные складки и кант.
        for (int i = -1; i <= 1; i++)
        {
            Box(rig.Chest, new Vector3(i * width * .17f, centerY - .01f, z + .036f), new Vector3(width * .055f, height * .92f, .03f), i == 0 ? mainLight : mainDark, rot: new Vector3(-.07f, 0, i * .02f), kind: CharTexKind.Cloth);
        }
        Box(rig.Chest, new Vector3(0, centerY + .02f, z + .052f), new Vector3(width * .15f, height * .88f, .028f), trim, rot: new Vector3(-.07f, 0, 0), kind: CharTexKind.Cloth);
        // Рваный зубчатый подол.
        for (int i = 0; i < 5; i++)
        {
            float ox = (i - 2) * width * .20f;
            float extra = (i % 2 == 0) ? .07f : .015f;
            Box(rig.Chest, new Vector3(ox, bottomY - extra * .5f + .015f, z + .004f), new Vector3(width * .19f, extra + .04f, .045f), i % 2 == 0 ? main : mainDark, rot: new Vector3(-.07f, 0, ox * .08f), kind: CharTexKind.Cloth);
        }
        // Застёжка-пластрон под воротом.
        Box(rig.Chest, new Vector3(0, topY - .055f, z + .038f), new Vector3(width * .58f, .045f, .04f), trim, rot: new Vector3(-.12f, 0, 0), kind: CharTexKind.Cloth);
    }

    // ===== РЫЦАРЬ =====

    private static CharacterRig BuildKnight(Node3D parent, bool warlord)
    {
        var rig = CharacterRig.CreateHuman(parent, RigRole.Knight);
        Color cloth = FacetedPalette.KnightCloth;
        Color clothDark = FacetedPalette.KnightClothDark;
        Color steel = FacetedPalette.Steel;
        Color steelDark = FacetedPalette.SteelDark;
        Color gold = FacetedPalette.Gold;
        float bulk = 1.04f;

        AddTorsoBase(rig, cloth, clothDark, steel, true, bulk);
        AddNeck(rig, HumanSkin, steelDark, gold, true);
        AddHumanLegs(rig, steelDark, steelDark, steelDark, steel, gold, steel, true, bulk);
        AddHumanHead(rig, HumanSkin, gold, FacetedPalette.LeatherDark, false);

        // Шея, горжет, бармица.
        Ico(rig.Neck, new Vector3(0, .02f, 0), new Vector3(.122f, .07f, .112f), steelDark, 1, true);
        Ico(rig.Neck, new Vector3(0, .015f, .06f), new Vector3(.15f, .11f, .10f), steelDark, 1, true);
        Ico(rig.Chest, new Vector3(0, .365f, -.07f), new Vector3(.11f, .065f, .055f), steel, 1, true);

        // Шлем: купол, гребень, козырёк, щёки, забрало, плюмаж.
        Ico(rig.Head, new Vector3(0, .14f, -.005f), new Vector3(.165f, .18f, .185f), steel, 1, true);
        Ico(rig.Head, new Vector3(0, .175f, -.11f), new Vector3(.155f, .075f, .09f), steel, 1, true);
        Box(rig.Head, new Vector3(0, .065f, -.135f), new Vector3(.27f, .055f, .04f), gold, true);
        Cyl(rig.Head, new Vector3(0, .055f, -.005f), .162f, .07f, steelDark, 8, 1f, true);
        Box(rig.Head, new Vector3(0, .125f, -.162f), new Vector3(.20f, .045f, .05f), FacetedPalette.LeatherDark);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Ico(rig.Head, new Vector3(sx * .10f, .035f, -.06f), new Vector3(.075f, .095f, .09f), steelDark, 1, true);
            Ico(rig.Head, new Vector3(sx * .108f, .045f, -.12f), new Vector3(.026f, .026f, .022f), gold, 0, true);
            MeshInstance3D eye = Ico(rig.Head, new Vector3(sx * .052f, .123f, -.185f), new Vector3(.024f, .016f, .016f), gold, 0, false, 2.4f);
            rig.EyeMeshes.Add(eye);
            for (int i = 0; i < 3; i++)
            {
                Box(rig.Head, new Vector3(sx * .075f, .005f - i * .022f, -.154f), new Vector3(.026f, .011f, .022f), FacetedPalette.LeatherDark, rot: new Vector3(0, 0, sx * .12f));
            }
        }
        Ico(rig.Head, new Vector3(0, .01f, -.10f), new Vector3(.115f, .062f, .075f), steel, 1, true);
        Box(rig.Head, new Vector3(0, .015f, -.178f), new Vector3(.036f, .075f, .03f), gold, true);
        Box(rig.Head, new Vector3(0, .31f, .015f), new Vector3(.04f, .26f, .055f), steelDark, true);
        for (int i = 0; i < 6; i++)
        {
            float t = i / 5f;
            Vector3 p = new Vector3(0, .315f + Mathf.Sin(t * Mathf.Pi) * .085f, .18f - t * .36f);
            Ico(rig.Head, p, new Vector3(.062f, .075f + Mathf.Sin(t * Mathf.Pi) * .045f, .050f) * 1.35f, i % 2 == 0 ? cloth : clothDark, 1, kind: CharTexKind.Cloth);
        }
        // Золотые «крылья» на шлеме, заклёпки и чеканка по краю кирасы.
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Crystal(rig.Head, new Vector3(sx * .19f, .22f, .03f), .05f, .14f, gold, 0f, new Vector3(.1f, 0, -sx * .9f));
            Crystal(rig.Head, new Vector3(sx * .165f, .27f, .02f), .036f, .10f, gold, 0f, new Vector3(.1f, 0, -sx * .45f));
            Ico(rig.Head, new Vector3(sx * .155f, .12f, -.02f), new Vector3(.03f, .03f, .03f), gold, 0, true);
            Box(rig.Chest, new Vector3(sx * .115f, .105f, -.19f) * bulk, new Vector3(.03f, .12f, .025f), gold, true, rot: new Vector3(0, sx * .2f, sx * .25f));
        }

        // Фаулды, набедренники, табард, герб.
        Cyl(rig.Spine, new Vector3(0, -.015f, 0), .215f * bulk, .085f, steelDark, 8, 1f, true);
        Cyl(rig.Spine, new Vector3(0, .045f, 0), .223f * bulk, .06f, steel, 8, 1f, true);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(rig.Pelvis, new Vector3(sx * .125f, -.10f, -.145f), new Vector3(.16f, .31f, .045f), steel, true, rot: new Vector3(.04f, 0, sx * .10f));
            Box(rig.Pelvis, new Vector3(sx * .18f, -.09f, -.165f), new Vector3(.035f, .30f, .03f), gold, true, rot: new Vector3(.04f, 0, sx * .10f));
            Ico(rig.Pelvis, new Vector3(sx * .13f, -.22f, -.178f), new Vector3(.025f, .025f, .022f), gold, 0, true);
            Box(rig.Pelvis, new Vector3(sx * .255f, -.10f, 0f), new Vector3(.045f, .28f, .20f), steelDark, true, rot: new Vector3(0, sx * -.08f, sx * .08f));
        }
        Box(rig.Pelvis, new Vector3(0, -.16f, -.19f), new Vector3(.28f, .45f, .035f), gold, true);
        Box(rig.Pelvis, new Vector3(0, -.155f, -.212f), new Vector3(.235f, .42f, .03f), cloth);
        Box(rig.Pelvis, new Vector3(.055f, -.15f, -.235f), new Vector3(.035f, .39f, .022f), clothDark);
        Box(rig.Pelvis, new Vector3(-.05f, -.15f, -.235f), new Vector3(.03f, .39f, .022f), clothDark);
        Ico(rig.Pelvis, new Vector3(0, -.035f, -.247f), new Vector3(.062f, .062f, .025f), gold, 1, true);
        Ico(rig.Chest, new Vector3(0, .16f, -.195f), new Vector3(.068f, .078f, .035f), gold, 1, true);
        Ico(rig.Chest, new Vector3(0, .16f, -.22f), new Vector3(.036f, .045f, .025f), clothDark, 1);
        Cyl(rig.Pelvis, new Vector3(0, .065f, 0), .222f * bulk, .055f, FacetedPalette.LeatherDark, 8, 1f);
        Ico(rig.Pelvis, new Vector3(0, .065f, -.175f), new Vector3(.064f, .058f, .032f), gold, 1, true);
        Ico(rig.Pelvis, new Vector3(0, .065f, -.20f), new Vector3(.028f, .032f, .022f), cloth, 0);
        Ico(rig.Pelvis, new Vector3(-.20f, -.015f, -.09f), new Vector3(.085f, .10f, .075f), FacetedPalette.Leather);
        Box(rig.Pelvis, new Vector3(.215f, -.10f, -.04f), new Vector3(.055f, .36f, .055f), FacetedPalette.LeatherDark, rot: new Vector3(.05f, 0, .08f));
        Ico(rig.Pelvis, new Vector3(.23f, .075f, -.04f), new Vector3(.05f, .035f, .04f), gold, 0, true);

        // Плащ, застёжки, подкладка.
        AddCape(rig, clothDark, gold, .34f, -.58f, .56f);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Ico(rig.Chest, new Vector3(sx * .195f, .31f, -.125f), new Vector3(.058f, .058f, .045f), gold, 1, true);
            Ico(rig.Chest, new Vector3(sx * .195f, .31f, -.155f), new Vector3(.027f, .027f, .02f), cloth, 0);
        }

        // Руки, наплечники, налокотники, латные перчатки.
        AddHumanArms(rig, steel, steelDark, steelDark, steelDark, gold, true, steel, false, false, bulk);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            bool left = sx < 0;
            Node3D arm = left ? rig.ArmL : rig.ArmR;
            Node3D fore = left ? rig.ForeL : rig.ForeR;
            Node3D hand = left ? rig.HandL : rig.HandR;
            Ico(arm, new Vector3(sx * .07f, .0f, 0), new Vector3(.16f, .095f, .15f), steelDark, 1, true);
            Ico(arm, new Vector3(sx * .035f, .06f, 0), new Vector3(.175f, .105f, .165f), steel, 1, true);
            Box(arm, new Vector3(sx * .025f, .16f, 0), new Vector3(.045f, .175f, .17f), steel, true, rot: new Vector3(0, 0, -sx * .22f));
            Box(arm, new Vector3(sx * .015f, .235f, 0), new Vector3(.04f, .035f, .18f), gold, true, rot: new Vector3(0, 0, -sx * .22f));
            Ico(arm, new Vector3(sx * .19f, .065f, -.02f), new Vector3(.052f, .052f, .052f), gold, 1, true);
            Ico(arm, new Vector3(sx * .06f, -.03f, -.13f), new Vector3(.026f, .026f, .022f), gold, 0, true);
            Ico(fore, new Vector3(sx * .065f, .035f, .02f), new Vector3(.075f, .09f, .075f), steel, 1, true);
            Ico(fore, new Vector3(sx * .07f, .025f, -.02f), new Vector3(.03f, .03f, .03f), gold, 0, true);
            Box(fore, new Vector3(sx * .012f, -.06f, -.085f), new Vector3(.05f, .21f, .035f), steel, true, rot: new Vector3(.08f, 0, 0));
            Ico(fore, new Vector3(sx * .07f, -.01f, -.10f), new Vector3(.07f, .07f, .04f), steel, 1, true);
            Ico(hand, new Vector3(0, -.07f, .015f), new Vector3(.064f, .078f, .06f), steel, 1, true);
            for (int i = 0; i < 3; i++)
            {
                Ico(hand, new Vector3((i - 1) * .034f, -.06f, .052f), new Vector3(.014f, .014f, .012f), gold, 0, true);
            }
        }

        AddShield(rig, steelDark, cloth, gold, true);

        // Меч в правой руке.
        MeshInstance3D blade = Box(rig.WeaponR, new Vector3(0, .52f, 0), new Vector3(.065f, .84f, .028f), steel, true);
        rig.WeaponShaft = blade;
        Crystal(rig.WeaponR, new Vector3(0, 1.015f, 0), .036f, .085f, steel, 0f);
        Box(rig.WeaponR, new Vector3(0, .52f, .017f), new Vector3(.020f, .68f, .014f), steelDark, true);
        Box(rig.WeaponR, new Vector3(0, .095f, 0), new Vector3(.27f, .05f, .065f), gold, true);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Ico(rig.WeaponR, new Vector3(sx * .145f, .095f, 0), new Vector3(.042f, .042f, .047f), gold, 1, true);
            Crystal(rig.WeaponR, new Vector3(sx * .172f, .13f, 0), .024f, .045f, gold, 0f, new Vector3(0, 0, -sx * .45f));
        }
        Ico(rig.WeaponR, new Vector3(0, .095f, -.038f), new Vector3(.027f, .027f, .02f), cloth, 0);
        rig.WeaponHead = Ico(rig.WeaponR, new Vector3(0, .095f, -.038f), new Vector3(.027f, .027f, .02f), cloth, 0);
        Cyl(rig.WeaponR, new Vector3(0, -.02f, 0), .031f, .18f, FacetedPalette.LeatherDark, 6, 1f);
        for (int i = 0; i < 4; i++) Cyl(rig.WeaponR, new Vector3(0, -.07f + i * .034f, 0), .034f, .014f, i % 2 == 0 ? gold : FacetedPalette.Leather, 6, 1f);
        Ico(rig.WeaponR, new Vector3(0, -.125f, 0), new Vector3(.05f, .05f, .05f), gold, 1, true);
        return rig;
    }

    // ===== ДУЭЛЯНТ =====

    private static CharacterRig BuildDuelist(Node3D parent)
    {
        var rig = CharacterRig.CreateHuman(parent, RigRole.Duelist);
        Color coat = FacetedPalette.Duelist;
        Color coatDark = FacetedPalette.DuelistDark;
        Color accent = FacetedPalette.DuelistAccent;
        Color leather = FacetedPalette.Leather;
        Color leatherDark = FacetedPalette.LeatherDark;
        Color bone = FacetedPalette.Bone;
        Color steel = FacetedPalette.Steel;
        Color gold = FacetedPalette.Gold;
        float bulk = .97f;

        AddTorsoBase(rig, coat, coatDark, coatDark, false, bulk);
        AddNeck(rig, HumanSkin, coatDark, accent);
        AddHumanLegs(rig, coatDark, coatDark, leatherDark, leather, accent, leather, false, bulk);
        AddHumanHead(rig, HumanSkin, FacetedPalette.Eye, leatherDark, true);

        // Жилет, рубашка, лацканы, пуговицы, рюши.
        Box(rig.Chest, new Vector3(0, .13f, -.148f), new Vector3(.16f, .35f, .045f), bone);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(rig.Chest, new Vector3(sx * .105f, .17f, -.155f), new Vector3(.065f, .36f, .035f), coatDark, rot: new Vector3(0, 0, sx * -.28f));
            Box(rig.Chest, new Vector3(sx * .14f, .16f, -.176f), new Vector3(.02f, .34f, .024f), accent, rot: new Vector3(0, 0, sx * -.28f));
            Ico(rig.Chest, new Vector3(sx * .105f, .30f, -.19f), new Vector3(.03f, .03f, .02f), gold, 0, true);
        }
        for (int i = 0; i < 4; i++)
        {
            Ico(rig.Chest, new Vector3(0, .07f - i * .062f, -.168f), new Vector3(.021f, .021f, .02f), gold, 0, true);
            if (i < 3) Ico(rig.Chest, new Vector3(0, .10f - i * .062f, -.188f), new Vector3(.05f, .026f, .028f), bone, 0);
        }
        // Жабо и шейный платок.
        for (int i = 0; i < 5; i++)
        {
            float ox = (i - 2) * .034f;
            Ico(rig.Chest, new Vector3(ox, .36f - Mathf.Abs(ox) * .55f, -.148f), new Vector3(.07f, .055f, .045f), i % 2 == 0 ? bone : FacetedPalette.C("#d8ccb0"), 0);
        }
        Cyl(rig.Neck, new Vector3(0, -.015f, -.012f), .088f, .04f, accent, 8, 1f);
        Ico(rig.Neck, new Vector3(0, -.02f, -.104f), new Vector3(.034f, .036f, .028f), gold, 1, true);
        Ico(rig.Neck, new Vector3(0, -.02f, -.13f), new Vector3(.018f, .02f, .016f), coat, 0);
        Box(rig.Chest, new Vector3(.085f, .325f, -.13f), new Vector3(.06f, .26f, .035f), bone, rot: new Vector3(-.1f, 0, .22f));
        Box(rig.Chest, new Vector3(-.085f, .325f, -.13f), new Vector3(.06f, .26f, .035f), bone, rot: new Vector3(-.1f, 0, -.22f));
        // Высокий воротник.
        Box(rig.Chest, new Vector3(.10f, .375f, .045f), new Vector3(.075f, .20f, .085f), coat, rot: new Vector3(-.28f, 0, .26f));
        Box(rig.Chest, new Vector3(-.10f, .375f, .045f), new Vector3(.075f, .20f, .085f), coat, rot: new Vector3(-.28f, 0, -.26f));
        Box(rig.Chest, new Vector3(.135f, .40f, .045f), new Vector3(.06f, .045f, .075f), accent, rot: new Vector3(-.28f, 0, .26f));
        Box(rig.Chest, new Vector3(-.135f, .40f, .045f), new Vector3(.06f, .045f, .075f), accent, rot: new Vector3(-.28f, 0, -.26f));
        Box(rig.Chest, new Vector3(0, .355f, .11f), new Vector3(.21f, .15f, .055f), coatDark, rot: new Vector3(.12f, 0, 0));

        // Пояс-кушак, пряжка, сумка, футляр для свитков.
        Cyl(rig.Pelvis, new Vector3(0, .06f, 0), .185f * bulk, .08f, accent, 8, 1f);
        Cyl(rig.Pelvis, new Vector3(0, .04f, 0), .19f * bulk, .035f, leatherDark, 8, 1f);
        Ico(rig.Pelvis, new Vector3(.035f, .055f, -.155f), new Vector3(.066f, .064f, .036f), gold, 1, true);
        Ico(rig.Pelvis, new Vector3(.035f, .055f, -.178f), new Vector3(.03f, .032f, .022f), coat, 0);
        Box(rig.Pelvis, new Vector3(-.10f, -.08f, -.15f), new Vector3(.085f, .30f, .035f), accent, rot: new Vector3(.05f, 0, .08f));
        Box(rig.Pelvis, new Vector3(-.04f, -.06f, -.155f), new Vector3(.065f, .24f, .032f), coatDark, rot: new Vector3(.05f, 0, -.05f));
        Ico(rig.Pelvis, new Vector3(.20f, -.02f, -.06f), new Vector3(.075f, .10f, .08f), leather);
        Ico(rig.Pelvis, new Vector3(.20f, .05f, -.09f), new Vector3(.08f, .04f, .05f), leatherDark);
        Ico(rig.Pelvis, new Vector3(.20f, .025f, -.13f), new Vector3(.022f, .022f, .018f), gold, 0, true);
        Cyl(rig.Pelvis, new Vector3(-.20f, -.06f, .04f), .038f, .28f, leather, 6, 1f, rot: new Vector3(.1f, .2f, .25f));
        Cyl(rig.Pelvis, new Vector3(-.207f, .04f, .044f), .041f, .025f, accent, 6, 1f, rot: new Vector3(.1f, .2f, .25f));
        Cyl(rig.Pelvis, new Vector3(-.214f, -.115f, .037f), .041f, .025f, accent, 6, 1f, rot: new Vector3(.1f, .2f, .25f));

        // Полы и фалды длинного плаща.
        Box(rig.Pelvis, new Vector3(0, -.25f, .16f), new Vector3(.37f, .62f, .055f), coat);
        Box(rig.Pelvis, new Vector3(0, -.24f, .195f), new Vector3(.27f, .56f, .035f), coatDark);
        for (int i = 0; i < 3; i++)
        {
            float ox = (i - 1) * .115f;
            Box(rig.Pelvis, new Vector3(ox, -.25f, .225f), new Vector3(.055f, .60f, .03f), i == 1 ? coat : coatDark, rot: new Vector3(-.06f, 0, ox * .15f));
        }
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(rig.Pelvis, new Vector3(sx * .17f, -.22f, .015f), new Vector3(.17f, .50f, .055f), coat, rot: new Vector3(.0f, sx * -.18f, sx * .12f));
            Box(rig.Pelvis, new Vector3(sx * .27f, -.20f, .07f), new Vector3(.04f, .48f, .04f), accent, rot: new Vector3(0, sx * -.18f, sx * .12f));
            Box(rig.Pelvis, new Vector3(sx * .13f, -.22f, -.14f), new Vector3(.12f, .47f, .04f), coat, rot: new Vector3(.04f, 0, sx * .10f));
            Box(rig.Pelvis, new Vector3(sx * .185f, -.21f, -.165f), new Vector3(.032f, .45f, .028f), accent, rot: new Vector3(.04f, 0, sx * .10f));
            Ico(rig.Pelvis, new Vector3(sx * .12f, -.05f, -.182f), new Vector3(.024f, .024f, .02f), gold, 0, true);
            Ico(rig.Pelvis, new Vector3(sx * .15f, -.17f, -.185f), new Vector3(.02f, .02f, .018f), gold, 0, true);
        }
        Box(rig.Pelvis, new Vector3(0, -.45f, .18f), new Vector3(.46f, .055f, .06f), accent);

        // Асимметричная полумантия на левом плече.
        Box(rig.Chest, new Vector3(-.13f, .10f, .20f), new Vector3(.26f, .52f, .045f), coatDark, rot: new Vector3(-.08f, 0, -.12f));
        Box(rig.Chest, new Vector3(-.16f, .07f, .235f), new Vector3(.20f, .48f, .03f), coat, rot: new Vector3(-.08f, 0, -.12f));
        Box(rig.Chest, new Vector3(-.245f, .05f, .225f), new Vector3(.035f, .48f, .03f), accent, rot: new Vector3(-.08f, 0, -.12f));
        Ico(rig.Chest, new Vector3(-.15f, .35f, -.13f), new Vector3(.052f, .052f, .036f), gold, 1, true);
        Ico(rig.Chest, new Vector3(-.15f, .35f, -.16f), new Vector3(.026f, .026f, .018f), accent, 0);

        // Руки с пышными рукавами, рюшами и перчатками.
        AddHumanArms(rig, coat, leather, leatherDark, coatDark, accent, false, leather, true, false, bulk);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            bool left = sx < 0;
            Node3D arm = left ? rig.ArmL : rig.ArmR;
            Node3D fore = left ? rig.ForeL : rig.ForeR;
            Ico(arm, new Vector3(sx * .04f, .055f, 0), new Vector3(.13f, .07f, .13f), accent, 1);
            Ico(arm, new Vector3(sx * .155f, .06f, -.015f), new Vector3(.032f, .032f, .032f), gold, 0, true);
            for (int i = 0; i < 4; i++)
            {
                float ox = sx * (.03f + i * .03f);
                Crystal(arm, new Vector3(ox, -.015f, 0), .014f, .045f, accent, 0f, new Vector3(0, 0, sx * .12f));
            }
            Cyl(fore, new Vector3(0, -.085f, 0), .082f * bulk, .04f, bone, 8, 1f);
            Cyl(fore, new Vector3(0, -.13f, 0), .086f * bulk, .035f, accent, 8, 1f);
            Cyl(fore, new Vector3(0, -.175f, 0), .086f * bulk, .035f, bone, 8, 1f);
            Cyl(fore, new Vector3(0, -.22f, 0), .08f * bulk, .032f, accent, 8, 1f);
        }

        // Лицо: тёмные кудри, маска-домино, усы, эспаньолка, шрам, серьга.
        for (int i = 0; i < 7; i++)
        {
            Vector3[] hp =
            {
                new Vector3(.125f, .12f, .02f), new Vector3(-.125f, .12f, .02f), new Vector3(.13f, .06f, -.03f), new Vector3(-.13f, .06f, -.03f),
                new Vector3(.065f, .20f, .07f), new Vector3(-.065f, .20f, .07f), new Vector3(0, .19f, .11f),
            };
            Ico(rig.Head, hp[i], new Vector3(.06f, .065f, .07f), leatherDark);
        }
        Ico(rig.Head, new Vector3(0, .115f, -.153f), new Vector3(.118f, .042f, .032f), leatherDark);
        Box(rig.Head, new Vector3(0, .117f, -.176f), new Vector3(.22f, .055f, .022f), leatherDark);
        Box(rig.Head, new Vector3(0, .117f, -.178f), new Vector3(.048f, .032f, .026f), leatherDark);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Ico(rig.Head, new Vector3(sx * .05f, .118f, -.188f), new Vector3(.031f, .019f, .014f), bone, 0);
            Ico(rig.Head, new Vector3(sx * .05f, .118f, -.20f), new Vector3(.012f, .013f, .01f), leatherDark, 0);
            Box(rig.Head, new Vector3(sx * .052f, .15f, -.19f), new Vector3(.072f, .014f, .018f), accent, rot: new Vector3(0, 0, sx * .12f));
            Box(rig.Head, new Vector3(sx * .048f, .032f, -.152f), new Vector3(.065f, .022f, .028f), leatherDark, rot: new Vector3(0, 0, sx * -.42f));
            Crystal(rig.Head, new Vector3(sx * .092f, .04f, -.145f), .018f, .04f, leatherDark, 0f, new Vector3(0, 0, sx * -.7f));
            Box(rig.Head, new Vector3(sx * .08f, .068f, -.13f), new Vector3(.016f, .06f, .02f), accent, rot: new Vector3(0, 0, sx * .3f));
        }
        Box(rig.Head, new Vector3(.008f, .028f, -.153f), new Vector3(.055f, .013f, .022f), leatherDark, rot: new Vector3(0, 0, .12f));
        Ico(rig.Head, new Vector3(0, .005f, -.142f), new Vector3(.036f, .018f, .022f), FacetedPalette.Leather);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Crystal(rig.Head, new Vector3(sx * .025f, -.055f, -.128f), .032f, .075f, leatherDark, 0f, new Vector3(.12f, 0, sx * .15f));
        }
        Crystal(rig.Head, new Vector3(0, -.115f, -.11f), .05f, .095f, leatherDark, 0f, new Vector3(.16f, 0, 0));
        Cyl(rig.Head, new Vector3(.142f, .035f, -.01f), .028f, .014f, gold, 8, 1f, true, 0f, new Vector3(Mathf.Pi * .5f, 0, 0));

        // Широкополая шляпа с перьями, брошью и пряжкой.
        Cyl(rig.Head, new Vector3(0, .282f, -.015f), .35f, .038f, leatherDark, 10, 1f);
        Cyl(rig.Head, new Vector3(0, .305f, -.015f), .36f, .03f, coat, 10, 1f);
        Cyl(rig.Head, new Vector3(0, .303f, -.015f), .34f, .026f, accent, 10, 1f);
        Cyl(rig.Head, new Vector3(0, .37f, -.012f), .19f, .11f, coat, 10, 1f);
        Cyl(rig.Head, new Vector3(0, .475f, -.01f), .19f, .22f, coatDark, 10, .62f);
        Cyl(rig.Head, new Vector3(0, .595f, -.01f), .118f, .03f, coat, 8, 1f);
        Cyl(rig.Head, new Vector3(0, .405f, -.012f), .193f, .052f, accent, 10, 1f);
        Box(rig.Head, new Vector3(0, .405f, -.203f), new Vector3(.065f, .058f, .032f), gold, true);
        Ico(rig.Head, new Vector3(0, .405f, -.226f), new Vector3(.026f, .026f, .02f), coat, 0);
        // Перья: три высоких пера-«лезвия» (не задевают заголовок сцены).
        Crystal(rig.Head, new Vector3(.23f, .55f, .01f), .052f, .16f, accent, 0f, new Vector3(-.15f, 0, -.42f));
        Crystal(rig.Head, new Vector3(.18f, .53f, .035f), .042f, .14f, bone, 0f, new Vector3(-.12f, 0, -.25f));
        Crystal(rig.Head, new Vector3(.27f, .48f, 0f), .038f, .12f, coatDark, 0f, new Vector3(-.15f, 0, -.7f));
        Ico(rig.Head, new Vector3(.16f, .37f, -.14f), new Vector3(.05f, .05f, .038f), gold, 1, true);
        Ico(rig.Head, new Vector3(.16f, .37f, -.17f), new Vector3(.024f, .024f, .018f), accent, 0);

        // Рапира с корзинчатой гардой и кинжал.
        MeshInstance3D rapier = Box(rig.WeaponR, new Vector3(0, .57f, 0), new Vector3(.032f, 1.02f, .032f), steel, true, rot: new Vector3(0, 0, .075f));
        rig.WeaponShaft = rapier;
        Crystal(rig.WeaponR, new Vector3(-.038f, 1.10f, 0), .022f, .075f, steel, 0f, new Vector3(0, 0, .075f));
        Box(rig.WeaponR, new Vector3(0, .57f, .019f), new Vector3(.012f, .86f, .012f), FacetedPalette.SteelDark, rot: new Vector3(0, 0, .075f));
        Cyl(rig.WeaponR, new Vector3(0, -.018f, 0), .027f, .18f, leatherDark, 6, 1f);
        for (int i = 0; i < 4; i++) Cyl(rig.WeaponR, new Vector3(0, -.08f + i * .042f, 0), .031f, .016f, accent, 6, 1f);
        Ico(rig.WeaponR, new Vector3(0, -.125f, 0), new Vector3(.052f, .052f, .052f), gold, 1, true);
        Ico(rig.WeaponR, new Vector3(0, -.125f, -.035f), new Vector3(.024f, .024f, .02f), accent, 0);
        RingBlade(rig.WeaponR, new Vector3(0, .09f, 0), .088f, .036f, accent, true, 10, new Vector3(Mathf.Pi * .5f, 0, 0));
        RingBlade(rig.WeaponR, new Vector3(0, .092f, 0), .06f, .03f, gold, true, 8, new Vector3(Mathf.Pi * .5f, 0, .7f));
        Box(rig.WeaponR, new Vector3(0, .09f, 0), new Vector3(.23f, .036f, .045f), gold, true);
        for (int sx = -1; sx <= 1; sx += 2) Ico(rig.WeaponR, new Vector3(sx * .122f, .09f, 0), new Vector3(.036f, .036f, .036f), gold, 1, true);
        Box(rig.WeaponR, new Vector3(.065f, -.015f, .005f), new Vector3(.026f, .21f, .032f), gold, rot: new Vector3(0, 0, -.16f));
        Box(rig.WeaponR, new Vector3(.075f, -.10f, .005f), new Vector3(.028f, .11f, .032f), accent, rot: new Vector3(0, 0, .45f));
        RingBlade(rig.WeaponR, new Vector3(-.095f, .088f, 0), .064f, .026f, accent, true, 8, new Vector3(Mathf.Pi * .5f, .4f, .35f));
        // Кинжал в левой руке.
        Box(rig.WeaponL, new Vector3(0, .29f, 0), new Vector3(.032f, .44f, .032f), steel, true);
        Crystal(rig.WeaponL, new Vector3(0, .55f, 0), .022f, .065f, steel, 0f);
        Box(rig.WeaponL, new Vector3(0, .07f, 0), new Vector3(.17f, .04f, .05f), gold, true);
        Cyl(rig.WeaponL, new Vector3(0, -.02f, 0), .027f, .16f, leatherDark, 6, 1f);
        Ico(rig.WeaponL, new Vector3(0, -.115f, 0), new Vector3(.042f, .042f, .042f), gold, 1, true);
        Ico(rig.WeaponL, new Vector3(0, -.115f, -.03f), new Vector3(.02f, .02f, .018f), accent, 0);
        RingBlade(rig.WeaponL, new Vector3(.085f, .07f, 0), .042f, .022f, gold, true, 8, new Vector3(Mathf.Pi * .5f, .4f, .25f));
        return rig;
    }

    // ===== ЕГЕРЬ =====

    private static CharacterRig BuildRanger(Node3D parent)
    {
        var rig = CharacterRig.CreateHuman(parent, RigRole.Ranger);
        Color cloak = FacetedPalette.Ranger;
        Color cloakDark = FacetedPalette.RangerDark;
        Color accent = FacetedPalette.RangerAccent;
        Color leather = FacetedPalette.Leather;
        Color leatherDark = FacetedPalette.LeatherDark;
        Color bone = FacetedPalette.Bone;
        Color wood = FacetedPalette.Wood;
        Color steel = FacetedPalette.Steel;
        Color gold = FacetedPalette.Gold;
        float bulk = 1.0f;

        AddTorsoBase(rig, cloak, cloakDark, leather, false, bulk);
        Ico(rig.Chest, new Vector3(0, .10f, -.045f), new Vector3(.235f, .19f, .15f), leather);
        Ico(rig.Spine, new Vector3(0, .06f, -.07f), new Vector3(.175f, .16f, .12f), leather);
        AddNeck(rig, HumanSkin, cloakDark, accent);
        AddHumanLegs(rig, cloakDark, leather, leatherDark, cloak, accent, leather, false, bulk);
        AddHumanHead(rig, HumanSkin, FacetedPalette.Eye, leatherDark, true);

        // Бандальер, пряжки, подсумки, пояс, рог, нож, верёвка.
        Box(rig.Chest, new Vector3(0, .15f, -.158f), new Vector3(.075f, .50f, .035f), leatherDark, rot: new Vector3(0, 0, .62f));
        for (int i = 0; i < 3; i++)
        {
            Vector3 p = new Vector3(-.12f + i * .125f, .08f + i * .085f, -.182f);
            Ico(rig.Chest, p, new Vector3(.055f, .06f, .035f), i == 1 ? leather : accent, 0);
            Ico(rig.Chest, (p + new Vector3(0, .025f, -.018f)), new Vector3(.058f, .022f, .02f), leatherDark, 0);
        }
        Ico(rig.Chest, new Vector3(.0f, .18f, -.19f), new Vector3(.044f, .044f, .025f), gold, 1, true);
        Cyl(rig.Pelvis, new Vector3(0, .065f, 0), .195f * bulk, .07f, leatherDark, 8, 1f);
        Cyl(rig.Pelvis, new Vector3(0, .035f, 0), .202f * bulk, .035f, leather, 8, 1f, false, 0f, new Vector3(.05f, .04f, 0));
        Ico(rig.Pelvis, new Vector3(.02f, .065f, -.15f), new Vector3(.065f, .06f, .035f), gold, 1, true);
        Ico(rig.Pelvis, new Vector3(.02f, .065f, -.172f), new Vector3(.028f, .03f, .022f), accent, 0);
        Ico(rig.Pelvis, new Vector3(.19f, -.02f, -.07f), new Vector3(.08f, .10f, .08f), leather);
        Ico(rig.Pelvis, new Vector3(.19f, .055f, -.10f), new Vector3(.085f, .04f, .05f), leatherDark);
        Ico(rig.Pelvis, new Vector3(.19f, .03f, -.142f), new Vector3(.024f, .024f, .02f), accent, 0);
        Cyl(rig.Pelvis, new Vector3(-.20f, .0f, -.02f), .078f, .035f, bone, 8, 1f, false, 0f, new Vector3(Mathf.Pi * .5f, .55f, .15f));
        Cyl(rig.Pelvis, new Vector3(-.20f, -.025f, -.01f), .066f, .03f, bone, 8, 1f, false, 0f, new Vector3(Mathf.Pi * .5f, .55f, .15f));
        Cone(rig.Pelvis, new Vector3(.15f, .015f, -.12f), .03f, .18f, bone, 6, false, 0f, new Vector3(.45f, 0, .85f));
        Crystal(rig.Pelvis, new Vector3(.18f, -.075f, -.17f), .06f, .07f, bone, 0f, new Vector3(.45f, 0, .85f));
        // Короткая туника с разрезом и бахромой.
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(rig.Pelvis, new Vector3(sx * .09f, -.21f, -.13f), new Vector3(.15f, .38f, .04f), cloak, rot: new Vector3(.04f, 0, sx * .06f));
            Box(rig.Pelvis, new Vector3(sx * .17f, -.20f, -.155f), new Vector3(.03f, .36f, .028f), accent, rot: new Vector3(.04f, 0, sx * .06f));
        }
        Box(rig.Pelvis, new Vector3(0, -.23f, .145f), new Vector3(.34f, .44f, .045f), cloakDark);
        Box(rig.Pelvis, new Vector3(0, -.43f, -.14f), new Vector3(.38f, .055f, .05f), accent);
        for (int i = 0; i < 5; i++)
        {
            Box(rig.Pelvis, new Vector3((i - 2) * .075f, -.50f, -.14f), new Vector3(.055f, .085f, .035f), i % 2 == 0 ? cloakDark : cloak, rot: new Vector3(0, 0, (i - 2) * .08f));
        }

        // Плащ с складками, рваным краем и капюшоном.
        AddCape(rig, cloak, accent, .35f, -.62f, .62f, .195f);
        for (int i = 0; i < 4; i++)
        {
            float ox = (i - 1.5f) * .14f;
            Box(rig.Chest, new Vector3(ox, -.14f, .25f), new Vector3(.075f, .82f, .028f), i % 2 == 0 ? cloakDark : cloak, rot: new Vector3(-.08f, 0, ox * .10f));
        }
        for (int i = 0; i < 5; i++)
        {
            float ox = (i - 2) * .115f;
            Box(rig.Chest, new Vector3(ox, -.67f - (i % 2) * .04f, .25f), new Vector3(.075f, .12f, .035f), i % 2 == 0 ? cloakDark : cloak, rot: new Vector3(-.08f, 0, ox * .12f));
        }
        Ico(rig.Chest, new Vector3(0, .335f, -.155f), new Vector3(.055f, .055f, .036f), gold, 1, true);
        Ico(rig.Chest, new Vector3(0, .335f, -.183f), new Vector3(.028f, .028f, .02f), accent, 0);

        // Капюшон, платок на нижней части лица, боевая раскраска, перо.
        Ico(rig.Head, new Vector3(0, .145f, .045f), new Vector3(.195f, .215f, .24f), cloak);
        Ico(rig.Head, new Vector3(.15f, .10f, .02f), new Vector3(.07f, .16f, .18f), cloak);
        Ico(rig.Head, new Vector3(-.15f, .10f, .02f), new Vector3(.07f, .16f, .18f), cloak);
        Cone(rig.Head, new Vector3(0, .345f, .19f), .135f, .33f, cloak, 6, false, 0f, new Vector3(-.85f, 0, 0));
        Cone(rig.Head, new Vector3(.03f, .32f, .16f), .09f, .22f, cloakDark, 5, false, 0f, new Vector3(-.95f, .25f, 0));
        Ico(rig.Head, new Vector3(0, .10f, -.115f), new Vector3(.125f, .105f, .08f), cloakDark);
        Box(rig.Head, new Vector3(0, .075f, -.178f), new Vector3(.155f, .028f, .028f), accent);
        Box(rig.Head, new Vector3(.10f, .065f, -.168f), new Vector3(.05f, .045f, .03f), accent, rot: new Vector3(0, 0, .25f));
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(rig.Head, new Vector3(sx * .083f, .07f, -.136f), new Vector3(.02f, .06f, .018f), accent, rot: new Vector3(0, 0, sx * .25f));
            Box(rig.Head, new Vector3(sx * .06f, .157f, -.15f), new Vector3(.042f, .012f, .018f), accent, rot: new Vector3(0, 0, -sx * .2f));
        }
        Ico(rig.Head, new Vector3(.06f, .205f, -.105f), new Vector3(.06f, .05f, .055f), leatherDark);
        Crystal(rig.Head, new Vector3(.19f, .27f, .03f), .045f, .13f, accent, 0f, new Vector3(-.2f, 0, -.55f));
        Crystal(rig.Head, new Vector3(.22f, .23f, .05f), .036f, .10f, bone, 0f, new Vector3(-.2f, 0, -.95f));
        Ico(rig.Head, new Vector3(.14f, .23f, -.08f), new Vector3(.036f, .036f, .03f), gold, 1, true);

        // Руки с подкатанными рукавами, наручами и перчатками.
        AddHumanArms(rig, cloak, leather, leatherDark, leather, accent, false, leather, false, false, bulk);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            bool left = sx < 0;
            Node3D arm = left ? rig.ArmL : rig.ArmR;
            Node3D fore = left ? rig.ForeL : rig.ForeR;
            Cyl(arm, new Vector3(0, -.235f, 0), .094f * bulk, .05f, cloakDark, 8, 1f);
            Cyl(arm, new Vector3(0, -.205f, 0), .086f * bulk, .025f, cloak, 8, 1f);
            Ico(fore, new Vector3(0, .02f, -.005f), new Vector3(.078f, .075f, .078f) * bulk, leather);
            Cyl(fore, new Vector3(0, -.10f, 0), .086f * bulk, .03f, accent, 8, 1f);
            Cyl(fore, new Vector3(0, -.155f, 0), .084f * bulk, .03f, leatherDark, 8, 1f);
            Cyl(fore, new Vector3(0, -.21f, 0), .079f * bulk, .028f, accent, 8, 1f);
            Ico(fore, new Vector3(sx * .062f, -.15f, -.03f), new Vector3(.026f, .03f, .03f), gold, 0, true);
            Ico(arm, new Vector3(sx * .06f, .04f, -.105f), new Vector3(.075f, .065f, .055f), iColor(sx), 0);
        }
        // Меховые/перьевые наплечники.
        for (int sx = -1; sx <= 1; sx += 2)
        {
            bool left = sx < 0;
            Node3D arm = left ? rig.ArmL : rig.ArmR;
            Ico(arm, new Vector3(sx * .035f, .10f, .01f), new Vector3(.13f, .07f, .13f), cloakDark);
            Ico(arm, new Vector3(sx * .095f, .11f, .01f), new Vector3(.085f, .075f, .10f), accent, 0);
            Ico(arm, new Vector3(sx * .025f, .12f, .07f), new Vector3(.075f, .07f, .085f), bone, 0);
            Crystal(arm, new Vector3(sx * .17f, .15f, .02f), .04f, .13f, bone, 0f, new Vector3(0, 0, -sx * .65f));
            Crystal(arm, new Vector3(sx * .125f, .16f, .03f), .03f, .10f, accent, 0f, new Vector3(0, 0, -sx * .35f));
        }
        // Колчан со стрелами за спиной.
        Node3D quiver = new Node3D { Name = "Quiver", Position = new Vector3(.18f, .24f, .22f), Rotation = new Vector3(.12f, .25f, .22f) };
        rig.Chest.AddChild(quiver);
        Cyl(quiver, new Vector3(0, -.16f, 0), .095f, .58f, leather, 6, .95f);
        Cyl(quiver, new Vector3(0, .08f, 0), .099f, .035f, accent, 8, 1f);
        Cyl(quiver, new Vector3(0, -.40f, 0), .097f, .035f, leatherDark, 8, 1f);
        for (int i = 0; i < 4; i++)
        {
            float ox = (i - 1.5f) * .045f;
            Box(quiver, new Vector3(ox, .22f, 0), new Vector3(.018f, .40f, .018f), wood);
            Ico(quiver, new Vector3(ox, .44f, 0), new Vector3(.025f, .03f, .025f), leatherDark, 0);
            Box(quiver, new Vector3(ox, .36f, .005f), new Vector3(.06f, .11f, .03f), i % 2 == 0 ? accent : bone, rot: new Vector3(0, 0, i * .25f));
            Crystal(quiver, new Vector3(ox, .055f, 0), .018f, .045f, accent, 0f);
        }
        Box(rig.Chest, new Vector3(-.02f, .17f, .20f), new Vector3(.055f, .45f, .03f), leatherDark, rot: new Vector3(0, 0, -.6f));

        // Лук в левой руке (дуги выгнуты назад, тетива натянута).
        MeshInstance3D grip = Cyl(rig.WeaponL, new Vector3(0, 0, 0), .048f, .17f, leatherDark, 6, 1f);
        rig.WeaponShaft = grip;
        rig.WeaponHead = Box(rig.WeaponL, new Vector3(0, .255f, .025f), new Vector3(.055f, .40f, .06f), wood, rot: new Vector3(.26f, 0, 0));
        Box(rig.WeaponL, new Vector3(0, -.255f, .025f), new Vector3(.055f, .40f, .06f), wood, rot: new Vector3(-.26f, 0, 0));
        Crystal(rig.WeaponL, new Vector3(0, .465f, .095f), .038f, .075f, accent, 0f, new Vector3(.55f, 0, 0));
        Crystal(rig.WeaponL, new Vector3(0, -.465f, .095f), .038f, .075f, accent, 0f, new Vector3(-.55f, 0, 0));
        Box(rig.WeaponL, new Vector3(0, 0, .15f), new Vector3(.012f, .94f, .012f), bone);
        for (int i = 0; i < 3; i++) Cyl(rig.WeaponL, new Vector3(0, -.06f + i * .06f, 0), .052f, .022f, i == 1 ? accent : leather, 6, 1f);
        Box(rig.WeaponL, new Vector3(-.04f, .07f, -.03f), new Vector3(.075f, .028f, .045f), gold, true);
        Crystal(rig.WeaponL, new Vector3(.05f, .22f, -.04f), .026f, .075f, bone, 0f, new Vector3(.2f, 0, .25f));
        Cyl(rig.WeaponL, new Vector3(.05f, .17f, -.04f), .018f, .015f, gold, 6, 1f, true, 0f, new Vector3(Mathf.Pi * .5f, 0, 0));
        return rig;
    }

    private static Color iColor(int sx)
    {
        return sx < 0 ? FacetedPalette.C("#3f5a3a") : FacetedPalette.C("#b7a36a");
    }

    // ===== МАГИСТР =====

    private static CharacterRig BuildMage(Node3D parent)
    {
        var rig = CharacterRig.CreateHuman(parent, RigRole.Mage);
        Color robe = FacetedPalette.Mage;
        Color robeDark = FacetedPalette.MageDark;
        Color accent = FacetedPalette.MageAccent;
        Color gold = FacetedPalette.Gold;
        Color bone = FacetedPalette.Bone;
        Color wood = FacetedPalette.WoodDark;
        Color violet = FacetedPalette.GlowViolet;
        Color cyan = FacetedPalette.GlowCyan;
        float bulk = 1.0f;

        AddTorsoBase(rig, robe, robeDark, robeDark, false, bulk);
        // Длинная многослойная ряса (внутренний слой, верхний с разрезом, подол, складки).
        Cyl(rig.Pelvis, new Vector3(0, -.42f, .005f), .405f, .86f, robeDark, 8, .58f);
        Cyl(rig.Pelvis, new Vector3(0, -.80f, .005f), .412f, .065f, accent, 8, 1f);
        Cyl(rig.Pelvis, new Vector3(0, -.735f, .005f), .398f, .045f, robe, 8, 1f);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(rig.Pelvis, new Vector3(sx * .13f, -.40f, -.15f), new Vector3(.20f, .70f, .045f), robe, rot: new Vector3(.06f, 0, sx * .05f));
            Box(rig.Pelvis, new Vector3(sx * .045f, -.40f, -.175f), new Vector3(.036f, .68f, .028f), accent, rot: new Vector3(.06f, 0, sx * .05f));
            Box(rig.Pelvis, new Vector3(sx * .23f, -.38f, -.075f), new Vector3(.06f, .68f, .035f), robeDark, rot: new Vector3(.04f, 0, sx * .10f));
            for (int i = 0; i < 3; i++)
            {
                Ico(rig.Pelvis, new Vector3(sx * (.095f + i * .028f), -.24f - i * .12f, -.192f), new Vector3(.03f, .04f, .018f), i % 2 == 0 ? cyan : accent, 0, false, 1.8f);
            }
        }
        Box(rig.Pelvis, new Vector3(0, -.42f, .235f), new Vector3(.48f, .70f, .05f), robeDark, rot: new Vector3(-.07f, 0, 0));
        for (int i = 0; i < 4; i++)
        {
            float ox = (i - 1.5f) * .115f;
            Box(rig.Pelvis, new Vector3(ox, -.41f, .265f), new Vector3(.06f, .66f, .03f), i % 2 == 0 ? robe : robeDark, rot: new Vector3(-.07f, 0, ox * .12f));
        }
        Box(rig.Pelvis, new Vector3(0, -.775f, .235f), new Vector3(.46f, .05f, .06f), accent);

        // Нагрудник-жилет, лацканы, застёжки, руны, передняя лента.
        Ico(rig.Chest, new Vector3(0, .11f, -.05f), new Vector3(.235f, .20f, .16f), robeDark);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(rig.Chest, new Vector3(sx * .10f, .19f, -.13f), new Vector3(.075f, .33f, .035f), robe, rot: new Vector3(0, 0, sx * -.25f));
            Box(rig.Chest, new Vector3(sx * .135f, .18f, -.155f), new Vector3(.02f, .31f, .024f), accent, rot: new Vector3(0, 0, sx * -.25f));
            Ico(rig.Chest, new Vector3(sx * .085f, .30f, -.17f), new Vector3(.042f, .042f, .026f), gold, 1, true);
            Ico(rig.Chest, new Vector3(sx * .085f, .30f, -.192f), new Vector3(.02f, .022f, .018f), cyan, 0, false, 2.2f);
        }
        Box(rig.Chest, new Vector3(0, .15f, -.17f), new Vector3(.10f, .36f, .035f), robeDark);
        Box(rig.Chest, new Vector3(0, .15f, -.195f), new Vector3(.038f, .34f, .026f), accent);
        Ico(rig.Chest, new Vector3(0, .29f, -.205f), new Vector3(.04f, .045f, .022f), violet, 0, false, 2.2f);
        for (int i = 0; i < 4; i++)
        {
            Ico(rig.Chest, new Vector3(0, .22f - i * .075f, -.218f), new Vector3(.022f, .028f, .015f), i % 2 == 0 ? cyan : accent, 0, false, 1.8f);
        }
        Ico(rig.Chest, new Vector3(0, .335f, -.16f), new Vector3(.052f, .052f, .03f), gold, 1, true);

        // Пояс, шнур, подвески, свитки, склянка, ключи.
        Cyl(rig.Pelvis, new Vector3(0, .075f, 0), .196f * bulk, .065f, gold, 8, 1f, true);
        Cyl(rig.Pelvis, new Vector3(0, .055f, 0), .19f * bulk, .028f, robeDark, 8, 1f);
        Ico(rig.Pelvis, new Vector3(.055f, .055f, -.155f), new Vector3(.058f, .058f, .036f), gold, 1, true);
        Ico(rig.Pelvis, new Vector3(.055f, .055f, -.18f), new Vector3(.026f, .028f, .02f), violet, 0, false, 2.2f);
        Box(rig.Pelvis, new Vector3(.05f, -.09f, -.15f), new Vector3(.05f, .28f, .032f), accent, rot: new Vector3(.05f, 0, .07f));
        Box(rig.Pelvis, new Vector3(-.03f, -.07f, -.15f), new Vector3(.045f, .24f, .03f), robeDark, rot: new Vector3(.05f, 0, -.06f));
        Cyl(rig.Pelvis, new Vector3(.06f, -.245f, -.15f), .033f, .07f, gold, 8, 1f, true);
        Cyl(rig.Pelvis, new Vector3(-.03f, -.21f, -.15f), .03f, .065f, gold, 8, 1f, true);
        Cyl(rig.Pelvis, new Vector3(-.185f, -.02f, -.02f), .038f, .27f, FacetedPalette.Leather, 6, 1f, false, 0f, new Vector3(.12f, .22f, .25f));
        Cyl(rig.Pelvis, new Vector3(-.195f, .04f, -.005f), .041f, .025f, accent, 6, 1f, false, 0f, new Vector3(.12f, .22f, .25f));
        Cyl(rig.Pelvis, new Vector3(-.205f, -.10f, -.035f), .041f, .025f, accent, 6, 1f, false, 0f, new Vector3(.12f, .22f, .25f));
        Ico(rig.Pelvis, new Vector3(-.21f, -.02f, -.15f), new Vector3(.04f, .06f, .04f), cyan, 0, false, 2.0f);
        Cyl(rig.Pelvis, new Vector3(-.21f, .035f, -.15f), .019f, .05f, bone, 6, 1f);
        Ico(rig.Pelvis, new Vector3(-.21f, .065f, -.15f), new Vector3(.023f, .02f, .02f), FacetedPalette.LeatherDark, 0);
        Cyl(rig.Pelvis, new Vector3(.18f, .015f, .03f), .042f, .014f, gold, 8, 1f, true, 0f, new Vector3(Mathf.Pi * .5f, 0, .35f));
        for (int i = 0; i < 3; i++)
        {
            float ox = (i - 1) * .025f;
            Box(rig.Pelvis, new Vector3(.18f + ox, -.10f - Mathf.Abs(ox), .035f), new Vector3(.018f, .18f, .018f), gold, metal: true, rot: new Vector3(0, 0, ox * 2f));
            Box(rig.Pelvis, new Vector3(.19f + ox, -.16f - Mathf.Abs(ox), .035f), new Vector3(.036f, .024f, .02f), gold, metal: true);
        }

        // Шея, высокий воротник и капюшон-мантия.
        AddNeck(rig, FacetedPalette.LeatherDark, robeDark, accent);
        Cyl(rig.Chest, new Vector3(0, .39f, .015f), .125f * bulk, .12f, robeDark, 8, .85f);
        Cyl(rig.Chest, new Vector3(0, .33f, 0), .13f * bulk, .05f, accent, 8, 1f);
        Cyl(rig.Chest, new Vector3(0, .18f, .005f), .42f * bulk, .20f, robeDark, 8, .44f);
        Cyl(rig.Chest, new Vector3(0, .25f, .005f), .33f * bulk, .14f, robe, 8, .55f);
        Cyl(rig.Chest, new Vector3(0, .135f, .005f), .41f * bulk, .038f, accent, 8, 1f);
        Cyl(rig.Chest, new Vector3(0, .20f, .005f), .34f * bulk, .03f, gold, 8, 1f, true);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Ico(rig.Chest, new Vector3(sx * .27f, .22f, -.11f), new Vector3(.04f, .04f, .04f), sx > 0 ? cyan : violet, 0, false, 2.2f);
            Ico(rig.Chest, new Vector3(sx * .10f, .265f, -.165f), new Vector3(.046f, .046f, .028f), gold, 1, true);
            Ico(rig.Chest, new Vector3(sx * .10f, .265f, -.19f), new Vector3(.023f, .025f, .018f), sx > 0 ? violet : cyan, 0, false, 2.0f);
            Box(rig.Chest, new Vector3(sx * .22f, .06f, -.095f), new Vector3(.036f, .32f, .03f), accent, rot: new Vector3(0, 0, sx * -.12f));
            Cyl(rig.Chest, new Vector3(sx * .22f, -.15f, -.095f), .03f, .065f, gold, 8, 1f, true);
        }

        // Руки с широкими рукавами-колоколами, манжетами и рунами.
        AddHumanArms(rig, robe, robe, bone, robeDark, accent, false, robe, true, true, bulk);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            bool left = sx < 0;
            Node3D fore = left ? rig.ForeL : rig.ForeR;
            Cyl(fore, new Vector3(0, -.185f, 0), .146f * bulk, .05f, robeDark, 8, 1f);
            Cyl(fore, new Vector3(0, -.245f, 0), .155f * bulk, .03f, accent, 8, 1f);
            Ico(fore, new Vector3(sx * .075f, -.20f, -.115f), new Vector3(.032f, .05f, .024f), sx > 0 ? violet : cyan, 0, false, 2.0f);
            Ico(fore, new Vector3(sx * .05f, -.165f, -.12f), new Vector3(.028f, .03f, .025f), gold, 0, true);
        }

        // Голова: безликая тьма в капюшоне, светящиеся глаза, борода, венец.
        Ico(rig.Head, new Vector3(0, .145f, .045f), new Vector3(.20f, .22f, .245f), robe);
        Ico(rig.Head, new Vector3(.158f, .105f, .015f), new Vector3(.075f, .17f, .19f), robe);
        Ico(rig.Head, new Vector3(-.158f, .105f, .015f), new Vector3(.075f, .17f, .19f), robe);
        Cone(rig.Head, new Vector3(0, .38f, .12f), .16f, .36f, robe, 6, false, 0f, new Vector3(-.35f, 0, 0));
        Cone(rig.Head, new Vector3(0, .35f, .20f), .105f, .25f, ropeDarkColor(), 5, false, 0f, new Vector3(-.62f, .25f, .1f));
        Ico(rig.Head, new Vector3(0, .105f, -.055f), new Vector3(.115f, .155f, .11f), FacetedPalette.LeatherDark);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Ico(rig.Head, new Vector3(sx * .046f, .12f, -.148f), new Vector3(.046f, .032f, .03f), robeDark, 0);
            MeshInstance3D eye = Ico(rig.Head, new Vector3(sx * .046f, .12f, -.163f), new Vector3(.028f, .021f, .018f), violet, 0, false, 2.8f);
            rig.EyeMeshes.Add(eye);
            Ico(rig.Head, new Vector3(sx * .046f, .12f, -.175f), new Vector3(.011f, .012f, .01f), bone, 0, false, 1.2f);
            Box(rig.Head, new Vector3(sx * .052f, .165f, -.165f), new Vector3(.062f, .016f, .02f), accent, rot: new Vector3(0, 0, sx * .22f));
        }
        Cyl(rig.Head, new Vector3(0, .275f, -.01f), .16f, .055f, gold, 10, 1f, true);
        Ico(rig.Head, new Vector3(0, .283f, -.16f), new Vector3(.045f, .055f, .03f), violet, 0, false, 2.4f);
        Box(rig.Head, new Vector3(0, .35f, -.085f), new Vector3(.04f, .11f, .03f), gold, true);
        for (int sx = -1; sx <= 1; sx += 2) Crystal(rig.Head, new Vector3(sx * .085f, .34f, -.075f), .025f, .065f, gold, 0f, new Vector3(0, 0, -sx * .35f));
        // Борода из нескольких прядей с золотыми кольцами.
        Crystal(rig.Head, new Vector3(0, -.10f, -.125f), .085f, .22f, bone, 0f, new Vector3(.12f, 0, 0));
        Crystal(rig.Head, new Vector3(.06f, -.06f, -.12f), .058f, .17f, bone, 0f, new Vector3(.1f, 0, .2f));
        Crystal(rig.Head, new Vector3(-.06f, -.06f, -.12f), .058f, .17f, FacetedPalette.PriestDark, 0f, new Vector3(.1f, 0, -.2f));
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Crystal(rig.Head, new Vector3(sx * .025f, -.02f, -.135f), .04f, .12f, bone, 0f, new Vector3(.1f, 0, sx * .08f));
            Crystal(rig.Head, new Vector3(sx * .07f, .035f, -.145f), .022f, .075f, bone, 0f, new Vector3(0, 0, sx * 1.0f));
        }
        Cyl(rig.Head, new Vector3(0, -.235f, -.125f), .055f, .025f, gold, 8, 1f, true, 0f, new Vector3(Mathf.Pi * .5f, 0, 0));
        Cyl(rig.Head, new Vector3(0, -.29f, -.105f), .038f, .022f, gold, 8, 1f, true, 0f, new Vector3(Mathf.Pi * .5f, 0, 0));

        // Посох с витой обмоткой, когтями и кристаллами.
        MeshInstance3D shaft = Cyl(rig.WeaponR, new Vector3(0, .45f, 0), .047f, 1.92f, wood, 6, .9f);
        rig.WeaponShaft = shaft;
        for (int i = 0; i < 7; i++)
        {
            Cyl(rig.WeaponR, new Vector3(0, .06f + i * .205f, 0), .052f, .028f, i % 2 == 0 ? FacetedPalette.Wood : gold, 6, 1f, i % 2 == 1);
        }
        Cyl(rig.WeaponR, new Vector3(0, -.42f, 0), .048f, .05f, FacetedPalette.LeatherDark, 6, 1f);
        for (int i = 0; i < 4; i++) Cyl(rig.WeaponR, new Vector3(0, -.34f + i * .048f, 0), .054f, .026f, i % 2 == 0 ? gold : accent, 6, 1f, i % 2 == 0);
        Cone(rig.WeaponR, new Vector3(0, -.53f, 0), .047f, .10f, gold, 6, true, 0f, new Vector3(Mathf.Pi, 0, 0));
        Cyl(rig.WeaponR, new Vector3(0, 1.40f, 0), .066f, .07f, gold, 8, 1f, true);
        Cyl(rig.WeaponR, new Vector3(0, 1.37f, 0), .076f, .035f, accent, 8, 1f, true, 0f, new Vector3(Mathf.Pi * .5f, 0, 0));
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.Pi * .5f + .35f;
            Vector3 p = new Vector3(Mathf.Cos(a) * .115f, 1.47f, Mathf.Sin(a) * .08f);
            Crystal(rig.WeaponR, p, .04f, .11f, wood, 0f, new Vector3(Mathf.Sin(a) * .55f, 0, Mathf.Cos(a) * .55f));
            Ico(rig.WeaponR, p + new Vector3(0, .035f, 0), new Vector3(.021f, .021f, .021f), gold, 0, true);
        }
        rig.WeaponHead = Crystal(rig.WeaponR, new Vector3(0, 1.57f, 0), .09f, .20f, violet, 2.6f);
        Crystal(rig.WeaponR, new Vector3(-.075f, 1.53f, 0), .046f, .13f, cyan, 2.4f, new Vector3(0, 0, .38f));
        Crystal(rig.WeaponR, new Vector3(.072f, 1.52f, 0), .044f, .12f, violet, 2.4f, new Vector3(0, 0, -.38f));
        for (int i = 0; i < 3; i++)
        {
            float a = i * Mathf.Tau / 3f;
            Crystal(rig.WeaponR, new Vector3(Mathf.Cos(a) * .145f, 1.58f, Mathf.Sin(a) * .14f), .03f, .07f, gold, 0f);
        }
        Box(rig.WeaponR, new Vector3(.12f, 1.24f, -.02f), new Vector3(.03f, .16f, .025f), accent, rot: new Vector3(0, 0, .35f));
        Crystal(rig.WeaponR, new Vector3(.16f, 1.12f, -.03f), .026f, .065f, cyan, 2.2f, new Vector3(0, 0, .2f));

        // Парящая сфера над левой рукой и руны вокруг.
        Ico(rig.WeaponL, new Vector3(0, .10f, -.06f), new Vector3(.082f, .082f, .082f), cyan, 1, false, 2.4f);
        Ico(rig.WeaponL, new Vector3(-.02f, .125f, -.09f), new Vector3(.035f, .035f, .035f), bone, 0, false, 1.2f);
        Cyl(rig.WeaponL, new Vector3(0, .10f, -.06f), .122f, .026f, gold, 10, 1f, true, 0f, new Vector3(.9f, .2f, .5f));
        Cyl(rig.WeaponL, new Vector3(0, .10f, -.06f), .104f, .022f, accent, 10, 1f, true, 0f, new Vector3(.3f, .9f, -.3f));
        for (int i = 0; i < 3; i++)
        {
            float a = i * Mathf.Tau / 3f + .4f;
            Ico(rig.WeaponL, new Vector3(Mathf.Cos(a) * .15f, .10f + Mathf.Sin(a) * .10f, -.06f), new Vector3(.018f, .018f, .018f), i == 0 ? accent : cyan, 0, false, 2.0f);
        }
        for (int i = 0; i < 5; i++)
        {
            float sx = i % 2 == 0 ? 1f : -1f;
            float ox = sx * (.44f + (i / 2) * .025f);
            float oy = .20f + (i / 2) * .17f;
            Ico(rig.Chest, new Vector3(ox, oy, -.12f + (i % 2) * .07f), new Vector3(.055f, .08f, .05f), i % 2 == 0 ? violet : cyan, 1, false, 2.2f, new Vector3(.2f * i, .4f * i, 0));
            Ico(rig.Chest, new Vector3(ox - sx * .02f, oy + .045f, -.12f), new Vector3(.02f, .02f, .02f), gold, 0, true);
        }
        return rig;
    }

    private static Color ropeDarkColor() => FacetedPalette.MageDark;

    // ===== ЖРЕЦ-ЭКЗОРЦИСТ =====

    private static CharacterRig BuildPriest(Node3D parent)
    {
        var rig = CharacterRig.CreateHuman(parent, RigRole.Priest);
        Color ivory = FacetedPalette.Priest;
        Color ivoryDark = FacetedPalette.PriestDark;
        Color accent = FacetedPalette.PriestAccent;
        Color gold = FacetedPalette.Gold;
        Color bone = FacetedPalette.Bone;
        Color steel = FacetedPalette.Steel;
        Color steelDark = FacetedPalette.SteelDark;
        Color leatherDark = FacetedPalette.LeatherDark;
        Color crimson = FacetedPalette.C("#8f2b2b");
        float bulk = 1.02f;

        AddTorsoBase(rig, ivory, ivoryDark, ivoryDark, false, bulk);
        // Ботинки под рясой.
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Node3D foot = sx < 0 ? rig.FootL : rig.FootR;
            Ico(foot, new Vector3(0, -.025f, -.075f), new Vector3(.09f, .065f, .16f), leatherDark);
            Box(foot, new Vector3(0, -.06f, -.07f), new Vector3(.16f, .03f, .30f), leatherDark);
            Ico(foot, new Vector3(0, -.015f, -.19f), new Vector3(.077f, .058f, .075f), FacetedPalette.Leather);
            Box(foot, new Vector3(0, -.012f, -.20f), new Vector3(.065f, .035f, .04f), gold, true);
        }
        // Ряса: нижний стихарь, верхняя ряса с разрезом, подол, складки, шлейф.
        Cyl(rig.Pelvis, new Vector3(0, -.42f, .005f), .425f, .86f, ivoryDark, 8, .58f);
        Cyl(rig.Pelvis, new Vector3(0, -.805f, .005f), .414f, .065f, bone, 8, 1f);
        Cyl(rig.Pelvis, new Vector3(0, -.74f, .005f), .402f, .045f, ivory, 8, 1f);
        Cyl(rig.Pelvis, new Vector3(0, -.705f, .005f), .392f, .03f, accent, 8, 1f);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(rig.Pelvis, new Vector3(sx * .13f, -.38f, -.155f), new Vector3(.20f, .67f, .045f), ivory, rot: new Vector3(.05f, 0, sx * .04f));
            Box(rig.Pelvis, new Vector3(sx * .035f, -.39f, -.18f), new Vector3(.034f, .66f, .028f), accent, rot: new Vector3(.05f, 0, sx * .04f));
            Box(rig.Pelvis, new Vector3(sx * .235f, -.36f, -.07f), new Vector3(.06f, .65f, .035f), ivoryDark, rot: new Vector3(.04f, 0, sx * .1f));
            for (int i = 0; i < 3; i++)
            {
                float oy = -.20f - i * .14f;
                Box(rig.Pelvis, new Vector3(sx * .085f, oy, -.19f), new Vector3(.055f, .022f, .022f), accent);
                Box(rig.Pelvis, new Vector3(sx * .085f, oy - .012f, -.19f), new Vector3(.022f, .07f, .022f), accent);
            }
        }
        Box(rig.Pelvis, new Vector3(0, -.6f, -.145f), new Vector3(.105f, .64f, .035f), ivoryDark, rot: new Vector3(.03f, 0, 0));
        for (int i = 0; i < 3; i++) Box(rig.Pelvis, new Vector3(0, -.36f - i * .15f, -.167f), new Vector3(.065f, .025f, .022f), accent, rot: new Vector3(0, 0, i % 2 == 0 ? .78f : .0f));
        Box(rig.Pelvis, new Vector3(0, -.43f, .245f), new Vector3(.50f, .70f, .05f), ivory, rot: new Vector3(-.07f, 0, 0));
        for (int i = 0; i < 4; i++)
        {
            float ox = (i - 1.5f) * .12f;
            Box(rig.Pelvis, new Vector3(ox, -.42f, .275f), new Vector3(.06f, .66f, .03f), i % 2 == 0 ? ivoryDark : ivory, rot: new Vector3(-.07f, 0, ox * .12f));
        }
        Box(rig.Pelvis, new Vector3(0, -.78f, .245f), new Vector3(.48f, .05f, .06f), accent);

        // Нагрудник, наплечник-пелерина, крест на груди.
        Ico(rig.Chest, new Vector3(0, .115f, -.045f), new Vector3(.24f, .20f, .16f) * bulk, ivoryDark);
        Box(rig.Chest, new Vector3(0, .13f, -.195f) * bulk, new Vector3(.17f, .28f, .04f), ivory);
        Box(rig.Chest, new Vector3(0, .13f, -.22f) * bulk, new Vector3(.038f, .30f, .028f), gold, true);
        Box(rig.Chest, new Vector3(0, .20f, -.22f) * bulk, new Vector3(.15f, .035f, .028f), gold, true);
        Cyl(rig.Chest, new Vector3(0, .185f, .005f), .425f * bulk, .19f, ivoryDark, 8, .46f);
        Cyl(rig.Chest, new Vector3(0, .255f, .005f), .335f * bulk, .14f, ivory, 8, .55f);
        Cyl(rig.Chest, new Vector3(0, .135f, .005f), .415f * bulk, .038f, gold, 8, 1f, true);
        Cyl(rig.Chest, new Vector3(0, .205f, .005f), .342f * bulk, .03f, accent, 8, 1f);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Ico(rig.Chest, new Vector3(sx * .19f, .32f, -.13f), new Vector3(.048f, .048f, .034f), gold, 1, true);
            Ico(rig.Chest, new Vector3(sx * .19f, .32f, -.158f), new Vector3(.024f, .024f, .018f), accent, 0, false, 1.6f);
            Box(rig.Chest, new Vector3(sx * .075f, .09f, -.16f) * bulk, new Vector3(.075f, .46f, .035f), accent, rot: new Vector3(0, 0, sx * .04f));
            Box(rig.Chest, new Vector3(sx * .075f, .13f, -.185f) * bulk, new Vector3(.036f, .39f, .024f), crimson, rot: new Vector3(0, 0, sx * .04f));
            for (int i = 0; i < 2; i++)
            {
                Box(rig.Chest, new Vector3(sx * .08f, .25f - i * .13f, -.205f * bulk), new Vector3(.06f, .022f, .02f), gold, true);
                Box(rig.Chest, new Vector3(sx * .08f, .25f - i * .13f, -.205f * bulk), new Vector3(.022f, .07f, .02f), gold, true);
            }
        }
        // Цепь с солнцем-медальоном.
        for (int i = 0; i < 7; i++)
        {
            float t = i / 6f;
            float a = Mathf.Pi * (1f - t);
            Ico(rig.Chest, new Vector3(Mathf.Cos(a) * .17f * bulk, .42f - Mathf.Sin(a) * .095f, -.145f - Mathf.Sin(a) * .05f), new Vector3(.02f, .02f, .02f), gold, 0, true);
        }
        RingBlade(rig.Chest, new Vector3(0, .295f, -.20f), .10f, .04f, gold, true, 10, new Vector3(Mathf.Pi * .5f, 0, 0));
        RingBlade(rig.Chest, new Vector3(0, .295f, -.225f), .072f, .03f, accent, true, 8, new Vector3(Mathf.Pi * .5f, 0, .35f));
        Ico(rig.Chest, new Vector3(0, .295f, -.245f), new Vector3(.042f, .042f, .028f), FacetedPalette.GlowHoly, 0, false, 2.4f);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.Pi * .25f;
            Crystal(rig.Chest, new Vector3(Mathf.Cos(a) * .135f, .295f + Mathf.Sin(a) * .135f, -.204f), .022f, .055f, gold, 0f, new Vector3(0, 0, -a + Mathf.Pi * .5f));
        }

        // Верёвочный пояс, кисти, чётки, сумка, фляга.
        Cyl(rig.Pelvis, new Vector3(0, .075f, 0), .20f * bulk, .065f, gold, 8, 1f, true);
        Cyl(rig.Pelvis, new Vector3(0, .055f, 0), .194f * bulk, .03f, ivory, 8, 1f);
        Ico(rig.Pelvis, new Vector3(-.095f, .06f, -.155f), new Vector3(.06f, .06f, .036f), gold, 1, true);
        Ico(rig.Pelvis, new Vector3(-.095f, .06f, -.18f), new Vector3(.028f, .03f, .02f), accent, 0, false, 1.6f);
        Box(rig.Pelvis, new Vector3(-.10f, -.10f, -.15f), new Vector3(.055f, .32f, .035f), accent, rot: new Vector3(.05f, 0, .08f));
        Box(rig.Pelvis, new Vector3(-.06f, -.08f, -.155f), new Vector3(.045f, .25f, .03f), gold, rot: new Vector3(.05f, 0, -.04f));
        for (int i = 0; i < 2; i++)
        {
            Ico(rig.Pelvis, new Vector3(-.105f + i * .045f, -.27f - i * .08f, -.155f), new Vector3(.038f, .038f, .034f), i == 0 ? gold : accent, 0);
            Cone(rig.Pelvis, new Vector3(-.105f + i * .045f, -.33f - i * .08f, -.155f), .036f, .09f, i == 0 ? accent : gold, 6, false, 0f, new Vector3(Mathf.Pi, 0, 0));
        }
        for (int i = 0; i < 8; i++)
        {
            float a = i * .35f;
            Ico(rig.Pelvis, new Vector3(.145f + Mathf.Sin(a) * .055f, -.05f - i * .037f, -.17f - Mathf.Cos(a) * .012f), new Vector3(.022f, .022f, .022f), i % 3 == 0 ? gold : bone, 0);
        }
        Box(rig.Pelvis, new Vector3(.145f, -.375f, -.175f), new Vector3(.022f, .085f, .022f), gold, true);
        Box(rig.Pelvis, new Vector3(.145f, -.355f, -.175f), new Vector3(.07f, .022f, .022f), gold, true);
        Ico(rig.Pelvis, new Vector3(-.20f, -.02f, -.06f), new Vector3(.08f, .10f, .08f), leatherDark);
        Ico(rig.Pelvis, new Vector3(-.20f, .055f, -.09f), new Vector3(.085f, .04f, .05f), FacetedPalette.Leather);
        Ico(rig.Pelvis, new Vector3(-.20f, .03f, -.132f), new Vector3(.024f, .024f, .02f), gold, 0, true);
        Ico(rig.Pelvis, new Vector3(.21f, -.01f, -.065f), new Vector3(.055f, .075f, .06f), steel, 1, true);
        Cyl(rig.Pelvis, new Vector3(.21f, .07f, -.065f), .025f, .055f, steelDark, 6, 1f, true);
        Ico(rig.Pelvis, new Vector3(.21f, .105f, -.065f), new Vector3(.033f, .028f, .028f), gold, 1, true);

        // Шея с амице, руки с широкими рукавами и крестами.
        AddNeck(rig, HumanSkin, ivoryDark, gold);
        Cyl(rig.Chest, new Vector3(0, .37f, 0), .115f * bulk, .065f, bone, 8, 1f);
        Cyl(rig.Chest, new Vector3(0, .40f, 0), .103f * bulk, .032f, accent, 8, 1f);
        AddHumanArms(rig, ivory, ivory, HumanSkin, ivory, gold, false, ivory, true, true, bulk);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            bool left = sx < 0;
            Node3D arm = left ? rig.ArmL : rig.ArmR;
            Node3D fore = left ? rig.ForeL : rig.ForeR;
            Ico(arm, new Vector3(0, .02f, 0), new Vector3(.115f, .105f, .105f) * bulk, ivory);
            Ico(arm, new Vector3(sx * .095f, .06f, -.01f), new Vector3(.052f, .05f, .05f), gold, 1, true);
            Cyl(arm, new Vector3(0, -.235f, 0), .094f * bulk, .045f, accent, 8, 1f);
            Cyl(fore, new Vector3(0, -.185f, 0), .146f * bulk, .05f, ivoryDark, 8, 1f);
            Cyl(fore, new Vector3(0, -.25f, 0), .157f * bulk, .032f, gold, 8, 1f, true);
            Box(fore, new Vector3(sx * .03f, -.205f, -.128f), new Vector3(.075f, .026f, .022f), accent);
            Box(fore, new Vector3(sx * .03f, -.19f, -.128f), new Vector3(.026f, .085f, .022f), accent);
            Ico(fore, new Vector3(sx * .03f, -.195f, -.142f), new Vector3(.02f, .02f, .016f), FacetedPalette.GlowHoly, 0, false, 2.0f);
        }

        // Голова: строгое лицо, седые волосы, борода, митра с лент.
        AddHumanHead(rig, HumanSkin, FacetedPalette.Eye, ivoryDark, true);
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Ico(rig.Head, new Vector3(sx * .108f, .17f, .015f), new Vector3(.045f, .09f, .085f), ivoryDark);
            Ico(rig.Head, new Vector3(sx * .122f, .075f, .005f), new Vector3(.025f, .055f, .07f), ivoryDark);
            Box(rig.Head, new Vector3(sx * .018f, .158f, -.152f), new Vector3(.012f, .04f, .022f), FacetedPalette.LeatherDark, rot: new Vector3(0, 0, -sx * .22f));
            Box(rig.Head, new Vector3(sx * .112f, .105f, -.09f), new Vector3(.03f, .012f, .018f), FacetedPalette.LeatherDark, rot: new Vector3(0, 0, -sx * .3f));
            Crystal(rig.Head, new Vector3(sx * .035f, -.03f, -.14f), .022f, .065f, ivoryDark, 0f, new Vector3(.1f, 0, sx * 1.1f));
            Crystal(rig.Head, new Vector3(sx * .05f, .085f, -.14f), .05f, .14f, ivoryDark, 0f, new Vector3(.1f, 0, sx * .2f));
        }
        Ico(rig.Head, new Vector3(0, .04f, -.115f), new Vector3(.075f, .07f, .07f), ivoryDark);
        Crystal(rig.Head, new Vector3(0, -.105f, -.125f), .082f, .20f, bone, 0f, new Vector3(.12f, 0, 0));
        Crystal(rig.Head, new Vector3(.055f, -.08f, -.115f), .05f, .14f, ivoryDark, 0f, new Vector3(.1f, 0, .2f));
        Crystal(rig.Head, new Vector3(-.055f, -.08f, -.115f), .05f, .14f, ivoryDark, 0f, new Vector3(.1f, 0, -.2f));
        Cyl(rig.Head, new Vector3(0, -.23f, -.12f), .036f, .024f, gold, 8, 1f, true, 0f, new Vector3(Mathf.Pi * .5f, 0, 0));
        // Митра.
        Cyl(rig.Head, new Vector3(0, .325f, -.005f), .162f, .085f, ivory, 8, 1f);
        Cyl(rig.Head, new Vector3(0, .29f, -.005f), .17f, .055f, gold, 8, 1f, true);
        Cyl(rig.Head, new Vector3(0, .355f, -.005f), .166f, .032f, accent, 8, 1f);
        Box(rig.Head, new Vector3(0, .445f, -.015f), new Vector3(.255f, .20f, .185f), ivory);
        Box(rig.Head, new Vector3(0, .57f, -.015f), new Vector3(.155f, .15f, .135f), ivory);
        Crystal(rig.Head, new Vector3(0, .66f, -.015f), .08f, .085f, ivory, 0f);
        Box(rig.Head, new Vector3(0, .455f, -.115f), new Vector3(.04f, .19f, .028f), gold, true);
        Box(rig.Head, new Vector3(0, .405f, -.122f), new Vector3(.055f, .16f, .03f), ivoryDark);
        Box(rig.Head, new Vector3(0, .55f, -.075f), new Vector3(.15f, .13f, .055f), ivoryDark, rot: new Vector3(.22f, 0, 0));
        RingBlade(rig.Head, new Vector3(0, .375f, -.142f), .055f, .03f, gold, true, 8, new Vector3(Mathf.Pi * .5f, 0, 0));
        Ico(rig.Head, new Vector3(0, .375f, -.166f), new Vector3(.03f, .03f, .022f), FacetedPalette.GlowHoly, 0, false, 2.4f);
        for (int i = 0; i < 4; i++)
        {
            float ox = i < 2 ? (i == 0 ? -.10f : .10f) : (i == 2 ? .06f : -.06f);
            float oy = i < 2 ? .305f : .375f;
            Ico(rig.Head, new Vector3(ox, oy, -.148f), new Vector3(.024f, .028f, .02f), i < 2 ? accent : FacetedPalette.GlowHoly, 0, false, i < 2 ? 0f : 2.2f);
        }
        Box(rig.Head, new Vector3(0, .40f, -.16f), new Vector3(.038f, .06f, .034f), gold, true);
        // Ленты-инфулы с крестами и бахромой.
        for (int sx = -1; sx <= 1; sx += 2)
        {
            Box(rig.Head, new Vector3(sx * .12f, .18f, .085f), new Vector3(.075f, .32f, .03f), ivory, rot: new Vector3(.18f, 0, sx * .16f));
            Box(rig.Head, new Vector3(sx * .13f, .17f, .11f), new Vector3(.022f, .30f, .024f), accent, rot: new Vector3(.18f, 0, sx * .16f));
            for (int i = 0; i < 2; i++)
            {
                Box(rig.Head, new Vector3(sx * (.125f + i * .015f), .20f - i * .12f, .113f), new Vector3(.06f, .024f, .022f), accent);
                Box(rig.Head, new Vector3(sx * (.125f + i * .015f), .20f - i * .12f, .113f), new Vector3(.024f, .07f, .022f), accent);
            }
            for (int i = 0; i < 3; i++)
            {
                Crystal(rig.Head, new Vector3(sx * (.095f + i * .027f), .015f, .10f), .014f, .04f, gold, 0f, new Vector3(.18f, 0, sx * .16f));
            }
        }

        // Том в правой руке: переплёт, страницы, угольники, застёжка, солнце, лента.
        Node3D book = new Node3D { Name = "Tome", Position = new Vector3(0, .045f, -.02f), Rotation = new Vector3(.25f, -.15f, .08f) };
        rig.WeaponR.AddChild(book);
        Box(book, new Vector3(0, 0, 0), new Vector3(.33f, .42f, .09f), leatherDark);
        Box(book, new Vector3(0, 0, .012f), new Vector3(.29f, .37f, .075f), bone);
        Box(book, new Vector3(0, 0, -.056f), new Vector3(.33f, .42f, .03f), FacetedPalette.C("#5a2630"));
        Box(book, new Vector3(0, 0, -.075f), new Vector3(.24f, .31f, .025f), ivory);
        Box(book, new Vector3(.16f, 0, 0), new Vector3(.055f, .42f, .095f), leatherDark);
        for (int i = 0; i < 4; i++) Box(book, new Vector3(.168f, -.15f + i * .10f, 0), new Vector3(.062f, .025f, .10f), gold, true);
        for (int i = 0; i < 4; i++)
        {
            float ox = i % 2 == 0 ? -.15f : .15f;
            float oy = i < 2 ? .19f : -.19f;
            Box(book, new Vector3(ox, oy, -.03f), new Vector3(.06f, .06f, .10f), gold, true);
            Ico(book, new Vector3(ox, oy, -.086f), new Vector3(.017f, .018f, .015f), accent, 0);
        }
        Box(book, new Vector3(-.145f, 0, -.04f), new Vector3(.07f, .16f, .035f), gold, true);
        Ico(book, new Vector3(-.15f, .02f, -.065f), new Vector3(.025f, .026f, .018f), FacetedPalette.GlowHoly, 0, false, 2.2f);
        RingBlade(book, new Vector3(0, .02f, -.093f), .075f, .03f, gold, true, 10, new Vector3(Mathf.Pi * .5f, 0, 0));
        Ico(book, new Vector3(0, .02f, -.116f), new Vector3(.032f, .032f, .02f), FacetedPalette.GlowHoly, 0, false, 2.2f);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.Pi * .25f;
            Crystal(book, new Vector3(Mathf.Cos(a) * .085f, .02f + Mathf.Sin(a) * .085f, -.096f), .016f, .035f, accent, 0f, new Vector3(0, 0, -a + Mathf.Pi * .5f));
        }
        Box(book, new Vector3(-.03f, -.24f, -.03f), new Vector3(.04f, .13f, .022f), crimson, rot: new Vector3(.15f, 0, .15f));
        Crystal(book, new Vector3(-.045f, -.31f, -.03f), .02f, .035f, gold, 0f, new Vector3(.15f, 0, .15f));

        // Кадило на цепи в левой руке (маятник CenserPivot).
        var pivot = new Node3D { Name = "CenserPivot" };
        rig.WeaponL.AddChild(pivot);
        rig.CenserPivot = pivot;
        Cyl(pivot, new Vector3(0, -.05f, -.02f), .028f, .025f, gold, 8, 1f, true, 0f, new Vector3(Mathf.Pi * .5f, 0, 0));
        for (int i = 0; i < 5; i++)
        {
            Cyl(pivot, new Vector3(0, -.11f - i * .07f, -.025f), .022f, .05f, i % 2 == 0 ? gold : steelDark, 6, 1f, true, 0f, new Vector3(Mathf.Pi * .5f, 0, .25f * i));
        }
        Vector3 cb = new Vector3(0, -.50f, -.025f);
        Ico(pivot, cb, new Vector3(.058f, .05f, .058f), gold, 1, true);
        Cone(pivot, cb + new Vector3(0, -.085f, 0), .088f, .10f, accent, 6, true, 0f, new Vector3(Mathf.Pi, 0, 0));
        Cyl(pivot, cb + new Vector3(0, -.135f, 0), .092f, .03f, gold, 8, 1f, true);
        Ico(pivot, cb + new Vector3(0, -.175f, 0), new Vector3(.075f, .07f, .075f), FacetedPalette.Ember, 1, false, 2.8f);
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.Pi / 3f;
            Vector3 rib = new Vector3(Mathf.Cos(a) * .086f, cb.Y - .185f, cb.Z + Mathf.Sin(a) * .086f);
            Box(pivot, rib, new Vector3(.022f, .16f, .022f), gold, true);
        }
        Cone(pivot, cb + new Vector3(0, -.295f, 0), .06f, .075f, gold, 6, true, 0f, new Vector3(Mathf.Pi, 0, 0));
        Ico(pivot, cb + new Vector3(0, -.345f, 0), new Vector3(.034f, .036f, .034f), steelDark, 0, true);
        Crystal(pivot, cb + new Vector3(0, -.40f, 0), .024f, .055f, FacetedPalette.GlowHoly, 2.2f, new Vector3(Mathf.Pi, 0, 0));
        // Дымок: несколько светлых фасеток.
        Ico(pivot, cb + new Vector3(.02f, .10f, -.01f), new Vector3(.055f, .06f, .055f), bone, 1);
        Ico(pivot, cb + new Vector3(-.025f, .19f, -.02f), new Vector3(.072f, .08f, .07f), bone, 1);
        Ico(pivot, cb + new Vector3(.015f, .29f, -.03f), new Vector3(.085f, .09f, .08f), ivory, 1);
        Ico(pivot, cb + new Vector3(-.02f, .39f, -.04f), new Vector3(.06f, .065f, .06f), bone, 1);
        return rig;
    }
}
