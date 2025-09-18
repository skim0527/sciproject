// spawner.cs
using UnityEngine;
using System.Collections.Generic;

public class spawner : MonoBehaviour
{
    [Header("Settings")]
    public float minSpawnInterval = 1f;
    public float maxSpawnInterval = 5f;

    [Header("References")]
    public GameObject[] GameObjects; // Enemy 프리팹들 (각 프리팹에 Enemy.enemyType이 세팅되어 있어야 함)

    private float timeSinceLastSpawn = 0f;
    private float nextSpawnTime = 0f;

    void Start()
    {
        SetNextSpawnTime();
    }

    void Update()
    {
        timeSinceLastSpawn += Time.deltaTime;

        if (timeSinceLastSpawn >= nextSpawnTime)
        {
            Spawn();
            SetNextSpawnTime();
        }
    }

    void SetNextSpawnTime()
    {
        nextSpawnTime = Random.Range(minSpawnInterval, maxSpawnInterval);
        timeSinceLastSpawn = 0f;
    }

    void Spawn()
    {
        int min = 1, max = 7;
        if (GameData.Instance != null)
        {
            min = GameData.Instance.enemyTypeMin;
            max = GameData.Instance.enemyTypeMax;
        }

        // 🔵 GameObjects 배열에서 Enemy.enemyType이 [min, max]에 속하는 프리팹만 추려서 후보로 사용
        var candidates = new List<GameObject>();
        foreach (var prefab in GameObjects)
        {
            var enemy = prefab != null ? prefab.GetComponent<Enemy>() : null;
            if (enemy != null && enemy.enemyType >= min && enemy.enemyType <= max)
                candidates.Add(prefab);
        }

        // 후보가 하나도 없으면 전체에서 뽑되 경고
        if (candidates.Count == 0)
        {
            Debug.LogWarning($"Spawner: No enemy prefabs in range [{min}-{max}]. Falling back to all prefabs.");
            candidates.AddRange(GameObjects);
        }

        var pick = candidates[Random.Range(0, candidates.Count)];
        var obj  = Instantiate(pick, transform.position, Quaternion.identity);

        // 🟣 min==max라면 타입을 강제로 고정 (프리팹 타입과 달라도 강제로 덮어씌움)
        if (min == max)
        {
            var spawnedEnemy = obj.GetComponent<Enemy>();
            if (spawnedEnemy != null)
                spawnedEnemy.enemyType = min;
        }
    }
}
