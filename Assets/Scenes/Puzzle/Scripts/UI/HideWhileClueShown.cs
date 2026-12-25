using UnityEngine;

// The hint card hangs where the controls plaque hangs. While one of the clue panels is showing (a hat is held),
// the plaque fades out so the two never overlap, and it comes back when the hat is let go.
// It only looks at which clue panels are on; it does not touch the game, the clues or the log.
public class HideWhileClueShown : MonoBehaviour
{
    [Tooltip("The object whose children are the clue panels (the same one ShowClueOnGrab hides and shows)")]
    [SerializeField] private Transform cluesParent;
    [Tooltip("The parts of the plaque to fade out (each needs a CanvasGroup)")]
    [SerializeField] private CanvasGroup[] plaqueParts;
    [Tooltip("How fast the plaque fades, in full fades per second")]
    [SerializeField] private float fadeSpeed = 6f;

    void Update()
    {
        float target = AnyClueShown() ? 0f : 1f;

        foreach (var part in plaqueParts)
        {
            if (part != null)
                part.alpha = Mathf.MoveTowards(part.alpha, target, fadeSpeed * Time.deltaTime);
        }
    }

    bool AnyClueShown()
    {
        if (cluesParent == null) return false;

        foreach (Transform clue in cluesParent)
        {
            if (clue.gameObject.activeSelf) return true;
        }

        return false;
    }
}
