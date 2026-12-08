using UnityEngine.InputSystem;
using UnityEngine;
using UnityEditor.Rendering.Universal;

public class ChairHiding : MonoBehaviour
{

    [SerializeField] private Transform[] chairSeats;
    [SerializeField] private float interactionDistance = 1.2f;
    [SerializeField] private SpriteRenderer playerSprite;
    private GameObject seatedPlayer;
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private Rigidbody2D rb;
    public bool IsDisguised { get; private set; } //Other scripts can read but cannot change




    void Start()
    {
        
    }

    void Update()
    {
        if (Time.timeScale == 0f || Keyboard.current == null)
        {
            return;
        }

        if (!Keyboard.current.fKey.wasPressedThisFrame)
        {
            return;
        }
        if (IsDisguised)
        {
            standUp();
            return;
        }

        Transform seat = FindNearestSeat();

        if (seat != null)
        {
            sitDown(seat);
        }
    }

    private Transform FindNearestSeat()
    {
        Transform nearest = null;
        float nearestDistance = interactionDistance;

        foreach(Transform seat in chairSeats)
        {
            if (seat == null)
            {
                continue;
            }
            float distance = Vector2.Distance(transform.position, seat.position);
            if (distance <= nearestDistance)
            {
                nearest = seat;
                nearestDistance = distance;
            }
        }
        return nearest;
    }


  private void sitDown(Transform seat)
    {
        Transform seatedSprite = seat.Find("SeatedPlayer");
        if (seatedSprite == null)
        {
            Debug.LogWarning("This ChairSeat needs a child named SeatedPlayer.", seat);
            return;
        }

        seatedPlayer = seatedSprite.gameObject;

        IsDisguised = true;
        movement.enabled = false;
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        playerSprite.enabled = false;
        seatedPlayer.SetActive(true);
    }


    private void standUp()
    {
        seatedPlayer.SetActive(false);

        playerSprite.enabled = true;
        rb.simulated = true;
        IsDisguised = false;
        movement.enabled = true;
    }


}
