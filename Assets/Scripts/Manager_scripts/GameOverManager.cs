using UnityEngine;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject restartLevelButton;
    [SerializeField] private GameObject restartGameButton;

    private void Awake()
    {
        gameOverPanel.SetActive(false);
    }

    public void GameOver()
    {
        bool isNormal = TimeManager.Instance.isNormalDifficulty;

        restartLevelButton.SetActive(isNormal);
        restartGameButton.SetActive(!isNormal);

        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }
}