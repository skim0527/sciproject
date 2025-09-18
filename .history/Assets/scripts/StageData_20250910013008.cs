using UnityEngine;

[CreateAssetMenu(fileName = "StageData", menuName = "Game/StageData (PhasesOnly)")]
public class StageData : ScriptableObject
{
    [Tooltip("Phase 1~11 (index 0..10)")]
    public PhaseData[] phases = new PhaseData[11];
}
