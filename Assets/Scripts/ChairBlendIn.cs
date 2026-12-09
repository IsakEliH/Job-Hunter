using UnityEngine.InputSystem;
using UnityEngine;
using System;
using NUnit.Framework;
using TMPro;


public class ChairBlendIn : MonoBehaviour
{   
    // From Player object
    [SerializeField] private GameObject player;
    private PlayerMovement playerMovement;
    private Rigidbody2D rigidbody2D;
    private SpriteRenderer playerSprite;
    private Animator playerAnimator;

    // Sitting Sprite
    [SerializeField] private GameObject sittingSprite;

    // Info Bubble
    [SerializeField] private InteractionBubble interactionBubble;


    private bool inputAllowed;
    public bool isSitting;

    public bool IsDisguised { get; private set; }
    

    void Start()
    {

        SpriteRenderer[] sprites = player.GetComponentsInChildren<SpriteRenderer>(true);

        Debug.Log("Number of SpriteRenderers: " + sprites.Length);

        foreach (SpriteRenderer sprite in sprites)
        {
        Debug.Log("SpriteRenderer found on: " + sprite.gameObject.name +
              " | Enabled: " + sprite.enabled);
    
        }
        // Getting Player Components
        playerMovement = player.GetComponent<PlayerMovement>();
        rigidbody2D = player.GetComponent<Rigidbody2D>();
        playerSprite = player.GetComponent<SpriteRenderer>();
        playerAnimator = player.GetComponent<Animator>();

        // Setup for interaction bubble
        interactionBubble.Setup("F: Blend in");
        interactionBubble.gameObject.SetActive(false);

        // Disabling sitting sprite
        sittingSprite.gameObject.SetActive(false);

        // Start with standing
        isSitting = false;

        Debug.Log(playerSprite == null ? "SpriteRenderer NOT FOUND" : "SpriteRenderer FOUND");
    }


    void Update()
    {
        if (inputAllowed && Keyboard.current.fKey.wasPressedThisFrame)
        {
            if (isSitting) standUp();
            else if (!isSitting) sitDown();
        }
    }


    private void standUp()
    {
        // Info bubble and bool
        player.tag = "Player";
        isSitting = false;
        interactionBubble.Setup("F: Blend in");

        // Enable Player Object
        playerAnimator.enabled = true;
        playerSprite.enabled = true;
        playerMovement.enabled = true;
        rigidbody2D.simulated = true;

        // Hide seated Sprite
        sittingSprite.gameObject.SetActive(false);
    }

    private void sitDown()
    {
        // Info bubble and bool
        player.tag = "Sitting";
        isSitting = true;
        interactionBubble.Setup("F: Stand up");
        Debug.Log(playerSprite);

        // Disable Player objectx
        foreach (SpriteRenderer sprite in player.GetComponentsInChildren<SpriteRenderer>(true))
        {
            sprite.enabled = false;
        }
        playerSprite.enabled = false;
        playerAnimator.enabled = false;
        playerMovement.enabled = false;
        //rigidbody2D.simulated = false;
        rigidbody2D.linearVelocity = Vector2.zero;

        // Displaying seated sprite
        sittingSprite.gameObject.SetActive(true);


        playerSprite.enabled = false;
        Debug.Log("SpriteRenderer enabled: " + playerSprite.enabled);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("Sitting"))
        {
            inputAllowed = true;
            interactionBubble.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("Sitting"))
        {
            inputAllowed = false;
            interactionBubble.gameObject.SetActive(false);
        }
    }


}
