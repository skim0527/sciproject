using UnityEngine;

public class StatsManager
{
    // 기본 Player 데이터
    private static readonly int[] baseAtk   = { 0, 1, 2, 2, 3, 4 };
    private static readonly int[] baseHp    = { 0, 1, 1, 2, 2, 3 };
    private static readonly int[] manaCost  = { 0, 1, 2, 3, 4, 5 };

    // ---- Player ----
    public static PlayerStats GetPlayerStats(int type, int playerLevel)
    {
        if (type < 1 || type > 5) return null;
        if (playerLevel <= 0) playerLevel = 1;

        // ✅ 곱셈으로 변경
        int atk = baseAtk[type] * playerLevel;
        int hp  = baseHp[type]  * playerLevel;
        int cost = manaCost[type];

        return new PlayerStats(type, playerLevel, atk, hp, cost);
    }

    // ---- Enemy ----
    public static EnemyStats GetEnemyStats(int enemyLevel, int villageLevel, int wave)
    {
        if (enemyLevel <= 0) enemyLevel = 1;
        if (enemyLevel > 5) enemyLevel = 5;

        int atk = 1 + (enemyLevel - 1) + (villageLevel - 1) + (wave - 1);
        int hp  = 1 + (enemyLevel - 1) + (villageLevel - 1) + (wave - 1);

        return new EnemyStats(enemyLevel, atk, hp);
    }

    // ---- Mana ----
    public static int GetManaMax(int upgradeLevel)
    {
        return Mathf.Clamp(20 + upgradeLevel * 5, 20, 100);
    }
}
