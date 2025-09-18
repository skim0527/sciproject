using UnityEngine;

[System.Serializable]
public class PhaseData
{
    [Tooltip("이 페이즈에서 실행할 타임라인 이벤트들 (시간 오름차순 권장)")]
    public PhaseEvent[] timeline = new PhaseEvent[0];

    [System.Serializable]
    public class PhaseEvent
    {
        [Min(0f)] public float time = 0f;              // 0~페이즈 길이(기본 15초)
        public EventKind kind = EventKind.Enemy;       // enemy / mana / missile / obstacle1~4

        [Min(1)] public int count = 1;                 // 몇 개 스폰할지
        public int index = 0;                           // 스폰포인트 인덱스(미사일/장애물/아이템에서 사용)
        [Min(0)] public int enemyType = 0;             // 0=랜덤, 1~N = 그 번호 적

        [Min(0f)] public float interval = 0f;          // 같은 이벤트를 연사할 때 간격(초)
        public float warning = -1f;                     // 미사일 경고 시간(음수면 기본값)
    }

    public enum EventKind
    {
        Enemy,
        Mana,
        Missile,
        Obstacle1,   // UpBig 같은 첫번째 장애물
        Obstacle2,   // DownBig
        Obstacle3,   // Short
        Obstacle4    // 추가 장애물(여분)
    }
}
