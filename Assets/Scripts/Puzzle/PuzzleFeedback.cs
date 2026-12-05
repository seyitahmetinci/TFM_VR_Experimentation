using TFM.Puzzle;
using UnityEngine;

// The sounds of the Puzzle. It only listens to what the stands and the check button announce, and plays a sound where it happened.
// It does not decide anything about the game and does not write to the Puzzle log.
public class PuzzleFeedback : MonoBehaviour
{
    [Header("A hat is put on a stand")]
    public AudioClip hatPlaced;
    public AudioClip placedCorrect;
    public AudioClip placedWrong;

    [Header("The check button")]
    public AudioClip buttonPressed;
    public AudioClip checkPassed;
    public AudioClip checkFailed;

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
            }
        }
    }

    // The hat has just been snapped to the stand, so its position is where the sound belongs
    void OnHatPlaced(GameObject hat, PlacementResult result)
    {
        if (result == PlacementResult.Ignored) return;

        Vector3 position = hat.transform.position;
        Play(hatPlaced, position);
        Play(result == PlacementResult.Correct ? placedCorrect : placedWrong, position);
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

    void Play(AudioClip clip, Vector3 position)
    {
        if (clip != null)
            AudioSource.PlayClipAtPoint(clip, position, volume);
    }
}
