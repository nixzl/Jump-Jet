using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public const string HighScoreKey = "HighScore";
    public const string LastScoreKey = "LastScore";
    public const string IsNewHighScoreKey = "IsNewHighScore";

    public const int MainMenuSceneIndex = 0;
    public const int GameplaySceneIndex = 1;
    public const int GameOverSceneIndex = 2;

    public static GameManager Instance { get; private set; }

    [Header("References")]
    public Transform player;
    public Camera mainCamera;
    public TMP_Text scoreText;
    public TMP_Text highScoreText;

    [Header("Scoring")]
    public float scorePerUnit = 10f;

    [Header("Fall Death")]
    public float fallMargin = 1.4f;

    private float startY;
    private float highestPlayerY;
    private int currentScore;
    private int displayedScore = -1;
    private int highScore;
    private int displayedHighScore = -1;
    private bool isGameOver = false;

    public int CurrentScore => currentScore;
    public int HighScore => highScore;
    public bool IsGameOver => isGameOver;

    public static int GetHighScore() => PlayerPrefs.GetInt(HighScoreKey, 0);
    public static int GetLastScore() => PlayerPrefs.GetInt(LastScoreKey, 0);
    public static bool WasNewHighScore() => PlayerPrefs.GetInt(IsNewHighScoreKey, 0) == 1;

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
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        startY = player != null ? player.position.y : 0f;
        highestPlayerY = startY;
        currentScore = 0;
        highScore = GetHighScore();
        PlayerPrefs.SetInt(IsNewHighScoreKey, 0);

        RefreshScoreUI(true);
    }

    private void Update()
    {
        if (isGameOver || player == null) return;

        if (player.position.y > highestPlayerY)
        {
            highestPlayerY = player.position.y;
            int computedScore = Mathf.FloorToInt((highestPlayerY - startY) * scorePerUnit);
            if (computedScore > currentScore)
            {
                currentScore = computedScore;
                if (currentScore > highScore)
                {
                    highScore = currentScore;
                }
                RefreshScoreUI(false);
            }
        }

        if (mainCamera != null)
        {
            float halfHeight = mainCamera.orthographic ? mainCamera.orthographicSize : 5f;
            float deathY = mainCamera.transform.position.y - halfHeight - fallMargin;
            if (player.position.y < deathY)
            {
                EndGame();
            }
        }
    }

    private void RefreshScoreUI(bool force)
    {
        if (scoreText != null && (force || displayedScore != currentScore))
        {
            displayedScore = currentScore;
            scoreText.text = $"SCORE: {currentScore}";
        }

        if (highScoreText != null && (force || displayedHighScore != highScore))
        {
            displayedHighScore = highScore;
            highScoreText.text = $"BEST: {highScore}";
        }
    }

    public void EndGame()
    {
        if (isGameOver) return;
        isGameOver = true;

        int savedBest = GetHighScore();
        bool isNewBest = currentScore > savedBest;

        PlayerPrefs.SetInt(LastScoreKey, currentScore);
        PlayerPrefs.SetInt(IsNewHighScoreKey, isNewBest ? 1 : 0);
        if (isNewBest)
        {
            PlayerPrefs.SetInt(HighScoreKey, currentScore);
        }
        PlayerPrefs.Save();

        SceneManager.LoadScene(GameOverSceneIndex);
    }

    public static void TriggerGameOver()
    {
        if (Instance != null)
        {
            Instance.EndGame();
        }
        else
        {
            SceneManager.LoadScene(GameOverSceneIndex);
        }
    }
}
