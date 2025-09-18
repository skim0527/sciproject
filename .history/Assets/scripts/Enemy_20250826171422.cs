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
    private EnemyHUDUI hud;             // 적 UI 참조

    void Awake()
    {
        col = GetComponent<Collider2D>();
        hud = GetComponent<EnemyHUDUI>(); // 🔥 루트에 붙었으니까 InChildren 말고 GetComponent
    }

    void Start()
    {
        // ✅ 무조건 GameData의 마을 레벨을 따라가게
        level = GameData.Instance.villageLevel;

        int wave = 1; // TODO: WaveManager에서 갱신
        var stats = StatsManager.GetEnemyStats(level, level, wave);  
        // 필요하다면 여기서 첫 번째 인자(level)는 "적 종류"로 유지 가능

        maxHp = stats.health;
        hp = maxHp;
        atk = stats.attack;

        Debug.Log($"Enemy Lv{level} HP={hp}, Atk={atk} (Village Lv{GameData.Instance.villageLevel}, Wave {wave})");

        // ✅ UI 초기화
        if (hud != null)
            hud.Init(level, maxHp, atk);
    }

    public void Hit(int damage)
    {
        if (isDying) return;
        hp -= damage;

        if (hud != null)
            hud.UpdateHP(hp);

        if (hp <= 0)
            Die();
    }

    private void Die()
    {
        isDying = true;

        if (col) col.enabled = false;

        if (anim)
            anim.SetTrigger("Die");

        Destroy(gameObject, 0.8f);
    }
}
