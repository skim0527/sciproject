using UnityEngine;

[CreateAssetMenu(fileName = "StageData", menuName = "Game/StageData AllPhases")]
public class StageData : ScriptableObject
{
    [Tooltip("게임 전체에서 사용할 페이즈들")]
    public PhaseData[] phases = new PhaseData[11]; 
    // 0~8 일반 페이즈, 9: Phase10, 10: Phase11
}