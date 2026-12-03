using Microsoft.Extensions.Logging.Abstractions;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    private enum State
    {
        Patrol,
        Chase,
        Search
    }


    [Header("Patrol")]
    public Transform[] patrolPoints;

    [Header("Chase")]
    public float chaseSpeed = 5f;

    [Header("Search")]
    public float searchDuration = 3f;

    [Header("Debug")]
    [SerializeField] private State state = State.Patrol;

    private NavMeshAgent agent;
    private EnemyVision vision;
    private Transform player;

    private float patrolSpeed;
    private int currentPointIndex = 0;
    private Vector3 lastSeenPosition;
    private float searchTimer = 0f;
    private float waitTimer = 0f;
    private bool isWaiting = false;

    void Start()
    {

        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;

        agent.SetDestination(patrolPoints[currentPointIndex].position);

        patrolSpeed = agent.speed;

        vision = GetComponentInChildren<EnemyVision>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        player = playerObject.transform;

        ChangeState(State.Patrol);
    }

    // Update is called once per frame
    void Update()
    {
        bool CanSeePlayer = vision != null && vision.CanSeePlayer;

        if (CanSeePlayer && state != State.Chase)
        {
            ChangeState(State.Chase);
        }

        switch (state)
        {
            case State.Patrol:
                UpdatePatrol();
                break;

            case State.Chase:
                UpdateChase(CanSeePlayer);
                break;

            case State.Search:
                UpdateSearch();
                break;
        }
        RotateTowardsMovement();

    }

    void ChangeState(State newState)
    {
        state = newState;
        isWaiting = false;

        switch (newState)
        {
            case State.Patrol:
                agent.speed = patrolSpeed;
                agent.SetDestination(patrolPoints[currentPointIndex].position);
                break;

            case State.Chase:
                agent.speed = chaseSpeed;
                //
                break;

            case State.Search:
                searchTimer = searchDuration;
                agent.SetDestination(lastSeenPosition);
                break;
        }
    }


    void UpdatePatrol()
    {
        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;

            if (waitTimer <= 0f)
            {
                isWaiting = false;
                GoToNextPoint();
            }
            return;
        }

        if (HasArrived())
        {
            float waitTime = GetWaitTime(patrolPoints[currentPointIndex]);

            if (waitTime > 0f)
            {
                isWaiting = true;
                waitTimer = waitTime;
            }
            else
            {
                GoToNextPoint();
            }
        }
    }

    void GoToNextPoint()
    {
        currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
        agent.SetDestination(patrolPoints[currentPointIndex].position);
    }

    float GetWaitTime(Transform point)
    {
        PatrolPoint patrolPoint = point.GetComponent<PatrolPoint>();

        if (patrolPoint == null)
        {
            return 0f;
        }
        return patrolPoint.waitTime;
    }

    void UpdateChase(bool CanSeePlayer)
    {
        if (CanSeePlayer)
        {
            lastSeenPosition = player.position;
            agent.SetDestination(lastSeenPosition);
        }
        else
        {
            ChangeState(State.Search);
        }
    }

    void UpdateSearch()
    {
        if (!HasArrived())
        {
            // Still walking to the last seen position
            return;
        }

        searchTimer -= Time.deltaTime;

        if (searchTimer <= 0f)
        {
            ChangeState(State.Patrol);
        }
    }

    bool HasArrived()
    {
        return !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f;
    }

    void RotateTowardsMovement()
    {
        Vector2 velocity = agent.velocity;

        if (velocity.sqrMagnitude < 0.01f)
        {
            // Standing still
            return;
        }

        // Get the angle of the movement direction
        float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg - 90f;
        // Turn the angle into rotation
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle);

        // Uses the Angular Speed from the Nav Mesh Agent (degrees per second)
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, // Where we're facing now
            targetRotation, // Where we want to face
            agent.angularSpeed * Time.deltaTime // Max degrees to turn this frame
        );
    }

}
