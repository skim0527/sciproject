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
    private Coroutine fireRoutine; // 현재 실행 중인 코루틴 저장
    private GameObject activeWarning; // 현재 생성된 경고 저장

    void Update()
    {
        if (!fired && transform.position.x <= fireX)
        {
            fired = true;
            fireRoutine = StartCoroutine(FireMissile());
        }
    }

    private IEnumerator FireMissile()
    {
        Vector3 firePos = new Vector3(fireX, transform.position.y, 0f);

        // 1) 경고 생성
        if (warningPrefab != null)
        {
            activeWarning = Instantiate(warningPrefab, firePos, Quaternion.identity);
        }

        // 2) 경고 시간 대기
        yield return new WaitForSeconds(warningTime);

        if (activeWarning != null) Destroy(activeWarning);

        // 3) 미사일 생성
        if (missilePrefab != null)
        {
            var missile = Instantiate(missilePrefab, firePos, Quaternion.identity);
            var rb = missile.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.left * missileSpeed;
            }
        }

        fireRoutine = null; // 완료 후 비움
    }

    // ✅ 리셋 함수
    public void ResetSpawner()
    {
        fired = false;

        // 실행 중이던 코루틴 정지
        if (fireRoutine != null)
        {
            StopCoroutine(fireRoutine);
            fireRoutine = null;
        }

        // 경고 오브젝트 정리
        if (activeWarning != null)
        {
            Destroy(activeWarning);
            activeWarning = null;
        }

        // 혹시 씬에 남은 Warning 전부 정리
        var warnings = GameObject.FindGameObjectsWithTag("Warning");
        foreach (var w in warnings)
        {
            Destroy(w);
        }
    }
}
