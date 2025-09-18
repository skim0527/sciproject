using UnityEngine;

public class Mana : MonoBehaviour
{
    private bool collected = false;
    private SpriteRenderer sr;
    private Animation anim;

    [Header("Sprites & Animation")]
    public Sprite idleSprite;          // 평소 스프라이트
    public AnimationClip collectAnim;  // 충돌 시 발동 애니메이션 (프레임 애니메이션)

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        // Animation 컴포넌트 추가
        anim = gameObject.AddComponent<Animation>();
        if (collectAnim != null)
        {
            anim.AddClip(collectAnim, "Collect");
        }

        // 평소 스프라이트 유지
        sr.sprite = idleSprite;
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

            // 애니메이션 실행
            if (collectAnim != null)
            {
                anim.Play("Collect");
                Destroy(gameObject, collectAnim.length); // 애니메이션 끝나면 삭제
            }
            else
            {
                Destroy(gameObject); // fallback
            }
        }
    }
}
