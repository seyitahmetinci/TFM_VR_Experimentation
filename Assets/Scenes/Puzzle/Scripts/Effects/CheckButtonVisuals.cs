using System.Collections;
using UnityEngine;

// The look of the check button: a red dome that sinks when pressed and glows softly while it waits,
// and a ring around it that lights up green when all hats are right and blinks red when they are not.
// While the player aims at it the dome swells a little and the ring lights up white, so it is clear it can be pressed.
// It only listens to what the button announces; it decides nothing and writes nothing to the log.
public class CheckButtonVisuals : MonoBehaviour
{
    [Header("Parts")]
    [Tooltip("The part that sinks when the button is pressed")]
    [SerializeField] private Transform dome;
    [SerializeField] private Renderer domeRenderer;
    [Tooltip("The ring around the dome that lights up")]
    [SerializeField] private Renderer ringRenderer;

    [Header("Press (metres, in the button's own size)")]
    [SerializeField] private float pressDepth = 0.006f;
    [SerializeField] private float pressSeconds = 0.06f;
    [SerializeField] private float releaseSeconds = 0.2f;

    [Header("Colour of the dome itself")]
    [SerializeField] private Color redDome = new Color(0.75f, 0.03f, 0.03f);
    [SerializeField] private Color greenDome = new Color(0.05f, 0.65f, 0.12f);

    [Header("Aimed at")]
    [Tooltip("How much bigger the dome gets while the player aims at the button (1 = no change)")]
    [SerializeField] private float hoverScale = 1.12f;
    [Tooltip("How much brighter the glow gets while aimed at")]
    [SerializeField] private float hoverBrightness = 1.6f;
    [Tooltip("Seconds to go from normal to aimed-at look and back")]
    [SerializeField] private float hoverSeconds = 0.1f;
    [ColorUsage(false, true)] public Color hoverRingGlow = new Color(2.2f, 1.9f, 1.3f);

    [Header("Glow")]
    [ColorUsage(false, true)] public Color idleDomeGlow = new Color(1.1f, 0.06f, 0.04f);
    [ColorUsage(false, true)] public Color idleRingGlow = new Color(0.9f, 0.5f, 0.08f);
    [ColorUsage(false, true)] public Color passedGlow = new Color(0.1f, 1.4f, 0.25f);
    [ColorUsage(false, true)] public Color failedGlow = new Color(2.0f, 0.1f, 0.05f);
    [Tooltip("How long the ring blinks red after a check that failed")]
    [SerializeField] private float failedSeconds = 1.5f;

    private enum State { Idle, Passed, Failed }

    private State state = State.Idle;
    private float failedStartTime;
    private CheckHatsOnTouch button;
    private Vector3 domeRestPosition;
    private Coroutine pressing;
    private bool hovered;
    private float hoverAmount;
    private Vector3 domeRestScale = Vector3.one;
    private MaterialPropertyBlock block;

    private static readonly int emissionColorId = Shader.PropertyToID("_EmissionColor");
    private static readonly int baseColorId = Shader.PropertyToID("_BaseColor");

    void Awake()
    {
        block = new MaterialPropertyBlock();
        if (dome != null)
        {
            domeRestPosition = dome.localPosition;
            domeRestScale = dome.localScale;
        }
    }

    // Called by whatever aims at the button (the Desktop crosshair or a VR ray), every frame or when the aim changes
    public void SetHovered(bool isHovered)
    {
        hovered = isHovered;
    }

    void OnEnable()
    {
        button = GetComponentInChildren<CheckHatsOnTouch>(true);
        if (button == null) return;

        button.Pressed += OnPressed;
        button.CheckPassed += OnPassed;
        button.CheckFailed += OnFailed;
    }

    void OnDisable()
    {
        if (button == null) return;

        button.Pressed -= OnPressed;
        button.CheckPassed -= OnPassed;
        button.CheckFailed -= OnFailed;
    }

    void Update()
    {
        float pulse = 0.75f + 0.25f * Mathf.Sin(Time.time * 2.2f);
        hoverAmount = Mathf.MoveTowards(hoverAmount, hovered ? 1f : 0f, Time.deltaTime / Mathf.Max(0.01f, hoverSeconds));
        if (dome != null) dome.localScale = domeRestScale * Mathf.Lerp(1f, hoverScale, hoverAmount);

        switch (state)
        {
            case State.Idle:
                SetGlow(redDome, idleDomeGlow * pulse, idleRingGlow);
                break;

            case State.Passed:
                SetGlow(greenDome, passedGlow, passedGlow);
                break;

            case State.Failed:
                float sinceFailed = Time.time - failedStartTime;
                if (sinceFailed > failedSeconds)
                {
                    state = State.Idle;
                    break;
                }

                bool lightOn = Mathf.Repeat(sinceFailed / 0.3f, 1f) < 0.5f;
                SetGlow(redDome, lightOn ? failedGlow : idleDomeGlow * 0.25f, lightOn ? failedGlow : Color.black);
                break;
        }
    }

    void OnPressed()
    {
        if (dome == null) return;

        if (pressing != null) StopCoroutine(pressing);
        pressing = StartCoroutine(SinkAndSpringBack());
    }

    void OnPassed()
    {
        state = State.Passed;
    }

    void OnFailed(int correctHats, int totalHats)
    {
        state = State.Failed;
        failedStartTime = Time.time;
    }

    IEnumerator SinkAndSpringBack()
    {
        Vector3 pressed = domeRestPosition + Vector3.down * pressDepth;

        for (float t = 0f; t < pressSeconds; t += Time.deltaTime)
        {
            dome.localPosition = Vector3.Lerp(domeRestPosition, pressed, t / pressSeconds);
            yield return null;
        }

        dome.localPosition = pressed;

        for (float t = 0f; t < releaseSeconds; t += Time.deltaTime)
        {
            float eased = 1f - (1f - t / releaseSeconds) * (1f - t / releaseSeconds);
            dome.localPosition = Vector3.Lerp(pressed, domeRestPosition, eased);
            yield return null;
        }

        dome.localPosition = domeRestPosition;
        pressing = null;
    }

    void SetGlow(Color domeBody, Color domeGlow, Color ringGlow)
    {
        float brighter = Mathf.Lerp(1f, hoverBrightness, hoverAmount);
        Apply(domeRenderer, domeGlow * brighter, domeBody);
        Color aimedRing = hoverRingGlow * (0.8f + 0.4f * Mathf.Sin(Time.time * 8f));
        Apply(ringRenderer, Color.Lerp(ringGlow, aimedRing, hoverAmount), null);
    }

    void Apply(Renderer target, Color glow, Color? body)
    {
        if (target == null) return;

        target.GetPropertyBlock(block);
        block.SetColor(emissionColorId, glow);
        if (body.HasValue) block.SetColor(baseColorId, body.Value);
        target.SetPropertyBlock(block);
    }
}
