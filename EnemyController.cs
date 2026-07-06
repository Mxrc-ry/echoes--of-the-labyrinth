using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    [Header("Waypoints")]
    public Transform[] waypoints;

    [Header("Movement")]
    public float idleTime = 2f;
    public float walkSpeed = 2f;
    public float chaseSpeed = 5f;

    [Header("Vision")]
    public float sightDistance = 15f;
    public float fieldOfView = 360f;
    public float eyeHeight = 1.5f;
    public float loseSightTime = 2f;

    [Header("Search")]
    public float searchTime = 6f;
    public float searchRadius = 5f;

    [Header("Attack")]
    public float attackDistance = 1.8f;
    public float attackCooldown = 1.2f;

    [Header("Hearing")]
    public float hearingDistance = 20f;

    [Header("Sounds")]
    public AudioClip idleSound;
    public AudioClip walkingSound;
    public AudioClip chasingSound;

    private NavMeshAgent agent;
    private Animator animator;
    private AudioSource audioSource;
    private Transform player;

    private int currentWaypointIndex = 0;
    private float idleTimer = 0f;
    private float loseSightTimer = 0f;
    private float searchTimer = 0f;
    private float attackTimer = 0f;

    private Vector3 lastKnownPlayerPosition;
    private Vector3 investigatePosition;

    private enum EnemyState
    {
        Idle,
        Patrol,
        Investigate,
        Chase,
        Search,
        Attack
    }

    private EnemyState currentState = EnemyState.Idle;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogError("No object with the tag Player was found.");
        }

        if (agent == null || animator == null)
        {
            Debug.LogError("Enemy needs NavMeshAgent and Animator.");
            enabled = false;
            return;
        }

        if (waypoints == null || waypoints.Length == 0)
        {
            Debug.LogWarning("Enemy has no waypoints assigned.");
            currentState = EnemyState.Idle;
            return;
        }

        GoToNextWaypoint();
    }

    private void Update()
    {
        attackTimer -= Time.deltaTime;

        switch (currentState)
        {
            case EnemyState.Idle:
                IdleState();
                break;

            case EnemyState.Patrol:
                PatrolState();
                break;

            case EnemyState.Investigate:
                InvestigateState();
                break;

            case EnemyState.Chase:
                ChaseState();
                break;

            case EnemyState.Search:
                SearchState();
                break;

            case EnemyState.Attack:
                AttackState();
                break;
        }
    }

    private void IdleState()
    {
        agent.isStopped = true;

        SetAnimation(false, false);
        PlaySound(idleSound);

        idleTimer += Time.deltaTime;

        if (CanSeePlayer())
        {
            StartChase();
            return;
        }

        if (idleTimer >= idleTime)
        {
            GoToNextWaypoint();
        }
    }

    private void PatrolState()
    {
        agent.isStopped = false;
        agent.speed = walkSpeed;

        SetAnimation(true, false);
        PlaySound(walkingSound);

        if (CanSeePlayer())
        {
            StartChase();
            return;
        }

        if (ReachedDestination())
        {
            currentState = EnemyState.Idle;
            idleTimer = 0f;
        }
    }

    private void InvestigateState()
    {
        agent.isStopped = false;
        agent.speed = walkSpeed;

        SetAnimation(true, false);
        PlaySound(walkingSound);

        if (CanSeePlayer())
        {
            StartChase();
            return;
        }

        if (ReachedDestination())
        {
            StartSearch();
        }
    }

    private void ChaseState()
    {
        if (player == null)
            return;

        agent.isStopped = false;
        agent.speed = chaseSpeed;

        SetAnimation(true, true);
        PlaySound(chasingSound);

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackDistance)
        {
            currentState = EnemyState.Attack;
            return;
        }

        if (CanSeePlayer())
        {
            lastKnownPlayerPosition = player.position;
            loseSightTimer = 0f;
            agent.SetDestination(player.position);
        }
        else
        {
            loseSightTimer += Time.deltaTime;
            agent.SetDestination(lastKnownPlayerPosition);

            if (loseSightTimer >= loseSightTime)
            {
                StartSearch();
            }
        }
    }

    private void SearchState()
    {
        agent.isStopped = false;
        agent.speed = walkSpeed;

        SetAnimation(true, false);
        PlaySound(walkingSound);

        if (CanSeePlayer())
        {
            StartChase();
            return;
        }

        searchTimer += Time.deltaTime;

        if (ReachedDestination())
        {
            Vector3 randomPoint = lastKnownPlayerPosition + Random.insideUnitSphere * searchRadius;
            randomPoint.y = lastKnownPlayerPosition.y;

            NavMeshHit navHit;

            if (NavMesh.SamplePosition(randomPoint, out navHit, searchRadius, NavMesh.AllAreas))
            {
                agent.SetDestination(navHit.position);
            }
        }

        if (searchTimer >= searchTime)
        {
            GoToNextWaypoint();
        }
    }

    private void AttackState()
    {
        if (player == null)
            return;

        agent.isStopped = true;

        SetAnimation(false, true);
        PlaySound(chasingSound);

        transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer > attackDistance)
        {
            currentState = EnemyState.Chase;
            return;
        }

        if (attackTimer <= 0f)
        {
            attackTimer = attackCooldown;
            Debug.Log("Enemy attacked the player!");
        }
    }

    private bool CanSeePlayer()
    {
        if (player == null)
            return false;

        Vector3 eyePosition = transform.position + Vector3.up * eyeHeight;
        Vector3 playerPosition = player.position + Vector3.up;

        Vector3 directionToPlayer = playerPosition - eyePosition;
        float distanceToPlayer = directionToPlayer.magnitude;

        if (distanceToPlayer > sightDistance)
            return false;

        float angle = Vector3.Angle(transform.forward, directionToPlayer);

        if (angle > fieldOfView / 2f)
            return false;

        Debug.DrawRay(eyePosition, directionToPlayer.normalized * distanceToPlayer, Color.yellow);

        RaycastHit[] hits = Physics.RaycastAll(
            eyePosition,
            directionToPlayer.normalized,
            distanceToPlayer,
            ~0,
            QueryTriggerInteraction.Collide
        );

        float closestDistance = Mathf.Infinity;
        RaycastHit closestHit = new RaycastHit();
        bool foundHit = false;

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.transform.root == transform.root)
                continue;

            if (hit.distance < closestDistance)
            {
                closestDistance = hit.distance;
                closestHit = hit;
                foundHit = true;
            }
        }

        if (!foundHit)
            return false;

        if (closestHit.collider.CompareTag("Player") || closestHit.collider.transform.root == player.root)
        {
            lastKnownPlayerPosition = player.position;
            return true;
        }

        return false;
    }

    public void HearNoise(Vector3 noisePosition)
    {
        if (agent == null)
            return;

        if (currentState == EnemyState.Chase || currentState == EnemyState.Attack)
            return;

        float distanceToNoise = Vector3.Distance(transform.position, noisePosition);

        if (distanceToNoise > hearingDistance)
            return;

        investigatePosition = noisePosition;
        lastKnownPlayerPosition = noisePosition;

        currentState = EnemyState.Investigate;

        agent.isStopped = false;
        agent.speed = walkSpeed;
        agent.SetDestination(investigatePosition);

        SetAnimation(true, false);

        Debug.Log("Enemy heard a noise.");
    }

    private void StartChase()
    {
        if (player == null)
            return;

        currentState = EnemyState.Chase;

        loseSightTimer = 0f;
        lastKnownPlayerPosition = player.position;

        agent.isStopped = false;
        agent.speed = chaseSpeed;
        agent.SetDestination(player.position);

        SetAnimation(true, true);

        Debug.Log("Enemy is chasing the player!");
    }

    private void StartSearch()
    {
        currentState = EnemyState.Search;

        searchTimer = 0f;

        agent.isStopped = false;
        agent.speed = walkSpeed;
        agent.SetDestination(lastKnownPlayerPosition);

        SetAnimation(true, false);

        Debug.Log("Enemy is searching.");
    }

    private void GoToNextWaypoint()
    {
        if (waypoints == null || waypoints.Length == 0)
            return;

        if (waypoints[currentWaypointIndex] == null)
            return;

        currentState = EnemyState.Patrol;

        agent.isStopped = false;
        agent.speed = walkSpeed;
        agent.SetDestination(waypoints[currentWaypointIndex].position);

        SetAnimation(true, false);

        currentWaypointIndex++;

        if (currentWaypointIndex >= waypoints.Length)
        {
            currentWaypointIndex = 0;
        }
    }

    private bool ReachedDestination()
    {
        if (agent.pathPending)
            return false;

        if (agent.remainingDistance > agent.stoppingDistance + 0.2f)
            return false;

        return true;
    }

    private void SetAnimation(bool walking, bool chasing)
    {
        if (animator == null)
            return;

        animator.SetBool("IsWalking", walking);
        animator.SetBool("IsChasing", chasing);
    }

    private void PlaySound(AudioClip soundClip)
    {
        if (audioSource == null || soundClip == null)
            return;

        if (!audioSource.isPlaying || audioSource.clip != soundClip)
        {
            audioSource.clip = soundClip;
            audioSource.Play();
        }
    }

    private void OnDrawGizmos()
    {
        Vector3 eyePosition = transform.position + Vector3.up * eyeHeight;

        Gizmos.color = currentState == EnemyState.Chase ? Color.red : Color.green;
        Gizmos.DrawWireSphere(transform.position, sightDistance);

        Vector3 leftRay = Quaternion.Euler(0, -fieldOfView / 2f, 0) * transform.forward;
        Vector3 rightRay = Quaternion.Euler(0, fieldOfView / 2f, 0) * transform.forward;

        Gizmos.DrawRay(eyePosition, leftRay * sightDistance);
        Gizmos.DrawRay(eyePosition, rightRay * sightDistance);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, hearingDistance);
    }
}