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
    public GameObject[] easyPhases;     
    public GameObject[] normalPhases;   
    public GameObject[] enemyPhases;  
    public GameObject[] ragePhases;     
    public Transform spawnPoint;        
    public Transform destroyPoint;      

    private List<GameObject> activePhases = new List<GameObject>();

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
    public bool debugForceRage = false;
    public bool rageReady = false;

    private float rageEndTime = -1f;
    private int totalKillCount = 0;

    // ✅ 중복 방지 큐
    private List<GameObject> easyQueue = new List<GameObject>();
    private List<GameObject> normalQueue = new List<GameObject>();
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
        if (debugForceRage)
        {
            debugForceRage = false;
            ActivateRageMode(rageDuration);
        }

        if (rageMode && Time.time >= rageEndTime)
            rageMode = false;

        // --- 모든 페이즈 삭제 관리 ---
        for (int i = activePhases.Count - 1; i >= 0; i--)
        {
            var obj = activePhases[i];
            if (!obj) { activePhases.RemoveAt(i); continue; }

            var col = obj.GetComponent<BoxCollider2D>();
            float width = col ? col.size.x : 30f;
            float leftEdge = obj.transform.position.x - width * 0.5f;

            if (leftEdge <= destroyPoint.position.x)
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
            {
                // ---- Stage1: Easy6 + Special3 + Rage1 ----
                for (int i = 0; i < 6; i++) { SpawnPhase(GetNextFromQueue(easyPhases, ref easyQueue)); yield return new WaitForSeconds(2f); }
                for (int i = 0; i < 3; i++) { SpawnPhase(GetNextFromQueue(enemyPhases, ref enemyQueue)); yield return new WaitForSeconds(2f); }
                SpawnPhase(GetNextFromQueue(ragePhases, ref rageQueue));
                yield return new WaitForSeconds(5f); // ✅ Stage1 끝 → 5초 대기
            }
            else
            {
                // ---- Stage2+ : Normal6 + Special3 + Rage1 ----
                for (int i = 0; i < 6; i++) { SpawnPhase(GetNextFromQueue(normalPhases, ref normalQueue)); yield return new WaitForSeconds(2f); }
                for (int i = 0; i < 3; i++) { SpawnPhase(GetNextFromQueue(enemyPhases, ref enemyQueue)); yield return new WaitForSeconds(2f); }
                SpawnPhase(GetNextFromQueue(ragePhases, ref rageQueue));
                yield return new WaitForSeconds(10f); // ✅ Stage 끝 → 5초 대기
            }

            // ---- 스테이지 속도 조정 ----
            if (currentStageIndex == 2) // Stage3에서 1.2배
            {
                stageSpeedMult = 1.2f;
                Debug.Log("[GameData] Stage3 Speed = 1.2x");
            }
            else if (currentStageIndex >= 3) // Stage4부터는 1.4배 고정
            {
                stageSpeedMult = 1.4f;
                Debug.Log($"[GameData] Stage{currentStageIndex+1} Speed = 1.4x");
            }

            currentStageIndex++;
        }
    }


    // ✅ 큐에서 하나씩 랜덤 뽑기 + 중복 방지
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

    void SpawnPhase(GameObject prefab, bool addGap = false)
    {
        if (!prefab) return;

        Vector3 spawnPos;
        if (activePhases.Count == 0)
        {
            spawnPos = spawnPoint.position;
        }
        else
        {
            var last = activePhases[activePhases.Count - 1];
            var col = last.GetComponent<BoxCollider2D>();
            float width = col ? col.size.x : 30f;

            // 기본은 붙여서, addGap=true면 페이즈 한 칸만큼 띄우기
            float rightEdge = last.transform.position.x + width;
            if (addGap) rightEdge += width;  

            spawnPos = new Vector3(rightEdge, spawnPoint.position.y, spawnPoint.position.z);
        }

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
            var tmp = list[i];
            list[i] = list[j];
            list[j] = tmp;
        }
    }

    // ========== Rage / Score ==========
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
