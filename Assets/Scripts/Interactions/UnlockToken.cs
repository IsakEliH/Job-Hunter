using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class UnlockToken : MonoBehaviour
{

    [SerializeField] private InteractionBubble interactionBubble;

    [SerializeField] private GameObject player;
    private TokenPlacer tokenPlacer;

    private bool playerInArea;
    
    
    void Start()
    {
        // Get and disable Token Placer script from player
        tokenPlacer = player.GetComponent<TokenPlacer>();
            //tokenPlacer.enabled = false;

        // Disables Token UI
            //tokenText.gameObject.SetActive(false);

        // Setup for interaction bubble
        interactionBubble.Setup("E: Pick up Token");
        interactionBubble.gameObject.SetActive(false);        
    }


    void Update()
    {
        if (playerInArea && Keyboard.current.eKey.wasPressedThisFrame) pickUpToken();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            interactionBubble.gameObject.SetActive(true);
            playerInArea = true;
        }  
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            interactionBubble.gameObject.SetActive(false);
            playerInArea = false;
        }
    }


    private void pickUpToken()
    {
        Debug.Log("Tokens Picked Up");
        tokenPlacer.pickToken();
        gameObject.SetActive(false);
            //tokenPlacer.enabled = true;
            //tokenText.gameObject.SetActive(true);
    }
}
