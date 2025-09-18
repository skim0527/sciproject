using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyHUDUI : MonoBehaviour
{
    [Header("UI Refs")]
    public Slider hpSlider;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI attackText;

    public void Init(int level, int maxHp, int atk)
    {
        if (hpSlider != null)
        {
            hpSlider.minValue = 0;
            hpSlider.maxValue = maxHp;
            hpSlider.value = maxHp;
        }

        if (levelText != null)
            levelText.text = $"Lv.{level}";

        if (attackText != null)
            attackText.text = $"ATK {atk}";
    }

    public void UpdateHP(int currentHp)
    {
        if (hpSlider != null)
            hpSlider.value = currentHp;
    }
}
