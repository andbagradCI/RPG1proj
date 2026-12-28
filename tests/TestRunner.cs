using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Rpg1.Core;

namespace Rpg1.Tests;

public partial class TestRunner : Node
{
    private int _passed;
    private int _failed;

    public override void _Ready()
    {
        // 1. DirectionResolver
        Run("DirectionResolver.DominantAxisAndTies", DirectionResolver_DominantAxisAndTies);
        Run("DirectionResolver.MinFlickAndCustomThreshold", DirectionResolver_MinFlickAndCustomThreshold);

        // 2. DerivedStats
        Run("DerivedStats.Base", DerivedStats_Base);
        Run("DerivedStats.StrengthGrowth", DerivedStats_StrengthGrowth);
        Run("DerivedStats.AgilityGrowth", DerivedStats_AgilityGrowth);
        Run("DerivedStats.OtherFormulasAndModifiers", DerivedStats_OtherFormulasAndModifiers);

        // 3. Progression / PlayerProgress
        Run("Progression.Formulas", Progression_Formulas);
        Run("PlayerProgress.AddXpLevelUps", PlayerProgress_AddXpLevelUps);
        Run("PlayerProgress.MaxLevel", PlayerProgress_MaxLevel);
        Run("PlayerProgress.RestoreAndReset", PlayerProgress_RestoreAndReset);

        // 4. PassiveTreeDefinition
        Run("PassiveTreeDefinition.CountsAndUniqueIds", PassiveTreeDefinition_CountsAndUniqueIds);
        Run("PassiveTreeDefinition.RayComposition", PassiveTreeDefinition_RayComposition);
        Run("PassiveTreeDefinition.BranchGeometry", PassiveTreeDefinition_BranchGeometry);
        Run("PassiveTreeDefinition.IntersectionComposition", PassiveTreeDefinition_IntersectionComposition);
        Run("PassiveTreeDefinition.FinalAbilities", PassiveTreeDefinition_FinalAbilities);
        Run("PassiveTreeDefinition.CenterAndPrereqs", PassiveTreeDefinition_CenterAndPrereqs);

        // 5. PassiveTreeState / PassiveTreeRules
        Run("PassiveTreeState.NoPointsBlocksEverything", PassiveTreeState_NoPointsBlocksEverything);
        Run("PassiveTreeState.PrereqCenterAndUnknownBlocked", PassiveTreeState_PrereqCenterAndUnknownBlocked);
        Run("PassiveTreeState.FinalRequiresAllThreeMediums", PassiveTreeState_FinalRequiresAllThreeMediums);
        Run("PassiveTreeState.FullStrengthRayBuild", PassiveTreeState_FullStrengthRayBuild);
        Run("PassiveTreeState.IntersectionGate", PassiveTreeState_IntersectionGate);
        Run("PassiveTreeState.IntersectionSmallBonus", PassiveTreeState_IntersectionSmallBonus);
        Run("PassiveTreeState.IntersectionAllocateAndEffects", PassiveTreeState_IntersectionAllocateAndEffects);
        Run("PassiveTreeState.IntersectionFullScore", PassiveTreeState_IntersectionFullScore);
        Run("PassiveTreeState.DeallocateRules", PassiveTreeState_DeallocateRules);
        Run("PassiveTreeState.DeallocateGateProtected", PassiveTreeState_DeallocateGateProtected);
        Run("PassiveTreeState.Respec", PassiveTreeState_Respec);
        Run("PassiveTreeState.LoadAllocatedRestoresSnapshot", PassiveTreeState_LoadAllocatedRestoresSnapshot);
        Run("PassiveTreeState.LoadAllocatedFiltersInvalid", PassiveTreeState_LoadAllocatedFiltersInvalid);
        Run("PassiveTreeState.LoadAllocatedGateRollback", PassiveTreeState_LoadAllocatedGateRollback);
        Run("PassiveTreeState.LoadAllocatedPointLimit", PassiveTreeState_LoadAllocatedPointLimit);
        Run("PassiveTreeState.FullIntellectRay", PassiveTreeState_FullIntellectRay);
        Run("PassiveTreeState.FullWisdomRay", PassiveTreeState_FullWisdomRay);
        Run("PassiveTreeState.FullAgilityRay", PassiveTreeState_FullAgilityRay);
        Run("PassiveTreeState.FullEnduranceRay", PassiveTreeState_FullEnduranceRay);
        Run("PassiveTreeState.FullDexterityRay", PassiveTreeState_FullDexterityRay);
        Run("PassiveTreeState.EnduranceMediums", PassiveTreeState_EnduranceMediums);
        Run("PassiveTreeState.AgilityMediums", PassiveTreeState_AgilityMediums);
        Run("PassiveTreeState.DexterityMediums", PassiveTreeState_DexterityMediums);
        Run("PassiveTreeState.IntellectMediums", PassiveTreeState_IntellectMediums);
        Run("PassiveTreeState.WisdomMediums", PassiveTreeState_WisdomMediums);
        Run("PassiveTreeState.Intersection0Effect", PassiveTreeState_Intersection0Effect);
        Run("PassiveTreeState.Intersection1Effect", PassiveTreeState_Intersection1Effect);
        Run("PassiveTreeState.Intersection2Effect", PassiveTreeState_Intersection2Effect);
        Run("PassiveTreeState.Intersection3Effect", PassiveTreeState_Intersection3Effect);
        Run("PassiveTreeState.Intersection4Effect", PassiveTreeState_Intersection4Effect);
        Run("PassiveTreeState.Intersection5Effect", PassiveTreeState_Intersection5Effect);

        // 6. CombatResolver
        Run("CombatResolver.MeleeHitNoBlock", CombatResolver_MeleeHitNoBlock);
        Run("CombatResolver.MeleeBlocked", CombatResolver_MeleeBlocked);
        Run("CombatResolver.MeleeWrongBlockGuardBroken", CombatResolver_MeleeWrongBlockGuardBroken);
        Run("CombatResolver.MeleeParry", CombatResolver_MeleeParry);
        Run("CombatResolver.MeleeParryWindowExpired", CombatResolver_MeleeParryWindowExpired);
        Run("CombatResolver.MeleeParryExactBoundary", CombatResolver_MeleeParryExactBoundary);
        Run("CombatResolver.MeleeLowStaminaGuardBroken", CombatResolver_MeleeLowStaminaGuardBroken);
        Run("CombatResolver.MeleeBlockStaminaBoundaryAndMult", CombatResolver_MeleeBlockStaminaBoundaryAndMult);
        Run("CombatResolver.ProjectileNoUnlock", CombatResolver_ProjectileNoUnlock);
        Run("CombatResolver.ProjectileBlocked", CombatResolver_ProjectileBlocked);
        Run("CombatResolver.ProjectileWrongDirection", CombatResolver_ProjectileWrongDirection);
        Run("CombatResolver.ProjectileNoBlock", CombatResolver_ProjectileNoBlock);

        // 7. EnemyArchetypes
        Run("EnemyArchetypes.CountsAndUniqueIds", EnemyArchetypes_CountsAndUniqueIds);
        Run("EnemyArchetypes.XpRewards", EnemyArchetypes_XpRewards);
        Run("EnemyArchetypes.SpecificStats", EnemyArchetypes_SpecificStats);
        Run("EnemyArchetypes.ShortNames", EnemyArchetypes_ShortNames);

        // 8. ForestLayout
        Run("ForestLayout.CampsAndTotals", ForestLayout_CampsAndTotals);
        Run("ForestLayout.GeometryAndBounds", ForestLayout_GeometryAndBounds);
        Run("ForestLayout.SpawnsInsidePlayable", ForestLayout_SpawnsInsidePlayable);
        Run("ForestLayout.ClampPlayable", ForestLayout_ClampPlayable);
        Run("ForestLayout.FortArchitectureAndSpacing", ForestLayout_FortArchitectureAndSpacing);

        // 8b. Terrain (рельеф)
        Run("Terrain.ReliefShapeAndPads", Terrain_ReliefShapeAndPads);

        // 9. AbilityDefs
        Run("AbilityDefs.AllValidAndUnique", AbilityDefs_AllValidAndUnique);
        Run("AbilityDefs.SpecificValues", AbilityDefs_SpecificValues);

        GD.Print($"ИТОГО: passed={_passed}, failed={_failed}");
        GetTree().Quit(_failed > 0 ? 1 : 0);
    }

    private void Run(string name, Action test)
    {
        try
        {
            test();
            _passed++;
            GD.Print($"PASS {name}");
        }
        catch (Exception ex)
        {
            _failed++;
            GD.PrintErr($"FAIL {name}: {ex.Message}");
        }
    }

    // ---------- Assertions ----------

    private static void AssertTrue(bool condition, string message = null)
    {
        if (!condition) throw new InvalidOperationException(message ?? "Ожидалось true, получено false");
    }

    private static void AssertFalse(bool condition, string message = null)
    {
        if (condition) throw new InvalidOperationException(message ?? "Ожидалось false, получено true");
    }

    private static void AssertEqual<T>(T actual, T expected, string message = null)
    {
        if (!EqualityComparer<T>.Default.Equals(actual, expected))
            throw new InvalidOperationException($"{message ?? "Значения не равны"}: expected={expected}, actual={actual}");
    }

    private static void AssertNull(object value, string message = null)
    {
        if (value != null)
            throw new InvalidOperationException($"{message ?? "Ожидался null"}: actual={value}");
    }

    private static void AssertNotNull(object value, string message = null)
    {
        if (value == null)
            throw new InvalidOperationException(message ?? "Ожидалось значение не null");
    }

    private static void AssertNear(double actual, double expected, string message = null, double eps = 1e-6)
    {
        if (double.IsNaN(actual) || Math.Abs(actual - expected) > eps)
            throw new InvalidOperationException($"{message ?? "Значения не близки"}: expected={expected}, actual={actual}");
    }

    private static void AssertContains<T>(IEnumerable<T> collection, T item, string message = null)
    {
        if (!collection.Contains(item))
            throw new InvalidOperationException($"{message ?? "Элемент не найден"}: {item}");
    }

    private static void AssertNotContains<T>(IEnumerable<T> collection, T item, string message = null)
    {
        if (collection.Contains(item))
            throw new InvalidOperationException($"{message ?? "Элемент не должен присутствовать"}: {item}");
    }

    // ---------- Helpers ----------

    private static PassiveTreeState StateWithPoints(int points)
    {
        var state = new PassiveTreeState();
        state.SetTotalPoints(points);
        return state;
    }

    private static readonly string[] BranchSuffixes =
    {
        "s0", "sA1", "sA2", "sA3", "mA", "sB1", "sB2", "mB", "sC1", "sC2", "mC", "final",
    };

    private static string BranchId(StatType stat, string suffix) =>
        $"{stat.ToString().ToLowerInvariant()}_{suffix}";

    private static List<TreeNodeDef> BranchNodes(StatType stat) =>
        BranchSuffixes.Select(s => PassiveTreeDefinition.Get(BranchId(stat, s))).ToList();

    private static void MustAllocate(PassiveTreeState state, string id)
    {
        if (!state.CanAllocate(id))
            throw new InvalidOperationException($"Ожидалась доступность {id}, причина: {state.GetBlockReason(id)}");
        if (!state.Allocate(id))
            throw new InvalidOperationException($"Allocate({id}) вернул false");
    }

    private static void AllocateNodes(PassiveTreeState state, StatType stat, params string[] suffixes)
    {
        foreach (string suffix in suffixes)
            MustAllocate(state, BranchId(stat, suffix));
    }

    private static void AllocateBranch(PassiveTreeState state, StatType stat, int count = 12)
    {
        for (int i = 0; i < count; i++)
            MustAllocate(state, BranchId(stat, BranchSuffixes[i]));
    }

    private static void AllocateLaneA4(PassiveTreeState state, StatType stat) =>
        AllocateNodes(state, stat, "s0", "sA1", "sA2", "sA3");

    private static void AllocateIntersection(PassiveTreeState state, int index)
    {
        for (int pos = 1; pos <= PassiveTreeDefinition.IntersectionNodes; pos++)
            MustAllocate(state, $"inter_{index}_{pos}");
    }

    private static bool IsNonDegenerate(IReadOnlyList<(float x, float y)> pts)
    {
        for (int i = 0; i < pts.Count; i++)
        for (int j = i + 1; j < pts.Count; j++)
        for (int k = j + 1; k < pts.Count; k++)
        {
            float area2 = (pts[j].x - pts[i].x) * (pts[k].y - pts[i].y)
                        - (pts[j].y - pts[i].y) * (pts[k].x - pts[i].x);
            if (MathF.Abs(area2) > 1e-4f) return true;
        }
        return false;
    }

    // ---------- 1. DirectionResolver ----------

    private static void DirectionResolver_DominantAxisAndTies()
    {
        AttackDirection dir;
        AssertTrue(DirectionResolver.TryResolve(20, 3, out dir), "(20,3) должно резолвиться");
        AssertEqual(dir, AttackDirection.Right, "(20,3)");

        AssertTrue(DirectionResolver.TryResolve(-20, 3, out dir), "(-20,3) должно резолвиться");
        AssertEqual(dir, AttackDirection.Left, "(-20,3)");

        AssertTrue(DirectionResolver.TryResolve(2, -20, out dir), "(2,-20) должно резолвиться");
        AssertEqual(dir, AttackDirection.Overhead, "(2,-20)");

        AssertTrue(DirectionResolver.TryResolve(2, 20, out dir), "(2,20) должно резолвиться");
        AssertEqual(dir, AttackDirection.Thrust, "(2,20)");

        // При равенстве |dx| == |dy| побеждает X.
        AssertTrue(DirectionResolver.TryResolve(5, 5, out dir), "(5,5)");
        AssertEqual(dir, AttackDirection.Right, "равенство (5,5) → Right");

        AssertTrue(DirectionResolver.TryResolve(-5, 5, out dir), "(-5,5)");
        AssertEqual(dir, AttackDirection.Left, "равенство (-5,5) → Left");

        AssertTrue(DirectionResolver.TryResolve(5, -5, out dir), "(5,-5)");
        AssertEqual(dir, AttackDirection.Right, "равенство (5,-5) → Right");

        AssertTrue(DirectionResolver.TryResolve(-5, -5, out dir), "(-5,-5)");
        AssertEqual(dir, AttackDirection.Left, "равенство (-5,-5) → Left");
    }

    private static void DirectionResolver_MinFlickAndCustomThreshold()
    {
        AttackDirection dir;
        AssertFalse(DirectionResolver.TryResolve(2, -2, out dir), "(2,-2) при пороге 4 должно быть false");
        AssertEqual(dir, AttackDirection.Thrust, "при false out = default Thrust");

        AssertFalse(DirectionResolver.TryResolve(3, 0, out dir), "(3,0) при пороге 4 false");
        AssertEqual(dir, AttackDirection.Thrust, "out сбрасывается в Thrust");

        AssertFalse(DirectionResolver.TryResolve(0, -3.9f, out dir), "(0,-3.9) false");
        AssertEqual(dir, AttackDirection.Thrust, "out = Thrust");

        // Кастомный порог.
        AssertFalse(DirectionResolver.TryResolve(8, 0, out dir, 10f), "(8,0) при пороге 10 false");
        AssertEqual(dir, AttackDirection.Thrust, "кастомный порог false");

        AssertFalse(DirectionResolver.TryResolve(9.99f, -9.99f, out dir, 10f), "(9.99,-9.99) при пороге 10 false");

        AssertTrue(DirectionResolver.TryResolve(10, 0, out dir, 10f), "(10,0) при пороге 10 true");
        AssertEqual(dir, AttackDirection.Right, "(10,0)");

        AssertTrue(DirectionResolver.TryResolve(-10, 0, out dir, 10f), "(-10,0) при пороге 10 true");
        AssertEqual(dir, AttackDirection.Left, "(-10,0)");

        AssertTrue(DirectionResolver.TryResolve(0, -12, out dir, 10f), "(0,-12) при пороге 10 true");
        AssertEqual(dir, AttackDirection.Overhead, "(0,-12)");

        AssertTrue(DirectionResolver.TryResolve(2, 2, out dir, 2f), "порог 2: (2,2) true");
        AssertEqual(dir, AttackDirection.Right, "(2,2) → Right");
    }

    // ---------- 2. DerivedStats ----------

    private static void DerivedStats_Base()
    {
        var d = DerivedStats.Compute(StatBlock.Base(), new Modifiers());
        AssertEqual(d.MaxHealth, 160, "MaxHealth");
        AssertNear(d.MaxStamina, 100.0, "MaxStamina");
        AssertNear(d.MaxFocus, 48.0, "MaxFocus");
        AssertNear(d.FocusRegen, 6.9, "FocusRegen");
        AssertNear(d.MeleeDamage, 22.0, "MeleeDamage");
        AssertNear(d.MoveSpeed, 5.2, "MoveSpeed");
        AssertNear(d.AttackSpeedMult, 1.0, "AttackSpeedMult");
        AssertNear(d.SpellPower, 1.0, "SpellPower");
        AssertNear(d.MagicResist, 0.045, "MagicResist");
    }

    private static void DerivedStats_StrengthGrowth()
    {
        var stats = StatBlock.Base();
        stats[StatType.Strength] = 13; // +8
        var mods = new Modifiers();
        var d = DerivedStats.Compute(stats, mods);

        // 22 * (1 + 0.03 * 8) = 27.28
        AssertNear(d.MeleeDamage, 27.28, "MeleeDamage при Strength=13");
        // 100 + 10*5 + 2*13 = 176
        AssertEqual(d.MaxHealth, 176, "MaxHealth при Strength=13");
        AssertNear(d.MoveSpeed, 5.2, "MoveSpeed не меняется");
        AssertNear(d.AttackSpeedMult, 1.0, "AttackSpeedMult не меняется");
        AssertNear(d.SpellPower, 1.0, "SpellPower не меняется");
    }

