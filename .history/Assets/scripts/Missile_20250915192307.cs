using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Missile : MonoBehaviour
{
    [Header("Settings")]
    public float baseSpeed = 12.5f;    // 기본 발사 속도
    public float life = 5f;            // 생존 시간

    [Header("Warning")]
    public GameObject warningPrefab;
    public float baseWarningTime = 1.5f; // 기본 경고 시간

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
        StartCoroutine(SpawnWithWarning());
    }

    private IEnumerator SpawnWithWarning()
    {
        float mult = GameData.Instance != null ? GameData.Instance.GetStageSpeedMult() : 1f;

        // ✅ 경고 시간 = 기본 / 배속
        float warningTime = baseWarningTime / mult;

        // 경고 프리팹 생성
        GameObject warn = null;
        if (warningPrefab != null)
        {
            warn = Instantiate(warningPrefab, transform.position, Quaternion.identity);
        }

        // 경고 유지
        yield return new WaitForSeconds(warningTime);

        if (warn != null) Destroy(warn);

        // ✅ 발사 속도 = 기본 * 배속
        float finalSpeed = baseSpeed * mult;
        rb.linearVelocity = Vector2.left * finalSpeed;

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
