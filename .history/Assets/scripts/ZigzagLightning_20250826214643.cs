using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class ZigzagLightning : MonoBehaviour
{
    
    [Header("Settings")]
    public float life = 0.5f;         // 번개 지속시간
    [HideInInspector] public int damage; // 플레이어가 생성할 때 세팅해줌

    [Header("Animation")]
    public Sprite[] lightningFrames;  // Inspector에 넣을 스프라이트 배열
    public float frameRate = 0.15f;   // 프레임 전환 간격

    // 내부 상태
    private SpriteRenderer sr;
    private int currentFrame = 0;
    private float timer = 0f;
    private bool hasHit = false;      // 적에게 이미 타격했는지 체크
    private HashSet<GameObject> hitEnemies = new HashSet<GameObject>();

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        var rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.bodyType = RigidbodyType2D.Kinematic; // ✅ 최신 방식
        rb.simulated = true;

        var col = GetComponent<BoxCollider2D>();
        col.isTrigger = true;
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

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") && !hitEnemies.Contains(other.gameObject))
        {
            hitEnemies.Add(other.gameObject);
            other.gameObject.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
        }
    }
}
