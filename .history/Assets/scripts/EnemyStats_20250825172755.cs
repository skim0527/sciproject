using UnityEngine;

public class EnemyStats
{
    public int level; // 1~6
    public int attack;
    public int health;

    public EnemyStats(int villageLevel, int waveLevel)
    {
        // wave 기준 레벨 (최대 6)
        level = Mathf.Clamp(waveLevel, 1, 6);

        attack = 1 + (villageLevel - 1);
        health = 1 + (villageLevel - 1);
    }
}
