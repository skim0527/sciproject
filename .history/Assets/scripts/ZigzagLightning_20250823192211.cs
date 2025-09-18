using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ZigzagLightning : MonoBehaviour
{
    [Header("Settings")]
    public float life = 0.5f;      // 0.5초 뒤 삭제
    public int damage = 999;       // 닿으면 무조건 처치

    [Header("Effects")]
    public GameObject smokePrefab; 
    public string floorTag = "floor"; 

    void OnEnable()
    {
        // 자동 파괴 예약
        Destroy(gameObject, life);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // ⚡ Enemy → 데미지 주기만
        if (other.CompareTag("Enemy"))
        {
            other.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
        }

        // ⚡ Floor → 충돌 좌표에 연기 생성
        if (other.CompareTag(floorTag))
        {
            Vector3 spawnPos = other.ClosestPoint(transform.position);

            if (smokePrefab)
                Instantiate(smokePrefab, spawnPos, Quaternion.identity);
        }
    }
}
