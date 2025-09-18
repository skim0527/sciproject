using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarUI : MonoBehaviour
{
    [Header("Refs")]
    public Slider healthSlider;
    public Slider manaSlider;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI manaText;
    public TextMeshProUGUI levelText;
    public Transform target;

    [Header("Layout")]
    public Vector3 worldOffsetDefault = new Vector3(0f, 1.2f, 0f);
    public Vector3 worldOffsetP5 = new Vector3(0f, 1.7f, 0f);

    private int cachedType = -1; // 마지막으로 반영한 타입 캐싱

    public void SetHealth(int current, int max)
    {
        if (!healthSlider) return;
        healthSlider.maxValue = max;
        healthSlider.value = Mathf.Clamp(current, 0, max);

        if (healthText) healthText.text = $"{current}/{max}";
    }

    public void SetMana(int current, int max)
    {
        if (!manaSlider) return;
        manaSlider.maxValue = max;
        manaSlider.value = Mathf.Clamp(current, 0, max);

        if (manaText) manaText.text = $"{current}/{max}";
    }

    public void SetLevel(int level)
    {
        if (levelText) levelText.text = $"Lv.{level}";
    }

    void LateUpdate()
    {
        if (!target) return;

        int playerType = Mathf.Clamp(GameData.Instance.selectedPlayerType, 1, 5);

        // 캐싱된 타입과 다르면 오프셋 업데이트
        if (cachedType != playerType)
        {
            cachedType = playerType;
        }

        Vector3 offset = (playerType == 5) ? worldOffsetP5 : worldOffsetDefault;

        transform.position = target.position + offset;

        if (Camera.main)
            transform.rotation = Camera.main.transform.rotation;
    }
    
    public void UpdatePlayerLevelText(int playerType, int[] playerLevels)
    {
        if (!levelText) return;

        // playerType은 1~5, 배열은 1~5 사용 (0은 미사용)
        int level = (playerLevels != null && playerType >= 1 && playerType < playerLevels.Length)
            ? playerLevels[playerType]
            : 1;

        levelText.text = $"Lv {level}";
    }
}
