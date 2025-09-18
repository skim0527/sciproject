using UnityEngine;

[System.Serializable]
public class PhaseData
{
    [Header("▼ 기존(분산 스폰) — 타임라인 없을 때만 사용")]
    public int enemyCount = 3;
    public float enemySpawnRate = 1.0f;

    public int upBigObstacleCount = 0;
    public int downBigObstacleCount = 0;
    public int shortObstacleCount = 0;
    public int missileObstacleCount = 0;
    public float obstacleSpawnRate = 1.5f;

    public bool spawnManaItem = false;

    public float baseScrollSpeed = 5f;

    // ====== 새로 추가: 타임라인 ======
    [Header("▼ Timeline (있으면 이걸 우선 사용)")]
    public bool useTimeline = false;

    public PhaseEvent[] timeline;  // 시간 순으로 정렬 추천(정렬 안 해도 동작)

    [System.Serializable]
    public class PhaseEvent
    {
        [Tooltip("이 이벤트가 시작될 시간(초) — 페이즈 시작 기준")]
        public float time = 0f;

        public EventKind kind = EventKind.Enemy;

        [Tooltip("한 번에 몇 개 스폰할지(버스트)")]
        public int count = 1;

        [Tooltip("스폰 포인트 선택(적: 무시, 미사일: lane index, 장애물: 포인트 인덱스)")]
        public int index = 0;

        [Tooltip("미사일: 버스트 간격(초), 경고 시간(초) 오버라이드")]
        public float interval = 0.25f;
        public float warning = -1f; // <0이면 Spawner 기본값 사용

        [Tooltip("적: 특정 타입을 강제(1~7). 0이면 랜덤")]
        [Range(0,7)] public int enemyType = 0;
    }

    public enum EventKind
    {
        Enemy,
        UpBig,
        DownBig,
        Short,
        Missile,
        Mana
    }
}
