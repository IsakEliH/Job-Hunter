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

    public enum LookAround
    {
        None,
        LeftToRight,
        RightToLeft
    }

    [System.Serializable]
    public struct PatrolStop
    {
        public Transform point;

        [Min(0f)]
        public float waitTime;

        public LookAround lookAround;
    }


    [Header("Patrol")]
    public PatrolStop[] patrolStops;

    [Header("Look Around")]
    [Range(0f, 180f)]
    public float lookAngle = 60f;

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
    private float waitDuration = 0f;
    private float arrivalAngle = 0f;

    void Start()
    {

        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;

        agent.SetDestination(patrolStops[currentPointIndex].point.position);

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
                agent.SetDestination(patrolStops[currentPointIndex].point.position);
                break;

            case State.Chase:
                agent.speed = chaseSpeed;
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

            LookAroundAtStop();

            if (waitTimer <= 0f)
            {
                isWaiting = false;
                GoToNextPoint();
            }
            return;
        }

        if (HasArrived())
        {
            float waitTime = patrolStops[currentPointIndex].waitTime;

            if (waitTime > 0f)
            {
                isWaiting = true;
                waitTimer = waitTime;
                waitDuration = waitTime;
                arrivalAngle = transform.eulerAngles.z;
            }
            else
            {
                GoToNextPoint();
            }
        }
    }

    void GoToNextPoint()
    {
        currentPointIndex = (currentPointIndex + 1) % patrolStops.Length;
        agent.SetDestination(patrolStops[currentPointIndex].point.position);
    }


    void LookAroundAtStop()
    {
        LookAround look = patrolStops[currentPointIndex].lookAround;

        if (look == LookAround.None)
        {
            return;
        }

        float progress = 1f - (waitTimer / waitDuration);
        progress = Mathf.Clamp01(progress);

        float sweep = Mathf.Sin(progress * Mathf.PI * 2f);

        sweep = sweep * 1.5f;
        sweep = Mathf.Clamp(sweep, -1f, 1f);

        float direction = 1f;

        if (look == LookAround.RightToLeft)
        {
            direction = -1f;
        }

        float angle = arrivalAngle + sweep * lookAngle * direction;

        transform.rotation = Quaternion.Euler(0f, 0f, angle);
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
        if (isWaiting)
        {
            return;
        }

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
