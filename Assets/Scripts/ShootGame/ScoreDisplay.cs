using UnityEngine;
using UnityEngine.Localization;

public class ScoreDisplay : LocalizedDisplay
{
    [SerializeField] private LocalizedString scoreLabel = new LocalizedString("ScoreShooting", "Score Shooting");
    private int _score;
    protected override LocalizedString LabelSource => scoreLabel;
    protected override string FallbackLabel => "Score";
    protected override string Format(string label) => $"{label} {_score}";

    private void Start()
    {
        if (ObjetivosManager.Instance == null) return;

        ObjetivosManager.Instance.ScoreChanged += OnScoreChanged;
        _score = ObjetivosManager.Instance.Score;
        Render();
    }
    private void OnDestroy()
    {
        if (ObjetivosManager.Instance == null) return;
        ObjetivosManager.Instance.ScoreChanged -= OnScoreChanged;
    }
    private void OnScoreChanged(int score)
    {
        _score = score;
        Render();
    }
}
