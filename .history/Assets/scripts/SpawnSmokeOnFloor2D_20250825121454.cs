using UnityEngine;

public class SpawnSmokeOnFloor2D : MonoBehaviour
{
    [Header("Assign in Inspector")]
    [SerializeField] private GameObject smokePrefab;   // SmokeEffectPrefab
    [SerializeField] private string floorTag = "floor";

    [Header("Smoke Params")]
    [SerializeField] private float smokeSpeed = 2.5f;
    [SerializeField] private float smokeLifetime = 1f;

    private bool spawned = false;

    private void Awake()
    {
        // 🚫 Player 오브젝트에는 이 스크립트가 실행되지 않도록 자동 차단
        if (GetComponent<Player>() || GetComponentInParent<Player>())
        {
            enabled = false;
        }
    }

    // 충돌(비-트리거)용
    private void OnCollisionEnter2D(Collision2D col)
    {
        if (spawned || !col.collider.CompareTag(floorTag)) return;
        Vector2 p = col.GetContact(0).point;
        Spawn(p);
    }

    // 트리거용
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (spawned || !other.CompareTag(floorTag)) return;
        // 트리거엔 contact point가 없으니, 가장 가까운 바닥점으로 대체
        Vector2 p = other.ClosestPoint(transform.position);
        Spawn(p);
    }

    private void Spawn(Vector2 worldPos)
    {
        if (!smokePrefab) return;

        spawned = true;

        // 살짝 위로 띄워서(겹침 방지)
        Vector3 pos = new Vector3(worldPos.x, worldPos.y + 0.05f, 0f);
        var smoke = Instantiate(smokePrefab, pos, Quaternion.identity);

        // SmokeMover 자동 보정
        var mover = smoke.GetComponent<SmokeMover>();
        if (mover == null) mover = smoke.AddComponent<SmokeMover>();
        mover.speed = smokeSpeed;
        mover.lifetime = smokeLifetime;
    }
}
