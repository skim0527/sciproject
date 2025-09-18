using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    // ===== Player (호환 최소) =====
    [Header("Player (compat)")]
    [Range(1,5)] public int selectedPlayerType = 1;
    public int[] playerLevels = new int[6];
    public int mana = 0;
    public int manaMaxUpgrade = 0;

    // ===== Stage / Phase =====
    [Header("Stage Data")]
    public StageData stageData;
    public int currentStageIndex = 0;     // 0,1,2,...
    public int currentPhaseIndex = 0;     // 0..10 (1~11)
    public float phaseDuration = 15f;
    public float stageCycleSeconds = 90f; // 60(1~9)+15(10)+15(11)

    float phaseTimer = 0f;
    float stageElapsed = 0f;

    [Header("Score")]
    public int score = 0;

    // ===== Speed =====
    [Header("Speed")]
    public float stageSpeedStep = 1.50f;   // 1분30초마다 ×1.5
    public float stageSpeedMult = 1.0f;    // 누적 배수
    [Range(0f,1f)] public float backgroundGrowth = 0.45f;

    // ===== Rage =====
    [Header("Rage")]
    public bool rageMode = false;
    public float rageDuration = 15f;
    public int  killsForRage = 10;
    public float rageEnemyMissileSpeedMult = 1.6f;

    [Tooltip("✅ 인스펙터에서 체크하면 즉시 분노 ON (디버그용)")]
    public bool debugForceRage = false;

    [Tooltip("10킬 달성 시 true → UI가 버튼 노출")]
    public bool rageReady = false;

    float rageEndTime = -1f;
    int totalKillCount = 0;       // 전체 누적
    int killsSinceLastRage = 0;   // 직전 분노 이후 누적

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    void Update()
    {
        if (stageData == null) return;

        // --- 디버그 스위치 ---
        if (debugForceRage)
        {
            debugForceRage = false;               // 1회성
            ActivateRageMode(rageDuration);
        }

        // --- Rage 타이머 ---
        if (rageMode && Time.time >= rageEndTime)
            rageMode = false;

        // --- 페이즈/스테이지 타이머 ---
        float dt = Time.deltaTime;
        phaseTimer += dt;
        stageElapsed += dt;

        if (phaseTimer >= phaseDuration)
        {
            phaseTimer = 0f;
            AdvancePhaseBySchedule();
        }

        if (stageElapsed >= stageCycleSeconds)
        {
            stageElapsed = 0f;
            currentStageIndex++;

            // ✅ 5스테이지까지만 속도 증가
            if (currentStageIndex <= 5)
            {
                stageSpeedMult *= stageSpeedStep;
            }
            else
            {
                // 6스테이지 이후는 속도 고정
                stageSpeedMult = stageSpeedMult; // 그대로 유지
            }
        }
        Debug.Log($"[GameData] stage={currentStageIndex}, phase={currentPhaseIndex}, timer={phaseTimer:F2}");
    }

    // 60초(=4슬롯) 동안은 1~9 랜덤 → 그 뒤 10 → 그 뒤 11
    void AdvancePhaseBySchedule()
    {
        int slot = Mathf.FloorToInt(stageElapsed / phaseDuration); // 0..5
        if (slot <= 3) currentPhaseIndex = Random.Range(0, 9); // 1~9
        else if (slot == 4) currentPhaseIndex = 9;             // 10
        else currentPhaseIndex = 10;                            // 11
    }

    // ===== 외부 이벤트 =====
    public void OnEnemyKilled()
    {
        totalKillCount++;
        killsSinceLastRage++;
        score += 2;

        if (!rageMode && !rageReady && killsSinceLastRage >= killsForRage)
            rageReady = true; // UI가 버튼 노출
    }

    public void OnManaPicked()
    {
        score += 1;
    }

    // UI 버튼/디버그에서 호출
    public void ActivateRageMode(float seconds)
    {
        rageMode = true;
        rageEndTime = Time.time + seconds;

        rageReady = false;
        killsSinceLastRage = 0;

        // ✅ Player에게도 Rage 발동 알림
        var player = FindObjectOfType<Player>();
        if (player != null)
            player.ActivateRageMode(seconds);
    }


    // ===== 배율 =====
    public float GetStageSpeedMult() => stageSpeedMult;
    public float GetRageEnemyMissileSpeedMult() => rageMode ? rageEnemyMissileSpeedMult : 1f;
    public float GetBackgroundSpeedMult()
        => Mathf.Lerp(1f, stageSpeedMult, Mathf.Clamp01(backgroundGrowth));

    // ===== 페이즈 데이터 =====
    public PhaseData GetCurrentPhase()
    {
        if (stageData == null || stageData.phases == null || stageData.phases.Length == 0) 
            return null;
        return stageData.phases[Mathf.Clamp(currentPhaseIndex, 0, stageData.phases.Length - 1)];
    }

}
