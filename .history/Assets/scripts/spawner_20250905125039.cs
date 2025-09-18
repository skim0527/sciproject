using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Settings")]
    public float minSpawnInterval = 1f;
    public float maxSpawnInterval = 5f;

    [Header("References")]
    public GameObject[] GameObjects; // 생성할 Enemy 프리팹들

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
        var randomObject = GameObjects[Random.Range(0, GameObjects.Length)];
        var obj = Instantiate(randomObject, transform.position, Quaternion.identity);

        var enemy = obj.GetComponent<Enemy>();
        if (enemy != null)
        {
            int min = GameData.Instance.enemyTypeMin;
            int max = GameData.Instance.enemyTypeMax;
            enemy.enemyType = Random.Range(min, max + 1); // ✅ GameData 범위 안에서 랜덤 타입 선택
        }
    }
}
