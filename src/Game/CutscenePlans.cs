using System.Collections.Generic;
using System.Linq;
using Godot;
using Rpg1.Core;

namespace Rpg1.Game;

/// <summary>
/// Сценарии катсен: точки съёмки и тексты субтитров. Для каждого региона — свой первый выход
/// и свой штурм цитадели; сюжетные — пролог в пещере и финал у последней печати.
/// </summary>
public static class CutscenePlans
{
    private static CutsceneShot Shot(Vector3 camFrom, Vector3 camTo, Vector3 lookFrom, Vector3 lookTo, float duration, string subtitle, float fovFrom = 60f, float fovTo = 60f)
    {
        return new CutsceneShot
        {
            CamFrom = camFrom,
            CamTo = camTo,
            LookFrom = lookFrom,
            LookTo = lookTo,
            Duration = duration,
            Subtitle = subtitle,
            FovFrom = fovFrom,
            FovTo = fovTo,
        };
    }

    private static Vector3 Outdoor(RegionLayoutBase layout, float x, float z, float lift)
    {
        float g = Mathf.Max(layout.Height(x, z), layout.WaterY + 0.35f);
        return new Vector3(x, g + lift, z);
    }

    private static Vector3 CampLocal(RegionLayoutBase layout, CampDef camp, float lx, float ly, float lz)
    {
        Vector3 p = layout.CampLocalToWorld(camp, new Vector3(lx, 0f, lz));
        p.Y = layout.GroundY(camp) + ly;
        return p;
    }

    public static List<CutsceneShot> Build(GameRoot game, CutsceneDef def)
    {
        if (def == null) return new List<CutsceneShot>();
        RegionLayoutBase layout = RegionLayouts.Current;
        return def.Kind switch
        {
            CutsceneDefs.KindRegion => BuildRegionIntro(layout, def.RegionId),
            CutsceneDefs.KindAssault => BuildAssault(layout, def.RegionId),
            _ => def.Id == CutsceneDefs.PrologueId ? BuildPrologue() : BuildFinale(game, layout),
        };
    }

    private static List<CutsceneShot> BuildRegionIntro(RegionLayoutBase layout, string regionId)
    {
        return regionId switch
        {
            "swamp" => BuildSwampIntro(layout),
            "highlands" => BuildHighlandsIntro(layout),
            "underground" => BuildUndergroundIntro(layout),
            _ => BuildForestIntro(layout),
        };
    }

    // ----- Лес людей -----

    private static List<CutsceneShot> BuildForestIntro(RegionLayoutBase layout)
    {
        Vector3 spawn = new(layout.SpawnX, layout.Height(layout.SpawnX, layout.SpawnZ), layout.SpawnZ);
        CampDef camp = layout.GetCamp("palisade");
        return new List<CutsceneShot>
        {
            Shot(
                Outdoor(layout, spawn.X + 7.5f, spawn.Z - 3.2f, 8.8f),
                Outdoor(layout, spawn.X + 3.2f, spawn.Z - 1.6f, 4.7f),
                Outdoor(layout, spawn.X, spawn.Z + 34f, 1.9f),
                Outdoor(layout, spawn.X + 2.5f, spawn.Z + 22f, 1.8f),
                2.6f,
                "После долгого сна тролль выходит из логова. Люди пришли в его лес — с топорами, огнём и бумагами.",
                63f, 58f),
            Shot(
                CampLocal(layout, camp, 7.2f, 8.2f, 36f),
                CampLocal(layout, camp, 2.6f, 5.0f, 28f),
                CampLocal(layout, camp, 0f, 2.6f, -2f),
                CampLocal(layout, camp, 0f, 2.2f, -5f),
                2.6f,
                "Пять лагерей-крепостей, помосты, частоколы и дозорные башни. За их стенами — чужие капитаны.",
                60f, 56f),
            Shot(
                Outdoor(layout, spawn.X - 3.8f, spawn.Z + 4.2f, 2.25f),
                Outdoor(layout, spawn.X - 2.2f, spawn.Z + 5.6f, 1.85f),
                Outdoor(layout, spawn.X, spawn.Z, 1.45f),
                Outdoor(layout, spawn.X, spawn.Z, 1.5f),
                2.8f,
                "Пора вернуть лес. Пять лагерей, пять вожаков — и цитадель, где засел лесной воевода.",
                54f, 46f),
        };
    }

