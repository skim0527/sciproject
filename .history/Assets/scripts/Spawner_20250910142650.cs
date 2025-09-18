using UnityEngine;
using System.Collections;
using System.Linq;

public class Spawner : MonoBehaviour
{
    [Header("Enemy")]
    public GameObject[] enemyPrefabs;     // 1..N
    public Transform enemySpawnPoint;

    [Header("Enemy Base Speeds (index=type-1)")]
    // 요구: 1,1.5,1,1.5,1,1.5,1,1.5
    public float[] enemyBaseSpeeds = {1.5f, 2f, 1.5f, 2f, 1.5f, 2f, 1.5f, 2f};

    [Header("Obstacles (4 types)")]
    public GameObject obstacle1Prefab;  public Transform[] obstacle1Points;
    public GameObject obstacle2Prefab;  public Transform[] obstacle2Points;
    public GameObject obstacle3Prefab;  public Transform  obstacle3Point;
    public GameObject obstacle4Prefab;  public Transform[] obstacle4Points;

    [Header("Missile")]
    public Transform[] missileSpawnPoints;   // 위→아래
    public GameObject warningPrefab;
    public GameObject missilePrefab;
    public float baseMissileSpeed = 14f;     // 조금 빠르게
    public float warningLeadTime = 2f;       // 발사 2초 전 경고

    [Header("Item")]
    public GameObject manaItemPrefab;
    public Transform[] itemSpawnPoints;

    // State
    int lastPhase = -1;
    bool lastRage = false;
    Coroutine runner;

    void OnEnable() => TryRestart(true);
    void Update()   => TryRestart(false);

    void TryRestart(bool force)
    {
        if (GameData.Instance == null) return;

        int curP = GameData.Instance.currentPhaseIndex;
        bool curR = GameData.Instance.rageMode;

        if (force || curP != lastPhase || curR != lastRage)
        {
            lastPhase = curP;
            lastRage = curR;

            if (runner != null) StopCoroutine(runner);
            var phase = GameData.Instance.GetCurrentPhase();
            runner = StartCoroutine(RunPhase(phase));
        }
    }

    IEnumerator RunPhase(PhaseData phase)
    {
        if (phase == null) yield break;

        float len = GameData.Instance ? GameData.Instance.phaseDuration : 15f;
        var eventsAsc = (phase.timeline ?? new PhaseData.PhaseEvent[0]).OrderBy(e => e.time).ToArray();

        float t = 0f;
        int cursor = 0;

        while (t < len)
        {
            if (PhaseChanged()) yield break;

            while (cursor < eventsAsc.Length && eventsAsc[cursor].time <= t + 1e-4f)
                Trigger(eventsAsc[cursor++]);

            t += Time.deltaTime;
            yield return null;
        }
    }

    bool PhaseChanged()
        => GameData.Instance == null
        || GameData.Instance.currentPhaseIndex != lastPhase
        || GameData.Instance.rageMode != lastRage;

    void Trigger(PhaseData.PhaseEvent ev)
    {
        bool rage = GameData.Instance && GameData.Instance.rageMode;

        // Rage 규칙: 장애물/마나는 스킵, 적/미사일은 2배
        if (rage)
        {
            if (ev.kind == PhaseData.EventKind.Obstacle1 ||
                ev.kind == PhaseData.EventKind.Obstacle2 ||
                ev.kind == PhaseData.EventKind.Obstacle3 ||
                ev.kind == PhaseData.EventKind.Obstacle4 ||
                ev.kind == PhaseData.EventKind.Mana)
                return;
        }

        switch (ev.kind)
        {
            case PhaseData.EventKind.Enemy:
                StartCoroutine(TL_Enemies(rage ? 2 : 1));
                break;

            case PhaseData.EventKind.Missile:
                StartCoroutine(TL_Missiles(rage ? 2 : 1));
                break;

            case PhaseData.EventKind.Mana:
                TL_Mana(ev.manaIndex);
                break;

            case PhaseData.EventKind.Obstacle1: TL_ObstacleMulti(obstacle1Prefab, obstacle1Points); break;
            case PhaseData.EventKind.Obstacle2: TL_ObstacleMulti(obstacle2Prefab, obstacle2Points); break;
            case PhaseData.EventKind.Obstacle3: TL_ObstacleSingle(obstacle3Prefab, obstacle3Point);  break;
            case PhaseData.EventKind.Obstacle4: TL_ObstacleMulti(obstacle4Prefab, obstacle4Points); break;
        }
    }

