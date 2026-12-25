using UnityEngine;
using UnityEngine.AI;

/// <summary>Agent guide: a character that walks the path to the exit and waits whenever the player falls behind.</summary>
public class GuideAgentController : MonoBehaviour
{
    [SerializeField] private NavigationPathManager pathManager;

    [Header("Behavior Settings")]
    [SerializeField] private float maxDistance = 3f;
    [SerializeField] private float rotationSpeed = 2f;
    [SerializeField] private float turnThreshold = 10f;

    Transform player;
    NavMeshAgent agent;
    Animator animator;

    Vector3[] pathPoints;
    int currentIndex;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        // The script turns the character itself, so the agent must not
        agent.updateRotation = false;

        pathPoints = pathManager.GetPathCorners();
        if (pathPoints == null || pathPoints.Length < 2)
        {
            Debug.LogError("GuideAgentController: the path is empty, the guide stays where it is.");
            enabled = false;
            return;
        }

        // Begin one step ahead of the player. The first corner of the path is the start itself,
        // which is now behind the guide, so it heads for the second one.
        Transform start = pathManager.startPoint;
        agent.Warp(start.position + start.forward);
        currentIndex = 1;

        MoveToNextPoint();
    }

    void Update()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer > maxDistance)
            WaitForPlayer();
        else
            WalkAlongPath();

        // Reached the current corner: head for the next one
        if (!agent.pathPending && agent.remainingDistance < 0.2f)
        {
            currentIndex++;

            if (currentIndex < pathPoints.Length)
                MoveToNextPoint();
        }

        float speed = agent.hasPath && !agent.isStopped ? 1f : agent.velocity.magnitude;
        animator.SetFloat("Speed", speed);
    }

    /// <summary>Stand still and look at the player until they catch up.</summary>
    void WaitForPlayer()
    {
        agent.isStopped = true;

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0;

        if (toPlayer != Vector3.zero && Vector3.Angle(transform.forward, toPlayer) > turnThreshold)
            TurnTowards(toPlayer);
    }

    void WalkAlongPath()
    {
        if (agent.isStopped)
        {
            agent.isStopped = false;

            if (currentIndex < pathPoints.Length)
                MoveToNextPoint();
        }

        Vector3 toTarget = agent.steeringTarget - transform.position;
        toTarget.y = 0;

        if (toTarget.magnitude > 0.1f)
            TurnTowards(toTarget);
    }

    void TurnTowards(Vector3 direction)
    {
        Quaternion target = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.deltaTime * rotationSpeed);
    }

    void MoveToNextPoint()
    {
        agent.SetDestination(pathPoints[currentIndex]);
    }
}
