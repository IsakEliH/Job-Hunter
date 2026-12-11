using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using Unity.GraphToolkit.Editor.GraphVisualization;

public class PlayerMovement : MonoBehaviour
{

    public float moveSpeed = 5f;
    public float sprintSpeed = 8f;
    private float currentSpeed;
    [SerializeField] private float crouchSpeed = 1.5f;

    private Animator animator;


    public Image StaminaBar;
    public float Stamina, MaxStamina = 100;
    public float runCost = 25;
    public float staminaRefillRate = 15;
    public float recoverThreshold = 15f;
    private bool exhausted = false;
    public RectTransform exhaustMarker;

    public Rigidbody2D rb;

    private Vector2 moveInput;

    private bool isWalking;
    [SerializeField] private PlayerCrouch crouch;
    private float nextFootstepTime;

    void Start()
    {
        animator = GetComponent<Animator>();
        Stamina = MaxStamina;

        float markerPosition = recoverThreshold / MaxStamina;

        exhaustMarker.anchorMin = new Vector2(markerPosition, 0f);
        exhaustMarker.anchorMax = new Vector2(markerPosition, 1f);
        exhaustMarker.anchoredPosition = Vector2.zero;
        exhaustMarker.sizeDelta = new Vector2(2f, 0f);
    }

    // Update is called once per frame
    void Update()
    {
        // UpdateFootsteps();
        moveInput = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveInput.y += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveInput.y -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveInput.x += 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveInput.x -= 1f;

            if (Stamina <= 0) exhausted = true;
            // If player releases shift in the exhaustion area
            if (Keyboard.current.shiftKey.wasReleasedThisFrame && Stamina < recoverThreshold)
            {
                exhausted = true;
            }
            // If stamina is above the exhaust threshold
            if (exhausted && Stamina >= recoverThreshold) exhausted = false;

            if (Keyboard.current.shiftKey.isPressed && !exhausted && isWalking)
            {
                currentSpeed = sprintSpeed;
                Stamina -= runCost * Time.deltaTime;

            }
            else
            {
                currentSpeed = moveSpeed;
                Stamina += staminaRefillRate * Time.deltaTime;
            }

            moveInput = moveInput.normalized;
            if (Stamina < 0) Stamina = 0;
            if (Stamina > MaxStamina) Stamina = MaxStamina;

            StaminaBar.fillAmount = Stamina / MaxStamina;
        }


    }

    void FixedUpdate()
    {

        bool crouching = crouch != null && crouch.isCrouching;


        //if crouching = crouchspeed --- else current speed
        float speed = crouching ? crouchSpeed : currentSpeed;



        rb.linearVelocity = Vector2.ClampMagnitude(moveInput, 1f) * speed;

        isWalking = moveInput != Vector2.zero;
        animator.SetBool("isWalking", isWalking);

        animator.SetFloat("InputX", moveInput.x);
        animator.SetFloat("InputY", moveInput.y);

        if (isWalking)
        {
            animator.SetFloat("LastInputX", moveInput.x);
            animator.SetFloat("LastInputY", moveInput.y);
        }
    }

    public void PlayFootstep()
    {
        if (!isWalking || moveInput == Vector2.zero || Time.time < nextFootstepTime)
            return;

        nextFootstepTime = Time.time + 0.12f;
        AudioManager.Instance?.PlayFootstepSound();
    }

}

