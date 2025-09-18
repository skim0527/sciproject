using UnityEngine;

public class Mover : MonoBehaviour
{
    public float baseSpeed = 1f;

    void Update()
    {
        float mult = GameData.Instance ? GameData.Instance.GetStageSpeedMult() : 0.5f;
        transform.position += Vector3.left * baseSpeed * mult * Time.deltaTime;
    }
}