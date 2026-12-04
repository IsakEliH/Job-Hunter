using UnityEngine;

public class EnemyVision : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float viewDistance = 6f;
    [SerializeField] private float viewAngle = 90f;
    [SerializeField] private LayerMask obstacleLayer;

    public bool CanSeePlayer { get; private set; }
    public float ViewDistance => viewDistance;
    public float ViewAngle => viewAngle;
    public LayerMask ObstacleLayer => obstacleLayer;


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
    }

    private void Update()
    {
        if (player == null)
        {
            CanSeePlayer = false;
            return;
        }
        Vector2 directionToPlayer = player.position - transform.position;

        float distance = directionToPlayer.magnitude;

        float angle = Vector2.Angle(
            transform.up, directionToPlayer
        );

        bool blocked = Physics2D.Raycast(
            transform.position,
            directionToPlayer.normalized,
            distance,
            obstacleLayer
        ).collider != null;

        bool detected = distance <= viewDistance
                     && angle <= viewAngle / 2f
                     && !blocked;

        Debug.DrawLine(
            transform.position,
            player.position,
            detected ? Color.green : Color.red
        );

        if (detected != CanSeePlayer)
        {
            CanSeePlayer = detected;
            Debug.Log("Player detected: " + CanSeePlayer);
        }
        
        Debug.Log($"dist {distance:F1}/{viewDistance}  angle {angle:F1}/{viewAngle / 2f}  blocked {blocked}");
    }
}