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
    [SerializeField] private AudioClip menuOpen;
    // [SerializeField] private AudioClip unPauseMenu;
    [SerializeField] private AudioClip startGame;

    [Header("Gameplay")]
    [SerializeField] private AudioClip tokenUsageSound;
    [SerializeField] private AudioClip enemySpottedSound;
    [SerializeField] private AudioClip elevatorSound;
    [SerializeField] private AudioClip elevatorOpenSound;
    [SerializeField] private AudioClip footstepSound;
    [SerializeField] private AudioClip enemyFootstepSound;

    [Header("Game Events")]
    [SerializeField] private AudioClip gameOver;
    [SerializeField] private AudioClip victory;
    [SerializeField] private AudioClip bossIntro;
    [SerializeField] private AudioClip bossDefeated;
    [SerializeField] private AudioClip promptInjection;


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
    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;

        sfxSource.PlayOneShot(clip);
    }
    public void PlayFootstepSound()
    {
        if (footstepSound == null) return;
        const float volumeScale = 0.5f;
        sfxSource.PlayOneShot(footstepSound, volumeScale);
    }
    public void PlayEnemyFootstepSound()
    {
        if (enemyFootstepSound == null) return;
        const float volumeScale = 0.5f;
        sfxSource.PlayOneShot(enemyFootstepSound, volumeScale);
    }
    public void PlayTokenSound()
    {
        PlaySFX(tokenUsageSound);
    }
    public void PlayEnemySpottedSound()
    {
        if (enemySpottedSound == null) return;

        const float volumeScale = 0.5f;
        sfxSource.PlayOneShot(enemySpottedSound, volumeScale);
    }
    public void PlayElevatorSound()
    {
        PlaySFX(elevatorSound);
    }
    public void PlayElevatorOpenSound()
    {
        PlaySFX(elevatorOpenSound);
    }
    public void PlayGameOverSound()
    {
        PlaySFX(gameOver);
    }
    public void PlayVictorySound()
    {
        PlaySFX(victory);
    }
    public void PlayBossIntroSound()
    {
        PlaySFX(bossIntro);
    }
    public void PlayBossDefeatedSound()
    {
        PlaySFX(bossDefeated);
    }
    public void PlayPromptInjectionSound()
    {
        PlaySFX(promptInjection);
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
    public void PlayOpenMenu()
    {
        PlayUI(menuOpen);
    }
    // public void PlayUnPauseMenu()
    // {
    //     PlayUI(unPauseMenu);
    // }
    public void PlayStartGame()
    {
        PlayUI(startGame);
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