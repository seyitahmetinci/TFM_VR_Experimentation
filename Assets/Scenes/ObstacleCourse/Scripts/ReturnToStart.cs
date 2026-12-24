using UnityEngine;

/// <summary>
/// Sits on the fall zone under the course. When the player falls into it, the fall is logged
/// and the player is put back at the respawn point.
/// </summary>
public class ReturnToStart : MonoBehaviour
{
    [Tooltip("Where the player is put back after a fall (the spawn point of the scene).")]
    [SerializeField] private Transform respawnPoint;
    [Tooltip("Optional: the blackout and sound shown after a fall.")]
    [SerializeField] private FallFeedback fallFeedback;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (respawnPoint == null)
        {
            Debug.LogError("[ReturnToStart] No respawn point assigned.", this);
            return;
        }

        // Logged before the move, so the log keeps the place where the player fell
        if (ObstacleCourseLogger.Instance != null)
            ObstacleCourseLogger.Instance.LogCaidaYReinicio(other.transform.position);

        other.transform.SetPositionAndRotation(respawnPoint.position, respawnPoint.rotation);

        if (fallFeedback != null) fallFeedback.Play();
    }
}
