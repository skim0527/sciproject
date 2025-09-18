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
    public GameObject[] phasePrefabs;       // Inspector에 Phase 프리팹들 등록
    public Transform spawnPoint;            // 오른쪽 화면 끝
    public Transform destroyPoint;          // 왼쪽 화면 끝
    private int currentPhaseIndex = -1;

    private GameObject lastPhaseObj;        // 마지막으로 생성된 Phase
    private float lastPhaseWidth;           // 마지막 Phase의 크기

    [Header("Stage Speed")]
    public int currentStageIndex = 0;
    public float stageSpeedStep = 1.2f;     // 스테이지마다 속도 증가 배율
    public float stageSpeedMult = 1f;       // 현재 속도 배율
    public int maxSpeedUpStage = 5;         // 5스테이지까지 속도 증가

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
        SpawnNextPhase(); // 게임 시작 시 첫 Phase 생성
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

        // Phase 이어붙이기 체크
        if (lastPhaseObj != null)
        {
            float traveled = spawnPoint.position.x - lastPhaseObj.transform.position.x;
            if (traveled >= lastPhaseWidth)  // 지난 Phase만큼 이동하면 다음 Phase 생성
            {
                SpawnNextPhase();
            }

            if (lastPhaseObj.transform.position.x <= destroyPoint.position.x - lastPhaseWidth)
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
        //var newPhase = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        var newPhase = Instantiate(prefab, new Vector3(0, 0, 0), Quaternion.identity);
        Debug.Log($"[GameData] Spawned {prefab.name} at {spawnPoint.position}");
        
        // Phase 크기 측정 (Collider2D 또는 Renderer bounds 사용)
        float width = 27.3f; // 기본값
        var col = newPhase.GetComponentInChildren<Collider2D>();
        if (col != null) width = col.bounds.size.x;
        else
        {
            var rend = newPhase.GetComponentInChildren<Renderer>();
            if (rend != null) width = rend.bounds.size.x;
        }

        // Mover 붙이기
        var mover = newPhase.AddComponent<Mover>();
        mover.baseSpeed = 3f;

        lastPhaseObj = newPhase;
        lastPhaseWidth = width;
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
