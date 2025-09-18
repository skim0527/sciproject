using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarUI : MonoBehaviour
{
    public Slider healthSlider;
    public TextMeshProUGUI levelText; // Enemy만 씀 (Player는 null 가능)

    public void SetHealth(int current, int max)
    {
        healthSlider.value = (float)current / max;
    }

    public void SetLevel(int level)
    {
        if (levelText != null)
            levelText.text = "Lv." + level;
    }
}
