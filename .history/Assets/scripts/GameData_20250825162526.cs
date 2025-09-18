using UnityEngine;
using System.Collections.Generic;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Player Data")]
    public int playerLevel = 1;  // 마을에서 연동될 최종 레벨

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 씬 넘어가도 안 없어짐
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
