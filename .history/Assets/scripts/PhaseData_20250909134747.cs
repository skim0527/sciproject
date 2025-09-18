using UnityEngine;

[System.Serializable]
public class PhaseData
{
    [Header("Enemy Settings")]
    public int enemyCount = 3;           // 이번 페이즈에 스폰할 적 수
    public float enemySpawnRate = 1.0f;  // 적 스폰 간격(초)

    [Header("Obstacle Settings")]
    public int upBigObstacleCount = 0;     // 위쪽 큰 장애물 개수
    public int downBigObstacleCount = 0;   // 아래쪽 큰 장애물 개수
    public int shortObstacleCount = 0;     // 짧은 장애물 개수
    public int missileObstacleCount = 0;   // 경고 후 발사되는 미사일 개수
    public float obstacleSpawnRate = 1.5f; // 장애물 스폰 간격(초)

    [Header("Item Settings")]
    public bool spawnManaItem = false;     // 페이즈 중 마나 아이템 한 번 스폰할지

    [Header("Environment Settings")]
    public float baseScrollSpeed = 5f;     // 배경/바닥 스크롤 속도(선택)
}
