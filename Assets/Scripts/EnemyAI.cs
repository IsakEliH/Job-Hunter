using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using System;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public enum State
    {
        Patrol,
        Chase,
        Search,
        Distracted
    }
    public State CurrentState => state;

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

    [Min(0.1f)]
    public float stationaryLookTime = 4f;

    [Min(0f)]
    public float stationaryDelay = 2f;

    [Tooltip("Directions he turns to, 0 = forward, 90 = left, -90 = right, 180 = behind")]
    public float[] stationaryFacings = { 0f, 180f };
    public float stationaryTurnSpeed = 90f;   // degrees per second when turning on the spot


    // Spread radius for vibe coders, so they don't clutter after running to the Camera
    private const float spreadRadius = 2f;

    [Header("Chase")]
    public float chaseSpeed = 5f;

    [Header("Search")]
    public float searchDuration = 3f;

    [Header("Debug")]
    [SerializeField] private State state = State.Patrol;

    private Animator animator;
    [SerializeField] private Sprite distractedSprite;
    private SpriteRenderer spriteRenderer;
    private Sprite normalSprite;
    private static readonly List<EnemyAI> allEnemies = new List<EnemyAI>();

    private NavMeshAgent agent;
    [SerializeField, Min(0.1f)] private float footstepDistance = 1.6f;
    private float distanceSinceFootstep;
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


    // Enemy joins the list when turned on 
    void OnEnable()
    {
        allEnemies.Add(this);
    }

    // Enemy leaves the list when turned off
    void OnDisable()
    {
        allEnemies.Remove(this);
    }

    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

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
            bool wasPatrolling = state == State.Patrol;
            ChangeState(State.Chase);

            if (wasPatrolling)
            {
                AudioManager.Instance?.PlayEnemySpottedSound();
            }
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
        UpdateFootsteps();
    }

    void UpdateAnimation()
    {
        if (animator == null || !animator.enabled)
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

    public static HashSet<EnemyAI> GetEnemiesSeeingPlayer()
    {
        var observers = new HashSet<EnemyAI>();
        foreach (EnemyAI enemy in allEnemies)
        {
            if (enemy != null && enemy.vision != null && enemy.vision.CanSeePlayer)
            {
                observers.Add(enemy);
            }
        }
        return observers;
    }

    public static void AlertGuards(Vector2 playerPosition)
    {
        List<EnemyAI> responders = new List<EnemyAI>();

        foreach (EnemyAI enemy in allEnemies)
        {
            if (enemy.CanRespondToAlarm()) responders.Add(enemy);
        }

        for (int i = 0; i < responders.Count; i++)
        {
            Vector2 offset = Vector2.zero;

            // first guard goes to the exact spot, the others spread around
            if (i > 0)
            {
                int ringCount = responders.Count - 1;
                float angle = (i - 1) * (Mathf.PI * 2f / ringCount);

                offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * spreadRadius;
            }

            responders[i].HearAlarm(playerPosition, offset);
        }
    }

    public bool CanRespondToAlarm()
    {
        // instance check
        if (!isActiveAndEnabled || agent == null || !agent.isOnNavMesh) return false;

        if (state == State.Chase) return false;

        if (state == State.Distracted) return false;

        return true;
    }

    public void HearAlarm(Vector2 playerPosition, Vector2 offset)
    {
        Vector2 spot = playerPosition + offset;

        // Find the closest walkable spot on the NavMesh
        if (NavMesh.SamplePosition(spot, out NavMeshHit hit, spreadRadius, agent.areaMask))
        {
            lastSeenPosition = hit.position;
        }
        else lastSeenPosition = playerPosition;

        ChangeState(State.Search);
        agent.speed = chaseSpeed;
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

        if (CaughtManager.Instance != null)
        {
            CaughtManager.Instance.PlayerCaught(this);
        }
        else GameManager.instance.gameOver();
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




        AudioManager.Instance?.PlayTokenDetectedSound();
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

    public void DistractInPlace(float seconds)
    {
        if (!isActiveAndEnabled || agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh)
            return;

        // Keep a token that was already picked up so it is cleaned up on recovery.
        if (state != State.Distracted || !agent.isStopped)
            distractionToken = null;

        distractionTimeLeft = seconds;
        state = State.Distracted;
        agent.ResetPath();
        SitDown();

        if (vision != null)
        {
            vision.setDistracted(true);
        }
    }

    private void SitDown()
    {
        agent.isStopped = true;

        // A second distraction can refresh the timer while the enemy is seated.
        if (normalSprite != null || distractedSprite == null || spriteRenderer == null)
            return;

        normalSprite = spriteRenderer.sprite;
        if (animator != null) animator.enabled = false;
        spriteRenderer.sprite = distractedSprite;
    }

    private void updateDistraction()
    {
        if (!agent.isStopped)
        {
            if (!HasArrived()) return;

            SitDown();
        }

        distractionTimeLeft -= Time.deltaTime;

        if (distractionTimeLeft > 0) return;

        // Stand up and restore normal animation
        if (normalSprite != null)
        {
            spriteRenderer.sprite = normalSprite;
            if (animator != null) animator.enabled = true;
            normalSprite = null;
        }
        if (distractionToken != null)
        {
            Destroy(distractionToken);
        }
        agent.isStopped = false;

        if (vision != null)
        {
            vision.setDistracted(false);
        }

        ChangeState(State.Patrol);
    }


    private void UpdateFootsteps()
    {
        if (agent.velocity.sqrMagnitude <= 0.01f)
        {
            distanceSinceFootstep = 0f;
            return;
        }

        distanceSinceFootstep += agent.velocity.magnitude * Time.deltaTime;

        if (distanceSinceFootstep >= footstepDistance)
        {
            distanceSinceFootstep %= footstepDistance;
            AudioManager.Instance?.PlayEnemyFootstepSound();
        }
    }
}
