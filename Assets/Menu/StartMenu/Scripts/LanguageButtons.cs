using System.Collections;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

// The language choice of the start screen. All texts change at once, and the choice
// holds for every scene until the program closes.
public class LanguageButtons : MonoBehaviour
{
    private const string English = "en";
    private const string Spanish = "es";

    [SerializeField] private Button englishButton;
    [SerializeField] private Button spanishButton;

    [Tooltip("Colour of the button of the language in use")]
    [SerializeField] private Color chosenColor = new Color(0.55f, 0.95f, 0.6f);
    [Tooltip("Colour of the other button. It stays fully visible, so it still looks like something to press.")]
    [SerializeField] private Color notChosenColor = Color.white;

    IEnumerator Start()
    {
        // The languages are loaded in the background when the program starts
        yield return LocalizationSettings.InitializationOperation;

        englishButton.onClick.AddListener(() => Use(English));
        spanishButton.onClick.AddListener(() => Use(Spanish));
        ShowWhichIsChosen();
    }

    private void Use(string code)
    {
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale(code);
        ShowWhichIsChosen();
    }

    // The language in use is coloured, the other one stays white
    private void ShowWhichIsChosen()
    {
        string current = LocalizationSettings.SelectedLocale.Identifier.Code;
        SetChosen(englishButton, current == English);
        SetChosen(spanishButton, current == Spanish);
    }

    private void SetChosen(Button button, bool chosen)
    {
        button.image.color = chosen ? chosenColor : notChosenColor;
    }
}
