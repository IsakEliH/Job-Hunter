using System.Collections;
using Microsoft.Extensions.Logging.Abstractions;
using Unity.VisualScripting;
using UnityEngine;

public class CaughtManager : MonoBehaviour
{
    public static CaughtManager Instance { get; private set; }

    [Header("Minigame")]
    [SerializeField] private bool useMinigameWhenCaught = false;
    [SerializeField] private bool onlyOneChance = true;
    [SerializeField] private string minigameSceneName = "Minigame_Test";

    [Header("After escaping")]
    [SerializeField] private float graceTime = 3f;
    [SerializeField] private float catcherDistractedTime = 5f;

    [Header("Caught effect")]
    [SerializeField] private PlayerOutline playerOutline;

    private bool chanceUsed = false;
    private EnemyAI lastCatcher;
    private EnemyAI protectedFrom;
    private bool isCatching = false;
    private float graceUntil = 0f;

    public bool isProtected
    {
        get { return Time.time < graceUntil; }
    }


    private void Start()
    {
        if (playerOutline == null)
        {
            playerOutline = FindAnyObjectByType<PlayerOutline>();
        }
    }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Extra CaughtManager on " + gameObject.name + " removed");
            Destroy(this);
            return;
        }

        Instance = this;
    }

    public void setMinigameEnabled(bool enabled)
    {
        useMinigameWhenCaught = enabled;
    }

    public void PlayerCaught(EnemyAI catcher = null)
    {
        if (!GameManager.instance.isGameRunning)
        {
            return;
        }

        if (MiniGameManager.Instance.isPlaying)
        {
            return;
        }

        if (isProtected && protectedFrom != null && catcher == protectedFrom)
        {
            return;
        }

        if (isCatching)
        {
            return;
        }
        lastCatcher = catcher;
        StartCoroutine(CaughtSequence());
    }

    private IEnumerator CaughtSequence()
    {
        isCatching = true;

        // Freeze the level while the player blinks
        Time.timeScale = 0f;

        if (playerOutline != null)
        {
            yield return StartCoroutine(playerOutline.Blink());
        }

        Time.timeScale = 1f;
        isCatching = false;

        bool canPlayMinigame = useMinigameWhenCaught;

        if (onlyOneChance && chanceUsed)
        {
            canPlayMinigame = false;
        }

        if (canPlayMinigame)
        {
            chanceUsed = true;
            MiniGameManager.Instance.StartMinigame(minigameSceneName, onMinigameFinished);
        }
        else
        {
            GameManager.instance.gameOver();
        }
    }

    private void onMinigameFinished(bool won)
    {
        if (won)
        {
            protectedFrom = lastCatcher;
            graceUntil = Time.time + graceTime;

            if (lastCatcher != null)
            {
                lastCatcher.DistractInPlace(catcherDistractedTime);
            }

            resetAllSuspicionBars();
        }
        else
        {
            GameManager.instance.gameOver();
        }

        lastCatcher = null;
    }

    private void resetAllSuspicionBars()
    {
        SuspicionBar[] bars = FindObjectsByType<SuspicionBar>();

        foreach (SuspicionBar bar in bars)
        {
            bar.ResetSus();
        }
    }
}