using UnityEngine;

[CreateAssetMenu(fileName = "StageData_All", menuName = "Game/StageData AllStages")]
public class StageData : ScriptableObject
{
    [System.Serializable]
    public class Stage
    {
        [Tooltip("1~7")]
        public int stageNumber = 1;

        [Tooltip("이 스테이지에서 페이즈 1개 길이(초). 권장 15초")]
        public float phaseDuration = 15f;

        [Tooltip("이 Stage의 20개 Phase 데이터")]
        public PhaseData[] phases = new PhaseData[20];
    }

    [Tooltip("Stage1~7 전체")]
    public Stage[] stages = new Stage[7];
}
