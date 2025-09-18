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
    public float dashDuration = 0.5f; // 요구: 1초

    [Header("Type5 (Ground Attack→Land)")]
    public float type5AttackHold = 1.0f;
    public float type5LandHold   = 0.5f;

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
        HandleLandSequencing(); // P1/P5(공중) 전용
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

            case T3: // Player3: 지상/공중 모두 대시
                StartCoroutine(P3_Dash());
                break;

            case T5: // Player5: Attack→Land 시퀀스 (공중에서도 Player5 Attack/Flyattack)
                StartCoroutine(P5_AttackThenLand());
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
        ChangeAnimation("Attack");

        yield return null; // 착지는 HandleLandSequencing에서 처리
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

    // ---------- Player3 전용: +X 대시 1초, Y 완전 고정 ----------
    // Player3: +X 대시 1초, 지상/공중 동일
    private IEnumerator P3_Dash()
    {
        isAttacking = true;
        ChangeAnimation("Attack"); // Player3 전용 Attack

        float g = rb.gravityScale;
        rb.gravityScale = 0f; // Y 고정

        float t = 0f;
        while (t < dashDuration)
        {
            rb.velocity = new Vector2(dashSpeed, 0f); // +X로만 밀기
            t += Time.deltaTime;
            yield return null;
        }

        rb.velocity = Vector2.zero;

        // ★ 대시 종료 후 애니 선택을 먼저 하고(isAttacking=true 상태 유지 중)
        if (isGrounded)
            ChangeAnimation("Walk");  // 지면: Walk
        else
            ChangeAnimation("Jump");  // 공중: Jump

        // 그 다음 물리 원복 + isAttacking 해제
        rb.gravityScale = g;
        isAttacking = false;
    }



    // ---------- Player5 전용: 지상 Attack 1s → Land 0.5s ----------
    private IEnumerator P5_AttackThenLand()
    {
        isAttacking = true;

        FreezePhysics(true);           // 제자리 연출
        ChangeAnimation("Attack");
        yield return new WaitForSeconds(type5AttackHold);

        ChangeAnimation("Land");       // Player5용 Land (Override로 연결)
        yield return new WaitForSeconds(type5LandHold);

        FreezePhysics(false);
        isAttacking = false;
        hasLanded = false;
    }

    // ---------- 착지 처리: P1 & (P5가 공중 스톰프 했을 때) ----------
    private void HandleLandSequencing()
    {
        if (characterType == T1 && isAttacking && isGrounded && !hasLanded)
        {
            hasLanded = true;
            ChangeAnimation("Land");
            StartCoroutine(EndLandAfter(landDuration));
        }

        if (characterType == T5 && isAttacking && isGrounded && !hasLanded && currentAnim == "Attack")
        {
            hasLanded = true;
            ChangeAnimation("Land");
            StartCoroutine(EndLandAfter(landDuration));
        }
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
