using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Missile : MonoBehaviour
{
    [Header("Settings")]
    public float speed = 10f;
    public float life = 5f;

    [Header("Explosion Effects")]
    public GameObject[] explosionPrefabs; // Inspector에 연기/폭발 프리팹 넣기

    [Header("Warning")]
    public GameObject warningPrefab;   // 경고 프리팹
    public float warningTime = 1.5f;   // 경고 유지 시간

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
        // 코루틴으로 경고 → 발사
        StartCoroutine(SpawnWithWarning());
    }

    private IEnumerator SpawnWithWarning()
    {
        // 경고 프리팹 생성
        GameObject warn = null;
        if (warningPrefab != null)
        {
            warn = Instantiate(warningPrefab, transform.position, Quaternion.identity);
        }

        // 경고 시간만큼 대기
        yield return new WaitForSeconds(warningTime);

        // 경고 제거
        if (warn != null) Destroy(warn);

        // 미사일 발사
        rb.linearVelocity = Vector2.left * speed;

        // 일정 시간 뒤 자동 소멸
        Destroy(gameObject, life);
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

        // ✅ 플레이어 공격 Hitbox
        Hitbox hb = other.GetComponent<Hitbox>();
        if (hb != null)
        {
            Explode();
            Destroy(gameObject);
            return;
        }

        // ✅ Enemy는 무시
        if (other.CompareTag("Enemy")) return;

        // ✅ 바닥/벽/장애물 충돌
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
