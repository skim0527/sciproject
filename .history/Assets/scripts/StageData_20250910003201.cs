using UnityEngine;

[CreateAssetMenu(fileName = "StageData", menuName = "Game/StageData AllStages")]
public class StageData : ScriptableObject
{
    [System.Serializable]
    public class Stage
    {
        // public int stageNumber = 1;  // ❌ 필요없음, 지워도 OK

        [Tooltip("이 스테이지의 페이즈 길이(초)")]
        public float phaseDuration = 15f;

        [Tooltip("0~8: 일반 9개, 9: Phase10, 10: Phase11")]
        public PhaseData[] phases = new PhaseData[11];
    }

    [Tooltip("Stage1~7… (데이터 묶음). 개수는 자유.")]
    public Stage[] stages = new Stage[7];
}
