using UnityEngine;

using UnityEngine;

public class SmokeMover : MonoBehaviour
{
    public float speed = 2.5f;
    public float lifetime = 1.0f;
    public Vector2 dir = Vector2.left;

    void Start() { Destroy(gameObject, lifetime); }
    void Update() { transform.position += (Vector3)(dir * speed * Time.deltaTime); }
}