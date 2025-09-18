using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    // -------- (플레이어 쪽 호환을 위해 최소한만 유지) --------
    [Header("Player (compat)")]
    [Range(1,5)] public int selectedPlayerType = 1;
    public int[] playerLevels = new int[6];
    public int mana = 0;
    public int manaMaxUpgrade = 0;

    // -------- 스테이지/페이즈 --------
    [Header("Stage Data")]
    public StageData stageData;          // StageData SO (phases[0..10] = 1..11)
    public int currentStageIndex = 0;    // 0,1,2,... (무한)
    public int currentPhaseIndex = 0;    // 0..10
    public float phaseDuration = 15f;    // 항상 15초
    public float stageCycleSeconds = 90f; // 60(1~9) + 15(10) + 15(11)

    float phaseTimer = 0f;
    float stageElapsed = 0f;
    [Header("Score")]
    public int score = 0;


    // -------- 속도 --------
    [Header("Speed")]
    [Tooltip("스테이지가 1 증가할 때 곱해지는 배수")]
    public float stageSpeedStep = 1.30f;   // 요구: 1.3배
    public float stageSpeedMult = 1.0f;    // 현재 누적 배수

    [Tooltip("배경은 너무 빨랐으니 증가율을 약하게(0=증가없음, 1=그대로)")]
    [Range(0f,1f)] public float backgroundGrowth = 0.45f; // 더 느리게

    // -------- 분노 --------
    [Header("Rage")]
    public bool rageMode = false;
    public float rageDuration = 15f;
    public int killsForRage = 10;
    [Tooltip("분노 중 적/미사일 속도 배수")]
    public float rageEnemyMissileSpeedMult = 1.6f;

    float rageEndTime = -1f;
    int totalKillCount = 0;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    void Update()
    {
        if (stageData == null) return;

        // ---- Rage 타이머 ----
        if (rageMode && Time.time >= rageEndTime)
            rageMode = false;

        // ---- 페이즈/스테이지 진행 (분노 중에도 흐름은 계속 간다. 스폰은 Spawner가 분노 규칙 적용) ----
        float dt = Time.deltaTime;
        phaseTimer   += dt;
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
            stageSpeedMult *= stageSpeedStep; // 전체 속도 업
        }
    }

    // 60초(=4슬롯) 동안은 1~9 중 랜덤, 그 뒤 10, 그 뒤 11
    void AdvancePhaseBySchedule()
    {
        int slot = Mathf.FloorToInt(stageElapsed / phaseDuration); // 0..5
        if (slot <= 3)
        {
            // 1~9 중 랜덤 → index 0..8
            currentPhaseIndex = Random.Range(0, 9);
        }
        else if (slot == 4)
        {
            currentPhaseIndex = 9;  // phase 10
        }
        else
        {
            currentPhaseIndex = 10; // phase 11
        }
    }

    // ---- 외부에서 호출 (Enemy 사망, Mana 획득) ----
    public void OnEnemyKilled()
    {
        totalKillCount++;
        score += 2; // 적 처치시 +2
        if (!rageMode && totalKillCount >= killsForRage)
            ActivateRageMode(rageDuration);
    }
    public void OnManaPicked()
    {
        score += 1; // 마나 먹으면 +1
    }

    public void ActivateRageMode(float seconds)
    {
        rageMode = true;
        rageEndTime = Time.time + seconds;
    }

    // ---- 스폰/이동체에서 부르는 배율 ----
    public float GetStageSpeedMult() => stageSpeedMult;
    public float GetRageEnemyMissileSpeedMult() => rageMode ? rageEnemyMissileSpeedMult : 1f;

    // 배경은 너무 빨랐으니, stage 배율을 Lerp로 완화
    public float GetBackgroundSpeedMult()
    {
        // 1 → stageSpeedMult 사이를 backgroundGrowth 비율로 보간
        return Mathf.Lerp(1f, stageSpeedMult, Mathf.Clamp01(backgroundGrowth));
    }

    // 현재 페이즈 데이터 (StageData는 스테이지별 페이즈 구성이 같다고 가정)
    public PhaseData GetCurrentPhase()
    {
        if (stageData == null || stageData.stages == null || stageData.stages.Length == 0) return null;
        var st = stageData.stages[Mathf.Clamp(currentStageIndex % stageData.stages.Length, 0, stageData.stages.Length-1)];
        if (st == null || st.phases == null || st.phases.Length == 0) return null;
        return st.phases[Mathf.Clamp(currentPhaseIndex, 0, st.phases.Length-1)];
    }
}
