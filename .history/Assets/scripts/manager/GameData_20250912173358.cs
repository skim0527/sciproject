using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Player (compat)")]
    [Range(1, 5)] public int selectedPlayerType = 1;
    public int[] playerLevels = new int[6];

    [Header("Stage / Phase")]
    public GameObject[] phasePrefabs;    // Inspector에 Phase 프리팹들 등록
    public Transform spawnPoint;         // 오른쪽 화면 끝
    public Transform destroyPoint;       // 왼쪽 화면 끝
    private int currentPhaseIndex = -1;

    private GameObject lastPhaseObj;     // 마지막으로 생성된 Phase
    private float lastPhaseWidth = 27.3f; // 고정 width 값 (Phase 폭)

    [Header("Stage Timer")]
    private float stageElapsed = 0f;         // 스테이지 진행 시간 누적
    public float stageCycleSeconds = 90f;    // 한 스테이지 길이 (초)

    [Header("Stage Speed")]
    public float phaseBaseSpeed = 1.0f;   // 시작 속도
    public float stageSpeedStep = 1.2f;   // 스테이지마다 곱해질 배율
    public float stageSpeedMult = 1f;     // 현재 속도 배율
    public int currentStageIndex = 0;
    public int maxSpeedUpStage = 5;       // 몇 스테이지까지 속도 증가시킬지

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
        // 첫 Phase 생성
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
            float rightEdge = lastPhaseObj.transform.position.x + lastPhaseWidth * 0.5f;

            // 현재 Phase 오른쪽 끝이 spawnPoint 왼쪽으로 들어오면 → 다음 Phase 생성
            if (rightEdge <= spawnPoint.position.x)
                SpawnNextPhase();

            float leftEdge = lastPhaseObj.transform.position.x - lastPhaseWidth * 0.5f;

            // 현재 Phase 왼쪽 끝이 destroyPoint를 지나가면 → 파괴
            if (leftEdge <= destroyPoint.position.x)
            {
                Destroy(lastPhaseObj);
                lastPhaseObj = null; // 참조 제거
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
            // 첫 번째는 spawnPoint에서 시작
            spawnPos = spawnPoint.position;
        }
        else
        {
            // 바로 앞 Phase 오른쪽 끝에 붙이기
            float rightEdge = lastPhaseObj.transform.position.x + lastPhaseWidth;
            spawnPos = new Vector3(rightEdge, spawnPoint.position.y, spawnPoint.position.z);
        }

        var newPhase = Instantiate(prefab, spawnPos, Quaternion.identity);

        // Mover 붙이기 (속도 반영)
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
