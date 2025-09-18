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

    private List<GameObject> activePhases = new List<GameObject>(); // 현재 살아있는 페이즈들
    private List<GameObject> normalQueue = new List<GameObject>();  // 노멀 큐

    [Header("Stage Speed")]
    public float phaseBaseSpeed = 1.0f;    
    public float stageSpeedStep = 1.2f;    
    public float stageSpeedMult = 1f;      
    public int currentStageIndex = 0;
    public int maxSpeedUpStage = 5;        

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

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    void Start()
    {
        StartCoroutine(StageLoop());
    }

    void Update()
    {
        if (debugForceRage)
        {
            debugForceRage = false;
            ActivateRageMode(rageDuration);
        }

        if (rageMode && Time.time >= rageEndTime)
            rageMode = false;

        // --- EndPoint에서 페이즈 삭제 ---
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

    IEnumerator StageLoop()
    {
        while (true)
        {
            // ---- 노멀 10개 ----
            for (int i = 0; i < 10; i++)
            {
                SpawnPhase(GetNextNormalPhase());
                yield return new WaitForSeconds(4f);
            }

            // ✅ 노멀 끝나고 20초 대기
            yield return new WaitForSeconds(20f);

            // ---- 스페셜 3개 ----
            for (int i = 0; i < 3; i++)
            {
                SpawnPhase(specialPhases[Random.Range(0, specialPhases.Length)]);
                yield return new WaitForSeconds(2f);
            }

            // ✅ 스페셜 끝나고 20초 대기
            yield return new WaitForSeconds(20f);

            // ---- 스테이지 속도 증가 ----
            if (currentStageIndex < maxSpeedUpStage)
            {
                stageSpeedMult *= stageSpeedStep;
                Debug.Log($"[GameData] Stage {currentStageIndex + 1} Speed = {stageSpeedMult}");
            }
            currentStageIndex++;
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
            float rightEdge = last.transform.position.x + width;
            spawnPos = new Vector3(rightEdge, spawnPoint.position.y, spawnPoint.position.z);
        }

        var newPhase = Instantiate(prefab, spawnPos, Quaternion.identity);
        var mover = newPhase.AddComponent<Mover>();
        mover.baseSpeed = phaseBaseSpeed;

        activePhases.Add(newPhase); 
    }

    // ✅ 노멀 페이즈 중복 없이 1바퀴 돌기
    GameObject GetNextNormalPhase()
    {
        if (normalQueue.Count == 0)
        {
            normalQueue = new List<GameObject>(normalPhases);
            Shuffle(normalQueue);
        }

        var prefab = normalQueue[0];
        normalQueue.RemoveAt(0);
        return prefab;
    }

    // ✅ Shuffle 함수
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
