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

    [SerializeField] private ChairHiding chairHiding;

    private bool isSeated => chairHiding != null && chairHiding.IsDisguised;

    public bool isCrouching => !isSeated && Keyboard.current != null && Keyboard.current.cKey.isPressed;



//Lets chair update first (If the player wants to sit and crouch at the same time) chooses sitting
    public void LateUpdate()
    {
        //Check if game is paused
        if (Time.timeScale == 0f) return;


        bool crouching = isCrouching;
        crouchRenderer.gameObject.SetActive(crouching);
        standingSprite.enabled = !crouching && !isSeated;

        if (!crouching) return;

        float x = playerAnimator.GetFloat("LastInputX");
        float y = playerAnimator.GetFloat("LastInputY");

        if (Mathf.Abs(x) > Mathf.Abs(y))
        {
            crouchRenderer.sprite = x > 0f ? crouchRight : crouchLeft;
        }
        else
        {
            crouchRenderer.sprite = y > 0f ? crouchUp : crouchDown;
        }

    }


    void Start()
    {
        
    }



    void Update()
    {
        
    }






}
