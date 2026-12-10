using UnityEngine.InputSystem;
using UnityEngine;
using System;
using NUnit.Framework;
using TMPro;
using Unity.VisualScripting;


public class ChairBlendIn : MonoBehaviour
{   
    // From Player object
    [SerializeField] private GameObject player;
    private SpriteRenderer playerSprite;
    private SpriteRenderer crouchSprite;
    private Animator playerAnimator;
    private PlayerMovement playerMovement;
    private PlayerCrouch playerCrouch;
    private Rigidbody2D rigidbody2D;
    private BoxCollider2D collider2D;

    // Sitting Sprite
    [SerializeField] private GameObject sittingSprite;

    // Info Bubble
    [SerializeField] private InteractionBubble interactionBubble;


    private bool inputAllowed;
    public static bool isSitting;


    void Start()
    {

        // Getting Player Components
        playerMovement = player.GetComponent<PlayerMovement>();
        playerCrouch = player.GetComponent<PlayerCrouch>();
        rigidbody2D = player.GetComponent<Rigidbody2D>();
        playerSprite = player.GetComponent<SpriteRenderer>();
        crouchSprite = player.transform.Find("CrouchVisual").GetComponent<SpriteRenderer>();
        playerAnimator = player.GetComponent<Animator>();
        collider2D = player.GetComponent<BoxCollider2D>();

        // Setup for interaction bubble
        interactionBubble.Setup("F: Blend in");
        interactionBubble.gameObject.SetActive(false);

        // Disabling sitting sprite
        sittingSprite.gameObject.SetActive(false);

        // Start with standing
        standUp();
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
        player.tag = "Player";
        isSitting = false;
        interactionBubble.Setup("F: Blend in");

        // Show player visuals
        playerSprite.enabled = true;
        crouchSprite.enabled = true;

        // Disable animation and movement
        playerAnimator.enabled = true;
        playerMovement.enabled = true;
        playerCrouch.enabled = true;

        // Get physics
        collider2D.isTrigger = false;


        // Hide seated Sprite
        sittingSprite.gameObject.SetActive(false);
    }

    private void sitDown()
    {
        player.tag = "Sitting";
        isSitting = true;
        interactionBubble.Setup("F: Stand up");

        // Hide player visuals
        playerSprite.enabled = false;
        crouchSprite.enabled = false;

        // Disable animation and movement
        playerAnimator.enabled = false;
        playerMovement.enabled = false;
        playerCrouch.enabled = false;

        // Keep physics and collider active
        collider2D.isTrigger = true;
        rigidbody2D.linearVelocity = Vector2.zero;

        // Display seated sprite
        sittingSprite.SetActive(true);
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
