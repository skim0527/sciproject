using UnityEngine;
using System.Collections.Generic;

public class PlayerAnimOverride : MonoBehaviour
{
    [Header("Refs")]
    public Animator anim;
    public RuntimeAnimatorController baseController; // HeroBase를 Inspector에서 넣어줌

    // 컨트롤러의 상태와 1:1 매칭되는 placeholder
    [Header("Base Placeholder Clips (match controller states)")]
    public AnimationClip baseWalk;
    public AnimationClip baseJump;
    public AnimationClip baseAttack;
    public AnimationClip baseFlyAttack;
    public AnimationClip baseLand;
    public AnimationClip baseDie;

    // 타입별 실제 클립 (index = 0..4 → Player1~5)
    [Header("Overrides per Type (index = 0..4)")]
    public AnimationClip[] walkClips;
    public AnimationClip[] jumpClips;
    public AnimationClip[] attackClips;
    public AnimationClip[] flyAttackClips;
    public AnimationClip[] landClips;
    public AnimationClip[] dieClips;

    [Header("Rage Clips (index = 0..4 → RageP1~RageP5)")]
    public AnimationClip[] rageWalkClips;
    public AnimationClip[] rageJumpClips;
    public AnimationClip[] rageAttackClips;
    public AnimationClip[] rageLandClips;


    private AnimatorOverrideController aoc;
    private int cachedType = -1;
    private bool isRageMode = false;
    void Awake()
    {
        if (!anim) anim = GetComponent<Animator>();

        // AnimatorOverrideController 생성 (HeroBase 기반)
        aoc = new AnimatorOverrideController(baseController);
        anim.runtimeAnimatorController = aoc;
    }

    void Start()
    {
        // ✅ GameData.Instance가 Awake()까지 끝난 뒤 확실히 존재
        ApplyOverrides(force: true);
    }

    void Update()
    {
        ApplyOverrides();
    }

    private void ApplyOverrides(bool force = false)
    {
        if (aoc == null || GameData.Instance == null) return;

        // GameData.selectedPlayerType 은 1~5 → 배열 인덱스 0~4
        int i = Mathf.Clamp(GameData.Instance.selectedPlayerType, 1, 5) - 1;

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
