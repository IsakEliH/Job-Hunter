using Unity.Mathematics;
using Unity.Tutorials.Editor;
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


    //Animation
    [SerializeField] private Sprite[] walkDown;
    [SerializeField] private Sprite[] walkUp;
    [SerializeField] private Sprite[] walkLeft;
    [SerializeField] private Sprite[] walkRight;

    [SerializeField] private float framesPerSecond = 6f;
    private float walkTime;





    [SerializeField] private ChairHiding chairHiding;

    private bool isSeated => chairHiding != null && chairHiding.IsDisguised;

    public bool isCrouching => !isSeated && Keyboard.current != null && Keyboard.current.ctrlKey.isPressed;



//Lets chair update first (If the player wants to sit and crouch at the same time) chooses sitting
    public void LateUpdate()
    {
        //Check if game is paused
        if (Time.timeScale == 0f) return;

        //Hide the crouching sprite if seated
        if (isSeated)
        {
            crouchRenderer.enabled = false;
            walkTime = 0f;
            return;
        }


        //Show the crouching sprite when crouching and standing sprite when standing
        bool crouching = isCrouching;
        crouchRenderer.enabled = crouching;
        standingSprite.enabled = !crouching && !isSeated;

        if (crouching)
        {
            updateCrouchSprite();
        }

        else
        {
            walkTime = 0f;
        }
    }


    private void updateCrouchSprite()
    {
        //Get the last direction the player moved
        float x = playerAnimator.GetFloat("LastInputX");
        float y = playerAnimator.GetFloat("LastInputY");

        Sprite idle;
        Sprite[] frames;

        //If the movement was mostly to the side then use right or left sprites
        if (Mathf.Abs(x) > Mathf.Abs(y))
        {
            idle = x > 0f ? crouchRight : crouchLeft;
            frames = x > 0f ? walkRight : walkLeft;
        }

        else
        {
            //positive y = up else down
            idle = y > 0f ? crouchUp : crouchDown;
            frames = y > 0f ? walkUp : walkDown;
        }


        //Show a still crouch sprite when stopped
        if (!playerAnimator.GetBool("isWalking") || frames == null || frames.Length == 0)
        {
            walkTime = 0f;
            crouchRenderer.sprite = idle;
            return;
        }

        //Play the walking sprites in order, then start again the first one.        
        int frame = Mathf.FloorToInt(walkTime * framesPerSecond) % frames.Length;
        crouchRenderer.sprite = frames[frame];
       
       //Kepp track of for how long the player has been crouch walking
        walkTime += Time.deltaTime;


    }





    void Start()
    {
        
    }



    void Update()
    {
        
    }






}
