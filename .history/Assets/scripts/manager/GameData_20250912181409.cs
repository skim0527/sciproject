using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Player (compat)")]
    [Range(1, 5)] public int selectedPlayerType = 1;
    public int[] playerLevels = new int[6];

    [Header("Stage / Phase")]
    public GameObject[] phasePrefabs;            // Phase1, Phase2, Phase3...
    public Transform spawnPoint;                 // 오른쪽 화면 끝(시작선)
    public Transform destroyPoint;               // 왼쪽 화면 끝(파괴선)
    private int currentPhaseIndex = -1;

    private GameObject lastPhaseObj;             // 마지막으로 생성한 페이즈
    private float lastPhaseWidth = 30f;          // 폭 기본값 (BoxCollider로 자동 갱신)

    [Header("Stage Timer")]
    private float stageElapsed = 0f;
    public float stageCycleSeconds = 90f;

    [Header("Stage Speed")]
    public float phaseBaseSpeed = 4f;            // 시작 이동 속도(느리면 값 낮추기)
    public float stageSpeedStep = 1.2f;          // 스테이지마다 곱해질 배율
    public float stageSpeedMult = 1f;            // 현재 누적 배율
    public int currentStageIndex = 0;
    public int maxSpeedUpStage = 5;

    [Header("Rage")]
    public bool rageMode = false;
    public float rageDuration = 15f;
    public int killsForRage = 10;
    public float rageEnemyMissileSpeedMult = 1.6f;
    public bool debugForceRage = false;
    public bool rageReady = false;

    private float rageEndTime = -1f;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    void Start()
    {
        SpawnNextPhase(); // 첫 조각
    }

    void Update()
    {
        // ---- Rage 디버그 ----
        if (debugForceRage) { debugForceRage = false; ActivateRageMode(rageDuration); }
        if (rageMode && Time.time >= rageEndTime) rageMode = false;

        // ---- 스테이지 속도 증가 ----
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

        // ---- 이어붙이기: 마지막 페이즈의 오른쪽 끝이 Spawn선 왼쪽으로 들어오면 다음 스폰 ----
        if (lastPhaseObj)
        {
            float lastWidth = MeasureWidth(lastPhaseObj, lastPhaseWidth);
            float lastRightEdge = lastPhaseObj.transform.position.x + lastWidth * 0.5f;

            if (lastRightEdge <= spawnPoint.position.x)
                SpawnNextPhase();
        }
        else
        {
            // (희귀) 뭔가로 파괴돼서 비었다면 하나 채워넣기
            SpawnNextPhase();
        }
    }

    void SpawnNextPhase()
    {
        if (phasePrefabs == null || phasePrefabs.Length == 0) return;

        currentPhaseIndex = (currentPhaseIndex + 1) % phasePrefabs.Length;
        var prefab = phasePrefabs[currentPhaseIndex];

        // 우선 임시 위치에 만들어서 폭 측정
        var newPhase = Instantiate(prefab, spawnPoint.position, Quaternion.identity);

        float newW = MeasureWidth(newPhase, lastPhaseWidth);

        // 배치 위치 재계산 (Pivot 중앙 기준)
        float newX;
        if (lastPhaseObj == null)
        {
            // 첫 조각: 왼쪽 모서리가 Spawn선에 정확히 닿도록
            newX = spawnPoint.position.x + newW * 0.5f;
        }
        else
        {
            float lastW = MeasureWidth(lastPhaseObj, lastPhaseWidth);
            float lastRightEdge = lastPhaseObj.transform.position.x + lastW * 0.5f;
            // 바로 앞 조각의 "오른쪽 끝"에 새 조각의 왼쪽 끝을 딱 붙이기
            newX = lastRightEdge + newW * 0.5f;
        }
        newPhase.transform.position = new Vector3(newX, spawnPoint.position.y, spawnPoint.position.z);

        // 스피드 적용
        var mover = newPhase.GetComponent<Mover>();
        if (!mover) mover = newPhase.AddComponent<Mover>();
        mover.baseSpeed = phaseBaseSpeed;

        // 파괴 기준 주입
        var killer = newPhase.GetComponent<Destroyer>();
        if (killer)
        {
            killer.destroyPoint = destroyPoint;
            if (killer.width <= 0f) killer.width = newW; // 자동측정값 전달
        }

        lastPhaseObj = newPhase;
        lastPhaseWidth = newW;
    }

    float MeasureWidth(GameObject go, float fallback)
    {
        if (!go) return fallback;

        var box = go.GetComponent<BoxCollider2D>();
        if (box) return box.bounds.size.x;

        var col = go.GetComponentInChildren<Collider2D>();
        if (col) return col.bounds.size.x;

        var rend = go.GetComponentInChildren<Renderer>();
        if (rend) return rend.bounds.size.x;

        return fallback > 0f ? fallback : 30f;
    }

    // --- Rage / Getters ---
    public void ActivateRageMode(float seconds)
    {
        rageMode = true; rageEndTime = Time.time + seconds; rageReady = false;
        var player = FindFirstObjectByType<Player>(); if (player) player.ActivateRageMode(seconds);
    }
    public float GetStageSpeedMult() => stageSpeedMult;
    public float GetRageEnemyMissileSpeedMult() => rageMode ? rageEnemyMissileSpeedMult : 1f;
}
