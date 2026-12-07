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

    [SerializeField] private EnemyVision enemyVision;
    [SerializeField] private float timeAllowedInCone = 1f;

    private float timeRemainingInCone;
    public static GameManager instance;

    public bool isGameRunning = false;
    public bool isGameOver = false;
    public bool isPaused = false;
    public bool isGameWon = false;

    public TimeManager timeManager;
    public SaveManager saveManager;
    public GameOverManager gameOverManager;
    public PauseManager pauseManager;

    void Awake()
    {
        instance = this;
    }
    void Start()
    {
        startGame();

    }


    public void startGame()
    {
        isGameRunning = true;
        isGameOver = false;
        isPaused = false;
        isGameWon = false;

        Time.timeScale = 1f;

        timeManager.startTimer();

        timeRemainingInCone = timeAllowedInCone;

    }

    public void gameOver()
    {
        Debug.Log("Game Over");
        if (!isGameRunning) return;
        isGameRunning = false;
        isGameOver = true;
        isPaused = false;
        isGameWon = false;

        timeManager.stopTimer();
        // Time.timeScale = 0f;
        gameOverManager.GameOver();
        Debug.Log("GameOver Overlay is active");


    }

    public void restartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void pauseGame()
    {
        if (!isGameRunning) return;

        isGameRunning = false;
        isPaused = true;

        // Time.timeScale = 0f;
        pauseManager.PauseGame();
        Debug.Log("PauseGame Overlay activated");
    }

    public void resumeGame()
    {
        if (!isPaused) return;

        isGameRunning = true;
        isPaused = false;

        // Time.timeScale = 1f;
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

        timeManager.stopTimer();

        saveManager.saveBestTime(timeManager.getTime());

        Time.timeScale = 0f;
    }

    public void returnToMenu()
    {
        Time.timeScale = 1f;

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

        if (Keyboard.current.pKey.wasPressedThisFrame)
            togglePause();

        if (Keyboard.current.lKey.wasPressedThisFrame)
            gameOver();

        if (Keyboard.current.rKey.wasPressedThisFrame)
            restartGame();

        if (Keyboard.current.hKey.wasPressedThisFrame)
            saveManager.resetBestTime();


        if (isGameRunning && enemyVision != null)
        {

            if (enemyVision.CanSeePlayer)
            {
                // Debug.Log("Time:" + timeRemainingInCone);
                timeRemainingInCone -= Time.deltaTime;

                if (timeRemainingInCone <= 0f)
                    gameOver();
            }
            else
            {
                timeRemainingInCone = timeAllowedInCone;
            }
        }



    }
}