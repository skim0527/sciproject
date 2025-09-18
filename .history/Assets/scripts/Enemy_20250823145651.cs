using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Settings")]
    public int hp = 1;          // 기본 체력
    public GameObject deathEffect; // 죽을 때 효과(선택)

    public void Hit(int damage)
    {
        hp -= damage;
        if (hp <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (deathEffect)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }

        Destroy(gameObject); // 적 오브젝트 제거
    }
}
