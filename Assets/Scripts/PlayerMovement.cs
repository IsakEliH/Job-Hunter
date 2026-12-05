using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    public float moveSpeed = 5f;
    public float sprintSpeed = 8f;
    private float currentSpeed;
    public Rigidbody2D rb;

    private Vector2 moveInput;

    // Update is called once per frame
    void Update()
    {
        moveInput = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) moveInput.y += 1f;
            if (Keyboard.current.sKey.isPressed) moveInput.y -= 1f;
            if (Keyboard.current.dKey.isPressed) moveInput.x += 1f;
            if (Keyboard.current.aKey.isPressed) moveInput.x -= 1f;

            if (Keyboard.current.shiftKey.isPressed) currentSpeed = sprintSpeed;
            else currentSpeed = moveSpeed;

            moveInput = moveInput.normalized;
        }


    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * currentSpeed;
    }
}
