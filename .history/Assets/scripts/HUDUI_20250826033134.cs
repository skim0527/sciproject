using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDUI : MonoBehaviour
{
    [Header("Refs")]
    public TextMeshProUGUI playerInfoText;
    public Slider hpSlider;
    public Slider manaSlider;

    void Awake()
    {
        if (hpSlider)
        {
            hpSlider.minValue = 0;
            hpSlider.maxValue = 1; // 비율로 표시
        }
        if (manaSlider)
        {
            manaSlider.minValue = 0;
            manaSlider.maxValue = 20; // 기본 20, 나중에 100으로 바꿀 수 있음
        }
    }

    public void UpdatePlayerInfo(int type, int level, int attack)
    {
        if (playerInfoText)
            playerInfoText.text = $"P{type} Lv.{level} Atk:{attack}";
    }

    public void UpdateHP(int current, int max)
    {
        if (hpSlider)
            hpSlider.value = max > 0 ? (float)current / max : 0;
    }

    public void UpdateMana(int current, int max = 20)
    {
        if (!manaSlider) return;
        if (manaSlider.maxValue != max) manaSlider.maxValue = max;
        manaSlider.value = Mathf.Clamp(current, 0, max);
    }
}