    private static void DerivedStats_AgilityGrowth()
    {
        var stats = StatBlock.Base();
        stats[StatType.Agility] = 10; // +5
        var d = DerivedStats.Compute(stats, new Modifiers());

        // 5.2 * (1 + 0.02 * 5) = 5.72
        AssertNear(d.MoveSpeed, 5.72, "MoveSpeed при Agility=10");
        // 1 + 0.02*(Dex-5) + 0.006*(Agi-5) = 1 + 0.02*0 + 0.006*5 = 1.03
        AssertNear(d.AttackSpeedMult, 1.03, "AttackSpeedMult при Agi=10, Dex=5");

        var stats2 = StatBlock.Base();
        stats2[StatType.Agility] = 10;
        stats2[StatType.Dexterity] = 10;
        var d2 = DerivedStats.Compute(stats2, new Modifiers());
        AssertNear(d2.AttackSpeedMult, 1.13, "AttackSpeedMult при Agi=10, Dex=10");
        AssertNear(d2.MoveSpeed, 5.72, "MoveSpeed при Agi=10, Dex=10");
    }

    private static void DerivedStats_OtherFormulasAndModifiers()
    {
        var stats = StatBlock.Base();
        stats[StatType.Intellect] = 8; // +5 → SpellPower 1.25
        stats[StatType.Wisdom] = 8;    // +5 → Focus 30+48=78, regen 6+2.4=8.4, resist 0.015*8=0.12
        stats[StatType.Endurance] = 8; // +3 → HP 100+80+10=190
        var d = DerivedStats.Compute(stats, new Modifiers());
        AssertNear(d.SpellPower, 1.25, "SpellPower при Int=8");
        AssertNear(d.MaxFocus, 78.0, "MaxFocus при Wis=8");
        AssertNear(d.FocusRegen, 8.4, "FocusRegen при Wis=8");
        AssertNear(d.MagicResist, 0.12, "MagicResist при Wis=8");
        AssertEqual(d.MaxHealth, 190, "MaxHealth при End=8");

        // Модификаторы: фокус, скорость, магическое сопротивление, кап сопротивления.
        var mods = new Modifiers
        {
            FocusMaxFlat = 20,
            FocusMaxMult = 1.3,
            MoveSpeedMult = 0.5,
            MagicResistFlat = 0.1,
            MagicResistMult = 2.0,
        };
        var s2 = StatBlock.Base();
        var d2 = DerivedStats.Compute(s2, mods);
        AssertNear(d2.MaxFocus, (30 + 6 * 3 + 20) * 1.3, "MaxFocus с модификаторами", 1e-6);
        AssertNear(d2.MoveSpeed, 5.2 * 0.5, "MoveSpeed с MoveSpeedMult");
        AssertNear(d2.MagicResist, 0.015 * 3 * 2.0 + 0.1, "MagicResist с модификаторами");

        var capped = new Modifiers { MagicResistFlat = 10.0 };
        var d3 = DerivedStats.Compute(StatBlock.Base(), capped);
        AssertNear(d3.MagicResist, 0.75, "MagicResist ограничен 0.75");

        // MoveSpeedMult и округления.
        var s3 = StatBlock.Base();
        s3[StatType.Agility] = 6; // +1 → 5.2*1.02*1.5 = 7.956
        var d4 = DerivedStats.Compute(s3, new Modifiers { MoveSpeedMult = 1.5 });
        AssertNear(d4.MoveSpeed, 7.956, "MoveSpeed округление до 3 знаков");
    }

    // ---------- 3. Progression / PlayerProgress ----------

    private static void Progression_Formulas()
    {
        AssertEqual(Progression.MaxLevel, 20, "MaxLevel");
        AssertEqual(Progression.XpToNext(1), 9, "XpToNext(1)");
        AssertEqual(Progression.XpToNext(2), 12, "XpToNext(2)");
        AssertEqual(Progression.XpToNext(19), 63, "XpToNext(19)");
        AssertEqual(Progression.TotalXpForLevel(1), 0, "TotalXpForLevel(1)");
        AssertEqual(Progression.TotalXpForLevel(2), 9, "TotalXpForLevel(2)");
        AssertEqual(Progression.TotalXpForLevel(20), 684, "TotalXpForLevel(20)");
        AssertEqual(Progression.PointsForLevel(1), 0, "PointsForLevel(1)");
        AssertEqual(Progression.PointsForLevel(20), 19, "PointsForLevel(20)");
        AssertEqual(Progression.PointsForLevel(0), 0, "PointsForLevel(0) clamp");
        AssertEqual(Progression.PointsForLevel(99), 19, "PointsForLevel(99) clamp");
    }

    private static void PlayerProgress_AddXpLevelUps()
    {
        var p = new PlayerProgress();
        AssertEqual(p.Level, 1, "стартовый уровень");
        AssertEqual(p.Xp, 0, "стартовый XP");
        AssertEqual(p.TotalPoints, 0, "стартовые очки");

        int gained = p.AddXp(8);
        AssertEqual(gained, 0, "AddXp(8) не даёт уровень");
        AssertEqual(p.Level, 1, "уровень после 8 XP");
        AssertEqual(p.Xp, 8, "XP=8");
        AssertEqual(p.XpIntoLevel, 8, "XpIntoLevel=8");
        AssertEqual(p.XpForNext, 9, "XpForNext=9");

        gained = p.AddXp(1);
        AssertEqual(gained, 1, "AddXp(1) → +1 уровень (9 XP)");
        AssertEqual(p.Level, 2, "уровень 2");
        AssertEqual(p.Xp, 9, "XP=9");
        AssertEqual(p.XpIntoLevel, 0, "XpIntoLevel=0");
        AssertEqual(p.XpForNext, 12, "XpForNext на 2 уровне");
        AssertEqual(p.TotalPoints, 1, "1 очко на 2 уровне");

        AssertEqual(p.AddXp(0), 0, "AddXp(0)");
        AssertEqual(p.AddXp(-50), 0, "AddXp(-50)");
        AssertEqual(p.Xp, 9, "отрицательный/нулевой XP не меняет Xp");

        // Прыжок через несколько уровней за раз: 3→... суммарно.
        var p2 = new PlayerProgress();
        int gainedAll = p2.AddXp(Progression.TotalXpForLevel(5));
        AssertEqual(gainedAll, 4, "AddXp до 5 уровня даёт 4 уровня");
        AssertEqual(p2.Level, 5, "уровень 5");
        AssertEqual(p2.XpIntoLevel, 0, "XpIntoLevel 0 на 5");
        AssertEqual(p2.TotalPoints, 4, "4 очка на 5 уровне");
    }

    private static void PlayerProgress_MaxLevel()
    {
        var p = new PlayerProgress();
        int gained = p.AddXp(684);
        AssertEqual(gained, 19, "684 XP с 1 уровня → 19 уровней");
        AssertEqual(p.Level, 20, "Level=20");
        AssertTrue(p.IsMaxLevel, "IsMaxLevel");
        AssertEqual(p.TotalPoints, 19, "TotalPoints=19");
        AssertEqual(p.XpForNext, 0, "XpForNext=0 на максимуме");
        AssertEqual(p.XpIntoLevel, 0, "XpIntoLevel=0 (684-684)");

        int after = p.AddXp(500);
        AssertEqual(after, 0, "AddXp сверх максимума не даёт уровней");
        AssertEqual(p.Level, 20, "Level остаётся 20");
        AssertEqual(p.Xp, 1184, "XP суммируется");
        AssertEqual(p.XpForNext, 0, "XpForNext=0");
    }

    private static void PlayerProgress_RestoreAndReset()
    {
        var p = new PlayerProgress();
        int xp10 = Progression.TotalXpForLevel(10) + 15;
        p.Restore(10, xp10);
        AssertEqual(p.Level, 10, "Restore level 10");
        AssertEqual(p.Xp, xp10, "Restore xp");
        AssertEqual(p.XpIntoLevel, 15, "XpIntoLevel после Restore");
        AssertEqual(p.TotalPoints, 9, "TotalPoints на 10 уровне");
        AssertFalse(p.IsMaxLevel, "10 уровень не максимальный");

        p.Restore(99, 99999);
        AssertEqual(p.Level, 20, "Restore(99) → clamp 20");
        AssertEqual(p.Xp, 684, "Restore xp clamp до TotalXpForLevel(20)");
        AssertTrue(p.IsMaxLevel, "IsMaxLevel после Restore(99)");

        p.Restore(0, -5);
        AssertEqual(p.Level, 1, "Restore(0) → clamp 1");
        AssertEqual(p.Xp, 0, "Restore xp clamp 0");

        p.Restore(5, 100);
        p.Reset();
        AssertEqual(p.Level, 1, "Reset level");
        AssertEqual(p.Xp, 0, "Reset xp");
        AssertEqual(p.TotalPoints, 0, "Reset points");
    }

    // ---------- 4. PassiveTreeDefinition ----------

    private static void PassiveTreeDefinition_CountsAndUniqueIds()
    {
        AssertEqual(PassiveTreeDefinition.All.Count, 91, "All.Count");
        AssertEqual(PassiveTreeDefinition.RayIds.Count, 72, "RayIds.Count");
        AssertEqual(PassiveTreeDefinition.IntersectionIds.Count, 18, "IntersectionIds.Count");
        AssertEqual(PassiveTreeDefinition.MaxPoints, 19, "MaxPoints");
        AssertEqual(PassiveTreeDefinition.RayNodes, 12, "RayNodes");
        AssertEqual(PassiveTreeDefinition.IntersectionNodes, 3, "IntersectionNodes");
        AssertEqual(PassiveTreeDefinition.IntersectionGatePoints, 4, "IntersectionGatePoints");

        var ids = PassiveTreeDefinition.All.Select(n => n.Id).ToList();
        AssertEqual(ids.Distinct().Count(), ids.Count, "все Id уникальны");
        AssertEqual(PassiveTreeDefinition.RayIds.Distinct().Count(), 72, "RayIds уникальны");
        AssertEqual(PassiveTreeDefinition.IntersectionIds.Distinct().Count(), 18, "IntersectionIds уникальны");

        var byKind = PassiveTreeDefinition.All.GroupBy(n => n.Kind).ToDictionary(g => g.Key, g => g.Count());
        AssertEqual(byKind[TreeNodeKind.Center], 1, "Center count");
        AssertEqual(byKind[TreeNodeKind.Small], 48, "Small count");
        AssertEqual(byKind[TreeNodeKind.Medium], 18, "Medium count");
        AssertEqual(byKind[TreeNodeKind.Final], 6, "Final count");
        AssertEqual(byKind[TreeNodeKind.IntersectionSmall], 12, "IntersectionSmall count");
        AssertEqual(byKind[TreeNodeKind.IntersectionMedium], 6, "IntersectionMedium count");

        AssertTrue(PassiveTreeDefinition.Exists(PassiveTreeDefinition.CenterId), "center существует");
        AssertFalse(PassiveTreeDefinition.Exists("nope"), "nope не существует");
        AssertFalse(PassiveTreeDefinition.Exists(null), "null не существует");
    }

    private static void PassiveTreeDefinition_RayComposition()
    {
        foreach (StatType stat in StatInfo.Order)
        {
            string S(string suffix) => BranchId(stat, suffix);
            var nodes = BranchNodes(stat);
            var ids = nodes.Select(n => n.Id).ToList();
            AssertEqual(nodes.Count, PassiveTreeDefinition.RayNodes, $"{stat}: 12 нод");

            // API BranchNodes отдаёт те же 12 нод в том же порядке определения.
            var apiIds = PassiveTreeDefinition.BranchNodes(stat).Select(n => n.Id).ToList();
            AssertEqual(string.Join(",", apiIds), string.Join(",", ids), $"{stat}: BranchNodes состав и порядок");

            int rayIndex = Array.IndexOf(StatInfo.Order, stat);
            for (int i = 0; i < nodes.Count; i++)
            {
                var node = nodes[i];
                AssertEqual(node.Position, i + 1, $"{node.Id} Position");
                AssertEqual(node.Branch, stat, $"{node.Id} Branch");
                AssertEqual(node.RayIndex, rayIndex, $"{node.Id} RayIndex");
                AssertEqual(node.IntersectionIndex, -1, $"{node.Id} IntersectionIndex");
                AssertEqual(node.SecondaryBranch, null, $"{node.Id} SecondaryBranch");
                AssertFalse(string.IsNullOrWhiteSpace(node.Name), $"{node.Id}: Name непустой");
                AssertFalse(string.IsNullOrWhiteSpace(node.Description), $"{node.Id}: Description непустой");
            }

            // Состав: 8 Small (включая вход s0), 3 Medium (mA/mB/mC), 1 Final.
            AssertEqual(nodes.Count(n => n.Kind == TreeNodeKind.Small), 8, $"{stat}: 8 Small");
            AssertEqual(nodes.Count(n => n.Kind == TreeNodeKind.Medium), 3, $"{stat}: 3 Medium");
            AssertEqual(nodes.Count(n => n.Kind == TreeNodeKind.Final), 1, $"{stat}: 1 Final");
            AssertEqual(nodes.Count(), 12, $"{stat}: всего 12");
            AssertEqual(nodes[0].Id, S("s0"), $"{stat}: первая нода s0");
            AssertEqual(nodes[0].Kind, TreeNodeKind.Small, $"{stat}: s0 — Small");
            AssertEqual(nodes[4].Kind, TreeNodeKind.Medium, $"{stat}: mA — Medium");
            AssertEqual(nodes[4].Id, S("mA"), $"{stat}: mA id");
            AssertEqual(nodes[7].Kind, TreeNodeKind.Medium, $"{stat}: mB — Medium");
            AssertEqual(nodes[7].Id, S("mB"), $"{stat}: mB id");
            AssertEqual(nodes[10].Kind, TreeNodeKind.Medium, $"{stat}: mC — Medium");
            AssertEqual(nodes[10].Id, S("mC"), $"{stat}: mC id");
            AssertEqual(nodes[11].Kind, TreeNodeKind.Final, $"{stat}: final — Final");
            AssertEqual(nodes[11].Id, S("final"), $"{stat}: final id");

            // Точные Id ответвлений.
            for (int k = 1; k <= 3; k++)
                AssertEqual(nodes[k].Id, S($"sA{k}"), $"{stat}: sA{k} id");
            AssertEqual(nodes[5].Id, S("sB1"), $"{stat}: sB1 id");
            AssertEqual(nodes[6].Id, S("sB2"), $"{stat}: sB2 id");
            AssertEqual(nodes[8].Id, S("sC1"), $"{stat}: sC1 id");
            AssertEqual(nodes[9].Id, S("sC2"), $"{stat}: sC2 id");

            // Все ноды ветки присутствуют в RayIds.
            foreach (string id in ids)
                AssertContains(PassiveTreeDefinition.RayIds, id, $"{stat}: RayIds содержит {id}");

            // Структура PrereqAll:
            // s0 -> center; A: s0 -> sA1 -> sA2 -> sA3 -> mA; B: s0 -> sB1 -> sB2 -> mB; C: s0 -> sC1 -> sC2 -> mC;
            // final требует ВСЕ три средние ноды ветки.
            void CheckPrereq(string suffix, params string[] expectedSuffixes)
            {
                var node = PassiveTreeDefinition.Get(S(suffix));
                AssertEqual(node.PrereqAll.Length, expectedSuffixes.Length, $"{node.Id}: PrereqAll.Length");
                for (int i = 0; i < expectedSuffixes.Length; i++)
                {
                    string expected = expectedSuffixes[i] == PassiveTreeDefinition.CenterId
                        ? PassiveTreeDefinition.CenterId
                        : S(expectedSuffixes[i]);
                    AssertEqual(node.PrereqAll[i], expected, $"{node.Id}: PrereqAll[{i}]");
                }
                AssertEqual(node.PrimaryPrereq, node.PrereqAll.Length > 0 ? node.PrereqAll[0] : null, $"{node.Id}: PrimaryPrereq");
            }

            CheckPrereq("s0", PassiveTreeDefinition.CenterId);
            CheckPrereq("sA1", "s0");
            CheckPrereq("sA2", "sA1");
            CheckPrereq("sA3", "sA2");
            CheckPrereq("mA", "sA3");
            CheckPrereq("sB1", "s0");
            CheckPrereq("sB2", "sB1");
            CheckPrereq("mB", "sB2");
            CheckPrereq("sC1", "s0");
            CheckPrereq("sC2", "sC1");
            CheckPrereq("mC", "sC2");
            CheckPrereq("final", "mA", "mB", "mC");

            var final = PassiveTreeDefinition.Get(S("final"));
            AssertEqual(final.PrereqAll.Length, 3, $"{stat}: final.PrereqAll.Length == 3");
            var mediums = nodes.Where(n => n.Kind == TreeNodeKind.Medium).Select(n => n.Id).ToHashSet();
            AssertTrue(final.PrereqAll.All(mediums.Contains), $"{stat}: final требует все средние ноды ветки");
            AssertEqual(final.PrereqAll.Distinct().Count(), 3, $"{stat}: final.PrereqAll без дублей");

            // Якорь гейта пересечения — sA3.
            AssertEqual(PassiveTreeDefinition.GateAnchorId(rayIndex), S("sA3"), $"{stat}: GateAnchorId");
        }
    }

