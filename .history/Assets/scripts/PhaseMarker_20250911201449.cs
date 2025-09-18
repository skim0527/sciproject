using UnityEngine;

public class PhaseMarker : MonoBehaviour
{
    [Tooltip("이 오브젝트가 스폰될 시간(초)")]
    public float spawnTime = 0f;

    [Tooltip("스폰될 종류 (Enemy, Mana, Obstacle 등)")]
    public PhaseData.EventKind kind;

    [Tooltip("Mana 전용 인덱스")]
    public int manaIndex = 0;
}
