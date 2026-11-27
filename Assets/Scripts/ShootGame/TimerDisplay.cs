using UnityEngine;
using UnityEngine.Localization;

public class TimerDisplay : LocalizedDisplay
{
    [SerializeField] private LocalizedString timeLeftLabel = new LocalizedString("TimeLEftShooting", "Time Left");
    private int _secondsLeft = -1;

    private Countdown _countdown;

    protected override LocalizedString LabelSource => timeLeftLabel;
    protected override string FallbackLabel => "Time Left";
    protected override string Format(string label) => $"{label} {(_secondsLeft / 60):00}:{(_secondsLeft % 60):00}";
    protected override bool HasValue => _secondsLeft >= 0;

    private void Start()
    {
        _countdown = GetComponentInParent<Countdown>();
        if (_countdown == null) return;
        _countdown.SecondChanged += OnSecondChanged;
    }
    private void OnDestroy()
    {
        if (_countdown == null) return;
        _countdown.SecondChanged -= OnSecondChanged;
    }

    private void OnSecondChanged(int secondsLeft)
    {
        _secondsLeft = secondsLeft;
        Render();
    }

}
