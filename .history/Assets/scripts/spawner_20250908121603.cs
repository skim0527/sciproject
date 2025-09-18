using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour
{
    [Header("Missile Settings")]
    public Transform[] missileSpawnPoints; 
    // 0=위, 1=위중간, 2=중, 3=아래중간, 4=아래
    public GameObject warningPrefab;
    public GameObject missilePrefab;

    [Header("Spawn Points")]
    public Transform[] enemySpawnPoints;    // 적 스폰 위치
    public Transform[] obstacleSpawnPoints; // 장애물 스폰 위치
    public Transform[] itemSpawnPoints;     // 아이템 스폰 위치

    [Header("Prefabs")]
    public GameObject enemyPrefab;
    public GameObject obstaclePrefab;
    public GameObject manaItemPrefab;

    private void SpawnEnemy(float delay)
    {
        if (enemySpawnPoints.Length == 0 || enemyPrefab == null) return;

        int idx = Random.Range(0, enemySpawnPoints.Length);
        Transform sp = enemySpawnPoints[idx];
        Instantiate(enemyPrefab, sp.position, Quaternion.identity);
    }

    private void SpawnObstacle(float delay)
    {
        if (obstacleSpawnPoints.Length == 0 || obstaclePrefab == null) return;

        int idx = Random.Range(0, obstacleSpawnPoints.Length);
        Transform sp = obstacleSpawnPoints[idx];
        Instantiate(obstaclePrefab, sp.position, Quaternion.identity);
    }

    private void SpawnManaItem()
    {
        if (itemSpawnPoints.Length == 0 || manaItemPrefab == null) return;

        int idx = Random.Range(0, itemSpawnPoints.Length);
        Transform sp = itemSpawnPoints[idx];
        Instantiate(manaItemPrefab, sp.position, Quaternion.identity);
    }

    public void SpawnPhase()
    {
        PhaseData phase = GameData.Instance.GetPhaseForSpawner();
        if (phase == null) return;

        // 적 스폰
        for (int i = 0; i < phase.enemyCount; i++)
            SpawnEnemy(phase.enemySpawnRate);

        // 일반 장애물
        for (int i = 0; i < phase.normalObstacleCount; i++)
            SpawnObstacle(phase.obstacleSpawnRate);

        // 미사일 장애물
        for (int i = 0; i < phase.missileObstacleCount; i++)
            StartCoroutine(SpawnMissileWithWarning());

        // 아이템
        if (phase.spawnManaItem)
            SpawnManaItem();
    }

    private IEnumerator SpawnMissileWithWarning()
    {
        if (missileSpawnPoints.Length == 0 || missilePrefab == null || warningPrefab == null)
            yield break;

        // 랜덤 위치 선택
        int idx = Random.Range(0, missileSpawnPoints.Length);
        Transform spawnPoint = missileSpawnPoints[idx];

        // 경고 이펙트 먼저
        GameObject warn = Instantiate(warningPrefab, spawnPoint.position, Quaternion.identity);

        yield return new WaitForSeconds(1f); // 경고 후 발사

        Destroy(warn);

        // 미사일 발사 (왼쪽 -X 방향)
        GameObject missile = Instantiate(missilePrefab, spawnPoint.position, Quaternion.identity);
        Rigidbody2D rb = missile.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = Vector2.left * 10f; // 속도는 Inspector에서 조정 가능
    }
}
