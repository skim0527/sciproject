using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class RageUIController : MonoBehaviour
{
    [Header("UI")]
    public Slider rageSlider;
    public Button rageButton;

    private int killsForRage = 10; // 10킬로 풀게이지
    private int currentKills = 0;
    private bool isRaging = false;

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
        if (isRaging) return; // Rage 중엔 쌓이지 않음

        currentKills++;
        rageSlider.value = currentKills;

        if (currentKills >= killsForRage)
        {
            rageButton.interactable = true; // 버튼 활성화
        }
    }

    private void OnRageButtonClick()
    {
        if (currentKills >= killsForRage && !isRaging)
        {
            StartCoroutine(RageRoutine());
        }
    }

    private IEnumerator RageRoutine()
    {
        isRaging = true;
        rageButton.interactable = false;

        // ✅ Rage 발동
        GameData.Instance.ActivateRageMode(GameData.Instance.rageDuration);

        float duration = GameData.Instance.rageDuration;
        float t = duration;
        rageSlider.maxValue = duration;
        rageSlider.value = duration;

        while (t > 0f)
        {
            t -= Time.deltaTime;
            rageSlider.value = t;
            yield return null;
        }

        // Rage 끝 → 초기화
        isRaging = false;
        rageSlider.maxValue = killsForRage;
        rageSlider.value = 0;
        currentKills = 0;
    }
}
