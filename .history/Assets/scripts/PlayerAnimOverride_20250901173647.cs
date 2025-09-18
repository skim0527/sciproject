using UnityEngine;
using System.Collections.Generic;

public class PlayerAnimOverride : MonoBehaviour
{
    [Header("Refs")]
    public Animator anim;
    public RuntimeAnimatorController baseController;

    [Header("Base Placeholder Clips (match controller states)")]
    public AnimationClip baseWalk;
    public AnimationClip baseJump;
    public AnimationClip baseAttack;
    public AnimationClip baseFlyAttack;
    public AnimationClip baseLand;
    public AnimationClip baseDie;
    public AnimationClip baseTransform;

    [Header("Overrides per Type (index = 0..4)")]
    public AnimationClip[] walkClips;
    public AnimationClip[] jumpClips;
    public AnimationClip[] attackClips;
    public AnimationClip[] flyAttackClips;
    public AnimationClip[] landClips;
    public AnimationClip[] dieClips;
    public AnimationClip[] transformClips;

    [Header("Rage Clips (index = 0..4 → RageP1~RageP5)")]
    public AnimationClip[] rageWalkClips;
    public AnimationClip[] rageJumpClips;
    public AnimationClip[] rageAttackClips;
    public AnimationClip[] rageLandClips;
    public AnimationClip[] rageTransformClips;

    private AnimatorOverrideController aoc;
    private int cachedType = -1;
    private bool isRageMode = false;
    private bool cachedRage = false;   // 👈 rage 상태도 캐싱

    void Awake()
    {
        if (!anim) anim = GetComponent<Animator>();
        aoc = new AnimatorOverrideController(baseController);
        anim.runtimeAnimatorController = aoc;
    }

    void Start()
    {
        ApplyOverrides(force: true);
    }

    void Update()
    {
        ApplyOverrides();
    }

    private void ApplyOverrides(bool force = false)
    {
        if (aoc == null || GameData.Instance == null) return;

        int i = Mathf.Clamp(GameData.Instance.selectedPlayerType, 1, 5) - 1;

        // rage 상태까지 포함해서 변경 감지
        if (!force && cachedType == i && cachedRage == isRageMode) return;

        // ▼ 키별 대입으로 안전하게 설정 (누락/오타 방지)
        aoc[baseWalk]      = (isRageMode ? SafeGet(rageWalkClips,      i) : SafeGet(walkClips,      i)) ?? baseWalk;
        aoc[baseJump]      = (isRageMode ? SafeGet(rageJumpClips,      i) : SafeGet(jumpClips,      i)) ?? baseJump;
        aoc[baseAttack]    = (isRageMode ? SafeGet(rageAttackClips,    i) : SafeGet(attackClips,    i)) ?? baseAttack;
        aoc[baseFlyAttack] =                            SafeGet(flyAttackClips, i)                     ?? baseFlyAttack; // rage 별도 없으면 기본 유지
        aoc[baseLand]      = (isRageMode ? SafeGet(rageLandClips,      i) : SafeGet(landClips,      i)) ?? baseLand;
        aoc[baseTransform] = (isRageMode ? SafeGet(rageTransformClips, i) : SafeGet(transformClips, i)) ?? baseTransform;

        // Rage에서도 Die는 일반 것으로 고정 (요구사항)
        aoc[baseDie]       = SafeGet(dieClips, i) ?? baseDie;

        cachedType = i;
        cachedRage = isRageMode;
    }

    private AnimationClip SafeGet(AnimationClip[] arr, int idx)
    {
        if (arr != null && idx >= 0 && idx < arr.Length && arr[idx] != null) return arr[idx];
        return null;
    }

    public void SetRageMode(bool active)
    {
        isRageMode = active;
        ApplyOverrides(force: true); // rage 진입/해제 즉시 반영
    }
}
