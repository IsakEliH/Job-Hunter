using UnityEngine;

[RequireComponent(typeof(AudioSettings))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    public AudioSettings Settings { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource uiSource;
    [SerializeField] private AudioSource ambienceSource;

    [Header("UI Sound Clips")]
    [SerializeField] private AudioClip buttonClick;
    [SerializeField] private AudioClip buttonHover;
    [SerializeField] private AudioClip pauseMenu;
    [SerializeField] private AudioClip unPauseMenu;

    [Header("Audio")]
    [SerializeField] private AudioClip tokenUsageSound;
    [SerializeField] private AudioClip enemySpottedSound;
    [SerializeField] private AudioClip elevatorSound;
    [SerializeField] private AudioClip footstepSound;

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

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    // ---------------- MUSIC ----------------

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;

        if (musicSource.clip == clip && musicSource.isPlaying)
            return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    // ---------------- SOUND EFFECTS ----------------
    public void PlayFootstepSound()
    {
        PlaySFX(footstepSound);
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;

        sfxSource.PlayOneShot(clip);
    }
    public void PlayTokenSound()
    {
        PlaySFX(tokenUsageSound);
    }

    public void PlayEnemySpottedSound()
    {
        PlaySFX(enemySpottedSound);
    }

    public void PlayElevatorSound()
    {
        PlaySFX(elevatorSound);
    }

    // ---------------- UI SOUNDS ----------------

    public void PlayUI(AudioClip clip)
    {
        if (clip == null) return;

        uiSource.PlayOneShot(clip);
    }

    public void PlayButtonClick()
    {
        PlayUI(buttonClick);
    }

    public void PlayButtonHover()
    {
        PlayUI(buttonHover);
    }
    public void PlayPauseMenu()
    {
        PlayUI(pauseMenu);
    }
    public void PlayUnPauseMenu()
    {
        PlayUI(unPauseMenu);
    }

    // ---------------- AMBIENCE ----------------

    public void PlayAmbience(AudioClip clip)
    {
        if (clip == null) return;

        if (ambienceSource.clip == clip && ambienceSource.isPlaying)
            return;

        ambienceSource.clip = clip;
        ambienceSource.loop = true;
        ambienceSource.Play();
    }

    public void StopAmbience()
    {
        ambienceSource.Stop();
    }
}