using UnityEngine;


public class SpawnSmokeOnFloor2D : MonoBehaviour
{
    [SerializeField] private Player player; 
    [Header("Assign in Inspector")]
    [SerializeField] private GameObject smokePrefab;   // SmokeEffectPrefab
    [SerializeField] private string floorTag = "floor";

    [Header("Smoke Params")]
    [SerializeField] private float smokeSpeed = 2.5f;
    [SerializeField] private float smokeLifetime = 1f;

    private bool spawned = false;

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
        if (player && player.characterType == 5) return; // P5면 공용 smoke 무시

        spawned = true;
        Vector3 pos = new Vector3(worldPos.x, worldPos.y + 0.05f, 0f);
        var smoke = Instantiate(smokePrefab, pos, Quaternion.identity);

        var mover = smoke.GetComponent<SmokeMover>();
        if (mover == null) mover = smoke.AddComponent<SmokeMover>();
        mover.speed = smokeSpeed;
        mover.lifetime = smokeLifetime;
    }
}
