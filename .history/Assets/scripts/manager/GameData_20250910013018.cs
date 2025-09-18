using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    // ---------- Player (기존 스크립트 호환용 최소 필드) ----------
    [Header("Player (compat)")]
    [Range(1,5)] public int selectedPlayerType = 1;
    public int[] playerLevels = new int[6];
    public int mana = 0;
    public int manaMaxUpgrade = 0;

    // ---------- Stage / Phase ----------
    [Header("Stage Data")]
    public StageData stageData;           // ▲ phases[0..10] = Phase1..11
    public int currentStageIndex = 0;     // 0,1,2,... (무한 증가)
    public int currentPhaseIndex = 0;     // 0..10

    [Tooltip("페이즈 길이(항상 15초)")]
    public float phaseDuration = 15f;

    [Tooltip("한 스테이지의 총 길이: 60(1~9) + 15(10) + 15(11) = 90초")]
    public float stageCycleSeconds = 90f;

    private float phaseTimer = 0f;
    private float stageElapsed = 0f;

    [Header("Score")]
    public int score = 0;

    // ---------- Speed ----------
    [Header("Speed")]
    [Tooltip("스테이지가 바뀔 때마다 곱해지는 속도 배수(전체)")]
    public float stageSpeedStep = 1.30f;      // 1.3배
    public float stageSpeedMult = 1.00f;      // 누적 배수(시작 1)

    [Tooltip("배경은 전체 배율을 이 비율만큼만 반영 (0=반영안함, 1=그대로)")]
    [Range(0f, 1f)] public float backgroundGrowth = 0.80f; // ← 배경 너무 느리다 해서 0.8로 상향

    // ---------- Rage ----------
    [Header("Rage")]
    public bool rageMode = false;
    public float rageDuration = 15f;
    public int killsForRage = 10;
    [Tooltip("분노 중 적/미사일 속도 배수")]
    public float rageEnemyMissileSpeedMult = 1.6f;

    private float rageEndTime = -1f;
    private int totalKillCount = 0;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    void Update()
    {
        if (stageData == null || stageData.phases == null || stageData.phases.Length == 0)
            return;

        // --- Rage timer ---
        if (rageMode && Time.time >= rageEndTime)
            rageMode = false;

        // --- Timers ---
        float dt = Time.deltaTime;
        phaseTimer   += dt;
        stageElapsed += dt;

        // 15초마다 페이즈 진행
        if (phaseTimer >= phaseDuration)
        {
            phaseTimer = 0f;
            AdvancePhaseBySchedule();
        }

        // 90초마다 스테이지 업
        if (stageElapsed >= stageCycleSeconds)
        {
            stageElapsed = 0f;
            currentStageIndex++;
            stageSpeedMult *= stageSpeedStep;   // 전체 속도 1.3배
        }
    }

    // 60초(=4슬롯) 동안은 1~9 랜덤, 그 다음 10, 그 다음 11
    private void AdvancePhaseBySchedule()
    {
        int slot = Mathf.FloorToInt(stageElapsed / phaseDuration); // 0..5
        if (slot <= 3)
        {
            // 1~9 중 랜덤 → index 0..8
            currentPhaseIndex = Random.Range(0, 9);
        }
        else if (slot == 4)
        {
            currentPhaseIndex = 9;   // Phase10
        }
        else
        {
            currentPhaseIndex = 10;  // Phase11
        }
    }

    // ---- 외부 훅 ----
    public void OnEnemyKilled()
    {
        totalKillCount++;
        score += 2;
        if (!rageMode && totalKillCount >= killsForRage)
            ActivateRageMode(rageDuration);
    }

    public void OnManaPicked()
    {
        score += 1;
    }

    public void ActivateRageMode(float seconds)
    {
        rageMode = true;
        rageEndTime = Time.time + seconds;
    }

    // ---- 배율 제공 ----
    public float GetStageSpeedMult() => stageSpeedMult;
    public float GetRageEnemyMissileSpeedMult() => rageMode ? rageEnemyMissileSpeedMult : 1f;

    // 배경 배속은 완화해서 적용
    public float GetBackgroundSpeedMult()
    {
        return Mathf.Lerp(1f, stageSpeedMult, Mathf.Clamp01(backgroundGrowth));
    }

    // ---- 현재 페이즈 데이터 ----
    public PhaseData GetCurrentPhase()
    {
        if (stageData == null || stageData.phases == null || stageData.phases.Length == 0)
            return null;

        int p = Mathf.Clamp(currentPhaseIndex, 0, stageData.phases.Length - 1);
        return stageData.phases[p];
    }
}
