using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class ZigzagLightning : MonoBehaviour
{
    [Header("Settings")]
    public float life = 0.5f;      
    public int damage = 999;       

    [Header("Effects")]
    public GameObject smokePrefab; 
    public LayerMask floorMask;    // "floor" 전용 Layer 지정

    void OnEnable()
    {
        Destroy(gameObject, life);

        // 번개가 생성되면 아래 방향으로 Raycast 쏴서 바닥 위치 찾기
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 20f, floorMask);
        if (hit.collider != null)
        {
            Vector3 spawnPos = hit.point;
            if (smokePrefab)
                Instantiate(smokePrefab, spawnPos, Quaternion.identity);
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
