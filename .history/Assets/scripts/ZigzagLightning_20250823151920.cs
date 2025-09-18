using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class ZigzagLightning : MonoBehaviour
{
    [Header("Settings")]
    public float life = 0.5f;
    public int damage = 999;
    public Vector2 worldScale = Vector2.one;

    [Header("Effects")]
    [SerializeField] private GameObject smokeEffectPrefab;

    void OnEnable()
    {
        var sr = GetComponent<SpriteRenderer>();
        if (sr) sr.enabled = true;

        var bc = GetComponent<BoxCollider2D>();
        if (bc)
        {
            bc.isTrigger = false; // ✅ Collision 이벤트 쓰려면 false
            if (sr && sr.sprite)
            {
                var b = sr.sprite.bounds;
                bc.size   = b.size;
                bc.offset = b.center;
            }
        }

        transform.localScale = new Vector3(worldScale.x, worldScale.y, 1f);

        Destroy(gameObject, life);
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.collider.CompareTag("floor"))
        {
            Vector2 contact = col.GetContact(0).point;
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
        Vector3 spawnPos = new Vector3(pos.x, pos.y + 0.05f, 0f);

        GameObject smoke = Instantiate(smokeEffectPrefab, spawnPos, Quaternion.identity);

        var mover = smoke.GetComponent<SmokeMover>();
        if (mover == null) mover = smoke.AddComponent<SmokeMover>();
        mover.speed = 2.5f;
        mover.lifetime = 1f;
    }
}
