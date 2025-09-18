using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Settings")]
    public int level = 1;              // 적 자체 레벨 (1~5)
    private int hp;                    // 현재 체력
    private int maxHp;                 // 최대 체력

    [Header("Animator")]
    public Animator anim;              // Enemy Animator

    private bool isDying = false;
    private Collider2D col;            // 콜라이더 캐싱

    void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    void Start()
    {
        // 마을 레벨 불러오기 (GameData에서 관리)
        int villageLevel = (GameData.Instance != null) ? GameData.Instance.villageLevel : 1;

        // ✅ 체력 계산 규칙:
        // 기본 HP = 1, 공격력도 1 → 마을 레벨 올라갈 때마다 +1
        // 적 자체 레벨이 높으면 추가 체력도 반영
        maxHp = 1 + (villageLevel - 1) + (level - 1);
        hp = maxHp;

        Debug.Log($"Enemy Lv.{level} (Village Lv.{villageLevel}) → HP={hp}");
    }

    /// <summary>
    /// 적이 공격 받았을 때 호출
    /// </summary>
    public void Hit(int damage)
    {
        if (isDying) return;   // 이미 죽는 중이면 무시
        hp -= damage;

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
        {
            anim.SetTrigger("Die");
        }

        // 애니메이션 길이에 맞춰 오브젝트 삭제
        Destroy(gameObject, 0.8f); // bacteriaDie 애니 길이에 맞게 조절
    }
}
