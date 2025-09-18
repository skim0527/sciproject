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
    public GameObject[] specialPhases;  // 특별 페이즈 프리팹들
    public Transform spawnPoint;        // 오른쪽 화면 끝
    public Transform destroyPoint;      // 왼쪽 화면 끝

    private Queue<GameObject> phaseQueue = new Queue<GameObject>(); // 현재 스테이지 큐
    private GameObject lastPhaseObj;

    [Header("Stage Timer")]
    private float stageElapsed = 0f;
    public float stageCycleSeconds = 90f;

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
        PrepareStage(); // 첫 스테이지 준비
        SpawnNextPhase();
    }

    void Update()
    {
        // --- Rage 모드 ---
        if (debugForceRage)
        {
            debugForceRage = false;
            ActivateRageMode(rageDuration);
        }
        if (rageMode && Time.time >= rageEndTime)
            rageMode = false;

        // --- 스테이지 진행 시간 ---
        stageElapsed += Time.deltaTime;
        if (stageElapsed >= stageCycleSeconds)
        {
            stageElapsed = 0f;
            currentStageIndex++;

            if (currentStageIndex <= maxSpeedUpStage)
            {
                stageSpeedMult *= stageSpeedStep;
                Debug.Log($"[GameData] Stage {currentStageIndex} → Speed x{stageSpeedMult:F2}");
            }
        }

        // --- 페이즈 이어붙이기 ---
        if (lastPhaseObj != null)
        {
            var col = lastPhaseObj.GetComponent<BoxCollider2D>();
            float width = col ? col.size.x : 30f;
            float rightEdge = lastPhaseObj.transform.position.x + width * 0.5f;
            float leftEdge  = lastPhaseObj.transform.position.x - width * 0.5f;

            if (rightEdge <= spawnPoint.position.x)
                SpawnNextPhase();

            if (leftEdge <= destroyPoint.position.x)
            {
                Destroy(lastPhaseObj);
                lastPhaseObj = null;
            }
        }
    }

    // ========== 스테이지 준비 ==========
    void PrepareStage()
    {
        currentStageIndex++;

        // 속도 증가 (5스테이지까지만)
        if (currentStageIndex <= maxSpeedUpStage)
            stageSpeedMult *= stageSpeedStep;

        Debug.Log($"Stage {currentStageIndex} 시작! 속도 x{stageSpeedMult}");

        phaseQueue.Clear();

        // 노멀 6개 랜덤
        for (int i = 0; i < 6; i++)
        {
            var prefab = normalPhases[Random.Range(0, normalPhases.Length)];
            phaseQueue.Enqueue(prefab);
        }

        // 특별 3개 랜덤
        for (int i = 0; i < 3; i++)
        {
            var prefab = specialPhases[Random.Range(0, specialPhases.Length)];
            phaseQueue.Enqueue(prefab);
        }
    }

    // ========== 페이즈 스폰 ==========
    void SpawnNextPhase()
    {
        if (phaseQueue.Count == 0)
        {
            // 스테이지 끝났으면 새로 준비
            PrepareStage();
        }

        var prefab = phaseQueue.Dequeue();

        Vector3 spawnPos;
        if (lastPhaseObj == null)
        {
            spawnPos = spawnPoint.position;
        }
        else
        {
            var col = lastPhaseObj.GetComponent<BoxCollider2D>();
            float width = col ? col.size.x : 30f;
            float rightEdge = lastPhaseObj.transform.position.x + width;
            spawnPos = new Vector3(rightEdge, spawnPoint.position.y, spawnPoint.position.z);
        }

        var newPhase = Instantiate(prefab, spawnPos, Quaternion.identity);

        var mover = newPhase.AddComponent<Mover>();
        mover.baseSpeed = phaseBaseSpeed;

        // 👉 2초 후 활성화
        newPhase.SetActive(false);
        StartCoroutine(ActivateAfterDelay(newPhase, 2f));

        lastPhaseObj = newPhase;
    }

    private IEnumerator ActivateAfterDelay(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (obj) obj.SetActive(true);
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

    // ========== Speed Getter ==========
    public float GetStageSpeedMult() => stageSpeedMult;
    public float GetRageEnemyMissileSpeedMult() => rageMode ? rageEnemyMissileSpeedMult : 1f;
}
