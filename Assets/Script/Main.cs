using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Main : MonoBehaviour
{
    [SerializeField] private TMP_Text highScoreText;

    private void Start()
    {
        Time.timeScale = 1f;
        if (highScoreText != null)
        {
            highScoreText.text = $"BEST: {GameManager.GetHighScore()}";
        }
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(GameManager.GameplaySceneIndex);
    }

    public void QuitGame()
    {
        Debug.Log("Quit!");
        Application.Quit();
    }
}
