// using System.Numerics;
using UnityEngine;

public class EnemyVision : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float viewDistance = 6f;
    [SerializeField] private float viewAngle = 90f;
    [SerializeField] private LayerMask obstacleLayer;

    private Collider2D playerCollider;

    public bool CanSeePlayer { get; private set; }
    public float ViewDistance => viewDistance;
    public float ViewAngle => viewAngle;
    public LayerMask ObstacleLayer => obstacleLayer;

    private ChairHiding playerHiding;

    [SerializeField] private LayerMask lowCoverLayer;
    private PlayerCrouch playerCrouch;

    public int BlockingLayers
    {
        get
        {
            int layers = obstacleLayer.value;

            if (playerCrouch != null && playerCrouch.isCrouching)
            {
                layers |= lowCoverLayer.value;
            }

            return layers;
        }
    }

    // The point enemies look at
    public Vector2 PlayerTargetPoint
    {
        get
        {
            if (playerCollider != null)
            {
                // players feet
                return playerCollider.bounds.center;
            }
            // fallback
            return player.position;
        }
    }


    private void Start()
    {
        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        if (player != null)
        {
            playerCollider = player.GetComponent<Collider2D>();
            playerHiding = player.GetComponent<ChairHiding>();

            playerCrouch = player.GetComponent<PlayerCrouch>();
        }

    }

    private void Update()
    {
        bool isSitting = player != null && player.CompareTag("Sitting");

        if (player == null || isDistracted || isSitting)
        {
            CanSeePlayer = false;
            return;
        }
        Vector2 directionToPlayer = PlayerTargetPoint - (Vector2)transform.position;

        float distance = directionToPlayer.magnitude;

        float angle = Vector2.Angle(
            transform.up, directionToPlayer
        );


        // Walls always block vision. Desks also block vision while crouching.
        int blockingLayers = BlockingLayers;
        if (playerCrouch != null && playerCrouch.isCrouching)
        {
            blockingLayers |= lowCoverLayer.value;
        }



        bool blocked = Physics2D.Raycast(
            transform.position,
            directionToPlayer.normalized,
            distance,
            blockingLayers
        ).collider != null;

        bool detected = distance <= viewDistance
                     && angle <= viewAngle / 2f
                     && !blocked;

        Debug.DrawLine(
            transform.position,
            PlayerTargetPoint,
            detected ? Color.green : Color.red
        );

        if (detected != CanSeePlayer)
        {
            CanSeePlayer = detected;
            Debug.Log("Player detected: " + CanSeePlayer);
        }

    }

    private bool isDistracted;


    public void setDistracted(bool distracted)
    {
        isDistracted = distracted;

        if (distracted)
            CanSeePlayer = false;

        MeshRenderer coneRenderer = GetComponent<MeshRenderer>();

        if (coneRenderer != null)
        {
            coneRenderer.enabled = !distracted;
        }
    }

}