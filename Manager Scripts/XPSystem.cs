using UnityEngine;

public static class XPSystem 
{
    // Configurable curve values
    private const int MaxLevel = 100;
    private const float TotalXPToMax = 2_000_000f;
    private const float CurvePower = 2.2f;

    // World/enemy scaling
    private const int TotalWorlds = 12;
    private const float MinEnemyXP = 50f;
    private const float MaxEnemyXP = 300f;

    /// <summary>Returns total XP needed to reach a given level.</summary>
    public static float GetTotalXPForLevel(int level)
    {
        if (level <= 1) return 0f;
        if (level >= MaxLevel) return TotalXPToMax;

        float t = level / (float)MaxLevel;
        return Mathf.RoundToInt(TotalXPToMax * Mathf.Pow(t, CurvePower));
    }

    /// <summary>Returns XP required to go from level N to N+1.</summary>
    public static int GetXPRequiredForNextLevel(int currentLevel)
    {
        if (currentLevel >= MaxLevel) return 0;

        float currentXP = GetTotalXPForLevel(currentLevel);
        float nextXP = GetTotalXPForLevel(currentLevel + 1);
        return Mathf.RoundToInt(nextXP - currentXP);
    }

    /// <summary>Returns XP value for an enemy based on its world and level (1-indexed).</summary>
    public static int GetEnemyXPReward(int worldIndex)
    {
        float t = Mathf.Clamp01((worldIndex - 1f) / (TotalWorlds - 1));
        float xp = Mathf.Lerp(MinEnemyXP, MaxEnemyXP, t);
        return Mathf.RoundToInt(xp);
    }

    /// <summary>Returns the current level based on total XP accumulated.</summary>
    public static int GetLevelFromXP(float totalXP)
    {
        for (int level = 1; level < MaxLevel; level++)
        {
            if (totalXP < GetTotalXPForLevel(level + 1))
                return level;
        }
        return MaxLevel;
    }

    /// <summary>Returns how far through the current level you are (0-1 range).</summary>
    public static float GetLevelProgressFraction(float totalXP)
    {
        int level = GetLevelFromXP(totalXP);
        float current = GetTotalXPForLevel(level);
        float next = GetTotalXPForLevel(level + 1);
        return (totalXP - current) / (next - current);
    }
}