    private static void PassiveTreeDefinition_BranchGeometry()
    {
        var signatures = new List<(StatType stat, List<(float x, float y)> key)>();
        foreach (StatType stat in StatInfo.Order)
        {
            var nodes = BranchNodes(stat);
            AssertEqual(nodes.Count, 12, $"{stat}: 12 нод");
            foreach (var node in nodes)
            {
                AssertTrue(float.IsFinite(node.X) && float.IsFinite(node.Y), $"{node.Id}: координаты конечны");
                AssertTrue(MathF.Abs(node.X) <= 1.2f && MathF.Abs(node.Y) <= 1.2f,
                    $"{node.Id}: координаты в разумных пределах (X={node.X}, Y={node.Y})");
            }

            // 3 средние ноды + финал образуют невырожденную конфигурацию.
            var keyNodes = nodes.Where(n => n.Kind == TreeNodeKind.Medium || n.Kind == TreeNodeKind.Final).ToList();
            AssertEqual(keyNodes.Count, 4, $"{stat}: 3 Medium + Final");
            var keyPoints = keyNodes.Select(n => (n.X, n.Y)).ToList();
            AssertTrue(IsNonDegenerate(keyPoints), $"{stat}: средние ноды и финал невырождены (не все на одной прямой)");

            // Финал и средние ноды не совпадают по координатам друг с другом.
            for (int i = 0; i < keyPoints.Count; i++)
                for (int j = i + 1; j < keyPoints.Count; j++)
                    AssertTrue(MathF.Abs(keyPoints[i].X - keyPoints[j].X) > 1e-4f
                            || MathF.Abs(keyPoints[i].Y - keyPoints[j].Y) > 1e-4f,
                        $"{stat}: ключевые ноды {keyNodes[i].Id} и {keyNodes[j].Id} не совпадают координатами");

            signatures.Add((stat, keyPoints));
        }

        // У разных статов формы различаются: координаты средних нод/финалов не совпадают,
        // и наборы координат не идентичны.
        for (int i = 0; i < signatures.Count; i++)
        {
            for (int j = i + 1; j < signatures.Count; j++)
            {
                var (statA, ptsA) = signatures[i];
                var (statB, ptsB) = signatures[j];
                foreach (var pa in ptsA)
                    foreach (var pb in ptsB)
                        AssertTrue(MathF.Abs(pa.x - pb.x) > 1e-3f || MathF.Abs(pa.y - pb.y) > 1e-3f,
                            $"{statA} и {statB}: координаты средних/финалов не совпадают");
                bool sameShape = true;
                for (int k = 0; k < 4 && sameShape; k++)
                {
                    if (MathF.Abs(ptsA[k].x - ptsB[k].x) > 1e-4f || MathF.Abs(ptsA[k].y - ptsB[k].y) > 1e-4f)
                        sameShape = false;
                }
                AssertFalse(sameShape, $"{statA} и {statB}: формы веток различаются");
            }
        }

        // Не все ветки коллинеарны (более того, каждая содержит невырожденный набор точек).
        int nonCollinearBranches = 0;
        foreach (StatType stat in StatInfo.Order)
        {
            var allPoints = BranchNodes(stat).Select(n => (n.X, n.Y)).ToList();
            if (IsNonDegenerate(allPoints)) nonCollinearBranches++;
        }
        AssertTrue(nonCollinearBranches >= 1, "не все ветки коллинеарны");
        AssertEqual(nonCollinearBranches, 6, "все 6 веток имеют невырожденную геометрию");

        // Координаты всех нод конечны, включая пересечения.
        foreach (var node in PassiveTreeDefinition.All)
            AssertTrue(float.IsFinite(node.X) && float.IsFinite(node.Y), $"{node.Id}: координаты конечны");
    }

    private static void PassiveTreeDefinition_IntersectionComposition()
    {
        for (int i = 0; i < 6; i++)
        {
            var nodes = Enumerable.Range(1, PassiveTreeDefinition.IntersectionNodes)
                .Select(pos => PassiveTreeDefinition.Get($"inter_{i}_{pos}"))
                .ToList();
            AssertEqual(nodes.Count, 3, $"inter_{i}: 3 ноды");
            AssertEqual(nodes.Count(n => n.Kind == TreeNodeKind.IntersectionSmall), 2, $"inter_{i}: 2 IntersectionSmall");
            AssertEqual(nodes.Count(n => n.Kind == TreeNodeKind.IntersectionMedium), 1, $"inter_{i}: 1 IntersectionMedium");
            AssertEqual(nodes[0].Kind, TreeNodeKind.IntersectionSmall, $"inter_{i}_1 kind");
            AssertEqual(nodes[1].Kind, TreeNodeKind.IntersectionSmall, $"inter_{i}_2 kind");
            AssertEqual(nodes[2].Kind, TreeNodeKind.IntersectionMedium, $"inter_{i}_3 kind");
            for (int p = 0; p < 3; p++)
            {
                AssertEqual(nodes[p].Id, $"inter_{i}_{p + 1}", $"inter_{i}_{p + 1} id");
                AssertEqual(nodes[p].Position, p + 1, $"inter_{i}_{p + 1} position");
                AssertContains(PassiveTreeDefinition.IntersectionIds, nodes[p].Id, $"IntersectionIds содержит {nodes[p].Id}");
                AssertEqual(nodes[p].IntersectionIndex, i, $"{nodes[p].Id} IntersectionIndex");
                AssertEqual(nodes[p].RayIndex, -1, $"{nodes[p].Id} RayIndex");
                AssertEqual(nodes[p].Branch, StatInfo.Order[i], $"{nodes[p].Id} Branch");
                AssertEqual(nodes[p].SecondaryBranch, StatInfo.Order[(i + 1) % 6], $"{nodes[p].Id} SecondaryBranch");
            }

            // Цепочка 1 -> 2 -> 3; вход не имеет предпосылки-ноды (гейт проверяется отдельно).
            AssertEqual(nodes[0].PrereqAll.Length, 0, $"inter_{i}_1 prereq пуст");
            AssertEqual(nodes[1].PrereqAll.Length, 1, $"inter_{i}_2 prereq length");
            AssertEqual(nodes[1].PrereqAll[0], $"inter_{i}_1", $"inter_{i}_2 prereq");
            AssertEqual(nodes[2].PrereqAll.Length, 1, $"inter_{i}_3 prereq length");
            AssertEqual(nodes[2].PrereqAll[0], $"inter_{i}_2", $"inter_{i}_3 prereq");

            AssertEqual(nodes[0].EffectId, null, $"inter_{i}_1 EffectId null");
            AssertEqual(nodes[1].EffectId, null, $"inter_{i}_2 EffectId null");
            AssertEqual(nodes[2].EffectId, $"inter_{i}", $"inter_{i}_3 EffectId");
            AssertEqual(nodes[0].AbilityId, null, $"inter_{i}_1 AbilityId null");
            AssertEqual(nodes[1].AbilityId, null, $"inter_{i}_2 AbilityId null");
            AssertEqual(nodes[2].AbilityId, null, $"inter_{i}_3 AbilityId null");
            AssertFalse(string.IsNullOrWhiteSpace(nodes[2].Name), $"inter_{i}_3 Name");
            AssertFalse(string.IsNullOrWhiteSpace(nodes[2].Description), $"inter_{i}_3 Description");

            AssertEqual(PassiveTreeDefinition.IntersectionIds.Count(id => id.StartsWith($"inter_{i}_")), 3, $"IntersectionIds[{i}]");
        }

        AssertEqual(PassiveTreeDefinition.IntersectionIds.Count, 18, "всего 18 нод пересечений");
    }

    private static void PassiveTreeDefinition_FinalAbilities()
    {
        var finals = PassiveTreeDefinition.All.Where(n => n.Kind == TreeNodeKind.Final).ToList();
        AssertEqual(finals.Count, 6, "6 финалов");

        var abilityIds = new List<string>();
        foreach (var final in finals)
        {
            AssertFalse(string.IsNullOrWhiteSpace(final.AbilityId), $"{final.Id}: непустой AbilityId");
            abilityIds.Add(final.AbilityId);
            AssertTrue(AbilityDefs.All.Any(a => a.Id == final.AbilityId), $"{final.Id}: способность {final.AbilityId} есть в AbilityDefs.All");
            AssertNotNull(final.EffectId, $"{final.Id}: EffectId не null");
            AssertFalse(string.IsNullOrWhiteSpace(final.EffectId), $"{final.Id}: EffectId непустой");
            AssertEqual(final.PrereqAll.Length, 3, $"{final.Id}: final требует 3 средние ноды");
            var mediumIds = BranchNodes(final.Branch).Where(n => n.Kind == TreeNodeKind.Medium).Select(n => n.Id).ToList();
            AssertEqual(mediumIds.Count, 3, $"{final.Id}: у ветки 3 Medium");
            AssertTrue(final.PrereqAll.All(mediumIds.Contains), $"{final.Id}: PrereqAll — все Medium своей ветки");
            AssertTrue(mediumIds.All(final.PrereqAll.Contains), $"{final.Id}: все Medium своей ветки в PrereqAll");
            AssertFalse(AbilityDefs.Get(final.AbilityId) == null, $"{final.Id}: AbilityDefs.Get");
        }

        AssertEqual(abilityIds.Distinct().Count(), 6, "все 6 AbilityId уникальны");
        var expected = new HashSet<string> { "devour", "shockwave", "feral_leap", "flurry", "fire_rune", "spirit_guardian" };
        AssertEqual(new HashSet<string>(abilityIds).SetEquals(expected), true, "набор финальных способностей");

        // Каждый финал имеет уникальный EffectId.
        AssertEqual(finals.Select(f => f.EffectId).Distinct().Count(), 6, "EffectId финалов уникальны");
    }

    private static void PassiveTreeDefinition_CenterAndPrereqs()
    {
        var center = PassiveTreeDefinition.Get(PassiveTreeDefinition.CenterId);
        AssertEqual(center.Id, "center", "center id");
        AssertEqual(center.Kind, TreeNodeKind.Center, "center kind");
        AssertEqual(center.PrereqAll.Length, 0, "center prereq пуст");
        AssertEqual(center.Position, 0, "center position");
        AssertEqual(center.Cost, 1, "Cost = 1 (центр не тратит очки по правилам)");
        AssertNear(center.X, 0f, "center X = 0");
        AssertNear(center.Y, 0f, "center Y = 0");
        AssertEqual(center.RayIndex, -1, "center RayIndex = -1");
        AssertEqual(center.IntersectionIndex, -1, "center IntersectionIndex = -1");

        foreach (StatType stat in StatInfo.Order)
        {
            var first = PassiveTreeDefinition.Get(BranchId(stat, "s0"));
            AssertEqual(first.PrereqAll.Length, 1, $"{first.Id}: одна предпосылка");
            AssertEqual(first.PrereqAll[0], PassiveTreeDefinition.CenterId, $"{first.Id}: prereq == center");
            AssertEqual(first.PrimaryPrereq, PassiveTreeDefinition.CenterId, $"{first.Id}: PrimaryPrereq == center");

            var second = PassiveTreeDefinition.Get(BranchId(stat, "sA1"));
            AssertEqual(second.PrereqAll.Length, 1, $"{second.Id}: одна предпосылка");
            AssertEqual(second.PrereqAll[0], BranchId(stat, "s0"), $"{second.Id}: prereq == s0");

            var final = PassiveTreeDefinition.Get(BranchId(stat, "final"));
            AssertEqual(final.PrereqAll.Length, 3, $"{final.Id}: три предпосылки");
            AssertEqual(string.Join(",", final.PrereqAll),
                string.Join(",", BranchId(stat, "mA"), BranchId(stat, "mB"), BranchId(stat, "mC")),
                $"{final.Id}: prereq == [mA, mB, mC]");
        }

        for (int i = 0; i < 6; i++)
        {
            AssertEqual(PassiveTreeDefinition.Get($"inter_{i}_1").PrereqAll.Length, 0, $"inter_{i}_1 без предпосылки-ноды");
            AssertEqual(PassiveTreeDefinition.Get($"inter_{i}_2").PrereqAll[0], $"inter_{i}_1", $"inter_{i}_2 -> inter_{i}_1");
            AssertEqual(PassiveTreeDefinition.Get($"inter_{i}_3").PrereqAll[0], $"inter_{i}_2", $"inter_{i}_3 -> inter_{i}_2");
        }
    }

    // ---------- 5. PassiveTreeState / PassiveTreeRules ----------

    private static void PassiveTreeState_NoPointsBlocksEverything()
    {
        var state = new PassiveTreeState();
        AssertEqual(state.TotalPoints, 0, "TotalPoints по умолчанию 0");
        AssertEqual(state.Spent, 0, "Spent 0");
        AssertEqual(state.Available, 0, "Available 0");
        AssertTrue(state.IsAllocated(PassiveTreeDefinition.CenterId), "центр считается открытым");

        foreach (var def in PassiveTreeDefinition.All)
        {
            AssertFalse(state.CanAllocate(def.Id), $"{def.Id}: без очков недоступна");
            AssertFalse(state.Allocate(def.Id), $"{def.Id}: Allocate false");
            AssertNotNull(state.GetBlockReason(def.Id), $"{def.Id}: есть причина блокировки");
        }
        AssertEqual(state.Spent, 0, "ничего не вложено");
        AssertEqual(state.RayPoints(0), 0, "RayPoints(0) = 0");
        AssertFalse(state.GateSatisfied(0), "GateSatisfied(0) false");
        AssertFalse(state.GateSatisfied(5), "GateSatisfied(5) false");

        state.SetTotalPoints(-5);
        AssertEqual(state.TotalPoints, 0, "SetTotalPoints(-5) → 0");
        AssertEqual(state.Available, 0, "Available 0 после отрицательного total");
    }

    private static void PassiveTreeState_PrereqCenterAndUnknownBlocked()
    {
        var state = StateWithPoints(19);

        AssertFalse(state.CanAllocate("strength_sA1"), "strength_sA1 до s0 недоступна");
        AssertNotNull(state.GetBlockReason("strength_sA1"), "strength_sA1 block reason");
        AssertFalse(state.Allocate("strength_sA1"), "Allocate(strength_sA1) false");
        AssertEqual(state.Spent, 0, "Spent 0 после неудачной попытки");

        AssertFalse(state.CanAllocate("strength_final"), "финал до средних недоступен");
        AssertNotNull(state.GetBlockReason("strength_final"), "финал block reason до средних");

        AssertFalse(state.CanAllocate(PassiveTreeDefinition.CenterId), "центр нельзя взять");
        AssertNotNull(state.GetBlockReason(PassiveTreeDefinition.CenterId), "center block reason");
        AssertFalse(state.Allocate(PassiveTreeDefinition.CenterId), "Allocate(center) false");

        AssertFalse(state.CanAllocate("unknown_node"), "неизвестная нода");
        AssertNotNull(state.GetBlockReason("unknown_node"), "unknown block reason");
        AssertFalse(state.Allocate("unknown_node"), "Allocate(unknown) false");

        AssertFalse(state.CanAllocate("inter_1_1"), "inter_1_1 без гейта недоступна");
        string gateReason = state.GetBlockReason("inter_1_1");
        AssertNotNull(gateReason, "inter_1_1 gate reason");
        AssertTrue(gateReason.Contains("4"), $"inter_1_1 reason упоминает порог 4: {gateReason}");

        MustAllocate(state, "strength_s0");
        AssertEqual(state.Spent, 1, "Spent 1");
        AssertEqual(state.Available, 18, "Available 18");
        AssertFalse(state.CanAllocate("strength_s0"), "нельзя взять повторно");
        AssertTrue(state.GetBlockReason("strength_s0").Contains("Уже"), "причина — уже взято");
        AssertFalse(state.Allocate("strength_s0"), "повторный Allocate false");
        MustAllocate(state, "strength_sA1");
        AssertEqual(state.Spent, 2, "Spent 2");
        MustAllocate(state, "strength_sA2");
        AssertEqual(state.Spent, 3, "Spent 3");
    }

    private static void PassiveTreeState_FinalRequiresAllThreeMediums()
    {
        var state = StateWithPoints(19);
        // 10 очков: s0, sA1..sA3, mA, sB1, sB2, mB, sC1, sC2 — не хватает только mC.
        AllocateNodes(state, StatType.Strength, "s0", "sA1", "sA2", "sA3", "mA", "sB1", "sB2", "mB", "sC1", "sC2");
        AssertEqual(state.Spent, 10, "Spent 10 без mC");
        AssertEqual(state.Available, 9, "Available 9 — очко есть, но финал ещё закрыт");
        AssertTrue(state.IsAllocated("strength_mA"), "mA взята");
        AssertTrue(state.IsAllocated("strength_mB"), "mB взята");
        AssertFalse(state.IsAllocated("strength_mC"), "mC ещё не взята");

        AssertFalse(state.CanAllocate("strength_final"), "финал недоступен без mC");
        string reason = state.GetBlockReason("strength_final");
        AssertNotNull(reason, "причина блокировки финала не null");
        AssertTrue(reason.Contains("средние"), $"причина упоминает средние ноды: {reason}");
        AssertFalse(state.Allocate("strength_final"), "Allocate(final) без mC false");
        AssertEqual(state.Spent, 10, "Spent не изменился");

        MustAllocate(state, "strength_mC");
        AssertEqual(state.Spent, 11, "Spent 11 после mC");
        AssertNull(state.GetBlockReason("strength_final"), "после всех трёх средних финал доступен");
        AssertTrue(state.CanAllocate("strength_final"), "CanAllocate(final) true");
        MustAllocate(state, "strength_final");
        AssertEqual(state.Spent, 12, "Spent 12 после финала");
        AssertEqual(state.Available, 7, "Available 7");

        var build = PassiveTreeRules.Build(state);
        AssertContains(build.Abilities, "shockwave", "Abilities содержит shockwave");
        AssertEqual(build.Abilities.Count, 1, "одна способность");
        AssertContains(build.Effects, "final_str", "Effects содержит final_str");
        AssertContains(build.Effects, "str_heavy_paw", "Effects str_heavy_paw");
        AssertContains(build.Effects, "str_crusher", "Effects str_crusher");
        AssertContains(build.Effects, "str_rage", "Effects str_rage");
    }

