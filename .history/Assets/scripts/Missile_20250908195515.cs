using UnityEngine;

public class Missile : MonoBehaviour
{
    public GameObject[] explosionPrefabs; // 폭발 연기 프리팹들
    public float speed = 10f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        rb.linearVelocity = Vector2.left * speed; // 왼쪽으로 이동
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Player player = other.GetComponent<Player>();
        Hitbox hitbox = other.GetComponent<Hitbox>();

        // 공격 콜라이더에 맞았을 때
        if (hitbox != null)
        {
            if (player != null && player.IsRageModeActive())
            {
                Explode();
                Destroy(gameObject);
                return;
            }

            if (hitbox.CompareTag("Melee") || hitbox.CompareTag("Projectile") || hitbox.CompareTag("Lightning"))
            {
                Explode();
                Destroy(gameObject);
                return;
            }
        }

        // 플레이어 본체 충돌
        if (player != null)
        {
            if (!player.IsRageModeActive())
            {
                player.TakeDamage(1); // 분노 아니면 데미지
            }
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
