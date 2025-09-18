using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Settings")]
    public int hp = 1;          // 기본 체력
    public GameObject deathEffect; // 죽을 때 파티클(선택)

    [Header("Animator")]
    public Animator anim;       // Enemy Animator

    private bool isDying = false;

    private Collider2D col;     // 콜라이더 캐싱

    void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    public void Hit(int damage)
    {
        if (isDying) return; // 중복 방지
        hp -= damage;
        if (hp <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDying = true;

        // ✅ 죽는 순간 충돌 꺼버리기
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
        Destroy(gameObject, 0.7f); // bacteriaDie 애니 길이에 맞게 조절
    }
}
