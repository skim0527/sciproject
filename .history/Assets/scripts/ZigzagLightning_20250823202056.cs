using UnityEngine;

public class ZigzagLightning : MonoBehaviour
{
    [Header("Settings")]
    public float life = 0.5f;
    public int damage = 999;

    [Header("Effects")]
    public GameObject smokePrefab;
    public string floorTag = "floor";
    public float smokeYOffset = 0.05f;  // 살짝 위로 띄우기

    void OnEnable()
    {
        Destroy(gameObject, life);

        // 번개 아래로 Raycast 쏴서 floor 위치 찾기
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 10f, LayerMask.GetMask("Default"));
        if (hit.collider != null && hit.collider.CompareTag(floorTag))
        {
            if (smokePrefab)
            {
                Vector3 spawnPos = hit.point + Vector2.up * smokeYOffset;
                Instantiate(smokePrefab, spawnPos, Quaternion.identity);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
        }
    }
}
