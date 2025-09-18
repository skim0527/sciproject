using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Player (compat)")]
    [Range(1, 5)] public int selectedPlayerType = 1;
    public int[] playerLevels = new int[6];

    [Header("Stage / Phase")]
    public GameObject[] phasePrefabs;    
    public Transform spawnPoint;         
    public Transform destroyPoint;       
    private int currentPhaseIndex = -1;

    private GameObject lastPhaseObj;     
    private float lastPhaseWidth = 30f;  // 고정 width 값 (Pivot 중앙 기준 Phase 폭)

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
            // 현재 Phase 오른쪽 끝 좌표
            float rightEdge = lastPhaseObj.transform.position.x + lastPhaseWidth * 0.5f;
            if (rightEdge <= spawnPoint.position.x)
                SpawnNextPhase();

            // 현재 Phase 왼쪽 끝 좌표
            float leftEdge = lastPhaseObj.transform.position.x - lastPhaseWidth * 0.5f;
            if (leftEdge <= destroyPoint.position.x)
            {
                Destroy(lastPhaseObj);
                lastPhaseObj = null;
            }
        }
    }

    void SpawnNextPhase()
    {
        if (phasePrefabs == null || phasePrefabs.Length == 0) return;

        currentPhaseIndex = (currentPhaseIndex + 1) % phasePrefabs.Length;
        var prefab = phasePrefabs[currentPhaseIndex];

        Vector3 spawnPos;
        if (lastPhaseObj == null)
        {
            spawnPos = spawnPoint.position;
        }
        else
        {
            // 이전 Phase의 오른쪽 끝에 붙이기
            float rightEdge = lastPhaseObj.transform.position.x + lastPhaseWidth * 0.5f;
            spawnPos = new Vector3(rightEdge + lastPhaseWidth * 0.5f, spawnPoint.position.y, spawnPoint.position.z);
        }

        var newPhase = Instantiate(prefab, spawnPos, Quaternion.identity);

        var mover = newPhase.AddComponent<Mover>();
        mover.baseSpeed = phaseBaseSpeed;

        lastPhaseObj = newPhase;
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
