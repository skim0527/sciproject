using UnityEngine;

public class Mover : MonoBehaviour
{
    [Header("Settings")]
    public float baseSpeed = 1f;

    [Tooltip("적/미사일이면 체크 (분노 때 1.5배 가속)")]
    public bool useRageBoostForEnemyOrMissile = false;

    void Update()
    {
        float mult = 1f;
        if (GameData.Instance)
        {
            mult *= GameData.Instance.GetStageSpeedMult();
            if (useRageBoostForEnemyOrMissile)
                mult *= GameData.Instance.GetRageEnemyMissileSpeedMult();
        }

        transform.position += Vector3.left * baseSpeed * mult * Time.deltaTime;
    }
}
