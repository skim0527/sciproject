using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarUI : MonoBehaviour
{
    [Header("Hearts UI")]
    public Image[] hearts;           // Heart1~3
    public Sprite fullHeart;
    public Sprite emptyHeart;

    [Header("Mana UI")]
    public Slider manaSlider;
    public TextMeshProUGUI levelText;

    [Header("Follow Target")]
    public Transform target;
    public Vector3 worldOffset = new Vector3(0f, 1.2f, 0f);

    public void SetHealth(int current, int max)
    {
        if (hearts == null || hearts.Length == 0) return;

        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < current) hearts[i].sprite = fullHeart;
            else hearts[i].sprite = emptyHeart;
        }
    }

    public void SetMana(int current, int max)
    {
        if (!manaSlider) return;
        manaSlider.maxValue = max;
        manaSlider.value = Mathf.Clamp(current, 0, max);
    }

    public void SetLevel(int level)
    {
        if (levelText) levelText.text = $"Lv.{level}";
    }

    void LateUpdate()
    {
        if (!target) return;

        Vector3 screenPos = Camera.main.WorldToScreenPoint(target.position + worldOffset);
        transform.position = screenPos;
    }
}
