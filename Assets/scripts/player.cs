using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Player : MonoBehaviour
{
    // 0=Player1, 1=Player2, 2=Player3, 3=Player4, 4=Player5
    private const int T0 = 0, T1 = 1, T2 = 2, T3 = 3, T4 = 4, T5 = 5;

    [Header("Mana Collect Animation")]
    public Sprite[] manaCollectFrames; // 🔹 Inspector에서 프레임 배열 연결
    public float manaCollectDuration = 0.3f; // 총 애니메이션 시간


    [Header("Jump Settings")]
    public float jumpSpeed = 8f;

    [Header("Player Info")]

    private int level;
    private PlayerStats stats;

    [Header("Hitboxes")]
    public GameObject hitboxPrefabP1;
    public GameObject hitboxPrefabP3;
    public GameObject hitboxPrefabP5;

    [Header("Type5 (Stomp)")]
    public float stompSpeed = -18f;
    public float landDuration = 0f;
    // Jump 타임 기록
    private float lastJumpTime = -999f;

    [Header("Smoke Prefabs")]
    public GameObject smokeEffectPrefab;    // 기본
    public GameObject smokeEffectPrefabP3;  // Player3 전용
    public GameObject smokeEffectPrefabP4;  // Player4 전용
    public GameObject smokeEffectPrefabP5;  // Player5 전용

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

    private float lastStompTime = -999f;

    private string lastGroundTag = null;
    private Collider2D lastGroundCol = null;
    bool attackQueued = false;
    private float attackQueuedTime = 0f;   // 공격키 예약 시각 기록
    private float attackQueueWindow = 0.3f;

    



    // ===== Ranged (Player2/Player4) =====
    [Header("Ranged (Player2/4)")]
    public Transform p2Muzzle;                 // Player2 발사 위치
    public ProjectileBall projectilePrefab;     // Player2 발사체 프리팹
    public Transform p4Emitter;                // Player4 전기 시작점
    private int hp;     // 현재 체력
    private int maxHp;  // 최대 체력
    private int manaMax;
    private bool rageWarningBlinkPlayed = false;
    private bool isLanding = false;
    private float lastGroundedTime = -999f;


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

    [Header("Obstacle Bump")]
    public float bumpVelocityY = 4f;      // 위/아래로 확 튀기는 속도
    public float bumpDistance = 0.25f;     // 보장 이동 거리
    public float bumpDuration = 0.10f;    // 이 거리만큼 이동에 걸리는 시간
    private float lastBumpTime = -999f;

    
    void Awake()
    {
        if (!rb) rb = GetComponent<Rigidbody2D>();
        if (!anim) anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>(); // 본체만 가져옴
        cachedGravity = rb.gravityScale;
    }

    void Update()
    {
        if (isDead) return;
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
                rageWarningBlinkPlayed = false;

                stats.attack = originalAttack;
                lives = 3;
                manaMax = originalManaMax;
                mana = Mathf.Min(mana, manaMax);

                if (bar != null) bar.SetHealth(hp);

                var animOverride = GetComponent<PlayerAnimOverride>();
                if (animOverride != null)
                {
                    animOverride.SetRageMode(false); // 🔹 여기서만 원래 Override 복귀
                    anim.Rebind();                   // 🔹 애니메이터 상태 재바인딩 (리셋)
                    anim.Update(0f);                  // 🔹 즉시 반영
                    anim.Play("Walk", 0, 0f);
                }
                // ✅ Rage 끝나면 Walk로 강제 전환
                ChangeAnimation("Walk");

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
        if (isDead && triggerName != "Die") return; 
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
        if (isDead) return;
        if (GameData.Instance.selectedPlayerType == T3 && isAttacking) return;


        transform.position = new Vector3(-3f, transform.position.y, transform.position.z);

        if (isGrounded && !isAttacking && !isLanding)
        {
            // 착지 0.2초 안 지났으면 Walk 금지
            if (Time.time - lastGroundedTime < 0.1f) return;
            if (Input.GetKeyDown(KeyCode.Space)) return;

            // Rage 모드일 땐 Land → Walk 전환 기다리기
            if (isRageMode && currentAnim == "Land") return;

            if (currentAnim != "Land")
                ChangeAnimation("Walk");
        }
    }


    // ---------- 점프 ----------
    private void HandleJump()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            if (isAttacking && !isLanding) return;

            rb.gravityScale = 0.5f;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed);

            if (currentAnim != "Jump") ChangeAnimation("Jump");
            isGrounded = false;
        }
        else
        {
            rb.gravityScale = cachedGravity;

            // 스페이스 키를 뗄 때 예약 공격 실행
            if (Input.GetKeyUp(KeyCode.Space) && attackQueued)
            {
                // ⏱ 시간 제한 확인
                if (Time.time - attackQueuedTime <= attackQueueWindow)
                {
                    attackQueued = false;

                    // 바로 공격 실행
                    if (isRageMode)
                    {
                        switch (GameData.Instance.selectedPlayerType)
                        {
                            case T2: StartCoroutine(P2_RageAttack()); return;
                            case T3: StartCoroutine(P3_RageAttack()); return;
                            case T4: StartCoroutine(P4_RageAttack()); return;
                        }
                    }

                    if (!isGrounded)
                    {
                        switch (GameData.Instance.selectedPlayerType)
                        {
                            case T1: StartCoroutine(P1_AirStomp()); break;
                            case T2: StartCoroutine(P2_AirStomp()); break;
                            case T3: StartCoroutine(P3_AirStomp()); break;
                            case T4: StartCoroutine(P4_AirStomp()); break;
                            case T5: StartCoroutine(P5_AirStomp()); break;
                        }
                    }
                    else
                    {
                        ChangeAnimation("Attack");
                    }
                }
                else
                {
                    // 시간 초과 → 예약 취소
                    attackQueued = false;
                }
            }
        }
    }
    private void HandleAttackInput()
    {
        if (!Input.GetKeyDown(KeyCode.DownArrow)) return;
        if (isAttacking) return;

        if (Input.GetKey(KeyCode.Space))
        {
            // 점프키 누르고 있으면 공격 예약만
            attackQueued = true;
            attackQueuedTime = Time.time;
            return;
        }

        // Rage 모드 처리
        if (isRageMode)
        {
            switch (GameData.Instance.selectedPlayerType)
            {
                case T2: StartCoroutine(P2_RageAttack()); return;
                case T3: StartCoroutine(P3_RageAttack()); return;
                case T4: StartCoroutine(P4_RageAttack()); return;
            }
        }

        // ✅ 공중 공격 (Stomp)
        if (!isGrounded)
        {
            switch (GameData.Instance.selectedPlayerType)
            {
                case T1: StartCoroutine(P1_AirStomp()); break;
                case T2: StartCoroutine(P2_AirStomp()); break;
                case T3: StartCoroutine(P3_AirStomp()); break;
                case T4: StartCoroutine(P4_AirStomp()); break;
                case T5: StartCoroutine(P5_AirStomp()); break;
            }
        }
        else
        {
            // ✅ 지상일 땐 Walk → Attack 전환
            ChangeAnimation("Attack");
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


    // ---------- 착지 처리: P1 & P5(지연 Land) ----------
    private void HandleLandSequencing()
    {
        if (!isAttacking || !isGrounded || hasLanded) return;

        hasLanded = true;

        switch (GameData.Instance.selectedPlayerType)
        {
            case T1: StartCoroutine(P1_Land()); break;
            case T2: StartCoroutine(P2_Land()); break;
            case T3: StartCoroutine(P3_Land()); break;
            case T4: StartCoroutine(P4_Land()); break;
            case T5: StartCoroutine(P5_Land()); break;
        }
    }

    private void SpawnSmokeEffect()
    {
        GameObject prefab = null;
            // 바닥 밑 콜라이더 확인
        Collider2D hit = Physics2D.OverlapCircle(transform.position + Vector3.down * 0.1f, 0.2f);
        bool onPlatform = (hit != null && hit.CompareTag("platform"));


        switch (GameData.Instance.selectedPlayerType)
        {
            case T3: // P3 전용
                prefab = smokeEffectPrefabP3;
                break;
            case T4: // P4 전용
                prefab = smokeEffectPrefabP4;
                break;
            case T5: // P5 전용
                prefab = smokeEffectPrefabP5;
                break;
            default: // P1, P2
                prefab = smokeEffectPrefab;
                break;
        }

        if (!prefab) return;
        // Rage + Platform → 차단
        if (isRageMode && onPlatform) return;
        Vector3 pos = new Vector3(transform.position.x, transform.position.y - 0.5f, 0f);
        Instantiate(prefab, pos, Quaternion.identity);
    }

    private IEnumerator P4_AirStomp()
    {
        if (isGrounded) yield break;
        isAttacking = true;

        rb.gravityScale = cachedGravity;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, stompSpeed);
        ChangeAnimation("Attack");
        yield return null;
    }

    private IEnumerator P3_AirStomp()
    {
        if (isGrounded) yield break;
        isAttacking = true;

        rb.gravityScale = cachedGravity;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, stompSpeed*2);
        ChangeAnimation("Attack");
        yield return null;
    }

    private IEnumerator P2_AirStomp()
    {
        if (isGrounded) yield break;
        isAttacking = true;

        rb.gravityScale = cachedGravity;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, stompSpeed);
        ChangeAnimation("Attack");

        if (projectilePrefab && p2Muzzle != null)
        {
            var proj = Instantiate(projectilePrefab);
            proj.damage = stats.attack;

            // 🔹 Rage 상태가 아니면만 일반 스모크를 ProjectileBall에 넘김
            if (!isRageMode)
                proj.smokePrefab = smokeEffectPrefab;
            else
                proj.smokePrefab = null;

            float dirX = (sr != null && sr.flipX) ? -0.5f : 0.5f;
            Vector2 shootDir = new Vector2(dirX, -1f).normalized;
            proj.SetOwner(this);
            proj.Fire(p2Muzzle.position, shootDir, 40f);
        }

        yield return null;
    }


    // ---------- Player1 전용: 착지 처리 ----------
    private IEnumerator P1_Land()
    {
        ChangeAnimation("Land");
        bool landedOnFloor = (lastGroundTag == "floor");
        bool landedOnPlatform = (lastGroundTag == "platform");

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
            Vector3 sPos = new Vector3(transform.position.x, transform.position.y - 0.5f, 0f);
            if (landedOnFloor && rage1SmokePrefab != null)
            {
                Instantiate(rage1SmokePrefab, sPos, Quaternion.identity);
            }
            else if (landedOnPlatform && smokeEffectPrefab != null)
            {
                Instantiate(smokeEffectPrefab, sPos, Quaternion.identity);
            }
        }
        else
        {
            // ✅ 일반 콜라이더
            var hb0 = Instantiate(hitboxPrefabP1, transform.position, Quaternion.identity);
            hb0.transform.parent = transform;

            var hbComp0 = hb0.GetComponent<Hitbox>();
            if (hbComp0) hbComp0.damage = stats.attack;

            SpawnSmokeEffect();
        }
        yield return new WaitForSeconds(landDuration);

        // ✅ 착지 연출(스모크, 히트박스) 다 끝나고 공격 해제
        isAttacking = false;
        hasLanded = false;
        isGrounded = true;
        lastStompTime = Time.time;   // 착지 순간 기록
        ChangeAnimation("Walk");  
    }
    // Player2 Land
    private IEnumerator P2_Land()
    {
        ChangeAnimation("Land");
        bool landedOnFloor = (lastGroundTag == "floor");
        bool landedOnPlatform = (lastGroundTag == "platform");

        Vector3 pos = new Vector3(transform.position.x, transform.position.y - 0.5f, 0f);

        if (landedOnFloor && isRageMode && rage24SmokePrefab != null)
        {
            // Rage 전용 스모크
            Instantiate(rage24SmokePrefab, pos, Quaternion.identity);
        }
        else
        {
            // 일반 스모크
            SpawnSmokeEffect();
        }

        yield return new WaitForSeconds(landDuration);

        isAttacking = false;
        hasLanded = false;
        isGrounded = true;
    }

    // ---------- P3 Land ----------
    private IEnumerator P3_Land()
    {
        ChangeAnimation("Land");
        bool landedOnFloor = (lastGroundTag == "floor");
        bool landedOnPlatform = (lastGroundTag == "platform");

        var hb = Instantiate(hitboxPrefabP3, transform.position, Quaternion.identity);
        hb.transform.parent = transform;

        var hbComp = hb.GetComponent<Hitbox>();
        if (hbComp) hbComp.damage = stats.attack;

        StartCoroutine(ActivateAndDestroyCollider(hb, 0f, landDuration * 1.5f));

        Vector3 pos = new Vector3(transform.position.x, transform.position.y - 0.5f, 0f);

        if (isRageMode && landedOnFloor && rage3SmokePrefab != null)
        {
            // Rage 전용 (floor에서만)
            Instantiate(rage3SmokePrefab, pos, Quaternion.identity);
        }
        else if (smokeEffectPrefabP3 != null)
        {
            // 나머지 모든 경우 (Normal / Platform 포함)
            Instantiate(smokeEffectPrefabP3, pos, Quaternion.identity);
        }

        yield return new WaitForSeconds(landDuration * 1.5f);
        isAttacking = false;
        hasLanded = false;
        isGrounded = true;
        lastStompTime = Time.time;
        ChangeAnimation("Walk");
    }


    // ---------- P4 Land ----------
    private IEnumerator P4_Land()
    {
        ChangeAnimation("Land");
        bool landedOnFloor = (lastGroundTag == "floor");
        bool landedOnPlatform = (lastGroundTag == "platform");

        var hb = Instantiate(hitboxPrefabP3, transform.position, Quaternion.identity);
        hb.transform.parent = transform;

        var hbComp = hb.GetComponent<Hitbox>();
        if (hbComp) hbComp.damage = stats.attack;

        var p4Bc = hb.GetComponent<BoxCollider2D>();
        if (p4Bc != null)
        {
            float baseX = p4Bc.size.x;
            var p1Bc = (hitboxPrefabP1 != null) ? hitboxPrefabP1.GetComponent<BoxCollider2D>() : null;
            if (p1Bc != null) baseX = p1Bc.size.x;
            p4Bc.size = new Vector2(baseX * 2.5f, p4Bc.size.y);
        }

        Vector3 pos = new Vector3(transform.position.x, transform.position.y - 0.5f, 0f);

        if (isRageMode && landedOnFloor && rage24SmokePrefab != null)
        {
            // Rage 전용 (floor에서만)
            Instantiate(rage24SmokePrefab, pos, Quaternion.identity);
        }
        else if (smokeEffectPrefabP4 != null)
        {
            // 나머지 모든 경우 (Normal / Platform 포함)
            Instantiate(smokeEffectPrefabP4, pos, Quaternion.identity);
        }

        yield return new WaitForSeconds(landDuration);
        isAttacking = false;
        hasLanded = false;
        isGrounded = true;
        lastStompTime = Time.time;
        ChangeAnimation("Walk");
    }



    private IEnumerator P5_Land()
    {

        ChangeAnimation("Land");
        bool landedOnFloor = (lastGroundTag == "floor");
        bool landedOnPlatform = (lastGroundTag == "platform");

        var hb = Instantiate(hitboxPrefabP5, transform.position, Quaternion.identity);
        hb.transform.parent = transform;

        AdjustHitboxIfRage(hb);

        var hbComp = hb.GetComponent<Hitbox>();
        if (hbComp) hbComp.damage = stats.attack;

        // ✅ Rage 상태일 때 연기 크기 1.5배
        if (landedOnFloor && isRageMode && isGrounded && rageAttackSmokePrefab != null)
        {
            Vector3 pos = new Vector3(transform.position.x, transform.position.y - 0.5f, 0f);
            var smoke = Instantiate(rageAttackSmokePrefab, pos, Quaternion.identity);
            smoke.transform.localScale *= 4f;  // 🔥 크기 4배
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
        lastStompTime = Time.time;   // 착지 순간 기록
        ChangeAnimation("Walk");  
    }





    // ---------- 바닥 충돌 ----------
    private void OnCollisionEnter2D(Collision2D c)
    {
        if (c.collider == lastGroundCol)
        {
            isGrounded = false;
            lastGroundTag = null;
            lastGroundCol = null;
        }
        if (c.gameObject.CompareTag("floor") || c.gameObject.CompareTag("Obstacle") || c.gameObject.CompareTag("platform"))
        {
            isGrounded = true;
            lastGroundedTime = Time.time;
            lastGroundTag = c.collider.tag;
            lastGroundCol = c.collider;
        }
        if (c.gameObject.CompareTag("Obstacle"))
        {

            if (!isRageMode)
            {
                DoObstacleBump(c.collider.bounds.center.y); // ✅ 항상 튕김
                if (!isInvincible) TakeDamage(1);           // ✅ 데미지 조건 동일
            }
        }
    }

    private void OnCollisionExit2D(Collision2D c)
    {
        if (c.gameObject.CompareTag("floor") || c.gameObject.CompareTag("Obstacle") || c.gameObject.CompareTag("platform"))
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
        // Obstacle 충돌 ✅ (isTrigger여도 동작, 눈에 띄게 튕김)
        if (other.CompareTag("Obstacle"))
        {
            if (!isRageMode)              // 분노 중엔 무시
            {
                DoObstacleBump(other.bounds.center.y);  // ✅ 블링크여도 항상 튕김
                if (!isInvincible) TakeDamage(1);       // ✅ 데미지는 블링크 아닐 때만
            }
        }
        // Mana 아이템
        if (other.CompareTag("Mana"))
        {
            GameData.Instance?.OnManaPicked();

            SpriteRenderer sr = other.GetComponent<SpriteRenderer>();
            if (sr != null && manaCollectFrames.Length > 0)
            {
                StartCoroutine(PlayManaCollectAnimation(sr, other.gameObject));
            }
            else
            {
                Destroy(other.gameObject); // 애니메이션 없으면 그냥 삭제
            }
        }
    }
    private IEnumerator PlayManaCollectAnimation(SpriteRenderer sr, GameObject manaObj)
    {
        float frameTime = manaCollectDuration / manaCollectFrames.Length;

        for (int i = 0; i < manaCollectFrames.Length; i++)
        {
            sr.sprite = manaCollectFrames[i];
            yield return new WaitForSeconds(frameTime);
        }

        Destroy(manaObj);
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
        ChangeAnimation("Die");
        GameData.Instance.TriggerGameOver();
    }
    private void Mana()
    {
        mana = Mathf.Min(20, mana + 1);
    }


    void Start()
    {
        int playerType = Mathf.Clamp(GameData.Instance.selectedPlayerType, 1, 5);


        int playerLevel = GameData.Instance.playerLevels[playerType];
        if (playerLevel <= 0) playerLevel = 1;

        stats = StatsManager.GetPlayerStats(playerType, playerLevel);

        // ✅ 체력은 무조건 3으로 시작
        lives = 3;


        if (bar != null)
        {
            bar.SetHealth(lives); // 하트 3개 다 켜짐
        }
    }


    public void TakeDamage(int dmg)
    {
        if (isInvincible) return;
        lives = Mathf.Max(0, lives - dmg);

        if (bar != null) bar.SetHealth(lives);

        if (lives <= 0)
        {
            Die();
            GameData.Instance.gameOver = true;
        }
        else
        {
            StartCoroutine(BlinkDamageEffect());
        }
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


        yield return new WaitForSeconds(0.3f);
        isAttacking = false;
        if (isGrounded) ChangeAnimation("Walk");
    }

    // Player3 Rage 전용
    private IEnumerator P3_RageAttack()
    {
        isAttacking = true;
        ChangeAnimation("Attack");

        var hb = Instantiate(hitboxPrefabP3, transform.position, Quaternion.identity);
        hb.transform.parent = transform;
        AdjustHitboxIfRage(hb);

        var hbComp = hb.GetComponent<Hitbox>();
        if (hbComp) hbComp.damage = stats.attack;

        StartCoroutine(ActivateAndDestroyCollider(hb, 0f, 0.2f));

        // ❌ 스모크 제거 (Land()에서만 나오도록)

        yield return new WaitForSeconds(0.3f);
        isAttacking = false;
        if (isGrounded) ChangeAnimation("Walk");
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

        // ❌ 스모크 제거 (Land()에서만 나오도록)

        yield return new WaitForSeconds(0.3f);
        isAttacking = false;
        if (isGrounded) ChangeAnimation("Walk");
    }



    private IEnumerator BlinkDamageEffect()
    {
        isInvincible = true; // ✅ 무적 시작
        for (int i = 0; i < 3; i++) // 3번 반복
        {
            sr.enabled = false; // 안보이게
            yield return new WaitForSeconds(0.05f);
            sr.enabled = true;  // 보이게
            yield return new WaitForSeconds(0.05f);
        }
        isInvincible = false; // ✅ 무적 해제
    }
    // Rage 끝나기 전 경고용 깜빡임 (0.2초 간격, 총 5번)
    private IEnumerator BlinkRageWarningEffect()
    {
        int count = 12; // 5번 반복 → 0.2초 * 6 = 1.2초
        for (int i = 0; i < count; i++)
        {
            sr.enabled = false;
            yield return new WaitForSeconds(0.05f); // 꺼짐 0.2초
            sr.enabled = true;
            yield return new WaitForSeconds(0.05f); // 켜짐 0.2초
        }
    }

    public void GainMana(int amount = 1)
    {
        mana = Mathf.Min(mana + amount, manaMax);


    }

    public void ApplyShopUpgradesAndRefresh()
    {
        int playerType = Mathf.Clamp(GameData.Instance.selectedPlayerType, 1, 5);
        int playerLevel = GameData.Instance.playerLevels[playerType];
        if (playerLevel <= 0) playerLevel = 1;

        stats = StatsManager.GetPlayerStats(playerType, playerLevel);

        maxHp = 3;
        hp = Mathf.Clamp(hp, 0, maxHp);



        Debug.Log("상점 업그레이드 적용 완료 → HUD 갱신");
    }

    public void ActivateRageMode(float duration = -1f)
    {
        if (isRageMode) return;

        if (duration <= 0f) duration = rageDuration;
        isRageMode = true;
        rageEndTime = Time.time + duration;

        // 원래 값 저장
        originalAttack = stats.attack;
        originalHealth = maxHp;
        originalManaMax = manaMax;

        // Rage 능력치
        stats.attack = 1000;
        maxHp = 1000;
        hp = maxHp;
        manaMax = 1000; mana = manaMax;

        if (bar != null)
        {
            bar.SetHealth(hp); ;
        }

        // Rage 애니 적용
        var animOverride = GetComponent<PlayerAnimOverride>();
        if (animOverride != null) animOverride.SetRageMode(true);

        ChangeAnimation("Transform");

        // Smoke 1회
        if (rageSmokePrefab != null)
            Instantiate(rageSmokePrefab, transform.position, Quaternion.identity);

        StartCoroutine(SpawnRageTransformCollider());

        Debug.Log("🔥 Rage Mode ON");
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

    private IEnumerator NudgeY(float deltaY, float duration)
    {
        float startY = transform.position.y;
        float endY = startY + deltaY;
        float t = 0f;

        while (t < duration)
        {
            float y = Mathf.Lerp(startY, endY, t / duration);
            transform.position = new Vector3(transform.position.x, y, transform.position.z);
            t += Time.deltaTime;
            yield return null;
        }
        // 스냅 보정
        transform.position = new Vector3(transform.position.x, endY, transform.position.z);
    }

    private void DoObstacleBump(float obstacleCenterY)
    {
        lastBumpTime = Time.time;

        float playerY = transform.position.y;
        int dir = (obstacleCenterY > playerY) ? -1 : +1; // 위쪽→아래로 / 아래쪽→위로

        // 즉시 위/아래로 튕김 + 최소 이동 보장
        rb.gravityScale = cachedGravity;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, dir * bumpVelocityY);
        StartCoroutine(NudgeY(dir * bumpDistance, bumpDuration));
    }

    public void ResetPlayer()
    {
        isDead = false;
        lives = 3;
        mana = 0;
        hp = maxHp;
        isRageMode = false;

        rb.gravityScale = cachedGravity;
        rb.linearVelocity = Vector2.zero;
        transform.position = new Vector3(0, 0, 0); // 시작 위치 (필요시 조정)

        if (bar != null)
        {
            bar.SetHealth(lives);
        }

        ChangeAnimation("Walk");
    }
    public void OnRageModeChanged(bool active)
    {
        isRageMode = active;

        var animOverride = GetComponent<PlayerAnimOverride>();
        if (animOverride != null)
            animOverride.SetRageMode(active);

        if (!active)
        {
            anim.Rebind();      // 🔥 애니메이터 리셋
            anim.Update(0f);
            ChangeAnimation("Walk");
        }
    }




}