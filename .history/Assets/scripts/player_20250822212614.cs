using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Player : MonoBehaviour
{
    // 0=Player1, 1=Player2, 2=Player3, 3=Player4, 4=Player5
    private const int T1 = 0, T2 = 1, T3 = 2, T4 = 3, T5 = 4;

    [Header("Settings")]
    public float jumpSpeed = 8f;
    public float moveSpeed = 3f;

    [Header("Type1/5 (Stomp)")]
    public float stompSpeed = -18f;
    public float landDuration = 0.25f;

    [Header("Type3 (Dash)")]
    public float dashSpeed = 12f;
    public float dashDuration = 0.5f;
    public float p3AttackCooldown = 1.0f;

    [Header("Type5 (Delayed Land after Attack)")]
    public float p5LandDelayAfterAttack = 0.5f; // 착지 후 Attack -> Land 사이 딜레이

    [Header("Stats")]
    public int lives = 3;
    public int mana  = 0;

    [Header("Movement Bounds")]
    public float minX = -5f;
    public float maxX =  5f;

    [Header("References")]
    public Rigidbody2D rb;
    public Animator    anim;

    [Header("Character (0..4)")]
    [Range(0,4)] public int characterType = 0;

    // ===== Ranged (Player2/Player4) =====
    [Header("Ranged (Player2/4)")]
    public Transform p2Muzzle;                 // Player2 발사 위치
    public ProjectileBall projectilePrefab;     // Player2 발사체 프리팹
    [Range(1,3)] public int p2Level = 1;       // 1→2발, 2→4발, 3→6발
    public float p2Cooldown = 0.25f;
    private float p2NextTime = 0f;

    public Transform p4Emitter;                // Player4 전기 시작점
    public ZigzagLightning lightningPrefab;    // Player4 전기 프리팹
    [Range(1,3)] public int p4Level = 1;       // 1→1개(30°), 2→2개(+60°), 3→3개(+90°)
    public float p4Cooldown = 0.35f;
    private float p4NextTime = 0f;

    // 상태
    private bool isGrounded  = true;
    private bool isAttacking = false;
    private bool isDead      = false;
    private bool hasLanded   = false;

    private string currentAnim = "";
    private float cachedGravity = 1f;

    // P3 쿨다운
    private float p3NextAttackTime = 0f;

    private readonly HashSet<int> killedEnemies = new();

    void Awake()
    {
        if (!rb)   rb   = GetComponent<Rigidbody2D>();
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
        if (Input.GetKey(KeyCode.LeftArrow))  dir = -1f;
        if (Input.GetKey(KeyCode.RightArrow)) dir =  1f;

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
    }

    // ---------- 공격 입력 ----------
    private void HandleAttackInput()
    {
        if (!Input.GetKeyDown(KeyCode.DownArrow)) return;
        if (isAttacking) return;

        switch (characterType)
        {
            case T1: // Player1: 공중 스톰프
                if (!isGrounded) StartCoroutine(P1_AirStomp());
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
                if (!isGrounded) StartCoroutine(P5_AirStomp());
                else
                {
                    // 지상에서 누르면 짧은 Attack 연출만(필요시 변경)
                    isAttacking = true;
                    ChangeAnimation("Attack");
                    StartCoroutine(EndLandAfter(0.1f));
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
        ChangeAnimation("Attack"); // Player1 Attack(Override로 각 타입 클립 재생)

        yield return null; // 착지는 HandleLandSequencing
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
        else     ChangeAnimation("Attack");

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
        else            ChangeAnimation("Jump");

        rb.gravityScale = g;
        isAttacking = false;

        // 쿨다운
        p3NextAttackTime = Time.time + p3AttackCooldown;
    }

    // ---------- 착지 처리: P1 & P5(지연 Land) ----------
    private void HandleLandSequencing()
    {
        // Player1: 공중 스톰프 후 착지 → Land
        if (characterType == T1 && isAttacking && isGrounded && !hasLanded)
        {
            hasLanded = true;
            ChangeAnimation("Land");
            StartCoroutine(EndLandAfter(landDuration));
        }

        // Player5: 공중 스톰프 후 착지 → Attack 0.5초 유지 → Land
        if (characterType == T5 && isAttacking && isGrounded && !hasLanded && currentAnim == "Attack")
        {
            hasLanded = true;
            StartCoroutine(P5_DelayedLand());
        }
    }

    private IEnumerator P5_DelayedLand()
    {
        // 착지 후 Attack 유지 시간
        yield return new WaitForSeconds(p5LandDelayAfterAttack);
        ChangeAnimation("Land");
        yield return new WaitForSeconds(landDuration);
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
        if (other.CompareTag("Enemy"))
        {
            // 공중공격(1/2/4/5) 또는 P3 대시 중일 때만 처치
            if (isAttacking && (!isGrounded || characterType == T3))
            {
                if (!TryMarkEnemyDead(other.gameObject)) return;

                var enemyAnim = other.GetComponent<Animator>();
                if (enemyAnim && HasParam(enemyAnim, "Die")) enemyAnim.SetTrigger("Die");

                var col = other.GetComponent<Collider2D>(); if (col) col.enabled = false;
                var rb2 = other.GetComponent<Rigidbody2D>(); if (rb2) rb2.simulated = false;

                Destroy(other.gameObject, 0.5f);
            }
            else Hit();
        }
        else if (other.CompareTag("Mineral"))
        {
            Destroy(other.gameObject);
            Mana();
        }
    }

    private bool TryMarkEnemyDead(GameObject enemy)
    {
        int id = enemy.GetInstanceID();
        if (killedEnemies.Contains(id)) return false;
        killedEnemies.Add(id);
        return true;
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

        int shots = p2Level switch { 1 => 2, 2 => 4, 3 => 6, _ => 2 };
        p2NextTime = Time.time + p2Cooldown;

        StartCoroutine(Co_FireP2(shots));
    }

    private IEnumerator Co_FireP2(int count)
    {
        // 방향: 오른쪽 아래로 30°
        Vector2 dir = DirDegDown(30f);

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

    // Player4: 레벨별 번개 생성(1→30°, 2→30°+60°, 3→30°+60°+90°)
    private void TryFireP4Rays()
    {
        if (!lightningPrefab) return;
        if (Time.time < p4NextTime) return;

        p4NextTime = Time.time + p4Cooldown;

        Vector2 origin = p4Emitter ? (Vector2)p4Emitter.position
                                   : (Vector2)transform.position + new Vector2(0.1f, 0.2f);

        var angles = new List<float> { 30f };
        if (p4Level >= 2) angles.Add(60f);
        if (p4Level >= 3) angles.Add(90f);

        foreach (var a in angles)
        {
            var bolt = Instantiate(lightningPrefab);
            bolt.Fire(origin, DirDegDown(a));
        }
    }

    // 오른쪽(+X) 기준으로 아래쪽으로 a도 향하는 단위 벡터
    private static Vector2 DirDegDown(float a)
    {
        float rad = a * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(rad), -Mathf.Sin(rad)).normalized;
    }
}
