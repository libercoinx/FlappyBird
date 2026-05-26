using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Ready,
    Playing,
    GameOver
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState State { get; private set; } = GameState.Ready;
    public int Score { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        State = GameState.Ready;
        Score = 0;

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowReady();
            UIManager.Instance.UpdateScore(Score);
        }
    }

    public void StartGame()
    {
        if (State != GameState.Ready)
        {
            return;
        }

        State = GameState.Playing;
        Score = 0;

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowPlaying(Score);
        }
    }

    public void AddScore()
    {
        if (State != GameState.Playing)
        {
            return;
        }

        Score++;

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateScore(Score);
        }
    }

    public void GameOver()
    {
        if (State == GameState.GameOver)
        {
            return;
        }

        State = GameState.GameOver;

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGameOver(Score);
        }
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
