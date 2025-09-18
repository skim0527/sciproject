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
        Destroy(gameObject, life);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
        }

        if (other.CompareTag(floorTag))
        {
            Vector3 spawnPos = other.ClosestPoint(transform.position);
            if (smokePrefab)
                Instantiate(smokePrefab, spawnPos, Quaternion.identity);
        }
    }
}
