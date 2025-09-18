using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Player : MonoBehaviour
{
    // 0=Player1, 1=Player2, 2=Player3, 3=Player4, 4=Player5
    private const int T0 = 0, T1 = 1, T2 = 2, T3 = 3, T4 = 4, T5 = 5;


    [Header("Jump Settings")]
    public float jumpSpeed = 8f;

    private bool jumpPressed = false;

    [Header("Player Info")]

    private int level;
    private PlayerStats stats;
    public int minX;
    public int maxX;


    [Header("Hitboxes")]
    public GameObject hitboxPrefabP1;
    public GameObject hitboxPrefabP3;
    public GameObject hitboxPrefabP5;

    [Header("Type5 (Stomp)")]
    public float stompSpeed = -18f;
    public float landDuration = 0f;
    // Jump 타임 기록
    private float lastJumpTime = -999f;

    [Header("Type3 (Dash)")]
    public float dashSpeed = 12f;
    public float dashDuration = 0.5f;
    public float p3AttackCooldown = 1.0f;

    [Header("Effects")]
    public GameObject smokeEffectPrefab;
    public GameObject smokeEffectPrefabP5; // P5 전용

    [Header("Stats")]
    public int lives = 3;
    public int mana = 0;

    [Header("References")]
    public Rigidbody2D rb;
    public Animator anim;

    private bool isRageMode = false;
    private float rageEndTime = 0f;
    [Header("Rage Prefabs")]
    public GameObject p2RageLaserPrefab;   // Player2 분노 레이저
    public GameObject rage24SmokePrefab;
    public GameObject p4RageLightningPrefab; // Player4 분노 번개
    public GameObject rage1SmokePrefab;
    public GameObject rage3SmokePrefab;

    private int originalAttack;
    private int originalHealth;
    private int originalManaMax;

    [Header("Rage Settings")]
    public float rageDuration;
    public float rageExtraHitboxX;
    public GameObject rageSmokePrefab;
    public GameObject rageAttackSmokePrefab;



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
    private int hp;     // 현재 체력
    private int maxHp;  // 최대 체력
    private int manaMax;
    private float attackBufferTime = 0.2f;
    private float lastAttackInputTime = -999f;
    private bool rageWarningBlinkPlayed = false;
    private bool isLanding = false;
    private float lastGroundedTime = -999f;
    private int facing = 1; // 마지막 가로 입력 방향: 1=오른쪽, -1=왼쪽
    private bool isTransforming = false;


    // 상태
    private bool isGrounded = true;
    private bool isAttacking = false;
    private bool isDead = false;
    private bool hasLanded = false;
    private bool isInvincible = false;

    private string currentAnim = "";
    private float cachedGravity = 1f;
    private SpriteRenderer sr;
    public HealthBarUI bar;

    // P3 쿨다운
    private float p3NextAttackTime = 0f;

    void Awake()
    {
        if (!rb) rb = GetComponent<Rigidbody2D>();
        if (!anim) anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>(); // 본체만 가져옴
        cachedGravity = rb.gravityScale;
    }

    void Update()
    {
        if (isRageMode)
        {
            // ✅ 분노 끝나기 2초 전에만 1번 실행
            if (!rageWarningBlinkPlayed && rageEndTime - Time.time <= 1.2f)
            {
                StartCoroutine(BlinkRageWarningEffect());
                rageWarningBlinkPlayed = true;
            }

            // ✅ 분노 끝났을 때
            if (Time.time >= rageEndTime)
            {
                isRageMode = false;
                rageWarningBlinkPlayed = false; // 다음 분노를 위해 초기화

                // 능력치 원복 (HP는 유지)
                stats.attack = originalAttack;
                lives = 3;
                manaMax = originalManaMax;
                mana = Mathf.Min(mana, manaMax);

                if (bar != null)
                {
                    bar.SetHealth(hp); ;
                    bar.SetMana(mana, manaMax);
                }

                var animOverride = GetComponent<PlayerAnimOverride>();
                if (animOverride != null) animOverride.SetRageMode(false);

                Debug.Log("❌ Rage Mode OFF");
            }
        }

        if (isDead) return;

        HandleMovement();
        HandleAttackInput();
        HandleJump();
        HandleLandSequencing();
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
        if (isTransforming) return;
        if (GameData.Instance.selectedPlayerType == T3 && isAttacking) return; // 대시 중 입력 차단

        bool verticalHeld = Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow);

        float dir = 0f;
        if (Input.GetKey(KeyCode.LeftArrow)) dir = -1f;
        if (Input.GetKey(KeyCode.RightArrow)) dir = 1f;

        // 🔒 공격키 우선권: 이 프레임에 Space 눌리거나 이미 공격 중이면 이동 정지
        if (Input.GetKeyDown(KeyCode.Space) || isAttacking) dir = 0f;

        // 공격 중이 아닐 때만 바라보는 방향 업데이트
        if (dir != 0f && !isAttacking)
            facing = (dir > 0f) ? 1 : -1;

        float newX = Mathf.Clamp(transform.position.x + dir * Time.deltaTime, minX, maxX);
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);

        if (isGrounded && !isAttacking && !isLanding)
        {
            if (Time.time - lastGroundedTime < 0.05f) return;
            if (Input.GetKeyDown(KeyCode.Space)) return;
            if (verticalHeld) return;                // ⛔️ 수직 입력 중엔 Walk 금지
            if (currentAnim == "Land") return;

            ChangeAnimation("Walk");
        }
    }


    // ---------- 점프 ----------
    private void HandleJump()
    {
        if (isTransforming) return;
        if (isAttacking) return; // 공격 중 수직 이동 금지

        float moveY = 0f;
        if (Input.GetKey(KeyCode.UpArrow)) moveY = 1f;
        if (Input.GetKey(KeyCode.DownArrow)) moveY = -1f;

        float speedY = 5f;
        transform.position += new Vector3(0f, moveY * speedY * Time.deltaTime, 0f);

        int pt = GameData.Instance.selectedPlayerType;
        if (moveY != 0)
        {
            if (pt == T1 || pt == T5)
                ChangeAnimation("Jump");        // ⬆️⬇️ 모두 Jump 모션
            else if (moveY > 0)
                ChangeAnimation("Jump");
            else
                ChangeAnimation("Down");
        }
    }



    // ---------- 공격 입력 ----------
    private void HandleAttackInput()
    {
        if (isTransforming) return;
        int pt = GameData.Instance.selectedPlayerType;

        // 플2/플4: 위/아래 이동 중에는 공격 입력 무시
        if ((pt == T2 || pt == T4) &&
            (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow)))
            return;

        // 공격 키 입력 버퍼
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (pt == T1 || pt == T5)
            {
                if (!isGrounded) lastAttackInputTime = Time.time; // 공중에서만
            }
            else
            {
                lastAttackInputTime = Time.time;
            }
        }

        if (Time.time - lastAttackInputTime > attackBufferTime) return;
        if (isAttacking) return;

        switch (pt)
        {
            case T1:
                if (!isGrounded)
                {
                    lastAttackInputTime = -999f;
                    StartCoroutine(P1_AirStomp());
                }
                break;

            case T2:
                lastAttackInputTime = -999f;
                StartCoroutine(isRageMode ? P2_RageAttack() : P24_AnimOnly_AndFire());
                break;

            case T3:
                if (Time.time >= p3NextAttackTime)
                {
                    lastAttackInputTime = -999f;
                    StartCoroutine(P3_Dash());
                }
                break;

            case T4:
                lastAttackInputTime = -999f;
                StartCoroutine(isRageMode ? P4_RageAttack() : P24_AnimOnly_AndFire());
                break;

            case T5:
                if (!isGrounded)
                {
                    lastAttackInputTime = -999f;
                    StartCoroutine(P5_AirStomp());
                }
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
        if (GameData.Instance.selectedPlayerType == T2) TryFireP2Burst();
        else if (GameData.Instance.selectedPlayerType == T4) TryFireP4Rays();

        if (!air)
        {
            // ✅ 지상일 때만 잠깐 멈춤
            FreezePhysics(true);
            yield return new WaitForSeconds(0.25f);
            FreezePhysics(false);
        }
        else
        {
            // ✅ 공중일 때는 속도 그대로 유지
            yield return new WaitForSeconds(0.25f);
        }

        isAttacking = false;
    }

    // ---------- Player3 전용: +X 대시, 지상/공중 동일 + 쿨다운 ----------
    private IEnumerator P3_Dash()
    {
        isAttacking = true;
        ChangeAnimation("Attack");

        if (isRageMode)
        {
            // ✅ Rage 전용 콜라이더
            var hb = Instantiate(hitboxPrefabP3, transform.position, Quaternion.identity);
            hb.transform.parent = transform;
            AdjustHitboxIfRage(hb);

            var hbComp = hb.GetComponent<Hitbox>();
            if (hbComp) hbComp.damage = stats.attack;

            StartCoroutine(ActivateAndDestroyCollider(hb, 0f, 0.2f));
        }
        else
        {
            // ✅ 일반 콜라이더
            var hb = Instantiate(hitboxPrefabP3, transform.position, Quaternion.identity);
            hb.transform.parent = transform;

            var hbComp = hb.GetComponent<Hitbox>();
            if (hbComp) hbComp.damage = stats.attack;
        }

        float g = rb.gravityScale;
        rb.gravityScale = 0f;

        float t = 0f;
        while (t < dashDuration)
        {
            rb.linearVelocity = new Vector2(dashSpeed, 0f);
            t += Time.deltaTime;
            yield return null;
        }

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = g;
        isAttacking = false;

        if (isGrounded) ChangeAnimation("Walk");
        else ChangeAnimation("Jump");

        if (isRageMode && rage3SmokePrefab != null)
        {
            Vector3 pos = new Vector3(transform.position.x,
                                    GetComponent<SpriteRenderer>().bounds.min.y + 0.1f,
                                    0f);
            Instantiate(rage3SmokePrefab, pos, Quaternion.identity);
        }

        p3NextAttackTime = Time.time + p3AttackCooldown;
    }



    // ---------- 착지 처리: P1 & P5(지연 Land) ----------
    private void HandleLandSequencing()
    {
        // Player1: 공중 스톰프 후 착지 → Land + Hitbox + Smoke
        if (GameData.Instance.selectedPlayerType == T1 && isAttacking && isGrounded && !hasLanded)
        {
            hasLanded = true;
            StartCoroutine(P1_Land());   // 코루틴으로 착지 처리
        }

        // Player5: 공중 스톰프 후 착지 → Attack 0.5초 유지 → Land
        if (GameData.Instance.selectedPlayerType == T5 && isAttacking && isGrounded && !hasLanded && currentAnim == "Attack")
        {
            hasLanded = true;
            StartCoroutine(P5_Land());
        }
    }
    private void SpawnSmokeEffect()
    {
        GameObject prefab = null;
        if (GameData.Instance.selectedPlayerType == T5) // ✅ 무조건 P5 전용만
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

    private IEnumerator P5_Land()
    {

        ChangeAnimation("Land");

        var hb = Instantiate(hitboxPrefabP5, transform.position, Quaternion.identity);
        hb.transform.parent = transform;

        AdjustHitboxIfRage(hb);

        var hbComp = hb.GetComponent<Hitbox>();
        if (hbComp) hbComp.damage = stats.attack;

        // ✅ Rage 상태일 때 연기 크기 1.5배
        if (isRageMode && isGrounded && rageAttackSmokePrefab != null)
        {
            Vector3 pos = new Vector3(transform.position.x, transform.position.y - 0.5f, 0f);
            var smoke = Instantiate(rageAttackSmokePrefab, pos, Quaternion.identity);
            smoke.transform.localScale *= 1.5f;  // 🔥 크기 1.5배
        }
        else
        {
            SpawnSmokeEffect(); // 일반 연기
        }
        yield return new WaitForSeconds(landDuration);

        // ✅ 착지 연출(스모크, 히트박스) 다 끝나고 공격 해제
        isAttacking = false;
        hasLanded = false;
        isGrounded = true;
    }


    // ---------- Player1 전용: 착지 처리 ----------
    private IEnumerator P1_Land()
    {
        ChangeAnimation("Land");

        if (isRageMode)
        {
            // ✅ Rage 전용 콜라이더
            var hb = Instantiate(hitboxPrefabP1, transform.position, Quaternion.identity);
            hb.transform.parent = transform;
            AdjustHitboxIfRage(hb);

            var hbComp = hb.GetComponent<Hitbox>();
            if (hbComp) hbComp.damage = stats.attack;

            // ✅ 0.2초 후 활성화 → 0.2초 유지
            StartCoroutine(ActivateAndDestroyCollider(hb, 0f, 0.2f));

            if (rage1SmokePrefab != null)
            {
                Vector3 sPos = new Vector3(transform.position.x, transform.position.y - 0.5f, 0f);
                Instantiate(rage1SmokePrefab, sPos, Quaternion.identity);
            }
        }
        else
        {
            // ✅ 일반 콜라이더
            var hb0 = Instantiate(hitboxPrefabP1, transform.position, Quaternion.identity);
            hb0.transform.parent = transform;

            var hbComp0 = hb0.GetComponent<Hitbox>();
            if (hbComp0) hbComp0.damage = stats.attack;
        }
        yield return new WaitForSeconds(landDuration);

        // ✅ 착지 연출(스모크, 히트박스) 다 끝나고 공격 해제
        isAttacking = false;
        hasLanded = false;
        isGrounded = true;
    }


    // ---------- 바닥 충돌 ----------
    private void OnCollisionEnter2D(Collision2D c)
    {
        if (c.gameObject.CompareTag("floor") || c.gameObject.CompareTag("Obstacle"))
        {
            isGrounded = true;
            lastGroundedTime = Time.time;
        }
    }


    private void OnCollisionExit2D(Collision2D c)
    {
        if (c.gameObject.CompareTag("floor") || c.gameObject.CompareTag("Obstacle"))
            isGrounded = false;
    }
    // ---------- 트리거 ---------- 
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Enemy 충돌
        if (other.CompareTag("Enemy"))
        {
            if (!isAttacking && !isRageMode && !isInvincible)
            {
                TakeDamage(1);
            }
        }

        // Obstacle 충돌 ✅ (Rigidbody 필요 없음, Collider2D + isTrigger 만 있으면 됨)
        if (other.CompareTag("Obstacle"))
        {
            if (!isInvincible && !isRageMode)
            {
                TakeDamage(1);
            }
        }

        // Mana 아이템
        if (other.CompareTag("Mana"))
        {
            GameData.Instance?.OnManaPicked();
            Destroy(other.gameObject);
        }
    }


    private void Hit()
    {
        lives -= 1;
        if (lives <= 0) Die();
    }
    private void Die()
    {
        if (isDead) return;
        isDead = true;
        isTransforming = true; // 입력 막기

        rb.gravityScale = cachedGravity; // 땅으로 떨어지게
        ChangeAnimation("Die");

        StartCoroutine(EndDieAfterClip());
    }
    private IEnumerator EndDieAfterClip()
    {
        float clipLength = 1.0f;

        if (anim != null && anim.runtimeAnimatorController != null)
        {
            AnimatorClipInfo[] clips = anim.GetCurrentAnimatorClipInfo(0);
            if (clips.Length > 0)
            {
                clipLength = clips[0].clip.length;
            }
        }

        yield return new WaitForSeconds(clipLength);

        isTransforming = false; // 입력 해제

        if (isGrounded) ChangeAnimation("Idle"); // 죽음 후 Idle 유지
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
    }
    private void Mana()
    {
        mana = Mathf.Min(20, mana + 1);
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
            proj.damage = stats.attack;

            proj.Fire(origin, dir, null);
            if (interval > 0f) yield return new WaitForSeconds(interval);
            else yield return null;
        }
    }

    // Player4: 번개 + FakeBall 동시 발사
    private void TryFireP4Rays()
    {
        if (!lightningPrefab || !fakeBallPrefab) return;
        if (Time.time < p4NextTime) return;

        p4NextTime = Time.time + p4Cooldown;

        Vector2 origin = p4Emitter ? (Vector2)p4Emitter.position
                                : (Vector2)transform.position + new Vector2(0.1f, 0.2f);

        // ⚡ 번개 생성 (30°)
        float lightningAngle = 30f;
        var lightning = Instantiate(lightningPrefab, origin, Quaternion.Euler(0, 0, -lightningAngle));
        lightning.damage = stats.attack; // ✅ 현재 공격력 반영됨

        // 🔵 FakeBall 생성 (30°)
        float ballAngle = 30f;
        Vector2 ballDir = DirDegDown(ballAngle);

        var proj = Instantiate(fakeBallPrefab);
        proj.sr.enabled = false;
        proj.Fire(origin, ballDir, 50f);
    }




    // 오른쪽 아래 30°, 60°, 90°
    private static Vector2 DirDegDown(float a)
    {
        float rad = a * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(rad), -Mathf.Sin(rad)).normalized;
    }

    void Start()
    {
        int playerType = Mathf.Clamp(GameData.Instance.selectedPlayerType, 1, 5);

        // ✅ P5라면 Collider 크기 조정
        if (playerType == T5)
        {
            var col = GetComponent<BoxCollider2D>();
            if (col != null)
            {
                Vector2 originalSize = col.size;
                float newX = originalSize.x * 1.5f;
                float newY = originalSize.y * 1.5f;

                col.size = new Vector2(newX, newY);
                float yOffset = (newY - originalSize.y) * 0.5f;
                col.offset = new Vector2(col.offset.x, col.offset.y + yOffset);
            }
        }

        int playerLevel = GameData.Instance.playerLevels[playerType];
        if (playerLevel <= 0) playerLevel = 1;

        stats = StatsManager.GetPlayerStats(playerType, playerLevel);

        // ✅ 체력은 무조건 3으로 시작
        lives = 3;

        // ✅ 마나 세팅
        manaMax = StatsManager.GetManaMax(GameData.Instance.manaMaxUpgrade);
        mana = Mathf.Min(GameData.Instance.mana, manaMax);


        if (bar != null)
        {
            bar.SetHealth(lives); // 하트 3개 다 켜짐
            bar.SetMana(mana, manaMax);
            bar.UpdatePlayerLevelText(playerType, GameData.Instance.playerLevels);
        }
    }


    public void TakeDamage(int dmg)
    {
        if (isInvincible) return;
        lives = Mathf.Max(0, lives - dmg);

        if (bar != null) bar.SetHealth(lives);

        if (lives <= 0)
            Die();
        else
            StartCoroutine(BlinkDamageEffect());
    }

    private void AdjustHitboxIfRage(GameObject hb)
    {
        if (!isRageMode || hb == null) return;

        var bc = hb.GetComponent<BoxCollider2D>();
        if (bc != null)
        {
            float extraX = rageExtraHitboxX;
            float extraY = 2f; // rage 상태에서 Y 위아래로 2씩 확장

            bc.size = new Vector2(bc.size.x + extraX, bc.size.y + extraY);
            bc.offset = new Vector2(bc.offset.x + extraX * 0.5f, bc.offset.y);
        }
    }


    // Player2 Rage 전용
    private IEnumerator P2_RageAttack()
    {
        isAttacking = true;
        ChangeAnimation(isGrounded ? "Attack" : "Flyattack");

        if (p2RageLaserPrefab != null)
        {
            var laser = Instantiate(p2RageLaserPrefab, p2Muzzle.position, Quaternion.identity);
            // 레이저 직선 발사 → Enemy에 OnTriggerEnter2D로 즉시 처치
        }
        // ✅ Rage 연기 추가
        if (isRageMode && isGrounded && rage24SmokePrefab != null)
        {
            Vector3 pos = new Vector3(transform.position.x, transform.position.y - 0.5f, 0f);
            Instantiate(rage24SmokePrefab, pos, Quaternion.identity);
        }

        yield return new WaitForSeconds(0.3f);
        isAttacking = false;
    }


    // Player4 Rage 전용
    private IEnumerator P4_RageAttack()
    {
        isAttacking = true;
        ChangeAnimation(isGrounded ? "Attack" : "Flyattack");

        if (p4RageLightningPrefab != null)
        {
            var lightning = Instantiate(p4RageLightningPrefab, p4Emitter.position, Quaternion.identity);
            // 직선으로 쏘는 번개 (RigidBody2D or 스크립트에서 이동 처리)
        }

        if (isRageMode && isGrounded && rage24SmokePrefab != null)
        {
            Vector3 pos = new Vector3(transform.position.x, transform.position.y - 0.5f, 0f);
            Instantiate(rage24SmokePrefab, pos, Quaternion.identity);
        }

        yield return new WaitForSeconds(0.3f);
        isAttacking = false;
    }



    private IEnumerator BlinkDamageEffect()
    {
        isInvincible = true; // ✅ 무적 시작
        for (int i = 0; i < 4; i++) // 3번 반복
        {
            sr.enabled = false; // 안보이게
            yield return new WaitForSeconds(0.1f);
            sr.enabled = true;  // 보이게
            yield return new WaitForSeconds(0.1f);
        }
        isInvincible = false; // ✅ 무적 해제
    }
    // Rage 끝나기 전 경고용 깜빡임 (0.2초 간격, 총 5번)
    private IEnumerator BlinkRageWarningEffect()
    {
        int count = 6; // 5번 반복 → 0.2초 * 6 = 1.2초
        for (int i = 0; i < count; i++)
        {
            sr.enabled = false;
            yield return new WaitForSeconds(0.1f); // 꺼짐 0.2초
            sr.enabled = true;
            yield return new WaitForSeconds(0.1f); // 켜짐 0.2초
        }
    }

    public void GainMana(int amount = 1)
    {
        mana = Mathf.Min(mana + amount, manaMax);

        if (bar != null) bar.SetMana(mana, manaMax);

        if (GameData.Instance) GameData.Instance.mana = mana;
    }

    public void ApplyShopUpgradesAndRefresh()
    {
        int playerType = Mathf.Clamp(GameData.Instance.selectedPlayerType, 1, 5);
        int playerLevel = GameData.Instance.playerLevels[playerType];
        if (playerLevel <= 0) playerLevel = 1;

        stats = StatsManager.GetPlayerStats(playerType, playerLevel);

        maxHp = 3;
        hp = Mathf.Clamp(hp, 0, maxHp);

        manaMax = StatsManager.GetManaMax(GameData.Instance.manaMaxUpgrade);
        mana = Mathf.Min(mana, manaMax);


        Debug.Log("상점 업그레이드 적용 완료 → HUD 갱신");
    }

    public void ActivateRageMode(float duration = -1f)
    {
        if (isRageMode) return;

        if (duration <= 0f) duration = rageDuration;
        isRageMode = true;
        rageEndTime = Time.time + duration;
        isTransforming = true;

        // 중력 켜서 땅에 떨어지게
        rb.gravityScale = cachedGravity;

        // 원래 값 저장
        originalAttack = stats.attack;
        originalHealth = maxHp;
        originalManaMax = manaMax;

        stats.attack = 1000;
        maxHp = 1000; hp = maxHp;
        manaMax = 1000; mana = manaMax;

        if (bar != null)
        {
            bar.SetHealth(hp);
            bar.SetMana(mana, manaMax);
        }

        var animOverride = GetComponent<PlayerAnimOverride>();
        if (animOverride != null) animOverride.SetRageMode(true);

        ChangeAnimation("Transform");

        if (rageSmokePrefab != null)
            Instantiate(rageSmokePrefab, transform.position, Quaternion.identity);

        StartCoroutine(SpawnRageTransformCollider());

        // 🔑 clip 길이 기준으로 Transform 끝내기
        StartCoroutine(EndTransformAfterClip());

        Debug.Log("🔥 Rage Mode ON");
    }

    private IEnumerator EndTransformAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        // Transform 끝났으면 다시 입력 가능
        isTransforming = false;

        // 바닥에 있으면 Walk, 공중이면 Jump 모션
        if (isGrounded) ChangeAnimation("Walk");
        else ChangeAnimation("Jump");

        // 다시 떠다니게 → 중력 0
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
    }

    public bool IsRageModeActive()
    {
        return isRageMode;
    }


    private IEnumerator ActivateAndDestroyCollider(GameObject hb, float delay, float duration)
    {
        var col = hb.GetComponent<Collider2D>();
        if (col) col.enabled = false;         // 처음엔 꺼둠
        yield return new WaitForSeconds(delay);
        if (col) col.enabled = true;          // 0.2초 뒤 켬
        yield return new WaitForSeconds(duration);
        Destroy(hb);                           // 0.2초 유지 후 파괴
    }
    private IEnumerator SpawnRageTransformCollider()
    {
        // 임시 오브젝트
        GameObject rageColliderObj = new GameObject("RageTransformCollider");
        rageColliderObj.transform.position = transform.position;
        rageColliderObj.transform.parent = transform;

        var bc = rageColliderObj.AddComponent<BoxCollider2D>();
        bc.isTrigger = true;

        // x-5 ~ x+5 범위, y는 플레이어와 동일
        bc.size = new Vector2(10f, 2f); // 폭 10, 높이 2 (필요하면 조정)
        bc.offset = Vector2.zero;

        // 데미지 처리용 스크립트 붙이기
        var hb = rageColliderObj.AddComponent<Hitbox>();
        hb.damage = stats.attack; // 현재 공격력 반영

        yield return new WaitForSeconds(0.5f);

        Destroy(rageColliderObj);
    }
    
    private IEnumerator EndTransformAfterClip()
    {
        // 현재 실행 중인 애니메이션 클립 길이 가져오기
        float clipLength = 1.0f; // fallback 값

        if (anim != null && anim.runtimeAnimatorController != null)
        {
            AnimatorClipInfo[] clips = anim.GetCurrentAnimatorClipInfo(0);
            if (clips.Length > 0)
            {
                clipLength = clips[0].clip.length;
            }
        }

        yield return new WaitForSeconds(clipLength);

        // Transform 끝났으면 입력 가능하게
        isTransforming = false;

        if (isGrounded) ChangeAnimation("Walk");
        else ChangeAnimation("Jump");

        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
    }



}