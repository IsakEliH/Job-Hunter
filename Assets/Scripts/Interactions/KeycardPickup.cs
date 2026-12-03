using UnityEngine;

public class KeycardPickup : MonoBehaviour
{
    [SerializeField] private Elevator elevator;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (elevator == null)
        {
            Debug.LogError("No elevator assigned!");
            return;
        }

        elevator.Unlock();

        Debug.Log("Keycard collected!");

        gameObject.SetActive(false);
    }
}