using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Village Level")]
    public int villageLevel = 1;

    [Header("Player Data")]
    public int[] playerLevels = new int[5]; // P1~P5 각각 레벨 (1~3)
    public bool[] unlockedPlayers = new bool[5]; // 해금 여부
    public int mana = 20;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }
}
