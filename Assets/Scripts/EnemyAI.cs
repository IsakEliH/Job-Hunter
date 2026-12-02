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
        bool canSeePlayer = vision != null && vision.canSeePlayer;

        if (canSeePlayer && state != State.Chase)
        {
            ChangeState(State.Chase);
        }

        switch (state)
        {
            case State.Patrol:
                UpdatePatrol();
                break;

            case State.Chase:
                UpdateChase(canSeePlayer);
                break;

            case State.Search:
                UpdateSearch();
                break;
        }
        RotateTowardsMovement();

        // if (!agent.pathPending && agent.remainingDistance < 0.1f)
        // {
        //     currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
        //     agent.SetDestination(patrolPoints[currentPointIndex].position);
        // }
    }

    void ChangeState(State newState)
    {
        state = newState;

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
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
            agent.SetDestination(patrolPoints[currentPointIndex].position);
        }
    }

    void UpdateChase(bool canSeePlayer)
    {
        if (canSeePlayer)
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
        if (agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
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


    void RotateTowardsMovement()
    {
        Vector2 velocity = agent.velocity;

        if (velocity.sqrMagnitude < 0.01f)
        {
            // Standing still
            return;
        }

        // -90 because the enemy's forward is transform.up, not transform.right
        float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg - 90f;
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle);

        // Uses the Angular Speed from the Nav Mesh Agent (degrees per second)
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            agent.angularSpeed * Time.deltaTime
        );
    }

}
