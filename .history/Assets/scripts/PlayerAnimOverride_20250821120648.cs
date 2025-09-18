using UnityEngine;
using System.Collections.Generic;

public class PlayerAnimOverride : MonoBehaviour
{
    [Header("Refs")]
    public Animator anim;
    public RuntimeAnimatorController baseController; // 비워두면 anim.runtimeAnimatorController 사용

    [Header("Character Info")]
    [Range(0,4)] public int characterType = 0; // 0~4

    // --- 베이스(placeholder) 클립들: 컨트롤러 상태와 1:1 매칭되는 "더미" 클립
    [Header("Base Placeholder Clips (match states in controller)")]
    public AnimationClip baseWalk;
    public AnimationClip baseJump;
    public AnimationClip baseAttack;
    public AnimationClip baseFlyAttack;   // ✅ 철자 통일
    public AnimationClip baseLand;
    public AnimationClip baseDie;

    // --- 타입별 실제 클립들(인덱스 = characterType 0..4)
    [Header("Overrides per Type (index = characterType 0..4)")]
    public AnimationClip[] walkClips;
    public AnimationClip[] jumpClips;
    public AnimationClip[] attackClips;
    public AnimationClip[] flyAttackClips; // ✅ 철자 통일
    public AnimationClip[] landClips;
    public AnimationClip[] dieClips;

    private AnimatorOverrideController aoc;
    private int cachedType = -1;

    void Awake()
    {
        if (anim == null) anim = GetComponent<Animator>();
        if (baseController == null) baseController = anim.runtimeAnimatorController;

        aoc = new AnimatorOverrideController(baseController);
        anim.runtimeAnimatorController = aoc;

        ApplyOverrides(force:true);
    }

    void Update()
    {
        ApplyOverrides();
    }

    public void SetType(int type)
    {
        characterType = Mathf.Clamp(type, 0, 4);
        ApplyOverrides(force:true);
    }

    private void ApplyOverrides(bool force = false)
    {
        if (!force && cachedType == characterType) return;
        int i = characterType;

        var map = new List<KeyValuePair<AnimationClip, AnimationClip>>(6)
        {
            new(baseWalk,      SafeGet(walkClips,     i)),
            new(baseJump,      SafeGet(jumpClips,     i)),
            new(baseAttack,    SafeGet(attackClips,   i)),
            new(baseFlyAttack, SafeGet(flyAttackClips,i)),
            new(baseLand,      SafeGet(landClips,     i)),
            new(baseDie,       SafeGet(dieClips,      i)),
        };

        aoc.ApplyOverrides(map);
        cachedType = characterType;
    }

    private AnimationClip SafeGet(AnimationClip[] arr, int idx)
    {
        if (arr != null && idx >= 0 && idx < arr.Length && arr[idx] != null)
            return arr[idx];
        return null; // null이면 placeholder 유지
    }
}
