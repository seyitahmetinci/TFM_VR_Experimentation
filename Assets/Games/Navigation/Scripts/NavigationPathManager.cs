using System.Linq;
using UnityEngine;
using UnityEngine.AI;

/// <summary>Knows the start and the exit of the current maze and computes the shortest NavMesh path between them.</summary>
public class NavigationPathManager : MonoBehaviour
{
    public Transform startPoint;
    public Transform goalPoint;

    const string MazeExitTag = "MazeExit";

    /// <summary>Sets <see cref="goalPoint"/> to the exit of the maze that is active right now.</summary>
    public void AssignGoalFromMazeExit()
    {
        goalPoint = FindMazeExit();
    }

    /// <summary>
    /// The active object tagged MazeExit. Mazes that are switched off do not count,
    /// so with one maze active this is the exit of that maze.
    /// </summary>
    public static Transform FindMazeExit()
    {
        GameObject[] exits = GameObject.FindGameObjectsWithTag(MazeExitTag);

        if (exits.Length == 0)
        {
            Debug.LogWarning($"NavigationPathManager: no active object tagged '{MazeExitTag}' found.");
            return null;
        }

        if (exits.Length > 1)
            Debug.LogWarning($"NavigationPathManager: {exits.Length} active objects tagged '{MazeExitTag}', using '{exits[0].name}'.");

        return exits[0].transform;
    }

    /// <summary>The corners of the shortest path from the start to the exit, or null when there is none.</summary>
    public Vector3[] GetPathCorners()
    {
        if (startPoint == null || goalPoint == null)
        {
            Debug.LogError("NavigationPathManager: start or goal is missing.");
            return null;
        }

        if (!TrySampleNavMesh(startPoint.position, out Vector3 start))
        {
            Debug.LogError("NavigationPathManager: the start point is not on (or near) the NavMesh.");
            return null;
        }

        if (!TrySampleNavMesh(goalPoint.position, out Vector3 goal))
        {
            Debug.LogError("NavigationPathManager: the exit is not on (or near) the NavMesh.");
            return null;
        }

        var path = new NavMeshPath();
        if (!NavMesh.CalculatePath(start, goal, NavMesh.AllAreas, path) || path.status != NavMeshPathStatus.PathComplete)
        {
            Debug.LogError($"NavigationPathManager: no complete path from the start to the exit (status {path.status}).");
            return null;
        }

        return path.corners;
    }

    static bool TrySampleNavMesh(Vector3 world, out Vector3 snapped)
    {
        bool found = NavMesh.SamplePosition(world, out NavMeshHit hit, 4f, NavMesh.AllAreas);
        snapped = found ? hit.position : world;
        return found;
    }
}
