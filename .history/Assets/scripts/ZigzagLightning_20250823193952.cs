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

    [Header("Player4 전용 옵션")]
    public bool isPlayer4 = false;     // Inspector에서 체크
    public float smokeForwardX = 0f;   // +X 이동값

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
            // pivot 기준 Raycast ↓↓
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 10f, floorMask);
            if (hit.collider != null)
            {
                Vector3 pos = hit.point;

                // Player4 전용으로 +X 이동
                if (isPlayer4 && smokeForwardX != 0f)
                    pos += new Vector3(smokeForwardX, 0f, 0f);

                if (smokePrefab)
                    Instantiate(smokePrefab, pos, Quaternion.identity);
            }

            smokeSpawned = true;
        }
    }
}
