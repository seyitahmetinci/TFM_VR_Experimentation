using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;

public class EndGameTeleport : MonoBehaviour
{
    public string sceneToLoad = "";

    [Tooltip("Optional sound for reaching the end.")]
    [SerializeField] private AudioSource finishSound;
    [Tooltip("Optional. Darkens the picture before the next scene appears.")]
    [SerializeField] private ScreenBlackout blackout;
    [Tooltip("Seconds between reaching the end and the next scene.")]
    [SerializeField] private float leaveTime = 1f;
    [Tooltip("Optional. The beam over the pad brightens when the player arrives.")]
    [SerializeField] private PortalGlow portalGlow;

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
                if (finishSound != null) finishSound.Play();
                if (portalGlow != null) portalGlow.SetPlayerOnPad(true);
                StartCoroutine(LeaveCourse());
            }
        }
    }

    // The next scene loads in the background while the picture fades out, so the player never sees it stick
    private IEnumerator LeaveCourse()
    {
        isTeleporting = true;

        if (SceneTracker.Instance != null)
        {
            SceneTracker.Instance.PreviousGame = GameType.ObstacleCourse;
        }

        AsyncOperation load = SceneManager.LoadSceneAsync(sceneToLoad);
        load.allowSceneActivation = false;

        for (float time = 0f; time < leaveTime; time += Time.deltaTime)
        {
            if (blackout != null) blackout.SetDarkness(time / leaveTime);
            yield return null;
        }

        if (blackout != null) blackout.SetDarkness(1f);
        yield return null; // draw the black picture before the scene changes

        load.allowSceneActivation = true;
    }
}
