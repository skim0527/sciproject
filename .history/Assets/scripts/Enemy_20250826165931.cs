using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Settings")]
    public int level = 1;              // 적 자체 레벨 (1~5)
    private int hp;                    // 현재 체력
    private int maxHp;                 // 최대 체력
    private int atk;                   // 공격력

    [Header("Animator")]
    public Animator anim;              // Enemy Animator

    private bool isDying = false;
    private Collider2D col;            // 콜라이더 캐싱
    private EnemyHUDUI hud;            // 적 UI 참조

    void Awake()
    {
        col = GetComponent<Collider2D>();
        hud = GetComponentInChildren<EnemyHUDUI>();
    }

    void Start()
    {
        int villageLevel = GameData.Instance.villageLevel;
        int wave = 1; // TODO: WaveManager에서 갱신
        var stats = StatsManager.GetEnemyStats(level, villageLevel, wave);

        maxHp = stats.health;
        hp = maxHp;
        atk = stats.attack;

        Debug.Log($"Enemy Lv{level} HP={hp}, Atk={atk} (Village Lv{villageLevel}, Wave {wave})");

        // ✅ UI 초기화
        if (hud != null)
            hud.Init(level, maxHp, atk);
    }

    /// <summary>
    /// 적이 공격 받았을 때 호출
    /// </summary>
    public void Hit(int damage)
    {
        if (isDying) return;   // 이미 죽는 중이면 무시
        hp -= damage;

        // ✅ HP UI 갱신
        if (hud != null)
            hud.UpdateHP(hp);

        if (hp <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// 적 사망 처리
    /// </summary>
    private void Die()
    {
        isDying = true;

        // ✅ 죽는 순간 충돌 꺼버리기 (플레이어/총알과 더 이상 반응 안 함)
        if (col) col.enabled = false;

        // 죽음 애니메이션 발동
        if (anim)
            anim.SetTrigger("Die");

        // 애니메이션 길이에 맞춰 오브젝트 삭제
        Destroy(gameObject, 0.8f); // bacteriaDie 애니 길이에 맞게 조절
    }
}
