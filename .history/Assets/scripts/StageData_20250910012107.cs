using UnityEngine;

[CreateAssetMenu(fileName = "StageData", menuName = "Game/StageData AllStages")]
public class StageData : ScriptableObject
{
    [System.Serializable]
    public class Stage
    {
        [Tooltip("이 스테이지의 페이즈 길이(초)")]
        public float phaseDuration = 15f;

        [Tooltip("0~8: 일반 9개, 9: Phase10, 10: Phase11")]
        public PhaseData[] phases = new PhaseData[11];
    }

    [Tooltip("Stage들을 배열로 관리 (사이클 돌릴 때 씀)")]
    public Stage[] stages = new Stage[1]; // 최소 1개만 있어도 되고, 늘려도 됨
}
