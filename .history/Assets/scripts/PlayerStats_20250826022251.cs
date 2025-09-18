public class PlayerStats
{
    public int attack;
    public int health;

    public PlayerStats(int type, int level)
    {
        // 타입별 기본값
        int baseAtk = 1, baseHp = 2;
        switch (type)
        {
            case 1: baseAtk = 1; baseHp = 2; break;
            case 2: baseAtk = 2; baseHp = 1; break;
            case 3: baseAtk = 3; baseHp = 3; break;
            case 4: baseAtk = 4; baseHp = 2; break;
            case 5: baseAtk = 4; baseHp = 5; break;
        }

        // 레벨 보정 (레벨-1 만큼 +1)
        attack = baseAtk + (level - 1);
        health = baseHp + (level - 1);
    }
}