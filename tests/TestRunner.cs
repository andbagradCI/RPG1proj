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
        Run("PassiveTreeDefinition.IntersectionComposition", PassiveTreeDefinition_IntersectionComposition);
        Run("PassiveTreeDefinition.FinalAbilities", PassiveTreeDefinition_FinalAbilities);
        Run("PassiveTreeDefinition.CenterAndPrereqs", PassiveTreeDefinition_CenterAndPrereqs);

        // 5. PassiveTreeState / PassiveTreeRules
        Run("PassiveTreeState.NoPointsBlocksEverything", PassiveTreeState_NoPointsBlocksEverything);
        Run("PassiveTreeState.PrereqCenterAndUnknownBlocked", PassiveTreeState_PrereqCenterAndUnknownBlocked);
        Run("PassiveTreeState.FullStrengthRayBuild", PassiveTreeState_FullStrengthRayBuild);
        Run("PassiveTreeState.IntersectionGate", PassiveTreeState_IntersectionGate);
        Run("PassiveTreeState.IntersectionAllocateAndEffects", PassiveTreeState_IntersectionAllocateAndEffects);
        Run("PassiveTreeState.IntersectionFullScore", PassiveTreeState_IntersectionFullScore);
        Run("PassiveTreeState.DeallocateRules", PassiveTreeState_DeallocateRules);
        Run("PassiveTreeState.DeallocateGateProtected", PassiveTreeState_DeallocateGateProtected);
        Run("PassiveTreeState.DeallocateFinalLeaf", PassiveTreeState_DeallocateFinalLeaf);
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

        // 8. ForestLayout
        Run("ForestLayout.CampsAndTotals", ForestLayout_CampsAndTotals);
        Run("ForestLayout.SpawnsWithinZoneRadius", ForestLayout_SpawnsWithinZoneRadius);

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

    private static string RayId(StatType stat, int pos) => $"{stat.ToString().ToLowerInvariant()}_{pos}";

    private static void MustAllocate(PassiveTreeState state, string id)
    {
        if (!state.CanAllocate(id))
            throw new InvalidOperationException($"Ожидалась доступность {id}, причина: {state.GetBlockReason(id)}");
        if (!state.Allocate(id))
            throw new InvalidOperationException($"Allocate({id}) вернул false");
    }

    private static void AllocateRay(PassiveTreeState state, StatType stat, int count)
    {
        for (int pos = 1; pos <= count; pos++)
            MustAllocate(state, RayId(stat, pos));
    }

    private static void AllocateIntersection(PassiveTreeState state, int index)
    {
        for (int pos = 1; pos <= PassiveTreeDefinition.IntersectionNodes; pos++)
            MustAllocate(state, $"inter_{index}_{pos}");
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
            var rayNodes = Enumerable.Range(1, PassiveTreeDefinition.RayNodes)
                .Select(pos => PassiveTreeDefinition.Get(RayId(stat, pos)))
                .ToList();

            AssertEqual(rayNodes.Count, 12, $"{stat}: 12 нод");
            for (int i = 0; i < rayNodes.Count; i++)
            {
                var node = rayNodes[i];
                int pos = i + 1;
                AssertEqual(node.Position, pos, $"{node.Id} Position");
                AssertEqual(node.Branch, stat, $"{node.Id} Branch");
                AssertEqual(node.RayIndex, Array.IndexOf(StatInfo.Order, stat), $"{node.Id} RayIndex");
                AssertEqual(node.IntersectionIndex, -1, $"{node.Id} IntersectionIndex");

                if (pos == 12)
                    AssertEqual(node.Kind, TreeNodeKind.Final, $"{node.Id} Final");
                else if (pos == 4 || pos == 8 || pos == 11)
                    AssertEqual(node.Kind, TreeNodeKind.Medium, $"{node.Id} Medium pos {pos}");
                else
                    AssertEqual(node.Kind, TreeNodeKind.Small, $"{node.Id} Small pos {pos}");
            }

            AssertEqual(rayNodes.Count(n => n.Kind == TreeNodeKind.Small), 8, $"{stat}: 8 Small");
            AssertEqual(rayNodes.Count(n => n.Kind == TreeNodeKind.Medium), 3, $"{stat}: 3 Medium");
            AssertEqual(rayNodes.Count(n => n.Kind == TreeNodeKind.Final), 1, $"{stat}: 1 Final");
            AssertEqual(rayNodes.Single(n => n.Kind == TreeNodeKind.Final).Position, 12, $"{stat}: Final pos 12");
            AssertEqual(string.Join(",", rayNodes.Where(n => n.Kind == TreeNodeKind.Medium).Select(n => n.Position)),
                "4,8,11", $"{stat}: Medium positions");
        }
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
            AssertEqual(nodes[2].Position, 3, $"inter_{i}_3 position");

            AssertEqual(nodes[0].PrereqId, null, $"inter_{i}_1 prereq null");
            AssertEqual(nodes[1].PrereqId, $"inter_{i}_1", $"inter_{i}_2 prereq");
            AssertEqual(nodes[2].PrereqId, $"inter_{i}_2", $"inter_{i}_3 prereq");

            foreach (var node in nodes)
            {
                AssertEqual(node.IntersectionIndex, i, $"{node.Id} IntersectionIndex");
                AssertEqual(node.RayIndex, -1, $"{node.Id} RayIndex");
                AssertEqual(node.Branch, StatInfo.Order[i], $"{node.Id} Branch");
                AssertEqual(node.SecondaryBranch, StatInfo.Order[(i + 1) % 6], $"{node.Id} SecondaryBranch");
            }

            AssertEqual(nodes[2].EffectId, $"inter_{i}", $"inter_{i}_3 EffectId");
            AssertEqual(PassiveTreeDefinition.IntersectionIds.Count(id => id.StartsWith($"inter_{i}_")), 3, $"IntersectionIds[{i}]");
        }

        AssertEqual(PassiveTreeDefinition.IntersectionStat(0), (StatType?)StatType.Endurance, "IntersectionStat(0)");
        AssertEqual(PassiveTreeDefinition.IntersectionSecondaryStat(0), (StatType?)StatType.Strength, "IntersectionSecondaryStat(0)");
        AssertEqual(PassiveTreeDefinition.IntersectionStat(5), (StatType?)StatType.Wisdom, "IntersectionStat(5)");
        AssertEqual(PassiveTreeDefinition.IntersectionSecondaryStat(5), (StatType?)StatType.Endurance, "IntersectionSecondaryStat(5)");
        AssertEqual(PassiveTreeDefinition.IntersectionStat(-1), null, "IntersectionStat(-1)");
        AssertEqual(PassiveTreeDefinition.IntersectionStat(6), null, "IntersectionStat(6)");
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
            AssertEqual(final.PrereqId, RayId(final.Branch, 11), $"{final.Id}: prereq — предыдущая нода");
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
        AssertEqual(center.PrereqId, null, "center prereq null");
        AssertEqual(center.Position, 0, "center position");
        AssertEqual(center.Cost, 1, "Cost = 1 (центр не тратит очки по правилам)");

        foreach (StatType stat in StatInfo.Order)
        {
            var first = PassiveTreeDefinition.Get(RayId(stat, 1));
            AssertEqual(first.PrereqId, PassiveTreeDefinition.CenterId, $"{first.Id}: prereq == center");
            var second = PassiveTreeDefinition.Get(RayId(stat, 2));
            AssertEqual(second.PrereqId, RayId(stat, 1), $"{second.Id}: prereq == {RayId(stat, 1)}");
            var last = PassiveTreeDefinition.Get(RayId(stat, 12));
            AssertEqual(last.PrereqId, RayId(stat, 11), $"{last.Id}: prereq == {RayId(stat, 11)}");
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

        state.SetTotalPoints(-5);
        AssertEqual(state.TotalPoints, 0, "SetTotalPoints(-5) → 0");
        AssertEqual(state.Available, 0, "Available 0 после отрицательного total");
    }

    private static void PassiveTreeState_PrereqCenterAndUnknownBlocked()
    {
        var state = StateWithPoints(19);

        AssertFalse(state.CanAllocate("strength_2"), "strength_2 до strength_1 недоступна");
        AssertNotNull(state.GetBlockReason("strength_2"), "strength_2 block reason");
        AssertFalse(state.Allocate("strength_2"), "Allocate(strength_2) false");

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

        MustAllocate(state, "strength_1");
        AssertEqual(state.Spent, 1, "Spent 1");
        AssertEqual(state.Available, 18, "Available 18");
        AssertFalse(state.CanAllocate("strength_1"), "нельзя взять повторно");
        AssertTrue(state.GetBlockReason("strength_1").Contains("Уже"), "причина — уже взято");
        AssertFalse(state.Allocate("strength_1"), "повторный Allocate false");
        MustAllocate(state, "strength_2");
        AssertEqual(state.Spent, 2, "Spent 2");
        MustAllocate(state, "strength_3");
        AssertEqual(state.Spent, 3, "Spent 3");
    }

    private static void PassiveTreeState_FullStrengthRayBuild()
    {
        var state = StateWithPoints(19);
        AllocateRay(state, StatType.Strength, 12);

        AssertEqual(state.Spent, 12, "Spent 12");
        AssertEqual(state.Available, 7, "Available 7");
        AssertEqual(state.RayPoints(1), 12, "RayPoints(1) = 12");
        AssertEqual(state.RayPoints(2), 0, "RayPoints(2) = 0");
        AssertFalse(state.GateSatisfied(0), "GateSatisfied(0) false");
        AssertFalse(state.GateSatisfied(1), "GateSatisfied(1) false");

        var build = PassiveTreeRules.Build(state);
        AssertContains(build.Abilities, "shockwave", "Abilities содержит shockwave");
        AssertEqual(build.Abilities.Count, 1, "одна финальная способность");
        AssertContains(build.Effects, "final_str", "Effects содержит final_str");
        AssertContains(build.Effects, "str_heavy_paw", "Effects содержит str_heavy_paw");
        AssertContains(build.Effects, "str_crusher", "Effects содержит str_crusher");
        AssertContains(build.Effects, "str_rage", "Effects содержит str_rage");
        AssertEqual(build.Effects.Count, 4, "4 эффекта луча Силы");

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

        AssertEqual(build.Derived.MaxHealth, 176, "Derived.MaxHealth");
        AssertNear(build.Derived.MeleeDamage, 27.28, "Derived.MeleeDamage");
        AssertNear(build.Derived.MaxFocus, 48.0, "Derived.MaxFocus");
        AssertNear(build.Derived.MagicResist, 0.045, "Derived.MagicResist");
        AssertEqual(build.Derived.Stats, build.Stats, "Derived.Stats — тот же блок");
    }

    private static void PassiveTreeState_IntersectionGate()
    {
        var state = StateWithPoints(19);
        AllocateRay(state, StatType.Strength, 4);
        AllocateRay(state, StatType.Agility, 3);

        AssertFalse(state.GateSatisfied(1), "при 3 в Ловкости гейт не пройден");
        AssertNotNull(state.GetBlockReason("inter_1_1"), "inter_1_1 заблокирована");
        AssertFalse(state.CanAllocate("inter_1_1"), "CanAllocate(inter_1_1) false");
        AssertFalse(state.Allocate("inter_1_1"), "Allocate(inter_1_1) false");
        AssertEqual(state.RayPoints(1), 4, "RayPoints(1)=4");
        AssertEqual(state.RayPoints(2), 3, "RayPoints(2)=3");
        AssertEqual(state.Spent, 7, "Spent 7");

        MustAllocate(state, "agility_4");
        AssertTrue(state.GateSatisfied(1), "после 4-й ноды в Ловкости гейт пройден");
        AssertNull(state.GetBlockReason("inter_1_1"), "inter_1_1 доступна");
        AssertTrue(state.CanAllocate("inter_1_1"), "CanAllocate(inter_1_1) true");
        AssertEqual(state.Spent, 8, "Spent 8");

        // При этом гейт inter_0 (Endurance+Strength) всё ещё не выполнен.
        AssertFalse(state.GateSatisfied(0), "GateSatisfied(0) false");
    }

    private static void PassiveTreeState_IntersectionAllocateAndEffects()
    {
        // 4 ноды Силы (3 малых + Medium на поз.4) + 4 ноды Ловкости (3 малых + Medium) + 3 ноды inter_1.
        var state = StateWithPoints(19);
        AllocateRay(state, StatType.Strength, 4);
        AllocateRay(state, StatType.Agility, 4);
        AllocateIntersection(state, 1);

        AssertEqual(state.Spent, 11, "Spent = 4+4+3");
        AssertEqual(state.Available, 8, "Available = 19-11");
        AssertEqual(state.RayPoints(1), 4, "RayPoints(1)=4");
        AssertEqual(state.RayPoints(2), 4, "RayPoints(2)=4");

        var build = PassiveTreeRules.Build(state);
        AssertContains(build.Effects, "inter_1", "Effects содержит inter_1");
        AssertContains(build.Effects, "str_heavy_paw", "Effects содержит str_heavy_paw");
        AssertContains(build.Effects, "agi_quick_step", "Effects содержит agi_quick_step");
        // Strength: 5 + 3 малых (поз.1,2,3) + 2 малых пересечения = 10.
        AssertEqual(build.Stats.Strength, 10, "Stats.Strength = 5+3+2");
        // Agility: 5 + 3 малых (поз.1,2,3) + 2 малых пересечения = 10.
        AssertEqual(build.Stats.Agility, 10, "Stats.Agility = 5+3+2");
        AssertEqual(build.Stats.Endurance, 5, "Endurance не меняется");
        AssertNear(build.Mods.PostDodgeDamageBonus, 0.3, "PostDodgeDamageBonus от inter_1");
        AssertNear(build.Mods.StaggerPowerMult, 1.3, "StaggerPowerMult от str_heavy_paw");
        AssertNear(build.Mods.MoveSpeedMult, 1.1, "MoveSpeedMult от agi_quick_step");
        AssertFalse(build.Abilities.Contains("shockwave"), "финал Силы не взят");
        AssertNear(build.Derived.MeleeDamage, 22 * (1 + 0.03 * 5), "Derived.MeleeDamage при Strength=10");
    }

    private static void PassiveTreeState_IntersectionFullScore()
    {
        // Полный луч Силы (12) + 4 в Ловкость + 3 пересечения = 19 очков.
        var state = StateWithPoints(19);
        AllocateRay(state, StatType.Strength, 12);
        AllocateRay(state, StatType.Agility, 4);
        AssertTrue(state.GateSatisfied(1), "гейт inter_1 пройден");
        AllocateIntersection(state, 1);

        AssertEqual(state.Spent, 19, "Spent = 12+4+3 = 19");
        AssertEqual(state.Available, 0, "Available = 0");
        AssertFalse(state.CanAllocate("agility_5"), "нет очков — agility_5 недоступна");
        AssertEqual(state.GetBlockReason("agility_5"), "Нет свободных очков", "причина — нет очков");
        AssertFalse(state.Allocate("endurance_1"), "Allocate при Available=0 false");

        var build = PassiveTreeRules.Build(state);
        AssertContains(build.Effects, "inter_1", "Effects содержит inter_1");
        AssertContains(build.Effects, "final_str", "Effects содержит final_str");
        AssertContains(build.Abilities, "shockwave", "Abilities содержит shockwave");
        // Strength = 5 + 8 малых луча + 2 малых пересечения = 15.
        AssertEqual(build.Stats.Strength, 15, "Stats.Strength = 5+8+2");
        // Agility = 5 + 3 малых (поз.1-3, поз.4 Medium) + 2 малых пересечения = 10.
        AssertEqual(build.Stats.Agility, 10, "Stats.Agility = 5+3+2");
        AssertNear(build.Mods.PostDodgeDamageBonus, 0.3, "PostDodgeDamageBonus");
        AssertNear(build.Mods.StaggerPowerMult, 1.3, "StaggerPowerMult");
        AssertNear(build.Mods.GuardBreakBonus, 0.3, "GuardBreakBonus");
        AssertNear(build.Mods.LowHpDamageBonus, 0.25, "LowHpDamageBonus");
        AssertNear(build.Mods.MoveSpeedMult, 1.1, "MoveSpeedMult");
        AssertNear(build.Derived.MeleeDamage, 22 * (1 + 0.03 * 10), "Derived.MeleeDamage при Strength=15");
        AssertNear(build.Derived.MoveSpeed, 5.2 * (1 + 0.02 * 5) * 1.1, "Derived.MoveSpeed");
        AssertNear(build.Derived.AttackSpeedMult, 1 + 0.006 * 5, "Derived.AttackSpeedMult");
    }

    private static void PassiveTreeState_DeallocateRules()
    {
        var state = StateWithPoints(19);
        AllocateRay(state, StatType.Strength, 4);

        AssertFalse(state.CanDeallocate("strength_1"), "strength_1 нельзя убрать, пока есть следующие ноды");
        AssertFalse(state.CanDeallocate("strength_2"), "strength_2 нельзя убрать (зависит strength_3)");
        AssertFalse(state.CanDeallocate("strength_3"), "strength_3 нельзя убрать (зависит strength_4)");
        AssertTrue(state.CanDeallocate("strength_4"), "strength_4 — лист, можно убрать");
        AssertFalse(state.CanDeallocate("strength_5"), "strength_5 не взята");
        AssertFalse(state.CanDeallocate(PassiveTreeDefinition.CenterId), "центр нельзя убрать");
        AssertFalse(state.CanDeallocate("unknown"), "неизвестная нельзя убрать");
        AssertFalse(state.Deallocate("strength_1"), "Deallocate(strength_1) false");

        int availableBefore = state.Available;
        AssertTrue(state.Deallocate("strength_4"), "Deallocate(strength_4) true");
        AssertEqual(state.Spent, 3, "Spent 3 после удаления");
        AssertEqual(state.Available, availableBefore + 1, "Available + 1");
        AssertFalse(state.IsAllocated("strength_4"), "strength_4 больше не взята");
        AssertTrue(state.CanDeallocate("strength_3"), "strength_3 теперь лист");
        AssertFalse(state.CanDeallocate("strength_1"), "strength_1 всё ещё нельзя");
        AssertTrue(state.IsAllocated(PassiveTreeDefinition.CenterId), "центр остаётся открытым");

        // После удаления можно снова взять strength_4.
        MustAllocate(state, "strength_4");
        AssertEqual(state.Spent, 4, "Spent 4 после повторного взятия");
    }

    private static void PassiveTreeState_DeallocateGateProtected()
    {
        var state = StateWithPoints(19);
        AllocateRay(state, StatType.Strength, 4);
        AllocateRay(state, StatType.Agility, 4);
        AllocateIntersection(state, 1);
        AssertEqual(state.Spent, 11, "Spent 11");
        int availableBefore = state.Available;

        AssertFalse(state.CanDeallocate("strength_4"), "strength_4 держит гейт inter_1");
        AssertFalse(state.CanDeallocate("agility_4"), "agility_4 держит гейт inter_1");
        AssertFalse(state.CanDeallocate("strength_3"), "strength_3 держит цепочку до strength_4");
        AssertFalse(state.CanDeallocate("inter_1_1"), "inter_1_1 держит цепочку пересечения");
        AssertFalse(state.CanDeallocate("inter_1_2"), "inter_1_2 держит inter_1_3");
        AssertTrue(state.CanDeallocate("inter_1_3"), "inter_1_3 — лист");

        AssertTrue(state.Deallocate("inter_1_3"), "Deallocate(inter_1_3)");
        AssertEqual(state.Spent, 10, "Spent 10");
        AssertEqual(state.Available, availableBefore + 1, "Available + 1");
        AssertTrue(state.CanDeallocate("inter_1_2"), "inter_1_2 теперь лист");
        AssertFalse(state.CanDeallocate("inter_1_1"), "inter_1_1 ещё держит inter_1_2");
        AssertFalse(state.CanDeallocate("strength_4"), "гейт всё ещё держится inter_1_1");

        AssertTrue(state.Deallocate("inter_1_2"), "Deallocate(inter_1_2)");
        AssertTrue(state.Deallocate("inter_1_1"), "Deallocate(inter_1_1)");
        AssertEqual(state.Spent, 8, "Spent 8 (4+4)");
        AssertTrue(state.CanDeallocate("strength_4"), "без пересечения strength_4 — лист");
        AssertTrue(state.CanDeallocate("agility_4"), "без пересечения agility_4 — лист");
        AssertFalse(state.CanDeallocate("strength_1"), "strength_1 всё ещё не лист");
        AssertFalse(state.CanDeallocate("agility_1"), "agility_1 всё ещё не лист");
    }

    private static void PassiveTreeState_DeallocateFinalLeaf()
    {
        var state = StateWithPoints(19);
        AllocateRay(state, StatType.Strength, 12);
        AssertEqual(state.Available, 7, "Available 7");

        AssertFalse(state.CanDeallocate("strength_1"), "strength_1 не лист");
        AssertFalse(state.CanDeallocate("strength_11"), "strength_11 держит final");
        AssertTrue(state.CanDeallocate("strength_12"), "final — лист");

        int availableBefore = state.Available;
        AssertTrue(state.Deallocate("strength_12"), "Deallocate(final)");
        AssertEqual(state.Available, availableBefore + 1, "Available + 1");
        AssertEqual(state.Spent, 11, "Spent 11");
        AssertTrue(state.CanDeallocate("strength_11"), "strength_11 теперь лист");

        var build = PassiveTreeRules.Build(state);
        AssertFalse(build.Effects.Contains("final_str"), "final_str удалён");
        AssertFalse(build.Abilities.Contains("shockwave"), "shockwave удалена");
        AssertEqual(build.Abilities.Count, 0, "способностей нет");
        AssertNear(build.Mods.StaggerPowerMult, 1.3, "эффект Medium остался");
    }

    private static void PassiveTreeState_Respec()
    {
        var state = StateWithPoints(19);
        AllocateRay(state, StatType.Strength, 12);
        AssertEqual(state.Spent, 12, "Spent 12");

        int refunded = state.Respec();
        AssertEqual(refunded, 12, "Respec вернул 12");
        AssertEqual(state.Spent, 0, "Spent 0");
        AssertEqual(state.Available, 19, "Available 19");
        AssertEqual(state.Allocated.Count, 0, "Allocated пуст");
        AssertEqual(state.TotalPoints, 19, "TotalPoints сохранён");
        AssertTrue(state.IsAllocated(PassiveTreeDefinition.CenterId), "центр остаётся открытым");
        AssertFalse(state.CanAllocate("strength_2"), "после Respec нужно снова качать с начала");
        AssertTrue(state.CanAllocate("strength_1"), "strength_1 снова доступна");
        MustAllocate(state, "strength_1");

        var state2 = new PassiveTreeState();
        AssertEqual(state2.Respec(), 0, "Respec пустого состояния возвращает 0");
        AssertEqual(state2.TotalPoints, 0, "Respec не меняет TotalPoints");
    }

    private static void PassiveTreeState_LoadAllocatedRestoresSnapshot()
    {
        var state = StateWithPoints(19);
        AllocateRay(state, StatType.Strength, 12);
        AllocateRay(state, StatType.Agility, 4);
        AllocateIntersection(state, 1);
        AssertEqual(state.Spent, 19, "исходный Spent 19");
        var snapshot = state.Snapshot();
        AssertEqual(snapshot.Count, 19, "snapshot 19");

        int refunded = state.Respec();
        AssertEqual(refunded, 19, "Respec 19");
        AssertEqual(state.Spent, 0, "после Respec пусто");

        state.LoadAllocated(snapshot);
        AssertEqual(state.Spent, 19, "LoadAllocated восстановил 19");
        AssertEqual(state.Available, 0, "Available 0");
        foreach (string id in snapshot)
            AssertTrue(state.IsAllocated(id), $"восстановлена {id}");
        AssertTrue(state.IsAllocated("strength_12"), "strength_12 восстановлена");
        AssertTrue(state.IsAllocated("inter_1_3"), "inter_1_3 восстановлена");
        AssertFalse(state.Allocated.Contains(PassiveTreeDefinition.CenterId), "центр не хранится в Allocated");
        AssertTrue(state.IsAllocated(PassiveTreeDefinition.CenterId), "центр доступен как открытый");

        var build = PassiveTreeRules.Build(state);
        AssertContains(build.Abilities, "shockwave", "Abilities содержит shockwave");
        AssertContains(build.Effects, "inter_1", "Effects содержит inter_1");
        AssertEqual(build.Stats.Strength, 15, "Stats.Strength восстановлен");
        AssertEqual(build.Stats.Agility, 10, "Stats.Agility восстановлен");
    }

    private static void PassiveTreeState_LoadAllocatedFiltersInvalid()
    {
        var state = StateWithPoints(19);
        state.LoadAllocated(new[] { "strength_1", "strength_2", "strength_3" });
        AssertEqual(state.Spent, 3, "валидные 3 ноды загружены");

        // Чужие/невалидные id, центр и null отбрасываются; порядок нод в сохранении не важен —
        // strength_4 загружается, даже если в списке она стоит раньше strength_3.
        state.LoadAllocated(new string[]
        {
            null, "", "center", "bogus", "strength_1", "strength_2", "strength_4", "strength_3",
        });
        AssertEqual(state.Spent, 4, "загружены 4 валидные ноды цепочки");
        AssertTrue(state.IsAllocated("strength_1"), "strength_1");
        AssertTrue(state.IsAllocated("strength_2"), "strength_2");
        AssertTrue(state.IsAllocated("strength_3"), "strength_3");
        AssertTrue(state.IsAllocated("strength_4"), "strength_4 загружена несмотря на порядок");
        AssertFalse(state.Allocated.Contains("center"), "center не попал в Allocated");
        AssertFalse(state.Allocated.Contains("bogus"), "bogus не попал");
        AssertFalse(state.Allocated.Contains(""), "пустой id не попал");

        state.LoadAllocated(null);
        AssertEqual(state.Spent, 0, "LoadAllocated(null) очищает");
        AssertEqual(state.TotalPoints, 19, "TotalPoints не меняется");
    }

    private static void PassiveTreeState_LoadAllocatedGateRollback()
    {
        var state = StateWithPoints(19);
        // inter_1_1 без 4 очков в Ловкости: нода пересечения отбрасывается, валидная часть цепочки Силы остаётся.
        state.LoadAllocated(new[] { "strength_1", "strength_2", "strength_3", "strength_4", "inter_1_1" });
        AssertEqual(state.Spent, 4, "загружена только валидная часть (4 ноды Силы)");
        AssertTrue(state.IsAllocated("strength_1"), "strength_1 загружена");
        AssertFalse(state.IsAllocated("inter_1_1"), "inter_1_1 отброшена (гейт не выполнен)");

        // Валидный набор с гейтом загружается.
        state.LoadAllocated(new[]
        {
            "strength_1", "strength_2", "strength_3", "strength_4",
            "agility_1", "agility_2", "agility_3", "agility_4",
            "inter_1_1", "inter_1_2", "inter_1_3",
        });
        AssertEqual(state.Spent, 11, "валидный набор с пересечением загружен");
        AssertTrue(state.IsAllocated("inter_1_3"), "inter_1_3 загружена");
    }

    private static void PassiveTreeState_LoadAllocatedPointLimit()
    {
        var state = StateWithPoints(3);
        state.LoadAllocated(new[] { "strength_1", "strength_2", "strength_3", "strength_4", "strength_5" });
        AssertEqual(state.Spent, 3, "загружено не больше TotalPoints");
        AssertEqual(state.Available, 0, "Available 0");
        AssertTrue(state.IsAllocated("strength_3"), "strength_3 загружена");
        AssertFalse(state.IsAllocated("strength_4"), "strength_4 отброшена лимитом");
    }

    private static void PassiveTreeState_FullIntellectRay()
    {
        var state = StateWithPoints(19);
        AllocateRay(state, StatType.Intellect, 12);
        AssertEqual(state.Spent, 12, "Spent 12");
        AssertEqual(state.Available, 7, "Available 7");

        var build = PassiveTreeRules.Build(state);
        AssertContains(build.Abilities, "fire_rune", "Abilities содержит fire_rune");
        AssertEqual(build.Abilities.Count, 1, "одна способность");
        AssertContains(build.Effects, "final_int", "Effects final_int");
        AssertContains(build.Effects, "int_analysis", "Effects int_analysis");
        AssertContains(build.Effects, "int_rune_power", "Effects int_rune_power");
        AssertContains(build.Effects, "int_barrier", "Effects int_barrier");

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
        AssertNear(build.Derived.SpellPower, 1 + 0.05 * (11 - 3), "Derived.SpellPower");
        AssertNear(build.Derived.MagicResist, 0.015 * 3 + 0.1, "Derived.MagicResist");
        AssertNear(build.Derived.FocusRegen, 6 + 0.3 * 3, "Derived.FocusRegen");
    }

    private static void PassiveTreeState_FullWisdomRay()
    {
        var state = StateWithPoints(19);
        AllocateRay(state, StatType.Wisdom, 12);
        AssertEqual(state.Spent, 12, "Spent 12");
        AssertEqual(state.Available, 7, "Available 7");

        var build = PassiveTreeRules.Build(state);
        AssertContains(build.Abilities, "spirit_guardian", "Abilities содержит spirit_guardian");
        AssertEqual(build.Abilities.Count, 1, "одна способность");
        AssertContains(build.Effects, "final_wis", "Effects final_wis");
        AssertContains(build.Effects, "wis_foresight", "Effects wis_foresight");
        AssertContains(build.Effects, "wis_spirit_reserve", "Effects wis_spirit_reserve");
        AssertContains(build.Effects, "wis_fortitude", "Effects wis_fortitude");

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
        AllocateRay(state, StatType.Agility, 12);

        var build = PassiveTreeRules.Build(state);
        AssertContains(build.Abilities, "feral_leap", "Abilities содержит feral_leap");
        AssertContains(build.Effects, "final_agi", "Effects final_agi");
        AssertContains(build.Effects, "agi_quick_step", "Effects agi_quick_step");
        AssertContains(build.Effects, "agi_evasion", "Effects agi_evasion");
        AssertContains(build.Effects, "agi_inertia", "Effects agi_inertia");
        AssertNear(build.Mods.MoveSpeedMult, 1.1, "MoveSpeedMult");
        AssertNear(build.Mods.DodgeCooldownMult, 0.75, "DodgeCooldownMult");
        AssertNear(build.Mods.PostDodgeDamageBonus, 0.3, "PostDodgeDamageBonus");
        AssertEqual(build.Stats.Agility, 13, "Stats.Agility = 5+8");
        AssertNear(build.Derived.MoveSpeed, Math.Round(5.2 * (1 + 0.02 * 8) * 1.1, 3), "Derived.MoveSpeed");
        AssertNear(build.Derived.AttackSpeedMult, 1 + 0.006 * 8, "Derived.AttackSpeedMult");
    }

    private static void PassiveTreeState_FullEnduranceRay()
    {
        var state = StateWithPoints(19);
        AllocateRay(state, StatType.Endurance, 12);

        var build = PassiveTreeRules.Build(state);
        AssertContains(build.Abilities, "devour", "Abilities содержит devour");
        AssertContains(build.Effects, "final_end", "Effects final_end");
        AssertNear(build.Mods.DamageTakenMult, 0.9, "DamageTakenMult");
        AssertNear(build.Mods.StaminaRegenMult, 1.3, "StaminaRegenMult");
        AssertNear(build.Mods.HealingMult, 1.3, "HealingMult");
        AssertEqual(build.Stats.Endurance, 13, "Stats.Endurance = 5+8");
        AssertEqual(build.Derived.MaxHealth, 100 + 10 * 13 + 2 * 5, "Derived.MaxHealth");
    }

    private static void PassiveTreeState_FullDexterityRay()
    {
        var state = StateWithPoints(19);
        AllocateRay(state, StatType.Dexterity, 12);

        var build = PassiveTreeRules.Build(state);
        AssertContains(build.Abilities, "flurry", "Abilities содержит flurry");
        AssertContains(build.Effects, "final_dex", "Effects final_dex");
        AssertNear(build.Mods.BlockStaminaMult, 0.7, "BlockStaminaMult");
        AssertTrue(build.Mods.UnlockParry, "UnlockParry");
        AssertNear(build.Mods.ParryWindowBonus, 0.08, "ParryWindowBonus");
        AssertTrue(build.Mods.UnlockProjectileBlock, "UnlockProjectileBlock");
        AssertEqual(build.Stats.Dexterity, 13, "Stats.Dexterity = 5+8");
        AssertNear(build.Derived.AttackSpeedMult, 1 + 0.02 * 8, "Derived.AttackSpeedMult");
    }

    private static void PassiveTreeState_EnduranceMediums()
    {
        var s4 = StateWithPoints(19);
        AllocateRay(s4, StatType.Endurance, 4);
        var b4 = PassiveTreeRules.Build(s4);
        AssertContains(b4.Effects, "end_thick_hide", "end_thick_hide");
        AssertNear(b4.Mods.DamageTakenMult, 0.9, "DamageTakenMult 0.9");
        AssertEqual(b4.Stats.Endurance, 8, "Endurance = 5+3 (поз.4 — Medium)");
        AssertNear(b4.Mods.StaminaRegenMult, 1.0, "StaminaRegenMult без изменений");

        var s8 = StateWithPoints(19);
        AllocateRay(s8, StatType.Endurance, 8);
        var b8 = PassiveTreeRules.Build(s8);
        AssertContains(b8.Effects, "end_second_wind", "end_second_wind");
        AssertNear(b8.Mods.StaminaRegenMult, 1.3, "StaminaRegenMult 1.3");
        AssertNear(b8.Mods.HealingMult, 1.0, "HealingMult без изменений");

        var s11 = StateWithPoints(19);
        AllocateRay(s11, StatType.Endurance, 11);
        var b11 = PassiveTreeRules.Build(s11);
        AssertContains(b11.Effects, "end_glutton", "end_glutton");
        AssertNear(b11.Mods.HealingMult, 1.3, "HealingMult 1.3");
        AssertEqual(b11.Stats.Endurance, 13, "Endurance = 5+8");
    }

    private static void PassiveTreeState_AgilityMediums()
    {
        var s4 = StateWithPoints(19);
        AllocateRay(s4, StatType.Agility, 4);
        var b4 = PassiveTreeRules.Build(s4);
        AssertContains(b4.Effects, "agi_quick_step", "agi_quick_step");
        AssertNear(b4.Mods.MoveSpeedMult, 1.1, "MoveSpeedMult 1.1");
        AssertNear(b4.Mods.DodgeCooldownMult, 1.0, "DodgeCooldownMult без изменений");

        var s8 = StateWithPoints(19);
        AllocateRay(s8, StatType.Agility, 8);
        var b8 = PassiveTreeRules.Build(s8);
        AssertContains(b8.Effects, "agi_evasion", "agi_evasion");
        AssertNear(b8.Mods.DodgeCooldownMult, 0.75, "DodgeCooldownMult 0.75");
        AssertNear(b8.Mods.PostDodgeDamageBonus, 0.0, "PostDodgeDamageBonus без изменений");

        var s11 = StateWithPoints(19);
        AllocateRay(s11, StatType.Agility, 11);
        var b11 = PassiveTreeRules.Build(s11);
        AssertContains(b11.Effects, "agi_inertia", "agi_inertia");
        AssertNear(b11.Mods.PostDodgeDamageBonus, 0.3, "PostDodgeDamageBonus 0.3");
    }

    private static void PassiveTreeState_DexterityMediums()
    {
        var s4 = StateWithPoints(19);
        AllocateRay(s4, StatType.Dexterity, 4);
        var b4 = PassiveTreeRules.Build(s4);
        AssertContains(b4.Effects, "dex_firm_grip", "dex_firm_grip");
        AssertNear(b4.Mods.BlockStaminaMult, 0.7, "BlockStaminaMult 0.7");
        AssertFalse(b4.Mods.UnlockParry, "Parry ещё не открыт");
        AssertFalse(b4.Mods.UnlockProjectileBlock, "ProjectileBlock ещё не открыт");

        var s8 = StateWithPoints(19);
        AllocateRay(s8, StatType.Dexterity, 8);
        var b8 = PassiveTreeRules.Build(s8);
        AssertContains(b8.Effects, "dex_precision", "dex_precision");
        AssertTrue(b8.Mods.UnlockParry, "UnlockParry открыт");
        AssertNear(b8.Mods.ParryWindowBonus, 0.08, "ParryWindowBonus 0.08");
        AssertFalse(b8.Mods.UnlockProjectileBlock, "ProjectileBlock ещё не открыт");

        var s11 = StateWithPoints(19);
        AllocateRay(s11, StatType.Dexterity, 11);
        var b11 = PassiveTreeRules.Build(s11);
        AssertContains(b11.Effects, "dex_deflect", "dex_deflect");
        AssertTrue(b11.Mods.UnlockProjectileBlock, "UnlockProjectileBlock открыт");
        AssertTrue(b11.Mods.UnlockParry, "UnlockParry остаётся открытым");
        AssertNear(b11.Mods.BlockStaminaMult, 0.7, "BlockStaminaMult 0.7");
    }

    private static void PassiveTreeState_IntellectMediums()
    {
        var s4 = StateWithPoints(19);
        AllocateRay(s4, StatType.Intellect, 4);
        var b4 = PassiveTreeRules.Build(s4);
        AssertContains(b4.Effects, "int_analysis", "int_analysis");
        AssertTrue(b4.Mods.UnlockAnalysis, "UnlockAnalysis");
        AssertFalse(b4.Mods.UnlockFireBolt, "FireBolt ещё не открыт");
        AssertNear(b4.Mods.SpellDamageMult, 1.0, "SpellDamageMult без изменений");

        var s8 = StateWithPoints(19);
        AllocateRay(s8, StatType.Intellect, 8);
        var b8 = PassiveTreeRules.Build(s8);
        AssertContains(b8.Effects, "int_rune_power", "int_rune_power");
        AssertTrue(b8.Mods.UnlockFireBolt, "UnlockFireBolt");
        AssertNear(b8.Mods.SpellDamageMult, 1.2, "SpellDamageMult 1.2");
        AssertNear(b8.Mods.FocusMaxFlat, 0.0, "FocusMaxFlat ещё 0");

        var s11 = StateWithPoints(19);
        AllocateRay(s11, StatType.Intellect, 11);
        var b11 = PassiveTreeRules.Build(s11);
        AssertContains(b11.Effects, "int_barrier", "int_barrier");
        AssertNear(b11.Mods.FocusMaxFlat, 20, "FocusMaxFlat 20");
        AssertNear(b11.Mods.MagicResistFlat, 0.1, "MagicResistFlat 0.1");
        AssertEqual(b11.Stats.Intellect, 11, "Intellect = 3+8");
        AssertNear(b11.Derived.MaxFocus, 30 + 6 * 3 + 20, "Derived.MaxFocus");
    }

    private static void PassiveTreeState_WisdomMediums()
    {
        var s4 = StateWithPoints(19);
        AllocateRay(s4, StatType.Wisdom, 4);
        var b4 = PassiveTreeRules.Build(s4);
        AssertContains(b4.Effects, "wis_foresight", "wis_foresight");
        AssertTrue(b4.Mods.UnlockTelegraph, "UnlockTelegraph");
        AssertFalse(b4.Mods.UnlockSpiritBolt, "SpiritBolt ещё не открыт");
        AssertNear(b4.Mods.FocusMaxMult, 1.0, "FocusMaxMult без изменений");
        AssertEqual(b4.Stats.Wisdom, 6, "Wisdom = 3+3 (поз.4 Medium)");
        AssertNear(b4.Derived.MaxFocus, 30 + 6 * 6, "Derived.MaxFocus при Wis=6");

        var s8 = StateWithPoints(19);
        AllocateRay(s8, StatType.Wisdom, 8);
        var b8 = PassiveTreeRules.Build(s8);
        AssertContains(b8.Effects, "wis_spirit_reserve", "wis_spirit_reserve");
        AssertTrue(b8.Mods.UnlockSpiritBolt, "UnlockSpiritBolt");
        AssertNear(b8.Mods.FocusMaxMult, 1.3, "FocusMaxMult 1.3");
        AssertNear(b8.Mods.MagicResistMult, 1.0, "MagicResistMult без изменений");

        var s11 = StateWithPoints(19);
        AllocateRay(s11, StatType.Wisdom, 11);
        var b11 = PassiveTreeRules.Build(s11);
        AssertContains(b11.Effects, "wis_fortitude", "wis_fortitude");
        AssertNear(b11.Mods.MagicResistMult, 1.25, "MagicResistMult 1.25");
        AssertEqual(b11.Stats.Wisdom, 11, "Wisdom = 3+8");
        AssertNear(b11.Derived.MagicResist, 0.206, "Derived.MagicResist");
    }

    private static int BaseStat(StatType stat) =>
        stat == StatType.Intellect || stat == StatType.Wisdom ? 3 : 5;

    private static TreeBuild BuildIntersection(int index)
    {
        var a = StatInfo.Order[index];
        var b = StatInfo.Order[(index + 1) % 6];
        var state = StateWithPoints(19);
        AllocateRay(state, a, 4);
        AllocateRay(state, b, 4);
        AssertTrue(state.GateSatisfied(index), $"гейт inter_{index} пройден");
        AllocateIntersection(state, index);
        AssertEqual(state.Spent, 11, $"inter_{index}: Spent 11");
        AssertEqual(state.Available, 8, $"inter_{index}: Available 8");
        var build = PassiveTreeRules.Build(state);

        // В каждом луче взято 3 малых (+3), пересечение дало +2 к каждому из двух статусов.
        AssertEqual(build.Stats[a], BaseStat(a) + 3 + 2, $"inter_{index}: stat A ({a})");
        AssertEqual(build.Stats[b], BaseStat(b) + 3 + 2, $"inter_{index}: stat B ({b})");
        AssertContains(build.Effects, $"inter_{index}", $"inter_{index}: EffectId применён");
        return build;
    }

    private static void PassiveTreeState_Intersection0Effect()
    {
        var build = BuildIntersection(0);
        AssertNear(build.Mods.IntersectionLowHpDamageBonus, 0.3, "inter_0: IntersectionLowHpDamageBonus");
        AssertNear(build.Mods.LowHpDamageBonus, 0.0, "inter_0: LowHpDamageBonus не меняется");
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

    // ---------- 8. ForestLayout ----------

    private static void ForestLayout_CampsAndTotals()
    {
        AssertEqual(ForestLayout.Camps.Length, 5, "Camps.Length");
        AssertEqual(ForestLayout.TotalEnemies, 21, "TotalEnemies");
        AssertEqual(ForestLayout.TotalXp, 688, "TotalXp");
        AssertEqual(ForestLayout.Camps.Select(c => c.Id).Distinct().Count(), 5, "Id лагерей уникальны");
        AssertEqual(ForestLayout.Camps.Sum(c => c.XpReward), 688, "сумма XpReward лагерей");
        AssertTrue(ForestLayout.Camps.All(c => c.Spawns != null && c.Spawns.Length > 0), "у каждого лагеря есть спавны");
        AssertEqual(ForestLayout.Camps.Sum(c => c.Spawns.Length), 21, "сумма спавнов");
    }

    private static void ForestLayout_SpawnsWithinZoneRadius()
    {
        var spawns = ForestLayout.EnumerateSpawns().ToList();
        AssertEqual(spawns.Count, 21, "EnumerateSpawns возвращает 21 запись");

        var campIds = new HashSet<string>(ForestLayout.Camps.Select(c => c.Id));
        var archetypeIds = new HashSet<string>(EnemyArchetypes.Regular.Select(a => a.Id));
        foreach (var (campId, x, z, spawn) in spawns)
        {
            AssertTrue(campIds.Contains(campId), $"campId существует: {campId}");
            AssertTrue(archetypeIds.Contains(spawn.ArchetypeId), $"архетип существует: {spawn.ArchetypeId}");
            double dist = Math.Sqrt((double)x * x + (double)z * z);
            AssertTrue(dist < ForestLayout.ZoneRadius, $"спавн {campId}/{spawn.ArchetypeId} в зоне: r={dist:F2}");
            AssertTrue(dist < 33.0, $"радиус < 33 с запасом: r={dist:F2}");
        }

        // Максимальный радиус должен быть заметно меньше 33 (запас).
        double maxDist = spawns.Max(s => Math.Sqrt((double)s.x * s.x + (double)s.z * s.z));
        AssertTrue(maxDist < 30.0, $"максимальный радиус {maxDist:F2} < 30");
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
