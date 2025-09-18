using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class RageUIController : MonoBehaviour
{
    [Header("UI")]
    public Slider rageSlider;       // 게이지 슬라이더
    public Button rageButton;       // 버튼 (클릭 시 Rage 발동)
    public Image fillImage;         // Slider → Fill 이미지

    [Header("Colors")]
    public Color killBarColor = new Color(0f, 1f, 1f); // 하늘색 (#00FFFF)
    public Color rageBarColor = new Color(1f, 0.31f, 0f); // 주황색 (#FF4F00)

    private int killCount = 0;
    private int killsNeeded = 10;
    private bool isRageActive = false;
    private float rageDuration = 15f;

    void Start()
    {
        rageSlider.maxValue = killsNeeded;
        rageSlider.value = 0;
        rageButton.interactable = false;
        fillImage.color = killBarColor;

        rageButton.onClick.AddListener(OnRageButtonPressed);
    }

    public void AddKill()
    {
        if (isRageActive) return; // Rage 중일 땐 카운트 안함

        killCount++;
        rageSlider.value = killCount;

        if (killCount >= killsNeeded)
        {
            rageButton.interactable = true;
            // 특별 이미지/아이콘으로 Fill 색을 강조 (ex: 더 밝은 하늘색 or 테두리)
            fillImage.color = killBarColor * 1.2f; 
        }
    }

    void OnRageButtonPressed()
    {
        if (killCount < killsNeeded) return;

        // Rage 시작
        StartCoroutine(RageRoutine());
    }

    IEnumerator RageRoutine()
    {
        isRageActive = true;
        rageButton.interactable = false;

        // 레이지바 색 변경
        fillImage.color = rageBarColor;
        rageSlider.maxValue = rageDuration;
        rageSlider.value = rageDuration;

        float timer = rageDuration;
        while (timer > 0f)
        {
            timer -= Time.deltaTime;
            rageSlider.value = timer;
            yield return null;
        }

        // 복귀: 다시 처치바
        isRageActive = false;
        killCount = 0;
        rageSlider.maxValue = killsNeeded;
        rageSlider.value = 0;
        fillImage.color = killBarColor;
    }
}
