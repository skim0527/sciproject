using UnityEngine;
using UnityEngine.UI;
#if TMP_PRESENT
using TMPro;
#endif

public class ScoreUI : MonoBehaviour
{
#if TMP_PRESENT
    public TMP_Text tmp;
#endif
    public Text uText;

    private int lastScore = -1;

    void Reset()
    {
#if TMP_PRESENT
        tmp = GetComponent<TMP_Text>();
#endif
        uText = GetComponent<Text>();
    }

    void Update()
    {
        if (GameData.Instance == null) return;
        int s = GameData.Instance.score;
        if (s == lastScore) return;
        lastScore = s;

#if TMP_PRESENT
        if (tmp) tmp.text = s.ToString();
#endif
        if (uText) uText.text = s.ToString();
    }
}
