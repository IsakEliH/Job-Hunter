using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public SaveManager saveManager;

    public TMP_Text timeText;
    public TMP_Text bestTimeText;

    void Update()
    {
        timeText.text = TimeManager.Instance.getFormattedTime();
        

        if (saveManager.bestTime == 0f)
        {
            bestTimeText.text = "Best time: --:--";
        }
        else
        {
            bestTimeText.text = "Best time: "
                + formatTime(saveManager.bestTime);
        }
    }

    private string formatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);

        return $"{minutes:00}:{seconds:00}";
    }
}