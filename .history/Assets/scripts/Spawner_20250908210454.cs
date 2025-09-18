using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour
{
    [Header("Missile Settings")]
    public Transform[] missileSpawnPoints; 
    // 0=위, 1=위중간, 2=중, 3=아래중간, 4=아래
    public GameObject warningPrefab;
    public GameObject missilePrefab;

    [Header("Enemy Settings")]
    public GameObject[] enemyPrefabs;
    public Transform enemySpawnPoint;   // 적은 하나의 지정 위치에서만

    [Header("Obstacle Prefabs")]
    public GameObject upBigObstaclePrefab;
    public GameObject downBigObstaclePrefab;
    public GameObject shortObstaclePrefab;

    [Header("Obstacle Spawn Points")]
    public Transform[] upBigSpawnPoints;    // 위쪽 큰 장애물 2곳
    public Transform[] downBigSpawnPoints;  // 아래쪽 큰 장애물 2곳
    public Transform shortObstacleSpawnPoint; // 짧은 장애물 1곳

    [Header("Item Settings")]
    public GameObject manaItemPrefab;
    public Transform[] itemSpawnPoints;
    private int lastPhase = -1;

    void Update()
    {
        if (GameData.Instance == null) return;

        int phase = GameData.Instance.currentPhase;

        if (phase != lastPhase)
        {
            SpawnPhase();
            lastPhase = phase;
        }
    }

    // ---------- Enemy ----------
    private void SpawnEnemy(float delay)
    {
        if (enemySpawnPoint == null || enemyPrefabs.Length == 0) return;

        // 랜덤 적 타입 (0~6 중 하나)
        int enemyIdx = Random.Range(0, enemyPrefabs.Length);
        GameObject prefab = enemyPrefabs[enemyIdx];

        Instantiate(prefab, enemySpawnPoint.position, Quaternion.identity);
    }

    // ---------- Obstacles ----------
    private void SpawnUpBigObstacle()
    {
        if (upBigSpawnPoints.Length == 0 || upBigObstaclePrefab == null) return;
        int idx = Random.Range(0, upBigSpawnPoints.Length);
        Instantiate(upBigObstaclePrefab, upBigSpawnPoints[idx].position, Quaternion.identity);
    }

    private void SpawnDownBigObstacle()
    {
        if (downBigSpawnPoints.Length == 0 || downBigObstaclePrefab == null) return;
        int idx = Random.Range(0, downBigSpawnPoints.Length);
        Instantiate(downBigObstaclePrefab, downBigSpawnPoints[idx].position, Quaternion.identity);
    }

    private void SpawnShortObstacle()
    {
        if (shortObstacleSpawnPoint == null || shortObstaclePrefab == null) return;
        Instantiate(shortObstaclePrefab, shortObstacleSpawnPoint.position, Quaternion.identity);
    }

    // ---------- Mana Item ----------
    private void SpawnManaItem()
    {
        if (itemSpawnPoints.Length == 0 || manaItemPrefab == null) return;
        int idx = Random.Range(0, itemSpawnPoints.Length);
        Instantiate(manaItemPrefab, itemSpawnPoints[idx].position, Quaternion.identity);
    }

    // ---------- Phase ----------
    public void SpawnPhase()
    {
        PhaseData phase = GameData.Instance.GetPhaseForSpawner();
        if (phase == null) return;
        // ✅ Enemy
        for (int i = 0; i < phase.enemyCount; i++)
            SpawnEnemy(phase.enemySpawnRate);
        // UpBig 장애물
        for (int i = 0; i < phase.upBigObstacleCount; i++)
        {
            int idx = Random.Range(0, upBigSpawnPoints.Length);
            Instantiate(upBigObstaclePrefab, upBigSpawnPoints[idx].position, Quaternion.identity);
        }
        // DownBig 장애물
        for (int i = 0; i < phase.downBigObstacleCount; i++)
        {
            int idx = Random.Range(0, downBigSpawnPoints.Length);
            Instantiate(downBigObstaclePrefab, downBigSpawnPoints[idx].position, Quaternion.identity);
        }
        // Short 장애물
        for (int i = 0; i < phase.shortObstacleCount; i++)
        {
            Instantiate(shortObstaclePrefab, shortObstacleSpawnPoint.position, Quaternion.identity);
        }
        for (int i = 0; i < phase.downBigObstacleCount; i++)
            SpawnDownBigObstacle();
        for (int i = 0; i < phase.shortObstacleCount; i++)
            SpawnShortObstacle();
        // ✅ Missiles
        for (int i = 0; i < phase.missileObstacleCount; i++)
            StartCoroutine(SpawnMissileWithWarning());
        // ✅ Mana Item
        if (phase.spawnManaItem)
            SpawnManaItem();
    }

    private IEnumerator SpawnMissileWithWarning()
    {
        if (missileSpawnPoints.Length == 0 || missilePrefab == null || warningPrefab == null)
            yield break;

        int idx = Random.Range(0, missileSpawnPoints.Length);
        Transform spawnPoint = missileSpawnPoints[idx];

        // 경고 이펙트 먼저
        GameObject warn = Instantiate(warningPrefab, spawnPoint.position, Quaternion.identity);

        yield return new WaitForSeconds(2f); // 2초 대기 후 발사

        Destroy(warn);

        // 미사일 발사
        GameObject missile = Instantiate(missilePrefab, spawnPoint.position, Quaternion.identity);
        Rigidbody2D rb = missile.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = Vector2.left * 10f; // 속도 Inspector에서 조절 가능
    }
}
