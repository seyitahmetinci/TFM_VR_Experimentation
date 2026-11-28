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
        if (ObjetivosManager.Instance == null) return;

        ObjetivosManager.Instance.ScoreChanged += OnScoreChanged;
        score = ObjetivosManager.Instance.Score;
        Render();
    }

    private void OnDestroy()
    {
        if (ObjetivosManager.Instance == null) return;

        ObjetivosManager.Instance.ScoreChanged -= OnScoreChanged;
    }

    private void OnScoreChanged(int score)
    {
        this.score = score;
        Render();
    }
}
