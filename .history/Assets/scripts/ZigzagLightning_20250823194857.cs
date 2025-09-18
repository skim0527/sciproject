using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ZigzagLightning : MonoBehaviour
{
    [Header("Lifetime / Damage")]
    public float life = 0.5f;
    public int damage = 999;

    [Header("Smoke")]
    public GameObject smokePrefab;           // 연기 프리팹
    public LayerMask floorMask;              // Floor가 속한 Layer만 체크(예: Default 또는 Floor)
    public string   floorTag = "floor";      // 참고용(필수 아님)

    [Header("Raycast")]
    public Transform tip;                    // ⚡ 스프라이트의 ‘땅과 닿는 끝점’(필수)  ← 프리팹에 빈 자식으로 배치
    public float rayDownDistance = 3f;       // 아래로 쏠 최대 거리

    [Header("Player4 전용 보정")]
    public bool isPlayer4 = true;            // P4 프리팹이면 체크
    public float smokeForwardLocalX = 0f;    // +X 로 당기는 양(로컬 기준). 필요 없으면 0

    bool smokeSpawned;

    void OnEnable()
    {
        // 번개 수명
        Destroy(gameObject, life);

        // 바닥 위치를 ‘정확히’ 찾아서 연기 생성
        TrySpawnSmokeAtFloorOnce();
    }

    // 적 데미지는 Trigger로만 처리 (연기 스폰은 Raycast로 처리)
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.SendMessage("Hit", damage, SendMessageOptions.DontRequireReceiver);
        }
    }

    void TrySpawnSmokeAtFloorOnce()
    {
        if (smokeSpawned || !smokePrefab) return;

        // Ray 시작 지점: tip 지정이 가장 정확함
        Vector3 start = tip ? tip.position : GetRendererBottomCenter();

        // 월드 ‘아래’로만 쏜다. (번개 각도/피벗 무관)
        RaycastHit2D hit = Physics2D.Raycast(start, Vector2.down, rayDownDistance, floorMask);
        if (!hit.collider) return;

        // floor 태그를 쓰면 한 번 더 확인(선택)
        if (!string.IsNullOrEmpty(floorTag) && !hit.collider.CompareTag(floorTag)) return;

        Vector3 pos = hit.point;

        // Player4 전용: 로컬 +X 방향으로 앞당김
        if (isPlayer4 && Mathf.Abs(smokeForwardLocalX) > 0f)
            pos += transform.right * smokeForwardLocalX;

        Instantiate(smokePrefab, pos + Vector3.up * 0.02f, Quaternion.identity); // 살짝 띄워 겹침 방지
        smokeSpawned = true;
    }

    // tip을 안 넣었을 때 대비용: 스프라이트 ‘아래 중앙’ 근사값
    Vector3 GetRendererBottomCenter()
    {
        var sr = GetComponent<SpriteRenderer>();
        if (sr && sr.sprite)
        {
            Bounds b = sr.bounds;                       // 월드 AABB
            return new Vector3(b.center.x, b.min.y, 0); // 아래 중앙
        }
        return transform.position;
    }
}
