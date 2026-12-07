using UnityEngine;

/// <summary>
/// Keeps the course timer out of the way. The scene sets it up for the screen (top right corner);
/// in the headset it is worn on the left wrist like a watch, and shows when it is turned towards the eyes.
/// </summary>
[RequireComponent(typeof(Canvas))]
public class CourseTimerDisplay : MonoBehaviour
{
    [SerializeField] private RectTransform panel;

    [Header("Headset")]
    [Tooltip("The left controller of the VR player.")]
    [SerializeField] private Transform leftHand;
    [Tooltip("Where the watch sits, seen from the controller, in metres.")]
    [SerializeField] private Vector3 wristPosition = new Vector3(-0.05f, -0.02f, -0.15f);
    [SerializeField] private Vector3 wristRotation = new Vector3(0f, 90f, 180f);
    [Tooltip("Size of one canvas unit on the wrist, in metres.")]
    [SerializeField] private float wristScale = 0.0005f;
    [Tooltip("How far the watch may be turned away from the eyes and still show, in degrees.")]
    [SerializeField] private float viewingAngle = 60f;

    private Canvas canvas;
    private Camera eyes;

    private void Start()
    {
        bool inHeadset = GameSettings.Instance != null && GameSettings.Instance.CurrentMode == GameMode.VR;
        if (!inHeadset || leftHand == null)
        {
            enabled = false; // on the screen there is nothing to update
            return;
        }

        canvas = GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);
        panel.anchoredPosition = Vector2.zero;

        transform.SetParent(leftHand, false);
        transform.localPosition = wristPosition;
        transform.localRotation = Quaternion.Euler(wristRotation);
        transform.localScale = Vector3.one * wristScale;
    }

    // Hidden while turned away, so it is never in the view by accident (and never seen mirrored from behind)
    private void LateUpdate()
    {
        if (eyes == null) eyes = Camera.main;
        if (eyes == null) return;

        Vector3 fromEyes = transform.position - eyes.transform.position;
        canvas.enabled = Vector3.Angle(fromEyes, transform.forward) < viewingAngle;
    }
}
