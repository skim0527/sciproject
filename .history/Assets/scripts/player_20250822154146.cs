using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Player : MonoBehaviour
{
    [Header("Settings")]
    public float jumpSpeed = 8f;
    public float moveSpeed = 3f;

    [Header("Type1/5 (Stomp)")]
    public float stompSpeed = -18f;          // 공중 스톰프 하강 속도
    public float landDuration = 0.25f;       // Land 재생 시간

    [Header("Type3 (Dash)")]
    public float dashSpeed = 12f;            // +X 대시 속도
    public float dashDuration = 0.25f;       // 대시 유지 시간

    [Header("Type5 (Ground Attack→Land)")]
    public float type5AttackHold = 1.0f;     // 지상 Attack 유지
    public float type5LandHold   = 0.5f;     // 이어지는 Land 유지

    [Header("Stats")]
    public int lives = 3;
    public int mana  = 0;

    [Header("Movement Bounds")]
    public float minX = -5f;
    public float maxX =  5f;

    [Header("References")]
    public Rigidbody2D rb;
    public Animator    anim;

    [Header("Character")]
    [Range(1,5)] public int characterType = 1; // 1..5

    // 상태
    private bool isGrounded   = true;
    private bool isAttacking  = false;
    private bool isDead       = false;
    private bool hasLanded    = false;

    private string currentAnim = "";

    // 재진입 방지(적)
    private readonly HashSet<int> killedEnemies = new();

    void Awake()
    {
        if (!rb)   rb   = GetComponent<Rigidbody2D>();
        if (!anim) anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (isDead) return;

        HandleMovement();
        HandleJump();
        HandleAttackInput();    // 타입별 공격 진입
        HandleLandSequencing(); // 착지 후 처리(타입1/5 등)
    }

    // === 공통: 애니 트리거 ===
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

    // === 이동(공통). 단, Type3 공격 중에는 입력 막음 ===
    private void HandleMovement()
    {
        if (characterType == 3 && isAttacking) return;

        float dir = 0f;
        if (Input.GetKey(KeyCode.LeftArrow))  dir = -1f;
        if (Input.GetKey(KeyCode.RightArrow)) dir =  1f;

        float newX = Mathf.Clamp(transform.position.x + dir * moveSpeed * Time.deltaTime, minX, maxX);
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);

        if (isGrounded && !isAttacking) ChangeAnimation("Walk");
    }

    // === 점프(공통). 단, Type1/5 공격 중에는 점프 금지 ===
    private void HandleJump()
    {
        if (!Input.GetKeyDown(KeyCode.Space)) return;

        // 타입1/5은 공격 중 점프 금지
        if ((characterType == 1 || characterType == 5) && isAttacking) return;
        // 타입3은 공격 중에는 점프 금지
        if (characterType == 3 && isAttacking) return;

        isGrounded = false;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed);
        ChangeAnimation("Jump");
    }

    // === 공격 입력 처리(DownArrow 한 번) → 타입별 분기 ===
    private void HandleAttackInput()
    {
        if (!Input.GetKeyDown(KeyCode.DownArrow)) return;
        if (isAttacking) return; // 중복 입력 방지

        switch (characterType)
        {
            case 1: // 스톰프 + 착지 Land
                StartType1Attack();
                break;

            case 2: // 지상=Attack 1틱 / 공중=Flyattack 1틱
            case 4:
                StartCoroutine(Type24AttackOnce());
                break;

            case 3: // 지상 대시(+X), 이동·점프 금지
                if (!isGrounded) return; // 요구사항상 지상 대시
                StartCoroutine(Type3Dash());
                break;

            case 5: // 스톰프 + 지상 Attack 1초 → Land 0.5초
                if (!isGrounded) StartType1Attack(); // 공중=Type1과 동일 스톰프
                else             StartCoroutine(Type5GroundAttackSequence());
                break;
        }
    }

    // --- Type1/5 공중 스톰프 공통 진입 ---
    private void StartType1Attack()
    {
        isAttacking = true;
        // 공중에서만 의미 있음. 지상이면 곧바로 Land 시퀀스에서 처리됨
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, stompSpeed);
        ChangeAnimation("Attack");
    }

    // --- Type2/4: 한 번 재생 후 즉시 종료(지상 Attack / 공중 Flyattack) ---
    private IEnumerator Type24AttackOnce()
    {
        isAttacking = true;

        if (isGrounded) ChangeAnimation("Attack");
        else            ChangeAnimation("Flyattack");

        // 다음 프레임에 바로 풀어도 되고, 0.05~0.1초 여유를 줄 수도 있음
        yield return null;
        isAttacking = false;
    }

    // --- Type3: 지상 대시(+X), 이동/점프 금지 ---
    private IEnumerator Type3Dash()
    {
        isAttacking = true;
        ChangeAnimation("Attack");

        float t = 0f;
        while (t < dashDuration)
        {
            // 고정 속도로 +X 밀기(충돌 환경에 맞게 필요시 Raycast로 보정 가능)
            rb.linearVelocity = new Vector2(dashSpeed, rb.linearVelocity.y);
            t += Time.deltaTime;
            yield return null;
        }

        // 멈춤
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        isAttacking = false;
    }

    // --- Type5: 지상에서 Attack 1초 → Land 0.5초 ---
    private IEnumerator Type5GroundAttackSequence()
    {
        isAttacking = true;
        ChangeAnimation("Attack");
        yield return new WaitForSeconds(type5AttackHold);

        ChangeAnimation("Land");
        yield return new WaitForSeconds(type5LandHold);

        isAttacking = false;
        hasLanded = false; // 안전
    }

    // === 착지 후 처리(주로 Type1/5 스톰프) ===
    private void HandleLandSequencing()
    {
        // Type1: 공중 스톰프 후 지면 닿으면 Land 재생하고 종료
        if (characterType == 1 && isAttacking && isGrounded && !hasLanded)
        {
            hasLanded = true;
            ChangeAnimation("Land");
            StartCoroutine(EndLandAfter(landDuration));
        }

        // Type5: 지상 공격 시퀀스는 별도 코루틴에서 처리함.
        // 공중 스톰프를 선택했을 땐 Type1과 동일하게 처리
        if (characterType == 5 && isAttacking && isGrounded && !hasLanded && currentAnim == "Attack")
        {
            // 공중 스톰프를 막 끝내고 닿은 경우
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

    // === 바닥 접촉 ===
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("floor")) isGrounded = true;
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("floor")) isGrounded = false;
    }

    // === 적 트리거 ===
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // 공중 공격(1,2,4,5) 또는 지상 대시(3)일 때만 처치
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
