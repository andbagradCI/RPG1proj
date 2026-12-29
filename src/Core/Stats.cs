using System;

namespace Rpg1.Core;

public enum StatType
{
    Endurance = 0,
    Strength = 1,
    Agility = 2,
    Dexterity = 3,
    Intellect = 4,
    Wisdom = 5,
}

public static class StatInfo
{
    public static readonly StatType[] Order =
    {
        StatType.Endurance,
        StatType.Strength,
        StatType.Agility,
        StatType.Dexterity,
        StatType.Intellect,
        StatType.Wisdom,
    };

    public static string RuName(StatType stat) => stat switch
    {
        StatType.Endurance => "Выносливость",
        StatType.Strength => "Сила",
        StatType.Agility => "Ловкость",
        StatType.Dexterity => "Сноровка",
        StatType.Intellect => "Интеллект",
        StatType.Wisdom => "Мудрость",
        _ => stat.ToString(),
    };

    public static string Description(StatType stat) => stat switch
    {
        StatType.Endurance => "+10 макс. здоровья за очко.",
        StatType.Strength => "+3% урона ближнего боя и +2 здоровья за очко.",
        StatType.Agility => "+2% скорости перемещения и +0.6% скорости атаки за очко.",
        StatType.Dexterity => "+2% скорости атаки за очко. Ветка открывает парирование и блок снарядов.",
        StatType.Intellect => "+5% силы магии за очко. «Анализ» — статичная информация о враге.",
        StatType.Wisdom => "+6 макс. Фокуса и +1.5% сопротивления магии за очко. «Предчувствие» — предсказание атак врага.",
        _ => "",
    };

    /// <summary>Цвет ветки в UI (hex).</summary>
    public static string ColorHex(StatType stat) => stat switch
    {
        StatType.Endurance => "#c0533f",
        StatType.Strength => "#d98c2b",
        StatType.Agility => "#7fb844",
        StatType.Dexterity => "#3fa7a3",
        StatType.Intellect => "#4f7fd9",
        StatType.Wisdom => "#9a62d0",
        _ => "#ffffff",
    };
}

public sealed class StatBlock
{
    private readonly int[] _values = new int[6];

    public int this[StatType stat]
    {
        get => _values[(int)stat];
        set => _values[(int)stat] = value;
    }

    public int Endurance => _values[(int)StatType.Endurance];
    public int Strength => _values[(int)StatType.Strength];
    public int Agility => _values[(int)StatType.Agility];
    public int Dexterity => _values[(int)StatType.Dexterity];
    public int Intellect => _values[(int)StatType.Intellect];
    public int Wisdom => _values[(int)StatType.Wisdom];

    public static StatBlock Base()
    {
        var s = new StatBlock();
        s[StatType.Endurance] = 5;
        s[StatType.Strength] = 5;
        s[StatType.Agility] = 5;
        s[StatType.Dexterity] = 5;
        s[StatType.Intellect] = 3;
        s[StatType.Wisdom] = 3;
        return s;
    }

    public StatBlock Clone()
    {
        var copy = new StatBlock();
        Array.Copy(_values, copy._values, _values.Length);
        return copy;
    }
}

