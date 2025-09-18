using UnityEngine;

[System.Serializable]
public class PhaseData
{
    [System.Serializable]
    public class PhaseEvent
    {
        public float time;           // 0~15초 사이
        public EventKind kind;       // Enemy, Missile, Obstacle1..4, Mana
        public int   count = 1;      // 몇 개?
        public int   index = 0;      // 스폰 지점 인덱스(미사일 레인/장애물 포인트 등)
        public float interval = 0f;  // 연속 발사 간격(적/미사일용)
        public float warning = -1f;  // 미사일 경고(음수면 스포너의 기본값 사용)
        public int   enemyType = 0;  // 1~N: 특정 적, 0이면 랜덤
    }

    public enum EventKind { Enemy, Missile, Obstacle1, Obstacle2, Obstacle3, Obstacle4, Mana }

    [Tooltip("이 페이즈 15초 동안 발생할 이벤트들")]
    public PhaseEvent[] timeline = new PhaseEvent[0];
}
