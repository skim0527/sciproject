using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class RageUIController : MonoBehaviour
{
    [Header("UI")]
    public Slider rageSlider;   // Fill 영역이 있는 Slider
    public Button rageButton;   // 버튼 (클릭시 Rage 발동)

    [Header("Colors")]
    public Color normalColor = new Color(0f, 1f, 1f); // 기본 (Kill 게이지, 청록색)

    private Image fillImage;
    private Outline outlineEffect;

    private int killCount = 0;
    private int killsToActivate = 10;

    private Coroutine outlinePulseCoroutine;

    void Start()
    {
        rageSlider.interactable = false;
        var nav = new Navigation { mode = Navigation.Mode.None };
        rageSlider.navigation = nav;
        // Fill 이미지 캐싱
        fillImage = rageSlider.fillRect.GetComponent<Image>();

        // Outline 자동 추가
        outlineEffect = fillImage.gameObject.AddComponent<Outline>();
        outlineEffect.effectColor = new Color(1f, 1f, 1f, 0f); // 시작은 안보이게
        outlineEffect.effectDistance = new Vector2(2f, -2f);

        rageSlider.maxValue = killsToActivate;
        rageSlider.value = 0;

        rageButton.interactable = false;
        rageButton.onClick.AddListener(OnRageButtonPressed);

        UpdateFillColor(normalColor);
    }

    // ✅ 적 처치 시 호출
    public void AddKill()
    {
        killCount++;
        rageSlider.value = killCount;

        if (killCount >= killsToActivate)
        {
            rageButton.interactable = true;
            // 빛나는 효과 시작
            if (outlinePulseCoroutine == null)
                outlinePulseCoroutine = StartCoroutine(FillPulse());
        }
    }

    // ✅ Rage 버튼 눌렀을 때
    void OnRageButtonPressed()
    {
        if (!rageButton.interactable) return;

        // Rage 모드 시작 → Player에 적용
        GameData.Instance.ActivateRageMode(GameData.Instance.rageDuration);

        // UI 전환 시작
        StartCoroutine(RageRoutine());
    }
    IEnumerator RageRoutine()
    {
        rageButton.interactable = false;
        StopOutlinePulse();

        // Rage 게이지 시작
        killCount = 0;
        rageSlider.maxValue = GameData.Instance.rageDuration;
        rageSlider.value = rageSlider.maxValue;

        float endTime = Time.time + GameData.Instance.rageDuration;
        while (Time.time < endTime)
        {
            rageSlider.value = endTime - Time.time;
            yield return null;
        }

        // Rage 끝 → 다시 Kill 게이지로 복귀
        killCount = 0;
        rageSlider.maxValue = killsToActivate;
        rageSlider.value = 0;
        UpdateFillColor(normalColor);
        StopOutlinePulse();
    }

    // ✅ Fill 색상 변경
    void UpdateFillColor(Color c)
    {
        if (fillImage != null)
            fillImage.color = c;
    }

    // ✅ Outline 빛나는 효과 코루틴
    IEnumerator FillPulse()
    {
        float t = 0f;
        while (true)
        {
            t += Time.deltaTime * 2f;
            float alpha = (Mathf.Sin(t) + 1f) / 2f; // 0~1 반복

            // 원래 색깔에서 더 밝게 번쩍이게
            Color baseColor = normalColor;
            Color glowColor = Color.white; // 빛날 때는 흰색 섞기
            fillImage.color = Color.Lerp(baseColor, glowColor, alpha * 0.8f);

            yield return null;
        }
    }

    void StopOutlinePulse()
    {
        if (outlinePulseCoroutine != null)
        {
            StopCoroutine(outlinePulseCoroutine);
            outlinePulseCoroutine = null;
        }

        if (outlineEffect != null)
        {
            outlineEffect.effectColor = new Color(1f, 1f, 1f, 0f); // 숨김
        }
    }
    public void ResetRageUI()
    {
        killCount = 0;
        rageSlider.maxValue = killsToActivate;
        rageSlider.value = 0;
        rageButton.interactable = false;
        StopOutlinePulse();
        UpdateFillColor(normalColor);
    }
    }
