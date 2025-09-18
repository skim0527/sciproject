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
    public Sprite[] lightningFrames; 
    public float frameRate = 0.15f;  

    private SpriteRenderer sr;
    private int currentFrame = 0;
    private float timer = 0f;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        // Rigidbody2D는 물리 영향 안 받도록
        var rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.isKinematic = true;
    }

    private void Start()
    {
        if (lightningFrames != null && lightningFrames.Length > 0)
        {
            sr.sprite = lightningFrames[0]; // 첫 프레임 바로 보여주기
        }
        Destroy(gameObject, life);
    }

    private void Update()
    {
        if (lightningFrames == null || lightningFrames.Length == 0) return;

        timer += Time.deltaTime;
        if (timer >= frameRate)
        {
            timer = 0f;
            currentFrame = (currentFrame + 1) % lightningFrames.Length;
            sr.sprite = lightningFrames[currentFrame];
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
        }
    }
}
