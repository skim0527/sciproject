using UnityEngine;

[CreateAssetMenu(fileName = "StageData_All", menuName = "Game/StageData (All Stages)")]
public class StageData : ScriptableObject
{
    [System.Serializable]
    public class Stage {
        public int stageNumber = 1;
        public float phaseDuration = 15f;
        public PhaseData[] phases = new PhaseData[20];
    }

    public Stage[] stages = new Stage[7];
}