    // ----- Гнилые болота -----

    private static List<CutsceneShot> BuildSwampIntro(RegionLayoutBase layout)
    {
        Vector3 spawn = new(layout.SpawnX, layout.Height(layout.SpawnX, layout.SpawnZ), layout.SpawnZ);
        CampDef camp = layout.GetCamp("swamp_crossing");
        CampDef stilts = layout.GetCamp("swamp_stilts");
        return new List<CutsceneShot>
        {
            Shot(
                Outdoor(layout, spawn.X - 10f, spawn.Z - 8f, 10.2f),
                Outdoor(layout, spawn.X - 4f, spawn.Z - 2f, 6.2f),
                Outdoor(layout, stilts.X, stilts.Z, 1.8f),
                Outdoor(layout, stilts.X + 6f, stilts.Z + 4f, 1.8f),
                2.7f,
                "Топь дышит туманом. На сваях, дамбах и затонувших часовнях уже горят чужие костры.",
                63f, 58f),
            Shot(
                CampLocal(layout, camp, 6.4f, 7.2f, 34f),
                CampLocal(layout, camp, 2.0f, 4.4f, 26f),
                CampLocal(layout, camp, 0f, 2.4f, -2f),
                CampLocal(layout, camp, 0f, 2.1f, -4f),
                2.6f,
                "Пять лагерей, топкие гати и полководец Корвин, что топит чужаков в собственной вере.",
                60f, 56f),
            Shot(
                Outdoor(layout, spawn.X - 3.6f, spawn.Z + 4.3f, 2.15f),
                Outdoor(layout, spawn.X - 2.2f, spawn.Z + 5.5f, 1.85f),
                Outdoor(layout, spawn.X, spawn.Z, 1.45f),
                Outdoor(layout, spawn.X, spawn.Z, 1.5f),
                2.8f,
                "Тролль идёт по гати. Болото примет его или поглотит — но люди уйдут первыми.",
                54f, 46f),
        };
    }

    // ----- Крутые нагорья -----

    private static List<CutsceneShot> BuildHighlandsIntro(RegionLayoutBase layout)
    {
        Vector3 spawn = new(layout.SpawnX, layout.Height(layout.SpawnX, layout.SpawnZ), layout.SpawnZ);
        CampDef camp = layout.GetCamp("high_pass");
        return new List<CutsceneShot>
        {
            Shot(
                Outdoor(layout, spawn.X - 12f, spawn.Z - 6f, 11.5f),
                Outdoor(layout, spawn.X - 7.5f, spawn.Z - 3f, 6.8f),
                Outdoor(layout, camp.X, camp.Z, 2.0f),
                Outdoor(layout, camp.X + 3f, camp.Z + 5f, 1.9f),
                2.7f,
                "Ветер свистит над перевалами. Выше леса — чужие форты, скиты и горные тропы.",
                64f, 58f),
            Shot(
                CampLocal(layout, camp, 6.4f, 8.0f, 35f),
                CampLocal(layout, camp, 2.0f, 4.7f, 27f),
                CampLocal(layout, camp, 0f, 2.5f, -2f),
                CampLocal(layout, camp, 0f, 2.2f, -4f),
                2.6f,
                "Лагеря стоят на террасах: чтобы выбить людей, придётся карабкаться по серпантинам.",
                60f, 56f),
            Shot(
                Outdoor(layout, spawn.X - 4.0f, spawn.Z + 4.6f, 2.3f),
                Outdoor(layout, spawn.X - 2.3f, spawn.Z + 5.8f, 1.9f),
                Outdoor(layout, spawn.X, spawn.Z, 1.45f),
                Outdoor(layout, spawn.X, spawn.Z, 1.5f),
                2.8f,
                "Асгер, Горный воевода, уже ждёт в цитадели. Но сначала — перевалы.",
                54f, 46f),
        };
    }

