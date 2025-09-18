using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ZigzagLightning : MonoBehaviour
{
    [Header("Settings")]
    public float life = 0.5f;      // 0.5초 뒤 삭제
    public int damage = 999;       // 닿으면 무조건 처치
    public Vector2 worldScale = Vector2.one;  // 생성 시 크기

    [Header("Effects")]
    public GameObject smokePrefab;   // 연기 프리팹
    public string floorTag = "floor";

    void OnEnable()
    {
        var sr = GetComponent<SpriteRenderer>();
        if (sr) sr.enabled = true;

        var bc = GetComponent<BoxCollider2D>();
        if (bc)
        {
            bc.isTrigger = true;
            if (sr && sr.sprite)
            {
                var b = sr.sprite.bounds;
                bc.size = b.size;
                bc.offset = b.center;
            }
        }

        // 크기 적용
        transform.localScale = new Vector3(worldScale.x, worldScale.y, 1f);

        // 자동 삭제 (0.5초 후)
        Destroy(gameObject, life);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
            // ❌ 바로 Destroy하지 않음 → life 이후에만 사라짐
        }
        else if (other.CompareTag(floorTag))
        {
            // 충돌 위치 찾기
            Vector2 hitPoint = other.ClosestPoint(transform.position);

            if (smokePrefab)
            {
                Instantiate(smokePrefab, hitPoint, Quaternion.identity);
            }
        }
    }
    
}
