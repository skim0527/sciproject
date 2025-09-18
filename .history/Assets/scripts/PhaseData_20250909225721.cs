using System;
using System.Collections.Generic;

[Serializable]
public enum SpawnKind { Enemy, Obstacle1, Obstacle2, Obstacle3, Obstacle4, Missile, Mana }

[Serializable]
public class TimedEvent {
    public float time = 0f;               // 0~15s
    public SpawnKind kind = SpawnKind.Enemy;
    public int count = 1;                 // 한 번에 몇 개 나올지
}

[Serializable]
public class PhaseData {
    public List<TimedEvent> timeline = new List<TimedEvent>();
}
