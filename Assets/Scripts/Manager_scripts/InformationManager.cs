using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InformationManager : MonoBehaviour
{
    [SerializeField] private GameObject informationPanel;
    [SerializeField] private GameObject[] pages = new GameObject[0];
    [SerializeField] private Button leftArrow;
    [SerializeField] private Button rightArrow;
    [SerializeField] private TMP_Text pageCounter;

    private int currentPage;

    private void Awake()
    {
        informationPanel.SetActive(false);
        pages = System.Array.FindAll(pages, page => page != null);
        leftArrow.onClick.AddListener(PreviousPage);
        rightArrow.onClick.AddListener(NextPage);
    }

    public void OpenInformation()
    {
        ShowPage(0);
        informationPanel.SetActive(true);
    }

    public void CloseInformation()
    {
        informationPanel.SetActive(false);
    }

    private void PreviousPage()
    {
        if (currentPage > 0)
            ShowPage(currentPage - 1);
    }

    private void NextPage()
    {
        if (currentPage + 1 < pages.Length)
            ShowPage(currentPage + 1);
    }

    private void ShowPage(int index)
    {
        currentPage = index;

        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].SetActive(i == currentPage);
        }

        leftArrow.interactable = currentPage > 0;
        rightArrow.interactable = currentPage + 1 < pages.Length;
        pageCounter.text = pages.Length == 0
            ? string.Empty
            : $"Page {currentPage + 1}/{pages.Length}";
    }
}
