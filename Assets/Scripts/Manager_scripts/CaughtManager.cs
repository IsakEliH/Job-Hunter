using System.Collections;
using System.Collections.Generic;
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

    private bool chanceUsed;
    private bool isCatching;
    private HashSet<EnemyAI> minigameEnemies;
    private readonly Dictionary<EnemyAI, float> graceUntilByEnemy = new Dictionary<EnemyAI, float>();
    private float graceUntil;

    // For UI that indicates an active grace period. Check each catch with IsProtectedFrom.
    public bool isProtected => Time.time < graceUntil;

    public bool IsProtectedFrom(EnemyAI enemy)
    {
        return enemy != null
            && graceUntilByEnemy.TryGetValue(enemy, out float until)
            && Time.time < until;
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

    private void Start()
    {
        if (playerOutline == null)
        {
            playerOutline = FindAnyObjectByType<PlayerOutline>();
        }
    }
    public void setMinigameEnabled(bool enabled)
    {
        useMinigameWhenCaught = enabled;
    }

    public void PlayerCaught(EnemyAI catcher = null)
    {
        if (!GameManager.instance.isGameRunning || isCatching || MiniGameManager.Instance.isPlaying)
            return;

        if (IsProtectedFrom(catcher))
            return;
        TimeManager.Instance.caughtCount++; // Increment the caught count when the game is over
        Debug.Log("Player caught by " + (catcher != null ? catcher.name : "unknown") + ". Caught count: " + TimeManager.Instance.caughtCount);
        StartCoroutine(CaughtSequence(catcher));
    }

    private IEnumerator CaughtSequence(EnemyAI catcher)
    {
        isCatching = true;
        Time.timeScale = 0f;

        if (playerOutline != null)
        {
            yield return StartCoroutine(playerOutline.Blink());
        }

        Time.timeScale = 1f;

        if (!useMinigameWhenCaught || (onlyOneChance && chanceUsed))
        {
            isCatching = false;
            GameManager.instance.gameOver();
            yield break;
        }

        chanceUsed = true;

        // Capture vision before the minigame can hide the player or pause the level.
        minigameEnemies = EnemyAI.GetEnemiesSeeingPlayer();
        if (catcher != null)
        {
            // A collision can happen from behind, outside the vision cone.
            minigameEnemies.Add(catcher);
        }

        MiniGameManager.Instance.StartMinigame(minigameSceneName, onMinigameFinished);
    }

    private void onMinigameFinished(bool won)
    {
        if (minigameEnemies == null) return;

        HashSet<EnemyAI> enemies = minigameEnemies;
        minigameEnemies = null;

        if (!won)
        {
            isCatching = false;
            GameManager.instance.gameOver();
            return;
        }

        // With repeat chances, an earlier group can still have its own grace period.
        if (!isProtected) graceUntilByEnemy.Clear();
        float until = Time.time + graceTime;
        foreach (EnemyAI enemy in enemies)
        {
            if (enemy == null) continue;

            graceUntilByEnemy[enemy] = until;
            graceUntil = until;
            enemy.DistractInPlace(catcherDistractedTime);
        }

        resetAllSuspicionBars();
        isCatching = false;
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
