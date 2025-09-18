using UnityEngine;

public class SmokeMover : MonoBehaviour
{
    public float speed = 2.5f;   // -x로 이동 속도
    public float lifetime = 1f;  // 1초 후 삭제

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime; // 월드 -X
    }
}