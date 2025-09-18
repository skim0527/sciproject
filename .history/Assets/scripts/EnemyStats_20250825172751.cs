using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int waveLevel = 1;
    private EnemyStats stats;

    void Start()
    {
        stats = new EnemyStats(GameData.Instance.villageLevel, waveLevel);
        Debug.Log($"적 Lv.{stats.level}, 공격력 {stats.attack}, 체력 {stats.health}");
    }
}
