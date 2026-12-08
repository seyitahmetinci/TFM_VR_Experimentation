using System.Collections;
using UnityEngine;

// Makes this canvas a world-space menu that hangs in front of the player's view:
// when it is enabled, it waits for the main camera and then attaches itself to it.
[RequireComponent(typeof(Canvas))]
public class CanvasAlwaysWorldSpace : MonoBehaviour
{
    private const string UiLayerName = "UI";
    private const float DefaultWorldScale = 0.001f;

    [SerializeField] private float distanceFromCamera = 2f; // metres in front of the camera

    private Canvas canvas;

    private void Awake() => canvas = GetComponent<Canvas>();

    private void OnEnable() => StartCoroutine(AttachToCamera());

    private void OnDisable() => StopAllCoroutines();

    private IEnumerator AttachToCamera()
    {
        // The rig spawns after the scene starts, so wait for its camera
        while (Camera.main == null) yield return null;
        var cam = Camera.main;

        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = cam;

        // Put the canvas on the UI layer, and make sure the camera draws that layer
        int uiLayer = LayerMask.NameToLayer(UiLayerName);
        if (uiLayer >= 0)
        {
            foreach (var child in GetComponentsInChildren<Transform>(true))
                child.gameObject.layer = uiLayer;
            cam.cullingMask |= 1 << uiLayer;
        }

        // Fixed sorting, so other systems cannot move the menu behind the scene
        canvas.sortingLayerID = SortingLayer.NameToID("Default");
        canvas.sortingOrder = 0;

        transform.SetParent(cam.transform, worldPositionStays: false);
        transform.localPosition = new Vector3(0, 0, Mathf.Max(0.05f, distanceFromCamera));
        transform.localRotation = Quaternion.identity;

        // World-space UI must be tiny (metres); a canvas saved as a screen-space root has scale 0 or 1
        if (transform.localScale.sqrMagnitude < 1e-12f || transform.localScale.x > 0.01f)
            transform.localScale = Vector3.one * DefaultWorldScale;

        // A close menu must not be cut off by the near clip plane
        if (cam.nearClipPlane > 0.05f) cam.nearClipPlane = 0.03f;
    }
}
