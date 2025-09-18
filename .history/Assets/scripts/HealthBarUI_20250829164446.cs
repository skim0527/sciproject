using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarUI : MonoBehaviour
{
    [Header("Refs")]
    public Slider healthSlider;
    public Slider manaSlider;
    public TextMeshProUGUI healthText;      // HP 숫자 표시
    public TextMeshProUGUI manaText;        // Mana 숫자 표시
    public TextMeshProUGUI levelText;       // Lv. 표시 (적 전용)
    public Transform target;

    [Header("Layout")]
    public Vector3 worldOffset = new Vector3(0f, 1.2f, 0f); // 기본 머리 위 위치

    private bool offsetAdjusted = false; // 중복 적용 방지용

    // ✅ HP 갱신
    public void SetHealth(int current, int max)
    {
        if (!healthSlider) return;
        healthSlider.maxValue = max;
        healthSlider.value = Mathf.Clamp(current, 0, max);

        if (healthText) healthText.text = $"{current}/{max}";
    }

    // ✅ Mana 갱신
    public void SetMana(int current, int max)
    {
        if (!manaSlider) return;
        manaSlider.maxValue = max;
        manaSlider.value = Mathf.Clamp(current, 0, max);

        if (manaText) manaText.text = $"{current}/{max}";
    }

    // ✅ Level 텍스트 (적 전용)
    public void SetLevel(int level)
    {
        if (levelText) levelText.text = $"Lv.{level}";
    }

    void LateUpdate()
    {
        if (!target) return;

        // ✅ P5일 때만 HP/마나바 위치 높이 보정
        if (!offsetAdjusted)
        {
            int playerType = Mathf.Clamp(GameData.Instance.selectedPlayerType, 1, 5);
            if (playerType == 5) // Player5
            {
                worldOffset += new Vector3(0f, 0.5f, 0f); // Y값 +0.5f (원하는 값으로 조절)
            }
            offsetAdjusted = true;
        }

        // 머리 위에 고정
        transform.position = target.position + worldOffset;

        // UI가 카메라 정면 보게 (2D/3D 둘 다 대응)
        if (Camera.main)
            transform.rotation = Camera.main.transform.rotation;
    }
}
