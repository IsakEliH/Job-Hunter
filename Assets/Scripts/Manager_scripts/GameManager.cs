using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
public class GameManager : MonoBehaviour
{

    //Start Game


    //Game Over
    //Restart Game


    //Pause Game
    //Resume game

    //Time
    //Best time

    //Main menu

    [SerializeField] private Elevator elevator;

    public static GameManager instance;

    public bool isGameRunning = false;
    public bool isGameOver = false;
    public bool isPaused = false;
    public bool isGameWon = false;


    public SaveManager saveManager;
    public GameOverManager gameOverManager;
    public VictoryManager victoryManager;
    public PauseManager pauseManager;
    public SettingsManager settingsManager;

    void Awake()
    {
        instance = this;
    }
    void Start()
    {
        if (SceneManager.GetActiveScene().name != "MainMenu")
        {
            startGame();
        }
    }

    public void startGame()
    {
        isGameRunning = true;
        isGameOver = false;
        isPaused = false;
        isGameWon = false;

        Time.timeScale = 1f;

        string levelName = SceneManager.GetActiveScene().name;
        TimeManager.Instance.EnterTokenLevel(levelName);

        TimeManager.Instance.EnterTokenLevel(SceneManager.GetActiveScene().name);
        
        // Reset timer when restarting
        if (levelName == "Level_1")
        {
            TimeManager.Instance.restartTimer();
            Debug.Log("Timer restarted");
        }
        else
        {
            TimeManager.Instance.startTimer();
            Debug.Log("Timer started");
        }
    }
    public void gameOver()
    {
        Debug.Log("Game Over");
        if (!isGameRunning) return;
        isGameRunning = false;
        isGameOver = true;
        isPaused = false;
        isGameWon = false;

        TimeManager.Instance.stopTimer();
        TimeManager.Instance.caughtCount++; // Increment the caught count when the game is over
        AudioManager.Instance?.PlayGameOverSound();
        gameOverManager.GameOver();
        Debug.Log("GameOver Overlay is active");
    }

    public void restartGame()
    {
        Time.timeScale = 1f;

        TimeManager.Instance.stopTimer();

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void pauseGame()
    {
        if (!isGameRunning || settingsManager.settingsOpen) return;

        isGameRunning = false;
        isPaused = true;

        pauseManager.PauseGame();
        Debug.Log("PauseGame Overlay activated");
    }

    public void resumeGame()
    {
        if (!isPaused || settingsManager.settingsOpen) return;

        isGameRunning = true;
        isPaused = false;

        pauseManager.ResumeGame();
        Debug.Log("PauseGame Overlay deactivated");
    }

    public void winGame()
    {

        if (isGameOver || isGameWon) return;

        isGameRunning = false;
        isPaused = false;
        isGameOver = false;
        isGameWon = true;

        TimeManager.Instance.stopTimer();

        float finishTime = TimeManager.Instance.getTime();
        saveManager.saveBestTime(finishTime);
        Debug.Log($"Finish: {finishTime:F2}s | Saved best: {saveManager.loadBestTime():F2}s");
        AudioManager.Instance?.PlayVictorySound();
        victoryManager.Victory();
        Debug.Log("Victory Overlay is active");
    }

    public void returnToMenu()
    {
        Time.timeScale = 1f;

        TimeManager.Instance.stopTimer();

        SceneManager.LoadScene("MainMenu");
    }

    public void quitGame()
    {
        Application.Quit();
    }


    public void togglePause()
    {
        if (isGameOver || isGameWon) return;

        if (isPaused)
        {
            resumeGame();
        }
        else
        {
            pauseGame();
        }
    }



    void Update()
    {
        if (Keyboard.current == null) return;

        if (MiniGameManager.Instance != null && MiniGameManager.Instance.isPlaying) return;

        if (Keyboard.current.pKey.wasPressedThisFrame || Keyboard.current.escapeKey.wasPressedThisFrame)
            togglePause();

        if (Keyboard.current.lKey.wasPressedThisFrame)
            gameOver();

        if (Keyboard.current.rKey.wasPressedThisFrame)
            restartGame();

        if (Keyboard.current.hKey.wasPressedThisFrame)
            saveManager.resetBestTime();
    }
}