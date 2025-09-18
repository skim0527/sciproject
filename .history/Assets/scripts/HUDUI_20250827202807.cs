using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDUI : MonoBehaviour
{
    [Header("Refs")]
    public TextMeshProUGUI playerInfoText; // P타입, 레벨, 공격력 표시
    public Slider hpSlider;                // HP 게이지
    public Slider manaSlider;              // 마나 게이지

    void Awake()
    {
        if (hpSlider)
        {
            hpSlider.minValue = 0;
            hpSlider.maxValue = 1; // ✅ HP는 비율(0~1)로 표시
        }

        if (manaSlider)
        {
            manaSlider.minValue = 0;
            manaSlider.maxValue = StatsManager.GetManaMax(
                GameData.Instance != null ? GameData.Instance.manaMaxUpgrade : 0
            );
        }
    }

    /// <summary>
    /// 플레이어 정보 텍스트 갱신 (타입, 레벨, 공격력)
    /// </summary>
    public void UpdatePlayerInfo(int type, int level, int attack)
    {
        if (playerInfoText)
            playerInfoText.text = $"P{type}  Lv.{level}  Atk:{attack}";
    }

    /// <summary>
    /// HP 게이지 갱신
    /// </summary>
    public void UpdateHP(int current, int max)
    {
        if (!hpSlider) return;
        hpSlider.value = max > 0 ? (float)current / max : 0;
    }

    /// <summary>
    /// 마나 게이지 갱신
    /// </summary>
    public void UpdateMana(int current, int max)
    {
        if (!manaSlider) return;

        // 🟢 필요 시 maxValue 갱신 (업그레이드 반영)
        if (manaSlider.maxValue != max) manaSlider.maxValue = max;

        manaSlider.value = Mathf.Clamp(current, 0, max);
    }
}
