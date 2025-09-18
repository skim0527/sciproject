using UnityEngine;

public class Mover : MonoBehaviour
{
    [Header("Settings")]
    public float baseSpeed = 1f;
    public bool useRageBoostForEnemyOrMissile = false; // 적/미사일은 true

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
