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
            playRoutine = StartCoroutine(PlayPhase(GameData.Instance.GetCurrentPhaseAsset()));
        }
    }

    private IEnumerator PlayPhase(StageData.Phase phaseAsset)
    {
        if (phaseAsset == null) yield break;
        if (phaseAsset.events == null || phaseAsset.events.Count == 0) yield break;

        // 시간 순으로 정렬
        var list = phaseAsset.events.OrderBy(e => e.time).ToList();

        float cursor = 0f;
        foreach (var ev in list)
        {
            float wait = Mathf.Max(0f, ev.time - cursor);
            if (wait > 0f) { yield return new WaitForSeconds(wait); cursor += wait; }

            // 페이즈가 바뀌었으면 중단 (안전)
            if (GameData.Instance.currentPhase != lastPhase) yield break;

            SpawnOne(ev);
        }
    }

    private void SpawnOne(SpawnEvent ev)
    {
        switch (ev.kind)
        {
            case SpawnKind.Enemy:
                for (int i = 0; i < Mathf.Max(1, ev.amount); i++)
                {
                    var idx = Mathf.Clamp(ev.enemyTypeIndex, 0, enemyPrefabs.Length - 1);
                    if (enemyPrefabs.Length == 0 || enemySpawnPoint == null) break;
                    Instantiate(enemyPrefabs[idx], enemySpawnPoint.position, Quaternion.identity);
                }
                break;

            case SpawnKind.UpBig:
                for (int i = 0; i < Mathf.Max(1, ev.amount); i++)
                {
                    if (upBigObstaclePrefab == null || upBigSpawnPoints.Length == 0) break;
                    var sp = upBigSpawnPoints[Mathf.Clamp(ev.spawnPointIndex, 0, upBigSpawnPoints.Length - 1)];
                    Instantiate(upBigObstaclePrefab, sp.position, Quaternion.identity);
                }
                break;

            case SpawnKind.DownBig:
                for (int i = 0; i < Mathf.Max(1, ev.amount); i++)
                {
                    if (downBigObstaclePrefab == null || downBigSpawnPoints.Length == 0) break;
                    var sp = downBigSpawnPoints[Mathf.Clamp(ev.spawnPointIndex, 0, downBigSpawnPoints.Length - 1)];
                    Instantiate(downBigObstaclePrefab, sp.position, Quaternion.identity);
                }
                break;

            case SpawnKind.Short:
                for (int i = 0; i < Mathf.Max(1, ev.amount); i++)
                {
                    if (shortObstaclePrefab == null || shortObstacleSpawnPoint == null) break;
                    Instantiate(shortObstaclePrefab, shortObstacleSpawnPoint.position, Quaternion.identity);
                }
                break;

            case SpawnKind.Missile:
                StartCoroutine(SpawnMissileWithWarning(ev.spawnPointIndex, Mathf.Max(1, ev.amount)));
                break;

            case SpawnKind.Mana:
                for (int i = 0; i < Mathf.Max(1, ev.amount); i++)
                {
                    if (manaItemPrefab == null || itemSpawnPoints.Length == 0) break;
                    var sp = itemSpawnPoints[Random.Range(0, itemSpawnPoints.Length)];
                    Instantiate(manaItemPrefab, sp.position, Quaternion.identity);
                }
                break;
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
