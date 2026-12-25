using UnityEngine;
using UnityEngine.AI;

/// <summary>Verbal guide: says the next turn out loud as the player follows the path to the exit.</summary>
public class VerbalInstructionGenerator : MonoBehaviour
{
    enum Direction { Forward, Left, Right, Back }

    [SerializeField] private NavigationPathManager pathManager;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip goForward;
    [SerializeField] private AudioClip turnLeft;
    [SerializeField] private AudioClip turnRight;
    [SerializeField] private AudioClip turnAround;
    [SerializeField] private AudioClip keepGoingForward;
    [SerializeField] private AudioClip wrongWay;
    [SerializeField] private AudioClip destinationReached;

    [Header("Settings")]
    [SerializeField] private float triggerDistance = 1.5f;
    [SerializeField] private float offPathTimeLimit = 2f;
    [SerializeField] private float repeatDelay = 5f;

    [Header("Forward Control")]
    [SerializeField] private float minForwardDistance = 4f;
    [SerializeField] private float forwardCooldown = 5f;

    Transform player;
    Transform playerCamera;
    AudioSource audioSource;

    Vector3[] pathCorners;
    int currentIndex = 1;

    float lastInstructionTime;
    float lastForwardTime = -10f;
    float lastDistanceToTarget = float.PositiveInfinity;
    float offPathTimer;
    bool isOffPath;
    bool hasReachedDestination;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerCamera = Camera.main.transform;
        audioSource = gameObject.AddComponent<AudioSource>();

        // The corners of the path: start, every turn, destination
        pathCorners = pathManager.GetPathCorners();
    }

    void Update()
    {
        if (pathCorners == null || pathCorners.Length < 2)
            return;

        // Last corner reached: say it once
        if (currentIndex >= pathCorners.Length - 1)
        {
            if (!hasReachedDestination)
            {
                hasReachedDestination = true;
                Speak(destinationReached, "Destination reached");
            }

            return;
        }

        float distance = Vector3.Distance(player.position, pathCorners[currentIndex]);
        Direction dir = GetDirection(pathCorners[currentIndex]);

        // Getting farther from the next corner for too long means the player is going the wrong way
        if (distance > lastDistanceToTarget + 0.2f)
        {
            offPathTimer += Time.deltaTime;

            if (!isOffPath && offPathTimer > offPathTimeLimit)
            {
                isOffPath = true;

                Speak(wrongWay, "Wrong way");
                SpeakDirection(dir);
                RecalculatePath();
            }
        }
        else
        {
            offPathTimer = 0f;
            isOffPath = false;
        }

        lastDistanceToTarget = distance;

        // Close enough to the corner: announce the direction after it and aim at the next corner.
        // triggerDistance 1-2 is ideal; 3 announces too early; 0.2 only when standing on the corner (too late).
        if (distance < triggerDistance)
        {
            SpeakDirection(GetDirection(pathCorners[currentIndex + 1]));
            currentIndex++;
            lastInstructionTime = Time.time;
            return;
        }

        // Only talk in a long straight corridor
        if (dir == Direction.Forward
            && distance > minForwardDistance
            && Time.time - lastForwardTime > forwardCooldown)
        {
            Speak(keepGoingForward, "Keep going forward");
            lastForwardTime = Time.time;
            return;
        }

        // Repeat the instruction in case the player did not understand it
        if (Time.time - lastInstructionTime > repeatDelay)
        {
            SpeakDirection(dir);
            lastInstructionTime = Time.time;
        }
    }

    /// <summary>Where the target is, seen from where the player looks.</summary>
    Direction GetDirection(Vector3 target)
    {
        Vector3 toTarget = target - player.position;
        Vector3 forward = playerCamera.forward;

        forward.y = 0;
        toTarget.y = 0;

        // 0 = ahead, positive = right, negative = left, +-180 = behind
        float angle = Vector3.SignedAngle(forward, toTarget, Vector3.up);

        if (angle > 150f || angle < -150f) return Direction.Back;
        if (angle > 30f) return Direction.Right;
        if (angle < -30f) return Direction.Left;
        return Direction.Forward;
    }

    void SpeakDirection(Direction dir)
    {
        if (dir == Direction.Left) Speak(turnLeft, "Turn left");
        else if (dir == Direction.Right) Speak(turnRight, "Turn right");
        else if (dir == Direction.Back) Speak(turnAround, "Turn around");
        else Speak(goForward, "Go forward");
    }

    void Speak(AudioClip clip, string text)
    {
        Debug.Log("[VOICE] " + text);

        if (clip == null)
            return;

        audioSource.Stop();
        audioSource.PlayOneShot(clip);
    }

    void RecalculatePath()
    {
        NavMeshPath newPath = new NavMeshPath();
        NavMesh.CalculatePath(player.position, pathCorners[pathCorners.Length - 1], NavMesh.AllAreas, newPath);

        pathCorners = newPath.corners;
        currentIndex = 1;
    }
}
