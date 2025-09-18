using UnityEngine;

public class Missile : MonoBehaviour
{
    public GameObject[] explosionPrefabs;
    public float speed = 10f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        rb.linearVelocity = Vector2.left * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Player player = other.GetComponent<Player>();
        Hitbox hitbox = other.GetComponent<Hitbox>();

        // ---------------- 장애물 처리 ----------------
        if (other.CompareTag("Obstacle"))
        {
            if (player != null && !player.IsRageModeActive())
            {
                player.TakeDamage(1);
            }
            return;
        }

        // ---------------- 공격 콜라이더 충돌 ----------------
        if (hitbox != null)
        {
            if (player != null && player.IsRageModeActive())
            {
                // Rage 상태 → 무조건 폭발
                Explode();
                Destroy(gameObject);
                return;
            }

            if (hitbox.CompareTag("Melee")) // P1, P3, P5 근접 공격
            {
                Explode();
                Destroy(gameObject);
                return;
            }

            if (hitbox.CompareTag("Projectile") || hitbox.CompareTag("Lightning")) // P2, P4 원거리 공격
            {
                Explode();
                Destroy(gameObject);
                return;
            }
        }

        // ---------------- 플레이어 본체 충돌 ----------------
        if (player != null)
        {
            if (player.IsRageModeActive())
            {
                // Rage 상태에서는 데미지 0
                Explode();
                Destroy(gameObject);
            }
            else
            {
                // 일반 상태 → 데미지 1
                player.TakeDamage(1);
                Explode();
                Destroy(gameObject);
            }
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
