using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Selected Player Type")]
    [Range(1, 5)] public int selectedPlayerType = 1;

    [Tooltip("플레이어 캐릭터 레벨 (Index 1~5 = P1~P5)")]
    public int[] playerLevels = new int[6]; // 0 미사용

    [Tooltip("플레이어 해금 여부 (Index 1~5 = P1~P5)")]
    public bool[] unlockedPlayers = new bool[6]; // 0 미사용

    [Header("Mana Settings")]
    [Tooltip("현재 보유 마나")]
    public int mana = 20;

    [Tooltip("마나 업그레이드 수 (0=20, 1=25 ... 16=100)")]
    public int manaMaxUpgrade = 0;

    [Header("Enemy Spawn Settings")]
    [Range(1, 7)] public int enemyTypeMin = 1;
    [Range(1, 7)] public int enemyTypeMax = 7;

    [Header("Rage Mode")]
    public bool rageMode = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        // ✅ 항상 Min ≤ Max 보장
        if (enemyTypeMin > enemyTypeMax)
            enemyTypeMin = enemyTypeMax;

        if (rageMode)     // 체크되면 한번 발동
        {
            rageMode = false;
            var player = Object.FindFirstObjectByType<Player>();
            if (player != null) player.ActivateRageMode(15f);
        }
    }
#endif
}
