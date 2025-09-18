using UnityEngine;   // ✅ Unity API 사용 가능하게
using System.Collections;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Player (compat)")]
    [Range(1,5)] public int selectedPlayerType = 1;
    public int[] playerLevels = new int[6];
    public int mana = 0;
    public int manaMaxUpgrade = 0;

    [Header("Stage / Phase (Hierarchy 방식)")]
    public GameObject[] phaseObjects; // 👈 Hierarchy에 넣기 (Phase1..20)
    public int currentStageIndex = 0;
    public int currentPhaseIndex = 0;
    public float phaseDuration = 15f;
    public float stageCycleSeconds = 90f;

    float phaseTimer = 0f;
    float stageElapsed = 0f;

    [Header("Score")]
    public int score = 0;

    [Header("Speed")]
    public float stageSpeedStep = 1.2f;   // 5스테이지까지 1.2배
    public float stageSpeedMult = 1.0f;  
    [Range(0f,1f)] public float backgroundGrowth = 0.45f;

    [Header("Rage")]
    public bool rageMode = false;
    public float rageDuration = 15f;
    public int killsForRage = 10;
    public float rageEnemyMissileSpeedMult = 1.6f;
    public bool debugForceRage = false;
    public bool rageReady = false;

    float rageEndTime = -1f;
    int totalKillCount = 0;
    int killsSinceLastRage = 0;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    void Update()
    {
        if (phaseObjects == null || phaseObjects.Length == 0) return;

        if (debugForceRage)
        {
            debugForceRage = false;
            ActivateRageMode(rageDuration);
        }

        if (rageMode && Time.time >= rageEndTime)
            rageMode = false;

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

            if (currentStageIndex <= 15)
                stageSpeedMult *= stageSpeedStep;
        }
    }

    void AdvancePhaseBySchedule()
    {
        if (currentPhaseIndex >= 0 && currentPhaseIndex < phaseObjects.Length)
            phaseObjects[currentPhaseIndex].SetActive(false);

        currentPhaseIndex = (currentPhaseIndex + 1) % phaseObjects.Length;

        if (currentPhaseIndex >= 0 && currentPhaseIndex < phaseObjects.Length)
            phaseObjects[currentPhaseIndex].SetActive(true);
    }

    public void OnEnemyKilled()
    {
        totalKillCount++;
        killsSinceLastRage++;
        score += 2;

        if (!rageMode && !rageReady && killsSinceLastRage >= killsForRage)
            rageReady = true;
    }

    public void OnManaPicked()
    {
        score += 1;
    }

    public void ActivateRageMode(float seconds)
    {
        rageMode = true;
        rageEndTime = Time.time + seconds;
        rageReady = false;
        killsSinceLastRage = 0;

        var player = FindObjectOfType<Player>();
        if (player != null)
            player.ActivateRageMode(seconds);
    }

    public float GetStageSpeedMult() => stageSpeedMult;
    public float GetRageEnemyMissileSpeedMult() => rageMode ? rageEnemyMissileSpeedMult : 1f;
    public float GetBackgroundSpeedMult() => Mathf.Lerp(1f, stageSpeedMult, Mathf.Clamp01(backgroundGrowth));
}
