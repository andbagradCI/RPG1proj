using System.Collections.Generic;
using System.Linq;

namespace Rpg1.Core;

public enum AbilityKind
{
    Projectile,
    Devour,
    SelfAoE,
    Leap,
    Flurry,
    Rune,
    Summon,
}

public sealed class AbilityDef
{
    public string Id { get; init; }
    public string Name { get; init; }
    public string Description { get; init; }
    public string KeyHint { get; init; }
    public double FocusCost { get; init; }
    public double Cooldown { get; init; }
    public AbilityKind Kind { get; init; }
    public double BaseDamage { get; init; }
    public double ProjectileSpeed { get; init; }
    public string ColorHex { get; init; } = "#ffffff";
}

/// <summary>Активные способности: Q/E (магия веток) и R (финалы направлений).</summary>
public static class AbilityDefs
{
    public static readonly AbilityDef FireBolt = new()
    {
        Id = "fire_bolt", Name = "Огненный снаряд", KeyHint = "Q",
        Description = "Дальний магический выстрел. 15 Фокуса, КД 1.2 с.",
        FocusCost = 15, Cooldown = 1.2, Kind = AbilityKind.Projectile, BaseDamage = 18, ProjectileSpeed = 18,
        ColorHex = "#ff8a3d",
    };

    public static readonly AbilityDef SpiritBolt = new()
    {
        Id = "spirit_bolt", Name = "Дух-стрела", KeyHint = "E",
        Description = "Дальний магический выстрел, замедляет цель на 25% (2 с). 12 Фокуса, КД 1.5 с.",
        FocusCost = 12, Cooldown = 1.5, Kind = AbilityKind.Projectile, BaseDamage = 12, ProjectileSpeed = 16,
        ColorHex = "#6fe3d0",
    };

    public static readonly AbilityDef Devour = new()
    {
        Id = "devour", Name = "Пожирание живьём", KeyHint = "R",
        Description = "Укус-захват в радиусе 2.5 м: добивает оглушённых или раненых (<30% HP) врагов и лечит 30 HP; иначе 35 урона и +10 HP.",
        FocusCost = 15, Cooldown = 14, Kind = AbilityKind.Devour, BaseDamage = 35, ColorHex = "#e05a4f",
    };

    public static readonly AbilityDef Shockwave = new()
    {
        Id = "shockwave", Name = "Удар с шоквейвом", KeyHint = "R",
        Description = "Удар по земле: 1.5× урона по площади 4.5 м перед собой, оглушение 1.5 с. 20 Фокуса, КД 10 с.",
        FocusCost = 20, Cooldown = 10, Kind = AbilityKind.SelfAoE, BaseDamage = 1.5, ColorHex = "#ffb347",
    };

    public static readonly AbilityDef FeralLeap = new()
    {
        Id = "feral_leap", Name = "Звериный прыжок", KeyHint = "R",
        Description = "Прыжок до 8 м к цели или вперёд; при приземлении 1.2× урона по радиусу 3 м и оглушение 1.2 с. 15 Фокуса, КД 10 с.",
        FocusCost = 15, Cooldown = 10, Kind = AbilityKind.Leap, BaseDamage = 1.2, ColorHex = "#7fb844",
    };

    public static readonly AbilityDef Flurry = new()
    {
        Id = "flurry", Name = "Вихрь ударов", KeyHint = "R",
        Description = "6 быстрых ударов за 1.2 с по всем врагам в радиусе 3 м (по 0.45× урона за удар). 20 Фокуса, КД 12 с.",
        FocusCost = 20, Cooldown = 12, Kind = AbilityKind.Flurry, BaseDamage = 0.45, ColorHex = "#3fa7a3",
    };

    public static readonly AbilityDef FireRune = new()
    {
        Id = "fire_rune", Name = "Огненная руна", KeyHint = "R",
        Description = "Метательная руна: взрыв 45× силу магии по радиусу 4.5 м + горение 5 урона/с на 4 с. 30 Фокуса, КД 14 с.",
        FocusCost = 30, Cooldown = 14, Kind = AbilityKind.Rune, BaseDamage = 45, ColorHex = "#ff7a2f",
    };

    public static readonly AbilityDef SpiritGuardian = new()
    {
        Id = "spirit_guardian", Name = "Дух-хранитель", KeyHint = "R",
        Description = "Призывает духа-волка на 15 с: атакует ближайшего врага (10 урона раз в 1.2 с). 30 Фокуса, КД 20 с.",
        FocusCost = 30, Cooldown = 20, Kind = AbilityKind.Summon, BaseDamage = 10, ColorHex = "#8fe0c8",
    };

    public static readonly AbilityDef[] All =
    {
        FireBolt, SpiritBolt, Devour, Shockwave, FeralLeap, Flurry, FireRune, SpiritGuardian,
    };

    private static readonly Dictionary<string, AbilityDef> ById = All.ToDictionary(a => a.Id);
    public static AbilityDef Get(string id) => ById[id];
}
