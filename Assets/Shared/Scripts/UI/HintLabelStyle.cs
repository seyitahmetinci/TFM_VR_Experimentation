using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

/// <summary>
/// Makes the action in an instruction ("Move:") stand out from the keys that follow it. It colours the
/// part before each colon while the text is drawn, so the translation tables stay plain text and it also
/// works for text set by other scripts.
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(TMP_Text))]
public class HintLabelStyle : MonoBehaviour, ITextPreprocessor
{
    [SerializeField] private Color labelColor = Color.yellow;

    // A label starts a line, or follows a | or • between two instructions, and ends with a colon
    private static readonly Regex Label = new Regex(@"(?<=^[ \t]*|[|•][ \t]*)[^|•:\r\n]+:", RegexOptions.Multiline);

    private TMP_Text text;

    private void OnEnable()
    {
        text = GetComponent<TMP_Text>();
        text.textPreprocessor = this;
        Redraw();
    }

    private void OnDisable()
    {
        text.textPreprocessor = null;
        Redraw();
    }

    // Shows a new colour straight away while it is being picked in the Inspector
    private void OnValidate()
    {
        if (text != null) text.SetAllDirty();
    }

    private void Redraw() => text.ForceMeshUpdate(false, true);

    public string PreprocessText(string source) =>
        Label.Replace(source, "<b><color=#" + ColorUtility.ToHtmlStringRGB(labelColor) + ">$0</color></b>");
}
