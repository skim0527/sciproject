using UnityEngine;

public class Hitbox : MonoBehaviour
{
    public int damage = 1;
    public float lifeTime = 0.2f; // 짧게 존재 후 사라짐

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