    private static void PassiveTreeState_FullStrengthRayBuild()
    {
        var state = StateWithPoints(19);
        AllocateBranch(state, StatType.Strength);

        AssertEqual(state.Spent, 12, "Spent 12");
        AssertEqual(state.Available, 7, "Available 7");
        AssertEqual(state.RayPoints(1), 12, "RayPoints(1) = 12");
        AssertEqual(state.RayPoints(2), 0, "RayPoints(2) = 0");
        AssertEqual(state.RayPoints(0), 0, "RayPoints(0) = 0");
        AssertFalse(state.GateSatisfied(0), "GateSatisfied(0) false");
        AssertFalse(state.GateSatisfied(1), "GateSatisfied(1) false");

        var build = PassiveTreeRules.Build(state);
        AssertContains(build.Abilities, "shockwave", "Abilities содержит shockwave");
        AssertEqual(build.Abilities.Count, 1, "одна финальная способность");
        AssertContains(build.Effects, "final_str", "Effects содержит final_str");
        AssertContains(build.Effects, "str_heavy_paw", "Effects содержит str_heavy_paw");
        AssertContains(build.Effects, "str_crusher", "Effects содержит str_crusher");
        AssertContains(build.Effects, "str_rage", "Effects содержит str_rage");
        AssertEqual(build.Effects.Count, 4, "4 эффекта ветки Силы");

        AssertEqual(build.Stats.Strength, 13, "Stats.Strength = 5+8");
        AssertEqual(build.Stats.Agility, 5, "Stats.Agility = 5");
        AssertEqual(build.Stats.Endurance, 5, "Stats.Endurance = 5");
        AssertEqual(build.Stats.Dexterity, 5, "Stats.Dexterity = 5");
        AssertEqual(build.Stats.Intellect, 3, "Stats.Intellect = 3");
        AssertEqual(build.Stats.Wisdom, 3, "Stats.Wisdom = 3");

        AssertNear(build.Mods.StaggerPowerMult, 1.3, "StaggerPowerMult");
        AssertNear(build.Mods.GuardBreakBonus, 0.3, "GuardBreakBonus");
        AssertNear(build.Mods.LowHpDamageBonus, 0.25, "LowHpDamageBonus");
        AssertNear(build.Mods.DamageTakenMult, 1.0, "DamageTakenMult без изменений");
        AssertNear(build.Mods.MoveSpeedMult, 1.0, "MoveSpeedMult без изменений");

        AssertEqual(build.Derived.MaxHealth, 100 + 10 * 5 + 2 * 13, "Derived.MaxHealth = 176");
        AssertNear(build.Derived.MeleeDamage, 22 * (1 + 0.03 * 8), "Derived.MeleeDamage = 27.28");
        AssertNear(build.Derived.MaxFocus, 48.0, "Derived.MaxFocus");
        AssertNear(build.Derived.MagicResist, 0.045, "Derived.MagicResist");
        AssertTrue(ReferenceEquals(build.Derived.Stats, build.Stats), "Derived.Stats — тот же блок");
    }

    private static void PassiveTreeState_IntersectionGate()
    {
        var state = StateWithPoints(19);
        AllocateLaneA4(state, StatType.Strength);
        AllocateNodes(state, StatType.Agility, "s0", "sA1", "sA2");

        AssertEqual(state.RayPoints(1), 4, "RayPoints(1)=4");
        AssertEqual(state.RayPoints(2), 3, "RayPoints(2)=3");
        AssertEqual(state.Spent, 7, "Spent 7");
        AssertFalse(state.GateSatisfied(1), "при 3 в Ловкости гейт не пройден");
        AssertTrue(state.GateSatisfied(0) == false, "гейт inter_0 (Endurance+Strength) не пройден — нет Endurance");
        AssertNotNull(state.GetBlockReason("inter_1_1"), "inter_1_1 заблокирована");
        AssertFalse(state.CanAllocate("inter_1_1"), "CanAllocate(inter_1_1) false");
        AssertFalse(state.Allocate("inter_1_1"), "Allocate(inter_1_1) false");
        string reason = state.GetBlockReason("inter_1_1");
        AssertTrue(reason.Contains("Сила") && reason.Contains("Ловкость"), $"причина называет обе ветки: {reason}");

        MustAllocate(state, BranchId(StatType.Agility, "sA3"));
        AssertEqual(state.Spent, 8, "Spent 8");
        AssertTrue(state.GateSatisfied(1), "после 4-й ноды в Ловкости гейт пройден");
        AssertNull(state.GetBlockReason("inter_1_1"), "inter_1_1 доступна");
        AssertTrue(state.CanAllocate("inter_1_1"), "CanAllocate(inter_1_1) true");

        // При этом гейт inter_0 (Endurance+Strength) всё ещё не выполнен.
        AssertFalse(state.GateSatisfied(0), "GateSatisfied(0) false");
    }

    private static void PassiveTreeState_IntersectionSmallBonus()
    {
        var state = StateWithPoints(19);
        AllocateLaneA4(state, StatType.Strength); // 4 малые ноды
        AllocateLaneA4(state, StatType.Agility);  // 4 малые ноды
        MustAllocate(state, "inter_1_1");         // первая малая нода пересечения
        AssertEqual(state.Spent, 9, "Spent 9");

        var build = PassiveTreeRules.Build(state);
        // Strength: 5 + 4 (малые Силы) + 1 (малая пересечения) = 10.
        AssertEqual(build.Stats.Strength, 10, "Stats.Strength = 5+4+1");
        // Agility: 5 + 4 (малые Ловкости) + 1 (малая пересечения) = 10.
        AssertEqual(build.Stats.Agility, 10, "Stats.Agility = 5+4+1");
        AssertEqual(build.Stats.Endurance, 5, "Endurance не меняется");
        AssertEqual(build.Stats.Dexterity, 5, "Dexterity не меняется");
        AssertEqual(build.Effects.Count, 0, "малые ноды не дают эффектов");
        AssertEqual(build.Abilities.Count, 0, "способностей нет");
    }

    private static void PassiveTreeState_IntersectionAllocateAndEffects()
    {
        // 4 малые ноды Силы + 4 малые ноды Ловкости + 3 ноды inter_1.
        var state = StateWithPoints(19);
        AllocateLaneA4(state, StatType.Strength);
        AllocateLaneA4(state, StatType.Agility);
        AssertTrue(state.GateSatisfied(1), "гейт inter_1 пройден");
        AllocateIntersection(state, 1);

        AssertEqual(state.Spent, 11, "Spent = 4+4+3");
        AssertEqual(state.Available, 8, "Available = 19-11");
        AssertEqual(state.RayPoints(1), 4, "RayPoints(1)=4");
        AssertEqual(state.RayPoints(2), 4, "RayPoints(2)=4");

        var build = PassiveTreeRules.Build(state);
        AssertContains(build.Effects, "inter_1", "Effects содержит inter_1");
        AssertEqual(build.Effects.Count, 1, "только эффект пересечения (малые ноды эффектов не дают)");
        AssertEqual(build.Stats.Strength, 11, "Stats.Strength = 5+4+2");
        AssertEqual(build.Stats.Agility, 11, "Stats.Agility = 5+4+2");
        AssertEqual(build.Stats.Endurance, 5, "Endurance не меняется");
        AssertNear(build.Mods.PostDodgeDamageBonus, 0.3, "PostDodgeDamageBonus от inter_1");
        AssertFalse(build.Abilities.Contains("shockwave"), "финал Силы не взят");
        AssertNear(build.Derived.MeleeDamage, 22 * (1 + 0.03 * 6), "Derived.MeleeDamage при Strength=11");
    }

    private static void PassiveTreeState_IntersectionFullScore()
    {
        // Полная ветка Силы (12) + 4 малые ноды Ловкости + 3 пересечения = 19 очков.
        var state = StateWithPoints(19);
        AllocateBranch(state, StatType.Strength);
        AllocateLaneA4(state, StatType.Agility);
        AssertTrue(state.GateSatisfied(1), "гейт inter_1 пройден");
        AllocateIntersection(state, 1);

        AssertEqual(state.Spent, 19, "Spent = 12+4+3 = 19");
        AssertEqual(state.Available, 0, "Available = 0");
        AssertFalse(state.CanAllocate("agility_sB1"), "нет очков — agility_sB1 недоступна");
        AssertEqual(state.GetBlockReason("agility_sB1"), "Нет свободных очков", "причина — нет очков");
        AssertFalse(state.Allocate("endurance_s0"), "Allocate при Available=0 false");
        AssertFalse(state.CanAllocate("inter_2_1"), "inter_2_1 при Available=0 недоступна");

        var build = PassiveTreeRules.Build(state);
        AssertContains(build.Effects, "inter_1", "Effects содержит inter_1");
        AssertContains(build.Effects, "final_str", "Effects содержит final_str");
        AssertContains(build.Effects, "str_heavy_paw", "Effects содержит str_heavy_paw");
        AssertContains(build.Effects, "str_crusher", "Effects содержит str_crusher");
        AssertContains(build.Effects, "str_rage", "Effects содержит str_rage");
        AssertEqual(build.Effects.Count, 5, "4 эффекта ветки Силы + эффект пересечения");
        AssertContains(build.Abilities, "shockwave", "Abilities содержит shockwave");
        AssertEqual(build.Abilities.Count, 1, "одна способность");

        // Strength = 5 + 8 малых ветки + 2 малых пересечения = 15.
        AssertEqual(build.Stats.Strength, 15, "Stats.Strength = 5+8+2");
        // Agility = 5 + 4 малые ноды (s0, sA1..sA3) + 2 малых пересечения = 11.
        AssertEqual(build.Stats.Agility, 11, "Stats.Agility = 5+4+2");
        AssertEqual(build.Stats.Endurance, 5, "Stats.Endurance = 5");
        AssertEqual(build.Stats.Dexterity, 5, "Stats.Dexterity = 5");
        AssertEqual(build.Stats.Intellect, 3, "Stats.Intellect = 3");
        AssertEqual(build.Stats.Wisdom, 3, "Stats.Wisdom = 3");

        AssertNear(build.Mods.PostDodgeDamageBonus, 0.3, "PostDodgeDamageBonus от inter_1");
        AssertNear(build.Mods.StaggerPowerMult, 1.3, "StaggerPowerMult");
        AssertNear(build.Mods.GuardBreakBonus, 0.3, "GuardBreakBonus");
        AssertNear(build.Mods.LowHpDamageBonus, 0.25, "LowHpDamageBonus");
        AssertNear(build.Mods.MoveSpeedMult, 1.0, "MoveSpeedMult (средняя Ловкости не взята)");
        AssertNear(build.Derived.MeleeDamage, 22 * (1 + 0.03 * 10), "Derived.MeleeDamage при Strength=15");
        AssertNear(build.Derived.MaxHealth, 100 + 10 * 5 + 2 * 15, "Derived.MaxHealth при Strength=15");
        AssertNear(build.Derived.MoveSpeed, Math.Round(5.2 * (1 + 0.02 * 6) * 1.0, 3), "Derived.MoveSpeed при Agility=11");
        AssertNear(build.Derived.AttackSpeedMult, 1 + 0.006 * 6, "Derived.AttackSpeedMult при Agility=11");
    }

    private static void PassiveTreeState_DeallocateRules()
    {
        var state = StateWithPoints(19);
        AllocateBranch(state, StatType.Strength);
        AssertEqual(state.Spent, 12, "Spent 12");

        // Нельзя убрать среднюю ноду, пока взят финал.
        AssertFalse(state.CanDeallocate("strength_mA"), "mA нельзя убрать, пока взят финал");
        AssertFalse(state.CanDeallocate("strength_mB"), "mB нельзя убрать, пока взят финал");
        AssertFalse(state.CanDeallocate("strength_mC"), "mC нельзя убрать, пока взят финал");
        // Нельзя убрать s0, пока есть зависимые.
        AssertFalse(state.CanDeallocate("strength_s0"), "s0 нельзя убрать, пока есть зависимые");
        AssertFalse(state.CanDeallocate("strength_sA1"), "sA1 держит sA2");
        AssertFalse(state.CanDeallocate("strength_sA3"), "sA3 держит mA и final");
        AssertFalse(state.CanDeallocate("strength_sB2"), "sB2 держит mB и final");
        AssertFalse(state.CanDeallocate("strength_sC2"), "sC2 держит mC и final");
        // Финал — лист.
        AssertTrue(state.CanDeallocate("strength_final"), "финал — лист, можно убрать");
        AssertFalse(state.CanDeallocate(PassiveTreeDefinition.CenterId), "центр нельзя убрать");
        AssertFalse(state.CanDeallocate("unknown"), "неизвестная нельзя убрать");
        AssertFalse(state.CanDeallocate("endurance_s0"), "не взятая нода нельзя убрать");

        AssertFalse(state.Deallocate("strength_mA"), "Deallocate(mA) при финале false");
        AssertEqual(state.Spent, 12, "Spent не изменился");

        int availableBefore = state.Available;
        AssertTrue(state.Deallocate("strength_final"), "Deallocate(final) true");
        AssertEqual(state.Spent, 11, "Spent 11 после удаления финала");
        AssertEqual(state.Available, availableBefore + 1, "Available + 1");
        AssertFalse(state.IsAllocated("strength_final"), "финал больше не взят");
        AssertTrue(state.CanDeallocate("strength_mA"), "mA — лист после удаления финала");
        AssertTrue(state.CanDeallocate("strength_mB"), "mB — лист после удаления финала");
        AssertTrue(state.CanDeallocate("strength_mC"), "mC — лист после удаления финала");
        AssertFalse(state.CanDeallocate("strength_sA3"), "sA3 всё ещё держит mA");
        AssertFalse(state.CanDeallocate("strength_s0"), "s0 всё ещё держит зависимые");

        // Финал можно снова взять, пока живы все средние.
        MustAllocate(state, "strength_final");
        AssertEqual(state.Spent, 12, "Spent 12 после повторного взятия финала");

        // Лист strength_sB2 без mB: цепочка s0 -> sB1 -> sB2.
        var s2 = StateWithPoints(19);
        AllocateNodes(s2, StatType.Strength, "s0", "sB1", "sB2");
        AssertEqual(s2.Spent, 3, "Spent 3");
        AssertFalse(s2.CanDeallocate("strength_s0"), "s0 держит sB1/sB2");
        AssertFalse(s2.CanDeallocate("strength_sB1"), "sB1 держит sB2");
        AssertTrue(s2.CanDeallocate("strength_sB2"), "strength_sB2 — лист без mB");
        AssertTrue(s2.Deallocate("strength_sB2"), "Deallocate(sB2) true");
        AssertEqual(s2.Spent, 2, "Spent 2");
        AssertTrue(s2.CanDeallocate("strength_sB1"), "sB1 теперь лист");
        AssertFalse(s2.CanDeallocate("strength_s0"), "s0 всё ещё держит sB1");
        AssertTrue(s2.Deallocate("strength_sB1"), "Deallocate(sB1) true");
        AssertTrue(s2.CanDeallocate("strength_s0"), "s0 теперь лист");
        AssertTrue(s2.Deallocate("strength_s0"), "Deallocate(s0) true");
        AssertEqual(s2.Spent, 0, "Spent 0");
        AssertTrue(s2.IsAllocated(PassiveTreeDefinition.CenterId), "центр остаётся открытым");
    }

    private static void PassiveTreeState_DeallocateGateProtected()
    {
        var state = StateWithPoints(19);
        AllocateLaneA4(state, StatType.Strength);
        AllocateLaneA4(state, StatType.Agility);
        AllocateIntersection(state, 1);
        AssertEqual(state.Spent, 11, "Spent 11");
        int availableBefore = state.Available;

        AssertFalse(state.CanDeallocate("strength_sA3"), "strength_sA3 держит гейт inter_1");
        AssertFalse(state.CanDeallocate("agility_sA3"), "agility_sA3 держит гейт inter_1");
        AssertFalse(state.CanDeallocate("strength_s0"), "strength_s0 держит цепочку");
        AssertFalse(state.CanDeallocate("agility_s0"), "agility_s0 держит цепочку");
        AssertFalse(state.CanDeallocate("inter_1_1"), "inter_1_1 держит цепочку пересечения");
        AssertFalse(state.CanDeallocate("inter_1_2"), "inter_1_2 держит inter_1_3");
        AssertTrue(state.CanDeallocate("inter_1_3"), "inter_1_3 — лист");

        AssertTrue(state.Deallocate("inter_1_3"), "Deallocate(inter_1_3)");
        AssertEqual(state.Spent, 10, "Spent 10");
        AssertEqual(state.Available, availableBefore + 1, "Available + 1");
        AssertTrue(state.CanDeallocate("inter_1_2"), "inter_1_2 теперь лист");
        AssertFalse(state.CanDeallocate("inter_1_1"), "inter_1_1 ещё держит inter_1_2");
        AssertFalse(state.CanDeallocate("strength_sA3"), "гейт всё ещё держится inter_1_1");

        AssertTrue(state.Deallocate("inter_1_2"), "Deallocate(inter_1_2)");
        AssertTrue(state.Deallocate("inter_1_1"), "Deallocate(inter_1_1)");
        AssertEqual(state.Spent, 8, "Spent 8 (4+4)");
        AssertTrue(state.CanDeallocate("strength_sA3"), "без пересечения strength_sA3 — лист");
        AssertTrue(state.CanDeallocate("agility_sA3"), "без пересечения agility_sA3 — лист");
        AssertFalse(state.CanDeallocate("strength_sA1"), "strength_sA1 всё ещё не лист");
        AssertFalse(state.CanDeallocate("agility_sA1"), "agility_sA1 всё ещё не лист");
        AssertFalse(state.CanDeallocate("strength_s0"), "strength_s0 всё ещё не лист");
        AssertFalse(state.CanDeallocate("agility_s0"), "agility_s0 всё ещё не лист");
    }

