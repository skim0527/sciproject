using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Selected Player Type")]
    [Range(1, 5)] public int selectedPlayerType = 1;
    public int[] playerLevels = new int[6];
    public bool[] unlockedPlayers = new bool[6];

    [Header("Enemy Spawn Range (Prefab index 1..N)")]
    [Range(1, 7)] public int enemyTypeMin = 1;
    [Range(1, 7)] public int enemyTypeMax = 7;

    [Header("Stage Data")]
    public StageData allStages;
    public int currentStage = 1;    // 1부터
    public int currentPhase = 0;    // 현재 페이즈 인덱스

    [Tooltip("60초마다 Stage+1 (속도만 상승)")]
    public float stageDuration = 60f;
    private float stageTimer = 0f;

    private float phaseTimer = 0f;  // 현재 페이즈 경과시간 (타임라인 모드)
    public float PhaseDuration =>
    (GetCurrentStageAsset() != null) ? GetCurrentStageAsset().phaseDuration : 15f;

    [Header("Rage (분노)")]
    public bool rageMode = false;
    public float rageDuration = 15f;
    private float rageEndTime = 0f;
    public int killsForRage = 10;   // 누적 10킬 시 분노
    private int killCount = 0;

    [Header("Score")]
    public int score = 0;

    [Header("Compat for Player.cs (그대로 둠)")]
    public int mana = 0;
    public int manaMaxUpgrade = 0;

    [Header("Speed Multipliers")]
    public float stageSpeedMult = 1f;   // Stage 1 = 1.0
    public float stageSpeedStep = 1.2f; // Stage up 시 곱
    public float rageEnemyMissileSpeedMult = 1.5f; // 분노 시 적/미사일 속도 배수

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); }
    }

    void Update()
    {
        if (allStages == null || allStages.stages == null || allStages.stages.Length == 0) return;

        float dt = Time.deltaTime;

        // --- Rage timer ---
        if (rageMode && Time.time >= rageEndTime)
        {
            rageMode = false;
            phaseTimer = 0f; // 분노가 끝나면 바로 다음 페이즈를 새로 시작한 느낌으로
        }

        // --- Phase timer (평범일 때만 진행) ---
        if (!rageMode)
        {
            phaseTimer += dt;
            if (phaseTimer >= PhaseDuration)
            {
                phaseTimer = 0f;
                NextNormalPhase();   // 앞 9개 페이즈를 순환(또는 랜덤)
            }
        }

        // --- Stage timer ---
        stageTimer += dt;
        if (stageTimer >= stageDuration)
        {
            stageTimer = 0f;
            currentStage++;
            stageSpeedMult *= stageSpeedStep;   // 속도만 증가
        }
    }

    private void NextNormalPhase()
    {
        var stage = GetCurrentStageAsset();
        if (stage == null || stage.phases == null || stage.phases.Length == 0) return;

        int normalCount = Mathf.Min(9, stage.phases.Length); // 앞 9개를 평범 페이즈로 사용
        // 순차
        currentPhase++;
        if (currentPhase >= normalCount) currentPhase = 0;

        // 랜덤으로 원하면 아래 한 줄만 사용:
        // currentPhase = Random.Range(0, normalCount);
    }

    // ========== 외부 인터페이스 ==========
    public void AddScore(int amount) => score = Mathf.Max(0, score + amount);

    public void OnEnemyKilled()
    {
        killCount++;
        AddScore(2);
        if (!rageMode && killCount >= killsForRage)
            ActivateRageMode(rageDuration);
    }

    public void OnManaPicked() => AddScore(1);

    public void ActivateRageMode(float duration)
    {
        rageMode = true;
        rageEndTime = Time.time + (duration > 0 ? duration : rageDuration);
        // 분노 중엔 Spawner가 장애물/마나를 자동 무시하고 적/미사일만 2배 처리합니다.
    }

    // ========== 헬퍼 ==========
    public StageData.Stage GetCurrentStageAsset()
    {
        if (allStages == null || allStages.stages == null || allStages.stages.Length == 0) return null;
        int s = Mathf.Clamp(currentStage - 1, 0, allStages.stages.Length - 1);
        return allStages.stages[s];
    }

    public PhaseData GetCurrentPhaseData()
    {
        var stage = GetCurrentStageAsset();
        if (stage == null || stage.phases == null || stage.phases.Length == 0) return null;
        int p = Mathf.Clamp(currentPhase, 0, stage.phases.Length - 1);
        return stage.phases[p];
    }

    // Spawner는 반드시 이걸로 현재 페이즈를 조회
    public PhaseData GetPhaseForSpawner() => GetCurrentPhaseData();

    public float GetStageSpeedMult() => stageSpeedMult;
    public float GetRageEnemyMissileSpeedMult() => rageMode ? rageEnemyMissileSpeedMult : 1f;
}
