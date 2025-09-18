using UnityEngine;
using System.Collections;
using System.Linq;

public class Spawner : MonoBehaviour
{
    [Header("Enemy")]
    public GameObject[] enemyPrefabs;     // 1~N (GameData.enemyTypeMin/Max 범위에서 뽑음)
    public Transform enemySpawnPoint;     // 적은 고정 한 지점

    [Header("Obstacles (4 types)")]
    public GameObject obstacle1Prefab;    // 예: UpBig
    public Transform[] obstacle1Points;   // 2개

    public GameObject obstacle2Prefab;    // 예: DownBig
    public Transform[] obstacle2Points;   // 2개

    public GameObject obstacle3Prefab;    // 예: Short
    public Transform obstacle3Point;      // 1개

    public GameObject obstacle4Prefab;    // 여분
    public Transform[] obstacle4Points;   // 1개 이상

    [Header("Items")]
    public GameObject manaItemPrefab;
    public Transform[] itemSpawnPoints;   // 5개

    [Header("Missile")]
    public Transform[] missileSpawnPoints; // 5개 (위~아래)
    public GameObject warningPrefab;
    public GameObject missilePrefab;
    public float baseMissileSpeed = 10f;
    public float defaultWarningTime = 2f;

    [Header("Safety / Logs")]
    public bool logPhaseStart = false;

    // 내부 상태
    private int lastPhase = -1;
    private bool lastRage = false;
    private Coroutine runner;

    void OnEnable()  { TryRestart(true); }
    void Update()    { TryRestart(false); }

    private void TryRestart(bool force)
    {
        if (GameData.Instance == null) return;

        int p = GameData.Instance.currentPhase;
        bool r = GameData.Instance.rageMode;

        if (force || p != lastPhase || r != lastRage)
        {
            lastPhase = p;
            lastRage = r;

            if (runner != null) StopCoroutine(runner);
            runner = StartCoroutine(RunPhase(GameData.Instance.GetPhaseForSpawner()));

            if (logPhaseStart) Debug.Log($"[Spawner] Phase {p} (rage={r})");
        }
    }

    private IEnumerator RunPhase(PhaseData phase)
    {
        if (phase == null) yield break;

        var stage = GameData.Instance.GetCurrentStageAsset();
        float phaseLen = (stage != null) ? Mathf.Max(0.1f, stage.phaseDuration) : 15f;


        var eventsAsc = (phase.timeline ?? new PhaseData.PhaseEvent[0]).OrderBy(e => e.time).ToArray();

        float t = 0f;
        int cursor = 0;

        while (t < phaseLen)
        {
            // 페이즈가 바뀌면 즉시 중단
            if (GameData.Instance.currentPhase != lastPhase || GameData.Instance.rageMode != lastRage) yield break;

            // 현재 시각까지의 이벤트 실행
            while (cursor < eventsAsc.Length && eventsAsc[cursor].time <= t + 1e-4f)
            {
                Trigger(eventsAsc[cursor]);
                cursor++;
            }

            t += Time.deltaTime;
            yield return null;
        }
    }

    private void Trigger(PhaseData.PhaseEvent ev)
    {
        bool rage = GameData.Instance.rageMode;

        // 분노 규칙: 장애물/마나는 무시, 적/미사일은 2배
        if (rage)
        {
            if (ev.kind == PhaseData.EventKind.Mana ||
                ev.kind == PhaseData.EventKind.Obstacle1 ||
                ev.kind == PhaseData.EventKind.Obstacle2 ||
                ev.kind == PhaseData.EventKind.Obstacle3 ||
                ev.kind == PhaseData.EventKind.Obstacle4)
            {
                return; // 무시
            }
        }

        switch (ev.kind)
        {
            case PhaseData.EventKind.Enemy:
                StartCoroutine(SpawnEnemies(ev, rage ? ev.count * 2 : ev.count));
                break;

            case PhaseData.EventKind.Missile:
                StartCoroutine(SpawnMissiles(ev, rage ? ev.count * 2 : ev.count));
                break;

            case PhaseData.EventKind.Mana:
                SpawnMana(ev);
                break;

            case PhaseData.EventKind.Obstacle1:
                SpawnObstacleMulti(obstacle1Prefab, obstacle1Points, ev);
                break;
            case PhaseData.EventKind.Obstacle2:
                SpawnObstacleMulti(obstacle2Prefab, obstacle2Points, ev);
                break;
            case PhaseData.EventKind.Obstacle3:
                SpawnObstacleSingle(obstacle3Prefab, obstacle3Point, ev);
                break;
            case PhaseData.EventKind.Obstacle4:
                SpawnObstacleMulti(obstacle4Prefab, obstacle4Points, ev);
                break;
        }
    }