    private static void PassiveTreeState_Respec()
    {
        var state = StateWithPoints(19);
        AllocateBranch(state, StatType.Strength);
        AssertEqual(state.Spent, 12, "Spent 12");

        int refunded = state.Respec();
        AssertEqual(refunded, 12, "Respec вернул 12");
        AssertEqual(state.Spent, 0, "Spent 0");
        AssertEqual(state.Available, 19, "Available 19");
        AssertEqual(state.Allocated.Count, 0, "Allocated пуст");
        AssertEqual(state.TotalPoints, 19, "TotalPoints сохранён");
        AssertTrue(state.IsAllocated(PassiveTreeDefinition.CenterId), "центр остаётся открытым");
        AssertFalse(state.CanAllocate("strength_sA1"), "после Respec нужно снова качать с начала");
        AssertTrue(state.CanAllocate("strength_s0"), "strength_s0 снова доступна");
        MustAllocate(state, "strength_s0");

        var state2 = new PassiveTreeState();
        AssertEqual(state2.Respec(), 0, "Respec пустого состояния возвращает 0");
        AssertEqual(state2.TotalPoints, 0, "Respec не меняет TotalPoints");
    }

    private static void PassiveTreeState_LoadAllocatedRestoresSnapshot()
    {
        var state = StateWithPoints(19);
        AllocateBranch(state, StatType.Strength);
        AllocateLaneA4(state, StatType.Agility);
        AllocateIntersection(state, 1);
        AssertEqual(state.Spent, 19, "исходный Spent 19");
        var snapshot = state.Snapshot().ToList();
        AssertEqual(snapshot.Count, 19, "snapshot 19");

        int refunded = state.Respec();
        AssertEqual(refunded, 19, "Respec 19");
        AssertEqual(state.Spent, 0, "после Respec пусто");

        // Порядок произволен (HashSet) — загружаем в обратном порядке.
        snapshot.Reverse();
        state.LoadAllocated(snapshot);
        AssertEqual(state.Spent, 19, "LoadAllocated восстановил 19");
        AssertEqual(state.Available, 0, "Available 0");
        foreach (string id in snapshot)
            AssertTrue(state.IsAllocated(id), $"восстановлена {id}");
        AssertTrue(state.IsAllocated("strength_final"), "strength_final восстановлена");
        AssertTrue(state.IsAllocated("agility_sA3"), "agility_sA3 восстановлена");
        AssertTrue(state.IsAllocated("inter_1_3"), "inter_1_3 восстановлена");
        AssertFalse(state.Allocated.Contains(PassiveTreeDefinition.CenterId), "центр не хранится в Allocated");
        AssertTrue(state.IsAllocated(PassiveTreeDefinition.CenterId), "центр доступен как открытый");
        AssertEqual(state.RayPoints(1), 12, "RayPoints(1) восстановлен");
        AssertEqual(state.RayPoints(2), 4, "RayPoints(2) восстановлен");
        AssertTrue(state.GateSatisfied(1), "гейт inter_1 восстановлен");

        var build = PassiveTreeRules.Build(state);
        AssertContains(build.Abilities, "shockwave", "Abilities содержит shockwave");
        AssertContains(build.Effects, "inter_1", "Effects содержит inter_1");
        AssertEqual(build.Stats.Strength, 15, "Stats.Strength восстановлен");
        AssertEqual(build.Stats.Agility, 11, "Stats.Agility восстановлен");
    }

    private static void PassiveTreeState_LoadAllocatedFiltersInvalid()
    {
        var state = StateWithPoints(19);
        state.LoadAllocated(new[] { "strength_s0", "strength_sA1", "strength_sA2", "strength_sA3" });
        AssertEqual(state.Spent, 4, "валидные 4 ноды загружены");

        // Чужие/невалидные id, центр, null и пустая строка отбрасываются;
        // порядок нод в сохранении не важен (sA3 идёт раньше s0).
        // agility_sA1 без agility_s0 невалидна и тоже отбрасывается.
        state.LoadAllocated(new string[]
        {
            null, "", "center", "bogus", "agility_sA1",
            "strength_sA3", "strength_sA2", "strength_sA1", "strength_s0",
        });
        AssertEqual(state.Spent, 4, "загружены 4 валидные ноды цепочки");
        AssertTrue(state.IsAllocated("strength_s0"), "strength_s0");
        AssertTrue(state.IsAllocated("strength_sA1"), "strength_sA1");
        AssertTrue(state.IsAllocated("strength_sA2"), "strength_sA2");
        AssertTrue(state.IsAllocated("strength_sA3"), "strength_sA3 загружена несмотря на порядок");
        AssertFalse(state.Allocated.Contains("center"), "center не попал в Allocated");
        AssertFalse(state.Allocated.Contains("bogus"), "bogus не попал");
        AssertFalse(state.Allocated.Contains(""), "пустой id не попал");
        AssertFalse(state.Allocated.Contains("agility_sA1"), "agility_sA1 без s0 не попала");
        AssertFalse(state.Allocated.Contains("agility_s0"), "agility_s0 не попала");
        AssertEqual(state.TotalPoints, 19, "TotalPoints не меняется");

        // Дубликаты не увеличивают Spent и не ломают загрузку.
        state.LoadAllocated(new[] { "strength_s0", "strength_s0", "strength_sA1", "strength_sA1" });
        AssertEqual(state.Spent, 2, "дубликаты отфильтрованы");
        AssertTrue(state.IsAllocated("strength_sA1"), "strength_sA1 после дубликатов");

        state.LoadAllocated(null);
        AssertEqual(state.Spent, 0, "LoadAllocated(null) очищает");
        AssertEqual(state.TotalPoints, 19, "TotalPoints не меняется");
    }

    private static void PassiveTreeState_LoadAllocatedGateRollback()
    {
        var state = StateWithPoints(19);
        // inter_1_1 без 4 очков в Ловкости: нода пересечения отбрасывается, валидная часть цепочки Силы остаётся.
        state.LoadAllocated(new[]
        {
            "strength_s0", "strength_sA1", "strength_sA2", "strength_sA3", "inter_1_1",
        });
        AssertEqual(state.Spent, 4, "загружена только валидная часть (4 ноды Силы)");
        AssertTrue(state.IsAllocated("strength_s0"), "strength_s0 загружена");
        AssertTrue(state.IsAllocated("strength_sA3"), "strength_sA3 загружена");
        AssertFalse(state.IsAllocated("inter_1_1"), "inter_1_1 отброшена (гейт не выполнен)");

        // Даже при наличии силы 4 без Ловкости вся цепочка пересечения отбрасывается.
        state.LoadAllocated(new[]
        {
            "strength_s0", "strength_sA1", "strength_sA2", "strength_sA3",
            "inter_1_1", "inter_1_2", "inter_1_3",
        });
        AssertEqual(state.Spent, 4, "пересечение без гейта отброшено целиком");
        AssertFalse(state.IsAllocated("inter_1_1"), "inter_1_1 отброшена");
        AssertTrue(state.IsAllocated("strength_sA3"), "валидная часть сохранена");

        // Валидный набор с гейтом загружается.
        state.LoadAllocated(new[]
        {
            "strength_s0", "strength_sA1", "strength_sA2", "strength_sA3",
            "agility_s0", "agility_sA1", "agility_sA2", "agility_sA3",
            "inter_1_1", "inter_1_2", "inter_1_3",
        });
        AssertEqual(state.Spent, 11, "валидный набор с пересечением загружен");
        AssertTrue(state.IsAllocated("inter_1_1"), "inter_1_1 загружена");
        AssertTrue(state.IsAllocated("inter_1_3"), "inter_1_3 загружена");
        AssertTrue(state.GateSatisfied(1), "гейт inter_1 удовлетворён");
    }

    private static void PassiveTreeState_LoadAllocatedPointLimit()
    {
        var state = StateWithPoints(3);
        state.LoadAllocated(new[]
        {
            "strength_s0", "strength_sA1", "strength_sA2", "strength_sA3", "strength_mA",
        });
        AssertEqual(state.Spent, 3, "загружено не больше TotalPoints");
        AssertEqual(state.Available, 0, "Available 0");
        AssertTrue(state.IsAllocated("strength_s0"), "strength_s0 загружена");
        AssertTrue(state.IsAllocated("strength_sA2"), "strength_sA2 загружена");
        AssertFalse(state.IsAllocated("strength_sA3"), "strength_sA3 отброшена лимитом");
        AssertFalse(state.IsAllocated("strength_mA"), "strength_mA отброшена лимитом");
    }

    private static void PassiveTreeState_FullIntellectRay()
    {
        var state = StateWithPoints(19);
        AllocateBranch(state, StatType.Intellect);
        AssertEqual(state.Spent, 12, "Spent 12");
        AssertEqual(state.Available, 7, "Available 7");

        var build = PassiveTreeRules.Build(state);
        AssertContains(build.Abilities, "fire_rune", "Abilities содержит fire_rune");
        AssertEqual(build.Abilities.Count, 1, "одна способность");
        AssertContains(build.Effects, "final_int", "Effects final_int");
        AssertContains(build.Effects, "int_analysis", "Effects int_analysis");
        AssertContains(build.Effects, "int_rune_power", "Effects int_rune_power");
        AssertContains(build.Effects, "int_barrier", "Effects int_barrier");
        AssertEqual(build.Effects.Count, 4, "4 эффекта ветки Интеллекта");

        AssertTrue(build.Mods.UnlockAnalysis, "UnlockAnalysis");
        AssertTrue(build.Mods.UnlockFireBolt, "UnlockFireBolt");
        AssertFalse(build.Mods.UnlockSpiritBolt, "UnlockSpiritBolt false");
        AssertNear(build.Mods.SpellDamageMult, 1.2, "SpellDamageMult");
        AssertNear(build.Mods.FocusMaxFlat, 20, "FocusMaxFlat");
        AssertNear(build.Mods.MagicResistFlat, 0.1, "MagicResistFlat");
        AssertNear(build.Mods.FocusMaxMult, 1.0, "FocusMaxMult");
        AssertNear(build.Mods.MagicResistMult, 1.0, "MagicResistMult");

        // Intellect = 3 + 8 малых = 11.
        AssertEqual(build.Stats.Intellect, 11, "Stats.Intellect = 3+8");
        AssertEqual(build.Stats.Wisdom, 3, "Stats.Wisdom = 3");
        // MaxFocus = (30 + 6*3 + 20) * 1.0 = 68.
        AssertNear(build.Derived.MaxFocus, 68.0, "Derived.MaxFocus");
        AssertNear(build.Derived.SpellPower, 1 + 0.05 * 8, "Derived.SpellPower = 1.4");
        AssertNear(build.Derived.MagicResist, 0.015 * 3 + 0.1, "Derived.MagicResist");
        AssertNear(build.Derived.FocusRegen, 6 + 0.3 * 3, "Derived.FocusRegen");
    }

    private static void PassiveTreeState_FullWisdomRay()
    {
        var state = StateWithPoints(19);
        AllocateBranch(state, StatType.Wisdom);
        AssertEqual(state.Spent, 12, "Spent 12");
        AssertEqual(state.Available, 7, "Available 7");

        var build = PassiveTreeRules.Build(state);
        AssertContains(build.Abilities, "spirit_guardian", "Abilities содержит spirit_guardian");
        AssertEqual(build.Abilities.Count, 1, "одна способность");
        AssertContains(build.Effects, "final_wis", "Effects final_wis");
        AssertContains(build.Effects, "wis_foresight", "Effects wis_foresight");
        AssertContains(build.Effects, "wis_spirit_reserve", "Effects wis_spirit_reserve");
        AssertContains(build.Effects, "wis_fortitude", "Effects wis_fortitude");
        AssertEqual(build.Effects.Count, 4, "4 эффекта ветки Мудрости");

        AssertTrue(build.Mods.UnlockSpiritBolt, "UnlockSpiritBolt");
        AssertTrue(build.Mods.UnlockTelegraph, "UnlockTelegraph");
        AssertFalse(build.Mods.UnlockFireBolt, "UnlockFireBolt false");
        AssertNear(build.Mods.FocusMaxMult, 1.3, "FocusMaxMult");
        AssertNear(build.Mods.MagicResistMult, 1.25, "MagicResistMult");
        AssertNear(build.Mods.FocusMaxFlat, 0.0, "FocusMaxFlat = 0");

        AssertEqual(build.Stats.Wisdom, 11, "Stats.Wisdom = 3+8");
        AssertEqual(build.Stats.Intellect, 3, "Stats.Intellect = 3");
        // MaxFocus = (30 + 6*11) * 1.3 = 124.8.
        AssertNear(build.Derived.MaxFocus, 124.8, "Derived.MaxFocus");
        // MagicResist = 0.015*11*1.25 = 0.20625 → округляется до 0.206.
        AssertNear(build.Derived.MagicResist, 0.206, "Derived.MagicResist");
        AssertNear(build.Derived.FocusRegen, 6 + 0.3 * 11, "Derived.FocusRegen");
    }

    private static void PassiveTreeState_FullAgilityRay()
    {
        var state = StateWithPoints(19);
        AllocateBranch(state, StatType.Agility);
        AssertEqual(state.Spent, 12, "Spent 12");
        AssertEqual(state.Available, 7, "Available 7");

        var build = PassiveTreeRules.Build(state);
        AssertContains(build.Abilities, "feral_leap", "Abilities содержит feral_leap");
        AssertEqual(build.Abilities.Count, 1, "одна способность");
        AssertContains(build.Effects, "final_agi", "Effects final_agi");
        AssertContains(build.Effects, "agi_quick_step", "Effects agi_quick_step");
        AssertContains(build.Effects, "agi_evasion", "Effects agi_evasion");
        AssertContains(build.Effects, "agi_inertia", "Effects agi_inertia");
        AssertEqual(build.Effects.Count, 4, "4 эффекта ветки Ловкости");

        AssertNear(build.Mods.MoveSpeedMult, 1.1, "MoveSpeedMult");
        AssertNear(build.Mods.DodgeCooldownMult, 0.75, "DodgeCooldownMult");
        AssertNear(build.Mods.PostDodgeDamageBonus, 0.3, "PostDodgeDamageBonus");
        AssertNear(build.Mods.DamageTakenMult, 1.0, "DamageTakenMult без изменений");

        AssertEqual(build.Stats.Agility, 13, "Stats.Agility = 5+8");
        AssertEqual(build.Stats.Strength, 5, "Stats.Strength = 5");
        AssertEqual(build.Stats.Dexterity, 5, "Stats.Dexterity = 5");
        AssertNear(build.Derived.MoveSpeed, Math.Round(5.2 * (1 + 0.02 * 8) * 1.1, 3), "Derived.MoveSpeed");
        AssertNear(build.Derived.AttackSpeedMult, 1 + 0.006 * 8, "Derived.AttackSpeedMult");
        AssertEqual(build.Derived.MaxHealth, 100 + 10 * 5 + 2 * 5, "Derived.MaxHealth");
    }

    private static void PassiveTreeState_FullEnduranceRay()
    {
        var state = StateWithPoints(19);
        AllocateBranch(state, StatType.Endurance);
        AssertEqual(state.Spent, 12, "Spent 12");
        AssertEqual(state.Available, 7, "Available 7");

        var build = PassiveTreeRules.Build(state);
        AssertContains(build.Abilities, "devour", "Abilities содержит devour");
        AssertEqual(build.Abilities.Count, 1, "одна способность");
        AssertContains(build.Effects, "final_end", "Effects final_end");
        AssertContains(build.Effects, "end_thick_hide", "Effects end_thick_hide");
        AssertContains(build.Effects, "end_second_wind", "Effects end_second_wind");
        AssertContains(build.Effects, "end_glutton", "Effects end_glutton");
        AssertEqual(build.Effects.Count, 4, "4 эффекта ветки Выносливости");

        AssertNear(build.Mods.DamageTakenMult, 0.9, "DamageTakenMult");
        AssertNear(build.Mods.StaminaRegenMult, 1.3, "StaminaRegenMult");
        AssertNear(build.Mods.HealingMult, 1.3, "HealingMult");
        AssertNear(build.Mods.MoveSpeedMult, 1.0, "MoveSpeedMult без изменений");

        AssertEqual(build.Stats.Endurance, 13, "Stats.Endurance = 5+8");
        AssertEqual(build.Stats.Strength, 5, "Stats.Strength = 5");
        AssertEqual(build.Derived.MaxHealth, 100 + 10 * 13 + 2 * 5, "Derived.MaxHealth = 240");
        AssertNear(build.Derived.MaxFocus, 48.0, "Derived.MaxFocus");
    }

    private static void PassiveTreeState_FullDexterityRay()
    {
        var state = StateWithPoints(19);
        AllocateBranch(state, StatType.Dexterity);
        AssertEqual(state.Spent, 12, "Spent 12");
        AssertEqual(state.Available, 7, "Available 7");

        var build = PassiveTreeRules.Build(state);
        AssertContains(build.Abilities, "flurry", "Abilities содержит flurry");
        AssertEqual(build.Abilities.Count, 1, "одна способность");
        AssertContains(build.Effects, "final_dex", "Effects final_dex");
        AssertContains(build.Effects, "dex_firm_grip", "Effects dex_firm_grip");
        AssertContains(build.Effects, "dex_precision", "Effects dex_precision");
        AssertContains(build.Effects, "dex_deflect", "Effects dex_deflect");
        AssertEqual(build.Effects.Count, 4, "4 эффекта ветки Сноровки");

        AssertNear(build.Mods.BlockStaminaMult, 0.7, "BlockStaminaMult");
        AssertTrue(build.Mods.UnlockParry, "UnlockParry");
        AssertNear(build.Mods.ParryWindowBonus, 0.08, "ParryWindowBonus");
        AssertTrue(build.Mods.UnlockProjectileBlock, "UnlockProjectileBlock");

        AssertEqual(build.Stats.Dexterity, 13, "Stats.Dexterity = 5+8");
        AssertEqual(build.Stats.Agility, 5, "Stats.Agility = 5");
        AssertEqual(build.Stats.Strength, 5, "Stats.Strength = 5");
        AssertNear(build.Derived.AttackSpeedMult, 1 + 0.02 * 8, "Derived.AttackSpeedMult");
        AssertNear(build.Derived.MoveSpeed, 5.2, "Derived.MoveSpeed не меняется");
    }

