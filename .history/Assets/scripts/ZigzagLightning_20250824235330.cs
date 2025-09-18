using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class ZigzagLightning : MonoBehaviour
{
    [Header("Settings")]
    public float life = 0.5f;      // 번개 지속시간
    public int damage = 999;       // 적에게 줄 데미지

    [Header("Animation")]
    public Sprite[] lightningFrames; // Inspector에 넣을 스프라이트 2장
    public float frameRate = 0.15f;  // 프레임 전환 간격 (0.15초 = 초당 ~6FPS)


    // 내부 상태
    private SpriteRenderer sr;
    private int currentFrame = 0;
    private float timer = 0f;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        Destroy(gameObject, life);
    }

    private void Update()
    {
        // 스프라이트 프레임 전환
        if (lightningFrames == null || lightningFrames.Length == 0) return;

        timer += Time.deltaTime;
        if (timer >= frameRate)
        {
            timer = 0f;
            currentFrame = (currentFrame + 1) % lightningFrames.Length;
            sr.sprite = lightningFrames[currentFrame];
        }
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.collider.CompareTag("Enemy"))
        {
            // 적에게 데미지 전달
            col.gameObject.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
        }
    }
}
