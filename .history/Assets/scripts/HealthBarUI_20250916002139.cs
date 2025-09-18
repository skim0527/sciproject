using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarUI : MonoBehaviour
{
    [Header("Heart UI")]
    public Image[] hearts;           // Heart1~3

    // 체력 하트 갱신
    public void SetHealth(int current)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < current)
                hearts[hearts.Length - 1 - i].enabled = true;
            else
                hearts[hearts.Length - 1 - i].enabled = false;
        }
    }
}
