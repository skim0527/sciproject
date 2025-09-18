using UnityEngine;

public class ProjectileBall : MonoBehaviour
{
    public float speed = 12f;
    public float life = 3f;
    public int damage = 1;

    public Rigidbody2D rb;
    public SpriteRenderer sr;     
    public bool faceDirection = true; 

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

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.collider.CompareTag("Enemy"))
        {
            col.collider.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
            Destroy(gameObject);
        }
        else if (col.collider.CompareTag("floor"))
        {
            SpawnSmoke(col.GetContact(0).point);
            Destroy(gameObject);
        }
    }

    private void SpawnSmoke(Vector2 pos)
    {
        if (smokePrefab != null)
        {
            Instantiate(smokePrefab, pos, Quaternion.identity);
        }
    }

    void Despawn() => Destroy(gameObject);
}
