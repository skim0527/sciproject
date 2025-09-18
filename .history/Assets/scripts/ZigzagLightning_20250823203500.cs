using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class ZigzagLightning : MonoBehaviour
{
    [Header("Settings")]
    public float life = 0.5f;    
    public int damage = 999;     

    [Header("Effects")]
    public GameObject smokePrefab; 
    public string floorTag = "floor"; 
    public float smokeYOffset = 0.05f;

    private void Start()
    {
        Destroy(gameObject, life);
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.collider.CompareTag(floorTag))
        {
            // 땅 기준 contact point
            Vector2 contact = col.GetContact(0).point;
            Vector3 spawnPos = new Vector3(contact.x, contact.y + smokeYOffset, 0f);

            if (smokePrefab)
                Instantiate(smokePrefab, spawnPos, Quaternion.identity);
        }

        if (col.collider.CompareTag("Enemy"))
        {
            col.gameObject.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
        }
    }
}
