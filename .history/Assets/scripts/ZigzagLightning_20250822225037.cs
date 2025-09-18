using UnityEngine;

public class ZigzagLightning : MonoBehaviour
{
    public float life = 0.5f;   // 0.5초 후 사라짐
    public int damage = 999;    // 닿으면 즉사

    void Start()
    {
        Destroy(gameObject, life); // 자동 파괴
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // 적을 무조건 처리
            other.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
            Destroy(gameObject); // 맞으면 즉시 사라져도 되고, life 타이머까지 유지해도 됨
        }
    }
}
