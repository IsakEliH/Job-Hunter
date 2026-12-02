using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    public float moveSpeed = 5f;
    public Rigidbody2D rb;
    
    // Update is called once per frame
    void Update()
    {
        float verticalMovement = 0f;
        float horizontalMovement = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed)
            {
                verticalMovement += 1f;
            }

            if (Keyboard.current.sKey.isPressed)
            {
                verticalMovement -= 1f;
            }

            if (Keyboard.current.dKey.isPressed)
            {
                horizontalMovement += 1f;
            }

            if (Keyboard.current.aKey.isPressed)
            {
                horizontalMovement -= 1f;
            }


            transform.Translate(Vector2.up * verticalMovement * moveSpeed * Time.deltaTime, Space.World);
            transform.Translate(Vector2.right * horizontalMovement * moveSpeed * Time.deltaTime, Space.World);
        }

        
    }
}
