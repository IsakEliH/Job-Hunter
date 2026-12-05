using System.Security.Cryptography.X509Certificates;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class KeycardPickup : MonoBehaviour
{
    [SerializeField]
    private TMP_Text pickUpText;

    [SerializeField]
    private Elevator elevator;

    private bool pickUpAllowed;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pickUpText.gameObject.SetActive(false);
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
            pickUpText.gameObject.SetActive(true);
            pickUpAllowed = true;
        }
            
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            pickUpText.gameObject.SetActive(false);
            pickUpAllowed = false;
        }
    }

    public void PickUp()
    {
        Debug.Log("Keycard collected!");
        elevator.Unlock();
        gameObject.SetActive(false);
    }

}
