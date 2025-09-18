using UnityEngine;
using System.Collections;

public class MissileSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject warningPrefab;   // 경고 프리팹
    public GameObject missilePrefab;   // 미사일 프리팹

    [Header("Settings")]
    public float warningTime = 1.5f;   // 경고 지속 시간
    public float fireX = 10f;          // 발사 위치 X 좌표

    public void TriggerMissile()
    {
        StartCoroutine(SpawnMissileRoutine());
    }

    private IEnumerator SpawnMissileRoutine()
    {
        // 발사 위치 계산 (x=fireX, y는 현재 위치, z=0)
        Vector3 firePos = new Vector3(fireX, transform.position.y, 0f);

        // 경고 생성
        GameObject warn = null;
        if (warningPrefab != null)
        {
            warn = Instantiate(warningPrefab, firePos, Quaternion.identity);
        }

        // 경고 시간 대기
        yield return new WaitForSeconds(warningTime);

        // 경고 제거
        if (warn != null) Destroy(warn);

        // 미사일 발사
        if (missilePrefab != null)
        {
            Instantiate(missilePrefab, firePos, Quaternion.identity);
        }
    }
}
