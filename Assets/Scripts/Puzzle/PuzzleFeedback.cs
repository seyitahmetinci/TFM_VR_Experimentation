using TFM.Puzzle;
using UnityEngine;

// The sounds of the Puzzle. It only listens to what the stands and the check button announce, and plays a sound where it happened.
// It does not decide anything about the game and does not write to the Puzzle log.
public class PuzzleFeedback : MonoBehaviour
{
    [Header("A hat is put on a stand (the same for every hat: the player does not learn yet whether it is right)")]
    public AudioClip hatPlaced;

    [Header("The check button")]
    public AudioClip buttonPressed;
    public AudioClip hatIsCorrect;   // played at each hat that is on its own stand
    public AudioClip hatIsWrong;     // played at each hat that is on another hat's stand
    public AudioClip checkPassed;
    public AudioClip checkFailed;

    [Header("Particles at each hat when the check button gives its verdict")]
    public GameObject correctEffect;
    public GameObject wrongEffect;
    [Tooltip("How far above the hat's position the particles appear (metres)")]
    public float effectHeight = 0.08f;
    [Tooltip("Seconds before a finished effect is removed")]
    public float effectLifetime = 3f;

    [Range(0f, 1f)]
    public float volume = 0.8f;

    private HatStandTrigger[] stands;
    private CheckHatsOnTouch[] checkButtons;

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

    void OnHatChecked(GameObject hat, bool isOnItsOwnStand)
    {
        Play(isOnItsOwnStand ? hatIsCorrect : hatIsWrong, hat.transform.position);
        ShowEffect(isOnItsOwnStand ? correctEffect : wrongEffect, hat.transform.position + Vector3.up * effectHeight);
    }

    void OnButtonPressed()
    {
        Play(buttonPressed, ActiveButtonPosition());
    }

    void OnCheckPassed()
    {
        Play(checkPassed, ActiveButtonPosition());
    }

    void OnCheckFailed(int correctHats, int totalHats)
    {
        Play(checkFailed, ActiveButtonPosition());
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

    void ShowEffect(GameObject effect, Vector3 position)
    {
        if (effect == null) return;

        var instance = Instantiate(effect, position, Quaternion.identity);
        Destroy(instance, effectLifetime);
    }

    void Play(AudioClip clip, Vector3 position)
    {
        if (clip != null)
            AudioSource.PlayClipAtPoint(clip, position, volume);
    }
}
