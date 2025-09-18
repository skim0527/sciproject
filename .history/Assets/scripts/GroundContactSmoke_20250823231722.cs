using UnityEngine;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class GroundContactSmoke : MonoBehaviour
{
    [Header("Smoke")]
    public GameObject smokePrefab;
    public float yOffset = 0.02f;         // 바닥에 살짝 박히지 않도록 띄우기
    public bool parentToGround = false;    // 움직이는 바닥이면 true 추천
    public int maxContactsPerHit = 1;      // 타일맵 등 다점 접촉시 제한

    [Header("Optional: Left drift")]
    public float smokeSpeed = 2.5f;        // -x로 흘러가게
    public float smokeLifetime = 1.0f;

    private void Reset()
    {
        var rb = GetComponent<Rigidbody2D>();
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    private void OnCollisionEnter2D(Collision2D c)
    {
        if (!c.collider.CompareTag("floor")) return;

        int n = Mathf.Min(c.contactCount, maxContactsPerHit);
        for (int i = 0; i < n; i++)
        {
            var cp = c.GetContact(i);
            Vector2 spawnPos = cp.point + cp.normal * yOffset;

            var smoke = Instantiate(smokePrefab, spawnPos, Quaternion.identity);
            if (parentToGround) smoke.transform.SetParent(c.collider.transform);

            // 연기를 -x로 이동시키고 lifetime 후 삭제
            var mover = smoke.GetComponent<SmokeMover>();
            if (mover == null) mover = smoke.AddComponent<SmokeMover>();
            mover.speed = smokeSpeed;
            mover.lifetime = smokeLifetime;
            mover.dir = Vector2.left;
        }
    }
}
