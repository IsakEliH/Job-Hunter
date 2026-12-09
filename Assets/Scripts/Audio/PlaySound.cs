using UnityEngine;

public class PlaySound : MonoBehaviour
{
    public void PlayStartGame()
    {
        AudioManager.Instance?.PlayStartGame();
    }
}
