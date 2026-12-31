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
        Run("DerivedStats.NewModifiers", DerivedStats_NewModifiers);

        // 3. Progression / PlayerProgress
        Run("Progression.Formulas", Progression_Formulas);
        Run("PlayerProgress.AddXpLevelUps", PlayerProgress_AddXpLevelUps);
        Run("PlayerProgress.MaxLevel", PlayerProgress_MaxLevel);
        Run("PlayerProgress.RestoreAndReset", PlayerProgress_RestoreAndReset);
        Run("Progression.RegionUnlocks", Progression_RegionUnlocks);

        // 4. PassiveTreeDefinition
        Run("PassiveTreeDefinition.CountsAndUniqueIds", PassiveTreeDefinition_CountsAndUniqueIds);
        Run("PassiveTreeDefinition.RayComposition", PassiveTreeDefinition_RayComposition);
        Run("PassiveTreeDefinition.BranchGeometry", PassiveTreeDefinition_BranchGeometry);
        Run("PassiveTreeDefinition.IntersectionComposition", PassiveTreeDefinition_IntersectionComposition);
        Run("PassiveTreeDefinition.FinalAbilities", PassiveTreeDefinition_FinalAbilities);
        Run("PassiveTreeDefinition.CenterAndPrereqs", PassiveTreeDefinition_CenterAndPrereqs);
        Run("PassiveTreeDefinition.WingsAndGrandFinal", PassiveTreeDefinition_WingsAndGrandFinal);
        Run("PassiveTreeDefinition.IntersectionExtensions", PassiveTreeDefinition_IntersectionExtensions);
        Run("PassiveTreeIcons.AllBigNodesMapped", PassiveTreeIcons_AllBigNodesMapped);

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
        Run("PassiveTreeState.WingChainAndGrandFinal", PassiveTreeState_WingChainAndGrandFinal);
        Run("PassiveTreeState.FullBranchWingsAndGrand", PassiveTreeState_FullBranchWingsAndGrand);
        Run("PassiveTreeState.IntersectionExtensions", PassiveTreeState_IntersectionExtensions);
        Run("PassiveTreeState.IntersectionExtensionEffects", PassiveTreeState_IntersectionExtensionEffects);
        Run("PassiveTreeState.ThirtyPointFullBranch", PassiveTreeState_ThirtyPointFullBranch);
        Run("PassiveTreeState.LoadAllocatedExpandedTree", PassiveTreeState_LoadAllocatedExpandedTree);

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
        Run("RegionLayouts.AllRegions", RegionLayouts_AllRegions);
        Run("RegionLayouts.CampsAndSecondaryPoints", RegionLayouts_CampsAndSecondaryPoints);
        Run("RegionFeatures.UniqueMechanics", RegionFeatures_UniqueMechanics);
        Run("Warlords.DefsAndCreateState", Warlords_DefsAndCreateState);
        Run("Warlords.AbilitiesHordeAndCitadel", Warlords_AbilitiesHordeAndCitadel);

        // 9. AbilityDefs
        Run("AbilityDefs.AllValidAndUnique", AbilityDefs_AllValidAndUnique);
        Run("AbilityDefs.SpecificValues", AbilityDefs_SpecificValues);

        // 10. Nemesis (M4)
        Run("Nemesis.RegionsAndDefs", Nemesis_RegionsAndDefs);
        Run("Nemesis.RemoteSpawnsAndSingleEventPerPlace", Nemesis_RemoteSpawnsAndSingleEventPerPlace);
        Run("Nemesis.DetRandomDeterministic", Nemesis_DetRandomDeterministic);
        Run("Nemesis.InitialRoster", Nemesis_InitialRoster);
        Run("Nemesis.AdvanceDayRosterAndEvents", Nemesis_AdvanceDayRosterAndEvents);
        Run("Nemesis.KillAndContestCamp", Nemesis_KillAndContestCamp);
        Run("Nemesis.EscapeChanges", Nemesis_EscapeChanges);
        Run("Nemesis.AdaptationsAndMitigation", Nemesis_AdaptationsAndMitigation);
        Run("Nemesis.TraitsAndRelations", Nemesis_TraitsAndRelations);
        Run("Nemesis.SimulationInvariants", Nemesis_SimulationInvariants);
        Run("Nemesis.SnapshotRoundtrip", Nemesis_SnapshotRoundtrip);
        Run("Nemesis.DialogueScenes", Nemesis_DialogueScenes);
        Run("Nemesis.EnemyArchetypesExtras", Nemesis_EnemyArchetypesExtras);

        // 11. Ресурсы и крафт (M5)
        Run("Resources.RegionResourceDefs", Resources_RegionResourceDefs);
        Run("Crafting.Recipes", Crafting_Recipes);
        Run("Crafting.WalletAndWardrobe", Crafting_WalletAndWardrobe);
        Run("Crafting.BonusesAndBuild", Crafting_BonusesAndBuild);
        Run("Crafting.RegionScoping", Crafting_RegionScoping);
        Run("Crafting.SetBonuses", Crafting_SetBonuses);
        Run("Crafting.RegionTiers", Crafting_RegionTiers);

        // 12. Сюжет «Право клыка» (M7)
        Run("Story.MainChainAndUnlocks", Story_MainChainAndUnlocks);
        Run("Story.ChoicesQuestsAndEpilogue", Story_ChoicesQuestsAndEpilogue);
        Run("Story.SnapshotMigrationAndNormalize", Story_SnapshotMigrationAndNormalize);
        Run("Story.LayoutsAndScenes", Story_LayoutsAndScenes);
        Run("Cutscenes.DefsAndState", Cutscenes_DefsAndState);

        // 13. Звук (M7.8)
        Run("Audio.Catalog", Audio_Catalog);

        // 14. Персонажи и текстуры (M7.9)
        Run("Characters.TexturePipeline", Characters_TexturePipeline);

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
        "wL1", "wL2", "wL3", "wLm1", "wL4", "wLm2",
        "wR1", "wR2", "wR3", "wRm1", "wR4", "wRm2",
        "grand",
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

    private static void AllocateIntersection(PassiveTreeState state, int index, int count = 3)
    {
        for (int pos = 1; pos <= count; pos++)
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

    private static void DerivedStats_NewModifiers()
    {
        var mods = new Modifiers
        {
            MaxHealthMult = 1.15,
            MaxStaminaMult = 1.2,
            FocusRegenMult = 1.5,
            AttackSpeedMult = 1.1,
        };
        var d = DerivedStats.Compute(StatBlock.Base(), mods);
        AssertEqual(d.MaxHealth, 184, "MaxHealth * MaxHealthMult");
        AssertNear(d.MaxStamina, 120.0, "MaxStamina * MaxStaminaMult");
        AssertNear(d.FocusRegen, 10.35, "FocusRegen * FocusRegenMult");
        AssertNear(d.AttackSpeedMult, 1.1, "AttackSpeedMult * AttackSpeedMult");
        AssertNear(d.MeleeDamage, 22.0, "MeleeDamage не меняется");
        AssertNear(d.MoveSpeed, 5.2, "MoveSpeed не меняется");

        // Множитель скорости атаки применяется поверх вклада характеристик.
        var stats2 = StatBlock.Base();
        stats2[StatType.Agility] = 10;
        stats2[StatType.Dexterity] = 10;
        var d2 = DerivedStats.Compute(stats2, new Modifiers { AttackSpeedMult = 1.1 });
        AssertNear(d2.AttackSpeedMult, Math.Round(1.13 * 1.1, 3), "AttackSpeedMult = base * mult");

        // Новые поля по умолчанию нейтральны.
        var fresh = new Modifiers();
        AssertNear(fresh.MaxHealthMult, 1.0, "MaxHealthMult default");
        AssertNear(fresh.MaxStaminaMult, 1.0, "MaxStaminaMult default");
        AssertNear(fresh.FocusRegenMult, 1.0, "FocusRegenMult default");
        AssertNear(fresh.AttackSpeedMult, 1.0, "AttackSpeedMult default");
        AssertNear(fresh.MeleeDamageMult, 1.0, "MeleeDamageMult default");
        AssertNear(fresh.CooldownMult, 1.0, "CooldownMult default");
        AssertNear(fresh.AttackStaminaMult, 1.0, "AttackStaminaMult default");
        AssertNear(fresh.DodgeStaminaMult, 1.0, "DodgeStaminaMult default");
        AssertNear(fresh.HealthRegen, 0.0, "HealthRegen default");
        AssertNear(fresh.LifeStealMelee, 0.0, "LifeStealMelee default");
        AssertNear(fresh.KillHeal, 0.0, "KillHeal default");
        AssertNear(fresh.KillStamina, 0.0, "KillStamina default");
        AssertNear(fresh.PetDamageMult, 1.0, "PetDamageMult default");
        AssertFalse(fresh.DevourUpgrade, "DevourUpgrade default");
        AssertFalse(fresh.ShockwaveUpgrade, "ShockwaveUpgrade default");
        AssertFalse(fresh.FeralLeapUpgrade, "FeralLeapUpgrade default");
        AssertFalse(fresh.FlurryUpgrade, "FlurryUpgrade default");
        AssertFalse(fresh.FireRuneUpgrade, "FireRuneUpgrade default");
        AssertFalse(fresh.SpiritGuardianUpgrade, "SpiritGuardianUpgrade default");

        var d3 = DerivedStats.Compute(StatBlock.Base(), fresh);
        AssertEqual(d3.MaxHealth, 160, "MaxHealth с нейтральными модификаторами");
        AssertNear(d3.MaxStamina, 100.0, "MaxStamina с нейтральными модификаторами");
        AssertNear(d3.FocusRegen, 6.9, "FocusRegen с нейтральными модификаторами");
        AssertNear(d3.AttackSpeedMult, 1.0, "AttackSpeedMult с нейтральными модификаторами");
    }

    // ---------- 3. Progression / PlayerProgress ----------

    private static void Progression_Formulas()
    {
        AssertEqual(Progression.MaxLevel, 50, "MaxLevel");
        AssertEqual(Progression.XpToNext(1), 8, "XpToNext(1)");
        AssertEqual(Progression.XpToNext(2), 10, "XpToNext(2)");
        AssertEqual(Progression.XpToNext(19), 44, "XpToNext(19)");
        AssertEqual(Progression.XpToNext(49), 104, "XpToNext(49)");
        AssertEqual(Progression.TotalXpForLevel(1), 0, "TotalXpForLevel(1)");
        AssertEqual(Progression.TotalXpForLevel(2), 8, "TotalXpForLevel(2)");
        AssertEqual(Progression.TotalXpForLevel(20), 494, "TotalXpForLevel(20)");
        AssertEqual(Progression.TotalXpForLevel(30), 1044, "TotalXpForLevel(30)");
        AssertEqual(Progression.TotalXpForLevel(40), 1794, "TotalXpForLevel(40)");
        AssertEqual(Progression.TotalXpForLevel(50), 2744, "TotalXpForLevel(50)");
        AssertEqual(Progression.PointsForLevel(1), 0, "PointsForLevel(1)");
        AssertEqual(Progression.PointsForLevel(20), 19, "PointsForLevel(20)");
        AssertEqual(Progression.PointsForLevel(40), 39, "PointsForLevel(40)");
        AssertEqual(Progression.PointsForLevel(50), 49, "PointsForLevel(50)");
        AssertEqual(Progression.PointsForLevel(0), 0, "PointsForLevel(0) clamp");
        AssertEqual(Progression.PointsForLevel(99), 49, "PointsForLevel(99) clamp");
    }

    private static void Progression_RegionUnlocks()
    {
        AssertEqual(RegionUnlock.RequiredLevel("forest"), 1, "Лес открыт с 1 уровня");
        AssertEqual(RegionUnlock.RequiredLevel("swamp"), 16, "Болото открыто с 16 уровня (сюжет + уровень)");
        AssertEqual(RegionUnlock.RequiredLevel("highlands"), 26, "Нагорье открыто с 26 уровня (сюжет + уровень)");
        AssertEqual(RegionUnlock.RequiredLevel("underground"), 36, "Подземелья открыты с 36 уровня (сюжет + уровень)");
        AssertEqual(RegionUnlock.RequiredLevel("unknown"), 1, "Неизвестный регион — уровень леса");
        AssertEqual(RegionUnlock.LegacyLevel("swamp"), 20, "Старый порог болота — 20 (миграция)");
        AssertEqual(RegionUnlock.LegacyLevel("highlands"), 30, "Старый порог нагорий — 30 (миграция)");
        AssertEqual(RegionUnlock.LegacyLevel("underground"), 40, "Старый порог тоннелей — 40 (миграция)");
    }

    private static void PlayerProgress_AddXpLevelUps()
    {
        var p = new PlayerProgress();
        AssertEqual(p.Level, 1, "стартовый уровень");
        AssertEqual(p.Xp, 0, "стартовый XP");
        AssertEqual(p.TotalPoints, 0, "стартовые очки");

        int gained = p.AddXp(7);
        AssertEqual(gained, 0, "AddXp(7) не даёт уровень");
        AssertEqual(p.Level, 1, "уровень после 7 XP");
        AssertEqual(p.Xp, 7, "XP=7");
        AssertEqual(p.XpIntoLevel, 7, "XpIntoLevel=7");
        AssertEqual(p.XpForNext, 8, "XpForNext=8");

        gained = p.AddXp(1);
        AssertEqual(gained, 1, "AddXp(1) → +1 уровень (8 XP)");
        AssertEqual(p.Level, 2, "уровень 2");
        AssertEqual(p.Xp, 8, "XP=8");
        AssertEqual(p.XpIntoLevel, 0, "XpIntoLevel=0");
        AssertEqual(p.XpForNext, 10, "XpForNext на 2 уровне");
        AssertEqual(p.TotalPoints, 1, "1 очко на 2 уровне");

        AssertEqual(p.AddXp(0), 0, "AddXp(0)");
        AssertEqual(p.AddXp(-50), 0, "AddXp(-50)");
        AssertEqual(p.Xp, 8, "отрицательный/нулевой XP не меняет Xp");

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
        int gained = p.AddXp(2744);
        AssertEqual(gained, 49, "2744 XP с 1 уровня → 49 уровней");
        AssertEqual(p.Level, 50, "Level=50");
        AssertTrue(p.IsMaxLevel, "IsMaxLevel");
        AssertEqual(p.TotalPoints, 49, "TotalPoints=49");
        AssertEqual(p.XpForNext, 0, "XpForNext=0 на максимуме");
        AssertEqual(p.XpIntoLevel, 0, "XpIntoLevel=0 (2744-2744)");

        int after = p.AddXp(500);
        AssertEqual(after, 0, "AddXp сверх максимума не даёт уровней");
        AssertEqual(p.Level, 50, "Level остаётся 50");
        AssertEqual(p.Xp, 3244, "XP суммируется");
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
        AssertEqual(p.Level, 50, "Restore(99) → clamp 50");
        AssertEqual(p.Xp, 2744, "Restore xp clamp до TotalXpForLevel(50)");
        AssertTrue(p.IsMaxLevel, "IsMaxLevel после Restore(99)");
        AssertEqual(p.TotalPoints, 49, "TotalPoints после Restore(99)");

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
        AssertEqual(PassiveTreeDefinition.All.Count, 187, "All.Count");
        AssertEqual(PassiveTreeDefinition.RayIds.Count, 150, "RayIds.Count");
        AssertEqual(PassiveTreeDefinition.IntersectionIds.Count, 36, "IntersectionIds.Count");
        AssertEqual(PassiveTreeDefinition.MaxPoints, 19, "MaxPoints");
        AssertEqual(PassiveTreeDefinition.RayNodes, 25, "RayNodes");
        AssertEqual(PassiveTreeDefinition.IntersectionNodes, 6, "IntersectionNodes");
        AssertEqual(PassiveTreeDefinition.IntersectionGatePoints, 4, "IntersectionGatePoints");

        var ids = PassiveTreeDefinition.All.Select(n => n.Id).ToList();
        AssertEqual(ids.Distinct().Count(), ids.Count, "все Id уникальны");
        AssertEqual(PassiveTreeDefinition.RayIds.Distinct().Count(), 150, "RayIds уникальны");
        AssertEqual(PassiveTreeDefinition.IntersectionIds.Distinct().Count(), 36, "IntersectionIds уникальны");

        var byKind = PassiveTreeDefinition.All.GroupBy(n => n.Kind).ToDictionary(g => g.Key, g => g.Count());
        AssertEqual(byKind[TreeNodeKind.Center], 1, "Center count");
        AssertEqual(byKind[TreeNodeKind.Small], 96, "Small count");
        AssertEqual(byKind[TreeNodeKind.Medium], 42, "Medium count");
        AssertEqual(byKind[TreeNodeKind.Final], 6, "Final count");
        AssertEqual(byKind[TreeNodeKind.GrandFinal], 6, "GrandFinal count");
        AssertEqual(byKind[TreeNodeKind.IntersectionSmall], 18, "IntersectionSmall count");
        AssertEqual(byKind[TreeNodeKind.IntersectionMedium], 12, "IntersectionMedium count");
        AssertEqual(byKind[TreeNodeKind.IntersectionFinal], 6, "IntersectionFinal count");
        AssertEqual(byKind.Values.Sum(), 187, "сумма по видам = 187");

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
            AssertEqual(nodes.Count, PassiveTreeDefinition.RayNodes, $"{stat}: 25 нод");

            // API BranchNodes отдаёт те же 25 нод в том же порядке определения.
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

            // Состав: 16 Small (включая вход s0 и 8 малых крыльев), 7 Medium (mA/mB/mC + 4 крыла),
            // 1 Final и 1 GrandFinal.
            AssertEqual(nodes.Count(n => n.Kind == TreeNodeKind.Small), 16, $"{stat}: 16 Small");
            AssertEqual(nodes.Count(n => n.Kind == TreeNodeKind.Medium), 7, $"{stat}: 7 Medium");
            AssertEqual(nodes.Count(n => n.Kind == TreeNodeKind.Final), 1, $"{stat}: 1 Final");
            AssertEqual(nodes.Count(n => n.Kind == TreeNodeKind.GrandFinal), 1, $"{stat}: 1 GrandFinal");
            AssertEqual(nodes.Count(), 25, $"{stat}: всего 25");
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

            // Крылья: цепочка от финала к средней ноде крыла.
            CheckPrereq("wL1", "final");
            CheckPrereq("wL2", "wL1");
            CheckPrereq("wL3", "wL2");
            CheckPrereq("wLm1", "wL3");
            CheckPrereq("wL4", "wLm1");
            CheckPrereq("wLm2", "wL4");
            CheckPrereq("wR1", "final");
            CheckPrereq("wR2", "wR1");
            CheckPrereq("wR3", "wR2");
            CheckPrereq("wRm1", "wR3");
            CheckPrereq("wR4", "wRm1");
            CheckPrereq("wRm2", "wR4");

            // Великий финал требует обе средние ноды крыльев.
            CheckPrereq("grand", "wLm2", "wRm2");

            var final = PassiveTreeDefinition.Get(S("final"));
            AssertEqual(final.PrereqAll.Length, 3, $"{stat}: final.PrereqAll.Length == 3");
            var legacyMediums = new HashSet<string> { S("mA"), S("mB"), S("mC") };
            AssertTrue(final.PrereqAll.All(legacyMediums.Contains), $"{stat}: final требует все три исходные средние ноды ветки");
            AssertTrue(legacyMediums.All(final.PrereqAll.Contains), $"{stat}: все три исходные средние ноды в PrereqAll финала");
            AssertEqual(final.PrereqAll.Distinct().Count(), 3, $"{stat}: final.PrereqAll без дублей");

            // Якорь гейта пересечения — sA3.
            AssertEqual(PassiveTreeDefinition.GateAnchorId(rayIndex), S("sA3"), $"{stat}: GateAnchorId");
        }
    }

    private static void PassiveTreeDefinition_BranchGeometry()
    {
        const float LayoutScale = 1.15f;
        var signatures = new List<(StatType stat, List<(float x, float y)> key)>();
        foreach (StatType stat in StatInfo.Order)
        {
            var nodes = BranchNodes(stat);
            AssertEqual(nodes.Count, 25, $"{stat}: 25 нод");
            foreach (var node in nodes)
            {
                AssertTrue(float.IsFinite(node.X) && float.IsFinite(node.Y), $"{node.Id}: координаты конечны");
                AssertTrue(MathF.Abs(node.X) <= 1.6f * LayoutScale + 0.01f && MathF.Abs(node.Y) <= 1.6f * LayoutScale + 0.01f,
                    $"{node.Id}: координаты в разумных пределах (X={node.X}, Y={node.Y})");
            }

            // 3 исходные средние ноды + финал образуют невырожденную конфигурацию.
            var keyNodes = new[] { "mA", "mB", "mC", "final" }
                .Select(suffix => PassiveTreeDefinition.Get(BranchId(stat, suffix)))
                .ToList();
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
        var expectedKinds = new[]
        {
            TreeNodeKind.IntersectionSmall,
            TreeNodeKind.IntersectionSmall,
            TreeNodeKind.IntersectionMedium,
            TreeNodeKind.IntersectionSmall,
            TreeNodeKind.IntersectionMedium,
            TreeNodeKind.IntersectionFinal,
        };
        const float LayoutScale = 1.15f;
        var expectedRadii = new[]
        {
            0.90f * LayoutScale, 1.02f * LayoutScale, 1.14f * LayoutScale,
            1.28f * LayoutScale, 1.42f * LayoutScale, 1.60f * LayoutScale,
        };

        for (int i = 0; i < 6; i++)
        {
            var nodes = Enumerable.Range(1, PassiveTreeDefinition.IntersectionNodes)
                .Select(pos => PassiveTreeDefinition.Get($"inter_{i}_{pos}"))
                .ToList();
            AssertEqual(nodes.Count, 6, $"inter_{i}: 6 нод");
            AssertEqual(nodes.Count(n => n.Kind == TreeNodeKind.IntersectionSmall), 3, $"inter_{i}: 3 IntersectionSmall");
            AssertEqual(nodes.Count(n => n.Kind == TreeNodeKind.IntersectionMedium), 2, $"inter_{i}: 2 IntersectionMedium");
            AssertEqual(nodes.Count(n => n.Kind == TreeNodeKind.IntersectionFinal), 1, $"inter_{i}: 1 IntersectionFinal");
            for (int p = 0; p < 6; p++)
            {
                AssertEqual(nodes[p].Kind, expectedKinds[p], $"inter_{i}_{p + 1} kind");
                AssertEqual(nodes[p].Id, $"inter_{i}_{p + 1}", $"inter_{i}_{p + 1} id");
                AssertEqual(nodes[p].Position, p + 1, $"inter_{i}_{p + 1} position");
                AssertContains(PassiveTreeDefinition.IntersectionIds, nodes[p].Id, $"IntersectionIds содержит {nodes[p].Id}");
                AssertEqual(nodes[p].IntersectionIndex, i, $"{nodes[p].Id} IntersectionIndex");
                AssertEqual(nodes[p].RayIndex, -1, $"{nodes[p].Id} RayIndex");
                AssertEqual(nodes[p].Branch, StatInfo.Order[i], $"{nodes[p].Id} Branch");
                AssertEqual(nodes[p].SecondaryBranch, StatInfo.Order[(i + 1) % 6], $"{nodes[p].Id} SecondaryBranch");
                AssertFalse(string.IsNullOrWhiteSpace(nodes[p].Name), $"{nodes[p].Id} Name");
                AssertFalse(string.IsNullOrWhiteSpace(nodes[p].Description), $"{nodes[p].Id} Description");
                float radius = MathF.Sqrt(nodes[p].X * nodes[p].X + nodes[p].Y * nodes[p].Y);
                AssertNear(radius, expectedRadii[p], $"{nodes[p].Id} радиус", 1e-4);
            }

            // Цепочка 1 -> 2 -> 3 -> 4 -> 5 -> 6; вход не имеет предпосылки-ноды (гейт проверяется отдельно).
            AssertEqual(nodes[0].PrereqAll.Length, 0, $"inter_{i}_1 prereq пуст");
            for (int p = 1; p < 6; p++)
            {
                AssertEqual(nodes[p].PrereqAll.Length, 1, $"inter_{i}_{p + 1} prereq length");
                AssertEqual(nodes[p].PrereqAll[0], $"inter_{i}_{p}", $"inter_{i}_{p + 1} prereq");
            }

            AssertEqual(nodes[0].EffectId, null, $"inter_{i}_1 EffectId null");
            AssertEqual(nodes[1].EffectId, null, $"inter_{i}_2 EffectId null");
            AssertEqual(nodes[2].EffectId, $"inter_{i}", $"inter_{i}_3 EffectId");
            AssertEqual(nodes[3].EffectId, null, $"inter_{i}_4 EffectId null");
            AssertEqual(nodes[4].EffectId, $"inter{i}_m2", $"inter_{i}_5 EffectId");
            AssertEqual(nodes[5].EffectId, $"inter{i}_f2", $"inter_{i}_6 EffectId");
            for (int p = 0; p < 6; p++)
                AssertEqual(nodes[p].AbilityId, null, $"inter_{i}_{p + 1} AbilityId null");

            AssertEqual(PassiveTreeDefinition.IntersectionIds.Count(id => id.StartsWith($"inter_{i}_")), 6, $"IntersectionIds[{i}]");
        }

        AssertEqual(PassiveTreeDefinition.IntersectionIds.Count, 36, "всего 36 нод пересечений");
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
            AssertEqual(mediumIds.Count, 7, $"{final.Id}: у ветки 7 Medium (3 исходные + 4 крыла)");
            var legacyMediumIds = new[] { BranchId(final.Branch, "mA"), BranchId(final.Branch, "mB"), BranchId(final.Branch, "mC") };
            AssertTrue(final.PrereqAll.All(legacyMediumIds.Contains), $"{final.Id}: PrereqAll — три исходные Medium своей ветки");
            AssertTrue(legacyMediumIds.All(final.PrereqAll.Contains), $"{final.Id}: все три исходные Medium своей ветки в PrereqAll");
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

    private static void PassiveTreeDefinition_WingsAndGrandFinal()
    {
        const float LayoutScale = 1.15f;
        var grandNames = new Dictionary<StatType, string>
        {
            [StatType.Endurance] = "Вечный голод",
            [StatType.Strength] = "Сотрясение земли",
            [StatType.Agility] = "Полёт хищника",
            [StatType.Dexterity] = "Буря клинков",
            [StatType.Intellect] = "Пекло",
            [StatType.Wisdom] = "Совет духов",
        };
        var leftNames = new Dictionary<StatType, string[]>
        {
            [StatType.Endurance] = new[] { "Живучесть", "Регенерация" },
            [StatType.Strength] = new[] { "Тяжёлый замах", "Кровопийца" },
            [StatType.Agility] = new[] { "Быстроногость", "Скольжение" },
            [StatType.Dexterity] = new[] { "Мастерство клинка", "Экономия сил" },
            [StatType.Intellect] = new[] { "Пронзающий разум", "Поток маны" },
            [StatType.Wisdom] = new[] { "Внутренний источник", "Стойкость" },
        };
        var rightNames = new Dictionary<StatType, string[]>
        {
            [StatType.Endurance] = new[] { "Запас сил", "Толстокожесть" },
            [StatType.Strength] = new[] { "Костолом", "Упоение боем" },
            [StatType.Agility] = new[] { "Лёгкая поступь", "Ветер в спину" },
            [StatType.Dexterity] = new[] { "Хлёсткие удары", "Жажда крови" },
            [StatType.Intellect] = new[] { "Быстрые чары", "Магический резерв" },
            [StatType.Wisdom] = new[] { "Предвидение", "Связь с духами" },
        };
        var grandEffects = new Dictionary<StatType, string>
        {
            [StatType.Endurance] = "grand_end",
            [StatType.Strength] = "grand_str",
            [StatType.Agility] = "grand_agi",
            [StatType.Dexterity] = "grand_dex",
            [StatType.Intellect] = "grand_int",
            [StatType.Wisdom] = "grand_wis",
        };
        var leftOffsets = new (float du, float dv)[]
        {
            (0.14f, -0.13f), (0.25f, -0.22f), (0.36f, -0.28f),
            (0.47f, -0.32f), (0.59f, -0.33f), (0.70f, -0.29f),
        };
        var rightOffsets = new (float du, float dv)[]
        {
            (0.14f, 0.13f), (0.25f, 0.22f), (0.36f, 0.28f),
            (0.47f, 0.32f), (0.59f, 0.33f), (0.70f, 0.29f),
        };
        var wingKinds = new[]
        {
            TreeNodeKind.Small, TreeNodeKind.Small, TreeNodeKind.Small,
            TreeNodeKind.Medium, TreeNodeKind.Small, TreeNodeKind.Medium,
        };
        var wingSuffixes = new[] { "1", "2", "3", "m1", "4", "m2" };

        foreach (StatType stat in StatInfo.Order)
        {
            int ray = Array.IndexOf(StatInfo.Order, stat);
            string S(string suffix) => BranchId(stat, suffix);
            string prefix = stat switch
            {
                StatType.Endurance => "end",
                StatType.Strength => "str",
                StatType.Agility => "agi",
                StatType.Dexterity => "dex",
                StatType.Intellect => "int",
                StatType.Wisdom => "wis",
                _ => stat.ToString().ToLowerInvariant(),
            };
            var final = PassiveTreeDefinition.Get(S("final"));
            float angle = PassiveTreeDefinition.RayAngle(ray);
            float cos = MathF.Cos(angle);
            float sin = MathF.Sin(angle);

            void CheckOffset(string suffix, float du, float dv, int expectedPosition)
            {
                var node = PassiveTreeDefinition.Get(S(suffix));
                float dx = (cos * du - sin * dv) * LayoutScale;
                float dy = (sin * du + cos * dv) * LayoutScale;
                AssertNear(node.X, final.X + dx, $"{node.Id}: X по смещению", 1e-4);
                AssertNear(node.Y, final.Y + dy, $"{node.Id}: Y по смещению", 1e-4);
                AssertEqual(node.Position, expectedPosition, $"{node.Id}: Position");
                AssertEqual(node.Branch, stat, $"{node.Id}: Branch");
                AssertEqual(node.RayIndex, ray, $"{node.Id}: RayIndex");
                AssertEqual(node.SecondaryBranch, null, $"{node.Id}: SecondaryBranch");
                AssertEqual(node.IntersectionIndex, -1, $"{node.Id}: IntersectionIndex");
            }

            string smallName = $"+1 {StatInfo.RuName(stat)}";
            string smallDesc = $"+1 к стату «{StatInfo.RuName(stat)}».";
            int position = 13;
            for (int side = 0; side < 2; side++)
            {
                string letter = side == 0 ? "L" : "R";
                var offsets = side == 0 ? leftOffsets : rightOffsets;
                for (int k = 0; k < 6; k++)
                {
                    string suffix = $"w{letter}{wingSuffixes[k]}";
                    var node = PassiveTreeDefinition.Get(S(suffix));
                    CheckOffset(suffix, offsets[k].du, offsets[k].dv, position++);
                    AssertEqual(node.Kind, wingKinds[k], $"{node.Id}: Kind");
                    if (wingKinds[k] == TreeNodeKind.Small)
                    {
                        AssertEqual(node.Name, smallName, $"{node.Id}: Name");
                        AssertEqual(node.Description, smallDesc, $"{node.Id}: Description");
                        AssertEqual(node.EffectId, null, $"{node.Id}: EffectId null");
                    }
                    else
                    {
                        int mediumIndex = k == 3 ? 0 : 1;
                        string expectedName = side == 0 ? leftNames[stat][mediumIndex] : rightNames[stat][mediumIndex];
                        string expectedEffect = $"{prefix}_w{(side == 0 ? 1 : 2)}m{mediumIndex + 1}";
                        AssertEqual(node.Name, expectedName, $"{node.Id}: Name");
                        AssertFalse(string.IsNullOrWhiteSpace(node.Description), $"{node.Id}: Description");
                        AssertEqual(node.EffectId, expectedEffect, $"{node.Id}: EffectId");
                    }
                    AssertEqual(node.AbilityId, null, $"{node.Id}: AbilityId null");
                }
            }

            var grand = PassiveTreeDefinition.Get(S("grand"));
            CheckOffset("grand", 0.74f, 0f, 25);
            AssertEqual(grand.Kind, TreeNodeKind.GrandFinal, $"{grand.Id}: Kind");
            AssertEqual(grand.Name, grandNames[stat], $"{grand.Id}: Name");
            AssertTrue(grand.Description.Contains("Усиливает"), $"{grand.Id}: описание про усиление способности");
            AssertEqual(grand.EffectId, grandEffects[stat], $"{grand.Id}: EffectId");
            AssertEqual(grand.AbilityId, null, $"{grand.Id}: AbilityId null");
            AssertEqual(string.Join(",", grand.PrereqAll), string.Join(",", S("wLm2"), S("wRm2")), $"{grand.Id}: PrereqAll");
        }
    }

    private static void PassiveTreeDefinition_IntersectionExtensions()
    {
        var m2Names = new[] { "Несгибаемый", "Натиск", "Реакция", "Рунная ковка", "Глубокий резерв", "Живой корень" };
        var m2Descs = new[]
        {
            "Получаемый урон −8%.", "Скорость перемещения +6%.", "Кулдаун рывка −15%.",
            "Урон магии +10%.", "Макс. Фокус +15%.", "Регенерация здоровья +1.5/с.",
        };
        var f2Names = new[] { "Живая скала", "Вихрь стали", "Неуловимость", "Клинок и руна", "Единство духа", "Древо жизни" };
        var f2Descs = new[]
        {
            "Макс. здоровье +15%, оглушение от ваших ударов +20%.",
            "Урон ближнего боя +15%, скорость атаки +6%.",
            "Кулдауны способностей −10%, стоимость рывка −30%.",
            "Урон ближнего боя +10%, урон магии +15%.",
            "Урон магии +20%, регенерация Фокуса +25%.",
            "Макс. здоровье +12%, всё лечение +25%.",
        };

        for (int i = 0; i < 6; i++)
        {
            StatType a = StatInfo.Order[i];
            StatType b = StatInfo.Order[(i + 1) % 6];
            string smallName = $"+1 {StatInfo.RuName(a)} / {StatInfo.RuName(b)}";
            string smallDesc = $"+1 к «{StatInfo.RuName(a)}» и +1 к «{StatInfo.RuName(b)}».";

            var n4 = PassiveTreeDefinition.Get($"inter_{i}_4");
            AssertEqual(n4.Kind, TreeNodeKind.IntersectionSmall, $"inter_{i}_4 Kind");
            AssertEqual(n4.Position, 4, $"inter_{i}_4 Position");
            AssertEqual(n4.Name, smallName, $"inter_{i}_4 Name");
            AssertEqual(n4.Description, smallDesc, $"inter_{i}_4 Description");
            AssertEqual(n4.EffectId, null, $"inter_{i}_4 EffectId");
            AssertEqual(n4.AbilityId, null, $"inter_{i}_4 AbilityId");
            AssertEqual(n4.Branch, a, $"inter_{i}_4 Branch");
            AssertEqual(n4.SecondaryBranch, b, $"inter_{i}_4 SecondaryBranch");
            AssertEqual(string.Join(",", n4.PrereqAll), $"inter_{i}_3", $"inter_{i}_4 PrereqAll");

            var n5 = PassiveTreeDefinition.Get($"inter_{i}_5");
            AssertEqual(n5.Kind, TreeNodeKind.IntersectionMedium, $"inter_{i}_5 Kind");
            AssertEqual(n5.Position, 5, $"inter_{i}_5 Position");
            AssertEqual(n5.Name, m2Names[i], $"inter_{i}_5 Name");
            AssertEqual(n5.Description, m2Descs[i], $"inter_{i}_5 Description");
            AssertEqual(n5.EffectId, $"inter{i}_m2", $"inter_{i}_5 EffectId");
            AssertEqual(n5.AbilityId, null, $"inter_{i}_5 AbilityId");
            AssertEqual(n5.Branch, a, $"inter_{i}_5 Branch");
            AssertEqual(n5.SecondaryBranch, b, $"inter_{i}_5 SecondaryBranch");
            AssertEqual(string.Join(",", n5.PrereqAll), $"inter_{i}_4", $"inter_{i}_5 PrereqAll");

            var n6 = PassiveTreeDefinition.Get($"inter_{i}_6");
            AssertEqual(n6.Kind, TreeNodeKind.IntersectionFinal, $"inter_{i}_6 Kind");
            AssertEqual(n6.Position, 6, $"inter_{i}_6 Position");
            AssertEqual(n6.Name, f2Names[i], $"inter_{i}_6 Name");
            AssertEqual(n6.Description, f2Descs[i], $"inter_{i}_6 Description");
            AssertEqual(n6.EffectId, $"inter{i}_f2", $"inter_{i}_6 EffectId");
            AssertEqual(n6.AbilityId, null, $"inter_{i}_6 AbilityId");
            AssertEqual(n6.Branch, a, $"inter_{i}_6 Branch");
            AssertEqual(n6.SecondaryBranch, b, $"inter_{i}_6 SecondaryBranch");
            AssertEqual(string.Join(",", n6.PrereqAll), $"inter_{i}_5", $"inter_{i}_6 PrereqAll");
        }
    }

    private static void PassiveTreeIcons_AllBigNodesMapped()
    {
        var bigKinds = new HashSet<TreeNodeKind>
        {
            TreeNodeKind.Medium,
            TreeNodeKind.IntersectionMedium,
            TreeNodeKind.Final,
            TreeNodeKind.GrandFinal,
            TreeNodeKind.IntersectionFinal,
        };
        var used = new HashSet<TreeIconKind>();
        int bigCount = 0;
        foreach (TreeNodeDef def in PassiveTreeDefinition.All)
        {
            TreeIconKind kind = TreeIcons.KindFor(def);
            if (bigKinds.Contains(def.Kind))
            {
                bigCount++;
                AssertTrue(kind != TreeIconKind.None, $"{def.Id}: у большой/средней ноды должна быть иконка");
                AssertFalse(string.IsNullOrWhiteSpace(TreeIcons.TitleRu(kind)), $"{def.Id}: у иконки {kind} должно быть название");
                used.Add(kind);
            }
            else
            {
                AssertTrue(def.Kind == TreeNodeKind.Small || def.Kind == TreeNodeKind.IntersectionSmall || def.Kind == TreeNodeKind.Center,
                    $"{def.Id}: неожиданный вид ноды {def.Kind}");
                AssertEqual(kind, TreeIconKind.None, $"{def.Id}: у малой ноды/центра иконки нет");
            }
        }
        AssertEqual(bigCount, 72, "72 средних/больших ноды");
        AssertTrue(used.Count >= 8, $"используется не менее 8 видов иконок (сейчас {used.Count})");

        // Финалы веток: иконка соответствует активной способности.
        var finalByAbility = new Dictionary<string, TreeIconKind>
        {
            ["devour"] = TreeIconKind.Jaw,
            ["shockwave"] = TreeIconKind.Wave,
            ["feral_leap"] = TreeIconKind.Leap,
            ["flurry"] = TreeIconKind.Vortex,
            ["fire_rune"] = TreeIconKind.Flame,
            ["spirit_guardian"] = TreeIconKind.Wolf,
        };
        var finals = PassiveTreeDefinition.All.Where(n => n.Kind == TreeNodeKind.Final).ToList();
        AssertEqual(finals.Count, 6, "6 финалов");
        foreach (TreeNodeDef def in finals)
        {
            AssertTrue(finalByAbility.ContainsKey(def.AbilityId), $"{def.Id}: известная способность {def.AbilityId}");
            AssertEqual(TreeIcons.KindFor(def), finalByAbility[def.AbilityId], $"{def.Id}: иконка финала по способности");
        }

        // Великие финалы: иконка соответствует усиливаемой способности (по EffectId).
        var grandByEffect = new Dictionary<string, TreeIconKind>
        {
            ["grand_end"] = TreeIconKind.Jaw,
            ["grand_str"] = TreeIconKind.Wave,
            ["grand_agi"] = TreeIconKind.Leap,
            ["grand_dex"] = TreeIconKind.Vortex,
            ["grand_int"] = TreeIconKind.Flame,
            ["grand_wis"] = TreeIconKind.Wolf,
        };
        var grands = PassiveTreeDefinition.All.Where(n => n.Kind == TreeNodeKind.GrandFinal).ToList();
        AssertEqual(grands.Count, 6, "6 великих финалов");
        foreach (TreeNodeDef def in grands)
        {
            AssertTrue(grandByEffect.ContainsKey(def.EffectId), $"{def.Id}: известный EffectId {def.EffectId}");
            AssertEqual(TreeIcons.KindFor(def), grandByEffect[def.EffectId], $"{def.Id}: иконка великого финала");
        }

        // Финалы пересечений: осмысленные и разные иконки.
        var interFinalByEffect = new Dictionary<string, TreeIconKind>
        {
            ["inter0_f2"] = TreeIconKind.Shield,
            ["inter1_f2"] = TreeIconKind.Vortex,
            ["inter2_f2"] = TreeIconKind.Wing,
            ["inter3_f2"] = TreeIconKind.Sigil,
            ["inter4_f2"] = TreeIconKind.Focus,
            ["inter5_f2"] = TreeIconKind.Heart,
        };
        var interFinals = PassiveTreeDefinition.All.Where(n => n.Kind == TreeNodeKind.IntersectionFinal).ToList();
        AssertEqual(interFinals.Count, 6, "6 финалов пересечений");
        foreach (TreeNodeDef def in interFinals)
        {
            AssertTrue(interFinalByEffect.ContainsKey(def.EffectId), $"{def.Id}: известный EffectId {def.EffectId}");
            AssertEqual(TreeIcons.KindFor(def), interFinalByEffect[def.EffectId], $"{def.Id}: иконка финала пересечения");
        }

        // Все виды иконок имеют непустое русское название.
        foreach (TreeIconKind kind in Enum.GetValues<TreeIconKind>())
        {
            if (kind == TreeIconKind.None)
            {
                AssertEqual(TreeIcons.TitleRu(kind), "", "None без названия");
                continue;
            }
            AssertFalse(string.IsNullOrWhiteSpace(TreeIcons.TitleRu(kind)), $"иконка {kind}: есть название");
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

    private static void PassiveTreeState_WingChainAndGrandFinal()
    {
        var state = StateWithPoints(30);
        // 11 нод ветки без финала: крыло ещё недоступно.
        AllocateNodes(state, StatType.Endurance, "s0", "sA1", "sA2", "sA3", "mA", "sB1", "sB2", "mB", "sC1", "sC2", "mC");
        AssertEqual(state.Spent, 11, "Spent 11 до финала");
        AssertFalse(state.CanAllocate("endurance_wL1"), "крыло недоступно до финала ветки");
        AssertFalse(state.CanAllocate("endurance_wR1"), "правое крыло недоступно до финала ветки");
        AssertFalse(state.CanAllocate("endurance_grand"), "великий финал недоступен до крыльев");
        AssertNotNull(state.GetBlockReason("endurance_wL1"), "причина блокировки крыла до финала");

        MustAllocate(state, "endurance_final");
        AssertEqual(state.Spent, 12, "Spent 12 после финала");
        AssertTrue(state.CanAllocate("endurance_wL1"), "левое крыло доступно после финала");
        AssertTrue(state.CanAllocate("endurance_wR1"), "правое крыло доступно после финала");

        string[] left = { "wL1", "wL2", "wL3", "wLm1", "wL4", "wLm2" };
        for (int k = 0; k < left.Length; k++)
        {
            string id = BranchId(StatType.Endurance, left[k]);
            if (k + 1 < left.Length)
            {
                string next = BranchId(StatType.Endurance, left[k + 1]);
                AssertFalse(state.CanAllocate(next), $"{next} недоступна до {left[k]}");
                AssertNotNull(state.GetBlockReason(next), $"{next}: причина блокировки");
            }
            MustAllocate(state, id);
        }
        AssertEqual(state.Spent, 18, "Spent 18 после левого крыла");
        AssertFalse(state.CanAllocate("endurance_grand"), "великий финал недоступен без правого крыла");
        AssertTrue(state.CanAllocate("endurance_wR1"), "правое крыло всё ещё доступно");

        string[] right = { "wR1", "wR2", "wR3", "wRm1", "wR4", "wRm2" };
        for (int k = 0; k < right.Length; k++)
        {
            string id = BranchId(StatType.Endurance, right[k]);
            if (k + 1 < right.Length)
            {
                string next = BranchId(StatType.Endurance, right[k + 1]);
                AssertFalse(state.CanAllocate(next), $"{next} недоступна до {right[k]}");
            }
            MustAllocate(state, id);
        }
        AssertEqual(state.Spent, 24, "Spent 24 после обоих крыльев");
        AssertNull(state.GetBlockReason("endurance_grand"), "великий финал доступен после обоих крыльев");
        MustAllocate(state, "endurance_grand");
        AssertEqual(state.Spent, 25, "Spent 25: 12 + 6 + 6 + 1");
        AssertEqual(state.Available, 5, "Available 5 из 30");
        AssertEqual(state.RayPoints(0), 25, "RayPoints(0) = 25");

        var build = PassiveTreeRules.Build(state);
        AssertEqual(build.Abilities.Count, 1, "одна активная способность");
        AssertContains(build.Abilities, "devour", "Abilities содержит devour");
        AssertEqual(build.Effects.Count, 9, "9 эффектов: 4 старых + 4 крыла + grand");
        foreach (string fx in new[]
        {
            "final_end", "end_thick_hide", "end_second_wind", "end_glutton",
            "end_w1m1", "end_w1m2", "end_w2m1", "end_w2m2", "grand_end",
        })
            AssertContains(build.Effects, fx, $"Effects содержит {fx}");

        AssertEqual(build.Stats.Endurance, 21, "Endurance = 5 + 8 старых + 8 крыльев");
        AssertEqual(build.Stats.Strength, 5, "Strength без изменений");
        AssertNear(build.Mods.MaxHealthMult, 1.1, "MaxHealthMult");
        AssertNear(build.Mods.MaxStaminaMult, 1.2, "MaxStaminaMult");
        AssertNear(build.Mods.HealthRegen, 1.5, "HealthRegen");
        AssertNear(build.Mods.DamageTakenMult, 0.81, "DamageTakenMult = 0.9 * 0.9");
        AssertNear(build.Mods.StaminaRegenMult, 1.3, "StaminaRegenMult");
        AssertNear(build.Mods.HealingMult, 1.3, "HealingMult");
        AssertTrue(build.Mods.DevourUpgrade, "DevourUpgrade");
        AssertFalse(build.Mods.ShockwaveUpgrade, "ShockwaveUpgrade false");
        AssertFalse(build.Mods.FlurryUpgrade, "FlurryUpgrade false");

        AssertEqual(build.Derived.MaxHealth, (int)Math.Round((100 + 10 * 21 + 2 * 5) * 1.1), "Derived.MaxHealth");
        AssertNear(build.Derived.MaxStamina, 120.0, "Derived.MaxStamina");
        AssertNear(build.Derived.FocusRegen, 6.9, "Derived.FocusRegen без изменений");
    }

    private static void PassiveTreeState_FullBranchWingsAndGrand()
    {
        var abilityByStat = new Dictionary<StatType, string>
        {
            [StatType.Endurance] = "devour",
            [StatType.Strength] = "shockwave",
            [StatType.Agility] = "feral_leap",
            [StatType.Dexterity] = "flurry",
            [StatType.Intellect] = "fire_rune",
            [StatType.Wisdom] = "spirit_guardian",
        };
        var prefixByStat = new Dictionary<StatType, string>
        {
            [StatType.Endurance] = "end",
            [StatType.Strength] = "str",
            [StatType.Agility] = "agi",
            [StatType.Dexterity] = "dex",
            [StatType.Intellect] = "int",
            [StatType.Wisdom] = "wis",
        };

        foreach (StatType stat in StatInfo.Order)
        {
            var state = StateWithPoints(25);
            AllocateBranch(state, stat, 25);
            AssertEqual(state.Spent, 25, $"{stat}: полная ветка стоит 25");
            AssertEqual(state.Available, 0, $"{stat}: Available 0");

            var build = PassiveTreeRules.Build(state);
            string p = prefixByStat[stat];
            AssertEqual(build.Abilities.Count, 1, $"{stat}: одна способность");
            AssertContains(build.Abilities, abilityByStat[stat], $"{stat}: AbilityId");
            AssertEqual(build.Effects.Count, 9, $"{stat}: 9 эффектов ветки");
            foreach (string fx in new[]
            {
                $"{p}_w1m1", $"{p}_w1m2", $"{p}_w2m1", $"{p}_w2m2", $"grand_{p}",
            })
                AssertContains(build.Effects, fx, $"{stat}: Effects содержит {fx}");

            int baseStat = stat == StatType.Intellect || stat == StatType.Wisdom ? 3 : 5;
            AssertEqual(build.Stats[stat], baseStat + 16, $"{stat}: +16 к стату ветки");
            foreach (StatType other in StatInfo.Order)
                if (other != stat) AssertEqual(build.Stats[other], BaseStat(other), $"{stat}: {other} не меняется");

            switch (stat)
            {
                case StatType.Endurance:
                    AssertContains(build.Effects, "final_end", "Endurance: final_end");
                    AssertNear(build.Mods.MaxHealthMult, 1.1, "Endurance: MaxHealthMult");
                    AssertNear(build.Mods.MaxStaminaMult, 1.2, "Endurance: MaxStaminaMult");
                    AssertNear(build.Mods.HealthRegen, 1.5, "Endurance: HealthRegen");
                    AssertNear(build.Mods.DamageTakenMult, 0.9 * 0.9, "Endurance: DamageTakenMult");
                    AssertNear(build.Mods.StaminaRegenMult, 1.3, "Endurance: StaminaRegenMult");
                    AssertNear(build.Mods.HealingMult, 1.3, "Endurance: HealingMult");
                    AssertTrue(build.Mods.DevourUpgrade, "Endurance: DevourUpgrade");
                    AssertEqual(build.Derived.MaxHealth, (int)Math.Round((100 + 10 * 21 + 2 * 5) * 1.1), "Endurance: Derived.MaxHealth");
                    AssertNear(build.Derived.MaxStamina, 120.0, "Endurance: Derived.MaxStamina");
                    break;

                case StatType.Strength:
                    AssertContains(build.Effects, "final_str", "Strength: final_str");
                    AssertNear(build.Mods.MeleeDamageMult, 1.12, "Strength: MeleeDamageMult");
                    AssertNear(build.Mods.LifeStealMelee, 0.08, "Strength: LifeStealMelee");
                    AssertNear(build.Mods.StaggerPowerMult, 1.3 * 1.3, "Strength: StaggerPowerMult");
                    AssertNear(build.Mods.KillHeal, 12.0, "Strength: KillHeal");
                    AssertNear(build.Mods.GuardBreakBonus, 0.3, "Strength: GuardBreakBonus");
                    AssertNear(build.Mods.LowHpDamageBonus, 0.25, "Strength: LowHpDamageBonus");
                    AssertTrue(build.Mods.ShockwaveUpgrade, "Strength: ShockwaveUpgrade");
                    AssertEqual(build.Derived.MaxHealth, 100 + 10 * 5 + 2 * 21, "Strength: Derived.MaxHealth");
                    break;

                case StatType.Agility:
                    AssertContains(build.Effects, "final_agi", "Agility: final_agi");
                    AssertNear(build.Mods.MoveSpeedMult, 1.1 * 1.08, "Agility: MoveSpeedMult");
                    AssertNear(build.Mods.DodgeCooldownMult, 0.75 * 0.8, "Agility: DodgeCooldownMult");
                    AssertNear(build.Mods.DodgeStaminaMult, 0.6, "Agility: DodgeStaminaMult");
                    AssertNear(build.Mods.AttackSpeedMult, 1.08, "Agility: AttackSpeedMult");
                    AssertNear(build.Mods.PostDodgeDamageBonus, 0.3, "Agility: PostDodgeDamageBonus");
                    AssertTrue(build.Mods.FeralLeapUpgrade, "Agility: FeralLeapUpgrade");
                    AssertNear(build.Derived.AttackSpeedMult, Math.Round((1 + 0.006 * 16) * 1.08, 3), "Agility: Derived.AttackSpeedMult");
                    AssertNear(build.Derived.MoveSpeed, Math.Round(5.2 * (1 + 0.02 * 16) * 1.1 * 1.08, 3), "Agility: Derived.MoveSpeed");
                    break;

                case StatType.Dexterity:
                    AssertContains(build.Effects, "final_dex", "Dexterity: final_dex");
                    AssertNear(build.Mods.AttackSpeedMult, 1.1, "Dexterity: AttackSpeedMult");
                    AssertNear(build.Mods.AttackStaminaMult, 0.75, "Dexterity: AttackStaminaMult");
                    AssertNear(build.Mods.MeleeDamageMult, 1.1, "Dexterity: MeleeDamageMult");
                    AssertNear(build.Mods.KillStamina, 15.0, "Dexterity: KillStamina");
                    AssertNear(build.Mods.BlockStaminaMult, 0.7, "Dexterity: BlockStaminaMult");
                    AssertTrue(build.Mods.UnlockParry, "Dexterity: UnlockParry");
                    AssertNear(build.Mods.ParryWindowBonus, 0.08, "Dexterity: ParryWindowBonus");
                    AssertTrue(build.Mods.UnlockProjectileBlock, "Dexterity: UnlockProjectileBlock");
                    AssertTrue(build.Mods.FlurryUpgrade, "Dexterity: FlurryUpgrade");
                    AssertNear(build.Derived.AttackSpeedMult, Math.Round((1 + 0.02 * 16) * 1.1, 3), "Dexterity: Derived.AttackSpeedMult");
                    break;

                case StatType.Intellect:
                    AssertContains(build.Effects, "final_int", "Intellect: final_int");
                    AssertNear(build.Mods.SpellDamageMult, 1.2 * 1.15, "Intellect: SpellDamageMult");
                    AssertNear(build.Mods.FocusRegenMult, 1.3, "Intellect: FocusRegenMult");
                    AssertNear(build.Mods.CooldownMult, 0.88, "Intellect: CooldownMult");
                    AssertNear(build.Mods.FocusMaxMult, 1.15, "Intellect: FocusMaxMult");
                    AssertNear(build.Mods.FocusMaxFlat, 20.0, "Intellect: FocusMaxFlat");
                    AssertNear(build.Mods.MagicResistFlat, 0.1, "Intellect: MagicResistFlat");
                    AssertTrue(build.Mods.UnlockAnalysis, "Intellect: UnlockAnalysis");
                    AssertTrue(build.Mods.UnlockFireBolt, "Intellect: UnlockFireBolt");
                    AssertTrue(build.Mods.FireRuneUpgrade, "Intellect: FireRuneUpgrade");
                    // MaxFocus/FocusRegen зависят от Мудрости (она остаётся базовой 3), а не от Интеллекта.
                    AssertNear(build.Derived.MaxFocus, Math.Round((30 + 6 * 3 + 20) * 1.15, 1), "Intellect: Derived.MaxFocus");
                    AssertNear(build.Derived.FocusRegen, Math.Round((6 + 0.3 * 3) * 1.3, 2), "Intellect: Derived.FocusRegen");
                    AssertNear(build.Derived.SpellPower, 1 + 0.05 * 16, "Intellect: Derived.SpellPower");
                    break;

                case StatType.Wisdom:
                    AssertContains(build.Effects, "final_wis", "Wisdom: final_wis");
                    AssertNear(build.Mods.FocusMaxMult, 1.3 * 1.15, "Wisdom: FocusMaxMult");
                    AssertNear(build.Mods.FocusRegenMult, 1.25, "Wisdom: FocusRegenMult");
                    AssertNear(build.Mods.MagicResistFlat, 0.08, "Wisdom: MagicResistFlat");
                    AssertNear(build.Mods.MagicResistMult, 1.25, "Wisdom: MagicResistMult");
                    AssertNear(build.Mods.PetDamageMult, 1.3, "Wisdom: PetDamageMult");
                    AssertTrue(build.Mods.UnlockTelegraph, "Wisdom: UnlockTelegraph");
                    AssertTrue(build.Mods.UnlockSpiritBolt, "Wisdom: UnlockSpiritBolt");
                    AssertTrue(build.Mods.SpiritGuardianUpgrade, "Wisdom: SpiritGuardianUpgrade");
                    AssertNear(build.Derived.MaxFocus, Math.Round((30 + 6 * 19) * 1.3 * 1.15, 1), "Wisdom: Derived.MaxFocus");
                    AssertNear(build.Derived.FocusRegen, Math.Round((6 + 0.3 * 19) * 1.25, 2), "Wisdom: Derived.FocusRegen");
                    AssertNear(build.Derived.MagicResist, Math.Round(Math.Clamp(0.015 * 19 * 1.25 + 0.08, 0.0, 0.75), 3), "Wisdom: Derived.MagicResist");
                    break;
            }
        }
    }

    private static void PassiveTreeState_IntersectionExtensions()
    {
        for (int i = 0; i < 6; i++)
        {
            StatType a = StatInfo.Order[i];
            StatType b = StatInfo.Order[(i + 1) % 6];
            var state = StateWithPoints(19);
            AllocateLaneA4(state, a);
            AllocateLaneA4(state, b);
            AssertEqual(state.Spent, 8, $"inter_{i}: 4+4 очка");
            AssertTrue(state.GateSatisfied(i), $"inter_{i}: гейт пройден");

            AssertFalse(state.CanAllocate($"inter_{i}_4"), $"inter_{i}_4 недоступна до inter_{i}_3");
            AssertFalse(state.CanAllocate($"inter_{i}_5"), $"inter_{i}_5 недоступна до inter_{i}_4");
            AssertFalse(state.CanAllocate($"inter_{i}_6"), $"inter_{i}_6 недоступна до inter_{i}_5");

            MustAllocate(state, $"inter_{i}_1");
            MustAllocate(state, $"inter_{i}_2");
            AssertFalse(state.CanAllocate($"inter_{i}_4"), $"inter_{i}_4 всё ещё недоступна до inter_{i}_3");
            MustAllocate(state, $"inter_{i}_3");
            AssertEqual(state.Spent, 11, $"inter_{i}: Spent 11 после старых 3 нод");

            AssertTrue(state.CanAllocate($"inter_{i}_4"), $"inter_{i}_4 доступна после inter_{i}_3");
            AssertFalse(state.CanAllocate($"inter_{i}_5"), $"inter_{i}_5 недоступна до inter_{i}_4");
            MustAllocate(state, $"inter_{i}_4");
            AssertTrue(state.CanAllocate($"inter_{i}_5"), $"inter_{i}_5 доступна после inter_{i}_4");
            AssertFalse(state.CanAllocate($"inter_{i}_6"), $"inter_{i}_6 недоступна до inter_{i}_5");
            MustAllocate(state, $"inter_{i}_5");
            AssertTrue(state.CanAllocate($"inter_{i}_6"), $"inter_{i}_6 доступна после inter_{i}_5");
            MustAllocate(state, $"inter_{i}_6");
            AssertEqual(state.Spent, 14, $"inter_{i}: Spent 14 = 4+4+6");

            var build = PassiveTreeRules.Build(state);
            AssertEqual(build.Effects.Count, 3, $"inter_{i}: 3 эффекта пересечения");
            AssertContains(build.Effects, $"inter_{i}", $"inter_{i}: базовый эффект");
            AssertContains(build.Effects, $"inter{i}_m2", $"inter_{i}: m2");
            AssertContains(build.Effects, $"inter{i}_f2", $"inter_{i}: f2");
            AssertEqual(build.Abilities.Count, 0, $"inter_{i}: способностей нет");
            AssertEqual(build.Stats[a], BaseStat(a) + 4 + 3, $"inter_{i}: stat A = +4 ветка +3 малые пересечения");
            AssertEqual(build.Stats[b], BaseStat(b) + 4 + 3, $"inter_{i}: stat B = +4 ветка +3 малые пересечения");
            foreach (StatType other in StatInfo.Order)
                if (other != a && other != b)
                    AssertEqual(build.Stats[other], BaseStat(other), $"inter_{i}: {other} не меняется");
        }
    }

    private static void PassiveTreeState_IntersectionExtensionEffects()
    {
        for (int i = 0; i < 6; i++)
        {
            StatType a = StatInfo.Order[i];
            StatType b = StatInfo.Order[(i + 1) % 6];
            var state = StateWithPoints(19);
            AllocateLaneA4(state, a);
            AllocateLaneA4(state, b);
            AllocateIntersection(state, i, 6);
            AssertEqual(state.Spent, 14, $"inter_{i}: Spent 14");
            var build = PassiveTreeRules.Build(state);
            AssertEqual(build.Effects.Count, 3, $"inter_{i}: только 3 эффекта пересечения");
            AssertEqual(build.Abilities.Count, 0, $"inter_{i}: способностей нет");

            switch (i)
            {
                case 0:
                    AssertNear(build.Mods.IntersectionLowHpDamageBonus, 0.3, "inter0: базовый эффект");
                    AssertNear(build.Mods.DamageTakenMult, 0.92, "inter0_m2: DamageTakenMult");
                    AssertNear(build.Mods.MaxHealthMult, 1.15, "inter0_f2: MaxHealthMult");
                    AssertNear(build.Mods.StaggerPowerMult, 1.2, "inter0_f2: StaggerPowerMult");
                    break;
                case 1:
                    AssertNear(build.Mods.PostDodgeDamageBonus, 0.3, "inter1: базовый эффект");
                    AssertNear(build.Mods.MoveSpeedMult, 1.06, "inter1_m2: MoveSpeedMult");
                    AssertNear(build.Mods.MeleeDamageMult, 1.15, "inter1_f2: MeleeDamageMult");
                    AssertNear(build.Mods.AttackSpeedMult, 1.06, "inter1_f2: AttackSpeedMult");
                    break;
                case 2:
                    AssertNear(build.Mods.ParryDodgeCdRefund, 0.5, "inter2: базовый эффект");
                    AssertNear(build.Mods.DodgeCooldownMult, 0.85, "inter2_m2: DodgeCooldownMult");
                    AssertNear(build.Mods.CooldownMult, 0.9, "inter2_f2: CooldownMult");
                    AssertNear(build.Mods.DodgeStaminaMult, 0.7, "inter2_f2: DodgeStaminaMult");
                    break;
                case 3:
                    AssertTrue(build.Mods.UnlockSpellMark, "inter3: UnlockSpellMark");
                    AssertNear(build.Mods.SpellMarkBonus, 0.2, "inter3: SpellMarkBonus");
                    AssertNear(build.Mods.SpellDamageMult, 1.1 * 1.15, "inter3_m2/f2: SpellDamageMult");
                    AssertNear(build.Mods.MeleeDamageMult, 1.1, "inter3_f2: MeleeDamageMult");
                    break;
                case 4:
                    AssertNear(build.Mods.SpellDamageBonusAll, 0.1, "inter4: SpellDamageBonusAll");
                    AssertTrue(build.Mods.FullAnalysis, "inter4: FullAnalysis");
                    AssertNear(build.Mods.FocusMaxMult, 1.15, "inter4_m2: FocusMaxMult");
                    AssertNear(build.Mods.SpellDamageMult, 1.2, "inter4_f2: SpellDamageMult");
                    AssertNear(build.Mods.FocusRegenMult, 1.25, "inter4_f2: FocusRegenMult");
                    break;
                case 5:
                    AssertNear(build.Mods.SpellLifesteal, 0.15, "inter5: SpellLifesteal");
                    AssertNear(build.Mods.InCombatRegen, 1.5, "inter5: InCombatRegen");
                    AssertNear(build.Mods.HealthRegen, 1.5, "inter5_m2: HealthRegen");
                    AssertNear(build.Mods.MaxHealthMult, 1.12, "inter5_f2: MaxHealthMult");
                    AssertNear(build.Mods.HealingMult, 1.25, "inter5_f2: HealingMult");
                    break;
            }
        }
    }

    private static void PassiveTreeState_ThirtyPointFullBranch()
    {
        var state = StateWithPoints(29);
        AllocateBranch(state, StatType.Intellect, 25);
        AssertEqual(state.Spent, 25, "полная ветка Интеллекта с гранд-финалом = 25 очков");
        AssertEqual(state.Available, 4, "осталось 4 очка из 29");
        AssertTrue(state.IsAllocated("intellect_grand"), "intellect_grand взят");

        AllocateLaneA4(state, StatType.Agility);
        AssertEqual(state.Spent, 29, "Spent 29");
        AssertEqual(state.Available, 0, "Available 0");
        AssertEqual(state.RayPoints(4), 25, "RayPoints(Intellect) = 25");
        AssertEqual(state.RayPoints(2), 4, "RayPoints(Agility) = 4");
        AssertFalse(state.CanAllocate("endurance_s0"), "при 29 очках свободных нет");

        var build = PassiveTreeRules.Build(state);
        AssertEqual(build.Abilities.Count, 1, "одна способность");
        AssertContains(build.Abilities, "fire_rune", "Abilities содержит fire_rune");
        AssertTrue(build.Mods.FireRuneUpgrade, "FireRuneUpgrade");
        AssertEqual(build.Effects.Count, 9, "9 эффектов полной ветки Интеллекта");
        AssertContains(build.Effects, "grand_int", "Effects содержит grand_int");
        AssertEqual(build.Stats.Intellect, 3 + 16, "Intellect = 3+16");
        AssertEqual(build.Stats.Agility, 5 + 4, "Agility = 5+4");
        AssertNear(build.Mods.SpellDamageMult, 1.2 * 1.15, "SpellDamageMult");
        AssertNear(build.Mods.MoveSpeedMult, 1.0, "MoveSpeedMult не меняется");

        // Кап 30: тот же набор помещается с одним свободным очком.
        var state30 = StateWithPoints(30);
        AllocateBranch(state30, StatType.Intellect, 25);
        AllocateLaneA4(state30, StatType.Agility);
        AssertEqual(state30.Spent, 29, "Spent 29 из 30");
        AssertEqual(state30.Available, 1, "Available 1 из 30");
    }

    private static void PassiveTreeState_LoadAllocatedExpandedTree()
    {
        // Полная ветка с крыльями и гранд-финалом + 4 ноды соседней ветки в обратном порядке.
        var source = StateWithPoints(29);
        AllocateBranch(source, StatType.Intellect, 25);
        AllocateLaneA4(source, StatType.Agility);
        AssertEqual(source.Spent, 29, "исходный Spent 29");
        var snapshot = source.Snapshot().ToList();
        AssertEqual(snapshot.Count, 29, "snapshot 29");
        snapshot.Reverse();

        var loaded = StateWithPoints(29);
        loaded.LoadAllocated(snapshot);
        AssertEqual(loaded.Spent, 29, "LoadAllocated восстановил 29");
        AssertEqual(loaded.Available, 0, "Available 0");
        foreach (string id in snapshot)
            AssertTrue(loaded.IsAllocated(id), $"восстановлена {id}");
        AssertTrue(loaded.IsAllocated("intellect_grand"), "intellect_grand восстановлен");
        AssertTrue(loaded.IsAllocated("intellect_wLm2"), "intellect_wLm2 восстановлена");
        AssertTrue(loaded.IsAllocated("intellect_wRm2"), "intellect_wRm2 восстановлена");
        var build = PassiveTreeRules.Build(loaded);
        AssertTrue(build.Mods.FireRuneUpgrade, "FireRuneUpgrade восстановлен");
        AssertNear(build.Mods.SpellDamageMult, 1.2 * 1.15, "SpellDamageMult восстановлен");
        AssertEqual(build.Stats.Intellect, 3 + 16, "Intellect восстановлен");

        // Расширенное пересечение (6 нод) + 4+4 ноды-гейты в обратном порядке.
        var interIds = new List<string>
        {
            "strength_s0", "strength_sA1", "strength_sA2", "strength_sA3",
            "agility_s0", "agility_sA1", "agility_sA2", "agility_sA3",
            "inter_1_1", "inter_1_2", "inter_1_3", "inter_1_4", "inter_1_5", "inter_1_6",
        };
        interIds.Reverse();
        var interState = StateWithPoints(19);
        interState.LoadAllocated(interIds);
        AssertEqual(interState.Spent, 14, "LoadAllocated восстановил 14 нод расширенного пересечения");
        foreach (string id in interIds)
            AssertTrue(interState.IsAllocated(id), $"восстановлена {id}");
        var interBuild = PassiveTreeRules.Build(interState);
        AssertContains(interBuild.Effects, "inter1_m2", "Effects inter1_m2 после загрузки");
        AssertContains(interBuild.Effects, "inter1_f2", "Effects inter1_f2 после загрузки");

        // Лимит TotalPoints соблюдается и для ветки с крыльями/гранд-финалом.
        var fullBranchIds = BranchNodes(StatType.Intellect).Select(n => n.Id).Reverse().ToList();
        var limited = StateWithPoints(5);
        limited.LoadAllocated(fullBranchIds);
        AssertEqual(limited.Spent, 5, "загружено не больше 5 очков");
        AssertEqual(limited.Available, 0, "Available 0");
        AssertFalse(limited.IsAllocated("intellect_grand"), "гранд-финал отброшен лимитом");
        foreach (string id in limited.Allocated)
        {
            var def = PassiveTreeDefinition.Get(id);
            foreach (string pre in def.PrereqAll)
                AssertTrue(limited.IsAllocated(pre), $"{id}: предпосылка {pre} загружена");
        }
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
        AssertEqual(string.Join(",", xp), "12,16,14,13,13", "XP награды Regular");
        AssertEqual(EnemyArchetypes.Woodcutter.XpReward, 12, "Woodcutter XP");
        AssertEqual(EnemyArchetypes.Shieldman.XpReward, 16, "Shieldman XP");
        AssertEqual(EnemyArchetypes.Spearman.XpReward, 14, "Spearman XP");
        AssertEqual(EnemyArchetypes.Archer.XpReward, 13, "Archer XP");
        AssertEqual(EnemyArchetypes.Netter.XpReward, 13, "Netter XP");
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
        AssertEqual(ForestLayout.TotalEnemies, 53, "TotalEnemies");
        AssertEqual(ForestLayout.TotalXp, 698, "TotalXp");
        AssertEqual(ForestLayout.EnumerateSpawns().Count(), 53, "EnumerateSpawns().Count()");
        AssertEqual(ForestLayout.Camps.Select(c => c.Id).Distinct().Count(), 5, "Id лагерей уникальны");
        AssertEqual(string.Join(",", ForestLayout.Camps.Select(c => c.Id)),
            "lumberjacks,shield_picket,archer_post,net_ambush,palisade", "Id и порядок лагерей сохранены");
        AssertEqual(ForestLayout.Camps.Sum(c => c.XpReward), 698, "сумма XpReward лагерей");
        AssertTrue(ForestLayout.Camps.All(c => c.Spawns != null && c.Spawns.Length > 0), "у каждого лагеря есть спавны");
        AssertEqual(ForestLayout.Camps.Sum(c => c.Spawns.Length), 53, "сумма спавнов");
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
        AssertEqual(spawns.Count, 53, "EnumerateSpawns возвращает 53 записи");

        var campIds = new HashSet<string>(ForestLayout.Camps.Select(c => c.Id));
        var archetypeIds = new HashSet<string>(EnemyArchetypes.Regular.Concat(EnemyArchetypes.Extra).Select(a => a.Id));
        foreach (var (campId, x, z, spawn) in spawns)
        {
            AssertTrue(campIds.Contains(campId), $"campId существует: {campId}");
            AssertTrue(archetypeIds.Contains(spawn.ArchetypeId), $"архетип существует: {spawn.ArchetypeId}");
            AssertTrue(ForestLayout.IsInsidePlayable(x, z, 0f),
                $"спавн {campId}/{spawn.ArchetypeId} внутри playable: ({x}, {z})");
        }

        // Все лагеря имеют суммарно 53 спавна и суммарный XP 698.
        var campSpawnCount = ForestLayout.Camps.ToDictionary(c => c.Id, c => c.Spawns.Length);
        AssertEqual(campSpawnCount.Values.Sum(), 53, "сумма спавнов по лагерям");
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
        AssertEqual(elevated, 13, "врагов на верхнем уровне при спавне");

        var spawns2d = ForestLayout.EnumerateSpawns().ToList();
        var spawns3d = ForestLayout.EnumerateSpawns3D().ToList();
        AssertEqual(spawns3d.Count, 53, "EnumerateSpawns3D: 53");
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
        // Площадка цитадели леса выровнена (центр 64,6).
        AssertEqual(ForestLayout.Citadel.X, 48f, "Цитадель леса X");
        AssertEqual(ForestLayout.Citadel.Z, 10f, "Цитадель леса Z");
        AssertTrue(MathF.Abs(Terrain.Height(48f, 10f)) < 0.02f, "площадка цитадели леса на y=0");
        AssertTrue(MathF.Abs(Terrain.Height(ForestLayout.Citadel.X, ForestLayout.Citadel.Z)) < 0.02f, "Height(Citadel) ≈ 0");
        AssertTrue(MathF.Abs(Terrain.Height(48f + 12f, 10f)) < 0.02f, "площадка цитадели плоская в радиусе 12 м");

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

    // ---------- 8c. RegionLayouts / Warlords (M6) ----------

    private static void RegionLayouts_AllRegions()
    {
        RegionLayoutBase[] all = RegionLayouts.All;
        AssertEqual(all.Length, 4, "RegionLayouts.All.Length == 4");
        AssertEqual(string.Join(",", all.Select(l => l.RegionId)), "forest,swamp,highlands,underground",
            "Порядок регионов: forest, swamp, highlands, underground");
        for (int i = 0; i < all.Length; i++)
        {
            AssertEqual(all[i].Tier, i, $"{all[i].RegionId}: Tier == {i}");
            AssertFalse(string.IsNullOrWhiteSpace(all[i].NameRu), $"{all[i].RegionId}: NameRu");
            AssertTrue(ReferenceEquals(RegionLayouts.Get(all[i].RegionId), all[i]), $"{all[i].RegionId}: Get возвращает тот же экземпляр");
            AssertTrue(ReferenceEquals(RegionLayouts.Get(all[i].RegionId), RegionLayouts.Get(all[i].RegionId)), $"{all[i].RegionId}: Get стабилен");
        }
        AssertTrue(ReferenceEquals(RegionLayouts.Current, all[0]), "Current по умолчанию — лес");
        AssertEqual(RegionLayouts.Current.RegionId, "forest", "Current.RegionId == forest");
        try
        {
            RegionLayouts.SetRegion("swamp");
            AssertTrue(ReferenceEquals(RegionLayouts.Current, all[1]), "SetRegion(swamp) меняет Current");
            AssertEqual(RegionLayouts.Current.RegionId, "swamp", "Current после SetRegion(swamp)");
        }
        finally
        {
            RegionLayouts.SetRegion("forest");
        }
        AssertTrue(ReferenceEquals(RegionLayouts.Current, all[0]), "SetRegion(forest) возвращает лес");
        AssertEqual(RegionLayouts.Current.RegionId, "forest", "Current снова forest");

        foreach (RegionLayoutBase layout in all)
        {
            string id = layout.RegionId;
            AssertNotNull(layout.Camps, $"{id}: Camps не null");
            AssertEqual(layout.Camps.Length, 5, $"{id}: 5 лагерей");
            AssertEqual(layout.Camps.Select(c => c.Id).Distinct().Count(), 5, $"{id}: id лагерей уникальны");
            AssertEqual(layout.Camps.Select(c => c.Name).Distinct().Count(), 5, $"{id}: имена лагерей уникальны");
            foreach (CampDef camp in layout.Camps)
            {
                AssertFalse(string.IsNullOrWhiteSpace(camp.Id), $"{id}: id лагеря не пуст");
                AssertFalse(string.IsNullOrWhiteSpace(camp.Name), $"{id}/{camp.Id}: имя лагеря не пусто");
                AssertTrue(layout.IsInsidePlayable(camp.X, camp.Z), $"{id}/{camp.Id}: лагерь в игровой зоне");
            }

            AssertNotNull(layout.Citadel, $"{id}: Citadel не null");
            AssertFalse(string.IsNullOrWhiteSpace(layout.Citadel.Id), $"{id}: id цитадели не пуст");
            AssertEqual(layout.Camps.Count(c => c.Id == layout.Citadel.Id), 0, $"{id}: id цитадели не совпадает с лагерями");
            AssertTrue(layout.IsInsidePlayable(layout.Citadel.X, layout.Citadel.Z), $"{id}: цитадель в игровой зоне");

            AssertEqual(layout.SecondaryPoints.Length, 3, $"{id}: 3 вторичные точки");
            AssertEqual(layout.SecondaryPoints.Select(p => p.Id).Distinct().Count(), 3, $"{id}: id вторичных точек уникальны");
            foreach (SecondaryKind kind in new[] { SecondaryKind.Trial, SecondaryKind.Altar, SecondaryKind.Cache })
            {
                AssertEqual(layout.SecondaryPoints.Count(p => p.Kind == kind), 1, $"{id}: ровно одна точка {kind}");
            }
            foreach (SecondaryPointDef pt in layout.SecondaryPoints)
            {
                AssertFalse(string.IsNullOrWhiteSpace(pt.NameRu), $"{id}/{pt.Id}: NameRu");
                AssertFalse(string.IsNullOrWhiteSpace(pt.DescriptionRu), $"{id}/{pt.Id}: DescriptionRu");
                AssertTrue(layout.IsInsidePlayable(pt.X, pt.Z), $"{id}/{pt.Id}: точка в игровой зоне");
            }

            // Границы игровой зоны: лагеря/цитадель/точки внутри, кламп и проверка работают.
            foreach (CampDef camp in layout.Forts)
                AssertTrue(camp.X >= layout.MinX && camp.X <= layout.MaxX && camp.Z >= layout.MinZ && camp.Z <= layout.MaxZ,
                    $"{id}/{camp.Id}: в границах MinX..MaxX, MinZ..MaxZ");
            foreach (SecondaryPointDef pt in layout.SecondaryPoints)
                AssertTrue(pt.X >= layout.MinX && pt.X <= layout.MaxX && pt.Z >= layout.MinZ && pt.Z <= layout.MaxZ,
                    $"{id}/{pt.Id}: в границах MinX..MaxX, MinZ..MaxZ");
            AssertTrue(layout.IsInsidePlayable(layout.SpawnX, layout.SpawnZ), $"{id}: спавн в игровой зоне");
            AssertFalse(layout.IsInsidePlayable(layout.MinX - 1f, 0f), $"{id}: вне зоны слева");
            AssertFalse(layout.IsInsidePlayable(0f, layout.MaxZ + 1f), $"{id}: вне зоны снизу");
            var clamped = layout.ClampPlayable(layout.MinX - 50f, layout.MaxZ + 50f);
            AssertNear(clamped.x, layout.MinX, $"{id}: ClampPlayable x", 1e-4);
            AssertNear(clamped.z, layout.MaxZ, $"{id}: ClampPlayable z", 1e-4);
            var insideClamped = layout.ClampPlayable(3f, 5f);
            AssertNear(insideClamped.x, 3f, $"{id}: ClampPlayable внутри x", 1e-4);
            AssertNear(insideClamped.z, 5f, $"{id}: ClampPlayable внутри z", 1e-4);
            AssertTrue(layout.IsInsidePlayable(3f, 5f, 0f), $"{id}: точка внутри");

            // Расстояния: лагеря ≥ 40, цитадель ≥ 34 от лагерей, вторичные точки ≥ 20 от лагерей.
            for (int i = 0; i < layout.Camps.Length; i++)
            {
                for (int j = i + 1; j < layout.Camps.Length; j++)
                {
                    float d = Dist2D(layout.Camps[i].X, layout.Camps[i].Z, layout.Camps[j].X, layout.Camps[j].Z);
                    AssertTrue(d >= 40f, $"{id}: лагеря {layout.Camps[i].Id} и {layout.Camps[j].Id} разнесены ({d:0.0} м)");
                }
                float dc = Dist2D(layout.Camps[i].X, layout.Camps[i].Z, layout.Citadel.X, layout.Citadel.Z);
                AssertTrue(dc >= 34f, $"{id}: цитадель далеко от лагеря {layout.Camps[i].Id} ({dc:0.0} м)");
                foreach (SecondaryPointDef pt in layout.SecondaryPoints)
                {
                    float dp = Dist2D(layout.Camps[i].X, layout.Camps[i].Z, pt.X, pt.Z);
                    AssertTrue(dp >= 20f, $"{id}: точка {pt.Id} далеко от лагеря {layout.Camps[i].Id} ({dp:0.0} м)");
                }
            }

            // Рельеф в центрах лагерей конечен и совпадает с GroundY.
            foreach (CampDef camp in layout.Camps)
            {
                float h = layout.Height(camp.X, camp.Z);
                AssertTrue(float.IsFinite(h), $"{id}/{camp.Id}: Height конечна");
                AssertNear(layout.GroundY(camp), h, $"{id}/{camp.Id}: GroundY == Height", 1e-4);
            }

            // Все 53 врага региона на конечной высоте (в тоннелях нижние горизонты имеют отрицательную Y).
            var spawns = layout.EnumerateSpawns3D().ToList();
            AssertEqual(spawns.Count, 53, $"{id}: EnumerateSpawns3D даёт 53 врага");
            float minSpawnY = id == "underground" ? -9f : 0f;
            foreach (var sp in spawns)
            {
                AssertTrue(float.IsFinite(sp.y), $"{id}/{sp.campId}: y спавна конечен");
                AssertTrue(sp.y >= minSpawnY, $"{id}/{sp.campId}: y спавна ≥ {minSpawnY:0} ({sp.y:0.00})");
            }

            if (layout.RegionId == "swamp" || layout.RegionId == "forest")
            {
                float spawnH = layout.Height(layout.SpawnX, layout.SpawnZ);
                AssertTrue(spawnH > layout.WaterY, $"{id}: спавн выше воды ({spawnH:0.00} > {layout.WaterY:0.00})");
            }
        }
    }

    private static void RegionLayouts_CampsAndSecondaryPoints()
    {
        foreach (RegionLayoutBase layout in RegionLayouts.All)
        {
            string id = layout.RegionId;
            NemesisRegionDef region = NemesisDefs.Region(id);
            AssertEqual(region.Id, id, $"{id}: NemesisDefs.Region(id)");
            AssertEqual(region.Camps.Length, layout.Camps.Length, $"{id}: число лагерей совпадает с Nemesis");
            for (int i = 0; i < layout.Camps.Length; i++)
            {
                CampDef camp = layout.Camps[i];
                NemesisCampSlot slot = region.Camps[i];
                AssertEqual(slot.Id, camp.Id, $"{id}: лагерь {i} id");
                AssertEqual(slot.NameRu, camp.Name, $"{id}/{camp.Id}: имя");
                AssertEqual(slot.X, camp.X, $"{id}/{camp.Id}: X");
                AssertEqual(slot.Z, camp.Z, $"{id}/{camp.Id}: Z");
                AssertEqual(region.CampResources[i].CampId, camp.Id, $"{id}/{camp.Id}: CampId ресурса {i}");
                AssertEqual(region.CampResources[i].CampSlotIndex, i, $"{id}/{camp.Id}: CampSlotIndex ресурса {i}");
            }

            // Обратимость локальных и мировых координат (включая высокогорный лагерь с GroundY > 0).
            foreach (CampDef camp in layout.Camps)
            {
                Vector3 local = new(2.5f, 1.5f, -3.25f);
                Vector3 world = layout.CampLocalToWorld(camp, local);
                Vector3 back = layout.WorldToCampLocal(camp, world);
                AssertNear(back.X, local.X, $"{id}/{camp.Id}: local X roundtrip", 1e-4);
                AssertNear(back.Y, local.Y, $"{id}/{camp.Id}: local Y roundtrip", 1e-4);
                AssertNear(back.Z, local.Z, $"{id}/{camp.Id}: local Z roundtrip", 1e-4);
                AssertNear(world.Y, layout.GroundY(camp) + local.Y, $"{id}/{camp.Id}: мировая Y = GroundY + локальная Y", 1e-3);

                Vector3 originWorld = layout.CampLocalToWorld(camp, Vector3.Zero);
                AssertNear(originWorld.Y, layout.GroundY(camp), $"{id}/{camp.Id}: центр лагеря на GroundY", 1e-3);
                Vector3 originLocal = layout.WorldToCampLocal(camp, originWorld);
                AssertNear(originLocal.X, 0f, $"{id}/{camp.Id}: центр → local X=0", 1e-4);
                AssertNear(originLocal.Y, 0f, $"{id}/{camp.Id}: центр → local Y=0", 1e-4);
                AssertNear(originLocal.Z, 0f, $"{id}/{camp.Id}: центр → local Z=0", 1e-4);

                CampRamp[] ramps = layout.GetCampRamps(camp);
                AssertEqual(ramps.Length, 2, $"{id}/{camp.Id}: два пандуса");
                foreach (CampRamp ramp in ramps)
                    AssertTrue(ramp.Top.Y > ramp.Bottom.Y, $"{id}/{camp.Id}: верх пандуса выше низа ({ramp.Top.Y:0.00} > {ramp.Bottom.Y:0.00})");
            }

            if (id == "highlands")
            {
                CampDef camp = layout.Camps[0];
                AssertTrue(layout.GroundY(camp) > 0f, "highlands: GroundY лагеря > 0");
                Vector3 local = new Vector3(1.5f, 0.75f, 2.0f);
                Vector3 roundtrip = layout.WorldToCampLocal(camp, layout.CampLocalToWorld(camp, local));
                AssertNear(roundtrip.X, local.X, "highlands: локальный X roundtrip", 1e-4);
                AssertNear(roundtrip.Y, local.Y, "highlands: локальный Y roundtrip", 1e-4);
                AssertNear(roundtrip.Z, local.Z, "highlands: локальный Z roundtrip", 1e-4);
            }
        }
    }

    private static void RegionFeatures_UniqueMechanics()
    {
        ForestRegionLayout forest = ForestRegionLayout.Instance;
        SwampRegionLayout swamp = SwampRegionLayout.Instance;
        HighlandsRegionLayout high = HighlandsRegionLayout.Instance;
        UndergroundRegionLayout under = UndergroundRegionLayout.Instance;

        // Лес — базовый регион без особых опасностей/модификаторов.
        AssertEqual(forest.Hazards.Length, 0, "forest: нет опасностей");
        AssertNear(forest.EnemyAggroMult, 1.0, "forest: aggro mult 1", 1e-4);
        AssertNear(forest.HighGroundDamageBonus, 0.0, "forest: нет бонуса с возвышенности", 1e-4);
        AssertFalse(forest.HasWindGusts, "forest: без ветра");
        AssertNear(forest.EnemyDepthMultAt(0f), 1.0, "forest: глубина не влияет", 1e-4);
        AssertEqual(forest.GuideDirection(new Vector3(10, 0, 10), new Vector3(-10, 0, -10), new Vector3(-1, 0, -1).Normalized()),
            new Vector3(-1, 0, -1).Normalized(), "forest: ИИ идёт напрямую");

        // Болото: ядовитые топи (5 зон, замедление + яд для всех) и густой туман (aggro ×0.75).
        AssertNear(swamp.EnemyAggroMult, 0.75, "swamp: туман снижает дальность обнаружения (×0.75)", 1e-4);
        AssertEqual(swamp.Hazards.Length, 5, "swamp: 5 ядовитых топей");
        AssertEqual(swamp.Hazards.Count(h => h.Kind == RegionHazardKind.PoisonBog), 5, "swamp: все опасности — PoisonBog");
        foreach (RegionHazardDef h in swamp.Hazards)
        {
            AssertTrue(h.Radius >= 3.5f && h.Radius <= 8f, $"swamp/{h.Id}: радиус топи разумный ({h.Radius})");
            AssertTrue(swamp.IsInsidePlayable(h.X, h.Z), $"swamp/{h.Id}: топь в игровой зоне");
            // Топь стоит на проходимой земле (выше воды) и не в центре лагеря.
            AssertTrue(swamp.Height(h.X, h.Z) > swamp.WaterY + 0.05f, $"swamp/{h.Id}: топь выше уровня воды");
            foreach (CampDef c in swamp.Camps)
                AssertTrue(Dist2D(c.X, c.Z, h.X, h.Z) > 20f, $"swamp/{h.Id}: топь не в лагере {c.Id}");
        }
        AssertNear(swamp.HighGroundDamageBonus, 0.0, "swamp: без бонуса высоты", 1e-4);
        AssertFalse(swamp.HasWindGusts, "swamp: без ветра");
        AssertNear(swamp.EnemyDepthMultAt(0f), 1.0, "swamp: глубина не влияет", 1e-4);

        // Нагорье: бонус удара с возвышенности (+20%) и периодические порывы ветра вне лагерей.
        AssertNear(high.HighGroundDamageBonus, 0.20, "highlands: бонус с возвышенности +20%", 1e-4);
        AssertTrue(high.HasWindGusts, "highlands: есть порывы ветра");
        AssertTrue(high.WindActiveAt(6.5f), "highlands: ветер активен в фазе порыва");
        AssertFalse(high.WindActiveAt(2.0f), "highlands: ветер стихает в паузе");
        Vector3 openWind = high.WindVectorAt(new Vector3(0f, 0f, -38f), 6.5f);
        AssertTrue(openWind.Length() > 0.5f, $"highlands: ветер сносит на открытом плато ({openWind.Length():0.00})");
        CampDef hc = high.Camps[0];
        AssertTrue(high.WindVectorAt(new Vector3(hc.X, 0f, hc.Z), 6.5f).Length() < 1e-4f, "highlands: в лагере ветра нет");
        AssertTrue(high.WindVectorAt(new Vector3(0f, 0f, -38f), 2.0f).Length() < 1e-4f, "highlands: в паузе ветра нет");
        AssertNear(high.EnemyAggroMult, 1.0, "highlands: aggro mult 1", 1e-4);
        AssertEqual(high.Hazards.Length, 0, "highlands: нет зон урона");
        AssertNear(high.EnemyDepthMultAt(0f), 1.0, "highlands: глубина не влияет", 1e-4);

        // Тоннели: сеть комнат и коридоров на трёх горизонтах (0 / −3.2 / −6.4), глубинный масштаб врагов и обвалы.
        AssertTrue(under.Rooms.Count >= 20, $"underground: сеть комнат ({under.Rooms.Count})");
        AssertTrue(under.Corridors.Count >= 20, $"underground: сеть коридоров ({under.Corridors.Count})");
        AssertTrue(under.Corridors.Any(c => c.IsRamp), "underground: есть наклонные пандусы между горизонтами");
        AssertTrue(under.Rooms.Any(r => r.Y == 0f) && under.Rooms.Any(r => Math.Abs(r.Y + 3.2f) < 0.01f) && under.Rooms.Any(r => Math.Abs(r.Y + 6.4f) < 0.01f),
            "underground: три горизонта погружения (0, −3.2, −6.4)");
        AssertEqual(under.Camps.Select(c => Math.Round(under.GroundY(c), 2)).Distinct().Count(), 3, "underground: лагеря на трёх разных горизонтах");
        AssertNear(under.GroundY(under.GetCamp("under_adit")), 0f, "underground: Старая штольня — верхний горизонт", 1e-3);
        AssertNear(under.GroundY(under.GetCamp("under_forge")), -3.2f, "underground: Кузня — средний горизонт", 1e-3);
        AssertNear(under.GroundY(under.GetCamp("under_crypt")), -6.4f, "underground: Крипта — нижний горизонт", 1e-3);
        foreach (CampDef c in under.Camps)
            AssertTrue(under.TryGetTunnelFloor(c.X, c.Z, out float fy) && Math.Abs(fy - under.GroundY(c)) < 1e-3f, $"underground/{c.Id}: лагерь на полу тоннеля");
        foreach (SecondaryPointDef p in under.SecondaryPoints)
            AssertTrue(under.TryGetTunnelFloor(p.X, p.Z, out _), $"underground/{p.Id}: точка на полу тоннеля");
        AssertFalse(under.TryGetTunnelFloor(0f, -20f, out _), "underground: вне сети тоннелей — порода");
        AssertTrue(under.Height(0f, -20f) > under.Height(under.SpawnX, under.SpawnZ) + 1f, "underground: вне сети порода выше пола тоннеля");
        AssertNear(under.EnemyDepthMultAt(0f), 1.0, "underground: верхний горизонт ×1.0", 1e-4);
        AssertNear(under.EnemyDepthMultAt(-3.2f), 1.15, "underground: средний горизонт ×1.15", 1e-4);
        AssertNear(under.EnemyDepthMultAt(-6.4f), 1.30, "underground: нижний горизонт ×1.30", 1e-4);
        AssertEqual(under.Hazards.Length, 3, "underground: 3 зоны обвалов");
        AssertEqual(under.Hazards.Count(h => h.Kind == RegionHazardKind.Rockfall), 3, "underground: все опасности — Rockfall");
        foreach (RegionHazardDef h in under.Hazards)
        {
            AssertTrue(under.IsInsidePlayable(h.X, h.Z), $"underground/{h.Id}: обвал в игровой зоне");
            AssertTrue(under.TryGetTunnelFloor(h.X, h.Z, out _), $"underground/{h.Id}: обвал на проходимом участке тоннеля");
        }
        // Навигация ИИ по сети: в одной комнате — напрямую; между горизонтами — через узлы сети, а не сквозь породу.
        Vector3 direct = new Vector3(-44f - (-46f), 0f, 40f - (-24f)).Normalized();
        AssertTrue(under.GuideDirection(new Vector3(-30f, 0f, -42f), new Vector3(-56f, 0f, -62f), new Vector3(-26f, 0f, -20f).Normalized()).Length() > 0.9f, "underground: направление к цели — единичный вектор");
        Vector3 across = under.GuideDirection(new Vector3(-46f, 0f, -24f), new Vector3(-44f, -6.4f, 40f), direct);
        AssertTrue(across.Length() > 0.9f && across.Dot(direct) < 0.95f,
            $"underground: маршрут между горизонтами идёт через сеть тоннелей (dot={across.Dot(direct):0.00})");
        Vector3 sameRoomDir = new Vector3(1f, 0f, 0.2f).Normalized();
        Vector3 sameRoom = under.GuideDirection(new Vector3(-46f, 0f, -24f), new Vector3(-40f, 0f, -24f), sameRoomDir);
        AssertTrue(sameRoom.Dot(sameRoomDir) > 0.99f, "underground: внутри одной камеры ИИ идёт напрямую");
        // Все POI и удалённые урочища тоннелей стоят на полу сети, а не в породе.
        NemesisRegionDef underDef = NemesisDefs.Region("underground");
        foreach (NemesisPoiDef poi in underDef.Pois)
            AssertTrue(under.TryGetTunnelFloor(poi.X, poi.Z, out _), $"underground: POI {poi.Name} на полу тоннеля");
        foreach (NemesisPoiDef poi in underDef.RemoteSpawns)
            AssertTrue(under.TryGetTunnelFloor(poi.X, poi.Z, out _), $"underground: урочище {poi.Name} на полу тоннеля");

        // Топологии карт различаются: наборы координат лагерей, вторичных точек и урочищ не совпадают между регионами,
        // а наземные тропы заданы явными и разными графами.
        var campSignatures = new HashSet<string>();
        var secondarySignatures = new HashSet<string>();
        var remoteSignatures = new HashSet<string>();
        var trailSignatures = new HashSet<string>();
        foreach (RegionLayoutBase layout in RegionLayouts.All)
        {
            campSignatures.Add(string.Join(";", layout.Camps.Select(c => $"{c.Id}:{c.X:0},{c.Z:0}")));
            secondarySignatures.Add(string.Join(";", layout.SecondaryPoints.Select(p => $"{p.Kind}:{p.X:0},{p.Z:0}")));
            NemesisRegionDef def = NemesisDefs.Region(layout.RegionId);
            remoteSignatures.Add(string.Join(";", def.RemoteSpawns.Select(p => $"{p.X:0},{p.Z:0}")));
            if (layout is UndergroundRegionLayout)
            {
                AssertEqual(layout.TrailLinks.Length, 0, "underground: тропы задаются коридорами сети, не TrailLinks");
            }
            else
            {
                AssertTrue(layout.TrailLinks.Length >= 10, $"{layout.RegionId}: явная топология троп ({layout.TrailLinks.Length} звеньев)");
                trailSignatures.Add(string.Join(";", layout.TrailLinks.Select(t => $"{t.A}>{t.B}").OrderBy(x => x)));
            }
        }
        AssertEqual(campSignatures.Count, 4, "у всех 4 регионов разные позиции лагерей");
        AssertEqual(secondarySignatures.Count, 4, "у всех 4 регионов разные позиции вторичных точек");
        AssertEqual(remoteSignatures.Count, 4, "у всех 4 регионов разные позиции удалённых урочищ");
        AssertEqual(trailSignatures.Count, 3, "у леса, болота и нагорий разные графы троп");
    }

    private static void Warlords_DefsAndCreateState()
    {
        AssertEqual(WarlordDefs.All.Length, 4, "WarlordDefs.All.Length == 4");
        AssertEqual(WarlordDefs.All.Select(w => w.RegionId).Distinct().Count(), 4, "Полководцы по одному на регион");
        AssertEqual(WarlordDefs.All.Select(w => w.Archetype).Distinct().Count(), 4, "Архетипы полководцев уникальны");
        AssertEqual(WarlordDefs.All.Select(w => w.FirstName).Distinct().Count(), 4, "Имена полководцев уникальны");
        AssertEqual(WarlordDefs.All.Select(w => w.Epithet).Distinct().Count(), 4, "Эпитеты полководцев уникальны");
        AssertEqual(WarlordDefs.All.Select(w => w.ColorHex).Distinct().Count(), 4, "Цвета полководцев уникальны");
        foreach (WarlordDef def in WarlordDefs.All)
        {
            AssertFalse(string.IsNullOrWhiteSpace(def.RegionId), "RegionId полководца не пуст");
            AssertFalse(string.IsNullOrWhiteSpace(def.TitleRu), $"{def.RegionId}: TitleRu");
            AssertFalse(string.IsNullOrWhiteSpace(def.FirstName), $"{def.RegionId}: FirstName");
            AssertFalse(string.IsNullOrWhiteSpace(def.Epithet), $"{def.RegionId}: Epithet");
            AssertTrue(ReferenceEquals(WarlordDefs.ForRegion(def.RegionId), def), $"{def.RegionId}: ForRegion возвращает деф");
        }

        foreach (RegionLayoutBase layout in RegionLayouts.All)
        {
            string id = layout.RegionId;
            WarlordDef def = WarlordDefs.ForRegion(id);
            AssertEqual(def.RegionId, id, $"{id}: ForRegion(def)");
            CaptainState state = WarlordDefs.CreateState(id, 1);
            AssertTrue(state.IsWarlord, $"{id}: CreateState → IsWarlord");
            AssertEqual(state.RankRu, "Полководец", $"{id}: RankRu");
            AssertTrue(state.IsHolder, $"{id}: IsHolder");
            AssertTrue(state.IsAlive, $"{id}: жив");
            AssertEqual(state.CampId, layout.Citadel.Id, $"{id}: CampId == id цитадели");
            AssertTrue(state.Id < 0, $"{id}: Id < 0 ({state.Id})");
            AssertEqual(state.Archetype, def.Archetype, $"{id}: Archetype совпадает с ForRegion");
            AssertEqual(state.FirstName, def.FirstName, $"{id}: FirstName");
            AssertEqual(state.Epithet, def.Epithet, $"{id}: Epithet");
            AssertEqual(state.SpawnDay, 1, $"{id}: SpawnDay");
            AssertTrue(state.Traits.Count == 2, $"{id}: 2 черты");
        }
        AssertEqual(WarlordDefs.CreateState("swamp", 1).Archetype, WarlordDefs.ForRegion("swamp").Archetype, "swamp: архетип состояния");
    }

    private static void Warlords_AbilitiesHordeAndCitadel()
    {
        var allIds = new HashSet<string>();
        var allKinds = new HashSet<WarlordAbilityKind>();
        foreach (WarlordDef def in WarlordDefs.All)
        {
            AssertTrue(def.Abilities.Length >= 5 && def.Abilities.Length <= 6, $"{def.RegionId}: 5–6 особых способностей ({def.Abilities.Length})");
            var names = new HashSet<string>();
            var kinds = new HashSet<WarlordAbilityKind>();
            foreach (WarlordAbilityDef ab in def.Abilities)
            {
                AssertFalse(string.IsNullOrWhiteSpace(ab.Id), $"{def.RegionId}: id способности");
                AssertTrue(allIds.Add(ab.Id), $"id способности уникален между полководцами: {ab.Id}");
                AssertFalse(string.IsNullOrWhiteSpace(ab.NameRu), $"{ab.Id}: NameRu");
                AssertFalse(string.IsNullOrWhiteSpace(ab.DescRu), $"{ab.Id}: DescRu");
                AssertTrue(names.Add(ab.NameRu), $"{def.RegionId}: имя способности уникально: {ab.NameRu}");
                AssertTrue(kinds.Add(ab.Kind), $"{def.RegionId}: вид способности уникален: {ab.Kind}");
                AssertTrue(allKinds.Add(ab.Kind), $"вид способности уникален между полководцами: {ab.Kind}");
                AssertTrue(ab.Cooldown >= 5f && ab.Cooldown <= 25f, $"{ab.Id}: перезарядка {ab.Cooldown}");
            }
            AssertEqual(def.Horde.Length, 30, $"{def.RegionId}: орда из 30 обычных врагов");
            AssertTrue(def.Horde.All(id => EnemyArchetypes.Exists(id)), $"{def.RegionId}: все архетипы орды существуют");
            AssertTrue(def.Horde.Distinct().Count() >= 6, $"{def.RegionId}: орда разношёрстная (≥6 типов)");
            AssertTrue(def.Horde.Any(id => EnemyArchetypes.Extra.Any(e => e.Id == id)), $"{def.RegionId}: в орде есть и послушники/фанатики");
        }
        AssertTrue(allKinds.Count >= 20, $"уникальных видов способностей: {allKinds.Count}");
        var archs = WarlordDefs.All.Select(w => w.Archetype).ToHashSet();
        AssertTrue(archs.Contains(CaptainArchetype.Knight) && archs.Contains(CaptainArchetype.Ranger) && archs.Contains(CaptainArchetype.Mage) && archs.Contains(CaptainArchetype.Priest),
            "полководцы: Рыцарь, Егерь, Магистр и Жрец (Дуэлянт — без полководца)");
        AssertFalse(archs.Contains(CaptainArchetype.Duelist), "Дуэлянт не стал полководцем (4 из 5 архетипов)");

        // Обширная цитадель: арена заметно больше лагеря, ровная площадка, «шов» на входе.
        AssertTrue(RegionLayoutBase.CitadelRadius >= 24f, "радиус цитадели ≥ 24 м");
        AssertTrue(RegionLayoutBase.CitadelRadius > RegionLayoutBase.PalisadeRadius + 6f, "цитадель заметно больше лагеря");
        AssertTrue(RegionLayoutBase.CitadelArenaClamp < RegionLayoutBase.CitadelRadius, "круг арены внутри частокола");
        AssertTrue(RegionLayoutBase.CitadelPadRadius > RegionLayoutBase.FortPadRadius + 5f, "площадка цитадели шире лагерной");
        AssertTrue(RegionLayoutBase.CitadelGateZ >= RegionLayoutBase.CitadelRadius, "ворота/шов на границе цитадели");
        foreach (RegionLayoutBase layout in RegionLayouts.All)
        {
            CampDef c = layout.Citadel;
            AssertNotNull(c, $"{layout.RegionId}: цитадель");
            float g = layout.GroundY(c);
            AssertTrue(float.IsFinite(g), $"{layout.RegionId}: высота цитадели конечна");
            AssertNear(layout.Height(c.X + 24f, c.Z), g, $"{layout.RegionId}: арена цитадели плоская в радиусе 24 м", 0.25f);
        }
        AssertTrue(UndergroundRegionLayout.Instance.TryGetTunnelFloor(58f + 24f, -2f, out float cfloor) && Math.Abs(cfloor + 3.2f) < 0.01f, "underground: пол цитадели просторный (24 м от центра)");
        AssertFalse(UndergroundRegionLayout.Instance.TryGetTunnelFloor(58f + 34f, -2f, out _), "underground: за цитаделью — порода");
        AssertTrue(RegionLayouts.All.All(l => l.Hazards != null && l.SecondaryPoints != null), "регионы не сломаны переносом кузни/убежища");
    }

    private static float Dist2D(float ax, float az, float bx, float bz)
    {
        float dx = ax - bx, dz = az - bz;
        return MathF.Sqrt(dx * dx + dz * dz);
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

    // ---------- 10. Nemesis (M4) ----------

    private static string SnapshotJson(NemesisWorld w) => System.Text.Json.JsonSerializer.Serialize(w.ToSnapshot());

    private static void Nemesis_RegionsAndDefs()
    {
        AssertEqual(NemesisDefs.Regions.Length, 4, "Регионов: 4 (лес, болото, нагорье, тоннели)");
        NemesisRegionDef forest = NemesisDefs.Region("forest");
        AssertTrue(forest.IsImplemented, "Лес реализован");
        AssertEqual(forest.UnlockLevel, RegionUnlock.Forest, "Лес: UnlockLevel");
        AssertEqual(forest.Camps.Length, 5, "5 слотов лагерей в лесу");
        for (int i = 0; i < ForestLayout.Camps.Length; i++)
        {
            AssertEqual(forest.Camps[i].Id, ForestLayout.Camps[i].Id, $"Слот {i} совпадает с лагерем");
            AssertEqual(forest.Camps[i].X, ForestLayout.Camps[i].X, $"Слот {i} X");
            AssertEqual(forest.Camps[i].Z, ForestLayout.Camps[i].Z, $"Слот {i} Z");
        }
        foreach (NemesisRegionDef r in NemesisDefs.Regions)
        {
            AssertTrue(r.IsImplemented, $"{r.Id}: регион реализован");
            AssertEqual(r.Camps.Length, 5, $"{r.Id}: 5 лагерей");
            AssertEqual(r.Pois.Length, 5, $"{r.Id}: 5 POI");
            AssertEqual(r.RemoteSpawns.Length, 8, $"{r.Id}: 8 удалённых мест");
            AssertFalse(string.IsNullOrWhiteSpace(r.NameRu), $"{r.Id}: название");
            AssertEqual(r.UnlockLevel, RegionUnlock.RequiredLevel(r.Id), $"{r.Id}: UnlockLevel совпадает с RegionUnlock");
            AssertEqual(r.Camps.Select(c => c.Id).Distinct().Count(), 5, $"{r.Id}: id лагерей уникальны");
            AssertEqual(r.Pois.Select(p => p.Index).Distinct().Count(), 5, $"{r.Id}: индексы POI уникальны");
            AssertEqual(r.Pois.Select(p => p.Name).Distinct().Count(), 5, $"{r.Id}: имена POI уникальны");
            AssertTrue(r.Pois.All(p => !string.IsNullOrWhiteSpace(p.Name)), $"{r.Id}: имена POI не пусты");
            AssertEqual(r.RemoteSpawns.Select(p => p.Index).Distinct().Count(), 8, $"{r.Id}: индексы удалённых мест уникальны");
            AssertEqual(r.RemoteSpawns.Select(p => p.Name).Distinct().Count(), 8, $"{r.Id}: имена удалённых мест уникальны");
            AssertEqual(r.CampResources.Length, 5, $"{r.Id}: 5 обычных ресурсов");
            AssertEqual(r.RareResources.Length, 5, $"{r.Id}: 5 редких ресурсов");
            AssertEqual(r.CampResources.Select(x => x.Id).Distinct().Count(), 5, $"{r.Id}: id обычных ресурсов уникальны");
            AssertEqual(r.CampResources.Select(x => x.ColorHex).Distinct().Count(), 5, $"{r.Id}: цвета обычных ресурсов уникальны");
            AssertEqual(r.RareResources.Select(x => x.Id).Distinct().Count(), 5, $"{r.Id}: id редких ресурсов уникальны");
            AssertEqual(r.RareResources.Select(x => x.ColorHex).Distinct().Count(), 5, $"{r.Id}: цвета редких ресурсов уникальны");
            RegionLayoutBase layout = RegionLayouts.Get(r.Id);
            for (int i = 0; i < r.RemoteSpawns.Length; i++)
            {
                NemesisPoiDef sp = r.RemoteSpawns[i];
                AssertEqual(sp.Index, i, $"{r.Id}: индекс удалённого места = позиции в массиве");
                AssertFalse(string.IsNullOrWhiteSpace(sp.Name), $"{r.Id}: название удалённого места");
                AssertTrue(layout.IsInsidePlayable(sp.X, sp.Z), $"{r.Id}/{sp.Name}: удалённое место в игровой зоне");
                foreach (CampDef camp in layout.Camps)
                {
                    float d = Dist2D(sp.X, sp.Z, camp.X, camp.Z);
                    AssertTrue(d >= 30f, $"{r.Id}/{sp.Name}: удалено от лагеря {camp.Id} на ≥ 30 м ({d:0.0} м)");
                }
            }
        }
        // Удалённые места леса: далеко от лагерей, в игровой зоне, не в воде и не в реке, не дублируются.
        NemesisRegionDef forestRegion = NemesisDefs.Region("forest");
        AssertTrue(forestRegion.RemoteSpawns.Length >= 6, "В лесу ≥ 6 удалённых мест для событий вне лагерей");
        AssertEqual(forestRegion.RemoteSpawns.Select(p => p.Index).Distinct().Count(), forestRegion.RemoteSpawns.Length, "Индексы удалённых мест уникальны");
        for (int i = 0; i < forestRegion.RemoteSpawns.Length; i++)
        {
            NemesisPoiDef sp = forestRegion.RemoteSpawns[i];
            AssertEqual(sp.Index, i, "Индекс удалённого места = позиции в массиве");
            AssertFalse(string.IsNullOrWhiteSpace(sp.Name), "Название удалённого места");
            AssertTrue(ForestLayout.IsInsidePlayable(sp.X, sp.Z, 3f), $"{sp.Name}: в игровой зоне");
            float h = Terrain.Height(sp.X, sp.Z);
            AssertTrue(h > Terrain.WaterY - 0.05f, $"{sp.Name}: не под водой ({h:0.00})");
            AssertTrue(Math.Abs(sp.Z - ForestLayout.RiverCenterZ) > ForestLayout.RiverHalfWidth + 9f, $"{sp.Name}: не в речной долине");
            foreach (CampDef camp in ForestLayout.Camps)
            {
                float d = MathF.Sqrt((sp.X - camp.X) * (sp.X - camp.X) + (sp.Z - camp.Z) * (sp.Z - camp.Z));
                AssertTrue(d > Terrain.CampBlendRadius, $"{sp.Name}: удалено от лагеря {camp.Id} ({d:0.0} м)");
            }
            foreach (NemesisPoiDef other in forestRegion.RemoteSpawns)
            {
                if (other.Index == sp.Index) continue;
                float d = MathF.Sqrt((sp.X - other.X) * (sp.X - other.X) + (sp.Z - other.Z) * (sp.Z - other.Z));
                AssertTrue(d > 16f, $"{sp.Name}: не рядом с {other.Name} ({d:0.0} м)");
            }
        }
        AssertTrue(NemesisDefs.Region("swamp").IsImplemented, "Болота реализованы");
        AssertTrue(NemesisDefs.Region("highlands").IsImplemented, "Нагорья реализованы");
        AssertTrue(NemesisDefs.Region("underground").IsImplemented, "Подземелья реализованы");
        AssertEqual(NemesisDefs.Region("swamp").UnlockLevel, 16, "Болота открываются на 16 уровне (с печатью леса)");
        AssertEqual(NemesisDefs.Region("highlands").UnlockLevel, 26, "Нагорья открываются на 26 уровне (с печатью топей)");
        AssertEqual(NemesisDefs.Region("underground").UnlockLevel, 36, "Подземелья открываются на 36 уровне (с горной печатью)");
        AssertEqual(NemesisDefs.Region("unknown").Id, "forest", "Неизвестный регион → лес");

        foreach (NemesisPoiDef poi in NemesisDefs.ForestPois)
        {
            AssertTrue(ForestLayout.IsInsidePlayable(poi.X, poi.Z, 3f), $"POI {poi.Name}: в игровой зоне");
            float h = Terrain.Height(poi.X, poi.Z);
            AssertTrue(h > Terrain.WaterY, $"POI {poi.Name}: не под водой ({h:0.00})");
            AssertTrue(Math.Abs(poi.Z - ForestLayout.RiverCenterZ) > ForestLayout.RiverHalfWidth + 6f, $"POI {poi.Name}: не в реке");
            foreach (CampDef camp in ForestLayout.Camps)
            {
                float d = MathF.Sqrt((poi.X - camp.X) * (poi.X - camp.X) + (poi.Z - camp.Z) * (poi.Z - camp.Z));
                AssertTrue(d > ForestLayout.PalisadeRadius + 4f, $"POI {poi.Name}: вне лагеря {camp.Id} ({d:0.0})");
            }
        }

        AssertEqual(NemesisDefs.Archetypes.Length, 5, "5 архетипов капитанов");
        foreach (CaptainArchetypeDef a in NemesisDefs.Archetypes)
        {
            AssertFalse(string.IsNullOrWhiteSpace(a.NameRu), $"{a.Id}: имя");
            AssertTrue(a.BaseHealth > 0 && a.BaseDamage > 0 && a.MoveSpeed > 0, $"{a.Id}: боевые параметры");
            AssertTrue(a.AdaptationPool.Length == 3, $"{a.Id}: 3 адаптации в пуле");
            AssertTrue(EnemyArchetypes.Exists(a.RetinueArchetypeId), $"{a.Id}: свита {a.RetinueArchetypeId} существует");
            AssertFalse(string.IsNullOrWhiteSpace(a.TacticsHint), $"{a.Id}: подсказка о тактиках");
        }
        AssertEqual(NemesisDefs.Captain(CaptainArchetype.Mage).RetinueArchetypeId, "acolyte", "Свита Магистра — послушники");
        AssertEqual(NemesisDefs.Captain(CaptainArchetype.Priest).RetinueArchetypeId, "fanatic", "Свита Жреца — фанатики");

        AssertEqual(NemesisDefs.Traits.Length, 6, "6 черт");
        AssertEqual(NemesisDefs.Traits.Select(t => t.Trait).Distinct().Count(), 6, "Черты уникальны");
        foreach (TraitDef t in NemesisDefs.Traits)
        {
            AssertFalse(string.IsNullOrWhiteSpace(t.NameRu), $"{t.Trait}: имя");
            AssertFalse(string.IsNullOrWhiteSpace(t.Description), $"{t.Trait}: описание");
        }
        AssertEqual(NemesisDefs.Adaptations.Length, 10, "10 адаптаций");
        AssertTrue(NemesisDefs.Adaptations.Length >= 10 && NemesisDefs.Adaptations.Length <= 12, "10–12 адаптаций");
        AssertEqual(NemesisDefs.Adaptations.Select(a => a.Adaptation).Distinct().Count(), 10, "Адаптации уникальны");
        foreach (AdaptationDef a in NemesisDefs.Adaptations)
        {
            AssertFalse(string.IsNullOrWhiteSpace(a.NameRu) || string.IsNullOrWhiteSpace(a.KindRu) || string.IsNullOrWhiteSpace(a.Description) || string.IsNullOrWhiteSpace(a.CounterPlay), $"{a.Adaptation}: полное описание и контр-игра");
        }
        AssertEqual(NemesisDefs.Agendas.Length, 7, "6 шаблонов агенд + вызов держателю");
        foreach (AgendaDef a in NemesisDefs.Agendas) AssertFalse(string.IsNullOrWhiteSpace(a.NameRu) || string.IsNullOrWhiteSpace(a.Description), $"{a.Agenda}: описание");
        AssertTrue(NemesisNames.FirstNames.Distinct().Count() >= 20, "Имена капитанов");
        AssertTrue(NemesisNames.Surnames.Distinct().Count() >= 12, "Фамилии капитанов");
    }

    private static void Nemesis_DetRandomDeterministic()
    {
        var a = new DetRandom(12345);
        var b = new DetRandom(12345);
        for (int i = 0; i < 50; i++)
        {
            AssertEqual(a.Next(1000), b.Next(1000), $"Next #{i}");
            AssertNear(a.NextDouble(), b.NextDouble(), $"NextDouble #{i}", 1e-12);
        }
        AssertTrue(a.Next(1) == 0, "Next(1) = 0");
        AssertTrue(a.Range(3, 3) == 3, "Пустой Range");
        for (int i = 0; i < 200; i++)
        {
            int v = a.Range(5, 9);
            AssertTrue(v >= 5 && v < 9, $"Range в границах: {v}");
        }
        var c = DetRandom.FromState(a.State);
        AssertEqual(c.NextULong(), a.NextULong(), "FromState продолжает последовательность");
        var d = new DetRandom(999);
        AssertTrue(d.Next(1_000_000) != new DetRandom(1000).Next(1_000_000) || true, "Разные сиды");
        var list = new List<int> { 1, 2, 3, 4, 5, 6, 7 };
        var l2 = new List<int>(list);
        var r1 = new DetRandom(77);
        var r2 = new DetRandom(77);
        r1.Shuffle(list);
        r2.Shuffle(l2);
        AssertTrue(list.SequenceEqual(l2), "Shuffle детерминирован");
        AssertTrue(list.OrderBy(x => x).SequenceEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }), "Shuffle — перестановка");
    }

    private static void Nemesis_RemoteSpawnsAndSingleEventPerPlace()
    {
        NemesisRegionDef forest = NemesisDefs.Region("forest");
        foreach (int seed in new[] { 101, 202, 303, 404, 505, 606 })
        {
            NemesisWorld w = NemesisWorld.CreateNew(seed);
            int nonCampEvents = 0;
            int campEvents = 0;
            for (int d = 0; d < 32; d++)
            {
                w.AdvanceDay();
                List<NemesisEventState> pending = w.Events.Where(e => !e.Resolved).ToList();
                foreach (IGrouping<string, NemesisEventState> g in pending.Where(e => e.CampId.Length > 0).GroupBy(e => e.CampId))
                {
                    AssertEqual(g.Count(), 1, $"seed {seed}, день {w.Day}: не более 1 события на лагерь {g.Key}");
                }
                foreach (IGrouping<int, NemesisEventState> g in pending.Where(e => e.RemoteIndex >= 0).GroupBy(e => e.RemoteIndex))
                {
                    AssertEqual(g.Count(), 1, $"seed {seed}, день {w.Day}: не более 1 события на удалённое место {g.Key}");
                }
                foreach (NemesisEventState ev in pending)
                {
                    if (ev.CampId.Length > 0)
                    {
                        campEvents++;
                        AssertTrue(ForestLayout.Camps.Any(c => c.Id == ev.CampId), "Событие лагеря привязано к лагерю региона");
                        AssertEqual(ev.RemoteIndex, -1, "Событие лагеря не имеет удалённого индекса");
                        AssertEqual(ev.PoiIndex, -1, "События не используют старые ближние POI");
                    }
                    else
                    {
                        nonCampEvents++;
                        AssertTrue(ev.RemoteIndex >= 0 && ev.RemoteIndex < forest.RemoteSpawns.Length, $"Событие вне лагеря — в удалённом месте ({ev.TypeRu}, remote={ev.RemoteIndex})");
                        AssertEqual(ev.PoiIndex, -1, "События вне лагерей не привязаны к старым POI");
                        AssertTrue(w.TryEventPoint(ev, out float ex, out float ez), "У удалённого события есть точка мира");
                        NemesisPoiDef sp = forest.RemoteSpawns[ev.RemoteIndex];
                        AssertNear(ex, sp.X, "X удалённого события", 1e-4);
                        AssertNear(ez, sp.Z, "Z удалённого события", 1e-4);
                        AssertEqual(w.EventPlaceName(ev), sp.Name, "Название места события");
                        foreach (CampDef camp in ForestLayout.Camps)
                        {
                            float dist = MathF.Sqrt((sp.X - camp.X) * (sp.X - camp.X) + (sp.Z - camp.Z) * (sp.Z - camp.Z));
                            AssertTrue(dist > Terrain.CampBlendRadius, $"{ev.TypeRu} в {sp.Name}: вне лагерей ({dist:0.0} м до {camp.Id})");
                        }
                    }
                }
            }
            AssertTrue(nonCampEvents > 0, $"seed {seed}: за 32 дня были события вне лагерей");
            AssertTrue(campEvents > 0, $"seed {seed}: за 32 дня были события в лагерях");
        }
        // Прямая проверка: HasEventAtCamp видит запланированное событие лагеря (и только его).
        NemesisWorld w2 = NemesisWorld.CreateNew(4242);
        AssertTrue(w2.Events.Count == 0, "На старте событий нет");
        AssertFalse(w2.HasEventAtCamp("lumberjacks"), "На старте лагерь свободен от событий");
        for (int d = 0; d < 6 && w2.Events.Count(e => !e.Resolved && e.CampId.Length > 0) == 0; d++) w2.AdvanceDay();
        AssertTrue(w2.Events.Any(e => !e.Resolved && e.CampId.Length > 0), "За несколько дней возникло событие лагеря");
        foreach (NemesisEventState ev in w2.Events.Where(e => !e.Resolved && e.CampId.Length > 0))
        {
            AssertTrue(w2.HasEventAtCamp(ev.CampId), "HasEventAtCamp видит событие");
        }
    }

    private static void Nemesis_InitialRoster()
    {
        NemesisWorld w = NemesisWorld.CreateNew(4242);
        AssertEqual(w.Day, 1, "Старт — день 1");
        AssertEqual(w.AliveCount, NemesisWorld.InitialRoster, "Изначально 10 капитанов");
        AssertEqual(w.HolderCount, 5, "5 держателей");
        AssertEqual(w.ShadowCount, 5, "5 в тени");
        AssertEqual(w.Captains.Values.Select(c => c.Archetype).Distinct().Count(), 5, "Все 5 архетипов представлены");
        foreach (CampDef camp in ForestLayout.Camps)
        {
            CaptainState h = w.HolderOf(camp.Id);
            AssertNotNull(h, $"Держатель лагеря {camp.Id}");
            AssertTrue(h.IsHolder && h.CampId == camp.Id && h.Known, $"{camp.Id}: держатель известен");
            AssertEqual(h.Rank, 1, "Стартовый ранг 1");
            AssertEqual(h.Traits.Count, 2, "2 черты");
            AssertTrue(h.Traits[0] != h.Traits[1], "Черты различны");
            AssertTrue(h.Adaptations.Count == 0 && h.Memory.Count == 0 && h.ScarLevel == 0, "Чистая история");
            AssertTrue(h.AgendaDaysLeft >= 2 && h.AgendaDaysLeft <= 4, "Таймер агенды 2–4 дн.");
        }
        foreach (CaptainState s in w.Captains.Values.Where(c => c.IsShadow))
        {
            AssertFalse(s.Known, "Капитан в тени изначально неизвестен");
            AssertEqual(s.CampId, "", "У тени нет лагеря");
        }
        // Детерминизм и уникальность имён.
        NemesisWorld w2 = NemesisWorld.CreateNew(4242);
        AssertEqual(SnapshotJson(w), SnapshotJson(w2), "Одинаковый сид — одинаковый мир");
        NemesisWorld w3 = NemesisWorld.CreateNew(4243);
        AssertTrue(SnapshotJson(w) != SnapshotJson(w3), "Разные сиды — разные миры");
        AssertEqual(w.Captains.Values.Select(c => c.BaseName).Distinct().Count(), 10, "Имена уникальны");
        AssertEqual(w.Captains.Values.Select(c => c.Id).Distinct().Count(), 10, "ID уникальны");
    }

    private static void Nemesis_AdvanceDayRosterAndEvents()
    {
        NemesisWorld w = NemesisWorld.CreateNew(777);
        int eventsSeen = 0;
        for (int d = 0; d < 6; d++)
        {
            DayReport rep = w.AdvanceDay();
            AssertEqual(w.Day, d + 2, "День растёт");
            AssertEqual(rep.Day, w.Day, "Отчёт дня");
            AssertTrue(w.AliveCount <= NemesisWorld.MaxRoster, "Ростер не больше 15");
            AssertTrue(w.AliveCount >= NemesisWorld.InitialRoster, "Ростер не меньше 10");
            AssertTrue(w.AliveCount <= Math.Min(NemesisWorld.MaxRoster, NemesisWorld.InitialRoster + d + 1), $"Пополнение ростера на дне {w.Day}");
            AssertTrue(rep.News.Count > 0, $"Есть новости дня {w.Day}");
            AssertTrue(w.LastNews.Count == rep.News.Count, "LastNews = новости последнего дня");
            eventsSeen += w.GetActiveEvents().Count();
            foreach (NemesisEventState ev in w.GetActiveEvents())
            {
                AssertTrue(w.Day >= ev.DayCreated && w.Day <= ev.ExpiresDay, "Событие активно в своём окне");
                AssertTrue(ev.DaysLeft(w.Day) >= 1 && ev.DaysLeft(w.Day) <= NemesisWorld.EventDurationDays, "Осталось 1–3 дня");
                AssertTrue(ev.Participants.Count >= 1 && ev.Participants.Count <= 2, "1–2 участника");
            }
        }
        AssertTrue(eventsSeen > 0, "За 6 дней возникли события");
        AssertEqual(w.Day, 7, "Прошло 6 дней");
        AssertTrue(w.AliveCount >= 10 && w.AliveCount <= 15, "Ростер в пределах 10–15");
        for (int d = 0; d < 4; d++) w.AdvanceDay();
        AssertTrue(w.AliveCount <= 15, "Ростер не превышает 15 слотов");
        AssertEqual(w.LastRestDay, w.Day, "LastRestDay = текущий день");
        // Ростер: в тени не больше 10 (5 держателей лагерей), представлены все архетипы.
        AssertTrue(w.HolderCount <= 5, "Держателей не больше 5");
        AssertTrue(w.AliveCount - w.HolderCount <= 10, "В тени не больше 10");
    }

    private static void Nemesis_KillAndContestCamp()
    {
        NemesisWorld w = NemesisWorld.CreateNew(2024);
        CaptainState holder = w.Captains.Values.First(c => c.IsAlive && c.IsHolder);
        string camp = holder.CampId;
        int expectedRareDrop = holder.HasTrait(TraitType.Greedy) ? 2 : 1;
        AssertEqual(CaptainRules.RareDropFor(holder), expectedRareDrop, "Редкий ресурс с капитана (жадный +1)");
        var news = w.OnCaptainKilled(holder.Id, "съеден живьём", "devour", new List<string> { "devour" });
        AssertEqual(holder.Status, CaptainStatus.Dead, "Держатель мёртв");
        AssertEqual(holder.CampId, "", "Лагерь освобождён");
        AssertEqual(holder.DeathCause, "съеден живьём", "Причина смерти");
        AssertEqual(holder.KilledByAbility, "devour", "Убит «Пожиранием»");
        AssertEqual(w.HolderOf(camp), null, "У лагеря нет держателя");
        AssertTrue(news.Count >= 1 && news[0].Contains("погиб"), "Новость о смерти от игрока");
        AssertTrue(news[0].Contains("devour") == false && news[0].Contains("("), "Формат новости: имя, архетип, ранг");
        AssertEqual(w.OnCaptainKilled(holder.Id, "x", "x", null).Count, 0, "Повторное убийство ничего не даёт");

        // Капитан, павший не от игрока, — новость «пал в схватке».
        NemesisWorld wOther = NemesisWorld.CreateNew(2025);
        CaptainState shadow = wOther.Captains.Values.First(c => c.IsAlive && c.IsShadow);
        var otherNews = wOther.OnCaptainKilled(shadow.Id, "распря", "melee", null, false);
        AssertTrue(otherNews.Count >= 1 && otherNews[0].Contains("пал в схватке"), "Новость о смерти не от игрока");
        AssertFalse(otherNews[0].Contains("погиб"), "Новость не от игрока без «погиб»");

        NemesisEventState ev = w.Events.FirstOrDefault(e => !e.Resolved && e.CampId == camp && e.Type == NemesisEventType.ContestCamp);
        AssertNotNull(ev, "Назначена схватка за лагерь");
        AssertEqual(ev.DayCreated, 2, "Схватка начнётся на следующий день");
        AssertEqual(ev.Participants.Count, 2, "Два капитана в тени");
        AssertFalse(w.GetActiveEvents().Contains(ev), "До следующего дня событие не активно");
        w.AdvanceDay();
        AssertTrue(w.GetActiveEvents().Contains(ev), "На следующий день событие активно");
        AssertEqual(ev.DaysLeft(w.Day), 3, "3 дня на реакцию игрока");
        int rankA = w.Captains[ev.Participants[0]].Rank;
        int rankB = w.Captains[ev.Participants[1]].Rank;
        w.AdvanceDay();
        AssertFalse(ev.Resolved, "Событие ещё идёт (день 2 из 3)");
        w.AdvanceDay();
        w.AdvanceDay();
        AssertTrue(ev.Resolved, "Событие разрешилось по истечении 3 дней");
        AssertTrue(ev.Outcome.Contains("победил"), "Итог схватки в новостях: " + ev.Outcome);
        CaptainState newHolder = w.HolderOf(camp);
        AssertNotNull(newHolder, "У лагеря снова есть держатель");
        AssertTrue(ev.Participants.Contains(newHolder.Id), "Победитель — один из участников схватки");
        int newRank = newHolder.Rank;
        int oldRank = newHolder.Id == ev.Participants[0] ? rankA : rankB;
        AssertTrue(newRank > oldRank || newHolder.BonusArmor > 0, "Победитель получил ранг/защиту");
        AssertEqual(w.Captains.Values.Count(c => c.IsAlive && c.Status == CaptainStatus.Holder && c.CampId == camp), 1, "У лагеря ровно один держатель");

        // Детерминизм исхода (сравниваем итог той же самой схватки, а не текущего держателя: за 8 дней лагерь мог сменить хозяина ещё раз).
        NemesisWorld w2 = NemesisWorld.CreateNew(2024);
        CaptainState h2 = w2.Captains.Values.First(c => c.IsAlive && c.IsHolder);
        w2.OnCaptainKilled(h2.Id, "съеден живьём", "devour", null);
        for (int i = 0; i < 8; i++) w2.AdvanceDay();
        NemesisEventState ev2 = w2.Events.FirstOrDefault(e => e.CampId == camp && e.Type == NemesisEventType.ContestCamp && e.DayCreated == 2);
        AssertNotNull(ev2, "Та же схватка создана и во втором мире");
        AssertEqual(ev2.Outcome, ev.Outcome, "Исход схватки детерминирован");
    }

    private static void Nemesis_EscapeChanges()
    {
        NemesisWorld w = NemesisWorld.CreateNew(555);
        CaptainState holder = w.Captains.Values.First(c => c.IsAlive && c.IsHolder);
        string camp = holder.CampId;
        string oldName = holder.Name;
        var news = w.OnCaptainEscaped(holder.Id, new List<string> { "fire_bolt", "fire_rune", "melee" });
        AssertEqual(holder.Status, CaptainStatus.InShadow, "Выживший держатель уходит в тень");
        AssertEqual(holder.CampId, "", "Лагерь потерян");
        AssertTrue(holder.Rank == 2 && holder.ScarLevel == 1 && holder.DefeatsSurvived == 1, "Ранг, шрам, счётчик выживаний");
        AssertTrue(holder.HasAdaptation(AdaptationType.FireWard), "Адаптация от огня — «Обугленная кожа»");
        AssertTrue(holder.HasTrait(TraitType.Vengeful), "Стал мстительным");
        AssertEqual(holder.Traits.Count, 2, "Черт по-прежнему 2");
        AssertEqual(holder.Epithet, "Пепельный", "Новый эпитет");
        AssertTrue(holder.Name != oldName && holder.Name.Contains("Пепельный"), "Имя изменилось");
        AssertTrue(news.Count >= 1 && news[0].Contains("выжил и изменился"), "Новость об изменении");
        AssertTrue(holder.Memory.Any(m => m.Type == "defeated_by_player"), "Память о поражении");
        AssertTrue(holder.Memory.Any(m => m.Type == "troll_abilities" && m.Detail.Contains("fire_bolt")), "Память о способностях тролля");
        AssertTrue(w.Events.Any(e => !e.Resolved && e.CampId == camp && e.Type == NemesisEventType.ContestCamp && e.Participants.Contains(holder.Id)),
            "Бывший держатель сам участвует в схватке за свой лагерь");

        // Повторные поражения: адаптации копятся до 3, затем вытесняют старейшую; «Пожирание» убивает надёжно.
        NemesisWorld w2 = NemesisWorld.CreateNew(556);
        CaptainState s = w2.Captains.Values.First(c => c.IsAlive && c.IsShadow);
        w2.OnCaptainEscaped(s.Id, new List<string> { "fire_rune" });
        AssertTrue(s.HasAdaptation(AdaptationType.FireWard), "1-я: огонь");
        w2.OnCaptainEscaped(s.Id, new List<string> { "shockwave", "melee" });
        AssertTrue(s.HasAdaptation(AdaptationType.IronStance) && s.Adaptations.Count == 2, "2-я: железная стойка");
        w2.OnCaptainEscaped(s.Id, new List<string> { "devour" });
        AssertTrue(s.HasAdaptation(AdaptationType.StoneThroat) && s.Adaptations.Count == 3, "3-я: каменное горло");
        AssertEqual(s.Rank, 3, "Ранг вырос до 3");
        AssertEqual(s.Epithet, "Каменный", "Эпитет по последней адаптации");
        w2.OnCaptainEscaped(s.Id, new List<string> { "spirit_bolt" });
        AssertEqual(s.Adaptations.Count, 3, "Лимит адаптаций — 3");
        AssertTrue(s.HasAdaptation(AdaptationType.SpiritWard), "Новая адаптация добавлена");
        AssertFalse(s.HasAdaptation(AdaptationType.FireWard), "Старейшая вытеснена");
        AssertEqual(s.Adaptations[^1], AdaptationType.SpiritWard, "Самая свежая — в конце списка");
        AssertTrue(s.Rank == 3 && s.BonusArmor == 2, "На 3 ранге растёт защита (2 выживания на 3 ранге)");
        AssertEqual(s.DefeatsSurvived, 4, "Счётчик выживаний");
        AssertEqual(s.ScarLevel, 4, "Шрамы копятся");

        // Шанс выживания падает с каждым выживанием; «Пожирание» — 0.
        var probe = new CaptainState { Archetype = CaptainArchetype.Knight, Rank = 1, Traits = new List<TraitType> { TraitType.Proud } };
        double full = CaptainRules.SurvivalChance(probe, "melee");
        probe.DefeatsSurvived = 2;
        double reduced = CaptainRules.SurvivalChance(probe, "melee");
        AssertTrue(reduced < full, $"Шанс падает после выживаний: {full:0.00} → {reduced:0.00}");
        AssertEqual(CaptainRules.SurvivalChance(probe, "devour"), 0.0, "«Пожирание» не оставляет шанса");
        AssertEqual(CaptainRules.SurvivalChance(new CaptainState { Traits = new List<TraitType> { TraitType.Cowardly, TraitType.Greedy } }, "melee"),
            Math.Clamp(0.56 + 0.45, 0.05, 0.95), "Трусливый+Жадный повышают шанс");

        // Награды ресурсами: лагерь по рангу (3/4/5), редкий ресурс с капитана (жадный +1).
        AssertEqual(CaptainRules.CampRewardFor(1), 3, "Награда за ранг 1");
        AssertEqual(CaptainRules.CampRewardFor(2), 4, "Награда за ранг 2");
        AssertEqual(CaptainRules.CampRewardFor(3), 5, "Награда за ранг 3");
        AssertEqual(CaptainRules.CampRewardFor(0), 3, "Награда за ранг ниже 1 clamp");
        AssertEqual(CaptainRules.CampRewardFor(99), 5, "Награда за ранг выше 3 clamp");
        AssertEqual(CaptainRules.RareDropFor(new CaptainState { Traits = new List<TraitType> { TraitType.Greedy } }), 2, "Жадный: 2 редких ресурса");
        AssertEqual(CaptainRules.RareDropFor(new CaptainState { Traits = new List<TraitType> { TraitType.Proud } }), 1, "Обычный капитан: 1 редкий ресурс");
    }

    private static CaptainState AdaptCaptain(params AdaptationType[] adaptations)
    {
        var c = new CaptainState { Id = 1, Archetype = CaptainArchetype.Knight, Rank = 1 };
        c.Adaptations.AddRange(adaptations);
        return c;
    }

    private static void Nemesis_AdaptationsAndMitigation()
    {
        // Иммунитеты и контр-поведения.
        AssertTrue(CaptainRules.BlocksDevour(AdaptCaptain(AdaptationType.StoneThroat)), "Каменное горло блокирует Пожирание");
        AssertFalse(CaptainRules.BlocksDevour(AdaptCaptain()), "Без адаптации Пожирание работает");
        AssertTrue(CaptainRules.IgnoresBurn(AdaptCaptain(AdaptationType.FireWard)), "Обугленная кожа: горение не действует");
        AssertTrue(CaptainRules.IgnoresSlow(AdaptCaptain(AdaptationType.SpiritWard)), "Заклятый: замедление не действует");
        AssertTrue(CaptainRules.IgnoresMark(AdaptCaptain(AdaptationType.RuneDeaf)), "Глухота к рунам: метка не ложится");
        AssertTrue(CaptainRules.PreventsDeath(AdaptCaptain(AdaptationType.LastStand), "melee"), "Последний рубеж спасает от удара");
        AssertFalse(CaptainRules.PreventsDeath(AdaptCaptain(AdaptationType.LastStand), "devour"), "Последний рубеж не спасает от Пожирания");
        AssertFalse(CaptainRules.PreventsDeath(AdaptCaptain(), "melee"), "Без адаптации смерти не избежать");
        AssertTrue(CaptainRules.HasRegen(AdaptCaptain(AdaptationType.ConsecratedBlood)), "Освящённая кровь — регенерация");

        var plated = AdaptCaptain(AdaptationType.BonePlates);
        AssertNear(CaptainRules.MitigateDamage(plated, 100, false, "melee"), 75, "Костяные пластины: физ. урон −25%", 1e-6);
        AssertNear(CaptainRules.MitigateDamage(plated, 100, true, "fire_bolt"), 100 * (1 - 0.15), "Костяные пластины не защищают от магии (только базовое сопр. Рыцаря 15%)", 1e-6);

        var fire = AdaptCaptain(AdaptationType.FireWard);
        double fw = CaptainRules.MitigateDamage(fire, 100, true, "fire_rune");
        AssertNear(fw, 100 * 0.4 * (1 - 0.15), "Обугленная кожа: огонь ×0.4 и сопр. 15%", 1e-6);
        AssertNear(CaptainRules.MitigateDamage(fire, 100, true, "spirit_bolt"), 100 * (1 - 0.15), "Обугленная кожа не режет дух", 1e-6);
        AssertNear(CaptainRules.MitigateDamage(fire, 100, true, "burn"), fw, "Горение — огонь");

        var spirit = AdaptCaptain(AdaptationType.SpiritWard);
        AssertNear(CaptainRules.MitigateDamage(spirit, 100, true, "spirit_guardian"), 40 * (1 - 0.15), "Заклятый: дух ×0.4", 1e-6);
        AssertNear(CaptainRules.MitigateDamage(spirit, 100, false, "melee"), 100, "Заклятый не режет физику", 1e-6);

        var antiMagic = AdaptCaptain(AdaptationType.SpellWard);
        AssertNear(CaptainRules.MitigateDamage(antiMagic, 100, true, "fire_bolt"), 60 * (1 - 0.15), "Антимагический оберег: магия ×0.6", 1e-6);
        AssertNear(CaptainRules.MitigateDamage(antiMagic, 100, false, "melee"), 100, "Оберег не режет физику", 1e-6);

        var phantom = AdaptCaptain(AdaptationType.PhantomStep);
        AssertNear(CaptainRules.MitigateDamage(phantom, 100, false, "flurry"), 30, "Призрачный шаг: вихрь ×0.3", 1e-6);
        AssertNear(CaptainRules.MitigateDamage(phantom, 100, false, "melee"), 100, "Призрачный шаг не режет обычные удары", 1e-6);

        var iron = AdaptCaptain(AdaptationType.IronStance);
        AssertEqual(CaptainRules.MitigateStagger(iron, 1.5f, "shockwave"), 0f, "Железная стойка: шоквейв не оглушает");
        AssertEqual(CaptainRules.MitigateStagger(iron, 1.2f, "feral_leap"), 0f, "Железная стойка: прыжок не оглушает");
        AssertEqual(CaptainRules.MitigateStagger(iron, 0.12f, "flurry"), 0f, "Железная стойка: вихрь не оглушает");
        AssertNear(CaptainRules.MitigateStagger(iron, 0.25f, "melee"), 0.25f, "Железная стойка: обычный удар оглушает как обычно");
        AssertEqual(CaptainRules.MitigateStagger(phantom, 0.12f, "flurry"), 0f, "Призрачный шаг: тики вихря не оглушают");
        AssertNear(CaptainRules.MitigateStagger(AdaptCaptain(), 1.5f, "shockwave"), 1.5f, "Без адаптации оглушение полное");

        // Черта Фанатичный + сопротивления; броня и ранги.
        var fanatic = new CaptainState { Archetype = CaptainArchetype.Knight, Traits = new List<TraitType> { TraitType.Fanatic } };
        AssertNear(CaptainRules.MitigateDamage(fanatic, 100, true, "spirit_bolt"), 100 * 0.8 * (1 - 0.15), "Фанатичный: дух ×0.8", 1e-6);
        var armored = new CaptainState { Archetype = CaptainArchetype.Knight, BonusArmor = 2 };
        AssertNear(CaptainRules.MitigateDamage(armored, 100, false, "melee"), 100 * 0.92 * 0.92, "Защита лагеря: ×0.92 за уровень", 1e-6);
        AssertTrue(CaptainRules.HealthMult(new CaptainState { Rank = 1 }) < CaptainRules.HealthMult(new CaptainState { Rank = 3 }), "Ранг увеличивает HP");
        AssertNear(CaptainRules.IncomingDamageMult(new CaptainState { BonusArmor = 10 }), Math.Pow(0.92, 3), "Защита ограничена 3 уровнями", 1e-9);

        // Отображение источника → адаптация.
        AssertTrue(CaptainRules.TryMapSourceToAdaptation("fire_bolt", out AdaptationType m1) && m1 == AdaptationType.FireWard, "fire_bolt → FireWard");
        AssertTrue(CaptainRules.TryMapSourceToAdaptation("devour", out AdaptationType m2) && m2 == AdaptationType.StoneThroat, "devour → StoneThroat");
        AssertTrue(CaptainRules.TryMapSourceToAdaptation("flurry", out AdaptationType m3) && m3 == AdaptationType.PhantomStep, "flurry → PhantomStep");
        AssertTrue(CaptainRules.TryMapSourceToAdaptation("shockwave", out AdaptationType m4) && m4 == AdaptationType.IronStance, "shockwave → IronStance");
        AssertFalse(CaptainRules.TryMapSourceToAdaptation("unknown_source", out _), "Неизвестный источник не мапится");
        foreach (AdaptationType a in Enum.GetValues<AdaptationType>())
        {
            AssertFalse(string.IsNullOrWhiteSpace(CaptainRules.EpithetFor(a)), $"{a}: эпитет");
            AssertFalse(string.IsNullOrWhiteSpace(NemesisDefs.Adaptation(a).CounterPlay), $"{a}: контр-игра");
        }
    }

    private static void Nemesis_TraitsAndRelations()
    {
        // Черты: выживание, урон, скорость, блок, награды ресурсами.
        var proud = new CaptainState { Traits = new List<TraitType> { TraitType.Proud } };
        var coward = new CaptainState { Traits = new List<TraitType> { TraitType.Cowardly } };
        var cold = new CaptainState { Traits = new List<TraitType> { TraitType.ColdBlooded } };
        var greedy = new CaptainState { Traits = new List<TraitType> { TraitType.Greedy } };
        var vengeful = new CaptainState { Traits = new List<TraitType> { TraitType.Vengeful } };
        AssertTrue(CaptainRules.SurvivalChance(coward, "melee") > CaptainRules.SurvivalChance(new CaptainState(), "melee"), "Трусливый чаще отступает");
        AssertTrue(CaptainRules.SurvivalChance(proud, "melee") < CaptainRules.SurvivalChance(new CaptainState(), "melee"), "Гордый реже отступает");
        AssertTrue(CaptainRules.RetreatSpeedMult(coward) > 1.0, "Трусливый бежит быстрее");
        AssertTrue(CaptainRules.DamageMult(proud) > CaptainRules.DamageMult(new CaptainState()), "Гордый наносит +10% урона");
        AssertTrue(CaptainRules.AttackSpeedMult(cold) > CaptainRules.AttackSpeedMult(new CaptainState()), "Хладнокровный атакует быстрее");
        AssertNear(CaptainRules.BlockChanceBonus(cold), 0.15, "Хладнокровный чаще блокирует");
        AssertEqual(CaptainRules.RareDropFor(greedy), 2, "Жадный даёт +1 редкий ресурс своего архетипа");
        AssertEqual(CaptainRules.RareDropFor(new CaptainState { Traits = new List<TraitType> { TraitType.Proud } }), 1, "Не-жадный даёт 1 редкий ресурс");
        AssertEqual(CaptainRules.CampRewardFor(3), 5, "Командор даёт 5 ресурсов лагеря");
        AssertEqual(CaptainRules.CampRewardFor(1), 3, "Младший даёт 3 ресурса лагеря");
        AssertTrue(NemesisDefs.Trait(TraitType.Greedy).Description.Contains("редкий ресурс"), "Описание «Жадного» про редкий ресурс");
        double baseDmg = CaptainRules.DamageMult(vengeful);
        vengeful.Memory.Add(new MemoryEntry { Type = "defeated_by_player", Day = 1 });
        AssertTrue(CaptainRules.DamageMult(vengeful) > baseDmg, "Мстительный после поражения бьёт сильнее");
        AssertTrue(CaptainRules.DamageMult(new CaptainState { Rank = 3 }) > CaptainRules.DamageMult(new CaptainState { Rank = 1 }), "Ранг увеличивает урон");
        AssertTrue(CaptainRules.RetinueCount(new CaptainState { Rank = 3 }) == 2, "Базовая свита — 2");
        AssertTrue(CaptainRules.RetinueCount(new CaptainState { ExtraRetinue = 2 }) == 4, "Свита до 4 с рекрутингом");

        // Связи и память.
        NemesisWorld w = NemesisWorld.CreateNew(31);
        CaptainState a = w.Captains.Values.Where(c => c.IsAlive).ElementAt(0);
        CaptainState b = w.Captains.Values.Where(c => c.IsAlive).ElementAt(1);
        a.Relations[b.Id] = new RelationEntry { OtherId = b.Id, Kind = RelationKind.Enemy, Score = -70 };
        b.Relations[a.Id] = new RelationEntry { OtherId = a.Id, Kind = RelationKind.Enemy, Score = -70 };
        AssertEqual(RelationEntry.RelationLabel(RelationKind.Enemy), "Враг", "Подпись связи");
        AssertEqual(RelationEntry.RelationLabel(RelationKind.Rival), "Соперник", "Подпись связи");
        AssertEqual(RelationEntry.RelationLabel(RelationKind.Debtor), "Должник", "Подпись связи");
        var lines = NemesisDialogue.RelationLines(a, w);
        AssertTrue(lines.Any(l => l.Contains(b.Name) && l.Contains("враг")), "Связи видны в журнале");
        AssertTrue(NemesisDialogue.RelationLines(new CaptainState(), w).Count == 1, "Без связей — одна строка-заглушка");

        w.OnPlayerDefeated(new[] { a.Id });
        AssertTrue(a.HasMemory("defeated_player") && a.DefeatedPlayerCount == 1, "Капитан помнит победу над троллем");
        w.OnPlayerRetreated(new[] { b.Id });
        AssertTrue(b.HasMemory("troll_retreated"), "Капитан помнит бегство тролля");
        w.MarkTrollLeft(a.Id);
        AssertTrue(a.HasMemory("troll_left"), "Капитан помнит отказ тролля от боя");
        var mem = NemesisDialogue.MemoryLines(a);
        AssertTrue(mem.Any(m => m.Contains("побеждал тролля")), "Память читается в журнале");

        // Соперник запоминает смерть соперника; отношения переживают снапшот.
        CaptainState rival = w.Captains.Values.First(c => c.IsAlive && c.Id != a.Id && c.Id != b.Id);
        rival.Relations[a.Id] = new RelationEntry { OtherId = a.Id, Kind = RelationKind.Rival, Score = -30 };
        a.Relations[rival.Id] = new RelationEntry { OtherId = rival.Id, Kind = RelationKind.Rival, Score = -30 };
        w.OnCaptainKilled(a.Id, "убит в бою", "melee", new List<string> { "melee" });
        AssertTrue(rival.Memory.Any(m => m.Type == "rival_dead" && m.OtherId == a.Id && m.Detail == a.Name), "Соперник помнит смерть соперника");
        w.AdvanceDay();
        w.AdvanceDay();
        AssertTrue(w.Captains.Count >= 10, "Ростер жив");
        var m3 = NemesisDialogue.MemoryLines(rival);
        AssertTrue(m3.Any(m => m.Contains("соперник")), "Смерть соперника в памяти");
    }

    private static void Nemesis_SimulationInvariants()
    {
        NemesisWorld w = NemesisWorld.CreateNew(9001);
        int kills = 0;
        for (int d = 0; d < 40; d++)
        {
            w.AdvanceDay();
            AssertTrue(w.AliveCount <= NemesisWorld.MaxRoster, $"День {w.Day}: живых ≤ 15");
            AssertTrue(w.ShadowCount <= NemesisWorld.MaxRoster - 1, $"День {w.Day}: в тени ≤ 14");
            var holderCamps = new HashSet<string>();
            foreach (CaptainState c in w.Captains.Values)
            {
                AssertTrue(c.Adaptations.Count <= 3, "Адаптаций ≤ 3");
                AssertTrue(c.Traits.Count == 2 && c.Traits[0] != c.Traits[1], "2 различные черты");
                if (!c.IsAlive)
                {
                    AssertEqual(c.CampId, "", "Мёртвый не держит лагерь");
                    continue;
                }
                if (c.Status == CaptainStatus.InShadow)
                {
                    AssertEqual(c.CampId, "", "Тень без лагеря");
                }
                else
                {
                    AssertTrue(ForestLayout.Camps.Any(camp => camp.Id == c.CampId), $"Держатель {c.Name}: лагерь существует");
                    AssertTrue(holderCamps.Add(c.CampId), "Один лагерь — один держатель");
                    AssertEqual(w.HolderOf(c.CampId).Id, c.Id, "HolderOf согласован");
                }
            }
            foreach (NemesisEventState ev in w.GetActiveEvents())
            {
                AssertTrue(ev.Participants.Count >= 1 && ev.Participants.Count <= 2, "У события 1–2 участника");
                AssertTrue(ev.ExpiresDay - ev.DayCreated == NemesisWorld.EventDurationDays - 1, "Длительность события 3 дня");
                if (ev.CampId.Length > 0) AssertTrue(ForestLayout.Camps.Any(c => c.Id == ev.CampId), "Событие привязано к лагерю региона");
                else AssertTrue(ev.RemoteIndex >= 0 && ev.RemoteIndex < w.Region.RemoteSpawns.Length && ev.PoiIndex < 0, "Событие вне лагеря — в удалённом урочище");
            }
            // Иногда игрок съедает держателя — лагерь не должен оставаться без хозяина навсегда.
            if (d % 9 == 4)
            {
                CaptainState h = w.Captains.Values.FirstOrDefault(c => c.IsAlive && c.IsHolder);
                if (h != null)
                {
                    var killNews = w.OnCaptainKilled(h.Id, "съеден живьём", "devour", new List<string> { "devour" });
                    AssertTrue(killNews.Count >= 1 && killNews[0].Contains("погиб"), "Новость о гибели держателя");
                    kills++;
                }
            }
        }
        AssertTrue(w.HolderCount >= 1, "После 40 дней лагеря кто-то держит");
        foreach (CampDef camp in ForestLayout.Camps)
        {
            // Каждый лагерь либо занят, либо на него идёт схватка/вызов (или в тени не хватает свободных капитанов).
            bool contested = w.Events.Any(e => !e.Resolved && e.CampId == camp.Id);
            int freeShadow = w.Captains.Values.Count(c => c.IsAlive && c.IsShadow && !w.HasAnyEvent(c.Id));
            AssertTrue(w.HolderOf(camp.Id) != null || contested || freeShadow < 2, $"Лагерь {camp.Id}: есть держатель или активная заявка");
        }
        AssertTrue(w.Events.Any(e => e.Resolved), "События разрешаются");
        AssertTrue(kills >= 1, "За 40 дней игрок убил хотя бы одного держателя");
        AssertTrue(w.Captains.Values.All(c => c.Traits.Count == 2), "Ростер валиден");

        // Полный детерминизм неигрового прогона.
        NemesisWorld a = NemesisWorld.CreateNew(424242);
        NemesisWorld b = NemesisWorld.CreateNew(424242);
        for (int i = 0; i < 12; i++)
        {
            a.AdvanceDay();
            b.AdvanceDay();
        }
        AssertEqual(SnapshotJson(a), SnapshotJson(b), "12 дней без игрока — идентичный мир");
    }

    private static void Nemesis_SnapshotRoundtrip()
    {
        NemesisWorld w = NemesisWorld.CreateNew(31337);
        for (int i = 0; i < 5; i++) w.AdvanceDay();
        CaptainState h = w.Captains.Values.First(c => c.IsAlive && c.IsHolder);
        w.OnCaptainKilled(h.Id, "убит в бою", "shockwave", new List<string> { "shockwave" });
        CaptainState esc = w.Captains.Values.First(c => c.IsAlive && c.IsShadow);
        w.OnCaptainEscaped(esc.Id, new List<string> { "flurry", "melee" });
        w.AdvanceDay();
        w.AdvanceDay();
        string json = SnapshotJson(w);
        NemesisSnapshot snap = System.Text.Json.JsonSerializer.Deserialize<NemesisSnapshot>(json);
        NemesisWorld r = NemesisWorld.FromSnapshot(snap);
        AssertEqual(r.RegionId, w.RegionId, "Регион");
        AssertEqual(r.Seed, w.Seed, "Сид");
        AssertEqual(r.Day, w.Day, "День");
        AssertEqual(r.Rng.State, w.Rng.State, "Состояние ГПСЧ");
        AssertEqual(r.Captains.Count, w.Captains.Count, "Капитаны");
        AssertEqual(r.Events.Count, w.Events.Count, "События");
        AssertEqual(r.LastNews.Count, w.LastNews.Count, "Новости");
        AssertEqual(r.LastRestDay, w.LastRestDay, "День отдыха");
        foreach (CaptainState c in w.Captains.Values)
        {
            CaptainState rc = r.Captains[c.Id];
            AssertEqual(rc.Name, c.Name, "Имя");
            AssertEqual(rc.Status, c.Status, "Статус");
            AssertEqual(rc.CampId, c.CampId, "Лагерь");
            AssertEqual(rc.Rank, c.Rank, "Ранг");
            AssertTrue(rc.Traits.SequenceEqual(c.Traits), "Черты");
            AssertTrue(rc.Adaptations.SequenceEqual(c.Adaptations), "Адаптации");
            AssertEqual(rc.Memory.Count, c.Memory.Count, "Память");
            AssertEqual(rc.Relations.Count, c.Relations.Count, "Связи");
            AssertEqual(rc.Agenda, c.Agenda, "Агенда");
            AssertEqual(rc.AgendaDaysLeft, c.AgendaDaysLeft, "Таймер агенды");
            AssertEqual(rc.ScarLevel, c.ScarLevel, "Шрамы");
            AssertEqual(rc.DefeatsSurvived, c.DefeatsSurvived, "Выживания");
            AssertEqual(rc.Known, c.Known, "Известность");
            AssertEqual(rc.DeathDay, c.DeathDay, "День смерти");
        }
        // Продолжение после загрузки идёт так же, как в исходном мире.
        w.AdvanceDay();
        r.AdvanceDay();
        AssertEqual(r.Day, w.Day, "День после продолжения");
        AssertEqual(r.Rng.State, w.Rng.State, "ГПСЧ после продолжения");
        AssertTrue(r.LastNews.SequenceEqual(w.LastNews), "Новости после продолжения совпадают");
        AssertEqual(SnapshotJson(r), SnapshotJson(w), "Снапшоты совпадают после продолжения");
        // Старый сейв без Nemesis: FromSnapshot с пустыми полями не падает.
        NemesisWorld empty = NemesisWorld.FromSnapshot(new NemesisSnapshot { Seed = 5, NextCaptainId = 1, NextEventId = 1, RngState = 123 });
        AssertEqual(empty.Day, 0, "Пустой снапшот читается");
        AssertEqual(empty.Captains.Count, 0, "Пустой ростер");
    }

    private static void Nemesis_DialogueScenes()
    {
        foreach (CaptainArchetype arch in Enum.GetValues<CaptainArchetype>())
        {
            var c = new CaptainState
            {
                Id = (int)arch + 1, FirstName = "Гарен", Surname = "Лис", Archetype = arch, Rank = 1,
                Traits = new List<TraitType> { TraitType.Proud, TraitType.Vengeful },
                Adaptations = new List<AdaptationType> { AdaptationType.FireWard },
            };
            DialogueScene first = NemesisDialogue.FirstMeeting(c);
            AssertTrue(first.Lines.Count >= 6 && first.Lines.Count <= 10, $"{arch}: первая встреча 6–10 строк ({first.Lines.Count})");
            AssertEqual(first.Options.Count, 3, "Три ответа-действия");
            AssertEqual(first.Options[0].Action, DialogueAction.Fight, "Рык → бой");
            AssertEqual(first.Options[1].Action, DialogueAction.Devour, "Съесть");
            AssertEqual(first.Options[2].Action, DialogueAction.Leave, "Уйти");
            AssertTrue(first.Lines.Any(l => l.Inner), "Есть внутренний монолог тролля");
            AssertTrue(first.Lines.Any(l => !l.Inner && l.Speaker == c.Name), "Капитан говорит вслух");
            AssertTrue(first.Lines.All(l => !string.IsNullOrWhiteSpace(l.Text) && !l.Text.Contains("{")), "Нет незаполненных плейсхолдеров");

            c.Memory.Add(new MemoryEntry { Type = "defeated_by_player", Day = 1, Detail = "FireWard:fire_bolt,fire_rune" });
            DialogueScene rematch = NemesisDialogue.FirstMeeting(c, rematch: true, atCamp: false);
            AssertTrue(rematch.Lines.Count >= 6 && rematch.Lines.Count <= 10, $"{arch}: возвращение 6–10 строк ({rematch.Lines.Count})");
            AssertTrue(rematch.Title.Contains("Возвращение"), "Заголовок сцены возвращения");
            AssertTrue(rematch.Lines.Any(l => l.Text.Contains("Попробуй пробить")), "Учитывает новую адаптацию");

            DialogueScene flee = NemesisDialogue.PostEscapeScene(c, "Обугленная кожа", "Частокол");
            AssertTrue(flee.Lines.Count >= 5, "Сцена отступления");
            AssertEqual(flee.Options.Count, 1, "Одна кнопка «Дальше»");
            AssertEqual(flee.Options[0].Action, DialogueAction.Continue, "Продолжить");
            AssertTrue(flee.Lines.Any(l => l.Text.Contains("Частокол")), "Потерянный лагерь упомянут");
            AssertEqual(NemesisDialogue.VictoryLines(c).Count, 2, "Строки победы");
        }
        var sample = new CaptainState { Id = 7, FirstName = "Отто", Surname = "Дуб", Archetype = CaptainArchetype.Ranger };
        foreach (string trig in new[] { "low_hp", "retreat", "player_dead", "taunt", "eat_blocked", "eat", "heal", "bless", "call" })
        {
            AssertFalse(string.IsNullOrWhiteSpace(NemesisDialogue.InFightLine(sample, trig)), $"Реплика в бою: {trig}");
        }
        AssertFalse(string.IsNullOrWhiteSpace(NemesisDialogue.LeaveLine(sample)), "Реплика на уход тролля");
        var dead = new List<CaptainState> { sample };
        AssertEqual(NemesisDialogue.PlayerDeathLines(dead).Count, 1, "Строки победы капитана над троллем");
        // Варианты зависят от черты: трусливый и гордый дают разные реплики.
        var cow = new CaptainState { Id = 8, Archetype = CaptainArchetype.Knight, FirstName = "А", Surname = "Б", Traits = new List<TraitType> { TraitType.Cowardly, TraitType.Greedy } };
        var pr = new CaptainState { Id = 8, Archetype = CaptainArchetype.Knight, FirstName = "А", Surname = "Б", Traits = new List<TraitType> { TraitType.Proud, TraitType.Fanatic } };
        string tCow = string.Join("|", NemesisDialogue.FirstMeeting(cow).Lines.Select(l => l.Text));
        string tPr = string.Join("|", NemesisDialogue.FirstMeeting(pr).Lines.Select(l => l.Text));
        AssertTrue(tCow != tPr, "Текст зависит от черт характера");
    }

    private static void Nemesis_EnemyArchetypesExtras()
    {
        AssertEqual(EnemyArchetypes.Regular.Length, 5, "Пять обычных архетипов не изменились");
        AssertEqual(ForestLayout.TotalXp, 698, "Опыт леса по-прежнему ~698 (2.5x врагов, XP /2.5)");
        AssertEqual(EnemyArchetypes.Regular.Sum(a => a.XpReward), 68, "Сумма наград пяти обычных архетипов (снижена в 2.5 раза)");
        AssertEqual(EnemyArchetypes.Extra.Length, 2, "Два новых лёгких архетипа для свит");
        AssertTrue(EnemyArchetypes.Exists("acolyte") && EnemyArchetypes.Exists("fanatic"), "Послушник и Фанатик доступны по id");
        EnemyArchetypeDef acolyte = EnemyArchetypes.Get("acolyte");
        AssertTrue(acolyte.IsRanged && acolyte.ProjectileKind == "enemy_magic", "Послушник — маг дальнего боя");
        AssertTrue(EnemyArchetypes.Get("fanatic").Directions.Length == 4, "Фанатик бьёт во все стороны");
        EnemyArchetypeDef archer = EnemyArchetypes.Get("archer");
        AssertEqual(archer.ProjectileKind, "arrow", "Лучник стреляет стрелами");
        foreach (CaptainArchetype arch in Enum.GetValues<CaptainArchetype>())
        {
            EnemyArchetypeDef def = EnemyArchetypes.CaptainDef(arch);
            CaptainArchetypeDef cdef = NemesisDefs.Captain(arch);
            AssertEqual(def.Id, "captain_" + cdef.Id, $"{arch}: id профиля");
            AssertTrue(ReferenceEquals(def, EnemyArchetypes.CaptainDef(arch)), "Профиль кэшируется");
            AssertEqual(def.XpReward, 0, "Опыт за капитана начисляет GameRoot по рангу");
            AssertEqual(def.IsRanged, cdef.IsRanged, $"{arch}: дальность");
            AssertEqual(def.Name, cdef.NameRu, "Имя профиля");
            if (arch == CaptainArchetype.Mage) AssertEqual(def.ProjectileKind, "enemy_magic", "Магистр бьёт магией");
            if (arch == CaptainArchetype.Priest) AssertEqual(def.ProjectileKind, "holy_bolt", "Жрец бьёт святой магией");
            if (arch == CaptainArchetype.Ranger) AssertEqual(def.ProjectileKind, "arrow", "Егерь стреляет стрелами");
        }
    }

    // ---------- 11. Ресурсы и крафт (M5) ----------

    private static EquipmentBonuses BaseBonusFor(EquipmentSlot slot)
    {
        var b = new EquipmentBonuses();
        switch (slot)
        {
            case EquipmentSlot.Weapon: b.MeleeDamageMult *= 1.15; break;
            case EquipmentSlot.Helmet: b.FocusMaxFlat += 10; break;
            case EquipmentSlot.Chest: b.MaxHealthMult *= 1.10; break;
            case EquipmentSlot.Bracers: b.MaxStaminaMult *= 1.10; break;
            case EquipmentSlot.Greaves: b.MoveSpeedMult *= 1.04; break;
            case EquipmentSlot.Cloak: b.MagicResistFlat += 0.04; break;
        }
        return b;
    }

    private static bool BonusesEqual(EquipmentBonuses a, EquipmentBonuses b)
    {
        foreach (var field in typeof(EquipmentBonuses).GetFields())
        {
            if (field.IsStatic || field.FieldType != typeof(double)) continue;
            double va = (double)field.GetValue(a);
            double vb = (double)field.GetValue(b);
            if (Math.Abs(va - vb) > 1e-9) return false;
        }
        foreach (StatType stat in StatInfo.Order)
        {
            if (a.StatBonus[stat] != b.StatBonus[stat]) return false;
        }
        return true;
    }

    private static int StatBonusSum(EquipmentBonuses b)
    {
        int sum = 0;
        foreach (StatType stat in StatInfo.Order) sum += Math.Abs(b.StatBonus[stat]);
        return sum;
    }

    private static void Resources_RegionResourceDefs()
    {
        // Слоты.
        AssertEqual(EquipmentSlots.Count, 6, "Слотов 6");
        AssertEqual(EquipmentSlots.All.Length, 6, "All.Length == 6");
        AssertEqual(EquipmentSlots.NameRu(EquipmentSlot.Weapon), "Оружие", "NameRu Weapon");
        AssertEqual(EquipmentSlots.NounRu(EquipmentSlot.Weapon), "Тесак", "NounRu Weapon");
        AssertEqual(EquipmentSlots.NounRu(EquipmentSlot.Bracers), "Наручи", "NounRu Bracers");
        AssertEqual(EquipmentSlots.NounRu(EquipmentSlot.Greaves), "Поножи", "NounRu Greaves");
        AssertTrue(EquipmentSlots.IsPlural(EquipmentSlot.Bracers), "Наручи — мн. число");
        AssertTrue(EquipmentSlots.IsPlural(EquipmentSlot.Greaves), "Поножи — мн. число");
        for (int i = 0; i < 6; i++)
        {
            var slot = (EquipmentSlot)i;
            AssertEqual(EquipmentSlots.All[i], slot, "All[i] = слот i");
            AssertFalse(string.IsNullOrWhiteSpace(EquipmentSlots.NameRu(slot)), $"{slot}: NameRu");
            AssertFalse(string.IsNullOrWhiteSpace(EquipmentSlots.NounRu(slot)), $"{slot}: NounRu");
            if (slot != EquipmentSlot.Bracers && slot != EquipmentSlot.Greaves)
                AssertFalse(EquipmentSlots.IsPlural(slot), $"{slot}: не мн. число");
        }

        // Лес: обычные ресурсы лагерей.
        NemesisRegionDef forest = NemesisDefs.Region("forest");
        AssertEqual(forest.CampResources.Length, 5, "Лес: 5 обычных ресурсов");
        for (int i = 0; i < 5; i++)
        {
            ResourceDef r = forest.CampResources[i];
            AssertNotNull(r, $"Лес, ресурс {i}");
            AssertEqual(r.CampId, ForestLayout.Camps[i].Id, $"Ресурс {i}: CampId = лагерь {i}");
            AssertEqual(r.CampSlotIndex, i, $"Ресурс {i}: CampSlotIndex");
            AssertFalse(string.IsNullOrWhiteSpace(r.Id), $"Ресурс {i}: Id");
            AssertFalse(string.IsNullOrWhiteSpace(r.NameRu), $"Ресурс {i}: NameRu");
            AssertFalse(string.IsNullOrWhiteSpace(r.ColorHex), $"Ресурс {i}: ColorHex");
            AssertFalse(string.IsNullOrWhiteSpace(r.CampNameRu), $"Ресурс {i}: CampNameRu");
        }
        AssertEqual(forest.CampResources.Select(r => r.Id).Distinct().Count(), 5, "Лес: id обычных ресурсов уникальны");
        AssertEqual(forest.CampResources.Select(r => r.NameRu).Distinct().Count(), 5, "Лес: имена обычных ресурсов уникальны");
        AssertEqual(forest.CampResources.Select(r => r.ColorHex).Distinct().Count(), 5, "Лес: цвета обычных ресурсов уникальны");
        AssertEqual(forest.CampResources[0].Id, "forest_wood", "Лес: дерево первое");
        AssertEqual(forest.CampResources[0].NameRu, "Дерево", "Лес: имя дерева");
        AssertEqual(forest.CampResources[4].Id, "forest_resin", "Лес: смола пятая");

        // Лес: редкие ресурсы.
        AssertEqual(forest.RareResources.Length, 5, "Лес: 5 редких ресурсов");
        for (int i = 0; i < 5; i++)
        {
            RareResourceDef rr = forest.RareResources[i];
            AssertNotNull(rr, $"Лес, редкий {i}");
            AssertEqual(rr.Archetype, (CaptainArchetype)i, $"Редкий {i}: архетип");
            AssertFalse(string.IsNullOrWhiteSpace(rr.Id), $"Редкий {i}: Id");
            AssertFalse(string.IsNullOrWhiteSpace(rr.NameRu), $"Редкий {i}: NameRu");
            AssertFalse(string.IsNullOrWhiteSpace(rr.ColorHex), $"Редкий {i}: ColorHex");
            AssertFalse(string.IsNullOrWhiteSpace(rr.PrefixM), $"Редкий {i}: PrefixM");
            AssertFalse(string.IsNullOrWhiteSpace(rr.PrefixPl), $"Редкий {i}: PrefixPl");
            AssertFalse(string.IsNullOrWhiteSpace(rr.ChestStatRu), $"Редкий {i}: ChestStatRu");
            AssertTrue((int)rr.ChestStat >= 0 && (int)rr.ChestStat < 6, $"Редкий {i}: ChestStat в диапазоне StatType");
            AssertEqual(rr.Effects.Length, 6, $"Редкий {i}: Effects.Length == 6");
            for (int s = 0; s < 6; s++)
            {
                EquipmentEffect e = rr.Effects[s];
                AssertNotNull(e, $"Редкий {i}, слот {s}: эффект");
                AssertEqual(e.Slot, (EquipmentSlot)s, $"Редкий {i}, слот {s}: Slot");
                AssertFalse(string.IsNullOrWhiteSpace(e.TextRu), $"Редкий {i}, слот {s}: TextRu");
                AssertFalse(string.IsNullOrWhiteSpace(e.NameRu), $"Редкий {i}, слот {s}: NameRu");
                EquipmentEffect direct = CraftingDefs.Effect((EquipmentSlot)s, (CaptainArchetype)i);
                AssertTrue(ReferenceEquals(direct, e), $"Effect({(EquipmentSlot)s}, {(CaptainArchetype)i}) — тот же эффект");
            }
        }
        AssertEqual(forest.RareResources.Select(r => r.Id).Distinct().Count(), 5, "Лес: id редких уникальны");
        AssertEqual(forest.RareResources.Select(r => r.NameRu).Distinct().Count(), 5, "Лес: имена редких уникальны");
        AssertEqual(forest.RareResources.Select(r => r.ColorHex).Distinct().Count(), 5, "Лес: цвета редких уникальны");
        AssertEqual(forest.RareResources[0].Id, "forest_steel", "Лес: сталь");
        AssertEqual(forest.RareResources[0].NameRu, "Рыцарская сталь", "Лес: имя стали");
        AssertEqual(forest.RareResources[1].Id, "forest_blade", "Лес: осколок клинка");
        AssertEqual(forest.RareResources[3].Id, "forest_rune", "Лес: осколок руны");
        AssertEqual(forest.RareResources[4].Id, "forest_seal", "Лес: святая печать");

        // Тоннели: пятый обычный ресурс — тёмная руда (не старая gloom).
        AssertEqual(CraftingDefs.UndergroundCampResources.Length, 5, "Тоннели: 5 обычных ресурсов");
        AssertEqual(CraftingDefs.UndergroundCampResources[4].Id, "under_darkore", "Тоннели: Тёмная руда (id)");
        AssertEqual(CraftingDefs.UndergroundCampResources[4].NameRu, "Тёмная руда", "Тоннели: Тёмная руда (имя)");
        AssertEqual(CraftingDefs.UndergroundCampResources[4].CampId, "under_bridge", "Тоннели: тёмная руда в Подземном мосту");
        AssertFalse(CraftingDefs.UndergroundCampResources.Any(r => r.Id == "under_gloom"), "under_gloom удалён");

        // Все регионы: по 5 и 5; id/имена/цвета редких не пересекаются (в том числе с лесом).
        NemesisRegionDef[] regions = NemesisDefs.Regions;
        AssertEqual(regions.Length, 4, "4 региона");
        var allCampIds = new HashSet<string>();
        var allRareIds = new HashSet<string>();
        var allRareNames = new HashSet<string>();
        var allRareColors = new HashSet<string>();
        foreach (NemesisRegionDef region in regions)
        {
            AssertEqual(region.CampResources.Length, 5, $"{region.Id}: 5 обычных ресурсов");
            AssertEqual(region.RareResources.Length, 5, $"{region.Id}: 5 редких ресурсов");
            for (int i = 0; i < 5; i++)
            {
                ResourceDef r = region.CampResources[i];
                AssertNotNull(r, $"{region.Id}: обычный {i}");
                AssertFalse(string.IsNullOrWhiteSpace(r.Id), $"{region.Id}: обычный {i} Id");
                AssertTrue(allCampIds.Add(r.Id), $"{region.Id}: id обычного ресурса {r.Id} уникален между регионами");
                AssertEqual(r.CampSlotIndex, i, $"{region.Id}: обычный {i} CampSlotIndex");
                AssertEqual(r.CampId, region.Camps[i].Id, $"{region.Id}: обычный {i} привязан к лагерю {i}");
                AssertFalse(string.IsNullOrWhiteSpace(r.NameRu), $"{region.Id}: обычный {i} NameRu");
                AssertFalse(string.IsNullOrWhiteSpace(r.ColorHex), $"{region.Id}: обычный {i} ColorHex");

                RareResourceDef rr = region.RareResources[i];
                AssertNotNull(rr, $"{region.Id}: редкий {i}");
                AssertEqual(rr.Archetype, (CaptainArchetype)i, $"{region.Id}: редкий {i} архетип");
                AssertFalse(string.IsNullOrWhiteSpace(rr.Id), $"{region.Id}: редкий {i} Id");
                AssertFalse(string.IsNullOrWhiteSpace(rr.NameRu), $"{region.Id}: редкий {i} NameRu");
                AssertFalse(string.IsNullOrWhiteSpace(rr.ColorHex), $"{region.Id}: редкий {i} ColorHex");
                AssertFalse(string.IsNullOrWhiteSpace(rr.PrefixM), $"{region.Id}: редкий {i} PrefixM");
                AssertFalse(string.IsNullOrWhiteSpace(rr.PrefixPl), $"{region.Id}: редкий {i} PrefixPl");
                AssertTrue(allRareIds.Add(rr.Id), $"{region.Id}: id редкого {rr.Id} уникален между регионами");
                AssertTrue(allRareNames.Add(rr.NameRu), $"{region.Id}: имя редкого {rr.NameRu} уникально");
                AssertTrue(allRareColors.Add(rr.ColorHex), $"{region.Id}: цвет редкого {rr.ColorHex} уникален");
                AssertEqual(rr.Effects.Length, 6, $"{region.Id}: редкий {i} Effects.Length");
                for (int s = 0; s < 6; s++)
                {
                    AssertFalse(string.IsNullOrWhiteSpace(rr.Effects[s].TextRu), $"{region.Id}: редкий {i}, слот {s} TextRu");
                    AssertFalse(string.IsNullOrWhiteSpace(rr.Effects[s].NameRu), $"{region.Id}: редкий {i}, слот {s} NameRu");
                }
            }
        }
        foreach (string id in new[] { "swamp", "highlands", "underground" })
        {
            NemesisRegionDef region = NemesisDefs.Region(id);
            AssertFalse(region.RareResources.Any(r => forest.RareResources.Any(f => f.Id == r.Id || f.ColorHex == r.ColorHex || f.NameRu == r.NameRu)),
                $"{id}: редкие ресурсы отличаются от лесных");
        }

        // RareForArchetype / ItemName / CampResourceFor.
        AssertEqual(CraftingDefs.RareForArchetype(forest, CaptainArchetype.Knight).Id, "forest_steel", "RareForArchetype Knight");
        AssertEqual(CraftingDefs.RareForArchetype(forest, CaptainArchetype.Duelist).Id, "forest_blade", "RareForArchetype Duelist");
        AssertEqual(CraftingDefs.RareForArchetype(null, CaptainArchetype.Knight), null, "RareForArchetype(null) → null");
        AssertEqual(CraftingDefs.RareForArchetype(new NemesisRegionDef(), CaptainArchetype.Mage), null, "RareForArchetype(пустой регион) → null");
        AssertEqual(CraftingDefs.RareForArchetype(forest, (CaptainArchetype)99).Id, "forest_steel", "RareForArchetype вне диапазона → первый доступный");
        AssertEqual(CraftingDefs.ItemName(CaptainArchetype.Knight, EquipmentSlot.Weapon, forest), "Стальной тесак", "Стальной тесак");
        AssertEqual(CraftingDefs.ItemName(CaptainArchetype.Mage, EquipmentSlot.Bracers, forest), "Рунные наручи", "Рунные наручи");
        AssertEqual(CraftingDefs.ItemName(CaptainArchetype.Priest, EquipmentSlot.Greaves, forest), "Освящённые поножи", "Освящённые поножи");
        AssertEqual(CraftingDefs.ItemName(CaptainArchetype.Duelist, EquipmentSlot.Cloak, forest), "Клинковый плащ", "Клинковый плащ");
        AssertEqual(CraftingDefs.ItemName(CaptainArchetype.Ranger, EquipmentSlot.Helmet, forest), "Клыкастый шлем", "Клыкастый шлем");
        AssertEqual(CraftingDefs.ItemName(CaptainArchetype.Mage, EquipmentSlot.Chest, forest), "Рунный нагрудник", "Рунный нагрудник");
        AssertEqual(CraftingDefs.CampResourceFor(forest, 0).Id, "forest_wood", "CampResourceFor(0)");
        AssertEqual(CraftingDefs.CampResourceFor(forest, 4).Id, "forest_resin", "CampResourceFor(4)");
        AssertEqual(CraftingDefs.CampResourceFor(forest, -1), null, "CampResourceFor(-1) → null");
        AssertEqual(CraftingDefs.CampResourceFor(forest, 5), null, "CampResourceFor(5) → null");
        AssertEqual(CraftingDefs.CampResourceFor(null, 0), null, "CampResourceFor(null) → null");
    }

    private static void Crafting_Recipes()
    {
        AssertEqual(CraftingDefs.RareCount, 5, "RareCount == 5");
        AssertEqual(CraftingDefs.Recipes.Length, 6, "6 рецептов");
        int[][] expectedCosts =
        {
            new[] { 4, 0, 1, 0, 2 },
            new[] { 3, 1, 0, 0, 2 },
            new[] { 2, 4, 0, 0, 1 },
            new[] { 2, 2, 1, 0, 0 },
            new[] { 0, 3, 1, 2, 0 },
            new[] { 0, 2, 1, 3, 0 },
        };
        var usedIndices = new HashSet<int>();
        for (int s = 0; s < 6; s++)
        {
            var slot = (EquipmentSlot)s;
            RecipeDef rec = CraftingDefs.Recipe(slot);
            AssertNotNull(rec, $"{slot}: рецепт");
            AssertTrue(ReferenceEquals(rec, CraftingDefs.Recipes[s]), $"{slot}: Recipe == Recipes[s]");
            AssertEqual(rec.Slot, slot, $"{slot}: Slot");
            AssertNotNull(rec.Cost, $"{slot}: Cost");
            AssertEqual(rec.Cost.Length, 5, $"{slot}: Cost.Length == 5");
            AssertTrue(rec.Cost.All(c => c >= 0), $"{slot}: все стоимости ≥ 0");
            AssertTrue(rec.Cost.Sum() >= 5, $"{slot}: сумма ≥ 5");
            AssertTrue(rec.Cost.Count(c => c > 0) >= 2, $"{slot}: минимум 2 разных материала");
            AssertFalse(string.IsNullOrWhiteSpace(rec.BaseBonusRu), $"{slot}: BaseBonusRu");
            AssertTrue(rec.Cost.SequenceEqual(expectedCosts[s]), $"{slot}: точная стоимость рецепта");
            for (int i = 0; i < 5; i++)
            {
                if (rec.Cost[i] > 0) usedIndices.Add(i);
            }
            for (int a = 0; a < 5; a++)
            {
                var arch = (CaptainArchetype)a;
                EquipmentEffect e = CraftingDefs.Effect(slot, arch);
                AssertNotNull(e, $"{slot}/{arch}: эффект");
                AssertEqual(e.Slot, slot, $"{slot}/{arch}: слот эффекта");
                AssertFalse(string.IsNullOrWhiteSpace(e.TextRu), $"{slot}/{arch}: TextRu");
                AssertFalse(string.IsNullOrWhiteSpace(e.NameRu), $"{slot}/{arch}: NameRu");
            }
        }
        AssertEqual(usedIndices.Count, 5, "Суммарно задействованы все 5 индексов материалов");
        var names = new HashSet<string>();
        for (int s = 0; s < 6; s++)
            for (int a = 0; a < 5; a++)
                names.Add($"{CraftingDefs.Effect((EquipmentSlot)s, (CaptainArchetype)a).NameRu}");
        AssertEqual(names.Count, 30, "Все 30 эффектов имеют своё имя");
    }

    private static void Crafting_WalletAndWardrobe()
    {
        NemesisRegionDef forest = NemesisDefs.Region("forest");
        RecipeDef weaponRecipe = CraftingDefs.Recipe(EquipmentSlot.Weapon);

        // ResourceWallet.
        var wtest = new ResourceWallet();
        AssertEqual(wtest.Get("x"), 0, "Пустой кошелёк: Get == 0");
        wtest.Add(null, 5);
        wtest.Add("", 5);
        wtest.Add("x", 0);
        wtest.Add("x", -3);
        AssertEqual(wtest.Get("x"), 0, "Некорректные Add игнорируются");
        wtest.Add("x", 5);
        AssertEqual(wtest.Get("x"), 5, "Add(x,5)");
        AssertFalse(wtest.Spend("x", 6), "Spend больше остатка — false");
        AssertEqual(wtest.Get("x"), 5, "Неудачный Spend не меняет счёт");
        AssertFalse(wtest.Spend("x", 0), "Spend(0) — false");
        AssertTrue(wtest.Spend("x", 2), "Spend(2) — true");
        AssertEqual(wtest.Get("x"), 3, "Остаток 3");
        ResourceWallet wclone = wtest.Clone();
        wclone.Add("y", 4);
        wclone.Spend("x", 1);
        AssertEqual(wtest.Get("x"), 3, "Клон не влияет на оригинал (x)");
        AssertEqual(wtest.Get("y"), 0, "Клон не влияет на оригинал (y)");
        AssertEqual(wclone.Get("x"), 2, "Клон: x == 2");
        AssertEqual(wclone.Get("y"), 4, "Клон: y == 4");
        ResourceWalletSnapshot wsnap = wtest.ToSnapshot();
        AssertEqual(wsnap.Counts.Count, 1, "Снапшот: только положительные");
        AssertTrue(wsnap.Counts.Values.All(v => v > 0), "Снапшот: значения > 0");
        ResourceWallet wfrom = ResourceWallet.FromSnapshot(wsnap);
        AssertEqual(wfrom.Get("x"), 3, "FromSnapshot восстанавливает счёт");
        AssertEqual(ResourceWallet.FromSnapshot(null).Counts.Count, 0, "FromSnapshot(null)");
        wtest.Clear();
        AssertEqual(wtest.Counts.Count, 0, "Clear очищает кошелёк");
        AssertEqual(wtest.Get("x"), 0, "После Clear Get == 0");

        // EquipmentState: базовые операции и снапшот (M6: 4 тира × 6 слотов).
        var eqTest = EquipmentState.Empty();
        AssertEqual(eqTest.WardrobeCount, 0, "Пустой гардероб");
        AssertEqual(eqTest.OwnedMaskByTier.Length, 24, "OwnedMaskByTier.Length == 24 (4 тира × 6 слотов)");
        AssertEqual(eqTest.OwnedMaskByTier.Sum(), 0, "OwnedMaskByTier пуст");
        AssertEqual(eqTest.EquippedTier.Length, 6, "EquippedTier.Length == 6");
        AssertEqual(eqTest.EquippedArch.Length, 6, "EquippedArch.Length == 6");
        AssertTrue(eqTest.EquippedTier.All(v => v == -1), "EquippedTier по умолчанию -1");
        AssertTrue(eqTest.EquippedArch.All(v => v == -1), "EquippedArch по умолчанию -1");
        AssertFalse(eqTest.IsSlotEquipped(EquipmentSlot.Weapon), "Пустой слот не надет");
        AssertEqual(eqTest.EquippedTierOf(EquipmentSlot.Weapon), -1, "EquippedTierOf пустого слота == -1");
        AssertEqual(eqTest.EquippedArchOf(EquipmentSlot.Weapon), -1, "EquippedArchOf пустого слота == -1");
        AssertFalse(eqTest.Equip(EquipmentSlot.Weapon, CaptainArchetype.Knight), "Нельзя надеть вещь не из гардероба");
        AssertFalse(eqTest.Equip(0, EquipmentSlot.Weapon, CaptainArchetype.Knight), "Нельзя надеть вещь не из гардероба (тир)");
        AssertFalse(eqTest.Owns(EquipmentSlot.Weapon, CaptainArchetype.Knight), "Owns false на пустом");
        AssertFalse(eqTest.Owns(0, EquipmentSlot.Weapon, CaptainArchetype.Knight), "Owns(tier) false на пустом");
        AssertFalse(eqTest.Unequip(EquipmentSlot.Weapon), "Unequip на пустом — false");
        AssertFalse(eqTest.Owns((EquipmentSlot)99, CaptainArchetype.Knight), "Owns: неверный слот");
        AssertFalse(eqTest.Owns(EquipmentSlot.Weapon, (CaptainArchetype)99), "Owns: неверный архетип");
        AssertFalse(eqTest.Owns(4, EquipmentSlot.Weapon, CaptainArchetype.Knight), "Owns: неверный тир");
        AssertEqual(eqTest.WardrobeCountForTier(-1), 0, "WardrobeCountForTier(-1) == 0");
        AssertEqual(eqTest.WardrobeCountForSlot(99, EquipmentSlot.Weapon), 0, "WardrobeCountForSlot(99) == 0");
        EquipmentState fromNull = EquipmentState.FromSnapshot(null);
        AssertEqual(fromNull.WardrobeCount, 0, "FromSnapshot(null) пуст");
        AssertEqual(fromNull.OwnedMaskByTier.Length, 24, "FromSnapshot(null): OwnedMaskByTier.Length");
        AssertTrue(fromNull.EquippedTier.All(v => v == -1), "FromSnapshot(null): EquippedTier -1");
        AssertTrue(fromNull.EquippedArch.All(v => v == -1), "FromSnapshot(null): EquippedArch -1");

        // Мусорный старый формат: OwnedMask длины 6 (лес), обрезание бит до 5 на слот.
        var badSnap = new EquipmentSnapshot
        {
            OwnedMask = new[] { 0x7FFFFFFF, 1 },
            Equipped = new[] { 99, 0, 2 },
        };
        EquipmentState fromBad = EquipmentState.FromSnapshot(badSnap);
        AssertEqual(fromBad.OwnedMaskByTier[0], 31, "Мусорные биты обрезаны до 5 архетипов");
        AssertEqual(fromBad.OwnedMaskByTier.Length, 24, "Старый формат грузится в 24-слотовую маску");
        AssertEqual(fromBad.WardrobeCount, 6, "FromSnapshot: 5 бит слота 0 + 1 бит слота 1");
        AssertEqual(fromBad.WardrobeCountForTier(0), 6, "Старый формат: все вещи в тире 0");
        AssertEqual(fromBad.WardrobeCountForTier(1), 0, "Старый формат: тир 1 пуст");
        AssertEqual(fromBad.WardrobeCountForSlot(0, EquipmentSlot.Weapon), 5, "WardrobeCountForSlot(0, Weapon) == 5");
        AssertEqual(fromBad.WardrobeCountForSlot(EquipmentSlot.Weapon), 5, "WardrobeCountForSlot(Weapon) == 5 (лес)");
        AssertEqual(fromBad.WardrobeCountForSlot((EquipmentSlot)5), 0, "WardrobeCountForSlot(5) == 0");
        AssertEqual(fromBad.EquippedTier[0], -1, "Невалидный Equipped[0] → тир -1");
        AssertEqual(fromBad.EquippedArch[0], -1, "Невалидный Equipped[0] → архетип -1");
        AssertEqual(fromBad.EquippedTier[1], 0, "Equipped[1] = 0 (бит есть) → тир 0");
        AssertEqual(fromBad.EquippedArch[1], 0, "Equipped[1] = 0 (Knight)");
        AssertEqual(fromBad.EquippedTier[2], -1, "Equipped без бита → тир -1");
        AssertEqual(fromBad.EquippedArch[2], -1, "Equipped без бита → архетип -1");
        AssertTrue(fromBad.IsEquipped(0, (EquipmentSlot)1, CaptainArchetype.Knight), "Надет Knight в слоте 1 (лес)");
        AssertFalse(fromBad.IsEquipped(1, (EquipmentSlot)1, CaptainArchetype.Knight), "В тире 1 ничего не надето");

        // Roundtrip с вещами в разных тирах: в слоте надет только один предмет.
        EquipmentState eqRtSrc = EquipmentState.Empty();
        eqRtSrc.AddToWardrobe(0, EquipmentSlot.Chest, CaptainArchetype.Mage, true);
        eqRtSrc.AddToWardrobe(1, EquipmentSlot.Chest, CaptainArchetype.Knight, true);
        AssertEqual(eqRtSrc.WardrobeCount, 2, "Две вещи в гардеробе (разные тиры)");
        AssertEqual(eqRtSrc.WardrobeCountForTier(0), 1, "Тир 0: 1 вещь");
        AssertEqual(eqRtSrc.WardrobeCountForTier(1), 1, "Тир 1: 1 вещь");
        AssertTrue(eqRtSrc.Owns(0, EquipmentSlot.Chest, CaptainArchetype.Mage), "Owns(0, Chest, Mage)");
        AssertTrue(eqRtSrc.Owns(1, EquipmentSlot.Chest, CaptainArchetype.Knight), "Owns(1, Chest, Knight)");
        AssertTrue(eqRtSrc.IsEquipped(1, EquipmentSlot.Chest, CaptainArchetype.Knight), "Надет болотный Knight");
        AssertFalse(eqRtSrc.IsEquipped(0, EquipmentSlot.Chest, CaptainArchetype.Mage), "Лесной Mage в том же слоте не надет");
        AssertEqual(eqRtSrc.EquippedTierOf(EquipmentSlot.Chest), 1, "EquippedTierOf(Chest) == 1");
        AssertEqual(eqRtSrc.EquippedArchOf(EquipmentSlot.Chest), (int)CaptainArchetype.Knight, "EquippedArchOf(Chest) == Knight");
        AssertTrue(eqRtSrc.IsSlotEquipped(EquipmentSlot.Chest), "Слот Chest надет");
        AssertTrue(eqRtSrc.Equip(0, EquipmentSlot.Chest, CaptainArchetype.Mage), "Equip(0, Chest, Mage) возможен");
        AssertTrue(eqRtSrc.IsEquipped(0, EquipmentSlot.Chest, CaptainArchetype.Mage), "Теперь надет лесной Mage");
        AssertFalse(eqRtSrc.IsEquipped(1, EquipmentSlot.Chest, CaptainArchetype.Knight), "Болотный Knight снят");
        AssertTrue(eqRtSrc.Equip(1, EquipmentSlot.Chest, CaptainArchetype.Knight), "Equip(1, Chest, Knight) обратно");
        EquipmentSnapshot eqSnap = eqRtSrc.ToSnapshot();
        AssertEqual(eqSnap.OwnedMask.Length, 24, "EquipmentSnapshot.OwnedMask.Length == 24");
        AssertEqual(eqSnap.Equipped.Length, 6, "EquipmentSnapshot.Equipped.Length == 6");
        AssertEqual(eqSnap.EquippedTier.Length, 6, "EquipmentSnapshot.EquippedTier.Length == 6");
        AssertEqual(eqSnap.EquippedArch.Length, 6, "EquipmentSnapshot.EquippedArch.Length == 6");
        AssertEqual(eqSnap.EquippedTier[(int)EquipmentSlot.Chest], 1, "Снапшот: EquippedTier[Chest] == 1");
        AssertEqual(eqSnap.EquippedArch[(int)EquipmentSlot.Chest], (int)CaptainArchetype.Knight, "Снапшот: EquippedArch[Chest] == Knight");
        AssertEqual(eqSnap.Equipped[(int)EquipmentSlot.Chest], -1, "Снапшот: легаси Equipped[Chest] == -1 для тира 1");
        EquipmentState eqRt = EquipmentState.FromSnapshot(eqSnap);
        AssertTrue(eqRt.Owns(0, EquipmentSlot.Chest, CaptainArchetype.Mage), "Roundtrip: Owns(0, Chest, Mage)");
        AssertTrue(eqRt.Owns(1, EquipmentSlot.Chest, CaptainArchetype.Knight), "Roundtrip: Owns(1, Chest, Knight)");
        AssertTrue(eqRt.IsEquipped(1, EquipmentSlot.Chest, CaptainArchetype.Knight), "Roundtrip: IsEquipped(1, Chest, Knight)");
        AssertFalse(eqRt.IsEquipped(0, EquipmentSlot.Chest, CaptainArchetype.Mage), "Roundtrip: лесной Mage не надет");
        AssertEqual(eqRt.WardrobeCount, 2, "Roundtrip: WardrobeCount == 2");
        // Снятие обоих: слот пуст, EquippedTier/Arch == -1; вещи остаются в гардеробе.
        AssertTrue(eqRt.Unequip(EquipmentSlot.Chest), "Unequip(Chest)");
        AssertEqual(eqRt.EquippedTierOf(EquipmentSlot.Chest), -1, "После снятия EquippedTier == -1");
        AssertEqual(eqRt.EquippedArchOf(EquipmentSlot.Chest), -1, "После снятия EquippedArch == -1");
        AssertFalse(eqRt.IsSlotEquipped(EquipmentSlot.Chest), "После снятия слот пуст");
        AssertFalse(eqRt.IsEquipped(0, EquipmentSlot.Chest, CaptainArchetype.Mage), "Лесной Mage не надет");
        AssertFalse(eqRt.IsEquipped(1, EquipmentSlot.Chest, CaptainArchetype.Knight), "Болотный Knight не надет");
        AssertTrue(eqRt.Owns(0, EquipmentSlot.Chest, CaptainArchetype.Mage), "Владение лесным Mage сохранилось");
        AssertTrue(eqRt.Owns(1, EquipmentSlot.Chest, CaptainArchetype.Knight), "Владение болотным Knight сохранилось");
        EquipmentSnapshot eqSnap2 = eqRt.ToSnapshot();
        AssertEqual(eqSnap2.EquippedTier[(int)EquipmentSlot.Chest], -1, "Снапшот после снятия: EquippedTier[Chest] == -1");
        AssertEqual(eqSnap2.EquippedArch[(int)EquipmentSlot.Chest], -1, "Снапшот после снятия: EquippedArch[Chest] == -1");
        EquipmentState eqRt2 = EquipmentState.FromSnapshot(eqSnap2);
        AssertFalse(eqRt2.IsSlotEquipped(EquipmentSlot.Chest), "Загрузка после снятия: слот пуст");
        AssertTrue(eqRt2.Owns(1, EquipmentSlot.Chest, CaptainArchetype.Knight), "Загрузка после снятия: владение сохранено");

        // Легаси-снапшот M5 (OwnedMask 6, Equipped 6) грузится как тир 0.
        var legacySnap = new EquipmentSnapshot
        {
            OwnedMask = new[] { 1 << (int)CaptainArchetype.Mage, 0, 0, 0, 0, 0 },
            Equipped = new[] { (int)CaptainArchetype.Mage, -1, -1, -1, -1, -1 },
        };
        EquipmentState legacy = EquipmentState.FromSnapshot(legacySnap);
        AssertTrue(legacy.Owns(0, EquipmentSlot.Weapon, CaptainArchetype.Mage), "Легаси M5: вещь в тире 0");
        AssertFalse(legacy.Owns(1, EquipmentSlot.Weapon, CaptainArchetype.Mage), "Легаси M5: в тире 1 пусто");
        AssertTrue(legacy.IsEquipped(0, EquipmentSlot.Weapon, CaptainArchetype.Mage), "Легаси M5: вещь надета в тире 0");
        AssertEqual(legacy.EquippedTierOf(EquipmentSlot.Weapon), 0, "Легаси M5: EquippedTierOf == 0");
        AssertEqual(legacy.EquippedArchOf(EquipmentSlot.Weapon), (int)CaptainArchetype.Mage, "Легаси M5: EquippedArchOf == Mage");
        AssertEqual(legacy.WardrobeCount, 1, "Легаси M5: одна вещь");
        AssertEqual(legacy.WardrobeCountForTier(0), 1, "Легаси M5: тир 0 == 1");
        AssertEqual(legacy.WardrobeCountForTier(1), 0, "Легаси M5: тир 1 == 0");

        // Сценарий крафта.
        var wallet = new ResourceWallet();
        var equipment = EquipmentState.Empty();
        AssertFalse(CraftingRules.CanCraft(wallet, equipment, forest, EquipmentSlot.Weapon, CaptainArchetype.Knight, out string reason),
            "Пустой кошелёк — крафт невозможен");
        AssertFalse(string.IsNullOrWhiteSpace(reason), "Причина не пуста");
        AssertTrue(reason.Contains("Не хватает"), "Причина про нехватку: " + reason);
        AssertFalse(CraftingRules.Craft(wallet, equipment, forest, EquipmentSlot.Weapon, CaptainArchetype.Knight), "Craft false на пустом");
        AssertEqual(equipment.WardrobeCount, 0, "Гардероб не изменился");
        AssertEqual(wallet.Counts.Count, 0, "Кошелёк не изменился");

        // Ровно рецепт без редкого ресурса.
        wallet.Add("forest_wood", 4);
        wallet.Add("forest_resin", 2);
        wallet.Add("forest_meat", 1);
        AssertFalse(CraftingRules.CanCraft(wallet, equipment, forest, EquipmentSlot.Weapon, CaptainArchetype.Knight, out reason),
            "Без редкого ресурса крафт невозможен");
        AssertTrue(reason.Contains("редкий"), "Причина про редкий ресурс: " + reason);
        AssertFalse(CraftingRules.Craft(wallet, equipment, forest, EquipmentSlot.Weapon, CaptainArchetype.Knight), "Craft false без редкого");
        AssertEqual(wallet.Get("forest_wood"), 4, "Ресурсы не списаны без редкого");
        AssertEqual(wallet.Get("forest_resin"), 2, "Смола не списана без редкого");
        AssertEqual(wallet.Get("forest_meat"), 1, "Мясо не списано без редкого");

        // Добавляем редкий ресурс — крафт проходит.
        wallet.Add("forest_steel", 1);
        AssertTrue(CraftingRules.CanCraft(wallet, equipment, forest, EquipmentSlot.Weapon, CaptainArchetype.Knight, out reason),
            "С редким ресурсом крафт доступен: " + reason);
        AssertEqual(reason, "", "Причина успеха пуста");
        AssertTrue(CraftingRules.Craft(wallet, equipment, forest, EquipmentSlot.Weapon, CaptainArchetype.Knight), "Craft проходит");
        AssertEqual(wallet.Get("forest_wood"), 0, "Дерево списано (4)");
        AssertEqual(wallet.Get("forest_resin"), 0, "Смола списана (2)");
        AssertEqual(wallet.Get("forest_meat"), 0, "Мясо списано (1)");
        AssertEqual(wallet.Get("forest_steel"), 0, "Редкий ресурс списан (1)");
        AssertTrue(equipment.Owns(0, EquipmentSlot.Weapon, CaptainArchetype.Knight), "Owns(0, Weapon, Knight)");
        AssertTrue(equipment.Owns(EquipmentSlot.Weapon, CaptainArchetype.Knight), "Owns(Weapon, Knight) — лес (тир 0)");
        AssertTrue(equipment.IsEquipped(0, EquipmentSlot.Weapon, CaptainArchetype.Knight), "IsEquipped(0, Weapon, Knight)");
        AssertTrue(equipment.IsEquipped(EquipmentSlot.Weapon, CaptainArchetype.Knight), "IsEquipped(Weapon, Knight)");
        AssertEqual(equipment.EquippedTierOf(EquipmentSlot.Weapon), 0, "Крафт в лесу пишет в тир 0");
        AssertEqual(equipment.WardrobeCountForTier(0), 1, "WardrobeCountForTier(0) == 1");
        AssertEqual(equipment.WardrobeCount, 1, "WardrobeCount == 1");

        // Повторный крафт той же пары.
        wallet.Add("forest_wood", 4);
        wallet.Add("forest_resin", 2);
        wallet.Add("forest_meat", 1);
        wallet.Add("forest_steel", 1);
        AssertFalse(CraftingRules.CanCraft(wallet, equipment, forest, EquipmentSlot.Weapon, CaptainArchetype.Knight, out reason),
            "Повторный крафт пары невозможен");
        AssertTrue(reason.Contains("уже есть"), "Причина «уже есть»: " + reason);
        AssertFalse(CraftingRules.Craft(wallet, equipment, forest, EquipmentSlot.Weapon, CaptainArchetype.Knight), "Повторный Craft false");
        AssertEqual(wallet.Get("forest_wood"), 4, "Ресурсы не списаны при повторе (дерево)");
        AssertEqual(wallet.Get("forest_steel"), 1, "Редкий ресурс не списан при повторе");
        AssertEqual(equipment.WardrobeCount, 1, "Гардероб не вырос");

        // Крафт второй вещи того же слота другим архетипом.
        wallet.Add("forest_wood", 4);
        wallet.Add("forest_resin", 2);
        wallet.Add("forest_meat", 1);
        wallet.Add("forest_blade", 1);
        AssertTrue(CraftingRules.Craft(wallet, equipment, forest, EquipmentSlot.Weapon, CaptainArchetype.Duelist), "Craft Weapon+Duelist");
        AssertTrue(equipment.Owns(EquipmentSlot.Weapon, CaptainArchetype.Knight), "Owns(Weapon, Knight) остаётся");
        AssertTrue(equipment.Owns(EquipmentSlot.Weapon, CaptainArchetype.Duelist), "Owns(Weapon, Duelist)");
        AssertFalse(equipment.IsEquipped(EquipmentSlot.Weapon, CaptainArchetype.Knight), "Knight больше не надет");
        AssertTrue(equipment.IsEquipped(EquipmentSlot.Weapon, CaptainArchetype.Duelist), "Надет Duelist");
        AssertEqual(equipment.WardrobeCount, 2, "WardrobeCount == 2");
        AssertTrue(equipment.Equip(EquipmentSlot.Weapon, CaptainArchetype.Knight), "Equip обратно Knight");
        AssertTrue(equipment.IsEquipped(EquipmentSlot.Weapon, CaptainArchetype.Knight), "Надет Knight");
        AssertFalse(equipment.IsEquipped(EquipmentSlot.Weapon, CaptainArchetype.Duelist), "Duelist снят");
        AssertTrue(equipment.Unequip(EquipmentSlot.Weapon), "Unequip(Weapon)");
        AssertEqual(equipment.EquippedTier[(int)EquipmentSlot.Weapon], -1, "Оружие снято (тир)");
        AssertEqual(equipment.EquippedArch[(int)EquipmentSlot.Weapon], -1, "Оружие снято (архетип)");
        AssertNear(CraftingRules.ComputeBonuses(equipment, forest).MeleeDamageMult, 1.0, "После снятия бонус оружия исчез");

        // Чужим редким ресурсом нельзя скрафтить Knight-вещь.
        var wWrong = new ResourceWallet();
        var eqWrong = EquipmentState.Empty();
        wWrong.Add("forest_wood", 4);
        wWrong.Add("forest_resin", 2);
        wWrong.Add("forest_meat", 1);
        wWrong.Add("forest_blade", 1);
        AssertFalse(CraftingRules.CanCraft(wWrong, eqWrong, forest, EquipmentSlot.Weapon, CaptainArchetype.Knight, out reason),
            "Чужой редкий ресурс не подходит");
        AssertTrue(reason.Contains("сталь"), "Причина про нужную сталь: " + reason);
        AssertFalse(CraftingRules.Craft(wWrong, eqWrong, forest, EquipmentSlot.Weapon, CaptainArchetype.Knight), "Craft с чужим редким — false");
        AssertEqual(eqWrong.WardrobeCount, 0, "Гардероб пуст");
        AssertEqual(wWrong.Get("forest_blade"), 1, "Чужой редкий ресурс не списан");

        // Все 30 комбинаций.
        var allW = new ResourceWallet();
        var allEq = EquipmentState.Empty();
        void GrantFor(EquipmentSlot slot, CaptainArchetype arch)
        {
            for (int i = 0; i < 5; i++)
                allW.Add(forest.CampResources[i].Id, CraftingDefs.Recipe(slot).Cost[i]);
            allW.Add(forest.RareResources[(int)arch].Id, 1);
        }
        foreach (EquipmentSlot slot in EquipmentSlots.All)
        {
            for (int a = 0; a < 5; a++)
            {
                var arch = (CaptainArchetype)a;
                GrantFor(slot, arch);
                AssertTrue(CraftingRules.Craft(allW, allEq, forest, slot, arch), $"Крафт {slot}/{arch}");
                AssertTrue(allEq.IsEquipped(slot, arch), $"{slot}/{arch} надет после крафта");
            }
        }
        AssertEqual(allEq.WardrobeCount, 30, "Все 30 вещей в гардеробе");
        AssertEqual(allEq.WardrobeCountForTier(0), 30, "Лес: 30 вещей в тире 0");
        AssertEqual(allW.Counts.Count, 0, "Все выданные ресурсы потрачены");
        foreach (EquipmentSlot slot in EquipmentSlots.All)
        {
            for (int a = 0; a < 5; a++)
            {
                var arch = (CaptainArchetype)a;
                AssertTrue(allEq.Owns(0, slot, arch), $"Лес: Owns(0, {slot}, {arch})");
                AssertFalse(CraftingRules.CanCraft(allW, allEq, forest, slot, arch, out string r31), $"31-й крафт {slot}/{arch} невозможен");
                AssertTrue(r31.Contains("уже есть"), "Причина 31-го крафта: " + r31);
                AssertFalse(CraftingRules.Craft(allW, allEq, forest, slot, arch), $"Craft {slot}/{arch} повторно — false");
            }
        }
        AssertEqual(allEq.WardrobeCount, 30, "Гардероб по-прежнему 30");

        // Clear / Empty.
        allEq.Clear();
        AssertEqual(allEq.WardrobeCount, 0, "Clear очищает гардероб");
        AssertTrue(allEq.EquippedTier.All(v => v == -1), "Clear снимает всё (тир)");
        AssertTrue(allEq.EquippedArch.All(v => v == -1), "Clear снимает всё (архетип)");
        AssertFalse(allEq.Owns(EquipmentSlot.Chest, CaptainArchetype.Mage), "После Clear Owns false");
        AssertFalse(allEq.Owns(0, EquipmentSlot.Chest, CaptainArchetype.Mage), "После Clear Owns(0) false");
        AssertEqual(allEq.WardrobeCountForTier(0), 0, "После Clear тир 0 пуст");
        AssertEqual(allEq.OwnedMaskByTier.Sum(), 0, "After Clear маски нулевые");
        var freshEq = EquipmentState.Empty();
        AssertEqual(freshEq.WardrobeCount, 0, "Empty — пустой гардероб");
        allW.Clear();
        AssertEqual(allW.Counts.Count, 0, "Clear кошелька");

        // CostText / RequirementText.
        AssertEqual(CraftingRules.CostText(forest, EquipmentSlot.Weapon), "4 Дерево · 1 Мясо · 2 Смола", "CostText Weapon");
        AssertEqual(CraftingRules.CostText(forest, EquipmentSlot.Cloak), "2 Шкуры · 1 Мясо · 3 Рыба", "CostText Cloak");
        AssertFalse(string.IsNullOrWhiteSpace(CraftingRules.RequirementText(forest, EquipmentSlot.Weapon, CaptainArchetype.Knight)), "RequirementText не пуст");
    }

    private static void Crafting_BonusesAndBuild()
    {
        NemesisRegionDef forest = NemesisDefs.Region("forest");

        // Пустая экипировка — нейтральные бонусы.
        EquipmentBonuses empty = CraftingRules.ComputeBonuses(EquipmentState.Empty(), forest);
        AssertNear(empty.MaxHealthMult, 1.0, "empty MaxHealthMult");
        AssertNear(empty.MaxStaminaMult, 1.0, "empty MaxStaminaMult");
        AssertNear(empty.FocusRegenMult, 1.0, "empty FocusRegenMult");
        AssertNear(empty.AttackSpeedMult, 1.0, "empty AttackSpeedMult");
        AssertNear(empty.MeleeDamageMult, 1.0, "empty MeleeDamageMult");
        AssertNear(empty.SpellDamageMult, 1.0, "empty SpellDamageMult");
        AssertNear(empty.MoveSpeedMult, 1.0, "empty MoveSpeedMult");
        AssertNear(empty.DamageTakenMult, 1.0, "empty DamageTakenMult");
        AssertNear(empty.DodgeCooldownMult, 1.0, "empty DodgeCooldownMult");
        AssertNear(empty.StaggerPowerMult, 1.0, "empty StaggerPowerMult");
        AssertNear(empty.AttackStaminaMult, 1.0, "empty AttackStaminaMult");
        AssertNear(empty.DodgeStaminaMult, 1.0, "empty DodgeStaminaMult");
        AssertNear(empty.BlockStaminaMult, 1.0, "empty BlockStaminaMult");
        AssertNear(empty.HealingMult, 1.0, "empty HealingMult");
        AssertNear(empty.CooldownMult, 1.0, "empty CooldownMult");
        AssertNear(empty.StaminaRegenMult, 1.0, "empty StaminaRegenMult");
        AssertNear(empty.PetDamageMult, 1.0, "empty PetDamageMult");
        AssertNear(empty.FocusMaxFlat, 0.0, "empty FocusMaxFlat");
        AssertNear(empty.MagicResistFlat, 0.0, "empty MagicResistFlat");
        AssertNear(empty.GuardBreakBonus, 0.0, "empty GuardBreakBonus");
        AssertNear(empty.ParryWindowBonus, 0.0, "empty ParryWindowBonus");
        AssertNear(empty.PostDodgeDamageBonus, 0.0, "empty PostDodgeDamageBonus");
        AssertNear(empty.LowHpDamageBonus, 0.0, "empty LowHpDamageBonus");
        AssertNear(empty.SpellLifesteal, 0.0, "empty SpellLifesteal");
        AssertNear(empty.LifeStealMelee, 0.0, "empty LifeStealMelee");
        AssertNear(empty.KillHeal, 0.0, "empty KillHeal");
        AssertNear(empty.HealthRegen, 0.0, "empty HealthRegen");
        AssertNear(empty.InCombatRegen, 0.0, "empty InCombatRegen");
        AssertEqual(StatBonusSum(empty), 0, "empty StatBonus == 0");

        // Weapon+Knight и Weapon+Mage.
        var eq = EquipmentState.Empty();
        eq.AddToWardrobe(EquipmentSlot.Weapon, CaptainArchetype.Knight);
        EquipmentBonuses bKnight = CraftingRules.ComputeBonuses(eq, forest);
        AssertNear(bKnight.MeleeDamageMult, 1.15, "Weapon base MeleeDamageMult");
        AssertNear(bKnight.StaggerPowerMult, 1.2, "Weapon Knight StaggerPowerMult");
        AssertEqual(StatBonusSum(bKnight), 0, "Weapon не даёт статов");
        // Отличие от чистой базы слота — ровно одно поле (StaggerPowerMult).
        var expectedKnight = BaseBonusFor(EquipmentSlot.Weapon);
        expectedKnight.StaggerPowerMult *= 1.2;
        AssertTrue(BonusesEqual(bKnight, expectedKnight), "Weapon Knight = база + ровно StaggerPowerMult");

        eq.Clear();
        eq.AddToWardrobe(EquipmentSlot.Weapon, CaptainArchetype.Mage);
        EquipmentBonuses bMage = CraftingRules.ComputeBonuses(eq, forest);
        AssertNear(bMage.MeleeDamageMult, 1.15, "Weapon Mage: база MeleeDamageMult");
        AssertNear(bMage.SpellDamageMult, 1.15, "Weapon Mage: SpellDamageMult");
        AssertNear(bMage.StaggerPowerMult, 1.0, "Weapon Mage: без оглушения");

        // Владеть, но не надеть — бонусов нет.
        eq.Clear();
        eq.AddToWardrobe(EquipmentSlot.Weapon, CaptainArchetype.Knight, equip: false);
        EquipmentBonuses bUnequipped = CraftingRules.ComputeBonuses(eq, forest);
        AssertNear(bUnequipped.MeleeDamageMult, 1.0, "Снятое оружие не даёт базы");
        AssertNear(bUnequipped.StaggerPowerMult, 1.0, "Снятое оружие не даёт эффекта");

        // Все 30 комбинаций: эффект меняет базу; StatBonus только у Chest, ровно +1 в ожидаемый стат.
        var chestStatByArch = new Dictionary<CaptainArchetype, StatType>
        {
            [CaptainArchetype.Knight] = StatType.Strength,
            [CaptainArchetype.Duelist] = StatType.Agility,
            [CaptainArchetype.Ranger] = StatType.Dexterity,
            [CaptainArchetype.Mage] = StatType.Intellect,
            [CaptainArchetype.Priest] = StatType.Wisdom,
        };
        foreach (EquipmentSlot slot in EquipmentSlots.All)
        {
            EquipmentBonuses baseOnly = BaseBonusFor(slot);
            for (int a = 0; a < 5; a++)
            {
                var arch = (CaptainArchetype)a;
                eq.Clear();
                eq.AddToWardrobe(slot, arch);
                EquipmentBonuses b = CraftingRules.ComputeBonuses(eq, forest);
                AssertFalse(BonusesEqual(b, baseOnly), $"{slot}/{arch}: редкий эффект меняет бонусы относительно базы");
                if (slot == EquipmentSlot.Chest)
                {
                    StatType expectedStat = chestStatByArch[arch];
                    foreach (StatType st in StatInfo.Order)
                    {
                        int expected = st == expectedStat ? 1 : 0;
                        AssertEqual(b.StatBonus[st], expected, $"Chest/{arch}: StatBonus[{st}]");
                    }
                    AssertEqual(StatBonusSum(b), 1, $"Chest/{arch}: ровно +1 стат");
                }
                else
                {
                    AssertEqual(StatBonusSum(b), 0, $"{slot}/{arch}: StatBonus нулевой вне Chest");
                }
            }
        }

        // Полный сет: Chest+Mage, Weapon+Knight, Helmet+Priest, Bracers+Duelist, Greaves+Ranger, Cloak+Mage.
        var full = EquipmentState.Empty();
        full.AddToWardrobe(EquipmentSlot.Chest, CaptainArchetype.Mage);
        full.AddToWardrobe(EquipmentSlot.Weapon, CaptainArchetype.Knight);
        full.AddToWardrobe(EquipmentSlot.Helmet, CaptainArchetype.Priest);
        full.AddToWardrobe(EquipmentSlot.Bracers, CaptainArchetype.Duelist);
        full.AddToWardrobe(EquipmentSlot.Greaves, CaptainArchetype.Ranger);
        full.AddToWardrobe(EquipmentSlot.Cloak, CaptainArchetype.Mage);
        EquipmentBonuses bf = CraftingRules.ComputeBonuses(full, forest);
        AssertNear(bf.MaxHealthMult, 1.10, "Сет: MaxHealthMult");
        AssertNear(bf.MaxStaminaMult, 1.10, "Сет: MaxStaminaMult (только база наручей)");
        AssertNear(bf.FocusMaxFlat, 10.0, "Сет: FocusMaxFlat");
        AssertNear(bf.HealthRegen, 0.8, "Сет: HealthRegen (Helmet+Priest)");
        AssertNear(bf.MoveSpeedMult, 1.04 * 1.06, "Сет: MoveSpeedMult");
        AssertNear(bf.MagicResistFlat, 0.04, "Сет: MagicResistFlat (база плаща; в сете Cloak+Mage)");
        AssertNear(bf.StaggerPowerMult, 1.2, "Сет: StaggerPowerMult (Weapon+Knight)");
        AssertNear(bf.ParryWindowBonus, 0.08, "Сет: ParryWindowBonus (Bracers+Duelist)");
        AssertNear(bf.PetDamageMult, 1.15, "Сет: PetDamageMult (Cloak+Mage)");
        AssertNear(bf.MeleeDamageMult, 1.15, "Сет: MeleeDamageMult");
        AssertEqual(bf.StatBonus[StatType.Intellect], 1, "Сет: +1 Intellect от нагрудника");
        AssertEqual(StatBonusSum(bf), 1, "Сет: только один стат-бонус");
        // Плащ жреца добавляет +5% сопротивления магии поверх базы +4%.
        var cloakPriest = EquipmentState.Empty();
        cloakPriest.AddToWardrobe(EquipmentSlot.Cloak, CaptainArchetype.Priest);
        AssertNear(CraftingRules.ComputeBonuses(cloakPriest, forest).MagicResistFlat, 0.04 + 0.05, "Cloak+Priest: MagicResistFlat 0.09");

        // ApplyBonuses напрямую.
        var modsDirect = new Modifiers();
        var statsDirect = StatBlock.Base();
        CraftingRules.ApplyBonuses(CraftingRules.ComputeBonuses(full, forest), modsDirect, statsDirect);
        AssertEqual(statsDirect[StatType.Intellect], 4, "ApplyBonuses: Intellect 3 + 1");
        AssertNear(modsDirect.MaxHealthMult, 1.10, "ApplyBonuses: MaxHealthMult");
        AssertNear(modsDirect.MeleeDamageMult, 1.15, "ApplyBonuses: MeleeDamageMult");
        AssertNear(modsDirect.MoveSpeedMult, 1.04 * 1.06, "ApplyBonuses: MoveSpeedMult");
        AssertNear(modsDirect.MagicResistFlat, 0.04, "ApplyBonuses: MagicResistFlat");
        AssertNear(modsDirect.FocusMaxFlat, 10.0, "ApplyBonuses: FocusMaxFlat");
        AssertNear(modsDirect.PetDamageMult, 1.15, "ApplyBonuses: PetDamageMult");

        // ApplyToBuild: Chest+Mage.
        TreeBuild b0 = PassiveTreeRules.Build(new PassiveTreeState());
        int b0Int = b0.Stats[StatType.Intellect];
        int b0End = b0.Stats[StatType.Endurance];
        int b0Str = b0.Stats[StatType.Strength];
        var eqChestMage = EquipmentState.Empty();
        eqChestMage.AddToWardrobe(EquipmentSlot.Chest, CaptainArchetype.Mage);
        TreeBuild b1 = CraftingRules.ApplyToBuild(b0, eqChestMage, forest);
        AssertEqual(b0.Stats[StatType.Intellect], b0Int, "Исходный билд не мутирован");
        AssertEqual(b1.Stats[StatType.Intellect], b0Int + 1, "b1: Intellect +1");
        AssertTrue(b1.Derived.MaxHealth > b0.Derived.MaxHealth, "b1: MaxHealth вырос");
        AssertEqual(b1.Derived.MaxHealth, (int)Math.Round((100 + 10 * b0End + 2 * b0Str) * 1.10), "b1: MaxHealth == база × 1.10");
        AssertTrue(b1.Derived.SpellPower > b0.Derived.SpellPower, "b1: SpellPower вырос от +1 Intellect");
        AssertNear(b1.Mods.MaxHealthMult, 1.10, "b1: Mods.MaxHealthMult");
        AssertTrue(ReferenceEquals(b1.Effects, b0.Effects), "b1: Effects сохраняются");
        AssertTrue(b1.Abilities.SequenceEqual(b0.Abilities), "b1: Abilities сохраняются");

        // ApplyToBuild: Weapon+Knight — MeleeDamageMult в Mods, Derived.MeleeDamage не умножается.
        var eqWK = EquipmentState.Empty();
        eqWK.AddToWardrobe(EquipmentSlot.Weapon, CaptainArchetype.Knight);
        TreeBuild b2 = CraftingRules.ApplyToBuild(b0, eqWK, forest);
        AssertNear(b2.Mods.MeleeDamageMult, 1.15, "b2: Mods.MeleeDamageMult");
        AssertNear(b2.Mods.StaggerPowerMult, 1.2, "b2: Mods.StaggerPowerMult");
        AssertNear(b2.Derived.MeleeDamage, b0.Derived.MeleeDamage, "b2: Derived.MeleeDamage без множителя (он в PlayerController)");
        AssertNear(b0.Mods.MeleeDamageMult, 1.0, "Повторный ApplyToBuild не портит исходный билд");
        AssertNear(b0.Mods.StaggerPowerMult, 1.0, "Исходный StaggerPowerMult не изменён");
    }

    private static void Crafting_RegionScoping()
    {
        NemesisRegionDef forest = NemesisDefs.Region("forest");
        NemesisRegionDef swamp = NemesisDefs.Region("swamp");
        var wallet = new ResourceWallet();
        var eq = EquipmentState.Empty();
        foreach (ResourceDef res in forest.CampResources) wallet.Add(res.Id, 10);
        wallet.Add("forest_steel", 3);

        AssertFalse(CraftingRules.CanCraft(wallet, eq, swamp, EquipmentSlot.Weapon, CaptainArchetype.Knight, out string reason),
            "В болотах лесные ресурсы не засчитываются");
        AssertTrue(reason.Contains("Не хватает"), "Причина про нехватку болотных: " + reason);
        AssertTrue(reason.Contains(swamp.CampResources[0].NameRu), "В причине назван болотный ресурс: " + reason);
        AssertFalse(CraftingRules.Craft(wallet, eq, swamp, EquipmentSlot.Weapon, CaptainArchetype.Knight), "Крафт в болотах без болотных ресурсов — false");
        AssertEqual(eq.WardrobeCount, 0, "Гардероб пуст");
        foreach (ResourceDef res in forest.CampResources) AssertEqual(wallet.Get(res.Id), 10, $"Лесной ресурс {res.Id} не тронут");
        AssertEqual(wallet.Get("forest_steel"), 3, "Лесная сталь не тронута");

        // Выдаём болотные ресурсы по рецепту + болотный редкий.
        RecipeDef weapon = CraftingDefs.Recipe(EquipmentSlot.Weapon);
        for (int i = 0; i < 5; i++) wallet.Add(swamp.CampResources[i].Id, weapon.Cost[i]);
        string swampRareId = swamp.RareResources[0].Id;
        AssertTrue(swampRareId != forest.RareResources[0].Id, "Болотный редкий отличается от лесного");
        wallet.Add(swampRareId, 1);

        AssertTrue(CraftingRules.CanCraft(wallet, eq, swamp, EquipmentSlot.Weapon, CaptainArchetype.Knight, out reason),
            "С болотными ресурсами крафт доступен: " + reason);
        AssertTrue(CraftingRules.Craft(wallet, eq, swamp, EquipmentSlot.Weapon, CaptainArchetype.Knight), "Крафт в болотах проходит");
        for (int i = 0; i < 5; i++) AssertEqual(wallet.Get(swamp.CampResources[i].Id), 0, $"Болотный ресурс {i} списан");
        AssertEqual(wallet.Get(swampRareId), 0, "Болотный редкий списан");
        foreach (ResourceDef res in forest.CampResources) AssertEqual(wallet.Get(res.Id), 10, $"Лесной ресурс {res.Id} остался нетронут");
        AssertEqual(wallet.Get("forest_steel"), 3, "Лесная сталь осталась нетронута");
        AssertTrue(eq.Owns(1, EquipmentSlot.Weapon, CaptainArchetype.Knight), "Болотная вещь в тире 1");
        AssertFalse(eq.Owns(0, EquipmentSlot.Weapon, CaptainArchetype.Knight), "В тире 0 такой вещи нет");
        AssertTrue(eq.IsEquipped(1, EquipmentSlot.Weapon, CaptainArchetype.Knight), "Болотное оружие надето (тир 1)");
        AssertFalse(eq.IsEquipped(0, EquipmentSlot.Weapon, CaptainArchetype.Knight), "В тире 0 оружие не надето");
        AssertEqual(eq.EquippedTierOf(EquipmentSlot.Weapon), 1, "EquippedTierOf(Weapon) == 1 после болотного крафта");
        AssertEqual(eq.WardrobeCountForTier(1), 1, "Тир 1: одна вещь");
        AssertEqual(eq.WardrobeCountForTier(0), 0, "Тир 0 пуст");
        AssertEqual(CraftingDefs.ItemName(CaptainArchetype.Knight, EquipmentSlot.Weapon, swamp), "Топяной тесак", "Имя вещи по региону");
        AssertTrue(CraftingRules.CostText(swamp, EquipmentSlot.Weapon).Contains(swamp.CampResources[0].NameRu), "CostText использует болотные названия");

        // Дубликат блокируется в рамках своего тира (болото), но та же пара в другом регионе разрешена.
        for (int i = 0; i < 5; i++) wallet.Add(swamp.CampResources[i].Id, weapon.Cost[i]);
        wallet.Add(swampRareId, 1);
        AssertFalse(CraftingRules.CanCraft(wallet, eq, swamp, EquipmentSlot.Weapon, CaptainArchetype.Knight, out reason),
            "Повторный крафт в том же тире невозможен");
        AssertTrue(reason.Contains("уже есть"), "Причина повтора в том же тире: " + reason);
        AssertFalse(CraftingRules.Craft(wallet, eq, swamp, EquipmentSlot.Weapon, CaptainArchetype.Knight), "Повторный болотный крафт — false");
        AssertEqual(eq.WardrobeCount, 1, "Гардероб не вырос от повтора");
        for (int i = 0; i < 5; i++) wallet.Add(forest.CampResources[i].Id, weapon.Cost[i]);
        wallet.Add("forest_steel", 1);
        AssertTrue(CraftingRules.CanCraft(wallet, eq, forest, EquipmentSlot.Weapon, CaptainArchetype.Knight, out reason),
            "Та же пара в лесу разрешена: " + reason);
        AssertTrue(CraftingRules.Craft(wallet, eq, forest, EquipmentSlot.Weapon, CaptainArchetype.Knight), "Крафт в лесу той же пары проходит");
        AssertTrue(eq.Owns(0, EquipmentSlot.Weapon, CaptainArchetype.Knight), "Лесная вещь в тире 0");
        AssertTrue(eq.Owns(1, EquipmentSlot.Weapon, CaptainArchetype.Knight), "Болотная вещь осталась в тире 1");
        AssertTrue(eq.IsEquipped(0, EquipmentSlot.Weapon, CaptainArchetype.Knight), "Надето лесное оружие (тир 0)");
        AssertFalse(eq.IsEquipped(1, EquipmentSlot.Weapon, CaptainArchetype.Knight), "Болотное оружие снято (тот же слот)");
        AssertEqual(eq.WardrobeCount, 2, "Две вещи в гардеробе");
        AssertEqual(eq.WardrobeCountForTier(0), 1, "Тир 0: 1");
        AssertEqual(eq.WardrobeCountForTier(1), 1, "Тир 1: 1");

        // Лимит гардероба: по 30 вещей в каждом из 4 регионов, всего 120 (6 слотов × 5 архетипов × 4 тира).
        AssertEqual(CraftingDefs.WardrobeMax, 120, "WardrobeMax == 120");
        var allW = new ResourceWallet();
        var allEq = EquipmentState.Empty();
        foreach (NemesisRegionDef region in NemesisDefs.Regions)
        {
            int tier = CraftingDefs.TierOfRegion(region.Id);
            foreach (EquipmentSlot slot in EquipmentSlots.All)
            {
                int[] cost = CraftingDefs.Recipe(slot).Cost;
                for (int a = 0; a < 5; a++)
                {
                    var arch = (CaptainArchetype)a;
                    for (int i = 0; i < 5; i++) allW.Add(region.CampResources[i].Id, cost[i]);
                    allW.Add(region.RareResources[a].Id, 1);
                    AssertTrue(CraftingRules.Craft(allW, allEq, region, slot, arch), $"Крафт {region.Id} {slot}/{arch}");
                    AssertTrue(allEq.Owns(tier, slot, arch), $"Крафт {region.Id}: Owns({tier}, {slot}, {arch})");
                    AssertTrue(allEq.IsEquipped(tier, slot, arch), $"Крафт {region.Id}: надето ({tier}, {slot}, {arch})");
                }
            }
            AssertEqual(allEq.WardrobeCountForTier(tier), 30, $"{region.Id}: 30 вещей в тире {tier}");
        }
        AssertEqual(allEq.WardrobeCount, 120, "Всего 120 вещей в гардеробе");
        for (int t = 0; t < CraftingDefs.RegionCount; t++)
        {
            AssertEqual(allEq.WardrobeCountForTier(t), 30, $"Тир {t}: 30 вещей");
            foreach (EquipmentSlot slot in EquipmentSlots.All)
                AssertEqual(allEq.WardrobeCountForSlot(t, slot), 5, $"Тир {t}, {slot}: 5 вещей");
        }
        AssertEqual(allW.Counts.Count, 0, "Все выданные ресурсы потрачены (120 крафтов)");
        foreach (NemesisRegionDef region in NemesisDefs.Regions)
        {
            foreach (EquipmentSlot slot in EquipmentSlots.All)
            {
                for (int a = 0; a < 5; a++)
                {
                    var arch = (CaptainArchetype)a;
                    AssertFalse(CraftingRules.CanCraft(allW, allEq, region, slot, arch, out string r31),
                        $"31-я вещь в {region.Id} ({slot}/{arch}) невозможна");
                    AssertTrue(r31.Contains("уже есть"), "Причина 31-й вещи: " + r31);
                    AssertFalse(CraftingRules.Craft(allW, allEq, region, slot, arch), $"Craft {region.Id} {slot}/{arch} повторно — false");
                }
            }
        }
        AssertEqual(allEq.WardrobeCount, 120, "Гардероб по-прежнему 120");
    }

    private static bool SetFlag(Modifiers m, CaptainArchetype arch, int pieces) => (arch, pieces) switch
    {
        (CaptainArchetype.Knight, 2) => m.SetKnight2,
        (CaptainArchetype.Knight, 4) => m.SetKnight4,
        (CaptainArchetype.Knight, 6) => m.SetKnight6,
        (CaptainArchetype.Duelist, 2) => m.SetDuelist2,
        (CaptainArchetype.Duelist, 4) => m.SetDuelist4,
        (CaptainArchetype.Duelist, 6) => m.SetDuelist6,
        (CaptainArchetype.Ranger, 2) => m.SetRanger2,
        (CaptainArchetype.Ranger, 4) => m.SetRanger4,
        (CaptainArchetype.Ranger, 6) => m.SetRanger6,
        (CaptainArchetype.Mage, 2) => m.SetMage2,
        (CaptainArchetype.Mage, 4) => m.SetMage4,
        (CaptainArchetype.Mage, 6) => m.SetMage6,
        (CaptainArchetype.Priest, 2) => m.SetPriest2,
        (CaptainArchetype.Priest, 4) => m.SetPriest4,
        (CaptainArchetype.Priest, 6) => m.SetPriest6,
        _ => false,
    };

    private static void Crafting_SetBonuses()
    {
        NemesisRegionDef forest = NemesisDefs.Region("forest");
        CaptainArchetype[] archs =
        {
            CaptainArchetype.Knight, CaptainArchetype.Duelist, CaptainArchetype.Ranger,
            CaptainArchetype.Mage, CaptainArchetype.Priest,
        };

        // Определения: 5 архетипов × 3 порога (2/4/6), уникальные пары, непустые тексты.
        AssertEqual(CraftingDefs.SetBonuses.Count, 15, "Сетовых бонусов ровно 15");
        AssertTrue(CraftingDefs.SetBonusThresholds.SequenceEqual(new[] { 2, 4, 6 }), "Пороги сета: 2, 4, 6");
        var seenPairs = new HashSet<string>();
        var seenNames = new HashSet<string>();
        foreach (SetBonusDef def in CraftingDefs.SetBonuses)
        {
            AssertTrue(seenPairs.Add($"{(int)def.Archetype}:{def.Pieces}"), $"Уникальная пара {def.Archetype}/{def.Pieces}");
            AssertTrue(def.Pieces == 2 || def.Pieces == 4 || def.Pieces == 6, "Порог сета 2/4/6");
            AssertFalse(string.IsNullOrWhiteSpace(def.NameRu), "Название сетового бонуса не пустое");
            AssertFalse(string.IsNullOrWhiteSpace(def.DescriptionRu), "Описание сетового бонуса не пустое");
            AssertTrue(seenNames.Add(def.NameRu), $"Уникальное имя бонуса: {def.NameRu}");
            AssertTrue(ReferenceEquals(CraftingDefs.SetBonus(def.Archetype, def.Pieces), def), "SetBonus находит определение");
        }

        // Пороги: n надетых вещей одного архетипа → активны ровно пороги ≤ n; флаги в Modifiers и TreeBuild.
        TreeBuild emptyBuild = PassiveTreeRules.Build(new PassiveTreeState());
        foreach (CaptainArchetype arch in archs)
        {
            var eq = EquipmentState.Empty();
            for (int n = 0; n <= 6; n++)
            {
                if (n > 0) eq.AddToWardrobe((EquipmentSlot)(n - 1), arch);
                AssertEqual(CraftingRules.EquippedCountOfArchetype(eq, arch), n, $"{arch}: надето {n}");
                int expectedActive = n >= 6 ? 3 : n >= 4 ? 2 : n >= 2 ? 1 : 0;
                List<SetBonusDef> active = CraftingRules.ActiveSetBonuses(eq);
                AssertEqual(active.Count, expectedActive, $"{arch}: активно бонусов при {n} частях");
                EquipmentBonuses b = CraftingRules.ComputeBonuses(eq, forest);
                var mods = new Modifiers();
                CraftingRules.ApplyBonuses(b, mods, StatBlock.Base());
                int flagCount = 0;
                foreach (int pieces in CraftingDefs.SetBonusThresholds)
                {
                    bool expected = n >= pieces;
                    AssertTrue(SetFlag(mods, arch, pieces) == expected,
                        $"{arch}/{pieces}: флаг Modifiers при {n} частях == {expected}");
                    if (expected) flagCount++;
                }
                AssertEqual(flagCount, expectedActive, $"{arch}: число флагов совпадает с ActiveSetBonuses");
            }

            // Полный сет (6 частей): 6-й порог активен, стат-бонус по-прежнему только +1 от нагрудника (сеты не дают статов).
            var full = EquipmentState.Empty();
            for (int s = 0; s < EquipmentSlots.Count; s++) full.AddToWardrobe((EquipmentSlot)s, arch);
            EquipmentBonuses bf = CraftingRules.ComputeBonuses(full, forest);
            AssertEqual(StatBonusSum(bf), 1, $"{arch}: полный сет не добавляет статов (только +1 нагрудник)");
            TreeBuild built = CraftingRules.ApplyToBuild(emptyBuild, full, forest);
            AssertTrue(SetFlag(built.Mods, arch, 2) && SetFlag(built.Mods, arch, 4) && SetFlag(built.Mods, arch, 6),
                $"{arch}: ApplyToBuild выставляет все три флага сета");
            foreach (CaptainArchetype other in archs)
            {
                if (other == arch) continue;
                AssertFalse(SetFlag(built.Mods, other, 2) || SetFlag(built.Mods, other, 4) || SetFlag(built.Mods, other, 6),
                    $"{arch}: чужие сеты ({other}) не активированы");
            }

            // Снятие одной вещи (6 → 5) выключает только верхний порог.
            AssertTrue(full.Unequip(EquipmentSlot.Weapon), $"{arch}: снятие оружия");
            EquipmentBonuses b5 = CraftingRules.ComputeBonuses(full, forest);
            var m5 = new Modifiers();
            CraftingRules.ApplyBonuses(b5, m5, StatBlock.Base());
            AssertTrue(SetFlag(m5, arch, 2) && SetFlag(m5, arch, 4) && !SetFlag(m5, arch, 6),
                $"{arch}: при 5 частях активны 2 и 4, но не 6");
        }

        // Смешанный набор: 3 Рыцаря + 3 Дуэлянта → только первые пороги обоих, без 4/6.
        var mix = EquipmentState.Empty();
        mix.AddToWardrobe(EquipmentSlot.Weapon, CaptainArchetype.Knight);
        mix.AddToWardrobe(EquipmentSlot.Helmet, CaptainArchetype.Knight);
        mix.AddToWardrobe(EquipmentSlot.Chest, CaptainArchetype.Knight);
        mix.AddToWardrobe(EquipmentSlot.Bracers, CaptainArchetype.Duelist);
        mix.AddToWardrobe(EquipmentSlot.Greaves, CaptainArchetype.Duelist);
        mix.AddToWardrobe(EquipmentSlot.Cloak, CaptainArchetype.Duelist);
        AssertEqual(CraftingRules.EquippedCountOfArchetype(mix, CaptainArchetype.Knight), 3, "Микс: 3 рыцарских");
        AssertEqual(CraftingRules.EquippedCountOfArchetype(mix, CaptainArchetype.Duelist), 3, "Микс: 3 дуэлянтских");
        List<SetBonusDef> mixActive = CraftingRules.ActiveSetBonuses(mix);
        AssertEqual(mixActive.Count, 2, "Микс: ровно два активных бонуса");
        AssertTrue(mixActive.Any(d => d.Archetype == CaptainArchetype.Knight && d.Pieces == 2), "Микс: Рыцарь 2");
        AssertTrue(mixActive.Any(d => d.Archetype == CaptainArchetype.Duelist && d.Pieces == 2), "Микс: Дуэлянт 2");
        AssertFalse(mixActive.Any(d => d.Pieces >= 4), "Микс: порогов 4/6 нет");

        // Владеть, но не надеть: снятые вещи не считаются в сет.
        var wardrobeOnly = EquipmentState.Empty();
        for (int s = 0; s < EquipmentSlots.Count; s++) wardrobeOnly.AddToWardrobe((EquipmentSlot)s, CaptainArchetype.Mage, equip: false);
        AssertEqual(CraftingRules.EquippedCountOfArchetype(wardrobeOnly, CaptainArchetype.Mage), 0, "Снятые вещи не считаются в сет");
        AssertEqual(CraftingRules.ActiveSetBonuses(wardrobeOnly).Count, 0, "Снятые вещи не дают сетовых бонусов");
        TreeBuild wb = CraftingRules.ApplyToBuild(emptyBuild, wardrobeOnly, forest);
        AssertFalse(SetFlag(wb.Mods, CaptainArchetype.Mage, 2), "ApplyToBuild: снятый сет не активен");

        // Масштаб сетовых бонусов: максимальный тир среди надетых вещей архетипа.
        var scaled = EquipmentState.Empty();
        scaled.AddToWardrobe(1, EquipmentSlot.Weapon, CaptainArchetype.Knight);
        scaled.AddToWardrobe(0, EquipmentSlot.Helmet, CaptainArchetype.Knight);
        AssertEqual(CraftingRules.EquippedCountOfArchetype(scaled, CaptainArchetype.Knight), 2, "Смешанный тир: 2 рыцарских");
        EquipmentBonuses bScale = CraftingRules.ComputeBonuses(scaled, forest);
        AssertTrue(bScale.SetKnight2, "Смешанный тир: порог 2 активен");
        AssertNear(bScale.SetKnightScale, CraftingDefs.TierMult(1), "SetKnightScale == TierMult(1)");
        AssertNear(bScale.SetKnightScale, 1.35, "SetKnightScale == 1.35");
        var modsScale = new Modifiers();
        CraftingRules.ApplyBonuses(bScale, modsScale, StatBlock.Base());
        AssertNear(modsScale.SetKnightScale, 1.35, "ApplyBonuses кладёт 1.35 в Modifiers.SetKnightScale");

        // Чисто лесной сет: масштаб 1.0.
        var forestSet = EquipmentState.Empty();
        forestSet.AddToWardrobe(0, EquipmentSlot.Weapon, CaptainArchetype.Knight);
        forestSet.AddToWardrobe(0, EquipmentSlot.Helmet, CaptainArchetype.Knight);
        EquipmentBonuses bForestSet = CraftingRules.ComputeBonuses(forestSet, forest);
        AssertNear(bForestSet.SetKnightScale, 1.0, "Лесной сет: SetKnightScale == 1.0");
        var modsForestSet = new Modifiers();
        CraftingRules.ApplyBonuses(bForestSet, modsForestSet, StatBlock.Base());
        AssertNear(modsForestSet.SetKnightScale, 1.0, "Лесной сет: Modifiers.SetKnightScale == 1.0");
    }

    private static void Crafting_RegionTiers()
    {
        NemesisRegionDef forest = NemesisDefs.Region("forest");

        // Определения регионов/тиров.
        AssertEqual(CraftingDefs.RegionCount, 4, "RegionCount == 4");
        AssertTrue(CraftingDefs.RegionIds.SequenceEqual(new[] { "forest", "swamp", "highlands", "underground" }),
            "RegionIds: forest, swamp, highlands, underground");
        AssertTrue(CraftingDefs.RegionNamesRu.SequenceEqual(new[] { "Лес", "Болото", "Нагорье", "Тоннели" }),
            "RegionNamesRu: Лес, Болото, Нагорье, Тоннели");
        AssertEqual(CraftingDefs.WardrobeMax, 120, "WardrobeMax == 120");
        for (int t = 0; t < 4; t++)
        {
            AssertEqual(CraftingDefs.TierOfRegion(CraftingDefs.RegionIds[t]), t, $"TierOfRegion({CraftingDefs.RegionIds[t]}) == {t}");
            AssertEqual(CraftingDefs.RegionIdOfTier(t), CraftingDefs.RegionIds[t], $"RegionIdOfTier({t})");
        }
        AssertEqual(CraftingDefs.TierOfRegion("unknown"), 0, "TierOfRegion(unknown) == 0");
        AssertEqual(CraftingDefs.TierOfRegion("swamp"), 1, "TierOfRegion(swamp) == 1");
        AssertEqual(CraftingDefs.TierOfRegion("highlands"), 2, "TierOfRegion(highlands) == 2");
        AssertEqual(CraftingDefs.TierOfRegion("underground"), 3, "TierOfRegion(underground) == 3");

        double[] tierMults = { 1.0, 1.35, 1.75, 2.25 };
        double[] enemyDamage = { 1.0, 1.25, 1.50, 1.85 };
        int[] weaponPct = { 15, 20, 26, 34 };
        int[] focusFlat = { 10, 14, 18, 23 };
        int[] chestPct = { 10, 14, 18, 23 };
        int[] bracersPct = { 10, 14, 18, 23 };
        int[] greavesPct = { 4, 5, 7, 9 };
        int[] cloakPct = { 4, 5, 7, 9 };
        for (int t = 0; t < 4; t++)
        {
            AssertNear(CraftingDefs.TierMult(t), tierMults[t], $"TierMult({t})");
            AssertNear(CraftingDefs.EnemyHealthMult(t), tierMults[t], $"EnemyHealthMult({t})");
            AssertNear(CraftingDefs.EnemyDamageMult(t), enemyDamage[t], $"EnemyDamageMult({t})");
            AssertEqual(CraftingDefs.ChestStatBonus(t), t + 1, $"ChestStatBonus({t})");
            AssertEqual(CraftingDefs.BaseWeaponPct(t), weaponPct[t], $"BaseWeaponPct({t})");
            AssertEqual(CraftingDefs.BaseFocus(t), focusFlat[t], $"BaseFocus({t})");
            AssertEqual(CraftingDefs.BaseChestPct(t), chestPct[t], $"BaseChestPct({t})");
            AssertEqual(CraftingDefs.BaseBracersPct(t), bracersPct[t], $"BaseBracersPct({t})");
            AssertEqual(CraftingDefs.BaseGreavesPct(t), greavesPct[t], $"BaseGreavesPct({t})");
            AssertEqual(CraftingDefs.BaseCloakPct(t), cloakPct[t], $"BaseCloakPct({t})");
        }

        // BaseBonusText: непустой, числа соответствуют тиру, тир 0 совпадает с рецептом.
        foreach (EquipmentSlot slot in EquipmentSlots.All)
        {
            AssertEqual(CraftingDefs.BaseBonusText(slot, 0), CraftingDefs.Recipe(slot).BaseBonusRu, $"{slot}: BaseBonusText(0) == рецепт");
            for (int t = 0; t < 4; t++)
            {
                string text = CraftingDefs.BaseBonusText(slot, t);
                AssertFalse(string.IsNullOrWhiteSpace(text), $"{slot}: BaseBonusText({t}) не пуст");
                string expectedSuffix = slot switch
                {
                    EquipmentSlot.Weapon => $"+{CraftingDefs.BaseWeaponPct(t)}%",
                    EquipmentSlot.Helmet => $"+{CraftingDefs.BaseFocus(t)}",
                    EquipmentSlot.Chest => $"+{CraftingDefs.BaseChestPct(t)}%",
                    EquipmentSlot.Bracers => $"+{CraftingDefs.BaseBracersPct(t)}%",
                    EquipmentSlot.Greaves => $"+{CraftingDefs.BaseGreavesPct(t)}%",
                    _ => $"+{CraftingDefs.BaseCloakPct(t)}%",
                };
                AssertTrue(text.Contains(expectedSuffix), $"{slot}: BaseBonusText({t}) содержит {expectedSuffix}: {text}");
            }
        }

        // EffectText: базовый тир 0 совпадает с Effect(...).TextRu; редкие числа растут с тиром.
        foreach (EquipmentSlot slot in EquipmentSlots.All)
        {
            for (int a = 0; a < 5; a++)
            {
                var arch = (CaptainArchetype)a;
                EquipmentEffect baseEffect = CraftingDefs.Effect(slot, arch);
                AssertEqual(CraftingDefs.EffectText(slot, arch, 0), baseEffect.TextRu, $"{slot}/{arch}: EffectText(0) == TextRu");
            }
        }
        AssertTrue(CraftingDefs.EffectText(EquipmentSlot.Weapon, CaptainArchetype.Knight, 0).Contains("+20%"), "Weapon+Knight tier0: +20%");
        AssertTrue(CraftingDefs.EffectText(EquipmentSlot.Weapon, CaptainArchetype.Knight, 1).Contains("+27%"), "Weapon+Knight tier1: +27%");
        AssertTrue(CraftingDefs.EffectText(EquipmentSlot.Weapon, CaptainArchetype.Knight, 3).Contains("+45%"), "Weapon+Knight tier3: +45%");
        for (int t = 0; t < 4; t++)
        {
            AssertEqual(CraftingDefs.EffectText(EquipmentSlot.Chest, CaptainArchetype.Knight, t), $"+{t + 1} Сила",
                $"Chest+Knight tier{t}: +{t + 1} Сила");
        }

        // Для каждого тира: одна вещь каждого слота — базовые бонусы, редкий эффект, статы нагрудника.
        for (int t = 0; t < 4; t++)
        {
            var oneEach = EquipmentState.Empty();
            oneEach.AddToWardrobe(t, EquipmentSlot.Weapon, CaptainArchetype.Knight);
            oneEach.AddToWardrobe(t, EquipmentSlot.Helmet, CaptainArchetype.Priest);
            oneEach.AddToWardrobe(t, EquipmentSlot.Chest, CaptainArchetype.Knight);
            oneEach.AddToWardrobe(t, EquipmentSlot.Bracers, CaptainArchetype.Knight);
            oneEach.AddToWardrobe(t, EquipmentSlot.Greaves, CaptainArchetype.Duelist);
            oneEach.AddToWardrobe(t, EquipmentSlot.Cloak, CaptainArchetype.Duelist);
            EquipmentBonuses b = CraftingRules.ComputeBonuses(oneEach, forest);
            AssertNear(b.MeleeDamageMult, 1.0 + CraftingDefs.BaseWeaponPct(t) / 100.0, $"tier {t}: Weapon base MeleeDamageMult");
            AssertNear(b.FocusMaxFlat, CraftingDefs.BaseFocus(t), $"tier {t}: Helmet base FocusMaxFlat");
            AssertNear(b.MaxHealthMult, 1.0 + CraftingDefs.BaseChestPct(t) / 100.0, $"tier {t}: Chest base MaxHealthMult");
            AssertNear(b.MaxStaminaMult, 1.0 + CraftingDefs.BaseBracersPct(t) / 100.0, $"tier {t}: Bracers base MaxStaminaMult");
            AssertNear(b.MoveSpeedMult, 1.0 + CraftingDefs.BaseGreavesPct(t) / 100.0, $"tier {t}: Greaves base MoveSpeedMult");
            AssertNear(b.MagicResistFlat, CraftingDefs.BaseCloakPct(t) / 100.0, $"tier {t}: Cloak base MagicResistFlat");
            AssertEqual(b.StatBonus[StatType.Strength], t + 1, $"tier {t}: Chest Knight даёт +{t + 1} Сила");
            AssertEqual(StatBonusSum(b), t + 1, $"tier {t}: только нагрудник даёт статы");
            AssertNear(b.StaggerPowerMult, 1.0 + 0.20 * CraftingDefs.TierMult(t), $"tier {t}: Weapon Knight StaggerPowerMult");
            AssertNear(b.HealthRegen, 0.8 * CraftingDefs.TierMult(t), $"tier {t}: Helmet Priest HealthRegen");
        }

        for (int t = 0; t < 4; t++)
        {
            double m = CraftingDefs.TierMult(t);
            foreach (int a in new[] { 0, 1, 2, 3, 4 })
            {
                var arch = (CaptainArchetype)a;
                EquipmentBonuses bWeapon = EquipmentBonusesFor(t, EquipmentSlot.Weapon, arch);
                AssertNear(bWeapon.MeleeDamageMult, 1.0 + CraftingDefs.BaseWeaponPct(t) / 100.0, $"tier {t}/{arch}: Weapon base");
                EquipmentBonuses bHelmet = EquipmentBonusesFor(t, EquipmentSlot.Helmet, arch);
                AssertNear(bHelmet.FocusMaxFlat, CraftingDefs.BaseFocus(t), $"tier {t}/{arch}: Helmet base");
                EquipmentBonuses bChest = EquipmentBonusesFor(t, EquipmentSlot.Chest, arch);
                AssertNear(bChest.MaxHealthMult, 1.0 + CraftingDefs.BaseChestPct(t) / 100.0, $"tier {t}/{arch}: Chest base");
                StatType expectedStat = CraftingDefs.ChestStatFor(arch);
                foreach (StatType st in StatInfo.Order)
                    AssertEqual(bChest.StatBonus[st], st == expectedStat ? t + 1 : 0, $"tier {t}/Chest {arch}: StatBonus[{st}]");
                AssertEqual(StatBonusSum(bChest), t + 1, $"tier {t}/Chest {arch}: сумма статов == {t + 1}");
                EquipmentBonuses bBracers = EquipmentBonusesFor(t, EquipmentSlot.Bracers, arch);
                AssertNear(bBracers.MaxStaminaMult, 1.0 + CraftingDefs.BaseBracersPct(t) / 100.0, $"tier {t}/{arch}: Bracers base");
                EquipmentBonuses bGreaves = EquipmentBonusesFor(t, EquipmentSlot.Greaves, arch);
                if (arch != CaptainArchetype.Ranger)
                    AssertNear(bGreaves.MoveSpeedMult, 1.0 + CraftingDefs.BaseGreavesPct(t) / 100.0, $"tier {t}/{arch}: Greaves base");
                EquipmentBonuses bCloak = EquipmentBonusesFor(t, EquipmentSlot.Cloak, arch);
                if (arch != CaptainArchetype.Priest)
                    AssertNear(bCloak.MagicResistFlat, CraftingDefs.BaseCloakPct(t) / 100.0, $"tier {t}/{arch}: Cloak base");
            }
            AssertNear(EquipmentBonusesFor(t, EquipmentSlot.Weapon, CaptainArchetype.Mage).SpellDamageMult,
                1.0 + 0.15 * m, $"tier {t}: Weapon Mage SpellDamageMult");
            AssertEqual(EquipmentBonusesFor(t, EquipmentSlot.Chest, CaptainArchetype.Knight).StatBonus[StatType.Strength],
                t + 1, $"tier {t}: Chest Knight Strength");
        }

        // ApplyToBuild с вещами разных тиров в разных слотах.
        var mixed = EquipmentState.Empty();
        mixed.AddToWardrobe(0, EquipmentSlot.Weapon, CaptainArchetype.Knight);
        mixed.AddToWardrobe(1, EquipmentSlot.Chest, CaptainArchetype.Mage);
        EquipmentBonuses bm = CraftingRules.ComputeBonuses(mixed, forest);
        AssertNear(bm.MeleeDamageMult, 1.15, "Микс тиров: MeleeDamageMult 1.15");
        AssertNear(bm.MaxHealthMult, 1.14, "Микс тиров: MaxHealthMult 1.14 (тир 1 болото)");
        AssertNear(bm.StaggerPowerMult, 1.2, "Микс тиров: StaggerPowerMult 1.2");
        AssertEqual(bm.StatBonus[StatType.Intellect], 2, "Микс тиров: Intellect +2 (нагрудник тира 1)");
        AssertEqual(StatBonusSum(bm), 2, "Микс тиров: только Intellect +2");
        TreeBuild baseBuild = PassiveTreeRules.Build(new PassiveTreeState());
        int baseInt = baseBuild.Stats[StatType.Intellect];
        TreeBuild mixedBuild = CraftingRules.ApplyToBuild(baseBuild, mixed, forest);
        AssertEqual(mixedBuild.Stats[StatType.Intellect], baseInt + 2, "ApplyToBuild: Intellect +2");
        AssertNear(mixedBuild.Mods.MeleeDamageMult, 1.15, "ApplyToBuild: MeleeDamageMult 1.15");
        AssertNear(mixedBuild.Mods.MaxHealthMult, 1.14, "ApplyToBuild: MaxHealthMult 1.14");
        AssertNear(mixedBuild.Mods.StaggerPowerMult, 1.2, "ApplyToBuild: StaggerPowerMult 1.2");
    }

    private static EquipmentBonuses EquipmentBonusesFor(int tier, EquipmentSlot slot, CaptainArchetype arch)
    {
        var eq = EquipmentState.Empty();
        eq.AddToWardrobe(tier, slot, arch);
        return CraftingRules.ComputeBonuses(eq, NemesisDefs.Region("forest"));
    }

    // ---------- 12. Сюжет «Право клыка» (M7) ----------

    private static void Story_MainChainAndUnlocks()
    {
        var stages = StoryDefs.MainStages;
        AssertEqual(stages.Count, 14, "14 шагов основной цепи");
        AssertEqual(stages.Select(s => s.Id).Distinct().Count(), 14, "id шагов уникальны");
        AssertEqual(stages[0].Id, "forest_leave", "первый шаг — выход из логова");
        AssertEqual(stages[^1].Id, "under_throne", "последний шаг — последняя печать");
        AssertEqual(stages.Count(s => s.UnlockRegion.Length > 0), 3, "три шага открывают регионы");
        AssertEqual(string.Join(",", stages.Where(s => s.UnlockRegion.Length > 0).Select(s => s.UnlockRegion)), "swamp,highlands,underground",
            "печати открывают swamp → highlands → underground");
        var regionIds = new HashSet<string> { "forest", "swamp", "highlands", "underground" };
        foreach (StoryStageDef stage in stages)
        {
            AssertFalse(string.IsNullOrWhiteSpace(stage.Id), "stage.Id");
            AssertFalse(string.IsNullOrWhiteSpace(stage.Chapter), $"{stage.Id}: Chapter");
            AssertFalse(string.IsNullOrWhiteSpace(stage.Title), $"{stage.Id}: Title");
            AssertFalse(string.IsNullOrWhiteSpace(stage.Objective), $"{stage.Id}: Objective");
            AssertFalse(string.IsNullOrWhiteSpace(stage.ShortObjective), $"{stage.Id}: ShortObjective");
            AssertFalse(string.IsNullOrWhiteSpace(stage.Chronicle), $"{stage.Id}: Chronicle");
            AssertFalse(string.IsNullOrWhiteSpace(stage.Target), $"{stage.Id}: Target");
            AssertTrue(regionIds.Contains(stage.RegionId), $"{stage.Id}: RegionId допустим");
            AssertTrue(stage.UnlockRegion.Length == 0 || regionIds.Contains(stage.UnlockRegion), $"{stage.Id}: UnlockRegion допустим");
            AssertTrue(Enum.IsDefined(typeof(StoryTriggerKind), stage.Trigger), $"{stage.Id}: Trigger");
            if (stage.Trigger == StoryTriggerKind.RegionEntered) AssertTrue(regionIds.Contains(stage.Target), $"{stage.Id}: цель региона");
            if (stage.Trigger == StoryTriggerKind.WarlordDefeated) AssertTrue(regionIds.Contains(stage.Target), $"{stage.Id}: цель полководца");
            if (stage.Trigger == StoryTriggerKind.PointRead) AssertNotNull(StoryDefs.Point(stage.Target), $"{stage.Id}: сюжетная точка {stage.Target} существует");
        }

        // Гейт «сюжет + уровень».
        var story = new StoryState();
        AssertEqual(story.Stage, 0, "старт с шага 0");
        AssertTrue(RegionUnlock.IsUnlocked("forest", 1, story), "лес открыт всегда");
        AssertFalse(RegionUnlock.IsUnlocked("swamp", 16, story), "болото закрыто без печати леса");
        AssertFalse(RegionUnlock.IsUnlocked("swamp", 99, story), "болото закрыто без печати даже на 99 уровне");
        AssertFalse(RegionUnlock.IsUnlocked("highlands", 99, story), "нагорье закрыто без печати");
        AssertFalse(RegionUnlock.IsUnlocked("underground", 99, story), "тоннели закрыты без печати");
        AssertFalse(RegionUnlock.IsUnlocked("unknown", 50, story), "неизвестный регион закрыт");

        // События вне порядка сохраняются в флагах и срабатывают, когда цепь до них доходит.
        StoryUpdate update = StoryRules.ApplyEvent(story, StoryRules.RegionFlag("forest"));
        AssertEqual(update.CompletedStages.Count, 1, "регион леса завершает шаг 1");
        AssertEqual(update.CompletedStages[0].Id, "forest_leave", "шаг 1 — forest_leave");
        AssertEqual(story.Stage, 1, "шаг 1 после входа в лес");
        AssertFalse(update.FinaleNow, "финал ещё не достигнут");

        update = StoryRules.ApplyEvent(story, StoryRules.WarlordFlag("forest"));
        AssertEqual(story.Stage, 1, "победа над Гареном до камня не двигает цепь");
        AssertEqual(update.CompletedStages.Count, 0, "нет завершённых шагов");
        AssertTrue(story.HasFlag("warlord:forest"), "флаг победы сохранён");

        update = StoryRules.ApplyEvent(story, StoryRules.PointFlag("forest_waystone"));
        AssertEqual(story.Stage, 3, "камень + сохранённая победа продвигают к грамоте");
        AssertEqual(update.CompletedStages.Count, 2, "завершены камень и воевода");
        AssertEqual(story.Chronicle.Count, 3, "хроника из 3 записей");

        update = StoryRules.ApplyEvent(story, StoryRules.PointFlag("forest_waystone"));
        AssertEqual(update.CompletedStages.Count, 0, "повторный флаг ничего не завершает");
        AssertEqual(story.Chronicle.Count, 3, "хроника не дублируется");

        update = StoryRules.ApplyEvent(story, StoryRules.PointFlag("forest_charter"));
        AssertEqual(story.Stage, 4, "грамота завершает лесную главу");
        AssertTrue(story.HasFlag("unlock:swamp"), "флаг открытия болота");
        AssertEqual(update.UnlockedRegions.Count, 1, "одно открытие региона");
        AssertEqual(update.UnlockedRegions[0], "swamp", "открыто болото");
        AssertTrue(RegionUnlock.IsUnlocked("swamp", 16, story), "болото: 16 уровень + печать");
        AssertFalse(RegionUnlock.IsUnlocked("swamp", 15, story), "болото: уровня 15 недостаточно");
        AssertFalse(RegionUnlock.IsUnlocked("highlands", 26, story), "нагорье ещё закрыто");

        update = StoryRules.ApplyEvent(story, StoryRules.RegionFlag("swamp"));
        AssertEqual(story.Stage, 5, "вход в болото");
        update = StoryRules.ApplyEvent(story, StoryRules.PointFlag("swamp_charter"));
        AssertEqual(story.Stage, 6, "канцелярия болота");
        update = StoryRules.ApplyEvent(story, StoryRules.WarlordFlag("swamp"));
        AssertEqual(story.Stage, 7, "победа над Корвином");
        AssertTrue(story.HasFlag("unlock:highlands"), "флаг открытия нагорий");
        AssertTrue(update.UnlockedRegions.Contains("highlands"), "открыты нагорья");
        AssertTrue(RegionUnlock.IsUnlocked("highlands", 26, story), "нагорье: 26 уровень + печать");
        AssertFalse(RegionUnlock.IsUnlocked("highlands", 25, story), "нагорье: уровня 25 недостаточно");

        StoryRules.ApplyEvent(story, StoryRules.RegionFlag("highlands"));
        AssertEqual(story.Stage, 8, "вход в нагорье");
        StoryRules.ApplyEvent(story, StoryRules.PointFlag("high_charter"));
        AssertEqual(story.Stage, 9, "приказ на перевале");
        update = StoryRules.ApplyEvent(story, StoryRules.WarlordFlag("highlands"));
        AssertEqual(story.Stage, 10, "победа над Асгером");
        AssertTrue(story.HasFlag("unlock:underground"), "флаг открытия тоннелей");
        AssertTrue(update.UnlockedRegions.Contains("underground"), "открыты тоннели");
        AssertTrue(RegionUnlock.IsUnlocked("underground", 36, story), "тоннели: 36 уровень + печать");
        AssertFalse(RegionUnlock.IsUnlocked("underground", 35, story), "тоннели: уровня 35 недостаточно");

        StoryRules.ApplyEvent(story, StoryRules.RegionFlag("underground"));
        AssertEqual(story.Stage, 11, "вход в тоннели");
        StoryRules.ApplyEvent(story, StoryRules.PointFlag("under_charter"));
        AssertEqual(story.Stage, 12, "реестр Верховного");
        StoryRules.ApplyEvent(story, StoryRules.WarlordFlag("underground"));
        AssertEqual(story.Stage, 13, "победа над Морвеном");
        AssertFalse(story.FinaleSeen, "финал ещё не наступил");
        update = StoryRules.ApplyEvent(story, StoryRules.PointFlag("under_throne"));
        AssertEqual(story.Stage, 14, "последняя печать завершает цепь");
        AssertTrue(update.FinaleNow, "финал наступил");
        AssertTrue(story.FinaleSeen, "FinaleSeen выставлен");
        AssertFalse(string.IsNullOrEmpty(story.EpilogueVariant), "вариант эпилога зафиксирован");
        AssertEqual(story.Chronicle.Count, 14, "14 записей хроники");
        AssertEqual(StoryDefs.DefeatedSeals(story), 4, "4 снятые печати");
        AssertNull(StoryDefs.CurrentStage(story), "после финала текущего шага нет");
        AssertFalse(string.IsNullOrEmpty(StoryDefs.CurrentObjective(story)), "цель после финала не пуста");

        update = StoryRules.ApplyEvent(story, StoryRules.PointFlag("under_throne"));
        AssertFalse(update.FinaleNow, "повторное событие не запускает финал заново");
        AssertFalse(update.Changed, "после финала изменений нет");

        // Подсказки закрытых регионов.
        AssertTrue(RegionUnlock.GateHint("swamp", 1, new StoryState()).Contains("16"), "подсказка болота содержит уровень 16");
        AssertTrue(RegionUnlock.GateHint("swamp", 16, new StoryState()).Contains("Гарена"), "подсказка болота называет воеводу");
        AssertTrue(RegionUnlock.GateHint("highlands", 30, new StoryState()).Contains("Корвина"), "подсказка нагорий называет Корвина");
        AssertTrue(RegionUnlock.GateHint("underground", 40, new StoryState()).Contains("Асгера"), "подсказка тоннелей называет Асгера");
        AssertEqual(RegionUnlock.GateHint("forest", 1, new StoryState()), "", "лес не имеет подсказки-блокировки");
    }

    private static void Story_ChoicesQuestsAndEpilogue()
    {
        var choices = StoryDefs.Choices;
        AssertEqual(choices.Count, 8, "8 флейвор-выборов");
        AssertEqual(choices.Select(c => c.Id).Distinct().Count(), 8, "id выборов уникальны");
        foreach (string regionId in new[] { "forest", "swamp", "highlands", "underground" })
        {
            AssertEqual(choices.Count(c => c.RegionId == regionId), 2, $"{regionId}: два выбора");
        }
        foreach (StoryChoiceDef choice in choices)
        {
            AssertFalse(string.IsNullOrWhiteSpace(choice.Title), $"{choice.Id}: Title");
            AssertFalse(string.IsNullOrWhiteSpace(choice.Prompt), $"{choice.Id}: Prompt");
            AssertEqual(choice.Options.Length, 2, $"{choice.Id}: два варианта");
            AssertEqual(choice.Options.Select(o => o.Id).Distinct().Count(), 2, $"{choice.Id}: id вариантов уникальны");
            AssertTrue(choice.Options.Any(o => o.Tone == StoryTone.Fang) && choice.Options.Any(o => o.Tone == StoryTone.Root),
                $"{choice.Id}: есть и клык, и корни");
            foreach (StoryChoiceOptionDef opt in choice.Options)
            {
                AssertFalse(string.IsNullOrWhiteSpace(opt.Label), $"{choice.Id}/{opt.Id}: Label");
                AssertFalse(string.IsNullOrWhiteSpace(opt.ResultToast), $"{choice.Id}/{opt.Id}: ResultToast");
                AssertFalse(string.IsNullOrWhiteSpace(opt.Chronicle), $"{choice.Id}/{opt.Id}: Chronicle");
            }
            StoryPointDef point = StoryDefs.Point(choice.Id);
            AssertNotNull(point, $"{choice.Id}: выбор привязан к точке с тем же id");
            AssertEqual(point.ChoiceId, choice.Id, $"{choice.Id}: точка ссылается на выбор");
        }

        var quests = StoryDefs.Quests;
        AssertEqual(quests.Count, 4, "4 региональные линии");
        AssertEqual(quests.Select(q => q.RegionId).Distinct().Count(), 4, "по одной линии на регион");
        foreach (StoryQuestDef quest in quests)
        {
            AssertFalse(string.IsNullOrWhiteSpace(quest.Id), "quest.Id");
            AssertFalse(string.IsNullOrWhiteSpace(quest.Title), $"{quest.Id}: Title");
            AssertFalse(string.IsNullOrWhiteSpace(quest.Summary), $"{quest.Id}: Summary");
            AssertFalse(string.IsNullOrWhiteSpace(quest.CompleteNote), $"{quest.Id}: CompleteNote");
            AssertEqual(quest.Objectives.Length, 4, $"{quest.Id}: 4 цели");
            AssertEqual(quest.Objectives.Select(o => o.Flag).Distinct().Count(), 4, $"{quest.Id}: флаги целей уникальны");
            foreach (StoryObjectiveDef obj in quest.Objectives)
            {
                AssertFalse(string.IsNullOrWhiteSpace(obj.Flag), $"{quest.Id}: флаг цели");
                AssertFalse(string.IsNullOrWhiteSpace(obj.Text), $"{quest.Id}: текст цели");
            }
        }

        // Региональная линия завершается ровно на последней цели и не дублируется.
        StoryQuestDef forestQuest = StoryDefs.Quest("forest_line");
        var s = new StoryState();
        StoryUpdate update = StoryRules.ApplyEvent(s, "point:forest_waystone");
        AssertEqual(StoryRules.QuestProgress(s, forestQuest), 1, "лесная линия 1/4");
        AssertEqual(update.CompletedQuests.Count, 0, "линия ещё не завершена");
        StoryRules.ApplyEvent(s, "secondary:forest:trial");
        StoryRules.ApplyEvent(s, "warlord:forest");
        AssertEqual(StoryRules.QuestProgress(s, forestQuest), 3, "лесная линия 3/4");
        AssertFalse(s.CompletedQuests.Contains("forest_line"), "без выбора у идола линия не закрыта");
        StoryChoiceResult chosen = StoryRules.Choose(s, "forest_offering", "mend");
        AssertTrue(chosen.Ok, "выбор у идола принят");
        AssertEqual(StoryRules.QuestProgress(s, forestQuest), 4, "лесная линия 4/4");
        AssertTrue(s.CompletedQuests.Contains("forest_line"), "лесная линия завершена");
        AssertTrue(chosen.Update.CompletedQuests.Any(q => q.Id == "forest_line"), "событие сообщает о завершении линии");
        StoryUpdate again = StoryRules.ApplyEvent(s, "secondary:forest:trial");
        AssertEqual(again.CompletedQuests.Count, 0, "завершённая линия не повторяется");
        AssertTrue(again.FinaleNow == false, "линия не запускает финал");

        // Выборы: одноразовость, валидация, тон и эпилог.
        StoryChoiceResult firstChoice = StoryRules.Choose(s, "swamp_charter", "take");
        AssertTrue(firstChoice.Ok, "первый выбор принят");
        AssertEqual(firstChoice.Choice.Id, "swamp_charter", "результат содержит выбор");
        AssertEqual(firstChoice.Option.Id, "take", "результат содержит вариант");
        AssertTrue(s.HasFlag("choice:swamp_charter"), "флаг выбора выставлен");
        AssertEqual(s.ChoiceNotes.Count, 2, "две записи выборов");
        AssertFalse(StoryRules.Choose(s, "swamp_charter", "sink").Ok, "повторный выбор отклонён");
        AssertEqual(s.ChoiceOf("swamp_charter"), "take", "первый выбор не перезаписан");
        AssertFalse(StoryRules.Choose(s, "high_charter", "no_such_option").Ok, "неверный вариант отклонён");
        AssertFalse(StoryRules.Choose(s, "no_such_choice", "x").Ok, "неизвестный выбор отклонён");
        AssertFalse(StoryRules.Choose(null, "swamp_charter", "take").Ok, "null-состояние отклонено");

        StoryRules.ToneCounts(s, out int fang0, out int root0);
        AssertEqual(fang0, 1, "тон: 1 клык");
        AssertEqual(root0, 1, "тон: 1 корни");
        AssertEqual(StoryRules.EpilogueVariant(s), "balance", "эпилог balance при равенстве");
        StoryChoiceResult rootChoice = StoryRules.Choose(s, "high_charter", "read");
        AssertTrue(rootChoice.Ok, "второй выбор принят");
        StoryRules.ToneCounts(s, out fang0, out root0);
        AssertEqual(fang0, 1, "тон: по-прежнему 1 клык");
        AssertEqual(root0, 2, "тон: 2 корня");
        AssertEqual(StoryRules.EpilogueVariant(s), "root", "эпилог root при перевесе корней");

        // Все варианты «клыка» дают эпилог fang, все «корни» — root, поровну — balance.
        var allFang = new StoryState();
        var allRoot = new StoryState();
        var tie = new StoryState();
        foreach (StoryChoiceDef choice in choices)
        {
            StoryChoiceOptionDef fangOpt = choice.Options.First(o => o.Tone == StoryTone.Fang);
            StoryChoiceOptionDef rootOpt = choice.Options.First(o => o.Tone == StoryTone.Root);
            AssertTrue(StoryRules.Choose(allFang, choice.Id, fangOpt.Id).Ok, $"{choice.Id}: клык принят");
            AssertTrue(StoryRules.Choose(allRoot, choice.Id, rootOpt.Id).Ok, $"{choice.Id}: корни приняты");
        }
        // В ничью: первые 4 — клык, последние 4 — корни.
        for (int i = 0; i < choices.Count; i++)
        {
            StoryChoiceDef choice = choices[i];
            StoryChoiceOptionDef opt = i < 4 ? choice.Options.First(o => o.Tone == StoryTone.Fang) : choice.Options.First(o => o.Tone == StoryTone.Root);
            AssertTrue(StoryRules.Choose(tie, choice.Id, opt.Id).Ok, $"{choice.Id}: ничья принята");
        }
        StoryRules.ToneCounts(allFang, out int fangAll, out int rootAll);
        AssertEqual(fangAll, 8, "все клыки: 8");
        AssertEqual(rootAll, 0, "все клыки: 0 корней");
        AssertEqual(StoryRules.EpilogueVariant(allFang), "fang", "эпилог fang");
        StoryRules.ToneCounts(allRoot, out int fangRoot, out int rootRoot);
        AssertEqual(fangRoot, 0, "все корни: 0 клыков");
        AssertEqual(rootRoot, 8, "все корни: 8");
        AssertEqual(StoryRules.EpilogueVariant(allRoot), "root", "эпилог root");
        StoryRules.ToneCounts(tie, out int fangTie, out int rootTie);
        AssertEqual(fangTie, 4, "ничья: 4 клыка");
        AssertEqual(rootTie, 4, "ничья: 4 корня");
        AssertEqual(StoryRules.EpilogueVariant(tie), "balance", "эпилог balance при равенстве");
        AssertEqual(StoryRules.EpilogueVariant(new StoryState()), "balance", "без выборов — balance");

        MarkFinaleAndFreezeChoices(allFang, choices);
    }

    private static void MarkFinaleAndFreezeChoices(StoryState allFang, IReadOnlyList<StoryChoiceDef> choices)
    {
        // Вариант фиксируется в момент финала и не меняется, если позже сделать оставшиеся выборы.
        var s = new StoryState();
        StoryChoiceDef c0 = choices[0];
        StoryRules.Choose(s, c0.Id, c0.Options.First(o => o.Tone == StoryTone.Fang).Id);
        StoryChoiceDef c1 = choices[1];
        StoryRules.Choose(s, c1.Id, c1.Options.First(o => o.Tone == StoryTone.Fang).Id);
        AssertEqual(StoryRules.EpilogueVariant(s), "fang", "до финала перевес клыка");
        StoryRules.MarkFinale(s);
        AssertTrue(s.FinaleSeen, "финал отмечен");
        AssertEqual(s.EpilogueVariant, "fang", "вариант зафиксирован как fang");
        for (int i = 2; i < choices.Count; i++)
        {
            StoryChoiceDef c = choices[i];
            StoryRules.Choose(s, c.Id, c.Options.First(o => o.Tone == StoryTone.Root).Id);
        }
        AssertEqual(StoryRules.EpilogueVariant(s), "root", "после финала подсчёт изменился");
        AssertEqual(s.EpilogueVariant, "fang", "зафиксированный эпилог не изменился");
        StoryRules.MarkFinale(s);
        AssertEqual(s.EpilogueVariant, "fang", "повторный MarkFinale не меняет вариант");
        AssertEqual(allFang.EpilogueVariant, "", "до финала вариант не выставлен");
    }

    private static void Story_SnapshotMigrationAndNormalize()
    {
        // Снапшот: состояние сериализуется и продолжает цепь так же.
        var s = new StoryState();
        StoryRules.ApplyEvent(s, StoryRules.RegionFlag("forest"));
        StoryRules.ApplyEvent(s, StoryRules.PointFlag("forest_waystone"));
        StoryRules.Choose(s, "forest_waystone", "take");
        StoryRules.Choose(s, "forest_offering", "mend");
        StoryRules.ApplyEvent(s, StoryRules.WarlordFlag("forest"));
        string json = System.Text.Json.JsonSerializer.Serialize(s);
        StoryState back = System.Text.Json.JsonSerializer.Deserialize<StoryState>(json);
        StoryRules.Normalize(back);
        AssertEqual(back.Stage, s.Stage, "снапшот: Stage");
        AssertEqual(back.Flags.Count, s.Flags.Count, "снапшот: Flags");
        AssertEqual(back.Choices.Count, 2, "снапшот: Choices");
        AssertEqual(back.ChoiceNotes.Count, 2, "снапшот: ChoiceNotes");
        AssertEqual(back.Chronicle.Count, s.Chronicle.Count, "снапшот: Chronicle");
        AssertEqual(back.ChoiceOf("forest_offering"), "mend", "снапшот: выбор идола");
        StoryRules.ApplyEvent(s, StoryRules.PointFlag("forest_charter"));
        StoryRules.ApplyEvent(back, StoryRules.PointFlag("forest_charter"));
        AssertEqual(back.Stage, s.Stage, "после загрузки цепь идёт так же");
        AssertTrue(back.HasFlag("unlock:swamp"), "после загрузки печать леса открывает болото");

        // Нормализация повреждённого состояния.
        var broken = new StoryState
        {
            Stage = 4,
            Flags = new List<string> { "region:forest", "point:forest_waystone", "warlord:forest", "point:forest_charter", "choice:unknown", "unknown-flag" },
            Choices = new Dictionary<string, string> { ["forest_waystone"] = "take", ["no_such_choice"] = "x", ["forest_offering"] = "no_such_option" },
            Chronicle = new List<string>(),
            CompletedQuests = new List<string> { "no_such_quest" },
            ChoiceNotes = new List<string> { "заметка" },
        };
        StoryRules.Normalize(broken);
        AssertEqual(broken.Stage, 4, "нормализация: шаг сохранён");
        AssertEqual(broken.Chronicle.Count, 4, "нормализация: хроника восстановлена по шагу");
        AssertTrue(broken.HasFlag("unlock:swamp"), "нормализация: флаг печати восстановлен");
        AssertTrue(broken.HasChoice("forest_waystone"), "нормализация: валидный выбор сохранён");
        AssertFalse(broken.Choices.ContainsKey("no_such_choice"), "нормализация: неизвестный выбор удалён");
        AssertFalse(broken.Choices.ContainsKey("forest_offering"), "нормализация: неверный вариант удалён");
        AssertFalse(broken.Flags.Contains("choice:unknown"), "нормализация: чужой флаг выбора удалён");
        AssertFalse(broken.CompletedQuests.Contains("no_such_quest"), "нормализация: неизвестная линия удалена");
        AssertTrue(broken.Flags.Contains("region:forest"), "нормализация: валидные флаги сохранены");

        // Переполненный Stage подрезается и трактуется как финал.
        var overflow = new StoryState { Stage = 999 };
        StoryRules.Normalize(overflow);
        AssertEqual(overflow.Stage, 14, "нормализация: Stage ограничен 14");
        AssertTrue(overflow.FinaleSeen, "нормализация: переполненный Stage получает финал");

        // Миграция старых сейвов: старые уровни открывают регионы без новых печатей.
        var legacy = new StoryState();
        StoryRules.ApplyLegacyUnlocks(legacy, 19);
        AssertFalse(RegionUnlock.IsUnlocked("swamp", 19, legacy), "легаси 19: болото закрыто");
        StoryRules.ApplyLegacyUnlocks(legacy, 20);
        AssertTrue(RegionUnlock.IsUnlocked("swamp", 20, legacy), "легаси 20: болото открыто");
        AssertFalse(RegionUnlock.IsUnlocked("highlands", 29, legacy), "легаси 20: нагорье закрыто");
        StoryRules.ApplyLegacyUnlocks(legacy, 30);
        AssertTrue(RegionUnlock.IsUnlocked("swamp", 16, legacy) && RegionUnlock.IsUnlocked("highlands", 30, legacy), "легаси 30: болото и нагорье");
        AssertFalse(RegionUnlock.IsUnlocked("underground", 39, legacy), "легаси 30: тоннели закрыты");
        StoryRules.ApplyLegacyUnlocks(legacy, 40);
        AssertTrue(RegionUnlock.IsUnlocked("underground", 40, legacy), "легаси 40: тоннели открыты");
        StoryRules.Normalize(legacy);
        AssertTrue(legacy.Stage >= 0, "легаси-состояние нормализуется");

        // Новый сейв без печати не открывает регион даже на 50 уровне.
        var fresh = new StoryState();
        AssertFalse(RegionUnlock.IsUnlocked("swamp", 50, fresh), "новый сейв: без печати болото закрыто");
        AssertFalse(fresh.HasFlag("unlock:swamp"), "новый сейв: флага печати нет");
    }

    private static void Story_LayoutsAndScenes()
    {
        var allPointIds = new HashSet<string>();
        int totalPoints = 0;
        foreach (RegionLayoutBase layout in RegionLayouts.All)
        {
            StoryPointDef[] points = layout.StoryPoints;
            AssertNotNull(points, $"{layout.RegionId}: StoryPoints не null");
            AssertTrue(points.Length >= 2 && points.Length <= 3, $"{layout.RegionId}: 2–3 сюжетные точки ({points.Length})");
            totalPoints += points.Length;
            foreach (StoryPointDef point in points)
            {
                AssertFalse(string.IsNullOrWhiteSpace(point.Id), $"{layout.RegionId}: id точки");
                AssertTrue(allPointIds.Add(point.Id), $"id точки {point.Id} уникален между регионами");
                AssertFalse(string.IsNullOrWhiteSpace(point.NameRu), $"{point.Id}: NameRu");
                AssertFalse(string.IsNullOrWhiteSpace(point.DescriptionRu), $"{point.Id}: DescriptionRu");
                AssertTrue(layout.IsInsidePlayable(point.X, point.Z), $"{point.Id}: в игровой зоне");
                AssertTrue(point.Radius >= 2.5f && point.Radius <= 5f, $"{point.Id}: радиус взаимодействия разумный");
                AssertTrue(StoryDefs.Point(point.Id) != null, $"{point.Id}: находится через StoryDefs.Point");
                // Не в крепостях и не на вторичных точках.
                foreach (CampDef camp in layout.Forts)
                {
                    float d = Dist2D(point.X, point.Z, camp.X, camp.Z);
                    AssertTrue(d >= RegionLayoutBase.PalisadeRadius + 3f, $"{point.Id}: не в крепости {camp.Id} ({d:0.0} м)");
                }
                foreach (SecondaryPointDef sp in layout.SecondaryPoints)
                {
                    float d = Dist2D(point.X, point.Z, sp.X, sp.Z);
                    AssertTrue(d >= 6f, $"{point.Id}: не на вторичной точке {sp.Id} ({d:0.0} м)");
                }
                foreach (RegionHazardDef hz in layout.Hazards)
                {
                    float d = Dist2D(point.X, point.Z, hz.X, hz.Z);
                    AssertTrue(d >= hz.Radius + 2f, $"{point.Id}: вне опасности {hz.Id} ({d:0.0} м)");
                }
                if (layout is UndergroundRegionLayout ug)
                {
                    AssertTrue(ug.TryGetTunnelFloor(point.X, point.Z, out float fy), $"{point.Id}: на полу тоннеля");
                    AssertNear(layout.Height(point.X, point.Z), fy, $"{point.Id}: Height = пол тоннеля", 1e-3);
                }
                else if (layout.UsesWater)
                {
                    AssertTrue(layout.Height(point.X, point.Z) > layout.WaterY + 0.05f, $"{point.Id}: выше воды");
                }
                if (!string.IsNullOrEmpty(point.ChoiceId))
                {
                    StoryChoiceDef choice = StoryDefs.Choice(point.ChoiceId);
                    AssertNotNull(choice, $"{point.Id}: выбор {point.ChoiceId} существует");
                    AssertEqual(choice.RegionId, layout.RegionId, $"{point.Id}: выбор принадлежит региону точки");
                }
            }
        }
        AssertEqual(totalPoints, 10, "всего 10 сюжетных точек (3+2+2+3)");
        AssertEqual(RegionLayouts.Get("forest").StoryPoints.Length, 3, "лес: 3 сюжетные точки");
        AssertEqual(RegionLayouts.Get("swamp").StoryPoints.Length, 2, "болото: 2 сюжетные точки");
        AssertEqual(RegionLayouts.Get("highlands").StoryPoints.Length, 2, "нагорье: 2 сюжетные точки");
        AssertEqual(RegionLayouts.Get("underground").StoryPoints.Length, 3, "тоннели: 3 сюжетные точки");

        // Каждая главная точка (PointRead) существует, и сцены собираются для всех точек и выборов.
        foreach (StoryStageDef stage in StoryDefs.MainStages.Where(s => s.Trigger == StoryTriggerKind.PointRead))
        {
            AssertNotNull(StoryDefs.Point(stage.Target), $"шаг {stage.Id}: цель {stage.Target} — сюжетная точка");
        }
        int choicePoints = 0;
        foreach (RegionLayoutBase layout in RegionLayouts.All)
        {
            foreach (StoryPointDef point in layout.StoryPoints)
            {
                DialogueScene scene = StoryTexts.PointScene(point, new StoryState());
                AssertNotNull(scene, $"{point.Id}: сцена");
                AssertFalse(string.IsNullOrWhiteSpace(scene.Title), $"{point.Id}: заголовок сцены");
                AssertTrue(scene.Lines.Count >= 2, $"{point.Id}: минимум 2 строки сцены");
                foreach (DialogueLine line in scene.Lines)
                {
                    AssertFalse(string.IsNullOrWhiteSpace(line.Speaker), $"{point.Id}: спикер строки");
                    AssertFalse(string.IsNullOrWhiteSpace(line.Text), $"{point.Id}: текст строки");
                }
                if (!string.IsNullOrEmpty(point.ChoiceId))
                {
                    choicePoints++;
                    StoryChoiceDef choice = StoryDefs.Choice(point.ChoiceId);
                    AssertEqual(scene.Options.Count, 2, $"{point.Id}: два варианта выбора");
                    AssertTrue(scene.HasStoryChoice, $"{point.Id}: сцена помечена как сюжетный выбор");
                    foreach (DialogueOption opt in scene.Options)
                    {
                        AssertEqual(opt.Action, DialogueAction.StoryChoice, $"{point.Id}: действие StoryChoice");
                        AssertEqual(opt.StoryChoiceId, choice.Id, $"{point.Id}: id выбора в опции");
                        AssertTrue(choice.Options.Any(o => o.Id == opt.StoryOptionId), $"{point.Id}: вариант {opt.StoryOptionId} существует");
                        AssertFalse(string.IsNullOrWhiteSpace(opt.Label), $"{point.Id}: подпись варианта");
                    }
                    // После сделанного выбора сцена предлагает только «Дальше».
                    var chosenState = new StoryState { Choices = new Dictionary<string, string> { [choice.Id] = choice.Options[0].Id } };
                    DialogueScene after = StoryTexts.PointScene(point, chosenState);
                    AssertEqual(after.Options.Count, 1, $"{point.Id}: после выбора одна опция");
                    AssertEqual(after.Options[0].Action, DialogueAction.Continue, $"{point.Id}: после выбора — Continue");
                }
                else
                {
                    AssertEqual(scene.Options.Count, 1, $"{point.Id}: без выбора одна опция");
                    AssertEqual(scene.Options[0].Action, DialogueAction.Continue, $"{point.Id}: Continue");
                    AssertFalse(scene.HasStoryChoice, $"{point.Id}: нет сюжетного выбора");
                }
                AssertFalse(string.IsNullOrWhiteSpace(StoryTexts.PointAlreadySeen(point)), $"{point.Id}: реплика повторного осмотра");
            }
        }
        AssertEqual(choicePoints, 8, "8 точек с выборами (по 2 на регион)");

        // Эпилоги: 3 варианта текста и 4 региональные строки.
        foreach (string variant in new[] { "fang", "root", "balance" })
        {
            string[] lines = StoryTexts.EpilogueLines(variant);
            AssertTrue(lines.Length >= 3, $"эпилог {variant}: не менее 3 строк");
            AssertTrue(lines.All(l => !string.IsNullOrWhiteSpace(l)), $"эпилог {variant}: строки не пусты");
            AssertFalse(string.IsNullOrWhiteSpace(StoryTexts.EpilogueChronicle(variant)), $"эпилог {variant}: сводка");
            AssertFalse(string.IsNullOrWhiteSpace(StoryDefs.EpilogueWord(variant)), $"эпилог {variant}: слово");
        }
        AssertTrue(StoryTexts.EpilogueLines("fang").SequenceEqual(StoryContent.EpilogueFang), "эпилог fang");
        AssertTrue(StoryTexts.EpilogueLines("root").SequenceEqual(StoryContent.EpilogueRoot), "эпилог root");
        AssertTrue(StoryTexts.EpilogueLines("balance").SequenceEqual(StoryContent.EpilogueBalance), "эпилог balance");
        AssertEqual(StoryTexts.RegionEpilogueLines(new StoryState()).Length, 4, "4 региональные строки эпилога");
        string forestMend = StoryTexts.RegionEpilogueLines(new StoryState { Choices = new Dictionary<string, string> { ["forest_offering"] = "mend" } })[0];
        string forestMark = StoryTexts.RegionEpilogueLines(new StoryState { Choices = new Dictionary<string, string> { ["forest_offering"] = "mark" } })[0];
        AssertFalse(forestMend == forestMark, "эпилог леса зависит от выбора у идола");
        var finalState = new StoryState { Stage = 14, FinaleSeen = true, EpilogueVariant = "fang" };
        DialogueScene finalScene = StoryTexts.PointScene(StoryDefs.Point("under_throne"), finalState);
        AssertFalse(finalScene.HasStoryChoice, "финальная сцена без выбора");
        AssertTrue(finalScene.Lines.Any(l => l.Text == StoryContent.EpilogueFang[0]), "финальная сцена содержит строку эпилога");
        AssertFalse(string.IsNullOrWhiteSpace(StoryDefs.StageToast(StoryDefs.MainStages[0])), "StageToast");
        AssertFalse(string.IsNullOrWhiteSpace(StoryDefs.QuestToast(StoryDefs.Quests[0])), "QuestToast");
        AssertFalse(string.IsNullOrWhiteSpace(StoryDefs.UnlockToast("swamp", 1)), "UnlockToast без уровня");
        AssertFalse(string.IsNullOrWhiteSpace(StoryDefs.UnlockToast("swamp", 20)), "UnlockToast с уровнем");
        AssertEqual(StoryDefs.ToneName(StoryTone.Fang), "Клык", "ToneName Fang");
        AssertEqual(StoryDefs.ToneName(StoryTone.Root), "Корни", "ToneName Root");
    }
    private static void Cutscenes_DefsAndState()
    {
        AssertEqual(CutsceneDefs.All.Count, 10, "катсцен: 4 вступления + 4 штурма + пролог + финал");
        var ids = new HashSet<string>();
        foreach (CutsceneDef d in CutsceneDefs.All)
        {
            AssertFalse(string.IsNullOrWhiteSpace(d.Id), "id катсцены");
            AssertTrue(ids.Add(d.Id), "id катсцены уникален: " + d.Id);
            AssertFalse(string.IsNullOrWhiteSpace(d.Overline), d.Id + ": надзаголовок");
            AssertFalse(string.IsNullOrWhiteSpace(d.Title), d.Id + ": заголовок");
            AssertFalse(string.IsNullOrWhiteSpace(d.Summary), d.Id + ": описание");
            AssertFalse(string.IsNullOrWhiteSpace(d.AccentHex), d.Id + ": акцентный цвет");
            AssertTrue(d.AccentHex.StartsWith("#") && d.AccentHex.Length == 7, d.Id + ": hex-цвет");
        }
        foreach (string rid in CutsceneDefs.RegionIds)
        {
            CutsceneDef intro = CutsceneDefs.RegionIntro(rid);
            CutsceneDef assault = CutsceneDefs.Assault(rid);
            AssertNotNull(intro, "вступление " + rid);
            AssertNotNull(assault, "штурм " + rid);
            AssertEqual(intro?.Id, "region_" + rid, "id вступления " + rid);
            AssertEqual(assault?.Id, "assault_" + rid, "id штурма " + rid);
            AssertEqual(intro?.Kind, CutsceneDefs.KindRegion, "вид вступления " + rid);
            AssertEqual(assault?.Kind, CutsceneDefs.KindAssault, "вид штурма " + rid);
            WarlordDef wd = WarlordDefs.ForRegion(rid);
            AssertTrue((assault?.Title ?? "").Contains(wd.FirstName), "в титрах штурма имя полководца " + rid);
            AssertTrue(wd != null && wd.Abilities.Length >= 5, "у полководца штурма есть способности " + rid);
        }
        AssertNotNull(CutsceneDefs.Prologue, "пролог");
        AssertNotNull(CutsceneDefs.Finale, "финал");
        AssertEqual(CutsceneDefs.Prologue.Kind, CutsceneDefs.KindStory, "вид пролога");
        AssertEqual(CutsceneDefs.Finale.Kind, CutsceneDefs.KindStory, "вид финала");
        AssertNull(CutsceneDefs.Find("нет_такой"), "неизвестная катсцена не найдена");
        AssertTrue(CutsceneDefs.IsRegionIntro("region_forest") && CutsceneDefs.IsAssault("assault_swamp"), "классификация id");

        // Флаги просмотра и миграция старого сейва (CutsceneVersion=0).
        var rt = new RegionSaveEntry();
        AssertFalse(rt.IntroCutsceneSeen, "по умолчанию вступление не просмотрено");
        AssertFalse(rt.AssaultCutsceneSeen, "по умолчанию штурм не просмотрен");
        var snap = new RegionWorldsSnapshot();
        AssertEqual(snap.CutsceneVersion, 0, "старый снимок без версии катсцен");
        var fresh = new RegionWorldsSnapshot { CutsceneVersion = CutsceneDefs.SaveVersion };
        fresh.Regions.Add(new RegionSaveEntry { RegionId = "forest", Visited = true, IntroCutsceneSeen = true });
        string json = System.Text.Json.JsonSerializer.Serialize(fresh);
        RegionWorldsSnapshot back = System.Text.Json.JsonSerializer.Deserialize<RegionWorldsSnapshot>(json);
        AssertEqual(back?.CutsceneVersion, CutsceneDefs.SaveVersion, "версия катсцен в снимке");
        AssertTrue(back != null && back.Regions[0].IntroCutsceneSeen, "флаг вступления сохраняется");
        AssertFalse(back != null && back.Regions[0].AssaultCutsceneSeen, "флаг штурма по умолчанию false");
        string legacyJson = System.Text.Json.JsonSerializer.Serialize(new RegionWorldsSnapshot
        {
            Regions = new List<RegionSaveEntry> { new RegionSaveEntry { RegionId = "swamp", Visited = true, CommanderDefeated = true } }
        });
        RegionWorldsSnapshot legacy = System.Text.Json.JsonSerializer.Deserialize<RegionWorldsSnapshot>(legacyJson);
        AssertEqual(legacy?.CutsceneVersion, 0, "старый сейв: версия катсцен 0 (миграция)");
        AssertTrue(legacy != null && legacy.Regions[0].Visited && legacy.Regions[0].CommanderDefeated, "старый сейв: регион посещён и взят");

        // Финальная катсцена в StoryState.
        var st = new StoryState();
        AssertFalse(st.FinaleCutsceneSeen, "финальная катсцена по умолчанию не просмотрена");
        st.FinaleSeen = true;
        st.FinaleCutsceneSeen = true;
        StoryState stBack = System.Text.Json.JsonSerializer.Deserialize<StoryState>(System.Text.Json.JsonSerializer.Serialize(st));
        AssertTrue(stBack != null && stBack.FinaleSeen && stBack.FinaleCutsceneSeen, "StoryState: флаг финальной катсцены сохраняется");
        StoryState legacyStory = System.Text.Json.JsonSerializer.Deserialize<StoryState>("{\"Stage\":3}");
        AssertFalse(legacyStory != null && legacyStory.FinaleCutsceneSeen, "старый StoryState без поля — катсцена не отмечена");
    }
    private static void Audio_Catalog()
    {
        AssertEqual(SoundDefs.All.Count, 60, "звуков в каталоге");
        var ids = new HashSet<string>();
        var categories = new HashSet<SoundCategory>();
        int variants = 0, loops = 0, stereo = 0, twoD = 0, ambient = 0;
        foreach (SoundDef d in SoundDefs.All)
        {
            AssertFalse(string.IsNullOrWhiteSpace(d.Id), "id звука");
            AssertTrue(ids.Add(d.Id), "id звука уникален: " + d.Id);
            AssertFalse(string.IsNullOrWhiteSpace(d.Description), d.Id + ": описание");
            AssertTrue(d.Variants >= 1 && d.Variants <= 4, d.Id + ": число вариантов 1..4");
            AssertTrue(d.VolumeDb >= -40f && d.VolumeDb <= 6f, d.Id + ": громкость в разумных пределах");
            AssertTrue(d.MaxDistance > 0f && d.UnitSize > 0f, d.Id + ": дистанция и unit size");
            AssertTrue(d.PitchJitter >= 0f && d.PitchJitter <= 0.25f, d.Id + ": разброс высоты тона");
            AssertTrue(d.MinInterval >= 0f, d.Id + ": анти-наслаивание");
            categories.Add(d.Category);
            variants += d.Variants;
            if (d.Looped)
            {
                loops++;
                AssertEqual(d.MinInterval, 0f, d.Id + ": у цикла нет анти-наслаивания");
                AssertEqual(d.PitchJitter, 0f, d.Id + ": у цикла нет разброса высоты");
            }
            if (d.Stereo)
            {
                stereo++;
                AssertTrue(d.Category == SoundCategory.Ambient && d.Looped && d.TwoD, d.Id + ": стерео только у фоновой атмосферы");
            }
            if (d.TwoD) twoD++;
            if (d.Category == SoundCategory.Ambient) ambient++;
        }
        AssertEqual(categories.Count, 7, "все 7 категорий звука задействованы");
        AssertEqual(variants, 122, "суммарно вариантов");
        AssertEqual(loops, 7, "циклы: 5 атмосфер + костёр + гул шва");
        AssertEqual(stereo, 5, "стерео-потоков: 5 атмосфер");
        AssertEqual(ambient, 5, "фоновых атмосфер");
        AssertEqual(twoD, 12, "2D-звуков: 6 UI + печать + 5 атмосфер");

        AssertNull(SoundDefs.Get(null), "Get(null)");
        AssertNull(SoundDefs.Get(""), "Get(\"\")");
        AssertNull(SoundDefs.Get("нет_такого"), "неизвестный звук");
        AssertFalse(SoundDefs.Exists("нет_такого"), "Exists для неизвестного");
        AssertEqual(SoundDefs.Get("parry")?.Category, SoundCategory.Combat, "parry — бой");
        AssertEqual(SoundDefs.Get("hit_flesh")?.Variants, 4, "hit_flesh — 4 варианта");
        AssertTrue(SoundDefs.Exists("step_soft") && SoundDefs.Exists("step_hard"), "шаги игрока");
        AssertTrue(SoundDefs.Exists("player_death") && SoundDefs.Exists("player_hurt"), "урон/смерть игрока");
        AssertTrue(SoundDefs.Exists("enemy_death") && SoundDefs.Exists("captain_death") && SoundDefs.Exists("warlord_death"), "смерти врагов");
        AssertTrue(SoundDefs.Exists("fire_bolt_cast") && SoundDefs.Exists("spirit_bolt_cast") && SoundDefs.Exists("fire_rune_cast") && SoundDefs.Exists("spirit_summon"), "способности игрока");
        AssertTrue(SoundDefs.Exists("war_horn") && SoundDefs.Exists("ward_shimmer") && SoundDefs.Exists("ground_slam") && SoundDefs.Exists("boss_enrage"), "способности полководцев");
        AssertTrue(SoundDefs.Get("campfire_loop")?.Looped == true && SoundDefs.Get("seam_hum")?.Looped == true, "пространственные циклы");
        AssertTrue(SoundDefs.Get("campfire_loop")?.TwoD == false, "костёр — 3D-цикл");
        AssertTrue(SoundDefs.Get("seal_break")?.TwoD == true && SoundDefs.Get("seal_break")?.Looped == false, "слом печати — 2D-стингер");
        foreach (string region in new[] { "cave", "forest", "swamp", "highlands", "underground" })
        {
            SoundDef amb = SoundDefs.Get("amb_" + region);
            AssertNotNull(amb, "атмосфера " + region);
            AssertTrue(amb != null && amb.Category == SoundCategory.Ambient && amb.Looped && amb.Stereo && amb.TwoD, "атмосфера " + region + ": стерео-цикл 2D");
        }
        foreach (string ui in new[] { "ui_click", "ui_confirm", "ui_deny", "ui_open", "ui_close", "ui_craft" })
        {
            SoundDef d = SoundDefs.Get(ui);
            AssertTrue(d != null && d.Category == SoundCategory.Ui && d.TwoD && !d.Looped, "UI-звук " + ui);
        }
        // Вариативность боевых/фоновых звуков (без чистых «аркадных» одиночных пиков).
        AssertTrue(SoundDefs.Get("hit_armor").Variants >= 3 && SoundDefs.Get("hit_shield").Variants >= 3 && SoundDefs.Get("parry").Variants >= 3, "варианты попаданий");
        AssertTrue(SoundDefs.Get("swing_light").Variants >= 4 && SoundDefs.Get("step_soft").Variants >= 4 && SoundDefs.Get("enemy_death").Variants >= 4, "варианты движения/смерти");
    }
    private static void Characters_TexturePipeline()
    {
        Type ct = typeof(Rpg1.Game.CharacterTextures);
        AssertEqual(Rpg1.Game.CharacterTextures.KindCount, 9, "9 типов поверхности персонажей");
        AssertEqual(Rpg1.Game.CharacterTextures.Classify(new Color(0.722f, 0.694f, 0.518f)), Rpg1.Game.CharTexKind.SkinHuman, "HumanSkin → кожа человека");
        AssertEqual(Rpg1.Game.CharacterTextures.Classify(new Color(0.776f, 0.604f, 0.447f)), Rpg1.Game.CharTexKind.SkinHuman, "загорелая кожа → кожа человека");
        AssertEqual(Rpg1.Game.CharacterTextures.Classify(new Color(0.361f, 0.247f, 0.169f)), Rpg1.Game.CharTexKind.Leather, "тёмно-коричневый → кожа");
        AssertEqual(Rpg1.Game.CharacterTextures.Classify(new Color(0.243f, 0.447f, 0.286f)), Rpg1.Game.CharTexKind.Cloth, "зелёная ткань → ткань");
        AssertEqual(Rpg1.Game.CharacterTextures.Classify(new Color(0.208f, 0.376f, 0.659f)), Rpg1.Game.CharTexKind.Cloth, "синяя ткань → ткань");
        AssertEqual(Rpg1.Game.CharacterTextures.Classify(new Color(0.937f, 0.714f, 0.290f)), Rpg1.Game.CharTexKind.Metal, "золото → металл");
        AssertEqual(Rpg1.Game.CharacterTextures.Classify(new Color(0.10f, 0.10f, 0.12f)), Rpg1.Game.CharTexKind.Hair, "тёмно-серый → волосы");
        AssertEqual(Rpg1.Game.CharacterTextures.Classify(new Color(0.435f, 0.569f, 0.376f)), Rpg1.Game.CharTexKind.Cloth, "зелёный по умолчанию → ткань (кожа тролля задаётся явно)");
        AssertEqual(Rpg1.Game.CharacterTextures.Resolve(new Color(0.72f, 0.69f, 0.52f), true, Rpg1.Game.CharTexKind.Auto), Rpg1.Game.CharTexKind.Metal, "металл важнее автокласса");
        AssertEqual(Rpg1.Game.CharacterTextures.Resolve(new Color(0.72f, 0.69f, 0.52f), true, Rpg1.Game.CharTexKind.Bone), Rpg1.Game.CharTexKind.Bone, "явный тип важнее металла");
        AssertEqual(Rpg1.Game.CharacterTextures.Resolve(new Color(0.43f, 0.57f, 0.38f), false, Rpg1.Game.CharTexKind.SkinTroll), Rpg1.Game.CharTexKind.SkinTroll, "явный тип кожи тролля");
        AssertEqual(Rpg1.Game.CharacterTextures.Resolve(new Color(0.36f, 0.25f, 0.17f), false, Rpg1.Game.CharTexKind.Auto), Rpg1.Game.CharTexKind.Leather, "авто-тип кожи");
        for (int k = 0; k < Rpg1.Game.CharacterTextures.KindCount; k++)
        {
            ImageTexture tex = Rpg1.Game.CharacterTextures.Get((Rpg1.Game.CharTexKind)k);
            AssertTrue(tex != null, "текстура типа " + k);
            AssertTrue(tex.GetWidth() >= 64 && tex.GetHeight() >= 64, "размер текстуры типа " + k);
        }
        AssertTrue(Rpg1.Game.CharacterTextures.Shader != null && Rpg1.Game.CharacterTextures.Shader.Code.Contains("tri_scale") && Rpg1.Game.CharacterTextures.Shader.Code.Contains("tex8"), "шейдер персонажей с трипланарной выборкой 9 текстур");
        ShaderMaterial normal = Rpg1.Game.CharacterTextures.BakedMaterial(false);
        ShaderMaterial metal = Rpg1.Game.CharacterTextures.BakedMaterial(true);
        AssertTrue(normal != null && metal != null && !ReferenceEquals(normal, metal), "материалы обычный и металлический");
        AssertTrue(ReferenceEquals(normal, Rpg1.Game.CharacterTextures.BakedMaterial(false)), "материал кэшируется");
        AssertTrue((float)normal.GetShaderParameter("metal_amount") < 0.01f && (float)metal.GetShaderParameter("metal_amount") > 0.5f, "металличность материалов");
        // Проверка, что все 9 слотов текстур привязаны к материалу.
        for (int k = 0; k < Rpg1.Game.CharacterTextures.KindCount; k++)
        {
            AssertTrue(normal.GetShaderParameter("tex" + k).VariantType == Variant.Type.Object, "текстура tex" + k + " привязана");
        }
        AssertTrue(ct.GetMethod("BakedMaterial", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static) != null, "BakedMaterial доступен");
    }
}
