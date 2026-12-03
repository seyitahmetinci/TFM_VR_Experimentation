using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ScreenEffects : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;

    private void OnEnable() => SetPostProcessing(true);

    private void OnDisable() => SetPostProcessing(false);

    private void SetPostProcessing(bool isOn)
    {
        if (playerCamera == null) return;

        playerCamera.GetUniversalAdditionalCameraData().renderPostProcessing = isOn;
    }
}