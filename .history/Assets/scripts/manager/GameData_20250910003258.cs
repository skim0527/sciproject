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

    [Header("Stage Settings")]
    public StageData allStages;
    public int currentStage = 1;      // 1,2,3… 무한 증가 가능(데이터는 마지막 스테이지를 재사용)
    public int currentPhase = 0;
    public float phaseDuration = 15f; // 기본값(스테이지에 값 있으면 그것 우선)
    public float stageDuration = 90f; // ✅ 1분 30초
    private float phaseTimer = 0f;
    private float stageTimer = 0f;

    [Header("Rage (분노)")]
    public bool rageMode = false;
    public float rageDuration = 15f;
    private float rageEndTime = 0f;
    public int killsForRage = 10;
    private int killCount = 0;

    [Header("Score & Legacy Mana(for Player.cs)")]
    public int score = 0;
    public int mana = 0;
    public int manaMaxUpgrade = 0;

    [Header("Speed Multipliers")]
    public float stageSpeedMult = 1f;   // 누적 배율
    public float stageSpeedStep = 1.3f; // ✅ 90초마다 곱해질 값
    public float rageEnemyMissileSpeedMult = 1.5f;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); }
    }

    void Update()
    {
        // Rage 만료
        if (rageMode && Time.time >= rageEndTime)
        {
            rageMode = false;
            phaseTimer = 0f; // 분노 종료시 바로 다음 페이즈를 자연스럽게
        }

        float dt = Time.deltaTime;

        // 페이즈 진행(분노 중엔 고정)
        if (!rageMode)
        {
            phaseTimer += dt;
            float curPhaseLen = GetCurrentStageAsset()?.phaseDuration ?? phaseDuration;
            if (phaseTimer >= curPhaseLen)
            {
                phaseTimer = 0f;
                PickNextNormalPhase();
            }
        }

        // ✅ 스테이지 타이머: 90초마다 속도 1.3배 누적
        stageTimer += dt;
        if (stageTimer >= stageDuration)
        {
            stageTimer = 0f;
            currentStage++;                     // 표기/로직용 카운터
            stageSpeedMult *= stageSpeedStep;   // ✅ 배율 누적 (1.3, 1.69, 2.197, …)
        }
    }

    // 1~9 페이즈를 순차 or 랜덤 선택(원하는 방식 사용)
    private void PickNextNormalPhase()
    {
        var st = GetCurrentStageAsset();
        if (st == null || st.phases == null || st.phases.Length == 0) return;

        int normalCount = Mathf.Min(9, st.phases.Length); // 0~8
        // 순차:
        currentPhase = (currentPhase + 1) % normalCount;
        // 랜덤 사용하려면:
        // currentPhase = Random.Range(0, normalCount);
    }

    public void AddScore(int amount) => score = Mathf.Max(0, score + amount);

    public void OnEnemyKilled()
    {
        killCount++;
        AddScore(2);
        if (!rageMode && killCount >= killsForRage) ActivateRageMode(rageDuration);
    }

    public void OnManaPicked() => AddScore(1);

    public void ActivateRageMode(float duration)
    {
        rageMode = true;
        rageEndTime = Time.time + duration;
    }

    // ---------- 데이터 접근 ----------
    public StageData.Stage GetCurrentStageAsset()
    {
        if (allStages == null || allStages.stages == null || allStages.stages.Length == 0) return null;

        // ✅ 데이터 배열을 벗어나면 마지막 스테이지 에셋을 계속 사용
        int idx = Mathf.Clamp(currentStage - 1, 0, allStages.stages.Length - 1);
        return allStages.stages[idx];
    }

    public PhaseData GetCurrentPhaseData()
    {
        var st = GetCurrentStageAsset();
        if (st == null || st.phases == null || st.phases.Length == 0) return null;
        int p = Mathf.Clamp(currentPhase, 0, st.phases.Length - 1);
        return st.phases[p];
    }

    public PhaseData GetPhaseForSpawner()
    {
        // (여기서 Rage일 때 적/미사일만 2배, 장애물/마나 제외하는 로직을 쓰고 있다면 그대로 유지)
        return GetCurrentPhaseData();
    }

    // 이동/스크롤러가 참조할 배율
    public float GetStageSpeedMult() => stageSpeedMult;
    public float GetRageEnemyMissileSpeedMult() => rageMode ? rageEnemyMissileSpeedMult : 1f;

#if UNITY_EDITOR
    void OnValidate()
    {
        if (enemyTypeMin > enemyTypeMax) enemyTypeMin = enemyTypeMax;
    }
#endif
}
