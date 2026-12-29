using System;

namespace Rpg1.Core;

/// <summary>Опыт, уровни и очки пассивок.</summary>
public static class Progression
{
    /// <summary>Потолок уровня: 50 (49 очков пассивок).</summary>
    public const int MaxLevel = 50;

    /// <summary>Сколько опыта нужно для перехода с уровня level на level+1 (прирост снижен: +2 за уровень).</summary>
    public static int XpToNext(int level) => 8 + 2 * (level - 1);

    /// <summary>Суммарный опыт, необходимый для достижения уровня level (с 1-го).</summary>
    public static int TotalXpForLevel(int level)
    {
        if (level <= 1) return 0;
        int sum = 0;
        for (int l = 1; l < level; l++) sum += XpToNext(l);
        return sum;
    }

    /// <summary>Сколько очков пассивок даётся на уровне (на 50 уровне — 49).</summary>
    public static int PointsForLevel(int level) => Math.Clamp(level - 1, 0, MaxLevel - 1);
}

public sealed class PlayerProgress
{
    public int Level { get; private set; } = 1;
    public int Xp { get; private set; }

    public int XpIntoLevel => Xp - Progression.TotalXpForLevel(Level);
    public int XpForNext => Level >= Progression.MaxLevel ? 0 : Progression.XpToNext(Level);
    public int TotalPoints => Progression.PointsForLevel(Level);
    public bool IsMaxLevel => Level >= Progression.MaxLevel;

    /// <summary>Начисляет опыт. Возвращает число полученных уровней.</summary>
    public int AddXp(int amount)
    {
        if (amount <= 0) return 0;
        Xp += amount;
        int gained = 0;
        while (Level < Progression.MaxLevel && Xp >= Progression.TotalXpForLevel(Level + 1))
        {
            Level++;
            gained++;
        }
        return gained;
    }

    public void Reset()
    {
        Level = 1;
        Xp = 0;
    }

    public void Restore(int level, int xp)
    {
        Level = Math.Clamp(level, 1, Progression.MaxLevel);
        Xp = Math.Max(0, Math.Min(xp, Progression.TotalXpForLevel(Progression.MaxLevel)));
    }
}
