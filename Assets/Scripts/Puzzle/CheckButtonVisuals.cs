using System.Collections;
using UnityEngine;

// The look of the check button: a red dome that sinks when pressed and glows softly while it waits,
// and a ring around it that lights up green when all hats are right and blinks red when they are not.
// It only listens to what the button announces; it decides nothing and writes nothing to the log.
public class CheckButtonVisuals : MonoBehaviour
{
    [Header("Parts")]
    [Tooltip("The part that sinks when the button is pressed")]
    public Transform dome;
    public Renderer domeRenderer;
    [Tooltip("The ring around the dome that lights up")]
    public Renderer ringRenderer;

    [Header("Press (metres, in the button's own size)")]
    public float pressDepth = 0.006f;
    public float pressSeconds = 0.06f;
    public float releaseSeconds = 0.2f;

    [Header("Colour of the dome itself")]
    public Color redDome = new Color(0.75f, 0.03f, 0.03f);
    public Color greenDome = new Color(0.05f, 0.65f, 0.12f);

    [Header("Glow")]
    [ColorUsage(false, true)] public Color idleDomeGlow = new Color(1.1f, 0.06f, 0.04f);
    [ColorUsage(false, true)] public Color idleRingGlow = new Color(0.9f, 0.5f, 0.08f);
    [ColorUsage(false, true)] public Color passedGlow = new Color(0.1f, 1.4f, 0.25f);
    [ColorUsage(false, true)] public Color failedGlow = new Color(2.0f, 0.1f, 0.05f);
    [Tooltip("How long the ring blinks red after a check that failed")]
    public float failedSeconds = 1.5f;

    private enum State { Idle, Passed, Failed }

    private State state = State.Idle;
    private float failedStartTime;
    private CheckHatsOnTouch button;
    private Vector3 domeRestPosition;
    private Coroutine pressing;
    private MaterialPropertyBlock block;

    private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    void Awake()
    {
        block = new MaterialPropertyBlock();
        if (dome != null) domeRestPosition = dome.localPosition;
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
        Apply(domeRenderer, domeGlow, domeBody);
        Apply(ringRenderer, ringGlow, null);
    }

    void Apply(Renderer target, Color glow, Color? body)
    {
        if (target == null) return;

        target.GetPropertyBlock(block);
        block.SetColor(EmissionColor, glow);
        if (body.HasValue) block.SetColor(BaseColor, body.Value);
        target.SetPropertyBlock(block);
    }
}
