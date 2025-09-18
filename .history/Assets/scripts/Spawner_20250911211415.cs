using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour
{
    [Header("Missile")]
    public GameObject warningPrefab;
    public GameObject missilePrefab;
    public float baseMissileSpeed = 14f;
    public float warningLeadTime = 2f;
    public Transform[] sharedSpawnPoints;

    public void SpawnMissile(int spawnIndex)
    {
        StartCoroutine(TL_Missile(spawnIndex));
    }

    IEnumerator TL_Missile(int spawnIndex)
    {
        if (!missilePrefab || !warningPrefab || sharedSpawnPoints == null || sharedSpawnPoints.Length == 0) yield break;

        int ix = Mathf.Clamp(spawnIndex, 0, sharedSpawnPoints.Length - 1);
        var sp = sharedSpawnPoints[ix];

        var warn = Instantiate(warningPrefab, sp.position, Quaternion.identity);
        yield return new WaitForSeconds(Mathf.Max(0f, warningLeadTime));
        if (warn) Destroy(warn);

        float stageMul = GameData.Instance ? GameData.Instance.GetStageSpeedMult() : 1f;
        float rageMul  = GameData.Instance ? GameData.Instance.GetRageEnemyMissileSpeedMult() : 1f;
        float shotSpeed = baseMissileSpeed * stageMul * rageMul;

        var m = Instantiate(missilePrefab, sp.position, Quaternion.identity);
        var rb = m.GetComponent<Rigidbody2D>();
        if (rb) rb.linearVelocity = Vector2.left * shotSpeed;
    }
}
