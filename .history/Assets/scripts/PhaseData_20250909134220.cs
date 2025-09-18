// PhaseData.cs
using UnityEngine;
using System;
using System.Collections.Generic;

public enum SpawnKind { Enemy, UpBig, DownBig, Short, Missile, Mana }

[Serializable]
public struct SpawnEvent
{
    [Tooltip("이 이벤트가 실행될 시각(초). 페이즈 시작 기준")]
    public float time;
    [Tooltip("스폰 종류")]
    public SpawnKind kind;
    [Tooltip("스폰 포인트 인덱스 (미사일=미사일SP 배열, UpBig=UpBigSP 배열, DownBig=DownBigSP 배열, Short=shortSP 1개면 0로 둠)")]
    public int spawnPointIndex;
    [Tooltip("몇 개 스폰할지")]
    public int amount;
    [Tooltip("Enemy일 때 적 프리팹 인덱스(EnemyPrefabs 배열 인덱스)")]
    public int enemyTypeIndex;
}

[CreateAssetMenu(fileName = "StageData", menuName = "Game/StageData AllStages")]
public class StageData : ScriptableObject
{
    [Serializable]
    public class Stage
    {
        public int stageNumber = 1;

        [Tooltip("각 페이즈 길이(초). 요구사항: 15초")]
        public float phaseDuration = 15f;

        [Tooltip("이 Stage의 20개 Phase")]
        public Phase[] phases = new Phase[20];
    }

    [Serializable]
    public class Phase
    {
        [Tooltip("이 페이즈의 스폰 타임라인")]
        public List<SpawnEvent> events = new List<SpawnEvent>();

        [Header("환경 속도 (선택)")]
        public float baseScrollSpeed = 5f;
    }

    [Tooltip("Stage1~7 전체")]
    public Stage[] stages = new Stage[7];
}
