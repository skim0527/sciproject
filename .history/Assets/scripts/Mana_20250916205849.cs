using UnityEngine;

public class Mana : MonoBehaviour
{
    private bool collected = false;
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            collected = true;

            // 점수 반영
            GameData.Instance.OnManaPicked();

            // Collect 애니메이션 실행
            animator.SetTrigger("Collected");

            // Collect 애니메이션 길이만큼 후 삭제
            float animLength = animator.GetCurrentAnimatorStateInfo(0).length;
            Destroy(gameObject, animLength);
        }
    }
}
