using UnityEngine;

public class spawner : MonoBehaviour
{
    [Header("Settings")]
    public float minSpawnInterval = 1f; // 최소 생성 간격
    public float maxSpawnInterval = 5f; // 최대 생성 간격

    [Header("References")]
    public GameObject[] GameObjects; // 생성할 블록 오브젝트들 (Prefab)

    private float timeSinceLastSpawn = 0f; // 마지막 스폰 이후 경과 시간
    private float nextSpawnTime = 0f; // 다음 스폰 시간

    void Start()
    {
        SetNextSpawnTime(); // 첫 번째 스폰 시간 설정
    }

    void Update()
    {
        timeSinceLastSpawn += Time.deltaTime;

        // 일정 시간이 지나면 블록 생성
        if (timeSinceLastSpawn >= nextSpawnTime)
        {
            Spawn();
            SetNextSpawnTime(); // 다음 스폰 시간 설정
        }
    }

    void SetNextSpawnTime()
    {
        // minSpawnInterval과 maxSpawnInterval 사이에서 랜덤으로 시간 설정
        nextSpawnTime = Random.Range(minSpawnInterval, maxSpawnInterval);
        timeSinceLastSpawn = 0f; // 타이머 초기화
    }

    void Spawn()
    {
        var randomObject = GameObjects[Random.Range(0, GameObjects.Length)];
        Instantiate(randomObject, transform.position, Quaternion.identity); // 새로운 블록 생성
    }
}
