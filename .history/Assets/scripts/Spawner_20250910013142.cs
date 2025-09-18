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
    public float[] enemyBaseSpeeds = {1f,1.5f,1f,1.5f,1f,1.5f,1f,1.5f};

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
                StartCoroutine(TL_Enemies(ev, rage ? 2 : 1));
                break;

            case PhaseData.EventKind.Missile:
                StartCoroutine(TL_Missiles(ev, rage ? 2 : 1));
                break;

            case PhaseData.EventKind.Mana:
                TL_Mana(ev);
                break;

            case PhaseData.EventKind.Obstacle1: TL_ObstacleMulti(obstacle1Prefab, obstacle1Points, ev); break;
            case PhaseData.EventKind.Obstacle2: TL_ObstacleMulti(obstacle2Prefab, obstacle2Points, ev); break;
            case PhaseData.EventKind.Obstacle3: TL_ObstacleSingle(obstacle3Prefab, obstacle3Point);     break;
            case PhaseData.EventKind.Obstacle4: TL_ObstacleMulti(obstacle4Prefab, obstacle4Points, ev); break;
        }
    }

    // ----- Enemy -----
    IEnumerator TL_Enemies(PhaseData.PhaseEvent ev, int repeat)
    {
        if (!enemySpawnPoint || enemyPrefabs == null || enemyPrefabs.Length == 0) yield break;

        float stageMul = GameData.Instance ? GameData.Instance.GetStageSpeedMult() : 1f;

        for (int i = 0; i < Mathf.Max(1, repeat); i++)
        {
            int idx = Mathf.Clamp(ev.enemyType - 1, 0, enemyPrefabs.Length - 1);
            var go = Instantiate(enemyPrefabs[idx], enemySpawnPoint.position, Quaternion.identity);

            // 이동은 Mover로 책임(※ Rigidbody로 속도 주는 애면 Mover 붙이지 말 것)
            var mv = go.GetComponent<Mover>();
            if (mv)
            {
                float baseV = (idx < enemyBaseSpeeds.Length) ? enemyBaseSpeeds[idx] : 1f;
                mv.baseSpeed = baseV;                    // 타입 기본 속도
                mv.useRageBoostForEnemyOrMissile = true; // 분노 속도 반영
            }

            // 옵션: 속도 배율 메세지 (있으면 받음)
            go.SendMessage("ApplySpeedMultiplier", stageMul, SendMessageOptions.DontRequireReceiver);

            yield return null;
        }
    }

    // ----- Missile -----
    IEnumerator TL_Missiles(PhaseData.PhaseEvent ev, int repeat)
    {
        if (!missilePrefab || !warningPrefab || missileSpawnPoints == null || missileSpawnPoints.Length == 0) yield break;

        int lane = Mathf.Clamp(ev.index, 0, missileSpawnPoints.Length - 1);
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

            // 미사일은 Rigidbody로 움직인다면 Mover(중복 이동) 붙이지 말 것
            yield return null;
        }
    }

    // ----- Mana -----
    void TL_Mana(PhaseData.PhaseEvent ev)
    {
        if (!manaItemPrefab || itemSpawnPoints == null || itemSpawnPoints.Length == 0) return;
        var sp = itemSpawnPoints[Mathf.Clamp(ev.index, 0, itemSpawnPoints.Length - 1)];
        var item = Instantiate(manaItemPrefab, sp.position, Quaternion.identity);

        // 마나는 살짝 빠르게
        var mv = item.GetComponent<Mover>();
        if (mv) mv.baseSpeed = Mathf.Max(1f, mv.baseSpeed) * 1.25f;
    }

    // ----- Obstacles -----
    void TL_ObstacleMulti(GameObject prefab, Transform[] points, PhaseData.PhaseEvent ev)
    {
        if (!prefab || points == null || points.Length == 0) return;
        int ix = (ev.index >= 0 && ev.index < points.Length) ? ev.index : Random.Range(0, points.Length);
        Instantiate(prefab, points[ix].position, Quaternion.identity);
    }
    void TL_ObstacleSingle(GameObject prefab, Transform point)
    {
        if (!prefab || !point) return;
        Instantiate(prefab, point.position, Quaternion.identity);
    }
}
