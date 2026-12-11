using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniGameManager : MonoBehaviour
{
    public static MiniGameManager Instance { get; private set; }

    [Header("Level")]
    // Top-level objects with these names stay on while the minigame runs
    [SerializeField]
    private string[] keepActive =
    {
        "Managers",
        "TimeManager",
        "AudioManager",
        "SceneAudio",
        "EventSystem",
        "FloorTransition",
        "NavMesh",
        "WalkableAreaAI"
    };

    [Header("Transition")]
    [SerializeField] private RectTransform wipe;
    [SerializeField] private float wipeTime = 0.4f;

    private SceneLoader sceneLoader;
    private readonly List<GameObject> hiddenObjects = new List<GameObject>();

    private string currentMinigameScene;
    private Action<bool> onFinished;
    private bool isEnding = false;

    public bool isPlaying
    {
        get { return currentMinigameScene != null; }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Extra MiniGameManager on " + gameObject.name + " removed");
            Destroy(this);
            return;
        }

        Instance = this;

        // The black panel starts hidden
        if (wipe != null)
        {
            wipe.localScale = new Vector3(0f, 1f, 1f);
        }
    }

    private void Start()
    {
        // The team's SceneLoader is inside Managers in every level
        sceneLoader = FindAnyObjectByType<SceneLoader>();
    }

    public void StartMinigame(string sceneName, Action<bool> finishedCallback)
    {
        if (isPlaying)
        {
            return;
        }

        currentMinigameScene = sceneName;
        onFinished = finishedCallback;

        StartCoroutine(StartRoutine(sceneName));
    }

    private IEnumerator StartRoutine(string sceneName)
    {
        // Keep the level frozen while the screen goes black
        Time.timeScale = 0f;

        // Black sweeps in from the right
        yield return StartCoroutine(Wipe(true));

        // Hide the level and load the minigame on top of it
        HideLevel();
        Time.timeScale = 1f;
        yield return sceneLoader.LoadSceneOnTop(sceneName);


        yield return StartCoroutine(Wipe(false));
    }

    public void EndMinigame(bool won)
    {
        if (!isPlaying || isEnding)
        {
            return;
        }

        isEnding = true;
        StartCoroutine(EndRoutine(won));
    }

    private IEnumerator EndRoutine(bool won)
    {

        yield return StartCoroutine(Wipe(true));

        // Wait until the minigame scene is fully gone before showing the level again
        yield return sceneLoader.UnloadScene(currentMinigameScene);

        currentMinigameScene = null;
        isEnding = false;
        ShowLevel();

        if (onFinished != null)
        {
            Action<bool> callback = onFinished;
            onFinished = null;
            callback(won);
        }

        // Black sweeps out to the left and shows the level
        yield return StartCoroutine(Wipe(false));
    }

    // Switch off every top-level object in this level, except the ones in keepActive
    private void HideLevel()
    {
        hiddenObjects.Clear();

        foreach (GameObject root in gameObject.scene.GetRootGameObjects())
        {
            if (root == gameObject)
            {
                continue;
            }

            if (!root.activeSelf)
            {
                continue;
            }

            if (Array.IndexOf(keepActive, root.name) >= 0)
            {
                continue;
            }

            root.SetActive(false);
            hiddenObjects.Add(root);
        }
    }

    // Switch back on exactly what HideLevel switched off
    private void ShowLevel()
    {
        foreach (GameObject obj in hiddenObjects)
        {
            if (obj != null)
            {
                obj.SetActive(true);
            }
        }

        hiddenObjects.Clear();
    }

    private IEnumerator Wipe(bool covering)
    {
        if (wipe == null)
        {
            yield break;
        }

        if (covering)
        {
            wipe.pivot = new Vector2(1f, 0.5f);
        }
        else
        {
            wipe.pivot = new Vector2(0f, 0.5f);
        }

        float time = 0f;

        while (time < wipeTime)
        {
            // Real time, so it also works while the game is frozen
            time += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, time / wipeTime);

            float amount = covering ? t : 1f - t;
            wipe.localScale = new Vector3(amount, 1f, 1f);

            yield return null;
        }
    }
}