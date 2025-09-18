using UnityEngine;
using System.Collections;
using System.Linq;

public class Spawner : MonoBehaviour
{
    [Header("Enemy")]
    public GameObject[] enemyPrefabs;
    public Transform enemySpawnPoint;

    [Header("Obstacles (4 types)")]
    public GameObject obstacle1Prefab; public Transform[] obstacle1Points;
    public GameObject obstacle2Prefab; public Transform[] obstacle2Points;
    public GameObject obstacle3Prefab; public Transform  obstacle3Point;
    public GameObject obstacle4Prefab; public Transform[] obstacle4Points;

    [Header("Items")]
    public GameObject manaItemPrefab;
    public Transform[] itemSpawnPoints;

    [Header("Missile")]
    public Transform[] missileSpawnPoints; // 5 lanes
    public GameObject warningPrefab;
    public GameObject missilePrefab;
    public float baseMissileSpeed = 10f;
    public float defaultWarningTime = 2f;

    [Header("Log")]
    public bool logPhaseStart = false;

    // state
    int  lastPhase = -1;
    bool lastRage  = false;
    Coroutine runner;

    void OnEnable()  { TryRestart(true); }
    void Update()    { TryRestart(false); }

    void TryRestart(bool force)
    {
        if (!GameData.Instance) return;

        int  p = GameData.Instance.currentPhaseIndex;   // ← GameData 쪽 이름 맞추세요
        bool r = GameData.Instance.rageMode;

        if (force || p != lastPhase || r != lastRage)
        {
            lastPhase = p; lastRage = r;
            if (runner != null) StopCoroutine(runner);

            var phase = GameData.Instance.GetCurrentPhaseData();
            runner = StartCoroutine(RunPhase(phase));

            if (logPhaseStart) Debug.Log($"[Spawner] phase {p} (rage={r})");
        }
    }

    IEnumerator RunPhase(PhaseData phase)
    {
        if (phase == null) yield break;

        float phaseLen = GameData.Instance?.GetCurrentStageAsset()?.phaseDuration ?? 15f;
        var list = (phase.timeline ?? new PhaseData.PhaseEvent[0]).OrderBy(e => e.time).ToArray();

        float t = 0f; int i = 0;
        while (t < phaseLen)
        {
            if (GameData.Instance.currentPhaseIndex != lastPhase ||
                GameData.Instance.rageMode        != lastRage) yield break;

            while (i < list.Length && list[i].time <= t + 1e-4f)
            {
                Trigger(list[i]);
                i++;
            }
            t += Time.deltaTime;
            yield return null;
        }
    }

    void Trigger(PhaseData.PhaseEvent ev)
    {
        bool rage = GameData.Instance.rageMode;

        // Rage: 장애물/마나는 무시, 적/미사일은 2배(같은 프레임에 2번 호출)
        int times = 1;
        if (rage)
        {
            switch (ev.kind)
            {
                case PhaseData.EventKind.Mana:
                case PhaseData.EventKind.Obstacle1:
                case PhaseData.EventKind.Obstacle2:
                case PhaseData.EventKind.Obstacle3:
                case PhaseData.EventKind.Obstacle4:
                    return; // 무시
                case PhaseData.EventKind.Enemy:
                case PhaseData.EventKind.Missile:
                    times = 2;
                    break;
            }
        }

        for (int n = 0; n < times; n++)
        {
            switch (ev.kind)
            {
                case PhaseData.EventKind.Enemy:    SpawnEnemyOne(); break;
                case PhaseData.EventKind.Missile:  StartCoroutine(SpawnMissileOne(ev.time)); break;
                case PhaseData.EventKind.Mana:     SpawnManaOne(); break;
                case PhaseData.EventKind.Obstacle1: SpawnObstacleOne(obstacle1Prefab, obstacle1Points); break;
                case PhaseData.EventKind.Obstacle2: SpawnObstacleOne(obstacle2Prefab, obstacle2Points); break;
                case PhaseData.EventKind.Obstacle3: if (obstacle3Prefab && obstacle3Point) Instantiate(obstacle3Prefab, obstacle3Point.position, Quaternion.identity); break;
                case PhaseData.EventKind.Obstacle4: SpawnObstacleOne(obstacle4Prefab, obstacle4Points); break;
            }
        }
    }

    // ----- helpers -----
    void SpawnEnemyOne()
    {
        if (!enemySpawnPoint || enemyPrefabs == null || enemyPrefabs.Length == 0) return;

        int min = Mathf.Clamp(GameData.Instance.enemyTypeMin - 1, 0, enemyPrefabs.Length - 1);
        int max = Mathf.Clamp(GameData.Instance.enemyTypeMax - 1, 0, enemyPrefabs.Length - 1);
        int idx = Random.Range(min, max + 1);

        var go = Instantiate(enemyPrefabs[idx], enemySpawnPoint.position, Quaternion.identity);

        float mult = GameData.Instance.GetStageSpeedMult()
                   * GameData.Instance.GetRageEnemyMissileSpeedMult();
        go.SendMessage("ApplySpeedMultiplier", mult, SendMessageOptions.DontRequireReceiver);
    }

    IEnumerator SpawnMissileOne(float eventTime)
    {
        if (!missilePrefab || !warningPrefab || missileSpawnPoints == null || missileSpawnPoints.Length == 0)
            yield break;

        int lane = Random.Range(0, missileSpawnPoints.Length);
        var sp   = missileSpawnPoints[lane];

        // 1) 경고 먼저 생성
        var warn = Instantiate(warningPrefab, sp.position, Quaternion.identity);

        // 2) 정확히 2초 기다렸다가 미사일 발사
        yield return new WaitForSeconds(defaultWarningTime);
        if (warn) Destroy(warn);

        float speed = baseMissileSpeed
                    * GameData.Instance.GetStageSpeedMult()
                    * GameData.Instance.GetRageEnemyMissileSpeedMult();

        var m  = Instantiate(missilePrefab, sp.position, Quaternion.identity);
        var rb = m.GetComponent<Rigidbody2D>();
        if (rb) rb.linearVelocity = Vector2.left * speed;
        m.SendMessage("ApplySpeedMultiplier", speed / baseMissileSpeed, SendMessageOptions.DontRequireReceiver);
    }


    void SpawnManaOne()
    {
        if (!manaItemPrefab || itemSpawnPoints == null || itemSpawnPoints.Length == 0) return;
        var sp = itemSpawnPoints[Random.Range(0, itemSpawnPoints.Length)];
        Instantiate(manaItemPrefab, sp.position, Quaternion.identity);
    }

    void SpawnObstacleOne(GameObject prefab, Transform[] points)
    {
        if (!prefab || points == null || points.Length == 0) return;
        var sp = points[Random.Range(0, points.Length)];
        Instantiate(prefab, sp.position, Quaternion.identity);
    }
}
