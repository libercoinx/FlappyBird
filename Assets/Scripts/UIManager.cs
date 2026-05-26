using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Panels")]
    public GameObject readyPanel;
    public GameObject playingPanel;
    public GameObject gameOverPanel;

    [Header("Score Text (assign either TMP or Legacy Text)")]
    public TMP_Text scoreTextTMP;
    public TMP_Text finalScoreTextTMP;
    public Text scoreTextLegacy;
    public Text finalScoreTextLegacy;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        ShowReady();
    }

    public void ShowReady()
    {
        SetPanelStates(true, false, false);
    }

    public void ShowPlaying(int score)
    {
        SetPanelStates(false, true, false);
        UpdateScore(score);
    }

    public void UpdateScore(int score)
    {
        string value = score.ToString();

        if (scoreTextTMP != null)
        {
            scoreTextTMP.text = value;
        }

        if (scoreTextLegacy != null)
        {
            scoreTextLegacy.text = value;
        }
    }

    public void ShowGameOver(int score)
    {
        SetPanelStates(false, false, true);

        string value = "Score: " + score;

        if (finalScoreTextTMP != null)
        {
            finalScoreTextTMP.text = value;
        }

        if (finalScoreTextLegacy != null)
        {
            finalScoreTextLegacy.text = value;
        }
    }

    private void SetPanelStates(bool readyActive, bool playingActive, bool gameOverActive)
    {
        if (readyPanel != null)
        {
            readyPanel.SetActive(readyActive);
        }

        if (playingPanel != null)
        {
            playingPanel.SetActive(playingActive);
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(gameOverActive);
        }
    }
}
