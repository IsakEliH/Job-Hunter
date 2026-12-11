using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCrouch : MonoBehaviour
{
    [SerializeField] private SpriteRenderer standingSprite;
    [SerializeField] private SpriteRenderer crouchRenderer;
    [SerializeField] private Animator playerAnimator;

    [SerializeField] private Sprite crouchDown;
    [SerializeField] private Sprite crouchLeft;
    [SerializeField] private Sprite crouchRight;
    [SerializeField] private Sprite crouchUp;

    // Animation
    [SerializeField] private Sprite[] walkDown;
    [SerializeField] private Sprite[] walkUp;
    [SerializeField] private Sprite[] walkLeft;
    [SerializeField] private Sprite[] walkRight;

    [SerializeField] private float framesPerSecond = 6f;
    private float walkTime;

    [SerializeField] private ChairHiding chairHiding;

    // Seated if disguised by ChairHiding OR sitting with ChairBlendIn
    private bool isSeated =>
        (chairHiding != null && chairHiding.IsDisguised) || ChairBlendIn.isSitting;

    public bool isCrouching =>
        !isSeated && Keyboard.current != null && (Keyboard.current.ctrlKey.isPressed || Keyboard.current.cKey.isPressed);


    // Runs after every Update, so the chair scripts get to update first
    // (if the player wants to sit and crouch at the same time, sitting wins)
    public void LateUpdate()
    {
        // Check if game is paused
        if (Time.timeScale == 0f) return;

        // Hide both player sprites while seated
        if (isSeated)
        {
            crouchRenderer.enabled = false;
            standingSprite.enabled = false;
            walkTime = 0f;
            return;
        }

        // Show the crouching sprite when crouching and the standing sprite when standing
        bool crouching = isCrouching;
        crouchRenderer.enabled = crouching;
        standingSprite.enabled = !crouching;

        if (crouching)
        {
            UpdateCrouchSprite();
        }
        else
        {
            walkTime = 0f;
        }
    }


    private void UpdateCrouchSprite()
    {
        // Get the last direction the player moved
        float x = playerAnimator.GetFloat("LastInputX");
        float y = playerAnimator.GetFloat("LastInputY");

        Sprite idle;
        Sprite[] frames;

        // If the movement was mostly to the side, use the right or left sprites
        if (Mathf.Abs(x) > Mathf.Abs(y))
        {
            idle = x > 0f ? crouchRight : crouchLeft;
            frames = x > 0f ? walkRight : walkLeft;
        }
        else
        {
            // Positive y = up, else down
            idle = y > 0f ? crouchUp : crouchDown;
            frames = y > 0f ? walkUp : walkDown;
        }

        // Show a still crouch sprite when stopped
        if (!playerAnimator.GetBool("isWalking") || frames == null || frames.Length == 0)
        {
            walkTime = 0f;
            crouchRenderer.sprite = idle;
            return;
        }

        // Play the walking sprites in order, then start again from the first one
        int frame = Mathf.FloorToInt(walkTime * framesPerSecond) % frames.Length;
        crouchRenderer.sprite = frames[frame];

        // Keep track of how long the player has been crouch walking
        walkTime += Time.deltaTime;
    }
}