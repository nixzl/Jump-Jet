using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOva : MonoBehaviour
{
    [Header("Game Over UI (Optional - GameOver Scene)")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private GameObject newBestBadge;
    [SerializeField] private bool enableKeyboardShortcuts = false;

    private void Start()
    {
        Time.timeScale = 1f;

        int lastScore = GameManager.GetLastScore();
        int highScore = GameManager.GetHighScore();
        bool isNewBest = GameManager.WasNewHighScore();

        if (scoreText != null)
        {
            scoreText.text = $"SCORE: {lastScore}";
        }

        if (highScoreText != null)
        {
            highScoreText.text = $"BEST: {highScore}";
        }

        if (newBestBadge != null)
        {
            newBestBadge.SetActive(isNewBest);
        }
    }

    private void Update()
    {
        if (!enableKeyboardShortcuts) return;

        if (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            RestartGame();
        }
        else if (Input.GetKeyDown(KeyCode.Escape))
        {
            MainMenu();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameManager.TriggerGameOver();
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(GameManager.GameplaySceneIndex);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(GameManager.MainMenuSceneIndex);
    }
}
