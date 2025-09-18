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
    public float dashDuration = 0.5f; // 대시 유지 시간
    public float p3AttackCooldown = 1.0f; // ★ Player3 공격 쿨다운

    [Header("Type5 (Land timing)")]
    public float type5LandHold = 0.3f; // 필요 시 Land 유지시간에 활용 가능(현재는 착지 후 landDuration 사용)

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
    [Range(0,4)] public int characterType = 0; // PlayerAnimOverride와 동일 범위

    // 상태
    private bool isGrounded  = true;
    private bool isAttacking = false;
    private bool isDead      = false;
    private bool hasLanded   = false;

    private string currentAnim = "";
    private float cachedGravity = 1f;

    private readonly HashSet<int> killedEnemies = new();

    // ★ Player3 쿨다운 타임스탬프
    private float p3NextAttackTime = 0f;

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
        HandleLandSequencing(); // P1/P5(공중 스톰프) 착지 처리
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
        // P3 대시 중에는 수동 이동 입력 차단
        if (characterType == T3 && isAttacking) return;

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
        if (isAttacking) return; // 어떤 타입이든 공격 중엔 점프 금지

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

            case T2: // Player2
            case T4: // Player4
                StartCoroutine(P24_AnimOnly());
                break;

            case T3: // Player3: 지상/공중 모두 대시 + 쿨다운
                if (Time.time < p3NextAttackTime) return; // ★ 쿨다운
                StartCoroutine(P3_Dash());
                break;

            case T5: // Player5: 공중 스톰프(=P1과 동일한 -Y 하강) + 착지 시 Player5 Land
                if (!isGrounded) StartCoroutine(P5_AirStomp());
                else
                {
                    // 지상에서 눌렀다면, 즉시 Land를 재생할 필요는 없음.
                    // 요구가 "공격시 -Y로 빠르게"이므로 지상에서는 효과 없음 -> Attack 모션만 짧게 켜줄 수 있음(선택)
                    ChangeAnimation("Attack");
                    StartCoroutine(EndLandAfter(0.1f)); // 아주 짧게 공격 트리거만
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
        if (isGrounded) yield break; // 반드시 공중에서만
        isAttacking = true;

        // 스톰프는 중력 켜둠 + Y음수 속도 부여
        rb.gravityScale = cachedGravity;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, stompSpeed);
        ChangeAnimation("Attack"); // Player1 Attack(Override로 타입별 클립)

        yield return null; // 착지는 HandleLandSequencing에서 처리
    }

    // ---------- Player5 전용: 공중 스톰프(=P1과 동일한 -Y 하강, 단 Attack/ Land는 Player5 클립) ----------
    private IEnumerator P5_AirStomp()
    {
        if (isGrounded) yield break; // 공중에서만 유효
        isAttacking = true;

        rb.gravityScale = cachedGravity;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, stompSpeed);
        ChangeAnimation("Attack"); // ★ Player5 Attack(Override 통해 타입5 클립 재생)

        yield return null; // 착지는 HandleLandSequencing에서 T5 분기로 Land 처리
    }

    // ---------- Player2/4 공용: 모션만, 물리 이동 없음 ----------
    private IEnumerator P24_AnimOnly()
    {
        isAttacking = true;

        // 입력 시점 기준으로 애니 선택
        if (isGrounded) ChangeAnimation("Attack");
        else            ChangeAnimation("Flyattack");

        // 절대 떨어지지 않도록 Y축 완전 고정
        FreezePhysics(true);
        yield return new WaitForSeconds(0.3f); // 필요 시 조정
        FreezePhysics(false);

        isAttacking = false;
    }

    // ---------- Player3 전용: +X 대시, 지상/공중 동일 + 쿨다운 ----------
    private IEnumerator P3_Dash()
    {
        isAttacking = true;
        ChangeAnimation("Attack"); // Player3 전용 Attack

        float g = rb.gravityScale;
        rb.gravityScale = 0f; // Y 고정

        float t = 0f;
        while (t < dashDuration)
        {
            rb.linearVelocity = new Vector2(dashSpeed, 0f); // +X로만 밀기
            t += Time.deltaTime;
            yield return null;
        }

        rb.linearVelocity = Vector2.zero;

        // 대시 종료 후 애니 선택(아직 isAttacking=true 상태)
        if (isGrounded) ChangeAnimation("Walk");
        else            ChangeAnimation("Jump");

        rb.gravityScale = g;
        isAttacking = false;

        // ★ 쿨다운 시작
        p3NextAttackTime = Time.time + p3AttackCooldown;
    }

    // ---------- 착지 처리: P1 & P5(공중 스톰프 했을 때) ----------
    private void HandleLandSequencing()
    {
        // Player1: 공중 스톰프 후 땅 닿으면 Land 재생
        if (characterType == T1 && isAttacking && isGrounded && !hasLanded)
        {
            hasLanded = true;
            ChangeAnimation("Land"); // Player1 Land(Override)
            StartCoroutine(EndLandAfter(landDuration));
        }

        // Player5: 공중 스톰프 후 착지하면 Player5 Land
        if (characterType == T5 && isAttacking && isGrounded && !hasLanded && currentAnim == "Attack")
        {
            hasLanded = true;
            StartCoroutine(P5_DelayedLand());
        }
    }

    private IEnumerator P5_DelayedLand()
    {
        // 착지 후 Attack을 0.5초 더 유지
        yield return new WaitForSeconds(0.5f);

        ChangeAnimation("Land"); // Player5 Land 모션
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
}
