using UnityEngine;

public class Mana : MonoBehaviour
{
    [Header("Sprites & Animation")]
    public Sprite idleSprite;         // 평소에 보여줄 스프라이트
    public AnimationClip collectAnim; // 수집 시 실행할 애니메이션

    private SpriteRenderer sr;
    private Animator animator;
    private bool collected = false;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        // 시작할 때 Idle 스프라이트 보여주고, Animator는 꺼둔다
        if (sr != null && idleSprite != null)
            sr.sprite = idleSprite;

        if (animator != null)
            animator.enabled = false;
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

            // Animator 켜고 Collect 애니메이션 실행
            if (animator != null && collectAnim != null)
            {
                animator.enabled = true;
                animator.Play(collectAnim.name);

                // 애니메이션 길이 후 오브젝트 삭제
                Destroy(gameObject, collectAnim.length);
            }
            else
            {
                // 애니메이션이 없으면 그냥 즉시 삭제
                Destroy(gameObject);
            }
        }
    }
}
