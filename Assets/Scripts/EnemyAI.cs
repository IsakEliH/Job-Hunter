using System.IO;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    private enum State
    {
        Patrol,
        Chase,
        Search,
        Distracted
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

    [Header("References")]
    [SerializeField] private Transform eyes;

    [Header("Patrol")]
    public PatrolStop[] patrolStops;

    [Header("Look Around")]
    [Range(0f, 180f)]
    public float lookAngle = 60f;

    [Header("Stationary")]
    public bool isStationary = false;
    public LookAround stationaryLookAround = LookAround.LeftToRight;

    [Header("Camera")]
    public bool isCamera = false;

    [Min(0.1f)]
    public float stationaryLookTime = 4f;

    [Min(0f)]
    public float stationaryDelay = 2f;

    [Tooltip("Directions he turns to, 0 = forward, 90 = left, -90 = right, 180 = behind")]
    public float[] stationaryFacings = { 0f, 180f };
    public float stationaryTurnSpeed = 90f;   // degrees per second when turning on the spot


    [Header("Chase")]
    public float chaseSpeed = 5f;

    [Header("Search")]
    public float searchDuration = 3f;

    [Header("Debug")]
    [SerializeField] private State state = State.Patrol;

    private Animator animator;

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


    private Vector3 startPosition;
    private float startAngle;
    private float delayTimer = 0f;
    private int facingIndex = 0;


    void Start()
    {
        animator = GetComponent<Animator>();

        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;


        startPosition = transform.position;

        patrolSpeed = agent.speed;

        vision = GetComponentInChildren<EnemyVision>();
        if (eyes == null) eyes = vision.transform;
        startAngle = eyes.eulerAngles.z;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        player = playerObject.transform;

        ChangeState(State.Patrol);
    }


    void Update()
    {
        if (state == State.Distracted)
        {
            updateDistraction();
            RotateTowardsMovement();
            return;
        }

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

    void LateUpdate()
    {
        UpdateAnimation();
    }

    void UpdateAnimation()
    {
        if (animator == null)
        {
            return;
        }

        bool isWalking = agent.velocity.sqrMagnitude > 0.01f;
        Vector2 lookDirection = eyes.up;

        animator.SetBool("isWalking", isWalking);

        animator.SetFloat("InputX", lookDirection.x);
        animator.SetFloat("InputY", lookDirection.y);

        animator.SetFloat("LastInputX", lookDirection.x);
        animator.SetFloat("LastInputY", lookDirection.y);
    }

    void ChangeState(State newState)
    {
        state = newState;
        isWaiting = false;

        switch (newState)
        {
            case State.Patrol:
                agent.speed = patrolSpeed;

                GoToCurrentPoint();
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
        if (isStationary)
        {
            UpdateStationary();
            return;
        }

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
                arrivalAngle = eyes.eulerAngles.z;
            }
            else
            {
                GoToNextPoint();
            }
        }
    }

    // Helpers


    void GoToCurrentPoint()
    {
        if (isStationary)
        {
            agent.SetDestination(startPosition);
            delayTimer = stationaryDelay;
            return;
        }
        agent.SetDestination(patrolStops[currentPointIndex].point.position);
    }

    void UpdateStationary()
    {
        if (!HasArrived())
        {

            return;
        }

        if (!isWaiting)
        {
            float facingAngle = GetStationaryFacing();
            Quaternion facingRotation = Quaternion.Euler(0f, 0f, facingAngle);

            // Turn on the spot until he faces the current direction
            if (Quaternion.Angle(eyes.rotation, facingRotation) > 0.5f)
            {
                eyes.rotation = Quaternion.RotateTowards(
                    eyes.rotation,
                    facingRotation,
                    stationaryTurnSpeed * Time.deltaTime
                );
                return;
            }

            // Facing the right way: wait for the delay
            delayTimer -= Time.deltaTime;

            if (delayTimer <= 0f)
            {
                // Delay over: look around in this direction
                isWaiting = true;
                waitTimer = stationaryLookTime;
                waitDuration = stationaryLookTime;
                arrivalAngle = facingAngle;
            }

            return;
        }

        // Looking around
        waitTimer -= Time.deltaTime;

        LookAroundAtStop();

        if (waitTimer <= 0f)
        {
            // Done looking: move on to the next direction
            isWaiting = false;
            delayTimer = stationaryDelay;

            if (stationaryFacings.Length > 0)
            {
                facingIndex = (facingIndex + 1) % stationaryFacings.Length;
            }
        }
    }

    float GetStationaryFacing()
    {
        if (stationaryFacings.Length == 0)
        {
            return startAngle;
        }

        return startAngle + stationaryFacings[facingIndex];
    }

    void GoToNextPoint()
    {
        currentPointIndex = (currentPointIndex + 1) % patrolStops.Length;
        agent.SetDestination(patrolStops[currentPointIndex].point.position);
    }


    void LookAroundAtStop()
    {
        LookAround look;

        if (isStationary)
        {
            look = stationaryLookAround;
        }
        else
        {
            look = patrolStops[currentPointIndex].lookAround;
        }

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

        eyes.rotation = Quaternion.Euler(0f, 0f, angle);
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
        eyes.rotation = Quaternion.RotateTowards(
            eyes.rotation, // Where we're facing now
            targetRotation, // Where we want to face
            agent.angularSpeed * Time.deltaTime // Max degrees to turn this frame
        );
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        return;
        
        
        ChairHiding hiding = collision.gameObject.GetComponent<ChairHiding>();

        if (hiding != null && hiding.IsDisguised)
            return;
        

        GameManager.instance.gameOver();
    }





    private GameObject distractionToken;
    private float distractionTimeLeft;
    [SerializeField] private float tokenDetectionRange = 5f;


    public bool tryDistract(GameObject token)
    {
        //Is enemy AI enabled and ready to move, and if enemy is already going to a token
        if (!isActiveAndEnabled || agent == null || !agent.isOnNavMesh || state == State.Distracted)
            return false;


        float distanceToToken = Vector2.Distance(transform.position, token.transform.position);

        if (distanceToToken > tokenDetectionRange)
            return false;


        //is there a walkable spot within 0.75 units of the token
        if (!NavMesh.SamplePosition(token.transform.position, out NavMeshHit hit,
                0.75f, agent.areaMask))
            return false;

        NavMeshPath path = new NavMeshPath();

        //Can the enemy reach the spot all the way
        if (!agent.CalculatePath(hit.position, path) ||
            path.status != NavMeshPathStatus.PathComplete)
            return false;

        //Did the agent accept the route
        if (!agent.SetPath(path))
            return false;





        distractionToken = token;
        distractionTimeLeft = 5f; //Waits at token for 5 sec
        state = State.Distracted;
        agent.speed = chaseSpeed;
        agent.isStopped = false;

        if (vision != null)
        {
            vision.setDistracted(true); //cannot see player anymore
        }
        return true;
    }

    private void updateDistraction()
    {
        if (!agent.isStopped)
        {
            if (!HasArrived()) return;

            agent.isStopped = true;
        }

        distractionTimeLeft -= Time.deltaTime;

        if (distractionTimeLeft > 0) return;

        Destroy(distractionToken);
        agent.isStopped = false;

        if (vision != null)
        {
            vision.setDistracted(false);
        }
        ChangeState(State.Patrol);
    }


}
