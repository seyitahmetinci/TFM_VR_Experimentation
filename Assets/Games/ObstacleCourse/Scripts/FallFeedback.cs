using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// What the participant sees and hears after a fall: a black screen that fades back in and a rush of air.
/// It starts when the player has already been put back, so fall positions and timing do not change.
/// </summary>
public class FallFeedback : MonoBehaviour
{
    [SerializeField] private AudioSource rushSound;

    [Tooltip("Seconds the screen stays fully black.")]
    [SerializeField] private float blackTime = 0.15f;
    [Tooltip("Seconds the picture takes to come back.")]
    [SerializeField] private float fadeTime = 0.5f;

    private Volume blackout;

    private void Awake()
    {
        // A post-processing volume that turns the picture black; it works on the desktop and in the headset
        var profile = ScriptableObject.CreateInstance<VolumeProfile>();
        profile.Add<ColorAdjustments>().colorFilter.Override(Color.black);

        blackout = gameObject.AddComponent<Volume>();
        blackout.sharedProfile = profile;
        blackout.isGlobal = true;
        blackout.priority = 100f; // above the colour settings of the scene
        blackout.weight = 0f;
    }

    private void OnDestroy()
    {
        if (blackout != null) Destroy(blackout.sharedProfile);
    }

    public void Play()
    {
        if (rushSound != null) rushSound.Play();

        StopAllCoroutines();
        StartCoroutine(FadeFromBlack());
    }

    private IEnumerator FadeFromBlack()
    {
        blackout.weight = 1f;
        yield return new WaitForSeconds(blackTime);

        for (float time = 0f; time < fadeTime; time += Time.deltaTime)
        {
            blackout.weight = 1f - time / fadeTime;
            yield return null;
        }

        blackout.weight = 0f;
    }
}
