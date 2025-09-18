using UnityEngine;

[CreateAssetMenu(fileName = "StageData", menuName = "Game/StageData AllStages")]
public class StageData : ScriptableObject
{
    [System.Serializable]
    public class Stage
    {
        public int stageNumber;
        [Tooltip("이 Stage의 11개 Phase (0~8 랜덤, 9=Phase10, 10=Phase11)")]
        public PhaseData[] phases = new PhaseData[11];
    }

    [Tooltip("Stage1~7 전체")]
    public Stage[] stages = new Stage[7];
}
