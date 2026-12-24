using UnityEngine;

/// <summary>
/// Exit volume of a maze. Reports the player to the session controller, which decides whether a goal counts right now.
/// </summary>
public class GoalTrigger : MonoBehaviour
{
    // The round ends the moment the player steps into the exit, not after standing in it
    void OnTriggerEnter(Collider other)
    {
        ReportIfPlayer(other);
    }

    // Backup for a player who is already inside the volume when the controller starts waiting for the goal
    void OnTriggerStay(Collider other)
    {
        ReportIfPlayer(other);
    }

    static void ReportIfPlayer(Collider other)
    {
        if (other.CompareTag("Player"))
            NavigationSessionController.Instance.NotifyGoalReached();
    }
}
