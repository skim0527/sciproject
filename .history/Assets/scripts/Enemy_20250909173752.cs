using UnityEngine;

public class Enemy : MonoBehaviour
{
    private int level;                  // ❌ 인스펙터에서 안 보이게, 마을 레벨로만 결정
    private int hp;                     // 현재 체력
    private int maxHp;                  // 최대 체력
    private int atk;                    // 공격력

    [Header("Animator")]
    public Animator anim;               // Enemy Animator

    private bool isDying = false;
    private Collider2D col;             // 콜라이더 캐싱

    [Header("Enemy Settings")]
    [Range(1, 7)] public int enemyType = 1;   // ✅ 인스펙터에서 직접 선택 (1~7)

    void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    void Start()
    {
        // ✅ enemyType 값 자체가 곧 체력
        maxHp = enemyType;
        hp = maxHp;

        // ✅ 공격력은 항상 1
        atk = 1;

        Debug.Log($"Enemy Type {enemyType}, HP={hp}, Atk={atk}");
    }

    public void Hit(int damage)
    {
        if (isDying) return;
        hp -= damage;

        if (hp <= 0)
            Die();
    }

    private void Die()
    {
        isDying = true;

        if (col) col.enabled = false;

        if (anim)
            anim.SetTrigger("Die");
            
        GameData.Instance?.OnEnemyKilled();
        Destroy(gameObject, 0.8f);
    }
}
