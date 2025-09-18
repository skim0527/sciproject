using UnityEngine;

public class LightningSmokeSpawner : MonoBehaviour
{
    [Header("Smoke Prefab")]
    public GameObject smokePrefab;   // Inspector에서 연결 (SpriteRenderer만 있는 오브젝트)

    [Header("Smoke Settings")]
    public float lifetime = 1f;      // 연기 유지 시간
    public float yOffset = 0.05f;    // 살짝 띄우기

    private bool spawned = false;

    void OnCollisionEnter2D(Collision2D col)
    {
        if (spawned) return;

        if (col.collider.CompareTag("floor"))
        {
            // 땅 기준 Contact Point
            Vector2 contact = col.GetContact(0).point;
            Vector3 pos = new Vector3(contact.x, contact.y + yOffset, 0f);

            if (smokePrefab)
            {
                GameObject smoke = Instantiate(smokePrefab, pos, Quaternion.identity);
                Destroy(smoke, lifetime);
            }

            spawned = true; // 중복 방지
        }
    }
}