    private static void PassiveTreeState_EnduranceMediums()
    {
        var sA = StateWithPoints(19);
        AllocateNodes(sA, StatType.Endurance, "s0", "sA1", "sA2", "sA3", "mA");
        AssertEqual(sA.Spent, 5, "ветвь A: Spent 5");
        var bA = PassiveTreeRules.Build(sA);
        AssertContains(bA.Effects, "end_thick_hide", "end_thick_hide");
        AssertEqual(bA.Effects.Count, 1, "только эффект mA");
        AssertNear(bA.Mods.DamageTakenMult, 0.9, "DamageTakenMult 0.9");
        AssertNear(bA.Mods.StaminaRegenMult, 1.0, "StaminaRegenMult без изменений");
        AssertNear(bA.Mods.HealingMult, 1.0, "HealingMult без изменений");
        AssertEqual(bA.Stats.Endurance, 9, "Endurance = 5+4 малых");

        var sB = StateWithPoints(19);
        AllocateNodes(sB, StatType.Endurance, "s0", "sB1", "sB2", "mB");
        AssertEqual(sB.Spent, 4, "ветвь B: Spent 4");
        var bB = PassiveTreeRules.Build(sB);
        AssertContains(bB.Effects, "end_second_wind", "end_second_wind");
        AssertEqual(bB.Effects.Count, 1, "только эффект mB");
        AssertNear(bB.Mods.StaminaRegenMult, 1.3, "StaminaRegenMult 1.3");
        AssertNear(bB.Mods.DamageTakenMult, 1.0, "DamageTakenMult без изменений");
        AssertNear(bB.Mods.HealingMult, 1.0, "HealingMult без изменений");
        AssertEqual(bB.Stats.Endurance, 8, "Endurance = 5+3 малых");

        var sC = StateWithPoints(19);
        AllocateNodes(sC, StatType.Endurance, "s0", "sC1", "sC2", "mC");
        AssertEqual(sC.Spent, 4, "ветвь C: Spent 4");
        var bC = PassiveTreeRules.Build(sC);
        AssertContains(bC.Effects, "end_glutton", "end_glutton");
        AssertEqual(bC.Effects.Count, 1, "только эффект mC");
        AssertNear(bC.Mods.HealingMult, 1.3, "HealingMult 1.3");
        AssertNear(bC.Mods.DamageTakenMult, 1.0, "DamageTakenMult без изменений");
        AssertNear(bC.Mods.StaminaRegenMult, 1.0, "StaminaRegenMult без изменений");
        AssertEqual(bC.Stats.Endurance, 8, "Endurance = 5+3 малых");
    }

    private static void PassiveTreeState_AgilityMediums()
    {
        var sA = StateWithPoints(19);
        AllocateNodes(sA, StatType.Agility, "s0", "sA1", "sA2", "sA3", "mA");
        var bA = PassiveTreeRules.Build(sA);
        AssertContains(bA.Effects, "agi_quick_step", "agi_quick_step");
        AssertEqual(bA.Effects.Count, 1, "только эффект mA");
        AssertNear(bA.Mods.MoveSpeedMult, 1.1, "MoveSpeedMult 1.1");
        AssertNear(bA.Mods.DodgeCooldownMult, 1.0, "DodgeCooldownMult без изменений");
        AssertNear(bA.Mods.PostDodgeDamageBonus, 0.0, "PostDodgeDamageBonus без изменений");

        var sB = StateWithPoints(19);
        AllocateNodes(sB, StatType.Agility, "s0", "sB1", "sB2", "mB");
        var bB = PassiveTreeRules.Build(sB);
        AssertContains(bB.Effects, "agi_evasion", "agi_evasion");
        AssertEqual(bB.Effects.Count, 1, "только эффект mB");
        AssertNear(bB.Mods.DodgeCooldownMult, 0.75, "DodgeCooldownMult 0.75");
        AssertNear(bB.Mods.MoveSpeedMult, 1.0, "MoveSpeedMult без изменений");
        AssertNear(bB.Mods.PostDodgeDamageBonus, 0.0, "PostDodgeDamageBonus без изменений");

        var sC = StateWithPoints(19);
        AllocateNodes(sC, StatType.Agility, "s0", "sC1", "sC2", "mC");
        var bC = PassiveTreeRules.Build(sC);
        AssertContains(bC.Effects, "agi_inertia", "agi_inertia");
        AssertEqual(bC.Effects.Count, 1, "только эффект mC");
        AssertNear(bC.Mods.PostDodgeDamageBonus, 0.3, "PostDodgeDamageBonus 0.3");
        AssertNear(bC.Mods.DodgeCooldownMult, 1.0, "DodgeCooldownMult без изменений");
        AssertNear(bC.Mods.MoveSpeedMult, 1.0, "MoveSpeedMult без изменений");
    }

    private static void PassiveTreeState_DexterityMediums()
    {
        var sA = StateWithPoints(19);
        AllocateNodes(sA, StatType.Dexterity, "s0", "sA1", "sA2", "sA3", "mA");
        var bA = PassiveTreeRules.Build(sA);
        AssertContains(bA.Effects, "dex_firm_grip", "dex_firm_grip");
        AssertEqual(bA.Effects.Count, 1, "только эффект mA");
        AssertNear(bA.Mods.BlockStaminaMult, 0.7, "BlockStaminaMult 0.7");
        AssertFalse(bA.Mods.UnlockParry, "Parry ещё не открыт");
        AssertFalse(bA.Mods.UnlockProjectileBlock, "ProjectileBlock ещё не открыт");

        var sB = StateWithPoints(19);
        AllocateNodes(sB, StatType.Dexterity, "s0", "sB1", "sB2", "mB");
        var bB = PassiveTreeRules.Build(sB);
        AssertContains(bB.Effects, "dex_precision", "dex_precision");
        AssertEqual(bB.Effects.Count, 1, "только эффект mB");
        AssertTrue(bB.Mods.UnlockParry, "UnlockParry открыт");
        AssertNear(bB.Mods.ParryWindowBonus, 0.08, "ParryWindowBonus 0.08");
        AssertFalse(bB.Mods.UnlockProjectileBlock, "ProjectileBlock ещё не открыт");
        AssertNear(bB.Mods.BlockStaminaMult, 1.0, "BlockStaminaMult без изменений");

        var sC = StateWithPoints(19);
        AllocateNodes(sC, StatType.Dexterity, "s0", "sC1", "sC2", "mC");
        var bC = PassiveTreeRules.Build(sC);
        AssertContains(bC.Effects, "dex_deflect", "dex_deflect");
        AssertEqual(bC.Effects.Count, 1, "только эффект mC");
        AssertTrue(bC.Mods.UnlockProjectileBlock, "UnlockProjectileBlock открыт");
        AssertFalse(bC.Mods.UnlockParry, "UnlockParry не открыт");
        AssertNear(bC.Mods.ParryWindowBonus, 0.0, "ParryWindowBonus без изменений");
        AssertNear(bC.Mods.BlockStaminaMult, 1.0, "BlockStaminaMult без изменений");
    }

    private static void PassiveTreeState_IntellectMediums()
    {
        var sA = StateWithPoints(19);
        AllocateNodes(sA, StatType.Intellect, "s0", "sA1", "sA2", "sA3", "mA");
        var bA = PassiveTreeRules.Build(sA);
        AssertContains(bA.Effects, "int_analysis", "int_analysis");
        AssertEqual(bA.Effects.Count, 1, "только эффект mA");
        AssertTrue(bA.Mods.UnlockAnalysis, "UnlockAnalysis");
        AssertFalse(bA.Mods.UnlockFireBolt, "FireBolt ещё не открыт");
        AssertNear(bA.Mods.SpellDamageMult, 1.0, "SpellDamageMult без изменений");

        var sB = StateWithPoints(19);
        AllocateNodes(sB, StatType.Intellect, "s0", "sB1", "sB2", "mB");
        var bB = PassiveTreeRules.Build(sB);
        AssertContains(bB.Effects, "int_rune_power", "int_rune_power");
        AssertEqual(bB.Effects.Count, 1, "только эффект mB");
        AssertTrue(bB.Mods.UnlockFireBolt, "UnlockFireBolt");
        AssertFalse(bB.Mods.UnlockAnalysis, "UnlockAnalysis не открыт");
        AssertNear(bB.Mods.SpellDamageMult, 1.2, "SpellDamageMult 1.2");
        AssertNear(bB.Mods.FocusMaxFlat, 0.0, "FocusMaxFlat ещё 0");

        var sC = StateWithPoints(19);
        AllocateNodes(sC, StatType.Intellect, "s0", "sC1", "sC2", "mC");
        var bC = PassiveTreeRules.Build(sC);
        AssertContains(bC.Effects, "int_barrier", "int_barrier");
        AssertEqual(bC.Effects.Count, 1, "только эффект mC");
        AssertNear(bC.Mods.FocusMaxFlat, 20, "FocusMaxFlat 20");
        AssertNear(bC.Mods.MagicResistFlat, 0.1, "MagicResistFlat 0.1");
        AssertNear(bC.Mods.SpellDamageMult, 1.0, "SpellDamageMult без изменений");
        AssertEqual(bC.Stats.Intellect, 6, "Intellect = 3+3 малых");
        AssertEqual(bC.Stats.Wisdom, 3, "Wisdom = 3");
        AssertNear(bC.Derived.MaxFocus, 30 + 6 * 3 + 20, "Derived.MaxFocus = 68");
    }

    private static void PassiveTreeState_WisdomMediums()
    {
        var sA = StateWithPoints(19);
        AllocateNodes(sA, StatType.Wisdom, "s0", "sA1", "sA2", "sA3", "mA");
        var bA = PassiveTreeRules.Build(sA);
        AssertContains(bA.Effects, "wis_foresight", "wis_foresight");
        AssertEqual(bA.Effects.Count, 1, "только эффект mA");
        AssertTrue(bA.Mods.UnlockTelegraph, "UnlockTelegraph");
        AssertFalse(bA.Mods.UnlockSpiritBolt, "SpiritBolt ещё не открыт");
        AssertNear(bA.Mods.FocusMaxMult, 1.0, "FocusMaxMult без изменений");
        AssertEqual(bA.Stats.Wisdom, 7, "Wisdom = 3+4 малых");
        AssertNear(bA.Derived.MaxFocus, 30 + 6 * 7, "Derived.MaxFocus при Wis=7");

        var sB = StateWithPoints(19);
        AllocateNodes(sB, StatType.Wisdom, "s0", "sB1", "sB2", "mB");
        var bB = PassiveTreeRules.Build(sB);
        AssertContains(bB.Effects, "wis_spirit_reserve", "wis_spirit_reserve");
        AssertEqual(bB.Effects.Count, 1, "только эффект mB");
        AssertTrue(bB.Mods.UnlockSpiritBolt, "UnlockSpiritBolt");
        AssertFalse(bB.Mods.UnlockTelegraph, "UnlockTelegraph не открыт");
        AssertNear(bB.Mods.FocusMaxMult, 1.3, "FocusMaxMult 1.3");
        AssertNear(bB.Mods.MagicResistMult, 1.0, "MagicResistMult без изменений");
        AssertEqual(bB.Stats.Wisdom, 6, "Wisdom = 3+3 малых");
        AssertNear(bB.Derived.MaxFocus, Math.Round((30 + 6 * 6) * 1.3, 1), "Derived.MaxFocus при Wis=6, x1.3");

        var sC = StateWithPoints(19);
        AllocateNodes(sC, StatType.Wisdom, "s0", "sC1", "sC2", "mC");
        var bC = PassiveTreeRules.Build(sC);
        AssertContains(bC.Effects, "wis_fortitude", "wis_fortitude");
        AssertEqual(bC.Effects.Count, 1, "только эффект mC");
        AssertNear(bC.Mods.MagicResistMult, 1.25, "MagicResistMult 1.25");
        AssertNear(bC.Mods.FocusMaxMult, 1.0, "FocusMaxMult без изменений");
        AssertEqual(bC.Stats.Wisdom, 6, "Wisdom = 3+3 малых");
        AssertNear(bC.Derived.MagicResist, Math.Round(0.015 * 6 * 1.25, 3), "Derived.MagicResist при Wis=6, x1.25");
    }

    private static int BaseStat(StatType stat) =>
        stat == StatType.Intellect || stat == StatType.Wisdom ? 3 : 5;

    private static TreeBuild BuildIntersection(int index)
    {
        var a = StatInfo.Order[index];
        var b = StatInfo.Order[(index + 1) % 6];
        var state = StateWithPoints(19);
        AllocateLaneA4(state, a); // 4 малые ноды (+4 к стату a)
        AllocateLaneA4(state, b); // 4 малые ноды (+4 к стату b)
        AssertEqual(state.Spent, 8, $"inter_{index}: 4+4 очка");
        AssertTrue(state.GateSatisfied(index), $"гейт inter_{index} пройден");
        AllocateIntersection(state, index);
        AssertEqual(state.Spent, 11, $"inter_{index}: Spent 11");
        AssertEqual(state.Available, 8, $"inter_{index}: Available 8");
        var build = PassiveTreeRules.Build(state);

        // В каждой ветке взято 4 малые ноды (+4), пересечение дало 2 малые (+1+1 = +2) к каждому из двух статусов.
        AssertEqual(build.Stats[a], BaseStat(a) + 4 + 2, $"inter_{index}: stat A ({a})");
        AssertEqual(build.Stats[b], BaseStat(b) + 4 + 2, $"inter_{index}: stat B ({b})");
        AssertEqual(build.Effects.Count, 1, $"inter_{index}: только эффект пересечения");
        AssertContains(build.Effects, $"inter_{index}", $"inter_{index}: EffectId применён");
        AssertEqual(build.Abilities.Count, 0, $"inter_{index}: способностей нет");
        return build;
    }

    private static void PassiveTreeState_Intersection0Effect()
    {
        var build = BuildIntersection(0);
        AssertNear(build.Mods.IntersectionLowHpDamageBonus, 0.3, "inter_0: IntersectionLowHpDamageBonus");
        AssertNear(build.Mods.LowHpDamageBonus, 0.0, "inter_0: LowHpDamageBonus не меняется");
    }

    private static void PassiveTreeState_Intersection1Effect()
    {
        var build = BuildIntersection(1);
        AssertNear(build.Mods.PostDodgeDamageBonus, 0.3, "inter_1: PostDodgeDamageBonus");
        AssertNear(build.Mods.IntersectionLowHpDamageBonus, 0.0, "inter_1: IntersectionLowHpDamageBonus не меняется");
    }

    private static void PassiveTreeState_Intersection2Effect()
    {
        var build = BuildIntersection(2);
        AssertNear(build.Mods.ParryDodgeCdRefund, 0.5, "inter_2: ParryDodgeCdRefund");
    }

    private static void PassiveTreeState_Intersection3Effect()
    {
        var build = BuildIntersection(3);
        AssertTrue(build.Mods.UnlockSpellMark, "inter_3: UnlockSpellMark");
        AssertNear(build.Mods.SpellMarkBonus, 0.2, "inter_3: SpellMarkBonus");
    }

    private static void PassiveTreeState_Intersection4Effect()
    {
        var build = BuildIntersection(4);
        AssertNear(build.Mods.SpellDamageBonusAll, 0.1, "inter_4: SpellDamageBonusAll");
        AssertTrue(build.Mods.FullAnalysis, "inter_4: FullAnalysis");
    }

    private static void PassiveTreeState_Intersection5Effect()
    {
        var build = BuildIntersection(5);
        AssertNear(build.Mods.SpellLifesteal, 0.15, "inter_5: SpellLifesteal");
        AssertNear(build.Mods.InCombatRegen, 1.5, "inter_5: InCombatRegen");
    }

    // ---------- 6. CombatResolver ----------

    private static DefenderState MakeDefender(bool blocking, AttackDirection dir)
    {
        return new DefenderState
        {
            IsBlocking = blocking,
            BlockDirection = dir,
            Stamina = 100,
            BlockStaminaMult = 1.0,
            GuardBreakDamageMult = 1.0,
        };
    }

    private static void CombatResolver_MeleeHitNoBlock()
    {
        var def = MakeDefender(false, AttackDirection.Right);
        def.ParryUnlocked = true;
        def.TimeBlocking = 0;
        var r = CombatResolver.ResolveMelee(AttackDirection.Right, 25, def);
        AssertEqual(r.Outcome, MeleeOutcome.Hit, "Outcome Hit");
        AssertNear(r.Damage, 25, "Damage == rawDamage");
        AssertNear(r.DefenderStagger, 0.25, "DefenderStagger 0.25");
        AssertNear(r.DefenderStaminaDelta, 0, "DefenderStaminaDelta 0");
        AssertNear(r.AttackerStagger, 0, "AttackerStagger 0");
        AssertFalse(r.DefenderGuardBroken, "DefenderGuardBroken false");

        // defender == null тоже Hit.
        var rNull = CombatResolver.ResolveMelee(AttackDirection.Left, 17, null);
        AssertEqual(rNull.Outcome, MeleeOutcome.Hit, "null defender → Hit");
        AssertNear(rNull.Damage, 17, "null defender: полный урон");
        AssertNear(rNull.DefenderStagger, 0.25, "null defender: stagger 0.25");
    }

    private static void CombatResolver_MeleeBlocked()
    {
        var def = MakeDefender(true, AttackDirection.Right);
        def.ParryUnlocked = false;
        def.TimeBlocking = 0.1;
        def.ParryWindow = 0.22;
        var r = CombatResolver.ResolveMelee(AttackDirection.Right, 25, def);
        AssertEqual(r.Outcome, MeleeOutcome.Blocked, "Outcome Blocked");
        AssertNear(r.Damage, 0, "Damage 0");
        AssertNear(r.DefenderStaminaDelta, -14 * 1.0, "DefenderStaminaDelta -14");
        AssertNear(r.DefenderStagger, 0, "DefenderStagger 0");
        AssertNear(r.AttackerStagger, 0, "AttackerStagger 0");
        AssertFalse(r.DefenderGuardBroken, "DefenderGuardBroken false");
    }

