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
    public int mana = 20;              // 현재 보유 마나
    public int manaMaxUpgrade = 0;     // 업그레이드 단계(0=20, 1=25 ...)

    [Header("Enemy Spawn Settings")]
    [Range(1, 7)] public int enemyTypeMin = 1; // 적 타입 범위 (필요 시 사용)
    [Range(1, 7)] public int enemyTypeMax = 7;

    [Header("Rage Mode")]
    public bool rageMode = false;

    [Header("Stage Settings")]
    public StageData allStages;   // Stage1~7 데이터 ScriptableObject
    public int currentStage = 1;  // 1-based
    public int currentPhase = 0;  // 0-based index (0~19)
    public float stageTimer = 0f; // 현재 스테이지에서 경과 시간

    private void Awake()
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

    // 현재 스테이지 객체
    private StageData.Stage GetCurrentStageAsset()
    {
        if (allStages == null || allStages.stages == null || allStages.stages.Length == 0)
            return null;

        int s = Mathf.Clamp(currentStage - 1, 0, allStages.stages.Length - 1);
        return allStages.stages[s];
    }

    // 인스펙터/스포너가 필요할 때 PhaseData 원본을 바로 꺼내고 싶을 때 사용
    public StageData.Stage GetCurrentStageForInspector() => GetCurrentStageAsset();

    public PhaseData GetCurrentPhase()
    {
        var stage = GetCurrentStageAsset();
        if (stage == null || stage.phases == null || stage.phases.Length == 0) return null;

        int p = Mathf.Clamp(currentPhase, 0, stage.phases.Length - 1);
        return stage.phases[p];
    }

    // Rage 모드 시: “적만 4배, 장애물 제거, 미사일은 0(또는 원하면 유지/증가로 바꿔도 됨)”
    public PhaseData GetPhaseForSpawner()
    {
        PhaseData basePhase = GetCurrentPhase();
        if (basePhase == null) return null;

        if (!rageMode) return basePhase;

        // 얕은 복사 대신 새 인스턴스로 값만 복사
        PhaseData clone = new PhaseData
        {
            enemyCount           = Mathf.Max(1, basePhase.enemyCount * 4),
            enemySpawnRate       = basePhase.enemySpawnRate,

            upBigObstacleCount   = 0,
            downBigObstacleCount = 0,
            shortObstacleCount   = 0,
            missileObstacleCount = 0,     // Rage 시 미사일도 제거하고 싶으면 0, 유지하려면 basePhase값 대입

            obstacleSpawnRate    = basePhase.obstacleSpawnRate,
            spawnManaItem        = false, // Rage 중에는 아이템 미스폰
            baseScrollSpeed      = basePhase.baseScrollSpeed
        };
        return clone;
    }

    private void Update()
    {
        // 스테이지/페이즈 시간 진행
        var stage = GetCurrentStageAsset();
        if (stage == null) return;

        float phaseLen = Mathf.Max(0.1f, stage.phaseDuration); // 기본 15초 추천
        stageTimer += Time.deltaTime;

        // 현재 페이즈 계산: 0~(N-1) 순환
        int newPhase = Mathf.FloorToInt(stageTimer / phaseLen) % stage.phases.Length;
        if (newPhase != currentPhase)
        {
            currentPhase = newPhase;
            // 필요하면 여기서 이벤트: 페이즈 바뀔 때 UI/사운드 등
            // Debug.Log($"Phase changed -> {currentPhase}");
        }

        // (선택) 90초마다 스테이지 증가를 원한다면 여기에 추가:
        // if (stageTimer >= 90f) { currentStage++; stageTimer = 0f; ApplyStageScaling(); }
    }

    // 스테이지가 증가할 때 난이도 스케일을 적용하려면 호출
    public void ApplyStageScaling()
    {
        var stage = GetCurrentStageAsset();
        if (stage == null || stage.phases == null) return;

        // 1~7까지는 +10%, 7 초과는 +20% 예시
        float mult = currentStage > 7 ? 1.2f : 1.1f;

        foreach (var phase in stage.phases)
        {
            if (phase == null) continue;

            phase.enemyCount           = Mathf.CeilToInt(phase.enemyCount * mult);
            phase.upBigObstacleCount   = Mathf.CeilToInt(phase.upBigObstacleCount * mult);
            phase.downBigObstacleCount = Mathf.CeilToInt(phase.downBigObstacleCount * mult);
            phase.shortObstacleCount   = Mathf.CeilToInt(phase.shortObstacleCount * mult);
            phase.missileObstacleCount = Mathf.CeilToInt(phase.missileObstacleCount * mult);
            phase.baseScrollSpeed     *= 1.2f; // 환경 속도는 별도 배율
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (enemyTypeMin > enemyTypeMax)
            enemyTypeMin = enemyTypeMax;

        if (rageMode)
        {
            // 에디터에서 체크하면 한 번만 트리거 시켜 보기 위한 용도
            rageMode = false;
            var player = Object.FindFirstObjectByType<Player>();
            if (player != null) player.ActivateRageMode(15f);
        }
    }
#endif
}
