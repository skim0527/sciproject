using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject panel;   // 전체 패널 (비활성화 → 활성화)
    public Button retryButton;
    public Button quitButton;

    void Awake()
    {
        panel.SetActive(false); // 시작 시 숨김

        retryButton.onClick.AddListener(OnRetry);
        quitButton.onClick.AddListener(OnQuit);
    }

    // ✅ GameData 등에서 호출
    public void Show()
    {
        panel.SetActive(true);
        Time.timeScale = 0f; // 게임 멈춤
    }

    void OnRetry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // 현재 씬 다시 로드
    }

    void OnQuit()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu"); // ⚠️ 메인메뉴 씬 이름 맞게 바꿔야 함
    }
}
