using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Elevator : MonoBehaviour
{
    [SerializeField] private TMP_Text requirements;
    [SerializeField] private TMP_Text enterElevator;

    [SerializeField] private KeycardPickup[] requiredKey;

    private bool playerInArea;

    private bool doorOpen;

    public bool HasAllKeys()
    {
        foreach (KeycardPickup key in requiredKey)
        {
            if (!key.isCollected) return false;
        }
        return true;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        requirements.gameObject.SetActive(false);
        enterElevator.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (HasAllKeys() && playerInArea && Keyboard.current.eKey.isPressed)
        {
            levelComplete();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInArea = true;

            if (HasAllKeys()) enterElevator.gameObject.SetActive(true);
            else requirements.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        enterElevator.gameObject.SetActive(false);
        requirements.gameObject.SetActive(false);
    }

    private void levelComplete()
    {
        if (!doorOpen)
        {
        Debug.Log("Level Complete");
        doorOpen = true;
        }
    }


}
