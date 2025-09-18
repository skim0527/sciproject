using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Player State")]
    public int selectedPlayerType = 1;   // 1~5
    public int[] playerLevels = new int[6]; 
    public int mana = 0;
    public int manaMaxUpgrade = 0;

    [Header("Enemy Spawn Type Range")]
    [Range(1, 7)] public int enemyTypeMin = 1;
    [Range(1, 7)] public int enemyTypeMax = 7;

    [Header("Phase Set (Scriptable)")]
    public StageData allPhases;         // PhaseData[] 만 보유한 SO
    public int currentPhase = 0;        // 0~8은 일반, 9=Phase10, 10=Phase11

    [Header("Timers")]
    public float phaseDuration = 15f;   // 페이즈 길이
    public float stageDuration = 90f;   // 1분 30초마다 속도 업 (무한)

    [Header("Speed Multipliers")]
    public float stageSpeedMult = 1f;   // 현재 누적 배율
    public float stageSpeedStep = 1.3f; // stageDuration마다 ×1.3

    [Header("Rage (분노)")]
    public bool  rageMode = false;
    public float rageDuration = 15f;
    public int   killsForRage = 10;     // 누적 10킬
    public float rageEnemyMissileSpeedMult = 1.5f;

    [Header("Score (UI에서 읽어 사용)")]
    public int score = 0;

    // 내부
    float phaseTimer = 0f;
    float stageTimer = 0f;
    int   totalKillCount = 0;
    float rageEndTime = 0f;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    void Update()
    {
        // Rage 종료 체크
        if (rageMode && Time.time >= rageEndTime)
        {
            rageMode = false;
            phaseTimer = 0f; // 끝나면 바로 다음 페이즈로 자연스럽게 전환되도록 리셋
        }

        float dt = Time.deltaTime;

        // Rage 중에는 페이즈 고정(이벤트만 다르게 처리)
        if (!rageMode)
        {
            phaseTimer += dt;
            if (phaseTimer >= phaseDuration)
            {
                phaseTimer = 0f;
                PickNextNormalPhase();
            }
        }

        // 90초마다 전체 속도 1.3배 (무한 누적)
        stageTimer += dt;
        if (stageTimer >= stageDuration)
        {
            stageTimer = 0f;
            stageSpeedMult *= stageSpeedStep;
        }
    }

    // 일반 모드에서 0~8 중 순차(원하면 Random.Range(0,9)로 변경)
    void PickNextNormalPhase()
    {
        if (allPhases == null || allPhases.phases == null || allPhases.phases.Length == 0) return;
        int normalCount = Mathf.Min(9, allPhases.phases.Length);
        if (normalCount <= 0) return;

        currentPhase = (currentPhase + 1) % normalCount;
    }

    // ===== 외부에서 호출되는 간단 훅 =====
    public void OnEnemyKilled()
    {
        totalKillCount++;
        AddScore(2);
        if (!rageMode && totalKillCount >= killsForRage)
            ActivateRageMode(rageDuration);
    }

    public void OnManaPicked() => AddScore(1);

    public void AddScore(int amount) => score = Mathf.Max(0, score + amount);

    public void ActivateRageMode(float duration)
    {
        rageMode = true;
        rageEndTime = Time.time + Mathf.Max(0.1f, duration);
    }

    // ===== Spawner에서 쓰는 헬퍼 =====
    public PhaseData GetCurrentPhaseData()
    {
        if (allPhases == null || allPhases.phases == null || allPhases.phases.Length == 0) return null;
        int idx = Mathf.Clamp(currentPhase, 0, allPhases.phases.Length - 1);
        return allPhases.phases[idx];
    }

    public float GetStageSpeedMult() => stageSpeedMult;
    public float GetRageEnemyMissileSpeedMult() => (rageMode ? rageEnemyMissileSpeedMult : 1f);
}
