using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Elevator : MonoBehaviour
{
    [SerializeField] private Sprite openElevator;

    [SerializeField] private InteractionBubble requirements;
    [SerializeField] private InteractionBubble enterElevator;

    [SerializeField] private KeycardPickup[] requiredKey;

    [SerializeField] private SceneLoader sceneLoader;
    [SerializeField] private string nextScene;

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
        int keyCount = requiredKey.Length;
        string message = $"{keyCount} keys required";

        if (keyCount == 1) message = $"{keyCount} key required";

        requirements.Setup(message);
        enterElevator.Setup("E: Enter elevator");

        requirements.gameObject.SetActive(false);
        enterElevator.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (HasAllKeys())
        {
            gameObject.GetComponent<SpriteRenderer>().sprite = openElevator;
            AudioManager.Instance?.PlayElevatorOpenSound();
        }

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
        playerInArea = false;
        enterElevator.gameObject.SetActive(false);
        requirements.gameObject.SetActive(false);
    }

    private void levelComplete()
    {
        if (!doorOpen)
        {
            Debug.Log("Level Complete");
            doorOpen = true;
            AudioManager.Instance?.PlayElevatorSound();
            sceneLoader.LoadScene(nextScene);
        }
    }


}
