using UnityEngine;
using System.Collections.Generic;

public class PlayerAnimOverride : MonoBehaviour
{
    [Header("Refs")]
    public Animator anim;
    public RuntimeAnimatorController baseController; // 비우면 anim.runtimeAnimatorController 사용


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
        // ❌ if (!baseController) baseController = anim.runtimeAnimatorController;
        // ✅ 무조건 Inspector에서 넣어준 HeroBase 사용
        aoc = new AnimatorOverrideController(baseController);
        anim.runtimeAnimatorController = aoc;

        ApplyOverrides(force:true);
    }

    void Update() => ApplyOverrides();

    private void ApplyOverrides(bool force = false)
    {
        if (aoc == null) return;

        int i = Mathf.Clamp(GameData.Instance.selectedPlayerType, 1, 5) - 1;

        if (!force && cachedType == i) return;

        var map = new List<KeyValuePair<AnimationClip, AnimationClip>>();

        void AddPair(AnimationClip placeholder, AnimationClip[] arr)
        {
            if (placeholder != null)  // ✅ placeholder도 null 체크
                map.Add(new KeyValuePair<AnimationClip, AnimationClip>(placeholder, SafeGet(arr, i)));
        }

        AddPair(baseWalk,      walkClips);
        AddPair(baseJump,      jumpClips);
        AddPair(baseAttack,    attackClips);
        AddPair(baseFlyAttack, flyAttackClips);
        AddPair(baseLand,      landClips);
        AddPair(baseDie,       dieClips);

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
