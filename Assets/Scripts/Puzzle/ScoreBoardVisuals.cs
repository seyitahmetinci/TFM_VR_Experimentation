using System.Collections;
using TMPro;
using UnityEngine;

// The look of the score on the pocket-watch board: the number pops when it changes, and turns green when every hat is right.
// It only listens to CronometerScore; it does not change the score, the time or the log.
public class ScoreBoardVisuals : MonoBehaviour
{
    [Tooltip("The text that shows how many hats are right, for example 3/5")]
    public TMP_Text scoreText;
    [Tooltip("How many right hats count as complete")]
    public int allHats = 5;

    [Header("Look")]
    public Color normalColor = Color.black;
    public Color completeColor = new Color(0.05f, 0.5f, 0.1f);
    [Tooltip("How much bigger the number gets for a moment when it changes (1 = no change)")]
    public float popScale = 1.25f;
    public float popSeconds = 0.35f;

    private CronometerScore score;
    private Vector3 restScale;
    private int shownHats;
    private Coroutine popping;

    void Awake()
    {
        if (scoreText != null)
            restScale = scoreText.transform.localScale;
    }

    // Start, not OnEnable, so that CronometerScore has set itself up
    void Start()
    {
        if (scoreText != null)
            scoreText.color = normalColor;

        score = CronometerScore.Instance;
        if (score != null)
            score.HatsChanged += OnHatsChanged;
    }

    void OnDestroy()
    {
        if (score != null)
            score.HatsChanged -= OnHatsChanged;
    }

    void OnHatsChanged(int hats)
    {
        if (scoreText == null) return;

        scoreText.color = hats >= allHats ? completeColor : normalColor;

        if (hats != shownHats)
        {
            if (popping != null) StopCoroutine(popping);
            popping = StartCoroutine(Pop());
        }

        shownHats = hats;
    }

    IEnumerator Pop()
    {
        for (float t = 0f; t < popSeconds; t += Time.deltaTime)
        {
            float bump = Mathf.Sin(Mathf.PI * t / popSeconds);
            scoreText.transform.localScale = restScale * Mathf.Lerp(1f, popScale, bump);
            yield return null;
        }

        scoreText.transform.localScale = restScale;
        popping = null;
    }
}
