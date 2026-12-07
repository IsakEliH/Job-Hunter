using System.Security.Cryptography.X509Certificates;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class KeycardPickup : MonoBehaviour
{
    [SerializeField]
    private InteractionBubble interactionBubble;

    private bool pickUpAllowed;

    public bool isCollected { get; private set; }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interactionBubble.Setup("E: Pick Up");
        interactionBubble.gameObject.SetActive(false);
    }


    // Update is called once per frame
    void Update()
    {
        if (pickUpAllowed && Keyboard.current.eKey.isPressed) PickUp();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            interactionBubble.gameObject.SetActive(true);
            pickUpAllowed = true;
        }
            
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            interactionBubble.gameObject.SetActive(false);
            pickUpAllowed = false;
        }
    }

    public void PickUp()
    {
        Debug.Log("Keycard collected!");
        isCollected = true;
        gameObject.SetActive(false);
    }

}
