using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Player : MonoBehaviour
{
    // 0=Player1, 1=Player2, 2=Player3, 3=Player4, 4=Player5
    private const int T0 = 0, T1 = 1, T2 = 2, T3 = 3, T4 = 4, T5 = 5;
    [SerializeField] private GameObject worldHealthBarPrefab;

    [Header("Settings")]
    public float jumpSpeed = 8f;
    public float moveSpeed = 3f;

    [Header("Player Info")]
    public int type = 1;

    private PlayerStats stats;

    private HealthBarUI healthUI;
    private HUDUI hud;             // 우상단 HUD
    private int level, attack, maxHp, hp;
    private int mana;

    [Header("Hitboxes")]
    public GameObject hitboxPrefabP1;
    public GameObject hitboxPrefabP3;
    public GameObject hitboxPrefabP5;

    [Header("Type1/5 (Stomp)")]
    public float stompSpeed = -18f;
    public float landDuration = 0.25f;
    // Jump 타임 기록
    private float lastJumpTime = -999f;

    [Header("Type3 (Dash)")]
    public float dashSpeed = 12f;
    public float dashDuration = 0.5f;
    public float p3AttackCooldown = 1.0f;

    [Header("Type5 (Delayed Land after Attack)")]
    public float p5LandDelayAfterAttack = 0.5f; // 착지 후 Attack -> Land 사이 딜레이

    [Header("Effects")]
    public GameObject smokeEffectPrefab;
    public GameObject smokeEffectPrefabP5; // P5 전용

    [Header("Stats")]
    public int lives = 3;

    [Header("Movement Bounds")]
    public float minX = -5f;
    public float maxX = 5f;

    [Header("References")]
    public Rigidbody2D rb;
    public Animator anim;

    [Header("Character (0..5)")]
    [Range(0, 5)] public int characterType = 0;

    // ===== Ranged (Player2/Player4) =====
    [Header("Ranged (Player2/4)")]
    public Transform p2Muzzle;                 // Player2 발사 위치
    public ProjectileBall projectilePrefab;     // Player2 발사체 프리팹
    public float p2Cooldown = 0.25f;
    private float p2NextTime = 0f;

    public Transform p4Emitter;                // Player4 전기 시작점
    public ZigzagLightning lightningPrefab;    // Player4 전기 프리팹
    public FakeBall fakeBallPrefab;
    public float p4Cooldown = 0.35f;
    private float p4NextTime = 0f;


    // 상태
    private bool isGrounded = true;
    private bool isAttacking = false;
    private bool isDead = false;
    private bool hasLanded = false;

    private string currentAnim = "";
    private float cachedGravity = 1f;

    // P3 쿨다운
    private float p3NextAttackTime = 0f;

    void Awake()
    {
        if (!rb) rb = GetComponent<Rigidbody2D>();
        if (!anim) anim = GetComponent<Animator>();
        cachedGravity = rb.gravityScale;
    }

    void Update()
    {
        if (isDead) return;

        HandleMovement();
        HandleJump();
        HandleAttackInput();
        HandleLandSequencing(); // P1/P5(공중 스톰프, P5 지연 Land) 처리
    }

    // ---------- 공통 애니 트리거 ----------
    private void ChangeAnimation(string triggerName)
    {
        if (currentAnim == triggerName) return;
        if (HasParam(anim, triggerName))
        {
            anim.SetTrigger(triggerName);
            currentAnim = triggerName;
        }
    }
    private static bool HasParam(Animator a, string name,
        AnimatorControllerParameterType t = AnimatorControllerParameterType.Trigger)
    {
        foreach (var p in a.parameters) if (p.type == t && p.name == name) return true;
        return false;
    }

    // ---------- 이동 ----------
    private void HandleMovement()
    {
        if (characterType == T3 && isAttacking) return; // 대시 중 입력 차단

        float dir = 0f;
        if (Input.GetKey(KeyCode.LeftArrow)) dir = -1f;
        if (Input.GetKey(KeyCode.RightArrow)) dir = 1f;

        float newX = Mathf.Clamp(transform.position.x + dir * moveSpeed * Time.deltaTime, minX, maxX);
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);

        if (isGrounded && !isAttacking) ChangeAnimation("Walk");
    }

    // ---------- 점프 ----------
    private void HandleJump()
    {
        if (!Input.GetKeyDown(KeyCode.Space)) return;
        if (isAttacking) return;

        isGrounded = false;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed);
        ChangeAnimation("Jump");

        lastJumpTime = Time.time;
    }

    // ---------- 공격 입력 ----------
    private void HandleAttackInput()
    {
        if (!Input.GetKeyDown(KeyCode.DownArrow)) return;
        if (isAttacking) return;

        switch (characterType)
        {
            case T1: // Player1: 공중 스톰프
                if (!isGrounded && Time.time - lastJumpTime >= 0.5f) // 👈 점프 후 0.5초 지나야 Attack 가능
                    StartCoroutine(P1_AirStomp());
                break;

            case T2: // Player2: 모션만 + 발사(레벨별 횟수)
                StartCoroutine(P24_AnimOnly_AndFire());
                break;

            case T3: // Player3: 지상/공중 모두 대시 + 쿨다운
                if (Time.time < p3NextAttackTime) return;
                StartCoroutine(P3_Dash());
                break;

            case T4: // Player4: 모션만 + 전기(레벨별 개수)
                StartCoroutine(P24_AnimOnly_AndFire());
                break;

            case T5: // Player5: 공중 스톰프(하강) + 착지 후 Attack 유지 -> Land(지연)
                if (!isGrounded && Time.time - lastJumpTime >= 0.5f)
                {
                    StartCoroutine(P5_AirStomp());
                }
                // 지상에서는 아무 일도 안 함
                break;
        }
    }

    // ---------- 공용: 물리 프리즈 ----------
    private void FreezePhysics(bool freeze)
    {
        if (freeze)
        {
            cachedGravity = rb.gravityScale;
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            rb.gravityScale = cachedGravity;
        }
    }

    // ---------- Player1 전용: 공중 스톰프 ----------
    private IEnumerator P1_AirStomp()
    {
        if (isGrounded) yield break;
        isAttacking = true;

        rb.gravityScale = cachedGravity;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, stompSpeed);
        ChangeAnimation("Attack"); // Player1 Attack

        yield return null; // 착지 시 HandleLandSequencing에서 처리
    }

    // ---------- Player5 전용: 공중 스톰프(하강), 착지 후 Attack 유지 -> Land 지연 ----------
    private IEnumerator P5_AirStomp()
    {
        if (isGrounded) yield break;
        isAttacking = true;

        rb.gravityScale = cachedGravity;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, stompSpeed);
        ChangeAnimation("Attack"); // Player5 Attack

        yield return null; // 착지 시 HandleLandSequencing에서 P5_DelayedLand 호출
    }

    // ---------- Player2/4 공용: 모션만 + 발사 로직 ----------
    private IEnumerator P24_AnimOnly_AndFire()
    {
        isAttacking = true;

        bool air = !isGrounded;
        if (air) ChangeAnimation("Flyattack");
        else ChangeAnimation("Attack");

        // 발사/전기 생성 (레벨별)
        if (characterType == T2) TryFireP2Burst();
        else if (characterType == T4) TryFireP4Rays();

        // 이동은 없음(프리즈)
        FreezePhysics(true);
        yield return new WaitForSeconds(0.25f); // 애니 연출 시간
        FreezePhysics(false);

        isAttacking = false;
    }

    // ---------- Player3 전용: +X 대시, 지상/공중 동일 + 쿨다운 ----------
    private IEnumerator P3_Dash()
    {
        isAttacking = true;
        ChangeAnimation("Attack"); // Player3 Attack
        var hb = Instantiate(hitboxPrefabP3, transform.position, Quaternion.identity);
        hb.transform.parent = transform;
        float g = rb.gravityScale;
        rb.gravityScale = 0f; // Y 고정

        float t = 0f;
        while (t < dashDuration)
        {
            rb.linearVelocity = new Vector2(dashSpeed, 0f); // +X로만
            t += Time.deltaTime;
            yield return null;
        }

        rb.linearVelocity = Vector2.zero;

        // 대시 종료 후 애니 선택
        if (isGrounded) ChangeAnimation("Walk");
        else ChangeAnimation("Jump");

        rb.gravityScale = g;
        isAttacking = false;

        // 쿨다운
        p3NextAttackTime = Time.time + p3AttackCooldown;
    }

    // ---------- 착지 처리: P1 & P5(지연 Land) ----------
    private void HandleLandSequencing()
    {
        // Player1: 공중 스톰프 후 착지 → Land + Hitbox + Smoke
        if (characterType == T1 && isAttacking && isGrounded && !hasLanded)
        {
            hasLanded = true;
            StartCoroutine(P1_Land());   // 코루틴으로 착지 처리
        }

        // Player5: 공중 스톰프 후 착지 → Attack 0.5초 유지 → Land
        if (characterType == T5 && isAttacking && isGrounded && !hasLanded && currentAnim == "Attack")
        {
            hasLanded = true;
            StartCoroutine(P5_DelayedLand());
        }
    }
    private void SpawnSmokeEffect()
    {
        GameObject prefab = null;
        if (characterType == T5) // ✅ 무조건 P5 전용만
        {
            prefab = smokeEffectPrefabP5;
        }
        else // ✅ 나머지 캐릭터만 공용
        {
            prefab = smokeEffectPrefab;
        }
        if (!prefab) return;
        Vector3 pos = new Vector3(transform.position.x, transform.position.y - 0.5f, 0f);
        Instantiate(prefab, pos, Quaternion.identity);
    }




    private IEnumerator P5_DelayedLand()
    {
        yield return new WaitForSeconds(p5LandDelayAfterAttack);

        ChangeAnimation("Land");
        var hb = Instantiate(hitboxPrefabP5, transform.position, Quaternion.identity);
        hb.transform.parent = transform;

        SpawnSmokeEffect(); // ✅ 이제 P5 전용만 찍힘

        yield return new WaitForSeconds(landDuration);
        isAttacking = false;
        hasLanded = false;
    }


    // ---------- Player1 전용: 착지 처리 ----------
    private IEnumerator P1_Land()
    {
        ChangeAnimation("Land");
        var hb = Instantiate(hitboxPrefabP1, transform.position, Quaternion.identity);
        hb.transform.parent = transform;
        yield return new WaitForSeconds(0.5f);
        isAttacking = false;
        hasLanded = false;
    }


    private IEnumerator EndLandAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        isAttacking = false;
        hasLanded = false;
    }

    // ---------- 바닥 충돌 ----------
    private void OnCollisionEnter2D(Collision2D c)
    {
        if (c.gameObject.CompareTag("floor")) isGrounded = true;
    }
    private void OnCollisionExit2D(Collision2D c)
    {
        if (c.gameObject.CompareTag("floor")) isGrounded = false;
    }
    // ---------- 트리거 ---------- 
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Enemy와 충돌
        if (other.CompareTag("Enemy"))
        {
            if (!isAttacking)  // 공격 중이 아닐 때만 죽음 처리
            {
                Die();
            }
        }

        // Mineral과 충돌
        if (other.CompareTag("Mineral"))
        {
            Destroy(other.gameObject); // Mineral 오브젝트 파괴
        }
    }
    private void Die()
    {
        if (isDead) return;
        isDead = true;
        ChangeAnimation("Die");
    }
    public void GainMana(int amount = 1)
    {
        mana = Mathf.Min(20, mana + amount);
        if (hud) hud.UpdateMana(mana);
        if (GameData.Instance) GameData.Instance.mana = mana;
    }

    // ================== 여기부터 P2/P4 발사 구현 ==================

    // Player2: 레벨별 발사(1→2발, 2→4발, 3→6발) / 모두 30° 아래 방향
    private void TryFireP2Burst()
    {
        if (!projectilePrefab) return;
        if (Time.time < p2NextTime) return;

        int shots = 2;
        p2NextTime = Time.time + p2Cooldown;

        StartCoroutine(Co_FireP2(shots));
    }

    private IEnumerator Co_FireP2(int count)
    {
        // 방향: 오른쪽 아래로 30°
        Vector2 dir = DirDegDown(15f);

        Vector2 origin = p2Muzzle ? (Vector2)p2Muzzle.position
                                  : (Vector2)transform.position + new Vector2(0.2f, 0.2f);

        // 요구가 “발사할거야”라서 즉시 동시 발사로 구현.
        // 연사감을 주고 싶으면 아래 주석 풀고 interval 조절.
        float interval = 0f; // 0으로 두면 동시 발사
        for (int i = 0; i < count; i++)
        {
            var proj = Instantiate(projectilePrefab);
            proj.Fire(origin, dir, null);
            if (interval > 0f) yield return new WaitForSeconds(interval);
            else yield return null;
        }
    }

    // Player4: 번개 + FakeBall 동시 발사
    private void TryFireP4Rays()
    {
        if (!lightningPrefab || !fakeBallPrefab) return; // FakeBall 참조 확인
        if (Time.time < p4NextTime) return;

        p4NextTime = Time.time + p4Cooldown;

        Vector2 origin = p4Emitter ? (Vector2)p4Emitter.position
                                : (Vector2)transform.position + new Vector2(0.1f, 0.2f);

        // ⚡ 번개 생성 (30°)
        float lightningAngle = 30f;
        Instantiate(lightningPrefab, origin, Quaternion.Euler(0, 0, -lightningAngle));

        // 🔵 FakeBall 생성 (좀 더 벌린 각도 예: 45°)
        float ballAngle = 30f;
        Vector2 ballDir = DirDegDown(ballAngle);

        var proj = Instantiate(fakeBallPrefab);
        proj.sr.enabled = false;   // 화면에는 안 보이게
        proj.Fire(origin, ballDir, 50f); // 빠르게 날림
    }



    // 오른쪽 아래 30°, 60°, 90°
    private static Vector2 DirDegDown(float a)
    {
        float rad = a * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(rad), -Mathf.Sin(rad)).normalized;
    }

    void Start()
    {
        // --- 레벨/마나 가져오기 (마을 연동 대비) ---
        level = (GameData.Instance) ? Mathf.Max(1, GameData.Instance.playerLevels[type]) : 1;
        mana = (GameData.Instance) ? GameData.Instance.mana : 20;

        // --- 타입별 기본 스탯 + (level-1) 보정 ---
        // P1: atk1 hp2, P2: 2/1, P3: 3/3, P4: 4/2, P5: 4/5
        int baseAtk = 1, baseHp = 2;
        switch (type)
        {
            case 1: baseAtk = 1; baseHp = 2; break;
            case 2: baseAtk = 2; baseHp = 1; break;
            case 3: baseAtk = 3; baseHp = 3; break;
            case 4: baseAtk = 4; baseHp = 2; break;
            case 5: baseAtk = 4; baseHp = 5; break;
        }
        attack = baseAtk + (level - 1);
        maxHp = baseHp + (level - 1);
        hp = maxHp;

        // --- 월드 체력바 생성 ---
        if (worldHealthBarPrefab)
        {
            var go = Instantiate(worldHealthBarPrefab, transform);
            healthUI = go.GetComponent<HealthBarUI>();
            healthUI.target = transform;        // 따라다니게
            healthUI.SetHealth(hp, maxHp);      // 초기 반영
            // 플레이어는 레벨 텍스트 안 씀 (프리팹의 levelText는 비워둠)
        }

        // --- HUD 참조 및 초기 반영 ---
        hud = Object.FindFirstObjectByType<HUDUI>();
        if (hud)
        {
            hud.UpdatePlayerInfo(type, level, attack);
            hud.UpdateMana(mana);
        }
    }
    public void TakeDamage(int dmg)
    {
        hp = Mathf.Max(0, hp - dmg);
        if (healthUI) healthUI.SetHealth(hp, maxHp);
        // 죽음 처리 있으면 여기서
    }

    public bool TryUseMana(int cost)
    {
        if (mana < cost) return false;
        mana -= cost;
        if (hud) hud.UpdateMana(mana);
        if (GameData.Instance) GameData.Instance.mana = mana; // 저장(선택)
        return true;
    }

}