    // ----- Глубокие штольни -----

    private static List<CutsceneShot> BuildUndergroundIntro(RegionLayoutBase layout)
    {
        float floor = layout.Height(-56f, -62f);
        return new List<CutsceneShot>
        {
            Shot(
                new Vector3(-52.2f, floor + 5.0f, -58.2f),
                new Vector3(-53.6f, floor + 3.3f, -60.0f),
                new Vector3(-57.5f, floor + 1.25f, -64.2f),
                new Vector3(-56.0f, floor + 1.4f, -63.0f),
                2.6f,
                "Под корнями леса — старые штольни. Здесь пахнет рудой, сыростью и чужим железом.",
                62f, 58f),
            Shot(
                new Vector3(-30f + 4.8f, floor + 5.2f, -42f + 4.6f),
                new Vector3(-30f + 2.4f, floor + 2.8f, -42f + 2.2f),
                new Vector3(-30f - 2.0f, floor + 2.0f, -42f - 2.0f),
                new Vector3(-30f, floor + 2.4f, -42f),
                2.6f,
                "Здесь сходятся штреки трёх горизонтов. Где-то внизу — Древний зал и последняя печать.",
                62f, 58f),
            Shot(
                new Vector3(-56f + 3.2f, floor + 1.95f, -64f + 2.7f),
                new Vector3(-56f + 2.0f, floor + 1.72f, -64f + 1.65f),
                new Vector3(-56f, floor + 1.45f, -64f),
                new Vector3(-56f, floor + 1.5f, -64f),
                2.8f,
                "Тролль спускается во тьму. Люди отвыкли бояться того, что живёт под землёй.",
                54f, 46f),
        };
    }

    // ----- Штурм цитадели (4 региона) -----

    private static List<CutsceneShot> BuildAssault(RegionLayoutBase layout, string regionId)
    {
        CampDef citadel = layout.Citadel;
        if (citadel == null) return new List<CutsceneShot>();
        Vector3 CL(float x, float y, float z) => CampLocal(layout, citadel, x, y, z);
        string taunt = regionId switch
        {
            "swamp" => "— Топь примет твои кости, тролль, — шепчет Корвин.",
            "highlands" => "— Выше гор только мой выстрел, — целится Асгер.",
            "underground" => "— Под землёй даже эхо служит мне, — улыбается Морвен.",
            _ => "— Лес помнит хозяев, — гремит Гарен. — Ты здесь лишь сорняк!",
        };
        return new List<CutsceneShot>
        {
            Shot(
                CL(7.5f, 10.5f, 31f),
                CL(3.0f, 6.6f, 22.5f),
                CL(0f, 2.2f, -2f),
                CL(0f, 2.0f, -8f),
                2.5f,
                "Шов смыкается за спиной. Пути назад нет — только арена, орда и полководец.",
                62f, 57f),
            Shot(
                CL(-9.5f, 3.3f, 10.5f),
                CL(-4.5f, 2.3f, 4.5f),
                CL(0f, 1.8f, -10f),
                CL(0.5f, 1.8f, -14f),
                2.6f,
                "Капитаны лагерей встали под его знамёна. Орда из тридцати бойцов ждёт первой крови.",
                58f, 54f),
            Shot(
                CL(2.2f, 2.35f, -11.8f),
                CL(1.2f, 1.95f, -13.2f),
                CL(0f, 1.75f, -15.4f),
                CL(0f, 1.75f, -15.4f),
                2.9f,
                taunt,
                52f, 44f),
            Shot(
                CL(0.6f, 1.9f, 26.0f),
                CL(0.2f, 1.7f, 24.2f),
                CL(0f, 1.6f, 0f),
                CL(0f, 1.8f, -6f),
                2.3f,
                "Одолей полководца — и шов падёт. Остатки орды рассеются, а капитаны разбегутся по лагерям.",
                60f, 56f),
        };
    }

    // ----- Сюжет: пролог в пещере -----

