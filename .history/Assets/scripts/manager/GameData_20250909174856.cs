using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Selected Player Type")]
    [Range(1, 5)] public int selectedPlayerType = 1;
    public int[] playerLevels = new int[6];   // 0 미사용
    public bool[] unlockedPlayers = new bool[6];

    [Header("Enemy Spawn Settings")]
    [Range(1, 7)] public int enemyTypeMin = 1;
    [Range(1, 7)] public int enemyTypeMax = 7;

    [Header("Stage Settings")]
    public StageData allStages;     // StageData ScriptableObject (Stage1~…)
    public int currentStage = 1;    // 1부터 시작
    public int currentPhase = 0;    // 현재 사용 중인 페이즈 인덱스
    public float phaseDuration = 15f;   // ✅ 페이즈 길이: 15초
    public float stageDuration = 60f;   // ✅ 60초마다 스테이지 +1 (속도 증가)
    private float phaseTimer = 0f;
    private float stageTimer = 0f;

    [Header("Rage (분노)")]
    public bool rageMode = false;
    public float rageDuration = 15f;
    private float rageEndTime = 0f;
    public int killsForRage = 10;   // ✅ 누적 10킬이면 분노 발동
    private int killCount = 0;

    [Header("Score")]
    public int score = 0;

    [Header("Legacy Mana (for Player.cs compatibility)")]
    public int mana = 0;
    public int manaMaxUpgrade = 0;


    [Header("Speed Multipliers")]
    [Tooltip("스테이지가 오를 때마다 전체 속도 배율 (배경/바닥/이동체 등)")]
    public float stageSpeedMult = 1f;          // Stage 1 = 1.0
    public float stageSpeedStep = 1.2f;        // Stage +1마다 곱
    [Tooltip("분노 모드에서 적/미사일 속도 배율")]
    public float rageEnemyMissileSpeedMult = 1.5f;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); }
    }

    void Update()
    {
        if (allStages == null || allStages.stages == null || allStages.stages.Length == 0)
            return;

        // ---------- Rage 타이머 ----------
        if (rageMode && Time.time >= rageEndTime)
        {
            rageMode = false;
            // 분노가 끝나면 바로 다음 페이즈를 다시 랜덤으로 뽑도록 타이머 초기화
            phaseTimer = 0f;
        }

        // ---------- 스테이지/페이즈 타이머 ----------
        float dt = Time.deltaTime;

        // 평범모드일 때만 페이즈 타이머 진행(분노 중엔 페이즈 고정)
        if (!rageMode)
        {
            phaseTimer += dt;
            if (phaseTimer >= phaseDuration)
            {
                phaseTimer = 0f;
                PickNextNormalPhase();
            }
        }

        stageTimer += dt;
        if (stageTimer >= stageDuration)
        {
            stageTimer = 0f;
            currentStage++;
            stageSpeedMult *= stageSpeedStep;   // ✅ 스테이지 오르면 속도만 빨라짐
        }
    }

    // ---------- 페이즈 선택 (평범 모드 시 9개 중 랜덤) ----------
    private void PickNextNormalPhase()
    {
        var stage = GetCurrentStageAsset();
        if (stage == null || stage.phases == null || stage.phases.Length == 0)
            return;

        int max = Mathf.Min(9, stage.phases.Length);

        // 랜덤 ❌ → 순차 ⭕
        currentPhase++;
        if (currentPhase >= max)
            currentPhase = 0; // 9 끝나면 다시 1부터
    }

    // ========= 외부에서 쓰는 인터페이스 =========
    public void AddScore(int amount)
    {
        score = Mathf.Max(0, score + amount);
    }

    public void OnEnemyKilled()
    {
        killCount++;
        AddScore(2); // 적 처치 +2점

        if (!rageMode && killCount >= killsForRage)
            ActivateRageMode(rageDuration);
    }

    public void OnManaPicked()  // 아이템이 호출
    {
        AddScore(1); // 마나 +1점
    }

    public void ActivateRageMode(float duration)
    {
        rageMode = true;
        rageEndTime = Time.time + duration;

        // 분노 중엔 “적+미사일 위주 페이즈”가 나오도록 현재 페이즈 유지 + 스폰만 변형
        // 필요하면 분노 전용 페이즈 인덱스를 강제로 지정해도 됨.
    }

    // ---------- Stage/Phase 데이터 접근 ----------
    public StageData.Stage GetCurrentStageAsset()
    {
        if (allStages == null || allStages.stages == null || allStages.stages.Length == 0)
            return null;

        int s = Mathf.Clamp(currentStage - 1, 0, allStages.stages.Length - 1);
        return allStages.stages[s];
    }

    public PhaseData GetCurrentPhaseData()
    {
        var stage = GetCurrentStageAsset();
        if (stage == null || stage.phases == null || stage.phases.Length == 0)
            return null;

        int p = Mathf.Clamp(currentPhase, 0, stage.phases.Length - 1);
        return stage.phases[p];
    }

    /// <summary>
    /// Spawner가 반드시 이 함수로 페이즈를 받아서 사용하세요.
    /// Rage 중이면: 적/미사일 2배, 장애물 0, 속도는 Spawner 쪽에서 1.5배 처리
    /// </summary>
    public PhaseData GetPhaseForSpawner()
    {
        PhaseData basePhase = GetCurrentPhaseData();
        if (basePhase == null) return null;

        if (!rageMode) return basePhase;

        // Rage: 적/미사일만 강조, 수량 2배
        PhaseData clone = new PhaseData();
        clone.enemyCount           = basePhase.enemyCount * 2;
        clone.enemySpawnRate       = basePhase.enemySpawnRate;

        clone.upBigObstacleCount   = 0;
        clone.downBigObstacleCount = 0;
        clone.shortObstacleCount   = 0;
        clone.missileObstacleCount = Mathf.Max(1, basePhase.missileObstacleCount * 2);

        clone.obstacleSpawnRate    = basePhase.obstacleSpawnRate;
        clone.spawnManaItem        = false; // 분노 중엔 마나 없음
        clone.baseScrollSpeed      = basePhase.baseScrollSpeed;

        return clone;
    }

    // 스피드 배율 헬퍼 (이동체/스크롤러가 참조해서 곱해 쓰면 됨)
    public float GetStageSpeedMult() => stageSpeedMult;
    public float GetRageEnemyMissileSpeedMult() => rageMode ? rageEnemyMissileSpeedMult : 1f;

#if UNITY_EDITOR
    void OnValidate()
    {
        if (enemyTypeMin > enemyTypeMax) enemyTypeMin = enemyTypeMax;
    }
#endif
}
