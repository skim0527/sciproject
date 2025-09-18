using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ZigzagLightning : MonoBehaviour
{
    [Header("Settings")]
    public float life = 0.5f;      // 0.5초 뒤 삭제
    public int damage = 999;       // 닿으면 무조건 처치
    public Vector2 worldScale = Vector2.one;  // 생성 시 크기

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
                bc.size   = b.size;
                bc.offset = b.center;
            }
        }

        // 크기 적용
        transform.localScale = new Vector3(worldScale.x, worldScale.y, 1f);

        // 자동 삭제
        Destroy(gameObject, life);
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.collider.CompareTag("floor"))
        {
            Vector2 contact = col.GetContact(0).point;  // 진짜 닿은 지점
            SpawnSmoke(contact);
        }
        else if (col.collider.CompareTag("Enemy"))
        {
            col.collider.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
            Destroy(gameObject);
        }
    }
}
