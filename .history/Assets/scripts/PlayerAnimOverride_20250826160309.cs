using UnityEngine;
using System.Collections.Generic;

public class PlayerAnimOverride : MonoBehaviour
{
    [Header("Refs")]
    public Animator anim;
    public RuntimeAnimatorController baseController; // 비우면 anim.runtimeAnimatorController 사용

    [Header("Character Info")]
    [Range(0,5)] public int characterType = 0; // 0=Player1 ... 4=Player5

    // 컨트롤러의 상태와 1:1 매칭되는 placeholder
    [Header("Base Placeholder Clips (match controller states)")]
    public AnimationClip baseWalk;
    public AnimationClip baseJump;
    public AnimationClip baseAttack;
    public AnimationClip baseFlyAttack;
    public AnimationClip baseLand;
    public AnimationClip baseDie;

    // 타입별 실제 클립 (index = characterType 0..5)
    [Header("Overrides per Type (index = 0..5)")]
    public AnimationClip[] walkClips;
    public AnimationClip[] jumpClips;
    public AnimationClip[] attackClips;
    public AnimationClip[] flyAttackClips;
    public AnimationClip[] landClips;
    public AnimationClip[] dieClips;

    private AnimatorOverrideController aoc;
    private int cachedType = -1;

    void Awake()
    {
        if (!anim) anim = GetComponent<Animator>();
        if (!baseController) baseController = anim.runtimeAnimatorController;

        aoc = new AnimatorOverrideController(baseController);
        anim.runtimeAnimatorController = aoc;

        ApplyOverrides(force:true);
    }

    void Update() => ApplyOverrides();

    public void SetType(int type)
    {
        characterType = Mathf.Clamp(type, 0, 5);
        ApplyOverrides(force:true);
    }

    private void ApplyOverrides(bool force = false)
    {
        int gameDataType = Mathf.Clamp(GameData.Instance.selectedPlayerType, 1, 5);
        int i = gameDataType - 1; // ✅ 배열 인덱스용 보정 (0~4)

        if (!force && cachedType == i) return;

        var map = new List<KeyValuePair<AnimationClip, AnimationClip>>(6)
        {
            new(baseWalk,      SafeGet(walkClips,      i)),
            new(baseJump,      SafeGet(jumpClips,      i)),
            new(baseAttack,    SafeGet(attackClips,    i)),
            new(baseFlyAttack, SafeGet(flyAttackClips, i)),
            new(baseLand,      SafeGet(landClips,      i)),
            new(baseDie,       SafeGet(dieClips,       i)),
        };

        aoc.ApplyOverrides(map);
        cachedType = i;
    }


    private AnimationClip SafeGet(AnimationClip[] arr, int idx)
    {
        if (arr != null && idx >= 0 && idx < arr.Length && arr[idx] != null)
            return arr[idx];
        return null; // null이면 placeholder 유지
    }
}
