using UnityEngine;
using UnityEngine.Localization;

public class TimerDisplay : LocalizedDisplay
{
    [SerializeField] private LocalizedString timeLeftLabel = new LocalizedString("TimeLEftShooting", "Time Left");

    private int secondsLeft = -1;
    private Countdown countdown;

    protected override LocalizedString LabelSource => timeLeftLabel;
    protected override string FallbackLabel => "Time Left";
    protected override string Format(string label) 
    {
        int minutes = secondsLeft / 60;
        int seconds = secondsLeft % 60;
        return $"{label} {minutes:00}:{seconds:00}";
    }

    protected override bool HasValue => secondsLeft >= 0;

    private void Start()
    {
        countdown = GetComponentInParent<Countdown>();
        if (countdown == null) return;

        countdown.SecondChanged += OnSecondChanged;
    }

    private void OnDestroy()
    {
        if (countdown == null) return;

        countdown.SecondChanged -= OnSecondChanged;
    }

    private void OnSecondChanged(int secondsLeft)
    {
        this.secondsLeft = secondsLeft;
        Render();
    }
}
