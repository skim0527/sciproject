using UnityEngine;

public class GateHealth : MonoBehaviour
{
    [Header("Sprites")]
    public Sprite normalSprite;   // 정상
    public Sprite damage1Sprite;  // 1단계 파손
    public Sprite damage2Sprite;  // 2단계 파손
    public Sprite brokenSprite;   // 최종 파괴

    [Header("Settings")]
    public int maxHits = 3; // 총 3번 맞으면 파괴
    private int hitCount = 0;

    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = normalSprite;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Destroy(other.gameObject); // ✅ 적 제거
            TakeHit();
        }
    }

    private void TakeHit()
    {
        hitCount++;

        if (hitCount == 1) sr.sprite = damage1Sprite;
        else if (hitCount == 2) sr.sprite = damage2Sprite;
        else if (hitCount >= maxHits)
        {
            sr.sprite = brokenSprite;
            // ✅ 여기서 GameOver 처리 넣을 수 있음
            Debug.Log("Gate Destroyed! (Game Over 예정)");
            GameData.Instance.TriggerGameOver();
        }
    }

    public void ResetGate()
    {
        hitCount = 0;
        if (sr != null)
            sr.sprite = normalSprite;
    }
}
