using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class CaughtManager : MonoBehaviour
{
    public static CaughtManager Instance { get; private set; }

    [Header("Minigame")]
    [SerializeField] private bool useMinigameWhenCaught = false;
    [SerializeField] private bool onlyOneChance = true;
    [SerializeField] private string minigameSceneName = "Minigame_Test";


    [Header("After escaping")]
    [SerializeField] private float graceTime = 3f;

    [Header("Events")]
    [SerializeField] private UnityEvent onEscaped;
    [SerializeField] private UnityEvent onGameOver;

    private bool chanceUsed = false;
    private bool isGameOver = false;
    private float graceUntil = 0f;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void setMinigameEnabled(bool enabled)
    {
        useMinigameWhenCaught = enabled;
    }

    public void PlayerCaught()
    {
        if (isGameOver)
        {
            return;
        }

        if (MiniGameManager.Instance.isPlaying)
        {
            return;
        }

        if (Time.time < graceUntil)
        {
            return;
        }

        bool canPlayMinigame = useMinigameWhenCaught;

        if (onlyOneChance && chanceUsed)
        {
            canPlayMinigame = false;
        }

        if (canPlayMinigame)
        {
            chanceUsed = true;
            MiniGameManager.Instance.StartMinigame(minigameSceneName, onMinigameFinished);
        }
        else
        {
            GameOver();
        }

    }

    private void onMinigameFinished(bool won)
    {
        if (won)
        {
            graceUntil = Time.time + graceTime;
            onEscaped.Invoke();
        }
        else
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        isGameOver = true;
        onGameOver.Invoke();


        if (onGameOver.GetPersistentEventCount() == 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
