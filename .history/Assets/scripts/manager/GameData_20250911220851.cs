using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Player (compat)")]
    [Range(1, 5)] public int selectedPlayerType = 1;
    public int[] playerLevels = new int[6];
    public int mana = 0;
    public int manaMaxUpgrade = 0;

    [Header("Stage / Phase")]
    public GameObject[] phasePrefabs;    // Inspector에 Phase 프리팹들 등록
    public Transform spawnPoint;         // 오른쪽 화면 끝
    public Transform destroyPoint;       // 왼쪽 화면 끝
    private int currentPhaseIndex = -1;

    private GameObject lastPhaseObj;     // 마지막으로 생성된 Phase
    private float lastPhaseWidth = 27.3f; // 고정 width 값

    [Header("Stage Speed")]
    public int currentStageIndex = 0;
    public float stageSpeedStep = 1.2f;  
    public float stageSpeedMult = 1f;    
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
        // 첫 Phase 생성
        SpawnNextPhase();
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

        // 마지막 Phase가 화면 왼쪽 절반쯤 도달하면 다음 Phase 붙이기
        if (lastPhaseObj != null)
        {
            float rightEdge = lastPhaseObj.transform.position.x + lastPhaseWidth * 0.5f;
            if (rightEdge <= spawnPoint.position.x)
            {
                SpawnNextPhase();
            }

            // Phase가 화면 완전히 나가면 삭제
            float leftEdge = lastPhaseObj.transform.position.x - lastPhaseWidth * 0.5f;
            if (leftEdge <= destroyPoint.position.x)
            {
                Destroy(lastPhaseObj);
            }
        }
    }

    void SpawnNextPhase()
    {
        if (phasePrefabs == null || phasePrefabs.Length == 0) return;

        currentPhaseIndex = (currentPhaseIndex + 1) % phasePrefabs.Length;
        var prefab = phasePrefabs[currentPhaseIndex];

        // 오른쪽 화면 끝에서 스폰
        Vector3 spawnPos = spawnPoint.position + Vector3.right * (lastPhaseWidth * 0.5f);
        var newPhase = Instantiate(prefab, spawnPos, Quaternion.identity);

        Debug.Log($"[GameData] Spawned {prefab.name} at {spawnPos}");

        // Mover 붙이기
        var mover = newPhase.AddComponent<Mover>();
        mover.baseSpeed = 3f;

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

        var player = FindObjectOfType<Player>();
        if (player != null)
            player.ActivateRageMode(seconds);
    }

    // ========== Speed Getter ==========
    public float GetStageSpeedMult() => stageSpeedMult;
    public float GetRageEnemyMissileSpeedMult() => rageMode ? rageEnemyMissileSpeedMult : 1f;
}
