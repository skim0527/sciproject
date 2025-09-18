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
    public float landDuration = 0.25f;   

    [Header("Type3 (Dash)")]
    public float dashSpeed = 12f;        
    public float dashDuration = 1.0f;    // 1초 유지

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

    [Header("Character")]
    [Range(1,5)] public int characterType = 1; 

    private bool isGrounded   = true;
    private bool isAttacking  = false;
    private bool isDead       = false;
    private bool hasLanded    = false;

    private string currentAnim = "";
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
        HandleAttackInput();
        HandleLandSequencing();
    }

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

    private void HandleJump()
    {
        if (!Input.GetKeyDown(KeyCode.Space)) return;

        if ((characterType == 1 || characterType == 5 || characterType == 3) && isAttacking) return;

        isGrounded = false;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed);
        ChangeAnimation("Jump");
    }

    private void HandleAttackInput()
    {
        if (!Input.GetKeyDown(KeyCode.DownArrow)) return;
        if (isAttacking) return; 

        switch (characterType)
        {
            case 1: 
                if (!isGrounded) StartType1Attack(); 
                break;

            case 2: 
            case 4:
                StartCoroutine(Type24AttackOnce());
                break;

            case 3: 
                if (!isGrounded) return;
                StartCoroutine(Type3Dash());
                break;

            case 5: 
                if (!isGrounded) StartType1Attack(); 
                else             StartCoroutine(Type5GroundAttackSequence());
                break;
        }
    }

    private void StartType1Attack()
    {
        if (isGrounded) return; // 반드시 공중에서만
        isAttacking = true;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, stompSpeed);
        ChangeAnimation("Attack");
    }

    private IEnumerator Type24AttackOnce()
    {
        isAttacking = true;

        if (isGrounded) ChangeAnimation("Attack");
        else            ChangeAnimation("Flyattack");

        yield return new WaitForSeconds(0.2f); 
        isAttacking = false;
    }

    private IEnumerator Type3Dash()
    {
        isAttacking = true;
        ChangeAnimation("Attack");

        float t = 0f;
        while (t < dashDuration)
        {
            rb.linearVelocity = new Vector2(dashSpeed, rb.linearVelocity.y);
            t += Time.deltaTime;
            yield return null;
        }

        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        isAttacking = false;
    }

    private IEnumerator Type5GroundAttackSequence()
    {
        isAttacking = true;
        ChangeAnimation("Attack");
        yield return new WaitForSeconds(type5AttackHold);

        ChangeAnimation("Land");
        yield return new WaitForSeconds(type5LandHold);

        isAttacking = false;
        hasLanded = false;
    }

    private void HandleLandSequencing()
    {
        if (characterType == 1 && isAttacking && isGrounded && !hasLanded)
        {
            hasLanded = true;
            ChangeAnimation("Land");
            StartCoroutine(EndLandAfter(landDuration));
        }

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

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("floor")) isGrounded = true;
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("floor")) isGrounded = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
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
