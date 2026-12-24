using TMPro;
using UnityEngine;
using UnityEngine.Localization;

/// <summary>
/// A museum plaque that hangs on a wall of the maze: a dark panel with a brass edge and cream text, the same look as the
/// plaque of the Puzzle game. It is part of the maze, so it works the same on the desktop and in VR, and it can never
/// float in the air or sink into a wall. Its text is localized: it changes with the language.
/// </summary>
public class WallPlaque : MonoBehaviour
{
    const string EmphasisStart = "<size=125%><b>";
    const string NoteStart = "</b></size>\n<color=#B88C38>";

    [Tooltip("The canvas of the plaque. It is sized in metres by Mount.")]
    [SerializeField] RectTransform board;
    [SerializeField] TMP_Text label;

    LocalizedString shown;
    bool bigFirstLine;

    /// <summary>Puts the plaque on the wall, facing <paramref name="facing"/>. The size and the text height are in metres.</summary>
    public void Mount(Transform parent, Vector3 position, Vector3 facing, Vector2 size, float textHeight)
    {
        transform.SetParent(parent, false);
        transform.localPosition = position;
        transform.localRotation = Quaternion.LookRotation(-facing);

        // The canvas has a scale of 1 mm per unit (set in the prefab), so a size in metres is 1000 times that in units
        board.sizeDelta = size * 1000f;
        label.fontSize = textHeight * 1000f;
    }

    /// <summary>
    /// Shows this text, as a list of controls on the left. With <paramref name="bigFirstLine"/> it is a message instead:
    /// centred, the first line is the heading and the lines after it are the note, in brass.
    /// </summary>
    public void SetText(LocalizedString text, bool bigFirstLine = false)
    {
        if (shown != null)
            shown.StringChanged -= Apply;

        shown = text;
        this.bigFirstLine = bigFirstLine;
        label.alignment = bigFirstLine ? TextAlignmentOptions.Midline : TextAlignmentOptions.MidlineLeft;
        shown.StringChanged += Apply; // also called when the language changes
    }

    public void Show() => gameObject.SetActive(true);

    public void Hide() => gameObject.SetActive(false);

    void Apply(string text)
    {
        if (!bigFirstLine)
        {
            label.text = text;
            return;
        }

        int lineEnd = text.IndexOf('\n');
        label.text = lineEnd < 0
            ? EmphasisStart + text + "</b></size>"
            : EmphasisStart + text.Substring(0, lineEnd) + NoteStart + text.Substring(lineEnd + 1) + "</color>";
    }

    void OnDestroy()
    {
        if (shown != null)
            shown.StringChanged -= Apply;
    }
}
