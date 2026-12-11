using UnityEngine;
using UnityEngine.Events;

public enum GameDifficulty
{
    Normal,
    Hard
}

public class DifficultyManager : MonoBehaviour
{
    [SerializeField] private GameObject difficultyPanel;
    [SerializeField] private UnityEvent onDifficultyChosen = new UnityEvent();

    public static GameDifficulty CurrentDifficulty { get; private set; } = GameDifficulty.Normal;

    private bool startingGame;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetDifficulty()
    {
        CurrentDifficulty = GameDifficulty.Normal;
    }

    private void Awake()
    {
        difficultyPanel.SetActive(false);
    }

    public void OpenDifficultyPanel()
    {
        if (!startingGame)
            difficultyPanel.SetActive(true);
    }

    public void CloseDifficultyPanel()
    {
        difficultyPanel.SetActive(false);
    }

    public void StartNormal()
    {
        StartWithDifficulty(GameDifficulty.Normal);
        TimeManager.Instance.isNormalDifficulty = true;
    }

    public void StartHard()
    {
        StartWithDifficulty(GameDifficulty.Hard);
        TimeManager.Instance.isNormalDifficulty = false;
    }

    private void StartWithDifficulty(GameDifficulty difficulty)
    {
        if (startingGame || !difficultyPanel.activeInHierarchy) return;

        startingGame = true;
        CurrentDifficulty = difficulty;
        onDifficultyChosen.Invoke();

        // Reset the caught count when starting a new game
        TimeManager.Instance.caughtCount = 0;
    }
}
