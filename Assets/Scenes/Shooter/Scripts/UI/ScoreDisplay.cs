using UnityEngine;
using UnityEngine.Localization;

public class ScoreDisplay : LocalizedDisplay
{
    [SerializeField] private LocalizedString scoreLabel = new LocalizedString("ScoreShooting", "Score Shooting");

    private int score;

    protected override LocalizedString LabelSource => scoreLabel;
    protected override string FallbackLabel => "Score";
    protected override string Format(string label) => $"{label} {score}";

    private void Start()
    {
        if (TargetManager.Instance == null) return;

        TargetManager.Instance.ScoreChanged += OnScoreChanged;
        score = TargetManager.Instance.Score;
        Render();
    }

    private void OnDestroy()
    {
        if (TargetManager.Instance == null) return;

        TargetManager.Instance.ScoreChanged -= OnScoreChanged;
    }

    private void OnScoreChanged(int score)
    {
        this.score = score;
        Render();
    }
}
