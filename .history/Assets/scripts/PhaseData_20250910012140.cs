using UnityEngine;

[CreateAssetMenu(fileName = "PhaseData", menuName = "Game/PhaseData")]
public class PhaseData : ScriptableObject
{
    [System.Serializable]
    public enum EventKind
    {
        Enemy, Missile, Mana,
        Obstacle1, Obstacle2, Obstacle3, Obstacle4
    }

    [System.Serializable]
    public class PhaseEvent
    {
        public float time;       // 몇 초에 스폰?
        public EventKind kind;   // Enemy/Mana/Missile/Obstacle

        // 필요한 부가 정보
        public int enemyType = 1; // 적 타입 (1~N)
        public int index = 0;     // 스폰 위치 (아이템/미사일/장애물 선택)
    }

    [Tooltip("타임라인 이벤트들")]
    public PhaseEvent[] timeline;
}
