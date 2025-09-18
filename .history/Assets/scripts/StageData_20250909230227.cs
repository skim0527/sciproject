using UnityEngine;

[CreateAssetMenu(fileName = "StageData_All", menuName = "Game/StageData (All Stages)")]
public class StageData : ScriptableObject
{
    [System.Serializable]
    public class Stage
    {
        public int stageNumber = 1;

        [Tooltip("이 스테이지의 페이즈 길이(초). 기본 15초")]
        public float phaseDuration = 15f;

        [Tooltip("이 스테이지에 포함된 페이즈들(앞의 9개를 평범모드용으로 쓰세요)")]
        public PhaseData[] phases = new PhaseData[9];
    }

    [Tooltip("Stage1..N")]
    public Stage[] stages = new Stage[1];
}
