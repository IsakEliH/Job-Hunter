
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    public float currentTime = 0f;
    public bool timerRunning = false;
    public int caughtCount = 0;
    public bool isNormalDifficulty = true;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (timerRunning)
        {
            currentTime += Time.deltaTime;
        }
    }

    public void startTimer()
    {
        timerRunning = true;
    }

    public void stopTimer()
    {
        timerRunning = false;
    }

    public void resetTimer()
    {
        currentTime = 0f;
    }

    public void restartTimer()
    {
        resetTimer();
        startTimer();
    }

    public float getTime()
    {
        return currentTime;
    }

    public string getFormattedTime()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);

        return $"{minutes:00}:{seconds:00}";
    }

    // Token management
    public int TokenCount { get; private set; }
    private int tokensAtLevelStart;
    private string tokenLevel;

    public void EnterTokenLevel(string levelName)
    {
        if (levelName == "Level_1")
        {
            TokenCount = 0;
        }
        else if (levelName == tokenLevel)
        {
            // Reloading the same floor restores its starting inventory.
            TokenCount = tokensAtLevelStart;
        }

        tokenLevel = levelName;
        tokensAtLevelStart = TokenCount;
    }

    public void CollectToken()
    {
        TokenCount++;
    }

    public bool TrySpendToken()
    {
        if (TokenCount <= 0) return false;

        TokenCount--;
        return true;
    }
}