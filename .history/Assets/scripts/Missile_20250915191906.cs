using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Missile : MonoBehaviour
{
    [Header("Settings")]
    public float baseSpeed = 12.5f;   // 기본 발사 속도
    public float life = 5f;           // 생존 시간

    [Header("Explosion Effects")]
    public GameObject[] explosionPrefabs;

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
        // ✅ 현재 스테이지 배속 반영
        float mult = GameData.Instance != null ? GameData.Instance.GetStageSpeedMult() : 1f;
        float finalSpeed = baseSpeed * mult;

        rb.linearVelocity = Vector2.left * finalSpeed;

        // 일정 시간 뒤 자동 소멸
        Destroy(gameObject, life);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            if (player.IsRageModeActive())
            {
                Explode();
                Destroy(gameObject);
            }
            else
            {
                player.TakeDamage(1);
                Explode();
                Destroy(gameObject);
            }
            return;
        }

        Hitbox hb = other.GetComponent<Hitbox>();
        if (hb != null)
        {
            Explode();
            Destroy(gameObject);
            return;
        }

        if (other.CompareTag("Enemy")) return;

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
