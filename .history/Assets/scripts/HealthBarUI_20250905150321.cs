using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarUI : MonoBehaviour
{
    [Header("Heart UI")]
    public Image[] hearts;  // h1, h2, h3 드래그
    public int maxHearts = 3;

    [Header("Mana UI")]
    public Slider manaSlider;

    [Header("Level UI")]
    public TextMeshProUGUI levelText;

    [Header("Follow Target")]
    public Transform target;
    public Vector3 worldOffset = new Vector3(0f, 1.2f, 0f);

    // 체력 업데이트 (On/Off)
    public void SetHealth(int current)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < current) hearts[i].enabled = true;
            else hearts[i].enabled = false;
        }
    }

    // 마나 업데이트
    public void SetMana(int current, int max)
    {
        if (!manaSlider) return;
        manaSlider.maxValue = max;
        manaSlider.value = Mathf.Clamp(current, 0, max);
    }

    // 레벨 표시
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

    public void UpdatePlayerLevelText(int playerType, int[] playerLevels)
    {
        if (!levelText) return;

        int level = (playerLevels != null && playerType >= 1 && playerType < playerLevels.Length)
            ? playerLevels[playerType]
            : 1;

        levelText.text = $"Lv {level}";
    }
}
