using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;

[RequireComponent(typeof(TMP_Text))]
public class ScoreDisplay : MonoBehaviour
{
    private TMP_Text _scoreText;
    private string _label = "Score";
    private int _score;
    [SerializeField] LocalizedString scoreLabel = new LocalizedString("ScoreShooting", "Score Shooting");


    private void Awake()
    {
        _scoreText = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        RefreshScoreLabel();
    }

    void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
    }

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

    void OnLocaleChanged(Locale _) => RefreshScoreLabel();

    void RefreshScoreLabel()
    {
        var handle = scoreLabel.GetLocalizedStringAsync();
        handle.Completed += op =>
        {
            _label = op.Status == AsyncOperationStatus.Succeeded && !string.IsNullOrEmpty(op.Result)
                ? op.Result
                : "Score";
            Render();
        };
    }


    private void OnScoreChanged(int score)
    {
        _score = score;
        Render();
    }

    private void Render()
    {
        if (_scoreText == null) return;
        _scoreText.text = $"{_label} {_score}";
    }
}
