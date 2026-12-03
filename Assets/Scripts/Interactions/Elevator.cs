using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class Elevator : MonoBehaviour
{
    [SerializeField] private string nextSceneName;
    [SerializeField] private UnityEvent onLevelCompleted = new UnityEvent();

    public bool IsUnlocked { get; private set; }

    private bool completed;

    public void Unlock()
    {
        IsUnlocked = true;
        Debug.Log("Elevator unlocked!");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (completed)
            return;

        if (!IsUnlocked)
        {
            Debug.Log("Elevator locked. Find the keycard!");
            return;
        }

        completed = true;

        Debug.Log("Level completed!");
        onLevelCompleted.Invoke();

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadSceneAsync(nextSceneName);
        }
    }
}