    private static void CombatResolver_MeleeWrongBlockGuardBroken()
    {
        var def = MakeDefender(true, AttackDirection.Right);
        def.GuardBreakDamageMult = 1.5;
        var r = CombatResolver.ResolveMelee(AttackDirection.Left, 20, def);
        AssertEqual(r.Outcome, MeleeOutcome.GuardBroken, "Outcome GuardBroken");
        AssertNear(r.Damage, 20 * 1.5, "Damage == raw * GuardBreakDamageMult");
        AssertNear(r.DefenderStaminaDelta, -20, "DefenderStaminaDelta -20");
        AssertNear(r.DefenderStagger, 1.3, "DefenderStagger 1.3");
        AssertTrue(r.DefenderGuardBroken, "DefenderGuardBroken true");
        AssertNear(r.AttackerStagger, 0, "AttackerStagger 0");

        // Дефолтный множитель 1.0.
        var def2 = MakeDefender(true, AttackDirection.Overhead);
        var r2 = CombatResolver.ResolveMelee(AttackDirection.Thrust, 15, def2);
        AssertEqual(r2.Outcome, MeleeOutcome.GuardBroken, "wrong dir → GuardBroken");
        AssertNear(r2.Damage, 15.0, "Damage == raw при множителе 1");
        AssertTrue(r2.DefenderGuardBroken, "GuardBroken flag");
    }

    private static void CombatResolver_MeleeParry()
    {
        var def = MakeDefender(true, AttackDirection.Overhead);
        def.ParryUnlocked = true;
        def.ParryWindow = 0.22;
        def.TimeBlocking = 0.1;
        var r = CombatResolver.ResolveMelee(AttackDirection.Overhead, 30, def);
        AssertEqual(r.Outcome, MeleeOutcome.Parried, "Outcome Parried");
        AssertNear(r.Damage, 0, "Damage 0");
        AssertNear(r.DefenderStaminaDelta, 10, "DefenderStaminaDelta +10");
        AssertNear(r.AttackerStagger, 1.8, "AttackerStagger 1.8");
        AssertNear(r.DefenderStagger, 0, "DefenderStagger 0");
        AssertFalse(r.DefenderGuardBroken, "DefenderGuardBroken false");
        AssertNear(def.Stamina, 100, "Stamina дефендера не изменена напрямую");
    }

    private static void CombatResolver_MeleeParryWindowExpired()
    {
        var def = MakeDefender(true, AttackDirection.Overhead);
        def.ParryUnlocked = true;
        def.ParryWindow = 0.22;
        def.TimeBlocking = 0.23;
        var r = CombatResolver.ResolveMelee(AttackDirection.Overhead, 30, def);
        AssertEqual(r.Outcome, MeleeOutcome.Blocked, "TimeBlocking > ParryWindow → Blocked");
        AssertNear(r.Damage, 0, "Damage 0");
        AssertNear(r.DefenderStaminaDelta, -14, "DefenderStaminaDelta -14");
        AssertNear(r.AttackerStagger, 0, "AttackerStagger 0");

        // Парирование не открыто — Blocked даже при малом TimeBlocking.
        var def2 = MakeDefender(true, AttackDirection.Left);
        def2.ParryUnlocked = false;
        def2.ParryWindow = 0.22;
        def2.TimeBlocking = 0.0;
        var r2 = CombatResolver.ResolveMelee(AttackDirection.Left, 30, def2);
        AssertEqual(r2.Outcome, MeleeOutcome.Blocked, "ParryUnlocked=false → Blocked");
    }

    private static void CombatResolver_MeleeParryExactBoundary()
    {
        var def = MakeDefender(true, AttackDirection.Right);
        def.ParryUnlocked = true;
        def.ParryWindow = 0.22;
        def.TimeBlocking = 0.22;
        var r = CombatResolver.ResolveMelee(AttackDirection.Right, 30, def);
        AssertEqual(r.Outcome, MeleeOutcome.Parried, "TimeBlocking == ParryWindow → Parried (<=)");
        AssertNear(r.DefenderStaminaDelta, 10, "DefenderStaminaDelta +10");
        AssertNear(r.AttackerStagger, 1.8, "AttackerStagger 1.8");
    }

    private static void CombatResolver_MeleeLowStaminaGuardBroken()
    {
        var def = MakeDefender(true, AttackDirection.Right);
        def.Stamina = 5; // < 14
        var r = CombatResolver.ResolveMelee(AttackDirection.Right, 40, def);
        AssertEqual(r.Outcome, MeleeOutcome.GuardBroken, "нехватка стамины → GuardBroken");
        AssertNear(r.Damage, 40 * 0.5, "Damage == raw * 0.5");
        AssertNear(r.DefenderStaminaDelta, -5, "DefenderStaminaDelta == -Stamina");
        AssertNear(r.DefenderStagger, 1.2, "DefenderStagger 1.2");
        AssertTrue(r.DefenderGuardBroken, "DefenderGuardBroken true");
        AssertNear(r.AttackerStagger, 0, "AttackerStagger 0");

        // Парирование срабатывает раньше проверки стамины.
        var parry = MakeDefender(true, AttackDirection.Right);
        parry.ParryUnlocked = true;
        parry.ParryWindow = 0.22;
        parry.TimeBlocking = 0.05;
        parry.Stamina = 1;
        var rp = CombatResolver.ResolveMelee(AttackDirection.Right, 40, parry);
        AssertEqual(rp.Outcome, MeleeOutcome.Parried, "парирование важнее нехватки стамины");
    }

    private static void CombatResolver_MeleeBlockStaminaBoundaryAndMult()
    {
        // Stamina == blockCost → Blocked.
        var def = MakeDefender(true, AttackDirection.Right);
        def.Stamina = 14;
        var r = CombatResolver.ResolveMelee(AttackDirection.Right, 20, def);
        AssertEqual(r.Outcome, MeleeOutcome.Blocked, "Stamina == blockCost → Blocked");
        AssertNear(r.DefenderStaminaDelta, -14, "Delta -14");
        AssertNear(def.Stamina, 14, "Stamina дефендера не меняется резолвером");

        // Stamina чуть меньше blockCost → GuardBroken.
        var defLow = MakeDefender(true, AttackDirection.Right);
        defLow.Stamina = 13.9;
        var rLow = CombatResolver.ResolveMelee(AttackDirection.Right, 20, defLow);
        AssertEqual(rLow.Outcome, MeleeOutcome.GuardBroken, "Stamina < blockCost → GuardBroken");
        AssertNear(rLow.DefenderStaminaDelta, -13.9, "Delta == -Stamina");

        // BlockStaminaMult = 0.7 (крепкая хватка): стоимость блока 14*0.7=9.8.
        var defMult = MakeDefender(true, AttackDirection.Left);
        defMult.BlockStaminaMult = 0.7;
        defMult.Stamina = 10;
        var rMult = CombatResolver.ResolveMelee(AttackDirection.Left, 20, defMult);
        AssertEqual(rMult.Outcome, MeleeOutcome.Blocked, "со сниженной стоимостью хватает стамины");
        AssertNear(rMult.DefenderStaminaDelta, -14 * 0.7, "Delta == -14*0.7");

        var defMultLow = MakeDefender(true, AttackDirection.Left);
        defMultLow.BlockStaminaMult = 0.7;
        defMultLow.Stamina = 9.7;
        var rMultLow = CombatResolver.ResolveMelee(AttackDirection.Left, 20, defMultLow);
        AssertEqual(rMultLow.Outcome, MeleeOutcome.GuardBroken, "9.7 < 9.8 → GuardBroken");
        AssertNear(rMultLow.DefenderStaminaDelta, -9.7, "Delta == -Stamina");
    }

    private static void CombatResolver_ProjectileNoUnlock()
    {
        var def = MakeDefender(true, AttackDirection.Thrust);
        def.ProjectileBlockUnlocked = false;
        var r = CombatResolver.ResolveProjectile(AttackDirection.Thrust, 18, def);
        AssertEqual(r.Outcome, MeleeOutcome.Hit, "без Unlock → Hit");
        AssertNear(r.Damage, 18, "полный урон");
        AssertNear(r.DefenderStaminaDelta, 0, "Delta 0");
        AssertNear(r.DefenderStagger, 0, "DefenderStagger 0");
        AssertFalse(r.DefenderGuardBroken, "не GuardBroken");
    }

    private static void CombatResolver_ProjectileBlocked()
    {
        var def = MakeDefender(true, AttackDirection.Thrust);
        def.ProjectileBlockUnlocked = true;
        var r = CombatResolver.ResolveProjectile(AttackDirection.Thrust, 18, def);
        AssertEqual(r.Outcome, MeleeOutcome.Blocked, "совпадает направление + Unlock → Blocked");
        AssertNear(r.Damage, 0, "Damage 0");
        AssertNear(r.DefenderStaminaDelta, -8 * 1.0, "Delta == -8*BlockStaminaMult");
        AssertNear(r.DefenderStagger, 0, "DefenderStagger 0");

        var defMult = MakeDefender(true, AttackDirection.Left);
        defMult.ProjectileBlockUnlocked = true;
        defMult.BlockStaminaMult = 0.7;
        var rMult = CombatResolver.ResolveProjectile(AttackDirection.Left, 18, defMult);
        AssertEqual(rMult.Outcome, MeleeOutcome.Blocked, "с BlockStaminaMult → Blocked");
        AssertNear(rMult.DefenderStaminaDelta, -8 * 0.7, "Delta == -8*0.7");
    }

    private static void CombatResolver_ProjectileWrongDirection()
    {
        var def = MakeDefender(true, AttackDirection.Right);
        def.ProjectileBlockUnlocked = true;
        var r = CombatResolver.ResolveProjectile(AttackDirection.Left, 18, def);
        AssertEqual(r.Outcome, MeleeOutcome.Hit, "другое направление → Hit");
        AssertNear(r.Damage, 18, "полный урон");
        AssertNear(r.DefenderStaminaDelta, 0, "Delta 0");
    }

    private static void CombatResolver_ProjectileNoBlock()
    {
        var def = MakeDefender(false, AttackDirection.Right);
        def.ProjectileBlockUnlocked = true;
        var r = CombatResolver.ResolveProjectile(AttackDirection.Right, 22, def);
        AssertEqual(r.Outcome, MeleeOutcome.Hit, "не блокирует → Hit");
        AssertNear(r.Damage, 22, "полный урон");
        AssertNear(r.DefenderStaminaDelta, 0, "Delta 0");

        var rNull = CombatResolver.ResolveProjectile(AttackDirection.Right, 22, null);
        AssertEqual(rNull.Outcome, MeleeOutcome.Hit, "null defender → Hit");
        AssertNear(rNull.Damage, 22, "полный урон");
    }

    // ---------- 7. EnemyArchetypes ----------

    private static void EnemyArchetypes_CountsAndUniqueIds()
    {
        AssertEqual(EnemyArchetypes.Regular.Length, 5, "Regular.Length");
        AssertEqual(EnemyArchetypes.Bosses.Length, 5, "Bosses.Length");

        var regularIds = EnemyArchetypes.Regular.Select(a => a.Id).ToList();
        var bossIds = EnemyArchetypes.Bosses.Select(b => b.Id).ToList();
        AssertEqual(regularIds.Distinct().Count(), 5, "Regular Id уникальны");
        AssertEqual(bossIds.Distinct().Count(), 5, "Bosses Id уникальны");
        AssertTrue(regularIds.All(id => !string.IsNullOrWhiteSpace(id)), "Regular Id непустые");
        AssertTrue(bossIds.All(id => !string.IsNullOrWhiteSpace(id)), "Bosses Id непустые");
        AssertEqual(regularIds.Concat(bossIds).Distinct().Count(), 10, "все 10 Id уникальны");

        foreach (var a in EnemyArchetypes.Regular)
        {
            AssertEqual(EnemyArchetypes.Get(a.Id), a, $"Get({a.Id})");
            AssertTrue(a.MaxHealth > 0, $"{a.Id}: MaxHealth > 0");
            AssertTrue(a.Damage > 0, $"{a.Id}: Damage > 0");
        }
    }

    private static void EnemyArchetypes_XpRewards()
    {
        var xp = EnemyArchetypes.Regular.Select(a => a.XpReward).ToArray();
        AssertEqual(string.Join(",", xp), "30,40,35,32,32", "XP награды Regular");
        AssertEqual(EnemyArchetypes.Woodcutter.XpReward, 30, "Woodcutter XP");
        AssertEqual(EnemyArchetypes.Shieldman.XpReward, 40, "Shieldman XP");
        AssertEqual(EnemyArchetypes.Spearman.XpReward, 35, "Spearman XP");
        AssertEqual(EnemyArchetypes.Archer.XpReward, 32, "Archer XP");
        AssertEqual(EnemyArchetypes.Netter.XpReward, 32, "Netter XP");
    }

    private static void EnemyArchetypes_SpecificStats()
    {
        AssertTrue(EnemyArchetypes.Archer.IsRanged, "Archer.IsRanged");
        AssertNear(EnemyArchetypes.Archer.ProjectileSpeed, 16, "Archer.ProjectileSpeed");
        AssertFalse(EnemyArchetypes.Archer.ThrowsNet, "Archer.ThrowsNet false");

        AssertTrue(EnemyArchetypes.Netter.ThrowsNet, "Netter.ThrowsNet");
        AssertNear(EnemyArchetypes.Netter.NetRange, 9, "Netter.NetRange");
        AssertNear(EnemyArchetypes.Netter.NetCooldown, 3.2, "Netter.NetCooldown");
        AssertFalse(EnemyArchetypes.Netter.IsRanged, "Netter.IsRanged false");

        AssertNear(EnemyArchetypes.Shieldman.BlockChance, 0.65, "Shieldman.BlockChance");
        AssertNear(EnemyArchetypes.Shieldman.MagicResist, 0.2, "Shieldman.MagicResist");
    }

    private static void EnemyArchetypes_ShortNames()
    {
        foreach (var a in EnemyArchetypes.Regular)
        {
            AssertFalse(string.IsNullOrWhiteSpace(a.ShortName), $"{a.Id}: ShortName непустой");
            AssertFalse(string.IsNullOrWhiteSpace(a.Name), $"{a.Id}: Name непустой");
        }
        AssertTrue(EnemyArchetypes.Woodcutter.ShortName.Length < EnemyArchetypes.Woodcutter.Name.Length,
            "Woodcutter: ShortName короче Name");
        AssertEqual(EnemyArchetypes.Woodcutter.ShortName, "Дровосек", "Woodcutter.ShortName");
    }

    // ---------- 8. ForestLayout ----------

    private static void ForestLayout_CampsAndTotals()
    {
        AssertEqual(ForestLayout.Camps.Length, 5, "Camps.Length");
        AssertEqual(ForestLayout.TotalEnemies, 21, "TotalEnemies");
        AssertEqual(ForestLayout.TotalXp, 688, "TotalXp");
        AssertEqual(ForestLayout.EnumerateSpawns().Count(), 21, "EnumerateSpawns().Count()");
        AssertEqual(ForestLayout.Camps.Select(c => c.Id).Distinct().Count(), 5, "Id лагерей уникальны");
        AssertEqual(string.Join(",", ForestLayout.Camps.Select(c => c.Id)),
            "lumberjacks,shield_picket,archer_post,net_ambush,palisade", "Id и порядок лагерей сохранены");
        AssertEqual(ForestLayout.Camps.Sum(c => c.XpReward), 688, "сумма XpReward лагерей");
        AssertTrue(ForestLayout.Camps.All(c => c.Spawns != null && c.Spawns.Length > 0), "у каждого лагеря есть спавны");
        AssertEqual(ForestLayout.Camps.Sum(c => c.Spawns.Length), 21, "сумма спавнов");
        foreach (var camp in ForestLayout.Camps)
        {
            AssertFalse(string.IsNullOrWhiteSpace(camp.Id), "Id лагеря непустой");
            AssertFalse(string.IsNullOrWhiteSpace(camp.Name), $"{camp.Id}: Name непустой");
        }
        AssertEqual(ForestLayout.Camps[0].Id, "lumberjacks", "Camp[0] id");
    }

    private static void ForestLayout_GeometryAndBounds()
    {
        AssertTrue(ForestLayout.MinZ < ForestLayout.MaxZ, "MinZ < MaxZ");
        AssertTrue(ForestLayout.MinX < ForestLayout.MaxX, "MinX < MaxX");

        AssertTrue(ForestLayout.IsInsidePlayable(ForestLayout.SpawnX, ForestLayout.SpawnZ, 0f), "Spawn внутри playable");
        AssertTrue(ForestLayout.IsInsidePlayable(ForestLayout.ExitX, ForestLayout.ExitZ, 0f), "Exit внутри playable");
        AssertTrue(ForestLayout.SpawnZ > ForestLayout.MinZ, "SpawnZ > MinZ");
        AssertTrue(ForestLayout.ExitZ > ForestLayout.MinZ, "ExitZ > MinZ");
        AssertTrue(ForestLayout.SpawnZ > ForestLayout.ExitZ, "Spawn южнее Exit (ближе к лесу, +Z — юг)");

        // Логово тролля в северной горе (север — это -Z), за пределами игровой зоны.
        AssertTrue(ForestLayout.CaveMouthZ < ForestLayout.MinZ, "CaveMouthZ < MinZ (логово в горах севернее зоны)");
        AssertTrue(ForestLayout.CaveMouthX >= ForestLayout.MinX && ForestLayout.CaveMouthX <= ForestLayout.MaxX,
            "CaveMouthX внутри ширины зоны");

        // Река на юге, за границей зоны (юг — это +Z).
        AssertTrue(ForestLayout.RiverNorthBankZ > ForestLayout.MaxZ, "RiverNorthBankZ > MaxZ (река южнее зоны)");
        AssertTrue(ForestLayout.RiverSouthBankZ > ForestLayout.RiverNorthBankZ, "южный берег южнее северного");
        AssertNear(ForestLayout.RiverNorthBankZ, ForestLayout.RiverCenterZ - ForestLayout.RiverHalfWidth, "RiverNorthBankZ");
        AssertNear(ForestLayout.RiverSouthBankZ, ForestLayout.RiverCenterZ + ForestLayout.RiverHalfWidth, "RiverSouthBankZ");
        AssertTrue(ForestLayout.RiverNorthBankZ >= ForestLayout.MaxZ - 1e-5f, "вода не заходит в зону");

        // Центры лагерей внутри игровой зоны.
        foreach (var camp in ForestLayout.Camps)
        {
            AssertTrue(ForestLayout.IsInsidePlayable(camp.X, camp.Z, 0f),
                $"центр лагеря {camp.Id} внутри playable: ({camp.X}, {camp.Z})");
        }
    }

