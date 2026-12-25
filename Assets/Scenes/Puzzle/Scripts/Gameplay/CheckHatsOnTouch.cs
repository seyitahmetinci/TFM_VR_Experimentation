using TFM.Puzzle;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(Collider))]
public class CheckHatsOnTouch : MonoBehaviour
{
    [Header("Configuration")]
    [Tooltip("Hats in the scene")]
    [SerializeField] private GameObject[] hats;

    [Tooltip("Hat stands")]
    [SerializeField] private HatStandTrigger[] hatStands;

    [Tooltip("Delay before changing scene if all are correct")]
    [SerializeField] private float sceneChangeDelay = 2f;

    [Tooltip("Cooldown in seconds between checks")]
    [SerializeField] private float checkCooldown = 0.5f;

    [Tooltip("Seconds the wrong hats stay on their stands, so the player sees the result, before they go back to where they started (0 = at once)")]
    [SerializeField] private float wrongHatsReturnDelay = 1.5f;

    [Tooltip("Seconds the wrong hats take to glide back to where they started (0 = they jump there at once)")]
    [SerializeField] private float wrongHatsGlideSeconds = 0.6f;

    // Announcements for whoever wants to react (sounds, lights, particles, ...)
    public event System.Action Pressed;                  // every press that is accepted (not during the cooldown)
    public event System.Action CheckPassed;              // all hats are right
    public event System.Action<int, int> CheckFailed;    // correct hats, total hats
    public event System.Action<GameObject, bool> HatChecked;  // for each hat on a stand: the hat and whether it is on its own stand

    private Dictionary<GameObject, Vector3> initialHatPositions;
    private Dictionary<GameObject, Quaternion> initialHatRotations;
    private readonly CheckPressRule pressRule = new CheckPressRule();
    private bool wrongHatsAreReturning;
    private readonly HatGlideHome glideHome = new HatGlideHome();

