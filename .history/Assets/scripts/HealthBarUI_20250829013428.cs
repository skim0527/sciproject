using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarUI : MonoBehaviour
{
    [Header("Refs")]
    public Slider healthSlider;             // HP 게이지 (0~1 비율)
    public Slider manaSlider;               // Mana 게이지 (0~1 비율)
    public TextMeshProUGUI levelText;       // Lv. 표시 (적 전용)
    public Transform target;                // 따라갈 대상(Enemy/Player transform)

    [Header("Layout")]
    public Vector3 worldOffset = new Vector3(0f, 1.2f, 0f); // 머리 위 위치

    // ✅ HP 세팅
    public void SetHealth(int current, int max)
    {
        if (!healthSlider) return;
        healthSlider.value = max <= 0 ? 0f : (float)current / max;
    }

    // ✅ Mana 세팅
    public void SetMana(int current, int max)
    {
        if (!manaSlider) return;
        manaSlider.value = max <= 0 ? 0f : (float)current / max;
    }

    // ✅ Level 텍스트 (적 전용)
    public void SetLevel(int level)
    {
        if (levelText) levelText.text = $"Lv.{level}";
    }

    void LateUpdate()
    {
        if (!target) return;

        // 머리 위에 고정
        transform.position = target.position + worldOffset;

        // UI가 카메라 정면 보게
        if (Camera.main)
            transform.rotation = Camera.main.transform.rotation;
    }
}
