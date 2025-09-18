using UnityEngine;

[CreateAssetMenu(fileName = "PhaseData", menuName = "Game/PhaseData")]
public class PhaseData : ScriptableObject
{
    [System.Serializable]
    public enum EventKind
    {
        Enemy, Missile, Mana,
        BigO, BigOleft, BigOright, MiddleO, MiddleOleft, MiddleOright, SmallO
    }

    [System.Serializable]
    public class PhaseEvent
    {
        public float time;       // 몇 초에 스폰?
        public EventKind kind;   // 무엇을 스폰할지

        // ✅ 오직 마나만 위치 인덱스를 쓸 수 있게
        public int spawnIndex = 0; // itemSpawnPoints에서 사용할 인덱스(마나 전용)
    }

    [Tooltip("타임라인 이벤트들 (0~15초)")]
    public PhaseEvent[] timeline;
}
