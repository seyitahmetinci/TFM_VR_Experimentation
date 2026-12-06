using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Turns the post-processing of the player camera on while the room is shown (tonemapping, bloom, colour).
/// The cameras of the two rigs have it switched off, and the rigs are shared with the games, so it is switched on
/// here only for the room and put back as it was when the room is left.
/// The rig is created after the participant has chosen Desktop or VR, so the camera is looked for until it exists.
/// </summary>
public class RoomPostProcessing : MonoBehaviour
{
    private Camera changedCamera;
    private bool wasOn;

    private void Update()
    {
        var current = Camera.main;
        if (current == null || current == changedCamera) return;

        PutBack();

        var data = current.GetUniversalAdditionalCameraData();
        changedCamera = current;
        wasOn = data.renderPostProcessing;
        data.renderPostProcessing = true;
    }

    private void OnDestroy()
    {
        PutBack();
    }

    private void PutBack()
    {
        if (changedCamera == null) return;

        changedCamera.GetUniversalAdditionalCameraData().renderPostProcessing = wasOn;
        changedCamera = null;
    }
}
