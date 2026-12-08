using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject pauseMenuPanel;

    private bool openedFromPauseMenu;

    private void Awake()
    {
        settingsPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        openedFromPauseMenu = pauseMenuPanel != null
                              && pauseMenuPanel.activeInHierarchy;

        if (openedFromPauseMenu)
        {
            pauseMenuPanel.SetActive(false);
        }

        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        AudioManager.Instance.Settings.SaveSettings();

        settingsPanel.SetActive(false);

        if (openedFromPauseMenu)
        {
            pauseMenuPanel.SetActive(true);
        }

        openedFromPauseMenu = false;
    }
}