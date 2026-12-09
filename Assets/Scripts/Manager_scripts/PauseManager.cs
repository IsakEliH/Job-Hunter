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
        LevelIntro intro = FindAnyObjectByType<LevelIntro>();
        Time.timeScale = intro != null && intro.IsPlaying ? 0f : 1f;
        //AudioManager.Instance?.PlayUnPauseMenu();
    }
}
