using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private GameObject settingsPanelUI;

    public void Start()
    {
        pauseMenuUI.SetActive(false);
        settingsPanelUI.SetActive(false);
    }

    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Main Menu");
    }

    public void SettingsPanel()
    {
        settingsPanelUI.SetActive(true);
        pauseMenuUI.SetActive(false);
    }

    public void OpenSettingsPanel()
    {
        settingsPanelUI.SetActive(true);
        pauseMenuUI.SetActive(false);
    }

    public void CloseSettingsPanel()
    {
        settingsPanelUI.SetActive(false);
        pauseMenuUI.SetActive(true);
    }
    
}
