// HitboxP1.cs (hitboxPrefabP1 안에 붙이기)
using UnityEngine;

public class HitboxP1 : MonoBehaviour
{
    public int damage = 1;
    public float lifeTime = 0.2f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
        }
    }
}
