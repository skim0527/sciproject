using UnityEngine;
using System.Collections;

public class Mana : MonoBehaviour
{
    [Header("Sprites & Animation")]
    public Sprite idleSprite;           
    public Sprite[] collectSprites;     
    public float collectAnimTime = 0.3f; 

    private SpriteRenderer sr;
    private bool collected = false;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null && idleSprite != null)
            sr.sprite = idleSprite;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;
            GameData.Instance?.OnManaPicked();

            Debug.Log("🍀 Mana Collected! 애니메이션 시작");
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
        else
        {
            Debug.LogWarning("⚠️ collectSprites 비어있음 → IdleSprite만 사용됨");
        }

        Destroy(gameObject);
    }
}