    void Reset()
    {
        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    private void Start()
    {
        // Save initial positions of the hats
        initialHatPositions = new Dictionary<GameObject, Vector3>();
        initialHatRotations = new Dictionary<GameObject, Quaternion>();

        foreach (GameObject hat in hats)
        {
            if (hat != null)
            {
                initialHatPositions[hat] = hat.transform.position;
                initialHatRotations[hat] = hat.transform.rotation;
            }
        }
    }

    // ───────────── VR trigger path ─────────────
    private void OnTriggerEnter(Collider other)
    {
        if (!CheckPressRule.IsPresser(other.CompareTag("Player"), other.name)) return;

        Press();
    }

    // ───────────── Desktop path (called from DesktopButtonInteractor) ─────────────
    public void ManualPress()
    {
        Press();
    }

    // Both paths end here: the rule says whether the press counts
    private void Press()
    {
        if (!pressRule.TryPress(Time.time, checkCooldown, wrongHatsAreReturning))
            return;

        Pressed?.Invoke();
        CheckAndUpdateHats();
    }

    // ───────────── Shared logic (same as original VR, plus a second-pass reset) ─────────────
    private void CheckAndUpdateHats()
    {
        int correctHats = GetCorrectHatsCount();
        int totalHats = hatStands.Length;

        // Update marker on the board
        if (StopwatchScore.Instance != null)
        {
            StopwatchScore.Instance.ShowCorrectHats(correctHats);
        }

        Debug.Log($"Correct hats: {correctHats}/{totalHats}");

        AnnounceVerdictOfEachHat();

        if (CheckRules.AllHatsCorrect(correctHats, totalHats))
        {
            // All hats are correct, change scene
            Debug.Log("🎉 All hats are in the correct place!");

            // Log puzzle completion
            if (PuzzleLogsManager.Instance != null)
            {
                PuzzleLogsManager.Instance.LogPuzzleCompleted();
            }

            // Save results in SceneTracker
            if (SceneTracker.Instance != null && PuzzleLogsManager.Instance != null)
            {
                int totalAttempts, totalCorrect, totalMistakes;
                float totalTime;
                PuzzleLogsManager.Instance.GetStatistics(
                    out totalAttempts, out totalCorrect, out totalMistakes, out totalTime);

                SceneTracker.Instance.SetPuzzleResults(totalTime, CheckRules.AccuracyPercent(totalAttempts, totalCorrect));
            }

            CheckPassed?.Invoke();
            StartCoroutine(DelayAndLoadScene());
        }
        else
        {
            CheckFailed?.Invoke(correctHats, totalHats);
            StartCoroutine(ReturnWrongHats());
        }
    }

    // Each hat that sits on a stand gets its verdict: right if it is the stand's own hat
    private void AnnounceVerdictOfEachHat()
    {
        foreach (HatStandTrigger stand in hatStands)
        {
            foreach (GameObject hat in hats)
            {
                if (hat != null && stand.HoldsHat(hat))
                    HatChecked?.Invoke(hat, HatNames.Clean(hat.name) == stand.correctHatName);
            }
        }
    }

    // The wrong hats stay where they are for a moment, so the player sees which ones were wrong, and then go back
    private IEnumerator ReturnWrongHats()
    {
        // Presses are ignored from now until the hats are back
        wrongHatsAreReturning = true;

        if (wrongHatsReturnDelay > 0f)
            yield return new WaitForSeconds(wrongHatsReturnDelay);

        // The hats nobody is holding glide back; the others (and every hat, when the glide is 0) jump in the first pass
        if (wrongHatsGlideSeconds > 0f)
        {
            StartGlidingWrongHatsHome();
            while (glideHome.Advance(Time.deltaTime))
                yield return null;
        }

        // FIRST PASS: same as original
        ResetIncorrectHats();

        // SECOND PASS: simulate “second press” after physics has had a frame to update
        yield return SecondPassReset();
        wrongHatsAreReturning = false;
    }

    private IEnumerator SecondPassReset()
    {
        // wait for one physics step so any hats that started falling finish moving out of triggers
        yield return new WaitForFixedUpdate();
        ResetIncorrectHats();
    }

    private int GetCorrectHatsCount()
    {
        int count = 0;

        foreach (HatStandTrigger stand in hatStands)
        {
            // Check if there's a correct hat in this stand
            foreach (Collider col in CollidersInZoneOf(stand))
            {
                if (CheckRules.IsCorrectHat(col.CompareTag("Hat"), col.name, stand.correctHatName))
                {
                    count++;
                    break;
                }
            }
        }

        return count;
    }

    // Everything that overlaps the stand's zone right now (the physics question; what it means is decided in CheckRules)
    private static Collider[] CollidersInZoneOf(HatStandTrigger stand)
    {
        return Physics.OverlapBox(
            stand.transform.position,
            stand.GetComponent<Collider>().bounds.size / 2,
            stand.transform.rotation
        );
    }

    private void ResetIncorrectHats()
    {
        string[] correctHatNames = CorrectHatNamesOfTheStands();

        foreach (GameObject hat in hats)
        {
            if (hat == null) continue;

            if (!IsInItsOwnStand(hat, correctHatNames))
                ReturnToStart(hat);
        }
    }

    private void StartGlidingWrongHatsHome()
    {
        string[] correctHatNames = CorrectHatNamesOfTheStands();

        foreach (GameObject hat in hats)
        {
            if (hat == null) continue;
            if (!initialHatPositions.ContainsKey(hat) || !initialHatRotations.ContainsKey(hat)) continue;
            if (IsInItsOwnStand(hat, correctHatNames)) continue;
            if (HatGlideHome.IsHeld(hat)) continue;

            glideHome.Begin(hat, initialHatPositions[hat], initialHatRotations[hat], wrongHatsGlideSeconds);
        }
    }

    private string[] CorrectHatNamesOfTheStands()
    {
        var names = new string[hatStands.Length];
        for (int i = 0; i < hatStands.Length; i++)
            names[i] = hatStands[i].correctHatName;

        return names;
    }

    // A hat with no stand of its own (the Sombrero) is never in its own stand
    private bool IsInItsOwnStand(GameObject hat, string[] correctHatNames)
    {
        int index = CheckRules.OwnStandIndex(hat.name, correctHatNames);
        if (index < 0) return false;

        foreach (Collider col in CollidersInZoneOf(hatStands[index]))
        {
            if (col.gameObject == hat) return true;
        }

        return false;
    }

    private void ReturnToStart(GameObject hat)
    {
        if (!initialHatPositions.ContainsKey(hat) || !initialHatRotations.ContainsKey(hat)) return;

        // Temporarily disable physics to avoid interference
        Rigidbody rb = hat.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        hat.transform.position = initialHatPositions[hat];
        hat.transform.rotation = initialHatRotations[hat];

        Debug.Log($"🔄 Hat '{hat.name}' reset to initial position");
    }

    private IEnumerator DelayAndLoadScene()
    {
        yield return new WaitForSeconds(sceneChangeDelay);
        if (SceneTracker.Instance != null)
        {
            SceneTracker.Instance.PreviousGame = GameType.Puzzle;
        }
        SceneManager.LoadScene(GameScenes.GameOver);
    }
}
