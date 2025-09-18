using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Village Settings")]
    [Tooltip("마을 레벨 (적 강함 결정)")]
    public int villageLevel = 1;
    [Header("Rage Mode")]
    public bool rageMode = false;
    [Header("Selected Player Type")]
    [Range(1, 5)] public int selectedPlayerType = 1;

    [Header("Enemy Settings")]
    [Tooltip("적 타입별 설정 (Index 0=Unused, 1~7 사용)")]
    public EnemyStats[] enemyTypes = new EnemyStats[8]; // 0 미사용, 1~7만 사용

    [Tooltip("플레이어 캐릭터 레벨 (Index 1~5 = P1~P5)")]
    public int[] playerLevels = new int[6]; // 0 미사용

    [Tooltip("플레이어 해금 여부 (Index 1~5 = P1~P5)")]
    public bool[] unlockedPlayers = new bool[6]; // 0 미사용

    [Header("Mana Settings")]
    [Tooltip("현재 보유 마나")]
    public int mana = 20;

    [Tooltip("마나 업그레이드 수 (0=20, 1=25 ... 16=100)")]
    public int manaMaxUpgrade = 0;

    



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
        if (rageMode)     // 체크되면 한번 발동
        {
            rageMode = false;  // 자동으로 꺼서 다음에 또 체크하면 다시 발동
            var player = Object.FindFirstObjectByType<Player>();
            if (player != null) player.ActivateRageMode(15f);
        }
    }
    #endif
}
