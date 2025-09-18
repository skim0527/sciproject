using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyHUDUI : MonoBehaviour
{
    [Header("UI Refs")]
    public Slider hpSlider;
    public TextMeshProUGUI levelText;

    private int maxHp;

    public void Init(int level, int maxHp, int atk)
    {
        this.maxHp = maxHp;

        if (hpSlider)
        {
            hpSlider.minValue = 0;
            hpSlider.maxValue = maxHp;
            hpSlider.value = maxHp;
        }

        if (levelText)
            levelText.text = $"Lv {level}";
    }

    public void UpdateHP(int currentHp)
    {
        if (hpSlider)
            hpSlider.value = Mathf.Clamp(currentHp, 0, maxHp);
    }
}
