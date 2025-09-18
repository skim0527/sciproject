using UnityEngine;

public class MissileSmoke : MonoBehaviour
{
    public float lifeTime = 0.5f; // 연기 지속 시간

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }
}

