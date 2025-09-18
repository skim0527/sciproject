using UnityEngine;

[CreateAssetMenu(fileName = "StageData", menuName = "Game/StageData AllStages")]
public class StageData : ScriptableObject
{
    [System.Serializable]
    public class Stage
    {
        public int stageNumber;
        [Tooltip("이 Stage의 20개 Phase")]
        public PhaseData[] phases = new PhaseData[20];
    }

    [Tooltip("Stage1~7 전체")]
    public Stage[] stages = new Stage[7]; 
}
