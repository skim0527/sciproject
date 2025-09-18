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
    public LayerMask floorMask;   // Floor Layer만 체크

    private bool smokeSpawned = false;

    void OnEnable()
    {
        Destroy(gameObject, life);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
        }

        // 번개가 floor에 처음 닿았을 때
        if (!smokeSpawned && other.CompareTag(floorTag))
        {
            // pivot 기준으로 Raycast ↓↓
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 10f, floorMask);
            if (hit.collider != null)
            {
                if (smokePrefab)
                    Instantiate(smokePrefab, hit.point, Quaternion.identity);
            }

            smokeSpawned = true;
        }
    }
}
