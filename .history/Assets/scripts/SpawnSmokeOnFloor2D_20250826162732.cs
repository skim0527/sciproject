using UnityEngine;

public class SpawnSmokeOnFloor2D : MonoBehaviour
{
    [Header("Assign in Inspector")]
    [SerializeField] private GameObject smokePrefab;   // 공용 SmokeEffectPrefab
    [SerializeField] private string floorTag = "floor";

    [Header("Smoke Params")]
    [SerializeField] private float smokeSpeed = 2.5f;
    [SerializeField] private float smokeLifetime = 1f;

    private bool spawned = false;

    // 🚫 P5 전용 스모크와 충돌하지 않게 Player 타입 체크
    private Player player;

    private void Awake()
    {
        // Player 본체에 붙어 있으면 아예 꺼버림
        if (GetComponent<Player>() || GetComponentInParent<Player>())
        {
            enabled = false;
            return;
        }

        // 씬에서 Player 찾기 (P5 체크용)
        player = Object.FindFirstObjectByType<Player>();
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
        Vector2 p = other.ClosestPoint(transform.position);
        Spawn(p);
    }

    private void Spawn(Vector2 worldPos)
    {
        if (!smokePrefab) return;

        // ✅ P5 캐릭터일 땐 공용 스모크 생성 금지
        if (player && GameData.Instance.selectedPlayerType == 5)
            return;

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
