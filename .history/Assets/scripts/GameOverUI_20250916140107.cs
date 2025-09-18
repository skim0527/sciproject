using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject panel;
    public Button retryButton;
    public Button quitButton;

    [Header("Score Texts")]
    public TMP_Text cleanScoreText;   // SCORE
    public TMP_Text o2ScoreText;      // O2

    void Awake()
    {
        panel.SetActive(false); // 시작 시 꺼두기
        retryButton.onClick.AddListener(OnRetry);
        quitButton.onClick.AddListener(OnQuit);
    }

    public void Show()
    {
        panel.SetActive(true);

        // ✅ 점수 가져오기
        int clean = GameData.Instance.GetCleanScore();
        int o2 = GameData.Instance.GetO2Score();

        if (cleanScoreText != null)
            cleanScoreText.text = $"SCORE: {clean}";
        if (o2ScoreText != null)
            o2ScoreText.text = $"O2: {o2}";
    }

    void OnRetry()
    {
        Time.timeScale = 1f; // 혹시 멈춰있으면 복원
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void OnQuit()
    {
        Application.Quit();
    }
}
