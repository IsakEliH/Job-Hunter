using UnityEngine;

public class SecurityCameraAI : MonoBehaviour
{

    public enum LookAround
    {
        None,
        LeftToRight,
        RightToLeft
    }

    public enum FacingDirection
    {
        Up,
        Left,
        Down,
        Right,
        UpLeft,
        UpRight,
        DownLeft,
        DownRight
    }

    public LookAround look = LookAround.LeftToRight;
    public FacingDirection facing = FacingDirection.Right;

    [Header("Sweep")]

    [Range(0f, 180f)]
    public float sweepAngle = 45f;
    public float sweepSpeed = 1f;

    [Header("Spotting")] // How often the camera can spot the player every x seconds
    public float spotInterval = 1f;

    [Header("Sprites")]
    public SpriteRenderer head;
    public Sprite[] headFrames;


    private EnemyVision vision;
    private float startAngle;
    private float spotTimer;
    private float sweepOffset;
    Vector3 lastSeenPosition;



    void Start()
    {
        // Each camera starts its sweep at a different point
        sweepOffset = Random.Range(0f, 10f);

        // Getting the vision cone from child
        vision = GetComponentInChildren<EnemyVision>();

        // Getting the starting facing angle
        switch (facing)
        {
            case FacingDirection.Up:
                startAngle = 0f;
                break;

            case FacingDirection.Left:
                startAngle = 90f;
                break;

            case FacingDirection.Down:
                startAngle = 180f;
                break;

            case FacingDirection.Right:
                startAngle = -90f;
                break;

            case FacingDirection.UpLeft:
                startAngle = 45f;
                break;

            case FacingDirection.UpRight:
                startAngle = -45f;
                break;

            case FacingDirection.DownLeft:
                startAngle = 135f;
                break;

            case FacingDirection.DownRight:
                startAngle = -135f;
                break;
        }
        if (vision != null)
        {
            vision.transform.rotation = Quaternion.Euler(0f, 0f, startAngle);
        }

        UpdateHead(startAngle);
    }

    void Update()
    {
        Sweep();
        Spot();
    }


    void Sweep()
    {
        if (look == LookAround.None || vision == null)
        {
            return;
        }

        float sweep = Mathf.Sin((Time.time + sweepOffset) * sweepSpeed);

        sweep = sweep * 1.5f;
        sweep = Mathf.Clamp(sweep, -1f, 1f);

        float direction = 1f;

        if (look == LookAround.RightToLeft)
        {
            direction = -1f;
        }

        float angle = startAngle + sweep * sweepAngle * direction;

        vision.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        UpdateHead(angle);
    }

    void UpdateHead(float angle)
    {
        if (head == null || headFrames.Length == 0)
        {
            return;
        }

        // Turn any angle into 0-360
        float wrappedAngle = Mathf.Repeat(angle, 360f);

        // Degrees between two frames
        float degreesPerFrame = 360f / headFrames.Length;

        int frame = Mathf.RoundToInt(wrappedAngle / degreesPerFrame) % headFrames.Length;

        head.sprite = headFrames[frame];
    }

    void Spot()
    {
        bool canSeePlayer = vision != null && vision.CanSeePlayer;

        if (!canSeePlayer)
        {
            // If spotTimer is 0 it can report a player instantly
            spotTimer = 0f;
            return;
        }

        spotTimer -= Time.deltaTime;

        if (spotTimer <= 0f)
        {
            lastSeenPosition = vision.PlayerTargetPoint;
            EnemyAI.AlertGuards(lastSeenPosition);

            spotTimer = spotInterval;
        }
    }

}
