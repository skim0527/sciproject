using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Player : MonoBehaviour
{
    [Header("Settings")]
    public float jumpSpeed = 8f;
    public float moveSpeed = 3f;

    [Header("Type1/5 (Stomp)")]
    public float stompSpeed = -18f;      
    public float landDuration = 0.25f;   // P1 공중 스톰프 착지 연출 길이

    [Header("Type3 (Dash)")]
    public float dashSpeed = 12f;        
    public float dashDuration = 1.0f;    // 요구: 1초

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

    [Header("Character")]         // 1..5 (PlayerAnimOverride는 0..4이므로 매핑 주의)
    [Range(1,5)] public int characterType = 1; 

    // 상태
    private bool isGrounded   = true;
    private bool isAttacking  = false;
    private bool isDead       = false;
    private bool hasLanded    = false;

    private string currentAnim = "";

    // 물리 프리즈용 캐시
    private float cachedGravity = 1f;

    // 중복 처치 방지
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
        HandleLandSequencing(); // P1/P5(공중) 착지 처리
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
        if (characterType == 3 && isAttacking) return;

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

        // 공격 중 점프 금지(특히 P3 대시/ P1,5 시퀀스 충돌 방지)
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
            case 1:
                StartCoroutine(P1_Attack_AirStomp()); // P1은 공중에서만 의미
                break;

            case 2:
            case 4:
                StartCoroutine(P24_Attack_AnimOnly()); // 모션만, 물리 정지
                break;

            case 3:
                if (!isGrounded) return;               // 지상에서만 대시
                StartCoroutine(P3_Attack_Dash());      // +X 1초, Y 고정
                break;

            case 5:
                if (!isGrounded) StartCoroutine(P1_Attack_AirStomp()); // 공중=스톰프
                else             StartCoroutine(P5_AttackThenLand());   // 지상 전용 시퀀스
                break;
        }
    }

    // ---------- 공용 유틸: 물리 프리즈 ----------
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
    private IEnumerator P1_Attack_AirStomp()
    {
        if (isGrounded) yield break; // 반드시 공중에서만
        isAttacking = true;

        // 공중 급강하
        rb.gravityScale = cachedGravity; // 스톰프는 중력 켠 채로
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, stompSpeed);
        ChangeAnimation("Attack");

        // 착지는 HandleLandSequencing에서
        yield return null;
    }

    // ---------- Player2/4 공용: 모션만(Attack/Flyattack), 물리 이동 없음 ----------
    private IEnumerator P24_Attack_AnimOnly()
    {
        isAttacking = true;

        // 입력 시점의 착지 여부로 애니 선택
        if (isGrounded) ChangeAnimation("Attack");
        else            ChangeAnimation("Flyattack");

        // **요구사항**: “모션만 바뀌고 물리 이동은 없음”
        FreezePhysics(true);
        yield return new WaitForSeconds(0.3f); // 모션 길이(필요 시 조정)
        FreezePhysics(false);

        isAttacking = false;
    }

    // ---------- Player3 전용: +X 대시(1초), Y 고정 ----------
    private IEnumerator P3_Attack_Dash()
    {
        isAttacking = true;
        ChangeAnimation("Attack");

        // Y로 떨어지지 않도록 중력 OFF, 순수 +X로만 이동
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;

        float t = 0f;
        while (t < dashDuration)
        {
            rb.linearVelocity = new Vector2(dashSpeed, 0f); // Y=0 유지
            t += Time.deltaTime;
            yield return null;
        }

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = originalGravity;
        isAttacking = false;
    }

    // ---------- Player5 전용: 지상 Attack(1s) → Land(0.5s) ----------
    private IEnumerator P5_AttackThenLand()
    {
        isAttacking = true;

        // 지상에서 제자리 연출이 자연스럽도록 살짝 프리즈(선택)
        FreezePhysics(true);
        ChangeAnimation("Attack");
        yield return new WaitForSeconds(type5AttackHold);

        ChangeAnimation("Land");              // Player5 전용 Land가 나오도록 컨트롤러/Override 셋업 필요
        yield return new WaitForSeconds(type5LandHold);

        FreezePhysics(false);
        isAttacking = false;
        hasLanded = false;
    }

    // ---------- 착지 후 처리: P1 & (P5 공중 스톰프 시) ----------
    private void HandleLandSequencing()
    {
        // P1: 공중 스톰프 후 땅 닿으면 Land 재생
        if (characterType == 1 && isAttacking && isGrounded && !hasLanded)
        {
            hasLanded = true;
            ChangeAnimation("Land");
            StartCoroutine(EndLandAfter(landDuration));
        }

        // P5가 공중에서 스톰프를 했을 때도 P1과 동일 처리
        if (characterType == 5 && isAttacking && isGrounded && !hasLanded && currentAnim == "Attack")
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
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("floor")) isGrounded = true;
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("floor")) isGrounded = false;
    }

    // ---------- 트리거(적/자원) ----------
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // 공중공격(1/2/4/5) 또는 P3 대시 중일 때만 처치
            if (isAttacking && (!isGrounded || characterType == 3))
            {
                if (!TryMarkEnemyDead(other.gameObject)) return;

                var enemyAnim = other.GetComponent<Animator>();
                if (enemyAnim && HasParam(enemyAnim, "Die")) enemyAnim.SetTrigger("Die");

                var col = other.GetComponent<Collider2D>();
                if (col) col.enabled = false;
                var rb2 = other.GetComponent<Rigidbody2D>();
                if (rb2) rb2.simulated = false;

                Destroy(other.gameObject, 0.5f);
            }
            else
            {
                Hit();
            }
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
