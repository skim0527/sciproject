using UnityEngine;
using UnityEngine.UI;

public class RageButtonUI : MonoBehaviour
{
    public Button rageButton;

    void Update()
    {
        if (!GameData.Instance) return;

        // 분노 가능 → 버튼 표시
        rageButton.gameObject.SetActive(GameData.Instance.rageReady);

        // 버튼 클릭 → 분노 발동
        rageButton.onClick.RemoveAllListeners();
        rageButton.onClick.AddListener(() =>
        {
            GameData.Instance.ActivateRageMode(GameData.Instance.rageDuration);
        });
    }
}
