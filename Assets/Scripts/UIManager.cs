using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Auto Bind")]
    public bool autoBindByName = true;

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
        TryAutoBind();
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
        TryAutoBind();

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

    private void TryAutoBind()
    {
        if (!autoBindByName)
        {
            return;
        }

        if (readyPanel == null)
        {
            readyPanel = FindInScene("ReadyPanel");
        }

        if (playingPanel == null)
        {
            playingPanel = FindInScene("PlayingPanel");
        }

        if (gameOverPanel == null)
        {
            gameOverPanel = FindInScene("GameOverPanel");
            if (gameOverPanel == null)
            {
                gameOverPanel = FindInScene("GameoverPanel");
            }
        }
    }

    private GameObject FindInScene(string targetName)
    {
        GameObject[] roots = gameObject.scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            Transform found = FindChildRecursive(roots[i].transform, targetName);
            if (found != null)
            {
                return found.gameObject;
            }
        }

        return null;
    }

    private Transform FindChildRecursive(Transform root, string targetName)
    {
        if (root.name == targetName)
        {
            return root;
        }

        for (int i = 0; i < root.childCount; i++)
        {
            Transform found = FindChildRecursive(root.GetChild(i), targetName);
            if (found != null)
            {
                return found;
            }
        }

        return null;
    }
}
