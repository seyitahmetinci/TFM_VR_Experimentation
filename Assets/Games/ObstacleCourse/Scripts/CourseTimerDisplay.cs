using System.Collections;
using UnityEngine;

/// <summary>
/// Keeps the course timer small and in view. The scene sets it up for the screen (top right corner);
/// in the headset there is no screen corner, so it is fixed a little up and to the right of the eyes.
/// </summary>
[RequireComponent(typeof(Canvas))]
public class CourseTimerDisplay : MonoBehaviour
{
    [SerializeField] private RectTransform panel;

    [Tooltip("Where the timer sits in front of the eyes in the headset, in metres.")]
    [SerializeField] private Vector3 headsetPosition = new Vector3(0.22f, 0.17f, 1f);
    [Tooltip("Size of one canvas unit in the headset, in metres.")]
    [SerializeField] private float headsetScale = 0.001f;

    private IEnumerator Start()
    {
        bool inHeadset = GameSettings.Instance != null && GameSettings.Instance.CurrentMode == GameMode.VR;
        if (!inHeadset) yield break;

        // The player is set up in the first frame and the temporary camera is removed at the end of it
        yield return null;

        Camera eyes = Camera.main;
        if (eyes == null) yield break;

        GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
        panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);
        panel.anchoredPosition = Vector2.zero;

        transform.SetParent(eyes.transform, false);
        transform.localPosition = headsetPosition;
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one * headsetScale;
    }
}
