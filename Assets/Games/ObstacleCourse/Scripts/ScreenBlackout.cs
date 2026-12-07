using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Darkens the whole picture. It is a post-processing volume, so it works on the desktop and in the headset.
/// </summary>
public class ScreenBlackout : MonoBehaviour
{
    private Volume volume;

    private void Awake()
    {
        var profile = ScriptableObject.CreateInstance<VolumeProfile>();
        profile.Add<ColorAdjustments>().colorFilter.Override(Color.black);

        volume = gameObject.AddComponent<Volume>();
        volume.sharedProfile = profile;
        volume.isGlobal = true;
        volume.priority = 100f; // above the colour settings of the scene
        volume.weight = 0f;
    }

    private void OnDestroy()
    {
        if (volume != null) Destroy(volume.sharedProfile);
    }

    // 0 is the normal picture, 1 is black
    public void SetDarkness(float amount)
    {
        volume.weight = Mathf.Clamp01(amount);
    }
}
