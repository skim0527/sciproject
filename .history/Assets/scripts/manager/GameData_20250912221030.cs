using UnityEngine;
using System.Collections.Generic;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Player (compat)")]
    [Range(1, 5)] public int selectedPlayerType = 1;
    public int[] playerLevels = new int[6];

    [Header("Stage / Phase")]
    public GameObject[] normalPhases;   // 노멀 페이즈 프리팹들
    public GameObject[] specialPhases;  // 특별 페이즈 프리팹들
    public GameObject[] phasePrefabs;    
    public Transform spawnPoint;         
    public Transform destroyPoint;      
    private Queue<GameObject> phaseQueue = new Queue<GameObject>(); // 현재 스테이지용 큐
    private int currentPhaseIndex = -1;

    private GameObject lastPhaseObj;     

    [Header("Stage Timer")]
    private float stageElapsed = 0f;         
    public float stageCycleSeconds = 90f;    

    [Header("Stage Speed")]
    public float phaseBaseSpeed = 1.0f;   
    public float stageSpeedStep = 1.2f;   
    public float stageSpeedMult = 1f;     
    public int currentStageIndex = 0;
    public int maxSpeedUpStage = 5;       

    [Header("Score")]
    public int score = 0;

    [Header("Rage")]
    public bool rageMode = false;
    public float rageDuration = 15f;
    public int killsForRage = 10;
    public float rageEnemyMissileSpeedMult = 1.6f;
    public bool debugForceRage = false;
    public bool rageReady = false;

    private float rageEndTime = -1f;
    private int totalKillCount = 0;
    private int killsSinceLastRage = 0;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    void Start()
    {
        SpawnNextPhase();
    }

    void Update()
    {
        // --- Rage 모드 ---
        if (debugForceRage)
        {
            debugForceRage = false;
            ActivateRageMode(rageDuration);
        }
        if (rageMode && Time.time >= rageEndTime)
            rageMode = false;

        // --- 스테이지 진행 시간 ---
        stageElapsed += Time.deltaTime;
        if (stageElapsed >= stageCycleSeconds)
        {
            stageElapsed = 0f;
            currentStageIndex++;

            if (currentStageIndex <= maxSpeedUpStage)
            {
                stageSpeedMult *= stageSpeedStep;
                Debug.Log($"[GameData] Stage {currentStageIndex} → Speed x{stageSpeedMult:F2}");
            }
        }

        // --- 페이즈 이어붙이기 ---
        if (lastPhaseObj != null)
        {
            var col = lastPhaseObj.GetComponent<BoxCollider2D>();
            float width = col ? col.size.x : 30f;  // Collider 폭 우선, 없으면 기본값 30
            float rightEdge = lastPhaseObj.transform.position.x + width * 0.5f;
            float leftEdge  = lastPhaseObj.transform.position.x - width * 0.5f;

            // Spawn: 오른쪽 끝이 spawnPoint를 지나가면
            if (rightEdge <= spawnPoint.position.x)
                SpawnNextPhase();

            // Destroy: 왼쪽 끝이 destroyPoint를 지나가면
            if (leftEdge <= destroyPoint.position.x)
            {
                Destroy(lastPhaseObj);
                lastPhaseObj = null;
            }
        }
    }

    void SpawnNextPhase()
    {
        if (phasePrefabs == null || phasePrefabs.Length == 0) return;

        currentPhaseIndex = (currentPhaseIndex + 1) % phasePrefabs.Length;
        var prefab = phasePrefabs[currentPhaseIndex];

        Vector3 spawnPos;

        if (lastPhaseObj == null)
        {
            spawnPos = spawnPoint.position;
        }
        else
        {
            var col = lastPhaseObj.GetComponent<BoxCollider2D>();
            float width = col ? col.size.x : 30f;
            float rightEdge = lastPhaseObj.transform.position.x + width;
            spawnPos = new Vector3(rightEdge, spawnPoint.position.y, spawnPoint.position.z);
        }

        var newPhase = Instantiate(prefab, spawnPos, Quaternion.identity);

        var mover = newPhase.AddComponent<Mover>();
        mover.baseSpeed = phaseBaseSpeed;

        // 👇 추가
        newPhase.SetActive(false);
        StartCoroutine(ActivateAfterDelay(newPhase, 1f));

        lastPhaseObj = newPhase;
    }

    // 👇 새 메서드 추가
    private IEnumerator ActivateAfterDelay(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (obj) obj.SetActive(true);
    }

    

    // ========== Rage / Score ==========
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

        var player = FindFirstObjectByType<Player>();
        if (player != null)
            player.ActivateRageMode(seconds);
    }

    // ========== Speed Getter ==========
    public float GetStageSpeedMult() => stageSpeedMult;
    public float GetRageEnemyMissileSpeedMult() => rageMode ? rageEnemyMissileSpeedMult : 1f;
}