    private static void ForestLayout_SpawnsInsidePlayable()
    {
        var spawns = ForestLayout.EnumerateSpawns().ToList();
        AssertEqual(spawns.Count, 21, "EnumerateSpawns возвращает 21 запись");

        var campIds = new HashSet<string>(ForestLayout.Camps.Select(c => c.Id));
        var archetypeIds = new HashSet<string>(EnemyArchetypes.Regular.Select(a => a.Id));
        foreach (var (campId, x, z, spawn) in spawns)
        {
            AssertTrue(campIds.Contains(campId), $"campId существует: {campId}");
            AssertTrue(archetypeIds.Contains(spawn.ArchetypeId), $"архетип существует: {spawn.ArchetypeId}");
            AssertTrue(ForestLayout.IsInsidePlayable(x, z, 0f),
                $"спавн {campId}/{spawn.ArchetypeId} внутри playable: ({x}, {z})");
        }

        // Все лагеря имеют Camps.Length спавнов суммарно 21 и суммарный XP 688.
        var campSpawnCount = ForestLayout.Camps.ToDictionary(c => c.Id, c => c.Spawns.Length);
        AssertEqual(campSpawnCount.Values.Sum(), 21, "сумма спавнов по лагерям");
        foreach (var camp in ForestLayout.Camps)
            AssertTrue(camp.XpReward > 0, $"{camp.Id}: XpReward > 0");
    }

    private static void ForestLayout_ClampPlayable()
    {
        // Точка внутри не меняется.
        var inside = ForestLayout.ClampPlayable(0f, 0f);
        AssertNear(inside.x, 0f, "внутри: x не меняется");
        AssertNear(inside.z, 0f, "внутри: z не меняется");

        var inside2 = ForestLayout.ClampPlayable(ForestLayout.MinX + 1f, ForestLayout.MaxZ - 1f);
        AssertNear(inside2.x, ForestLayout.MinX + 1f, "внутри: x у левой границы не меняется");
        AssertNear(inside2.z, ForestLayout.MaxZ - 1f, "внутри: z у нижней границы не меняется");

        // Все 4 стороны: точка за границей прижимается к границе.
        var left = ForestLayout.ClampPlayable(ForestLayout.MinX - 10f, 0f);
        AssertNear(left.x, ForestLayout.MinX, "прижим к MinX");
        AssertNear(left.z, 0f, "z не меняется при прижиме к MinX");

        var right = ForestLayout.ClampPlayable(ForestLayout.MaxX + 10f, 0f);
        AssertNear(right.x, ForestLayout.MaxX, "прижим к MaxX");
        AssertNear(right.z, 0f, "z не меняется при прижиме к MaxX");

        var north = ForestLayout.ClampPlayable(0f, ForestLayout.MinZ - 10f);
        AssertNear(north.x, 0f, "x не меняется при прижиме к MinZ");
        AssertNear(north.z, ForestLayout.MinZ, "прижим к MinZ");

        var south = ForestLayout.ClampPlayable(0f, ForestLayout.MaxZ + 10f);
        AssertNear(south.x, 0f, "x не меняется при прижиме к MaxZ");
        AssertNear(south.z, ForestLayout.MaxZ, "прижим к MaxZ");

        var corner = ForestLayout.ClampPlayable(ForestLayout.MinX - 5f, ForestLayout.MaxZ + 5f);
        AssertNear(corner.x, ForestLayout.MinX, "угол: x → MinX");
        AssertNear(corner.z, ForestLayout.MaxZ, "угол: z → MaxZ");
        AssertTrue(ForestLayout.IsInsidePlayable(corner.x, corner.z, 0f), "прижатая точка внутри playable");

        // margin > 0 сужает границы со всех 4 сторон.
        var margin = 2f;
        var mL = ForestLayout.ClampPlayable(ForestLayout.MinX - 5f, 0f, margin);
        AssertNear(mL.x, ForestLayout.MinX + margin, "margin: прижим к MinX+margin");
        var mR = ForestLayout.ClampPlayable(ForestLayout.MaxX + 5f, 0f, margin);
        AssertNear(mR.x, ForestLayout.MaxX - margin, "margin: прижим к MaxX-margin");
        var mN = ForestLayout.ClampPlayable(0f, ForestLayout.MinZ - 5f, margin);
        AssertNear(mN.z, ForestLayout.MinZ + margin, "margin: прижим к MinZ+margin");
        var mS = ForestLayout.ClampPlayable(0f, ForestLayout.MaxZ + 5f, margin);
        AssertNear(mS.z, ForestLayout.MaxZ - margin, "margin: прижим к MaxZ-margin");

        // Точка внутри обычной зоны, но вне суженной margin — тоже прижимается.
        var mInside = ForestLayout.ClampPlayable(ForestLayout.MinX + 1f, ForestLayout.MaxZ - 1f, margin);
        AssertNear(mInside.x, ForestLayout.MinX + margin, "margin сужает левую границу");
        AssertNear(mInside.z, ForestLayout.MaxZ - margin, "margin сужает нижнюю границу");

        // IsInsidePlayable согласован с margin и границами (включительно).
        AssertTrue(ForestLayout.IsInsidePlayable(ForestLayout.MinX, ForestLayout.MinZ, 0f), "MinX/MinZ включительно");
        AssertTrue(ForestLayout.IsInsidePlayable(ForestLayout.MaxX, ForestLayout.MaxZ, 0f), "MaxX/MaxZ включительно");
        AssertFalse(ForestLayout.IsInsidePlayable(ForestLayout.MinX - 0.01f, 0f, 0f), "левее MinX — снаружи");
        AssertFalse(ForestLayout.IsInsidePlayable(ForestLayout.MaxX + 0.01f, 0f, 0f), "правее MaxX — снаружи");
        AssertFalse(ForestLayout.IsInsidePlayable(0f, ForestLayout.MinZ - 0.01f, 0f), "севернее MinZ — снаружи");
        AssertFalse(ForestLayout.IsInsidePlayable(0f, ForestLayout.MaxZ + 0.01f, 0f), "южнее MaxZ — снаружи");

        AssertTrue(ForestLayout.IsInsidePlayable(ForestLayout.MinX + margin, ForestLayout.MinZ + margin, margin),
            "граница с margin включительно");
        AssertTrue(ForestLayout.IsInsidePlayable(ForestLayout.MaxX - margin, ForestLayout.MaxZ - margin, margin),
            "граница с margin включительно (max)");
        AssertFalse(ForestLayout.IsInsidePlayable(ForestLayout.MinX + 1f, 0f, margin), "margin сужает слева");
        AssertFalse(ForestLayout.IsInsidePlayable(ForestLayout.MaxX - 1f, 0f, margin), "margin сужает справа");
        AssertFalse(ForestLayout.IsInsidePlayable(0f, ForestLayout.MinZ + 1f, margin), "margin сужает сверху");
        AssertFalse(ForestLayout.IsInsidePlayable(0f, ForestLayout.MaxZ - 1f, margin), "margin сужает снизу");
    }

    private static void ForestLayout_FortArchitectureAndSpacing()
    {
        // Площадь зоны примерно втрое больше прежней (96×85).
        float area = (ForestLayout.MaxX - ForestLayout.MinX) * (ForestLayout.MaxZ - ForestLayout.MinZ);
        AssertTrue(area >= 96f * 85f * 2.7f, $"площадь зоны ~x3: {area:0}");

        // Лагеря-крепости не налезают друг на друга: между центрами больше двух радиусов частокола с запасом.
        for (int i = 0; i < ForestLayout.Camps.Length; i++)
        {
            for (int j = i + 1; j < ForestLayout.Camps.Length; j++)
            {
                float dx = ForestLayout.Camps[i].X - ForestLayout.Camps[j].X;
                float dz = ForestLayout.Camps[i].Z - ForestLayout.Camps[j].Z;
                float dist = MathF.Sqrt(dx * dx + dz * dz);
                AssertTrue(dist > ForestLayout.PalisadeRadius * 2f + 10f,
                    $"лагеря {i} и {j} разнесены: {dist:0.0} м");
            }
        }

        // У каждого лагеря два пандуса; верх на высоте помоста, низ на земле; ворота смотрят на развилку.
        foreach (var camp in ForestLayout.Camps)
        {
            Vector3 hubDir = new(ForestLayout.HubX - camp.X, 0f, ForestLayout.HubZ - camp.Z);
            hubDir = hubDir.Normalized();
            Vector3 localFwd = new(MathF.Sin(camp.Yaw), 0f, MathF.Cos(camp.Yaw));
            AssertNear(localFwd.Dot(hubDir), 1f, $"{camp.Id}: локальная +Z смотрит на развилку", 1e-4);

            var ramps = ForestLayout.GetCampRamps(camp);
            AssertEqual(ramps.Length, 2, $"{camp.Id}: два пандуса");
            foreach (var ramp in ramps)
            {
                var top = ForestLayout.WorldToCampLocal(camp, ramp.Top);
                var bottom = ForestLayout.WorldToCampLocal(camp, ramp.Bottom);
                AssertNear(top.Y, ForestLayout.DeckTopY, $"{camp.Id}: верх пандуса на высоте помоста", 1e-3);
                AssertNear(bottom.Y, 0f, $"{camp.Id}: низ пандуса на земле", 1e-3);
                AssertNear(top.Z, ForestLayout.RampTopZ, $"{camp.Id}: верх у края помоста", 1e-3);
                AssertNear(bottom.Z, ForestLayout.RampBottomZ, $"{camp.Id}: низ перед помостом", 1e-3);
                AssertNear(MathF.Abs(top.X), ForestLayout.RampCenterX, $"{camp.Id}: пандус по центру ответвления", 1e-3);
            }
        }

        // Часть врагов изначально стоит на верхнем уровне (помост/площадки).
        int elevated = 0;
        foreach (var camp in ForestLayout.Camps)
            foreach (var spawn in camp.Spawns)
                if (spawn.OffsetY > 1f) elevated++;
        AssertEqual(elevated, 6, "врагов на верхнем уровне при спавне");

        var spawns2d = ForestLayout.EnumerateSpawns().ToList();
        var spawns3d = ForestLayout.EnumerateSpawns3D().ToList();
        AssertEqual(spawns3d.Count, 21, "EnumerateSpawns3D: 21");
        for (int i = 0; i < spawns3d.Count; i++)
        {
            AssertNear(spawns3d[i].x, spawns2d[i].x, $"спавн {i}: x совпадает с 2D-вариантом", 1e-3);
            AssertNear(spawns3d[i].z, spawns2d[i].z, $"спавн {i}: z совпадает с 2D-вариантом", 1e-3);
            AssertNear(spawns3d[i].y, spawns3d[i].spawn.OffsetY, $"спавн {i}: высота = OffsetY", 1e-3);
        }
    }

    private static void Terrain_ReliefShapeAndPads()
    {
        // Площадки лагерей и логово выровнены в ноль.
        foreach (var camp in ForestLayout.Camps)
        {
            AssertTrue(MathF.Abs(Terrain.Height(camp.X, camp.Z)) < 0.02f, $"{camp.Id}: центр лагеря на y=0");
            AssertTrue(MathF.Abs(Terrain.Height(camp.X + 12f, camp.Z)) < 0.02f, $"{camp.Id}: площадка в радиусе 12 м плоская");
        }
        AssertTrue(MathF.Abs(Terrain.Height(ForestLayout.SpawnX, ForestLayout.SpawnZ)) < 0.02f, "старт у логова на y=0");
        AssertTrue(MathF.Abs(Terrain.Height(ForestLayout.CaveMouthX, ForestLayout.CaveMouthZ)) < 0.02f, "вход в логово на y=0");

        // Есть выраженные холмы (положительные высоты в свободных зонах).
        float hillA = Terrain.Height(-24f, -58f);
        float hillB = Terrain.Height(26f, -56f);
        float hillC = Terrain.Height(2f, 42f);
        AssertTrue(hillA > 2.0f, $"холм на северо-западе высокий: {hillA:0.00}");
        AssertTrue(hillB > 2.3f, $"холм на северо-востоке высокий: {hillB:0.00}");
        AssertTrue(hillC > 1.8f, $"холм на юге высокий: {hillC:0.00}");

        // Овраги: дно ниже соседних склонов; у концов глубина плавно затухает.
        float eastMid = Terrain.Height(23f, 54f);
        float eastSide = Terrain.Height(36f, 54f);
        AssertTrue(eastSide - eastMid > 1.0f, $"восточный овраг врезан: дно {eastMid:0.00}, склон {eastSide:0.00}");
        float eastStart = Terrain.Height(Terrain.RavineEast[0].x, Terrain.RavineEast[0].z);
        float eastFar = Terrain.Height(Terrain.RavineEast[1].x, Terrain.RavineEast[1].z);
        AssertTrue(eastStart > eastFar, $"овраг плавно начинается: начало {eastStart:0.00} > середина {eastFar:0.00}");
        float westMid = Terrain.Height(-42f, -3f);
        float westSide = Terrain.Height(-42f, 10f);
        AssertTrue(westSide - westMid > 0.8f, $"западный овраг врезан: дно {westMid:0.00}, склон {westSide:0.00}");

        // Река: русло ниже уровня воды, за рекой лес слегка поднят.
        AssertTrue(Terrain.Height(0f, ForestLayout.RiverCenterZ) < Terrain.WaterY - 0.3f, "русло реки ниже уровня воды");
        AssertTrue(Terrain.Height(0f, ForestLayout.RiverSouthBankZ + 18f) > Terrain.WaterY + 0.4f, "лес за рекой поднят над водой");

        // Рельеф конечен и в разумных пределах по всей карте.
        float minH = float.MaxValue, maxH = float.MinValue;
        for (float x = -95f; x <= 95f; x += 7.5f)
        {
            for (float z = -88f; z <= 122f; z += 7.5f)
            {
                float h = Terrain.Height(x, z);
                AssertFalse(float.IsNaN(h) || float.IsInfinity(h), $"Height({x},{z}) конечна");
                if (h < minH) minH = h;
                if (h > maxH) maxH = h;
            }
        }
        AssertTrue(minH > -3.0f, $"минимальная высота > -3: {minH:0.00}");
        AssertTrue(maxH < 7.0f, $"максимальная высота < 7: {maxH:0.00}");
    }

    // ---------- 9. AbilityDefs ----------

    private static void AbilityDefs_AllValidAndUnique()
    {
        AssertEqual(AbilityDefs.All.Length, 8, "All.Length");
        AssertEqual(AbilityDefs.All.Select(a => a.Id).Distinct().Count(), 8, "Id уникальны");

        foreach (var a in AbilityDefs.All)
        {
            AssertFalse(string.IsNullOrWhiteSpace(a.Id), "Id непустой");
            AssertFalse(string.IsNullOrWhiteSpace(a.Name), $"{a.Id}: Name");
            AssertTrue(a.FocusCost > 0, $"{a.Id}: FocusCost > 0");
            AssertTrue(a.Cooldown > 0, $"{a.Id}: Cooldown > 0");
            AssertTrue(ReferenceEquals(AbilityDefs.Get(a.Id), a), $"{a.Id}: Get возвращает тот же деф");
        }
    }

    private static void AbilityDefs_SpecificValues()
    {
        var fb = AbilityDefs.FireBolt;
        AssertEqual(fb.Id, "fire_bolt", "FireBolt.Id");
        AssertNear(fb.FocusCost, 15, "FireBolt.FocusCost");
        AssertNear(fb.Cooldown, 1.2, "FireBolt.Cooldown");
        AssertNear(fb.BaseDamage, 18, "FireBolt.BaseDamage");
        AssertEqual(fb.Kind, AbilityKind.Projectile, "FireBolt.Kind");

        var sb = AbilityDefs.SpiritBolt;
        AssertEqual(sb.Id, "spirit_bolt", "SpiritBolt.Id");
        AssertNear(sb.FocusCost, 12, "SpiritBolt.FocusCost");
        AssertNear(sb.Cooldown, 1.5, "SpiritBolt.Cooldown");
        AssertNear(sb.BaseDamage, 12, "SpiritBolt.BaseDamage");

        var fr = AbilityDefs.FireRune;
        AssertEqual(fr.Id, "fire_rune", "FireRune.Id");
        AssertNear(fr.FocusCost, 30, "FireRune.FocusCost");
        AssertNear(fr.Cooldown, 14, "FireRune.Cooldown");
        AssertNear(fr.BaseDamage, 45, "FireRune.BaseDamage");

        var sg = AbilityDefs.SpiritGuardian;
        AssertEqual(sg.Id, "spirit_guardian", "SpiritGuardian.Id");
        AssertNear(sg.FocusCost, 30, "SpiritGuardian.FocusCost");
        AssertNear(sg.Cooldown, 20, "SpiritGuardian.Cooldown");
        AssertNear(sg.BaseDamage, 10, "SpiritGuardian.BaseDamage");

        AssertTrue(ReferenceEquals(AbilityDefs.Get("fire_bolt"), AbilityDefs.FireBolt), "Get(fire_bolt)");
        AssertTrue(ReferenceEquals(AbilityDefs.Get("fire_rune"), AbilityDefs.FireRune), "Get(fire_rune)");
    }
}
