using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ZigzagLightning : MonoBehaviour
{
    [Header("Settings")]
    public float life = 0.5f;      
    public int damage = 999;       

    [Header("Effects")]
    public string floorTag = "floor"; 

    void OnEnable()
    {
        // 자동 파괴 예약
        Destroy(gameObject, life);
    }

    // ⚡ 적 맞음
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
        }
        else if (other.CompareTag(floorTag))
        {
            // floor 와 닿으면 추가 로직 필요 시 작성
        }
    }
}
