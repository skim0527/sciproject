using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Village Level")]
    public int villageLevel = 1;

    [Header("Player Levels (Index 1~5 = P1~P5)")]
    public int[] playerLevels = new int[6];     // 0 미사용

    [Header("Unlock States")]
    public bool[] unlockedPlayers = new bool[6]; // 0 미사용

    [Header("Mana")]
    public int mana = 20;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }
}
