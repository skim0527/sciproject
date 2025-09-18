using UnityEngine;

[System.Serializable]
public class PhaseData
{
    [Header("Enemy Settings")]
    public int enemyCount = 5;
    public float enemySpawnRate = 1f;

    [Header("Obstacle Settings")]
    public int normalObstacleCount = 3;   // 그냥 나오는 장애물
    public int missileObstacleCount = 1;  // 경고 후 발사되는 미사일 개수
    public float obstacleSpawnRate = 2f;

    [Header("Item Settings")]
    public bool spawnManaItem = false;

    [Header("Environment Settings")]
    public float baseScrollSpeed = 5f;
}
