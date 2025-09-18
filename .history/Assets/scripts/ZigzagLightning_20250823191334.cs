using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class ZigzagLightning : MonoBehaviour
{
    [Header("Settings")]
    public float life = 0.5f;      // 0.5초 뒤 삭제
    public int damage = 999;       // 닿으면 무조건 처치
    public Vector2 worldScale = Vector2.one;  // 생성 시 크기

    [Header("Effects")]
    public GameObject smokePrefab; // 연기 프리팹

    private void OnEnable()
    {
        // 보이게/트리거 활성
        var sr = GetComponent<SpriteRenderer>();
        if (sr) sr.enabled = true;

        var bc = GetComponent<BoxCollider2D>();
        if (bc)
        {
            bc.isTrigger = true;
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

        // 연기 소환
        SpawnSmokeAtFloor();
    }

    private void SpawnSmokeAtFloor()
    {
        if (!smokePrefab) return;

        // SpriteRenderer 기준으로 Sprite의 아래쪽 좌표 계산
        var sr = GetComponent<SpriteRenderer>();
        Vector3 bottom = sr.bounds.min; // bounds.min = Sprite의 좌하단
        Vector2 startPos = new Vector2(bottom.x + sr.bounds.size.x / 2f, bottom.y);

        // Raycast: Sprite 하단에서 아래로 쏨
        RaycastHit2D hit = Physics2D.Raycast(startPos, Vector2.down, 5f);

        if (hit.collider != null && hit.collider.CompareTag("floor"))
        {
            // floor에 맞은 위치에 연기 생성
            Instantiate(smokePrefab, hit.point, Quaternion.identity);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
            // 즉시 파괴 ❌ → life 시간동안 유지
        }
    }
}
