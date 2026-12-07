using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public float currentTime = 0f;
    public bool timerRunning = false;

    void Update()
    {
        if (timerRunning)
        {
            currentTime += Time.deltaTime;
        }
    }

    public void startTimer()
    {
        currentTime = 0f;
        timerRunning = true;
    }

    public void stopTimer()
    {
        timerRunning = false;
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
}