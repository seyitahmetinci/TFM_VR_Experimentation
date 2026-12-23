using UnityEngine;

/// <summary>
/// Exit volume of a maze. Reports the player to the session controller, which decides whether a goal counts right now.
/// </summary>
public class GoalTrigger : MonoBehaviour
{
    // Stay (not Enter), so a player who is still inside the volume when round 2 starts is counted as well
    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
            NavigationSessionController.Instance.NotifyGoalReached();
    }
}
