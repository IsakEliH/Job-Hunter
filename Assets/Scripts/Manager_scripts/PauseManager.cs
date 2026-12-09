using UnityEngine;

public class PauseManager : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenuPanel;
    void Awake()
    {
        pauseMenuPanel.SetActive(false);
    }
    public void PauseGame()
    {
        pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f;
        AudioManager.Instance?.PlayOpenMenu();
    }
    public void ResumeGame()
    {
        pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f;
        // AudioManager.Instance?.PlayUnPauseMenu();
    }
}
