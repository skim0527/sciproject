using UnityEngine;
using System.Collections;

public class MissileSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject warningPrefab;   // 경고 프리팹
    public GameObject missilePrefab;   // 미사일 프리팹

    [Header("Settings")]
    public float warningTime = 1.5f;   // 경고 지속 시간
    public Transform firePoint;        // 미사일/경고 생성 위치

    public void TriggerMissile()
    {
        StartCoroutine(SpawnMissileRoutine());
    }

    private IEnumerator SpawnMissileRoutine()
    {
        // 경고 생성
        GameObject warn = null;
        if (warningPrefab != null && firePoint != null)
        {
            warn = Instantiate(warningPrefab, firePoint.position, Quaternion.identity);
        }

        // 경고 시간 대기
        yield return new WaitForSeconds(warningTime);

        // 경고 제거
        if (warn != null) Destroy(warn);

        // 미사일 발사
        if (missilePrefab != null && firePoint != null)
        {
            Instantiate(missilePrefab, firePoint.position, Quaternion.identity);
        }
    }
}
