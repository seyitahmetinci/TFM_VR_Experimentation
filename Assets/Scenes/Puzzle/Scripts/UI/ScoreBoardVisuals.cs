using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The look of the score on the pocket-watch board: one icon per hat that lights up for each right hat,
// the number next to them pops when it changes, and everything turns green when every hat is right.
// The icons are all the same and are lit from the first one on: they show how many hats are right, never which ones.
// It only listens to StopwatchScore; it does not change the score, the time or the log.
public class ScoreBoardVisuals : MonoBehaviour
{
    [Tooltip("The text that shows how many hats are right, for example 3/5")]
    [SerializeField] private TMP_Text scoreText;
    [Tooltip("One icon per hat, in the order they light up")]
    [SerializeField] private Image[] hatIcons;
    [Tooltip("How many right hats count as complete")]
    [SerializeField] private int allHats = 5;

    [Header("Look")]
    [SerializeField] private Color normalColor = Color.black;
    [SerializeField] private Color completeColor = new Color(0.05f, 0.5f, 0.1f);
    [Tooltip("The icons that are not lit yet")]
    [SerializeField] private Color unlitColor = new Color(0.2f, 0.11f, 0.05f, 0.18f);
    [Tooltip("How much bigger something gets for a moment when it changes (1 = no change)")]
    [SerializeField] private float popScale = 1.25f;
    [SerializeField] private float popSeconds = 0.35f;

    private StopwatchScore score;
    private Vector3 textRestScale;
    private int shownHats;
    private Coroutine popping;

    void Awake()
    {
        if (scoreText != null)
            textRestScale = scoreText.transform.localScale;
    }

    // Start, not OnEnable, so that StopwatchScore has set itself up
    void Start()
    {
        ShowHats(0);

        score = StopwatchScore.Instance;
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
        ShowHats(hats);

        if (hats != shownHats)
        {
            if (popping != null) StopCoroutine(popping);
            popping = StartCoroutine(Pop(shownHats, hats));
        }

        shownHats = hats;
    }

    void ShowHats(int hats)
    {
        Color lit = hats >= allHats ? completeColor : normalColor;

        if (scoreText != null)
            scoreText.color = lit;

        if (hatIcons == null) return;

        for (int i = 0; i < hatIcons.Length; i++)
        {
            if (hatIcons[i] != null)
                hatIcons[i].color = i < hats ? lit : unlitColor;
        }
    }

    // The number and the icons that changed (lit or put out) get bigger for a moment
    IEnumerator Pop(int from, int to)
    {
        var changed = new List<Transform>();
        for (int i = Mathf.Min(from, to); i < Mathf.Max(from, to) && hatIcons != null && i < hatIcons.Length; i++)
        {
            if (hatIcons[i] != null) changed.Add(hatIcons[i].transform);
        }

        for (float t = 0f; t < popSeconds; t += Time.deltaTime)
        {
            float scale = Mathf.Lerp(1f, popScale, Mathf.Sin(Mathf.PI * t / popSeconds));
            SetScales(changed, scale);
            yield return null;
        }

        SetScales(changed, 1f);
        popping = null;
    }

    void SetScales(List<Transform> changedIcons, float scale)
    {
        if (scoreText != null)
            scoreText.transform.localScale = textRestScale * scale;

        foreach (var icon in changedIcons)
            icon.localScale = Vector3.one * scale;
    }
}
