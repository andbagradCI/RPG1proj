using System;

namespace Rpg1.Core;

public enum AttackDirection
{
    Left = 0,
    Right = 1,
    Overhead = 2,
    Thrust = 3,
}

public static class AttackDirectionInfo
{
    public static readonly AttackDirection[] All =
    {
        AttackDirection.Left,
        AttackDirection.Right,
        AttackDirection.Overhead,
        AttackDirection.Thrust,
    };

    public static string RuName(AttackDirection dir) => dir switch
    {
        AttackDirection.Left => "Слева",
        AttackDirection.Right => "Справа",
        AttackDirection.Overhead => "Сверху",
        AttackDirection.Thrust => "Укол",
        _ => dir.ToString(),
    };
}

/// <summary>Выбор направления атаки/блока по недавнему движению мыши.</summary>
public static class DirectionResolver
{
    public const float MinFlickPixels = 4f;

    /// <summary>
    /// Определяет направление по суммарному смещению мыши за короткое окно.
    /// Возвращает false, если смещение слишком мало (направление нужно оставить прежним).
    /// </summary>
    public static bool TryResolve(float dx, float dy, out AttackDirection direction, float minFlick = MinFlickPixels)
    {
        direction = AttackDirection.Thrust;
        if (MathF.Abs(dx) < minFlick && MathF.Abs(dy) < minFlick) return false;
        if (MathF.Abs(dx) >= MathF.Abs(dy))
        {
            direction = dx > 0 ? AttackDirection.Right : AttackDirection.Left;
        }
        else
        {
            direction = dy < 0 ? AttackDirection.Overhead : AttackDirection.Thrust;
        }
        return true;
    }
}

public enum MeleeOutcome
{
    Hit,
    Blocked,
    Parried,
    GuardBroken,
}

public sealed class DefenderState
{
    public bool IsBlocking;
    public AttackDirection BlockDirection;
    public bool ParryUnlocked;
    public double TimeBlocking; // сколько длится текущий блок
    public double ParryWindow;
    public double Stamina;
    public double BlockStaminaMult = 1.0;
    public double GuardBreakDamageMult = 1.0; // например, «Сокрушитель» у атакующего
    public bool ProjectileBlockUnlocked; // нода «Отражение»
}

public sealed class MeleeResolution
{
    public MeleeOutcome Outcome;
    public double Damage;
    public double DefenderStaminaDelta;
    public double DefenderStagger;
    public double AttackerStagger;
    public double AttackerStaminaDelta;
    public bool DefenderGuardBroken;
}

public static class CombatResolver
{
    /// <summary>Исход направленной атаки ближнего боя по защитнику.</summary>
    public static MeleeResolution ResolveMelee(AttackDirection attackDir, double rawDamage, DefenderState defender)
    {
        var result = new MeleeResolution();

        if (defender == null || !defender.IsBlocking)
        {
            result.Outcome = MeleeOutcome.Hit;
            result.Damage = rawDamage;
            result.DefenderStagger = Balance.HitReactionStagger;
            return result;
        }

        if (defender.BlockDirection != attackDir)
        {
            // Неверное направление блока — пробитие.
            result.Outcome = MeleeOutcome.GuardBroken;
            result.Damage = rawDamage * defender.GuardBreakDamageMult;
            result.DefenderStaminaDelta = -Balance.WrongBlockStaminaPenalty;
            result.DefenderStagger = Balance.GuardBreakStagger;
            result.DefenderGuardBroken = true;
            return result;
        }

        // Совпадающее направление: парирование, если открыто и тайминг верный.
        if (defender.ParryUnlocked && defender.TimeBlocking <= defender.ParryWindow)
        {
            result.Outcome = MeleeOutcome.Parried;
            result.Damage = 0;
            result.DefenderStaminaDelta = Balance.ParryStaminaGain;
            result.AttackerStagger = Balance.ParryStagger;
            return result;
        }

        double blockCost = Balance.BlockHitStamina * defender.BlockStaminaMult;
        if (defender.Stamina >= blockCost)
        {
            result.Outcome = MeleeOutcome.Blocked;
            result.Damage = 0;
            result.DefenderStaminaDelta = -blockCost;
            return result;
        }

        // Выносливости не хватило на блок — пробитие с половинным уроном.
        result.Outcome = MeleeOutcome.GuardBroken;
        result.Damage = rawDamage * Balance.GuardBreakHalfDamage;
        result.DefenderStaminaDelta = -defender.Stamina;
        result.DefenderStagger = Balance.PlayerGuardBreakStagger;
        result.DefenderGuardBroken = true;
        return result;
    }

    /// <summary>Исход попадания снаряда (стрела, сеть, магия врага) по игроку.</summary>
    public static MeleeResolution ResolveProjectile(AttackDirection projectileDir, double rawDamage, DefenderState defender)
    {
        var result = new MeleeResolution();
        if (defender != null && defender.IsBlocking && defender.ProjectileBlockUnlocked && defender.BlockDirection == projectileDir)
        {
            result.Outcome = MeleeOutcome.Blocked;
            result.Damage = 0;
            result.DefenderStaminaDelta = -Balance.BlockProjectileStamina * defender.BlockStaminaMult;
            return result;
        }

        result.Outcome = MeleeOutcome.Hit;
        result.Damage = rawDamage;
        result.DefenderStagger = 0;
        return result;
    }
}
