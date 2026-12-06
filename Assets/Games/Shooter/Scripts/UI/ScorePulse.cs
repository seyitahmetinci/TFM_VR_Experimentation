using UnityEngine;

// The score sign gives a little bump each time the score goes up, so the player notices the point without looking for it.
// Put it on the score sign (the panel). It only changes the scale of that sign for a third of a second.
public class ScorePulse : MonoBehaviour
{
    [SerializeField] private float seconds = 0.3f;
    [SerializeField] private float extraScale = 0.2f;

    private float elapsed = float.MaxValue;
    private Vector3 restingScale;

    private void Awake()
    {
        restingScale = transform.localScale;
    }

    private void Start()
    {
        if (ObjetivosManager.Instance == null) return;

        ObjetivosManager.Instance.ScoreChanged += OnScoreChanged;
    }

    private void OnDestroy()
    {
        if (ObjetivosManager.Instance == null) return;

        ObjetivosManager.Instance.ScoreChanged -= OnScoreChanged;
    }

    private void OnScoreChanged(int score)
    {
        elapsed = 0f;
    }

    private void Update()
    {
        if (elapsed > seconds) return;

        elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsed / seconds);

        // up and back down: 0 -> 1 -> 0
        float bump = Mathf.Sin(progress * Mathf.PI);
        transform.localScale = restingScale * (1f + extraScale * bump);

        if (progress >= 1f) transform.localScale = restingScale;
    }
}
