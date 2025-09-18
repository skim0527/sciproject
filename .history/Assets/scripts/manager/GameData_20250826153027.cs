using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Village Level")]
    public int villageLevel = 1;   // 적 스케일링

    [Header("Player Levels (Index 1~5 = P1~P5)")]
    public int[] playerLevels = new int[6];     

    [Header("Unlock States")]
    public bool[] unlockedPlayers = new bool[6]; 

    [Header("Mana")]
    public int mana = 20;           // 현재 마나
    public int manaMaxUpgrade = 0;  // 0=20, 1=25, 2=30 ... 16=100

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }
}
