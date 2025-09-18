using UnityEngine;

[System.Serializable]
public class PhaseData
{
    [System.Serializable]
    public class PhaseEvent
    {
        public float time;      // 언제 스폰?
        public EventKind kind;  // 무엇을 스폰? Enemy, Missile, Obstacle1~4, Mana
        public int count = 1;   // 몇 개 스폰?
        public int index = 0;   // 스폰 위치 인덱스 (예: 미사일 Lane, Obstacle SpawnPoint)
        public float interval = 0f; // 연속 발사 간격(적/미사일 등)
        public float warning = -1f; // 미사일 전용: 경고 시간(기본값 = GameData.warningTime)
        public int enemyType = 0;   // 특정 적 타입(0이면 랜덤)
    }

    public enum EventKind { Enemy, Missile, Obstacle1, Obstacle2, Obstacle3, Obstacle4, Mana }

    [Tooltip("타임라인 이벤트들 (0~15초 동안 발생)")]
    public PhaseEvent[] timeline = new PhaseEvent[0];
}
