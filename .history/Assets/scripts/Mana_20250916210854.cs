using UnityEngine;
using System.Collections;

public class Mana : MonoBehaviour
{
    [Header("Sprites & Animation")]
    public Sprite idleSprite;           // 평소 보여줄 스프라이트
    public Sprite[] collectSprites;     // 먹었을 때 재생할 프레임 애니메이션
    public float collectAnimTime = 0.3f; // 총 애니메이션 시간

    private SpriteRenderer sr;
    private bool collected = false;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        // Idle 상태로 시작
        if (sr != null && idleSprite != null)
            sr.sprite = idleSprite;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;

            // ✅ 점수 반영
            GameData.Instance.OnManaPicked();

            // 애니메이션 실행
            StartCoroutine(PlayCollectAnimation());
        }
    }

    private IEnumerator PlayCollectAnimation()
    {
        if (collectSprites.Length > 0 && sr != null)
        {
            float frameTime = collectAnimTime / collectSprites.Length;

            for (int i = 0; i < collectSprites.Length; i++)
            {
                sr.sprite = collectSprites[i];
                yield return new WaitForSeconds(frameTime);
            }
        }

        // 마지막에 오브젝트 삭제
        Destroy(gameObject);
    }
}
