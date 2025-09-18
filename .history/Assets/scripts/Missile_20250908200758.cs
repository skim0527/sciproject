using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Missile : MonoBehaviour
{
    [Header("Settings")]
    public float speed = 10f;
    public float life = 5f;

    [Header("Explosion Effects")]
    public GameObject[] explosionPrefabs; // Inspector에 연기 프리팹 여러 개 넣기

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.simulated = true;

        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void Start()
    {
        rb.linearVelocity = Vector2.left * speed;
        Destroy(gameObject, life); // 일정 시간 뒤 자동 소멸
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // ✅ 플레이어 본체
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            if (player.IsRageModeActive())
            {
                Explode();
                Destroy(gameObject); // 분노 상태 → 데미지 없음
            }
            else
            {
                player.TakeDamage(1); // 일반 상태 → 데미지 1
                Explode();
                Destroy(gameObject);
            }
            return;
        }

        // ✅ 플레이어 공격 Hitbox (1,3,5 근접 / 2,4 투사체/번개)
        Hitbox hb = other.GetComponent<Hitbox>();
        if (hb != null)
        {
            // Rage 상관없이 맞으면 무조건 터짐
            Explode();
            Destroy(gameObject);
            return;
        }

        // ✅ Enemy는 무시
        if (other.CompareTag("Enemy")) return;

        // ✅ 바닥/벽 등 충돌
        if (other.CompareTag("floor") || other.CompareTag("Obstacle"))
        {
            Explode();
            Destroy(gameObject);
        }
    }

    private void Explode()
    {
        if (explosionPrefabs.Length > 0)
        {
            int idx = Random.Range(0, explosionPrefabs.Length);
            Instantiate(explosionPrefabs[idx], transform.position, Quaternion.identity);
        }
    }
}
