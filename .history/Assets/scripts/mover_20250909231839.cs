using UnityEngine;

public class Mover : MonoBehaviour
{
    [Header("Settings")]
    public float baseSpeed = 1f;
    public bool useRageBoostForEnemyOrMissile = false; // 적/미사일이면 체크

    void Update()
    {
        float mult = GameData.Instance ? GameData.Instance.GetStageSpeedMult() : 1f;
        if (useRageBoostForEnemyOrMissile && GameData.Instance)
            mult *= GameData.Instance.GetRageEnemyMissileSpeedMult();

        transform.position += Vector3.left * baseSpeed * mult * Time.deltaTime;
    }
}
