// Spawner.cs  — 드롭인 전체본
using UnityEngine;
using System.Collections;
using System.Linq;

public class Spawner : MonoBehaviour
{
    [Header("Enemy")]
    public GameObject[] enemyPrefabs;          // 최대 7개
    public Transform enemySpawnPoint;          // 적은 고정 한 지점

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
    public float baseMissileSpeed = 10f;
    public float warningTime = 2f;
    public float missileBurstInterval = 0.25f; // 같은 페이즈에서 연속 발사 간격

    [Header("Tuning")]
    public float minSpawnInterval = 0.05f;     // 과도한 0 간격 보호
    public bool logPhaseChanges = false;

    // 내부 상태
    private int lastPhaseIndex = -1;
    private bool lastRage = false;
    private Coroutine phaseRoutine;

    void OnEnable()
    {
        RestartIfNeeded(force: true);
    }

    void Update()
    {
        RestartIfNeeded(force: false);
    }

    private void RestartIfNeeded(bool force)
    {
        if (GameData.Instance == null) return;

        int curPhase = GameData.Instance.currentPhase;
        bool curRage = GameData.Instance.rageMode;

        if (force || curPhase != lastPhaseIndex || curRage != lastRage)
        {
            lastPhaseIndex = curPhase;
            lastRage = curRage;

            if (phaseRoutine != null) StopCoroutine(phaseRoutine);
            var phase = GameData.Instance.GetPhaseForSpawner();
            phaseRoutine = StartCoroutine(RunPhase(phase));

            if (logPhaseChanges)
                Debug.Log($"[Spawner] Start Phase {curPhase} (rage={curRage})");
        }
    }