/// <summary>Модификаторы, накопленные из дерева пассивок.</summary>
public sealed class Modifiers
{
    public double DamageTakenMult = 1.0;
    public double StaminaRegenMult = 1.0;
    public double HealingMult = 1.0;
    public double StaggerPowerMult = 1.0;
    public double GuardBreakBonus = 0.0;
    public double LowHpDamageBonus = 0.0;
    public double IntersectionLowHpDamageBonus = 0.0;
    public double MoveSpeedMult = 1.0;
    public double DodgeCooldownMult = 1.0;
    public double PostDodgeDamageBonus = 0.0;
    public double BlockStaminaMult = 1.0;
    public bool UnlockParry;
    public double ParryWindowBonus = 0.0;
    public bool UnlockProjectileBlock;
    public bool UnlockAnalysis;
    public double SpellDamageMult = 1.0;
    public double FocusMaxMult = 1.0;
    public double FocusMaxFlat = 0.0;
    public double MagicResistFlat = 0.0;
    public double MagicResistMult = 1.0;
    public bool UnlockTelegraph;
    public bool UnlockFireBolt;
    public bool UnlockSpiritBolt;
    public bool UnlockSpellMark;
    public double SpellMarkBonus = 0.20;
    public double SpellLifesteal = 0.0;
    public double InCombatRegen = 0.0;
    public double ParryDodgeCdRefund = 0.0;
    public double SpellDamageBonusAll = 0.0;
    public bool FullAnalysis;
    public double MaxHealthMult = 1.0;
    public double MaxStaminaMult = 1.0;
    public double FocusRegenMult = 1.0;
    public double AttackSpeedMult = 1.0;
    public double MeleeDamageMult = 1.0;
    public double CooldownMult = 1.0;
    public double AttackStaminaMult = 1.0;
    public double DodgeStaminaMult = 1.0;
    public double HealthRegen = 0.0;
    public double LifeStealMelee = 0.0;
    public double KillHeal = 0.0;
    public double KillStamina = 0.0;
    public double PetDamageMult = 1.0;
    public bool DevourUpgrade;
    public bool ShockwaveUpgrade;
    public bool FeralLeapUpgrade;
    public bool FlurryUpgrade;
    public bool FireRuneUpgrade;
    public bool SpiritGuardianUpgrade;
    // Сетовые бонусы экипировки (2/4/6 надетых вещей одного архетипа-редкости).
    public bool SetKnight2, SetKnight4, SetKnight6;
    public bool SetDuelist2, SetDuelist4, SetDuelist6;
    public bool SetRanger2, SetRanger4, SetRanger6;
    public bool SetMage2, SetMage4, SetMage6;
    public bool SetPriest2, SetPriest4, SetPriest6;
    public double SetKnightScale = 1.0;
    public double SetDuelistScale = 1.0;
    public double SetRangerScale = 1.0;
    public double SetMageScale = 1.0;
    public double SetPriestScale = 1.0;
}

public sealed class DerivedStats
{
    public StatBlock Stats { get; init; }
    public Modifiers Mods { get; init; }
    public int MaxHealth { get; init; }
    public double MaxStamina { get; init; }
    public double MaxFocus { get; init; }
    public double FocusRegen { get; init; }
    public double MeleeDamage { get; init; }
    public double MoveSpeed { get; init; }
    public double AttackSpeedMult { get; init; }
    public double SpellPower { get; init; }
    public double MagicResist { get; init; }

    public static DerivedStats Compute(StatBlock stats, Modifiers mods)
    {
        int maxHealth = (int)Math.Round((100 + 10 * stats.Endurance + 2 * stats.Strength) * mods.MaxHealthMult);
        double maxStamina = Balance.BaseStamina * mods.MaxStaminaMult;
        double maxFocus = Math.Round((Balance.FocusBase + Balance.FocusPerWisdom * stats.Wisdom + mods.FocusMaxFlat) * mods.FocusMaxMult, 1);
        double focusRegen = (Balance.FocusRegenBase + Balance.FocusRegenPerWisdom * stats.Wisdom) * mods.FocusRegenMult;
        double melee = Balance.BaseMeleeDamage * (1 + 0.03 * (stats.Strength - 5));
        double move = Balance.BaseMoveSpeed * (1 + 0.02 * (stats.Agility - 5)) * mods.MoveSpeedMult;
        double attackSpeed = (1 + 0.02 * (stats.Dexterity - 5) + 0.006 * (stats.Agility - 5)) * mods.AttackSpeedMult;
        double spellPower = 1 + 0.05 * (stats.Intellect - 3);
        double resist = 0.015 * stats.Wisdom * mods.MagicResistMult + mods.MagicResistFlat;
        resist = Math.Clamp(resist, 0.0, 0.75);

        return new DerivedStats
        {
            Stats = stats,
            Mods = mods,
            MaxHealth = maxHealth,
            MaxStamina = maxStamina,
            MaxFocus = maxFocus,
            FocusRegen = Math.Round(focusRegen, 2),
            MeleeDamage = Math.Round(melee, 2),
            MoveSpeed = Math.Round(move, 3),
            AttackSpeedMult = Math.Round(attackSpeed, 3),
            SpellPower = Math.Round(spellPower, 3),
            MagicResist = Math.Round(resist, 3),
        };
    }
}
