using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Player (compat)")]
    [Range(1, 5)] public int selectedPlayerType = 1;
    public int[] playerLevels = new int[6];

    [Header("Stage / Phase")]
    public GameObject[] normalPhases1;   // Stage1용
    public GameObject[] normalPhases2;   // Stage3용
    public GameObject[] enemyPhases;     // Special (3개)
    public GameObject[] ragePhases;      // Rage (2개)
    public Transform spawnPoint;
    public Transform destroyPoint;

    private List<GameObject> activePhases = new List<GameObject>();

    [Header("Stage Speed")]
    public float phaseBaseSpeed = 1.0f;
    public float stageSpeedMult = 1f;
    public int currentStageIndex = 0;

    [Header("Score")]
    public int score = 0;

    [Header("Rage")]
    public bool rageMode = false;
    public float rageDuration = 15f;
    public bool debugForceRage = false;
    public bool rageReady = false;

    private float rageEndTime = -1f;
    private int totalKillCount = 0;

    // 중복 방지 큐
    private List<GameObject> n1Queue = new List<GameObject>();
    private List<GameObject> n2Queue = new List<GameObject>();
    private List<GameObject> n12Queue = new List<GameObject>();
    private List<GameObject> enemyQueue = new List<GameObject>();
    private List<GameObject> rageQueue = new List<GameObject>();

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    void Start()
    {
        StartCoroutine(StageLoop());
    }

    void Update()
    {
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
            // Stage1
            if (currentStageIndex == 0)
            {
                yield return StartCoroutine(RunStage(normalPhases1, 1.0f));
            }
            // Stage2 = Stage1 속도 1.1배
            else if (currentStageIndex == 1)
            {
                yield return StartCoroutine(RunStage(normalPhases1, 1.1f));
            }
            // Stage3
            else if (currentStageIndex == 2)
            {
                yield return StartCoroutine(RunStage(normalPhases2, 1.0f));
            }
            // Stage4 = Stage3 속도 1.1배
            else if (currentStageIndex == 3)
            {
                yield return StartCoroutine(RunStage(normalPhases2, 1.1f));
            }
            // Stage5+
            else
            {
                yield return StartCoroutine(RunStage(MergeArrays(normalPhases1, normalPhases2), 1.1f, true));
            }

            currentStageIndex++;
            yield return new WaitForSeconds(5f); // 스테이지 간 대기
        }
    }

    // Stage 실행
    IEnumerator RunStage(GameObject[] normalSource, float speedMult, bool useN12Queue = false)
    {
        stageSpeedMult = speedMult;

        // Normal 8
        for (int i = 0; i < 8; i++)
        {
            if (useN12Queue)
                SpawnPhase(GetNextFromQueue(normalSource, ref n12Queue));
            else if (normalSource == normalPhases1)
                SpawnPhase(GetNextFromQueue(normalPhases1, ref n1Queue));
            else
                SpawnPhase(GetNextFromQueue(normalPhases2, ref n2Queue));

            yield return new WaitForSeconds(6.5f);
        }

        // Enemy 3
        for (int i = 0; i < 3; i++)
        {
            SpawnPhase(GetNextFromQueue(enemyPhases, ref enemyQueue));
            yield return new WaitForSeconds(6.5f);
        }

        // Rage 2
        for (int i = 0; i < 2; i++)
        {
            SpawnPhase(GetNextFromQueue(ragePhases, ref rageQueue));
            yield return new WaitForSeconds(6.5f);
        }
    }

    // 큐 랜덤
    GameObject GetNextFromQueue(GameObject[] source, ref List<GameObject> queue)
    {
        if (source == null || source.Length == 0) return null;
        if (queue.Count == 0)
        {
            queue = new List<GameObject>(source);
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
        mover.baseSpeed = phaseBaseSpeed * stageSpeedMult;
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
    GameObject[] MergeArrays(GameObject[] a, GameObject[] b)
    {
        var list = new List<GameObject>();
        if (a != null) list.AddRange(a);
        if (b != null) list.AddRange(b);
        return list.ToArray();
    }

    // Rage / Score
    public void OnEnemyKilled() { totalKillCount++; score += 2; }
    public void OnManaPicked() { score += 1; }
    public void ActivateRageMode(float seconds)
    {
        rageMode = true;
        rageEndTime = Time.time + seconds;
        rageReady = false;
        var player = FindFirstObjectByType<Player>();
        if (player != null) player.ActivateRageMode(seconds);
    }
    public float GetStageSpeedMult() => stageSpeedMult;
}
