// ProjectileBall.cs
using UnityEngine;

public class ProjectileBall : MonoBehaviour
{
    public float speed = 12f;
    public float life = 3f;
    public int damage = 1;
    public Rigidbody2D rb;

    void Awake()
    {
        if (!rb) rb = GetComponent<Rigidbody2D>();
    }

    public void Fire(Vector2 origin, Vector2 dir, float? overrideSpeed = null)
    {
        transform.position = origin;
        rb.velocity = (overrideSpeed.HasValue ? overrideSpeed.Value : speed) * dir.normalized;
        CancelInvoke(); Invoke(nameof(Despawn), life);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // 간단 처리: Enemy에 Hit()가 있다고 가정
            other.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
            Despawn();
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("floor"))
        {
            Despawn();
        }
    }

    void Despawn() => Destroy(gameObject);
}
