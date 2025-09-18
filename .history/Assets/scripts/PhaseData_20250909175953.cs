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
        [Tooltip("이 이벤트가 실행될 시간(초) — 페이즈 시작 기준")]
        public float time = 0f;

        [Tooltip("스폰 종류: Enemy / UpBig / DownBig / Short / Missile / Mana")]
        public EventKind kind = EventKind.Enemy;

        [Tooltip("몇 개 스폰할지 (한 번에 소환 개수)")]
        public int count = 1;

        [Tooltip("스폰 위치 인덱스 (Enemy=무시, Missile=레인 번호, Obstacle=포인트 번호, Mana=아이템 포인트)")]
        public int index = 0;

        [Tooltip("여러 개를 연속 발사할 때 간격(초). Missile 같은 경우만 사용됨")]
        public float interval = 0.25f;

        [Tooltip("미사일 경고 시간(초). 음수면 Spawner 기본값 사용")]
        public float warning = -1f;

        [Tooltip("Enemy일 때 특정 적 타입 고정 (1~7). 0이면 랜덤")]
        [Range(0, 7)]
        public int enemyType = 0;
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
