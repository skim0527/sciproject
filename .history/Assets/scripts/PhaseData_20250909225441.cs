using System;
using System.Collections.Generic;

[Serializable]
public enum SpawnKind { Enemy, Obstacle, Missile, Mana }

// “타입 + 시간”만 갖는 이벤트
[Serializable]
public class TimedEvent {
    public float time = 0f;          // 0~15s
    public SpawnKind kind = SpawnKind.Enemy;
}

// 페이즈 = 이벤트 타임라인만 보관
[Serializable]
public class PhaseData {
    public List<TimedEvent> timeline = new List<TimedEvent>();
}
