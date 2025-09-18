// ProjectileBall.cs
using UnityEngine;

public class ProjectileBall : MonoBehaviour
{
    public float speed = 12f;
    public float life = 3f;
    public int damage = 1;

    public Rigidbody2D rb;
    public SpriteRenderer sr;     // ★ 추가: 네 스프라이트
    public bool faceDirection = true; // 이동 방향으로 회전할지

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
            // 오른쪽(Transform.right)이 진행방향을 향하게
            var v = rb.linearVelocity.normalized;
            float ang = Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, ang);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
            Despawn();
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("floor"))
        {
            Despawn();
        }
    }
    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.collider.CompareTag("Enemy"))
        {
            col.collider.SendMessage("Hit", 1, SendMessageOptions.DontRequireReceiver);
            Destroy(gameObject); // 발사체는 소멸
        }
    }

    void Despawn() => Destroy(gameObject);
}