    private IEnumerator RunPhase(PhaseData phase)
    {
        if (phase == null) yield break;

        float phaseLen = (GameData.Instance != null && GameData.Instance.phaseDuration > 0f)
            ? GameData.Instance.phaseDuration : 15f;

        // ✅ 타임라인이 있으면 타임라인 우선
        if (phase.useTimeline && phase.timeline != null && phase.timeline.Length > 0)
        {
            yield return RunPhaseTimeline(phase, phaseLen);
            yield break;
        }

        // ▼ 기존 분산 스폰 (타임라인 없을 때만)
        var jobs = new[]
        {
            StartCoroutine(SpawnEnemiesDistributed(phase.enemyCount,  phase.enemySpawnRate)),
            StartCoroutine(SpawnUpBigDistributed(phase.upBigObstacleCount, phase.obstacleSpawnRate)),
            StartCoroutine(SpawnDownBigDistributed(phase.downBigObstacleCount, phase.obstacleSpawnRate)),
            StartCoroutine(SpawnShortDistributed(phase.shortObstacleCount, phase.obstacleSpawnRate)),
            StartCoroutine(SpawnMissilesDistributed(phase.missileObstacleCount)),
            StartCoroutine(SpawnManaDistributed(phase.spawnManaItem ? 1 : 0))
        };

        float t = 0f;
        while (t < phaseLen)
        {
            if (PhaseChanged()) break;
            t += Time.deltaTime;
            yield return null;
        }
        foreach (var c in jobs) if (c != null) StopCoroutine(c);
    }
    private IEnumerator RunPhaseTimeline(PhaseData phase, float phaseLen)
    {
        // 정렬(이미 정렬돼 있으면 스킵)
        var events = phase.timeline.OrderBy(e => e.time).ToArray();

        float t = 0f;
        int cursor = 0;

        while (t < phaseLen)
        {
            if (PhaseChanged()) yield break;

            // 이번 시각에 실행할 이벤트들 처리
            while (cursor < events.Length && events[cursor].time <= t + 1e-4f)
            {
                TriggerTimelineEvent(phase, events[cursor]);
                cursor++;
            }

            t += Time.deltaTime;
            yield return null;
        }
    }
    private void TriggerTimelineEvent(PhaseData phase, PhaseData.PhaseEvent ev)
    {
        switch (ev.kind)
        {
            case PhaseData.EventKind.Enemy:
                StartCoroutine(TL_SpawnEnemies(ev));
                break;
            case PhaseData.EventKind.UpBig:
                TL_SpawnUpBig(ev);
                break;
            case PhaseData.EventKind.DownBig:
                TL_SpawnDownBig(ev);
                break;
            case PhaseData.EventKind.Short:
                TL_SpawnShort(ev);
                break;
            case PhaseData.EventKind.Missile:
                StartCoroutine(TL_SpawnMissiles(ev));
                break;
            case PhaseData.EventKind.Mana:
                TL_SpawnMana(ev);
                break;
        }
    }
    private IEnumerator TL_SpawnEnemies(PhaseData.PhaseEvent ev)
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0 || enemySpawnPoint == null) yield break;

        float stageMult = GameData.Instance ? GameData.Instance.GetStageSpeedMult() : 1f;
        float rageSpeed = GameData.Instance ? GameData.Instance.GetRageEnemyMissileSpeedMult() : 1f;
        float mult = stageMult * rageSpeed;

        int n = Mathf.Max(1, ev.count);
        for (int i = 0; i < n; i++)
        {
            if (PhaseChanged()) yield break;

            int idx;
            if (ev.enemyType >= 1 && ev.enemyType <= enemyPrefabs.Length)
                idx = ev.enemyType - 1; // 1-based → 0-based
            else
                idx = Random.Range(0, enemyPrefabs.Length);

            var go = Instantiate(enemyPrefabs[idx], enemySpawnPoint.position, Quaternion.identity);
            go.SendMessage("ApplySpeedMultiplier", mult, SendMessageOptions.DontRequireReceiver);

            // 연사 간격 주고 싶다면 ev.interval 사용
            if (i < n - 1 && ev.interval > 0f)
                yield return new WaitForSeconds(ev.interval);
        }
    }

    private void TL_SpawnUpBig(PhaseData.PhaseEvent ev)
    {
        if (!upBigObstaclePrefab || upBigSpawnPoints == null || upBigSpawnPoints.Length == 0) return;
        var sp = upBigSpawnPoints[Mathf.Clamp(ev.index, 0, upBigSpawnPoints.Length - 1)];
        int n = Mathf.Max(1, ev.count);
        for (int i = 0; i < n; i++) Instantiate(upBigObstaclePrefab, sp.position, Quaternion.identity);
    }

    private void TL_SpawnDownBig(PhaseData.PhaseEvent ev)
    {
        if (!downBigObstaclePrefab || downBigSpawnPoints == null || downBigSpawnPoints.Length == 0) return;
        var sp = downBigSpawnPoints[Mathf.Clamp(ev.index, 0, downBigSpawnPoints.Length - 1)];
        int n = Mathf.Max(1, ev.count);
        for (int i = 0; i < n; i++) Instantiate(downBigObstaclePrefab, sp.position, Quaternion.identity);
    }

    private void TL_SpawnShort(PhaseData.PhaseEvent ev)
    {
        if (!shortObstaclePrefab || !shortObstacleSpawnPoint) return;
        int n = Mathf.Max(1, ev.count);
        for (int i = 0; i < n; i++) Instantiate(shortObstaclePrefab, shortObstacleSpawnPoint.position, Quaternion.identity);
    }

    private IEnumerator TL_SpawnMissiles(PhaseData.PhaseEvent ev)
    {
        if (!missilePrefab || !warningPrefab || missileSpawnPoints == null || missileSpawnPoints.Length == 0) yield break;

        int lane = Mathf.Clamp(ev.index, 0, missileSpawnPoints.Length - 1);
        int n = Mathf.Max(1, ev.count);
        float burstInt = (ev.interval > 0f) ? ev.interval : missileBurstInterval;

        // 경고
        var sp = missileSpawnPoints[lane];
        var warn = Instantiate(warningPrefab, sp.position, Quaternion.identity);
        float warnTime = (ev.warning >= 0f) ? ev.warning : warningTime;
        yield return new WaitForSeconds(Mathf.Max(0f, warnTime));
        if (warn) Destroy(warn);

        float stageMult = GameData.Instance ? GameData.Instance.GetStageSpeedMult() : 1f;
        float rageSpeed = GameData.Instance ? GameData.Instance.GetRageEnemyMissileSpeedMult() : 1f;
        float speed = baseMissileSpeed * stageMult * rageSpeed;

        for (int i = 0; i < n; i++)
        {
            if (PhaseChanged()) yield break;

            var m = Instantiate(missilePrefab, sp.position, Quaternion.identity);
            var rb = m.GetComponent<Rigidbody2D>();
            if (rb) rb.linearVelocity = Vector2.left * speed;
            m.SendMessage("ApplySpeedMultiplier", speed / baseMissileSpeed, SendMessageOptions.DontRequireReceiver);

            if (i < n - 1) yield return new WaitForSeconds(burstInt);
        }
    }

    private void TL_SpawnMana(PhaseData.PhaseEvent ev)
    {
        if (!manaItemPrefab || itemSpawnPoints == null || itemSpawnPoints.Length == 0) return;
        var sp = itemSpawnPoints[Mathf.Clamp(ev.index, 0, itemSpawnPoints.Length - 1)];
        int n = Mathf.Max(1, ev.count);
        for (int i = 0; i < n; i++) Instantiate(manaItemPrefab, sp.position, Quaternion.identity);
    }





    // ===== 적 =====
    private IEnumerator SpawnEnemiesDistributed(int count, float rateSec)
    {
        if (count <= 0 || enemyPrefabs == null || enemyPrefabs.Length == 0 || enemySpawnPoint == null)
            yield break;

        float stageMult = GameData.Instance ? GameData.Instance.GetStageSpeedMult() : 1f;
        float rageSpeed = GameData.Instance ? GameData.Instance.GetRageEnemyMissileSpeedMult() : 1f;

        // rateSec가 0이거나 너무 작으면 전체 페이즈에 고르게 분배
        float phaseLen = GameData.Instance ? GameData.Instance.phaseDuration : 15f;
        float interval = Mathf.Max(minSpawnInterval, rateSec > 0f ? rateSec : (phaseLen / Mathf.Max(1, count)));

        for (int i = 0; i < count; i++)
        {
            if (PhaseChanged()) yield break;

            int idx = Random.Range(0, enemyPrefabs.Length);
            var go = Instantiate(enemyPrefabs[idx], enemySpawnPoint.position, Quaternion.identity);

            // 적의 이동/공격 속도에 배율을 적용하고 싶다면, 옵션으로 메시지 보냄
            float mult = stageMult * rageSpeed; // 분노 속도는 “적/미사일만” 적용
            go.SendMessage("ApplySpeedMultiplier", mult, SendMessageOptions.DontRequireReceiver);

            yield return new WaitForSeconds(interval);
        }
    }

    // ===== 장애물(Up Big) =====
    private IEnumerator SpawnUpBigDistributed(int count, float rateSec)
    {
        if (count <= 0 || upBigObstaclePrefab == null || upBigSpawnPoints == null || upBigSpawnPoints.Length == 0)
            yield break;

        float phaseLen = GameData.Instance ? GameData.Instance.phaseDuration : 15f;
        float interval = Mathf.Max(minSpawnInterval, rateSec > 0f ? rateSec : (phaseLen / Mathf.Max(1, count)));

        for (int i = 0; i < count; i++)
        {
            if (PhaseChanged()) yield break;

            var sp = upBigSpawnPoints[Random.Range(0, upBigSpawnPoints.Length)];
            Instantiate(upBigObstaclePrefab, sp.position, Quaternion.identity);
            yield return new WaitForSeconds(interval);
        }
    }

    // ===== 장애물(Down Big) =====
    private IEnumerator SpawnDownBigDistributed(int count, float rateSec)
    {
        if (count <= 0 || downBigObstaclePrefab == null || downBigSpawnPoints == null || downBigSpawnPoints.Length == 0)
            yield break;

        float phaseLen = GameData.Instance ? GameData.Instance.phaseDuration : 15f;
        float interval = Mathf.Max(minSpawnInterval, rateSec > 0f ? rateSec : (phaseLen / Mathf.Max(1, count)));

        for (int i = 0; i < count; i++)
        {
            if (PhaseChanged()) yield break;

            var sp = downBigSpawnPoints[Random.Range(0, downBigSpawnPoints.Length)];
            Instantiate(downBigObstaclePrefab, sp.position, Quaternion.identity);
            yield return new WaitForSeconds(interval);
        }
    }

    // ===== 장애물(Short) =====
    private IEnumerator SpawnShortDistributed(int count, float rateSec)
    {
        if (count <= 0 || shortObstaclePrefab == null || shortObstacleSpawnPoint == null)
            yield break;

        float phaseLen = GameData.Instance ? GameData.Instance.phaseDuration : 15f;
        float interval = Mathf.Max(minSpawnInterval, rateSec > 0f ? rateSec : (phaseLen / Mathf.Max(1, count)));

        for (int i = 0; i < count; i++)
        {
            if (PhaseChanged()) yield break;

            Instantiate(shortObstaclePrefab, shortObstacleSpawnPoint.position, Quaternion.identity);
            yield return new WaitForSeconds(interval);
        }
    }

    // ===== 미사일 =====
    private IEnumerator SpawnMissilesDistributed(int count)
    {
        if (count <= 0 || missilePrefab == null || warningPrefab == null || missileSpawnPoints == null || missileSpawnPoints.Length == 0)
            yield break;

        // 페이즈 길이에 균등 분배
        float phaseLen = GameData.Instance ? GameData.Instance.phaseDuration : 15f;
        float interval = Mathf.Max(minSpawnInterval, phaseLen / Mathf.Max(1, count));

        for (int i = 0; i < count; i++)
        {
            if (PhaseChanged()) yield break;

            int lane = Random.Range(0, missileSpawnPoints.Length);
            StartCoroutine(SpawnMissileWithWarning(lane, 1));

            yield return new WaitForSeconds(interval);
        }
    }

    private IEnumerator SpawnMissileWithWarning(int spawnIndex, int burstCount)
    {
        var sp = missileSpawnPoints[Mathf.Clamp(spawnIndex, 0, missileSpawnPoints.Length - 1)];

        var warn = Instantiate(warningPrefab, sp.position, Quaternion.identity);
        yield return new WaitForSeconds(Mathf.Max(0f, warningTime));
        if (warn) Destroy(warn);

        float stageMult = GameData.Instance ? GameData.Instance.GetStageSpeedMult() : 1f;
        float rageSpeed = GameData.Instance ? GameData.Instance.GetRageEnemyMissileSpeedMult() : 1f;
        float speed = baseMissileSpeed * stageMult * rageSpeed;

        for (int i = 0; i < burstCount; i++)
        {
            var m = Instantiate(missilePrefab, sp.position, Quaternion.identity);
            var rb = m.GetComponent<Rigidbody2D>();
            if (rb) rb.linearVelocity = Vector2.left * speed;

            // 미사일에도 속도배율 메시지(선택)
            m.SendMessage("ApplySpeedMultiplier", speed / baseMissileSpeed, SendMessageOptions.DontRequireReceiver);

            if (i < burstCount - 1)
                yield return new WaitForSeconds(missileBurstInterval);
        }
    }

    // ===== 마나 =====
    private IEnumerator SpawnManaDistributed(int count)
    {
        if (count <= 0 || manaItemPrefab == null || itemSpawnPoints == null || itemSpawnPoints.Length == 0)
            yield break;

        // 1개면 페이즈 중간쯤에 내보내기
        float phaseLen = GameData.Instance ? GameData.Instance.phaseDuration : 15f;
        float interval = (count <= 1) ? phaseLen * 0.5f : Mathf.Max(minSpawnInterval, phaseLen / count);

        // 첫 대기
        yield return new WaitForSeconds(interval);

        for (int i = 0; i < count; i++)
        {
            if (PhaseChanged()) yield break;

            var sp = itemSpawnPoints[Random.Range(0, itemSpawnPoints.Length)];
            Instantiate(manaItemPrefab, sp.position, Quaternion.identity);

            if (i < count - 1) yield return new WaitForSeconds(interval);
        }
    }

    // 유틸
    private bool PhaseChanged()
    {
        return GameData.Instance == null ||
               GameData.Instance.currentPhase != lastPhaseIndex ||
               GameData.Instance.rageMode != lastRage;
    }
    
}
