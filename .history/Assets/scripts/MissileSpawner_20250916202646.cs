using UnityEngine;
using System.Collections;

public class MissileSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject warningPrefab;
    public GameObject missilePrefab;

    [Header("Settings")]
    public float warningTime = 1.5f;
    public float fireX = 10f;        // 발사 기준 X 좌표 (고정)
    public float missileSpeed = 10f;

    private bool fired = false;
    private Coroutine fireRoutine; // 👈 여기 추가!

    void Update()
    {
        // 페이즈에 붙어서 움직이지만, 발사 조건은 "내 위치가 fireX를 지난 순간"
        if (!fired && transform.position.x <= fireX)
        {
            fired = true;
            fireRoutine = StartCoroutine(FireMissile()); // 👈 코루틴 핸들 저장
        }
    }

    private IEnumerator FireMissile()
    {
        Vector3 firePos = new Vector3(fireX, transform.position.y, 0f);

        // 1) 경고 생성 (고정된 위치에 생성)
        GameObject warn = null;
        if (warningPrefab != null)
        {
            warn = Instantiate(warningPrefab, firePos, Quaternion.identity);
        }

        // 2) 경고 시간만큼 대기
        yield return new WaitForSeconds(warningTime);

        if (warn != null) Destroy(warn);

        // 3) 미사일 생성 (화면에 고정된 위치에서 왼쪽으로 날아감)
        if (missilePrefab != null)
        {
            var missile = Instantiate(missilePrefab, firePos, Quaternion.identity);
            var rb = missile.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.left * missileSpeed;
            }
        }
    }

    // ✅ 리셋 함수 추가
    public void ResetSpawner()
    {
        fired = false;

        if (fireRoutine != null)
        {
            StopCoroutine(fireRoutine);
            fireRoutine = null;
        }

        // 만약 경고 프리팹이 씬에 남아있으면 정리
        var warnings = GameObject.FindGameObjectsWithTag("Warning");
        foreach (var w in warnings)
        {
            Destroy(w);
        }
    }
}
