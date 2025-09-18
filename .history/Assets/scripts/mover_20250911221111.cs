using UnityEngine;

public class Mover : MonoBehaviour
{
    public float baseSpeed = 0.5f;

    void Update()
    {
        float mult = GameData.Instance ? GameData.Instance.GetStageSpeedMult() : 1f;
        transform.position += Vector3.left * baseSpeed * mult * Time.deltaTime;
    }
}