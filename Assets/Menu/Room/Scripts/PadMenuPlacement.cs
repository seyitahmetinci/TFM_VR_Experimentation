using UnityEngine;
using UnityEngine.UI;

// Puts a pad menu where the player can use it, depending on the game mode:
// VR: hangs in the world at an anchor in front of the pad, so it stays where it is.
// Desktop: fills part of the screen (Screen Space Overlay), so it is always readable.
[RequireComponent(typeof(Canvas))]
public class PadMenuPlacement : MonoBehaviour
{
    [Tooltip("VR: size of the menu in the world, as a part of the size it was drawn at (0.7 = 70 %).")]
    [SerializeField, Range(0.2f, 1.5f)] private float vrScale = 0.7f;

    [Tooltip("Desktop: how much of the screen height the menu fills (0.4 = 40 %).")]
    [SerializeField, Range(0.1f, 1f)] private float desktopScreenHeight = 0.4f;

    [Tooltip("Parts of the menu that are only shown in VR, for example a version that needs the headset's eye tracker.")]
    [SerializeField] private GameObject[] vrOnlyObjects;

    private Canvas canvas;
    private CanvasScaler scaler;
    private RectTransform rect;

    // The size and scale the menu has as a world-space canvas; Screen Space Overlay overwrites them
    private Vector2 worldSize;
    private Vector3 worldScale;
    private bool initialised;

    // Called by the pad before it shows the menu (the menu may still be inactive, so there is no Awake yet)
    public void Place(Transform vrAnchor)
    {
        Initialise();

        bool isVR = GameSettings.Instance.CurrentMode == GameMode.VR;

        foreach (var vrOnlyObject in vrOnlyObjects)
            vrOnlyObject.SetActive(isVR);

        if (isVR)
            PlaceInWorld(vrAnchor);
        else
            ShowOnScreen();
    }

    private void Initialise()
    {
        if (initialised) return;
        initialised = true;

        canvas = GetComponent<Canvas>();
        scaler = GetComponent<CanvasScaler>();
        rect = (RectTransform)transform;
        worldSize = rect.sizeDelta;
        worldScale = rect.localScale;
    }

    private void PlaceInWorld(Transform anchor)
    {
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;
        rect.sizeDelta = worldSize;
        rect.localScale = worldScale * vrScale;
        rect.SetPositionAndRotation(anchor.position, anchor.rotation);
    }

    private void ShowOnScreen()
    {
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        // The canvas is scaled so that its height is the wanted part of the screen height
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 1f;
        float referenceHeight = worldSize.y / desktopScreenHeight;
        scaler.referenceResolution = new Vector2(referenceHeight * 16f / 9f, referenceHeight);
    }
}
