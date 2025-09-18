using UnityEngine;

public class ZigzagLightning : MonoBehaviour
{
    [Header("Effect Prefab")]
    public GameObject smokePrefab;   // 연기 프리팹 (Inspector에서 연결)

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 접촉 지점 가져오기
        if (collision.contactCount > 0)
        {
            Vector2 contactPoint = collision.GetContact(0).point;

            // 연기 생성 (땅 좌표 기준)
            Instantiate(smokePrefab, contactPoint, Quaternion.identity);

            // 번개는 충돌 시 제거하고 싶다면 ↓
            Destroy(gameObject);
        }
    }
}
