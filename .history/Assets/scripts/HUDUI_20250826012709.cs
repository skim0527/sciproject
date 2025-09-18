using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDUI : MonoBehaviour
{
    [Header("Refs")]
    public TextMeshProUGUI playerInfoText; // "P1 Lv.2 Atk:3"
    public Slider manaSlider;              // 0~20

    void Awake()
    {
        if (manaSlider)
        {
            manaSlider.minValue = 0;
            manaSlider.maxValue = 20;
        }
    }

    public void UpdatePlayerInfo(int type, int level, int attack)
    {
        if (playerInfoText)
            playerInfoText.text = $"P{type} Lv.{level}  Atk:{attack}";
    }

    public void UpdateMana(int current)
    {
        if (manaSlider)
            manaSlider.value = Mathf.Clamp(current, 0, 20);
    }
}