    // ----- Enemy -----
    IEnumerator TL_Enemies(int repeat)
    {
        if (!enemySpawnPoint || enemyPrefabs == null || enemyPrefabs.Length == 0) yield break;

        float stageMul = GameData.Instance ? GameData.Instance.GetStageSpeedMult() : 1f;

        for (int i = 0; i < Mathf.Max(1, repeat); i++)
        {
            // ✅ 적 타입 랜덤
            int idx = Random.Range(0, enemyPrefabs.Length);
            var go = Instantiate(enemyPrefabs[idx], enemySpawnPoint.position, Quaternion.identity);

            // 이동은 Mover로 책임(※ Rigidbody로 속도 주는 애면 Mover 붙이지 말 것)
            var mv = go.GetComponent<Mover>();
            if (mv)
            {
                float baseV = (idx < enemyBaseSpeeds.Length) ? enemyBaseSpeeds[idx] : 1f;
                mv.baseSpeed = baseV;                    // 타입 기본 속도
                mv.useRageBoostForEnemyOrMissile = true; // 분노 속도 반영
            }

            // 선택적: 속도 배율 메시지
            go.SendMessage("ApplySpeedMultiplier", stageMul, SendMessageOptions.DontRequireReceiver);

            yield return null;
        }
    }

    // ----- Missile -----
    IEnumerator TL_Missiles(int repeat)
    {
        if (!missilePrefab || !warningPrefab || missileSpawnPoints == null || missileSpawnPoints.Length == 0) yield break;

        // ✅ 레인 랜덤
        int lane = Random.Range(0, missileSpawnPoints.Length);
        var sp = missileSpawnPoints[lane];

        // 경고: 발사 2초 전
        var warn = Instantiate(warningPrefab, sp.position, Quaternion.identity);
        yield return new WaitForSeconds(Mathf.Max(0f, warningLeadTime));
        if (warn) Destroy(warn);

        float stageMul = GameData.Instance ? GameData.Instance.GetStageSpeedMult() : 1f;
        float rageMul  = GameData.Instance ? GameData.Instance.GetRageEnemyMissileSpeedMult() : 1f;
        float shotSpeed = baseMissileSpeed * stageMul * rageMul;

        for (int i = 0; i < Mathf.Max(1, repeat); i++)
        {
            var m = Instantiate(missilePrefab, sp.position, Quaternion.identity);
            var rb = m.GetComponent<Rigidbody2D>();
            if (rb) rb.linearVelocity = Vector2.left * shotSpeed;

            yield return null;
        }
    }

    // ----- Mana (오직 마나만 인덱스 사용) -----
    void TL_Mana(int manaIndex)
    {
        if (!manaItemPrefab || itemSpawnPoints == null || itemSpawnPoints.Length == 0) return;

        int ix = Mathf.Clamp(manaIndex, 0, itemSpawnPoints.Length - 1);
        var sp = itemSpawnPoints[ix];

        var item = Instantiate(manaItemPrefab, sp.position, Quaternion.identity);

        // 마나는 살짝 빠르게
        var mv = item.GetComponent<Mover>();
        if (mv) mv.baseSpeed = Mathf.Max(1f, mv.baseSpeed) * 1.25f;
    }

    // ----- Obstacles -----
    void TL_ObstacleMulti(GameObject prefab, Transform[] points)
    {
        if (!prefab || points == null || points.Length == 0) return;
        int ix = Random.Range(0, points.Length); // ✅ 랜덤 포인트
        Instantiate(prefab, points[ix].position, Quaternion.identity);
    }
    void TL_ObstacleSingle(GameObject prefab, Transform point)
    {
        if (!prefab || !point) return;
        Instantiate(prefab, point.position, Quaternion.identity);
    }
}
