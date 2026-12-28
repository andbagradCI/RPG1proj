namespace Rpg1.Core;

/// <summary>Стартовые числовые константы боя. Тюнятся здесь и фиксируются в docs/COMBAT.md.</summary>
public static class Balance
{
    // Стамина
    public const double BaseStamina = 100;
    public const double StaminaRegenPerSec = 18;
    public const double StaminaRegenDelay = 0.8;
    public const double AttackStaminaCost = 10;
    public const double BlockHitStamina = 14;
    public const double BlockProjectileStamina = 8;
    public const double WrongBlockStaminaPenalty = 20;
    public const double DodgeStaminaCost = 20;

    // Атака ближнего боя (длительности фаз при скорости атаки 1.0)
    public const double AttackWindup = 0.32;
    public const double AttackActive = 0.12;
    public const double AttackRecovery = 0.38;
    public const double PlayerMeleeRange = 2.6;
    public const double PlayerMeleeHalfAngleDeg = 65;

    // Блок и парирование
    public const double MoveSpeedBlockMult = 0.55;
    public const double ParryWindowBase = 0.22;
    public const double ParryStaminaGain = 10;
    public const double ParryStagger = 1.8;
    public const double GuardBreakStagger = 1.3;
    public const double GuardBreakHalfDamage = 0.5;
    public const double EnemyGuardBreakStagger = 1.5;
    public const double EnemyBlockHitStamina = 20;
    public const double PlayerGuardBreakStagger = 1.2;

    // Рывок
    public const double DodgeCooldown = 8.0;
    public const double DodgeDuration = 0.32;
    public const double DodgeSpeed = 14.0;
    public const double DodgeIFrames = 0.25;

    // HP / Фокус / магия
    public const double FocusBase = 30;
    public const double FocusPerWisdom = 6;
    public const double FocusRegenBase = 6;
    public const double FocusRegenPerWisdom = 0.3;
    public const double BaseMeleeDamage = 22;
    public const double BaseMoveSpeed = 5.2;

    // Снаряды
    public const double PlayerProjectileRadius = 0.5;
    public const double EnemyProjectileRadius = 0.6;

    // Прочее
    public const double HitReactionStagger = 0.25;
    public const double MarkDuration = 5.0;
    public const double PostDodgeWindow = 2.0;
    public const double LowHpThreshold = 0.40;
    public const double IntersectionLowHpThreshold = 0.50;
    public const double ParryIFramesNo = 0; // placeholder for clarity
}
