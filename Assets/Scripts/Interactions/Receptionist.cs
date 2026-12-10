using System;
using UnityEngine;

public class Receptionist : MonoBehaviour
{
    [SerializeField] private SpeechBubble speechBubble;

    private bool playerInArea;

    void Start()
    {
        speechBubble.gameObject.SetActive(false);
    }


    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("Sitting"))
        {
            speechBubble.gameObject.SetActive(true);
            speechBubble.Setup("You will need a keycard to get to the next level");
        }
    }


}
