using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Settings")]
    public int level = 1;                 // 1~6
    public int hp = 1;
    public int maxHp = 1;

    public GameObject deathEffect;

    [Header("Animator")]
    public Animator anim;

    [Header("UI")]
    [SerializeField] private GameObject worldHealthBarPrefab;
    private HealthBarUI healthUI;

    private bool isDying = false;
    private Collider2D col;

    void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    void Start()
    {
        // --- 마을 레벨을 반영해 스탯 초기화 (공/체 1에서 + (village-1)) ---
        int villageLv = (GameData.Instance) ? Mathf.Max(1, GameData.Instance.villageLevel) : 1;
        level = Mathf.Clamp(level, 1, 6);

        int baseAtk = 1 + (villageLv - 1);
        int baseHp  = 1 + (villageLv - 1);

        maxHp = Mathf.Max(1, baseHp);
        hp    = maxHp;

        // --- 월드 체력바 생성 및 초기값 ---
        if (worldHealthBarPrefab)
        {
            var go = Instantiate(worldHealthBarPrefab, transform);
            healthUI = go.GetComponent<HealthBarUI>();
            healthUI.target = transform;
            healthUI.SetLevel(level);
            healthUI.SetHealth(hp, maxHp);
        }
    }

    public void Hit(int damage)
    {
        if (isDying) return;
        hp -= damage;
        if (hp < 0) hp = 0;
        if (healthUI) healthUI.SetHealth(hp, maxHp);

        if (hp <= 0) Die();
    }

    private void Die()
    {
        isDying = true;
        if (col) col.enabled = false;

        if (anim) anim.SetTrigger("Die");
        if (deathEffect) Instantiate(deathEffect, transform.position, Quaternion.identity);

        Destroy(gameObject, 0.7f);
    }
}
