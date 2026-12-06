using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;

public class EndGameTeleport : MonoBehaviour
{
    public string sceneToLoad = "";
    private bool isTeleporting = false;

    private void OnTriggerEnter(Collider other)
    {
        // Only the player (XR rig or a VR controller) counts
        if ((other.CompareTag("Player") || other.GetComponent<XRController>()) && !isTeleporting)
        {
            // Stop the timer; it also writes the end of the course to the log
            Cronometer cronometer = FindFirstObjectByType<Cronometer>();
            if (cronometer != null)
            {
                cronometer.DetenerCronometro();
            }

            if (!string.IsNullOrEmpty(sceneToLoad))
            {
                StartCoroutine(TeleportAfterDelay(1f)); // Wait 1 second before loading the next scene
            }
        }
    }

    private IEnumerator TeleportAfterDelay(float delay)
    {
        isTeleporting = true;
        yield return new WaitForSeconds(delay);

        if (SceneTracker.Instance != null)
        {
            SceneTracker.Instance.PreviousGame = GameType.ObstacleCourse;
        }

        SceneManager.LoadScene(sceneToLoad);
    }

}
