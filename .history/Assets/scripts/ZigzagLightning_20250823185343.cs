using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ZigzagLightning : MonoBehaviour
{
    [Header("Settings")]
    public float life = 0.5f;      // 0.5초 뒤 삭제
    public int damage = 999;       // 닿으면 무조건 처치
    public Vector2 worldScale = Vector2.one;  // 생성 시 크기

    [Header("Effects")]
    public GameObject smokePrefab; // 연기 프리팹
    public LayerMask floorMask;    // Floor 전용 Layer 지정

    void OnEnable()
    {
        // 보이게/트리거 활성
        var sr = GetComponent<SpriteRenderer>();
        if (sr) sr.enabled = true;

        var bc = GetComponent<BoxCollider2D>();
        if (bc)
        {
            bc.isTrigger = true;
            // 스프라이트 크기에 맞춰 대략 맞춤 (Pivot 중앙 기준)
            if (sr && sr.sprite)
            {
                var b = sr.sprite.bounds;
                bc.size = b.size;
                bc.offset = b.center;
            }
        }

        // 크기 적용
        transform.localScale = new Vector3(worldScale.x, worldScale.y, 1f);

        // 바닥과 만나는 위치에 연기 생성
        RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.right, 20f, floorMask);
        if (hit.collider != null && smokePrefab != null)
        {
            Instantiate(smokePrefab, hit.point, Quaternion.identity);
        }

        // 자동 삭제
        Destroy(gameObject, life);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
            // ❌ 즉시 파괴 X → life(0.5초) 뒤 자동 삭제 유지
        }
    }
}
