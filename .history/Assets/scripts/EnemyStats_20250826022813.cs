using UnityEngine;
public class EnemyStats
{
    public int attack;
    public int health;
    public int level;

    public EnemyStats(int villageLevel, int level)
    {
        this.level = Mathf.Clamp(level, 1, 5);
        attack = 1 + (villageLevel - 1);
        health = 1 + (villageLevel - 1);
    }
}