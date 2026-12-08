using UnityEngine;

public class SceneAudio : MonoBehaviour
{
    [SerializeField] private AudioClip music;
    [SerializeField] private AudioClip ambience;

    private void Start()
    {
        if (AudioManager.Instance == null)
            return;

        if (music != null)
            AudioManager.Instance.PlayMusic(music);
        else
            AudioManager.Instance.StopMusic();

        if (ambience != null)
            AudioManager.Instance.PlayAmbience(ambience);
        else
            AudioManager.Instance.StopAmbience();
    }
}