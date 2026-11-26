using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;

[RequireComponent(typeof(TMP_Text))]
public class TimerDisplay : MonoBehaviour
{
    private TMP_Text _timerText;
    private string _label = "Time Left";
    private int _secondsLeft = -1;
    [SerializeField] LocalizedString timeLeftLabel = new LocalizedString("TimeLEftShooting", "Time Left");

    private Countdown _countdown;

    private void Awake()
    {
        _timerText = GetComponent<TMP_Text>();
        _countdown = GetComponentInParent<Countdown>();
    }

    void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        RefreshTimeLeftLabel();
    }

    void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
    }

    private void Start()
    {
        if (_countdown == null) return;
        _countdown.SecondChanged += OnSecondChanged;
    }
    private void OnDestroy()
    {
        if (_countdown == null) return;
        _countdown.SecondChanged -= OnSecondChanged;
    }

    void OnLocaleChanged(Locale _) => RefreshTimeLeftLabel();

    void RefreshTimeLeftLabel()
    {
        var handle = timeLeftLabel.GetLocalizedStringAsync();
        handle.Completed += op =>
        {
            _label = op.Status == AsyncOperationStatus.Succeeded && !string.IsNullOrEmpty(op.Result)
                ? op.Result
                : "Time Left";
            Render();
        };
    }


    private void OnSecondChanged(int secondsLeft)
    {
        _secondsLeft = secondsLeft;
        Render();
    }

    private void Render()
    {
        if (_timerText == null || _secondsLeft < 0) return;

        int minutes = _secondsLeft / 60;
        int seconds = _secondsLeft % 60;
        _timerText.text = $"{_label} {minutes:00}:{seconds:00}";
    }
}
