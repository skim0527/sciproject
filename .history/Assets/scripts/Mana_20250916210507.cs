using UnityEngine;

public class Mana : MonoBehaviour
{
    [Header("Sprites & Animation")]
    public Sprite idleSprite; // 평소 스프라이트
    private SpriteRenderer sr;
    private Animator animator;
    private bool collected = false;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        // 시작할 때 Idle 스프라이트로 보이게
        if (sr != null && idleSprite != null)
            sr.sprite = idleSprite;

        // Animator는 켜두되 Idle 상태는 안 씀 → 첫 재생까지는 그냥 SpriteRenderer만 보임
        if (animator != null)
            animator.enabled = true;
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

            // Animator 실행 (ManaDie 애니메이션)
            if (animator != null)
            {
                animator.Play("ManaDie", -1, 0f);

                // SpriteRenderer 안겹치도록 Idle 스프라이트 비움
                sr.sprite = null;

                // 애니메이션 길이에 맞춰 제거
                float animLength = animator.GetCurrentAnimatorStateInfo(0).length;
                Destroy(gameObject, animLength);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
