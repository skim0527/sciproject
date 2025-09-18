using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Selected Player Type")]
    [Range(1, 5)] public int selectedPlayerType = 1;
    public int[] playerLevels = new int[6];
    public bool[] unlockedPlayers = new bool[6];

    [Header("Enemy Spawn Settings")]
    [Range(1, 7)] public int enemyTypeMin = 1;
    [Range(1, 7)] public int enemyTypeMax = 7;

    [Header("Stage / Phase")]
    public StageData allStages;
    public int currentStage = 1;         // 1-based
    public int currentPhaseIndex = 0;    // 0~10
    private int phaseCounterInStage = 0; // 0..5 (랜덤4 + 10 + 11)
    private float phaseTimer = 0f;

    [Header("Rage (분노)")]
    public bool  rageMode = false;
    public float rageDuration = 15f;
    private float rageEndTime = 0f;
    public int   killsForRage = 10;
    private int  killCount = 0;

    [Header("Score")]
    public int score = 0;

    [Header("Legacy Mana (호환용)")]
    public int mana = 0;
    public int manaMaxUpgrade = 0;

    [Header("Speed Multipliers")]
    public float stageSpeedMult = 1f;   // 스테이지 1 = 1.0
    public float stageSpeedStep = 1.3f; // 다음 스테이지 갈 때 *1.3
    public float rageEnemyMissileSpeedMult = 1.5f;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    void Update()
    {
        var stage = GetCurrentStageAsset();
        if (stage == null) return;

        // Rage 종료 처리(페이즈 진행은 평소와 동일)
        if (rageMode && Time.time >= rageEndTime)
            rageMode = false;

        // 페이즈 타이머 진행
        phaseTimer += Time.deltaTime;
        if (phaseTimer >= Mathf.Max(0.1f, stage.phaseDuration))
        {
            phaseTimer = 0f;
            AdvancePhase(stage);
        }
    }

    private void AdvancePhase(StageData.Stage stage)
    {
        // 한 스테이지는: [일반9 중 랜덤 4개] → [Phase10] → [Phase11]
        if (phaseCounterInStage < 4)
        {
            // 0~8 중 랜덤
            int next = Random.Range(0, Mathf.Min(9, stage.phases.Length));
            currentPhaseIndex = next;
            phaseCounterInStage++;
        }
        else if (phaseCounterInStage == 4)
        {
            // Phase10 (인덱스 9)
            currentPhaseIndex = Mathf.Min(9, stage.phases.Length - 1);
            phaseCounterInStage++;
        }
        else
        {
            // Phase11 (인덱스 10) 끝나면 다음 스테이지로
            currentPhaseIndex = Mathf.Min(10, stage.phases.Length - 1);
            phaseCounterInStage = 0;
            currentStage = Mathf.Clamp(currentStage + 1, 1, int.MaxValue);
            stageSpeedMult *= stageSpeedStep;
        }
    }

    // ===== 외부 인터페이스 =====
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
    }

    // ===== 데이터 접근 =====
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
        int p = Mathf.Clamp(currentPhaseIndex, 0, stage.phases.Length - 1);
        return stage.phases[p];
    }

    // 스피드 배율 (mover / 적 / 미사일에서 사용)
    public float GetStageSpeedMult() => stageSpeedMult;
    public float GetRageEnemyMissileSpeedMult() => rageMode ? rageEnemyMissileSpeedMult : 1f;
}
