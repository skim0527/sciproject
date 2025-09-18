using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Selected Player Type")]
    [Range(1, 5)] public int selectedPlayerType = 1;

    [Tooltip("플레이어 캐릭터 레벨 (Index 1~5 = P1~P5)")]
    public int[] playerLevels = new int[6]; // 0 미사용

    [Tooltip("플레이어 해금 여부 (Index 1~5 = P1~P5)")]
    public bool[] unlockedPlayers = new bool[6]; // 0 미사용

    [Header("Mana Settings")]
    [Tooltip("현재 보유 마나")]
    public int mana = 20;

    [Tooltip("마나 업그레이드 수 (0=20, 1=25 ... 16=100)")]
    public int manaMaxUpgrade = 0;

    [Header("Enemy Spawn Settings")]
    [Range(1, 7)] public int enemyTypeMin = 1;
    [Range(1, 7)] public int enemyTypeMax = 7;

    [Header("Rage Mode")]
    public bool rageMode = false;

    [Header("Stage Settings")]
    public StageData allStages;  // Stage1~7 데이터 ScriptableObject
    public int currentStage = 1;
    public int currentPhase = 0;
    public float stageTimer = 0f;


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        stageTimer += Time.deltaTime;

        // 90초 지나면 Stage 업
        if (stageTimer >= 90f)
        {
            currentStage++;
            stageTimer = 0f;
            ApplyStageScaling();
        }

        // Phase 선택
        if (stageTimer <= 40f)
            currentPhase = Mathf.FloorToInt(stageTimer / 4f); // 0~9
        else
            currentPhase = Random.Range(10, 20); // 10~19
    }
    public PhaseData GetCurrentPhase()
    {
        int stageIndex = Mathf.Clamp(currentStage - 1, 0, allStages.stages.Length - 1);
        return allStages.stages[stageIndex].phases[currentPhase];
    }

    // Rage 모드 적용 → 적만 4배
    public PhaseData GetPhaseForSpawner()
    {
        PhaseData basePhase = GetCurrentPhase();
        if (basePhase == null) return null;

        if (rageMode)
        {
            PhaseData clone = new PhaseData();
            clone.enemyCount = basePhase.enemyCount * 4;
            clone.enemySpawnRate = basePhase.enemySpawnRate;

            // ✅ 분노 모드에서는 장애물 다 제거
            clone.upBigObstacleCount = 0;
            clone.downBigObstacleCount = 0;
            clone.shortObstacleCount = 0;
            clone.missileObstacleCount = 0;

            clone.spawnManaItem = false;
            clone.baseScrollSpeed = basePhase.baseScrollSpeed;
            return clone;
        }

        return basePhase;
    }

    private void ApplyStageScaling()
    {
        int stageIndex = Mathf.Clamp(currentStage - 1, 0, allStages.stages.Length - 1);
        StageData.Stage stage = allStages.stages[stageIndex];

        foreach (var phase in stage.phases)
        {
            float mult = currentStage > 7 ? 1.2f : 1.1f;

            phase.enemyCount = Mathf.CeilToInt(phase.enemyCount * mult);
            phase.upBigObstacleCount = Mathf.CeilToInt(phase.upBigObstacleCount * mult);
            phase.downBigObstacleCount = Mathf.CeilToInt(phase.downBigObstacleCount * mult);
            phase.shortObstacleCount = Mathf.CeilToInt(phase.shortObstacleCount * mult);
            phase.missileObstacleCount = Mathf.CeilToInt(phase.missileObstacleCount * mult);
            phase.baseScrollSpeed *= 1.2f;
        }
    }


#if UNITY_EDITOR
    void OnValidate()
    {
        // ✅ 항상 Min ≤ Max 보장
        if (enemyTypeMin > enemyTypeMax)
            enemyTypeMin = enemyTypeMax;

        if (rageMode)     // 체크되면 한번 발동
        {
            rageMode = false;
            var player = Object.FindFirstObjectByType<Player>();
            if (player != null) player.ActivateRageMode(15f);
        }
    }
#endif
}
