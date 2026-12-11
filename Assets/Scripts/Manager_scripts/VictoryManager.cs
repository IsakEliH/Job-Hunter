using UnityEngine;
using TMPro;

public class VictoryManager : MonoBehaviour
{
    [SerializeField] private UIManager uiManager;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private TMP_Text difficultyText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text bestTimeText;
    [SerializeField] private TMP_Text caughtCounterText;
    void Awake()
    {
        victoryPanel.SetActive(false);
    }
    public void Victory()
    {
        victoryPanel.SetActive(true);
        Time.timeScale = 0f;
        ShowStats();
        TimeManager.Instance.caughtCount = 0; // Reset the caught count after showing stats
    }

    public void ShowStats()
    {
        string difficulty = TimeManager.Instance.isNormalDifficulty ? "Hard" : "Hardcore";
        difficultyText.text = $"Difficulty: {difficulty}";
        timeText.text = $"Your Time: {TimeManager.Instance.getFormattedTime()}";
        bestTimeText.text = $"Best time: {uiManager.GetFormattedBestTime()}";
        caughtCounterText.text = $"Caught: {TimeManager.Instance.caughtCount} Times";
    }

}
