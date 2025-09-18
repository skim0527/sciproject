using UnityEngine;
using UnityEngine.UI;

public class SliderTicks : MonoBehaviour
{
    [Header("Refs")]
    public Slider slider;                 // 대상 슬라이더
    public RectTransform tickPrefab;      // 눈금 프리팹 (세로줄)

    [Header("Settings")]
    public int divisions = 5;             // ✅ 항상 5등분

    void Start()
    {
        if (!slider || !tickPrefab) return;

        // Slider의 전체 너비
        float width = slider.GetComponent<RectTransform>().rect.width;

        // Fill 영역의 부모 (Background) 밑에 배치
        RectTransform parent = slider.fillRect.parent as RectTransform;

        // 분할 개수 -1 만큼 눈금 생성
        for (int i = 1; i < divisions; i++)
        {
            var tick = Instantiate(tickPrefab, parent);
            tick.localScale = Vector3.one;

            // x 좌표 계산
            float x = (width / divisions) * i - (width / 2);
            tick.anchoredPosition = new Vector2(x, 0);
        }
    }
}
