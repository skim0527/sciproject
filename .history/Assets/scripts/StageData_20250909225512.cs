using UnityEngine;

[CreateAssetMenu(fileName = "StageData_All", menuName = "Game/StageData (All Stages)")]
public class StageData : ScriptableObject
{
    [System.Serializable]
    public class Stage {
        public int stageNumber = 1;
        public float phaseDuration = 15f;      // 페이즈 길이(기본 15초)
        public PhaseData[] phases = new PhaseData[20];
    }

    public Stage[] stages = new Stage[7];      // Stage1~7
}
