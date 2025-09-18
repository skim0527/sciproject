using UnityEngine;
using System.Collections;
using System.Linq;

public class Spawner : MonoBehaviour
{
    [Header("Enemy")]
    public GameObject[] enemyPrefabs;      // 1~N
    public Transform    enemySpawnPoint;   // 단일 위치

    [Header("Obstacles (4 types)")]
    public GameObject obstacle1Prefab;     // 예: UpBig
    public Transform[] obstacle1Points;    // 2개

    public GameObject obstacle2Prefab;     // 예: DownBig
    public Transform[] obstacle2Points;    // 2개

    public GameObject obstacle3Prefab;     // 예: Short
    public Transform   obstacle3Point;     // 1개

    public GameObject obstacle4Prefab;     // 여분(필요시)
    public Transform[] obstacle4Points;

    [Header("Items")]
    public GameObject  manaItemPrefab;
    public Transform[] itemSpawnPoints;    // 5개

    [Header("Missile")]
    public Transform[] missileSpawnPoints; // 5개 (위~아래)
    public GameObject  warningPrefab;
    public GameObject  missilePrefab;
    public float       baseMissileSpeed = 10f;
    public float       missileWarningTime = 2f; // 항상 2초 전 경고

    [Header("Debug")]
    public bool logPhaseStart = false;

    // 내부 상태
    int  lastPhase = -1;
    bool lastRage  = false;
    Coroutine runner;

    void OnEnable()  => TryRestart(true);
    void Update()    => TryRestart(false);

    void TryRestart(bool force)
    {
        if (!GameData.Instance) return;

        int  p = GameData.Instance.currentPhase;
        bool r = GameData.Instance.rageMode;

        if (force || p != lastPhase || r != lastRage)
        {
            lastPhase = p;
            lastRage  = r;

            if (runner != null) StopCoroutine(runner);
            runner = StartCoroutine(RunPhase(GameData.Instance.GetCurrentPhaseData()));

            if (logPhaseStart) Debug.Log($"[Spawner] Phase {p} (rage={r})");
        }
    }

    IEnumerator RunPhase(PhaseData phase)
    {
        if (phase == null) yield break;

        float len = GameData.Instance ? GameData.Instance.phaseDuration : 15f;

        // 타임라인 이벤트(시간 기준 정렬)
        var eventsAsc = (phase.timeline ?? new PhaseData.PhaseEvent[0])
                        .OrderBy(e => e.time).ToArray();

        float t = 0f;
        int   i = 0;

        while (t < len)
        {
            if (Changed()) yield break;

            while (i < eventsAsc.Length && eventsAsc[i].time <= t + 1e-4f)
            {
                Trigger(eventsAsc[i]);
                i++;
            }

            t += Time.deltaTime;
            yield return null;
        }
    }

    void Trigger(PhaseData.PhaseEvent ev)
    {
        bool rage = GameData.Instance && GameData.Instance.rageMode;

        // Rage 규칙: 장애물/마나는 스킵, 적/미사일만 2배 수로 처리
        switch (ev.kind)
        {
            case PhaseData.EventKind.Enemy:
                StartCoroutine(CoSpawnEnemies(rage ? 2 : 1));
                break;

            case PhaseData.EventKind.Missile:
                StartCoroutine(CoSpawnMissiles(rage ? 2 : 1));
                break;

            case PhaseData.EventKind.Mana:
                if (!rage) SpawnMana();
                break;

            case PhaseData.EventKind.Obstacle1:
                if (!rage) SpawnObstacleRandom(obstacle1Prefab, obstacle1Points);
                break;
            case PhaseData.EventKind.Obstacle2:
                if (!rage) SpawnObstacleRandom(obstacle2Prefab, obstacle2Points);
                break;
            case PhaseData.EventKind.Obstacle3:
                if (!rage) SpawnObstacleSingle(obstacle3Prefab, obstacle3Point);
                break;
            case PhaseData.EventKind.Obstacle4:
                if (!rage) SpawnObstacleRandom(obstacle4Prefab, obstacle4Points);
                break;
        }
    }

    // ===== Enemy =====
    IEnumerator CoSpawnEnemies(int times)
    {
        if (!enemySpawnPoint || enemyPrefabs == null || enemyPrefabs.Length == 0) yield break;

        int min = Mathf.Clamp(GameData.Instance.enemyTypeMin - 1, 0, enemyPrefabs.Length - 1);
        int max = Mathf.Clamp(GameData.Instance.enemyTypeMax - 1, 0, enemyPrefabs.Length - 1);

        float speedMult = GameData.Instance.GetStageSpeedMult()
                        * GameData.Instance.GetRageEnemyMissileSpeedMult();

        for (int k = 0; k < times; k++)
        {
            int idx = Random.Range(min, max + 1);
            var go  = Instantiate(enemyPrefabs[idx], enemySpawnPoint.position, Quaternion.identity);
            go.SendMessage("ApplySpeedMultiplier", speedMult, SendMessageOptions.DontRequireReceiver);
            yield return null; // 같은 순간 여러 마리 찍고 싶으면 null 유지
        }
    }

    // ===== Missile (랜덤 레인, 경고 2초 후 발사) =====
    IEnumerator CoSpawnMissiles(int times)
    {
        if (!missilePrefab || !warningPrefab || missileSpawnPoints == null || missileSpawnPoints.Length == 0) yield break;

        int lane = Random.Range(0, missileSpawnPoints.Length);
        var sp   = missileSpawnPoints[lane];

        // 경고
        var warn = Instantiate(warningPrefab, sp.position, Quaternion.identity);
        yield return new WaitForSeconds(Mathf.Max(0f, missileWarningTime));
        if (warn) Destroy(warn);

        float speed = baseMissileSpeed
                    * GameData.Instance.GetStageSpeedMult()
                    * GameData.Instance.GetRageEnemyMissileSpeedMult();

        for (int k = 0; k < times; k++)
        {
            var m  = Instantiate(missilePrefab, sp.position, Quaternion.identity);
            var rb = m.GetComponent<Rigidbody2D>();
            if (rb) rb.linearVelocity = Vector2.left * speed;

            m.SendMessage("ApplySpeedMultiplier", speed / baseMissileSpeed, SendMessageOptions.DontRequireReceiver);
            yield return null;
        }
    }

    // ===== Mana =====
    void SpawnMana()
    {
        if (!manaItemPrefab || itemSpawnPoints == null || itemSpawnPoints.Length == 0) return;
        var sp = itemSpawnPoints[Random.Range(0, itemSpawnPoints.Length)];
        Instantiate(manaItemPrefab, sp.position, Quaternion.identity);
    }

    // ===== Obstacles =====
    void SpawnObstacleRandom(GameObject prefab, Transform[] points)
    {
        if (!prefab || points == null || points.Length == 0) return;
        var sp = points[Random.Range(0, points.Length)];
        Instantiate(prefab, sp.position, Quaternion.identity);
    }
    void SpawnObstacleSingle(GameObject prefab, Transform point)
    {
        if (!prefab || !point) return;
        Instantiate(prefab, point.position, Quaternion.identity);
    }

    bool Changed()
    {
        return !GameData.Instance
            || GameData.Instance.currentPhase != lastPhase
            || GameData.Instance.rageMode     != lastRage;
    }
}
