using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Settings")]
    public int hp = 1;                 // 기본 체력
    public GameObject deathEffect;     // 죽을 때 파티클(선택)

    [Header("Animator")]
    public Animator anim;              // Enemy Animator

    private bool isDying = false;
    private Collider2D col;            // 콜라이더 캐싱

    void Awake()
    {
        col = GetComponent<Collider2D>();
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

        // 파티클 효과가 있으면 같이 생성
        if (deathEffect)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }

        // 애니메이션 길이에 맞춰 오브젝트 삭제
        Destroy(gameObject, 0.8f); // bacteriaDie 애니 길이에 맞게 조절
    }
}
