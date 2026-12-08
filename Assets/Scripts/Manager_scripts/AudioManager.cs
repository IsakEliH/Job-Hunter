using UnityEngine;

[RequireComponent(typeof(AudioSettings))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public AudioSettings Settings { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Settings = GetComponent<AudioSettings>();

        DontDestroyOnLoad(gameObject);
    }
}