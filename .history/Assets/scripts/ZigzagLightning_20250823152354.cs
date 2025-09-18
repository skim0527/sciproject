using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class ZigzagLightning : MonoBehaviour
{
    [Header("Settings")]
    public float life = 0.5f;        // 0.5초 뒤 삭제
    public int damage = 999;         // 닿으면 무조건 처치
    public Vector2 worldScale = Vector2.one;  // 생성 시 크기

    [Header("Effects")]
    [SerializeField] private GameObject smokeEffectPrefab; // 연기 프리팹

    void OnEnable()
    {
        // 보이게
        var sr = GetComponent<SpriteRenderer>();
        if (sr) sr.enabled = true;

        // BoxCollider 세팅
        var bc = GetComponent<BoxCollider2D>();
        if (bc)
        {
            bc.isTrigger = false; // ✅ 충돌 좌표(contact point) 얻으려면 false
            if (sr && sr.sprite)
            {
                var b = sr.sprite.bounds;
                bc.size   = b.size;
                bc.offset = b.center;
            }
        }

        // 크기 적용
        transform.localScale = new Vector3(worldScale.x, worldScale.y, 1f);

        // Rigidbody 세팅 (중력/회전 영향 안 받게)
        var rb = GetComponent<Rigidbody2D>();
        if (rb)
        {
            rb.isKinematic = true;
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
        }

        // 자동 삭제
        Destroy(gameObject, life);
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.collider.CompareTag("floor"))
        {
            Vector2 contact = col.GetContact(0).point;  // 실제 충돌 좌표
            SpawnSmoke(contact);
        }
        else if (col.collider.CompareTag("Enemy"))
        {
            col.collider.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
            Destroy(gameObject);
        }
    }

    private void SpawnSmoke(Vector2 pos)
    {
        if (!smokeEffectPrefab) return;

        // 바닥에 살짝 위로 띄워서 생성
        Vector3 spawnPos = new Vector3(pos.x, pos.y + 0.05f, 0f);
        GameObject smoke = Instantiate(smokeEffectPrefab, spawnPos, Quaternion.identity);

        // SmokeMover 없으면 자동 추가
        var mover = smoke.GetComponent<SmokeMover>();
        if (mover == null) mover = smoke.AddComponent<SmokeMover>();
        mover.speed = 2.5f;
        mover.lifetime = 1f;
    }
}
