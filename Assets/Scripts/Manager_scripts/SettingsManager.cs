using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject pauseMenuPanel;

    public bool settingsOpen;
    private bool openedFromPauseMenu;


    private void Awake()
    {
        settingsPanel.SetActive(false);
        settingsOpen = false;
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
        settingsOpen = true;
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
        settingsOpen = false;
    }
}