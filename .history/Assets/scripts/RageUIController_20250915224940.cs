using UnityEngine;
using UnityEngine.UI;

public class RageUIController : MonoBehaviour
{
    [Header("UI")]
    public Slider rageSlider;
    public Button rageButton;

    private int killsForRage = 10; // 10킬로 풀게이지
    private int currentKills = 0;

    void Start()
    {
        rageSlider.minValue = 0;
        rageSlider.maxValue = killsForRage;
        rageSlider.value = 0;

        rageButton.interactable = false;
        rageButton.onClick.AddListener(OnRageButtonClick);
    }

    // GameData에서 호출
    public void AddKill()
    {
        currentKills++;
        rageSlider.value = currentKills;

        if (currentKills >= killsForRage)
        {
            rageButton.interactable = true; // 버튼 활성화
        }
    }

    private void OnRageButtonClick()
    {
        if (currentKills >= killsForRage)
        {
            // ✅ GameData에 Rage 발동 요청
            GameData.Instance.ActivateRageMode(GameData.Instance.rageDuration);

            // 게이지 리셋
            currentKills = 0;
            rageSlider.value = 0;
            rageButton.interactable = false;
        }
    }
}
