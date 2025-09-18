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

    // ✅ 충돌(비-트리거)만 사용
    private void OnCollisionEnter2D(Collision2D col)
    {
        if (spawned) return;
        if (!col.collider.CompareTag(floorTag)) return;

        // 충돌 contact point
        Vector2 p = col.GetContact(0).point;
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
