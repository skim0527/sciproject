using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Player (compat)")]
    [Range(1, 5)] public int selectedPlayerType = 1;
    public int[] playerLevels = new int[6];

    [Header("Stage / Phase")]
    public GameObject[] normalPhases;   // 노멀 페이즈 프리팹들
    public GameObject[] specialPhases;  // 스페셜 페이즈 프리팹들
    public Transform spawnPoint;        // 오른쪽 화면 끝
    public Transform destroyPoint;      // 왼쪽 화면 끝

    private GameObject lastPhaseObj;

    [Header("Stage Speed")]
    public float phaseBaseSpeed = 1.0f;    // 시작 속도
    public float stageSpeedStep = 1.2f;    // 스테이지마다 곱해질 배율
    public float stageSpeedMult = 1f;      // 현재 속도 배율
    public int currentStageIndex = 0;
    public int maxSpeedUpStage = 5;        // 몇 스테이지까지 속도 증가시킬지

    [Header("Score")]
    public int score = 0;

    [Header("Rage")]
    public bool rageMode = false;
    public float rageDuration = 15f;
    public int killsForRage = 10;
    public float rageEnemyMissileSpeedMult = 1.6f;
    public bool debugForceRage = false;
    public bool rageReady = false;

    private float rageEndTime = -1f;
    private int totalKillCount = 0;
    private int killsSinceLastRage = 0;

    private bool allowSpawn = true; // ✅ StageLoop 제어용

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    void Start()
    {
        StartCoroutine(StageLoop());
    }

    // ✅ 필드 교체
    private List<GameObject> activePhases = new List<GameObject>();

    void Update()
    {
        if (debugForceRage)
        {
            debugForceRage = false;
            ActivateRageMode(rageDuration);
        }

        if (rageMode && Time.time >= rageEndTime)
            rageMode = false;

        // --- 페이즈 삭제 (모든 페이즈 관리) ---
        for (int i = activePhases.Count - 1; i >= 0; i--)
        {
            var obj = activePhases[i];
            if (!obj) { activePhases.RemoveAt(i); continue; }

            var col = obj.GetComponent<BoxCollider2D>();
            float width = col ? col.size.x : 30f;
            float leftEdge = obj.transform.position.x - width * 0.5f;

            if (leftEdge <= destroyPoint.position.x)
            {
                Destroy(obj);
                activePhases.RemoveAt(i);
            }
        }
    }

    void SpawnPhase(GameObject prefab)
    {
        if (!prefab) return;

        Vector3 spawnPos;
        if (activePhases.Count == 0)
        {
            spawnPos = spawnPoint.position;
        }
        else
        {
            var last = activePhases[activePhases.Count - 1];
            var col = last.GetComponent<BoxCollider2D>();
            float width = col ? col.size.x : 30f;
            float rightEdge = last.transform.position.x + width * 0.99f;
            spawnPos = new Vector3(rightEdge, spawnPoint.position.y, spawnPoint.position.z);
        }

        var newPhase = Instantiate(prefab, spawnPos, Quaternion.identity);
        var mover = newPhase.AddComponent<Mover>();
        mover.baseSpeed = phaseBaseSpeed;

        activePhases.Add(newPhase); // ✅ 리스트에 추가
    }


    IEnumerator StageLoop()
    {
        while (true)
        {
            // ---- 노멀 6개 (중복 없음) ----
            List<GameObject> normals = new List<GameObject>(normalPhases);
            Shuffle(normals);
            for (int i = 0; i < 6 && i < normals.Count; i++)
            {
                SpawnPhase(normals[i]);
                yield return new WaitForSeconds(2f);
            }

            // ✅ Phase6 스폰 끝 → 더 이상 스폰하지 않음
            allowSpawn = false;

            // 20초 대기
            yield return new WaitForSeconds(20f);

            // ---- 스페셜 3개 (중복 없음) ----
            List<GameObject> specials = new List<GameObject>(specialPhases);
            Shuffle(specials);
            for (int i = 0; i < 3 && i < specials.Count; i++)
            {
                SpawnPhase(specials[i]);
                yield return new WaitForSeconds(2f);
            }

            // 20초 대기
            yield return new WaitForSeconds(20f);

            // ✅ 다음 스테이지에서는 다시 스폰 허용
            allowSpawn = true;

            // ---- 스테이지 속도 증가 ----
            if (currentStageIndex < maxSpeedUpStage)
            {
                stageSpeedMult *= stageSpeedStep;
                Debug.Log($"[GameData] Stage {currentStageIndex+1} Speed = {stageSpeedMult}");
            }
            currentStageIndex++;
        }
    }


    // ✅ Fisher-Yates Shuffle
    private void Shuffle(List<GameObject> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            var tmp = list[i];
            list[i] = list[j];
            list[j] = tmp;
        }
    }

    // ========== Rage / Score ==========
    public void OnEnemyKilled()
    {
        totalKillCount++;
        killsSinceLastRage++;
        score += 2;

        if (!rageMode && !rageReady && killsSinceLastRage >= killsForRage)
            rageReady = true;
    }

    public void OnManaPicked()
    {
        score += 1;
    }

    public void ActivateRageMode(float seconds)
    {
        rageMode = true;
        rageEndTime = Time.time + seconds;
        rageReady = false;
        killsSinceLastRage = 0;

        var player = FindFirstObjectByType<Player>();
        if (player != null)
            player.ActivateRageMode(seconds);
    }

    public float GetStageSpeedMult() => stageSpeedMult;
    public float GetRageEnemyMissileSpeedMult() => rageMode ? rageEnemyMissileSpeedMult : 1f;
}
