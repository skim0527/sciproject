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

    void OnEnable()
    {
        Destroy(gameObject, life);
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        // 적 맞음
        if (col.collider.CompareTag("Enemy"))
        {
            col.collider.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
        }

        // 바닥 맞음
        if (col.collider.CompareTag("floor"))
        {
            Vector2 hitPos = col.GetContact(0).point; // 충돌 지점
            if (smokePrefab)
                Instantiate(smokePrefab, hitPos, Quaternion.identity);
        }
    }
}
