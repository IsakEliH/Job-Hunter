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

    public static float GetSavedVolume(string key)
    {
        const float defaultVolume = 0.4f;
        return PlayerPrefs.GetFloat(key, defaultVolume);
    }

    private void LoadSettings()
    {
        SetMasterVolume(GetSavedVolume("MasterVolume"));
        SetMusicVolume(GetSavedVolume("MusicVolume"));
        SetSFXVolume(GetSavedVolume("SFXVolume"));
        SetUIVolume(GetSavedVolume("UIVolume"));
        SetAmbienceVolume(GetSavedVolume("AmbienceVolume"));
    }


    public void SaveSettings()
    {
        PlayerPrefs.Save();
    }
}