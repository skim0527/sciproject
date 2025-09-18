using UnityEngine;
using System.Collections;

public class MissileSpawner : MonoBehaviour
{
    public GameObject warningPrefab;
    public GameObject missilePrefab;
    public float warningTime = 1.5f;
    public float missileSpeed = 10f;

    private bool triggered = false;

    void Update()
    {
        // 화면 오른쪽 x=10에 도달하면
        if (!triggered && transform.position.x <= 10f)
        {
            triggered = true;
            StartCoroutine(SpawnMissileRoutine());
        }
    }

    IEnumerator SpawnMissileRoutine()
    {
        // 1) 경고 생성
        var warn = Instantiate(warningPrefab, new Vector3(10f, transform.position.y, 0), Quaternion.identity);

        // 경고를 화면에 고정시키려면 → 경고에 Mover 붙은 경우 끊어버리기
        var mover = warn.GetComponent<Mover>();
        if (mover) Destroy(mover);

        yield return new WaitForSeconds(warningTime);

        if (warn) Destroy(warn);

        // 2) 미사일 생성
        var missile = Instantiate(missilePrefab, new Vector3(10f, transform.position.y, 0), Quaternion.identity);
        var rb = missile.GetComponent<Rigidbody2D>();
        if (rb)
        {
            rb.gravityScale = 0;
            rb.velocity = Vector2.left * missileSpeed;
        }
    }
}
