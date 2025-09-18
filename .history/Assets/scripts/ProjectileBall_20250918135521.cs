using UnityEngine;

public class ProjectileBall : MonoBehaviour
{
    public float speed = 12f;
    public float life = 3f;
    public int damage = 1;
    public GameObject hitboxPrefab; 

    public Rigidbody2D rb;
    public SpriteRenderer sr;     
    public bool faceDirection = true; 
     ㄴprivate Player owner;
    // 🔹 추가: 스모크 프리팹 (Player에서 할당)
    [HideInInspector] public GameObject smokePrefab;

    void Awake()
    {
        if (!rb) rb = GetComponent<Rigidbody2D>();
        if (!sr) sr = GetComponent<SpriteRenderer>();
    }

    public void Fire(Vector2 origin, Vector2 dir, float? overrideSpeed = null)
    {
        transform.position = origin;
        rb.linearVelocity = (overrideSpeed ?? speed) * dir.normalized;
        CancelInvoke(); Invoke(nameof(Despawn), life);
        // ✅ 공격용 히트박스 추가
        if (hitboxPrefab != null)
        {
            var hb = Instantiate(hitboxPrefab, transform.position, Quaternion.identity);
            hb.transform.parent = transform;

            var hbComp = hb.GetComponent<Hitbox>();
            if (hbComp) hbComp.damage = damage;

            // ✅ 투사체 생명주기에 맞게 제거
            Destroy(hb, life);
        }
    }

    void Update()
    {
        if (faceDirection && rb.linearVelocity.sqrMagnitude > 0.0001f)
        {
            var v = rb.linearVelocity.normalized;
            float ang = Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, ang);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.Hit(damage);
            }
            other.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
            Despawn();
        }
        else if (other.CompareTag("floor"))
        {
            SpawnSmoke(other.ClosestPoint(transform.position));
            Despawn();
        }
    }

    private void SpawnSmoke(Vector2 pos)
    {
        // 🔹 Player가 Rage 중이면 smokePrefab 생성 막기
        if (owner != null && owner.IsRageModeActive())
            return;

        if (smokePrefab != null)
        {
            Instantiate(smokePrefab, pos, Quaternion.identity);
        }
    }
    public void SetOwner(Player p)
    {
        owner = p;
    }

    void Despawn() => Destroy(gameObject);
}
