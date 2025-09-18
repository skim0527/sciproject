using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class RageUIController : MonoBehaviour
{
    [Header("UI")]
    public Slider rageSlider;
    public Image fillImage;

    [Header("Colors")]
    public Color killGaugeColor = new Color(0f, 1f, 1f);   // #00FFFF
    public Color rageGaugeColor = new Color(1f, 0.31f, 0f); // #FF4F00

    [Header("Settings")]
    public int killsRequired = 10;
    public float rageDuration = 15f;

    private int currentKills = 0;
    private bool rageActive = false;

    void Start()
    {
        ResetKillGauge();
    }

    public void OnKill()
    {
        if (rageActive) return;

        currentKills++;
        rageSlider.value = (float)currentKills / killsRequired;

        if (currentKills >= killsRequired)
        {
            // 게이지 다 참 → 버튼 클릭 가능
            // UI 버튼 연결해서 ActivateRage() 호출하도록!
        }
    }

    public void ActivateRage()
    {
        if (rageActive || currentKills < killsRequired) return;
        StartCoroutine(RageRoutine());
    }

    private IEnumerator RageRoutine()
    {
        rageActive = true;
        rageSlider.value = 1f;
        fillImage.color = rageGaugeColor;

        float t = rageDuration;
        while (t > 0f)
        {
            t -= Time.deltaTime;
            rageSlider.value = t / rageDuration;
            yield return null;
        }

        ResetKillGauge();
    }

    private void ResetKillGauge()
    {
        rageActive = false;
        currentKills = 0;
        rageSlider.value = 0f;
        fillImage.color = killGaugeColor;
    }
}
