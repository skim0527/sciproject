using UnityEngine;

[System.Serializable]
public class PhaseData
{
    [Header("Timeline only (time + kind)")]
    public PhaseEvent[] timeline = new PhaseEvent[0];

    [System.Serializable]
    public struct PhaseEvent
    {
        public float time;   // 0~15초
        public EventKind kind;
    }

    public enum EventKind
    {
        Enemy,          // 적 1마리
        Missile,        // 미사일 1발 (경고 자동, 레인 랜덤)
        Mana,           // 마나 1개 (스폰포인트 랜덤)
        Obstacle1,      // 위/유형1 — 포인트들 중 랜덤
        Obstacle2,      // 아래/유형2 — 포인트들 중 랜덤
        Obstacle3,      // 짧은/유형3 — 단일 포인트
        Obstacle4       // 예비/유형4 — 포인트들 중 랜덤
    }
}
