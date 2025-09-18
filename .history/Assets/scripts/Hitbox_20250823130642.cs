using UnityEngine;

public class Hitbox : MonoBehaviour
{
    [Header("Lifetime")]
    public float life = 0.2f;  // 자동 삭제 시간 (필요 없으면 0으로 둠)

    [Header("Damage")]
    public int damage = 999;

    void Start()
    {
        if (life > 0) Destroy(gameObject, life);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // 적을 무조건 처치
            var enemyAnim = other.GetComponent<Animator>();
            if (enemyAnim) enemyAnim.SetTrigger("Die");

            var col = other.GetComponent<Collider2D>();
            if (col) col.enabled = false;
            var rb2 = other.GetComponent<Rigidbody2D>();
            if (rb2) rb2.simulated = false;

            Destroy(other.gameObject, 0.5f);
        }
    }
}
