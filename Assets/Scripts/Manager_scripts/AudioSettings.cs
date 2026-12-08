using UnityEngine;
using UnityEngine.Audio;

public class AudioSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;

    private void Start()
    {
        LoadSettings();
    }

    public void SetMasterVolume(float volume)
    {
        SetVolume("MasterVolume", volume);
    }

    public void SetMusicVolume(float volume)
    {
        SetVolume("MusicVolume", volume);
    }

    public void SetSFXVolume(float volume)
    {
        SetVolume("SFXVolume", volume);
    }

    public void SetUIVolume(float volume)
    {
        SetVolume("UIVolume", volume);
    }

    public void SetAmbienceVolume(float volume)
    {
        SetVolume("AmbienceVolume", volume);
    }

    private void SetVolume(string parameter, float volume)
    {
        float decibels = Mathf.Log10(
            Mathf.Max(volume, 0.0001f)
        ) * 20f;

        audioMixer.SetFloat(parameter, decibels);

        PlayerPrefs.SetFloat(parameter, volume);
    }

    private void LoadSettings()
    {
        SetMasterVolume(PlayerPrefs.GetFloat("MasterVolume", 1f));
        SetMusicVolume(PlayerPrefs.GetFloat("MusicVolume", 0.7f));
        SetSFXVolume(PlayerPrefs.GetFloat("SFXVolume", 1f));
        SetUIVolume(PlayerPrefs.GetFloat("UIVolume", 0.8f));
        SetAmbienceVolume(PlayerPrefs.GetFloat("AmbienceVolume", 0.6f));
    }

    public void SaveSettings()
    {
        PlayerPrefs.Save();
    }
}