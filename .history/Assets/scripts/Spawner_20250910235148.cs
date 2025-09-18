using UnityEngine;
using System.Collections;
using System.Linq;

public class Spawner : MonoBehaviour
{
    [Header("Enemy")]
    public GameObject[] enemyPrefabs;     
    public Transform enemySpawnPoint;     // ✅ 무조건 이 위치에서만 스폰

    [Header("Enemy Base Speeds (index=type-1)")]
    // 요구: 1,1.5,1,1.5,1,1.5,1,1.5
    public float[] enemyBaseSpeeds = {3f, 4f, 3f, 4f, 3f, 4f, 3f, 4f};

    [Header("Obstacle Base Speeds (7 types)")]
    // BigO, BigOleft, BigOright, MiddleO, MiddleOleft, MiddleOright, SmallO
    public float[] obstacleBaseSpeeds = {3f, 3f, 3f, 3f, 3f, 3f, 3f};

    [Header("Mana Speed Multiplier")]
    public float manaSpeed = 3f;

    [Header("Obstacles (7 types)")]
    public GameObject BigOPrefab; 
    public GameObject BigOleftPrefab;  
    public GameObject BigOrightPrefab; 
    public GameObject MiddleOPrefab; 
    public GameObject MiddleOleftPrefab;
    public GameObject MiddleOrightPrefab;
    public GameObject SmallOPrefab; 

    [Header("Shared Spawn Points (Mana + Obstacles + Missile)")]
    public Transform[] sharedSpawnPoints;  

    [Header("Missile")]
    public GameObject warningPrefab;
    public GameObject missilePrefab;
    public float baseMissileSpeed = 14f;     
    public float warningLeadTime = 2f;       

    [Header("Item")]
    public GameObject manaItemPrefab;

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
            if (ev.kind == PhaseData.EventKind.BigO ||
                ev.kind == PhaseData.EventKind.BigOleft ||
                ev.kind == PhaseData.EventKind.BigOright ||
                ev.kind == PhaseData.EventKind.MiddleO ||
                ev.kind == PhaseData.EventKind.MiddleOleft ||
                ev.kind == PhaseData.EventKind.MiddleOright ||
                ev.kind == PhaseData.EventKind.SmallO ||
                ev.kind == PhaseData.EventKind.Mana)
                return;
        }

        switch (ev.kind)
        {
            case PhaseData.EventKind.Enemy:
                StartCoroutine(TL_Enemy()); // ✅ 무조건 하나만
                break;

            case PhaseData.EventKind.Missile:
                StartCoroutine(TL_Missile(ev.spawnIndex)); // ✅ spawnIndex 사용
                break;

            case PhaseData.EventKind.Mana:
                TL_Mana(ev.spawnIndex);
                break;

            case PhaseData.EventKind.BigO:        
                TL_Obstacle(BigOPrefab, ev.spawnIndex, 0); break;
            case PhaseData.EventKind.BigOleft:    
                TL_Obstacle(BigOleftPrefab, ev.spawnIndex, 1); break;
            case PhaseData.EventKind.BigOright:   
                TL_Obstacle(BigOrightPrefab, ev.spawnIndex, 2); break;
            case PhaseData.EventKind.MiddleO:     
                TL_Obstacle(MiddleOPrefab, ev.spawnIndex, 3); break;
            case PhaseData.EventKind.MiddleOleft: 
                TL_Obstacle(MiddleOleftPrefab, ev.spawnIndex, 4); break;
            case PhaseData.EventKind.MiddleOright:
                TL_Obstacle(MiddleOrightPrefab, ev.spawnIndex, 5); break;
            case PhaseData.EventKind.SmallO:      
                TL_Obstacle(SmallOPrefab, ev.spawnIndex, 6); break;
        }
    }

    // ----- Enemy (항상 enemySpawnPoint에서) -----
    IEnumerator TL_Enemy()
    {
        if (!enemySpawnPoint || enemyPrefabs == null || enemyPrefabs.Length == 0) yield break;

        float stageMul = GameData.Instance ? GameData.Instance.GetStageSpeedMult() : 1f;

        int idx = Random.Range(0, enemyPrefabs.Length);
        var go = Instantiate(enemyPrefabs[idx], enemySpawnPoint.position, Quaternion.identity);

        var mv = go.GetComponent<Mover>();
        if (mv)
        {
            float baseV = (idx < enemyBaseSpeeds.Length) ? enemyBaseSpeeds[idx] : 1f;
            mv.baseSpeed = baseV;
            mv.useRageBoostForEnemyOrMissile = true;
        }

        go.SendMessage("ApplySpeedMultiplier", stageMul, SendMessageOptions.DontRequireReceiver);

        yield return null;
    }

    // ----- Missile (PhaseData.spawnIndex 기반) -----
    IEnumerator TL_Missile(int spawnIndex)
    {
        if (!missilePrefab || !warningPrefab || sharedSpawnPoints == null || sharedSpawnPoints.Length == 0) yield break;

        int ix = Mathf.Clamp(spawnIndex, 0, sharedSpawnPoints.Length - 1);
        var sp = sharedSpawnPoints[ix];

        // 경고: 발사 2초 전
        var warn = Instantiate(warningPrefab, sp.position, Quaternion.identity);
        yield return new WaitForSeconds(Mathf.Max(0f, warningLeadTime));
        if (warn) Destroy(warn);

        float stageMul = GameData.Instance ? GameData.Instance.GetStageSpeedMult() : 1f;
        float rageMul  = GameData.Instance ? GameData.Instance.GetRageEnemyMissileSpeedMult() : 1f;
        float shotSpeed = baseMissileSpeed * stageMul * rageMul;

        var m = Instantiate(missilePrefab, sp.position, Quaternion.identity);
        var rb = m.GetComponent<Rigidbody2D>();
        if (rb) rb.linearVelocity = Vector2.left * shotSpeed;
    }

    // ----- Mana -----
    void TL_Mana(int spawnIndex)
    {
        if (!manaItemPrefab || sharedSpawnPoints == null || sharedSpawnPoints.Length == 0) return;

        int ix = Mathf.Clamp(spawnIndex, 0, sharedSpawnPoints.Length - 1);
        var sp = sharedSpawnPoints[ix];

        var item = Instantiate(manaItemPrefab, sp.position, Quaternion.identity);

        // ✅ 코드에서 manaSpeed로 조절
        var mv = item.GetComponent<Mover>();
        if (mv) mv.baseSpeed = Mathf.Max(1f, mv.baseSpeed) * manaSpeed;
    }


    // ----- Obstacles -----
    void TL_Obstacle(GameObject prefab, int spawnIndex, int typeIndex)
    {
        if (!prefab || sharedSpawnPoints == null || sharedSpawnPoints.Length == 0) return;

        int ix = Mathf.Clamp(spawnIndex, 0, sharedSpawnPoints.Length - 1);
        var sp = sharedSpawnPoints[ix];
        Vector3 pos = sp.position;

        Collider2D hit = Physics2D.OverlapCircle(pos, 0.1f, LayerMask.GetMask("Obstacle"));
        if (hit != null) return;

        var go = Instantiate(prefab, pos, Quaternion.identity);

        // ✅ 속도 적용
        var mv = go.GetComponent<Mover>();
        if (mv && typeIndex < obstacleBaseSpeeds.Length)
            mv.baseSpeed = obstacleBaseSpeeds[typeIndex];
    }

}
