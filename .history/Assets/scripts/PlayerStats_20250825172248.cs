using UnityEngine;

[System.Serializable]
public class PlayerStats
{
    public int type; // 1~5
    public int level; // 1~3
    public int attack;
    public int health;

    public PlayerStats(int type, int level)
    {
        this.type = type;
        this.level = level;
        SetBaseStats();
    }

    void SetBaseStats()
    {
        // 타입별 기본값
        switch (type)
        {
            case 1: attack = 1; health = 2; break;
            case 2: attack = 2; health = 1; break;
            case 3: attack = 3; health = 3; break;
            case 4: attack = 4; health = 2; break;
            case 5: attack = 4; health = 5; break;
        }

        // 레벨-1 만큼 보너스 (렙업 시 공격/체력 +1씩)
        attack += (level - 1);
        health += (level - 1);
    }
}
