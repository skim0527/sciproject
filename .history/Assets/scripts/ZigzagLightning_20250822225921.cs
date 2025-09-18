using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class ZigzagLightning : MonoBehaviour
{
    [Header("Lifetime / Damage")]
    public float life = 0.5f;     // 0.5초 후 자동 제거
    public int damage = 999;      // 닿으면 즉사 취지
    public bool destroyOnHit = true;

    [Header("Collider Fit")]
    public bool autoFitToSprite = true; // 스프라이트 크기에 맞춰 콜라이더 자동 세팅
    [Range(0f, 1f)] public float padding = 0.1f; // 콜라이더 여백(비율)

    private SpriteRenderer sr;
    private BoxCollider2D box;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        box = GetComponent<BoxCollider2D>();

        // 트리거로 사용
        box.isTrigger = true;

        if (autoFitToSprite && sr && sr.sprite)
        {
            // 스프라이트 bounds(월드 단위)를 BoxCollider2D에 맞춤
            var b = sr.sprite.bounds; // 로컬 기준 bounds
            Vector2 size = b.size;
            // 패딩 적용 (비율만큼 줄이기)
            size *= (1f - padding);

            box.size = size;
            // 스프라이트 pivot이 중앙이면 offset은 0,0 이 자연스러움
            box.offset = b.center;
        }

        // 수명 타이머
        Destroy(gameObject, life);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // 닿으면 무조건 처리
            other.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);

            if (destroyOnHit)
                Destroy(gameObject);
        }
    }
}
