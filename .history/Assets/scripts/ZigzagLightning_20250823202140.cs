using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class ZigzagLightning : MonoBehaviour
{
    [Header("Settings")]
    public float life = 0.5f;
    public int damage = 999;

    [Header("Effects")]
    public GameObject smokePrefab;

    private void Awake()
    {
        // Rigidbody2D 기본 세팅
        var rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic; // 반드시 Dynamic
        rb.gravityScale = 0f;                  // 중력 없음
        rb.constraints = RigidbodyConstraints2D.FreezeAll; // 움직이지 않음
    }

    void OnEnable()
    {
        Destroy(gameObject, life);
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.collider.CompareTag("Enemy"))
        {
            col.collider.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
        }

        if (col.collider.CompareTag("floor"))
        {
            // 충돌 지점 정확히 사용
            Vector2 hitPos = col.GetContact(0).point;
            if (smokePrefab)
                Instantiate(smokePrefab, hitPos, Quaternion.identity);
        }
    }
}
