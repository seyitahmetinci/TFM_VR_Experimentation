using System.Collections;
using UnityEngine;

/// <summary>
/// What the participant sees and hears after a fall: a black screen that fades back in and a rush of air.
/// It starts when the player has already been put back, so fall positions and timing do not change.
/// </summary>
[RequireComponent(typeof(ScreenBlackout))]
public class FallFeedback : MonoBehaviour
{
    [SerializeField] private AudioSource rushSound;

    [Tooltip("Seconds the screen stays fully black.")]
    [SerializeField] private float blackTime = 0.15f;
    [Tooltip("Seconds the picture takes to come back.")]
    [SerializeField] private float fadeTime = 0.5f;

    private ScreenBlackout blackout;

    private void Awake()
    {
        blackout = GetComponent<ScreenBlackout>();
    }

    public void Play()
    {
        if (rushSound != null) rushSound.Play();

        StopAllCoroutines();
        StartCoroutine(FadeFromBlack());
    }

    private IEnumerator FadeFromBlack()
    {
        blackout.SetDarkness(1f);
        yield return new WaitForSeconds(blackTime);

        for (float time = 0f; time < fadeTime; time += Time.deltaTime)
        {
            blackout.SetDarkness(1f - time / fadeTime);
            yield return null;
        }

        blackout.SetDarkness(0f);
    }
}
