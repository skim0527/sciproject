using UnityEngine;
using System.Collections;
using System.Collections.Generic; // ← HashSet

public class Player : MonoBehaviour
{
    [Header("Settings")]
    public float jumpSpeed = 8f;
    public float stompSpeed = -18f;
    public float moveSpeed = 3f;
    public float landDuration = 0.25f;
    public int lives = 3;
    public int mana = 0;

    [Header("Movement Bounds")]
    public float minX = -5f;
    public float maxX = 5f;

    [Header("References")]
    public Rigidbody2D rb;
    public Animator anim;

    // 상태
    private bool isGrounded = true;
    private bool isAttacking = false;
    private bool isDead = false;
    private bool hasLanded = false;

    private string currentAnim = "";

    // --- 재진입 방지: 이미 죽이기로 확정된 적 ID 저장
    private readonly HashSet<int> killedEnemies = new HashSet<int>();

    void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (anim == null) anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (isDead) return;

        HandleMovement();
        HandleJump();
        HandleAttack();
        HandleLand();
    }

    // -----------------------------
    // 애니메이션 전환용 함수 (트리거만 발동)
    // -----------------------------
    private void ChangeAnimation(string triggerName)
    {
        if (currentAnim == triggerName) return;
        anim.SetTrigger(triggerName);
        currentAnim = triggerName;
    }

    // -----------------------------
    // 이동
    // -----------------------------
    private void HandleMovement()
    {
        float dir = 0f;
        if (Input.GetKey(KeyCode.LeftArrow)) dir = -1f;
        if (Input.GetKey(KeyCode.RightArrow)) dir = 1f;

        float newX = Mathf.Clamp(transform.position.x + dir * moveSpeed * Time.deltaTime, minX, maxX);
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);

        if (isGrounded && !isAttacking)
        {
            ChangeAnimation("Walk");
        }
    }

    // -----------------------------
    // 점프
    // -----------------------------
    private void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 공격 중이고 땅에 안 닿아있을 때는 점프 불가
            if (isAttacking && !isGrounded) return;

            isGrounded = false;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed);
            ChangeAnimation("Jump");
        }
    }

    // -----------------------------
    // 공격 (Stomp)
    // -----------------------------
    private void HandleAttack()
    {
        if (!isGrounded && Input.GetKeyDown(KeyCode.DownArrow))
        {
            isAttacking = true;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, stompSpeed);
            ChangeAnimation("Attack");
        }
    }

    // -----------------------------
    // 착지 (Land 모션)
    // -----------------------------
    private void HandleLand()
    {
        if (isAttacking && isGrounded && !hasLanded)
        {
            hasLanded = true;
            ChangeAnimation("Land");
            StartCoroutine(EndLand());
        }
    }

    private IEnumerator EndLand()
    {
        yield return new WaitForSeconds(landDuration);
        isAttacking = false;
        hasLanded = false;
    }

    // -----------------------------
    // 충돌/트리거 처리
    // -----------------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("floor"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("floor"))
        {
            isGrounded = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // 공격 중(공중)일 때만 적 처치 시도
            if (isAttacking && !isGrounded)
            {
                // --- 재진입 방지: 같은 적을 여러 번 처리하지 않도록 먼저 마킹
                if (!TryMarkEnemyDead(other.gameObject))
                {
                    return; // 이미 처리 중/완료인 적이면 무시
                }

                Animator enemyAnim = other.GetComponent<Animator>();
                if (enemyAnim != null) enemyAnim.SetTrigger("Die");

                // 충돌/물리 즉시 차단(필요 최소한만 유지)
                Collider2D col = other.GetComponent<Collider2D>();
                if (col != null) col.enabled = false;

                Rigidbody2D enemyRb = other.GetComponent<Rigidbody2D>();
                if (enemyRb != null) enemyRb.simulated = false;

                Destroy(other.gameObject, 0.5f);
            }
            else
            {
                // Land 중이거나 공격 아님 → 플레이어 피격
                Hit();
            }
        }
        else if (other.CompareTag("Mineral"))
        {
            Destroy(other.gameObject);
            Mana();
        }
    }

    // 적을 "처리 대상으로 확정"하며, 이미 확정된 적이면 false 반환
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