    // ----- Enemy -----
    private IEnumerator SpawnEnemies(PhaseData.PhaseEvent ev, int count)
    {
        if (!enemySpawnPoint || enemyPrefabs == null || enemyPrefabs.Length == 0) yield break;

        float stageMult = GameData.Instance.GetStageSpeedMult();
        float rageMult  = GameData.Instance.GetRageEnemyMissileSpeedMult();
        float speedMult = stageMult * rageMult;

        int min = Mathf.Clamp(GameData.Instance.enemyTypeMin - 1, 0, enemyPrefabs.Length - 1);
        int max = Mathf.Clamp(GameData.Instance.enemyTypeMax - 1, 0, enemyPrefabs.Length - 1);

        for (int i = 0; i < Mathf.Max(1, count); i++)
        {
            int idx = (ev.enemyType >= 1 && ev.enemyType <= enemyPrefabs.Length)
                      ? ev.enemyType - 1
                      : Random.Range(min, max + 1);

            var go = Instantiate(enemyPrefabs[idx], enemySpawnPoint.position, Quaternion.identity);
            go.SendMessage("ApplySpeedMultiplier", speedMult, SendMessageOptions.DontRequireReceiver);

            if (ev.interval > 0f && i < count - 1)
                yield return new WaitForSeconds(ev.interval);
            else
                yield return null;
        }
    }

    // ----- Missile (lane=index, warning/interval 지원) -----
    private IEnumerator SpawnMissiles(PhaseData.PhaseEvent ev, int count)
    {
        if (!missilePrefab || !warningPrefab || missileSpawnPoints == null || missileSpawnPoints.Length == 0) yield break;

        int lane = Mathf.Clamp(ev.index, 0, missileSpawnPoints.Length - 1);
        var sp   = missileSpawnPoints[lane];

        // Warning
        var warn = Instantiate(warningPrefab, sp.position, Quaternion.identity);
        float waitWarn = (ev.warning >= 0f ? ev.warning : defaultWarningTime);
        yield return new WaitForSeconds(waitWarn);
        if (warn) Destroy(warn);

        float stageMult = GameData.Instance.GetStageSpeedMult();
        float rageMult  = GameData.Instance.GetRageEnemyMissileSpeedMult();
        float speed     = baseMissileSpeed * stageMult * rageMult;

        for (int i = 0; i < Mathf.Max(1, count); i++)
        {
            var m = Instantiate(missilePrefab, sp.position, Quaternion.identity);
            var rb = m.GetComponent<Rigidbody2D>();
            if (rb) rb.linearVelocity = Vector2.left * speed;
            m.SendMessage("ApplySpeedMultiplier", speed / baseMissileSpeed, SendMessageOptions.DontRequireReceiver);

            if (ev.interval > 0f && i < count - 1)
                yield return new WaitForSeconds(ev.interval);
            else
                yield return null;
        }
    }

    // ----- Mana -----
    private void SpawnMana(PhaseData.PhaseEvent ev)
    {
        if (!manaItemPrefab || itemSpawnPoints == null || itemSpawnPoints.Length == 0) return;

        int n = Mathf.Max(1, ev.count);
        var sp = itemSpawnPoints[Mathf.Clamp(ev.index, 0, itemSpawnPoints.Length - 1)];
        for (int i = 0; i < n; i++) Instantiate(manaItemPrefab, sp.position, Quaternion.identity);
    }

    // ----- Obstacles -----
    private void SpawnObstacleMulti(GameObject prefab, Transform[] points, PhaseData.PhaseEvent ev)
    {
        if (!prefab || points == null || points.Length == 0) return;
        var sp = points[Mathf.Clamp(ev.index, 0, points.Length - 1)];
        int n = Mathf.Max(1, ev.count);
        for (int i = 0; i < n; i++) Instantiate(prefab, sp.position, Quaternion.identity);
    }

    private void SpawnObstacleSingle(GameObject prefab, Transform point, PhaseData.PhaseEvent ev)
    {
        if (!prefab || !point) return;
        int n = Mathf.Max(1, ev.count);
        for (int i = 0; i < n; i++) Instantiate(prefab, point.position, Quaternion.identity);
    }
}