    private static List<CutsceneShot> BuildPrologue()
    {
        return new List<CutsceneShot>
        {
            Shot(
                new Vector3(4.15f, 2.95f, 6.05f),
                new Vector3(3.85f, 2.7f, 5.45f),
                new Vector3(0.2f, 1.45f, -1.3f),
                new Vector3(0.05f, 1.4f, -1.1f),
                2.6f,
                "Тролль просыпается в своём логове. Над лесом снова дымят чужие костры.",
                58f, 56f),
            Shot(
                new Vector3(3.2f, 2.15f, 3.75f),
                new Vector3(2.75f, 2.05f, 3.2f),
                new Vector3(-1.2f, 1.4f, 0.15f),
                new Vector3(-1.05f, 1.45f, 0.15f),
                2.7f,
                "Люди пришли с топорами, бумагами и печатями. Они считают лес своим.",
                56f, 52f),
            Shot(
                new Vector3(1.95f, 1.8f, 2.7f),
                new Vector3(1.6f, 1.68f, 2.3f),
                new Vector3(-1.05f, 1.7f, 0.25f),
                new Vector3(-1.05f, 1.7f, 0.25f),
                2.9f,
                "Пора напомнить им, кто здесь хозяин. Право клыка — древнее любых бумаг.",
                54f, 46f),
        };
    }

    // ----- Сюжет: финал у последней печати -----

    private static List<CutsceneShot> BuildFinale(GameRoot game, RegionLayoutBase layout)
    {
        StoryPointDef seal = layout.StoryPoints?.FirstOrDefault(p => p.Id == "under_throne");
        float sx = seal != null ? seal.X : 20f;
        float sz = seal != null ? seal.Z : -4.2f;
        float sy = layout.Height(sx, sz);
        Vector3 playerPos = game != null && game.Player != null ? game.Player.GlobalPosition : new Vector3(sx, sy + 0.15f, sz);
        float py = layout.Height(playerPos.X, playerPos.Z);
        string variant = game != null && game.Story != null ? game.Story.EpilogueVariant : "";
        string finalLine = variant switch
        {
            "fang" => "Клык снова правит лесом. Бумаги сгорели в костре у логова.",
            "root" => "Тролль не стал жечь грамоты. Он вписал в них одну строку: земля принадлежит лесу.",
            _ => "Ни клык, ни корень не взяли верх. Но лес снова принадлежит троллю.",
        };
        var shots = new List<CutsceneShot>
        {
            Shot(
                new Vector3(sx - 8.5f, sy + 2.9f, sz - 0.5f),
                new Vector3(sx - 4.8f, sy + 2.3f, sz - 0.2f),
                new Vector3(sx + 7f, sy + 1.8f, sz + 0.1f),
                new Vector3(sx + 14f, sy + 1.8f, sz + 0.2f),
                2.9f,
                "Последняя печать сломана. Все грамоты и печати — прах. Под корнями леса больше нет чужой власти.",
                62f, 56f),
            Shot(
                new Vector3(playerPos.X + 5.2f, py + 2.05f, playerPos.Z + 2.0f),
                new Vector3(playerPos.X + 3.4f, py + 1.8f, playerPos.Z + 1.25f),
                new Vector3(playerPos.X, py + 1.45f, playerPos.Z),
                new Vector3(playerPos.X, py + 1.5f, playerPos.Z),
                2.8f,
                finalLine,
                54f, 46f),
        };
        CampDef citadel = layout.Citadel;
        if (citadel != null)
        {
            shots.Insert(1, Shot(
                CampLocal(layout, citadel, 7.0f, 5.2f, 10f),
                CampLocal(layout, citadel, 3.0f, 3.4f, 4.5f),
                CampLocal(layout, citadel, 0f, 2.4f, -16f),
                CampLocal(layout, citadel, 0f, 2.6f, -21f),
                2.8f,
                "Древний зал пуст. Знамёна Верховного полководца пали, и штольни снова принадлежат тьме.",
                60f, 56f));
        }
        return shots;
    }
}
