using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ZigzagLightning : MonoBehaviour
{
    [Header("Settings")]
    public float life = 0.5f;      
    public int damage = 999;       

    [Header("Effects")]
    public GameObject smokePrefab; 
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
            // floor 와 닿으면 → 충돌 위치 가져오기
            Vector3 spawnPos = transform.position;

            // 정확한 충돌 좌표 구하기 (Collider bounds)
            if (other is BoxCollider2D || other is CircleCollider2D)
            {
                // 가장 가까운 점을 가져옴
                Vector2 closest = other.ClosestPoint(transform.position);
                spawnPos = closest;
            }

            if (smokePrefab)
                Instantiate(smokePrefab, spawnPos, Quaternion.identity);
        }
    }
}
