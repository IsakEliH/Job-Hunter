using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MiniGameManager : MonoBehaviour
{
    public static MiniGameManager Instance { get; private set; }

    [SerializeField] private GameObject worldRoot;

    private string currentMinigameScene;
    private Action<bool> onFinished;

    public bool isPlaying
    {
        get { return currentMinigameScene != null; }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void StartMinigame(string sceneName, Action<bool> finishedCallback)
    {
        if (isPlaying) return;

        currentMinigameScene = sceneName;
        onFinished = finishedCallback;

        worldRoot.SetActive(false);
        SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
    }

    public void EndMinigame(bool won)
    {
        if (!isPlaying)
        {
            return;
        }

        SceneManager.UnloadSceneAsync(currentMinigameScene);
        currentMinigameScene = null;

        worldRoot.SetActive(true);

        if (onFinished != null)
        {
            onFinished(won);
            onFinished = null;
        }
    }
}
