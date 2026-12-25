using System.Collections;
using TFM.Puzzle;
using UnityEngine;

// The sounds of the Puzzle. It only listens to what the stands and the check button announce, and plays a sound where it happened.
// It does not decide anything about the game and does not write to the Puzzle log.
public class PuzzleFeedback : MonoBehaviour
{
    [Header("A hat is put on a stand (the same for every hat: the player does not learn yet whether it is right)")]
    [SerializeField] private AudioClip hatPlaced;

    [Header("The check button")]
    [SerializeField] private AudioClip buttonPressed;
    [SerializeField] private AudioClip hatIsCorrect;   // played at each hat that is on its own stand
    [SerializeField] private AudioClip hatIsWrong;     // played at each hat that is on another hat's stand
    [SerializeField] private AudioClip checkPassed;
    [SerializeField] private AudioClip checkFailed;

    [Header("Particles at each hat when the check button gives its verdict")]
    [SerializeField] private GameObject correctEffect;
    [SerializeField] private GameObject wrongEffect;
    [Tooltip("How far above the top of the hat the particles appear (metres)")]
    [SerializeField] private float effectHeight = 0.04f;
    [Tooltip("Seconds before a finished effect is removed")]
    [SerializeField] private float effectLifetime = 3f;

    [Header("Order of the verdict (so that each sound can be heard on its own)")]
    [Tooltip("Seconds after the press before the first hat's verdict")]
    [SerializeField] private float firstVerdictDelay = 0.25f;
    [Tooltip("Seconds between the verdicts of two hats")]
    [SerializeField] private float secondsBetweenHats = 0.15f;
    [Tooltip("Seconds between the last hat's verdict and the overall result")]
    [SerializeField] private float resultDelayAfterHats = 0.2f;

    [Range(0f, 1f)]
    [SerializeField] private float volume = 1f;
    [Tooltip("0 = heard the same everywhere, 1 = fades with distance and comes from the side where it happened")]
    [Range(0f, 1f)]
    [SerializeField] private float spatialBlend = 0.3f;

    private HatStandTrigger[] stands;
    private CheckHatsOnTouch[] checkButtons;
    private int hatsAnnouncedThisPress;

    void Start()
    {
        stands = FindObjectsByType<HatStandTrigger>(FindObjectsInactive.Include);
        foreach (var stand in stands)
            stand.HatPlaced += OnHatPlaced;

        // There is a button for each variant, and which one is active is decided while the scene starts, so listen to both
        checkButtons = FindObjectsByType<CheckHatsOnTouch>(FindObjectsInactive.Include);
        foreach (var button in checkButtons)
        {
            button.Pressed += OnButtonPressed;
            button.CheckPassed += OnCheckPassed;
            button.CheckFailed += OnCheckFailed;
            button.HatChecked += OnHatChecked;
        }
    }

    void OnDestroy()
    {
        if (stands != null)
        {
            foreach (var stand in stands)
            {
                if (stand != null) stand.HatPlaced -= OnHatPlaced;
            }
        }

        if (checkButtons != null)
        {
            foreach (var button in checkButtons)
            {
                if (button == null) continue;

                button.Pressed -= OnButtonPressed;
                button.CheckPassed -= OnCheckPassed;
                button.CheckFailed -= OnCheckFailed;
                button.HatChecked -= OnHatChecked;
            }
        }
    }

    // The hat has just been snapped to the stand, so its position is where the sound belongs.
    // Right or wrong is not told here: the player only finds out when pressing the check button.
    void OnHatPlaced(GameObject hat, PlacementResult result)
    {
        if (result == PlacementResult.Ignored) return;

        Play(hatPlaced, hat.transform.position);
    }

    // The button announces everything in the same moment (the press, each hat, the result), and sounds that start together
    // cover each other, so they are spread out in time: the press, then the hats one after the other, then the result
    void OnHatChecked(GameObject hat, bool isOnItsOwnStand)
    {
        float delay = firstVerdictDelay + hatsAnnouncedThisPress * secondsBetweenHats;
        hatsAnnouncedThisPress++;
        StartCoroutine(AnnounceHat(hat, isOnItsOwnStand, delay));
    }

    IEnumerator AnnounceHat(GameObject hat, bool isOnItsOwnStand, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (hat == null) yield break;

        Play(isOnItsOwnStand ? hatIsCorrect : hatIsWrong, hat.transform.position);
        ShowEffect(isOnItsOwnStand ? correctEffect : wrongEffect, AboveTheHat(hat));
    }

    void OnButtonPressed()
    {
        hatsAnnouncedThisPress = 0;
        Play(buttonPressed, ActiveButtonPosition());
    }

    void OnCheckPassed()
    {
        StartCoroutine(PlayAfter(checkPassed, ResultDelay()));
    }

    void OnCheckFailed(int correctHats, int totalHats)
    {
        StartCoroutine(PlayAfter(checkFailed, ResultDelay()));
    }

    float ResultDelay()
    {
        return firstVerdictDelay + hatsAnnouncedThisPress * secondsBetweenHats + resultDelayAfterHats;
    }

    IEnumerator PlayAfter(AudioClip clip, float delay)
    {
        Vector3 position = ActiveButtonPosition();
        yield return new WaitForSeconds(delay);
        Play(clip, position);
    }

    // The events do not say which button was pressed, but only the active one can be
    Vector3 ActiveButtonPosition()
    {
        foreach (var button in checkButtons)
        {
            if (button != null && button.isActiveAndEnabled)
                return button.transform.position;
        }

        return transform.position;
    }

    // The hat's own position is inside the hat, so the particles would be hidden; start them just above its top instead
    Vector3 AboveTheHat(GameObject hat)
    {
        Bounds bounds = new Bounds(hat.transform.position, Vector3.zero);
        foreach (var meshRenderer in hat.GetComponentsInChildren<MeshRenderer>())
            bounds.Encapsulate(meshRenderer.bounds);

        return new Vector3(bounds.center.x, bounds.max.y + effectHeight, bounds.center.z);
    }

    void ShowEffect(GameObject effect, Vector3 position)
    {
        if (effect == null) return;

        var instance = Instantiate(effect, position, Quaternion.identity);
        Destroy(instance, effectLifetime);
    }

    void Play(AudioClip clip, Vector3 position)
    {
        if (clip == null) return;

        // Like PlayClipAtPoint, but mostly not fading with distance, so it is heard clearly wherever the player stands
        var sound = new GameObject("Puzzle sound: " + clip.name);
        sound.transform.position = position;

        var source = sound.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = volume;
        source.spatialBlend = spatialBlend;
        source.minDistance = 2f;
        source.Play();

        Destroy(sound, clip.length + 0.1f);
    }
}
