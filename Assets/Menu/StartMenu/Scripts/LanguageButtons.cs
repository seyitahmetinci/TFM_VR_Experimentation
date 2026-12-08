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
    private const float NotChosenOpacity = 0.4f;

    [SerializeField] private Button englishButton;
    [SerializeField] private Button spanishButton;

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

    // The language in use is solid, the other one is faded
    private void ShowWhichIsChosen()
    {
        string current = LocalizationSettings.SelectedLocale.Identifier.Code;
        SetChosen(englishButton, current == English);
        SetChosen(spanishButton, current == Spanish);
    }

    private static void SetChosen(Button button, bool chosen)
    {
        button.GetComponent<CanvasGroup>().alpha = chosen ? 1f : NotChosenOpacity;
    }
}
