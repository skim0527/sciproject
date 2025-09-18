using UnityEngine;

public class Mover : MonoBehaviour
{
    [Header("Settings")]
    public float baseSpeed = 1f;

    void Update()
    {
        float mult = GameData.Instance ? GameData.Instance.GetStageSpeedMult() : 1f;

        // Rage 배속 적용 ❌ (지움)
        transform.position += Vector3.left * baseSpeed * mult * Time.deltaTime;
    }
}
