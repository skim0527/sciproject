using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GameData : MonoBehaviour
{
    public static GameData Instance;
    [Header("References")]
    public Player playerRef;

    [Header("Player (compat)")]

    [Range(1, 5)] public int selectedPlayerType = 1;
    public int[] playerLevels = new int[6];

    [Header("Stage / Phase")]
    public GameObject[] normalPhases1;   // Stage1용
    public GameObject[] normalPhases2;   // Stage2용
    public GameObject[] normalPhases3;   // Stage4용
    public GameObject[] enemyPhases;     // Special (3개)
    public GameObject[] ragePhases;      // Rage (2개)
    public Transform spawnPoint;
    public Transform destroyPoint;

    private List<GameObject> activePhases = new List<GameObject>();

    [Header("Stage Speed")]
    public float phaseBaseSpeed = 1.0f;
    public float stageSpeedMult = 1f; // 항상 동일 속도
    public int currentStageIndex = 0;


    [Header("Rage")]
    public bool rageMode = false;
    public float rageDuration = 15f;
    public bool debugForceRage = false;
    public bool rageReady = false;

    private float rageEndTime = -1f;
    private int totalKillCount = 0;

    [Header("Score")]
    public int score = 0;

    private int enemyKillCount = 0;   // ✅ 처치 수
    private float survivalTime = 0f;  // ✅ 버틴 시간
    private int manaCount = 0;

    // 중복 방지 큐
    private List<GameObject> n1Queue = new List<GameObject>();
    private List<GameObject> n2Queue = new List<GameObject>();
    private List<GameObject> n3Queue = new List<GameObject>();
    private List<GameObject> n12Queue = new List<GameObject>();
    private List<GameObject> n123Queue = new List<GameObject>();
    private List<GameObject> enemyQueue = new List<GameObject>();
    private List<GameObject> rageQueue = new List<GameObject>();

    public bool gameOver = false;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    void Start()
    {
        ResetGame();
    }

    void Update()
    {
        if (gameOver) return;
        survivalTime += Time.deltaTime;
        if (debugForceRage) { debugForceRage = false; ActivateRageMode(rageDuration); }
        if (rageMode && Time.time >= rageEndTime) rageMode = false;

        // --- 페이즈 삭제 ---
        for (int i = activePhases.Count - 1; i >= 0; i--)
        {
            var obj = activePhases[i];
            if (!obj) { activePhases.RemoveAt(i); continue; }
            if (obj.transform.position.x <= destroyPoint.position.x)
            {
                Destroy(obj);
                activePhases.RemoveAt(i);
            }
        }
    }

    IEnumerator StageLoop()
    {
        while (true)
        {
            if (currentStageIndex == 0)
                yield return StartCoroutine(RunStage(normalPhases1, n1Queue)); // Stage1
            else if (currentStageIndex == 1)
                yield return StartCoroutine(RunStage(normalPhases2, n2Queue)); // Stage2
            else if (currentStageIndex == 2)
                yield return StartCoroutine(RunStage(MergeArrays(normalPhases1, normalPhases2), n12Queue)); // Stage3
            else if (currentStageIndex == 3)
                yield return StartCoroutine(RunStage(normalPhases3, n3Queue)); // Stage4
            else
                yield return StartCoroutine(RunStage(MergeArrays(normalPhases1, normalPhases2, normalPhases3), n123Queue)); // Stage5+

            currentStageIndex++;
            yield return new WaitForSeconds(5f); // 스테이지 간 대기
        }
    }

    // Stage 실행
    IEnumerator RunStage(GameObject[] normalSource, List<GameObject> queue)
    {
        stageSpeedMult = 1f; // 항상 동일 속도

        // Normal 8
        for (int i = 0; i < 8; i++)
        {
            SpawnPhase(GetNextFromQueue(normalSource, queue));
            yield return new WaitForSeconds(6.5f);
        }

        // Enemy 3
        for (int i = 0; i < 3; i++)
        {
            SpawnPhase(GetNextFromQueue(enemyPhases, enemyQueue));
            yield return new WaitForSeconds(6.5f);
        }

        // Rage 2
        for (int i = 0; i < 2; i++)
        {
            SpawnPhase(GetNextFromQueue(ragePhases, rageQueue));
            yield return new WaitForSeconds(6.5f);
        }
    }

    // 큐 랜덤
    GameObject GetNextFromQueue(GameObject[] source, List<GameObject> queue)
    {
        if (source == null || source.Length == 0) return null;
        if (queue.Count == 0)
        {
            queue.AddRange(source);
            Shuffle(queue);
        }
        var prefab = queue[0];
        queue.RemoveAt(0);
        return prefab;
    }

    void SpawnPhase(GameObject prefab)
    {
        if (!prefab) return;
        Vector3 spawnPos = spawnPoint.position;
        var newPhase = Instantiate(prefab, spawnPos, Quaternion.identity);
        var mover = newPhase.AddComponent<Mover>();
        mover.baseSpeed = phaseBaseSpeed; // 항상 동일
        activePhases.Add(newPhase);
    }

    private void Shuffle(List<GameObject> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    // 배열 합치기
    GameObject[] MergeArrays(params GameObject[][] arrays)
    {
        var list = new List<GameObject>();
        foreach (var arr in arrays) if (arr != null) list.AddRange(arr);
        return list.ToArray();
    }

    // Rage / Score
    public void OnEnemyKilled()
    {
        enemyKillCount++;
        totalKillCount++;

        // RageUIController에 알리기
        var ui = FindFirstObjectByType<RageUIController>();
        if (ui != null)
        {
            ui.AddKill();
        }
    }
    public void OnManaPicked() { manaCount++; }

    public void ActivateRageMode(float seconds)
    {
        rageMode = true;
        rageEndTime = Time.time + seconds;
        rageReady = false;

        Player player = playerRef != null ? playerRef : FindFirstObjectByType<Player>();
        if (player != null)
            player.ActivateRageMode(seconds);
    }
    public float GetStageSpeedMult()
    {
        return stageSpeedMult;
    }

    public int GetCleanScore()
    {
        // ✅ 게임 오버 시 -> 고정된 점수 반환
        if (gameOver)
        {
            int timeScoreFinal = Mathf.FloorToInt(survivalTime / 2f);
            int killScoreFinal = enemyKillCount * 5;
            return timeScoreFinal + killScoreFinal;
        }

        // ✅ 진행 중일 때 계속 갱신
        int timeScore = Mathf.FloorToInt(survivalTime / 2f); // 2초 = 1점
        int killScore = enemyKillCount * 5;                  // 처치 = 5점
        return timeScore + killScore;
    }

    public int GetO2Score()
    {
        return manaCount;  // 이건 그대로, 게임오버 후에도 고정됨
    }

    public void ResetGame()
    {
        gameOver = false;
        currentStageIndex = 0;

        // 점수 리셋
        enemyKillCount = 0;
        manaCount = 0;
        survivalTime = 0f;
        totalKillCount = 0;

        // 진행 중 페이즈 정리
        foreach (var obj in activePhases)
        {
            if (obj) Destroy(obj);
        }
        activePhases.Clear();

        // ✅ Player 상태 리셋
        Player player = playerRef != null ? playerRef : FindFirstObjectByType<Player>();
        if (player != null)
        {
            player.ResetPlayer(); // 👈 ResetPlayer 메서드 추가 필요
        }

        StopAllCoroutines();
        StartCoroutine(StageLoop());
        var rageUI = FindFirstObjectByType<RageUIController>();
        if (rageUI != null) rageUI.ResetRageUI();
        var gate = FindFirstObjectByType<GateHealth>();
        if (gate != null) gate.ResetGate();
        // ✅ 미사일 삭제
        var missiles = FindObjectsByType<Missile>(FindObjectsSortMode.None);
        foreach (var m in missiles)
        {
            Destroy(m.gameObject);
        }

        // ✅ MissileSpawner 코루틴 정지 및 리셋
        var spawners = FindObjectsByType<MissileSpawner>(FindObjectsSortMode.None);
        foreach (var s in spawners)
        {
            s.ResetSpawner();
        }

        // ✅ Warning 정리
        var warnings = GameObject.FindGameObjectsWithTag("Warning");
        foreach (var w in warnings)
        {
            Destroy(w);
        }
    }
    public void TriggerGameOver()
    {
        if (gameOver) return;
        gameOver = true;
        Debug.Log("💀 TriggerGameOver 실행됨");

        var ui = FindFirstObjectByType<GameOverUI>();
        if (ui != null) ui.Show();
        else Debug.LogError("❌ GameOverUI 못 찾음!");
    }

    }
