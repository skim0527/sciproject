using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarUI : MonoBehaviour
{
    [Header("Refs")]
    public Slider healthSlider;             // 0~1 비율
    public TextMeshProUGUI levelText;       // 적 전용, 플레이어는 비워도 됨
    public Transform target;                // 따라갈 대상(Enemy/Player transform)

    [Header("Layout")]
    public Vector3 worldOffset = new Vector3(0f, 1.2f, 0f); // 머리 위

    public void SetHealth(int current, int max)
    {
        if (!healthSlider) return;
        healthSlider.value = max <= 0 ? 0f : (float)current / max;
    }

    public void SetLevel(int level)
    {
        if (levelText) levelText.text = $"Lv.{level}";
    }

    void LateUpdate()
    {
        if (!target) return;
        // 머리 위 위치 고정
        transform.position = target.position + worldOffset;

        // 2D라도 UI가 카메라를 바라보면 깔끔함(오쏘 그래도 OK)
        if (Camera.main)
            transform.rotation = Camera.main.transform.rotation;
    }
}
