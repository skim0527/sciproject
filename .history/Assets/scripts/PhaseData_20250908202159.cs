using UnityEngine;

[System.Serializable]
public class PhaseData
{
    [Header("Enemy Settings")]
    public int enemyCount = 5;       // 적 스폰 개수
    public float enemySpawnRate = 1f;

    [Header("Obstacle Settings")]
    public int upBigObstacleCount = 0;     // 위쪽 큰 장애물
    public int downBigObstacleCount = 0;   // 아래쪽 큰 장애물
    public int shortObstacleCount = 0;     // 짧은 장애물
    public int missileObstacleCount = 0;   // 경고 후 발사되는 미사일
    public float obstacleSpawnRate = 2f;

    [Header("Item Settings")]
    public bool spawnManaItem = false;     // 마나 아이템 스폰 여부

    [Header("Environment Settings")]
    public float baseScrollSpeed = 5f;     // 배경/바닥 스크롤 속도
}
