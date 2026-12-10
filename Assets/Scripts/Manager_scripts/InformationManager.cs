using UnityEngine;

public class InformationManager : MonoBehaviour
{
    [SerializeField] private GameObject informationPanel;

    private void Awake()
    {
        informationPanel.SetActive(false);
    }

    public void OpenInformation()
    {
        informationPanel.SetActive(true);
    }

    public void CloseInformation()
    {
        informationPanel.SetActive(false);
    }
}