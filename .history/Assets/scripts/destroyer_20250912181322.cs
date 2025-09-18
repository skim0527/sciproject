using UnityEngine;

public class Destroyer : MonoBehaviour
{
    [Tooltip("왼쪽 끝(End) 트랜스폼을 드래그")]
    public Transform destroyPoint;

    [Tooltip("이 페이즈(오브젝트) 전체 가로폭. 0이면 자동측정")]
    public float width = 0f;

    void Awake()
    {
        if (width <= 0f)
        {
            // BoxCollider2D → Collider2D → Renderer 순으로 폭을 자동 측정
            var box = GetComponent<BoxCollider2D>();
            if (box) width = box.bounds.size.x;
            else
            {
                var col = GetComponentInChildren<Collider2D>();
                if (col) width = col.bounds.size.x;
                else
                {
                    var rend = GetComponentInChildren<Renderer>();
                    if (rend) width = rend.bounds.size.x;
                }
            }
            if (width <= 0f) width = 30f; // 최종 폴백
        }
    }

    void Update()
    {
        if (!destroyPoint) return;

        // Pivot이 중앙이므로 "오브젝트의 오른쪽 끝"을 왼쪽 파괴선과 비교
        float rightEdge = transform.position.x + width * 0.5f;
        if (rightEdge <= destroyPoint.position.x)
            Destroy(gameObject);
    }
}
