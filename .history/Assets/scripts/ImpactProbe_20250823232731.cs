using UnityEngine;

[RequireComponent(typeof(Collider2D), typeof(Rigidbody2D))]
public class ImpactProbe : MonoBehaviour
{
    public GameObject smokePrefab;
    public float speed = 20f;
    public float lifetime = 1.0f;
    public float yOffset = 0.02f;

    private Rigidbody2D rb;

    void Awake() { rb = GetComponent<Rigidbody2D>(); }

    public void Fire(Vector2 origin, Vector2 dir, GameObject smoke, float spd)
    {
        transform.position = origin;
        rb.position = origin;
        rb.velocity = dir.normalized * spd;
        smokePrefab = smoke;
        speed = spd;

        // 방향 회전(선택)
        float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, ang);

        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter2D(Collision2D c)
    {
        if (!c.collider.CompareTag("floor")) return;

        var cp = c.GetContact(0);
        Vector2 spawnPos = cp.point + cp.normal * yOffset;

        if (smokePrefab)
        {
            var s = Instantiate(smokePrefab, spawnPos, Quaternion.identity);
            // 왼쪽으로 흘러가게
            var mover = s.GetComponent<SmokeMover>();
            if (mover == null) mover = s.AddComponent<SmokeMover>();
            mover.dir = Vector2.left;
        }

        Destroy(gameObject);
    }
}
