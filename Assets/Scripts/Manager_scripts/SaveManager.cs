using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public float bestTime;

    void Awake()
    {
        bestTime = loadBestTime();
    }

    public void saveBestTime(float currentTime)
    {
        if (currentTime <= 0f) return;
        
        if (bestTime == 0f || currentTime < bestTime)
        {
            bestTime = currentTime;

            PlayerPrefs.SetFloat("BestTime", bestTime);
            PlayerPrefs.Save();
        }
    }

    public float loadBestTime()
    {
        return PlayerPrefs.GetFloat("BestTime", 0f);
    }

    public void resetBestTime()
    {
        bestTime = 0f;
        PlayerPrefs.DeleteKey("BestTime");
        PlayerPrefs.Save();
    }

    
}
