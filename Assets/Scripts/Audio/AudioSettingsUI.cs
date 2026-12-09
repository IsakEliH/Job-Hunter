using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    [Header("Volume Sliders")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider uiSlider;
    [SerializeField] private Slider ambienceSlider;

    private void OnEnable()
    {
        LoadSettings();
    }

    private void LoadSettings()
    {
        LoadSlider(masterSlider, "MasterVolume");
        LoadSlider(musicSlider, "MusicVolume");
        LoadSlider(sfxSlider, "SFXVolume");
        LoadSlider(uiSlider, "UIVolume");
        LoadSlider(ambienceSlider, "AmbienceVolume");
    }

    private void LoadSlider(Slider slider, string key)
    {
        float value = AudioSettings.GetSavedVolume(key);
        slider.SetValueWithoutNotify(value);

        SliderPercentage percentage = slider.GetComponentInParent<SliderPercentage>();
        if (percentage != null)
        {
            percentage.UpdatePercentage(value);
        }
    }

    public void SetMasterVolume(float value)
    {
        AudioManager.Instance.Settings.SetMasterVolume(value);
    }

    public void SetMusicVolume(float value)
    {
        AudioManager.Instance.Settings.SetMusicVolume(value);
    }

    public void SetSFXVolume(float value)
    {
        AudioManager.Instance.Settings.SetSFXVolume(value);
    }

    public void SetUIVolume(float value)
    {
        AudioManager.Instance.Settings.SetUIVolume(value);
    }

    public void SetAmbienceVolume(float value)
    {
        AudioManager.Instance.Settings.SetAmbienceVolume(value);
    }

    public void SaveSettings()
    {
        AudioManager.Instance.Settings.SaveSettings();
    }
}