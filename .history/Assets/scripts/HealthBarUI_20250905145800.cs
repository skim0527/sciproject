using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarUI : MonoBehaviour
{
    [Header("Heart UI")]
    public Image[] hearts;           // Heart1~3
    public Sprite fullHeart;         // 빨간 하트
    public Sprite emptyHeart;        // 빈 하트

    [Header("Mana UI")]
    public Slider manaSlider;

    [Header("Level UI")]
    public TextMeshProUGUI levelText;

    [Header("Follow Target")]
    public Transform target;
    public Vector3 worldOffset = new Vector3(0f, 1.2f, 0f);

    // 체력 하트 갱신
    public void SetHealth(int current, int max)
    {
        if (hearts == null || hearts.Length == 0) return;

        // 항상 hearts.Length(3개)까지만 반영
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < current) hearts[i].sprite = fullHeart;
            else hearts[i].sprite = emptyHeart;
        }
    }

    // 마나 갱신
    public void SetMana(int current, int max)
    {
        if (!manaSlider) return;
        manaSlider.maxValue = max;
        manaSlider.value = Mathf.Clamp(current, 0, max);
    }

    // 레벨 텍스트 직접 세팅
    public void SetLevel(int level)
    {
        if (levelText) levelText.text = $"Lv.{level}";
    }

    // GameData 기반 레벨 텍스트 업데이트
    public void UpdatePlayerLevelText(int playerType, int[] playerLevels)
    {
        if (!levelText) return;

        // playerType은 1~5, 배열은 1~5 사용 (0은 미사용)
        int level = (playerLevels != null && playerType >= 1 && playerType < playerLevels.Length)
            ? playerLevels[playerType]
            : 1;

        levelText.text = $"Lv {level}";
    }

    // UI가 플레이어 머리 위를 따라다니게
    void LateUpdate()
    {
        if (!target) return;

        Vector3 screenPos = Camera.main.WorldToScreenPoint(target.position + worldOffset);
        transform.position = screenPos;
    }
}
