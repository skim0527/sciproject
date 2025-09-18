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
    public AnimationClip baseTransform;

    // 타입별 실제 클립 (index = 0..4 → Player1~5)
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
    public AnimationClip[] rageFlyAttackClips; 
    public AnimationClip[] rageLandClips;
    public AnimationClip[] rageTransformClips;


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

    void Update(){    }

    private void ApplyOverrides(bool force = false)
    {
        if (aoc == null || GameData.Instance == null) return;

        int i = Mathf.Clamp(GameData.Instance.selectedPlayerType, 1, 5) - 1;
        if (!force && cachedType == i) return;

        var map = new List<KeyValuePair<AnimationClip, AnimationClip>>();

        if (isRageMode)
        {
            map.Add(new(baseWalk, SafeGet(rageWalkClips, i) ?? baseWalk));
            map.Add(new(baseJump, SafeGet(rageJumpClips, i) ?? baseJump));
            map.Add(new(baseAttack, SafeGet(rageAttackClips, i) ?? baseAttack));
            map.Add(new(baseFlyAttack, SafeGet(rageFlyAttackClips, i) ?? baseFlyAttack)); // Rage일 때 RageFlyAttack
            map.Add(new(baseLand, SafeGet(rageLandClips, i) ?? baseLand));
            map.Add(new(baseTransform, SafeGet(rageTransformClips, i) ?? baseTransform));
        }
        else
        {
            map.Add(new(baseWalk, SafeGet(walkClips, i) ?? baseWalk));
            map.Add(new(baseJump, SafeGet(jumpClips, i) ?? baseJump));
            map.Add(new(baseAttack, SafeGet(attackClips, i) ?? baseAttack));
            map.Add(new(baseFlyAttack, SafeGet(flyAttackClips, i) ?? baseFlyAttack));
            map.Add(new(baseLand, SafeGet(landClips, i) ?? baseLand));
            map.Add(new(baseDie, SafeGet(dieClips, i) ?? baseDie));
            map.Add(new(baseTransform, SafeGet(transformClips, i) ?? baseTransform)); 
            // 🔹 수정: RageTransformClips 대신 원래 transformClips 사용
        }

        aoc.ApplyOverrides(map);
        cachedType = i;
    }



    private AnimationClip SafeGet(AnimationClip[] arr, int idx)
    {
        if (arr != null && idx >= 0 && idx < arr.Length && arr[idx] != null)
            return arr[idx];
        return null; // null이면 placeholder 유지
    }

    public void SetRageMode(bool active)
    {
        if (isRageMode == active) return; // 상태 안 바뀌면 무시
        isRageMode = active;
        ApplyOverrides(force: true);
    }
}