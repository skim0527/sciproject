using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Village Settings")]
    [Tooltip("마을 레벨 (적 강함 결정)")]
    public int villageLevel = 1;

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
    public void ActivateRageMode()
    {
        var player = FindObjectOfType<Player>();
        if (player != null)
            player.ActivateRageMode(15f); // 15초 분노 모드
    }
    
    public void ToggleRageMode()
    {
        if (rageMode) {
            var player = FindObjectOfType<Player>();
            if (player != null) player.ActivateRageMode(15f);
        }
    }
}
