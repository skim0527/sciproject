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
    public Vector3 worldOffsetDefault = new Vector3(0f, 1.2f, 0f); 
    public Vector3 worldOffsetP5 = new Vector3(0f, 1.7f, 0f); // P5 전용 (기본보다 높음)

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

        // ✅ 매 프레임 현재 플레이어 타입 확인
        int playerType = Mathf.Clamp(GameData.Instance.selectedPlayerType, 1, 5);

        Vector3 offset = (playerType == 5) ? worldOffsetP5 : worldOffsetDefault;

        // 머리 위에 고정
        transform.position = target.position + offset;

        // UI가 카메라 정면 보게 (2D/3D 둘 다 대응)
        if (Camera.main)
            transform.rotation = Camera.main.transform.rotation;
    }
}
