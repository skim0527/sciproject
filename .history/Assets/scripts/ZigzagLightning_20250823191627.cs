using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ZigzagLightning : MonoBehaviour
{
    [Header("Settings")]
    public float life = 0.5f;      
    public int damage = 999;       
    public Vector2 worldScale = Vector2.one;  

    [Header("Effects")]
    public GameObject smokePrefab; 
    public string floorTag = "floor"; 

    void OnEnable()
    {
        var sr = GetComponent<SpriteRenderer>();
        if (sr) sr.enabled = true;

        var bc = GetComponent<BoxCollider2D>();
        if (bc && sr && sr.sprite)
        {
            bc.isTrigger = true;
            var b = sr.sprite.bounds;
            bc.size   = b.size;
            bc.offset = b.center;
        }

        transform.localScale = new Vector3(worldScale.x, worldScale.y, 1f);

        // 바닥 Raycast → 연기 생성
        SpawnSmokeAtFloor();

        Destroy(gameObject, life);
    }

    private void SpawnSmokeAtFloor()
    {
        var sr = GetComponent<SpriteRenderer>();
        if (!sr) return;

        // Lightning 스프라이트의 아래쪽 끝 좌표
        Vector2 start = new Vector2(transform.position.x, sr.bounds.min.y);

        // 바닥 방향 Raycast
        RaycastHit2D hit = Physics2D.Raycast(start, Vector2.down, 5f);
        if (hit.collider != null && hit.collider.CompareTag(floorTag))
        {
            // 바닥 충돌 위치에 연기 생성
            if (smokePrefab)
            {
                Instantiate(smokePrefab, hit.point, Quaternion.identity);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
            // 유지: life 시간 후 삭제
        }
    }
}
