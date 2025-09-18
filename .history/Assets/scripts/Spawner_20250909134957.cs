// Spawner.cs (완성본)
using UnityEngine;
using System.Collections;
using System.Linq;

public class Spawner : MonoBehaviour
{
    [Header("Enemy")]
    public GameObject[] enemyPrefabs;          // 7개(지금은 2개만 채워도 OK)
    public Transform enemySpawnPoint;          // 적은 한 위치에서만

    [Header("Obstacles")]
    public GameObject upBigObstaclePrefab;
    public GameObject downBigObstaclePrefab;
    public GameObject shortObstaclePrefab;

    public Transform[] upBigSpawnPoints;       // 2개
    public Transform[] downBigSpawnPoints;     // 2개
    public Transform shortObstacleSpawnPoint;  // 1개

    [Header("Items")]
    public GameObject manaItemPrefab;
    public Transform[] itemSpawnPoints;        // 5개

    [Header("Missile")]
    public Transform[] missileSpawnPoints;     // 5개 (위~아래)
    public GameObject warningPrefab;
    public GameObject missilePrefab;
    public float missileSpeed = 10f;
    public float warningTime = 2f;

    private int lastPhase = -1;
    private Coroutine playRoutine;

    void Update()
    {
        if (GameData.Instance == null) return;

        int phase = GameData.Instance.currentPhase;
        if (phase != lastPhase)
        {
            lastPhase = phase;
            if (playRoutine != null) StopCoroutine(playRoutine);
            playRoutine = StartCoroutine(PlayPhase(GameData.Instance.GetPhaseForSpawner()));
        }
    }

    private IEnumerator PlayPhase(PhaseData phase)
    {
        if (phase == null) yield break;

        // 적
        for (int i = 0; i < phase.enemyCount; i++)
        {
            if (enemyPrefabs.Length > 0 && enemySpawnPoint != null)
            {
                int idx = Random.Range(0, enemyPrefabs.Length);
                Instantiate(enemyPrefabs[idx], enemySpawnPoint.position, Quaternion.identity);
            }
            yield return new WaitForSeconds(phase.enemySpawnRate);
        }

        // 장애물들
        for (int i = 0; i < phase.upBigObstacleCount; i++)
        {
            if (upBigObstaclePrefab && upBigSpawnPoints.Length > 0)
                Instantiate(upBigObstaclePrefab, upBigSpawnPoints[Random.Range(0, upBigSpawnPoints.Length)].position, Quaternion.identity);
            yield return new WaitForSeconds(phase.obstacleSpawnRate);
        }
        for (int i = 0; i < phase.downBigObstacleCount; i++)
        {
            if (downBigObstaclePrefab && downBigSpawnPoints.Length > 0)
                Instantiate(downBigObstaclePrefab, downBigSpawnPoints[Random.Range(0, downBigSpawnPoints.Length)].position, Quaternion.identity);
            yield return new WaitForSeconds(phase.obstacleSpawnRate);
        }
        for (int i = 0; i < phase.shortObstacleCount; i++)
        {
            if (shortObstaclePrefab && shortObstacleSpawnPoint)
                Instantiate(shortObstaclePrefab, shortObstacleSpawnPoint.position, Quaternion.identity);
            yield return new WaitForSeconds(phase.obstacleSpawnRate);
        }

        // 미사일
        for (int i = 0; i < phase.missileObstacleCount; i++)
        {
            int idx = Random.Range(0, missileSpawnPoints.Length);
            StartCoroutine(SpawnMissileWithWarning(idx, 1));
            yield return new WaitForSeconds(phase.obstacleSpawnRate);
        }

        // 마나
        if (phase.spawnManaItem && manaItemPrefab && itemSpawnPoints.Length > 0)
        {
            var sp = itemSpawnPoints[Random.Range(0, itemSpawnPoints.Length)];
            Instantiate(manaItemPrefab, sp.position, Quaternion.identity);
        }
    }




    private IEnumerator SpawnMissileWithWarning(int spawnIndex, int count)
    {
        if (missilePrefab == null || warningPrefab == null || missileSpawnPoints.Length == 0) yield break;

        var sp = missileSpawnPoints[Mathf.Clamp(spawnIndex, 0, missileSpawnPoints.Length - 1)];

        // 경고
        var warn = Instantiate(warningPrefab, sp.position, Quaternion.identity);
        yield return new WaitForSeconds(warningTime);
        if (warn) Destroy(warn);

        // 연속 발사 (count개)
        for (int i = 0; i < count; i++)
        {
            var missile = Instantiate(missilePrefab, sp.position, Quaternion.identity);
            var rb = missile.GetComponent<Rigidbody2D>();
            if (rb) rb.linearVelocity = Vector2.left * missileSpeed;

            // 연속 간격이 필요하면 아래 시간 조절
            if (i < count - 1) yield return new WaitForSeconds(0.2f);
        }
    }
}
